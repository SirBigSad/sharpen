namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 6.8, Data-driven design: Emberfall's content as data the game reads, for someone who has finished Parts 1 to 5
/// and units 6.1 to 6.7. Hard-coded content against rows of data that one loop handles alike, with the design's master
/// tables and a Bestiary script whose list of [Serializable] rows the Inspector fills; a content template, one row class
/// for each kind of content with public camelCase fields that start at "" or 0, choices kept as words because
/// JsonUtility writes an enum as its number, and the design's zone template; content IDs that tell the truth (the
/// design's Z04-Q012 for quests, kind.family.which for items and monsters), checked by ContentIds.Problem and never
/// renamed or reused; cross-references, drops as item IDs, checked once every row is in a lookup and only then followed;
/// loading from JSON files in StreamingAssets in a loader's Awake into ContentDatabase's lookups, whose Item and Monster
/// throw a KeyNotFoundException naming the ID; content validation that reports every problem, with the row and what's
/// wrong, and a loader that refuses to start on broken content; a single source of truth, ItemBudget's tables from the
/// design (level x rarity multiplier x slot weight, in decimals, rounded down) asked by the checks, and derived values
/// worked out rather than stored; a status on every row (draft, ready, cut), only ready rows in the game, every row's ID
/// counted, drafts not checked field by field, and ready rows pointing only at ready rows; and mods, files in a Mods
/// folder under Application.persistentDataPath, sorted with StringComparer.Ordinal and applied after the game's own
/// content by ContentMods, which replaces rows by ID or adds them, with a broken mod left out with a warning. It ends
/// with the content pipeline: items and monsters read, modded, checked and loaded, with a report of the armoury and the
/// bestiary, tested, built in Emberfall in a Content Check scene and committed.
///
/// The rules (rows, ContentIds, ContentStatus, ItemBudget, ContentCheck, ContentDatabase, ContentMods, ContentReport) are
/// plain C# in namespace Emberfall.Rules, in C# 9 without nullable annotations, collection expressions or records, so
/// they copy straight to Unity, where Emberfall.Rules has No Engine References; they give back strings and never print.
/// Rules can't use JsonUtility, which is Unity's, or System.Text.Json, which isn't in .NET Standard 2.1 (lesson 5.7.6),
/// so scripts read the files and parse them with JsonUtility into the rules' [Serializable] rows. Programs that need
/// less carry only the parts they use, and rules-only programs print with Console.WriteLine. On the phone,
/// Application.streamingAssetsPath and persistentDataPath are both the program's own folder, empty in a check, so set-up
/// lines write the files the loader reads, into Content and Mods subfolders; Directory.GetFiles' order isn't promised,
/// so mod files are sorted before they're applied. Loaders read in Awake, so their logs come before Application.Run, and
/// scripts that use the content read it in Start. No checked output depends on a Dictionary's order: lookups are
/// listed through ItemsInIdOrder and MonstersInIdOrder, sorted by ID. A broken file's exception text is never checked:
/// loaders catch the ArgumentException and log their own words. Lessons practise at the PC in Practice's Content scene,
/// whose rules grow a file at a time in Assets/Scripts/Rules, with scripts in Game, tests in Tests, the content in
/// Assets/StreamingAssets/Content and mods in the persistent data path's Mods folder; the project copies the rules into
/// Emberfall and builds its Content Check scene. Unity code in PC tasks keeps to C# 9, uses private serialized fields
/// where the phone's set-up lines set public ones, and never relies on Application.Quit.
/// </summary>
internal static class Unit_6_8
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        HardCodedOrDataDriven(),
        ATemplateForEveryKindOfContent(),
        IdsThatTellTheTruth(),
        ReferencesBetweenContent(),
        LoadingContentFromJsonFiles(),
        ValidatingContent(),
        OneSourceOfTruth(),
        AStatusOnEveryRow(),
        ModsContentFromAFolder(),
        ProjectTheContentPipeline(),
    ];

    private static LessonContent HardCodedOrDataDriven() => new()
    {
        LessonId = "6.8.1",
        Concept = """
            Emberfall's design plans 60 to 80 kinds of enemy and 600 to 900 items for its starter game, and over 15,000 items for the full one. Each needs a name, a level and its numbers. Where should all of that live?

            **Hard-coded** means written into the code itself, such as a sword's damage typed into a script, so changing it means changing code. **Data-driven** means built so a game's content lives in data that code reads, such as a list of rows, a file or an asset, rather than in the code.

            **Why you'd want it.** Say playtesters find the grey wolf too tough, and it needs 50 health, not 60. Hard-coded, you hunt for the right line in the right method, change it, and build the game again, and a new monster means new code. Data-driven, you change one number in one row, and the code that runs every fight stays exactly as it was. A new monster is a new row.

            Think of two kitchens. In one, the cook keeps every recipe in their head, so a new dish waits until they learn it. In the other, recipes are cards in a box, and any cook follows any card the same way: a new dish is a new card. The cards are data; the cooking is code.

            **Hard-coded first:**

            ```
            Console.WriteLine(Describe("wolf"));
            Console.WriteLine(Describe("rat"));

            string Describe(string monster) => monster switch
            {
                "wolf" => "Grey wolf: level 3, 60 health",
                "rat" => "Cellar rat: level 1, 40 health",
                _ => $"No monster called {monster}.",
            };
            ```

            Every monster is a case, and every number sits inside a string in the code.

            **The same, data-driven:**

            ```
            using Emberfall.Rules;

            List<MonsterRow> bestiary =
            [
                new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
            ];

            foreach (MonsterRow monster in bestiary)
            {
                Console.WriteLine($"{monster.name}: level {monster.level}, {monster.health} health");
            }

            namespace Emberfall.Rules
            {
                public class MonsterRow
                {
                    public string name = "";
                    public int level;
                    public int health;
                }
            }
            ```

            ```text
            Grey wolf: level 3, 60 health
            Cellar rat: level 1, 40 health
            ```

            **Piece by piece:**

            - MonsterRow is a row: one monster's values, as public fields, and nothing else. It lives in namespace Emberfall.Rules beside the rules, because the rules will read it.
            - The fields are public fields rather than properties because Unity's serializer saves fields, not properties (lesson 5.5.3). The Inspector and JsonUtility both use it, and this unit puts rows in both. Their names start with a small letter, as fields do in Unity's own examples. That matters later: JsonUtility spells each field's name in a file exactly as it's spelled in the code, so lesson 6.8.5's files will say name, level and health.
            - The list holds the rows, each filled by an object initializer (lesson 2.4.5).
            - One foreach treats every row the same. It never mentions a wolf or a rat, so it works for two monsters or two thousand. A third monster is one more line in the list, and the loop doesn't change.

            **The rules:**

            1. Code says how things work; data says what there is.
            2. Write code that handles any row, never one row by its name.
            3. Adding content means adding a row, not adding code.
            4. The numbers a designer will tune, such as health and levels, go in the data.
            5. The rules themselves, such as how a blow's damage is worked out, stay in code. Data-driven is about content, not everything.

            **Common mistakes:**

            - A special case by name, such as `if (monster.name == "Grey wolf")` deep in the fight code. The game looks data-driven, but rename the wolf and the special case quietly stops working. Put what makes the wolf special in its row.
            - The same content in two places: a list of rows, and a switch somewhere else that has to be kept in step with it.
            - Half and half: health in the rows but loot in a switch, so a new monster still needs new code.
            """,
        UnderTheHood = """
            **A machine and what you feed it.** In a data-driven game, the code is a machine and the content is what goes into it. The fight code doesn't know what a grey wolf is: it knows what a monster is, and the wolf is one row of numbers it's handed. That's how big games are built. Programmers write systems; designers fill in the rows. Emberfall's design keeps seven master tables, one row for each thing: WORLD (zones), PEOPLE, QUESTS, ITEMS, FOES, WORDS and PROMISES. This unit builds the road from file to game for two of them: items and monsters.

            **Where the rows live.** Rows written in code, as here, are a first step: they're in one place and the code is ready for any number of them, but changing one still means building the game again. Unit 5.7 kept content in ScriptableObject assets, filled in with the Inspector. Lesson 6.8.5 puts it in JSON files that the game reads as it starts, which a designer, or a player with a **mod**, can change without Unity at all.

            **The price.** The compiler checks that code makes sense, but not that data does. A monster with -5 health, or with no name at all, compiles happily. So data-driven games check their content as they load it, which is lesson 6.8.6.
            """,
        Examples =
        [
            new WorkedExample(
                "A switch for every monster",
                """
                Console.WriteLine(Describe("wolf"));
                Console.WriteLine(Describe("rat"));
                Console.WriteLine(Describe("boar"));

                string Describe(string monster) => monster switch
                {
                    "wolf" => "Grey wolf: level 3, 60 health",
                    "rat" => "Cellar rat: level 1, 40 health",
                    _ => $"No monster called {monster}.",
                };
                """,
                """
                This prints:

                ```text
                Grey wolf: level 3, 60 health
                Cellar rat: level 1, 40 health
                No monster called boar.
                ```

                The switch expression (lesson 1.12.2) is the bestiary, written as code. The boar isn't one of its cases, so it falls through to `_`. Adding the boar means adding a case: changing code, and building the game again. Changing the wolf's health means finding its string and editing the number inside it.

                **Try this:** make the wolf 50 health. Count how many places you had to look in: here only one, but picture 900 items spread over a dozen methods.
                """),
            new WorkedExample(
                "A table of monsters",
                """
                using Emberfall.Rules;

                List<MonsterRow> bestiary =
                [
                    new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                    new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                    new MonsterRow { name = "Tusked boar", level = 4, health = 75 },
                ];

                foreach (MonsterRow monster in bestiary)
                {
                    Console.WriteLine($"{monster.name}: level {monster.level}, {monster.health} health");
                }

                Console.WriteLine($"{bestiary.Count} monsters, {bestiary.Sum(monster => monster.health)} health in all.");

                namespace Emberfall.Rules
                {
                    public class MonsterRow
                    {
                        public string name = "";
                        public int level;
                        public int health;
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey wolf: level 3, 60 health
                Cellar rat: level 1, 40 health
                Tusked boar: level 4, 75 health
                3 monsters, 175 health in all.
                ```

                The boar is one more row, and nothing else changed. The last line asks a question of all the rows at once with LINQ's Sum (lesson 3.8.7), which the switch could never answer: data can be counted, added up and sorted, and code can't.

                **Try this:** add a fourth row, `new MonsterRow { name = "Barrow wight", level = 8, health = 90 },`. Every line updates, the count and the total too, without touching the loop.
                """),
            new WorkedExample(
                "Rows in the Inspector",
                """
                using Emberfall.Rules;
                using Sharpen.Engine;

                Bestiary bestiary = new GameObject("Bestiary").AddComponent<Bestiary>();
                bestiary.Monsters =
                [
                    new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                    new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                ];
                Application.Run();

                public class Bestiary : MonoBehaviour
                {
                    public List<MonsterRow> Monsters = new List<MonsterRow>();

                    void Start()
                    {
                        foreach (MonsterRow monster in Monsters)
                        {
                            Debug.Log($"{monster.name}: level {monster.level}, {monster.health} health");
                        }

                        Debug.Log($"{Monsters.Count} monsters in the bestiary.");
                    }
                }

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class MonsterRow
                    {
                        public string name = "";
                        public int level;
                        public int health;
                    }
                }
                """,
                """
                This logs:

                ```text
                Grey wolf: level 3, 60 health
                Cellar rat: level 1, 40 health
                2 monsters in the bestiary.
                ```

                In Unity, the Bestiary's list is filled in the Inspector, and the set-up lines stand for that, as they have since unit 5.5. `[Serializable]` (lesson 5.5.3) lets Unity save a MonsterRow, so the Inspector shows each one in the list with its three fields to fill in. The script never names a monster: a designer adds one in the Inspector, and the script logs it next time.

                **Try this:** take `[Serializable]` off. On your phone the program still runs, because the set-up lines fill the list in code, but in Unity the Inspector would show no Monsters list at all: it can only show what it can save.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                List<MonsterRow> bestiary =
                [
                    new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                    new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                    new MonsterRow { name = "Cave bear", level = 6, health = 110 },
                ];

                int strong = 0;
                foreach (MonsterRow monster in bestiary)
                {
                    if (monster.health >= 60)
                    {
                        strong++;
                    }
                }

                Console.WriteLine($"{strong} of {bestiary.Count}");

                namespace Emberfall.Rules
                {
                    public class MonsterRow
                    {
                        public string name = "";
                        public int level;
                        public int health;
                    }
                }
                """,
                "What does this print?",
                ["2 of 3", "1 of 3", "3 of 3", "2 of 2"],
                0,
                "The wolf has exactly 60, and >= counts it, and the bear has 110. The loop handles every row the same way, so the bear, added as a row, is counted with no new code."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                List<MonsterRow> bestiary =
                [
                    new MonsterRow { name = "Ash wolf", level = 3, health = 60 },
                    new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                ];

                foreach (MonsterRow monster in bestiary)
                {
                    int health = monster.health;
                    if (monster.name == "Grey wolf")
                    {
                        health += 10;
                    }

                    Console.WriteLine($"{monster.name}: {health}");
                }

                namespace Emberfall.Rules
                {
                    public class MonsterRow
                    {
                        public string name = "";
                        public int level;
                        public int health;
                    }
                }
                """,
                "A designer renamed the Grey wolf to Ash wolf. What does this print?",
                ["Ash wolf: 60, then Cellar rat: 40", "Ash wolf: 70, then Cellar rat: 40", "Grey wolf: 70, then Cellar rat: 40", "It stops with an error"],
                0,
                "The special case looks for the old name, so after the rename it never matches, and the wolf silently loses its 10 extra health. Nothing warns you. Had the extra health been part of the row, renaming couldn't have broken it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.1.e1",
                Tier = ExerciseTier.Core,
                Title = "One more row",
                Prompt = """
                    Add the tusked boar to the bestiary as a third row: name `Tusked boar`, level 4, health 75. Change nothing else, so it prints:

                    ```text
                    Grey wolf: level 3, 60 health
                    Cellar rat: level 1, 40 health
                    Tusked boar: level 4, 75 health
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                        new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                    ];

                    foreach (MonsterRow monster in bestiary)
                    {
                        Console.WriteLine($"{monster.name}: level {monster.level}, {monster.health} health");
                    }

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf: level 3, 60 health
                    Cellar rat: level 1, 40 health
                    Tusked boar: level 4, 75 health
                    """,
                MustContain = ["new MonsterRow { name = \"Tusked boar\", level = 4, health = 75 }"],
                MustNotContain = ["Console.WriteLine(\"Tusked"],
                Hint = "Copy the rat's line, below it, and change the three values. The loop needs no change at all.",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                        new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                        new MonsterRow { name = "Tusked boar", level = 4, health = 75 },
                    ];

                    foreach (MonsterRow monster in bestiary)
                    {
                        Console.WriteLine($"{monster.name}: level {monster.level}, {monster.health} health");
                    }

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Wares as rows",
                Prompt = """
                    Write a class `ItemRow` in namespace Emberfall.Rules with two public fields, `name` (starting as `""`) and `price`. Make a list of three rows, a rope for 2 gold, a torch for 1 and a lantern for 8, and print each with one foreach:

                    ```text
                    - Rope: 2 gold
                    - Torch: 1 gold
                    - Lantern: 8 gold
                    ```
                    """,
                ExpectedOutput = """
                    - Rope: 2 gold
                    - Torch: 1 gold
                    - Lantern: 8 gold
                    """,
                MustContain = ["namespace Emberfall.Rules", "public class ItemRow", "foreach (ItemRow"],
                MustNotContain = ["- Rope", "2 gold"],
                Hint = "The class has `public string name = \"\";` and `public int price;`. The loop prints `$\"- {item.name}: {item.price} gold\"`.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> wares =
                    [
                        new ItemRow { name = "Rope", price = 2 },
                        new ItemRow { name = "Torch", price = 1 },
                        new ItemRow { name = "Lantern", price = 8 },
                    ];

                    foreach (ItemRow item in wares)
                    {
                        Console.WriteLine($"- {item.name}: {item.price} gold");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public int price;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.1.e3",
                Tier = ExerciseTier.Core,
                Title = "From a switch to rows",
                Prompt = """
                    This shop is hard-coded: each ware's price is a case in a switch. Make it data-driven. Add a class `ItemRow` with public fields `name` and `price` in namespace Emberfall.Rules, put the three wares in a `List<ItemRow>`, and print them with one foreach. Take the switch out. It still prints:

                    ```text
                    Healing draught: 4 gold
                    Coil of rope: 2 gold
                    Iron sword: 12 gold
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine($"Healing draught: {Price("Healing draught")} gold");
                    Console.WriteLine($"Coil of rope: {Price("Coil of rope")} gold");
                    Console.WriteLine($"Iron sword: {Price("Iron sword")} gold");

                    int Price(string ware) => ware switch
                    {
                        "Healing draught" => 4,
                        "Coil of rope" => 2,
                        "Iron sword" => 12,
                        _ => 0,
                    };
                    """,
                ExpectedOutput = """
                    Healing draught: 4 gold
                    Coil of rope: 2 gold
                    Iron sword: 12 gold
                    """,
                MustContain = ["List<ItemRow>", "foreach (ItemRow"],
                MustNotContain = ["switch", "Price("],
                Hint = "Each case becomes a row: `new ItemRow { name = \"Healing draught\", price = 4 },`. Then one line inside the loop prints any row.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> wares =
                    [
                        new ItemRow { name = "Healing draught", price = 4 },
                        new ItemRow { name = "Coil of rope", price = 2 },
                        new ItemRow { name = "Iron sword", price = 12 },
                    ];

                    foreach (ItemRow item in wares)
                    {
                        Console.WriteLine($"{item.name}: {item.price} gold");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public int price;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.1.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the bestiary",
                Prompt = """
                    Without looking back, write `MonsterRow` in namespace Emberfall.Rules, with public fields `name`, `level` and `health`. Fill a list with the grey wolf (level 3, 60 health), the cellar rat (level 1, 40) and the tusked boar (level 4, 75), and print a heading, a line for each and how many there are:

                    ```text
                    Bestiary:
                    - Grey wolf, level 3: 60 health
                    - Cellar rat, level 1: 40 health
                    - Tusked boar, level 4: 75 health
                    3 monsters.
                    ```
                    """,
                ExpectedOutput = """
                    Bestiary:
                    - Grey wolf, level 3: 60 health
                    - Cellar rat, level 1: 40 health
                    - Tusked boar, level 4: 75 health
                    3 monsters.
                    """,
                MustContain = ["namespace Emberfall.Rules", "public class MonsterRow", "foreach (MonsterRow", ".Count"],
                MustNotContain = ["- Grey wolf", "3 monsters"],
                Hint = "Fields with initializers: `public string name = \"\";`, and plain `public int level;`. The last line uses the list's Count.",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                        new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                        new MonsterRow { name = "Tusked boar", level = 4, health = 75 },
                    ];

                    Console.WriteLine("Bestiary:");
                    foreach (MonsterRow monster in bestiary)
                    {
                        Console.WriteLine($"- {monster.name}, level {monster.level}: {monster.health} health");
                    }

                    Console.WriteLine($"{bestiary.Count} monsters.");

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Questions about the data",
                Prompt = """
                    Data can be asked questions that code can't. Write `MonsterRow` (name, level, health) in namespace Emberfall.Rules and the three monsters of exercise 4. Then, with LINQ, print the total health (Sum), the toughest monster (OrderByDescending by health, then First), and the names of those of level 3 or more (Where, Select and string.Join):

                    ```text
                    3 monsters, 175 health in all.
                    Toughest: Tusked boar, 75 health.
                    Level 3 or more: Grey wolf, Tusked boar
                    ```
                    """,
                ExpectedOutput = """
                    3 monsters, 175 health in all.
                    Toughest: Tusked boar, 75 health.
                    Level 3 or more: Grey wolf, Tusked boar
                    """,
                MustContain = ["namespace Emberfall.Rules", ".Sum(", ".OrderByDescending(", ".Where(", "string.Join("],
                MustNotContain = ["175", "Toughest: Tusked"],
                Hint = "`bestiary.OrderByDescending(monster => monster.health).First()` is the toughest. For the names: `string.Join(\", \", bestiary.Where(...).Select(monster => monster.name))`.",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                        new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                        new MonsterRow { name = "Tusked boar", level = 4, health = 75 },
                    ];

                    Console.WriteLine($"{bestiary.Count} monsters, {bestiary.Sum(monster => monster.health)} health in all.");
                    MonsterRow toughest = bestiary.OrderByDescending(monster => monster.health).First();
                    Console.WriteLine($"Toughest: {toughest.name}, {toughest.health} health.");
                    IEnumerable<string> seasoned = bestiary.Where(monster => monster.level >= 3).Select(monster => monster.name);
                    Console.WriteLine($"Level 3 or more: {string.Join(", ", seasoned)}");

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "No special cases",
                Prompt = """
                    Two monsters have a tell, a line that warns the player, but the tells are special cases by name inside the loop. Rename a monster and its tell is lost. Move each tell into its row: give MonsterRow a public field `tell`, starting as `""`, fill it for the wolf and the boar, and print a monster's tell under it, indented two spaces, whenever it has one. Take out the checks on names. It still prints:

                    ```text
                    Grey wolf: level 3, 60 health
                      It circles, growling.
                    Cellar rat: level 1, 40 health
                    Tusked boar: level 4, 75 health
                      It lowers its tusks and charges!
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                        new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                        new MonsterRow { name = "Tusked boar", level = 4, health = 75 },
                    ];

                    foreach (MonsterRow monster in bestiary)
                    {
                        Console.WriteLine($"{monster.name}: level {monster.level}, {monster.health} health");
                        if (monster.name == "Grey wolf")
                        {
                            Console.WriteLine("  It circles, growling.");
                        }

                        if (monster.name == "Tusked boar")
                        {
                            Console.WriteLine("  It lowers its tusks and charges!");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf: level 3, 60 health
                      It circles, growling.
                    Cellar rat: level 1, 40 health
                    Tusked boar: level 4, 75 health
                      It lowers its tusks and charges!
                    """,
                MustContain = ["public string tell = \"\";", "monster.tell"],
                MustNotContain = ["monster.name == "],
                Hint = "The rat has no tell, so its field stays `\"\"`. Inside the loop, `if (monster.tell != \"\")` prints `$\"  {monster.tell}\"`.",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", level = 3, health = 60, tell = "It circles, growling." },
                        new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                        new MonsterRow { name = "Tusked boar", level = 4, health = 75, tell = "It lowers its tusks and charges!" },
                    ];

                    foreach (MonsterRow monster in bestiary)
                    {
                        Console.WriteLine($"{monster.name}: level {monster.level}, {monster.health} health");
                        if (monster.tell != "")
                        {
                            Console.WriteLine($"  {monster.tell}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                            public string tell = "";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A shop the Inspector fills",
                Prompt = """
                    Write a script `Shop` with a public `List<ItemRow> Wares`, starting as an empty list. Its Start logs each ware, then how many there are. `ItemRow`, in namespace Emberfall.Rules, has `[Serializable]` so Unity's Inspector could show it, and public fields `name` and `price`. Set-up lines stand for the Inspector: they make a game object called `Shop` with the script and fill Wares with a rope (2), a torch (1) and a lantern (8). It logs:

                    ```text
                    Rope: 2 gold
                    Torch: 1 gold
                    Lantern: 8 gold
                    The shop has 3 wares.
                    ```
                    """,
                ExpectedOutput = """
                    Rope: 2 gold
                    Torch: 1 gold
                    Lantern: 8 gold
                    The shop has 3 wares.
                    """,
                MustContain = ["using Sharpen.Engine;", "[Serializable]", "public List<ItemRow> Wares", "Debug.Log(", "Application.Run();"],
                MustNotContain = ["Rope: 2", "3 wares"],
                Hint = "Copy the shape of the lesson's Bestiary script: a public list field, and a Start that loops over it. The set-up lines assign the list with `shop.Wares = [ ... ];`.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    Shop shop = new GameObject("Shop").AddComponent<Shop>();
                    shop.Wares =
                    [
                        new ItemRow { name = "Rope", price = 2 },
                        new ItemRow { name = "Torch", price = 1 },
                        new ItemRow { name = "Lantern", price = 8 },
                    ];
                    Application.Run();

                    public class Shop : MonoBehaviour
                    {
                        public List<ItemRow> Wares = new List<ItemRow>();

                        void Start()
                        {
                            foreach (ItemRow ware in Wares)
                            {
                                Debug.Log($"{ware.name}: {ware.price} gold");
                            }

                            Debug.Log($"The shop has {Wares.Count} wares.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string name = "";
                            public int price;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Who's in the room",
                Prompt = """
                    A room lists the monsters in it by name, and the bestiary holds their rows. Write `MonsterRow` (name, level, health) in namespace Emberfall.Rules and the bestiary of exercise 4. The room is `string[] spawns = ["Cellar rat", "Cellar rat", "Grey wolf", "Cave bear"];`. For each name, find its row with FirstOrDefault and print it, or print that there's no such monster. Then print the health of every monster found, added up:

                    ```text
                    Cellar rat: level 1, 40 health
                    Cellar rat: level 1, 40 health
                    Grey wolf: level 3, 60 health
                    No monster called Cave bear.
                    Health in the room: 140
                    ```
                    """,
                ExpectedOutput = """
                    Cellar rat: level 1, 40 health
                    Cellar rat: level 1, 40 health
                    Grey wolf: level 3, 60 health
                    No monster called Cave bear.
                    Health in the room: 140
                    """,
                MustContain = ["namespace Emberfall.Rules", ".FirstOrDefault(", "foreach (string"],
                MustNotContain = ["140", "\"Cellar rat: level"],
                Hint = "FirstOrDefault gives back null when nothing matches, so keep its answer in a `MonsterRow?` and check for null before using it. Add each found monster's health to a running total.",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                        new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                        new MonsterRow { name = "Tusked boar", level = 4, health = 75 },
                    ];
                    string[] spawns = ["Cellar rat", "Cellar rat", "Grey wolf", "Cave bear"];

                    int total = 0;
                    foreach (string name in spawns)
                    {
                        MonsterRow? monster = bestiary.FirstOrDefault(row => row.name == name);
                        if (monster == null)
                        {
                            Console.WriteLine($"No monster called {name}.");
                            continue;
                        }

                        Console.WriteLine($"{monster.name}: level {monster.level}, {monster.health} health");
                        total += monster.health;
                    }

                    Console.WriteLine($"Health in the room: {total}");

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.1.pc1",
                Title = "A bestiary the Inspector fills",
                Steps = """
                    1. Open Practice from Unity Hub. In Assets/Scenes, make a new scene called Content, and open it. This unit's lessons practise there.
                    2. Click Assets/Scripts/Rules, choose Assets > Create > Scripting > MonoBehaviour Script, and name it MonsterRow. Replace everything in it with the first file below. It's a row, not a script.
                    3. Click Assets/Scripts/Game, make a MonoBehaviour Script called Bestiary, and replace everything in it with the second file. Save both, switch to Unity, and check the Console window has no red errors.
                    4. Choose GameObject > Create Empty, rename it Bestiary, and add the Bestiary script to it.
                    5. In the Inspector, find Monsters and click its + twice. Open Element 0 and type Grey wolf, 3 and 60 into Name, Level and Health; open Element 1 and type Cellar rat, 1 and 40. Save the scene.
                    6. Make sure Clear on Play is on in the Console window. Press Play, read the Console window, and stop.
                    7. Click + once more, fill the new element with Tusked boar, 4 and 75, save the scene, and press Play again. Stop.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class Bestiary : MonoBehaviour
                    {
                        [SerializeField] private List<MonsterRow> _monsters = new List<MonsterRow>();

                        void Start()
                        {
                            foreach (MonsterRow monster in _monsters)
                            {
                                Debug.Log($"{monster.name}: level {monster.level}, {monster.health} health");
                            }

                            Debug.Log($"{_monsters.Count} monsters in the bestiary.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Inspector shows the Bestiary script with a Monsters list, and each element opens to show Name, Level and Health. The first Play logs `Grey wolf: level 3, 60 health`, `Cellar rat: level 1, 40 health` and `2 monsters in the bestiary.`. The second adds `Tusked boar: level 4, 75 health` before `3 monsters in the bestiary.`, and you didn't change a line of code to get it.
                    """,
                Troubleshooting = """
                    - There's no Monsters list in the Inspector: MonsterRow is missing `[Serializable]`, or `_monsters` is missing `[SerializeField]`. Unity only shows what it can save.
                    - `The type or namespace name 'MonsterRow' could not be found`, **CS0246**: MonsterRow.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - Only `0 monsters in the bestiary.`: the rows were typed while playing, and Unity puts everything back when you stop. Fill them in Edit mode, and save the scene.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.1.d1",
                Prompt = """
                    The bestiary has three rows, but the program prints the grey wolf three times:

                    ```text
                    Grey wolf: level 3, 60 health
                    Grey wolf: level 3, 60 health
                    Grey wolf: level 3, 60 health
                    ```

                    Fix it so each row prints its own monster:

                    ```text
                    Grey wolf: level 3, 60 health
                    Cellar rat: level 1, 40 health
                    Tusked boar: level 4, 75 health
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                        new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                        new MonsterRow { name = "Tusked boar", level = 4, health = 75 },
                    ];

                    foreach (MonsterRow monster in bestiary)
                    {
                        Console.WriteLine($"{bestiary[0].name}: level {bestiary[0].level}, {bestiary[0].health} health");
                    }

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf: level 3, 60 health
                    Cellar rat: level 1, 40 health
                    Tusked boar: level 4, 75 health
                    """,
                Hint = "The loop hands you each row in turn, under a name of its own. Which row does the line inside it print?",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", level = 3, health = 60 },
                        new MonsterRow { name = "Cellar rat", level = 1, health = 40 },
                        new MonsterRow { name = "Tusked boar", level = 4, health = 75 },
                    ];

                    foreach (MonsterRow monster in bestiary)
                    {
                        Console.WriteLine($"{monster.name}: level {monster.level}, {monster.health} health");
                    }

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does hard-coded mean?",
                null,
                ["Written into the code itself, so changing it means changing code", "Kept in a file the game reads", "Hard to understand", "Locked so no one can change it"],
                0,
                "Hard-coded content, such as a wolf's health in a switch, is part of the code. Changing it means editing code and building the game again."),
            new QuizQuestion(
                "In a data-driven game, what does adding a new monster take?",
                null,
                ["A new row of data, with no new code", "A new case in a switch", "A new class for the monster", "A new script on every scene"],
                0,
                "The code handles any row the same way, so a new monster is just a new row for it to read."),
            new QuizQuestion(
                "Which of these belongs in the data rather than the code?",
                null,
                ["The cave bear's health", "How armour reduces a blow's damage", "The loop that lists the bestiary", "How the turn loop decides whose turn it is"],
                0,
                "Content, the numbers a designer tunes, goes in the data. The rules that use it, such as how damage works, stay in code."),
            new QuizQuestion(
                "Why are a row's values public fields rather than properties?",
                null,
                ["Unity's serializer saves fields, not properties, and the Inspector and JsonUtility both use it", "Properties are slower", "Fields can't be changed", "C# doesn't allow properties in a class in a namespace"],
                0,
                "Unity saves, shows and reads public and [SerializeField] fields, not properties, so rows that go in the Inspector or in files keep their values in fields."),
            new QuizQuestion(
                "A fight's code says `if (monster.name == \"Grey wolf\") health += 10;`. What goes wrong when the wolf is renamed?",
                null,
                ["The special case silently stops matching, and nothing warns you", "The compiler stops with an error", "The game crashes when the wolf appears", "Nothing: names can't change"],
                0,
                "The check compares text, so a new name never matches. Put what makes the wolf special in its row instead."),
        ],
        RecapCards =
        [
            new RecapCard("6.8.1.c1", "What's the difference between hard-coded and data-driven?", "Hard-coded content is written into the code, so changing it means changing code. Data-driven content lives in data the code reads, so changing it means changing a row."),
            new RecapCard("6.8.1.c2", "What does code do in a data-driven game, and what does data do?", "Code says how things work and handles any row the same way; data says what there is."),
            new RecapCard("6.8.1.c3", "What's wrong with `if (monster.name == \"Grey wolf\")` in fight code?", "It's a special case by name: renaming the wolf quietly breaks it. Put what makes the wolf special in its row."),
            new RecapCard("6.8.1.c4", "Why does a row class have [Serializable] and public fields?", "So Unity's serializer can save it: the Inspector can show it, and JsonUtility can read and write it."),
        ],
    };

    private static LessonContent ATemplateForEveryKindOfContent() => new()
    {
        LessonId = "6.8.2",
        Concept = """
            Lesson 6.8.1 gave each monster a row. Rows are only useful if every monster's row has the same parts, in the same places, meaning the same things: then one loop, one screen and one fight can read any of them.

            A **content template** is the fields every piece of one kind of content must have, such as every monster's name, family, level and health. In C#, it's the row class: MonsterRow is the template for monsters, and each monster is one row filled in from it.

            **Why you'd want it.** The fight reads every monster's health, the bestiary screen reads its family, and the encounter text reads its tell. If one monster had no family, the bestiary would need a special case, and a special case is where bugs live. Emberfall's design has a template for each kind of thing. Every zone has a name and an epithet (a short title after its name), a level band, a one-line fantasy, a palette of colours, smells and sounds, and a central conflict. Every enemy has a sheet with its family, what it looks, sounds and smells like, a tell in the same words every time, and loot that makes sense.

            Think of a form at a library desk. Everyone who joins fills in the same boxes: name, address, date of birth. The librarian knows where to look on any form, and an empty box stands out at once.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            MonsterRow wolf = new MonsterRow { name = "Grey wolf", family = "wolf", level = 3, health = 60, tell = "It circles, growling." };
            MonsterRow rat = new MonsterRow { name = "Cellar rat", family = "rat", level = 1, health = 40 };
            Console.WriteLine(Sheets.Describe(wolf));
            Console.WriteLine(Sheets.Describe(rat));

            namespace Emberfall.Rules
            {
                public class MonsterRow
                {
                    public string name = "";
                    public string family = "";
                    public int level;
                    public int health;
                    public string tell = "";
                }

                public static class Sheets
                {
                    public static string Describe(MonsterRow monster) =>
                        $"{monster.name} ({monster.family}), level {monster.level}, {monster.health} health. Tell: \"{monster.tell}\"";
                }
            }
            ```

            ```text
            Grey wolf (wolf), level 3, 60 health. Tell: "It circles, growling."
            Cellar rat (rat), level 1, 40 health. Tell: ""
            ```

            **Piece by piece:**

            - MonsterRow is the template: five fields, the same for every monster. Each has a starting value that means "not filled in": `""` for text, 0 for numbers.
            - The rat has no tell, but it still has the field. It's left at `""`, and the sheet shows that plainly rather than leaving the line out.
            - Sheets is a static class beside the template, in the rules. The row only holds data; what's done with it lives in code that works for every row.

            **Choices as words.** Some fields take one of a fixed set of values: an item's rarity is common, uncommon, rare, epic or legendary. In code, an enum (lesson 1.16.1) looks right. But JsonUtility writes an enum as its number (lesson 6.4.7), so a file would say `"rarity": 2`, which tells a designer or a modder nothing, and changes meaning if anyone reorders the enum. Content that goes into files keeps choices as words, `"rarity": "rare"`, and the template's list of allowed words is part of the template.

            **The rules:**

            1. One template, one row class, for each kind of content: items, monsters, zones.
            2. Every row has every field. A value that doesn't apply is left at its starting value, not missing.
            3. Each field means one thing, in one unit: `level` is a level from 1 to 60, `health` is hit points.
            4. A field with fixed choices holds a word from the template's list, never a number.
            5. Starting values say "not filled in": `""` and 0. Lesson 6.8.6 checks rows for them.
            6. Rows hold data only. Code that uses them lives in the rules beside them.

            **Common mistakes:**

            - One template for everything: a ContentRow with a health field that items ignore and a slot field that monsters ignore. Every reader has to guess which fields count. Give each kind its own.
            - An enum for a choice that goes into a file. The file holds a number, and a reordered enum quietly changes every row.
            - A field that means two things, such as `power` holding a sword's damage but a coat's armour.
            - A property where a field belongs, such as `public string name { get; set; }`. The Inspector and JsonUtility skip properties, so the value never reaches a file.
            """,
        UnderTheHood = """
            **Templates and spreadsheets.** Designers often keep content in a spreadsheet: one column for each field, one row for each thing. The template is the row of column headings. A JSON file holding the same rows is that table written out as text, which is what lesson 6.8.5 reads.

            **Why starting values matter.** Unity's docs say JsonUtility.FromJson makes a new row with its parameterless constructor, so the field initializers run, then fills in only the fields the JSON mentions. A row in a file with no `"tell"` gets `""`, the starting value, not null. That's why every text field starts at `""`: a missing value is something you can see and check, and on your phone, with nullable reference types on, C# has nothing to warn about.

            **What Unity can save.** A template that goes into the Inspector or a file keeps to what Unity's serializer saves (lesson 5.5.3): public fields of numbers, text, bools and enums, other [Serializable] classes, and arrays or Lists of them. Never a property.

            **Rows without rules.** A row could hold methods, but a template that only holds data can be filled in by anyone, by hand, by a tool or from a file, and the rules that read it can be tested with rows made in code. That split, data in rows and rules in static classes beside them, carries through this unit.
            """,
        Examples =
        [
            new WorkedExample(
                "Every monster on the same sheet",
                """
                using Emberfall.Rules;

                List<MonsterRow> bestiary =
                [
                    new MonsterRow { name = "Grey wolf", family = "wolf", level = 3, health = 60, tell = "It circles, growling." },
                    new MonsterRow { name = "Cellar rat", family = "rat", level = 1, health = 40 },
                    new MonsterRow { name = "Tusked boar", family = "boar", level = 4, health = 75, tell = "It lowers its tusks and paws the ground." },
                ];

                foreach (MonsterRow monster in bestiary)
                {
                    Console.WriteLine(Sheets.Describe(monster));
                }

                namespace Emberfall.Rules
                {
                    public class MonsterRow
                    {
                        public string name = "";
                        public string family = "";
                        public int level;
                        public int health;
                        public string tell = "";
                    }

                    public static class Sheets
                    {
                        public static string Describe(MonsterRow monster) =>
                            $"{monster.name} ({monster.family}), level {monster.level}, {monster.health} health. Tell: \"{monster.tell}\"";
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey wolf (wolf), level 3, 60 health. Tell: "It circles, growling."
                Cellar rat (rat), level 1, 40 health. Tell: ""
                Tusked boar (boar), level 4, 75 health. Tell: "It lowers its tusks and paws the ground."
                ```

                Three monsters, one template, one Describe. The `\"` in Describe puts quote marks around the tell (lesson 1.9.9), so an empty one shows as `""` instead of vanishing.

                **Try this:** make a row with only a name, `new MonsterRow { name = "Cave bear" }`. Its sheet says `(), level 0, 0 health`: every blank is visible, which is just what you want from a template.
                """),
            new WorkedExample(
                "Words, not numbers",
                """
                using Sharpen.Engine;

                CharmWithEnum first = new CharmWithEnum { name = "Fang charm", rarity = Rarity.Rare, level = 4 };
                CharmWithWord second = new CharmWithWord { name = "Fang charm", rarity = "rare", level = 4 };
                Debug.Log(JsonUtility.ToJson(first));
                Debug.Log(JsonUtility.ToJson(second));

                public enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }

                [Serializable]
                public class CharmWithEnum
                {
                    public string name = "";
                    public Rarity rarity;
                    public int level;
                }

                [Serializable]
                public class CharmWithWord
                {
                    public string name = "";
                    public string rarity = "";
                    public int level;
                }
                """,
                """
                This logs:

                ```text
                {"name":"Fang charm","rarity":2,"level":4}
                {"name":"Fang charm","rarity":"rare","level":4}
                ```

                JsonUtility (lesson 5.7.6) writes each field under its own name, in the order they're written in the class. The enum comes out as 2, its place in the list counting from 0. A modder reading the first line has to know the enum by heart; the second says what it means. And if someone later put Shoddy at the top of the enum, every 2 in every file would quietly mean uncommon.

                **Try this:** add `Shoddy,` before `Common` in the enum and run it again. The same rare charm now comes out as 3, and every file written before the change still says 2, which now reads back as Uncommon. The word row says rare either way.
                """),
            new WorkedExample(
                "The zone template",
                """
                using Emberfall.Rules;

                List<ZoneRow> zones =
                [
                    new ZoneRow { name = "The Hollow Wood", epithet = "where the birds go quiet", minLevel = 1, maxLevel = 5, fantasy = "A forest that remembers who cut it." },
                    new ZoneRow { name = "Saltmarsh Reach", epithet = "the drowned road", minLevel = 5, maxLevel = 10, fantasy = "Smugglers, eels and the tide's own bell." },
                ];

                foreach (ZoneRow zone in zones)
                {
                    Console.WriteLine($"{zone.name}, {zone.epithet}");
                    Console.WriteLine($"  Levels {zone.minLevel} to {zone.maxLevel}. {zone.fantasy}");
                }

                namespace Emberfall.Rules
                {
                    public class ZoneRow
                    {
                        public string name = "";
                        public string epithet = "";
                        public int minLevel;
                        public int maxLevel;
                        public string fantasy = "";
                    }
                }
                """,
                """
                This prints:

                ```text
                The Hollow Wood, where the birds go quiet
                  Levels 1 to 5. A forest that remembers who cut it.
                Saltmarsh Reach, the drowned road
                  Levels 5 to 10. Smugglers, eels and the tide's own bell.
                ```

                A zone is a different kind of content, so it gets its own template: the first fields of the design's zone template. The level band is two fields, `minLevel` and `maxLevel`, each one number with one meaning, rather than one string like `"1-5"` that code would have to pull apart.

                **Try this:** add a third zone. The loop prints it with no change, because the template says exactly what every zone has.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                MonsterRow bear = new MonsterRow { name = "Cave bear", level = 6 };
                Console.WriteLine($"{bear.name}: {bear.health} health, family \"{bear.family}\"");

                namespace Emberfall.Rules
                {
                    public class MonsterRow
                    {
                        public string name = "";
                        public string family = "";
                        public int level;
                        public int health;
                    }
                }
                """,
                "What does this print?",
                ["Cave bear: 0 health, family \"\"", "Cave bear: null health, family \"null\"", "It stops with a NullReferenceException", "It doesn't compile: health was never set"],
                0,
                "Fields left out of an object initializer keep their starting values: 0 for an int, and \"\" for the family, because its initializer says so. A template's starting values make blanks visible."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Debug.Log(JsonUtility.ToJson(new Charm { name = "Fang charm", level = 4 }));

                [Serializable]
                public class Charm
                {
                    public string name { get; set; } = "";
                    public int level;
                }
                """,
                "What does this log?",
                ["{\"level\":4}", "{\"name\":\"Fang charm\",\"level\":4}", "{}", "{\"name\":\"\",\"level\":4}"],
                0,
                "name is a property, not a field, and JsonUtility only writes fields, as the Inspector only shows them. The name never reaches the file."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A family for every monster",
                Prompt = """
                    The template has no family yet. Add a public field `family` to MonsterRow, starting as `""`, fill it in for both monsters (`wolf` and `rat`), and show it in Describe after the name, in brackets:

                    ```text
                    Grey wolf (wolf), level 3, 60 health
                    Cellar rat (rat), level 1, 40 health
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    MonsterRow wolf = new MonsterRow { name = "Grey wolf", level = 3, health = 60 };
                    MonsterRow rat = new MonsterRow { name = "Cellar rat", level = 1, health = 40 };
                    Console.WriteLine(Sheets.Describe(wolf));
                    Console.WriteLine(Sheets.Describe(rat));

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public int level;
                            public int health;
                        }

                        public static class Sheets
                        {
                            public static string Describe(MonsterRow monster) =>
                                $"{monster.name}, level {monster.level}, {monster.health} health";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Grey wolf (wolf), level 3, 60 health
                    Cellar rat (rat), level 1, 40 health
                    """,
                MustContain = ["public string family = \"\";", "family = \"wolf\"", "family = \"rat\"", "monster.family"],
                Hint = "Three changes: the field in the template, the value in each row's initializer, and `({monster.family})` in Describe.",
                Solution = """
                    using Emberfall.Rules;

                    MonsterRow wolf = new MonsterRow { name = "Grey wolf", family = "wolf", level = 3, health = 60 };
                    MonsterRow rat = new MonsterRow { name = "Cellar rat", family = "rat", level = 1, health = 40 };
                    Console.WriteLine(Sheets.Describe(wolf));
                    Console.WriteLine(Sheets.Describe(rat));

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                        }

                        public static class Sheets
                        {
                            public static string Describe(MonsterRow monster) =>
                                $"{monster.name} ({monster.family}), level {monster.level}, {monster.health} health";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The item template",
                Prompt = """
                    Write the item template: a class `ItemRow` in namespace Emberfall.Rules with public fields `name`, `slot` and `rarity`, each starting as `""`, and `level`. Make three items and print each with one foreach:

                    ```text
                    Iron sword: a common weapon, level 5
                    Leather coat: an uncommon chest, level 6
                    Fang charm: a rare trinket, level 4
                    ```

                    The word before the rarity is `an` for uncommon and `a` for the rest.
                    """,
                ExpectedOutput = """
                    Iron sword: a common weapon, level 5
                    Leather coat: an uncommon chest, level 6
                    Fang charm: a rare trinket, level 4
                    """,
                MustContain = ["namespace Emberfall.Rules", "public class ItemRow", "public string rarity = \"\";", "foreach (ItemRow"],
                MustNotContain = ["a common weapon", "an uncommon chest"],
                Hint = "Work out the little word first: `string article = item.rarity == \"uncommon\" ? \"an\" : \"a\";`.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { name = "Iron sword", slot = "weapon", rarity = "common", level = 5 },
                        new ItemRow { name = "Leather coat", slot = "chest", rarity = "uncommon", level = 6 },
                        new ItemRow { name = "Fang charm", slot = "trinket", rarity = "rare", level = 4 },
                    ];

                    foreach (ItemRow item in items)
                    {
                        string article = item.rarity == "uncommon" ? "an" : "a";
                        Console.WriteLine($"{item.name}: {article} {item.rarity} {item.slot}, level {item.level}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Zones on one template",
                Prompt = """
                    Write `ZoneRow` in namespace Emberfall.Rules with public fields `name` and `epithet` (each starting as `""`), `minLevel` and `maxLevel`. Make two zones, the Hollow Wood (where the birds go quiet, levels 1 to 5) and Saltmarsh Reach (the drowned road, levels 5 to 10), and print each on one line:

                    ```text
                    The Hollow Wood, where the birds go quiet: levels 1 to 5
                    Saltmarsh Reach, the drowned road: levels 5 to 10
                    ```
                    """,
                ExpectedOutput = """
                    The Hollow Wood, where the birds go quiet: levels 1 to 5
                    Saltmarsh Reach, the drowned road: levels 5 to 10
                    """,
                MustContain = ["namespace Emberfall.Rules", "public class ZoneRow", "public int minLevel;", "public int maxLevel;", "foreach (ZoneRow"],
                MustNotContain = ["levels 1 to 5", "1-5"],
                Hint = "The band is two int fields, not one string. Print `$\"{zone.name}, {zone.epithet}: levels {zone.minLevel} to {zone.maxLevel}\"`.",
                Solution = """
                    using Emberfall.Rules;

                    List<ZoneRow> zones =
                    [
                        new ZoneRow { name = "The Hollow Wood", epithet = "where the birds go quiet", minLevel = 1, maxLevel = 5 },
                        new ZoneRow { name = "Saltmarsh Reach", epithet = "the drowned road", minLevel = 5, maxLevel = 10 },
                    ];

                    foreach (ZoneRow zone in zones)
                    {
                        Console.WriteLine($"{zone.name}, {zone.epithet}: levels {zone.minLevel} to {zone.maxLevel}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ZoneRow
                        {
                            public string name = "";
                            public string epithet = "";
                            public int minLevel;
                            public int maxLevel;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.2.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the monster template",
                Prompt = """
                    Without looking back, write the monster template, `MonsterRow`, with public fields `name`, `family`, `level`, `health` and `tell`, and a static class `Sheets` whose `Describe(MonsterRow monster)` gives back a monster's sheet, both in namespace Emberfall.Rules. Describe the grey wolf (wolf, level 3, 60 health, tell `It circles, growling.`) and the cellar rat (rat, level 1, 40 health, no tell):

                    ```text
                    Grey wolf (wolf), level 3, 60 health. Tell: "It circles, growling."
                    Cellar rat (rat), level 1, 40 health. Tell: ""
                    ```
                    """,
                ExpectedOutput = """
                    Grey wolf (wolf), level 3, 60 health. Tell: "It circles, growling."
                    Cellar rat (rat), level 1, 40 health. Tell: ""
                    """,
                MustContain = ["namespace Emberfall.Rules", "public class MonsterRow", "public static class Sheets", "Sheets.Describe("],
                MustNotContain = ["Grey wolf (wolf)", "Tell: \\\"It"],
                Hint = "Every text field starts at `\"\"`, so the rat's tell needs no value at all. Inside Describe, `\\\"` writes a quote mark.",
                Solution = """
                    using Emberfall.Rules;

                    MonsterRow wolf = new MonsterRow { name = "Grey wolf", family = "wolf", level = 3, health = 60, tell = "It circles, growling." };
                    MonsterRow rat = new MonsterRow { name = "Cellar rat", family = "rat", level = 1, health = 40 };
                    Console.WriteLine(Sheets.Describe(wolf));
                    Console.WriteLine(Sheets.Describe(rat));

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                        }

                        public static class Sheets
                        {
                            public static string Describe(MonsterRow monster) =>
                                $"{monster.name} ({monster.family}), level {monster.level}, {monster.health} health. Tell: \"{monster.tell}\"";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A word, not a number",
                Prompt = """
                    This item's rarity is an enum, so its JSON says `2`. Make the template keep the rarity as a word: change the field to a string starting as `""`, set it to `"rare"`, and take out the enum. It then logs:

                    ```text
                    {"name":"Fang charm","rarity":"rare","level":4}
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    ItemRow charm = new ItemRow { name = "Fang charm", rarity = Rarity.Rare, level = 4 };
                    Debug.Log(JsonUtility.ToJson(charm));

                    namespace Emberfall.Rules
                    {
                        public enum Rarity
                        {
                            Common,
                            Uncommon,
                            Rare,
                            Epic,
                            Legendary,
                        }

                        [Serializable]
                        public class ItemRow
                        {
                            public string name = "";
                            public Rarity rarity;
                            public int level;
                        }
                    }
                    """,
                ExpectedOutput = "{\"name\":\"Fang charm\",\"rarity\":\"rare\",\"level\":4}",
                MustContain = ["public string rarity = \"\";", "rarity = \"rare\"", "JsonUtility.ToJson(charm)"],
                MustNotContain = ["enum", "Rarity.", "Debug.Log(\"{"],
                Hint = "The field's type changes from Rarity to string, the initializer gives it `\"\"`, and the row sets it to the word. With nothing using it, the enum can go.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    ItemRow charm = new ItemRow { name = "Fang charm", rarity = "rare", level = 4 };
                    Debug.Log(JsonUtility.ToJson(charm));

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string name = "";
                            public string rarity = "";
                            public int level;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two kinds, two templates",
                Prompt = """
                    Write two templates in namespace Emberfall.Rules: `ItemRow` with `name`, `slot` and `level`, and `MonsterRow` with `name`, `family` and `level`. Make a list of two items and a list of two monsters, and print each kind under its own heading:

                    ```text
                    Items:
                    - Iron sword (weapon), level 5
                    - Leather coat (chest), level 6
                    Monsters:
                    - Grey wolf (wolf), level 3
                    - Cellar rat (rat), level 1
                    ```
                    """,
                ExpectedOutput = """
                    Items:
                    - Iron sword (weapon), level 5
                    - Leather coat (chest), level 6
                    Monsters:
                    - Grey wolf (wolf), level 3
                    - Cellar rat (rat), level 1
                    """,
                MustContain = ["public class ItemRow", "public class MonsterRow", "foreach (ItemRow", "foreach (MonsterRow"],
                MustNotContain = ["- Iron sword", "(weapon)", "public string kind"],
                Hint = "Each kind has its own class with only the fields that kind needs: no slot on a monster, no family on an item.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { name = "Iron sword", slot = "weapon", level = 5 },
                        new ItemRow { name = "Leather coat", slot = "chest", level = 6 },
                    ];
                    List<MonsterRow> monsters =
                    [
                        new MonsterRow { name = "Grey wolf", family = "wolf", level = 3 },
                        new MonsterRow { name = "Cellar rat", family = "rat", level = 1 },
                    ];

                    Console.WriteLine("Items:");
                    foreach (ItemRow item in items)
                    {
                        Console.WriteLine($"- {item.name} ({item.slot}), level {item.level}");
                    }

                    Console.WriteLine("Monsters:");
                    foreach (MonsterRow monster in monsters)
                    {
                        Console.WriteLine($"- {monster.name} ({monster.family}), level {monster.level}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public int level;
                        }

                        public class MonsterRow
                        {
                            public string name = "";
                            public string family = "";
                            public int level;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The template is the file's shape",
                Prompt = """
                    Write `ItemRow` in namespace Emberfall.Rules with `[Serializable]` and public fields `name`, `slot` and `rarity` (each starting as `""`) and `level`. Make the iron sword (weapon, common, level 5), log its JSON with JsonUtility.ToJson, read that JSON back into a new row with JsonUtility.FromJson, and log the new row's name and level:

                    ```text
                    {"name":"Iron sword","slot":"weapon","rarity":"common","level":5}
                    Read back: Iron sword, level 5
                    ```
                    """,
                ExpectedOutput = """
                    {"name":"Iron sword","slot":"weapon","rarity":"common","level":5}
                    Read back: Iron sword, level 5
                    """,
                MustContain = ["using Sharpen.Engine;", "[Serializable]", "JsonUtility.ToJson(", "JsonUtility.FromJson<ItemRow>("],
                MustNotContain = ["{\\\"name\\\"", "Read back: Iron"],
                Hint = "Keep ToJson's answer in a string, log it, and hand the same string to `JsonUtility.FromJson<ItemRow>(json)`.",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    ItemRow sword = new ItemRow { name = "Iron sword", slot = "weapon", rarity = "common", level = 5 };
                    string json = JsonUtility.ToJson(sword);
                    Debug.Log(json);

                    ItemRow copy = JsonUtility.FromJson<ItemRow>(json);
                    Debug.Log($"Read back: {copy.name}, level {copy.level}");

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Blanks on the form",
                Prompt = """
                    A template makes blanks easy to find. Write `MonsterRow` (name, family, level, health, tell) and a static class `Sheets` in namespace Emberfall.Rules, with `Blanks(MonsterRow monster)` giving back a `List<string>` of the fields still at their starting values, in the template's order: `family` and `tell` when they're `""`, `level` and `health` when they're 0. For each monster, print `complete` or what's blank:

                    ```text
                    Grey wolf: complete
                    Cave bear: blank family, health
                    Marsh lurker: blank level, tell
                    ```

                    The grey wolf is wolf, level 3, 60 health, with the tell `It circles, growling.`; the cave bear is level 6 with the tell `It rears up, roaring.`; the marsh lurker is family lurker, 70 health.
                    """,
                ExpectedOutput = """
                    Grey wolf: complete
                    Cave bear: blank family, health
                    Marsh lurker: blank level, tell
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class Sheets", "Sheets.Blanks(", "List<string>"],
                MustNotContain = ["blank family, health", "\"Grey wolf: complete\""],
                Hint = "In Blanks, check each field in order and add its name to the list when it's at its starting value. Back in the loop, `blanks.Count == 0` means complete; otherwise `string.Join(\", \", blanks)`.",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { name = "Grey wolf", family = "wolf", level = 3, health = 60, tell = "It circles, growling." },
                        new MonsterRow { name = "Cave bear", level = 6, tell = "It rears up, roaring." },
                        new MonsterRow { name = "Marsh lurker", family = "lurker", health = 70 },
                    ];

                    foreach (MonsterRow monster in bestiary)
                    {
                        List<string> blanks = Sheets.Blanks(monster);
                        string state = blanks.Count == 0 ? "complete" : $"blank {string.Join(", ", blanks)}";
                        Console.WriteLine($"{monster.name}: {state}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                        }

                        public static class Sheets
                        {
                            public static List<string> Blanks(MonsterRow monster)
                            {
                                List<string> blanks = new List<string>();
                                if (monster.family == "")
                                {
                                    blanks.Add("family");
                                }

                                if (monster.level == 0)
                                {
                                    blanks.Add("level");
                                }

                                if (monster.health == 0)
                                {
                                    blanks.Add("health");
                                }

                                if (monster.tell == "")
                                {
                                    blanks.Add("tell");
                                }

                                return blanks;
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.2.pc1",
                Title = "The templates in the Inspector, and as JSON",
                Steps = """
                    1. In Practice, open the Content scene. Replace everything in Assets/Scripts/Rules/MonsterRow.cs with the first file below, which adds a family and a tell.
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called ItemRow, and replace everything in it with the second file: the item template.
                    3. Replace everything in Assets/Scripts/Game/Bestiary.cs with the third file. Its list of items sits beside the monsters, and Start logs every row as JSON. Save all three, switch to Unity, and check the Console window has no red errors.
                    4. Click Bestiary in the Hierarchy. Fill in the family and the tell of each monster in the Inspector: wolf and `It circles, growling.` for the grey wolf, rat and nothing for the cellar rat, boar and `It lowers its tusks and charges!` for the tusked boar.
                    5. Under Items, click + once and fill in the new element: Iron sword, weapon, common, 5. Save the scene.
                    6. Press Play, read the Console window, and stop.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class MonsterRow
                        {
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                        }
                    }
                    ```

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class Bestiary : MonoBehaviour
                    {
                        [SerializeField] private List<MonsterRow> _monsters = new List<MonsterRow>();
                        [SerializeField] private List<ItemRow> _items = new List<ItemRow>();

                        void Start()
                        {
                            foreach (MonsterRow monster in _monsters)
                            {
                                Debug.Log(JsonUtility.ToJson(monster));
                            }

                            foreach (ItemRow item in _items)
                            {
                                Debug.Log(JsonUtility.ToJson(item));
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The rows you typed in lesson 6.8.1 keep their names, levels and health, because those fields kept their names, and each element now also shows Family and Tell. The Items list shows Name, Slot, Rarity and Level for every element. The Console window logs one line of JSON for each row, such as `{"name":"Grey wolf","family":"wolf","level":3,"health":60,"tell":"It circles, growling."}`, `{"name":"Cellar rat","family":"rat","level":1,"health":40,"tell":""}` and `{"name":"Iron sword","slot":"weapon","rarity":"common","level":5}`: each row's fields, in the template's order, under their own names.
                    """,
                Troubleshooting = """
                    - The monsters lost their values: a field was renamed, such as `Name` for `name`. Unity matches saved values to fields by name, so a renamed field starts empty. Put the name back.
                    - There's no Items list: ItemRow is missing `[Serializable]`.
                    - A line of JSON is missing a field: that field is a property, or isn't public. JsonUtility writes public fields only.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.2.d1",
                Prompt = """
                    The charm's JSON should hold its name, but it logs only:

                    ```text
                    {"level":4}
                    ```

                    Fix the template so it logs:

                    ```text
                    {"name":"Fang charm","level":4}
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    ItemRow charm = new ItemRow { name = "Fang charm", level = 4 };
                    Debug.Log(JsonUtility.ToJson(charm));

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string name { get; set; } = "";
                            public int level;
                        }
                    }
                    """,
                ExpectedOutput = "{\"name\":\"Fang charm\",\"level\":4}",
                Hint = "JsonUtility follows the Inspector's rules. Which does it write: fields or properties?",
                Solution = """
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    ItemRow charm = new ItemRow { name = "Fang charm", level = 4 };
                    Debug.Log(JsonUtility.ToJson(charm));

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string name = "";
                            public int level;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a content template?",
                null,
                ["The fields every piece of one kind of content must have", "A file that holds all of a game's content", "A ScriptableObject that makes other assets", "A method that prints a row"],
                0,
                "A template says what every monster, or every item, has. In C#, it's the row class each row is filled in from."),
            new QuizQuestion(
                "Why keep an item's rarity as the word \"rare\" rather than an enum?",
                null,
                ["JsonUtility writes an enum as its number, which tells a reader nothing and changes meaning if the enum is reordered", "Enums can't be used in classes", "Strings are faster than enums", "The Inspector can't show enums"],
                0,
                "The Inspector can show enums, but a file would hold a bare number. A word means the same thing to everyone, in every version."),
            new QuizQuestion(
                "The cellar rat has no tell. What should its row do?",
                null,
                ["Keep the tell field, left at its starting value \"\"", "Use a different class with no tell field", "Set the tell to null", "Leave the rat out of the bestiary"],
                0,
                "Every row has every field. An empty tell is a value code can check, with no special case for the rat."),
            new QuizQuestion(
                "Which of these breaks the rule that each field means one thing?",
                null,
                ["A power field holding a sword's damage but a coat's armour", "A level field holding a level from 1 to 60", "Separate minLevel and maxLevel fields", "A rarity field holding a word from a list"],
                0,
                "A field that means different things for different rows forces every reader to know which is which. Give each meaning its own field, or each kind its own template."),
        ],
        RecapCards =
        [
            new RecapCard("6.8.2.c1", "What is a content template?", "The fields every piece of one kind of content must have. In C#, it's the row class, such as MonsterRow."),
            new RecapCard("6.8.2.c2", "How should a template hold a choice such as rarity?", "As a word from the template's list, such as \"rare\". JsonUtility would write an enum as a number."),
            new RecapCard("6.8.2.c3", "Why does every text field in a template start as \"\"?", "So a value left out is visible and checkable: JsonUtility leaves missing fields at their starting values."),
            new RecapCard("6.8.2.c4", "Why does each kind of content get its own template?", "So every field applies to every row of that kind, and no reader has to guess which fields count."),
        ],
    };

    private static LessonContent IdsThatTellTheTruth() => new()
    {
        LessonId = "6.8.3",
        Concept = """
            A save has to remember that Ayla carries the iron sword. A monster's row has to say what it drops. Both need a way to point at one piece of content. The name looks handy, but names change: a writer renames the Iron sword to the Smith's iron sword because it reads better, and every save that said "Iron sword" now points at nothing. Two items can share a name, too, and one day names may be translated.

            A **content ID** is a short, fixed name for one piece of content, such as mon.wolf.grey, that never changes once used, so saves and links keep working. Code and saves use the ID; the player only ever sees the name.

            **IDs that tell the truth.** Emberfall's design asks for IDs that say what they are: its quest IDs, such as Z04-Q012, mean zone 4, quest 12. Items and monsters follow the same idea, with their kind first and then parts from the general to the particular. `mon.wolf.grey` is a monster, of the wolf family, the grey one. `item.sword.iron` is an item, a sword, the iron one. Anyone reading a save or a file can tell what it names without looking it up.

            Think of a library book's shelf mark, such as 598 SMI: a book about birds, by an author called Smith. Rebind it in a new cover, or reprint it with a better title, and the shelf mark stays the same, so the book is still found where the catalogue says.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            string[] ids = ["mon.wolf.grey", "mon.Wolf.grey", "mon.wolf", "item.sword.iron"];
            foreach (string id in ids)
            {
                string problem = ContentIds.Problem(id, "mon");
                Console.WriteLine(problem == "" ? $"{id}: fine" : $"{id}: {problem}");
            }

            namespace Emberfall.Rules
            {
                public static class ContentIds
                {
                    public static string Problem(string id, string kind)
                    {
                        if (id == "")
                        {
                            return "has no ID";
                        }

                        foreach (char c in id)
                        {
                            bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                            if (!allowed)
                            {
                                return $"has '{c}' in it";
                            }
                        }

                        string[] parts = id.Split('.');
                        if (parts[0] != kind)
                        {
                            return $"should start with {kind}";
                        }

                        if (parts.Length < 3)
                        {
                            return $"needs at least two parts after {kind}";
                        }

                        foreach (string part in parts)
                        {
                            if (part == "")
                            {
                                return "has an empty part";
                            }
                        }

                        return "";
                    }
                }
            }
            ```

            ```text
            mon.wolf.grey: fine
            mon.Wolf.grey: has 'W' in it
            mon.wolf: needs at least two parts after mon
            item.sword.iron: should start with mon
            ```

            **Piece by piece:**

            - Problem gives back `""` when the ID is well formed, or what's wrong with it, so a caller can show it. The `kind` says what this ID should start with: `"mon"` for monsters, `"item"` for items.
            - The first loop allows only small letters, digits and dots. Chars compare by their number, so `c >= 'a' && c <= 'z'` is true for exactly the small letters a to z.
            - Split (lesson 1.9.5) cuts the ID at its dots. The first part must be the kind, and there must be at least two more, such as a family and which one.
            - An empty part comes from two dots in a row, or a dot at the end.

            **The rules:**

            1. Every row has an ID, and no two rows of one kind share one.
            2. The parts go from the general to the particular, and say only what can never change about the thing: its kind, its family, which one it is. Never its level, its price or its zone, which a designer may change.
            3. Small letters, digits and dots only, so an ID is typed and compared the same way everywhere.
            4. An ID never changes once it's been used, not even to fix a spelling. The name can change whenever it likes.
            5. An ID is never reused. A cut item keeps its ID for ever (lesson 6.8.8 marks it cut), so an old save that names it can't pick up something else.

            **Common mistakes:**

            - Finding content by its name. The first rename breaks every save and every link.
            - Putting what can change into the ID, such as `item.sword.iron.level5`. When the sword moves to level 8, the ID lies, and since an ID never changes, it lies for ever.
            - Renaming an ID to tidy it up. Every save, every file and every cross-reference that used the old ID breaks.
            - Giving a cut item's ID to a new one. A player whose save holds the old item loads into the new one, which they never found.
            """,
        UnderTheHood = """
            **Why not a number?** Many games use numbers, such as 10442, for their IDs, and a database can hand them out so they're never repeated. They work, but they tell nothing: a save that says 10442 can't be checked by eye, and a typo of 10424 is another real item. Words that tell the truth catch mistakes early: `mon.wolf.grey` in an item's place is plainly wrong.

            **Why so strict about characters?** Text that looks the same can be different: `Grey` and `grey` aren't equal in C#, and a space at the end is invisible. Allowing only a to z, 0 to 9 and dots means there's exactly one way to write each ID, so comparing two of them with `==` is always right.

            **Why never reuse?** Saves outlive versions. A player can come back after a year with a save written by an old version of the game, which names the content they had then. As long as every ID that has ever been used still means what it meant, an old save loads, or at worst finds a cut item it can say is gone. Emberfall's design says it plainly: IDs are never reused. Mark them retired.

            **One ID, many names.** Because the ID never changes, everything else can: the name, its spelling, a translation. Lesson 6.8.4 points one piece of content at another by ID, and lesson 6.8.6 checks every ID as the content loads.
            """,
        Examples =
        [
            new WorkedExample(
                "Names change, IDs don't",
                """
                using Emberfall.Rules;

                List<ItemRow> items =
                [
                    new ItemRow { id = "item.sword.iron", name = "Smith's iron sword" },
                    new ItemRow { id = "item.coat.leather", name = "Leather coat" },
                ];

                string savedName = "Iron sword";
                string savedId = "item.sword.iron";

                ItemRow? byName = items.FirstOrDefault(item => item.name == savedName);
                Console.WriteLine(byName == null ? $"By name: no item called {savedName}." : $"By name: {byName.name}");

                ItemRow? byId = items.FirstOrDefault(item => item.id == savedId);
                Console.WriteLine(byId == null ? $"By ID: no item {savedId}." : $"By ID: {byId.name}");

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }
                }
                """,
                """
                This prints:

                ```text
                By name: no item called Iron sword.
                By ID: Smith's iron sword
                ```

                Two saves were written before a writer renamed the sword. The one that kept the name finds nothing. The one that kept the ID finds the sword and shows its new name, so the player sees the better wording and loses nothing.

                **Try this:** rename the sword again, to `Old iron sword`. The ID save still finds it; the name save still doesn't.
                """),
            new WorkedExample(
                "Checking IDs",
                """
                using Emberfall.Rules;

                (string Id, string Kind)[] checks =
                [
                    ("item.sword.iron", "item"),
                    ("item.sword", "item"),
                    ("item..iron", "item"),
                    ("mon.wolf.grey", "item"),
                    ("mon.wolf.grey ", "mon"),
                    ("", "mon"),
                ];

                foreach ((string id, string kind) in checks)
                {
                    string problem = ContentIds.Problem(id, kind);
                    Console.WriteLine(problem == "" ? $"\"{id}\": fine" : $"\"{id}\": {problem}");
                }

                namespace Emberfall.Rules
                {
                    public static class ContentIds
                    {
                        public static string Problem(string id, string kind)
                        {
                            if (id == "")
                            {
                                return "has no ID";
                            }

                            foreach (char c in id)
                            {
                                bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                if (!allowed)
                                {
                                    return $"has '{c}' in it";
                                }
                            }

                            string[] parts = id.Split('.');
                            if (parts[0] != kind)
                            {
                                return $"should start with {kind}";
                            }

                            if (parts.Length < 3)
                            {
                                return $"needs at least two parts after {kind}";
                            }

                            foreach (string part in parts)
                            {
                                if (part == "")
                                {
                                    return "has an empty part";
                                }
                            }

                            return "";
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                "item.sword.iron": fine
                "item.sword": needs at least two parts after item
                "item..iron": has an empty part
                "mon.wolf.grey": should start with item
                "mon.wolf.grey ": has ' ' in it
                "": has no ID
                ```

                Each check is a tuple of the ID and the kind it should be (lesson 1.16.5). Quote marks round each ID show the space at the end of the fifth, which would be invisible otherwise, and which Problem catches. The fourth is a fine monster ID in an item's place: the kind check is what spots it.

                **Try this:** add `("item.sword.iron.level5", "item")`. Problem calls it fine: it's well formed. Only a person can tell that level 5 is something that could change, which is why the rules say what belongs in an ID.
                """),
            new WorkedExample(
                "Retired, never reused",
                """
                string[] retired = ["item.ring.ember", "mon.wolf.ash"];
                string[] proposed = ["item.ring.ember", "item.ring.frost", "mon.wolf.ash"];

                foreach (string id in proposed)
                {
                    if (retired.Contains(id))
                    {
                        Console.WriteLine($"{id} was used before and retired. Choose a new ID.");
                    }
                    else
                    {
                        Console.WriteLine($"{id} is free.");
                    }
                }
                """,
                """
                This prints:

                ```text
                item.ring.ember was used before and retired. Choose a new ID.
                item.ring.frost is free.
                mon.wolf.ash was used before and retired. Choose a new ID.
                ```

                The ember ring was cut from the game, but players who found it still have saves that name it. A designer making a new ring can't take its ID: the check sends them to a new one. Lesson 6.8.8 keeps cut rows in the content with a status, so the list of retired IDs is the content itself.

                **Try this:** add `"mon.wolf.dire"` to the proposed IDs. It's free, so the new wolf can have it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Console.WriteLine(ContentIds.Problem("mon.Wolf.grey", "mon"));

                namespace Emberfall.Rules
                {
                    public static class ContentIds
                    {
                        public static string Problem(string id, string kind)
                        {
                            foreach (char c in id)
                            {
                                bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                if (!allowed)
                                {
                                    return $"has '{c}' in it";
                                }
                            }

                            string[] parts = id.Split('.');
                            return parts[0] != kind ? $"should start with {kind}" : "";
                        }
                    }
                }
                """,
                "What does this print?",
                ["has 'W' in it", "should start with mon", "Nothing: the ID is fine", "has 'M' in it"],
                0,
                "The character check runs first, and W isn't a small letter, so Problem gives back at once. The ID does start with mon, so the second check would have passed."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                List<ItemRow> items = [new ItemRow { id = "item.pelt.wolf", name = "Thick wolf pelt" }];
                string[] save = ["Wolf pelt", "item.pelt.wolf"];

                foreach (string saved in save)
                {
                    bool found = items.Any(item => item.id == saved || item.name == saved);
                    Console.WriteLine($"{saved}: {(found ? "found" : "missing")}");
                }

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }
                }
                """,
                "The pelt was renamed Thick wolf pelt after the save was written. What does this print?",
                ["Wolf pelt: missing, then item.pelt.wolf: found", "Wolf pelt: found, then item.pelt.wolf: found", "Both missing", "Wolf pelt: found, then item.pelt.wolf: missing"],
                0,
                "The old name matches neither the new name nor the ID. The ID never changed, so it's found."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.3.e1",
                Tier = ExerciseTier.Core,
                Title = "An ID for every item",
                Prompt = """
                    The item template has no ID. Add a public field `id` to ItemRow, starting as `""`, before the name. Give the three items the IDs `item.sword.iron`, `item.coat.leather` and `item.charm.fang`, and print each ID before its name:

                    ```text
                    item.sword.iron: Iron sword
                    item.coat.leather: Leather coat
                    item.charm.fang: Fang charm
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { name = "Iron sword" },
                        new ItemRow { name = "Leather coat" },
                        new ItemRow { name = "Fang charm" },
                    ];

                    foreach (ItemRow item in items)
                    {
                        Console.WriteLine(item.name);
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                        }
                    }
                    """,
                ExpectedOutput = """
                    item.sword.iron: Iron sword
                    item.coat.leather: Leather coat
                    item.charm.fang: Fang charm
                    """,
                MustContain = ["public string id = \"\";", "id = \"item.sword.iron\"", "item.id"],
                MustNotContain = ["\"item.sword.iron: "],
                Hint = "Add the field to the template, an `id = \"...\"` to each row's initializer, and print `$\"{item.id}: {item.name}\"`.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.sword.iron", name = "Iron sword" },
                        new ItemRow { id = "item.coat.leather", name = "Leather coat" },
                        new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                    ];

                    foreach (ItemRow item in items)
                    {
                        Console.WriteLine($"{item.id}: {item.name}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Find a monster by its ID",
                Prompt = """
                    Write `MonsterRow` in namespace Emberfall.Rules with public fields `id` and `name`. Fill a list with `mon.wolf.grey` (Grey wolf), `mon.rat.cellar` (Cellar rat) and `mon.boar.tusked` (Tusked boar). Look up two IDs, `mon.rat.cellar` and `mon.bear.cave`, with FirstOrDefault, and print what you find:

                    ```text
                    mon.rat.cellar is the Cellar rat.
                    No monster has the ID mon.bear.cave.
                    ```
                    """,
                ExpectedOutput = """
                    mon.rat.cellar is the Cellar rat.
                    No monster has the ID mon.bear.cave.
                    """,
                MustContain = ["namespace Emberfall.Rules", "public string id = \"\";", ".FirstOrDefault(", "monster.id == "],
                MustNotContain = ["is the Cellar rat", "monster.name == "],
                Hint = "Loop over the two IDs you're looking for. `MonsterRow? found = bestiary.FirstOrDefault(monster => monster.id == id);` is null when there's no match.",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> bestiary =
                    [
                        new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf" },
                        new MonsterRow { id = "mon.rat.cellar", name = "Cellar rat" },
                        new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar" },
                    ];

                    foreach (string id in new[] { "mon.rat.cellar", "mon.bear.cave" })
                    {
                        MonsterRow? found = bestiary.FirstOrDefault(monster => monster.id == id);
                        Console.WriteLine(found == null ? $"No monster has the ID {id}." : $"{id} is the {found.name}.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Only tidy characters",
                Prompt = """
                    Write a static class `ContentIds` in namespace Emberfall.Rules with `IsTidy(string id)`, which gives back true when every character is a small letter a to z, a digit or a dot. Check four IDs and print `tidy` or `untidy` for each:

                    ```text
                    mon.wolf.grey: tidy
                    Mon.wolf.grey: untidy
                    item.sword iron: untidy
                    mon.wight.barrow2: tidy
                    ```
                    """,
                ExpectedOutput = """
                    mon.wolf.grey: tidy
                    Mon.wolf.grey: untidy
                    item.sword iron: untidy
                    mon.wight.barrow2: tidy
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class ContentIds", "ContentIds.IsTidy(", ">= 'a'"],
                MustNotContain = ["Mon.wolf.grey: untidy", "Contains(' ')"],
                Hint = "Loop over the characters and give back false at the first one that isn't allowed; after the loop, give back true. A char is a small letter when `c >= 'a' && c <= 'z'`.",
                Solution = """
                    using Emberfall.Rules;

                    string[] ids = ["mon.wolf.grey", "Mon.wolf.grey", "item.sword iron", "mon.wight.barrow2"];
                    foreach (string id in ids)
                    {
                        Console.WriteLine($"{id}: {(ContentIds.IsTidy(id) ? "tidy" : "untidy")}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentIds
                        {
                            public static bool IsTidy(string id)
                            {
                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return false;
                                    }
                                }

                                return true;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Save the ID, not the name",
                Prompt = """
                    This save remembers Ayla's sword by its name, so after the rename it finds nothing. Give ItemRow a public field `id` (starting as `""`), give the sword the ID `item.sword.iron` and the coat `item.coat.leather`, and make the save hold `item.sword.iron` and look the item up by ID. It then prints:

                    ```text
                    Ayla carries the Smith's iron sword.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { name = "Smith's iron sword" },
                        new ItemRow { name = "Leather coat" },
                    ];

                    string saved = "Iron sword";
                    ItemRow? carried = items.FirstOrDefault(item => item.name == saved);
                    Console.WriteLine(carried == null ? $"The save names {saved}, which isn't in the game." : $"Ayla carries the {carried.name}.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                        }
                    }
                    """,
                ExpectedOutput = "Ayla carries the Smith's iron sword.",
                MustContain = ["public string id = \"\";", "string saved = \"item.sword.iron\";", "item.id == saved"],
                MustNotContain = ["item.name == saved"],
                Hint = "The lookup's condition changes from the name to the ID, and the save holds the ID. The printing line stays as it is.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.sword.iron", name = "Smith's iron sword" },
                        new ItemRow { id = "item.coat.leather", name = "Leather coat" },
                    ];

                    string saved = "item.sword.iron";
                    ItemRow? carried = items.FirstOrDefault(item => item.id == saved);
                    Console.WriteLine(carried == null ? $"The save names {saved}, which isn't in the game." : $"Ayla carries the {carried.name}.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: every rule for an ID",
                Prompt = """
                    Without looking back, write `ContentIds.Problem(string id, string kind)` in namespace Emberfall.Rules. It gives back `""` for a well-formed ID, or the first of these that's wrong, checked in this order: `has no ID`; `has 'X' in it` for the first character that isn't a small letter, a digit or a dot; `should start with` and the kind; `needs at least two parts after` and the kind; `has an empty part`. Check these item IDs:

                    ```text
                    item.sword.iron: fine
                    item.Sword.iron: has 'S' in it
                    sword.iron.item: should start with item
                    item.sword: needs at least two parts after item
                    item.sword.: has an empty part
                    : has no ID
                    ```
                    """,
                ExpectedOutput = """
                    item.sword.iron: fine
                    item.Sword.iron: has 'S' in it
                    sword.iron.item: should start with item
                    item.sword: needs at least two parts after item
                    item.sword.: has an empty part
                    : has no ID
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class ContentIds", "ContentIds.Problem(", ".Split('.')"],
                MustNotContain = ["has 'S' in it", "item.sword: needs"],
                Hint = "Each check gives back as soon as it fails, so the order of the checks is the order of the messages. Split at the dots for the last three.",
                Solution = """
                    using Emberfall.Rules;

                    string[] ids = ["item.sword.iron", "item.Sword.iron", "sword.iron.item", "item.sword", "item.sword.", ""];
                    foreach (string id in ids)
                    {
                        string problem = ContentIds.Problem(id, "item");
                        Console.WriteLine($"{id}: {(problem == "" ? "fine" : problem)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Suggest an ID",
                Prompt = """
                    Designers think in names, so help them start an ID. Write `ContentIds.Suggest(string kind, string family, string name)` in namespace Emberfall.Rules. It joins the three parts with dots, after making each one small letters and keeping only its letters a to z and digits. Print three suggestions:

                    ```text
                    Dire wolf -> mon.wolf.dire
                    Hunter's axe -> item.axe.hunters
                    Barrow Wight 2 -> mon.wight.barrow2
                    ```

                    The three calls are `Suggest("mon", "Wolf", "Dire")`, `Suggest("item", "axe", "Hunter's")` and `Suggest("mon", "Wight", "Barrow 2")`.
                    """,
                ExpectedOutput = """
                    Dire wolf -> mon.wolf.dire
                    Hunter's axe -> item.axe.hunters
                    Barrow Wight 2 -> mon.wight.barrow2
                    """,
                MustContain = ["namespace Emberfall.Rules", "ContentIds.Suggest(", "ToLowerInvariant()"],
                MustNotContain = ["\"mon.wolf.dire\"", "\"item.axe.hunters\""],
                Hint = "A small private method `Tidy(string part)` can lower the part with ToLowerInvariant, then build a new string from the characters that are a to z or 0 to 9. Suggest joins three tidied parts with `$\"{...}.{...}.{...}\"`.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"Dire wolf -> {ContentIds.Suggest("mon", "Wolf", "Dire")}");
                    Console.WriteLine($"Hunter's axe -> {ContentIds.Suggest("item", "axe", "Hunter's")}");
                    Console.WriteLine($"Barrow Wight 2 -> {ContentIds.Suggest("mon", "Wight", "Barrow 2")}");

                    namespace Emberfall.Rules
                    {
                        public static class ContentIds
                        {
                            public static string Suggest(string kind, string family, string name) =>
                                $"{Tidy(kind)}.{Tidy(family)}.{Tidy(name)}";

                            private static string Tidy(string part)
                            {
                                string tidy = "";
                                foreach (char c in part.ToLowerInvariant())
                                {
                                    if ((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9'))
                                    {
                                        tidy += c;
                                    }
                                }

                                return tidy;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "IDs, tested",
                Prompt = """
                    Write `ContentIds.Problem` in namespace Emberfall.Rules, as the lesson has it, and NUnit tests in a class `ContentIdsTests`:

                    1. `An_empty_id_has_no_id`: Problem("", "mon") is `has no ID`.
                    2. `Problem_says_what_is_wrong`, a [TestCase] with the ID, the kind and what Problem should give back: `("mon.wolf.grey", "mon", "")`, `("mon.Wolf.grey", "mon", "has 'W' in it")`, `("item.sword.iron", "mon", "should start with mon")` and `("mon.wolf", "mon", "needs at least two parts after mon")`.

                    ```text
                    Passed: ContentIdsTests.An_empty_id_has_no_id
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf.grey", "mon", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.Wolf.grey", "mon", "has 'W' in it")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "mon", "should start with mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf", "mon", "needs at least two parts after mon")
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ContentIdsTests.An_empty_id_has_no_id
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf.grey", "mon", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.Wolf.grey", "mon", "has 'W' in it")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "mon", "should start with mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf", "mon", "needs at least two parts after mon")
                    """,
                MustContain = ["using NUnit.Framework;", "[TestCase(\"mon.Wolf.grey\", \"mon\", \"has 'W' in it\")]", "ContentIds.Problem(id, kind)", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "The TestCase method takes three strings in the order the rows give them, and checks `ContentIds.Problem(id, kind)` is equal to the third.",
                Solution = """
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentIdsTests
                    {
                        [Test]
                        public void An_empty_id_has_no_id()
                        {
                            Assert.That(ContentIds.Problem("", "mon"), Is.EqualTo("has no ID"));
                        }

                        [TestCase("mon.wolf.grey", "mon", "")]
                        [TestCase("mon.Wolf.grey", "mon", "has 'W' in it")]
                        [TestCase("item.sword.iron", "mon", "should start with mon")]
                        [TestCase("mon.wolf", "mon", "needs at least two parts after mon")]
                        public void Problem_says_what_is_wrong(string id, string kind, string expected)
                        {
                            Assert.That(ContentIds.Problem(id, kind), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "New IDs, checked",
                Prompt = """
                    A designer proposes IDs for a batch of new items. Write `ContentIds.Problem` in namespace Emberfall.Rules, as the lesson has it. The retired IDs are `item.ring.ember` and `item.sword.bronze`. For each proposed ID, in order, print the first thing that's wrong: what Problem says; or `was used before and retired`; or `is already in this batch`, when an earlier proposal had it. Otherwise print `ok`. Keep the IDs accepted so far in a HashSet. Print how many were accepted:

                    ```text
                    item.ring.frost: ok
                    item.ring.ember: was used before and retired
                    item.Axe.hunter: has 'A' in it
                    item.ring.frost: is already in this batch
                    item.axe.hunter: ok
                    2 of 5 accepted.
                    ```

                    The proposals are `item.ring.frost`, `item.ring.ember`, `item.Axe.hunter`, `item.ring.frost` and `item.axe.hunter`.
                    """,
                ExpectedOutput = """
                    item.ring.frost: ok
                    item.ring.ember: was used before and retired
                    item.Axe.hunter: has 'A' in it
                    item.ring.frost: is already in this batch
                    item.axe.hunter: ok
                    2 of 5 accepted.
                    """,
                MustContain = ["namespace Emberfall.Rules", "ContentIds.Problem(", "HashSet<string>"],
                MustNotContain = ["2 of 5", "item.ring.frost: ok"],
                Hint = "Work through the checks with else if: Problem first, then the retired IDs, then the set. HashSet's Add gives back false when the ID is already in it, so one call both checks and adds.",
                Solution = """
                    using Emberfall.Rules;

                    string[] retired = ["item.ring.ember", "item.sword.bronze"];
                    string[] proposed = ["item.ring.frost", "item.ring.ember", "item.Axe.hunter", "item.ring.frost", "item.axe.hunter"];
                    HashSet<string> accepted = [];

                    foreach (string id in proposed)
                    {
                        string problem = ContentIds.Problem(id, "item");
                        string verdict;
                        if (problem != "")
                        {
                            verdict = problem;
                        }
                        else if (retired.Contains(id))
                        {
                            verdict = "was used before and retired";
                        }
                        else if (!accepted.Add(id))
                        {
                            verdict = "is already in this batch";
                        }
                        else
                        {
                            verdict = "ok";
                        }

                        Console.WriteLine($"{id}: {verdict}");
                    }

                    Console.WriteLine($"{accepted.Count} of {proposed.Length} accepted.");

                    namespace Emberfall.Rules
                    {
                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.3.pc1",
                Title = "IDs for the rows, and tests for the IDs",
                Steps = """
                    1. In Practice, click Assets/Scripts/Rules, make a MonoBehaviour Script called ContentIds, and replace everything in it with the first file below. It's a rule, with no Unity in it.
                    2. Open Assets/Scripts/Rules/MonsterRow.cs and add `public string id = "";` as its first field. Do the same in ItemRow.cs. Save both.
                    3. Click Assets/Scripts/Tests and make a C# Test Script called ContentIdsTests, with the second file: exercise 7's tests and one more case. Save, switch to Unity, and check the Console window has no red errors.
                    4. Open the Test Runner (Window > General > Test Runner) and click Run All in the EditMode tab.
                    5. Open the Content scene and click Bestiary. In the Inspector, give each monster its ID, `mon.wolf.grey`, `mon.rat.cellar` and `mon.boar.tusked`, and the iron sword `item.sword.iron`. Save the scene.

                    ```
                    namespace Emberfall.Rules
                    {
                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentIdsTests
                    {
                        [Test]
                        public void An_empty_id_has_no_id()
                        {
                            Assert.That(ContentIds.Problem("", "mon"), Is.EqualTo("has no ID"));
                        }

                        [TestCase("mon.wolf.grey", "mon", "")]
                        [TestCase("mon.Wolf.grey", "mon", "has 'W' in it")]
                        [TestCase("item.sword.iron", "mon", "should start with mon")]
                        [TestCase("mon.wolf", "mon", "needs at least two parts after mon")]
                        [TestCase("mon..grey", "mon", "has an empty part")]
                        public void Problem_says_what_is_wrong(string id, string kind, string expected)
                        {
                            Assert.That(ContentIds.Problem(id, kind), Is.EqualTo(expected));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists ContentIdsTests under Emberfall.Tests, and Run All gives its six tests a green tick: one for the empty ID, and one for each TestCase row. In the Inspector, every monster and item now shows an Id box above its Name, and the rows you filled in before keep their values.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'ContentIds' could not be found`, **CS0246**: ContentIds.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - ContentIdsTests doesn't appear in the Test Runner: it isn't in Assets/Scripts/Tests, so it isn't in the test assembly.
                    - The `has 'W' in it` case fails: check the quote marks round `{c}` are single quotes, and that the character check comes before the kind check.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.3.d1",
                Prompt = """
                    `monster.wolf.grey` isn't a monster ID, because it doesn't start with the kind `mon`, but the check lets it through:

                    ```text
                    mon.wolf.grey: fine
                    monster.wolf.grey: fine
                    ```

                    Fix Problem so the program prints:

                    ```text
                    mon.wolf.grey: fine
                    monster.wolf.grey: should start with mon
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    foreach (string id in new[] { "mon.wolf.grey", "monster.wolf.grey" })
                    {
                        string problem = ContentIds.Problem(id, "mon");
                        Console.WriteLine($"{id}: {(problem == "" ? "fine" : problem)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (!id.StartsWith(kind))
                                {
                                    return $"should start with {kind}";
                                }

                                string[] parts = id.Split('.');
                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                return "";
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    mon.wolf.grey: fine
                    monster.wolf.grey: should start with mon
                    """,
                Hint = "\"monster\" does start with the letters m, o and n. The kind has to be the whole first part. What gives you the first part?",
                Solution = """
                    using Emberfall.Rules;

                    foreach (string id in new[] { "mon.wolf.grey", "monster.wolf.grey" })
                    {
                        string problem = ContentIds.Problem(id, "mon");
                        Console.WriteLine($"{id}: {(problem == "" ? "fine" : problem)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                return "";
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a content ID?",
                null,
                ["A short, fixed name for one piece of content that never changes once used", "The name the player sees, such as Grey wolf", "The position of a row in its file", "A number Unity gives every asset"],
                0,
                "An ID such as mon.wolf.grey is for code and saves. The name is for the player, and can change; the ID can't."),
            new QuizQuestion(
                "Why should a save hold an item's ID rather than its name?",
                null,
                ["Names change, and a save holding an old name finds nothing; an ID never changes", "IDs are shorter, so saves are smaller", "Names can't be written to files", "The player can't read IDs"],
                0,
                "A writer can rename the Iron sword at any time. A save holding item.sword.iron still finds it, with its new name."),
            new QuizQuestion(
                "Which is the best ID for a level 5 iron sword?",
                null,
                ["item.sword.iron", "item.sword.iron.level5", "Item.Sword.Iron", "Iron sword"],
                0,
                "An ID holds only what can't change. The level might, and then the ID would lie for ever. Capitals and spaces don't belong in IDs."),
            new QuizQuestion(
                "The ember ring was cut from the game. A designer wants item.ring.ember for a new cursed ring. What should happen?",
                null,
                ["The new ring gets a new ID: a used ID is never reused", "The new ring takes the ID, since the old one is gone", "The old ring's ID is renamed first", "Both rings share the ID"],
                0,
                "Old saves still name item.ring.ember. Reusing it would load the cursed ring into saves that never found it."),
            new QuizQuestion(
                "What does ContentIds.Problem(\"mon.wolf\", \"mon\") give back?",
                null,
                ["\"needs at least two parts after mon\"", "\"\"", "\"should start with mon\"", "\"has an empty part\""],
                0,
                "Split gives two parts, mon and wolf. An ID needs its kind and at least two more."),
        ],
        RecapCards =
        [
            new RecapCard("6.8.3.c1", "What is a content ID?", "A short, fixed name for one piece of content, such as mon.wolf.grey, that never changes once used. Code and saves use it; players see the name."),
            new RecapCard("6.8.3.c2", "How is an Emberfall item or monster ID built?", "Its kind, then parts from the general to the particular, in small letters, digits and dots: item.sword.iron, mon.wolf.grey."),
            new RecapCard("6.8.3.c3", "What may never go into an ID?", "Anything that can change, such as a level, a price or a zone. An ID never changes, so it would lie for ever."),
            new RecapCard("6.8.3.c4", "Why is an ID never reused?", "Old saves still name it. Reusing it would load something the player never had."),
        ],
    };

    private static LessonContent ReferencesBetweenContent() => new()
    {
        LessonId = "6.8.4",
        Concept = """
            Content points at other content. A monster drops items, a shop sells them, a quest gives one as its reward, a zone is home to certain monsters. Emberfall's design wants loot that makes sense, pelts from beasts and never gold from wolves, so every monster's row has to say exactly which items it drops.

            A **cross-reference** is one piece of content naming another by its ID, such as a loot table listing item IDs. The grey wolf's row holds `drops`, a list of item IDs:

            ```text
            mon.wolf.grey drops item.pelt.wolf and item.charm.fang
            ```

            **Why by ID?** Not by name, because names change (lesson 6.8.3). And not by holding a copy of the item, because then the item's details would live in two places, and a file is text: it can only write the other row's ID down.

            **Following one.** To follow a cross-reference, look its ID up. A Dictionary (lesson 3.2.1) from ID to row finds any item at once: `items["item.pelt.wolf"]` is the wolf pelt's row.

            **Everything first, then the links.** Content arrives in pieces: the monsters' file might be read before the items' file. Look up the wolf's drops as soon as the wolf arrives, and its pelt isn't there yet, so it looks missing when it isn't. So it's two steps. First put every row of every kind into its lookup. Then check every cross-reference, once. After that check, the rest of the game can follow them without checking again.

            Think of a recipe book that says "serve with the sauce on page 40". You can only check page 40 is there once the whole book is printed. A proofreader who checks each page as it comes off the press finds page 40 missing every time.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            List<MonsterRow> monsters = [new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf", "item.charm.fang"] }];
            List<ItemRow> items =
            [
                new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                new ItemRow { id = "item.charm.fang", name = "Fang charm" },
            ];

            Dictionary<string, ItemRow> itemsById = ContentLinks.ItemsById(items);
            List<string> missing = ContentLinks.Missing(monsters, itemsById);
            Console.WriteLine($"{missing.Count} missing references.");
            foreach (string drop in monsters[0].drops)
            {
                Console.WriteLine($"The grey wolf may drop: {itemsById[drop].name}");
            }

            namespace Emberfall.Rules
            {
                public class ItemRow
                {
                    public string id = "";
                    public string name = "";
                }

                public class MonsterRow
                {
                    public string id = "";
                    public string name = "";
                    public List<string> drops = new List<string>();
                }

                public static class ContentLinks
                {
                    public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                    {
                        Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                        foreach (ItemRow item in items)
                        {
                            byId[item.id] = item;
                        }

                        return byId;
                    }

                    public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                    {
                        List<string> problems = new List<string>();
                        foreach (MonsterRow monster in monsters)
                        {
                            foreach (string drop in monster.drops)
                            {
                                if (!items.ContainsKey(drop))
                                {
                                    problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                }
                            }
                        }

                        return problems;
                    }
                }
            }
            ```

            ```text
            0 missing references.
            The grey wolf may drop: Wolf pelt
            The grey wolf may drop: Fang charm
            ```

            **Piece by piece:**

            - `drops` is a List of item IDs, starting empty, so a monster that drops nothing still has the field (lesson 6.8.2). The rules keep to C# 9 for Unity, so they write `new List<string>()`; the set-up lines on your phone can use `[...]`.
            - ItemsById puts every item into a Dictionary under its ID: step one, everything loaded.
            - Missing walks every monster's every drop and asks the lookup with ContainsKey. Each one that's missing becomes a line naming both IDs, the monster that holds the reference and the ID it names, so a designer knows exactly where to look. It reports all of them, not just the first.
            - Only after the check does the program follow references with `itemsById[drop]`. If Missing had found anything, the game would report it and refuse the content rather than follow a reference to nothing.

            **The rules:**

            1. A cross-reference holds an ID: never a name, never a copy of the other row.
            2. Load every row of every kind into lookups by ID first.
            3. Then check every cross-reference once, reporting each missing one with the row that holds it and the ID it names.
            4. After the check, follow references freely: they've all been found.

            **Common mistakes:**

            - Checking while loading. The monsters arrive before the items, and every drop looks missing.
            - A name in a reference, such as `"Wolf pelt"`. The first rename breaks it.
            - Following a reference with `items[id]` and no check first. A typo in a file becomes a KeyNotFoundException in the middle of a fight, an hour into play, instead of a clear line as the game starts.
            """,
        UnderTheHood = """
            **Assets link, files name.** In unit 5.7, a script linked a ScriptableObject by dragging it onto a field in the Inspector. Unity saves that link for you, and if the asset is deleted, the field shows Missing: Unity checks those cross-references itself. Text files can't do that. A JSON file can only write an ID down, and finding the row it names, and noticing when there isn't one, is your code's job.

            **Why the order doesn't matter.** Because nothing is followed until everything is in, it doesn't matter which file is read first, or which row comes first in a file. Content can even point in circles, such as a sword that can be reforged into a blade that can be melted back into the sword, and loading never gets stuck, because loading only collects.

            **Why a Dictionary?** Finding a row by ID in a List means looking at the rows one by one. A Dictionary goes straight to it (lesson 3.2.1), however many rows there are. Emberfall's full game has tens of thousands of items, and a fight's loot roll shouldn't have to read them all. Lesson 6.8.5 keeps every kind of content in lookups like this as it loads.

            **Checked once.** A reference is checked once, as the game starts, not every time it's followed. The check costs a moment at start-up; after it, following a reference is just a lookup, with nothing to go wrong.
            """,
        Examples =
        [
            new WorkedExample(
                "Following the wolf's drops",
                """
                using Emberfall.Rules;

                List<MonsterRow> monsters =
                [
                    new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf", "item.charm.fang"] },
                    new MonsterRow { id = "mon.rat.cellar", name = "Cellar rat" },
                ];
                List<ItemRow> items =
                [
                    new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                    new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                ];

                Dictionary<string, ItemRow> itemsById = ContentLinks.ItemsById(items);
                Console.WriteLine($"{ContentLinks.Missing(monsters, itemsById).Count} missing references.");
                foreach (MonsterRow monster in monsters)
                {
                    List<string> names = [];
                    foreach (string drop in monster.drops)
                    {
                        names.Add(itemsById[drop].name);
                    }

                    Console.WriteLine($"{monster.name}: {(names.Count == 0 ? "drops nothing" : string.Join(", ", names))}");
                }

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    public class MonsterRow
                    {
                        public string id = "";
                        public string name = "";
                        public List<string> drops = new List<string>();
                    }

                    public static class ContentLinks
                    {
                        public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                        {
                            Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                            foreach (ItemRow item in items)
                            {
                                byId[item.id] = item;
                            }

                            return byId;
                        }

                        public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                        {
                            List<string> problems = new List<string>();
                            foreach (MonsterRow monster in monsters)
                            {
                                foreach (string drop in monster.drops)
                                {
                                    if (!items.ContainsKey(drop))
                                    {
                                        problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                    }
                                }
                            }

                            return problems;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                0 missing references.
                Grey wolf: Wolf pelt, Fang charm
                Cellar rat: drops nothing
                ```

                The rat's row says nothing about drops, so its list stays empty, and the loop for it runs no times. Once the check has found nothing missing, each drop is followed with `itemsById[drop]`, which can't fail now.

                **Try this:** rename the pelt to `Thick wolf pelt` in its row. The wolf's drops show the new name, though the wolf's row never changed: the item's details live only in the item's row.
                """),
            new WorkedExample(
                "Checked too early",
                """
                using Emberfall.Rules;

                List<MonsterRow> monsterFile = [new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf", "item.charm.fang"] }];
                List<ItemRow> itemFile =
                [
                    new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                    new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                ];

                List<ItemRow> loaded = [];
                Console.WriteLine("Checked as each file arrives:");
                Report(ContentLinks.Missing(monsterFile, ContentLinks.ItemsById(loaded)));
                loaded.AddRange(itemFile);

                Console.WriteLine("Checked once everything is in:");
                Report(ContentLinks.Missing(monsterFile, ContentLinks.ItemsById(loaded)));

                void Report(List<string> problems)
                {
                    foreach (string problem in problems)
                    {
                        Console.WriteLine($"  {problem}");
                    }

                    Console.WriteLine($"  {problems.Count} missing.");
                }

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    public class MonsterRow
                    {
                        public string id = "";
                        public List<string> drops = new List<string>();
                    }

                    public static class ContentLinks
                    {
                        public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                        {
                            Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                            foreach (ItemRow item in items)
                            {
                                byId[item.id] = item;
                            }

                            return byId;
                        }

                        public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                        {
                            List<string> problems = new List<string>();
                            foreach (MonsterRow monster in monsters)
                            {
                                foreach (string drop in monster.drops)
                                {
                                    if (!items.ContainsKey(drop))
                                    {
                                        problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                    }
                                }
                            }

                            return problems;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Checked as each file arrives:
                  mon.wolf.grey drops item.pelt.wolf, which isn't an item.
                  mon.wolf.grey drops item.charm.fang, which isn't an item.
                  2 missing.
                Checked once everything is in:
                  0 missing.
                ```

                The monster file is read first, so the first check runs before any item has arrived, and both perfectly good drops look missing. The same check, run once AddRange has put the items in, finds nothing wrong. The content didn't change; only when it was checked did.

                **Try this:** change the pelt's drop to `item.pelt.wolff`. Now the second check reports exactly one problem, the real one.
                """),
            new WorkedExample(
                "Every missing reference at once",
                """
                using Emberfall.Rules;

                List<MonsterRow> monsters =
                [
                    new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolff", "item.charm.fang"] },
                    new MonsterRow { id = "mon.boar.tusked", drops = ["item.tusk.boar", "mon.boar.tusked"] },
                ];
                List<ItemRow> items =
                [
                    new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                    new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                    new ItemRow { id = "item.tusk.boar", name = "Boar tusk" },
                ];

                List<string> missing = ContentLinks.Missing(monsters, ContentLinks.ItemsById(items));
                foreach (string problem in missing)
                {
                    Console.WriteLine(problem);
                }

                Console.WriteLine(missing.Count == 0 ? "Content ready." : $"{missing.Count} problems: fix the files before playing.");

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    public class MonsterRow
                    {
                        public string id = "";
                        public List<string> drops = new List<string>();
                    }

                    public static class ContentLinks
                    {
                        public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                        {
                            Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                            foreach (ItemRow item in items)
                            {
                                byId[item.id] = item;
                            }

                            return byId;
                        }

                        public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                        {
                            List<string> problems = new List<string>();
                            foreach (MonsterRow monster in monsters)
                            {
                                foreach (string drop in monster.drops)
                                {
                                    if (!items.ContainsKey(drop))
                                    {
                                        problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                    }
                                }
                            }

                            return problems;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                mon.wolf.grey drops item.pelt.wolff, which isn't an item.
                mon.boar.tusked drops mon.boar.tusked, which isn't an item.
                2 problems: fix the files before playing.
                ```

                Two different mistakes, both found in one run: a typo, and a monster's own ID pasted where an item's belongs. Each line says which row to open and what it names, so a designer can fix both before running again, rather than fixing one, running, and meeting the next.

                **Try this:** fix the typo. The run now reports one problem, and then none once the boar's drops are mended.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                List<MonsterRow> monsters = [new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf", "item.fang.wolf"] }];
                List<ItemRow> items = [new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" }];

                foreach (string problem in ContentLinks.Missing(monsters, ContentLinks.ItemsById(items)))
                {
                    Console.WriteLine(problem);
                }

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    public class MonsterRow
                    {
                        public string id = "";
                        public List<string> drops = new List<string>();
                    }

                    public static class ContentLinks
                    {
                        public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                        {
                            Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                            foreach (ItemRow item in items)
                            {
                                byId[item.id] = item;
                            }

                            return byId;
                        }

                        public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                        {
                            List<string> problems = new List<string>();
                            foreach (MonsterRow monster in monsters)
                            {
                                foreach (string drop in monster.drops)
                                {
                                    if (!items.ContainsKey(drop))
                                    {
                                        problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                    }
                                }
                            }

                            return problems;
                        }
                    }
                }
                """,
                "What does this print?",
                ["mon.wolf.grey drops item.fang.wolf, which isn't an item.", "Nothing: both drops are fine", "mon.wolf.grey drops item.pelt.wolf, which isn't an item.", "It stops with a KeyNotFoundException"],
                0,
                "The pelt is in the lookup; the fang isn't. Missing only asks ContainsKey, so it never throws: it reports."),
            new PredictQuestion(
                """
                Dictionary<string, string> items = new()
                {
                    ["item.pelt.wolf"] = "Wolf pelt",
                };

                Console.WriteLine(items["item.pelt.wolf"]);
                Console.WriteLine(items["item.charm.fang"]);
                Console.WriteLine("Loot rolled.");
                """,
                "What happens?",
                ["It prints Wolf pelt, then stops with a KeyNotFoundException", "It prints Wolf pelt, a blank line, then Loot rolled.", "It prints Wolf pelt and Loot rolled.", "It doesn't compile"],
                0,
                "Looking up a key that isn't there with [ ] throws (lesson 3.2.3). That's why every cross-reference is checked once, as the game starts, before anything follows one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The boar's tusk",
                Prompt = """
                    The tusked boar drops nothing yet. Add an item row for the boar's tusk, ID `item.tusk.boar` and name `Boar tusk`, and give the boar `drops = ["item.tusk.boar"]`. It then prints:

                    ```text
                    0 missing references.
                    Grey wolf: Wolf pelt
                    Tusked boar: Boar tusk
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<MonsterRow> monsters =
                    [
                        new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf"] },
                        new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar" },
                    ];
                    List<ItemRow> items = [new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" }];

                    Dictionary<string, ItemRow> itemsById = ContentLinks.ItemsById(items);
                    Console.WriteLine($"{ContentLinks.Missing(monsters, itemsById).Count} missing references.");
                    foreach (MonsterRow monster in monsters)
                    {
                        foreach (string drop in monster.drops)
                        {
                            Console.WriteLine($"{monster.name}: {itemsById[drop].name}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public List<string> drops = new List<string>();
                        }

                        public static class ContentLinks
                        {
                            public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                            {
                                Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                                foreach (ItemRow item in items)
                                {
                                    byId[item.id] = item;
                                }

                                return byId;
                            }

                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    0 missing references.
                    Grey wolf: Wolf pelt
                    Tusked boar: Boar tusk
                    """,
                MustContain = ["new ItemRow { id = \"item.tusk.boar\", name = \"Boar tusk\" }", "drops = [\"item.tusk.boar\"]"],
                MustNotContain = ["Console.WriteLine(\"Tusked"],
                Hint = "Two additions: the item's row in the items list, and the drops on the boar's row. The loops need no change.",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> monsters =
                    [
                        new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf"] },
                        new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar", drops = ["item.tusk.boar"] },
                    ];
                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                        new ItemRow { id = "item.tusk.boar", name = "Boar tusk" },
                    ];

                    Dictionary<string, ItemRow> itemsById = ContentLinks.ItemsById(items);
                    Console.WriteLine($"{ContentLinks.Missing(monsters, itemsById).Count} missing references.");
                    foreach (MonsterRow monster in monsters)
                    {
                        foreach (string drop in monster.drops)
                        {
                            Console.WriteLine($"{monster.name}: {itemsById[drop].name}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public List<string> drops = new List<string>();
                        }

                        public static class ContentLinks
                        {
                            public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                            {
                                Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                                foreach (ItemRow item in items)
                                {
                                    byId[item.id] = item;
                                }

                                return byId;
                            }

                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A lookup by ID",
                Prompt = """
                    Write `ItemRow` (id, name) and `MonsterRow` (id, name, and `drops`, a List of item IDs starting empty) in namespace Emberfall.Rules. Put the wolf pelt (`item.pelt.wolf`) and the fang charm (`item.charm.fang`) into a `Dictionary<string, ItemRow>` by ID, with a loop. The grey wolf drops both. Follow its drops through the dictionary and print their names on one line:

                    ```text
                    The Grey wolf may drop: Wolf pelt, Fang charm
                    ```
                    """,
                ExpectedOutput = "The Grey wolf may drop: Wolf pelt, Fang charm",
                MustContain = ["namespace Emberfall.Rules", "Dictionary<string, ItemRow>", "public List<string> drops = new List<string>();"],
                MustNotContain = ["Wolf pelt, Fang charm", "item.name == "],
                Hint = "Fill the dictionary with `itemsById[item.id] = item;`. Then `wolf.drops.Select(drop => itemsById[drop].name)` gives the names for string.Join.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                        new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                    ];
                    MonsterRow wolf = new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf", "item.charm.fang"] };

                    Dictionary<string, ItemRow> itemsById = [];
                    foreach (ItemRow item in items)
                    {
                        itemsById[item.id] = item;
                    }

                    Console.WriteLine($"The {wolf.name} may drop: {string.Join(", ", wolf.drops.Select(drop => itemsById[drop].name))}");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public List<string> drops = new List<string>();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Report what's missing",
                Prompt = """
                    Write `ItemRow` (id, name), `MonsterRow` (id, drops) and a static class `ContentLinks` in namespace Emberfall.Rules. `ContentLinks.Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)` gives back a line for every drop that isn't in the lookup. The items are the wolf pelt and the fang charm; the grey wolf drops `item.pelt.wolf` and `item.charm.fangs`, and the cellar rat drops `item.tail.rat`. Print every problem, then how many:

                    ```text
                    mon.wolf.grey drops item.charm.fangs, which isn't an item.
                    mon.rat.cellar drops item.tail.rat, which isn't an item.
                    2 missing references.
                    ```
                    """,
                ExpectedOutput = """
                    mon.wolf.grey drops item.charm.fangs, which isn't an item.
                    mon.rat.cellar drops item.tail.rat, which isn't an item.
                    2 missing references.
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class ContentLinks", "ContentLinks.Missing(", "ContainsKey("],
                MustNotContain = ["drops item.charm.fangs", "2 missing"],
                Hint = "Two loops in Missing: every monster, then every drop it has. A drop the lookup doesn't contain becomes `$\"{monster.id} drops {drop}, which isn't an item.\"`.",
                Solution = """
                    using Emberfall.Rules;

                    Dictionary<string, ItemRow> items = new()
                    {
                        ["item.pelt.wolf"] = new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                        ["item.charm.fang"] = new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                    };
                    List<MonsterRow> monsters =
                    [
                        new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf", "item.charm.fangs"] },
                        new MonsterRow { id = "mon.rat.cellar", drops = ["item.tail.rat"] },
                    ];

                    List<string> missing = ContentLinks.Missing(monsters, items);
                    foreach (string problem in missing)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{missing.Count} missing references.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public List<string> drops = new List<string>();
                        }

                        public static class ContentLinks
                        {
                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: load, check, follow",
                Prompt = """
                    Without looking back, write `ItemRow`, `MonsterRow` with its `drops`, and `ContentLinks` with `ItemsById` and `Missing`, in namespace Emberfall.Rules. The items are the wolf pelt (`item.pelt.wolf`) and the boar tusk (`item.tusk.boar`); the grey wolf drops the pelt and the tusked boar the tusk. Check every reference first. If none is missing, print `All references found.` and then each monster's drops by name:

                    ```text
                    All references found.
                    Grey wolf drops Wolf pelt
                    Tusked boar drops Boar tusk
                    ```
                    """,
                ExpectedOutput = """
                    All references found.
                    Grey wolf drops Wolf pelt
                    Tusked boar drops Boar tusk
                    """,
                MustContain = ["namespace Emberfall.Rules", "ContentLinks.ItemsById(", "ContentLinks.Missing(", ".Count == 0"],
                MustNotContain = ["drops Wolf pelt", "drops Boar tusk"],
                Hint = "Build the lookup, then call Missing. Only inside `if (missing.Count == 0)` do you follow each drop with `itemsById[drop].name`.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                        new ItemRow { id = "item.tusk.boar", name = "Boar tusk" },
                    ];
                    List<MonsterRow> monsters =
                    [
                        new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf"] },
                        new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar", drops = ["item.tusk.boar"] },
                    ];

                    Dictionary<string, ItemRow> itemsById = ContentLinks.ItemsById(items);
                    List<string> missing = ContentLinks.Missing(monsters, itemsById);
                    if (missing.Count == 0)
                    {
                        Console.WriteLine("All references found.");
                        foreach (MonsterRow monster in monsters)
                        {
                            foreach (string drop in monster.drops)
                            {
                                Console.WriteLine($"{monster.name} drops {itemsById[drop].name}");
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public List<string> drops = new List<string>();
                        }

                        public static class ContentLinks
                        {
                            public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                            {
                                Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                                foreach (ItemRow item in items)
                                {
                                    byId[item.id] = item;
                                }

                                return byId;
                            }

                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Not while loading",
                Prompt = """
                    This loader checks each monster's drops as the monster file arrives, before the item file is read, so a perfectly good drop is reported missing. Move the check so it runs once, after both files are in. It should then print:

                    ```text
                    Loaded 1 monster and 2 items.
                    0 missing references.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<MonsterRow> monsterFile = [new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf", "item.charm.fang"] }];
                    List<ItemRow> itemFile =
                    [
                        new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                        new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                    ];

                    List<MonsterRow> monsters = [];
                    List<ItemRow> items = [];
                    monsters.AddRange(monsterFile);
                    List<string> missing = ContentLinks.Missing(monsters, ContentLinks.ItemsById(items));
                    items.AddRange(itemFile);

                    Console.WriteLine($"Loaded {monsters.Count} monster and {items.Count} items.");
                    Console.WriteLine($"{missing.Count} missing references.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public List<string> drops = new List<string>();
                        }

                        public static class ContentLinks
                        {
                            public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                            {
                                Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                                foreach (ItemRow item in items)
                                {
                                    byId[item.id] = item;
                                }

                                return byId;
                            }

                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Loaded 1 monster and 2 items.
                    0 missing references.
                    """,
                MustContain = ["ContentLinks.Missing(monsters, ContentLinks.ItemsById(items))"],
                MustNotContain = ["Console.WriteLine(\"0 missing"],
                Hint = "Nothing else needs to change: swap the order of two lines, so the items are added before Missing looks for them.",
                Solution = """
                    using Emberfall.Rules;

                    List<MonsterRow> monsterFile = [new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf", "item.charm.fang"] }];
                    List<ItemRow> itemFile =
                    [
                        new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                        new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                    ];

                    List<MonsterRow> monsters = [];
                    List<ItemRow> items = [];
                    monsters.AddRange(monsterFile);
                    items.AddRange(itemFile);
                    List<string> missing = ContentLinks.Missing(monsters, ContentLinks.ItemsById(items));

                    Console.WriteLine($"Loaded {monsters.Count} monster and {items.Count} items.");
                    Console.WriteLine($"{missing.Count} missing references.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public List<string> drops = new List<string>();
                        }

                        public static class ContentLinks
                        {
                            public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                            {
                                Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                                foreach (ItemRow item in items)
                                {
                                    byId[item.id] = item;
                                }

                                return byId;
                            }

                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A shop's wares",
                Prompt = """
                    A shop is content too, and its wares are cross-references. Write `ItemRow` (id, name, price) and `ShopRow` (id, name, and `wares`, a List of item IDs starting empty) in namespace Emberfall.Rules. The items are rope (`item.rope.hemp`, 2 gold) and a lantern (`item.lantern.tin`, 8 gold). Brannoc's stall, `shop.stall.brannoc`, sells `item.rope.hemp`, `item.lantern.tin` and `item.torch.pitch`. Put the items in a lookup by ID, then print each ware, or a line for a ware that isn't an item:

                    ```text
                    Brannoc's stall:
                    - Rope: 2 gold
                    - Lantern: 8 gold
                    shop.stall.brannoc sells item.torch.pitch, which isn't an item.
                    ```
                    """,
                ExpectedOutput = """
                    Brannoc's stall:
                    - Rope: 2 gold
                    - Lantern: 8 gold
                    shop.stall.brannoc sells item.torch.pitch, which isn't an item.
                    """,
                MustContain = ["namespace Emberfall.Rules", "public class ShopRow", "public List<string> wares = new List<string>();", "TryGetValue("],
                MustNotContain = ["- Rope", "sells item.torch.pitch"],
                Hint = "`itemsById.TryGetValue(ware, out ItemRow? item)` both checks and finds (lesson 3.2.3), so each ware needs only one lookup.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.rope.hemp", name = "Rope", price = 2 },
                        new ItemRow { id = "item.lantern.tin", name = "Lantern", price = 8 },
                    ];
                    ShopRow stall = new ShopRow { id = "shop.stall.brannoc", name = "Brannoc's stall", wares = ["item.rope.hemp", "item.lantern.tin", "item.torch.pitch"] };

                    Dictionary<string, ItemRow> itemsById = [];
                    foreach (ItemRow item in items)
                    {
                        itemsById[item.id] = item;
                    }

                    Console.WriteLine($"{stall.name}:");
                    foreach (string ware in stall.wares)
                    {
                        if (itemsById.TryGetValue(ware, out ItemRow? item))
                        {
                            Console.WriteLine($"- {item.name}: {item.price} gold");
                        }
                        else
                        {
                            Console.WriteLine($"{stall.id} sells {ware}, which isn't an item.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public int price;
                        }

                        public class ShopRow
                        {
                            public string id = "";
                            public string name = "";
                            public List<string> wares = new List<string>();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "References, tested",
                Prompt = """
                    Write `ItemRow`, `MonsterRow` and `ContentLinks` (ItemsById and Missing) in namespace Emberfall.Rules, as the lesson has them, and NUnit tests in a class `ContentLinksTests`:

                    1. `Known_drops_are_not_missing`: a wolf that drops `item.pelt.wolf`, with the pelt in the items, has no missing references.
                    2. `A_typo_is_reported_with_both_ids`: a wolf that drops `item.pelt.wolff` gives exactly one problem, `mon.wolf.grey drops item.pelt.wolff, which isn't an item.`
                    3. `Every_missing_drop_is_reported`: a wolf that drops `item.a.one` and `item.b.two`, with no items at all, gives 2 problems.

                    ```text
                    Passed: ContentLinksTests.Known_drops_are_not_missing
                    Passed: ContentLinksTests.A_typo_is_reported_with_both_ids
                    Passed: ContentLinksTests.Every_missing_drop_is_reported
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ContentLinksTests.Known_drops_are_not_missing
                    Passed: ContentLinksTests.A_typo_is_reported_with_both_ids
                    Passed: ContentLinksTests.Every_missing_drop_is_reported
                    """,
                MustContain = ["using NUnit.Framework;", "ContentLinks.Missing(", "Is.EqualTo(\"mon.wolf.grey drops item.pelt.wolff, which isn't an item.\")", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Each test builds its own small lists of rows, calls Missing, and checks the result's Count, or its first line, `problems[0]`.",
                Solution = """
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentLinksTests
                    {
                        [Test]
                        public void Known_drops_are_not_missing()
                        {
                            List<string> problems = Check(["item.pelt.wolf"], ["item.pelt.wolf"]);

                            Assert.That(problems.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_typo_is_reported_with_both_ids()
                        {
                            List<string> problems = Check(["item.pelt.wolff"], ["item.pelt.wolf"]);

                            Assert.That(problems.Count, Is.EqualTo(1));
                            Assert.That(problems[0], Is.EqualTo("mon.wolf.grey drops item.pelt.wolff, which isn't an item."));
                        }

                        [Test]
                        public void Every_missing_drop_is_reported()
                        {
                            List<string> problems = Check(["item.a.one", "item.b.two"], []);

                            Assert.That(problems.Count, Is.EqualTo(2));
                        }

                        private static List<string> Check(List<string> drops, List<string> itemIds)
                        {
                            List<MonsterRow> monsters = [new MonsterRow { id = "mon.wolf.grey", drops = drops }];
                            List<ItemRow> items = itemIds.Select(id => new ItemRow { id = id }).ToList();
                            return ContentLinks.Missing(monsters, ContentLinks.ItemsById(items));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public List<string> drops = new List<string>();
                        }

                        public static class ContentLinks
                        {
                            public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                            {
                                Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                                foreach (ItemRow item in items)
                                {
                                    byId[item.id] = item;
                                }

                                return byId;
                            }

                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Who drops what",
                Prompt = """
                    A designer wants to know, for each item, which monsters drop it. Write `ItemRow` (id, name) and `MonsterRow` (id, name, drops) in namespace Emberfall.Rules. The items are the wolf pelt (`item.pelt.wolf`), the fang charm (`item.charm.fang`) and the boar tusk (`item.tusk.boar`). The grey wolf drops the pelt and the charm, the dire wolf (`mon.wolf.dire`) drops the pelt and `item.fang.dire`, and the tusked boar drops nothing yet.

                    Load everything into lookups first. Then build a `Dictionary<string, List<string>>` from each item's ID to the names of the monsters that drop it, reporting any drop that isn't an item. Finally print every item, in the items' order, with who drops it:

                    ```text
                    mon.wolf.dire drops item.fang.dire, which isn't an item.
                    Wolf pelt: Grey wolf, Dire wolf
                    Fang charm: Grey wolf
                    Boar tusk: nobody
                    ```
                    """,
                ExpectedOutput = """
                    mon.wolf.dire drops item.fang.dire, which isn't an item.
                    Wolf pelt: Grey wolf, Dire wolf
                    Fang charm: Grey wolf
                    Boar tusk: nobody
                    """,
                MustContain = ["namespace Emberfall.Rules", "Dictionary<string, List<string>>", "TryGetValue("],
                MustNotContain = ["Grey wolf, Dire wolf", "Boar tusk: nobody"],
                Hint = "Start the dictionary with an empty list for every item's ID. Then, for each monster's each drop, TryGetValue finds that item's list, to add the monster's name to, or tells you the drop isn't an item.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                        new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                        new ItemRow { id = "item.tusk.boar", name = "Boar tusk" },
                    ];
                    List<MonsterRow> monsters =
                    [
                        new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf", "item.charm.fang"] },
                        new MonsterRow { id = "mon.wolf.dire", name = "Dire wolf", drops = ["item.pelt.wolf", "item.fang.dire"] },
                        new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar" },
                    ];

                    Dictionary<string, List<string>> droppedBy = [];
                    foreach (ItemRow item in items)
                    {
                        droppedBy[item.id] = [];
                    }

                    foreach (MonsterRow monster in monsters)
                    {
                        foreach (string drop in monster.drops)
                        {
                            if (droppedBy.TryGetValue(drop, out List<string>? names))
                            {
                                names.Add(monster.name);
                            }
                            else
                            {
                                Console.WriteLine($"{monster.id} drops {drop}, which isn't an item.");
                            }
                        }
                    }

                    foreach (ItemRow item in items)
                    {
                        List<string> names = droppedBy[item.id];
                        Console.WriteLine($"{item.name}: {(names.Count == 0 ? "nobody" : string.Join(", ", names))}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public List<string> drops = new List<string>();
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.4.pc1",
                Title = "Drops by ID in Practice",
                Steps = """
                    1. In Practice, open Assets/Scripts/Rules/MonsterRow.cs and add a last field, `public List<string> drops = new List<string>();`, with `using System.Collections.Generic;` at the top beside `using System;`. Save.
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called ContentLinks, and replace everything in it with the first file below.
                    3. Replace everything in Assets/Scripts/Game/Bestiary.cs with the second file. Its Start checks every drop before it follows any. Save both, switch to Unity, and check the Console window has no red errors.
                    4. Open the Content scene and click Bestiary. Under Items, add two more rows: `item.pelt.wolf`, Wolf pelt, goods, common, 3; and `item.charm.fang`, Fang charm, trinket, rare, 4.
                    5. Open the grey wolf's row, and under its Drops click + twice: type `item.pelt.wolf` and `item.charm.fang`. Save the scene, press Play, read the Console window, and stop.
                    6. Change the second drop to `item.charm.fangs`, press Play again, and stop. Then put it back and save.

                    ```
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public static class ContentLinks
                        {
                            public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                            {
                                Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                                foreach (ItemRow item in items)
                                {
                                    byId[item.id] = item;
                                }

                                return byId;
                            }

                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class Bestiary : MonoBehaviour
                    {
                        [SerializeField] private List<MonsterRow> _monsters = new List<MonsterRow>();
                        [SerializeField] private List<ItemRow> _items = new List<ItemRow>();

                        void Start()
                        {
                            Dictionary<string, ItemRow> itemsById = ContentLinks.ItemsById(_items);
                            List<string> missing = ContentLinks.Missing(_monsters, itemsById);
                            if (missing.Count > 0)
                            {
                                foreach (string problem in missing)
                                {
                                    Debug.LogWarning(problem);
                                }

                                return;
                            }

                            foreach (MonsterRow monster in _monsters)
                            {
                                foreach (string drop in monster.drops)
                                {
                                    Debug.Log($"{monster.name} may drop {itemsById[drop].name}.");
                                }
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Each monster in the Inspector has a Drops list. The first Play logs `Grey wolf may drop Wolf pelt.` and `Grey wolf may drop Fang charm.`, and nothing for the rat and the boar, whose Drops are empty. With the typo, it logs only the yellow `mon.wolf.grey drops item.charm.fangs, which isn't an item.`, and follows no drop at all.
                    """,
                Troubleshooting = """
                    - A red KeyNotFoundException: Start follows drops before checking them. Compare it with the file: the check, and its return, come first.
                    - The wolf's drops are reported missing though you typed them: an ID differs by a letter or a space between the drop and the item's Id box. IDs must match exactly.
                    - `The type or namespace name 'List<>' could not be found`: MonsterRow.cs is missing `using System.Collections.Generic;`.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.4.d1",
                Prompt = """
                    Every drop here is a real item, but the check reports all three missing:

                    ```text
                    mon.wolf.grey drops item.pelt.wolf, which isn't an item.
                    mon.wolf.grey drops item.charm.fang, which isn't an item.
                    mon.boar.tusked drops item.tusk.boar, which isn't an item.
                    3 missing references.
                    ```

                    Fix the rules so it prints:

                    ```text
                    0 missing references.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                        new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                        new ItemRow { id = "item.tusk.boar", name = "Boar tusk" },
                    ];
                    List<MonsterRow> monsters =
                    [
                        new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf", "item.charm.fang"] },
                        new MonsterRow { id = "mon.boar.tusked", drops = ["item.tusk.boar"] },
                    ];

                    List<string> missing = ContentLinks.Missing(monsters, ContentLinks.ItemsById(items));
                    foreach (string problem in missing)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{missing.Count} missing references.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public List<string> drops = new List<string>();
                        }

                        public static class ContentLinks
                        {
                            public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                            {
                                Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                                foreach (ItemRow item in items)
                                {
                                    byId[item.name] = item;
                                }

                                return byId;
                            }

                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0 missing references.",
                Hint = "Missing looks each drop up by ID. What is the lookup keyed by?",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" },
                        new ItemRow { id = "item.charm.fang", name = "Fang charm" },
                        new ItemRow { id = "item.tusk.boar", name = "Boar tusk" },
                    ];
                    List<MonsterRow> monsters =
                    [
                        new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf", "item.charm.fang"] },
                        new MonsterRow { id = "mon.boar.tusked", drops = ["item.tusk.boar"] },
                    ];

                    List<string> missing = ContentLinks.Missing(monsters, ContentLinks.ItemsById(items));
                    foreach (string problem in missing)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{missing.Count} missing references.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public List<string> drops = new List<string>();
                        }

                        public static class ContentLinks
                        {
                            public static Dictionary<string, ItemRow> ItemsById(List<ItemRow> items)
                            {
                                Dictionary<string, ItemRow> byId = new Dictionary<string, ItemRow>();
                                foreach (ItemRow item in items)
                                {
                                    byId[item.id] = item;
                                }

                                return byId;
                            }

                            public static List<string> Missing(List<MonsterRow> monsters, Dictionary<string, ItemRow> items)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!items.ContainsKey(drop))
                                        {
                                            problems.Add($"{monster.id} drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a cross-reference?",
                null,
                ["One piece of content naming another by its ID, such as a monster's drops listing item IDs", "A copy of one row inside another", "A link Unity makes when you drag an asset", "Two rows with the same ID"],
                0,
                "The wolf's row names its pelt by ID. Following that ID finds the pelt's own row, where its details live."),
            new QuizQuestion(
                "Why check cross-references only once everything is loaded?",
                null,
                ["Content arrives in pieces, so a row checked early can name one that just hasn't arrived yet", "Checking is slow, so it's best left to the end of the game", "Dictionaries can't be read while they're being filled", "Unity won't allow it in Awake"],
                0,
                "Load every row of every kind first. Then a missing ID really is missing, not just late."),
            new QuizQuestion(
                "A drop names item.pelt.wolff, a typo. When should the game find out?",
                null,
                ["As it starts, when every reference is checked, with a line naming the monster and the bad ID", "When a player kills the wolf and the loot is rolled", "Never: the wolf just drops nothing", "When the file is saved"],
                0,
                "Checked at start-up, the typo is a clear message. Found during play, it's a KeyNotFoundException in the middle of a fight."),
            new QuizQuestion(
                "Why does a monster hold its drops as IDs rather than copies of the item rows?",
                null,
                ["So each item's details live in one place, and a file can write them down as text", "Copies take longer to type", "IDs are faster to print", "Unity can't save a List of rows"],
                0,
                "A copy would go stale when the item changed. An ID always finds the item's current row."),
        ],
        RecapCards =
        [
            new RecapCard("6.8.4.c1", "What is a cross-reference?", "One piece of content naming another by its ID, such as a loot table listing item IDs."),
            new RecapCard("6.8.4.c2", "In what order do you load content and follow its references?", "Load every row of every kind into lookups first, check every reference once, and only then follow them."),
            new RecapCard("6.8.4.c3", "What should a missing reference report?", "The row that holds it and the ID it names, such as `mon.wolf.grey drops item.pelt.wolff, which isn't an item.`"),
            new RecapCard("6.8.4.c4", "How do you follow a cross-reference quickly?", "Look its ID up in a Dictionary from ID to row."),
        ],
    };

    private static LessonContent LoadingContentFromJsonFiles() => new()
    {
        LessonId = "6.8.5",
        Concept = """"
            So far the rows have been written in code, or typed into the Inspector. Either way, changing one means opening Unity. Emberfall's content belongs in files the game reads as it starts, which a designer can edit in any text editor, and a player's mod can add to.

            **StreamingAssets** is a Unity folder whose files are copied into the built game exactly as they are, for files it reads while running, such as JSON content. It must be called exactly that, and sit at the top of Assets: Assets/StreamingAssets. Unity's other assets are turned into its own formats as the game is built; files in StreamingAssets aren't touched. `Application.streamingAssetsPath` (lesson 5.7.6) says where the folder is, in the Editor and in the built game alike.

            **Why you'd want it.** A writer fixes a monster's tell, saves the file, and presses Play: the game reads the new words, and no code was compiled. In the built game the files sit beside it, so content can be checked, compared in Git line by line, and changed without Unity at all.

            Think of a theatre. The actors and the stage are built once; the script is handed out fresh before every performance. Change a line in the script, and tonight's show uses it, with the same actors on the same stage.

            **The file's shape.** JsonUtility can't read a list on its own (lesson 5.7.6), so a content file is an object holding lists, one for each kind of content, with keys spelled exactly as the template's fields:

            ```text
            {
              "items": [
                { "id": "item.pelt.wolf", "name": "Wolf pelt" },
                { "id": "item.charm.fang", "name": "Fang charm" }
              ]
            }
            ```

            On the C# side that's a ContentFile, with a list for each kind. One class fits every content file: a file of items leaves the monsters list empty.

            **The smallest program:**

            ```
            using Emberfall.Rules;
            using Sharpen.Engine;

            string folder = Path.Combine(Application.streamingAssetsPath, "Content");
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "items.json"), """
                {
                  "items": [
                    { "id": "item.pelt.wolf", "name": "Wolf pelt" },
                    { "id": "item.charm.fang", "name": "Fang charm" }
                  ]
                }
                """);

            new GameObject("Content Loader").AddComponent<ContentLoader>();
            Application.Run();

            public class ContentLoader : MonoBehaviour
            {
                void Awake()
                {
                    string path = Path.Combine(Application.streamingAssetsPath, "Content", "items.json");
                    ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                    ContentDatabase content = new ContentDatabase(file);
                    Debug.Log($"Loaded {content.ItemCount} items.");
                    Debug.Log($"item.charm.fang is the {content.Item("item.charm.fang").name}.");
                }
            }

            namespace Emberfall.Rules
            {
                [Serializable]
                public class ItemRow
                {
                    public string id = "";
                    public string name = "";
                }

                [Serializable]
                public class ContentFile
                {
                    public List<ItemRow> items = new List<ItemRow>();
                }

                public class ContentDatabase
                {
                    private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                    public ContentDatabase(ContentFile content)
                    {
                        foreach (ItemRow item in content.items)
                        {
                            _items[item.id] = item;
                        }
                    }

                    public int ItemCount => _items.Count;

                    public ItemRow Item(string id) =>
                        _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");
                }
            }
            ```

            ```text
            Loaded 2 items.
            item.charm.fang is the Fang charm.
            ```

            **Piece by piece:**

            - The first lines stand for the file you'd save in Assets/StreamingAssets/Content at your PC. On your phone, `Application.streamingAssetsPath` is the program's own folder, which starts empty in a check, so the program writes the file before it reads it.
            - The loader reads in Awake. Unity calls every Awake in a scene before any Start (lesson 5.4.2), so the content is there before any other script's Start asks for it.
            - `Path.Combine` (lesson 4.7.1) builds the path from the folder Unity gives you, never from a path typed in: a built game keeps StreamingAssets somewhere else.
            - FromJson makes a ContentFile and fills its list, as lesson 5.7.6's tasks did in Unity.
            - ContentDatabase is a rule: it puts the rows into a Dictionary by ID, the lookup of lesson 6.8.4, and gives one back with Item. An ID that isn't there is a bug in the code that asked, so Item throws a KeyNotFoundException that names the ID (a throw expression, lesson 4.1.6), rather than the Dictionary's vaguer one.

            **The rules:**

            1. The game's content files go in Assets/StreamingAssets, here in a Content folder inside it.
            2. A file is a JSON object holding lists, with keys spelled exactly as the template's fields.
            3. Read every file in Awake, at start-up, with File.ReadAllText and JsonUtility.FromJson.
            4. Put the rows into lookups by ID; check their cross-references (lesson 6.8.4); then let the game ask the lookups.
            5. Build every path from `Application.streamingAssetsPath` with Path.Combine.

            **Common mistakes:**

            - A file that's a bare list, `[ ... ]`. JsonUtility throws an ArgumentException: it needs an object round the list.
            - A key that doesn't match its field exactly, such as `"Name"` for name. JsonUtility skips it, and the field keeps its starting value, with no error at all. Lesson 6.8.6 catches what that leaves behind.
            - Loading in Start. Another script's Start may run first and find nothing loaded.
            - Typing `"Assets/StreamingAssets/..."` as a path. It works in the Editor and fails in the built game.
            - Writing files into StreamingAssets while the game runs. Unity's manual says it's read-only in a built game; files the game writes belong somewhere else, which is lesson 6.8.9.
            """",
        UnderTheHood = """
            **What the build does.** When Unity builds the game, it turns scenes, prefabs and assets into its own packed files, which nothing but Unity can read. The StreamingAssets folder is copied across as it is. On Windows, which is Emberfall's platform, the files can then be read with ordinary file code such as File.ReadAllText. Unity's manual warns that on Android and the web the folder is a web address instead, read with UnityWebRequest; Emberfall is for PC only, so that never comes up.

            **What JsonUtility does with a key.** Unity's docs say FromJson makes the object, then fills each field the JSON has a value for. A key with no field to match is ignored, and a field with no key keeps the value its initializer gave it. So a misspelt key is silent: `"nmae": "Wolf pelt"` leaves the name as `""`. That's why every text field starts at `""`, and why loaded content is checked.

            **Why one ContentFile class.** Every file has the same shape, so one class reads them all. The loader reads several files into several ContentFiles and adds their lists together before building the lookups, so it doesn't matter which file a row came from. That's the first step of lesson 6.8.4: everything in, then the links.

            **Why load once.** The files are read once, as the game starts, and the lookups kept for the whole session. A loot roll or a shop's screen then asks a Dictionary, which answers at once, instead of reading a file.
            """,
        Examples =
        [
            new WorkedExample(
                "Items from a file",
                """"
                using Emberfall.Rules;
                using Sharpen.Engine;

                string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                Directory.CreateDirectory(folder);
                File.WriteAllText(Path.Combine(folder, "items.json"), """
                    {
                      "items": [
                        { "id": "item.pelt.wolf", "name": "Wolf pelt" },
                        { "id": "item.charm.fang", "name": "Fang charm" },
                        { "id": "item.tusk.boar", "name": "Boar tusk" }
                      ]
                    }
                    """);

                new GameObject("Content Loader").AddComponent<ContentLoader>();
                Application.Run();

                public class ContentLoader : MonoBehaviour
                {
                    void Awake()
                    {
                        string path = Path.Combine(Application.streamingAssetsPath, "Content", "items.json");
                        ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                        ContentDatabase content = new ContentDatabase(file);
                        Debug.Log($"Loaded {content.ItemCount} items.");
                        Debug.Log($"item.tusk.boar is the {content.Item("item.tusk.boar").name}.");
                    }
                }

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    [Serializable]
                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                    }

                    public class ContentDatabase
                    {
                        private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                        public ContentDatabase(ContentFile content)
                        {
                            foreach (ItemRow item in content.items)
                            {
                                _items[item.id] = item;
                            }
                        }

                        public int ItemCount => _items.Count;

                        public ItemRow Item(string id) =>
                            _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");
                    }
                }
                """",
                """
                This logs:

                ```text
                Loaded 3 items.
                item.tusk.boar is the Boar tusk.
                ```

                The set-up lines write the file and add the loader; its Awake runs as it's added, reads the file, and builds the lookup. The tusk is found by ID, in one step, however many items there are.

                **Try this:** change the tusk's name in the file text to `Yellowed boar tusk` and run it again. The log changes, and the code doesn't.
                """),
            new WorkedExample(
                "Two files, one database, and a script that uses it",
                """"
                using Emberfall.Rules;
                using Sharpen.Engine;

                string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                Directory.CreateDirectory(folder);
                File.WriteAllText(Path.Combine(folder, "items.json"), """
                    {
                      "items": [
                        { "id": "item.pelt.wolf", "name": "Wolf pelt" },
                        { "id": "item.charm.fang", "name": "Fang charm" }
                      ]
                    }
                    """);
                File.WriteAllText(Path.Combine(folder, "monsters.json"), """
                    {
                      "monsters": [
                        { "id": "mon.wolf.grey", "name": "Grey wolf", "drops": ["item.pelt.wolf", "item.charm.fang"] },
                        { "id": "mon.rat.cellar", "name": "Cellar rat" }
                      ]
                    }
                    """);

                ContentLoader loader = new GameObject("Content Loader").AddComponent<ContentLoader>();
                Encounter encounter = new GameObject("Encounter").AddComponent<Encounter>();
                encounter.Loader = loader;
                encounter.MonsterId = "mon.wolf.grey";
                Application.Run();

                public class ContentLoader : MonoBehaviour
                {
                    public ContentDatabase? Content { get; private set; }

                    void Awake()
                    {
                        ContentFile all = new ContentFile();
                        foreach (string fileName in new[] { "items.json", "monsters.json" })
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                            ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            all.items.AddRange(file.items);
                            all.monsters.AddRange(file.monsters);
                        }

                        Content = new ContentDatabase(all);
                        Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                    }
                }

                public class Encounter : MonoBehaviour
                {
                    public ContentLoader? Loader;
                    public string MonsterId = "";

                    void Start()
                    {
                        if (Loader == null || Loader.Content == null)
                        {
                            Debug.LogError($"{name} has no content to read. Link its loader.");
                            return;
                        }

                        MonsterRow monster = Loader.Content.Monster(MonsterId);
                        Debug.Log($"A {monster.name} blocks the path.");
                        foreach (string drop in monster.drops)
                        {
                            Debug.Log($"It might drop: {Loader.Content.Item(drop).name}");
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    [Serializable]
                    public class MonsterRow
                    {
                        public string id = "";
                        public string name = "";
                        public List<string> drops = new List<string>();
                    }

                    [Serializable]
                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }

                    public class ContentDatabase
                    {
                        private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                        private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                        public ContentDatabase(ContentFile content)
                        {
                            foreach (ItemRow item in content.items)
                            {
                                _items[item.id] = item;
                            }

                            foreach (MonsterRow monster in content.monsters)
                            {
                                _monsters[monster.id] = monster;
                            }
                        }

                        public int ItemCount => _items.Count;

                        public int MonsterCount => _monsters.Count;

                        public ItemRow Item(string id) =>
                            _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                        public MonsterRow Monster(string id) =>
                            _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");
                    }
                }
                """",
                """
                This logs:

                ```text
                Loaded 2 items and 2 monsters.
                A Grey wolf blocks the path.
                It might drop: Wolf pelt
                It might drop: Fang charm
                ```

                The loader reads both files in Awake and adds their lists together, so the lookups are built from everything: items from one file, monsters from the other. The rat's row has no `"drops"` key, so its list keeps its starting value, empty. The Encounter only reads the content in Start, after every Awake, and follows the wolf's drops by ID. In Unity, its Loader link would be dragged in the Inspector and its monster's ID typed there; the set-up lines stand for both.

                **Try this:** set the encounter's MonsterId to `mon.rat.cellar`. It logs one line, `A Cellar rat blocks the path.`, because the rat drops nothing.
                """),
            new WorkedExample(
                "A key that doesn't match",
                """"
                using Emberfall.Rules;
                using Sharpen.Engine;

                ContentFile file = JsonUtility.FromJson<ContentFile>("""
                    {
                      "items": [
                        { "id": "item.pelt.wolf", "Name": "Wolf pelt" },
                        { "ID": "item.charm.fang", "name": "Fang charm" }
                      ]
                    }
                    """);

                foreach (ItemRow item in file.items)
                {
                    Debug.Log($"id \"{item.id}\", name \"{item.name}\"");
                }

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    [Serializable]
                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                    }
                }
                """",
                """
                This logs:

                ```text
                id "item.pelt.wolf", name ""
                id "", name "Fang charm"
                ```

                Two rows, two capital letters, two silent losses. `"Name"` isn't `name`, so the pelt's name keeps its starting value; `"ID"` isn't `id`, so the charm has no ID at all. Nothing throws, nothing warns. The text goes straight to FromJson here, with no file, because the point is JsonUtility's matching, not where the text came from.

                **Try this:** put a third row in with both keys spelled right. It loads fully. Then think about what the game would do with an item whose ID is `""`: lesson 6.8.6 makes sure it never gets that far.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """"
                using Emberfall.Rules;
                using Sharpen.Engine;

                ContentFile file = JsonUtility.FromJson<ContentFile>("""{ "items": [ { "id": "item.pelt.wolf", "name": "Wolf pelt", "price": 5 } ] }""");
                Debug.Log($"{file.items.Count} item, {file.monsters.Count} monsters");

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    [Serializable]
                    public class MonsterRow
                    {
                        public string id = "";
                    }

                    [Serializable]
                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }
                }
                """",
                "What does this log?",
                ["1 item, 0 monsters", "It throws: ItemRow has no price field", "It throws: the file has no monsters key", "1 item, 1 monsters"],
                0,
                "A key with no field, price, is ignored. A field with no key, monsters, keeps its starting value, an empty list. JsonUtility complains about neither."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                ContentFile file = new ContentFile();
                file.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" });
                ContentDatabase content = new ContentDatabase(file);

                try
                {
                    Console.WriteLine(content.Item("item.pelt.wolff").name);
                }
                catch (KeyNotFoundException exception)
                {
                    Console.WriteLine(exception.Message);
                }

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                    }

                    public class ContentDatabase
                    {
                        private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                        public ContentDatabase(ContentFile content)
                        {
                            foreach (ItemRow item in content.items)
                            {
                                _items[item.id] = item;
                            }
                        }

                        public ItemRow Item(string id) =>
                            _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");
                    }
                }
                """,
                "What does this print?",
                ["There's no item item.pelt.wolff.", "Wolf pelt", "Nothing: the lookup gives back null", "The given key was not present in the dictionary."],
                0,
                "TryGetValue fails, so the throw expression throws ContentDatabase's own KeyNotFoundException, whose message names the ID that was asked for."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A third item in the file",
                Prompt = """
                    The content file holds two items. Add a third to its text, `{ "id": "item.tusk.boar", "name": "Boar tusk" }`, after the fang charm, with a comma after the charm's row. Change no code, and it logs:

                    ```text
                    Loaded 3 items.
                    item.tusk.boar is the Boar tusk.
                    ```
                    """,
                StarterCode = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt" },
                            { "id": "item.charm.fang", "name": "Fang charm" }
                          ]
                        }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", "items.json");
                            ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            ContentDatabase content = new ContentDatabase(file);
                            Debug.Log($"Loaded {content.ItemCount} items.");
                            if (content.Has("item.tusk.boar"))
                            {
                                Debug.Log($"item.tusk.boar is the {content.Item("item.tusk.boar").name}.");
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    _items[item.id] = item;
                                }
                            }

                            public int ItemCount => _items.Count;

                            public bool Has(string id) => _items.ContainsKey(id);

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");
                        }
                    }
                    """",
                ExpectedOutput = """
                    Loaded 3 items.
                    item.tusk.boar is the Boar tusk.
                    """,
                MustContain = ["{ \"id\": \"item.tusk.boar\", \"name\": \"Boar tusk\" }"],
                MustNotContain = ["Debug.Log(\"Loaded 3", "new ItemRow"],
                Hint = "Only the JSON text changes. Rows in a list are separated by commas, with none after the last.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt" },
                            { "id": "item.charm.fang", "name": "Fang charm" },
                            { "id": "item.tusk.boar", "name": "Boar tusk" }
                          ]
                        }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", "items.json");
                            ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            ContentDatabase content = new ContentDatabase(file);
                            Debug.Log($"Loaded {content.ItemCount} items.");
                            if (content.Has("item.tusk.boar"))
                            {
                                Debug.Log($"item.tusk.boar is the {content.Item("item.tusk.boar").name}.");
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    _items[item.id] = item;
                                }
                            }

                            public int ItemCount => _items.Count;

                            public bool Has(string id) => _items.ContainsKey(id);

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Read a file of monsters",
                Prompt = """"
                    Write `MonsterRow` (id, name, health) and `ContentFile` (with a `monsters` list) in namespace Emberfall.Rules, both `[Serializable]`. In the set-up lines, make the folder `Content` in `Application.streamingAssetsPath` and write this to `monsters.json` there:

                    ```text
                    {
                      "monsters": [
                        { "id": "mon.wolf.grey", "name": "Grey wolf", "health": 60 },
                        { "id": "mon.rat.cellar", "name": "Cellar rat", "health": 40 }
                      ]
                    }
                    ```

                    Then read it back with File.ReadAllText and JsonUtility.FromJson, and log each monster:

                    ```text
                    mon.wolf.grey: Grey wolf, 60 health
                    mon.rat.cellar: Cellar rat, 40 health
                    ```
                    """",
                ExpectedOutput = """
                    mon.wolf.grey: Grey wolf, 60 health
                    mon.rat.cellar: Cellar rat, 40 health
                    """,
                MustContain = ["using Sharpen.Engine;", "Application.streamingAssetsPath", "File.ReadAllText(", "JsonUtility.FromJson<ContentFile>(", "[Serializable]"],
                MustNotContain = ["mon.wolf.grey: Grey", "60 health\""],
                Hint = "Keep the path in a variable, `Path.Combine(folder, \"monsters.json\")`, so writing and reading use the same one. A raw string holds the file's text as it looks.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    string path = Path.Combine(folder, "monsters.json");
                    File.WriteAllText(path, """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "health": 60 },
                            { "id": "mon.rat.cellar", "name": "Cellar rat", "health": 40 }
                          ]
                        }
                        """);

                    ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                    foreach (MonsterRow monster in file.monsters)
                    {
                        Debug.Log($"{monster.id}: {monster.name}, {monster.health} health");
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int health;
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The lookup, without Unity",
                Prompt = """
                    ContentDatabase is a rule, so it needs no engine. In a plain program, write `ItemRow` (id, name), `ContentFile` (an `items` list) and `ContentDatabase` in namespace Emberfall.Rules. The database puts every row into a Dictionary by ID, and has `ItemCount` and `Item(string id)`, which throws a KeyNotFoundException with the message `There's no item ` and the ID when it isn't there. Fill a ContentFile in code with the wolf pelt and the boar tusk, build the database, and print:

                    ```text
                    2 items.
                    item.tusk.boar: Boar tusk
                    There's no item item.tusk.bear.
                    ```

                    The last line is the message of the exception thrown by asking for `item.tusk.bear`, caught with try and catch.
                    """,
                ExpectedOutput = """
                    2 items.
                    item.tusk.boar: Boar tusk
                    There's no item item.tusk.bear.
                    """,
                MustContain = ["namespace Emberfall.Rules", "public class ContentDatabase", "TryGetValue(", "throw new KeyNotFoundException(", "catch (KeyNotFoundException"],
                MustNotContain = ["Sharpen.Engine", "Console.WriteLine(\"There's"],
                Hint = "Item is one line: `_items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($\"There's no item {id}.\")`. The program prints `exception.Message` in the catch.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile file = new ContentFile();
                    file.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" });
                    file.items.Add(new ItemRow { id = "item.tusk.boar", name = "Boar tusk" });
                    ContentDatabase content = new ContentDatabase(file);

                    Console.WriteLine($"{content.ItemCount} items.");
                    Console.WriteLine($"item.tusk.boar: {content.Item("item.tusk.boar").name}");
                    try
                    {
                        Console.WriteLine(content.Item("item.tusk.bear").name);
                    }
                    catch (KeyNotFoundException exception)
                    {
                        Console.WriteLine(exception.Message);
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    _items[item.id] = item;
                                }
                            }

                            public int ItemCount => _items.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Load in Awake",
                Prompt = """
                    The encounter finds nothing to read, because the loader loads in Start, and on your phone the encounter's Start happens to run first. In Unity, which of two Starts runs first isn't promised at all. Make the loader load in Awake, which always runs before any Start, so it logs:

                    ```text
                    Loaded 1 monster.
                    A Grey wolf blocks the path.
                    ```
                    """,
                StarterCode = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "monsters.json"), """
                        { "monsters": [ { "id": "mon.wolf.grey", "name": "Grey wolf" } ] }
                        """);

                    Encounter encounter = new GameObject("Encounter").AddComponent<Encounter>();
                    encounter.Loader = new GameObject("Content Loader").AddComponent<ContentLoader>();
                    encounter.MonsterId = "mon.wolf.grey";
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase? Content { get; private set; }

                        void Start()
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", "monsters.json");
                            Content = new ContentDatabase(JsonUtility.FromJson<ContentFile>(File.ReadAllText(path)));
                            Debug.Log($"Loaded {Content.MonsterCount} monster.");
                        }
                    }

                    public class Encounter : MonoBehaviour
                    {
                        public ContentLoader? Loader;
                        public string MonsterId = "";

                        void Start()
                        {
                            if (Loader == null || Loader.Content == null)
                            {
                                Debug.Log("There's no content to read yet.");
                                return;
                            }

                            Debug.Log($"A {Loader.Content.Monster(MonsterId).name} blocks the path.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    _monsters[monster.id] = monster;
                                }
                            }

                            public int MonsterCount => _monsters.Count;

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");
                        }
                    }
                    """",
                ExpectedOutput = """
                    Loaded 1 monster.
                    A Grey wolf blocks the path.
                    """,
                MustContain = ["void Awake()"],
                MustNotContain = ["Debug.Log(\"A Grey"],
                Hint = "Only one word changes: the name of the loader's method.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "monsters.json"), """
                        { "monsters": [ { "id": "mon.wolf.grey", "name": "Grey wolf" } ] }
                        """);

                    Encounter encounter = new GameObject("Encounter").AddComponent<Encounter>();
                    encounter.Loader = new GameObject("Content Loader").AddComponent<ContentLoader>();
                    encounter.MonsterId = "mon.wolf.grey";
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase? Content { get; private set; }

                        void Awake()
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", "monsters.json");
                            Content = new ContentDatabase(JsonUtility.FromJson<ContentFile>(File.ReadAllText(path)));
                            Debug.Log($"Loaded {Content.MonsterCount} monster.");
                        }
                    }

                    public class Encounter : MonoBehaviour
                    {
                        public ContentLoader? Loader;
                        public string MonsterId = "";

                        void Start()
                        {
                            if (Loader == null || Loader.Content == null)
                            {
                                Debug.Log("There's no content to read yet.");
                                return;
                            }

                            Debug.Log($"A {Loader.Content.Monster(MonsterId).name} blocks the path.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    _monsters[monster.id] = monster;
                                }
                            }

                            public int MonsterCount => _monsters.Count;

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the content loader",
                Prompt = """"
                    Without looking back, write the whole loader. In namespace Emberfall.Rules: `ItemRow` (id, name), `MonsterRow` (id, name, drops), `ContentFile` with both lists, and `ContentDatabase` with ItemCount, MonsterCount, Item and Monster. A `ContentLoader` script reads `items.json` and `monsters.json` from the Content folder in StreamingAssets in its Awake, adds their lists together, builds the database, logs the counts, then logs the grey wolf's drops by name. The set-up lines write these two files first:

                    ```text
                    { "items": [ { "id": "item.pelt.wolf", "name": "Wolf pelt" }, { "id": "item.charm.fang", "name": "Fang charm" } ] }
                    { "monsters": [ { "id": "mon.wolf.grey", "name": "Grey wolf", "drops": ["item.pelt.wolf", "item.charm.fang"] }, { "id": "mon.rat.cellar", "name": "Cellar rat" } ] }
                    ```

                    It logs:

                    ```text
                    Loaded 2 items and 2 monsters.
                    Grey wolf drops Wolf pelt
                    Grey wolf drops Fang charm
                    ```
                    """",
                ExpectedOutput = """
                    Loaded 2 items and 2 monsters.
                    Grey wolf drops Wolf pelt
                    Grey wolf drops Fang charm
                    """,
                MustContain = ["void Awake()", "Application.streamingAssetsPath", "JsonUtility.FromJson<ContentFile>(", "AddRange(", "public class ContentDatabase"],
                MustNotContain = ["drops Wolf pelt", "Loaded 2 items and 2"],
                Hint = "Loop over the two file names, reading each into a ContentFile and adding its lists to one ContentFile with AddRange. Build the database from that, then ask it for the wolf and each of its drops.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "items.json"), """
                        { "items": [ { "id": "item.pelt.wolf", "name": "Wolf pelt" }, { "id": "item.charm.fang", "name": "Fang charm" } ] }
                        """);
                    File.WriteAllText(Path.Combine(folder, "monsters.json"), """
                        { "monsters": [ { "id": "mon.wolf.grey", "name": "Grey wolf", "drops": ["item.pelt.wolf", "item.charm.fang"] }, { "id": "mon.rat.cellar", "name": "Cellar rat" } ] }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            ContentDatabase content = new ContentDatabase(all);
                            Debug.Log($"Loaded {content.ItemCount} items and {content.MonsterCount} monsters.");
                            MonsterRow wolf = content.Monster("mon.wolf.grey");
                            foreach (string drop in wolf.drops)
                            {
                                Debug.Log($"{wolf.name} drops {content.Item(drop).name}");
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public List<string> drops = new List<string>();
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    _items[item.id] = item;
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    _monsters[monster.id] = monster;
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The database, tested",
                Prompt = """
                    Write `ItemRow` (id, name), `ContentFile` (items) and `ContentDatabase` (ItemCount and Item) in namespace Emberfall.Rules, and NUnit tests in a class `ContentDatabaseTests`. A [SetUp] method builds a database from a ContentFile holding the wolf pelt and the fang charm, kept in a field that starts as `null!`.

                    1. `Every_row_is_counted`: ItemCount is 2.
                    2. `An_item_is_found_by_its_id`: Item("item.charm.fang") has the name Fang charm.
                    3. `An_unknown_id_throws`: Item("item.charm.fangs") throws a KeyNotFoundException, checked with `Assert.Throws<KeyNotFoundException>`.

                    ```text
                    Passed: ContentDatabaseTests.Every_row_is_counted
                    Passed: ContentDatabaseTests.An_item_is_found_by_its_id
                    Passed: ContentDatabaseTests.An_unknown_id_throws
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ContentDatabaseTests.Every_row_is_counted
                    Passed: ContentDatabaseTests.An_item_is_found_by_its_id
                    Passed: ContentDatabaseTests.An_unknown_id_throws
                    """,
                MustContain = ["using NUnit.Framework;", "[SetUp]", "Assert.Throws<KeyNotFoundException>(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "In the throws test, wrap the call in a lambda: `Assert.Throws<KeyNotFoundException>(() => _content.Item(\"item.charm.fangs\"));`.",
                Solution = """
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentDatabaseTests
                    {
                        private ContentDatabase _content = null!;

                        [SetUp]
                        public void BuildTheDatabase()
                        {
                            ContentFile file = new ContentFile();
                            file.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" });
                            file.items.Add(new ItemRow { id = "item.charm.fang", name = "Fang charm" });
                            _content = new ContentDatabase(file);
                        }

                        [Test]
                        public void Every_row_is_counted()
                        {
                            Assert.That(_content.ItemCount, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_item_is_found_by_its_id()
                        {
                            Assert.That(_content.Item("item.charm.fang").name, Is.EqualTo("Fang charm"));
                        }

                        [Test]
                        public void An_unknown_id_throws()
                        {
                            Assert.Throws<KeyNotFoundException>(() => _content.Item("item.charm.fangs"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    _items[item.id] = item;
                                }
                            }

                            public int ItemCount => _items.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Keys that match",
                Prompt = """"
                    A designer wrote this file by hand, with capitals on two keys, so two monsters load with blanks and the program logs:

                    ```text
                    mon.wolf.grey: "", 60 health
                    "": Cellar rat, 40 health
                    ```

                    Mend the file's text, not the code, so every key matches its field and it logs:

                    ```text
                    mon.wolf.grey: "Grey wolf", 60 health
                    "mon.rat.cellar": Cellar rat, 40 health
                    ```

                    The program puts quote marks round the wolf's name and the rat's ID, so a blank shows as `""`.
                    """",
                StarterCode = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    ContentFile file = JsonUtility.FromJson<ContentFile>("""
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "Name": "Grey wolf", "health": 60 },
                            { "Id": "mon.rat.cellar", "name": "Cellar rat", "health": 40 }
                          ]
                        }
                        """);

                    MonsterRow wolf = file.monsters[0];
                    MonsterRow rat = file.monsters[1];
                    Debug.Log($"{wolf.id}: \"{wolf.name}\", {wolf.health} health");
                    Debug.Log($"\"{rat.id}\": {rat.name}, {rat.health} health");

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int health;
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }
                    }
                    """",
                ExpectedOutput = """
                    mon.wolf.grey: "Grey wolf", 60 health
                    "mon.rat.cellar": Cellar rat, 40 health
                    """,
                MustContain = ["\"name\": \"Grey wolf\"", "\"id\": \"mon.rat.cellar\""],
                MustNotContain = ["\"Name\"", "\"Id\"", "public string Name", "public string Id"],
                Hint = "JsonUtility matches a key to a field only when they're spelled exactly alike, capitals included. The fields are name and id.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    ContentFile file = JsonUtility.FromJson<ContentFile>("""
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "health": 60 },
                            { "id": "mon.rat.cellar", "name": "Cellar rat", "health": 40 }
                          ]
                        }
                        """);

                    MonsterRow wolf = file.monsters[0];
                    MonsterRow rat = file.monsters[1];
                    Debug.Log($"{wolf.id}: \"{wolf.name}\", {wolf.health} health");
                    Debug.Log($"\"{rat.id}\": {rat.name}, {rat.health} health");

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int health;
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A missing file, said plainly",
                Prompt = """"
                    The loader is told to read three files, `items.json`, `monsters.json` and `quests.json`, but there's no quest file yet. Write a loader whose Awake reads each file that exists and, for one that doesn't, logs an error with Debug.LogError and carries on. Then it builds the database and logs the counts. Write `ItemRow` (id, name), `MonsterRow` (id, name), `ContentFile` and `ContentDatabase` (with ItemCount and MonsterCount) in namespace Emberfall.Rules. The set-up lines write only these two files into the Content folder:

                    ```text
                    { "items": [ { "id": "item.pelt.wolf", "name": "Wolf pelt" }, { "id": "item.tusk.boar", "name": "Boar tusk" } ] }
                    { "monsters": [ { "id": "mon.wolf.grey", "name": "Grey wolf" }, { "id": "mon.boar.tusked", "name": "Tusked boar" } ] }
                    ```

                    It logs:

                    ```text
                    There's no content file called quests.json.
                    Loaded 2 items and 2 monsters.
                    ```
                    """",
                ExpectedOutput = """
                    There's no content file called quests.json.
                    Loaded 2 items and 2 monsters.
                    """,
                MustContain = ["void Awake()", "File.Exists(", "Debug.LogError(", "JsonUtility.FromJson<ContentFile>(", "public class ContentDatabase"],
                MustNotContain = ["called quests.json.\"", "Loaded 2 items and 2"],
                Hint = "Inside the loop over file names, `if (!File.Exists(path))` logs the error and `continue`s to the next file.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "items.json"), """
                        { "items": [ { "id": "item.pelt.wolf", "name": "Wolf pelt" }, { "id": "item.tusk.boar", "name": "Boar tusk" } ] }
                        """);
                    File.WriteAllText(Path.Combine(folder, "monsters.json"), """
                        { "monsters": [ { "id": "mon.wolf.grey", "name": "Grey wolf" }, { "id": "mon.boar.tusked", "name": "Tusked boar" } ] }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json", "quests.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            ContentDatabase content = new ContentDatabase(all);
                            Debug.Log($"Loaded {content.ItemCount} items and {content.MonsterCount} monsters.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    _items[item.id] = item;
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    _monsters[monster.id] = monster;
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;
                        }
                    }
                    """",
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.5.pc1",
                Title = "Content files in StreamingAssets",
                Steps = """
                    1. In Practice's Project window, right-click Assets/StreamingAssets (lesson 5.7.6 made it), choose Create > Folder, and name it Content.
                    2. Right-click Content and choose Show in Explorer. In File Explorer, open Content and make two text files, items.json and monsters.json, with the first two blocks below. Save both in Notepad.
                    3. Click Assets/Scripts/Rules and make two MonoBehaviour Scripts, ContentFile and ContentDatabase, with the third and fourth files. Lesson 6.8.4's ContentLinks stays as it is.
                    4. Click Assets/Scripts/Game and make a MonoBehaviour Script called ContentLoader with the fifth file. Save everything, switch to Unity, and check the Console window has no red errors.
                    5. Open the Content scene. Choose GameObject > Create Empty, rename it Content Loader, and add the ContentLoader script. Save the scene.
                    6. Press Play, read the Console window, and stop.

                    ```text
                    {
                      "items": [
                        { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3 },
                        { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4 },
                        { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4 }
                      ]
                    }
                    ```

                    ```text
                    {
                      "monsters": [
                        { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"] },
                        { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and charges!", "drops": ["item.tusk.boar"] }
                      ]
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    _items[item.id] = item;
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    _monsters[monster.id] = monster;
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");
                        }
                    }
                    ```

                    ```
                    using System.IO;
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase Content { get; private set; }

                        void Awake()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            Content = new ContentDatabase(all);
                            Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Project window shows Assets/StreamingAssets/Content holding items.json and monsters.json. Play logs `Loaded 3 items and 2 monsters.`, along with the Bestiary's lines from the Inspector's rows, which are still in the scene. Nothing was typed into the Inspector this time: the rows came from the files.
                    """,
                Troubleshooting = """
                    - The red `There's no content file called items.json.`: the file is really items.json.txt, or it isn't inside StreamingAssets/Content. In File Explorer, choose View > Show > File name extensions, and take off the .txt.
                    - A red ArgumentException mentioning a JSON parse error: a comma, quote or bracket is missing or extra. JSON wants a comma between rows and none after the last.
                    - `Loaded 0 items`: the file's list key isn't `items` exactly, so JsonUtility skipped it.
                    """,
            },
            new PcTask
            {
                Id = "6.8.5.pc2",
                Title = "An encounter reads the files",
                Steps = """
                    1. Click Assets/Scripts/Game and make a MonoBehaviour Script called Encounter with the file below. Save, switch to Unity, and check the Console window has no red errors.
                    2. In the Content scene, choose GameObject > Create Empty, rename it Encounter, and add the Encounter script. Drag Content Loader from the Hierarchy onto its Loader box. Its Monster Id already says mon.wolf.grey. Save the scene.
                    3. Press Play, read the Console window, and stop.
                    4. Open monsters.json in Notepad, change the wolf's `"name"` to `"Hoary wolf"`, and save. Switch back to Unity, press Play again without touching any script, and stop.

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class Encounter : MonoBehaviour
                    {
                        [SerializeField] private ContentLoader _loader;
                        [SerializeField] private string _monsterId = "mon.wolf.grey";

                        void Start()
                        {
                            if (_loader == null || _loader.Content == null)
                            {
                                Debug.LogError($"{name} has no content to read. Link its loader.");
                                return;
                            }

                            MonsterRow monster = _loader.Content.Monster(_monsterId);
                            Debug.Log($"A {monster.name} blocks the path. {monster.tell}");
                            foreach (string drop in monster.drops)
                            {
                                Debug.Log($"It might drop: {_loader.Content.Item(drop).name}");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first Play logs `Loaded 3 items and 2 monsters.`, then `A Grey wolf blocks the path. It circles, growling.`, `It might drop: Wolf pelt` and `It might drop: Fang charm`. After the edit, the same lines say `A Hoary wolf blocks the path. It circles, growling.`: the file changed and the game followed, with no script compiled. Put the name back to `Grey wolf` afterwards.
                    """,
                Troubleshooting = """
                    - The red `Encounter has no content to read. Link its loader.`: the Loader box is empty. Drag Content Loader onto it in Edit mode, and save.
                    - A red KeyNotFoundException, `There's no monster mon.wolf.grey.`: the Monster Id box has a typo or a space, or the wolf's `"id"` in the file has one.
                    - The old name still shows: the file wasn't saved, or you edited a copy outside Assets/StreamingAssets/Content.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.5.d1",
                Prompt = """"
                    The loader should log `Loaded 2 items.`, but nothing is loaded: FromJson throws an ArgumentException, which Unity and your phone log in red. JsonUtility can't read the file as it's written. Fix the file's text, not the code, so it logs:

                    ```text
                    Loaded 2 items.
                    ```
                    """",
                BrokenCode = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "items.json"), """
                        [
                          { "id": "item.pelt.wolf", "name": "Wolf pelt" },
                          { "id": "item.charm.fang", "name": "Fang charm" }
                        ]
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", "items.json");
                            ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            Debug.Log($"Loaded {file.items.Count} items.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }
                    }
                    """",
                ExpectedOutput = "Loaded 2 items.",
                Hint = "The file is a bare list. JsonUtility needs an object, with the list under a key that matches ContentFile's field.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt" },
                            { "id": "item.charm.fang", "name": "Fang charm" }
                          ]
                        }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", "items.json");
                            ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            Debug.Log($"Loaded {file.items.Count} items.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }
                    }
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is special about Unity's StreamingAssets folder?",
                null,
                ["Its files are copied into the built game exactly as they are, so the game can read them while it runs", "Unity compiles the scripts in it first", "Its files are downloaded while the game runs", "Its files can only be opened in the Editor"],
                0,
                "Other assets are packed into Unity's own formats as the game is built. StreamingAssets is copied as it is, so JSON in it stays JSON."),
            new QuizQuestion(
                "Why does a content file look like `{ \"items\": [ ... ] }` rather than `[ ... ]`?",
                null,
                ["JsonUtility can't read a list on its own, only an object holding one", "JSON doesn't allow lists at the top", "It makes the file smaller", "Unity sorts the rows by the key"],
                0,
                "JsonUtility needs an object, and the list sits under a key spelled exactly as the ContentFile's field."),
            new QuizQuestion(
                "Why does the loader read the files in Awake?",
                null,
                ["Every Awake in a scene runs before any Start, so the content is ready before other scripts ask for it", "Start can't read files", "Awake runs once a frame", "Unity only allows file reading in Awake"],
                0,
                "Which of two Starts runs first isn't promised. Loading in Awake means every Start finds the content there."),
            new QuizQuestion(
                "A file says `\"Name\": \"Wolf pelt\"`, but the field is `name`. What happens?",
                null,
                ["The key is skipped and name keeps its starting value \"\", with no error", "JsonUtility throws an ArgumentException", "The name is read anyway, ignoring capitals", "The whole row is left out"],
                0,
                "Keys must match fields exactly. A mismatch is silent, which is why loaded content is checked."),
            new QuizQuestion(
                "Why build the path with `Path.Combine(Application.streamingAssetsPath, ...)`?",
                null,
                ["A built game keeps StreamingAssets somewhere else than the project, and Unity's property knows where", "It's shorter to type", "Path.Combine makes the file if it's missing", "Unity can't open a path written as a string"],
                0,
                "A path typed as Assets/StreamingAssets works in the Editor only. The property points to the right place in the Editor and in the build."),
        ],
        RecapCards =
        [
            new RecapCard("6.8.5.c1", "What is StreamingAssets?", "A Unity folder, Assets/StreamingAssets, whose files are copied into the built game exactly as they are, for files the game reads while running, such as JSON content."),
            new RecapCard("6.8.5.c2", "What shape does a content file have for JsonUtility?", "An object holding lists, such as `{ \"items\": [ ... ] }`, with keys spelled exactly as the template's fields."),
            new RecapCard("6.8.5.c3", "Where and when does Emberfall load its content?", "In a loader's Awake, at start-up, from Application.streamingAssetsPath, into lookups by ID that the rest of the game asks."),
            new RecapCard("6.8.5.c4", "What does JsonUtility do with a key that matches no field?", "It skips it silently, and the field keeps its starting value."),
        ],
    };

    private static LessonContent ValidatingContent() => new()
    {
        LessonId = "6.8.6",
        Concept = """
            Lesson 6.8.5 found mistakes that load without a word: a misspelt key leaves a name empty, a typo in a drop names nothing, a level of 0 slips through. The compiler can't see any of them, because they're in data, not code. Something has to look.

            **Content validation** is checking loaded content for mistakes, such as a missing ID or a reference to nothing, and reporting them all before the game uses it.

            **Why you'd want it.** Without it, a mistake shows up an hour into play, as a monster with no name or a loot roll that throws. With it, every mistake shows up the moment the game starts, as a plain line saying which row and what's wrong. And all of them at once: a designer with ten typos fixes ten typos and runs once, instead of fixing one, running, finding the next, and running ten times.

            Think of a teacher marking an essay. They don't stop at the first spelling mistake and hand it back: they mark every mistake on every page, so the whole essay can be put right in one go.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            ContentFile content = new ContentFile();
            content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", level = 3 });
            content.items.Add(new ItemRow { id = "item.Charm.fang", name = "Fang charm", level = 4 });
            content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "", level = 0 });

            List<string> problems = ContentCheck.Problems(content);
            foreach (string problem in problems)
            {
                Console.WriteLine(problem);
            }

            Console.WriteLine($"{problems.Count} problems.");

            namespace Emberfall.Rules
            {
                // ItemRow, ContentFile and lesson 6.8.3's ContentIds go here too.

                public static class ContentCheck
                {
                    public static List<string> Problems(ContentFile content)
                    {
                        List<string> problems = new List<string>();
                        HashSet<string> itemIds = new HashSet<string>();
                        foreach (ItemRow item in content.items)
                        {
                            string label = item.id != "" ? item.id : $"\"{item.name}\"";
                            string idProblem = ContentIds.Problem(item.id, "item");
                            if (idProblem != "")
                            {
                                problems.Add($"{label}: {idProblem}.");
                            }

                            if (item.id != "" && !itemIds.Add(item.id))
                            {
                                problems.Add($"{label}: is used twice.");
                            }

                            if (item.name == "")
                            {
                                problems.Add($"{label}: has no name.");
                            }

                            if (item.level < 1 || item.level > 60)
                            {
                                problems.Add($"{label}: level {item.level} isn't 1 to 60.");
                            }
                        }

                        return problems;
                    }
                }
            }
            ```

            ```text
            item.Charm.fang: has 'C' in it.
            item.pelt.wolf: is used twice.
            item.pelt.wolf: has no name.
            item.pelt.wolf: level 0 isn't 1 to 60.
            4 problems.
            ```

            **Piece by piece:**

            - Problems walks every row and runs every check on it, adding a line for each problem it finds. Nothing returns early, so one bad row can't hide the rest.
            - Each line starts with a label: the row's ID, or its name in quotes when it has no ID, so a designer can search the file for it. Then what's wrong, and where there's a rule, what's allowed: `level 0 isn't 1 to 60`.
            - The ID check is lesson 6.8.3's ContentIds. A HashSet's Add (lesson 3.2.6) gives back false when the ID is already in it, so the same call collects the IDs and spots one used twice.
            - The checks come from the templates: every field that must be filled is checked for its starting value, and every number has its range. Emberfall's levels run from 1 to 60.
            - ContentCheck is a rule, plain C# with no Unity in it, so it's tested like any rule: with small files made in code.

            **The rules:**

            1. Check every row, with every check, and collect the problems. Never stop at the first.
            2. Each problem names the row, says what's wrong, and says what's allowed.
            3. Check IDs (well formed and used once), fields that must be filled, numbers in range, choices from their lists, and every cross-reference.
            4. Check after everything is loaded and before anything uses it. Content with problems doesn't start the game: the loader reports them all and stops.
            5. Keep the checks in the rules, and test them.

            **Common mistakes:**

            - Throwing at the first problem. The designer sees one mistake per run.
            - A message that only says `Invalid item.` Which item? What's wrong with it?
            - Checking a few rows by hand, such as the ones a designer remembers changing. Check them all, every time; it takes a moment.
            - Starting the game anyway, with the bad rows left in. Broken content quietly turns into broken play.
            """,
        UnderTheHood = """
            **Errors in data are still errors.** Unit 4.1 threw an exception when something went wrong, and that's right for a bug in code: the program can't carry on sensibly. A content file is different: it's a list of many separate facts, and one wrong fact doesn't stop the others being checked. So validation collects, and only at the end does the loader decide what to do: report everything, and refuse to start.

            **Where each check comes from.** The template says what every row has (lesson 6.8.2); the ID rules say what an ID looks like (lesson 6.8.3); the cross-references say what must exist (lesson 6.8.4); and the game's design says the ranges, such as levels 1 to 60. Validation is all of those, written down as code, in one place.

            **Order still matters.** The reference check needs every item's ID before it looks at any drop, which is the rule of lesson 6.8.4: everything first, then the links. So Problems walks the items first, collecting their IDs, and the monsters after.

            **In Unity.** The loader logs each problem with Debug.LogError, so the Console window lists them in red, one line each, and the Editor's error count shows how many. Unit 5.11's tests already fail when a test logs an error, so a Play mode test that loads the real content files would fail too, if any file had a problem. Unit 12.6 builds on this for mods made by players, whose problems the game must survive, not just report.
            """,
        Examples =
        [
            new WorkedExample(
                "Every problem in one go",
                """
                using Emberfall.Rules;

                ContentFile content = new ContentFile();
                content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", rarity = "common", level = 3 });
                content.items.Add(new ItemRow { id = "item.charm.fang", name = "Fang charm", rarity = "shiny", level = 4 });
                content.items.Add(new ItemRow { name = "Boar tusk", rarity = "common", level = 4 });
                content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", level = 3, health = 60, drops = ["item.pelt.wolf", "item.fang.wolf"] });
                content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar", level = 0, health = 0 });

                List<string> problems = ContentCheck.Problems(content);
                foreach (string problem in problems)
                {
                    Console.WriteLine(problem);
                }

                Console.WriteLine($"{problems.Count} problems.");

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                        public string rarity = "";
                        public int level;
                    }

                    public class MonsterRow
                    {
                        public string id = "";
                        public string name = "";
                        public int level;
                        public int health;
                        public List<string> drops = new List<string>();
                    }

                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }

                    public static class ContentCheck
                    {
                        private static readonly string[] Rarities = { "common", "uncommon", "rare", "epic", "legendary" };

                        public static List<string> Problems(ContentFile content)
                        {
                            List<string> problems = new List<string>();
                            HashSet<string> itemIds = new HashSet<string>();
                            foreach (ItemRow item in content.items)
                            {
                                CheckRow("item", item.id, item.name, item.level, itemIds, problems);
                                if (Array.IndexOf(Rarities, item.rarity) < 0)
                                {
                                    problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't one of {string.Join(", ", Rarities)}.");
                                }
                            }

                            HashSet<string> monsterIds = new HashSet<string>();
                            foreach (MonsterRow monster in content.monsters)
                            {
                                CheckRow("mon", monster.id, monster.name, monster.level, monsterIds, problems);
                                if (monster.health <= 0)
                                {
                                    problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                }

                                foreach (string drop in monster.drops)
                                {
                                    if (!itemIds.Contains(drop))
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                    }
                                }
                            }

                            return problems;
                        }

                        private static void CheckRow(string kind, string id, string name, int level, HashSet<string> seen, List<string> problems)
                        {
                            string label = Label(id, name);
                            string idProblem = ContentIds.Problem(id, kind);
                            if (idProblem != "")
                            {
                                problems.Add($"{label}: {idProblem}.");
                            }

                            if (id != "" && !seen.Add(id))
                            {
                                problems.Add($"{label}: is used twice.");
                            }

                            if (name == "")
                            {
                                problems.Add($"{label}: has no name.");
                            }

                            if (level < 1 || level > 60)
                            {
                                problems.Add($"{label}: level {level} isn't 1 to 60.");
                            }
                        }

                        private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                    }

                    public static class ContentIds
                    {
                        public static string Problem(string id, string kind)
                        {
                            if (id == "")
                            {
                                return "has no ID";
                            }

                            foreach (char c in id)
                            {
                                bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                if (!allowed)
                                {
                                    return $"has '{c}' in it";
                                }
                            }

                            string[] parts = id.Split('.');
                            if (parts[0] != kind)
                            {
                                return $"should start with {kind}";
                            }

                            if (parts.Length < 3)
                            {
                                return $"needs at least two parts after {kind}";
                            }

                            foreach (string part in parts)
                            {
                                if (part == "")
                                {
                                    return "has an empty part";
                                }
                            }

                            return "";
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                item.charm.fang: rarity "shiny" isn't one of common, uncommon, rare, epic, legendary.
                "Boar tusk": has no ID.
                mon.wolf.grey: drops item.fang.wolf, which isn't an item.
                mon.boar.tusked: level 0 isn't 1 to 60.
                mon.boar.tusked: health 0 isn't above 0.
                5 problems.
                ```

                Five problems in four rows, every one in a single run. CheckRow holds the checks every kind shares, the ID, its duplicates, the name and the level, so items and monsters don't each repeat them; each loop then adds the checks of its own kind. The tusk has no ID, so its line is labelled by its name. The rarity's message lists what's allowed with string.Join, so the designer needn't look it up.

                **Try this:** fix the five problems one at a time, running after each. The list shrinks by one line at a time, and the last run prints `0 problems.`
                """),
            new WorkedExample(
                "The loader refuses broken content",
                """"
                using Emberfall.Rules;
                using Sharpen.Engine;

                string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                Directory.CreateDirectory(folder);
                File.WriteAllText(Path.Combine(folder, "items.json"), """
                    { "items": [ { "id": "item.pelt.wolf", "name": "Wolf pelt", "level": 3 } ] }
                    """);
                File.WriteAllText(Path.Combine(folder, "monsters.json"), """
                    {
                      "monsters": [
                        { "id": "mon.wolf.grey", "name": "Grey wolf", "level": 3, "drops": ["item.pelt.wolf"] },
                        { "id": "mon.rat.cellar", "nmae": "Cellar rat", "level": 1, "drops": ["item.tail.rat"] }
                      ]
                    }
                    """);

                new GameObject("Content Loader").AddComponent<ContentLoader>();
                Application.Run();

                public class ContentLoader : MonoBehaviour
                {
                    void Awake()
                    {
                        ContentFile all = new ContentFile();
                        foreach (string fileName in new[] { "items.json", "monsters.json" })
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                            ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            all.items.AddRange(file.items);
                            all.monsters.AddRange(file.monsters);
                        }

                        List<string> problems = ContentCheck.Problems(all);
                        if (problems.Count > 0)
                        {
                            foreach (string problem in problems)
                            {
                                Debug.LogError(problem);
                            }

                            Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                            return;
                        }

                        Debug.Log($"Loaded {all.items.Count} items and {all.monsters.Count} monsters.");
                    }
                }

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                        public int level;
                    }

                    [Serializable]
                    public class MonsterRow
                    {
                        public string id = "";
                        public string name = "";
                        public int level;
                        public List<string> drops = new List<string>();
                    }

                    [Serializable]
                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }

                    public static class ContentCheck
                    {
                        public static List<string> Problems(ContentFile content)
                        {
                            List<string> problems = new List<string>();
                            HashSet<string> itemIds = new HashSet<string>();
                            foreach (ItemRow item in content.items)
                            {
                                CheckRow(item.id, item.name, item.level, itemIds, problems);
                            }

                            HashSet<string> monsterIds = new HashSet<string>();
                            foreach (MonsterRow monster in content.monsters)
                            {
                                CheckRow(monster.id, monster.name, monster.level, monsterIds, problems);
                                foreach (string drop in monster.drops)
                                {
                                    if (!itemIds.Contains(drop))
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                    }
                                }
                            }

                            return problems;
                        }

                        private static void CheckRow(string id, string name, int level, HashSet<string> seen, List<string> problems)
                        {
                            string label = Label(id, name);
                            if (id == "")
                            {
                                problems.Add($"{label}: has no ID.");
                            }
                            else if (!seen.Add(id))
                            {
                                problems.Add($"{label}: is used twice.");
                            }

                            if (name == "")
                            {
                                problems.Add($"{label}: has no name.");
                            }

                            if (level < 1 || level > 60)
                            {
                                problems.Add($"{label}: level {level} isn't 1 to 60.");
                            }
                        }

                        private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                    }
                }
                """",
                """
                This logs, in red:

                ```text
                mon.rat.cellar: has no name.
                mon.rat.cellar: drops item.tail.rat, which isn't an item.
                2 content problems. Fix them, and the game will load.
                ```

                The rat's `"nmae"` key matches no field, so its name stayed `""`, which the check catches; and its drop names an item that isn't in any file. The loader logs every problem and returns before building anything, so the game never runs on half-good content. This ContentCheck is cut down to what these rows have, and checks only that IDs aren't empty, to keep the program short; Emberfall's checks them fully, as the first example does.

                **Try this:** mend the key to `"name"` and add `{ "id": "item.tail.rat", "name": "Rat tail", "level": 1 }` to the items. The red lines go, and it logs `Loaded 2 items and 2 monsters.`
                """),
            new WorkedExample(
                "Validation, tested",
                """
                using Emberfall.Rules;
                using NUnit.Framework;

                public class ContentCheckTests
                {
                    [Test]
                    public void A_clean_file_has_no_problems()
                    {
                        ContentFile content = new ContentFile();
                        content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", level = 3, health = 60 });

                        Assert.That(ContentCheck.Problems(content).Count, Is.EqualTo(0));
                    }

                    [TestCase(0, "mon.wolf.grey: level 0 isn't 1 to 60.")]
                    [TestCase(61, "mon.wolf.grey: level 61 isn't 1 to 60.")]
                    public void A_level_out_of_range_is_reported(int level, string expected)
                    {
                        ContentFile content = new ContentFile();
                        content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", level = level, health = 60 });

                        Assert.That(ContentCheck.Problems(content)[0], Is.EqualTo(expected));
                    }

                    [Test]
                    public void Every_problem_in_a_row_is_reported()
                    {
                        ContentFile content = new ContentFile();
                        content.monsters.Add(new MonsterRow { id = "mon.wolf.grey" });

                        Assert.That(ContentCheck.Problems(content).Count, Is.EqualTo(3));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class MonsterRow
                    {
                        public string id = "";
                        public string name = "";
                        public int level;
                        public int health;
                    }

                    public class ContentFile
                    {
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }

                    public static class ContentCheck
                    {
                        public static List<string> Problems(ContentFile content)
                        {
                            List<string> problems = new List<string>();
                            foreach (MonsterRow monster in content.monsters)
                            {
                                if (monster.name == "")
                                {
                                    problems.Add($"{monster.id}: has no name.");
                                }

                                if (monster.level < 1 || monster.level > 60)
                                {
                                    problems.Add($"{monster.id}: level {monster.level} isn't 1 to 60.");
                                }

                                if (monster.health <= 0)
                                {
                                    problems.Add($"{monster.id}: health {monster.health} isn't above 0.");
                                }
                            }

                            return problems;
                        }
                    }
                }
                """,
                """
                The Test button's report:

                ```text
                Passed: ContentCheckTests.A_clean_file_has_no_problems
                Passed: ContentCheckTests.A_level_out_of_range_is_reported(0, "mon.wolf.grey: level 0 isn't 1 to 60.")
                Passed: ContentCheckTests.A_level_out_of_range_is_reported(61, "mon.wolf.grey: level 61 isn't 1 to 60.")
                Passed: ContentCheckTests.Every_problem_in_a_row_is_reported
                ```

                Each test makes the smallest file that shows one thing: a clean row, a level on each side of the range, and a row with three blanks that must give three problems, not one. The first test matters as much as the others: a check that complains about good content is as broken as one that misses bad content.

                **Try this:** change the level check to `monster.level < 1 || monster.level >= 60`. The tests still pass, because none of them tries 60. Add a TestCase for level 60 that expects no problems, and watch it catch the mistake.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                ContentFile content = new ContentFile();
                content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", level = 3 });
                content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Dire wolf", level = 7 });
                content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Ash wolf", level = 5 });
                Console.WriteLine(ContentCheck.Problems(content).Count);

                namespace Emberfall.Rules
                {
                    public class MonsterRow
                    {
                        public string id = "";
                        public string name = "";
                        public int level;
                    }

                    public class ContentFile
                    {
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }

                    public static class ContentCheck
                    {
                        public static List<string> Problems(ContentFile content)
                        {
                            List<string> problems = new List<string>();
                            HashSet<string> seen = new HashSet<string>();
                            foreach (MonsterRow monster in content.monsters)
                            {
                                if (!seen.Add(monster.id))
                                {
                                    problems.Add($"{monster.id}: is used twice.");
                                }
                            }

                            return problems;
                        }
                    }
                }
                """,
                "What does this print?",
                ["2", "3", "1", "0"],
                0,
                "The first wolf's Add succeeds. The second and third each fail, and each adds a line, so a designer can find both extra rows."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                ContentFile content = new ContentFile();
                content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf"] });
                content.items.Add(new ItemRow { id = "item.pelt.wolf" });

                foreach (string problem in ContentCheck.Problems(content))
                {
                    Console.WriteLine(problem);
                }

                Console.WriteLine("Checked.");

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                    }

                    public class MonsterRow
                    {
                        public string id = "";
                        public List<string> drops = new List<string>();
                    }

                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }

                    public static class ContentCheck
                    {
                        public static List<string> Problems(ContentFile content)
                        {
                            List<string> problems = new List<string>();
                            HashSet<string> itemIds = new HashSet<string>();
                            foreach (ItemRow item in content.items)
                            {
                                itemIds.Add(item.id);
                            }

                            foreach (MonsterRow monster in content.monsters)
                            {
                                foreach (string drop in monster.drops)
                                {
                                    if (!itemIds.Contains(drop))
                                    {
                                        problems.Add($"{monster.id}: drops {drop}, which isn't an item.");
                                    }
                                }
                            }

                            return problems;
                        }
                    }
                }
                """,
                "The monster was added before the item. What does this print?",
                ["Checked.", "mon.wolf.grey: drops item.pelt.wolf, which isn't an item., then Checked.", "Nothing", "It stops with a KeyNotFoundException"],
                0,
                "The order the rows were added in doesn't matter: Problems collects every item's ID first, and only then looks at the drops, so the pelt is found."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Check the health",
                Prompt = """
                    The validator checks each monster's name and level, but not its health, so the rat's 0 health and the boar's -5 get through. Add a check that gives a line such as `health 0 isn't above 0.` for any monster whose health is 0 or less, after the level check. It then prints:

                    ```text
                    mon.rat.cellar: health 0 isn't above 0.
                    mon.boar.tusked: health -5 isn't above 0.
                    2 problems.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", level = 3, health = 60 });
                    content.monsters.Add(new MonsterRow { id = "mon.rat.cellar", name = "Cellar rat", level = 1, health = 0 });
                    content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar", level = 4, health = -5 });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                            public int health;
                        }

                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.name == "")
                                    {
                                        problems.Add($"{monster.id}: has no name.");
                                    }

                                    if (monster.level < 1 || monster.level > 60)
                                    {
                                        problems.Add($"{monster.id}: level {monster.level} isn't 1 to 60.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    mon.rat.cellar: health 0 isn't above 0.
                    mon.boar.tusked: health -5 isn't above 0.
                    2 problems.
                    """,
                MustContain = ["monster.health <= 0", "health {monster.health} isn't above 0."],
                MustNotContain = ["Console.WriteLine(\"mon.rat"],
                Hint = "Copy the shape of the level check: an if with the condition, and problems.Add with the line.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", level = 3, health = 60 });
                    content.monsters.Add(new MonsterRow { id = "mon.rat.cellar", name = "Cellar rat", level = 1, health = 0 });
                    content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar", level = 4, health = -5 });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                            public int health;
                        }

                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.name == "")
                                    {
                                        problems.Add($"{monster.id}: has no name.");
                                    }

                                    if (monster.level < 1 || monster.level > 60)
                                    {
                                        problems.Add($"{monster.id}: level {monster.level} isn't 1 to 60.");
                                    }

                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{monster.id}: health {monster.health} isn't above 0.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A first validator",
                Prompt = """
                    Write `ItemRow` (id, name, level), `ContentFile` (an `items` list) and a static class `ContentCheck` in namespace Emberfall.Rules. `ContentCheck.Problems(ContentFile content)` gives back a line for every item with no name, and for every item whose level isn't 1 to 60, starting each line with the item's ID. Check these three items and print every problem, then the count:

                    - `item.pelt.wolf`, Wolf pelt, level 3
                    - `item.charm.fang`, no name, level 4
                    - `item.sword.iron`, Iron sword, level 75

                    ```text
                    item.charm.fang: has no name.
                    item.sword.iron: level 75 isn't 1 to 60.
                    2 problems.
                    ```
                    """,
                ExpectedOutput = """
                    item.charm.fang: has no name.
                    item.sword.iron: level 75 isn't 1 to 60.
                    2 problems.
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class ContentCheck", "ContentCheck.Problems(", "List<string>"],
                MustNotContain = ["Console.WriteLine(\"item.", "75 isn't"],
                Hint = "Problems starts an empty List<string>, walks every item, and adds a line for each check that fails. It gives the list back at the end, never sooner.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", level = 3 });
                    content.items.Add(new ItemRow { id = "item.charm.fang", level = 4 });
                    content.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword", level = 75 });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.name == "")
                                    {
                                        problems.Add($"{item.id}: has no name.");
                                    }

                                    if (item.level < 1 || item.level > 60)
                                    {
                                        problems.Add($"{item.id}: level {item.level} isn't 1 to 60.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Don't stop at the first",
                Prompt = """
                    This validator gives back as soon as it finds a problem, so the designer only ever hears about one. Make it collect every problem into a list and give the list back at the end, so it prints:

                    ```text
                    mon.wolf.grey: has no name.
                    mon.rat.cellar: level 0 isn't 1 to 60.
                    mon.boar.tusked: has no name.
                    3 problems.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", level = 3 });
                    content.monsters.Add(new MonsterRow { id = "mon.rat.cellar", name = "Cellar rat", level = 0 });
                    content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", level = 4 });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                        }

                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.name == "")
                                    {
                                        return new List<string> { $"{monster.id}: has no name." };
                                    }

                                    if (monster.level < 1 || monster.level > 60)
                                    {
                                        return new List<string> { $"{monster.id}: level {monster.level} isn't 1 to 60." };
                                    }
                                }

                                return new List<string>();
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    mon.wolf.grey: has no name.
                    mon.rat.cellar: level 0 isn't 1 to 60.
                    mon.boar.tusked: has no name.
                    3 problems.
                    """,
                MustContain = ["problems.Add("],
                MustNotContain = ["return new List<string> {"],
                Hint = "Make one list before the loop. Each check adds its line to it instead of returning, and the list is given back after the loop.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", level = 3 });
                    content.monsters.Add(new MonsterRow { id = "mon.rat.cellar", name = "Cellar rat", level = 0 });
                    content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", level = 4 });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                        }

                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.name == "")
                                    {
                                        problems.Add($"{monster.id}: has no name.");
                                    }

                                    if (monster.level < 1 || monster.level > 60)
                                    {
                                        problems.Add($"{monster.id}: level {monster.level} isn't 1 to 60.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.6.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the monster checks",
                Prompt = """
                    Without looking back, write `MonsterRow` (id, name, level, health), `ContentFile` (a `monsters` list) and `ContentCheck` in namespace Emberfall.Rules. For every monster, Problems checks, in this order: an ID used before (`is used twice.`, with a HashSet), no name, a level that isn't 1 to 60, and health that isn't above 0. Check these and print every problem and the count:

                    - `mon.wolf.grey`, Grey wolf, level 3, 60 health
                    - `mon.wolf.grey`, Dire wolf, level 7, 0 health
                    - `mon.rat.cellar`, no name, level 1, 40 health

                    ```text
                    mon.wolf.grey: is used twice.
                    mon.wolf.grey: health 0 isn't above 0.
                    mon.rat.cellar: has no name.
                    3 problems.
                    ```
                    """,
                ExpectedOutput = """
                    mon.wolf.grey: is used twice.
                    mon.wolf.grey: health 0 isn't above 0.
                    mon.rat.cellar: has no name.
                    3 problems.
                    """,
                MustContain = ["namespace Emberfall.Rules", "HashSet<string>", ".Add(monster.id)", "ContentCheck.Problems("],
                MustNotContain = ["Console.WriteLine(\"mon.", "3 problems.\""],
                Hint = "`if (!seen.Add(monster.id))` both remembers the ID and tells you it was already there.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", level = 3, health = 60 });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Dire wolf", level = 7, health = 0 });
                    content.monsters.Add(new MonsterRow { id = "mon.rat.cellar", level = 1, health = 40 });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                            public int health;
                        }

                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                HashSet<string> seen = new HashSet<string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (!seen.Add(monster.id))
                                    {
                                        problems.Add($"{monster.id}: is used twice.");
                                    }

                                    if (monster.name == "")
                                    {
                                        problems.Add($"{monster.id}: has no name.");
                                    }

                                    if (monster.level < 1 || monster.level > 60)
                                    {
                                        problems.Add($"{monster.id}: level {monster.level} isn't 1 to 60.");
                                    }

                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{monster.id}: health {monster.health} isn't above 0.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Choices from the list",
                Prompt = """
                    An item's rarity must be one of the template's words. Write `ItemRow` (id, name, rarity), `ContentFile` and `ContentCheck` in namespace Emberfall.Rules. ContentCheck keeps the allowed words in `private static readonly string[] Rarities = { "common", "uncommon", "rare", "epic", "legendary" };`, and Problems reports every item whose rarity isn't one of them, listing the allowed words with string.Join:

                    ```text
                    item.charm.fang: rarity "Rare" isn't one of common, uncommon, rare, epic, legendary.
                    item.sword.iron: rarity "" isn't one of common, uncommon, rare, epic, legendary.
                    2 problems.
                    ```

                    The items are the wolf pelt (common), the fang charm (Rare, with a capital) and the iron sword (no rarity at all).
                    """,
                ExpectedOutput = """
                    item.charm.fang: rarity "Rare" isn't one of common, uncommon, rare, epic, legendary.
                    item.sword.iron: rarity "" isn't one of common, uncommon, rare, epic, legendary.
                    2 problems.
                    """,
                MustContain = ["namespace Emberfall.Rules", "private static readonly string[] Rarities", "string.Join(\", \", Rarities)"],
                MustNotContain = ["\"common, uncommon, rare, epic, legendary", "isn't one of common"],
                Hint = "`Array.IndexOf(Rarities, item.rarity) < 0` is true when the rarity isn't in the array. `\\\"` puts quote marks round the rarity, so an empty one shows.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", rarity = "common" });
                    content.items.Add(new ItemRow { id = "item.charm.fang", name = "Fang charm", rarity = "Rare" });
                    content.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword" });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string rarity = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentCheck
                        {
                            private static readonly string[] Rarities = { "common", "uncommon", "rare", "epic", "legendary" };

                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (ItemRow item in content.items)
                                {
                                    if (Array.IndexOf(Rarities, item.rarity) < 0)
                                    {
                                        problems.Add($"{item.id}: rarity \"{item.rarity}\" isn't one of {string.Join(", ", Rarities)}.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The checks, tested",
                Prompt = """
                    Write `ItemRow` (id, name, level), `ContentFile` (items) and a `ContentCheck` that reports a missing name and a level that isn't 1 to 60, as in exercise 2, in namespace Emberfall.Rules. Then NUnit tests in a class `ContentCheckTests`:

                    1. `A_clean_item_has_no_problems`: the wolf pelt, level 3, gives 0 problems.
                    2. `A_level_out_of_range_is_reported`, a [TestCase] with a level and the line expected: `(0, "item.pelt.wolf: level 0 isn't 1 to 60.")` and `(61, "item.pelt.wolf: level 61 isn't 1 to 60.")`.
                    3. `The_ends_of_the_range_are_fine`, a [TestCase] with levels 1 and 60, each giving 0 problems.
                    4. `Every_problem_is_reported`: an item with no name and level 0 gives 2 problems.

                    ```text
                    Passed: ContentCheckTests.A_clean_item_has_no_problems
                    Passed: ContentCheckTests.A_level_out_of_range_is_reported(0, "item.pelt.wolf: level 0 isn't 1 to 60.")
                    Passed: ContentCheckTests.A_level_out_of_range_is_reported(61, "item.pelt.wolf: level 61 isn't 1 to 60.")
                    Passed: ContentCheckTests.The_ends_of_the_range_are_fine(1)
                    Passed: ContentCheckTests.The_ends_of_the_range_are_fine(60)
                    Passed: ContentCheckTests.Every_problem_is_reported
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ContentCheckTests.A_clean_item_has_no_problems
                    Passed: ContentCheckTests.A_level_out_of_range_is_reported(0, "item.pelt.wolf: level 0 isn't 1 to 60.")
                    Passed: ContentCheckTests.A_level_out_of_range_is_reported(61, "item.pelt.wolf: level 61 isn't 1 to 60.")
                    Passed: ContentCheckTests.The_ends_of_the_range_are_fine(1)
                    Passed: ContentCheckTests.The_ends_of_the_range_are_fine(60)
                    Passed: ContentCheckTests.Every_problem_is_reported
                    """,
                MustContain = ["using NUnit.Framework;", "[TestCase(60)]", "ContentCheck.Problems(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "A small private helper in the test class, `Pelt(string name, int level)`, can build a ContentFile with one item, so each test is a line or two.",
                Solution = """
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentCheckTests
                    {
                        [Test]
                        public void A_clean_item_has_no_problems()
                        {
                            Assert.That(ContentCheck.Problems(Pelt("Wolf pelt", 3)).Count, Is.EqualTo(0));
                        }

                        [TestCase(0, "item.pelt.wolf: level 0 isn't 1 to 60.")]
                        [TestCase(61, "item.pelt.wolf: level 61 isn't 1 to 60.")]
                        public void A_level_out_of_range_is_reported(int level, string expected)
                        {
                            Assert.That(ContentCheck.Problems(Pelt("Wolf pelt", level))[0], Is.EqualTo(expected));
                        }

                        [TestCase(1)]
                        [TestCase(60)]
                        public void The_ends_of_the_range_are_fine(int level)
                        {
                            Assert.That(ContentCheck.Problems(Pelt("Wolf pelt", level)).Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void Every_problem_is_reported()
                        {
                            Assert.That(ContentCheck.Problems(Pelt("", 0)).Count, Is.EqualTo(2));
                        }

                        private static ContentFile Pelt(string name, int level)
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = "item.pelt.wolf", name = name, level = level });
                            return content;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.name == "")
                                    {
                                        problems.Add($"{item.id}: has no name.");
                                    }

                                    if (item.level < 1 || item.level > 60)
                                    {
                                        problems.Add($"{item.id}: level {item.level} isn't 1 to 60.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Refuse broken content",
                Prompt = """"
                    This loader checks the content but builds the game anyway, broken rows and all. Make it refuse: when there are problems, log each one with Debug.LogError, then log `2 content problems. Fix them, and the game will load.` (with the real count) as an error too, and return before logging the Loaded line. It then logs:

                    ```text
                    mon.rat.cellar: has no name.
                    mon.boar.tusked: level 0 isn't 1 to 60.
                    2 content problems. Fix them, and the game will load.
                    ```
                    """",
                StarterCode = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "monsters.json"), """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "level": 3 },
                            { "id": "mon.rat.cellar", "level": 1 },
                            { "id": "mon.boar.tusked", "name": "Tusked boar", "level": 0 }
                          ]
                        }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", "monsters.json");
                            ContentFile content = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            List<string> problems = ContentCheck.Problems(content);
                            Debug.Log($"Loaded {content.monsters.Count} monsters.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.name == "")
                                    {
                                        problems.Add($"{monster.id}: has no name.");
                                    }

                                    if (monster.level < 1 || monster.level > 60)
                                    {
                                        problems.Add($"{monster.id}: level {monster.level} isn't 1 to 60.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """",
                ExpectedOutput = """
                    mon.rat.cellar: has no name.
                    mon.boar.tusked: level 0 isn't 1 to 60.
                    2 content problems. Fix them, and the game will load.
                    """,
                MustContain = ["Debug.LogError(problem)", "if (problems.Count > 0)", "return;"],
                MustNotContain = ["Debug.LogError(\"mon.", "Debug.LogError(\"2"],
                Hint = "Between the check and the Loaded line: `if (problems.Count > 0) { ... return; }`, with a foreach that logs each problem, and the summary built from problems.Count.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(folder);
                    File.WriteAllText(Path.Combine(folder, "monsters.json"), """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "level": 3 },
                            { "id": "mon.rat.cellar", "level": 1 },
                            { "id": "mon.boar.tusked", "name": "Tusked boar", "level": 0 }
                          ]
                        }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", "monsters.json");
                            ContentFile content = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            List<string> problems = ContentCheck.Problems(content);
                            if (problems.Count > 0)
                            {
                                foreach (string problem in problems)
                                {
                                    Debug.LogError(problem);
                                }

                                Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                                return;
                            }

                            Debug.Log($"Loaded {content.monsters.Count} monsters.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.name == "")
                                    {
                                        problems.Add($"{monster.id}: has no name.");
                                    }

                                    if (monster.level < 1 || monster.level > 60)
                                    {
                                        problems.Add($"{monster.id}: level {monster.level} isn't 1 to 60.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Errors and warnings",
                Prompt = """
                    Not every problem should stop the game. A monster with no tell reads worse, but plays fine. Write `MonsterRow` (id, name, level, tell) and `ContentFile` in namespace Emberfall.Rules, and a class `ContentReport` with two public lists, `Errors` and `Warnings`, each starting empty. `ContentCheck.Report(ContentFile content)` gives back a ContentReport: a missing name or a level that isn't 1 to 60 is an error; a missing tell is a warning. Print the errors, then the warnings, then whether the game can start, which it can only with no errors:

                    ```text
                    Error: mon.rat.cellar: has no name.
                    Error: mon.boar.tusked: level 0 isn't 1 to 60.
                    Warning: mon.rat.cellar: has no tell.
                    Warning: mon.boar.tusked: has no tell.
                    The game can't start: 2 errors, 2 warnings.
                    ```

                    The monsters are the grey wolf (level 3, tell `It circles, growling.`), the cellar rat (no name, level 1, no tell) and the tusked boar (level 0, no tell).
                    """,
                ExpectedOutput = """
                    Error: mon.rat.cellar: has no name.
                    Error: mon.boar.tusked: level 0 isn't 1 to 60.
                    Warning: mon.rat.cellar: has no tell.
                    Warning: mon.boar.tusked: has no tell.
                    The game can't start: 2 errors, 2 warnings.
                    """,
                MustContain = ["namespace Emberfall.Rules", "public class ContentReport", "ContentCheck.Report(", "Warnings.Add(", "Errors.Add("],
                MustNotContain = ["Console.WriteLine(\"Error:", "2 errors, 2"],
                Hint = "ContentReport needs only `public List<string> Errors = new List<string>();` and the same for Warnings. Report fills one or the other for each check. The last line uses `report.Errors.Count == 0` to choose its words.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", level = 3, tell = "It circles, growling." });
                    content.monsters.Add(new MonsterRow { id = "mon.rat.cellar", level = 1 });
                    content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar", level = 0 });

                    ContentReport report = ContentCheck.Report(content);
                    foreach (string error in report.Errors)
                    {
                        Console.WriteLine($"Error: {error}");
                    }

                    foreach (string warning in report.Warnings)
                    {
                        Console.WriteLine($"Warning: {warning}");
                    }

                    string verdict = report.Errors.Count == 0 ? "The game can start" : "The game can't start";
                    Console.WriteLine($"{verdict}: {report.Errors.Count} errors, {report.Warnings.Count} warnings.");

                    namespace Emberfall.Rules
                    {
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                            public string tell = "";
                        }

                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public class ContentReport
                        {
                            public List<string> Errors = new List<string>();
                            public List<string> Warnings = new List<string>();
                        }

                        public static class ContentCheck
                        {
                            public static ContentReport Report(ContentFile content)
                            {
                                ContentReport report = new ContentReport();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.name == "")
                                    {
                                        report.Errors.Add($"{monster.id}: has no name.");
                                    }

                                    if (monster.level < 1 || monster.level > 60)
                                    {
                                        report.Errors.Add($"{monster.id}: level {monster.level} isn't 1 to 60.");
                                    }

                                    if (monster.tell == "")
                                    {
                                        report.Warnings.Add($"{monster.id}: has no tell.");
                                    }
                                }

                                return report;
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.6.pc1",
                Title = "The checks, in Practice's rules and tests",
                Steps = """
                    1. In Practice, click Assets/Scripts/Rules, make a MonoBehaviour Script called ContentCheck, and replace everything in it with the first file below: the first example's checks, which use lesson 6.8.3's ContentIds.
                    2. Click Assets/Scripts/Tests and make a C# Test Script called ContentCheckTests with the second file. Save both, switch to Unity, and check the Console window has no red errors.
                    3. Open the Test Runner (Window > General > Test Runner) and click Run All in the EditMode tab.

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public static class ContentCheck
                        {
                            private static readonly string[] Rarities = { "common", "uncommon", "rare", "epic", "legendary" };

                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                HashSet<string> itemIds = new HashSet<string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckRow("item", item.id, item.name, item.level, itemIds, problems);
                                    if (Array.IndexOf(Rarities, item.rarity) < 0)
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't one of {string.Join(", ", Rarities)}.");
                                    }
                                }

                                HashSet<string> monsterIds = new HashSet<string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckRow("mon", monster.id, monster.name, monster.level, monsterIds, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemIds.Contains(drop))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckRow(string kind, string id, string name, int level, HashSet<string> seen, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && !seen.Add(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }

                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentCheckTests
                    {
                        [Test]
                        public void A_clean_file_has_no_problems()
                        {
                            Assert.That(ContentCheck.Problems(WithWolf(3, 60, "item.pelt.wolf")).Count, Is.EqualTo(0));
                        }

                        [TestCase(0, "mon.wolf.grey: level 0 isn't 1 to 60.")]
                        [TestCase(61, "mon.wolf.grey: level 61 isn't 1 to 60.")]
                        public void A_level_out_of_range_is_reported(int level, string expected)
                        {
                            Assert.That(ContentCheck.Problems(WithWolf(level, 60, "item.pelt.wolf"))[0], Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_drop_that_isnt_an_item_is_reported()
                        {
                            Assert.That(ContentCheck.Problems(WithWolf(3, 60, "item.pelt.wolff"))[0],
                                Is.EqualTo("mon.wolf.grey: drops item.pelt.wolff, which isn't an item."));
                        }

                        [Test]
                        public void Every_problem_is_reported()
                        {
                            Assert.That(ContentCheck.Problems(WithWolf(0, 0, "item.pelt.wolff")).Count, Is.EqualTo(3));
                        }

                        private static ContentFile WithWolf(int level, int health, string drop)
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", rarity = "common", level = 3 });
                            MonsterRow wolf = new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", level = level, health = health };
                            wolf.drops.Add(drop);
                            content.monsters.Add(wolf);
                            return content;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists ContentCheckTests under Emberfall.Tests beside ContentIdsTests, and Run All gives all five of its tests a green tick: the clean file, the two levels, the bad drop, and three problems from one row.
                    """,
                Troubleshooting = """
                    - `The name 'ContentIds' does not exist in the current context`, **CS0103**: lesson 6.8.3's ContentIds.cs isn't in Assets/Scripts/Rules. Make it as that lesson's task did.
                    - `'ItemRow' does not contain a definition for 'rarity'`, **CS1061**: Practice's ItemRow is missing the fields lesson 6.8.2 added. Compare it with that lesson's file.
                    - Every_problem_is_reported finds 2: one of the checks gives back early instead of adding to the list.
                    """,
            },
            new PcTask
            {
                Id = "6.8.6.pc2",
                Title = "The loader refuses broken files",
                Steps = """
                    1. In Assets/Scripts/Game/ContentLoader.cs, add `using System.Collections.Generic;` at the top, beside `using System.IO;`, and replace its Awake with the one below, which checks before it builds the database. Save, switch to Unity, and check the Console window has no red errors.
                    2. Open the Content scene, press Play, read the Console window, and stop.
                    3. Break the files on purpose. In Notepad, in items.json change the charm's `"rarity"` to `"Rare"`; in monsters.json change the boar's `"level"` to `0` and its drop to `"item.tusk.bore"`. Save both, press Play, read the Console window, and stop.
                    4. Put all three back as they were, save, and press Play once more.

                    ```
                    void Awake()
                    {
                        ContentFile all = new ContentFile();
                        foreach (string fileName in new[] { "items.json", "monsters.json" })
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                            if (!File.Exists(path))
                            {
                                Debug.LogError($"There's no content file called {fileName}.");
                                continue;
                            }

                            ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            all.items.AddRange(file.items);
                            all.monsters.AddRange(file.monsters);
                        }

                        List<string> problems = ContentCheck.Problems(all);
                        if (problems.Count > 0)
                        {
                            foreach (string problem in problems)
                            {
                                Debug.LogError(problem);
                            }

                            Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                            return;
                        }

                        Content = new ContentDatabase(all);
                        Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                    }
                    ```
                    """,
                Expected = """
                    With good files, Play logs `Loaded 3 items and 2 monsters.` and the encounter's lines, as before. With the broken files, the Console window lists four red lines, `item.charm.fang: rarity "Rare" isn't one of common, uncommon, rare, epic, legendary.`, `mon.boar.tusked: level 0 isn't 1 to 60.`, `mon.boar.tusked: drops item.tusk.bore, which isn't an item.` and `3 content problems. Fix them, and the game will load.`, and the encounter's red `Encounter has no content to read. Link its loader.` comes after them, because the loader built nothing. Mended, it loads again.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'List<>' could not be found`, **CS0246**: the `using System.Collections.Generic;` of step 1 is missing.
                    - The game loads with the broken files: Awake still builds the database before the check, or the check's `return;` is missing.
                    - Only one problem shows: the files weren't both saved. Check each in Notepad.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.6.d1",
                Prompt = """
                    Both drops are real items, but the validator reports them missing:

                    ```text
                    mon.wolf.grey: drops item.pelt.wolf, which isn't an item.
                    mon.boar.tusked: drops item.tusk.boar, which isn't an item.
                    2 problems.
                    ```

                    Fix ContentCheck so it prints:

                    ```text
                    0 problems.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf" });
                    content.items.Add(new ItemRow { id = "item.tusk.boar" });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf"] });
                    content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", drops = ["item.tusk.boar"] });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public List<string> drops = new List<string>();
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                HashSet<string> itemIds = new HashSet<string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemIds.Contains(drop))
                                        {
                                            problems.Add($"{monster.id}: drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                foreach (ItemRow item in content.items)
                                {
                                    itemIds.Add(item.id);
                                }

                                return problems;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0 problems.",
                Hint = "Lesson 6.8.4's rule: everything first, then the links. When is itemIds filled, and when is it read?",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf" });
                    content.items.Add(new ItemRow { id = "item.tusk.boar" });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", drops = ["item.pelt.wolf"] });
                    content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", drops = ["item.tusk.boar"] });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public List<string> drops = new List<string>();
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                HashSet<string> itemIds = new HashSet<string>();
                                foreach (ItemRow item in content.items)
                                {
                                    itemIds.Add(item.id);
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemIds.Contains(drop))
                                        {
                                            problems.Add($"{monster.id}: drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is content validation?",
                null,
                ["Checking loaded content for mistakes and reporting them all before the game uses it", "Checking that the code compiles", "Making a backup of the content files", "Asking players to rate the content"],
                0,
                "The compiler can't see mistakes in data. Validation looks at every row as the game starts and reports what's wrong."),
            new QuizQuestion(
                "Why does a validator collect every problem rather than stopping at the first?",
                null,
                ["So a designer can fix them all in one go instead of one per run", "Because exceptions can't be thrown from static methods", "So the game can start anyway", "Because the first problem is usually wrong"],
                0,
                "Ten typos should take one run to find, not ten."),
            new QuizQuestion(
                "Which problem line is the most useful?",
                null,
                ["mon.boar.tusked: level 0 isn't 1 to 60.", "Invalid monster.", "Error in monsters.json.", "Level out of range."],
                0,
                "It names the row, so it can be found, says what's wrong, and says what's allowed."),
            new QuizQuestion(
                "What should the loader do when the check finds problems in the game's own content?",
                null,
                ["Report every problem and stop, building nothing", "Leave the bad rows out and start anyway", "Fix the rows itself", "Throw at the first problem"],
                0,
                "Broken content quietly becomes broken play. The game's own files are yours to fix, so the loader says what's wrong and refuses to start."),
        ],
        RecapCards =
        [
            new RecapCard("6.8.6.c1", "What is content validation?", "Checking loaded content for mistakes, such as a missing ID or a reference to nothing, and reporting them all before the game uses it."),
            new RecapCard("6.8.6.c2", "What does a good problem line say?", "Which row, by its ID or its name; what's wrong; and what's allowed, such as `mon.boar.tusked: level 0 isn't 1 to 60.`"),
            new RecapCard("6.8.6.c3", "What does a validator check?", "IDs (well formed and used once), fields that must be filled, numbers in range, choices from their lists, and every cross-reference."),
            new RecapCard("6.8.6.c4", "Why are the checks in the rules?", "So they're plain C# that can be tested with small files made in code, and used by the loader in Unity unchanged."),
        ],
    };

    private static LessonContent OneSourceOfTruth() => new()
    {
        LessonId = "6.8.7",
        Concept = """
            Emberfall's design gives every item a budget: the points it has to spend on its stats, worked out as its level times its rarity's multiplier times its slot's weight. A level 15 rare staff has 15 × 1.8 × 1.6 = 43.2, so 43 points to spend. The multipliers (common 1.0, uncommon 1.35, rare 1.8, epic 2.4, legendary 3.2) and the weights (a weapon 1.6, a chest piece 1.2, and so on) are facts the whole game depends on: loot, shops, rewards and the validator all need them.

            Facts like these get copied. The loot code types in its own 1.35; the validator of lesson 6.8.6 keeps its own list of rarities; someone saves each item's budget in its row to save working it out. Then one copy changes and the others don't, and the game disagrees with itself.

            **Single source of truth** means keeping each fact in exactly one place, so it can't disagree with a copy of itself somewhere else. Emberfall's design asks for exactly this: one source of truth for each fact.

            **Why you'd want it.** Say playtesters find rare items too strong, and the rare multiplier drops from 1.8 to 1.7. With one table, that's one number, and every budget, every loot roll, every price follows. With copies, it's a hunt through the code, and the copy you miss means a rare sword that's 1.8 in the shop and 1.7 in the loot.

            Think of a family's calendar on the fridge. When the dentist moves an appointment, one person changes it on the calendar, and everyone reads it there. If everyone kept their own diary instead, half the family would turn up on the wrong day.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            ItemRow staff = new ItemRow { name = "Ember staff", slot = "weapon", rarity = "rare", level = 15 };
            Console.WriteLine($"{staff.name}: {ItemBudget.For(staff)} points to spend");

            namespace Emberfall.Rules
            {
                public class ItemRow
                {
                    public string name = "";
                    public string slot = "";
                    public string rarity = "";
                    public int level;
                }

                public static class ItemBudget
                {
                    private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                    {
                        ["common"] = 1.0m,
                        ["uncommon"] = 1.35m,
                        ["rare"] = 1.8m,
                        ["epic"] = 2.4m,
                        ["legendary"] = 3.2m,
                    };

                    private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                    {
                        ["weapon"] = 1.6m,
                        ["chest"] = 1.2m,
                        ["head"] = 1.0m,
                        ["legs"] = 1.0m,
                        ["shoulders"] = 0.8m,
                        ["hands"] = 0.8m,
                        ["waist"] = 0.8m,
                        ["feet"] = 0.8m,
                        ["jewellery"] = 0.6m,
                        ["trinket"] = 0.6m,
                        ["goods"] = 0m,
                    };

                    public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                    public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                    public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                }
            }
            ```

            ```text
            Ember staff: 43 points to spend
            ```

            **Piece by piece:**

            - ItemBudget holds the design's two tables, once. They're private: nothing else can read them, so nothing else can copy them. Everything else asks ItemBudget.
            - The numbers are decimals (lesson 1.10.5), which store 1.35 and 1.8 exactly, so 15 × 1.8 × 1.6 is exactly 43.2. The cast to int (lesson 1.11.4) drops the fraction, so a budget always rounds down.
            - Trade goods, such as a wolf pelt, are sold rather than worn, so the table gives them a weight of 0: nothing to spend.
            - The row holds the level, the rarity and the slot. Its budget isn't in the row at all: it's a **derived value**, worked out from them whenever it's needed.
            - IsRarity and IsSlot let the validator ask which words are allowed, from the same tables, instead of keeping lists of its own.

            **The rules:**

            1. Each fact lives in one place: one table, one constant, one row.
            2. Everything else asks that place for it, and never keeps a copy.
            3. A value that can be worked out from others is worked out, never stored.
            4. A reference holds an ID, not a copy of what it names (lesson 6.8.4).
            5. When you find two copies of a fact, delete one and point to the other.

            **Common mistakes:**

            - Storing a derived value: `"budget": 43` in the file beside the level, rarity and slot. Change the level, forget the budget, and the row disagrees with itself. Which is right?
            - The same table typed twice, once in the loot code and once in the shop's.
            - A validator with its own list of allowed rarities, as lesson 6.8.6's had. Add legendary to the budget's table and forget the validator's list, and every legendary item is refused.
            - A copy of a name in a reference, such as a drop that holds `"Wolf pelt"` beside its ID. Rename the pelt, and the copy is stale.
            """,
        UnderTheHood = """
            **Copies drift.** Two copies of a fact agree on the day they're made. From then on, every change has to be made twice, by someone who remembers there are two. Sooner or later someone doesn't, and nothing warns them: both copies look fine on their own. A single source can't drift, because there's nothing to drift from.

            **Working it out is cheap.** A budget is two lookups and two multiplications. A game can work out thousands every frame without noticing, so there's no need to store one to save time. Storing derived values only makes sense when working them out is genuinely slow, and then the stored copy must be rebuilt from the source whenever the source changes, never edited by hand.

            **Why decimal, not double.** A double holds numbers in binary, which can't hold 1.35 or 1.8 exactly (lesson 1.10.5): it holds the nearest binary number instead. Multiplied together, those tiny errors can land a result just under a whole number that should have been exact, and rounding down would then drop a whole point. Decimal holds tenths and hundredths exactly, so the design's numbers stay the design's numbers.

            **Tables in the rules, numbers in data.** Here the multipliers live in code, in the rules, because they're part of how the game works, as rare as the rules of damage. An item's level and rarity live in the content files, because they change with every item. Both follow the same principle: every fact in one place. Lesson 6.8.8 adds one more fact to every row: whether it's ready for the game at all.
            """,
        Words =
        [
            new GlossaryWord("derived value", "A value worked out from others whenever it's needed, such as an item's budget from its level, rarity and slot, rather than stored."),
        ],
        Examples =
        [
            new WorkedExample(
                "Budgets, worked out",
                """
                using Emberfall.Rules;

                List<ItemRow> items =
                [
                    new ItemRow { name = "Iron sword", slot = "weapon", rarity = "common", level = 5 },
                    new ItemRow { name = "Leather coat", slot = "chest", rarity = "uncommon", level = 6 },
                    new ItemRow { name = "Fang charm", slot = "trinket", rarity = "rare", level = 4 },
                    new ItemRow { name = "Ember staff", slot = "weapon", rarity = "rare", level = 15 },
                    new ItemRow { name = "Wolf pelt", slot = "goods", rarity = "common", level = 3 },
                ];

                foreach (ItemRow item in items)
                {
                    Console.WriteLine($"{item.name,-13} level {item.level,2} {item.rarity,-8} {item.slot,-8} budget {ItemBudget.For(item),2}");
                }

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string name = "";
                        public string slot = "";
                        public string rarity = "";
                        public int level;
                    }

                    public static class ItemBudget
                    {
                        private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                        {
                            ["common"] = 1.0m,
                            ["uncommon"] = 1.35m,
                            ["rare"] = 1.8m,
                            ["epic"] = 2.4m,
                            ["legendary"] = 3.2m,
                        };

                        private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                        {
                            ["weapon"] = 1.6m,
                            ["chest"] = 1.2m,
                            ["head"] = 1.0m,
                            ["legs"] = 1.0m,
                            ["shoulders"] = 0.8m,
                            ["hands"] = 0.8m,
                            ["waist"] = 0.8m,
                            ["feet"] = 0.8m,
                            ["jewellery"] = 0.6m,
                            ["trinket"] = 0.6m,
                            ["goods"] = 0m,
                        };

                        public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                        public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                        public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                    }
                }
                """,
                """
                This prints:

                ```text
                Iron sword    level  5 common   weapon   budget  8
                Leather coat  level  6 uncommon chest    budget  9
                Fang charm    level  4 rare     trinket  budget  4
                Ember staff   level 15 rare     weapon   budget 43
                Wolf pelt     level  3 common   goods    budget  0
                ```

                Every budget comes from the same two tables: 5 × 1.0 × 1.6 is 8, 6 × 1.35 × 1.2 is 9.72, rounded down to 9, and the staff is the design's own 43. The padding (lesson 1.9.11) lines the columns up. No row holds a budget, so none can be wrong.

                **Try this:** change rare's multiplier to `1.7m`. The staff drops to 40, since 15 × 1.7 × 1.6 is 40.8, and you touched one number. The charm stays at 4: 4 × 1.7 × 0.6 is 4.08.
                """),
            new WorkedExample(
                "Two copies drift apart",
                """
                using Emberfall.Rules;

                string[] validatorsOwnList = ["common", "uncommon", "rare", "epic"];
                foreach (string rarity in new[] { "rare", "legendary", "shiny" })
                {
                    bool byCopy = validatorsOwnList.Contains(rarity);
                    bool bySource = ItemBudget.IsRarity(rarity);
                    Console.WriteLine($"{rarity}: the copy says {byCopy}, the source says {bySource}");
                }

                namespace Emberfall.Rules
                {
                    public static class ItemBudget
                    {
                        private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                        {
                            ["common"] = 1.0m,
                            ["uncommon"] = 1.35m,
                            ["rare"] = 1.8m,
                            ["epic"] = 2.4m,
                            ["legendary"] = 3.2m,
                        };

                        public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);
                    }
                }
                """,
                """
                This prints:

                ```text
                rare: the copy says True, the source says True
                legendary: the copy says False, the source says True
                shiny: the copy says False, the source says False
                ```

                The validator's own list was typed before legendary items were planned. When legendary went into the budget's table, nobody remembered the list, so the copy now refuses every legendary item the source accepts. Both look fine on their own; only side by side does the disagreement show. The cure is to delete the copy and ask ItemBudget.

                **Try this:** add `["mythic"] = 4.0m,` to the table. The source accepts mythic at once; the copy still doesn't, and never will until someone remembers it.
                """),
            new WorkedExample(
                "A stored budget goes stale",
                """
                using Emberfall.Rules;

                ItemRow sword = new ItemRow { name = "Iron sword", slot = "weapon", rarity = "common", level = 5, budget = 8 };
                Console.WriteLine($"Stored {sword.budget}, worked out {ItemBudget.For(sword)}");

                sword.level = 10;
                Console.WriteLine($"Stored {sword.budget}, worked out {ItemBudget.For(sword)}");

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string name = "";
                        public string slot = "";
                        public string rarity = "";
                        public int level;
                        public int budget;
                    }

                    public static class ItemBudget
                    {
                        public static int For(ItemRow item) =>
                            (int)(item.level * (item.rarity == "common" ? 1.0m : 1.8m) * (item.slot == "weapon" ? 1.6m : 1.0m));
                    }
                }
                """,
                """
                This prints:

                ```text
                Stored 8, worked out 8
                Stored 8, worked out 16
                ```

                On the day the budget was stored, it was right. Then a designer moved the sword to level 10, and the stored 8 stayed where it was. Now the row says two different things, and code that reads `budget` hands out a level 10 sword with half its points. The worked-out value followed the change by itself. (This ItemBudget is cut down to two rarities and two slots, to keep the example short.)

                **Try this:** delete the `budget` field and its value. Nothing is lost: the budget was never really a fact of its own, only a sum of three others.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                ItemRow coat = new ItemRow { slot = "chest", rarity = "epic", level = 10 };
                Console.WriteLine(ItemBudget.For(coat));

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string slot = "";
                        public string rarity = "";
                        public int level;
                    }

                    public static class ItemBudget
                    {
                        private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                        {
                            ["common"] = 1.0m,
                            ["epic"] = 2.4m,
                        };

                        private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                        {
                            ["weapon"] = 1.6m,
                            ["chest"] = 1.2m,
                        };

                        public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                    }
                }
                """,
                "What does this print?",
                ["28", "28.8", "29", "24"],
                0,
                "10 × 2.4 × 1.2 is 28.8, and the cast to int drops the fraction, so the budget rounds down to 28."),
            new PredictQuestion(
                """
                Dictionary<string, decimal> lootMultipliers = new() { ["rare"] = 1.8m };
                Dictionary<string, decimal> shopMultipliers = new() { ["rare"] = 1.8m };

                lootMultipliers["rare"] = 1.7m;

                Console.WriteLine($"Loot {lootMultipliers["rare"]}, shop {shopMultipliers["rare"]}");
                """,
                "A designer lowered rare's multiplier in one place. What does this print?",
                ["Loot 1.7, shop 1.8", "Loot 1.7, shop 1.7", "Loot 1.8, shop 1.8", "It doesn't compile"],
                0,
                "Two dictionaries are two copies: changing one leaves the other alone. Now a rare sword is worth one thing as loot and another in the shop."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Ask the source",
                Prompt = """
                    The loot code keeps its own copy of the rarity multipliers, and its uncommon has drifted to 1.3. ItemBudget already has the true table and a public `Multiplier(string rarity)`. Delete the loot code's copy and make Describe ask ItemBudget instead, so it prints:

                    ```text
                    Fang charm: rare, x1.8
                    Leather coat: uncommon, x1.35
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    ItemRow charm = new ItemRow { name = "Fang charm", rarity = "rare" };
                    ItemRow coat = new ItemRow { name = "Leather coat", rarity = "uncommon" };
                    Console.WriteLine(Loot.Describe(charm));
                    Console.WriteLine(Loot.Describe(coat));

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string rarity = "";
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                            };

                            public static decimal Multiplier(string rarity) => RarityMultipliers[rarity];
                        }

                        public static class Loot
                        {
                            private static readonly Dictionary<string, decimal> Multipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.3m,
                                ["rare"] = 1.8m,
                            };

                            public static string Describe(ItemRow item) => $"{item.name}: {item.rarity}, x{Multipliers[item.rarity]}";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Fang charm: rare, x1.8
                    Leather coat: uncommon, x1.35
                    """,
                MustContain = ["ItemBudget.Multiplier(item.rarity)"],
                MustNotContain = ["1.3m", "private static readonly Dictionary<string, decimal> Multipliers"],
                Hint = "Loot keeps only Describe, and Describe reads the multiplier from ItemBudget.",
                Solution = """
                    using Emberfall.Rules;

                    ItemRow charm = new ItemRow { name = "Fang charm", rarity = "rare" };
                    ItemRow coat = new ItemRow { name = "Leather coat", rarity = "uncommon" };
                    Console.WriteLine(Loot.Describe(charm));
                    Console.WriteLine(Loot.Describe(coat));

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string rarity = "";
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                            };

                            public static decimal Multiplier(string rarity) => RarityMultipliers[rarity];
                        }

                        public static class Loot
                        {
                            public static string Describe(ItemRow item) => $"{item.name}: {item.rarity}, x{ItemBudget.Multiplier(item.rarity)}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The budget table",
                Prompt = """
                    Write `ItemRow` (name, slot, rarity, level) and a static class `ItemBudget` in namespace Emberfall.Rules. ItemBudget keeps two private dictionaries of decimals: the rarity multipliers (common 1.0, uncommon 1.35, rare 1.8) and the slot weights (weapon 1.6, chest 1.2, trinket 0.6). Its `For(ItemRow item)` gives back level times multiplier times weight, rounded down with a cast to int. Print three budgets:

                    ```text
                    Iron sword: 8
                    Leather coat: 9
                    Ember staff: 43
                    ```

                    The sword is a common weapon of level 5, the coat an uncommon chest of level 6, and the staff a rare weapon of level 15.
                    """,
                ExpectedOutput = """
                    Iron sword: 8
                    Leather coat: 9
                    Ember staff: 43
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class ItemBudget", "Dictionary<string, decimal>", "1.35m", "(int)("],
                MustNotContain = ["Iron sword: 8", ": 43"],
                Hint = "With decimals, write each number with an m: `1.35m`. For is one line: `(int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot])`.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { name = "Iron sword", slot = "weapon", rarity = "common", level = 5 },
                        new ItemRow { name = "Leather coat", slot = "chest", rarity = "uncommon", level = 6 },
                        new ItemRow { name = "Ember staff", slot = "weapon", rarity = "rare", level = 15 },
                    ];

                    foreach (ItemRow item in items)
                    {
                        Console.WriteLine($"{item.name}: {ItemBudget.For(item)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["trinket"] = 0.6m,
                            };

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Work it out, don't store it",
                Prompt = """
                    These rows store their budgets, and the sword's went stale when it moved to level 10. Take the `budget` field out of ItemRow and the values out of the rows, and print each item's budget from `ItemBudget.For(item)` instead:

                    ```text
                    Iron sword: 16
                    Fang charm: 4
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { name = "Iron sword", slot = "weapon", rarity = "common", level = 10, budget = 8 },
                        new ItemRow { name = "Fang charm", slot = "trinket", rarity = "rare", level = 4, budget = 4 },
                    ];

                    foreach (ItemRow item in items)
                    {
                        Console.WriteLine($"{item.name}: {item.budget}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public int budget;
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["rare"] = 1.8m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["trinket"] = 0.6m,
                            };

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }
                    }
                    """,
                ExpectedOutput = """
                    Iron sword: 16
                    Fang charm: 4
                    """,
                MustContain = ["ItemBudget.For(item)"],
                MustNotContain = ["budget = ", "public int budget", "item.budget"],
                Hint = "Three places change: the field goes from the template, `budget = ...` goes from each row, and the loop prints `ItemBudget.For(item)`.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { name = "Iron sword", slot = "weapon", rarity = "common", level = 10 },
                        new ItemRow { name = "Fang charm", slot = "trinket", rarity = "rare", level = 4 },
                    ];

                    foreach (ItemRow item in items)
                    {
                        Console.WriteLine($"{item.name}: {ItemBudget.For(item)}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["rare"] = 1.8m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["trinket"] = 0.6m,
                            };

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.7.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the whole budget",
                Prompt = """
                    Without looking back, write `ItemRow` (name, slot, rarity, level) and `ItemBudget` in namespace Emberfall.Rules, with the design's whole tables: rarities common 1.0, uncommon 1.35, rare 1.8, epic 2.4 and legendary 3.2; slots weapon 1.6, chest 1.2, head and legs 1.0, shoulders, hands, waist and feet 0.8, jewellery and trinket 0.6, and goods 0. Give it IsRarity, IsSlot and For. Print whether `epic` and `mythic` are rarities, whether `waist` is a slot, and two budgets:

                    ```text
                    epic: True
                    mythic: False
                    waist: True
                    Storm crown: 36
                    Gilded boots: 30
                    ```

                    The crown is an epic head piece of level 15; the boots are legendary feet of level 12.
                    """,
                ExpectedOutput = """
                    epic: True
                    mythic: False
                    waist: True
                    Storm crown: 36
                    Gilded boots: 30
                    """,
                MustContain = ["namespace Emberfall.Rules", "ItemBudget.IsRarity(", "ItemBudget.IsSlot(", "ItemBudget.For(", "3.2m", "[\"goods\"] = 0m"],
                MustNotContain = ["Storm crown: 36", "Console.WriteLine(\"epic"],
                Hint = "Two dictionaries with index initializers, `[\"head\"] = 1.0m,`, and three one-line methods. 15 × 2.4 × 1.0 is 36; 12 × 3.2 × 0.8 is 30.72.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"epic: {ItemBudget.IsRarity("epic")}");
                    Console.WriteLine($"mythic: {ItemBudget.IsRarity("mythic")}");
                    Console.WriteLine($"waist: {ItemBudget.IsSlot("waist")}");

                    ItemRow crown = new ItemRow { name = "Storm crown", slot = "head", rarity = "epic", level = 15 };
                    ItemRow boots = new ItemRow { name = "Gilded boots", slot = "feet", rarity = "legendary", level = 12 };
                    Console.WriteLine($"{crown.name}: {ItemBudget.For(crown)}");
                    Console.WriteLine($"{boots.name}: {ItemBudget.For(boots)}");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The validator asks the budget",
                Prompt = """
                    This validator keeps its own list of rarities, which forgot legendary, so it refuses the gilded boots. Delete its list and make it ask `ItemBudget.IsRarity` instead, with the message `rarity "..." isn't a known rarity.`, so only the real problem is left. While you're there, make the last line say `1 problem.` when there's one, and `problems` otherwise:

                    ```text
                    item.ring.dull: rarity "shiny" isn't a known rarity.
                    1 problem.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.boots.gilded", rarity = "legendary" });
                    content.items.Add(new ItemRow { id = "item.ring.dull", rarity = "shiny" });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} problems.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string rarity = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);
                        }

                        public static class ContentCheck
                        {
                            private static readonly string[] Rarities = { "common", "uncommon", "rare", "epic" };

                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (ItemRow item in content.items)
                                {
                                    if (Array.IndexOf(Rarities, item.rarity) < 0)
                                    {
                                        problems.Add($"{item.id}: rarity \"{item.rarity}\" isn't one of {string.Join(", ", Rarities)}.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    item.ring.dull: rarity "shiny" isn't a known rarity.
                    1 problem.
                    """,
                MustContain = ["ItemBudget.IsRarity(item.rarity)", "isn't a known rarity."],
                MustNotContain = ["string[] Rarities", "Console.WriteLine(\"1 problem"],
                Hint = "The check becomes `if (!ItemBudget.IsRarity(item.rarity))`. For the last line, `problems.Count == 1 ? \"problem\" : \"problems\"` picks the word.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.boots.gilded", rarity = "legendary" });
                    content.items.Add(new ItemRow { id = "item.ring.dull", rarity = "shiny" });

                    List<string> problems = ContentCheck.Problems(content);
                    foreach (string problem in problems)
                    {
                        Console.WriteLine(problem);
                    }

                    Console.WriteLine($"{problems.Count} {(problems.Count == 1 ? "problem" : "problems")}.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string rarity = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                foreach (ItemRow item in content.items)
                                {
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{item.id}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The budget, tested",
                Prompt = """
                    Write `ItemRow` (slot, rarity, level) and `ItemBudget` with the design's whole tables, as in exercise 4, in namespace Emberfall.Rules, and NUnit tests in a class `ItemBudgetTests`:

                    1. `The_budget_is_level_times_multiplier_times_weight`, a [TestCase] with level, rarity, slot and the budget expected: `(15, "rare", "weapon", 43)`, `(5, "common", "weapon", 8)`, `(6, "uncommon", "chest", 9)` and `(10, "epic", "trinket", 14)`.
                    2. `Goods_have_nothing_to_spend`: a level 30 legendary item in the goods slot has a budget of 0.
                    3. `Only_the_tables_words_are_known`: legendary is a rarity, mythic isn't, and goods is a slot.

                    ```text
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(15, "rare", "weapon", 43)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(5, "common", "weapon", 8)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(6, "uncommon", "chest", 9)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(10, "epic", "trinket", 14)
                    Passed: ItemBudgetTests.Goods_have_nothing_to_spend
                    Passed: ItemBudgetTests.Only_the_tables_words_are_known
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(15, "rare", "weapon", 43)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(5, "common", "weapon", 8)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(6, "uncommon", "chest", 9)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(10, "epic", "trinket", 14)
                    Passed: ItemBudgetTests.Goods_have_nothing_to_spend
                    Passed: ItemBudgetTests.Only_the_tables_words_are_known
                    """,
                MustContain = ["using NUnit.Framework;", "[TestCase(15, \"rare\", \"weapon\", 43)]", "ItemBudget.For(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "The TestCase method takes `(int level, string rarity, string slot, int expected)`, builds an ItemRow from them, and checks For against expected.",
                Solution = """
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ItemBudgetTests
                    {
                        [TestCase(15, "rare", "weapon", 43)]
                        [TestCase(5, "common", "weapon", 8)]
                        [TestCase(6, "uncommon", "chest", 9)]
                        [TestCase(10, "epic", "trinket", 14)]
                        public void The_budget_is_level_times_multiplier_times_weight(int level, string rarity, string slot, int expected)
                        {
                            ItemRow item = new ItemRow { slot = slot, rarity = rarity, level = level };

                            Assert.That(ItemBudget.For(item), Is.EqualTo(expected));
                        }

                        [Test]
                        public void Goods_have_nothing_to_spend()
                        {
                            ItemRow relic = new ItemRow { slot = "goods", rarity = "legendary", level = 30 };

                            Assert.That(ItemBudget.For(relic), Is.EqualTo(0));
                        }

                        [Test]
                        public void Only_the_tables_words_are_known()
                        {
                            Assert.That(ItemBudget.IsRarity("legendary"), Is.True);
                            Assert.That(ItemBudget.IsRarity("mythic"), Is.False);
                            Assert.That(ItemBudget.IsSlot("goods"), Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A price worked out from the budget",
                Prompt = """
                    Derived values can build on each other. Write `ItemRow` (name, slot, rarity, level), `ItemBudget` (common 1.0, rare 1.8; weapon 1.6, trinket 0.6) and a static class `Prices` in namespace Emberfall.Rules. In this exercise a merchant pays 3 gold for each point of budget, but never less than 1 gold: `Prices.Sell(ItemRow item)` works that out from `ItemBudget.For(item)`, with Math.Max. Neither the budget nor the price is stored anywhere. Print:

                    ```text
                    Iron sword: budget 8, sells for 24 gold
                    Fang charm: budget 4, sells for 12 gold
                    Bent nail: budget 0, sells for 1 gold
                    ```

                    The sword is a common weapon of level 5, the charm a rare trinket of level 4, and the nail a common trinket of level 1.
                    """,
                ExpectedOutput = """
                    Iron sword: budget 8, sells for 24 gold
                    Fang charm: budget 4, sells for 12 gold
                    Bent nail: budget 0, sells for 1 gold
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class Prices", "ItemBudget.For(item)", "Math.Max("],
                MustNotContain = ["24 gold", "public int price", "public int budget"],
                Hint = "Sell is one line: `Math.Max(1, ItemBudget.For(item) * 3)`. The nail's budget is 1 × 1.0 × 0.6, rounded down to 0.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { name = "Iron sword", slot = "weapon", rarity = "common", level = 5 },
                        new ItemRow { name = "Fang charm", slot = "trinket", rarity = "rare", level = 4 },
                        new ItemRow { name = "Bent nail", slot = "trinket", rarity = "common", level = 1 },
                    ];

                    foreach (ItemRow item in items)
                    {
                        Console.WriteLine($"{item.name}: budget {ItemBudget.For(item)}, sells for {Prices.Sell(item)} gold");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["rare"] = 1.8m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["trinket"] = 0.6m,
                            };

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class Prices
                        {
                            public static int Sell(ItemRow item) => Math.Max(1, ItemBudget.For(item) * 3);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Find the stale copies",
                Prompt = """
                    An old content file stored every item's budget, and some went stale. Before the field is deleted, a designer wants to know which. Write `ItemRow` (id, slot, rarity, level, and `oldBudget`, the stored copy) and `ItemBudget` (common 1.0, uncommon 1.35, rare 1.8; weapon 1.6, chest 1.2, trinket 0.6) in namespace Emberfall.Rules, and a static class `StaleCopies` whose `Find(List<ItemRow> items)` gives back a line for every item whose stored budget isn't what the formula gives. Print each line, then a summary:

                    ```text
                    item.sword.iron: stored 8, but the formula gives 16.
                    item.coat.leather: stored 10, but the formula gives 9.
                    2 of 3 stored budgets are stale.
                    ```

                    The items: `item.sword.iron`, a common weapon of level 10, stored 8; `item.charm.fang`, a rare trinket of level 4, stored 4; `item.coat.leather`, an uncommon chest of level 6, stored 10.
                    """,
                ExpectedOutput = """
                    item.sword.iron: stored 8, but the formula gives 16.
                    item.coat.leather: stored 10, but the formula gives 9.
                    2 of 3 stored budgets are stale.
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class StaleCopies", "StaleCopies.Find(", "ItemBudget.For(item)"],
                MustNotContain = ["formula gives 16", "2 of 3"],
                Hint = "Find walks the items, works out each budget with ItemBudget.For, and adds a line whenever it differs from oldBudget. The summary counts the lines Find gave back against the number of items.",
                Solution = """
                    using Emberfall.Rules;

                    List<ItemRow> items =
                    [
                        new ItemRow { id = "item.sword.iron", slot = "weapon", rarity = "common", level = 10, oldBudget = 8 },
                        new ItemRow { id = "item.charm.fang", slot = "trinket", rarity = "rare", level = 4, oldBudget = 4 },
                        new ItemRow { id = "item.coat.leather", slot = "chest", rarity = "uncommon", level = 6, oldBudget = 10 },
                    ];

                    List<string> stale = StaleCopies.Find(items);
                    foreach (string line in stale)
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"{stale.Count} of {items.Count} stored budgets are stale.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public int oldBudget;
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["trinket"] = 0.6m,
                            };

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class StaleCopies
                        {
                            public static List<string> Find(List<ItemRow> items)
                            {
                                List<string> stale = new List<string>();
                                foreach (ItemRow item in items)
                                {
                                    int budget = ItemBudget.For(item);
                                    if (budget != item.oldBudget)
                                    {
                                        stale.Add($"{item.id}: stored {item.oldBudget}, but the formula gives {budget}.");
                                    }
                                }

                                return stale;
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.7.pc1",
                Title = "One budget table, asked by the checks",
                Steps = """
                    1. In Practice, click Assets/Scripts/Rules, make a MonoBehaviour Script called ItemBudget, and replace everything in it with the first file below.
                    2. Click Assets/Scripts/Tests and make a C# Test Script called ItemBudgetTests with the second file: exercise 6's tests.
                    3. Open Assets/Scripts/Rules/ContentCheck.cs. Delete the line that starts `private static readonly string[] Rarities`. Then replace the whole `if (Array.IndexOf(Rarities, item.rarity) < 0)` check, braces and all, with the third block below, which asks ItemBudget about rarities and slots.
                    4. Open Assets/Scripts/Tests/ContentCheckTests.cs. In WithWolf, the pelt has no slot, which the check now catches: add `slot = "goods",` before its `rarity`.
                    5. Save all four, switch to Unity, and check the Console window has no red errors. Open the Test Runner and click Run All in the EditMode tab.
                    6. Open the Content scene, press Play, and stop. Then, in Notepad, change the pelt's `"rarity"` in items.json to `"plain"` and the charm's `"slot"` to `"neck"`. Save, press Play, and stop. Put both back and save.

                    ```
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ItemBudgetTests
                    {
                        [TestCase(15, "rare", "weapon", 43)]
                        [TestCase(5, "common", "weapon", 8)]
                        [TestCase(6, "uncommon", "chest", 9)]
                        [TestCase(10, "epic", "trinket", 14)]
                        public void The_budget_is_level_times_multiplier_times_weight(int level, string rarity, string slot, int expected)
                        {
                            ItemRow item = new ItemRow { slot = slot, rarity = rarity, level = level };

                            Assert.That(ItemBudget.For(item), Is.EqualTo(expected));
                        }

                        [Test]
                        public void Goods_have_nothing_to_spend()
                        {
                            ItemRow relic = new ItemRow { slot = "goods", rarity = "legendary", level = 30 };

                            Assert.That(ItemBudget.For(relic), Is.EqualTo(0));
                        }

                        [Test]
                        public void Only_the_tables_words_are_known()
                        {
                            Assert.That(ItemBudget.IsRarity("legendary"), Is.True);
                            Assert.That(ItemBudget.IsRarity("mythic"), Is.False);
                            Assert.That(ItemBudget.IsSlot("goods"), Is.True);
                        }
                    }
                    ```

                    ```
                    if (!ItemBudget.IsRarity(item.rarity))
                    {
                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                    }

                    if (!ItemBudget.IsSlot(item.slot))
                    {
                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists ItemBudgetTests with six green ticks, and ContentCheckTests and ContentIdsTests stay green. Play loads as before, `Loaded 3 items and 2 monsters.`. With the two changes, the Console window shows the red `item.pelt.wolf: rarity "plain" isn't a known rarity.`, `item.charm.fang: slot "neck" isn't a known slot.` and `2 content problems. Fix them, and the game will load.`, and nothing loads. The allowed rarities and slots now live in exactly one place, ItemBudget, and the checks ask it.
                    """,
                Troubleshooting = """
                    - `The name 'Rarities' does not exist in the current context`, **CS0103**: an old line still uses the deleted array. Search ContentCheck.cs for Rarities and replace that check as in step 3.
                    - A ContentCheckTests test fails with `slot "" isn't a known slot.`: step 4 was missed, so the test's pelt still has no slot.
                    - `Literal of type double cannot be implicitly converted to type 'decimal'`, **CS0664**: a number in a table is missing its m, such as `1.35` for `1.35m`.
                    - A budget test is a point or more off: a number in a table has the wrong digits. Compare the tables with the design's.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.7.d1",
                Prompt = """
                    The design says a level 15 rare staff has 43 points to spend, but this prints:

                    ```text
                    Ember staff: 24
                    ```

                    Fix ItemBudget.For so it prints:

                    ```text
                    Ember staff: 43
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    ItemRow staff = new ItemRow { name = "Ember staff", slot = "weapon", rarity = "rare", level = 15 };
                    Console.WriteLine($"{staff.name}: {ItemBudget.For(staff)}");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["rare"] = 1.8m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                            };

                            public static int For(ItemRow item) => (int)(item.level * (int)RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }
                    }
                    """,
                ExpectedOutput = "Ember staff: 43",
                Hint = "24 is 15 × 1 × 1.6. Where does 1.8 turn into 1? Round once, at the very end.",
                Solution = """
                    using Emberfall.Rules;

                    ItemRow staff = new ItemRow { name = "Ember staff", slot = "weapon", rarity = "rare", level = 15 };
                    Console.WriteLine($"{staff.name}: {ItemBudget.For(staff)}");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["rare"] = 1.8m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                            };

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does single source of truth mean?",
                null,
                ["Keeping each fact in exactly one place, so it can't disagree with a copy of itself", "Keeping all of a game's content in one file", "Having one programmer in charge of the content", "Loading the content only once"],
                0,
                "A fact with one home can't drift. Everything else asks that home for it."),
            new QuizQuestion(
                "An item's row holds its level, rarity and slot. Should it also hold its budget?",
                null,
                ["No: the budget is worked out from those three, so storing it makes a copy that can go stale", "Yes: it saves time when the game runs", "Yes: designers need to see it in the file", "Only for rare items"],
                0,
                "A derived value is worked out when it's needed. A stored copy disagrees the first time someone changes the level and forgets the budget."),
            new QuizQuestion(
                "Why are the budget's multipliers decimals rather than doubles?",
                null,
                ["Decimal stores 1.35 and 1.8 exactly, so a budget that should be a whole number is one, and rounding down can't lose a point", "Decimals are faster", "Unity doesn't support double", "Dictionaries can't hold doubles"],
                0,
                "A double holds the nearest binary number to 1.35, not 1.35 itself. Decimal keeps tenths and hundredths exact."),
            new QuizQuestion(
                "The validator kept its own list of rarities. What's the fix?",
                null,
                ["Delete the list and ask ItemBudget.IsRarity, the one table every rarity is in", "Copy the new rarity into the list as well", "Check rarities in the loader instead", "Remove the rarity check"],
                0,
                "Two lists of the same words drift. Keeping one and asking it means a new rarity is known everywhere at once."),
        ],
        RecapCards =
        [
            new RecapCard("6.8.7.c1", "What is a single source of truth?", "Keeping each fact in exactly one place, so it can't disagree with a copy of itself somewhere else."),
            new RecapCard("6.8.7.c2", "What is a derived value, and where does it live?", "A value worked out from others, such as a budget from level, rarity and slot. It lives nowhere: it's worked out when it's needed."),
            new RecapCard("6.8.7.c3", "What is an item's budget in Emberfall?", "Its level times its rarity's multiplier times its slot's weight, rounded down: a level 15 rare weapon has 15 × 1.8 × 1.6, so 43."),
            new RecapCard("6.8.7.c4", "What do you do when you find two copies of a fact?", "Delete one, and make everything that used it ask the other."),
        ],
    };

    private static LessonContent AStatusOnEveryRow() => new()
    {
        LessonId = "6.8.8",
        Concept = """
            Content isn't all finished at once. A designer adds a dire wolf with guessed numbers and no tell yet. A writer is halfway through a staff's description. And sometimes content is taken out: the ember ring made fights too easy, so it's gone. But its row can't simply be deleted, because lesson 6.8.3's rule says an ID is never reused, and players' saves still name it.

            **Content status** is a mark on each row of content saying how finished it is, such as draft, ready or cut, so unfinished content stays out of the game. Every row gets a `status` field, and it holds one of three words:

            - `draft`: being worked on. Its numbers may be guesses and its fields may be empty. The game leaves it out.
            - `ready`: finished and checked. Only ready rows are in the game.
            - `cut`: taken out for good. The game leaves it out, but the row stays in the file, so its ID stays taken for ever.

            **Why you'd want it.** Content can live in the files while it's being made, checked into Git with everything else, without a half-made wolf turning up in a player's fight. And a cut item stays on record: anyone adding a new ring sees that item.ring.ember is taken, and the validator refuses it.

            Emberfall's design bible gives its master tables a status on every row too, with five steps from Idea to Locked. Those steps are for the people making the game. The game itself only needs to know one thing about a row: is it in or out? So the files use three words, and ready means in.

            Think of a restaurant's kitchen. Dishes the chef is still testing aren't printed on the menu. Dishes on the menu are ready to order. A dish taken off the menu is crossed out in the recipe book, not torn out, so no one gives its name to something new.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            ContentFile content = new ContentFile();
            content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = ContentStatus.Ready });
            content.items.Add(new ItemRow { id = "item.staff.ember", name = "Ember staff", status = ContentStatus.Draft });
            content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = ContentStatus.Cut });

            ContentDatabase game = new ContentDatabase(content);
            Console.WriteLine($"{game.ItemCount} of {content.items.Count} items are in the game.");

            namespace Emberfall.Rules
            {
                public static class ContentStatus
                {
                    public const string Draft = "draft";
                    public const string Ready = "ready";
                    public const string Cut = "cut";

                    public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                }

                public class ItemRow
                {
                    public string id = "";
                    public string name = "";
                    public string status = "";
                }

                public class ContentFile
                {
                    public List<ItemRow> items = new List<ItemRow>();
                }

                public class ContentDatabase
                {
                    private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                    public ContentDatabase(ContentFile content)
                    {
                        foreach (ItemRow item in content.items)
                        {
                            if (item.status == ContentStatus.Ready)
                            {
                                _items[item.id] = item;
                            }
                        }
                    }

                    public int ItemCount => _items.Count;
                }
            }
            ```

            ```text
            1 of 3 items are in the game.
            ```

            **Piece by piece:**

            - ContentStatus holds the three words once, as constants (lesson 1.10.9), the single source of truth of lesson 6.8.7. Code compares with `ContentStatus.Ready`, never with a `"ready"` typed again, so a typo can't hide.
            - The status is a word, not an enum, for the reason of lesson 6.8.2: the files say `"status": "draft"`, which a designer can read.
            - ContentDatabase only takes ready rows into its lookups. The draft staff and the cut ring are still in the ContentFile, so the validator can see them, but the game can't find them.

            **What the validator does with statuses.** Every row, whatever its status, has its ID checked and counted, so a draft or a cut row keeps its ID taken; and its status must be one of the three words. Only ready rows have the rest of their fields checked, because a draft is allowed to be unfinished. And a ready row may only point at ready rows: a ready wolf that drops a draft staff would drop something the game doesn't have, so that's a problem too, `mon.wolf.dire: drops item.staff.ember, which isn't ready (draft).`

            **The rules:**

            1. Every row has a status: draft, ready or cut. A row with none is a problem.
            2. Only ready rows go into the game's lookups.
            3. Every row's ID counts, so a draft's or a cut row's ID can't be used again.
            4. Only ready rows have all their fields checked.
            5. A ready row may only point at ready rows.
            6. Cut a row by marking it cut, never by deleting it.

            **Common mistakes:**

            - Deleting a cut row. Its ID looks free, someone reuses it, and old saves load the wrong thing.
            - Checking a draft's every field, so a designer can't save work in progress without a wall of problems.
            - Letting a ready monster drop a draft item. The draft isn't in the game, so the loot roll finds nothing.
            - Typing `"ready"` in several places instead of using the constant. One typo, `"redy"`, and a row is silently left out.
            """,
        UnderTheHood = """
            **Why not just a bool?** A field `inGame` that's true or false would keep drafts out, but it can't tell a draft from a cut row, and they mean different things: a draft is coming, a cut row never will. Tools can count what's still to do by counting drafts, and the validator can say "which isn't ready (draft)" or "(cut)" so the designer knows whether to finish the item or pick another.

            **A missing status is a problem.** JsonUtility gives a row with no `"status"` key the starting value, `""`. If the game treated `""` as ready, a row someone forgot to mark would slip into the game unchecked; if it treated it as draft, the row would vanish without a word. Neither is safe, so the validator reports it, and the designer decides.

            **The order of the checks.** The validator still walks the items first, now keeping each ID with its status in a Dictionary rather than a HashSet. When it reaches a ready monster's drops, it can tell three cases apart: an ID that isn't there at all, one that's there but not ready, and one that's ready.

            **Saves and cut content.** A save holding item.ring.ember can still be loaded: the ID is known, and the code that loads saves (unit 10.1) can say the ring was taken out of the game, perhaps swapping it for gold, rather than failing on an ID it's never heard of. That's only possible because the cut row is still there.
            """,
        Examples =
        [
            new WorkedExample(
                "Drafts and cut rows stay out",
                """
                using Emberfall.Rules;

                ContentFile content = new ContentFile();
                content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = ContentStatus.Ready });
                content.items.Add(new ItemRow { id = "item.charm.fang", name = "Fang charm", status = ContentStatus.Ready });
                content.items.Add(new ItemRow { id = "item.staff.ember", name = "Ember staff", status = ContentStatus.Draft });
                content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = ContentStatus.Cut });

                ContentDatabase game = new ContentDatabase(content);
                Console.WriteLine($"In the game: {game.ItemCount} items.");
                Console.WriteLine($"Drafts: {content.items.Count(item => item.status == ContentStatus.Draft)}, cut: {content.items.Count(item => item.status == ContentStatus.Cut)}.");
                foreach (string id in new[] { "item.charm.fang", "item.staff.ember", "item.ring.ember" })
                {
                    Console.WriteLine($"{id}: {(game.Has(id) ? "in the game" : "left out")}");
                }

                namespace Emberfall.Rules
                {
                    public static class ContentStatus
                    {
                        public const string Draft = "draft";
                        public const string Ready = "ready";
                        public const string Cut = "cut";

                        public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                    }

                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                        public string status = "";
                    }

                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                    }

                    public class ContentDatabase
                    {
                        private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                        public ContentDatabase(ContentFile content)
                        {
                            foreach (ItemRow item in content.items)
                            {
                                if (item.status == ContentStatus.Ready)
                                {
                                    _items[item.id] = item;
                                }
                            }
                        }

                        public int ItemCount => _items.Count;

                        public bool Has(string id) => _items.ContainsKey(id);
                    }
                }
                """,
                """
                This prints:

                ```text
                In the game: 2 items.
                Drafts: 1, cut: 1.
                item.charm.fang: in the game
                item.staff.ember: left out
                item.ring.ember: left out
                ```

                The file holds four rows; the game holds two. LINQ's Count with a condition counts the rows of each status straight from the file. The staff will join the game the day its status says ready; the ring never will.

                **Try this:** set the staff's status to `ContentStatus.Ready`. It's in the game, and the count goes to 3, with no other change.
                """),
            new WorkedExample(
                "What the validator says about statuses",
                """
                using Emberfall.Rules;

                ContentFile content = new ContentFile();
                content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = "ready" });
                content.items.Add(new ItemRow { id = "item.staff.ember", status = "draft" });
                content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = "cut" });
                content.items.Add(new ItemRow { id = "item.ring.ember", name = "Cursed ring", status = "ready" });
                content.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword", status = "redy" });
                content.monsters.Add(new MonsterRow { id = "mon.wolf.dire", name = "Dire wolf", status = "ready", drops = ["item.pelt.wolf", "item.staff.ember"] });

                foreach (string problem in ContentCheck.Problems(content))
                {
                    Console.WriteLine(problem);
                }

                namespace Emberfall.Rules
                {
                    public static class ContentStatus
                    {
                        public const string Draft = "draft";
                        public const string Ready = "ready";
                        public const string Cut = "cut";

                        public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                    }

                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                        public string status = "";
                    }

                    public class MonsterRow
                    {
                        public string id = "";
                        public string name = "";
                        public string status = "";
                        public List<string> drops = new List<string>();
                    }

                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }

                    public static class ContentCheck
                    {
                        public static List<string> Problems(ContentFile content)
                        {
                            List<string> problems = new List<string>();
                            Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                            foreach (ItemRow item in content.items)
                            {
                                CheckIdAndStatus(item.id, item.status, itemStatuses, problems);
                                if (item.status == ContentStatus.Ready && item.name == "")
                                {
                                    problems.Add($"{item.id}: has no name.");
                                }
                            }

                            Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                            foreach (MonsterRow monster in content.monsters)
                            {
                                CheckIdAndStatus(monster.id, monster.status, monsterStatuses, problems);
                                if (monster.status != ContentStatus.Ready)
                                {
                                    continue;
                                }

                                foreach (string drop in monster.drops)
                                {
                                    if (!itemStatuses.TryGetValue(drop, out string status))
                                    {
                                        problems.Add($"{monster.id}: drops {drop}, which isn't an item.");
                                    }
                                    else if (status != ContentStatus.Ready)
                                    {
                                        problems.Add($"{monster.id}: drops {drop}, which isn't ready ({status}).");
                                    }
                                }
                            }

                            return problems;
                        }

                        private static void CheckIdAndStatus(string id, string status, Dictionary<string, string> statuses, List<string> problems)
                        {
                            if (statuses.ContainsKey(id))
                            {
                                problems.Add($"{id}: is used twice.");
                            }
                            else
                            {
                                statuses[id] = status;
                            }

                            if (!ContentStatus.IsKnown(status))
                            {
                                problems.Add($"{id}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                item.ring.ember: is used twice.
                item.sword.iron: status "redy" isn't draft, ready or cut.
                mon.wolf.dire: drops item.staff.ember, which isn't ready (draft).
                ```

                The draft staff has no name, and that's fine: drafts aren't checked field by field. The cut ring's ID is still taken, so the cursed ring that tried to reuse it is caught. The misspelt status is caught rather than quietly treated as out. And the dire wolf, ready for the game, drops a staff that isn't, which the Dictionary of statuses can tell apart from an item that doesn't exist at all. The message builds its list of words from the constants, so it can never disagree with them. (This ContentCheck is cut down to the checks that involve statuses.)

                **Try this:** mark the dire wolf as a draft. Its drops aren't checked any more, so its line goes: a draft may point at drafts while both are being made.
                """),
            new WorkedExample(
                "Statuses in the files",
                """"
                using Emberfall.Rules;
                using Sharpen.Engine;

                string folder = Path.Combine(Application.streamingAssetsPath, "Content");
                Directory.CreateDirectory(folder);
                File.WriteAllText(Path.Combine(folder, "items.json"), """
                    {
                      "items": [
                        { "id": "item.pelt.wolf", "name": "Wolf pelt", "status": "ready" },
                        { "id": "item.charm.fang", "name": "Fang charm", "status": "ready" },
                        { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                        { "id": "item.ring.ember", "name": "Ember ring", "status": "cut" }
                      ]
                    }
                    """);

                new GameObject("Content Loader").AddComponent<ContentLoader>();
                Application.Run();

                public class ContentLoader : MonoBehaviour
                {
                    void Awake()
                    {
                        string path = Path.Combine(Application.streamingAssetsPath, "Content", "items.json");
                        ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                        ContentDatabase game = new ContentDatabase(file);
                        int leftOut = file.items.Count - game.ItemCount;
                        Debug.Log($"Loaded {game.ItemCount} items, and left out {leftOut} that aren't ready.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class ContentStatus
                    {
                        public const string Draft = "draft";
                        public const string Ready = "ready";
                        public const string Cut = "cut";

                        public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                    }

                    [Serializable]
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                        public string status = "";
                    }

                    [Serializable]
                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                    }

                    public class ContentDatabase
                    {
                        private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                        public ContentDatabase(ContentFile content)
                        {
                            foreach (ItemRow item in content.items)
                            {
                                if (item.status == ContentStatus.Ready)
                                {
                                    _items[item.id] = item;
                                }
                            }
                        }

                        public int ItemCount => _items.Count;
                    }
                }
                """",
                """
                This logs:

                ```text
                Loaded 2 items, and left out 2 that aren't ready.
                ```

                In the file, the status is one more key on each row, as plain as the name. The loader reads every row, and the database keeps the ready ones. A designer finishing the staff changes one word in the file, `"draft"` to `"ready"`, and it's in the game the next time it starts.

                **Try this:** take the `"status"` key off the pelt's row. It's left out too, since `""` isn't ready, and nothing says why: that's why the validator reports a row with no status.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                ContentFile content = new ContentFile();
                content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", status = ContentStatus.Ready });
                content.monsters.Add(new MonsterRow { id = "mon.wolf.dire", status = ContentStatus.Draft });
                content.monsters.Add(new MonsterRow { id = "mon.rat.cellar", status = "Ready" });
                content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", status = ContentStatus.Ready });
                Console.WriteLine(new ContentDatabase(content).MonsterCount);

                namespace Emberfall.Rules
                {
                    public static class ContentStatus
                    {
                        public const string Draft = "draft";
                        public const string Ready = "ready";
                        public const string Cut = "cut";
                    }

                    public class MonsterRow
                    {
                        public string id = "";
                        public string status = "";
                    }

                    public class ContentFile
                    {
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }

                    public class ContentDatabase
                    {
                        private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                        public ContentDatabase(ContentFile content)
                        {
                            foreach (MonsterRow monster in content.monsters)
                            {
                                if (monster.status == ContentStatus.Ready)
                                {
                                    _monsters[monster.id] = monster;
                                }
                            }
                        }

                        public int MonsterCount => _monsters.Count;
                    }
                }
                """,
                "What does this print?",
                ["2", "3", "4", "1"],
                0,
                "The grey wolf and the boar are ready. The dire wolf is a draft, and the rat's \"Ready\" has a capital, so it isn't \"ready\" and is left out too. The validator would report that status; the database just leaves the row out."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Dictionary<string, string> itemStatuses = new()
                {
                    ["item.pelt.wolf"] = ContentStatus.Ready,
                    ["item.ring.ember"] = ContentStatus.Cut,
                };

                foreach (string drop in new[] { "item.pelt.wolf", "item.ring.ember", "item.ring.frost" })
                {
                    if (!itemStatuses.TryGetValue(drop, out string? status))
                    {
                        Console.WriteLine($"{drop}: isn't an item");
                    }
                    else if (status != ContentStatus.Ready)
                    {
                        Console.WriteLine($"{drop}: isn't ready ({status})");
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class ContentStatus
                    {
                        public const string Draft = "draft";
                        public const string Ready = "ready";
                        public const string Cut = "cut";
                    }
                }
                """,
                "A ready monster drops these three. What does this print?",
                ["item.ring.ember: isn't ready (cut), then item.ring.frost: isn't an item", "item.ring.frost: isn't an item", "Nothing: all three are fine", "item.ring.ember: isn't an item, then item.ring.frost: isn't an item"],
                0,
                "The pelt is ready, so it says nothing. The ring is known but cut. The frost ring isn't in the dictionary at all. Keeping each ID with its status tells the last two apart."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.8.e1",
                Tier = ExerciseTier.Core,
                Title = "The staff isn't finished",
                Prompt = """
                    The ember staff's numbers are still guesses, but it's marked ready, so it's in the game. Mark it as a draft, with `ContentStatus.Draft`, so it prints:

                    ```text
                    2 of 3 items are in the game.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.charm.fang", name = "Fang charm", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.staff.ember", name = "Ember staff", status = ContentStatus.Ready });

                    ContentDatabase game = new ContentDatabase(content);
                    Console.WriteLine($"{game.ItemCount} of {content.items.Count} items are in the game.");

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;
                        }
                    }
                    """,
                ExpectedOutput = "2 of 3 items are in the game.",
                MustContain = ["name = \"Ember staff\", status = ContentStatus.Draft"],
                MustNotContain = ["status = \"draft\""],
                Hint = "Only the staff's row changes: its status.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.charm.fang", name = "Fang charm", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.staff.ember", name = "Ember staff", status = ContentStatus.Draft });

                    ContentDatabase game = new ContentDatabase(content);
                    Console.WriteLine($"{game.ItemCount} of {content.items.Count} items are in the game.");

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Three words, once",
                Prompt = """
                    Write a static class `ContentStatus` in namespace Emberfall.Rules with three constants, `Draft`, `Ready` and `Cut`, holding `draft`, `ready` and `cut`, and `IsKnown(string status)`, true for exactly those three. Check four words:

                    ```text
                    "ready": known
                    "cut": known
                    "Draft": unknown
                    "": unknown
                    ```
                    """,
                ExpectedOutput = """
                    "ready": known
                    "cut": known
                    "Draft": unknown
                    "": unknown
                    """,
                MustContain = ["namespace Emberfall.Rules", "public const string Draft = \"draft\";", "ContentStatus.IsKnown("],
                MustNotContain = ["\"ready\": known", "Console.WriteLine(\"\\\""],
                Hint = "IsKnown is one line: `status == Draft || status == Ready || status == Cut`. Print each word in quotes, so the empty one shows.",
                Solution = """
                    using Emberfall.Rules;

                    foreach (string word in new[] { "ready", "cut", "Draft", "" })
                    {
                        Console.WriteLine($"\"{word}\": {(ContentStatus.IsKnown(word) ? "known" : "unknown")}");
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Only ready rows",
                Prompt = """
                    This database takes every row into the game, drafts and cut rows too. Make its constructor add only the monsters whose status is `ContentStatus.Ready`, so it prints:

                    ```text
                    2 monsters in the game.
                    mon.wolf.dire: False
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", status = ContentStatus.Ready });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.dire", status = ContentStatus.Draft });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.ash", status = ContentStatus.Cut });
                    content.monsters.Add(new MonsterRow { id = "mon.rat.cellar", status = ContentStatus.Ready });

                    ContentDatabase game = new ContentDatabase(content);
                    Console.WriteLine($"{game.MonsterCount} monsters in the game.");
                    Console.WriteLine($"mon.wolf.dire: {game.Has("mon.wolf.dire")}");

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    _monsters[monster.id] = monster;
                                }
                            }

                            public int MonsterCount => _monsters.Count;

                            public bool Has(string id) => _monsters.ContainsKey(id);
                        }
                    }
                    """,
                ExpectedOutput = """
                    2 monsters in the game.
                    mon.wolf.dire: False
                    """,
                MustContain = ["monster.status == ContentStatus.Ready"],
                MustNotContain = ["Console.WriteLine(\"2 monsters"],
                Hint = "Wrap the line that adds a monster in `if (monster.status == ContentStatus.Ready) { ... }`.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", status = ContentStatus.Ready });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.dire", status = ContentStatus.Draft });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.ash", status = ContentStatus.Cut });
                    content.monsters.Add(new MonsterRow { id = "mon.rat.cellar", status = ContentStatus.Ready });

                    ContentDatabase game = new ContentDatabase(content);
                    Console.WriteLine($"{game.MonsterCount} monsters in the game.");
                    Console.WriteLine($"mon.wolf.dire: {game.Has("mon.wolf.dire")}");

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int MonsterCount => _monsters.Count;

                            public bool Has(string id) => _monsters.ContainsKey(id);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.8.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: in or out",
                Prompt = """
                    Without looking back, write `ContentStatus` (Draft, Ready, Cut and IsKnown), `ItemRow` (id, name, status), `ContentFile` (items) and a `ContentDatabase` that takes only ready items and has ItemCount, in namespace Emberfall.Rules. The file holds the wolf pelt and the fang charm (ready), the ember staff (draft), and the ember ring and the bronze sword (cut). Print how many are in the game, then how many of each other status, counted from the file with LINQ's Count:

                    ```text
                    In the game: 2
                    Drafts: 1
                    Cut: 2
                    ```
                    """,
                ExpectedOutput = """
                    In the game: 2
                    Drafts: 1
                    Cut: 2
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class ContentStatus", "ContentStatus.Ready", ".Count(item => item.status == ContentStatus.Draft)"],
                MustNotContain = ["In the game: 2", "Cut: 2"],
                Hint = "The database's constructor adds an item only when its status is ContentStatus.Ready. `content.items.Count(item => item.status == ContentStatus.Cut)` counts the cut ones.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.charm.fang", name = "Fang charm", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.staff.ember", name = "Ember staff", status = ContentStatus.Draft });
                    content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = ContentStatus.Cut });
                    content.items.Add(new ItemRow { id = "item.sword.bronze", name = "Bronze sword", status = ContentStatus.Cut });

                    ContentDatabase game = new ContentDatabase(content);
                    Console.WriteLine($"In the game: {game.ItemCount}");
                    Console.WriteLine($"Drafts: {content.items.Count(item => item.status == ContentStatus.Draft)}");
                    Console.WriteLine($"Cut: {content.items.Count(item => item.status == ContentStatus.Cut)}");

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Statuses, checked",
                Prompt = """
                    Write `ContentStatus`, `ItemRow` (id, name, status), `ContentFile` (items) and `ContentCheck` in namespace Emberfall.Rules. For every item, whatever its status, Problems reports an ID used before and a status that isn't one of the three words, listing them from the constants. Only for ready items does it also report a missing name. Check these and print every problem:

                    - `item.pelt.wolf`, Wolf pelt, ready
                    - `item.staff.ember`, no name, draft
                    - `item.ring.ember`, Ember ring, cut
                    - `item.ring.ember`, Cursed ring, ready
                    - `item.coat.leather`, no name, ready
                    - `item.sword.iron`, Iron sword, no status at all

                    ```text
                    item.ring.ember: is used twice.
                    item.coat.leather: has no name.
                    item.sword.iron: status "" isn't draft, ready or cut.
                    ```
                    """,
                ExpectedOutput = """
                    item.ring.ember: is used twice.
                    item.coat.leather: has no name.
                    item.sword.iron: status "" isn't draft, ready or cut.
                    """,
                MustContain = ["namespace Emberfall.Rules", "ContentStatus.IsKnown(", "{ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}", "HashSet<string>"],
                MustNotContain = ["isn't draft, ready or cut", "Console.WriteLine(\"item."],
                Hint = "Walk every item: the ID check and the status check come first, for any status. Then `item.status == ContentStatus.Ready && item.name == \"\"` is the only name check.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = "ready" });
                    content.items.Add(new ItemRow { id = "item.staff.ember", status = "draft" });
                    content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = "cut" });
                    content.items.Add(new ItemRow { id = "item.ring.ember", name = "Cursed ring", status = "ready" });
                    content.items.Add(new ItemRow { id = "item.coat.leather", status = "ready" });
                    content.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword" });

                    foreach (string problem in ContentCheck.Problems(content))
                    {
                        Console.WriteLine(problem);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                HashSet<string> seen = new HashSet<string>();
                                foreach (ItemRow item in content.items)
                                {
                                    if (!seen.Add(item.id))
                                    {
                                        problems.Add($"{item.id}: is used twice.");
                                    }

                                    if (!ContentStatus.IsKnown(item.status))
                                    {
                                        problems.Add($"{item.id}: status \"{item.status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                    }

                                    if (item.status == ContentStatus.Ready && item.name == "")
                                    {
                                        problems.Add($"{item.id}: has no name.");
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Ready points at ready",
                Prompt = """
                    This check only knows whether a drop's ID exists, so it says nothing about the ready wolf that drops a draft staff. Keep each item's status in a `Dictionary<string, string>` instead of the HashSet, and report a drop that exists but isn't ready as `drops ..., which isn't ready (draft).`, with its status. It then prints:

                    ```text
                    mon.wolf.dire: drops item.staff.ember, which isn't ready (draft).
                    mon.wolf.dire: drops item.ring.frost, which isn't an item.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.staff.ember", status = ContentStatus.Draft });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.dire", status = ContentStatus.Ready, drops = ["item.pelt.wolf", "item.staff.ember", "item.ring.frost"] });

                    foreach (string problem in ContentCheck.Problems(content))
                    {
                        Console.WriteLine(problem);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string status = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string status = "";
                            public List<string> drops = new List<string>();
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                HashSet<string> itemIds = new HashSet<string>();
                                foreach (ItemRow item in content.items)
                                {
                                    itemIds.Add(item.id);
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemIds.Contains(drop))
                                        {
                                            problems.Add($"{monster.id}: drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    mon.wolf.dire: drops item.staff.ember, which isn't ready (draft).
                    mon.wolf.dire: drops item.ring.frost, which isn't an item.
                    """,
                MustContain = ["Dictionary<string, string>", "TryGetValue(drop, out", "which isn't ready ({status})."],
                MustNotContain = ["HashSet<string> itemIds"],
                Hint = "Fill the dictionary with `itemStatuses[item.id] = item.status;`. Then `if (!itemStatuses.TryGetValue(drop, out string status))` is the missing case, and `else if (status != ContentStatus.Ready)` the one that isn't ready.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.staff.ember", status = ContentStatus.Draft });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.dire", status = ContentStatus.Ready, drops = ["item.pelt.wolf", "item.staff.ember", "item.ring.frost"] });

                    foreach (string problem in ContentCheck.Problems(content))
                    {
                        Console.WriteLine(problem);
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string status = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string status = "";
                            public List<string> drops = new List<string>();
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    itemStatuses[item.id] = item.status;
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{monster.id}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{monster.id}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Statuses, tested",
                Prompt = """
                    Write `ContentStatus`, `ItemRow` (id, status), `ContentFile` (items) and a `ContentDatabase` that takes only ready items, with ItemCount and `Has(string id)`, in namespace Emberfall.Rules. Then NUnit tests in a class `ContentStatusTests`:

                    1. `Only_the_three_words_are_known`, a [TestCase] with a word and whether it's known: `("draft", true)`, `("ready", true)`, `("cut", true)`, `("Ready", false)` and `("", false)`.
                    2. `Only_ready_items_are_in_the_game`: a file with one item of each status gives an ItemCount of 1.
                    3. `A_cut_item_cannot_be_found`: a file holding only a cut `item.ring.ember` doesn't Have it.

                    ```text
                    Passed: ContentStatusTests.Only_the_three_words_are_known("draft", true)
                    Passed: ContentStatusTests.Only_the_three_words_are_known("ready", true)
                    Passed: ContentStatusTests.Only_the_three_words_are_known("cut", true)
                    Passed: ContentStatusTests.Only_the_three_words_are_known("Ready", false)
                    Passed: ContentStatusTests.Only_the_three_words_are_known("", false)
                    Passed: ContentStatusTests.Only_ready_items_are_in_the_game
                    Passed: ContentStatusTests.A_cut_item_cannot_be_found
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ContentStatusTests.Only_the_three_words_are_known("draft", true)
                    Passed: ContentStatusTests.Only_the_three_words_are_known("ready", true)
                    Passed: ContentStatusTests.Only_the_three_words_are_known("cut", true)
                    Passed: ContentStatusTests.Only_the_three_words_are_known("Ready", false)
                    Passed: ContentStatusTests.Only_the_three_words_are_known("", false)
                    Passed: ContentStatusTests.Only_ready_items_are_in_the_game
                    Passed: ContentStatusTests.A_cut_item_cannot_be_found
                    """,
                MustContain = ["using NUnit.Framework;", "[TestCase(\"Ready\", false)]", "ContentStatus.IsKnown(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "The TestCase method takes `(string word, bool known)` and checks `ContentStatus.IsKnown(word)` against it. The other two tests each build a small ContentFile.",
                Solution = """
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentStatusTests
                    {
                        [TestCase("draft", true)]
                        [TestCase("ready", true)]
                        [TestCase("cut", true)]
                        [TestCase("Ready", false)]
                        [TestCase("", false)]
                        public void Only_the_three_words_are_known(string word, bool known)
                        {
                            Assert.That(ContentStatus.IsKnown(word), Is.EqualTo(known));
                        }

                        [Test]
                        public void Only_ready_items_are_in_the_game()
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = "item.pelt.wolf", status = ContentStatus.Ready });
                            content.items.Add(new ItemRow { id = "item.staff.ember", status = ContentStatus.Draft });
                            content.items.Add(new ItemRow { id = "item.ring.ember", status = ContentStatus.Cut });

                            Assert.That(new ContentDatabase(content).ItemCount, Is.EqualTo(1));
                        }

                        [Test]
                        public void A_cut_item_cannot_be_found()
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = "item.ring.ember", status = ContentStatus.Cut });

                            Assert.That(new ContentDatabase(content).Has("item.ring.ember"), Is.False);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public bool Has(string id) => _items.ContainsKey(id);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "What's left to do",
                Prompt = """
                    A designer wants a to-do list from the content. Write `ContentStatus`, `ItemRow` (id, name, status), `MonsterRow` (id, name, status) and `ContentFile` in namespace Emberfall.Rules. In the program, gather every draft, items and monsters together, as `id: name`, sorted by ID with StringComparer.Ordinal, then every cut ID the same way. Print each list under a heading with its count, then how much is ready:

                    ```text
                    Drafts (2):
                    - item.staff.ember: Ember staff
                    - mon.wolf.dire: Dire wolf
                    Cut, IDs kept for ever (2):
                    - item.ring.ember
                    - mon.wolf.ash
                    Ready: 3 items, 2 monsters.
                    ```

                    The items: `item.pelt.wolf` (Wolf pelt), `item.charm.fang` (Fang charm) and `item.tusk.boar` (Boar tusk), ready; `item.staff.ember` (Ember staff), draft; `item.ring.ember` (Ember ring), cut. The monsters: `mon.wolf.grey` (Grey wolf) and `mon.boar.tusked` (Tusked boar), ready; `mon.wolf.dire` (Dire wolf), draft; `mon.wolf.ash` (Ash wolf), cut. Add them in that order.
                    """,
                ExpectedOutput = """
                    Drafts (2):
                    - item.staff.ember: Ember staff
                    - mon.wolf.dire: Dire wolf
                    Cut, IDs kept for ever (2):
                    - item.ring.ember
                    - mon.wolf.ash
                    Ready: 3 items, 2 monsters.
                    """,
                MustContain = ["namespace Emberfall.Rules", "StringComparer.Ordinal", "ContentStatus.Draft", "ContentStatus.Cut"],
                MustNotContain = ["- item.staff.ember", "Ready: 3"],
                Hint = "Build each list with LINQ: the items' drafts and the monsters' drafts, Selected to strings and joined with Concat, then OrderBy with `StringComparer.Ordinal`. Count ready rows with `Count(row => row.status == ContentStatus.Ready)`.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.charm.fang", name = "Fang charm", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.tusk.boar", name = "Boar tusk", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.staff.ember", name = "Ember staff", status = ContentStatus.Draft });
                    content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = ContentStatus.Cut });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", status = ContentStatus.Ready });
                    content.monsters.Add(new MonsterRow { id = "mon.boar.tusked", name = "Tusked boar", status = ContentStatus.Ready });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.dire", name = "Dire wolf", status = ContentStatus.Draft });
                    content.monsters.Add(new MonsterRow { id = "mon.wolf.ash", name = "Ash wolf", status = ContentStatus.Cut });

                    List<string> drafts = content.items.Where(item => item.status == ContentStatus.Draft).Select(item => $"{item.id}: {item.name}")
                        .Concat(content.monsters.Where(monster => monster.status == ContentStatus.Draft).Select(monster => $"{monster.id}: {monster.name}"))
                        .OrderBy(line => line, StringComparer.Ordinal)
                        .ToList();
                    List<string> cut = content.items.Where(item => item.status == ContentStatus.Cut).Select(item => item.id)
                        .Concat(content.monsters.Where(monster => monster.status == ContentStatus.Cut).Select(monster => monster.id))
                        .OrderBy(id => id, StringComparer.Ordinal)
                        .ToList();

                    Console.WriteLine($"Drafts ({drafts.Count}):");
                    foreach (string line in drafts)
                    {
                        Console.WriteLine($"- {line}");
                    }

                    Console.WriteLine($"Cut, IDs kept for ever ({cut.Count}):");
                    foreach (string id in cut)
                    {
                        Console.WriteLine($"- {id}");
                    }

                    int readyItems = content.items.Count(item => item.status == ContentStatus.Ready);
                    int readyMonsters = content.monsters.Count(monster => monster.status == ContentStatus.Ready);
                    Console.WriteLine($"Ready: {readyItems} items, {readyMonsters} monsters.");

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string status = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.8.pc1",
                Title = "A status on every row in Practice",
                Steps = """
                    1. In Practice, add `public string status = "";` as the last field of both Assets/Scripts/Rules/ItemRow.cs and MonsterRow.cs.
                    2. Click Assets/Scripts/Rules and make a MonoBehaviour Script called ContentStatus with the first file below.
                    3. In Assets/Scripts/Rules/ContentDatabase.cs, wrap each of the constructor's two adding lines in a check, as in the second block, so only ready rows go in.
                    4. Replace everything in Assets/Scripts/Rules/ContentCheck.cs with the third file: lesson 6.8.7's checks, now with statuses.
                    5. In Assets/Scripts/Tests/ContentCheckTests.cs, in WithWolf, add `status = "ready",` to both the pelt and the wolf: test rows need a status too. Save everything, switch to Unity, check the Console window has no red errors, and run the EditMode tests.
                    6. In Notepad, add `, "status": "ready"` before the closing brace of every row in items.json and monsters.json. Then add two more items, each on its own line after a comma: `{ "id": "item.staff.ember", "name": "Ember staff", "status": "draft" }` and `{ "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }`. Save both, press Play, and stop.
                    7. Add `"item.staff.ember"` and `"item.ring.ember"` to the grey wolf's drops, save, press Play, and stop. Then take them out again and save.

                    ```
                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }
                    }
                    ```

                    ```
                    foreach (ItemRow item in content.items)
                    {
                        if (item.status == ContentStatus.Ready)
                        {
                            _items[item.id] = item;
                        }
                    }

                    foreach (MonsterRow monster in content.monsters)
                    {
                        if (monster.status == ContentStatus.Ready)
                        {
                            _monsters[monster.id] = monster;
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tests are all green. With statuses in the files, Play logs `Loaded 3 items and 2 monsters.`: the draft staff, with no slot, rarity or level, raises no problem, and neither it nor the cut ring is in the game. With the staff and the ring in the wolf's drops, the Console window shows the red `mon.wolf.grey: drops item.staff.ember, which isn't ready (draft).`, `mon.wolf.grey: drops item.ring.ember, which isn't ready (cut).` and `2 content problems. Fix them, and the game will load.`; taken out, the game loads again.
                    """,
                Troubleshooting = """
                    - Every row is reported with `status "" isn't draft, ready or cut.`: the files weren't given their statuses, or a key is misspelt, such as `"Status"`.
                    - `Loaded 0 items`: ContentDatabase compares with something other than ContentStatus.Ready, or the files say `"Ready"` with a capital.
                    - A ContentCheckTests test fails with a status problem: step 5's `status = "ready"` is missing from one of WithWolf's two rows.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.8.d1",
                Prompt = """
                    Drafts should stay out of the game, but the ember staff, a draft, is in it:

                    ```text
                    3 items in the game.
                    ```

                    Fix ContentDatabase so it prints:

                    ```text
                    2 items in the game.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.charm.fang", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.staff.ember", status = ContentStatus.Draft });
                    content.items.Add(new ItemRow { id = "item.ring.ember", status = ContentStatus.Cut });
                    Console.WriteLine($"{new ContentDatabase(content).ItemCount} items in the game.");

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status != ContentStatus.Cut)
                                    {
                                        _items[item.id] = item;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;
                        }
                    }
                    """,
                ExpectedOutput = "2 items in the game.",
                Hint = "The check keeps out one status, but two should stay out. Which single status is the one that's allowed in?",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile content = new ContentFile();
                    content.items.Add(new ItemRow { id = "item.pelt.wolf", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.charm.fang", status = ContentStatus.Ready });
                    content.items.Add(new ItemRow { id = "item.staff.ember", status = ContentStatus.Draft });
                    content.items.Add(new ItemRow { id = "item.ring.ember", status = ContentStatus.Cut });
                    Console.WriteLine($"{new ContentDatabase(content).ItemCount} items in the game.");

                    namespace Emberfall.Rules
                    {
                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";
                        }

                        public class ItemRow
                        {
                            public string id = "";
                            public string status = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a content status?",
                null,
                ["A mark on each row saying how finished it is, such as draft, ready or cut", "Whether a file loaded without errors", "The number of problems the validator found", "Whether the player has seen the content yet"],
                0,
                "A status says whether a row is in the game. Only ready rows are."),
            new QuizQuestion(
                "The ember ring is taken out of the game. What happens to its row?",
                null,
                ["It stays in the file, marked cut, so its ID stays taken", "It's deleted from the file", "It's marked draft", "Its ID is changed to show it's gone"],
                0,
                "Deleting it would free the ID for reuse, and old saves that name it would load something else."),
            new QuizQuestion(
                "Why aren't a draft's fields all checked?",
                null,
                ["A draft is unfinished on purpose, and checking it would bury real problems under expected ones", "Drafts can't have mistakes", "Drafts aren't loaded from the file", "The validator can't see drafts"],
                0,
                "Every row's ID and status are checked. The rest waits until the row is marked ready."),
            new QuizQuestion(
                "A ready wolf drops a draft staff. What's wrong?",
                null,
                ["The staff isn't in the game, so the wolf would drop something that doesn't exist there", "Nothing: drafts can be dropped", "The wolf should be a draft too, automatically", "The staff will be made ready when the wolf is killed"],
                0,
                "A ready row may only point at ready rows. The validator reports it as `which isn't ready (draft).`"),
        ],
        RecapCards =
        [
            new RecapCard("6.8.8.c1", "What is a content status?", "A mark on each row saying how finished it is, draft, ready or cut, so unfinished content stays out of the game."),
            new RecapCard("6.8.8.c2", "Which rows does the game load into its lookups?", "Only ready rows. Drafts and cut rows stay in the files, but the game can't find them."),
            new RecapCard("6.8.8.c3", "How do you take content out of the game?", "Mark its row cut. Never delete it: its ID must stay taken, because old saves name it."),
            new RecapCard("6.8.8.c4", "What does the validator check on every row, whatever its status?", "Its ID, well formed and not used twice, and that its status is one of draft, ready or cut."),
        ],
    };

    private static LessonContent ModsContentFromAFolder() => new()
    {
        LessonId = "6.8.9",
        Concept = """"
            Emberfall's content now lives in files, checked as it loads. That opens a door: a **mod** (lesson 5.7.6), a change made by a player, can be just another content file. A player who wants a sharper iron sword, or a new axe, writes a few rows of JSON, and the game picks them up.

            But not in StreamingAssets. That folder belongs to the game: Unity's manual says it's read-only once the game is built, and an update would replace it anyway. A game's per-player files need a place of their own.

            The **persistent data path** is the folder Unity gives a game for files it writes and keeps, such as saves, settings and mods: `Application.persistentDataPath`. Unity's docs say that on Windows it's usually `%userprofile%\AppData\LocalLow\` followed by the company name and the product name from the Player settings. Emberfall looks for mods in a folder called Mods inside it.

            **Why you'd want it.** Players keep a game alive for years with their mods: new monsters, rebalanced loot, whole new zones. And the same door helps you: a mod file is a quick way to try a change without touching the game's own content.

            Think of a board game and a family's house rules. The rulebook in the box is the game's own, and nobody writes on it. The family keeps a card on top: "the bank pays double on a six", "a new card: the storm". Read after the rulebook, a house rule replaces the printed one it names, and adds the ones it invents.

            **Emberfall's mod rules.** Mods load after the game's own content, one file after another. A mod's row whose ID the game already has replaces that row; a row with a new ID is added. Everything is then checked as one, as lesson 6.8.6 checks it. Load order and conflicts between mods come back in depth in unit 12.6.

            **The smallest program:**

            ```
            using Emberfall.Rules;
            using Sharpen.Engine;

            string content = Path.Combine(Application.streamingAssetsPath, "Content");
            Directory.CreateDirectory(content);
            File.WriteAllText(Path.Combine(content, "items.json"), """
                { "items": [ { "id": "item.sword.iron", "name": "Iron sword" }, { "id": "item.pelt.wolf", "name": "Wolf pelt" } ] }
                """);
            string mods = Path.Combine(Application.persistentDataPath, "Mods");
            Directory.CreateDirectory(mods);
            File.WriteAllText(Path.Combine(mods, "sharper-steel.json"), """
                { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword" }, { "id": "item.axe.hunter", "name": "Hunter's axe" } ] }
                """);

            new GameObject("Content Loader").AddComponent<ContentLoader>();
            Application.Run();

            public class ContentLoader : MonoBehaviour
            {
                void Awake()
                {
                    ContentFile game = Read(Path.Combine(Application.streamingAssetsPath, "Content", "items.json"));
                    string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(modsFolder);
                    foreach (string path in Directory.GetFiles(modsFolder, "*.json"))
                    {
                        foreach (string change in ContentMods.Apply(game, Read(path)))
                        {
                            Debug.Log($"{Path.GetFileName(path)} {change}.");
                        }
                    }

                    foreach (ItemRow item in game.items)
                    {
                        Debug.Log($"{item.id}: {item.name}");
                    }
                }

                private static ContentFile Read(string path) => JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
            }

            namespace Emberfall.Rules
            {
                [Serializable]
                public class ItemRow
                {
                    public string id = "";
                    public string name = "";
                }

                [Serializable]
                public class ContentFile
                {
                    public List<ItemRow> items = new List<ItemRow>();
                }

                public static class ContentMods
                {
                    public static List<string> Apply(ContentFile game, ContentFile mod)
                    {
                        List<string> changes = new List<string>();
                        foreach (ItemRow modRow in mod.items)
                        {
                            int index = game.items.FindIndex(row => row.id == modRow.id);
                            if (index >= 0)
                            {
                                game.items[index] = modRow;
                                changes.Add($"replaces {modRow.id}");
                            }
                            else
                            {
                                game.items.Add(modRow);
                                changes.Add($"adds {modRow.id}");
                            }
                        }

                        return changes;
                    }
                }
            }
            ```

            ```text
            sharper-steel.json replaces item.sword.iron.
            sharper-steel.json adds item.axe.hunter.
            item.sword.iron: Keen iron sword
            item.pelt.wolf: Wolf pelt
            item.axe.hunter: Hunter's axe
            ```

            **Piece by piece:**

            - The set-up lines stand for two folders: the game's own file in StreamingAssets, and a player's mod in the persistent data path's Mods folder. On your phone both paths are the program's own folder, so the two subfolders sit side by side; in Unity they're far apart.
            - The loader reads the game's own content first, then every `.json` file in the Mods folder (Directory.GetFiles, lesson 4.7.4). It makes the Mods folder if it isn't there, so a player can find where mods go.
            - ContentMods.Apply is a rule. For each of the mod's rows, FindIndex (lesson 3.5.5) looks for a row with the same ID. Found, the mod's row takes its place; not found, it's added at the end. Apply says what it did, so the loader can log it.
            - The mod's sword row replaces the whole row. A mod row must be complete: one that only said `{ "id": "item.sword.iron" }` would leave the sword with no name, which lesson 6.8.6's check would report.

            **The rules:**

            1. Mods go in a Mods folder under `Application.persistentDataPath`, never in StreamingAssets.
            2. Load the game's own content first, then the mods, sorted by file name, one after another.
            3. A mod's row with a known ID replaces that row, whole; a new ID adds a row. A mod can take something out by replacing its row with one marked cut.
            4. After the mods, check everything together, exactly as without them.
            5. A mod file that can't be read is left out with a warning: a player's typo mustn't stop their game.
            6. Log what every mod changed, so a player can see what their mods did.

            **Common mistakes:**

            - Mods in StreamingAssets. A built game can't count on writing there, and an update would wipe the player's work.
            - Loading the mods first. The game's own rows are added after them and the mods' changes are lost.
            - Trusting Directory.GetFiles' order. It's not promised (lesson 4.7.4), so two players with the same mods could get different games. Sort the names.
            - Checking each mod on its own, before it's applied. A mod's monster may drop an item from another mod, or from the game: only the whole content can be checked.
            """",
        UnderTheHood = """
            **Where it is on Windows.** Unity's docs say that on Windows, in the Editor and in a built game, `Application.persistentDataPath` usually points to `%userprofile%\AppData\LocalLow\` then the company name and then the product name, both set in Edit > Project Settings > Player. That's in the player's own user folder, not beside the game, so updating the game leaves it alone. Saves will live there too, in unit 10.1.

            **Why sort?** Two mods can both replace item.sword.iron. Whichever is applied last wins, so the order decides what the player gets. Directory.GetFiles hands back names in whatever order the disk keeps them, which Microsoft's docs don't promise. Sorting the names with `StringComparer.Ordinal` (lesson 3.8.4) gives the same order on every computer, so modders can name files to choose their order, such as `10-sharper-steel.json` before `20-wolf-den.json`.

            **Replacing, not merging.** Emberfall's mods replace whole rows. A mod that changes only one field must still give the row in full, which is wordier but leaves nothing in doubt. Some games patch single fields instead, and JsonUtility.FromJsonOverwrite (lesson 5.7.6) could do it, by filling an existing row from the mod's text and leaving the fields it doesn't mention alone. Unit 12.6 weighs those choices.

            **One check for everything.** Validation runs once, after every mod is applied, on everything together. A mod can point at the game's items, the game's monsters can be replaced by a mod's, and a mod can add a drop that names another mod's item. Checking the whole is the only way to know the game that will actually be played is sound.
            """,
        Examples =
        [
            new WorkedExample(
                "A mod replaces one item and adds another",
                """"
                using Emberfall.Rules;
                using Sharpen.Engine;

                string content = Path.Combine(Application.streamingAssetsPath, "Content");
                Directory.CreateDirectory(content);
                File.WriteAllText(Path.Combine(content, "items.json"), """
                    { "items": [ { "id": "item.sword.iron", "name": "Iron sword" }, { "id": "item.pelt.wolf", "name": "Wolf pelt" } ] }
                    """);
                string mods = Path.Combine(Application.persistentDataPath, "Mods");
                Directory.CreateDirectory(mods);
                File.WriteAllText(Path.Combine(mods, "sharper-steel.json"), """
                    { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword" }, { "id": "item.axe.hunter", "name": "Hunter's axe" } ] }
                    """);

                new GameObject("Content Loader").AddComponent<ContentLoader>();
                Application.Run();

                public class ContentLoader : MonoBehaviour
                {
                    void Awake()
                    {
                        ContentFile game = Read(Path.Combine(Application.streamingAssetsPath, "Content", "items.json"));
                        string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                        Directory.CreateDirectory(modsFolder);
                        foreach (string path in Directory.GetFiles(modsFolder, "*.json"))
                        {
                            foreach (string change in ContentMods.Apply(game, Read(path)))
                            {
                                Debug.Log($"{Path.GetFileName(path)} {change}.");
                            }
                        }

                        foreach (ItemRow item in game.items)
                        {
                            Debug.Log($"{item.id}: {item.name}");
                        }
                    }

                    private static ContentFile Read(string path) => JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                }

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    [Serializable]
                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                    }

                    public static class ContentMods
                    {
                        public static List<string> Apply(ContentFile game, ContentFile mod)
                        {
                            List<string> changes = new List<string>();
                            foreach (ItemRow modRow in mod.items)
                            {
                                int index = game.items.FindIndex(row => row.id == modRow.id);
                                if (index >= 0)
                                {
                                    game.items[index] = modRow;
                                    changes.Add($"replaces {modRow.id}");
                                }
                                else
                                {
                                    game.items.Add(modRow);
                                    changes.Add($"adds {modRow.id}");
                                }
                            }

                            return changes;
                        }
                    }
                }
                """",
                """
                This logs:

                ```text
                sharper-steel.json replaces item.sword.iron.
                sharper-steel.json adds item.axe.hunter.
                item.sword.iron: Keen iron sword
                item.pelt.wolf: Wolf pelt
                item.axe.hunter: Hunter's axe
                ```

                The sword keeps its place in the list but is now the mod's row; the pelt, which the mod doesn't mention, is untouched; the axe is new, so it's added at the end. The game's own file never changed: take the mod file away and the game is exactly as it shipped. There's only one mod here, so the order of GetFiles can't matter yet; the third example sorts.

                **Try this:** add `{ "id": "item.pelt.wolf", "name": "Thick wolf pelt" }` to the mod's items. A third line appears, `sharper-steel.json replaces item.pelt.wolf.`, and the pelt is renamed in second place, where it always was.
                """),
            new WorkedExample(
                "Mods for every kind, then one check",
                """
                using Emberfall.Rules;

                ContentFile game = new ContentFile();
                game.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" });
                game.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf"] });

                ContentFile wolfDen = new ContentFile();
                wolfDen.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf", "item.fang.grey"] });
                wolfDen.monsters.Add(new MonsterRow { id = "mon.wolf.dire", name = "Dire wolf", drops = ["item.pelt.wolf"] });

                foreach (string change in ContentMods.Apply(game, wolfDen))
                {
                    Console.WriteLine($"wolf-den.json {change}.");
                }

                foreach (string problem in ContentCheck.MissingDrops(game))
                {
                    Console.WriteLine(problem);
                }

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                    }

                    public class MonsterRow
                    {
                        public string id = "";
                        public string name = "";
                        public List<string> drops = new List<string>();
                    }

                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                        public List<MonsterRow> monsters = new List<MonsterRow>();
                    }

                    public static class ContentMods
                    {
                        public static List<string> Apply(ContentFile game, ContentFile mod)
                        {
                            List<string> changes = new List<string>();
                            Merge(game.items, mod.items, item => item.id, changes);
                            Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                            return changes;
                        }

                        private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                        {
                            foreach (T modRow in modRows)
                            {
                                string id = idOf(modRow);
                                int index = rows.FindIndex(row => idOf(row) == id);
                                if (index >= 0)
                                {
                                    rows[index] = modRow;
                                    changes.Add($"replaces {id}");
                                }
                                else
                                {
                                    rows.Add(modRow);
                                    changes.Add($"adds {id}");
                                }
                            }
                        }
                    }

                    public static class ContentCheck
                    {
                        public static List<string> MissingDrops(ContentFile content)
                        {
                            HashSet<string> itemIds = new HashSet<string>(content.items.Select(item => item.id));
                            List<string> problems = new List<string>();
                            foreach (MonsterRow monster in content.monsters)
                            {
                                foreach (string drop in monster.drops)
                                {
                                    if (!itemIds.Contains(drop))
                                    {
                                        problems.Add($"{monster.id}: drops {drop}, which isn't an item.");
                                    }
                                }
                            }

                            return problems;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                wolf-den.json replaces mon.wolf.grey.
                wolf-den.json adds mon.wolf.dire.
                mon.wolf.grey: drops item.fang.grey, which isn't an item.
                ```

                Merge is generic (lesson 2.13.1): one method replaces or adds rows of any kind, given a lambda that says where a row's ID is, so items and monsters share it rather than each repeating it. The wolf den mod gives the grey wolf a fang drop, but no fang item, and the check run after the mod finds it, just as it would in the game's own files. (The check here is cut down to drops; lesson 6.8.8's checks everything.)

                **Try this:** add `wolfDen.items.Add(new ItemRow { id = "item.fang.grey", name = "Grey fang" });` before Apply. The mod now brings its own item, adds it, and the check is quiet.
                """),
            new WorkedExample(
                "Two mods in order, and one that's broken",
                """"
                using Emberfall.Rules;
                using Sharpen.Engine;

                string mods = Path.Combine(Application.persistentDataPath, "Mods");
                Directory.CreateDirectory(mods);
                File.WriteAllText(Path.Combine(mods, "20-lighter-swords.json"), """
                    { "items": [ { "id": "item.sword.iron", "name": "Iron sword", "level": 4 } ] }
                    """);
                File.WriteAllText(Path.Combine(mods, "10-heavier-swords.json"), """
                    { "items": [ { "id": "item.sword.iron", "name": "Iron sword", "level": 7 } ] }
                    """);
                File.WriteAllText(Path.Combine(mods, "15-half-finished.json"), """
                    { "items": [ { "id": "item.axe.hunter", "name": "Hunter's axe", "level": } ] }
                    """);

                new GameObject("Content Loader").AddComponent<ContentLoader>();
                Application.Run();

                public class ContentLoader : MonoBehaviour
                {
                    void Awake()
                    {
                        ContentFile game = new ContentFile();
                        game.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword", level = 5 });

                        string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                        string[] modFiles = Directory.GetFiles(modsFolder, "*.json");
                        Array.Sort(modFiles, StringComparer.Ordinal);
                        foreach (string path in modFiles)
                        {
                            string modName = Path.GetFileName(path);
                            ContentFile mod;
                            try
                            {
                                mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                            }
                            catch (ArgumentException)
                            {
                                Debug.LogWarning($"The mod {modName} isn't valid JSON, so it's left out.");
                                continue;
                            }

                            foreach (string change in ContentMods.Apply(game, mod))
                            {
                                Debug.Log($"{modName} {change}.");
                            }
                        }

                        Debug.Log($"The iron sword is level {game.items[0].level}.");
                    }
                }

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class ItemRow
                    {
                        public string id = "";
                        public string name = "";
                        public int level;
                    }

                    [Serializable]
                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                    }

                    public static class ContentMods
                    {
                        public static List<string> Apply(ContentFile game, ContentFile mod)
                        {
                            List<string> changes = new List<string>();
                            foreach (ItemRow modRow in mod.items)
                            {
                                int index = game.items.FindIndex(row => row.id == modRow.id);
                                if (index >= 0)
                                {
                                    game.items[index] = modRow;
                                    changes.Add($"replaces {modRow.id}");
                                }
                                else
                                {
                                    game.items.Add(modRow);
                                    changes.Add($"adds {modRow.id}");
                                }
                            }

                            return changes;
                        }
                    }
                }
                """",
                """
                This logs:

                ```text
                10-heavier-swords.json replaces item.sword.iron.
                The mod 15-half-finished.json isn't valid JSON, so it's left out.
                20-lighter-swords.json replaces item.sword.iron.
                The iron sword is level 4.
                ```

                The files were written in a jumbled order, and GetFiles promises none, so Array.Sort with StringComparer.Ordinal puts them in name order. The numbers at the front of the names choose that order. Both sword mods replace the same row, so the later one, 20, wins. The half-finished mod has a value missing, so JsonUtility throws an ArgumentException; the loader catches it (lesson 4.1.2), warns, and carries on with the next mod, instead of letting one player's typo stop the whole game.

                **Try this:** rename the heavier mod to `30-heavier-swords.json`. It now loads last, and the sword is level 7.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                ContentFile game = new ContentFile();
                game.items.Add(new ItemRow { id = "item.pelt.wolf" });
                game.items.Add(new ItemRow { id = "item.sword.iron" });

                ContentFile mod = new ContentFile();
                mod.items.Add(new ItemRow { id = "item.sword.iron" });
                mod.items.Add(new ItemRow { id = "item.axe.hunter" });
                mod.items.Add(new ItemRow { id = "item.pelt.wolf" });

                ContentMods.Apply(game, mod);
                Console.WriteLine($"{game.items.Count} items: {string.Join(", ", game.items.Select(item => item.id))}");

                namespace Emberfall.Rules
                {
                    public class ItemRow
                    {
                        public string id = "";
                    }

                    public class ContentFile
                    {
                        public List<ItemRow> items = new List<ItemRow>();
                    }

                    public static class ContentMods
                    {
                        public static List<string> Apply(ContentFile game, ContentFile mod)
                        {
                            List<string> changes = new List<string>();
                            foreach (ItemRow modRow in mod.items)
                            {
                                int index = game.items.FindIndex(row => row.id == modRow.id);
                                if (index >= 0)
                                {
                                    game.items[index] = modRow;
                                    changes.Add($"replaces {modRow.id}");
                                }
                                else
                                {
                                    game.items.Add(modRow);
                                    changes.Add($"adds {modRow.id}");
                                }
                            }

                            return changes;
                        }
                    }
                }
                """,
                "What does this print?",
                ["3 items: item.pelt.wolf, item.sword.iron, item.axe.hunter", "5 items: item.pelt.wolf, item.sword.iron, item.sword.iron, item.axe.hunter, item.pelt.wolf", "3 items: item.sword.iron, item.axe.hunter, item.pelt.wolf", "1 items: item.axe.hunter"],
                0,
                "Two of the mod's rows replace rows the game has, in their places, and one is new, added at the end. Replacing never changes how many rows there are."),
            new PredictQuestion(
                """
                string[] modFiles = ["b-wolves.json", "a-swords.json", "B-bears.json"];
                Array.Sort(modFiles, StringComparer.Ordinal);
                Console.WriteLine(string.Join(", ", modFiles));
                """,
                "What does this print?",
                ["B-bears.json, a-swords.json, b-wolves.json", "a-swords.json, b-wolves.json, B-bears.json", "a-swords.json, B-bears.json, b-wolves.json", "b-wolves.json, a-swords.json, B-bears.json"],
                0,
                "Ordinal compares characters by their numbers, and every capital comes before every small letter, so B-bears is first. That's why modders are told to start names with digits, which sort the same way for everyone."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Mods in the player's folder",
                Prompt = """
                    This loader looks for mods in StreamingAssets, the game's own folder, which is read-only in a built game and replaced by every update. Make it look in a folder called Mods under `Application.persistentDataPath`, both where the set-up lines write the mod and where the loader reads it. On your phone both paths are the same folder, so it still logs:

                    ```text
                    sharper-steel.json replaces item.sword.iron.
                    item.sword.iron: Keen iron sword
                    ```
                    """,
                StarterCode = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string mods = Path.Combine(Application.streamingAssetsPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "sharper-steel.json"), """
                        { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword" } ] }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            ContentFile game = new ContentFile();
                            game.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword" });

                            string modsFolder = Path.Combine(Application.streamingAssetsPath, "Mods");
                            Directory.CreateDirectory(modsFolder);
                            foreach (string path in Directory.GetFiles(modsFolder, "*.json"))
                            {
                                foreach (string change in ContentMods.Apply(game, JsonUtility.FromJson<ContentFile>(File.ReadAllText(path))))
                                {
                                    Debug.Log($"{Path.GetFileName(path)} {change}.");
                                }
                            }

                            Debug.Log($"item.sword.iron: {game.items[0].name}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """",
                ExpectedOutput = """
                    sharper-steel.json replaces item.sword.iron.
                    item.sword.iron: Keen iron sword
                    """,
                MustContain = ["string mods = Path.Combine(Application.persistentDataPath, \"Mods\");", "string modsFolder = Path.Combine(Application.persistentDataPath, \"Mods\");"],
                MustNotContain = ["Path.Combine(Application.streamingAssetsPath, \"Mods\")"],
                Hint = "Two lines change, each from streamingAssetsPath to persistentDataPath: the set-up line that stands for the player's folder, and the loader's.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string mods = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "sharper-steel.json"), """
                        { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword" } ] }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            ContentFile game = new ContentFile();
                            game.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword" });

                            string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                            Directory.CreateDirectory(modsFolder);
                            foreach (string path in Directory.GetFiles(modsFolder, "*.json"))
                            {
                                foreach (string change in ContentMods.Apply(game, JsonUtility.FromJson<ContentFile>(File.ReadAllText(path))))
                                {
                                    Debug.Log($"{Path.GetFileName(path)} {change}.");
                                }
                            }

                            Debug.Log($"item.sword.iron: {game.items[0].name}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Replace or add",
                Prompt = """
                    Write `ItemRow` (id, name), `ContentFile` (items) and a static class `ContentMods` in namespace Emberfall.Rules. `ContentMods.Apply(ContentFile game, ContentFile mod)` goes through the mod's rows: one whose ID the game has replaces that row in its place, one with a new ID is added at the end, and Apply gives back a line for each, `replaces ...` or `adds ...`. The game has the wolf pelt and the iron sword; the mod has `item.sword.iron` (Keen iron sword) and `item.axe.hunter` (Hunter's axe). Print the changes, then the items:

                    ```text
                    replaces item.sword.iron
                    adds item.axe.hunter
                    item.pelt.wolf: Wolf pelt
                    item.sword.iron: Keen iron sword
                    item.axe.hunter: Hunter's axe
                    ```
                    """,
                ExpectedOutput = """
                    replaces item.sword.iron
                    adds item.axe.hunter
                    item.pelt.wolf: Wolf pelt
                    item.sword.iron: Keen iron sword
                    item.axe.hunter: Hunter's axe
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class ContentMods", "ContentMods.Apply(", ".FindIndex("],
                MustNotContain = ["Sharpen.Engine", "Console.WriteLine(\"replaces"],
                Hint = "`int index = game.items.FindIndex(row => row.id == modRow.id);` is -1 when the game hasn't got the ID. Otherwise `game.items[index] = modRow;` replaces it where it stands.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile game = new ContentFile();
                    game.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" });
                    game.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword" });

                    ContentFile mod = new ContentFile();
                    mod.items.Add(new ItemRow { id = "item.sword.iron", name = "Keen iron sword" });
                    mod.items.Add(new ItemRow { id = "item.axe.hunter", name = "Hunter's axe" });

                    foreach (string change in ContentMods.Apply(game, mod))
                    {
                        Console.WriteLine(change);
                    }

                    foreach (ItemRow item in game.items)
                    {
                        Console.WriteLine($"{item.id}: {item.name}");
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Replace, don't duplicate",
                Prompt = """
                    This Apply adds every one of the mod's rows, so the game ends up with two iron swords, and the validator would say the ID is used twice. Make it replace a row whose ID the game already has, in its place, so it prints:

                    ```text
                    2 items: item.pelt.wolf, item.sword.iron
                    item.sword.iron: Keen iron sword
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    ContentFile game = new ContentFile();
                    game.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" });
                    game.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword" });

                    ContentFile mod = new ContentFile();
                    mod.items.Add(new ItemRow { id = "item.sword.iron", name = "Keen iron sword" });

                    ContentMods.Apply(game, mod);
                    Console.WriteLine($"{game.items.Count} items: {string.Join(", ", game.items.Select(item => item.id))}");
                    Console.WriteLine($"item.sword.iron: {game.items[1].name}");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    game.items.Add(modRow);
                                    changes.Add($"adds {modRow.id}");
                                }

                                return changes;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    2 items: item.pelt.wolf, item.sword.iron
                    item.sword.iron: Keen iron sword
                    """,
                MustContain = [".FindIndex(", "game.items[index] = modRow;"],
                MustNotContain = ["RemoveAt(", "Console.WriteLine(\"2 items"],
                Hint = "Look for the ID first with FindIndex. Only when it gives back -1 is the row new.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile game = new ContentFile();
                    game.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" });
                    game.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword" });

                    ContentFile mod = new ContentFile();
                    mod.items.Add(new ItemRow { id = "item.sword.iron", name = "Keen iron sword" });

                    ContentMods.Apply(game, mod);
                    Console.WriteLine($"{game.items.Count} items: {string.Join(", ", game.items.Select(item => item.id))}");
                    Console.WriteLine($"item.sword.iron: {game.items[1].name}");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.9.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: mods for every kind",
                Prompt = """
                    Without looking back, write `ItemRow` (id, name), `MonsterRow` (id, name), `ContentFile` and `ContentMods` in namespace Emberfall.Rules. Apply replaces or adds both items and monsters, through one generic private method `Merge<T>` that's given the rows, the mod's rows, a `Func<T, string>` that finds a row's ID, and the list of changes. The game has the wolf pelt (`item.pelt.wolf`), the fang charm (`item.charm.fang`) and the grey wolf (`mon.wolf.grey`); the mod has a Grey wolf pelt for `item.pelt.wolf`, and the dire wolf, `mon.wolf.dire`. Print the changes, then what the game has:

                    ```text
                    replaces item.pelt.wolf
                    adds mon.wolf.dire
                    The game has 2 items and 2 monsters.
                    ```
                    """,
                ExpectedOutput = """
                    replaces item.pelt.wolf
                    adds mon.wolf.dire
                    The game has 2 items and 2 monsters.
                    """,
                MustContain = ["namespace Emberfall.Rules", "private static void Merge<T>(", "Func<T, string>", "item => item.id", "monster => monster.id"],
                MustNotContain = ["Sharpen.Engine", "Console.WriteLine(\"replaces"],
                Hint = "Apply calls `Merge(game.items, mod.items, item => item.id, changes);` and the same for monsters. Inside Merge, `idOf(row)` gives any row's ID.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile game = new ContentFile();
                    game.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" });
                    game.items.Add(new ItemRow { id = "item.charm.fang", name = "Fang charm" });
                    game.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf" });

                    ContentFile mod = new ContentFile();
                    mod.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Grey wolf pelt" });
                    mod.monsters.Add(new MonsterRow { id = "mon.wolf.dire", name = "Dire wolf" });

                    foreach (string change in ContentMods.Apply(game, mod))
                    {
                        Console.WriteLine(change);
                    }

                    Console.WriteLine($"The game has {game.items.Count} items and {game.monsters.Count} monsters.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Load order",
                Prompt = """"
                    Two mods change the same sword. Write `ItemRow` (id, name, level), `ContentFile` (items) and `ContentMods.Apply` for items in namespace Emberfall.Rules. The set-up lines write two mods into the Mods folder under `Application.persistentDataPath`, the lighter one first:

                    ```text
                    20-lighter-swords.json: { "items": [ { "id": "item.sword.iron", "name": "Iron sword", "level": 4 } ] }
                    10-heavier-swords.json: { "items": [ { "id": "item.sword.iron", "name": "Iron sword", "level": 7 } ] }
                    ```

                    A loader's Awake starts the game with the iron sword at level 5, then applies every mod in the folder in name order, sorted with Array.Sort and StringComparer.Ordinal, logging each change, and logs the sword's level:

                    ```text
                    10-heavier-swords.json replaces item.sword.iron.
                    20-lighter-swords.json replaces item.sword.iron.
                    The iron sword is level 4.
                    ```
                    """",
                ExpectedOutput = """
                    10-heavier-swords.json replaces item.sword.iron.
                    20-lighter-swords.json replaces item.sword.iron.
                    The iron sword is level 4.
                    """,
                MustContain = ["Application.persistentDataPath", "Directory.GetFiles(", "Array.Sort(", "StringComparer.Ordinal", "JsonUtility.FromJson<ContentFile>("],
                MustNotContain = ["level 4.\"", "Debug.Log(\"10-"],
                Hint = "Keep GetFiles' answer in an array, sort it with `Array.Sort(modFiles, StringComparer.Ordinal);`, then loop over it. Path.GetFileName gives each file's name for the log.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string mods = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "20-lighter-swords.json"), """
                        { "items": [ { "id": "item.sword.iron", "name": "Iron sword", "level": 4 } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "10-heavier-swords.json"), """
                        { "items": [ { "id": "item.sword.iron", "name": "Iron sword", "level": 7 } ] }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            ContentFile game = new ContentFile();
                            game.items.Add(new ItemRow { id = "item.sword.iron", name = "Iron sword", level = 5 });

                            string[] modFiles = Directory.GetFiles(Path.Combine(Application.persistentDataPath, "Mods"), "*.json");
                            Array.Sort(modFiles, StringComparer.Ordinal);
                            foreach (string path in modFiles)
                            {
                                ContentFile mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                foreach (string change in ContentMods.Apply(game, mod))
                                {
                                    Debug.Log($"{Path.GetFileName(path)} {change}.");
                                }
                            }

                            Debug.Log($"The iron sword is level {game.items[0].level}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public int level;
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One player's typo",
                Prompt = """
                    One of the three mods is half-written, so JsonUtility throws an ArgumentException, and the loader stops there: the good mod after it never loads. Catch the ArgumentException around reading each mod, log `The mod ... isn't valid JSON, so it's left out.` as a warning, and go on to the next, so it logs:

                    ```text
                    a-axes.json adds item.axe.hunter.
                    The mod b-broken.json isn't valid JSON, so it's left out.
                    c-charms.json adds item.charm.moon.
                    The game has 3 items.
                    ```
                    """,
                StarterCode = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string mods = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "a-axes.json"), """{ "items": [ { "id": "item.axe.hunter" } ] }""");
                    File.WriteAllText(Path.Combine(mods, "b-broken.json"), """{ "items": [ { "id": "item.ring.broken" """);
                    File.WriteAllText(Path.Combine(mods, "c-charms.json"), """{ "items": [ { "id": "item.charm.moon" } ] }""");

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            ContentFile game = new ContentFile();
                            game.items.Add(new ItemRow { id = "item.sword.iron" });

                            string[] modFiles = Directory.GetFiles(Path.Combine(Application.persistentDataPath, "Mods"), "*.json");
                            Array.Sort(modFiles, StringComparer.Ordinal);
                            foreach (string path in modFiles)
                            {
                                string modName = Path.GetFileName(path);
                                ContentFile mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                foreach (string change in ContentMods.Apply(game, mod))
                                {
                                    Debug.Log($"{modName} {change}.");
                                }
                            }

                            Debug.Log($"The game has {game.items.Count} items.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """",
                ExpectedOutput = """
                    a-axes.json adds item.axe.hunter.
                    The mod b-broken.json isn't valid JSON, so it's left out.
                    c-charms.json adds item.charm.moon.
                    The game has 3 items.
                    """,
                MustContain = ["catch (ArgumentException)", "Debug.LogWarning(", "continue;"],
                MustNotContain = ["catch (Exception)", "Debug.LogWarning(\"The mod b"],
                Hint = "Declare `ContentFile mod;` before a try that reads it. The catch logs the warning and `continue`s to the next mod, so Apply only runs for files that were read.",
                Solution = """"
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string mods = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "a-axes.json"), """{ "items": [ { "id": "item.axe.hunter" } ] }""");
                    File.WriteAllText(Path.Combine(mods, "b-broken.json"), """{ "items": [ { "id": "item.ring.broken" """);
                    File.WriteAllText(Path.Combine(mods, "c-charms.json"), """{ "items": [ { "id": "item.charm.moon" } ] }""");

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        void Awake()
                        {
                            ContentFile game = new ContentFile();
                            game.items.Add(new ItemRow { id = "item.sword.iron" });

                            string[] modFiles = Directory.GetFiles(Path.Combine(Application.persistentDataPath, "Mods"), "*.json");
                            Array.Sort(modFiles, StringComparer.Ordinal);
                            foreach (string path in modFiles)
                            {
                                string modName = Path.GetFileName(path);
                                ContentFile mod;
                                try
                                {
                                    mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                }
                                catch (ArgumentException)
                                {
                                    Debug.LogWarning($"The mod {modName} isn't valid JSON, so it's left out.");
                                    continue;
                                }

                                foreach (string change in ContentMods.Apply(game, mod))
                                {
                                    Debug.Log($"{modName} {change}.");
                                }
                            }

                            Debug.Log($"The game has {game.items.Count} items.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Mods, tested",
                Prompt = """
                    Write `ItemRow` (id, name), `ContentFile` (items) and `ContentMods.Apply` for items in namespace Emberfall.Rules, and NUnit tests in a class `ContentModsTests`:

                    1. `A_new_id_is_added_at_the_end`: a mod with `item.axe.hunter` added to a game with only `item.sword.iron` leaves 2 items, the axe second, and Apply's one change is `adds item.axe.hunter`.
                    2. `A_known_id_is_replaced_in_its_place`: a mod's `item.sword.iron` named Keen iron sword leaves 1 item, named Keen iron sword.
                    3. `The_later_mod_wins`: two mods applied one after the other, naming the sword Heavy iron sword and then Light iron sword, leave it named Light iron sword.

                    ```text
                    Passed: ContentModsTests.A_new_id_is_added_at_the_end
                    Passed: ContentModsTests.A_known_id_is_replaced_in_its_place
                    Passed: ContentModsTests.The_later_mod_wins
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ContentModsTests.A_new_id_is_added_at_the_end
                    Passed: ContentModsTests.A_known_id_is_replaced_in_its_place
                    Passed: ContentModsTests.The_later_mod_wins
                    """,
                MustContain = ["using NUnit.Framework;", "ContentMods.Apply(", "Is.EqualTo(\"Light iron sword\")", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "A small helper in the test class, `OneItem(string id, string name)`, can make a ContentFile with one item, for the game and for each mod.",
                Solution = """
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentModsTests
                    {
                        [Test]
                        public void A_new_id_is_added_at_the_end()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            List<string> changes = ContentMods.Apply(game, OneItem("item.axe.hunter", "Hunter's axe"));

                            Assert.That(game.items.Count, Is.EqualTo(2));
                            Assert.That(game.items[1].id, Is.EqualTo("item.axe.hunter"));
                            Assert.That(changes[0], Is.EqualTo("adds item.axe.hunter"));
                        }

                        [Test]
                        public void A_known_id_is_replaced_in_its_place()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            ContentMods.Apply(game, OneItem("item.sword.iron", "Keen iron sword"));

                            Assert.That(game.items.Count, Is.EqualTo(1));
                            Assert.That(game.items[0].name, Is.EqualTo("Keen iron sword"));
                        }

                        [Test]
                        public void The_later_mod_wins()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            ContentMods.Apply(game, OneItem("item.sword.iron", "Heavy iron sword"));
                            ContentMods.Apply(game, OneItem("item.sword.iron", "Light iron sword"));

                            Assert.That(game.items[0].name, Is.EqualTo("Light iron sword"));
                        }

                        private static ContentFile OneItem(string id, string name)
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = id, name = name });
                            return content;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A mod that breaks the game is left out",
                Prompt = """
                    Refusing to start is right for the game's own content, but a player's broken mod shouldn't cost them the game. Write `ItemRow` (id, name), `MonsterRow` (id, name, drops), `ContentFile`, `ContentMods` (Apply for both kinds, with Merge) and a `ContentCheck.MissingDrops(ContentFile content)` that reports every drop that isn't an item, in namespace Emberfall.Rules. Then a static class `ModLoader` with `TryApply(ContentFile game, ContentFile mod, string modName)`: it copies the game (`new ContentFile { items = new List<ItemRow>(game.items), monsters = new List<MonsterRow>(game.monsters) }`), applies the mod to the copy, and checks the copy. If the copy has problems, TryApply gives back a line for each and `modName is left out.`, leaving the game alone; otherwise it applies the mod to the game itself and gives back its changes, each after the mod's name.

                    The game has the wolf pelt, the grey wolf, which drops it, and the cellar rat, which drops nothing. Apply `wolf-den.json`, whose dire wolf drops `item.fang.dire` without bringing it, then `pelts.json`, which adds `item.pelt.bear`. Print every line, then what the game has:

                    ```text
                    mon.wolf.dire: drops item.fang.dire, which isn't an item.
                    wolf-den.json is left out.
                    pelts.json adds item.pelt.bear
                    The game has 2 items and 2 monsters.
                    ```
                    """,
                ExpectedOutput = """
                    mon.wolf.dire: drops item.fang.dire, which isn't an item.
                    wolf-den.json is left out.
                    pelts.json adds item.pelt.bear
                    The game has 2 items and 2 monsters.
                    """,
                MustContain = ["namespace Emberfall.Rules", "public static class ModLoader", "ModLoader.TryApply(", "new List<ItemRow>(game.items)", "ContentCheck.MissingDrops("],
                MustNotContain = ["Sharpen.Engine", "Console.WriteLine(\"wolf-den"],
                Hint = "TryApply: make the copy, apply the mod to it, and check the copy. If problems.Count > 0, add the `is left out.` line to the problems and give them back. Otherwise apply the mod to the real game, and give back its changes with the mod's name in front.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile game = new ContentFile();
                    game.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt" });
                    game.monsters.Add(new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", drops = ["item.pelt.wolf"] });
                    game.monsters.Add(new MonsterRow { id = "mon.rat.cellar", name = "Cellar rat" });

                    ContentFile wolfDen = new ContentFile();
                    wolfDen.monsters.Add(new MonsterRow { id = "mon.wolf.dire", name = "Dire wolf", drops = ["item.fang.dire"] });
                    ContentFile pelts = new ContentFile();
                    pelts.items.Add(new ItemRow { id = "item.pelt.bear", name = "Bear pelt" });

                    foreach (string line in ModLoader.TryApply(game, wolfDen, "wolf-den.json"))
                    {
                        Console.WriteLine(line);
                    }

                    foreach (string line in ModLoader.TryApply(game, pelts, "pelts.json"))
                    {
                        Console.WriteLine(line);
                    }

                    Console.WriteLine($"The game has {game.items.Count} items and {game.monsters.Count} monsters.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                        }

                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public List<string> drops = new List<string>();
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }

                        public static class ContentCheck
                        {
                            public static List<string> MissingDrops(ContentFile content)
                            {
                                HashSet<string> itemIds = new HashSet<string>(content.items.Select(item => item.id));
                                List<string> problems = new List<string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemIds.Contains(drop))
                                        {
                                            problems.Add($"{monster.id}: drops {drop}, which isn't an item.");
                                        }
                                    }
                                }

                                return problems;
                            }
                        }

                        public static class ModLoader
                        {
                            public static List<string> TryApply(ContentFile game, ContentFile mod, string modName)
                            {
                                ContentFile trial = new ContentFile { items = new List<ItemRow>(game.items), monsters = new List<MonsterRow>(game.monsters) };
                                ContentMods.Apply(trial, mod);
                                List<string> problems = ContentCheck.MissingDrops(trial);
                                if (problems.Count > 0)
                                {
                                    problems.Add($"{modName} is left out.");
                                    return problems;
                                }

                                return ContentMods.Apply(game, mod).Select(change => $"{modName} {change}").ToList();
                            }
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.9.pc1",
                Title = "Find the persistent data path",
                Steps = """
                    1. In Practice, choose Edit > Project Settings, and click Player. Note the Company Name and the Product Name at the top: they name the folder.
                    2. Click Assets/Scripts/Game, make a MonoBehaviour Script called DataFolders with the file below, save, and check the Console window has no red errors.
                    3. In the Content scene, choose GameObject > Create Empty, rename it Data Folders, and add the DataFolders script. Press Play, read the Console window, and stop.
                    4. Open File Explorer, click in its address bar, type `%userprofile%\AppData\LocalLow` and press Enter. Open the folder named as your Company Name, then the one named as your Product Name.

                    ```
                    using UnityEngine;

                    public class DataFolders : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"Game files: {Application.streamingAssetsPath}");
                            Debug.Log($"Player files: {Application.persistentDataPath}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows two lines. `Game files:` ends with Practice/Assets/StreamingAssets, inside your project. `Player files:` is in your own user folder and ends with AppData/LocalLow, then your Company Name, then your Product Name. File Explorer opens that same folder, far from the project: it's where Practice's mods, and later its saves, belong.
                    """,
                Troubleshooting = """
                    - The LocalLow folder has no folder with your Company Name: press Play once first, so Unity has used the path, and look again.
                    - The address bar says it can't find the path: check the spelling, `%userprofile%`, with a percent sign at each end.
                    - The Company Name is one you didn't choose: Unity fills one in for a new project. That's fine for Practice. For Emberfall, set it once, early, and leave it, because changing it moves the folder and leaves players' files behind.
                    """,
            },
            new PcTask
            {
                Id = "6.8.9.pc2",
                Title = "A mod in Practice's Mods folder",
                Steps = """
                    1. Click Assets/Scripts/Rules, make a MonoBehaviour Script called ContentMods with the first file below.
                    2. In Assets/Scripts/Game/ContentLoader.cs, add `using System;` at the top. In Awake, between the loop that reads the game's files and the line that calls ContentCheck.Problems, put the second block below, which applies the mods. Save both, switch to Unity, and check the Console window has no red errors.
                    3. Press Play once and stop, so the loader makes the Mods folder. Open it in File Explorer: it's inside the folder you found in the last task.
                    4. In Mods, make a text file called 10-polished-charms.json with the third block in it, and save.
                    5. Press Play, read the Console window, and stop. Then delete the mod file, press Play again, and stop.

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }
                    }
                    ```

                    ```
                    string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(modsFolder);
                    string[] modFiles = Directory.GetFiles(modsFolder, "*.json");
                    Array.Sort(modFiles, StringComparer.Ordinal);
                    foreach (string path in modFiles)
                    {
                        string modName = Path.GetFileName(path);
                        ContentFile mod;
                        try
                        {
                            mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                        }
                        catch (ArgumentException)
                        {
                            Debug.LogWarning($"The mod {modName} isn't valid JSON, so it's left out.");
                            continue;
                        }

                        foreach (string change in ContentMods.Apply(all, mod))
                        {
                            Debug.Log($"{modName} {change}.");
                        }
                    }
                    ```

                    ```text
                    {
                      "items": [
                        { "id": "item.charm.fang", "name": "Polished fang charm", "slot": "trinket", "rarity": "rare", "level": 5, "status": "ready" },
                        { "id": "item.axe.hunter", "name": "Hunter's axe", "slot": "weapon", "rarity": "common", "level": 4, "status": "ready" }
                      ]
                    }
                    ```
                    """,
                Expected = """
                    With the mod, the Console window shows `10-polished-charms.json replaces item.charm.fang.` and `10-polished-charms.json adds item.axe.hunter.`, then `Loaded 4 items and 2 monsters.`, and the encounter says the grey wolf might drop the Polished fang charm. With the mod file deleted, the game is back as it shipped: no mod lines, `Loaded 3 items and 2 monsters.`, and the plain Fang charm. Nothing in Assets changed either time.
                    """,
                Troubleshooting = """
                    - `The name 'all' does not exist in the current context`, **CS0103**: your loader calls its combined ContentFile something else. Use that name in the second block's call to Apply.
                    - The yellow `isn't valid JSON` line: a comma, quote or bracket in the mod is wrong. Fix it in Notepad and press Play again.
                    - `Random` or `Object` is now ambiguous, **CS0104**: the file uses one of them, and `using System;` brought in a second. Write UnityEngine.Random or UnityEngine.Object where it's used.
                    - The mod's lines don't appear: the file isn't in Mods, or it's really 10-polished-charms.json.txt.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.9.d1",
                Prompt = """
                    A player's mod makes the iron sword uncommon, but the game still has the common sword, and the log says the mod added a sword rather than replacing one:

                    ```text
                    mod adds item.sword.iron
                    The iron sword is common.
                    ```

                    Fix the loading order so it prints:

                    ```text
                    mod replaces item.sword.iron
                    The iron sword is uncommon.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    ContentFile gameFile = new ContentFile();
                    gameFile.items.Add(new ItemRow { id = "item.sword.iron", rarity = "common" });
                    ContentFile modFile = new ContentFile();
                    modFile.items.Add(new ItemRow { id = "item.sword.iron", rarity = "uncommon" });

                    ContentFile content = new ContentFile();
                    foreach (string change in ContentMods.Apply(content, modFile))
                    {
                        Console.WriteLine($"mod {change}");
                    }

                    ContentMods.Apply(content, gameFile);
                    Console.WriteLine($"The iron sword is {content.items[0].rarity}.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string rarity = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    mod replaces item.sword.iron
                    The iron sword is uncommon.
                    """,
                Hint = "Which should be in the content first, the game's own rows or the mod's? Whatever is applied last wins.",
                Solution = """
                    using Emberfall.Rules;

                    ContentFile gameFile = new ContentFile();
                    gameFile.items.Add(new ItemRow { id = "item.sword.iron", rarity = "common" });
                    ContentFile modFile = new ContentFile();
                    modFile.items.Add(new ItemRow { id = "item.sword.iron", rarity = "uncommon" });

                    ContentFile content = new ContentFile();
                    ContentMods.Apply(content, gameFile);
                    foreach (string change in ContentMods.Apply(content, modFile))
                    {
                        Console.WriteLine($"mod {change}");
                    }

                    Console.WriteLine($"The iron sword is {content.items[0].rarity}.");

                    namespace Emberfall.Rules
                    {
                        public class ItemRow
                        {
                            public string id = "";
                            public string rarity = "";
                        }

                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                foreach (ItemRow modRow in mod.items)
                                {
                                    int index = game.items.FindIndex(row => row.id == modRow.id);
                                    if (index >= 0)
                                    {
                                        game.items[index] = modRow;
                                        changes.Add($"replaces {modRow.id}");
                                    }
                                    else
                                    {
                                        game.items.Add(modRow);
                                        changes.Add($"adds {modRow.id}");
                                    }
                                }

                                return changes;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the persistent data path?",
                null,
                ["The folder Unity gives a game for files it writes and keeps, such as saves, settings and mods", "The folder the game's own content files are copied into", "The folder Unity builds the game into", "The project's Assets folder"],
                0,
                "Application.persistentDataPath is per player and survives updates. StreamingAssets is the game's own, and read-only once built."),
            new QuizQuestion(
                "A mod has a row with the ID item.sword.iron, which the game already has. What happens?",
                null,
                ["The mod's row replaces the game's sword row, whole", "A second sword is added", "The mod's row is ignored", "Only the fields the mod gives are changed"],
                0,
                "Emberfall's mods replace rows by ID, so the row must be complete. A new ID would add a row instead."),
            new QuizQuestion(
                "Why are mod files sorted by name before they're applied?",
                null,
                ["Directory.GetFiles promises no order, and the order decides which mod wins when two change the same row", "Sorting makes them load faster", "JsonUtility needs them in order", "So the game's own files come first"],
                0,
                "The later mod wins, so the order must be the same on every computer. Sorting with StringComparer.Ordinal makes it so."),
            new QuizQuestion(
                "When is content checked in a game with mods?",
                null,
                ["Once, after the game's own content and every mod are in", "Each mod file on its own, before it's applied", "Only the game's own content: mods aren't checked", "Before the game's own content is read"],
                0,
                "A mod can point at the game's items or another mod's. Only the whole content shows whether the game that will be played is sound."),
        ],
        RecapCards =
        [
            new RecapCard("6.8.9.c1", "What is the persistent data path?", "The folder Unity gives a game for files it writes and keeps, such as saves, settings and mods: Application.persistentDataPath. On Windows it's usually in AppData\\LocalLow."),
            new RecapCard("6.8.9.c2", "How does an Emberfall mod change the game?", "Its rows are applied after the game's own: a row with a known ID replaces that row, whole; a row with a new ID is added."),
            new RecapCard("6.8.9.c3", "What happens when two mods change the same row?", "The one applied later wins, so mod files are sorted by name, with StringComparer.Ordinal, to give the same order everywhere."),
            new RecapCard("6.8.9.c4", "What does the loader do with a mod file that isn't valid JSON?", "Catches the ArgumentException, warns that the mod is left out, and carries on with the rest."),
        ],
    };

    private static LessonContent ProjectTheContentPipeline() => new()
    {
        LessonId = "6.8.10",
        Concept = """
            **What you'll build:** Emberfall's content pipeline: the road every item and monster travels from a JSON file to the game. The game's own content is read from StreamingAssets as the game starts; a player's mods are read from the persistent data path and applied on top, in name order; everything is checked at once, with every problem reported; and only ready rows go into the lookups the game asks. A report lists the armoury, with each item's budget worked out from the design's tables, and the bestiary, with every monster's drops followed by ID. The rules are plain C# with tests; the scripts only read files and log. On your phone you build it a step at a time. At your PC you add it to Emberfall, in a scene of its own, and commit.

            **A sample run:** the finished pipeline, as step 6 logs it, with three mods in the folder: one that sharpens the iron sword and adds an axe, one that finishes the draft dire wolf, and one that a player left half-written.

            ```text
            10-sharper-steel.json replaces item.sword.iron.
            10-sharper-steel.json adds item.axe.hunter.
            20-dire-wolves.json replaces mon.wolf.dire.
            The mod 30-half-done.json isn't valid JSON, so it's left out.
            Loaded 5 items and 4 monsters.
            -- Armoury --
            item.axe.hunter: Hunter's axe (common weapon), budget 6
            item.charm.fang: Fang charm (rare trinket), budget 4
            item.pelt.wolf: Wolf pelt (common goods), budget 0
            item.sword.iron: Keen iron sword (uncommon weapon), budget 10
            item.tusk.boar: Boar tusk (common goods), budget 0
            -- Bestiary --
            mon.boar.tusked: Tusked boar (boar), level 4, 75 health. Drops: Boar tusk.
            mon.rat.cellar: Cellar rat (rat), level 1, 40 health. Drops nothing.
            mon.wolf.dire: Dire wolf (wolf), level 7, 110 health. Drops: Wolf pelt.
            mon.wolf.grey: Grey wolf (wolf), level 3, 60 health. Drops: Wolf pelt, Fang charm.
            ```

            **What's in it:**

            - **Content templates** for items and monsters, as `[Serializable]` row classes with public fields, each with a **content status**: draft, ready or cut.
            - **Content IDs** that tell the truth, checked by ContentIds.
            - **Cross-references**: each monster's drops, checked once everything is in, and followed by ID.
            - **Content validation**: every problem in one run, with the row and what's wrong.
            - A **single source of truth** for the budget tables, asked by the checks and the report alike.
            - **StreamingAssets** for the game's files, and the **persistent data path** for a player's **mods**.

            **The plan:**

            1. The templates, IDs and statuses, with tests.
            2. The checks and the budget, with tests.
            3. The database and mods, with tests.
            4. The loader: the game's own files, read, checked and loaded.
            5. Mods: read from the player's folder, sorted, applied, and a broken one left out.
            6. The content report.

            Each step starts from your code for the step before, with the comment `// Emberfall: the content pipeline` at the top. Steps 1 to 3 are rules and their tests, with no Unity in them. From step 4 the file is a program, and on your phone a file runs either its tests or its program, so step 4 takes the tests out: keep a copy, because at the PC they go into Emberfall's tests.
            """,
        UnderTheHood = """
            **A pipeline is stages.** Read, merge, check, load, use: each stage takes what the one before gave it and hands on something better. Built that way, each stage can be written and tested on its own, and the order is written down in one place, the loader's Awake, where anyone can read it. Most bugs in a pipeline are stages in the wrong order: checking before the mods are in, or building the lookups before the check.

            **Rules first, tested.** Steps 1 to 3 have no Unity in them, so they're tested on the phone exactly as they'll run at the PC. Each test builds the smallest content that shows one thing, starting from content that's known to be good, and changes one thing: that's what ContentCheckTests' [SetUp] is for. When a test fails, the one change it made points straight at the rule.

            **Then the thin scripts.** The loader only reads files, catches what JsonUtility throws, and logs; the report script only logs the lines the rules give it. Neither holds a rule worth testing, so they're checked by watching them run, which is what the sample run is.

            **Test the sad paths.** Half of the work is what happens when content is wrong: a misspelt status, a drop that names a draft, a reused ID, a broken mod. The tests and the sample run go out of their way to include them, because content will be wrong, again and again, for as long as people write it.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller pipeline's rules, tested: zones",
                """
                using Emberfall.Rules;
                using NUnit.Framework;

                public class ZoneCheckTests
                {
                    [Test]
                    public void A_good_band_has_no_problems()
                    {
                        Assert.That(ZoneCheck.Problems(Wood(1, 5)).Count, Is.EqualTo(0));
                    }

                    [TestCase(5, 1, "zone.wood.hollow: levels 5 to 1 run backwards.")]
                    [TestCase(0, 5, "zone.wood.hollow: levels 0 to 5 aren't within 1 to 60.")]
                    public void A_bad_band_is_reported(int min, int max, string expected)
                    {
                        Assert.That(ZoneCheck.Problems(Wood(min, max))[0], Is.EqualTo(expected));
                    }

                    [Test]
                    public void A_mod_replaces_a_zone_with_its_id()
                    {
                        List<ZoneRow> zones = Wood(1, 5);

                        ZoneMods.Apply(zones, Wood(2, 6));

                        Assert.That(zones[0].minLevel, Is.EqualTo(2));
                    }

                    private static List<ZoneRow> Wood(int min, int max)
                    {
                        List<ZoneRow> zones = new List<ZoneRow>();
                        zones.Add(new ZoneRow { id = "zone.wood.hollow", name = "The Hollow Wood", minLevel = min, maxLevel = max });
                        return zones;
                    }
                }

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class ZoneRow
                    {
                        public string id = "";
                        public string name = "";
                        public int minLevel;
                        public int maxLevel;
                    }

                    [Serializable]
                    public class ZoneFile
                    {
                        public List<ZoneRow> zones = new List<ZoneRow>();
                    }

                    public static class ZoneMods
                    {
                        public static List<string> Apply(List<ZoneRow> zones, List<ZoneRow> modZones)
                        {
                            List<string> changes = new List<string>();
                            foreach (ZoneRow modZone in modZones)
                            {
                                int index = zones.FindIndex(zone => zone.id == modZone.id);
                                if (index >= 0)
                                {
                                    zones[index] = modZone;
                                    changes.Add($"replaces {modZone.id}");
                                }
                                else
                                {
                                    zones.Add(modZone);
                                    changes.Add($"adds {modZone.id}");
                                }
                            }

                            return changes;
                        }
                    }

                    public static class ZoneCheck
                    {
                        public static List<string> Problems(List<ZoneRow> zones)
                        {
                            List<string> problems = new List<string>();
                            foreach (ZoneRow zone in zones)
                            {
                                if (zone.minLevel > zone.maxLevel)
                                {
                                    problems.Add($"{zone.id}: levels {zone.minLevel} to {zone.maxLevel} run backwards.");
                                }

                                if (zone.minLevel < 1 || zone.maxLevel > 60)
                                {
                                    problems.Add($"{zone.id}: levels {zone.minLevel} to {zone.maxLevel} aren't within 1 to 60.");
                                }
                            }

                            return problems;
                        }
                    }
                }
                """,
                """
                The Test button's report:

                ```text
                Passed: ZoneCheckTests.A_good_band_has_no_problems
                Passed: ZoneCheckTests.A_bad_band_is_reported(5, 1, "zone.wood.hollow: levels 5 to 1 run backwards.")
                Passed: ZoneCheckTests.A_bad_band_is_reported(0, 5, "zone.wood.hollow: levels 0 to 5 aren't within 1 to 60.")
                Passed: ZoneCheckTests.A_mod_replaces_a_zone_with_its_id
                ```

                Zones have the same pipeline in miniature: a template, a check, and mods that replace rows by ID. Each test builds the smallest content that shows one thing, with a helper that makes it. A band can be wrong in two ways at once, such as 0 to 70, and then both lines are reported, in the order the checks run, so each TestCase row here is a band that's wrong one way only, and the test can check line 0.

                **Try this:** add a test for the band 1 to 60, expecting no problems. Both ends of Emberfall's levels must be allowed.
                """),
            new WorkedExample(
                "Zones from a file, with a player's mod",
                """"
                using Emberfall.Rules;
                using Sharpen.Engine;

                string content = Path.Combine(Application.streamingAssetsPath, "Content");
                Directory.CreateDirectory(content);
                File.WriteAllText(Path.Combine(content, "zones.json"), """
                    { "zones": [ { "id": "zone.wood.hollow", "name": "The Hollow Wood", "minLevel": 1, "maxLevel": 5 }, { "id": "zone.reach.salt", "name": "Saltmarsh Reach", "minLevel": 5, "maxLevel": 10 } ] }
                    """);
                string mods = Path.Combine(Application.persistentDataPath, "Mods");
                Directory.CreateDirectory(mods);
                File.WriteAllText(Path.Combine(mods, "harder-marsh.json"), """
                    { "zones": [ { "id": "zone.reach.salt", "name": "Saltmarsh Reach", "minLevel": 8, "maxLevel": 6 } ] }
                    """);

                new GameObject("Zone Loader").AddComponent<ZoneLoader>();
                Application.Run();

                public class ZoneLoader : MonoBehaviour
                {
                    void Awake()
                    {
                        List<ZoneRow> zones = Read(Path.Combine(Application.streamingAssetsPath, "Content", "zones.json")).zones;
                        string[] modFiles = Directory.GetFiles(Path.Combine(Application.persistentDataPath, "Mods"), "*.json");
                        Array.Sort(modFiles, StringComparer.Ordinal);
                        foreach (string path in modFiles)
                        {
                            foreach (string change in ZoneMods.Apply(zones, Read(path).zones))
                            {
                                Debug.Log($"{Path.GetFileName(path)} {change}.");
                            }
                        }

                        List<string> problems = ZoneCheck.Problems(zones);
                        foreach (string problem in problems)
                        {
                            Debug.LogError(problem);
                        }

                        Debug.Log(problems.Count == 0 ? $"Loaded {zones.Count} zones." : $"The zones didn't load: {problems.Count} to fix.");
                    }

                    private static ZoneFile Read(string path) => JsonUtility.FromJson<ZoneFile>(File.ReadAllText(path));
                }

                namespace Emberfall.Rules
                {
                    [Serializable]
                    public class ZoneRow
                    {
                        public string id = "";
                        public string name = "";
                        public int minLevel;
                        public int maxLevel;
                    }

                    [Serializable]
                    public class ZoneFile
                    {
                        public List<ZoneRow> zones = new List<ZoneRow>();
                    }

                    public static class ZoneMods
                    {
                        public static List<string> Apply(List<ZoneRow> zones, List<ZoneRow> modZones)
                        {
                            List<string> changes = new List<string>();
                            foreach (ZoneRow modZone in modZones)
                            {
                                int index = zones.FindIndex(zone => zone.id == modZone.id);
                                if (index >= 0)
                                {
                                    zones[index] = modZone;
                                    changes.Add($"replaces {modZone.id}");
                                }
                                else
                                {
                                    zones.Add(modZone);
                                    changes.Add($"adds {modZone.id}");
                                }
                            }

                            return changes;
                        }
                    }

                    public static class ZoneCheck
                    {
                        public static List<string> Problems(List<ZoneRow> zones)
                        {
                            List<string> problems = new List<string>();
                            foreach (ZoneRow zone in zones)
                            {
                                if (zone.minLevel > zone.maxLevel)
                                {
                                    problems.Add($"{zone.id}: levels {zone.minLevel} to {zone.maxLevel} run backwards.");
                                }

                                if (zone.minLevel < 1 || zone.maxLevel > 60)
                                {
                                    problems.Add($"{zone.id}: levels {zone.minLevel} to {zone.maxLevel} aren't within 1 to 60.");
                                }
                            }

                            return problems;
                        }
                    }
                }
                """",
                """
                This logs:

                ```text
                harder-marsh.json replaces zone.reach.salt.
                zone.reach.salt: levels 8 to 6 run backwards.
                The zones didn't load: 1 to fix.
                ```

                The same stages as the project, in the same order: read the game's file, apply the mods in name order, check everything, and only then say it's loaded. The mod meant to make the marsh harder, but its numbers are the wrong way round, and the check after the mod catches it. The project's loader adds what this one leaves out: several files of its own, a broken mod left out, statuses, and lookups built from the ready rows.

                **Try this:** mend the mod to `"minLevel": 8, "maxLevel": 12`. It logs the replacement, then `Loaded 2 zones.`
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Dictionary<string, string> monsters = new()
                {
                    ["mon.wolf.grey"] = "Grey wolf",
                    ["mon.boar.tusked"] = "Tusked boar",
                    ["mon.rat.cellar"] = "Cellar rat",
                };

                foreach (string id in monsters.Keys.OrderBy(id => id, StringComparer.Ordinal))
                {
                    Console.WriteLine(monsters[id]);
                }
                """,
                "What does this print?",
                ["Tusked boar, then Cellar rat, then Grey wolf", "Grey wolf, then Tusked boar, then Cellar rat", "Cellar rat, then Grey wolf, then Tusked boar", "The order can change from run to run"],
                0,
                "The keys are sorted by their characters before they're read: mon.boar comes before mon.rat, which comes before mon.wolf. A Dictionary's own order isn't promised, which is why the report sorts."),
            new PredictQuestion(
                """
                List<string> names = ["Iron sword"];
                Dictionary<string, string> lookup = new() { ["item.sword.iron"] = names[0] };

                names[0] = "Keen iron sword";
                Console.WriteLine(lookup["item.sword.iron"]);
                """,
                "What does this print?",
                ["Iron sword", "Keen iron sword", "Nothing: the key is gone", "It throws a KeyNotFoundException"],
                0,
                "The lookup took the name when it was built, and changing the list afterwards doesn't reach it. That's why the pipeline builds its lookups last, after every mod has changed the rows."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.8.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the templates, IDs and statuses, tested",
                Prompt = """
                    Start from an empty file with the comment `// Emberfall: the content pipeline` at the top. In namespace Emberfall.Rules, write the content templates and the rules every row obeys, in C# 9 so they copy straight to Unity:

                    - `ItemRow`, `[Serializable]`, with public fields `id`, `name`, `slot`, `rarity` (each starting as `""`), `level` and `status` (starting as `""`).
                    - `MonsterRow`, `[Serializable]`, with `id`, `name`, `family`, `level`, `health`, `tell`, `drops` (a List of item IDs, starting empty) and `status`.
                    - `ContentFile`, `[Serializable]`, with a list of each, `items` and `monsters`.
                    - `ContentStatus`, with the constants `Draft`, `Ready` and `Cut` and `IsKnown`, as lesson 6.8.8 has it.
                    - `ContentIds.Problem(string id, string kind)`, as lesson 6.8.3 has it.

                    Then NUnit tests: a class `ContentIdsTests` with one [TestCase] method, `Problem_says_what_is_wrong(string id, string kind, string expected)`, with the seven rows below, and a class `ContentStatusTests` with `Only_three_words_are_known(string status, bool known)` and its five rows. The Test button's report:

                    ```text
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "item", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf.grey", "mon", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("", "mon", "has no ID")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.Wolf.grey", "mon", "has 'W' in it")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "mon", "should start with mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf", "mon", "needs at least two parts after mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon..grey", "mon", "has an empty part")
                    Passed: ContentStatusTests.Only_three_words_are_known("draft", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("ready", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("cut", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("Ready", false)
                    Passed: ContentStatusTests.Only_three_words_are_known("", false)
                    ```
                    """,
                ExpectedOutput = """
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "item", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf.grey", "mon", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("", "mon", "has no ID")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.Wolf.grey", "mon", "has 'W' in it")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "mon", "should start with mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf", "mon", "needs at least two parts after mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon..grey", "mon", "has an empty part")
                    Passed: ContentStatusTests.Only_three_words_are_known("draft", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("ready", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("cut", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("Ready", false)
                    Passed: ContentStatusTests.Only_three_words_are_known("", false)
                    """,
                MustContain = ["// Emberfall: the content pipeline", "using NUnit.Framework;", "namespace Emberfall.Rules", "[Serializable]", "public List<string> drops = new List<string>();", "ContentIds.Problem(id, kind)", "ContentStatus.IsKnown(status)", "[TestCase(\"mon..grey\", \"mon\", \"has an empty part\")]"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Lessons 6.8.2, 6.8.3 and 6.8.8 hold every piece. The TestCase rows are copied from the report: each row's values in order, such as `[TestCase(\"mon.wolf\", \"mon\", \"needs at least two parts after mon\")]`.",
                Solution = """
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentIdsTests
                    {
                        [TestCase("item.sword.iron", "item", "")]
                        [TestCase("mon.wolf.grey", "mon", "")]
                        [TestCase("", "mon", "has no ID")]
                        [TestCase("mon.Wolf.grey", "mon", "has 'W' in it")]
                        [TestCase("item.sword.iron", "mon", "should start with mon")]
                        [TestCase("mon.wolf", "mon", "needs at least two parts after mon")]
                        [TestCase("mon..grey", "mon", "has an empty part")]
                        public void Problem_says_what_is_wrong(string id, string kind, string expected)
                        {
                            Assert.That(ContentIds.Problem(id, kind), Is.EqualTo(expected));
                        }
                    }

                    public class ContentStatusTests
                    {
                        [TestCase("draft", true)]
                        [TestCase("ready", true)]
                        [TestCase("cut", true)]
                        [TestCase("Ready", false)]
                        [TestCase("", false)]
                        public void Only_three_words_are_known(string status, bool known)
                        {
                            Assert.That(ContentStatus.IsKnown(status), Is.EqualTo(known));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the checks, tested",
                Prompt = """
                    Add the checks to your step 1 file. In namespace Emberfall.Rules, add lesson 6.8.7's `ItemBudget`, with the design's whole tables, and lesson 6.8.8's `ContentCheck`, the whole of it: every row's ID and status, then a ready row's name and level, a ready item's rarity and slot from ItemBudget, a ready monster's health, and its drops, which must be ready items.

                    Then two more test classes, after the others:

                    - `ItemBudgetTests`, with `The_budget_is_level_times_multiplier_times_weight(int level, string rarity, string slot, int expected)` and the rows `(15, "rare", "weapon", 43)`, `(6, "uncommon", "chest", 9)` and `(3, "common", "goods", 0)`.
                    - `ContentCheckTests`, with a `ContentFile` field starting as `null!` and a [SetUp] method, `StartWithGoodContent`, that fills it with good content: the wolf pelt (`item.pelt.wolf`, goods, common, level 3, ready) and the grey wolf (`mon.wolf.grey`, wolf, level 3, 60 health, ready), which drops the pelt. Each test changes one thing and checks what Problems says:
                      1. `Good_content_has_no_problems`: none.
                      2. `A_level_out_of_range_is_reported`: the wolf at level 0; the first problem is `mon.wolf.grey: level 0 isn't 1 to 60.`
                      3. `A_drop_that_isnt_an_item_is_reported`: the wolf also drops `item.fang.grey`; the first problem is `mon.wolf.grey: drops item.fang.grey, which isn't an item.`
                      4. `A_drop_that_isnt_ready_is_reported`: the pelt is a draft; the first problem is `mon.wolf.grey: drops item.pelt.wolf, which isn't ready (draft).`
                      5. `A_cut_rows_id_cannot_be_used_again`: a cut `item.ring.ember` (Ember ring), then a ready one (Cursed ring, jewellery, rare, level 6); the first problem is `item.ring.ember: is used twice.`
                      6. `A_draft_is_not_checked_field_by_field`: a draft `item.staff.ember` with nothing else filled in; no problems.
                      7. `Every_problem_is_reported`: the pelt's rarity is `shiny`, and the wolf has level 0 and 0 health; three problems.

                    ```text
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "item", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf.grey", "mon", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("", "mon", "has no ID")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.Wolf.grey", "mon", "has 'W' in it")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "mon", "should start with mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf", "mon", "needs at least two parts after mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon..grey", "mon", "has an empty part")
                    Passed: ContentStatusTests.Only_three_words_are_known("draft", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("ready", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("cut", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("Ready", false)
                    Passed: ContentStatusTests.Only_three_words_are_known("", false)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(15, "rare", "weapon", 43)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(6, "uncommon", "chest", 9)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(3, "common", "goods", 0)
                    Passed: ContentCheckTests.Good_content_has_no_problems
                    Passed: ContentCheckTests.A_level_out_of_range_is_reported
                    Passed: ContentCheckTests.A_drop_that_isnt_an_item_is_reported
                    Passed: ContentCheckTests.A_drop_that_isnt_ready_is_reported
                    Passed: ContentCheckTests.A_cut_rows_id_cannot_be_used_again
                    Passed: ContentCheckTests.A_draft_is_not_checked_field_by_field
                    Passed: ContentCheckTests.Every_problem_is_reported
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentIdsTests
                    {
                        [TestCase("item.sword.iron", "item", "")]
                        [TestCase("mon.wolf.grey", "mon", "")]
                        [TestCase("", "mon", "has no ID")]
                        [TestCase("mon.Wolf.grey", "mon", "has 'W' in it")]
                        [TestCase("item.sword.iron", "mon", "should start with mon")]
                        [TestCase("mon.wolf", "mon", "needs at least two parts after mon")]
                        [TestCase("mon..grey", "mon", "has an empty part")]
                        public void Problem_says_what_is_wrong(string id, string kind, string expected)
                        {
                            Assert.That(ContentIds.Problem(id, kind), Is.EqualTo(expected));
                        }
                    }

                    public class ContentStatusTests
                    {
                        [TestCase("draft", true)]
                        [TestCase("ready", true)]
                        [TestCase("cut", true)]
                        [TestCase("Ready", false)]
                        [TestCase("", false)]
                        public void Only_three_words_are_known(string status, bool known)
                        {
                            Assert.That(ContentStatus.IsKnown(status), Is.EqualTo(known));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "item", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf.grey", "mon", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("", "mon", "has no ID")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.Wolf.grey", "mon", "has 'W' in it")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "mon", "should start with mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf", "mon", "needs at least two parts after mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon..grey", "mon", "has an empty part")
                    Passed: ContentStatusTests.Only_three_words_are_known("draft", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("ready", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("cut", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("Ready", false)
                    Passed: ContentStatusTests.Only_three_words_are_known("", false)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(15, "rare", "weapon", 43)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(6, "uncommon", "chest", 9)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(3, "common", "goods", 0)
                    Passed: ContentCheckTests.Good_content_has_no_problems
                    Passed: ContentCheckTests.A_level_out_of_range_is_reported
                    Passed: ContentCheckTests.A_drop_that_isnt_an_item_is_reported
                    Passed: ContentCheckTests.A_drop_that_isnt_ready_is_reported
                    Passed: ContentCheckTests.A_cut_rows_id_cannot_be_used_again
                    Passed: ContentCheckTests.A_draft_is_not_checked_field_by_field
                    Passed: ContentCheckTests.Every_problem_is_reported
                    """,
                MustContain = ["public static class ItemBudget", "public static class ContentCheck", "[SetUp]", "private ContentFile _content = null!;", "which isn't ready ({status}).", "ItemBudget.IsSlot(item.slot)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Each ContentCheckTests test starts from the [SetUp] content, makes its one change, such as `_content.monsters[0].level = 0;`, and checks `ContentCheck.Problems(_content)[0]` or its Count.",
                Solution = """
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentIdsTests
                    {
                        [TestCase("item.sword.iron", "item", "")]
                        [TestCase("mon.wolf.grey", "mon", "")]
                        [TestCase("", "mon", "has no ID")]
                        [TestCase("mon.Wolf.grey", "mon", "has 'W' in it")]
                        [TestCase("item.sword.iron", "mon", "should start with mon")]
                        [TestCase("mon.wolf", "mon", "needs at least two parts after mon")]
                        [TestCase("mon..grey", "mon", "has an empty part")]
                        public void Problem_says_what_is_wrong(string id, string kind, string expected)
                        {
                            Assert.That(ContentIds.Problem(id, kind), Is.EqualTo(expected));
                        }
                    }

                    public class ContentStatusTests
                    {
                        [TestCase("draft", true)]
                        [TestCase("ready", true)]
                        [TestCase("cut", true)]
                        [TestCase("Ready", false)]
                        [TestCase("", false)]
                        public void Only_three_words_are_known(string status, bool known)
                        {
                            Assert.That(ContentStatus.IsKnown(status), Is.EqualTo(known));
                        }
                    }

                    public class ItemBudgetTests
                    {
                        [TestCase(15, "rare", "weapon", 43)]
                        [TestCase(6, "uncommon", "chest", 9)]
                        [TestCase(3, "common", "goods", 0)]
                        public void The_budget_is_level_times_multiplier_times_weight(int level, string rarity, string slot, int expected)
                        {
                            ItemRow item = new ItemRow { slot = slot, rarity = rarity, level = level };

                            Assert.That(ItemBudget.For(item), Is.EqualTo(expected));
                        }
                    }

                    public class ContentCheckTests
                    {
                        private ContentFile _content = null!;

                        [SetUp]
                        public void StartWithGoodContent()
                        {
                            _content = new ContentFile();
                            _content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", slot = "goods", rarity = "common", level = 3, status = ContentStatus.Ready });
                            MonsterRow wolf = new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", family = "wolf", level = 3, health = 60, status = ContentStatus.Ready };
                            wolf.drops.Add("item.pelt.wolf");
                            _content.monsters.Add(wolf);
                        }

                        [Test]
                        public void Good_content_has_no_problems()
                        {
                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_level_out_of_range_is_reported()
                        {
                            _content.monsters[0].level = 0;

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: level 0 isn't 1 to 60."));
                        }

                        [Test]
                        public void A_drop_that_isnt_an_item_is_reported()
                        {
                            _content.monsters[0].drops.Add("item.fang.grey");

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: drops item.fang.grey, which isn't an item."));
                        }

                        [Test]
                        public void A_drop_that_isnt_ready_is_reported()
                        {
                            _content.items[0].status = ContentStatus.Draft;

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: drops item.pelt.wolf, which isn't ready (draft)."));
                        }

                        [Test]
                        public void A_cut_rows_id_cannot_be_used_again()
                        {
                            _content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = ContentStatus.Cut });
                            _content.items.Add(new ItemRow { id = "item.ring.ember", name = "Cursed ring", slot = "jewellery", rarity = "rare", level = 6, status = ContentStatus.Ready });

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("item.ring.ember: is used twice."));
                        }

                        [Test]
                        public void A_draft_is_not_checked_field_by_field()
                        {
                            _content.items.Add(new ItemRow { id = "item.staff.ember", status = ContentStatus.Draft });

                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void Every_problem_is_reported()
                        {
                            _content.items[0].rarity = "shiny";
                            _content.monsters[0].level = 0;
                            _content.monsters[0].health = 0;

                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(3));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the database and mods, tested",
                Prompt = """
                    Add the last two rules. `ContentDatabase` takes a ContentFile and keeps only ready rows, in lookups by ID; it has `ItemCount`, `MonsterCount`, `Item(string id)` and `Monster(string id)`, which throw a KeyNotFoundException naming the ID, as in lesson 6.8.5, and `DropsOf(MonsterRow monster)`, which follows each drop with Item and gives back the items as a `List<ItemRow>`. `ContentMods` is lesson 6.8.9's, with Apply and its generic Merge.

                    Then two more test classes:

                    - `ContentDatabaseTests`, with a `ContentDatabase` field starting as `null!`, filled in a [SetUp] method, `LoadTheGame`, from a file with the wolf pelt (ready), the ember staff (`item.staff.ember`, draft) and the grey wolf (ready, dropping the pelt). Its tests: `Only_ready_rows_are_in_the_game` (ItemCount is 1), `Drops_are_followed_to_their_items` (the grey wolf's first drop is named Wolf pelt) and `An_id_not_in_the_game_throws` (asking for the staff throws a KeyNotFoundException).
                    - `ContentModsTests`, with a helper `OneItem(string id, string name)` that makes a ContentFile with one ready item. Its tests: `A_mod_replaces_a_row_with_its_id` (the sword becomes the Keen iron sword, and Apply's change is `replaces item.sword.iron`), `A_mod_adds_a_row_with_a_new_id` (the hunter's axe makes 2 items) and `The_later_mod_wins` (Heavy, then Light, leaves the Light iron sword).

                    ```text
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "item", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf.grey", "mon", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("", "mon", "has no ID")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.Wolf.grey", "mon", "has 'W' in it")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "mon", "should start with mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf", "mon", "needs at least two parts after mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon..grey", "mon", "has an empty part")
                    Passed: ContentStatusTests.Only_three_words_are_known("draft", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("ready", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("cut", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("Ready", false)
                    Passed: ContentStatusTests.Only_three_words_are_known("", false)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(15, "rare", "weapon", 43)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(6, "uncommon", "chest", 9)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(3, "common", "goods", 0)
                    Passed: ContentCheckTests.Good_content_has_no_problems
                    Passed: ContentCheckTests.A_level_out_of_range_is_reported
                    Passed: ContentCheckTests.A_drop_that_isnt_an_item_is_reported
                    Passed: ContentCheckTests.A_drop_that_isnt_ready_is_reported
                    Passed: ContentCheckTests.A_cut_rows_id_cannot_be_used_again
                    Passed: ContentCheckTests.A_draft_is_not_checked_field_by_field
                    Passed: ContentCheckTests.Every_problem_is_reported
                    Passed: ContentDatabaseTests.Only_ready_rows_are_in_the_game
                    Passed: ContentDatabaseTests.Drops_are_followed_to_their_items
                    Passed: ContentDatabaseTests.An_id_not_in_the_game_throws
                    Passed: ContentModsTests.A_mod_replaces_a_row_with_its_id
                    Passed: ContentModsTests.A_mod_adds_a_row_with_a_new_id
                    Passed: ContentModsTests.The_later_mod_wins
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentIdsTests
                    {
                        [TestCase("item.sword.iron", "item", "")]
                        [TestCase("mon.wolf.grey", "mon", "")]
                        [TestCase("", "mon", "has no ID")]
                        [TestCase("mon.Wolf.grey", "mon", "has 'W' in it")]
                        [TestCase("item.sword.iron", "mon", "should start with mon")]
                        [TestCase("mon.wolf", "mon", "needs at least two parts after mon")]
                        [TestCase("mon..grey", "mon", "has an empty part")]
                        public void Problem_says_what_is_wrong(string id, string kind, string expected)
                        {
                            Assert.That(ContentIds.Problem(id, kind), Is.EqualTo(expected));
                        }
                    }

                    public class ContentStatusTests
                    {
                        [TestCase("draft", true)]
                        [TestCase("ready", true)]
                        [TestCase("cut", true)]
                        [TestCase("Ready", false)]
                        [TestCase("", false)]
                        public void Only_three_words_are_known(string status, bool known)
                        {
                            Assert.That(ContentStatus.IsKnown(status), Is.EqualTo(known));
                        }
                    }

                    public class ItemBudgetTests
                    {
                        [TestCase(15, "rare", "weapon", 43)]
                        [TestCase(6, "uncommon", "chest", 9)]
                        [TestCase(3, "common", "goods", 0)]
                        public void The_budget_is_level_times_multiplier_times_weight(int level, string rarity, string slot, int expected)
                        {
                            ItemRow item = new ItemRow { slot = slot, rarity = rarity, level = level };

                            Assert.That(ItemBudget.For(item), Is.EqualTo(expected));
                        }
                    }

                    public class ContentCheckTests
                    {
                        private ContentFile _content = null!;

                        [SetUp]
                        public void StartWithGoodContent()
                        {
                            _content = new ContentFile();
                            _content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", slot = "goods", rarity = "common", level = 3, status = ContentStatus.Ready });
                            MonsterRow wolf = new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", family = "wolf", level = 3, health = 60, status = ContentStatus.Ready };
                            wolf.drops.Add("item.pelt.wolf");
                            _content.monsters.Add(wolf);
                        }

                        [Test]
                        public void Good_content_has_no_problems()
                        {
                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_level_out_of_range_is_reported()
                        {
                            _content.monsters[0].level = 0;

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: level 0 isn't 1 to 60."));
                        }

                        [Test]
                        public void A_drop_that_isnt_an_item_is_reported()
                        {
                            _content.monsters[0].drops.Add("item.fang.grey");

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: drops item.fang.grey, which isn't an item."));
                        }

                        [Test]
                        public void A_drop_that_isnt_ready_is_reported()
                        {
                            _content.items[0].status = ContentStatus.Draft;

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: drops item.pelt.wolf, which isn't ready (draft)."));
                        }

                        [Test]
                        public void A_cut_rows_id_cannot_be_used_again()
                        {
                            _content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = ContentStatus.Cut });
                            _content.items.Add(new ItemRow { id = "item.ring.ember", name = "Cursed ring", slot = "jewellery", rarity = "rare", level = 6, status = ContentStatus.Ready });

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("item.ring.ember: is used twice."));
                        }

                        [Test]
                        public void A_draft_is_not_checked_field_by_field()
                        {
                            _content.items.Add(new ItemRow { id = "item.staff.ember", status = ContentStatus.Draft });

                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void Every_problem_is_reported()
                        {
                            _content.items[0].rarity = "shiny";
                            _content.monsters[0].level = 0;
                            _content.monsters[0].health = 0;

                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(3));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }
                    }
                    """,
                ExpectedOutput = """
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "item", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf.grey", "mon", "")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("", "mon", "has no ID")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.Wolf.grey", "mon", "has 'W' in it")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("item.sword.iron", "mon", "should start with mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon.wolf", "mon", "needs at least two parts after mon")
                    Passed: ContentIdsTests.Problem_says_what_is_wrong("mon..grey", "mon", "has an empty part")
                    Passed: ContentStatusTests.Only_three_words_are_known("draft", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("ready", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("cut", true)
                    Passed: ContentStatusTests.Only_three_words_are_known("Ready", false)
                    Passed: ContentStatusTests.Only_three_words_are_known("", false)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(15, "rare", "weapon", 43)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(6, "uncommon", "chest", 9)
                    Passed: ItemBudgetTests.The_budget_is_level_times_multiplier_times_weight(3, "common", "goods", 0)
                    Passed: ContentCheckTests.Good_content_has_no_problems
                    Passed: ContentCheckTests.A_level_out_of_range_is_reported
                    Passed: ContentCheckTests.A_drop_that_isnt_an_item_is_reported
                    Passed: ContentCheckTests.A_drop_that_isnt_ready_is_reported
                    Passed: ContentCheckTests.A_cut_rows_id_cannot_be_used_again
                    Passed: ContentCheckTests.A_draft_is_not_checked_field_by_field
                    Passed: ContentCheckTests.Every_problem_is_reported
                    Passed: ContentDatabaseTests.Only_ready_rows_are_in_the_game
                    Passed: ContentDatabaseTests.Drops_are_followed_to_their_items
                    Passed: ContentDatabaseTests.An_id_not_in_the_game_throws
                    Passed: ContentModsTests.A_mod_replaces_a_row_with_its_id
                    Passed: ContentModsTests.A_mod_adds_a_row_with_a_new_id
                    Passed: ContentModsTests.The_later_mod_wins
                    """,
                MustContain = ["public class ContentDatabase", "public List<ItemRow> DropsOf(MonsterRow monster)", "public static class ContentMods", "private static void Merge<T>(", "Assert.Throws<KeyNotFoundException>(", "item.status == ContentStatus.Ready"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "DropsOf builds a new List<ItemRow> and adds `Item(id)` for each of the monster's drops. The tests follow lesson 6.8.5's and lesson 6.8.9's exercises.",
                Solution = """
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentIdsTests
                    {
                        [TestCase("item.sword.iron", "item", "")]
                        [TestCase("mon.wolf.grey", "mon", "")]
                        [TestCase("", "mon", "has no ID")]
                        [TestCase("mon.Wolf.grey", "mon", "has 'W' in it")]
                        [TestCase("item.sword.iron", "mon", "should start with mon")]
                        [TestCase("mon.wolf", "mon", "needs at least two parts after mon")]
                        [TestCase("mon..grey", "mon", "has an empty part")]
                        public void Problem_says_what_is_wrong(string id, string kind, string expected)
                        {
                            Assert.That(ContentIds.Problem(id, kind), Is.EqualTo(expected));
                        }
                    }

                    public class ContentStatusTests
                    {
                        [TestCase("draft", true)]
                        [TestCase("ready", true)]
                        [TestCase("cut", true)]
                        [TestCase("Ready", false)]
                        [TestCase("", false)]
                        public void Only_three_words_are_known(string status, bool known)
                        {
                            Assert.That(ContentStatus.IsKnown(status), Is.EqualTo(known));
                        }
                    }

                    public class ItemBudgetTests
                    {
                        [TestCase(15, "rare", "weapon", 43)]
                        [TestCase(6, "uncommon", "chest", 9)]
                        [TestCase(3, "common", "goods", 0)]
                        public void The_budget_is_level_times_multiplier_times_weight(int level, string rarity, string slot, int expected)
                        {
                            ItemRow item = new ItemRow { slot = slot, rarity = rarity, level = level };

                            Assert.That(ItemBudget.For(item), Is.EqualTo(expected));
                        }
                    }

                    public class ContentCheckTests
                    {
                        private ContentFile _content = null!;

                        [SetUp]
                        public void StartWithGoodContent()
                        {
                            _content = new ContentFile();
                            _content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", slot = "goods", rarity = "common", level = 3, status = ContentStatus.Ready });
                            MonsterRow wolf = new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", family = "wolf", level = 3, health = 60, status = ContentStatus.Ready };
                            wolf.drops.Add("item.pelt.wolf");
                            _content.monsters.Add(wolf);
                        }

                        [Test]
                        public void Good_content_has_no_problems()
                        {
                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_level_out_of_range_is_reported()
                        {
                            _content.monsters[0].level = 0;

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: level 0 isn't 1 to 60."));
                        }

                        [Test]
                        public void A_drop_that_isnt_an_item_is_reported()
                        {
                            _content.monsters[0].drops.Add("item.fang.grey");

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: drops item.fang.grey, which isn't an item."));
                        }

                        [Test]
                        public void A_drop_that_isnt_ready_is_reported()
                        {
                            _content.items[0].status = ContentStatus.Draft;

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: drops item.pelt.wolf, which isn't ready (draft)."));
                        }

                        [Test]
                        public void A_cut_rows_id_cannot_be_used_again()
                        {
                            _content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = ContentStatus.Cut });
                            _content.items.Add(new ItemRow { id = "item.ring.ember", name = "Cursed ring", slot = "jewellery", rarity = "rare", level = 6, status = ContentStatus.Ready });

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("item.ring.ember: is used twice."));
                        }

                        [Test]
                        public void A_draft_is_not_checked_field_by_field()
                        {
                            _content.items.Add(new ItemRow { id = "item.staff.ember", status = ContentStatus.Draft });

                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void Every_problem_is_reported()
                        {
                            _content.items[0].rarity = "shiny";
                            _content.monsters[0].level = 0;
                            _content.monsters[0].health = 0;

                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(3));
                        }
                    }

                    public class ContentDatabaseTests
                    {
                        private ContentDatabase _game = null!;

                        [SetUp]
                        public void LoadTheGame()
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = ContentStatus.Ready });
                            content.items.Add(new ItemRow { id = "item.staff.ember", name = "Ember staff", status = ContentStatus.Draft });
                            MonsterRow wolf = new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", status = ContentStatus.Ready };
                            wolf.drops.Add("item.pelt.wolf");
                            content.monsters.Add(wolf);
                            _game = new ContentDatabase(content);
                        }

                        [Test]
                        public void Only_ready_rows_are_in_the_game()
                        {
                            Assert.That(_game.ItemCount, Is.EqualTo(1));
                        }

                        [Test]
                        public void Drops_are_followed_to_their_items()
                        {
                            List<ItemRow> drops = _game.DropsOf(_game.Monster("mon.wolf.grey"));

                            Assert.That(drops[0].name, Is.EqualTo("Wolf pelt"));
                        }

                        [Test]
                        public void An_id_not_in_the_game_throws()
                        {
                            Assert.Throws<KeyNotFoundException>(() => _game.Item("item.staff.ember"));
                        }
                    }

                    public class ContentModsTests
                    {
                        [Test]
                        public void A_mod_replaces_a_row_with_its_id()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            List<string> changes = ContentMods.Apply(game, OneItem("item.sword.iron", "Keen iron sword"));

                            Assert.That(game.items[0].name, Is.EqualTo("Keen iron sword"));
                            Assert.That(changes[0], Is.EqualTo("replaces item.sword.iron"));
                        }

                        [Test]
                        public void A_mod_adds_a_row_with_a_new_id()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            ContentMods.Apply(game, OneItem("item.axe.hunter", "Hunter's axe"));

                            Assert.That(game.items.Count, Is.EqualTo(2));
                        }

                        [Test]
                        public void The_later_mod_wins()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            ContentMods.Apply(game, OneItem("item.sword.iron", "Heavy iron sword"));
                            ContentMods.Apply(game, OneItem("item.sword.iron", "Light iron sword"));

                            Assert.That(game.items[0].name, Is.EqualTo("Light iron sword"));
                        }

                        private static ContentFile OneItem(string id, string name)
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = id, name = name, status = ContentStatus.Ready });
                            return content;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.8.10.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the loader",
                Prompt = """
                    Now the rules meet Unity. On your phone a file runs either its tests or its program, so take the test classes out of your step 3 file, and `using NUnit.Framework;` with them, keeping a copy: at your PC they go into Emberfall's tests. Add `using Sharpen.Engine;` and set-up lines that stand for Emberfall's StreamingAssets/Content folder, writing these two files there:

                    ```text
                    {
                      "items": [
                        { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3, "status": "ready" },
                        { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4, "status": "ready" },
                        { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4, "status": "ready" },
                        { "id": "item.sword.iron", "name": "Iron sword", "slot": "weapon", "rarity": "common", "level": 5, "status": "ready" },
                        { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                        { "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }
                      ]
                    }
                    ```

                    ```text
                    {
                      "monsters": [
                        { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"], "status": "ready" },
                        { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and paws the ground.", "drops": ["item.tusk.boar"], "status": "ready" },
                        { "id": "mon.rat.cellar", "name": "Cellar rat", "family": "rat", "level": 1, "health": 40, "tell": "It squeaks and bares its teeth.", "status": "ready" },
                        { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "status": "draft" }
                      ]
                    }
                    ```

                    Then a `ContentLoader` script with `public ContentDatabase? Content { get; private set; }`. Its Awake gets the game's content from a private static `ReadGameContent()`, which reads both files (logging an error for a file that isn't there) into one ContentFile; checks it with ContentCheck, logging every problem with Debug.LogError and `N content problems. Fix them, and the game will load.`, and stopping there if there are any; and otherwise builds the database and logs the counts. A game object called `Content Loader` holds it:

                    ```text
                    Loaded 4 items and 3 monsters.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentIdsTests
                    {
                        [TestCase("item.sword.iron", "item", "")]
                        [TestCase("mon.wolf.grey", "mon", "")]
                        [TestCase("", "mon", "has no ID")]
                        [TestCase("mon.Wolf.grey", "mon", "has 'W' in it")]
                        [TestCase("item.sword.iron", "mon", "should start with mon")]
                        [TestCase("mon.wolf", "mon", "needs at least two parts after mon")]
                        [TestCase("mon..grey", "mon", "has an empty part")]
                        public void Problem_says_what_is_wrong(string id, string kind, string expected)
                        {
                            Assert.That(ContentIds.Problem(id, kind), Is.EqualTo(expected));
                        }
                    }

                    public class ContentStatusTests
                    {
                        [TestCase("draft", true)]
                        [TestCase("ready", true)]
                        [TestCase("cut", true)]
                        [TestCase("Ready", false)]
                        [TestCase("", false)]
                        public void Only_three_words_are_known(string status, bool known)
                        {
                            Assert.That(ContentStatus.IsKnown(status), Is.EqualTo(known));
                        }
                    }

                    public class ItemBudgetTests
                    {
                        [TestCase(15, "rare", "weapon", 43)]
                        [TestCase(6, "uncommon", "chest", 9)]
                        [TestCase(3, "common", "goods", 0)]
                        public void The_budget_is_level_times_multiplier_times_weight(int level, string rarity, string slot, int expected)
                        {
                            ItemRow item = new ItemRow { slot = slot, rarity = rarity, level = level };

                            Assert.That(ItemBudget.For(item), Is.EqualTo(expected));
                        }
                    }

                    public class ContentCheckTests
                    {
                        private ContentFile _content = null!;

                        [SetUp]
                        public void StartWithGoodContent()
                        {
                            _content = new ContentFile();
                            _content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", slot = "goods", rarity = "common", level = 3, status = ContentStatus.Ready });
                            MonsterRow wolf = new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", family = "wolf", level = 3, health = 60, status = ContentStatus.Ready };
                            wolf.drops.Add("item.pelt.wolf");
                            _content.monsters.Add(wolf);
                        }

                        [Test]
                        public void Good_content_has_no_problems()
                        {
                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_level_out_of_range_is_reported()
                        {
                            _content.monsters[0].level = 0;

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: level 0 isn't 1 to 60."));
                        }

                        [Test]
                        public void A_drop_that_isnt_an_item_is_reported()
                        {
                            _content.monsters[0].drops.Add("item.fang.grey");

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: drops item.fang.grey, which isn't an item."));
                        }

                        [Test]
                        public void A_drop_that_isnt_ready_is_reported()
                        {
                            _content.items[0].status = ContentStatus.Draft;

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("mon.wolf.grey: drops item.pelt.wolf, which isn't ready (draft)."));
                        }

                        [Test]
                        public void A_cut_rows_id_cannot_be_used_again()
                        {
                            _content.items.Add(new ItemRow { id = "item.ring.ember", name = "Ember ring", status = ContentStatus.Cut });
                            _content.items.Add(new ItemRow { id = "item.ring.ember", name = "Cursed ring", slot = "jewellery", rarity = "rare", level = 6, status = ContentStatus.Ready });

                            Assert.That(ContentCheck.Problems(_content)[0], Is.EqualTo("item.ring.ember: is used twice."));
                        }

                        [Test]
                        public void A_draft_is_not_checked_field_by_field()
                        {
                            _content.items.Add(new ItemRow { id = "item.staff.ember", status = ContentStatus.Draft });

                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void Every_problem_is_reported()
                        {
                            _content.items[0].rarity = "shiny";
                            _content.monsters[0].level = 0;
                            _content.monsters[0].health = 0;

                            Assert.That(ContentCheck.Problems(_content).Count, Is.EqualTo(3));
                        }
                    }

                    public class ContentDatabaseTests
                    {
                        private ContentDatabase _game = null!;

                        [SetUp]
                        public void LoadTheGame()
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = ContentStatus.Ready });
                            content.items.Add(new ItemRow { id = "item.staff.ember", name = "Ember staff", status = ContentStatus.Draft });
                            MonsterRow wolf = new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", status = ContentStatus.Ready };
                            wolf.drops.Add("item.pelt.wolf");
                            content.monsters.Add(wolf);
                            _game = new ContentDatabase(content);
                        }

                        [Test]
                        public void Only_ready_rows_are_in_the_game()
                        {
                            Assert.That(_game.ItemCount, Is.EqualTo(1));
                        }

                        [Test]
                        public void Drops_are_followed_to_their_items()
                        {
                            List<ItemRow> drops = _game.DropsOf(_game.Monster("mon.wolf.grey"));

                            Assert.That(drops[0].name, Is.EqualTo("Wolf pelt"));
                        }

                        [Test]
                        public void An_id_not_in_the_game_throws()
                        {
                            Assert.Throws<KeyNotFoundException>(() => _game.Item("item.staff.ember"));
                        }
                    }

                    public class ContentModsTests
                    {
                        [Test]
                        public void A_mod_replaces_a_row_with_its_id()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            List<string> changes = ContentMods.Apply(game, OneItem("item.sword.iron", "Keen iron sword"));

                            Assert.That(game.items[0].name, Is.EqualTo("Keen iron sword"));
                            Assert.That(changes[0], Is.EqualTo("replaces item.sword.iron"));
                        }

                        [Test]
                        public void A_mod_adds_a_row_with_a_new_id()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            ContentMods.Apply(game, OneItem("item.axe.hunter", "Hunter's axe"));

                            Assert.That(game.items.Count, Is.EqualTo(2));
                        }

                        [Test]
                        public void The_later_mod_wins()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            ContentMods.Apply(game, OneItem("item.sword.iron", "Heavy iron sword"));
                            ContentMods.Apply(game, OneItem("item.sword.iron", "Light iron sword"));

                            Assert.That(game.items[0].name, Is.EqualTo("Light iron sword"));
                        }

                        private static ContentFile OneItem(string id, string name)
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = id, name = name, status = ContentStatus.Ready });
                            return content;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = """
                    Loaded 4 items and 3 monsters.
                    """,
                MustContain = ["using Sharpen.Engine;", "Application.streamingAssetsPath", "private static ContentFile ReadGameContent()", "ContentCheck.Problems(all)", "Content = new ContentDatabase(all);", "void Awake()"],
                MustNotContain = ["using NUnit.Framework;", "Debug.Log(\"Loaded"],
                Hint = "The loader is lesson 6.8.6's, with the reading moved into ReadGameContent so Awake reads as the pipeline: read, check, build. The draft staff and dire wolf, and the cut ring, are in the files but not in the counts.",
                Solution = """"
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string content = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(content);
                    File.WriteAllText(Path.Combine(content, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3, "status": "ready" },
                            { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4, "status": "ready" },
                            { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4, "status": "ready" },
                            { "id": "item.sword.iron", "name": "Iron sword", "slot": "weapon", "rarity": "common", "level": 5, "status": "ready" },
                            { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                            { "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }
                          ]
                        }
                        """);
                    File.WriteAllText(Path.Combine(content, "monsters.json"), """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"], "status": "ready" },
                            { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and paws the ground.", "drops": ["item.tusk.boar"], "status": "ready" },
                            { "id": "mon.rat.cellar", "name": "Cellar rat", "family": "rat", "level": 1, "health": 40, "tell": "It squeaks and bares its teeth.", "status": "ready" },
                            { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "status": "draft" }
                          ]
                        }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase? Content { get; private set; }

                        void Awake()
                        {
                            ContentFile all = ReadGameContent();
                            List<string> problems = ContentCheck.Problems(all);
                            if (problems.Count > 0)
                            {
                                foreach (string problem in problems)
                                {
                                    Debug.LogError(problem);
                                }

                                Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                                return;
                            }

                            Content = new ContentDatabase(all);
                            Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                        }

                        private static ContentFile ReadGameContent()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            return all;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: mods",
                Prompt = """
                    Add mods. More set-up lines stand for a player's Mods folder under `Application.persistentDataPath`, writing three files there, in this jumbled order:

                    ```text
                    30-half-done.json: { "items": [ { "id": "item.bow.ash", "name": "Ash bow", "level": } ] }
                    10-sharper-steel.json: { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword", "slot": "weapon", "rarity": "uncommon", "level": 5, "status": "ready" }, { "id": "item.axe.hunter", "name": "Hunter's axe", "slot": "weapon", "rarity": "common", "level": 4, "status": "ready" } ] }
                    20-dire-wolves.json: { "monsters": [ { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "level": 7, "health": 110, "tell": "Its breath steams in the cold.", "drops": ["item.pelt.wolf"], "status": "ready" } ] }
                    ```

                    Give the loader a private static `ApplyMods(ContentFile all)`, called in Awake after ReadGameContent and before the check. It makes the Mods folder if it's missing, sorts the files' names with StringComparer.Ordinal, and applies each mod with ContentMods.Apply, logging every change as `name change.`; a mod that isn't valid JSON is left out with a warning. The dire wolf mod finishes the draft wolf, so it joins the game:

                    ```text
                    10-sharper-steel.json replaces item.sword.iron.
                    10-sharper-steel.json adds item.axe.hunter.
                    20-dire-wolves.json replaces mon.wolf.dire.
                    The mod 30-half-done.json isn't valid JSON, so it's left out.
                    Loaded 5 items and 4 monsters.
                    ```
                    """,
                StarterCode = """"
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string content = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(content);
                    File.WriteAllText(Path.Combine(content, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3, "status": "ready" },
                            { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4, "status": "ready" },
                            { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4, "status": "ready" },
                            { "id": "item.sword.iron", "name": "Iron sword", "slot": "weapon", "rarity": "common", "level": 5, "status": "ready" },
                            { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                            { "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }
                          ]
                        }
                        """);
                    File.WriteAllText(Path.Combine(content, "monsters.json"), """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"], "status": "ready" },
                            { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and paws the ground.", "drops": ["item.tusk.boar"], "status": "ready" },
                            { "id": "mon.rat.cellar", "name": "Cellar rat", "family": "rat", "level": 1, "health": 40, "tell": "It squeaks and bares its teeth.", "status": "ready" },
                            { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "status": "draft" }
                          ]
                        }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase? Content { get; private set; }

                        void Awake()
                        {
                            ContentFile all = ReadGameContent();
                            List<string> problems = ContentCheck.Problems(all);
                            if (problems.Count > 0)
                            {
                                foreach (string problem in problems)
                                {
                                    Debug.LogError(problem);
                                }

                                Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                                return;
                            }

                            Content = new ContentDatabase(all);
                            Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                        }

                        private static ContentFile ReadGameContent()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            return all;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }
                    }
                    """",
                ExpectedOutput = """
                    10-sharper-steel.json replaces item.sword.iron.
                    10-sharper-steel.json adds item.axe.hunter.
                    20-dire-wolves.json replaces mon.wolf.dire.
                    The mod 30-half-done.json isn't valid JSON, so it's left out.
                    Loaded 5 items and 4 monsters.
                    """,
                MustContain = ["Application.persistentDataPath", "private static void ApplyMods(ContentFile all)", "Array.Sort(modFiles, StringComparer.Ordinal);", "catch (ArgumentException)", "ContentMods.Apply(all, mod)"],
                MustNotContain = ["Debug.Log(\"10-", "Debug.LogWarning(\"The mod 30"],
                Hint = "ApplyMods is lesson 6.8.9's mod loop, moved into a method. Awake calls it on `all` before ContentCheck.Problems, so the mods are checked with everything else.",
                Solution = """"
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string content = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(content);
                    File.WriteAllText(Path.Combine(content, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3, "status": "ready" },
                            { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4, "status": "ready" },
                            { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4, "status": "ready" },
                            { "id": "item.sword.iron", "name": "Iron sword", "slot": "weapon", "rarity": "common", "level": 5, "status": "ready" },
                            { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                            { "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }
                          ]
                        }
                        """);
                    File.WriteAllText(Path.Combine(content, "monsters.json"), """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"], "status": "ready" },
                            { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and paws the ground.", "drops": ["item.tusk.boar"], "status": "ready" },
                            { "id": "mon.rat.cellar", "name": "Cellar rat", "family": "rat", "level": 1, "health": 40, "tell": "It squeaks and bares its teeth.", "status": "ready" },
                            { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "status": "draft" }
                          ]
                        }
                        """);
                    string mods = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "30-half-done.json"), """
                        { "items": [ { "id": "item.bow.ash", "name": "Ash bow", "level": } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "10-sharper-steel.json"), """
                        { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword", "slot": "weapon", "rarity": "uncommon", "level": 5, "status": "ready" }, { "id": "item.axe.hunter", "name": "Hunter's axe", "slot": "weapon", "rarity": "common", "level": 4, "status": "ready" } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "20-dire-wolves.json"), """
                        { "monsters": [ { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "level": 7, "health": 110, "tell": "Its breath steams in the cold.", "drops": ["item.pelt.wolf"], "status": "ready" } ] }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase? Content { get; private set; }

                        void Awake()
                        {
                            ContentFile all = ReadGameContent();
                            ApplyMods(all);
                            List<string> problems = ContentCheck.Problems(all);
                            if (problems.Count > 0)
                            {
                                foreach (string problem in problems)
                                {
                                    Debug.LogError(problem);
                                }

                                Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                                return;
                            }

                            Content = new ContentDatabase(all);
                            Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                        }

                        private static ContentFile ReadGameContent()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            return all;
                        }

                        private static void ApplyMods(ContentFile all)
                        {
                            string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                            Directory.CreateDirectory(modsFolder);
                            string[] modFiles = Directory.GetFiles(modsFolder, "*.json");
                            Array.Sort(modFiles, StringComparer.Ordinal);
                            foreach (string path in modFiles)
                            {
                                string modName = Path.GetFileName(path);
                                ContentFile mod;
                                try
                                {
                                    mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                }
                                catch (ArgumentException)
                                {
                                    Debug.LogWarning($"The mod {modName} isn't valid JSON, so it's left out.");
                                    continue;
                                }

                                foreach (string change in ContentMods.Apply(all, mod))
                                {
                                    Debug.Log($"{modName} {change}.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "6.8.10.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: the content report",
                Prompt = """
                    Finish with a report a designer can read. In the rules, give ContentDatabase two more methods, `ItemsInIdOrder()` and `MonstersInIdOrder()`, giving back its ready rows sorted by ID with StringComparer.Ordinal, since a Dictionary's order isn't promised. Add a static class `ContentReport` whose `Lines(ContentDatabase content)` gives back the report as a `List<string>`: `-- Armoury --`, then each item as `id: name (rarity slot), budget N`, with its budget from ItemBudget; then `-- Bestiary --`, and each monster as `id: name (family), level N, N health.` followed by `Drops: ` and its drops' names, or `Drops nothing.`

                    A `ContentReportLog` script, with a public `ContentLoader? Loader`, logs every line in its Start, or an error if it has no content to report. The set-up lines add it, on a game object called `Content Report`, linked to the loader. The finished pipeline logs:

                    ```text
                    10-sharper-steel.json replaces item.sword.iron.
                    10-sharper-steel.json adds item.axe.hunter.
                    20-dire-wolves.json replaces mon.wolf.dire.
                    The mod 30-half-done.json isn't valid JSON, so it's left out.
                    Loaded 5 items and 4 monsters.
                    -- Armoury --
                    item.axe.hunter: Hunter's axe (common weapon), budget 6
                    item.charm.fang: Fang charm (rare trinket), budget 4
                    item.pelt.wolf: Wolf pelt (common goods), budget 0
                    item.sword.iron: Keen iron sword (uncommon weapon), budget 10
                    item.tusk.boar: Boar tusk (common goods), budget 0
                    -- Bestiary --
                    mon.boar.tusked: Tusked boar (boar), level 4, 75 health. Drops: Boar tusk.
                    mon.rat.cellar: Cellar rat (rat), level 1, 40 health. Drops nothing.
                    mon.wolf.dire: Dire wolf (wolf), level 7, 110 health. Drops: Wolf pelt.
                    mon.wolf.grey: Grey wolf (wolf), level 3, 60 health. Drops: Wolf pelt, Fang charm.
                    ```
                    """,
                StarterCode = """"
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string content = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(content);
                    File.WriteAllText(Path.Combine(content, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3, "status": "ready" },
                            { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4, "status": "ready" },
                            { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4, "status": "ready" },
                            { "id": "item.sword.iron", "name": "Iron sword", "slot": "weapon", "rarity": "common", "level": 5, "status": "ready" },
                            { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                            { "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }
                          ]
                        }
                        """);
                    File.WriteAllText(Path.Combine(content, "monsters.json"), """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"], "status": "ready" },
                            { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and paws the ground.", "drops": ["item.tusk.boar"], "status": "ready" },
                            { "id": "mon.rat.cellar", "name": "Cellar rat", "family": "rat", "level": 1, "health": 40, "tell": "It squeaks and bares its teeth.", "status": "ready" },
                            { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "status": "draft" }
                          ]
                        }
                        """);
                    string mods = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "30-half-done.json"), """
                        { "items": [ { "id": "item.bow.ash", "name": "Ash bow", "level": } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "10-sharper-steel.json"), """
                        { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword", "slot": "weapon", "rarity": "uncommon", "level": 5, "status": "ready" }, { "id": "item.axe.hunter", "name": "Hunter's axe", "slot": "weapon", "rarity": "common", "level": 4, "status": "ready" } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "20-dire-wolves.json"), """
                        { "monsters": [ { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "level": 7, "health": 110, "tell": "Its breath steams in the cold.", "drops": ["item.pelt.wolf"], "status": "ready" } ] }
                        """);

                    new GameObject("Content Loader").AddComponent<ContentLoader>();
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase? Content { get; private set; }

                        void Awake()
                        {
                            ContentFile all = ReadGameContent();
                            ApplyMods(all);
                            List<string> problems = ContentCheck.Problems(all);
                            if (problems.Count > 0)
                            {
                                foreach (string problem in problems)
                                {
                                    Debug.LogError(problem);
                                }

                                Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                                return;
                            }

                            Content = new ContentDatabase(all);
                            Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                        }

                        private static ContentFile ReadGameContent()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            return all;
                        }

                        private static void ApplyMods(ContentFile all)
                        {
                            string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                            Directory.CreateDirectory(modsFolder);
                            string[] modFiles = Directory.GetFiles(modsFolder, "*.json");
                            Array.Sort(modFiles, StringComparer.Ordinal);
                            foreach (string path in modFiles)
                            {
                                string modName = Path.GetFileName(path);
                                ContentFile mod;
                                try
                                {
                                    mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                }
                                catch (ArgumentException)
                                {
                                    Debug.LogWarning($"The mod {modName} isn't valid JSON, so it's left out.");
                                    continue;
                                }

                                foreach (string change in ContentMods.Apply(all, mod))
                                {
                                    Debug.Log($"{modName} {change}.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }
                    }
                    """",
                ExpectedOutput = """
                    10-sharper-steel.json replaces item.sword.iron.
                    10-sharper-steel.json adds item.axe.hunter.
                    20-dire-wolves.json replaces mon.wolf.dire.
                    The mod 30-half-done.json isn't valid JSON, so it's left out.
                    Loaded 5 items and 4 monsters.
                    -- Armoury --
                    item.axe.hunter: Hunter's axe (common weapon), budget 6
                    item.charm.fang: Fang charm (rare trinket), budget 4
                    item.pelt.wolf: Wolf pelt (common goods), budget 0
                    item.sword.iron: Keen iron sword (uncommon weapon), budget 10
                    item.tusk.boar: Boar tusk (common goods), budget 0
                    -- Bestiary --
                    mon.boar.tusked: Tusked boar (boar), level 4, 75 health. Drops: Boar tusk.
                    mon.rat.cellar: Cellar rat (rat), level 1, 40 health. Drops nothing.
                    mon.wolf.dire: Dire wolf (wolf), level 7, 110 health. Drops: Wolf pelt.
                    mon.wolf.grey: Grey wolf (wolf), level 3, 60 health. Drops: Wolf pelt, Fang charm.
                    """,
                MustContain = ["public static class ContentReport", "ItemsInIdOrder()", "MonstersInIdOrder()", "StringComparer.Ordinal", "ItemBudget.For(item)", "content.DropsOf(monster)", "public class ContentReportLog : MonoBehaviour"],
                MustNotContain = ["Debug.Log(\"-- Armoury", "budget 10\"", "Drops: Wolf pelt, Fang"],
                Hint = "The report is a rule: it gives back strings and logs nothing, so a test could check it at the PC. Build the drops' names with `content.DropsOf(monster).Select(item => item.name).ToList()`, and choose the words with `drops.Count == 0`.",
                Solution = """"
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string content = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(content);
                    File.WriteAllText(Path.Combine(content, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3, "status": "ready" },
                            { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4, "status": "ready" },
                            { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4, "status": "ready" },
                            { "id": "item.sword.iron", "name": "Iron sword", "slot": "weapon", "rarity": "common", "level": 5, "status": "ready" },
                            { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                            { "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }
                          ]
                        }
                        """);
                    File.WriteAllText(Path.Combine(content, "monsters.json"), """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"], "status": "ready" },
                            { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and paws the ground.", "drops": ["item.tusk.boar"], "status": "ready" },
                            { "id": "mon.rat.cellar", "name": "Cellar rat", "family": "rat", "level": 1, "health": 40, "tell": "It squeaks and bares its teeth.", "status": "ready" },
                            { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "status": "draft" }
                          ]
                        }
                        """);
                    string mods = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "30-half-done.json"), """
                        { "items": [ { "id": "item.bow.ash", "name": "Ash bow", "level": } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "10-sharper-steel.json"), """
                        { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword", "slot": "weapon", "rarity": "uncommon", "level": 5, "status": "ready" }, { "id": "item.axe.hunter", "name": "Hunter's axe", "slot": "weapon", "rarity": "common", "level": 4, "status": "ready" } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "20-dire-wolves.json"), """
                        { "monsters": [ { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "level": 7, "health": 110, "tell": "Its breath steams in the cold.", "drops": ["item.pelt.wolf"], "status": "ready" } ] }
                        """);

                    ContentLoader loader = new GameObject("Content Loader").AddComponent<ContentLoader>();
                    new GameObject("Content Report").AddComponent<ContentReportLog>().Loader = loader;
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase? Content { get; private set; }

                        void Awake()
                        {
                            ContentFile all = ReadGameContent();
                            ApplyMods(all);
                            List<string> problems = ContentCheck.Problems(all);
                            if (problems.Count > 0)
                            {
                                foreach (string problem in problems)
                                {
                                    Debug.LogError(problem);
                                }

                                Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                                return;
                            }

                            Content = new ContentDatabase(all);
                            Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                        }

                        private static ContentFile ReadGameContent()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            return all;
                        }

                        private static void ApplyMods(ContentFile all)
                        {
                            string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                            Directory.CreateDirectory(modsFolder);
                            string[] modFiles = Directory.GetFiles(modsFolder, "*.json");
                            Array.Sort(modFiles, StringComparer.Ordinal);
                            foreach (string path in modFiles)
                            {
                                string modName = Path.GetFileName(path);
                                ContentFile mod;
                                try
                                {
                                    mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                }
                                catch (ArgumentException)
                                {
                                    Debug.LogWarning($"The mod {modName} isn't valid JSON, so it's left out.");
                                    continue;
                                }

                                foreach (string change in ContentMods.Apply(all, mod))
                                {
                                    Debug.Log($"{modName} {change}.");
                                }
                            }
                        }
                    }

                    public class ContentReportLog : MonoBehaviour
                    {
                        public ContentLoader? Loader;

                        void Start()
                        {
                            if (Loader == null || Loader.Content == null)
                            {
                                Debug.LogError($"{name} has no content to report. Link its loader, and fix any content problems.");
                                return;
                            }

                            foreach (string line in ContentReport.Lines(Loader.Content))
                            {
                                Debug.Log(line);
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }

                            public List<ItemRow> ItemsInIdOrder() => _items.Values.OrderBy(item => item.id, StringComparer.Ordinal).ToList();

                            public List<MonsterRow> MonstersInIdOrder() => _monsters.Values.OrderBy(monster => monster.id, StringComparer.Ordinal).ToList();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }

                        public static class ContentReport
                        {
                            public static List<string> Lines(ContentDatabase content)
                            {
                                List<string> lines = new List<string>();
                                lines.Add("-- Armoury --");
                                foreach (ItemRow item in content.ItemsInIdOrder())
                                {
                                    lines.Add($"{item.id}: {item.name} ({item.rarity} {item.slot}), budget {ItemBudget.For(item)}");
                                }

                                lines.Add("-- Bestiary --");
                                foreach (MonsterRow monster in content.MonstersInIdOrder())
                                {
                                    List<string> drops = content.DropsOf(monster).Select(item => item.name).ToList();
                                    string dropText = drops.Count == 0 ? "Drops nothing." : $"Drops: {string.Join(", ", drops)}.";
                                    lines.Add($"{monster.id}: {monster.name} ({monster.family}), level {monster.level}, {monster.health} health. {dropText}");
                                }

                                return lines;
                            }
                        }
                    }
                    """",
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "6.8.10.pc1",
                Title = "The pipeline's rules and tests in Emberfall",
                Steps = """
                    1. Close Practice. In File Explorer, open Practice's Assets/Scripts/Rules folder. Copy these nine files, without their .meta files, since Unity makes new ones: ItemRow.cs, MonsterRow.cs, ContentFile.cs, ContentStatus.cs, ContentIds.cs, ItemBudget.cs, ContentCheck.cs, ContentDatabase.cs and ContentMods.cs. Paste them into Emberfall's Assets/Scripts/Rules.
                    2. In the same way, copy ContentIdsTests.cs, ContentCheckTests.cs and ItemBudgetTests.cs from Practice's Assets/Scripts/Tests into Emberfall's Assets/Scripts/Tests.
                    3. Open Emberfall from Unity Hub. Replace everything in Assets/Scripts/Rules/ContentDatabase.cs with the first file below, which adds DropsOf and the two lists in ID order. Click Assets/Scripts/Rules, make a MonoBehaviour Script called ContentReport, and replace everything in it with the second file.
                    4. Click Assets/Scripts/Tests and make two C# Test Scripts, ContentDatabaseTests and ContentModsTests, with the third and fourth files: step 3's tests, one class in each file. Save everything, switch to Unity, and check the Console window has no red errors.
                    5. Open the Test Runner (Window > General > Test Runner) and click Run All in the EditMode tab.

                    ```
                    using System;
                    using System.Collections.Generic;
                    using System.Linq;

                    namespace Emberfall.Rules
                    {
                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }

                            public List<ItemRow> ItemsInIdOrder() => _items.Values.OrderBy(item => item.id, StringComparer.Ordinal).ToList();

                            public List<MonsterRow> MonstersInIdOrder() => _monsters.Values.OrderBy(monster => monster.id, StringComparer.Ordinal).ToList();
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using System.Linq;

                    namespace Emberfall.Rules
                    {
                        public static class ContentReport
                        {
                            public static List<string> Lines(ContentDatabase content)
                            {
                                List<string> lines = new List<string>();
                                lines.Add("-- Armoury --");
                                foreach (ItemRow item in content.ItemsInIdOrder())
                                {
                                    lines.Add($"{item.id}: {item.name} ({item.rarity} {item.slot}), budget {ItemBudget.For(item)}");
                                }

                                lines.Add("-- Bestiary --");
                                foreach (MonsterRow monster in content.MonstersInIdOrder())
                                {
                                    List<string> drops = content.DropsOf(monster).Select(item => item.name).ToList();
                                    string dropText = drops.Count == 0 ? "Drops nothing." : $"Drops: {string.Join(", ", drops)}.";
                                    lines.Add($"{monster.id}: {monster.name} ({monster.family}), level {monster.level}, {monster.health} health. {dropText}");
                                }

                                return lines;
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentDatabaseTests
                    {
                        private ContentDatabase _game;

                        [SetUp]
                        public void LoadTheGame()
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = "item.pelt.wolf", name = "Wolf pelt", status = ContentStatus.Ready });
                            content.items.Add(new ItemRow { id = "item.staff.ember", name = "Ember staff", status = ContentStatus.Draft });
                            MonsterRow wolf = new MonsterRow { id = "mon.wolf.grey", name = "Grey wolf", status = ContentStatus.Ready };
                            wolf.drops.Add("item.pelt.wolf");
                            content.monsters.Add(wolf);
                            _game = new ContentDatabase(content);
                        }

                        [Test]
                        public void Only_ready_rows_are_in_the_game()
                        {
                            Assert.That(_game.ItemCount, Is.EqualTo(1));
                        }

                        [Test]
                        public void Drops_are_followed_to_their_items()
                        {
                            List<ItemRow> drops = _game.DropsOf(_game.Monster("mon.wolf.grey"));

                            Assert.That(drops[0].name, Is.EqualTo("Wolf pelt"));
                        }

                        [Test]
                        public void An_id_not_in_the_game_throws()
                        {
                            Assert.Throws<KeyNotFoundException>(() => _game.Item("item.staff.ember"));
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ContentModsTests
                    {
                        [Test]
                        public void A_mod_replaces_a_row_with_its_id()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            List<string> changes = ContentMods.Apply(game, OneItem("item.sword.iron", "Keen iron sword"));

                            Assert.That(game.items[0].name, Is.EqualTo("Keen iron sword"));
                            Assert.That(changes[0], Is.EqualTo("replaces item.sword.iron"));
                        }

                        [Test]
                        public void A_mod_adds_a_row_with_a_new_id()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            ContentMods.Apply(game, OneItem("item.axe.hunter", "Hunter's axe"));

                            Assert.That(game.items.Count, Is.EqualTo(2));
                        }

                        [Test]
                        public void The_later_mod_wins()
                        {
                            ContentFile game = OneItem("item.sword.iron", "Iron sword");

                            ContentMods.Apply(game, OneItem("item.sword.iron", "Heavy iron sword"));
                            ContentMods.Apply(game, OneItem("item.sword.iron", "Light iron sword"));

                            Assert.That(game.items[0].name, Is.EqualTo("Light iron sword"));
                        }

                        private static ContentFile OneItem(string id, string name)
                        {
                            ContentFile content = new ContentFile();
                            content.items.Add(new ItemRow { id = id, name = name, status = ContentStatus.Ready });
                            return content;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists ContentIdsTests, ContentCheckTests, ItemBudgetTests, ContentDatabaseTests and ContentModsTests under Emberfall.Tests, beside Emberfall's earlier tests, and Run All gives every one a green tick. The rules Practice grew lesson by lesson are now Emberfall's, unchanged, because they never needed Unity.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'ContentIds' could not be found`, **CS0246**, or another of the nine: a file wasn't copied into Emberfall's Assets/Scripts/Rules. Copy it.
                    - `The namespace 'Emberfall.Rules' already contains a definition for 'ItemRow'`, **CS0101**, or for another of the nine: Emberfall already had a class with that name, or a file was pasted twice. Keep one copy.
                    - A copied test fails: Practice's file differs from its lesson. Compare it with the lesson's task, fix it in Emberfall, and run the tests again.
                    """,
            },
            new PcTask
            {
                Id = "6.8.10.pc2",
                Title = "Emberfall's content files",
                Steps = """
                    1. In Emberfall's Project window, right-click Assets, choose Create > Folder, and name it StreamingAssets, spelled exactly so. Right-click StreamingAssets, choose Create > Folder, and name it Content.
                    2. Right-click Content and choose Show in Explorer. In File Explorer, open Content and make two text files, items.json and monsters.json, with the two blocks below. Save both in Notepad, and switch back to Unity.

                    ```text
                    {
                      "items": [
                        { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3, "status": "ready" },
                        { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4, "status": "ready" },
                        { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4, "status": "ready" },
                        { "id": "item.sword.iron", "name": "Iron sword", "slot": "weapon", "rarity": "common", "level": 5, "status": "ready" },
                        { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                        { "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }
                      ]
                    }
                    ```

                    ```text
                    {
                      "monsters": [
                        { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"], "status": "ready" },
                        { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and paws the ground.", "drops": ["item.tusk.boar"], "status": "ready" },
                        { "id": "mon.rat.cellar", "name": "Cellar rat", "family": "rat", "level": 1, "health": 40, "tell": "It squeaks and bares its teeth.", "status": "ready" },
                        { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "status": "draft" }
                      ]
                    }
                    ```
                    """,
                Expected = """
                    The Project window shows Assets/StreamingAssets/Content holding items.json and monsters.json. Clicking one shows its text in the Inspector.
                    """,
                Troubleshooting = """
                    - A file shows as items.json.txt in File Explorer, with View > Show > File name extensions turned on: rename it, taking off the .txt.
                    - The folder is called Streaming Assets or streamingassets: Unity only copies a folder named StreamingAssets, exactly, at the top of Assets. Rename it.
                    """,
            },
            new PcTask
            {
                Id = "6.8.10.pc3",
                Title = "The Content Check scene, and a mod",
                Steps = """
                    1. Click Assets/Scripts/Game and make two MonoBehaviour Scripts, ContentLoader and ContentReportLog, with the first two files below. Save, switch to Unity, and check the Console window has no red errors.
                    2. In Assets/Scenes, make a new scene called Content Check, and open it. Choose GameObject > Create Empty, rename it Content Loader, and add the ContentLoader script. Make another, Content Report, with the ContentReportLog script, and drag Content Loader onto its Loader box. Save the scene.
                    3. Make sure Clear on Play is on. Press Play, read the Console window, and stop.
                    4. Find Emberfall's persistent data path as in lesson 6.8.9: `%userprofile%\AppData\LocalLow`, then Emberfall's Company Name, then its Product Name. Open the Mods folder the loader made there, make a text file called 20-dire-wolves.json with the third block, and save it.
                    5. Press Play again, read the Console window, and stop.

                    ```
                    using System;
                    using System.Collections.Generic;
                    using System.IO;
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase Content { get; private set; }

                        void Awake()
                        {
                            ContentFile all = ReadGameContent();
                            ApplyMods(all);
                            List<string> problems = ContentCheck.Problems(all);
                            if (problems.Count > 0)
                            {
                                foreach (string problem in problems)
                                {
                                    Debug.LogError(problem);
                                }

                                Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                                return;
                            }

                            Content = new ContentDatabase(all);
                            Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                        }

                        private static ContentFile ReadGameContent()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            return all;
                        }

                        private static void ApplyMods(ContentFile all)
                        {
                            string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                            Directory.CreateDirectory(modsFolder);
                            string[] modFiles = Directory.GetFiles(modsFolder, "*.json");
                            Array.Sort(modFiles, StringComparer.Ordinal);
                            foreach (string path in modFiles)
                            {
                                string modName = Path.GetFileName(path);
                                ContentFile mod;
                                try
                                {
                                    mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                }
                                catch (ArgumentException)
                                {
                                    Debug.LogWarning($"The mod {modName} isn't valid JSON, so it's left out.");
                                    continue;
                                }

                                foreach (string change in ContentMods.Apply(all, mod))
                                {
                                    Debug.Log($"{modName} {change}.");
                                }
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class ContentReportLog : MonoBehaviour
                    {
                        [SerializeField] private ContentLoader _loader;

                        void Start()
                        {
                            if (_loader == null || _loader.Content == null)
                            {
                                Debug.LogError($"{name} has no content to report. Link its loader, and fix any content problems.");
                                return;
                            }

                            foreach (string line in ContentReport.Lines(_loader.Content))
                            {
                                Debug.Log(line);
                            }
                        }
                    }
                    ```

                    ```text
                    { "monsters": [ { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "level": 7, "health": 110, "tell": "Its breath steams in the cold.", "drops": ["item.pelt.wolf"], "status": "ready" } ] }
                    ```
                    """,
                Expected = """
                    The first Play logs `Loaded 4 items and 3 monsters.`, then the report:

                    ```text
                    -- Armoury --
                    item.charm.fang: Fang charm (rare trinket), budget 4
                    item.pelt.wolf: Wolf pelt (common goods), budget 0
                    item.sword.iron: Iron sword (common weapon), budget 8
                    item.tusk.boar: Boar tusk (common goods), budget 0
                    -- Bestiary --
                    mon.boar.tusked: Tusked boar (boar), level 4, 75 health. Drops: Boar tusk.
                    mon.rat.cellar: Cellar rat (rat), level 1, 40 health. Drops nothing.
                    mon.wolf.grey: Grey wolf (wolf), level 3, 60 health. Drops: Wolf pelt, Fang charm.
                    ```

                    The draft staff and dire wolf, and the cut ring, are in the files but not in the game. With the mod, the Console window starts with `20-dire-wolves.json replaces mon.wolf.dire.`, says `Loaded 4 items and 4 monsters.`, and the bestiary gains `mon.wolf.dire: Dire wolf (wolf), level 7, 110 health. Drops: Wolf pelt.` between the rat and the grey wolf. The mod lives in your user folder, not in the project, so it never goes into Git.
                    """,
                Troubleshooting = """
                    - Red lines naming rows, then `content problems`: a row in the files has a mistake. Each line says which row and what's wrong: fix it in Notepad and press Play again. The report's red `Content Report has no content to report.` follows, because nothing was loaded.
                    - The red `Content Report has no content to report. Link its loader, and fix any content problems.` on its own: the Loader box is empty. Drag Content Loader onto it in Edit mode, and save.
                    - No mod line: the file isn't in Emberfall's Mods folder, Practice's perhaps, or it's really 20-dire-wolves.json.txt.
                    """,
            },
            new PcTask
            {
                Id = "6.8.10.pc4",
                Title = "Every test, then commit and push",
                Steps = """
                    1. In the Test Runner, click Run All in the EditMode tab, then in the PlayMode tab. Every tick must be green.
                    2. Close Unity. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    3. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add the content pipeline: items and monsters from JSON, checked, with statuses and mods"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    Both tabs are all green. The first git status lists, as untracked, the eleven rules files in Assets/Scripts/Rules, the five test files in Assets/Scripts/Tests, ContentLoader.cs and ContentReportLog.cs in Assets/Scripts/Game, Assets/StreamingAssets with its two JSON files, and Assets/Scenes/Content Check.unity, each with its .meta file. The second lists them all under Changes to be committed. git push ends with `main -> main`, and git log --oneline shows the new commit at the top. The dire wolf mod isn't there: it's a player's file, not the game's.
                    """,
                Troubleshooting = """
                    - A test fails in step 1: don't commit. Read the failure, fix the rule or the test, whichever is wrong, and run everything again.
                    - A file is listed without its .meta file: Unity hadn't finished saving. Open Emberfall, choose File > Save Project, close it, and add again.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.8.10.d1",
                Prompt = """
                    The log says the mods were applied, but the game doesn't have them: the report starts like this, with the old sword, no axe, and no dire wolf further down.

                    ```text
                    10-sharper-steel.json replaces item.sword.iron.
                    10-sharper-steel.json adds item.axe.hunter.
                    20-dire-wolves.json replaces mon.wolf.dire.
                    The mod 30-half-done.json isn't valid JSON, so it's left out.
                    Loaded 4 items and 3 monsters.
                    -- Armoury --
                    item.charm.fang: Fang charm (rare trinket), budget 4
                    item.pelt.wolf: Wolf pelt (common goods), budget 0
                    item.sword.iron: Iron sword (common weapon), budget 8
                    item.tusk.boar: Boar tusk (common goods), budget 0
                    ```

                    Nothing throws, and every rule's test passes: the mistake is in the loader. Fix it so the pipeline logs:

                    ```text
                    10-sharper-steel.json replaces item.sword.iron.
                    10-sharper-steel.json adds item.axe.hunter.
                    20-dire-wolves.json replaces mon.wolf.dire.
                    The mod 30-half-done.json isn't valid JSON, so it's left out.
                    Loaded 5 items and 4 monsters.
                    -- Armoury --
                    item.axe.hunter: Hunter's axe (common weapon), budget 6
                    item.charm.fang: Fang charm (rare trinket), budget 4
                    item.pelt.wolf: Wolf pelt (common goods), budget 0
                    item.sword.iron: Keen iron sword (uncommon weapon), budget 10
                    item.tusk.boar: Boar tusk (common goods), budget 0
                    -- Bestiary --
                    mon.boar.tusked: Tusked boar (boar), level 4, 75 health. Drops: Boar tusk.
                    mon.rat.cellar: Cellar rat (rat), level 1, 40 health. Drops nothing.
                    mon.wolf.dire: Dire wolf (wolf), level 7, 110 health. Drops: Wolf pelt.
                    mon.wolf.grey: Grey wolf (wolf), level 3, 60 health. Drops: Wolf pelt, Fang charm.
                    ```
                    """,
                BrokenCode = """"
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string content = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(content);
                    File.WriteAllText(Path.Combine(content, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3, "status": "ready" },
                            { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4, "status": "ready" },
                            { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4, "status": "ready" },
                            { "id": "item.sword.iron", "name": "Iron sword", "slot": "weapon", "rarity": "common", "level": 5, "status": "ready" },
                            { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                            { "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }
                          ]
                        }
                        """);
                    File.WriteAllText(Path.Combine(content, "monsters.json"), """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"], "status": "ready" },
                            { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and paws the ground.", "drops": ["item.tusk.boar"], "status": "ready" },
                            { "id": "mon.rat.cellar", "name": "Cellar rat", "family": "rat", "level": 1, "health": 40, "tell": "It squeaks and bares its teeth.", "status": "ready" },
                            { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "status": "draft" }
                          ]
                        }
                        """);
                    string mods = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "30-half-done.json"), """
                        { "items": [ { "id": "item.bow.ash", "name": "Ash bow", "level": } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "10-sharper-steel.json"), """
                        { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword", "slot": "weapon", "rarity": "uncommon", "level": 5, "status": "ready" }, { "id": "item.axe.hunter", "name": "Hunter's axe", "slot": "weapon", "rarity": "common", "level": 4, "status": "ready" } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "20-dire-wolves.json"), """
                        { "monsters": [ { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "level": 7, "health": 110, "tell": "Its breath steams in the cold.", "drops": ["item.pelt.wolf"], "status": "ready" } ] }
                        """);

                    ContentLoader loader = new GameObject("Content Loader").AddComponent<ContentLoader>();
                    new GameObject("Content Report").AddComponent<ContentReportLog>().Loader = loader;
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase? Content { get; private set; }

                        void Awake()
                        {
                            ContentFile all = ReadGameContent();
                            Content = new ContentDatabase(all);
                            ApplyMods(all);
                            List<string> problems = ContentCheck.Problems(all);
                            if (problems.Count > 0)
                            {
                                foreach (string problem in problems)
                                {
                                    Debug.LogError(problem);
                                }

                                Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                                return;
                            }

                            Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                        }

                        private static ContentFile ReadGameContent()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            return all;
                        }

                        private static void ApplyMods(ContentFile all)
                        {
                            string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                            Directory.CreateDirectory(modsFolder);
                            string[] modFiles = Directory.GetFiles(modsFolder, "*.json");
                            Array.Sort(modFiles, StringComparer.Ordinal);
                            foreach (string path in modFiles)
                            {
                                string modName = Path.GetFileName(path);
                                ContentFile mod;
                                try
                                {
                                    mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                }
                                catch (ArgumentException)
                                {
                                    Debug.LogWarning($"The mod {modName} isn't valid JSON, so it's left out.");
                                    continue;
                                }

                                foreach (string change in ContentMods.Apply(all, mod))
                                {
                                    Debug.Log($"{modName} {change}.");
                                }
                            }
                        }
                    }

                    public class ContentReportLog : MonoBehaviour
                    {
                        public ContentLoader? Loader;

                        void Start()
                        {
                            if (Loader == null || Loader.Content == null)
                            {
                                Debug.LogError($"{name} has no content to report. Link its loader, and fix any content problems.");
                                return;
                            }

                            foreach (string line in ContentReport.Lines(Loader.Content))
                            {
                                Debug.Log(line);
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }

                            public List<ItemRow> ItemsInIdOrder() => _items.Values.OrderBy(item => item.id, StringComparer.Ordinal).ToList();

                            public List<MonsterRow> MonstersInIdOrder() => _monsters.Values.OrderBy(monster => monster.id, StringComparer.Ordinal).ToList();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }

                        public static class ContentReport
                        {
                            public static List<string> Lines(ContentDatabase content)
                            {
                                List<string> lines = new List<string>();
                                lines.Add("-- Armoury --");
                                foreach (ItemRow item in content.ItemsInIdOrder())
                                {
                                    lines.Add($"{item.id}: {item.name} ({item.rarity} {item.slot}), budget {ItemBudget.For(item)}");
                                }

                                lines.Add("-- Bestiary --");
                                foreach (MonsterRow monster in content.MonstersInIdOrder())
                                {
                                    List<string> drops = content.DropsOf(monster).Select(item => item.name).ToList();
                                    string dropText = drops.Count == 0 ? "Drops nothing." : $"Drops: {string.Join(", ", drops)}.";
                                    lines.Add($"{monster.id}: {monster.name} ({monster.family}), level {monster.level}, {monster.health} health. {dropText}");
                                }

                                return lines;
                            }
                        }
                    }
                    """",
                ExpectedOutput = """
                    10-sharper-steel.json replaces item.sword.iron.
                    10-sharper-steel.json adds item.axe.hunter.
                    20-dire-wolves.json replaces mon.wolf.dire.
                    The mod 30-half-done.json isn't valid JSON, so it's left out.
                    Loaded 5 items and 4 monsters.
                    -- Armoury --
                    item.axe.hunter: Hunter's axe (common weapon), budget 6
                    item.charm.fang: Fang charm (rare trinket), budget 4
                    item.pelt.wolf: Wolf pelt (common goods), budget 0
                    item.sword.iron: Keen iron sword (uncommon weapon), budget 10
                    item.tusk.boar: Boar tusk (common goods), budget 0
                    -- Bestiary --
                    mon.boar.tusked: Tusked boar (boar), level 4, 75 health. Drops: Boar tusk.
                    mon.rat.cellar: Cellar rat (rat), level 1, 40 health. Drops nothing.
                    mon.wolf.dire: Dire wolf (wolf), level 7, 110 health. Drops: Wolf pelt.
                    mon.wolf.grey: Grey wolf (wolf), level 3, 60 health. Drops: Wolf pelt, Fang charm.
                    """,
                Hint = "The database copies the rows it's given into its lookups as it's made. Everything that changes the content has to happen before that: read, apply the mods, check, and only then build.",
                Solution = """"
                    // Emberfall: the content pipeline
                    using Emberfall.Rules;
                    using Sharpen.Engine;

                    string content = Path.Combine(Application.streamingAssetsPath, "Content");
                    Directory.CreateDirectory(content);
                    File.WriteAllText(Path.Combine(content, "items.json"), """
                        {
                          "items": [
                            { "id": "item.pelt.wolf", "name": "Wolf pelt", "slot": "goods", "rarity": "common", "level": 3, "status": "ready" },
                            { "id": "item.charm.fang", "name": "Fang charm", "slot": "trinket", "rarity": "rare", "level": 4, "status": "ready" },
                            { "id": "item.tusk.boar", "name": "Boar tusk", "slot": "goods", "rarity": "common", "level": 4, "status": "ready" },
                            { "id": "item.sword.iron", "name": "Iron sword", "slot": "weapon", "rarity": "common", "level": 5, "status": "ready" },
                            { "id": "item.staff.ember", "name": "Ember staff", "status": "draft" },
                            { "id": "item.ring.ember", "name": "Ember ring", "slot": "jewellery", "rarity": "rare", "level": 6, "status": "cut" }
                          ]
                        }
                        """);
                    File.WriteAllText(Path.Combine(content, "monsters.json"), """
                        {
                          "monsters": [
                            { "id": "mon.wolf.grey", "name": "Grey wolf", "family": "wolf", "level": 3, "health": 60, "tell": "It circles, growling.", "drops": ["item.pelt.wolf", "item.charm.fang"], "status": "ready" },
                            { "id": "mon.boar.tusked", "name": "Tusked boar", "family": "boar", "level": 4, "health": 75, "tell": "It lowers its tusks and paws the ground.", "drops": ["item.tusk.boar"], "status": "ready" },
                            { "id": "mon.rat.cellar", "name": "Cellar rat", "family": "rat", "level": 1, "health": 40, "tell": "It squeaks and bares its teeth.", "status": "ready" },
                            { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "status": "draft" }
                          ]
                        }
                        """);
                    string mods = Path.Combine(Application.persistentDataPath, "Mods");
                    Directory.CreateDirectory(mods);
                    File.WriteAllText(Path.Combine(mods, "30-half-done.json"), """
                        { "items": [ { "id": "item.bow.ash", "name": "Ash bow", "level": } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "10-sharper-steel.json"), """
                        { "items": [ { "id": "item.sword.iron", "name": "Keen iron sword", "slot": "weapon", "rarity": "uncommon", "level": 5, "status": "ready" }, { "id": "item.axe.hunter", "name": "Hunter's axe", "slot": "weapon", "rarity": "common", "level": 4, "status": "ready" } ] }
                        """);
                    File.WriteAllText(Path.Combine(mods, "20-dire-wolves.json"), """
                        { "monsters": [ { "id": "mon.wolf.dire", "name": "Dire wolf", "family": "wolf", "level": 7, "health": 110, "tell": "Its breath steams in the cold.", "drops": ["item.pelt.wolf"], "status": "ready" } ] }
                        """);

                    ContentLoader loader = new GameObject("Content Loader").AddComponent<ContentLoader>();
                    new GameObject("Content Report").AddComponent<ContentReportLog>().Loader = loader;
                    Application.Run();

                    public class ContentLoader : MonoBehaviour
                    {
                        public ContentDatabase? Content { get; private set; }

                        void Awake()
                        {
                            ContentFile all = ReadGameContent();
                            ApplyMods(all);
                            List<string> problems = ContentCheck.Problems(all);
                            if (problems.Count > 0)
                            {
                                foreach (string problem in problems)
                                {
                                    Debug.LogError(problem);
                                }

                                Debug.LogError($"{problems.Count} content problems. Fix them, and the game will load.");
                                return;
                            }

                            Content = new ContentDatabase(all);
                            Debug.Log($"Loaded {Content.ItemCount} items and {Content.MonsterCount} monsters.");
                        }

                        private static ContentFile ReadGameContent()
                        {
                            ContentFile all = new ContentFile();
                            foreach (string fileName in new[] { "items.json", "monsters.json" })
                            {
                                string path = Path.Combine(Application.streamingAssetsPath, "Content", fileName);
                                if (!File.Exists(path))
                                {
                                    Debug.LogError($"There's no content file called {fileName}.");
                                    continue;
                                }

                                ContentFile file = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                all.items.AddRange(file.items);
                                all.monsters.AddRange(file.monsters);
                            }

                            return all;
                        }

                        private static void ApplyMods(ContentFile all)
                        {
                            string modsFolder = Path.Combine(Application.persistentDataPath, "Mods");
                            Directory.CreateDirectory(modsFolder);
                            string[] modFiles = Directory.GetFiles(modsFolder, "*.json");
                            Array.Sort(modFiles, StringComparer.Ordinal);
                            foreach (string path in modFiles)
                            {
                                string modName = Path.GetFileName(path);
                                ContentFile mod;
                                try
                                {
                                    mod = JsonUtility.FromJson<ContentFile>(File.ReadAllText(path));
                                }
                                catch (ArgumentException)
                                {
                                    Debug.LogWarning($"The mod {modName} isn't valid JSON, so it's left out.");
                                    continue;
                                }

                                foreach (string change in ContentMods.Apply(all, mod))
                                {
                                    Debug.Log($"{modName} {change}.");
                                }
                            }
                        }
                    }

                    public class ContentReportLog : MonoBehaviour
                    {
                        public ContentLoader? Loader;

                        void Start()
                        {
                            if (Loader == null || Loader.Content == null)
                            {
                                Debug.LogError($"{name} has no content to report. Link its loader, and fix any content problems.");
                                return;
                            }

                            foreach (string line in ContentReport.Lines(Loader.Content))
                            {
                                Debug.Log(line);
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        [Serializable]
                        public class ItemRow
                        {
                            public string id = "";
                            public string name = "";
                            public string slot = "";
                            public string rarity = "";
                            public int level;
                            public string status = "";
                        }

                        [Serializable]
                        public class MonsterRow
                        {
                            public string id = "";
                            public string name = "";
                            public string family = "";
                            public int level;
                            public int health;
                            public string tell = "";
                            public List<string> drops = new List<string>();
                            public string status = "";
                        }

                        [Serializable]
                        public class ContentFile
                        {
                            public List<ItemRow> items = new List<ItemRow>();
                            public List<MonsterRow> monsters = new List<MonsterRow>();
                        }

                        public static class ContentStatus
                        {
                            public const string Draft = "draft";
                            public const string Ready = "ready";
                            public const string Cut = "cut";

                            public static bool IsKnown(string status) => status == Draft || status == Ready || status == Cut;
                        }

                        public static class ContentIds
                        {
                            public static string Problem(string id, string kind)
                            {
                                if (id == "")
                                {
                                    return "has no ID";
                                }

                                foreach (char c in id)
                                {
                                    bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '.';
                                    if (!allowed)
                                    {
                                        return $"has '{c}' in it";
                                    }
                                }

                                string[] parts = id.Split('.');
                                if (parts[0] != kind)
                                {
                                    return $"should start with {kind}";
                                }

                                if (parts.Length < 3)
                                {
                                    return $"needs at least two parts after {kind}";
                                }

                                foreach (string part in parts)
                                {
                                    if (part == "")
                                    {
                                        return "has an empty part";
                                    }
                                }

                                return "";
                            }
                        }

                        public static class ItemBudget
                        {
                            private static readonly Dictionary<string, decimal> RarityMultipliers = new Dictionary<string, decimal>
                            {
                                ["common"] = 1.0m,
                                ["uncommon"] = 1.35m,
                                ["rare"] = 1.8m,
                                ["epic"] = 2.4m,
                                ["legendary"] = 3.2m,
                            };

                            private static readonly Dictionary<string, decimal> SlotWeights = new Dictionary<string, decimal>
                            {
                                ["weapon"] = 1.6m,
                                ["chest"] = 1.2m,
                                ["head"] = 1.0m,
                                ["legs"] = 1.0m,
                                ["shoulders"] = 0.8m,
                                ["hands"] = 0.8m,
                                ["waist"] = 0.8m,
                                ["feet"] = 0.8m,
                                ["jewellery"] = 0.6m,
                                ["trinket"] = 0.6m,
                                ["goods"] = 0m,
                            };

                            public static bool IsRarity(string rarity) => RarityMultipliers.ContainsKey(rarity);

                            public static bool IsSlot(string slot) => SlotWeights.ContainsKey(slot);

                            public static int For(ItemRow item) => (int)(item.level * RarityMultipliers[item.rarity] * SlotWeights[item.slot]);
                        }

                        public static class ContentCheck
                        {
                            public static List<string> Problems(ContentFile content)
                            {
                                List<string> problems = new List<string>();
                                Dictionary<string, string> itemStatuses = new Dictionary<string, string>();
                                foreach (ItemRow item in content.items)
                                {
                                    CheckIdAndStatus("item", item.id, item.name, item.status, itemStatuses, problems);
                                    if (item.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(item.id, item.name, item.level, problems);
                                    if (!ItemBudget.IsRarity(item.rarity))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: rarity \"{item.rarity}\" isn't a known rarity.");
                                    }

                                    if (!ItemBudget.IsSlot(item.slot))
                                    {
                                        problems.Add($"{Label(item.id, item.name)}: slot \"{item.slot}\" isn't a known slot.");
                                    }
                                }

                                Dictionary<string, string> monsterStatuses = new Dictionary<string, string>();
                                foreach (MonsterRow monster in content.monsters)
                                {
                                    CheckIdAndStatus("mon", monster.id, monster.name, monster.status, monsterStatuses, problems);
                                    if (monster.status != ContentStatus.Ready)
                                    {
                                        continue;
                                    }

                                    CheckNameAndLevel(monster.id, monster.name, monster.level, problems);
                                    if (monster.health <= 0)
                                    {
                                        problems.Add($"{Label(monster.id, monster.name)}: health {monster.health} isn't above 0.");
                                    }

                                    foreach (string drop in monster.drops)
                                    {
                                        if (!itemStatuses.TryGetValue(drop, out string status))
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't an item.");
                                        }
                                        else if (status != ContentStatus.Ready)
                                        {
                                            problems.Add($"{Label(monster.id, monster.name)}: drops {drop}, which isn't ready ({status}).");
                                        }
                                    }
                                }

                                return problems;
                            }

                            private static void CheckIdAndStatus(string kind, string id, string name, string status, Dictionary<string, string> statuses, List<string> problems)
                            {
                                string label = Label(id, name);
                                string idProblem = ContentIds.Problem(id, kind);
                                if (idProblem != "")
                                {
                                    problems.Add($"{label}: {idProblem}.");
                                }

                                if (id != "" && statuses.ContainsKey(id))
                                {
                                    problems.Add($"{label}: is used twice.");
                                }
                                else if (id != "")
                                {
                                    statuses[id] = status;
                                }

                                if (!ContentStatus.IsKnown(status))
                                {
                                    problems.Add($"{label}: status \"{status}\" isn't {ContentStatus.Draft}, {ContentStatus.Ready} or {ContentStatus.Cut}.");
                                }
                            }

                            private static void CheckNameAndLevel(string id, string name, int level, List<string> problems)
                            {
                                string label = Label(id, name);
                                if (name == "")
                                {
                                    problems.Add($"{label}: has no name.");
                                }

                                if (level < 1 || level > 60)
                                {
                                    problems.Add($"{label}: level {level} isn't 1 to 60.");
                                }
                            }

                            private static string Label(string id, string name) => id != "" ? id : $"\"{name}\"";
                        }

                        public class ContentDatabase
                        {
                            private readonly Dictionary<string, ItemRow> _items = new Dictionary<string, ItemRow>();
                            private readonly Dictionary<string, MonsterRow> _monsters = new Dictionary<string, MonsterRow>();

                            public ContentDatabase(ContentFile content)
                            {
                                foreach (ItemRow item in content.items)
                                {
                                    if (item.status == ContentStatus.Ready)
                                    {
                                        _items[item.id] = item;
                                    }
                                }

                                foreach (MonsterRow monster in content.monsters)
                                {
                                    if (monster.status == ContentStatus.Ready)
                                    {
                                        _monsters[monster.id] = monster;
                                    }
                                }
                            }

                            public int ItemCount => _items.Count;

                            public int MonsterCount => _monsters.Count;

                            public ItemRow Item(string id) =>
                                _items.TryGetValue(id, out ItemRow item) ? item : throw new KeyNotFoundException($"There's no item {id}.");

                            public MonsterRow Monster(string id) =>
                                _monsters.TryGetValue(id, out MonsterRow monster) ? monster : throw new KeyNotFoundException($"There's no monster {id}.");

                            public List<ItemRow> DropsOf(MonsterRow monster)
                            {
                                List<ItemRow> drops = new List<ItemRow>();
                                foreach (string id in monster.drops)
                                {
                                    drops.Add(Item(id));
                                }

                                return drops;
                            }

                            public List<ItemRow> ItemsInIdOrder() => _items.Values.OrderBy(item => item.id, StringComparer.Ordinal).ToList();

                            public List<MonsterRow> MonstersInIdOrder() => _monsters.Values.OrderBy(monster => monster.id, StringComparer.Ordinal).ToList();
                        }

                        public static class ContentMods
                        {
                            public static List<string> Apply(ContentFile game, ContentFile mod)
                            {
                                List<string> changes = new List<string>();
                                Merge(game.items, mod.items, item => item.id, changes);
                                Merge(game.monsters, mod.monsters, monster => monster.id, changes);
                                return changes;
                            }

                            private static void Merge<T>(List<T> rows, List<T> modRows, Func<T, string> idOf, List<string> changes)
                            {
                                foreach (T modRow in modRows)
                                {
                                    string id = idOf(modRow);
                                    int index = rows.FindIndex(row => idOf(row) == id);
                                    if (index >= 0)
                                    {
                                        rows[index] = modRow;
                                        changes.Add($"replaces {id}");
                                    }
                                    else
                                    {
                                        rows.Add(modRow);
                                        changes.Add($"adds {id}");
                                    }
                                }
                            }
                        }

                        public static class ContentReport
                        {
                            public static List<string> Lines(ContentDatabase content)
                            {
                                List<string> lines = new List<string>();
                                lines.Add("-- Armoury --");
                                foreach (ItemRow item in content.ItemsInIdOrder())
                                {
                                    lines.Add($"{item.id}: {item.name} ({item.rarity} {item.slot}), budget {ItemBudget.For(item)}");
                                }

                                lines.Add("-- Bestiary --");
                                foreach (MonsterRow monster in content.MonstersInIdOrder())
                                {
                                    List<string> drops = content.DropsOf(monster).Select(item => item.name).ToList();
                                    string dropText = drops.Count == 0 ? "Drops nothing." : $"Drops: {string.Join(", ", drops)}.";
                                    lines.Add($"{monster.id}: {monster.name} ({monster.family}), level {monster.level}, {monster.health} health. {dropText}");
                                }

                                return lines;
                            }
                        }
                    }
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In what order does Emberfall's loader run its stages?",
                null,
                ["Read the game's files, apply the mods, check everything, then build the lookups", "Read, build the lookups, apply the mods, then check", "Apply the mods, read the game's files, then check", "Check each file as it's read, then apply the mods"],
                0,
                "Mods change the content, so they come before the check; the lookups copy the rows, so they come last."),
            new QuizQuestion(
                "Why do the project's first three steps have no Unity in them?",
                null,
                ["They're the rules: plain C#, tested on the phone and used in Unity unchanged", "Unity can't read JSON", "The phone can't run Unity code", "Tests can only be written for plain programs"],
                0,
                "The rules never needed Unity, which is why Practice's files could be copied into Emberfall as they were."),
            new QuizQuestion(
                "Why does the report use ItemsInIdOrder rather than the Dictionary's own order?",
                null,
                ["A Dictionary's order isn't promised, and a report should read the same every time", "Dictionaries can't be looped over", "ItemBudget needs the items sorted", "It's faster"],
                0,
                "Sorting by ID with StringComparer.Ordinal gives one order on every computer."),
            new QuizQuestion(
                "Which of these goes into Emberfall's Git repository?",
                null,
                ["The content files in Assets/StreamingAssets/Content", "A player's mods in the persistent data path", "Both", "Neither: JSON files are never committed"],
                0,
                "The game's own content is part of the project. Mods are a player's files, in their own user folder."),
        ],
        RecapCards =
        [
            new RecapCard("6.8.10.c1", "What are the stages of Emberfall's content pipeline?", "Read the game's files from StreamingAssets, apply the mods from the persistent data path in name order, check everything, then build lookups of the ready rows."),
            new RecapCard("6.8.10.c2", "Why does the pipeline build its lookups last?", "The lookups copy the rows they're given. Anything that changes the content, mods above all, must happen first, and the check must pass."),
            new RecapCard("6.8.10.c3", "Which parts of the pipeline are rules, and which are scripts?", "Templates, IDs, statuses, budgets, checks, the database, mods and the report are rules, tested. The scripts only read files, catch what JsonUtility throws, and log."),
        ],
    };
}
