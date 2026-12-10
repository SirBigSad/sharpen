namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.5, The Inspector and serialization: how a script's values get into Unity's Inspector and are saved with the
/// scene, for someone who has finished Parts 1 to 4 and units 5.1 to 5.4. Public fields as serialized fields, with labels
/// and a value of their own on every game object; [SerializeField] on private fields, with a read-only property for other
/// scripts; what Unity can save ([System.Serializable] classes and structs, enums, arrays and lists) and what it can't
/// (properties, static, const and readonly fields, interfaces, abstract classes, dictionaries in Unity 6, with
/// [SerializeReference] in words only); [field: SerializeField] on auto-properties, with field: as an attribute target;
/// Header, Tooltip, Range, Space, TextArea and HideInInspector, which change only how a field looks, with Mathf.Clamp for
/// limits the code must keep; reference fields, linked by dragging; OnValidate, which only the Editor calls, so lesson
/// 5.5.7 is practised at the PC and its examples call the same checking method themselves; and the pitfalls: the saved
/// scene's value beats the code's, renaming loses a value without [FormerlySerializedAs] (Unity only, so PC tasks only),
/// code that overwrites the Inspector, and public fields anyone can change. It ends with Emberfall's hero as a script with
/// a stat block, Inspector attributes and a linked weapon, set up in the Inspector and committed to Git.
///
/// Sharpen has no Inspector: its Hierarchy view shows each component's serialized fields, and the lessons send learners
/// there, while checks see only what scripts log. On the phone, values the Editor would set are set by the set-up lines
/// before Application.Run, which run after AddComponent's Awake, so scripts read them in Start; those lines are ordinary
/// code, so a field they set is public, and a private serialized field keeps the value in its code, which is the value the
/// Inspector starts with. Instantiate waits for lesson 5.6.2. Programs that log from more than one script have a
/// cause-and-effect order or say that Unity promises none. Unity code in PC tasks keeps to C# 9, without nullable
/// annotations, and writes [System.Serializable], as Unity scripts have no using System.
/// </summary>
internal static class Unit_5_5
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        FieldsTheInspectorShows(),
        SerializeFieldOnPrivateFields(),
        WhatUnityCanSave(),
        PropertiesAndFieldSerializeField(),
        HeaderTooltipRangeAndSpace(),
        LinkingObjectsInTheInspector(),
        OnValidateCheckingValuesInTheEditor(),
        InspectorPitfalls(),
        ProjectTheHeroSetUpInTheInspector(),
    ];

    private static LessonContent FieldsTheInspectorShows() => new()
    {
        LessonId = "5.5.1",
        Concept = """
            Since unit 5.3, your set-up lines have handed scripts their values through properties, such as `item.Gold = 5;`. In Unity, Emberfall's cellar couldn't be given its values that way, so CellarBuilder had to make everything in code. Unity has a better way: you type a script's values into the Inspector, and every game object keeps its own. This unit is how.

            A **serialized field** is a field Unity saves with the scene and shows in the Inspector, such as a public field of a script. Serialized means written out as data, as in **serialization** (lesson 4.8.1): when you save the scene, each serialized field's value is written into the scene's file, and when the scene loads, it's read back in.

            **Why you'd want it.** One Beast script can make a grey wolf with 40 health and a cave bear with 90, with no change to the code: each game object holds its own values, set in the Inspector. And you can try a new number without opening your code editor at all.

            Think of a printed character sheet. Every player gets the same sheet, with the same boxes: Name, Health, Class. What each player writes in the boxes is their own. The script is the printed sheet, each game object has its own copy, and the Inspector is the pen.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Beast wolf = new GameObject("Grey Wolf").AddComponent<Beast>();
            wolf.MaxHealth = 40;
            Application.Run();

            public class Beast : MonoBehaviour
            {
                public int MaxHealth = 30;
                public string Sound = "snarls";

                void Start()
                {
                    Debug.Log($"The {name} {Sound}. Health: {MaxHealth}");
                }
            }
            ```

            ```text
            The Grey Wolf snarls. Health: 40
            ```

            **Piece by piece:**

            - `public int MaxHealth = 30;` is a public **field** (lesson 2.1.4) with an initial value. Because it's public, Unity serializes it, and the Inspector shows it as a box labelled Max Health, holding 30 until you change it.
            - `public string Sound = "snarls";` is another. The Inspector shows it as a text box labelled Sound.
            - `wolf.MaxHealth = 40;` Your phone has no Inspector, so the set-up lines do its job: this line stands for typing 40 into the Max Health box. It comes before Application.Run, because in Unity the Inspector's values are in place before you press Play.
            - Nothing sets Sound, so the wolf keeps the value from the code.

            **Fields, not properties.** The Inspector shows fields. A property such as `public int Gold { get; set; }` isn't shown at all, which is why the cellar needed CellarBuilder. It's the opposite of JsonSerializer (lesson 4.8.3), which saves public properties and leaves fields out. Lesson 5.5.4 shows how a property can be in the Inspector too.

            **Labels.** The Inspector turns a field's name into a label: it starts it with a capital, and puts a space before each capital inside it, so MaxHealth shows as Max Health. The label is only for reading; your code still says MaxHealth. Unity's own examples often write public fields in camelCase, such as `public int maxHealth;`, which also shows as Max Health. This course writes them in PascalCase, like every public member since lesson 1.18.8.

            **On your phone.** The Hierarchy view (lesson 5.3.1) shows each script's serialized fields under its name, with their values, as the Inspector would, but by their names in the code: tap Grey Wolf, and Beast lists MaxHealth 40 and Sound snarls.

            **The rules:**

            1. A public field of a script is a serialized field: Unity saves it with the scene and shows it in the Inspector. Numbers, text and true or false can all be saved; lesson 5.5.3 lists the rest.
            2. The value in the code is the one the Inspector starts with.
            3. Every game object with the script has its own values.
            4. Properties aren't shown.
            5. On your phone, set-up lines before Application.Run stand for the Inspector, and scripts read their values in Start (lesson 5.4.2).

            **Common mistakes:**

            - Expecting a property to appear in the Inspector. Make it a field.
            - Reading a value the set-up lines hand over in Awake, on your phone. It isn't there yet, so Awake sees the code's value: read it in Start.
            - Writing the label in code: `wolf.maxHealth = 40;` is **CS1061**, 'Beast' does not contain a definition for 'maxHealth'. Code uses the field's name, MaxHealth.
            """,
        UnderTheHood = """
            **What's in the scene file.** Lesson 5.2.7 made sure Unity saves scenes as text. A Beast on Grey Wolf is written into the scene as a block of lines, and each serialized field is a line of it, such as `MaxHealth: 40` and `Sound: snarls`. The code isn't saved there: the scene says which script it is, whether it's enabled, and what's in its serialized fields. The code stays in Beast.cs.

            **Loading a scene.** When a scene loads, Unity makes each script, which runs its field initializers, so MaxHealth is 30 for a moment. Then it fills in the saved values, 40, and only then calls Awake. So in Unity, Awake already sees the Inspector's values. On your phone, the set-up lines run after AddComponent has called Awake, which is why phone programs read them in Start.

            **Unity's own serializer.** This isn't JsonSerializer: Unity has a serializer of its own, which reads fields, not properties. It also does a quieter job. When you save a script and Unity reloads your code, it serializes every script in the open scenes first, then makes them again from what it saved, so changing the code doesn't lose the values you've typed in.

            **On your phone.** Sharpen Engine has no scene files. Its Hierarchy view finds the fields Unity would save with reflection (lesson 5.4.1), and shows their values as text.
            """,
        Examples =
        [
            new WorkedExample(
                "A field the Inspector would show",
                """
                using Sharpen.Engine;

                Beast wolf = new GameObject("Grey Wolf").AddComponent<Beast>();
                wolf.MaxHealth = 40;
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    public int MaxHealth = 30;
                    public string Sound = "snarls";

                    void Start()
                    {
                        Debug.Log($"The {name} {Sound}. Health: {MaxHealth}");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Grey Wolf snarls. Health: 40
                ```

                The Beast script has two public fields, so in Unity its Inspector would show two boxes, Max Health and Sound. The set-up line puts 40 in the first, as you'd type it there; the second keeps the code's value.

                **Try this:** put a breakpoint on the Debug.Log line, tap Run, open the Hierarchy view, and tap Continue. Tap Grey Wolf: under Beast, it lists MaxHealth 40 and Sound snarls.
                """),
            new WorkedExample(
                "Three beasts, one script",
                """
                using Sharpen.Engine;

                Beast wolf = new GameObject("Grey Wolf").AddComponent<Beast>();
                wolf.MaxHealth = 40;
                Beast bear = new GameObject("Cave Bear").AddComponent<Beast>();
                bear.MaxHealth = 90;
                bear.Sound = "roars";
                new GameObject("Rat").AddComponent<Beast>();
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    public int MaxHealth = 30;
                    public string Sound = "snarls";

                    void Start()
                    {
                        Debug.Log($"The {name} {Sound}. Health: {MaxHealth}");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Grey Wolf snarls. Health: 40
                The Cave Bear roars. Health: 90
                The Rat snarls. Health: 30
                ```

                One script, three game objects, three sets of values. The bear has both its fields set, the wolf one, and the rat none, so it has the code's values. That's the Inspector's whole point: the same code, set up differently on each game object.

                Unity doesn't promise which Start runs first (lesson 5.4.7). On your phone, they run in the order the game objects were made.

                **Try this:** give the rat a Sound of its own, `squeaks`. You'll need a variable for it, as the wolf and the bear have.
                """),
            new WorkedExample(
                "What the Inspector leaves out",
                """
                using Sharpen.Engine;

                Chest chest = new GameObject("Old Chest").AddComponent<Chest>();
                chest.Gold = 25;
                chest.Lock = "iron";
                Application.Run();

                public class Chest : MonoBehaviour
                {
                    public int Gold = 10;
                    private int _timesOpened;

                    public string Lock { get; set; } = "rusty";

                    void Start()
                    {
                        _timesOpened++;
                        Debug.Log($"The {name} has an {Lock} lock and holds {Gold} gold.");
                        Debug.Log($"Opened {_timesOpened} time so far.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Old Chest has an iron lock and holds 25 gold.
                Opened 1 time so far.
                ```

                All three work in code. But Unity would show only Gold in the Inspector: Lock is a property, and `_timesOpened` is private. So in Unity, you could type a chest's gold, but not its lock.

                **Try this:** pause it with a breakpoint on the first line of Start, open the Hierarchy view, tap Continue, and tap Old Chest. Under Chest there's Gold 25, and nothing else.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Beast boar = new GameObject("Boar").AddComponent<Beast>();
                boar.MaxHealth = 45;
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    public int MaxHealth = 30;

                    void Start()
                    {
                        Debug.Log($"{name}: {MaxHealth}");
                    }
                }
                """,
                "What does this print?",
                ["Boar: 45", "Boar: 30", "Boar: 30, then Boar: 45", "Boar: 75"],
                0,
                "30 is only where the field starts. The set-up line, standing for the Inspector, puts 45 in before the game plays, and Start reads it."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Beast boar = new GameObject("Boar").AddComponent<Beast>();
                boar.MaxHealth = 45;
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    public int MaxHealth = 30;

                    void Awake()
                    {
                        Debug.Log($"Awake: {MaxHealth}");
                    }

                    void Start()
                    {
                        Debug.Log($"Start: {MaxHealth}");
                    }
                }
                """,
                "What does this print on your phone?",
                ["Awake: 30, then Start: 45", "Awake: 45, then Start: 45", "Awake: 30, then Start: 30", "Start: 45 only"],
                0,
                "AddComponent calls Awake before the next line sets 45. In Unity, the Inspector's value is in place before Awake, so both lines would say 45."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Stall").AddComponent<Shop>();
                Application.Run();

                public class Shop : MonoBehaviour
                {
                    public int Stock = 5;
                    private int _sold = 1;

                    public int Price { get; set; } = 3;

                    void Start()
                    {
                        Debug.Log($"{Stock} left at {Price} gold. Sold: {_sold}");
                    }
                }
                """,
                "Which of Shop's values would Unity's Inspector show?",
                ["Only Stock", "Stock and Price", "Stock, Price and _sold", "None of them: the Inspector only shows Unity's own components"],
                0,
                "Stock is a public field. Price is a property, and _sold is private, so neither is shown."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.5.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Fill the lantern",
                Prompt = """
                    The Lantern script's Oil starts at 3. Keep the AddComponent's result in a variable called `lantern`, and add a set-up line before Application.Run that sets its Oil to 8, as typing 8 into the Inspector would. Leave the field's own value at 3. It should log:

                    ```text
                    The Lantern has 8 hours of oil.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Lantern").AddComponent<Lantern>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        public int Oil = 3;

                        void Start()
                        {
                            Debug.Log($"The {name} has {Oil} hours of oil.");
                        }
                    }
                    """,
                ExpectedOutput = "The Lantern has 8 hours of oil.",
                MustContain = ["Lantern lantern = new GameObject(\"Lantern\").AddComponent<Lantern>();", "lantern.Oil = 8;", "public int Oil = 3;"],
                MustNotContain = ["8 hours"],
                Hint = "`Lantern lantern = new GameObject(\"Lantern\").AddComponent<Lantern>();` keeps the script, and the next line sets its field.",
                Solution = """
                    using Sharpen.Engine;

                    Lantern lantern = new GameObject("Lantern").AddComponent<Lantern>();
                    lantern.Oil = 8;
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        public int Oil = 3;

                        void Start()
                        {
                            Debug.Log($"The {name} has {Oil} hours of oil.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A chest, from scratch",
                Prompt = """
                    Write a program with a script called `Chest` on a game object called `Old Chest`. Chest has two public fields: `Gold`, starting at 10, and `Lock`, starting at `"iron"`. The set-up lines set Gold to 25, as the Inspector would. Start logs:

                    ```text
                    The Old Chest has an iron lock and 25 gold.
                    ```
                    """,
                ExpectedOutput = "The Old Chest has an iron lock and 25 gold.",
                MustContain = ["public int Gold = 10;", "public string Lock = \"iron\";", ".Gold = 25;", "{name}", "{Lock}", "{Gold}", "void Start()"],
                MustNotContain = ["25 gold", "Old Chest has"],
                Hint = "Keep the script in a variable with `Chest chest = new GameObject(\"Old Chest\").AddComponent<Chest>();`, then `chest.Gold = 25;`, then Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    Chest chest = new GameObject("Old Chest").AddComponent<Chest>();
                    chest.Gold = 25;
                    Application.Run();

                    public class Chest : MonoBehaviour
                    {
                        public int Gold = 10;
                        public string Lock = "iron";

                        void Start()
                        {
                            Debug.Log($"The {name} has an {Lock} lock and {Gold} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Show it in the Inspector",
                Prompt = """
                    Unity's Inspector wouldn't show the torch's Hours, because it's a property. Make it a public field with the same initial value, so it would. The rest stays as it is, and it still logs:

                    ```text
                    The Wall Torch will burn for 5 hours.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Wall Torch").AddComponent<Torch>();
                    torch.Hours = 5;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Wall Torch will burn for 5 hours.",
                MustContain = ["public int Hours = 2;"],
                MustNotContain = ["{ get; set; }"],
                Hint = "A field has no braces: its type, its name, an = and its initial value, and a semicolon.",
                Solution = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Wall Torch").AddComponent<Torch>();
                    torch.Hours = 5;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        public int Hours = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.1.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the signpost",
                Prompt = """
                    Without looking back, write a program with a script called `Signpost` on a game object called `Crossroads`. Signpost has three public fields: `Town` starting at `"Ashford"`, `Miles` starting at 3, and `Safe` starting at true. The set-up lines set Town to `"Mirewick"` and Safe to false. Start logs the town and its miles, then whether the road is safe or dangerous:

                    ```text
                    Mirewick: 3 miles
                    The road is dangerous.
                    ```
                    """,
                ExpectedOutput = "Mirewick: 3 miles\nThe road is dangerous.",
                MustContain = ["public string Town = \"Ashford\";", "public int Miles = 3;", "public bool Safe = true;", ".Town = \"Mirewick\";", ".Safe = false;", "{Town}", "{Miles}"],
                MustNotContain = ["Mirewick: 3"],
                Hint = "The second line can be `Debug.Log(Safe ? \"The road is safe.\" : \"The road is dangerous.\");`, with the ?: of lesson 1.12.1.",
                Solution = """
                    using Sharpen.Engine;

                    Signpost signpost = new GameObject("Crossroads").AddComponent<Signpost>();
                    signpost.Town = "Mirewick";
                    signpost.Safe = false;
                    Application.Run();

                    public class Signpost : MonoBehaviour
                    {
                        public string Town = "Ashford";
                        public int Miles = 3;
                        public bool Safe = true;

                        void Start()
                        {
                            Debug.Log($"{Town}: {Miles} miles");
                            Debug.Log(Safe ? "The road is safe." : "The road is dangerous.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A pack of wolves",
                Prompt = """
                    Write a program with a script called `Wolf`, with two public fields: `Health` starting at 30 and `Bite` starting at 4. Its Start logs the wolf's name, health and bite. Put it on three game objects, made in this order: `Grey Wolf` with Health 40, `Black Wolf` with Health 55 and Bite 6, and `Old Wolf`, left as the code has it. Unity doesn't promise which Start runs first; on your phone, they start in the order they were made:

                    ```text
                    Grey Wolf: 40 health, bites for 4
                    Black Wolf: 55 health, bites for 6
                    Old Wolf: 30 health, bites for 4
                    ```
                    """,
                ExpectedOutput = "Grey Wolf: 40 health, bites for 4\nBlack Wolf: 55 health, bites for 6\nOld Wolf: 30 health, bites for 4",
                MustContain = ["public int Health = 30;", "public int Bite = 4;", ".Health = 40;", ".Health = 55;", ".Bite = 6;", "{name}", "{Health}", "{Bite}"],
                MustNotContain = ["40 health", "55 health", "30 health"],
                Hint = "Keep the first two wolves in variables, so the set-up lines can set their fields. The third needs no variable, as nothing changes it.",
                Solution = """
                    using Sharpen.Engine;

                    Wolf grey = new GameObject("Grey Wolf").AddComponent<Wolf>();
                    grey.Health = 40;
                    Wolf black = new GameObject("Black Wolf").AddComponent<Wolf>();
                    black.Health = 55;
                    black.Bite = 6;
                    new GameObject("Old Wolf").AddComponent<Wolf>();
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                        public int Bite = 4;

                        void Start()
                        {
                            Debug.Log($"{name}: {Health} health, bites for {Bite}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rooms taken",
                Prompt = """
                    The Inn script has Rooms and Price. Add a third public field, `Taken`, starting at 0, and set it to 3 in the set-up lines. Start then logs a second line with the rooms that are free, worked out as `Rooms - Taken`:

                    ```text
                    4 rooms at 1 gold a night.
                    Free tonight: 1
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Inn inn = new GameObject("Sleeping Fox").AddComponent<Inn>();
                    Application.Run();

                    public class Inn : MonoBehaviour
                    {
                        public int Rooms = 4;
                        public int Price = 1;

                        void Start()
                        {
                            Debug.Log($"{Rooms} rooms at {Price} gold a night.");
                        }
                    }
                    """,
                ExpectedOutput = "4 rooms at 1 gold a night.\nFree tonight: 1",
                MustContain = ["public int Taken = 0;", "inn.Taken = 3;", "Rooms - Taken"],
                MustNotContain = ["Free tonight: 1"],
                Hint = "The new field goes under Price. The set-up line goes between the AddComponent line and Application.Run. The new log is `$\"Free tonight: {Rooms - Taken}\"`.",
                Solution = """
                    using Sharpen.Engine;

                    Inn inn = new GameObject("Sleeping Fox").AddComponent<Inn>();
                    inn.Taken = 3;
                    Application.Run();

                    public class Inn : MonoBehaviour
                    {
                        public int Rooms = 4;
                        public int Price = 1;
                        public int Taken = 0;

                        void Start()
                        {
                            Debug.Log($"{Rooms} rooms at {Price} gold a night.");
                            Debug.Log($"Free tonight: {Rooms - Taken}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The captain's health",
                Prompt = """
                    In Emberfall, health is a base of 50, plus 14 for each level, plus 10 for each point of Vigour. Write a program with a script called `Guard` on a game object called `Captain Brom`. Guard has two public fields, `Level` starting at 1 and `Vigour` starting at 5, and a private constant `BaseHealth` of 50. The set-up lines set Level to 3 and Vigour to 8. Start works out the health and logs it:

                    ```text
                    Captain Brom, level 3: 172 health
                    ```
                    """,
                ExpectedOutput = "Captain Brom, level 3: 172 health",
                MustContain = ["public int Level = 1;", "public int Vigour = 5;", "private const int BaseHealth = 50;", ".Level = 3;", ".Vigour = 8;", "Level * 14", "Vigour * 10"],
                MustNotContain = ["172"],
                Hint = "`int health = BaseHealth + Level * 14 + Vigour * 10;` in Start, then log it with the name and the level.",
                Solution = """
                    using Sharpen.Engine;

                    Guard brom = new GameObject("Captain Brom").AddComponent<Guard>();
                    brom.Level = 3;
                    brom.Vigour = 8;
                    Application.Run();

                    public class Guard : MonoBehaviour
                    {
                        private const int BaseHealth = 50;

                        public int Level = 1;
                        public int Vigour = 5;

                        void Start()
                        {
                            int health = BaseHealth + Level * 14 + Vigour * 10;
                            Debug.Log($"{name}, level {Level}: {health} health");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The potion seller",
                Prompt = """
                    Write a program with a script called `PotionSeller` on a game object called `Potion Seller`, with three public fields: `Price` starting at 3, `Stock` starting at 5, and `HeroGold` starting at 10. The set-up lines set Price to 4 and Stock to 3, as the Inspector would.

                    Start sells potions with a while loop, as long as there's stock and the hero can pay. Each sale takes the price off HeroGold and one off Stock, and logs the gold left. After the loop, log why it stopped: `The merchant has no potions left.` if Stock is 0, or else that there isn't enough gold, with the stock left:

                    ```text
                    Sold a potion for 4 gold. Gold left: 6
                    Sold a potion for 4 gold. Gold left: 2
                    Not enough gold for another potion. 1 left in stock.
                    ```
                    """,
                ExpectedOutput = "Sold a potion for 4 gold. Gold left: 6\nSold a potion for 4 gold. Gold left: 2\nNot enough gold for another potion. 1 left in stock.",
                MustContain = ["public int Price = 3;", "public int Stock = 5;", "public int HeroGold = 10;", ".Price = 4;", ".Stock = 3;", "while (", "HeroGold -= Price;"],
                MustNotContain = ["Gold left: 6", "1 left in stock"],
                Hint = "`while (Stock > 0 && HeroGold >= Price)` sells one potion each time round. After it, `if (Stock == 0)` picks the first message, and else the second.",
                Solution = """
                    using Sharpen.Engine;

                    PotionSeller seller = new GameObject("Potion Seller").AddComponent<PotionSeller>();
                    seller.Price = 4;
                    seller.Stock = 3;
                    Application.Run();

                    public class PotionSeller : MonoBehaviour
                    {
                        public int Price = 3;
                        public int Stock = 5;
                        public int HeroGold = 10;

                        void Start()
                        {
                            while (Stock > 0 && HeroGold >= Price)
                            {
                                HeroGold -= Price;
                                Stock--;
                                Debug.Log($"Sold a potion for {Price} gold. Gold left: {HeroGold}");
                            }

                            if (Stock == 0)
                            {
                                Debug.Log("The merchant has no potions left.");
                            }
                            else
                            {
                                Debug.Log($"Not enough gold for another potion. {Stock} left in stock.");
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
                Id = "5.5.1.pc1",
                Title = "Fields in the Inspector",
                Steps = """
                    1. Open Practice from Unity Hub. Woods is open. In the Project window, click Assets, choose Assets > Create > Scripting > MonoBehaviour Script, and name it Beast.
                    2. Open it in your IDE, replace everything in it with the code below, and save.
                    3. In Unity, choose GameObject > Create Empty, name the new game object Grey Wolf, and drag Beast onto it.
                    4. With Grey Wolf selected, look at Beast (Script) in the Inspector.
                    5. Click in the Max Health box, type 40, and press Enter. Save the scene with Ctrl+S.
                    6. Make sure Clear on Play is on in the Console window. Press Play, read the Console window, and press Play again to stop.

                    ```
                    using UnityEngine;

                    public class Beast : MonoBehaviour
                    {
                        public int MaxHealth = 30;
                        public string Sound = "snarls";

                        void Start()
                        {
                            Debug.Log($"The {name} {Sound}. Health: {MaxHealth}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Under Beast (Script), below the Script line, there are two boxes: Max Health, holding 30, and Sound, holding snarls. After you type 40 and play, the Console window shows `The Grey Wolf snarls. Health: 40`.
                    """,
                Troubleshooting = """
                    - Beast (Script) shows only the Script line: the fields aren't public, or the file isn't saved. Check the code, save, and wait for Unity to finish reloading.
                    - The Console window says Health: 30: the 40 wasn't kept. Type it again in Edit mode, with the Play button not lit, and press Enter.
                    - A red error says the script class can't be found: the file name and the class name differ. Both must be Beast.
                    """,
            },
            new PcTask
            {
                Id = "5.5.1.pc2",
                Title = "Two beasts, and a change that doesn't last",
                Steps = """
                    1. Choose GameObject > Create Empty again, and name it Cave Bear. At the bottom of its Inspector, click Add Component, type Beast, and choose it.
                    2. Set the bear's Max Health to 90 and its Sound to roars, pressing Enter after each. Save the scene.
                    3. Press Play, and read the Console window.
                    4. While it's playing, click Grey Wolf and change its Max Health to 5. Then press Play to stop.
                    5. Click Grey Wolf again, and read its Max Health.
                    """,
                Expected = """
                    The Console window shows `The Grey Wolf snarls. Health: 40` and `The Cave Bear roars. Health: 90`, in either order: Unity promises no order between their Starts. Changing the wolf to 5 while playing logs nothing new, as Start has already run. After you stop, the wolf's Max Health is 40 again: changes made in Play mode are undone (lesson 5.1.5).
                    """,
                Troubleshooting = """
                    - Beast isn't offered by Add Component: the script has an error. Fix the first red error in the Console window.
                    - The bear says snarls: the new Sound wasn't kept. Type it again in Edit mode and press Enter.
                    - The wolf still says 5 after stopping: you changed it in Edit mode, not while playing. Set it back to 40.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.5.1.d1",
                Prompt = """
                    This should log `The Wild Boar charges with 45 health.`, but on your phone it says 30. The set-up line sets 45, so where's it going wrong? Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Beast boar = new GameObject("Wild Boar").AddComponent<Beast>();
                    boar.MaxHealth = 45;
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        public int MaxHealth = 30;

                        void Awake()
                        {
                            Debug.Log($"The {name} charges with {MaxHealth} health.");
                        }
                    }
                    """,
                ExpectedOutput = "The Wild Boar charges with 45 health.",
                Hint = "On your phone, AddComponent calls Awake before the next line runs. Which message comes after the set-up lines?",
                Solution = """
                    using Sharpen.Engine;

                    Beast boar = new GameObject("Wild Boar").AddComponent<Beast>();
                    boar.MaxHealth = 45;
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        public int MaxHealth = 30;

                        void Start()
                        {
                            Debug.Log($"The {name} charges with {MaxHealth} health.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.5.1.d2",
                Prompt = """
                    This won't build: **CS1061**, 'Beast' does not contain a definition for 'maxHealth'. Fix it so it logs:

                    ```text
                    The Wild Boar charges with 45 health.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Beast boar = new GameObject("Wild Boar").AddComponent<Beast>();
                    boar.maxHealth = 45;
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        public int MaxHealth = 30;

                        void Start()
                        {
                            Debug.Log($"The {name} charges with {MaxHealth} health.");
                        }
                    }
                    """,
                ExpectedOutput = "The Wild Boar charges with 45 health.",
                Hint = "The Inspector's label isn't the field's name. Look at how the field is written in the class.",
                Solution = """
                    using Sharpen.Engine;

                    Beast boar = new GameObject("Wild Boar").AddComponent<Beast>();
                    boar.MaxHealth = 45;
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        public int MaxHealth = 30;

                        void Start()
                        {
                            Debug.Log($"The {name} charges with {MaxHealth} health.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a serialized field?",
                null,
                ["A field Unity saves with the scene and shows in the Inspector", "A field that's saved to a JSON file", "A field every game object shares", "A field only the Console window can read"],
                0,
                "Serialized means written out as data. Unity writes a script's serialized fields into the scene, and the Inspector shows them for you to change."),
            new QuizQuestion(
                "Which of these would Unity's Inspector show?",
                null,
                ["public int Gold = 10;", "public int Gold { get; set; } = 10;", "private int _gold = 10;", "All three"],
                0,
                "The Inspector shows serialized fields, and a public field is one. A property isn't shown, and nor is a private field, without the next lesson's attribute."),
            new QuizQuestion(
                "Two game objects have the same Beast script. You set one's Max Health to 40 in the Inspector. What's the other's?",
                null,
                ["Still the code's value, such as 30", "40 as well", "0", "It depends which was made first"],
                0,
                "Every game object has its own values. The code's initial value is where each one starts."),
            new QuizQuestion(
                "What label does the Inspector give a field called MaxHealth?",
                null,
                ["Max Health", "MaxHealth", "maxHealth", "Max_Health"],
                0,
                "It starts the label with a capital and puts a space before each capital inside it. Your code still uses MaxHealth."),
            new QuizQuestion(
                "On your phone, what stands for typing a value into the Inspector?",
                null,
                ["A set-up line before Application.Run, such as wolf.MaxHealth = 40;", "A line in Awake", "The field's initial value only", "Nothing: Sharpen has its own Inspector to type in"],
                0,
                "The set-up lines build the scene, as the Editor does, and they run before the game plays. Scripts read the values in Start."),
        ],
        RecapCards =
        [
            new RecapCard("5.5.1.c1", "What is a serialized field?", "A field Unity saves with the scene and shows in the Inspector, such as a public field of a script."),
            new RecapCard("5.5.1.c2", "Does the Inspector show properties?", "No, only fields. JsonSerializer is the opposite: it saves public properties and leaves fields out."),
            new RecapCard("5.5.1.c3", "What's the code's initial value for, once a field is in the Inspector?", "It's where the Inspector starts. Each game object can then hold its own value."),
            new RecapCard("5.5.1.c4", "On your phone, where should a script read values the set-up lines give it?", "In Start. AddComponent calls Awake before the set-up lines run; in Unity, Inspector values are there before Awake."),
        ],
    };

    private static LessonContent SerializeFieldOnPrivateFields() => new()
    {
        LessonId = "5.5.2",
        Concept = """
            A public field is open to everyone. Any script can write `wolf.MaxHealth = -5;`, by mistake or on purpose, and nothing stops it. Lesson 2.2.2 called keeping an object's data inside it, changed only through its own methods, **encapsulation**, and public fields throw it away. Unity has a way to keep a field private and still have it in the Inspector.

            `[SerializeField]` is an **attribute** (lesson 1.16.4) from Unity. Put it on a private field, and Unity serializes the field all the same: it saves it with the scene and shows it in the Inspector. Your other code still can't touch it.

            **Why you'd want it.** You set a wolf's max health in the Inspector, and no spell, trap or typo in another script can change it behind your back. The Beast script stays in charge of its own values, and the Inspector can still set them.

            Think of a glass case in a museum. The curator has the key, and arranges what's inside. Visitors can only look, and only if there's a window. The Inspector holds the key, other scripts are the visitors, and the window is a read-only property, if you give them one.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Grey Wolf").AddComponent<Beast>();
            Application.Run();

            public class Beast : MonoBehaviour
            {
                [SerializeField] private int _maxHealth = 30;

                void Start()
                {
                    Debug.Log($"The {name} has {_maxHealth} health.");
                }
            }
            ```

            ```text
            The Grey Wolf has 30 health.
            ```

            **Piece by piece:**

            - `[SerializeField]` comes from Unity, with `using UnityEngine;` (Sharpen.Engine on your phone). It goes in front of the field, on the same line or the line above.
            - `private` keeps the field Beast's own: only Beast's code can use it.
            - `_maxHealth` follows the course's habit for private fields: an underscore, then camelCase. The Inspector leaves the underscore out of the label, so it still shows Max Health.

            **Letting others read it.** Add a read-only property: `public int MaxHealth => _maxHealth;`. Other scripts can read MaxHealth, but none can set it.

            **On your phone.** There's no Inspector, and the set-up lines are ordinary code outside Beast, so they can't reach `_maxHealth` either: `wolf._maxHealth = 40;` is **CS0122**. The value in the code is the one Unity's Inspector starts with, so on your phone it's the value the game gets. To try another, change it in the code; at your PC, you change it in the Inspector. Phone programs in this unit keep a field public only when the set-up lines have to set it, standing in for the Inspector.

            **Which to use.** For a value you set in the Inspector, a private field with [SerializeField] is the careful choice. You'll still see plenty of public fields, in Unity's own examples and in tutorials, because they're shorter. Lesson 5.5.8 comes back to what they cost.

            **The rules:**

            1. [SerializeField] on a private field: Unity saves it and shows it, and other code can't touch it.
            2. Prefer it to a public field for a value set in the Inspector.
            3. If other scripts need the value, give them a read-only property.
            4. [SerializeField] goes on fields only.

            **Common mistakes:**

            - Setting it from other code: **CS0122**, 'Beast._maxHealth' is inaccessible due to its protection level.
            - A typo: `[SerializedField]` is **CS0246**, The type or namespace name 'SerializedField' could not be found, and the same for 'SerializedFieldAttribute'.
            - Putting it on a property: **CS0592**, Attribute 'SerializeField' is not valid on this declaration type. It is only valid on 'field' declarations. Lesson 5.5.4 shows how a property can have one.
            - Expecting [SerializeField] to make a field public. It doesn't: it only tells Unity to save it and show it.
            """,
        UnderTheHood = """
            **How Unity sees a private field.** private is a rule for C# code: it says which code may use the name. Unity's serializer isn't your code. It reads each field of a script directly, the way JsonSerializer reached a private set accessor with [JsonInclude] (lesson 4.8.5), and it saves the fields that are public or marked [SerializeField]. Unity's own code often names private fields `m_MaxHealth`; the Inspector leaves the m_ out of the label too.

            **Only a label.** As lesson 4.8.5 said of JSON's attributes, an attribute does nothing by itself: it's stored with the field in the compiled program, for whoever asks. [SerializeField] changes nothing about how your code runs. Take it off, and your game on the phone logs exactly the same. It only changes what Unity saves and the Inspector shows, which is why this lesson's exercises check what your scripts log, and the PC tasks show you the Inspector.

            **On your phone.** Sharpen's Hierarchy view looks for the attribute with reflection, so it lists `_maxHealth` under Beast, with its value, and leaves out private fields without it.
            """,
        Examples =
        [
            new WorkedExample(
                "Private, and in the Inspector",
                """
                using Sharpen.Engine;

                new GameObject("Grey Wolf").AddComponent<Beast>();
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    [SerializeField] private int _maxHealth = 30;

                    void Start()
                    {
                        Debug.Log($"The {name} has {_maxHealth} health.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Grey Wolf has 30 health.
                ```

                In Unity, Beast's Inspector shows a Max Health box, holding 30 until you change it. In code, only Beast can use `_maxHealth`.

                **Try this:** take `[SerializeField]` off and run it again. It logs the same, because the attribute only matters to Unity's serializer. Then put a breakpoint in Start, open the Hierarchy view and tap Continue: without the attribute, Beast lists no fields at all.
                """),
            new WorkedExample(
                "A window for other scripts",
                """
                using Sharpen.Engine;

                GameObject boar = new GameObject("Wild Boar");
                boar.AddComponent<Beast>();
                boar.AddComponent<Bounty>();
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    [SerializeField] private int _maxHealth = 45;

                    public int MaxHealth => _maxHealth;
                }

                public class Bounty : MonoBehaviour
                {
                    [SerializeField] private int _goldPerTenHealth = 2;

                    void Start()
                    {
                        Beast? beast = GetComponent<Beast>();
                        if (beast == null)
                        {
                            return;
                        }

                        int reward = beast.MaxHealth / 10 * _goldPerTenHealth;
                        Debug.Log($"Bounty on the {name}: {reward} gold.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Bounty on the Wild Boar: 8 gold.
                ```

                Beast keeps its max health private and serialized, and lets other scripts read it through MaxHealth, a read-only property. Bounty, on the same game object, finds the Beast with GetComponent (lesson 5.3.5) and reads it: 45 / 10 is 4 in whole numbers, times 2 is 8. Bounty's own gold per ten health is a serialized private field too, so each bounty could be set in the Inspector.

                **Try this:** add `beast.MaxHealth = 60;` in Bounty's Start. It's **CS0200**, Property or indexer 'Beast.MaxHealth' cannot be assigned to -- it is read only. The window only lets others look.
                """),
            new WorkedExample(
                "Settings and what happens to them",
                """
                using Sharpen.Engine;

                new GameObject("Bridge Troll").AddComponent<Troll>();
                Application.Run();

                public class Troll : MonoBehaviour
                {
                    [SerializeField] private int _toll = 3;
                    [SerializeField] private string _riddle = "What has roots nobody sees?";
                    private int _earned;

                    void Start()
                    {
                        Debug.Log($"The {name} asks: {_riddle}");
                        Charge("Ayla");
                        Charge("Brom");
                        Debug.Log($"Earned today: {_earned} gold.");
                    }

                    private void Charge(string traveller)
                    {
                        _earned += _toll;
                        Debug.Log($"{traveller} pays {_toll} gold.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Bridge Troll asks: What has roots nobody sees?
                Ayla pays 3 gold.
                Brom pays 3 gold.
                Earned today: 6 gold.
                ```

                The toll and the riddle are settings: you'd choose them in the Inspector, so they're serialized. What the troll has earned is what happens as the game plays, so it's private and not serialized: nobody should type it in, and it starts at 0 every time.

                **Try this:** change the toll in the code to 5, which is what you'd do in the Inspector at your PC. Each traveller pays 5, and the troll earns 10.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Troll troll = new GameObject("Bridge Troll").AddComponent<Troll>();
                troll._toll = 5;
                Application.Run();

                public class Troll : MonoBehaviour
                {
                    [SerializeField] private int _toll = 3;

                    void Start()
                    {
                        Debug.Log($"The toll is {_toll} gold.");
                    }
                }
                """,
                "What happens when you run this?",
                ["It doesn't compile: CS0122, '_toll' is inaccessible due to its protection level", "It prints The toll is 5 gold.", "It prints The toll is 3 gold.", "It compiles, then the set-up line throws an exception"],
                0,
                "[SerializeField] lets Unity save and show the field, but it's still private: only Troll's own code can use it."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Smithy").AddComponent<Forge>();
                Application.Run();

                public class Forge : MonoBehaviour
                {
                    public int Coal = 4;
                    [SerializeField] private int _heat = 900;
                    private int _swordsMade = 0;

                    void Start()
                    {
                        Debug.Log($"{Coal} coal, {_heat} degrees, {_swordsMade} swords");
                    }
                }
                """,
                "Which of Forge's fields would Unity's Inspector show?",
                ["Coal and Heat", "Only Coal", "Only Heat", "Coal, Heat and Swords Made"],
                0,
                "Coal is public, and _heat has [SerializeField], so both are serialized; the Inspector labels the second Heat. _swordsMade is private with no attribute."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Well").AddComponent<Well>();
                Application.Run();

                public class Well : MonoBehaviour
                {
                    private int _depth = 12;

                    void Start()
                    {
                        Debug.Log($"The {name} is {_depth} metres deep.");
                    }
                }
                """,
                "You add [SerializeField] in front of _depth. What does the program print now?",
                ["The Well is 12 metres deep., the same as before", "The Well is 0 metres deep.", "Nothing: a serialized field has to be set in the Inspector first", "It doesn't compile"],
                0,
                "The attribute changes what Unity saves and shows, not how the code runs. The value in the code is still 12."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.5.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it private",
                Prompt = """
                    The well's Depth is a public field, so any script could change it. Make it a private serialized field called `_depth`, with the same initial value, and use it in the log. It still logs:

                    ```text
                    The Well is 12 metres deep.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Well").AddComponent<Well>();
                    Application.Run();

                    public class Well : MonoBehaviour
                    {
                        public int Depth = 12;

                        void Start()
                        {
                            Debug.Log($"The {name} is {Depth} metres deep.");
                        }
                    }
                    """,
                ExpectedOutput = "The Well is 12 metres deep.",
                MustContain = ["[SerializeField] private int _depth = 12;", "{_depth}"],
                MustNotContain = ["public int Depth"],
                Hint = "`[SerializeField] private int _depth = 12;`, and the log uses `{_depth}`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Well").AddComponent<Well>();
                    Application.Run();

                    public class Well : MonoBehaviour
                    {
                        [SerializeField] private int _depth = 12;

                        void Start()
                        {
                            Debug.Log($"The {name} is {_depth} metres deep.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The innkeeper's settings",
                Prompt = """
                    Write a program with a script called `Inn` on a game object called `Sleeping Fox`. It has two private serialized fields: `_greeting`, starting at `"Welcome, traveller."`, and `_roomPrice`, starting at 1. Start logs:

                    ```text
                    Welcome, traveller.
                    A room at the Sleeping Fox is 1 gold a night.
                    ```
                    """,
                ExpectedOutput = "Welcome, traveller.\nA room at the Sleeping Fox is 1 gold a night.",
                MustContain = ["[SerializeField] private string _greeting = \"Welcome, traveller.\";", "[SerializeField] private int _roomPrice = 1;", "Debug.Log(_greeting);", "{name}", "{_roomPrice}"],
                MustNotContain = ["1 gold a night", "Sleeping Fox is"],
                Hint = "The first log is `Debug.Log(_greeting);`. The second puts `{name}` and `{_roomPrice}` into an interpolated string.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Sleeping Fox").AddComponent<Inn>();
                    Application.Run();

                    public class Inn : MonoBehaviour
                    {
                        [SerializeField] private string _greeting = "Welcome, traveller.";
                        [SerializeField] private int _roomPrice = 1;

                        void Start()
                        {
                            Debug.Log(_greeting);
                            Debug.Log($"A room at the {name} is {_roomPrice} gold a night.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The lamplighter reads the oil",
                Prompt = """
                    Write a program with a game object called `Lantern` holding two scripts. `Lantern` has a private serialized field `_oil`, starting at 6, and a read-only property `Oil` that gives it back. `Lamplighter` gets the Lantern with GetComponent in its Start, and logs:

                    ```text
                    Lantern: 6 hours of oil left.
                    ```

                    If GetComponent gives back null, Start just returns.
                    """,
                ExpectedOutput = "Lantern: 6 hours of oil left.",
                MustContain = ["[SerializeField] private int _oil = 6;", "public int Oil => _oil;", "GetComponent<Lantern>()", ".Oil}", "{name}"],
                MustNotContain = ["6 hours"],
                Hint = "Add both scripts to the same game object. In Lamplighter's Start: `Lantern? lantern = GetComponent<Lantern>();`, a null check, then the log with `{lantern.Oil}`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject lamp = new GameObject("Lantern");
                    lamp.AddComponent<Lantern>();
                    lamp.AddComponent<Lamplighter>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        [SerializeField] private int _oil = 6;

                        public int Oil => _oil;
                    }

                    public class Lamplighter : MonoBehaviour
                    {
                        void Start()
                        {
                            Lantern? lantern = GetComponent<Lantern>();
                            if (lantern == null)
                            {
                                return;
                            }

                            Debug.Log($"{name}: {lantern.Oil} hours of oil left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.2.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a trap",
                Prompt = """
                    Without looking back, write a program with a script called `Trap` on a game object called `Pit`. Trap has two private serialized fields: `_damage`, starting at 8, and `_kind`, starting at `"spike"`. Start logs:

                    ```text
                    A spike trap springs: 8 damage.
                    ```
                    """,
                ExpectedOutput = "A spike trap springs: 8 damage.",
                MustContain = ["[SerializeField] private int _damage = 8;", "[SerializeField] private string _kind = \"spike\";", "{_kind}", "{_damage}"],
                MustNotContain = ["8 damage", "spike trap"],
                Hint = "Each field is the attribute, private, its type, its name with an underscore, and its value. The log puts both into one interpolated string.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Pit").AddComponent<Trap>();
                    Application.Run();

                    public class Trap : MonoBehaviour
                    {
                        [SerializeField] private int _damage = 8;
                        [SerializeField] private string _kind = "spike";

                        void Start()
                        {
                            Debug.Log($"A {_kind} trap springs: {_damage} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Max health and health",
                Prompt = """
                    Write a program with a script called `Beast` on a game object called `Grey Wolf`. Its max health is a setting, so it's a private serialized field `_maxHealth`, starting at 30. Its health is what happens in play, so it's a private field `_health` that isn't serialized. Awake sets `_health` to `_maxHealth`. A private method `TakeDamage(int damage)` takes the damage off, never below 0 (use Math.Max), and logs what's left. Start logs the health, then takes 12 damage, then 25:

                    ```text
                    The Grey Wolf has 30 health.
                    The Grey Wolf takes 12 damage: 18 left.
                    The Grey Wolf takes 25 damage: 0 left.
                    ```
                    """,
                ExpectedOutput = "The Grey Wolf has 30 health.\nThe Grey Wolf takes 12 damage: 18 left.\nThe Grey Wolf takes 25 damage: 0 left.",
                MustContain = ["[SerializeField] private int _maxHealth = 30;", "private int _health;", "_health = _maxHealth;", "Math.Max(", "private void TakeDamage(int damage)"],
                MustNotContain = ["[SerializeField] private int _health", "18 left", "0 left"],
                Hint = "In TakeDamage: `_health = Math.Max(0, _health - damage);`, then the log. In Unity, Awake already sees the Inspector's max health, so it's the place to fill `_health`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Grey Wolf").AddComponent<Beast>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 30;
                        private int _health;

                        void Awake()
                        {
                            _health = _maxHealth;
                        }

                        void Start()
                        {
                            Debug.Log($"The {name} has {_health} health.");
                            TakeDamage(12);
                            TakeDamage(25);
                        }

                        private void TakeDamage(int damage)
                        {
                            _health = Math.Max(0, _health - damage);
                            Debug.Log($"The {name} takes {damage} damage: {_health} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Close the shrine's case",
                Prompt = """
                    The Shrine's two values are public fields, so the Pilgrim could change them. Make them private serialized fields called `_days` and `_blessing`, with the same initial values, and give Shrine read-only properties `Days` and `Blessing` for the Pilgrim to read. The Pilgrim needn't change at all. It still logs:

                    ```text
                    Ayla kneels at the shrine: Swiftness for 3 days.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<Shrine>();
                    ayla.AddComponent<Pilgrim>();
                    Application.Run();

                    public class Shrine : MonoBehaviour
                    {
                        public int Days = 3;
                        public string Blessing = "Swiftness";
                    }

                    public class Pilgrim : MonoBehaviour
                    {
                        void Start()
                        {
                            Shrine? shrine = GetComponent<Shrine>();
                            if (shrine == null)
                            {
                                return;
                            }

                            Debug.Log($"{name} kneels at the shrine: {shrine.Blessing} for {shrine.Days} days.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla kneels at the shrine: Swiftness for 3 days.",
                MustContain = ["[SerializeField] private int _days = 3;", "[SerializeField] private string _blessing = \"Swiftness\";", "public int Days => _days;", "public string Blessing => _blessing;"],
                MustNotContain = ["public int Days = 3;", "public string Blessing = "],
                Hint = "Each public field becomes two lines: the private serialized field, and a property with => that gives it back. The names Days and Blessing stay, so Pilgrim's code still works.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<Shrine>();
                    ayla.AddComponent<Pilgrim>();
                    Application.Run();

                    public class Shrine : MonoBehaviour
                    {
                        [SerializeField] private int _days = 3;
                        [SerializeField] private string _blessing = "Swiftness";

                        public int Days => _days;

                        public string Blessing => _blessing;
                    }

                    public class Pilgrim : MonoBehaviour
                    {
                        void Start()
                        {
                            Shrine? shrine = GetComponent<Shrine>();
                            if (shrine == null)
                            {
                                return;
                            }

                            Debug.Log($"{name} kneels at the shrine: {shrine.Blessing} for {shrine.Days} days.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The troll's takings",
                Prompt = """
                    Write a program with a script called `Troll` on a game object called `Bridge Troll`. Its toll is a private serialized field `_toll`, starting at 3; what it has earned is a private field `_earned`, not serialized. Start goes through these travellers with a foreach:

                    ```
                    (string Name, int Gold)[] travellers = [("Ayla", 10), ("Brom", 2), ("Cora", 5)];
                    ```

                    A traveller with enough gold pays the toll, which is added to `_earned`; one without turns back. Then Start logs what was earned:

                    ```text
                    Ayla pays 3 gold.
                    Brom can't pay, and turns back.
                    Cora pays 3 gold.
                    The Bridge Troll earned 6 gold.
                    ```
                    """,
                ExpectedOutput = "Ayla pays 3 gold.\nBrom can't pay, and turns back.\nCora pays 3 gold.\nThe Bridge Troll earned 6 gold.",
                MustContain = ["[SerializeField] private int _toll = 3;", "private int _earned;", "foreach", "_earned += _toll;", "{name}"],
                MustNotContain = ["earned 6", "pays 3"],
                Hint = "Inside the foreach: `if (traveller.Gold >= _toll)`, add the toll to `_earned` and log the payment; else log that they turn back.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bridge Troll").AddComponent<Troll>();
                    Application.Run();

                    public class Troll : MonoBehaviour
                    {
                        [SerializeField] private int _toll = 3;
                        private int _earned;

                        void Start()
                        {
                            (string Name, int Gold)[] travellers = [("Ayla", 10), ("Brom", 2), ("Cora", 5)];
                            foreach ((string Name, int Gold) traveller in travellers)
                            {
                                if (traveller.Gold >= _toll)
                                {
                                    _earned += _toll;
                                    Debug.Log($"{traveller.Name} pays {_toll} gold.");
                                }
                                else
                                {
                                    Debug.Log($"{traveller.Name} can't pay, and turns back.");
                                }
                            }

                            Debug.Log($"The {name} earned {_earned} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "No room at the inn",
                Prompt = """
                    Write a program with a script called `Inn` on a game object called `Sleeping Fox`. Its settings are private serialized fields: `_rooms`, starting at 2, and `_price`, starting at 1. What happens in play is in private fields that aren't serialized: `_taken` and `_takings`. A private method `bool TryRent(string guest)` lets a room if one is free, adding the price to the takings, and logs either way; it gives back whether it let one. Start tries Ayla, Brom and Cora, then logs the night's total:

                    ```text
                    Ayla takes a room for 1 gold.
                    Brom takes a room for 1 gold.
                    Sorry, Cora: the Sleeping Fox is full.
                    Rooms taken: 2 of 2. Takings: 2 gold.
                    ```
                    """,
                ExpectedOutput = "Ayla takes a room for 1 gold.\nBrom takes a room for 1 gold.\nSorry, Cora: the Sleeping Fox is full.\nRooms taken: 2 of 2. Takings: 2 gold.",
                MustContain = ["[SerializeField] private int _rooms = 2;", "[SerializeField] private int _price = 1;", "private int _taken;", "private int _takings;", "private bool TryRent(string guest)", "return true;", "return false;"],
                MustNotContain = ["2 of 2", "Takings: 2"],
                Hint = "TryRent starts with `if (_taken == _rooms)`: log the sorry, and return false. Otherwise add one to `_taken`, the price to `_takings`, log, and return true.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Sleeping Fox").AddComponent<Inn>();
                    Application.Run();

                    public class Inn : MonoBehaviour
                    {
                        [SerializeField] private int _rooms = 2;
                        [SerializeField] private int _price = 1;
                        private int _taken;
                        private int _takings;

                        void Start()
                        {
                            TryRent("Ayla");
                            TryRent("Brom");
                            TryRent("Cora");
                            Debug.Log($"Rooms taken: {_taken} of {_rooms}. Takings: {_takings} gold.");
                        }

                        private bool TryRent(string guest)
                        {
                            if (_taken == _rooms)
                            {
                                Debug.Log($"Sorry, {guest}: the {name} is full.");
                                return false;
                            }

                            _taken++;
                            _takings += _price;
                            Debug.Log($"{guest} takes a room for {_price} gold.");
                            return true;
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.5.2.pc1",
                Title = "A private field in the Inspector",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Troll, and give it the code below: the troll from the third example.
                    2. Choose GameObject > Create Empty, name it Bridge Troll, and add the Troll script.
                    3. Look at Troll (Script) in the Inspector.
                    4. Set Toll to 5, press Enter, and save the scene.
                    5. Make sure Clear on Play is on. Press Play, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class Troll : MonoBehaviour
                    {
                        [SerializeField] private int _toll = 3;
                        [SerializeField] private string _riddle = "What has roots nobody sees?";
                        private int _earned;

                        void Start()
                        {
                            Debug.Log($"The {name} asks: {_riddle}");
                            Charge("Ayla");
                            Charge("Brom");
                            Debug.Log($"Earned today: {_earned} gold.");
                        }

                        private void Charge(string traveller)
                        {
                            _earned += _toll;
                            Debug.Log($"{traveller} pays {_toll} gold.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Troll (Script) shows Toll, holding 3, and Riddle, holding the riddle: the underscores aren't in the labels, and there's nothing for `_earned`. After you set 5 and play, the Console window shows the riddle, `Ayla pays 5 gold.`, `Brom pays 5 gold.` and `Earned today: 10 gold.`
                    """,
                Troubleshooting = """
                    - Toll or Riddle is missing: check that [SerializeField] is in front of it, spelt exactly, and that the file is saved.
                    - A red error about 'SerializedField': it's SerializeField, with no d.
                    - The Console window still says 3 gold: the 5 wasn't kept. Set it again in Edit mode and press Enter.
                    """,
            },
            new PcTask
            {
                Id = "5.5.2.pc2",
                Title = "Other scripts can't touch it",
                Steps = """
                    1. Make a MonoBehaviour Script called Traveller, with the code below, and save it.
                    2. Switch to Unity, and read the Console window.
                    3. Press Play, and see what Unity says.
                    4. In the Project window, right-click Traveller and choose Delete, then confirm. Check the Console window is clear again.

                    ```
                    using UnityEngine;

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Troll troll = FindAnyObjectByType<Troll>();
                            troll._toll = 0;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows a red error ending `error CS0122: 'Troll._toll' is inaccessible due to its protection level`. Unity won't enter Play mode while there's a compiler error, and says that all compiler errors have to be fixed first. Once Traveller is deleted, the error goes. The Inspector could set the toll; another script can't.
                    """,
                Troubleshooting = """
                    - There's no error: check that Troll's field is still private, and that Traveller is saved.
                    - Other red errors appear too: fix the first one first; the rest often follow from it.
                    - Delete isn't in the menu: right-click the script itself in the Project window, not an empty space.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.5.2.d1",
                Prompt = """
                    This won't build: **CS0122**, 'Troll._toll' is inaccessible due to its protection level. The set-up line was meant to give the troll a toll of 5, as typing 5 into the Inspector would. On your phone, the value in the code stands for the Inspector's, so give the field 5 there instead, and take the set-up line out. It should log:

                    ```text
                    The Bridge Troll asks 5 gold.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Troll troll = new GameObject("Bridge Troll").AddComponent<Troll>();
                    troll._toll = 5;
                    Application.Run();

                    public class Troll : MonoBehaviour
                    {
                        [SerializeField] private int _toll = 3;

                        void Start()
                        {
                            Debug.Log($"The {name} asks {_toll} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "The Bridge Troll asks 5 gold.",
                Hint = "The set-up lines are code outside Troll, so they can't reach a private field. Change the 3 in the field to 5.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bridge Troll").AddComponent<Troll>();
                    Application.Run();

                    public class Troll : MonoBehaviour
                    {
                        [SerializeField] private int _toll = 5;

                        void Start()
                        {
                            Debug.Log($"The {name} asks {_toll} gold.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.5.2.d2",
                Prompt = """
                    This won't build: **CS0246**, The type or namespace name 'SerializedField' could not be found. Fix it so it logs:

                    ```text
                    The Grey Wolf has 30 health.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Grey Wolf").AddComponent<Beast>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        [SerializedField] private int _maxHealth = 30;

                        void Start()
                        {
                            Debug.Log($"The {name} has {_maxHealth} health.");
                        }
                    }
                    """,
                ExpectedOutput = "The Grey Wolf has 30 health.",
                Hint = "Compare the attribute's name, letter by letter, with the lesson's.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Grey Wolf").AddComponent<Beast>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 30;

                        void Start()
                        {
                            Debug.Log($"The {name} has {_maxHealth} health.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does [SerializeField] do to a private field?",
                null,
                ["Unity saves it and shows it in the Inspector, and it stays private to other code", "It makes the field public", "It saves the field to a JSON file", "It stops the Inspector changing it"],
                0,
                "It's a message for Unity's serializer. C#'s private still applies to your code."),
            new QuizQuestion(
                "Why might you prefer [SerializeField] private to a public field?",
                null,
                ["Other scripts can't change it by mistake, but the Inspector can still set it", "It runs faster", "Public fields can't be saved", "The Inspector shows private fields more clearly"],
                0,
                "It keeps encapsulation: the script stays in charge of its own values."),
            new QuizQuestion(
                "How can another script read a [SerializeField] private field's value?",
                "[SerializeField] private int _maxHealth = 30;",
                ["Through a read-only property, such as public int MaxHealth => _maxHealth;", "By writing beast._maxHealth", "By adding [SerializeField] to the other script", "It can't, ever"],
                0,
                "A read-only property is a window: others can look, but not change it."),
            new QuizQuestion(
                "What label does the Inspector give a field called _toll?",
                null,
                ["Toll", "_toll", "_Toll", "toll"],
                0,
                "The Inspector leaves out a leading underscore, or m_, and starts the label with a capital."),
            new QuizQuestion(
                "On your phone, how do you try a different value for a [SerializeField] private field?",
                null,
                ["Change its value in the code, which stands for the Inspector's", "Set it in the set-up lines", "Set it in another script's Start", "You can't: it's only for Unity"],
                0,
                "The set-up lines can't reach a private field. The value in the code is the one the Inspector starts with."),
        ],
        RecapCards =
        [
            new RecapCard("5.5.2.c1", "What does [SerializeField] on a private field do?", "Unity saves it with the scene and shows it in the Inspector, while other code still can't use it."),
            new RecapCard("5.5.2.c2", "How do you let other scripts read a private serialized field?", "Add a read-only property, such as public int MaxHealth => _maxHealth;."),
            new RecapCard("5.5.2.c3", "Does [SerializeField] change how your code runs?", "No. It only changes what Unity saves and the Inspector shows."),
            new RecapCard("5.5.2.c4", "Why can't your phone's set-up lines set a [SerializeField] private field?", "They're code outside the script, and the field is private: CS0122. The value in the code stands for the Inspector's."),
        ],
    };

    private static LessonContent WhatUnityCanSave() => new()
    {
        LessonId = "5.5.3",
        Concept = """
            So far every serialized field has held a number or a string. A hero is more than that: a calling chosen from a list, a block of stats, a pack of things. Unity can save most types you'll want, but not all of them, and when it can't, it says nothing: the field just isn't saved, and the Inspector doesn't show it. This lesson is the list.

            **Serializable** means able to be saved by Unity: numbers, text, enums, Unity objects, arrays, lists, and classes and structs marked [Serializable].

            **Why you'd want it.** With the right types, a whole hero can be set up in the Inspector: pick Ranger from a drop-down, open a fold-out of stats and set each one, add things to the pack with a + button. And if a field won't appear in the Inspector, this list is the first place to look.

            Think of a courier who takes parcels of the shapes on their list. Anything else is left on the doorstep, and nobody tells you.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Ayla").AddComponent<Adventurer>();
            Application.Run();

            public enum Calling { Guardian, Ranger, Cleric }

            [System.Serializable]
            public class Stats
            {
                public int Might = 10;
                public int Vigour = 12;
            }

            public class Adventurer : MonoBehaviour
            {
                [SerializeField] private Calling _calling = Calling.Ranger;
                [SerializeField] private Stats _stats = new Stats();
                [SerializeField] private List<string> _pack = ["rope", "bread"];

                void Start()
                {
                    Debug.Log($"{name} the {_calling}: Might {_stats.Might}, Vigour {_stats.Vigour}");
                    Debug.Log($"Pack: {string.Join(", ", _pack)}");
                }
            }
            ```

            ```text
            Ayla the Ranger: Might 10, Vigour 12
            Pack: rope, bread
            ```

            **Piece by piece:**

            - `Calling` is an **enum** (lesson 1.16.1). The Inspector shows `_calling` as a drop-down of Guardian, Ranger and Cleric.
            - `[System.Serializable]` is an attribute from .NET that marks Stats as a class that can be saved. Unity saves its public fields as part of the script, and the Inspector shows `_stats` as a fold-out: a line with an arrow, which opens to show Might and Vigour.
            - `= new Stats()` gives the field a Stats to hold.
            - `_pack` is a List<string> (lesson 3.1.1). The Inspector shows it as a list with + and - buttons, to add and remove items.

            **Why System.** Serializable lives in the System namespace (lesson 1.18.4). Your phone's programs have `using System;` built in, as an implicit using (lesson 1.18.6), but Unity's scripts don't, so writing System. in front works in both, as Unity's own examples do.

            **What Unity can save.** A serialized field's type must be one of these:

            - numbers such as int, float and double; bool; string
            - enums
            - Unity's own types, and game objects, components and assets (lesson 5.5.6)
            - your own classes and structs marked [System.Serializable], as long as they aren't abstract
            - arrays and List<T> of any of those

            **What it can't.** Even when they're public, these are never saved or shown:

            - properties (lesson 5.5.4 has a way round)
            - static, const and readonly fields
            - a class or struct without [System.Serializable]
            - interfaces and abstract classes: to load the field, Unity has to make an object, and it can't tell which class to make. Unity has another attribute for these, [SerializeReference], which this course doesn't need.
            - arrays of arrays, multidimensional arrays, and lists of lists
            - a Dictionary. Unity 6's manual lists dictionaries among the things it can't save. Unity's newest manuals, for 6.6 and Unity 7, add dictionaries marked [SerializeField]; a list of [System.Serializable] pairs works in every version.

            To keep a public field out on purpose, mark it `[System.NonSerialized]`: it's neither saved nor shown.

            **On your phone.** Sharpen's Hierarchy view lists every public and [SerializeField] field, whatever its type, so it can't tell you what Unity would leave out: these lists can. It shows a [Serializable] class by its type's name, Stats, where the Inspector has a fold-out. Always give such a field something to hold, with `= new Stats()`. Unity makes one when the scene loads even if you don't, but your phone has no scene to load, so without it the field is null.

            **The rules:**

            1. A field is saved if it's public or [SerializeField], and its type is serializable.
            2. Mark your own classes and structs [System.Serializable].
            3. Numbers, bool, string, enums, Unity objects, and arrays and lists of them are serializable.
            4. Properties, static, const and readonly fields, interfaces, abstract classes and dictionaries aren't, except for the newest Unity's dictionaries.
            5. Unity leaves out what it can't save without a word: when a field's missing from the Inspector, check its type.

            **Common mistakes:**

            - Forgetting [System.Serializable] on your class: the field is silently missing from the Inspector.
            - Writing `[Serializable]` in a Unity script, with no `using System;`: **CS0246**, The type or namespace name 'Serializable' could not be found, and the same for 'SerializableAttribute'. Write `[System.Serializable]`.
            - A public readonly or static field you expect to set in the Inspector. It never appears.
            - A Dictionary for a shop's prices, in Unity 6. Use a list of [System.Serializable] entries instead.
            """,
        UnderTheHood = """
            **Saved inline.** Unity saves a [Serializable] class's fields as part of the script that holds it, under the field's name, a step further in, in the scene file:

            ```text
            _stats:
              Might: 10
              Vigour: 12
            ```

            Unity's manual calls this inline serialization. It means each field holds its own copy: two fields holding the same Stats are saved, and loaded, as two separate Stats. And it means a field of your class is never null after loading, because Unity makes a Stats to put the saved values into.

            **Base classes.** For a class that inherits from another (lesson 2.8.1), mark both [System.Serializable], and the base class's fields are saved along with the class's own. But Unity saves what the field's type says, not what it holds: put a Fireball, a class that inherits from Spell, into a Spell field, and Unity saves only Spell's fields, and loads a plain Spell. That's what [SerializeReference] is for.

            **Unity's own types.** Unity's built-in types, such as the colours and the vectors that positions are made of (Part 6), are serializable too.
            """,
        Examples =
        [
            new WorkedExample(
                "A calling, stats and a pack",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Adventurer>();
                Application.Run();

                public enum Calling { Guardian, Ranger, Cleric }

                [System.Serializable]
                public class Stats
                {
                    public int Might = 10;
                    public int Vigour = 12;
                }

                public class Adventurer : MonoBehaviour
                {
                    [SerializeField] private Calling _calling = Calling.Ranger;
                    [SerializeField] private Stats _stats = new Stats();
                    [SerializeField] private List<string> _pack = ["rope", "bread"];

                    void Start()
                    {
                        Debug.Log($"{name} the {_calling}: Might {_stats.Might}, Vigour {_stats.Vigour}");
                        Debug.Log($"Pack: {string.Join(", ", _pack)}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla the Ranger: Might 10, Vigour 12
                Pack: rope, bread
                ```

                Three serializable types: an enum, a class marked [System.Serializable], and a list of strings. In Unity's Inspector, that's a drop-down, a fold-out and a list with + and - buttons.

                **Try this:** pause it in Start, open the Hierarchy view, tap Continue and tap Ayla. Adventurer lists `_calling` Ranger, `_stats` Stats and `_pack` [rope, bread].
                """),
            new WorkedExample(
                "A loot table",
                """
                using Sharpen.Engine;

                new GameObject("Grey Wolf").AddComponent<LootTable>();
                Application.Run();

                [System.Serializable]
                public class Drop
                {
                    public string Item = "";
                    public int Chance;
                }

                public class LootTable : MonoBehaviour
                {
                    [SerializeField] private Drop[] _drops =
                    [
                        new Drop { Item = "Wolf Pelt", Chance = 70 },
                        new Drop { Item = "Fang", Chance = 25 },
                        new Drop { Item = "Silver Tooth", Chance = 5 },
                    ];

                    void Start()
                    {
                        Debug.Log($"The {name} can drop:");
                        foreach (Drop drop in _drops)
                        {
                            Debug.Log($"- {drop.Item} ({drop.Chance}%)");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The Grey Wolf can drop:
                - Wolf Pelt (70%)
                - Fang (25%)
                - Silver Tooth (5%)
                ```

                An array of a serializable class is serializable, so in Unity each row of the loot table could be set in the Inspector: the list shows Element 0, Element 1 and Element 2, each opening to an Item and a Chance. A beast drops goods it could carry, never gold.

                Each Drop is made with an object initializer (lesson 2.4.5). `Item = ""` gives the string a value, as nullable reference types want; Chance starts at 0, an int's default.

                **Try this:** add a fourth drop, `Torn Ear` at 0%, and see it listed.
                """),
            new WorkedExample(
                "What Unity leaves out",
                """
                using Sharpen.Engine;

                new GameObject("Market Stall").AddComponent<Stall>();
                Application.Run();

                public class Stall : MonoBehaviour
                {
                    public const int Tax = 1;
                    public static int StallsInTown = 3;
                    public readonly string Owner = "Brom";
                    public Dictionary<string, int> Prices = new() { ["bread"] = 2, ["ale"] = 1 };
                    public int Coins = 12;

                    public int Stock { get; set; } = 4;

                    void Start()
                    {
                        Debug.Log($"{Owner}'s stall, one of {StallsInTown}: {Stock} things, {Coins} coins, tax {Tax}.");
                        Debug.Log($"Bread costs {Prices["bread"]} gold.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Brom's stall, one of 3: 4 things, 12 coins, tax 1.
                Bread costs 2 gold.
                ```

                Everything works in code, and everything here is public. But of the six, Unity 6 saves and shows only Coins: Tax is const, StallsInTown static, Owner readonly, Stock a property, and Prices a Dictionary.

                **Try this:** look at Stall in the Hierarchy view. It lists Prices as well as Coins, because Sharpen shows every public field whatever its type. Unity's Inspector, in Unity 6, shows only Coins.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Scout").AddComponent<Ranger>();
                Application.Run();

                public class Ranger : MonoBehaviour
                {
                    public float Speed = 1.5f;
                    public static int Rangers = 4;
                    public List<string> Pack = ["rope"];

                    public int Arrows { get; set; } = 20;

                    void Start()
                    {
                        Debug.Log($"{Speed} {Rangers} {Pack.Count} {Arrows}");
                    }
                }
                """,
                "Which of Ranger's values would Unity save and show?",
                ["Speed and Pack", "Speed, Pack and Arrows", "All four", "Only Speed"],
                0,
                "A float and a List<string> are serializable. A static field belongs to no game object, and a property isn't a field."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Brom").AddComponent<Hero>();
                Application.Run();

                public class Purse
                {
                    public int Gold = 5;
                }

                public class Hero : MonoBehaviour
                {
                    public Purse Wallet = new Purse();

                    void Start()
                    {
                        Debug.Log(Wallet.Gold);
                    }
                }
                """,
                "In Unity, what would Hero's Inspector show for Wallet?",
                ["Nothing: Purse isn't marked [System.Serializable]", "A fold-out holding Gold", "A box holding 5", "A red error in the Console window"],
                0,
                "Unity silently leaves out a class without [System.Serializable]. The code still works, and logs 5."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Adventurer cora = new GameObject("Cora").AddComponent<Adventurer>();
                cora.Pack.Add("lantern");
                Application.Run();

                public class Adventurer : MonoBehaviour
                {
                    public List<string> Pack = ["rope", "bread"];

                    void Start()
                    {
                        Debug.Log($"{name} carries {Pack.Count} things.");
                    }
                }
                """,
                "What does this print?",
                ["Cora carries 3 things.", "Cora carries 2 things.", "Cora carries 1 things.", "It doesn't compile: a serialized list can't be changed in code"],
                0,
                "The list starts with two items, and the set-up line adds a third, as pressing + in the Inspector would."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.5.3.e1",
                Tier = ExerciseTier.Core,
                Title = "A purse Unity can save",
                Prompt = """
                    Unity would leave Brom's purse out of the Inspector, because the Purse class isn't marked as serializable. Mark it, so Unity would save it. It still logs:

                    ```text
                    Brom has 5 gold and 3 silver.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Hero>();
                    Application.Run();

                    public class Purse
                    {
                        public int Gold = 5;
                        public int Silver = 3;
                    }

                    public class Hero : MonoBehaviour
                    {
                        [SerializeField] private Purse _purse = new Purse();

                        void Start()
                        {
                            Debug.Log($"{name} has {_purse.Gold} gold and {_purse.Silver} silver.");
                        }
                    }
                    """,
                ExpectedOutput = "Brom has 5 gold and 3 silver.",
                MustContain = ["Serializable]"],
                Hint = "The attribute goes on the line just above `public class Purse`. Write it as Unity's examples do: `[System.Serializable]`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Hero>();
                    Application.Run();

                    [System.Serializable]
                    public class Purse
                    {
                        public int Gold = 5;
                        public int Silver = 3;
                    }

                    public class Hero : MonoBehaviour
                    {
                        [SerializeField] private Purse _purse = new Purse();

                        void Start()
                        {
                            Debug.Log($"{name} has {_purse.Gold} gold and {_purse.Silver} silver.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A relic's rarity",
                Prompt = """
                    Write a program with an enum `Rarity` with the values Common, Uncommon, Rare and Epic, and a script called `Relic` on a game object called `Moon Brooch`. Relic has a private serialized field `_rarity`, starting at Rare. Start logs:

                    ```text
                    The Moon Brooch is Rare.
                    ```
                    """,
                ExpectedOutput = "The Moon Brooch is Rare.",
                MustContain = ["enum Rarity", "[SerializeField] private Rarity _rarity = Rarity.Rare;", "{_rarity}", "{name}"],
                MustNotContain = ["is Rare"],
                Hint = "Declare the enum after the set-up lines, beside the class. An enum value in an interpolated string is written as its name.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Moon Brooch").AddComponent<Relic>();
                    Application.Run();

                    public enum Rarity { Common, Uncommon, Rare, Epic }

                    public class Relic : MonoBehaviour
                    {
                        [SerializeField] private Rarity _rarity = Rarity.Rare;

                        void Start()
                        {
                            Debug.Log($"The {name} is {_rarity}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Brom's stat block",
                Prompt = """
                    Write a program with a class `Stats`, marked as serializable, with three public int fields, `Might`, `Finesse` and `Vigour`, each starting at 10. A script called `Adventurer` on a game object called `Brom` has a private serialized field `_stats`, holding a Stats made with an object initializer: Might 14, Finesse 9 and Vigour 13. Start logs:

                    ```text
                    Brom: Might 14, Finesse 9, Vigour 13
                    ```
                    """,
                ExpectedOutput = "Brom: Might 14, Finesse 9, Vigour 13",
                MustContain = ["Serializable]", "public class Stats", "public int Might = 10;", "[SerializeField] private Stats _stats = new Stats", "_stats.Might", "_stats.Finesse", "_stats.Vigour"],
                MustNotContain = ["Might 14", "Vigour 13"],
                Hint = "`[SerializeField] private Stats _stats = new Stats { Might = 14, Finesse = 9, Vigour = 13 };`",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Adventurer>();
                    Application.Run();

                    [System.Serializable]
                    public class Stats
                    {
                        public int Might = 10;
                        public int Finesse = 10;
                        public int Vigour = 10;
                    }

                    public class Adventurer : MonoBehaviour
                    {
                        [SerializeField] private Stats _stats = new Stats { Might = 14, Finesse = 9, Vigour = 13 };

                        void Start()
                        {
                            Debug.Log($"{name}: Might {_stats.Might}, Finesse {_stats.Finesse}, Vigour {_stats.Vigour}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.3.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: what's in the pack",
                Prompt = """
                    Without looking back, write a program with a script called `Pack` on a game object called `Ayla`. Pack has a private serialized `List<string>` called `_items`, holding rope, torch and bread, and a private serialized int array called `_weights`, holding 2, 1 and 1. Start logs how many things there are and what they are, then their total weight:

                    ```text
                    Ayla carries 3 things: rope, torch, bread
                    Total weight: 4
                    ```
                    """,
                ExpectedOutput = "Ayla carries 3 things: rope, torch, bread\nTotal weight: 4",
                MustContain = ["[SerializeField] private List<string> _items", "[SerializeField] private int[] _weights", "string.Join(", "_items.Count"],
                MustNotContain = ["rope, torch, bread", "weight: 4"],
                Hint = "`string.Join(\", \", _items)` gives the names. Add the weights with a foreach, or with Sum (lesson 3.8.7).",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Pack>();
                    Application.Run();

                    public class Pack : MonoBehaviour
                    {
                        [SerializeField] private List<string> _items = ["rope", "torch", "bread"];
                        [SerializeField] private int[] _weights = [2, 1, 1];

                        void Start()
                        {
                            Debug.Log($"{name} carries {_items.Count} things: {string.Join(", ", _items)}");
                            Debug.Log($"Total weight: {_weights.Sum()}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The cave bear's loot",
                Prompt = """
                    Write a program with a class `Drop`, marked as serializable, with a string `Item` (starting at `""`) and an int `Chance`. A script called `LootTable` on a game object called `Cave Bear` has a private serialized array `_drops` of four drops: Bear Pelt 60, Claw 30, Honeycomb 9 and Amber Eye 1. Start logs how many drops there are, each drop with a foreach, then the most likely one, found with MaxBy (lesson 3.8.7):

                    ```text
                    Cave Bear: 4 drops
                    - Bear Pelt (60%)
                    - Claw (30%)
                    - Honeycomb (9%)
                    - Amber Eye (1%)
                    Most likely: Bear Pelt
                    ```
                    """,
                ExpectedOutput = "Cave Bear: 4 drops\n- Bear Pelt (60%)\n- Claw (30%)\n- Honeycomb (9%)\n- Amber Eye (1%)\nMost likely: Bear Pelt",
                MustContain = ["Serializable]", "public class Drop", "[SerializeField] private Drop[] _drops", "foreach", "MaxBy("],
                MustNotContain = ["(60%)", "Most likely: Bear Pelt"],
                Hint = "`_drops.MaxBy(drop => drop.Chance)` gives the drop with the highest chance. It could be null for an empty array, so use `?.Item`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cave Bear").AddComponent<LootTable>();
                    Application.Run();

                    [System.Serializable]
                    public class Drop
                    {
                        public string Item = "";
                        public int Chance;
                    }

                    public class LootTable : MonoBehaviour
                    {
                        [SerializeField] private Drop[] _drops =
                        [
                            new Drop { Item = "Bear Pelt", Chance = 60 },
                            new Drop { Item = "Claw", Chance = 30 },
                            new Drop { Item = "Honeycomb", Chance = 9 },
                            new Drop { Item = "Amber Eye", Chance = 1 },
                        ];

                        void Start()
                        {
                            Debug.Log($"{name}: {_drops.Length} drops");
                            foreach (Drop drop in _drops)
                            {
                                Debug.Log($"- {drop.Item} ({drop.Chance}%)");
                            }

                            Debug.Log($"Most likely: {_drops.MaxBy(drop => drop.Chance)?.Item}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Prices Unity 6 can save",
                Prompt = """
                    Unity 6 can't save the smithy's Dictionary of prices. Replace it with a private serialized `List<Price>`, called `_prices`, of a class `Price` marked as serializable, with a string `Item` (starting at `""`) and an int `Gold`. Rewrite PriceOf to search the list with a foreach, giving back 0 for an item that isn't there. It still logs:

                    ```text
                    Iron Sword: 12 gold
                    Shield: 8 gold
                    Bow: 0 gold
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Smithy").AddComponent<PriceList>();
                    Application.Run();

                    public class PriceList : MonoBehaviour
                    {
                        public Dictionary<string, int> Prices = new() { ["Iron Sword"] = 12, ["Shield"] = 8 };

                        void Start()
                        {
                            Debug.Log($"Iron Sword: {PriceOf("Iron Sword")} gold");
                            Debug.Log($"Shield: {PriceOf("Shield")} gold");
                            Debug.Log($"Bow: {PriceOf("Bow")} gold");
                        }

                        private int PriceOf(string item) => Prices.TryGetValue(item, out int gold) ? gold : 0;
                    }
                    """,
                ExpectedOutput = "Iron Sword: 12 gold\nShield: 8 gold\nBow: 0 gold",
                MustContain = ["Serializable]", "public class Price", "[SerializeField] private List<Price> _prices", "foreach"],
                MustNotContain = ["Dictionary"],
                Hint = "Make the list with two Price objects, using object initializers. PriceOf goes through it, returns `price.Gold` when `price.Item == item`, and returns 0 after the loop.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Smithy").AddComponent<PriceList>();
                    Application.Run();

                    [System.Serializable]
                    public class Price
                    {
                        public string Item = "";
                        public int Gold;
                    }

                    public class PriceList : MonoBehaviour
                    {
                        [SerializeField] private List<Price> _prices =
                        [
                            new Price { Item = "Iron Sword", Gold = 12 },
                            new Price { Item = "Shield", Gold = 8 },
                        ];

                        void Start()
                        {
                            Debug.Log($"Iron Sword: {PriceOf("Iron Sword")} gold");
                            Debug.Log($"Shield: {PriceOf("Shield")} gold");
                            Debug.Log($"Bow: {PriceOf("Bow")} gold");
                        }

                        private int PriceOf(string item)
                        {
                            foreach (Price price in _prices)
                            {
                                if (price.Item == item)
                                {
                                    return price.Gold;
                                }
                            }

                            return 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Stats that work out health",
                Prompt = """
                    In Emberfall, health is 50, plus 14 for each level, plus 10 for each point of Vigour. Write a program with a class `Stats`, marked as serializable, with a public int `Vigour` starting at 10 and a method `public int MaxHealth(int level)` that works out the health. Unity saves Stats' fields; its method is just code. A script called `Hero` on a game object called `Cora` has two private serialized fields: `_level`, starting at 4, and `_stats`, a Stats with Vigour 11. Start logs:

                    ```text
                    Cora, level 4: 216 health
                    ```
                    """,
                ExpectedOutput = "Cora, level 4: 216 health",
                MustContain = ["Serializable]", "public int MaxHealth(int level)", "[SerializeField] private int _level = 4;", "[SerializeField] private Stats _stats", "_stats.MaxHealth(_level)"],
                MustNotContain = ["216"],
                Hint = "`public int MaxHealth(int level) => 50 + level * 14 + Vigour * 10;` inside Stats, and `new Stats { Vigour = 11 }` for the field.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cora").AddComponent<Hero>();
                    Application.Run();

                    [System.Serializable]
                    public class Stats
                    {
                        public int Vigour = 10;

                        public int MaxHealth(int level) => 50 + level * 14 + Vigour * 10;
                    }

                    public class Hero : MonoBehaviour
                    {
                        [SerializeField] private int _level = 4;
                        [SerializeField] private Stats _stats = new Stats { Vigour = 11 };

                        void Start()
                        {
                            Debug.Log($"{name}, level {_level}: {_stats.MaxHealth(_level)} health");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bestiary",
                Prompt = """
                    Write a program with an enum `Family` (Beast, Undead, Spirit), and a class `Foe`, marked as serializable, with a string `Name` (starting at `""`), an int `Health` and a Family `Kind`. A script called `Bestiary` on a game object called `Bestiary` has a private serialized `List<Foe>` called `_foes`:

                    ```text
                    Grey Wolf, 40, Beast
                    Barrow Wight, 85, Undead
                    Cave Bear, 90, Beast
                    Marsh Wisp, 30, Spirit
                    Skeleton, 50, Undead
                    ```

                    Start logs how many foes there are; then, with Where and OrderBy (unit 3.8), the foes with 50 health or more, weakest first; then how many are Undead:

                    ```text
                    Bestiary: 5 foes
                    Tough foes, weakest first:
                    - Skeleton (Undead): 50
                    - Barrow Wight (Undead): 85
                    - Cave Bear (Beast): 90
                    Undead: 2
                    ```
                    """,
                ExpectedOutput = "Bestiary: 5 foes\nTough foes, weakest first:\n- Skeleton (Undead): 50\n- Barrow Wight (Undead): 85\n- Cave Bear (Beast): 90\nUndead: 2",
                MustContain = ["enum Family", "Serializable]", "public class Foe", "[SerializeField] private List<Foe> _foes", ".Where(", ".OrderBy("],
                MustNotContain = ["- Skeleton", "Undead: 2"],
                Hint = "`_foes.Where(foe => foe.Health >= 50).OrderBy(foe => foe.Health)` gives the tough ones in order. `_foes.Count(foe => foe.Kind == Family.Undead)` counts the undead.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bestiary").AddComponent<Bestiary>();
                    Application.Run();

                    public enum Family { Beast, Undead, Spirit }

                    [System.Serializable]
                    public class Foe
                    {
                        public string Name = "";
                        public int Health;
                        public Family Kind;
                    }

                    public class Bestiary : MonoBehaviour
                    {
                        [SerializeField] private List<Foe> _foes =
                        [
                            new Foe { Name = "Grey Wolf", Health = 40, Kind = Family.Beast },
                            new Foe { Name = "Barrow Wight", Health = 85, Kind = Family.Undead },
                            new Foe { Name = "Cave Bear", Health = 90, Kind = Family.Beast },
                            new Foe { Name = "Marsh Wisp", Health = 30, Kind = Family.Spirit },
                            new Foe { Name = "Skeleton", Health = 50, Kind = Family.Undead },
                        ];

                        void Start()
                        {
                            Debug.Log($"{name}: {_foes.Count} foes");
                            Debug.Log("Tough foes, weakest first:");
                            foreach (Foe foe in _foes.Where(foe => foe.Health >= 50).OrderBy(foe => foe.Health))
                            {
                                Debug.Log($"- {foe.Name} ({foe.Kind}): {foe.Health}");
                            }

                            Debug.Log($"Undead: {_foes.Count(foe => foe.Kind == Family.Undead)}");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.5.3.pc1",
                Title = "A drop-down, a fold-out and a list",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Adventurer, with the code below. It holds the enum and the Stats class as well as the script, which Unity allows, as long as the script's class has the file's name. The list starts empty, for you to fill in the Inspector.
                    2. Choose GameObject > Create Empty, name it Ayla, and add the Adventurer script.
                    3. In the Inspector, choose Cleric from Calling's drop-down.
                    4. Click the arrow beside Stats to open it, and set Might to 14.
                    5. Under Pack, click + twice. Type rope into Element 0 and bread into Element 1. Save the scene.
                    6. Press Play, read the Console window, and stop.

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class Stats
                    {
                        public int Might = 10;
                        public int Vigour = 12;
                    }

                    public class Adventurer : MonoBehaviour
                    {
                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private Stats _stats = new Stats();
                        [SerializeField] private List<string> _pack = new List<string>();

                        void Start()
                        {
                            Debug.Log($"{name} the {_calling}: Might {_stats.Might}, Vigour {_stats.Vigour}");
                            Debug.Log($"Pack: {string.Join(", ", _pack)}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Adventurer (Script) shows Calling as a drop-down, Stats as a fold-out holding Might and Vigour, and Pack as a list with + and - buttons. When you play, the Console window shows `Ayla the Cleric: Might 14, Vigour 12` and `Pack: rope, bread`.
                    """,
                Troubleshooting = """
                    - There's no Stats in the Inspector: the class is missing `[System.Serializable]`, or it has a typo.
                    - `The type or namespace name 'List<>' could not be found`: add `using System.Collections.Generic;` at the top.
                    - An error about 'Serializable' could not be found: you wrote `[Serializable]` without System. in front.
                    - Pack shows `Pack: ` with nothing after it: the items weren't added in Edit mode, or the scene wasn't saved before you played. Add them again.
                    """,
            },
            new PcTask
            {
                Id = "5.5.3.pc2",
                Title = "What Unity leaves out",
                Steps = """
                    1. Make a MonoBehaviour Script called Stall, with the code below: the stall from the third example, as Unity has it.
                    2. Choose GameObject > Create Empty, name it Market Stall, and add the Stall script.
                    3. Read Stall (Script) in the Inspector.
                    4. Press Play, read the Console window, and stop.

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    public class Stall : MonoBehaviour
                    {
                        public const int Tax = 1;
                        public static int StallsInTown = 3;
                        public readonly string Owner = "Brom";
                        public Dictionary<string, int> Prices = new Dictionary<string, int>();
                        public int Coins = 12;

                        public int Stock { get; set; } = 4;

                        void Start()
                        {
                            Debug.Log($"{Owner}'s stall, one of {StallsInTown}: {Stock} things, {Coins} coins, tax {Tax}.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Of all six public members, the Inspector shows only Coins, holding 12. There's no error or warning about the rest. When you play, the Console window shows `Brom's stall, one of 3: 4 things, 12 coins, tax 1.`: everything works in code, but only Coins could be set in the Inspector.
                    """,
                Troubleshooting = """
                    - Stock is shown: it was typed as a field, `public int Stock = 4;`. It's meant to be a property, with { get; set; }.
                    - A red error about Dictionary: add `using System.Collections.Generic;` at the top.
                    - Coins isn't shown either: the file has an error, or isn't saved. Fix the first red error in the Console window.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.5.3.d1",
                Prompt = """
                    This should log `Brom: Might 10`, but on your phone it logs a NullReferenceException instead. In Unity it would work, because Unity makes a Stats when the scene loads; your phone has no scene to load. Fix it so it works on both.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Adventurer>();
                    Application.Run();

                    [System.Serializable]
                    public class Stats
                    {
                        public int Might = 10;
                    }

                    public class Adventurer : MonoBehaviour
                    {
                        [SerializeField] private Stats _stats;

                        void Start()
                        {
                            Debug.Log($"{name}: Might {_stats.Might}");
                        }
                    }
                    """,
                ExpectedOutput = "Brom: Might 10",
                Hint = "A field of a class starts as null unless it's given an object. Give `_stats` one where it's declared.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Adventurer>();
                    Application.Run();

                    [System.Serializable]
                    public class Stats
                    {
                        public int Might = 10;
                    }

                    public class Adventurer : MonoBehaviour
                    {
                        [SerializeField] private Stats _stats = new Stats();

                        void Start()
                        {
                            Debug.Log($"{name}: Might {_stats.Might}");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.5.3.d2",
                Prompt = """
                    This won't build: **CS0246**, The type or namespace name 'Serialisable' could not be found. Fix it so it logs:

                    ```text
                    Cora has 7 gold.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Cora").AddComponent<Hero>();
                    Application.Run();

                    [Serialisable]
                    public class Purse
                    {
                        public int Gold = 7;
                    }

                    public class Hero : MonoBehaviour
                    {
                        [SerializeField] private Purse _purse = new Purse();

                        void Start()
                        {
                            Debug.Log($"{name} has {_purse.Gold} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "Cora has 7 gold.",
                Hint = "C# and Unity spell their names the American way, whatever the course's spelling. Check the attribute's name.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cora").AddComponent<Hero>();
                    Application.Run();

                    [System.Serializable]
                    public class Purse
                    {
                        public int Gold = 7;
                    }

                    public class Hero : MonoBehaviour
                    {
                        [SerializeField] private Purse _purse = new Purse();

                        void Start()
                        {
                            Debug.Log($"{name} has {_purse.Gold} gold.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a class of your own serializable?",
                null,
                ["Marking it [System.Serializable], and not making it abstract", "Making every field public", "Giving it a constructor", "Putting it in its own file"],
                0,
                "Unity saves a class's fields inline only if the class is marked [System.Serializable]."),
            new QuizQuestion(
                "Which of these can Unity save?",
                null,
                ["public List<string> Pack;", "public static int Count;", "public readonly int Level = 1;", "public int Gold { get; set; }"],
                0,
                "A List of strings is serializable. Static and readonly fields, and properties, are never saved."),
            new QuizQuestion(
                "Why can't Unity save a field whose type is an interface?",
                null,
                ["To load it, Unity has to make an object, and an interface doesn't say which class to make", "Interfaces can't have fields", "Interfaces are always null", "It can, if the field is public"],
                0,
                "Unity needs a concrete class to make and fill in. [SerializeReference] handles that case, but this course doesn't need it."),
            new QuizQuestion(
                "In a Unity script, why write [System.Serializable] rather than [Serializable]?",
                null,
                ["Unity scripts have no using System; at the top, so System. finds it", "Unity's own Serializable works differently", "[Serializable] is for structs only", "It runs faster"],
                0,
                "Your phone's programs have using System; built in. Unity scripts don't, so [Serializable] alone is CS0246 there."),
            new QuizQuestion(
                "A field you made public isn't in the Inspector, and there's no error. What's the first thing to check?",
                null,
                ["Whether its type is one Unity can serialize", "Whether the Console window is open", "Whether the game object is active", "Whether the field has a comment"],
                0,
                "Unity leaves out what it can't save without a word. A class without [System.Serializable], or a Dictionary in Unity 6, is the usual reason."),
        ],
        RecapCards =
        [
            new RecapCard("5.5.3.c1", "What types can Unity save?", "Numbers, bool, string, enums, Unity objects, your [System.Serializable] classes and structs, and arrays and lists of those."),
            new RecapCard("5.5.3.c2", "What can't Unity save, even public?", "Properties, static, const and readonly fields, interfaces, abstract classes, nested collections, and dictionaries in Unity 6."),
            new RecapCard("5.5.3.c3", "How does the Inspector show an enum, a [Serializable] class and a list?", "A drop-down, a fold-out with its fields inside, and a list with + and - buttons."),
            new RecapCard("5.5.3.c4", "Why give a [Serializable] class field = new Stats() in the code?", "Unity makes one when the scene loads, but your phone doesn't, so without it the field is null there."),
        ],
    };

    private static LessonContent PropertiesAndFieldSerializeField() => new()
    {
        LessonId = "5.5.4",
        Concept = """
            Lesson 5.5.2's habit takes two lines for every value: a private field for Unity, and a property for everyone else.

            ```
            [SerializeField] private int _maxHealth = 30;
            public int MaxHealth => _maxHealth;
            ```

            An **auto-property** (lesson 2.3.3) does the same job in one line: `public int MaxHealth { get; private set; } = 30;`. But Unity doesn't save properties. It saves fields, and every auto-property has one: the **backing field** C# makes for it, out of sight (lesson 2.3.2). So you put [SerializeField] on that.

            An **attribute target** is a word before an attribute saying what it goes on, such as field: in [field: SerializeField], which puts it on a property's hidden field. You met one in lesson 4.8.5: property: on a record's parameter.

            **Why you'd want it.** One line for each value. The Inspector shows it, other scripts can read it, and only the script itself can change it.

            Think of a hotel's front desk. A parcel handed in at the desk stays at the desk, unless it says "for room 12". field: is the "for room 12": it sends the attribute past the property to the field behind it.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Grey Wolf").AddComponent<Beast>();
            Application.Run();

            public class Beast : MonoBehaviour
            {
                [field: SerializeField] public int MaxHealth { get; private set; } = 30;

                void Start()
                {
                    Debug.Log($"The {name} has {MaxHealth} health.");
                }
            }
            ```

            ```text
            The Grey Wolf has 30 health.
            ```

            **Piece by piece:**

            - `public int MaxHealth { get; private set; }` is an auto-property: anyone can read it, and only Beast can set it.
            - `field:` is the attribute target. The attribute goes on the backing field, not the property.
            - `[field: SerializeField]` makes Unity save that field and show it, labelled Max Health.
            - `= 30` is the property's initial value, which goes into the backing field: the value the Inspector starts with.

            **Only on auto-properties.** A property with its own get, such as `public int MaxHealth => _maxHealth;`, has no hidden field, so field: has nothing to reach. The compiler gives warning **CS0657**, 'field' is not a valid attribute location for this declaration, and ignores the attribute. Keep lesson 5.5.2's two lines for a property like that.

            **On your phone.** private set keeps the set-up lines out, as [SerializeField] private did: `wolf.MaxHealth = 40;` is **CS0272**. So the value in the code stands for the Inspector's. With `{ get; set; }`, the set-up lines could set it, like a public field. The Hierarchy view shows the hidden field by its real name, `<MaxHealth>k__BackingField`, a name C# makes up so that your own code can never use it by accident. Unity's Inspector labels it Max Health.

            **Which to choose.** Both are common. [field: SerializeField] with private set is shortest when other scripts read the value. A [SerializeField] private field is simplest when only the script itself uses it.

            **The rules:**

            1. `[field: SerializeField]` on an auto-property makes Unity save its backing field.
            2. Give it `{ get; private set; }`, so other scripts can read it but not change it.
            3. It works only on auto-properties.
            4. field: is an attribute target; property: is another.

            **Common mistakes:**

            - Leaving out field: is **CS0592**, Attribute 'SerializeField' is not valid on this declaration type. It is only valid on 'field' declarations.
            - Putting it on a property with its own get: warning **CS0657**, and nothing is saved.
            - Setting it from the set-up lines when the set is private: **CS0272**, The property or indexer 'Beast.MaxHealth' cannot be used in this context because the set accessor is inaccessible.
            """,
        UnderTheHood = """
            **What C# makes.** For `public int MaxHealth { get; private set; } = 30;`, the compiler writes a private field called `<MaxHealth>k__BackingField`, starting at 30, and a get and a set that use it. Angle brackets aren't allowed in names you write, so it can never clash with yours. `[field: ...]` puts the attribute on that field. Unity's serializer then finds a private field with [SerializeField], just as in lesson 5.5.2, and saves it under that name.

            **The name matters.** Because the saved name comes from the property's name, renaming the property renames the field, and the value saved under the old name no longer matches it. Lesson 5.5.8 is about that.

            **Two serializers, one property.** JsonSerializer (lesson 4.8.3) saves public properties; Unity saves fields. A public auto-property with [field: SerializeField] is seen by both: JsonSerializer through the property, Unity through its backing field.

            **In Unity.** Attribute targets on an auto-property's field came in C# 7.3, well within Unity 6's C# 9, and Unity's manual shows `[field: SerializeField]` among its serialization rules.
            """,
        Examples =
        [
            new WorkedExample(
                "One line instead of two",
                """
                using Sharpen.Engine;

                new GameObject("Grey Wolf").AddComponent<Beast>();
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    [field: SerializeField] public int MaxHealth { get; private set; } = 30;

                    void Start()
                    {
                        Debug.Log($"The {name} has {MaxHealth} health.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Grey Wolf has 30 health.
                ```

                MaxHealth is a property, so other scripts read it the usual way, and its backing field is serialized, so in Unity the Inspector shows a Max Health box.

                **Try this:** pause it in Start, open the Hierarchy view, tap Continue and tap Grey Wolf. Beast lists `<MaxHealth>k__BackingField` 30: the hidden field, under its real name.
                """),
            new WorkedExample(
                "Settings, and what happens to them",
                """
                using Sharpen.Engine;

                new GameObject("Cave Bear").AddComponent<Beast>();
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    [field: SerializeField] public int MaxHealth { get; private set; } = 90;
                    [field: SerializeField] public int Armour { get; private set; } = 3;

                    public int Health { get; private set; }

                    void Awake()
                    {
                        Health = MaxHealth;
                    }

                    void Start()
                    {
                        TakeHit(20);
                        TakeHit(2);
                    }

                    public void TakeHit(int damage)
                    {
                        int taken = Math.Max(0, damage - Armour);
                        Health = Math.Max(0, Health - taken);
                        Debug.Log($"The {name}'s hide turns {damage - taken}: {taken} damage, {Health} of {MaxHealth} left.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Cave Bear's hide turns 3: 17 damage, 73 of 90 left.
                The Cave Bear's hide turns 2: 0 damage, 73 of 90 left.
                ```

                MaxHealth and Armour are settings, set in the Inspector, so their backing fields are serialized. Health is what happens in play, so it's an auto-property without the attribute: not saved, not shown, and filled in Awake from MaxHealth. All three can be read by other scripts, and changed only by Beast. Armour shows in the log, as Emberfall's combat does.

                **Try this:** change Armour's initial value to 25. The bear's hide turns both blows completely.
                """),
            new WorkedExample(
                "Seen by both serializers",
                """
                using System.Text.Json;
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Saver>();
                Application.Run();

                [System.Serializable]
                public class HeroSave
                {
                    [field: SerializeField] public string Calling { get; set; } = "Ranger";
                    [field: SerializeField] public int Level { get; set; } = 3;
                }

                public class Saver : MonoBehaviour
                {
                    [SerializeField] private HeroSave _save = new HeroSave();

                    void Start()
                    {
                        Debug.Log($"{name}: {JsonSerializer.Serialize(_save)}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla: {"Calling":"Ranger","Level":3}
                ```

                HeroSave is a [System.Serializable] class, so Unity would save it inline in Saver, and its two properties' backing fields with it. JsonSerializer (lesson 4.8.3) doesn't look at fields: it writes the public properties. The same class works for both, which comes in useful when unit 10.1 saves games.

                **Try this:** take `[field: SerializeField]` off Level. JsonSerializer still writes it, but Unity would no longer save it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Lantern").AddComponent<Lantern>();
                Application.Run();

                public class Lantern : MonoBehaviour
                {
                    [SerializeField] public int Oil { get; private set; } = 6;

                    void Start()
                    {
                        Debug.Log(Oil);
                    }
                }
                """,
                "What happens when you run this?",
                ["It doesn't compile: CS0592, SerializeField is only valid on field declarations", "It prints 6, and Unity saves Oil", "It prints 6, and Unity doesn't save Oil", "It prints 0"],
                0,
                "SerializeField can only go on a field. With field: in front, it goes on the property's backing field."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Lantern").AddComponent<Lantern>();
                Application.Run();

                public class Lantern : MonoBehaviour
                {
                    [field: SerializeField] public int Oil { get; private set; } = 6;

                    void Start()
                    {
                        Oil -= 2;
                        Debug.Log($"{Oil} hours left");
                    }
                }
                """,
                "What does this print?",
                ["4 hours left", "6 hours left", "It doesn't compile: Oil's set is private", "-2 hours left"],
                0,
                "Oil starts at 6. Lantern's own code may use the private set, so taking 2 off works."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Purse").AddComponent<Purse>();
                Application.Run();

                public class Purse : MonoBehaviour
                {
                    [field: SerializeField] public int Gold { get; private set; } = 12;

                    void Start()
                    {
                        Debug.Log(Gold);
                    }
                }
                """,
                "Paused in Start, what name does the Hierarchy view show for the serialized field?",
                ["<Gold>k__BackingField", "Gold", "_gold", "It shows nothing: properties aren't serialized"],
                0,
                "The view shows the backing field's real name, which C# makes up from the property's. Unity's Inspector tidies it to Gold."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.5.4.e1",
                Tier = ExerciseTier.Core,
                Title = "One line for the lantern",
                Prompt = """
                    The Lantern uses two lines for its hours. Replace them with one auto-property, `Hours`, with a private set and [field: SerializeField], starting at 4. It still logs:

                    ```text
                    The Lantern burns for 4 hours.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Lantern").AddComponent<Lantern>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        [SerializeField] private int _hours = 4;

                        public int Hours => _hours;

                        void Start()
                        {
                            Debug.Log($"The {name} burns for {Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Lantern burns for 4 hours.",
                MustContain = ["[field: SerializeField] public int Hours { get; private set; } = 4;"],
                MustNotContain = ["_hours"],
                Hint = "The attribute target goes inside the brackets, before SerializeField, with a colon after it.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Lantern").AddComponent<Lantern>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        [field: SerializeField] public int Hours { get; private set; } = 4;

                        void Start()
                        {
                            Debug.Log($"The {name} burns for {Hours} hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A shrine's blessing",
                Prompt = """
                    Write a program with a script called `Shrine` on a game object called `Old Shrine`. It has two auto-properties with private sets and [field: SerializeField]: `Blessing`, starting at `"Swiftness"`, and `Days`, starting at 3. Start logs:

                    ```text
                    The Old Shrine grants Swiftness for 3 days.
                    ```
                    """,
                ExpectedOutput = "The Old Shrine grants Swiftness for 3 days.",
                MustContain = ["[field: SerializeField] public string Blessing { get; private set; } = \"Swiftness\";", "[field: SerializeField] public int Days { get; private set; } = 3;", "{Blessing}", "{Days}"],
                MustNotContain = ["Swiftness for", "3 days"],
                Hint = "Each line: `[field: SerializeField] public`, the type, the name, `{ get; private set; }`, then `=` and the initial value.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Old Shrine").AddComponent<Shrine>();
                    Application.Run();

                    public class Shrine : MonoBehaviour
                    {
                        [field: SerializeField] public string Blessing { get; private set; } = "Swiftness";
                        [field: SerializeField] public int Days { get; private set; } = 3;

                        void Start()
                        {
                            Debug.Log($"The {name} grants {Blessing} for {Days} days.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.4.e3",
                Tier = ExerciseTier.Core,
                Title = "From memory: max health and health",
                Prompt = """
                    Without looking back, write a program with a script called `Beast` on a game object called `Grey Wolf`. `MaxHealth` is an auto-property with a private set and [field: SerializeField], starting at 40. `Health` is an auto-property with a private set and no attribute, set to MaxHealth in Awake. A public method `TakeDamage(int damage)` takes the damage off and logs what's left. Start logs the health, then takes 15 damage twice:

                    ```text
                    The Grey Wolf has 40 health.
                    The Grey Wolf takes 15: 25 left.
                    The Grey Wolf takes 15: 10 left.
                    ```
                    """,
                ExpectedOutput = "The Grey Wolf has 40 health.\nThe Grey Wolf takes 15: 25 left.\nThe Grey Wolf takes 15: 10 left.",
                MustContain = ["[field: SerializeField] public int MaxHealth { get; private set; } = 40;", "public int Health { get; private set; }", "Health = MaxHealth;", "public void TakeDamage(int damage)"],
                MustNotContain = ["[field: SerializeField] public int Health", "25 left", "10 left"],
                Hint = "Awake: `Health = MaxHealth;`. TakeDamage: `Health -= damage;`, then the log.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Grey Wolf").AddComponent<Beast>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        [field: SerializeField] public int MaxHealth { get; private set; } = 40;

                        public int Health { get; private set; }

                        void Awake()
                        {
                            Health = MaxHealth;
                        }

                        void Start()
                        {
                            Debug.Log($"The {name} has {Health} health.");
                            TakeDamage(15);
                            TakeDamage(15);
                        }

                        public void TakeDamage(int damage)
                        {
                            Health -= damage;
                            Debug.Log($"The {name} takes {damage}: {Health} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The archer counts her arrows",
                Prompt = """
                    Write a program with a game object called `Ayla` holding two scripts. `Quiver` has an auto-property `Arrows`, with a private set and [field: SerializeField], starting at 12. `Archer` gets the Quiver with GetComponent in its Start, returning if there's none, and logs:

                    ```text
                    Ayla has 12 arrows.
                    ```
                    """,
                ExpectedOutput = "Ayla has 12 arrows.",
                MustContain = ["[field: SerializeField] public int Arrows { get; private set; } = 12;", "GetComponent<Quiver>()", ".Arrows}"],
                MustNotContain = ["12 arrows"],
                Hint = "Add both scripts to Ayla. In Archer's Start: `Quiver? quiver = GetComponent<Quiver>();`, a null check, then the log.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<Quiver>();
                    ayla.AddComponent<Archer>();
                    Application.Run();

                    public class Quiver : MonoBehaviour
                    {
                        [field: SerializeField] public int Arrows { get; private set; } = 12;
                    }

                    public class Archer : MonoBehaviour
                    {
                        void Start()
                        {
                            Quiver? quiver = GetComponent<Quiver>();
                            if (quiver == null)
                            {
                                return;
                            }

                            Debug.Log($"{name} has {quiver.Arrows} arrows.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A save both can read",
                Prompt = """
                    Write a program with a class `HeroSave`, marked as serializable, with three auto-properties, each with `{ get; set; }` and [field: SerializeField]: `Hero` (a string, starting at `"Brom"`), `Level` (starting at 2) and `Gold` (starting at 15). A script called `Saver`, on a game object called `Save Point`, has a private serialized HeroSave field, and logs it as JSON with JsonSerializer:

                    ```text
                    {"Hero":"Brom","Level":2,"Gold":15}
                    ```
                    """,
                ExpectedOutput = "{\"Hero\":\"Brom\",\"Level\":2,\"Gold\":15}",
                MustContain = ["Serializable]", "[field: SerializeField] public string Hero { get; set; } = \"Brom\";", "[field: SerializeField] public int Level { get; set; } = 2;", "[field: SerializeField] public int Gold { get; set; } = 15;", "[SerializeField] private HeroSave", "JsonSerializer.Serialize("],
                MustNotContain = ["\"Level\":2"],
                Hint = "Start the file with `using System.Text.Json;` as well as `using Sharpen.Engine;`. Then `Debug.Log(JsonSerializer.Serialize(_save));`.",
                Solution = """
                    using System.Text.Json;
                    using Sharpen.Engine;

                    new GameObject("Save Point").AddComponent<Saver>();
                    Application.Run();

                    [System.Serializable]
                    public class HeroSave
                    {
                        [field: SerializeField] public string Hero { get; set; } = "Brom";
                        [field: SerializeField] public int Level { get; set; } = 2;
                        [field: SerializeField] public int Gold { get; set; } = 15;
                    }

                    public class Saver : MonoBehaviour
                    {
                        [SerializeField] private HeroSave _save = new HeroSave();

                        void Start()
                        {
                            Debug.Log(JsonSerializer.Serialize(_save));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Three values, three lines",
                Prompt = """
                    The Trap script uses two lines for each of its three values. Make each one a single auto-property, with a private set and [field: SerializeField], keeping the names Damage, Delay and Kind and their initial values. It still logs:

                    ```text
                    A spike trap springs after 1.5 seconds: 8 damage.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Pit").AddComponent<Trap>();
                    Application.Run();

                    public class Trap : MonoBehaviour
                    {
                        [SerializeField] private int _damage = 8;
                        [SerializeField] private float _delay = 1.5f;
                        [SerializeField] private string _kind = "spike";

                        public int Damage => _damage;

                        public float Delay => _delay;

                        public string Kind => _kind;

                        void Start()
                        {
                            Debug.Log($"A {Kind} trap springs after {Delay} seconds: {Damage} damage.");
                        }
                    }
                    """,
                ExpectedOutput = "A spike trap springs after 1.5 seconds: 8 damage.",
                MustContain = ["[field: SerializeField] public int Damage { get; private set; } = 8;", "[field: SerializeField] public float Delay { get; private set; } = 1.5f;", "[field: SerializeField] public string Kind { get; private set; } = \"spike\";"],
                MustNotContain = ["_damage", "_delay", "_kind"],
                Hint = "Each pair becomes one line, such as `[field: SerializeField] public int Damage { get; private set; } = 8;`. The log needn't change.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Pit").AddComponent<Trap>();
                    Application.Run();

                    public class Trap : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 8;
                        [field: SerializeField] public float Delay { get; private set; } = 1.5f;
                        [field: SerializeField] public string Kind { get; private set; } = "spike";

                        void Start()
                        {
                            Debug.Log($"A {Kind} trap springs after {Delay} seconds: {Damage} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Drawing from the well",
                Prompt = """
                    Write a program with a game object called `Village Well` holding two scripts. `Well` has an auto-property `Water`, with a private set and [field: SerializeField], starting at 3, and a public method `bool Draw()`: if Water is 0 it gives back false; otherwise it takes one off and gives back true. `Villager` gets the Well with GetComponent in its Start, returning if there's none, and draws four times with a for loop, logging each draw:

                    ```text
                    Draw 1: a bucket of water. 2 left.
                    Draw 2: a bucket of water. 1 left.
                    Draw 3: a bucket of water. 0 left.
                    Draw 4: the well is dry.
                    ```
                    """,
                ExpectedOutput = "Draw 1: a bucket of water. 2 left.\nDraw 2: a bucket of water. 1 left.\nDraw 3: a bucket of water. 0 left.\nDraw 4: the well is dry.",
                MustContain = ["[field: SerializeField] public int Water { get; private set; } = 3;", "public bool Draw()", "GetComponent<Well>()", "for (", ".Draw()"],
                MustNotContain = ["2 left", "1 left"],
                Hint = "In Villager: `for (int draw = 1; draw <= 4; draw++)`, and inside, `if (well.Draw())` logs the bucket with `{well.Water}` left, and else the well is dry.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject village = new GameObject("Village Well");
                    village.AddComponent<Well>();
                    village.AddComponent<Villager>();
                    Application.Run();

                    public class Well : MonoBehaviour
                    {
                        [field: SerializeField] public int Water { get; private set; } = 3;

                        public bool Draw()
                        {
                            if (Water == 0)
                            {
                                return false;
                            }

                            Water--;
                            return true;
                        }
                    }

                    public class Villager : MonoBehaviour
                    {
                        void Start()
                        {
                            Well? well = GetComponent<Well>();
                            if (well == null)
                            {
                                return;
                            }

                            for (int draw = 1; draw <= 4; draw++)
                            {
                                if (well.Draw())
                                {
                                    Debug.Log($"Draw {draw}: a bucket of water. {well.Water} left.");
                                }
                                else
                                {
                                    Debug.Log($"Draw {draw}: the well is dry.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The notice board",
                Prompt = """
                    Write a program with a script called `NoticeBoard` on a game object called `Notice Board`. Its notices are an auto-property `Notices`, a `List<string>` with a private set and [field: SerializeField], holding these three:

                    ```text
                    Wolves on the north road. 20 gold.
                    Lost ring by the mill. 5 gold.
                    Help wanted at the forge.
                    ```

                    It has a public method `string? Take()`, which gives back null when there are no notices, and otherwise removes the first one and gives it back. A script called `Reader`, on a game object called `Ayla`, has a property `Board` (a NoticeBoard?, with get and set) that the set-up lines hand the board to (lesson 5.4.10). Its Start logs how many notices there are, then takes them one by one with a while loop until Take gives back null, and logs that the board is bare:

                    ```text
                    The board holds 3 notices.
                    Ayla takes: Wolves on the north road. 20 gold.
                    Ayla takes: Lost ring by the mill. 5 gold.
                    Ayla takes: Help wanted at the forge.
                    The board is bare.
                    ```
                    """,
                ExpectedOutput = "The board holds 3 notices.\nAyla takes: Wolves on the north road. 20 gold.\nAyla takes: Lost ring by the mill. 5 gold.\nAyla takes: Help wanted at the forge.\nThe board is bare.",
                MustContain = ["[field: SerializeField] public List<string> Notices { get; private set; }", "public string? Take()", "RemoveAt(0)", "public NoticeBoard? Board { get; set; }", "while ("],
                MustNotContain = ["holds 3"],
                Hint = "Take: `if (Notices.Count == 0) { return null; }`, then keep `Notices[0]`, remove it with RemoveAt(0), and return it. The loop: `while (Board.Take() is string notice)`, with the is pattern of lesson 2.9.4.",
                Solution = """
                    using Sharpen.Engine;

                    NoticeBoard board = new GameObject("Notice Board").AddComponent<NoticeBoard>();
                    Reader ayla = new GameObject("Ayla").AddComponent<Reader>();
                    ayla.Board = board;
                    Application.Run();

                    public class NoticeBoard : MonoBehaviour
                    {
                        [field: SerializeField] public List<string> Notices { get; private set; } =
                        [
                            "Wolves on the north road. 20 gold.",
                            "Lost ring by the mill. 5 gold.",
                            "Help wanted at the forge.",
                        ];

                        public string? Take()
                        {
                            if (Notices.Count == 0)
                            {
                                return null;
                            }

                            string notice = Notices[0];
                            Notices.RemoveAt(0);
                            return notice;
                        }
                    }

                    public class Reader : MonoBehaviour
                    {
                        public NoticeBoard? Board { get; set; }

                        void Start()
                        {
                            if (Board == null)
                            {
                                return;
                            }

                            Debug.Log($"The board holds {Board.Notices.Count} notices.");
                            while (Board.Take() is string notice)
                            {
                                Debug.Log($"{name} takes: {notice}");
                            }

                            Debug.Log("The board is bare.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.5.4.pc1",
                Title = "A property in the Inspector",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Shrine, with the code below.
                    2. Choose GameObject > Create Empty, name it Old Shrine, and add the Shrine script.
                    3. Read Shrine (Script) in the Inspector. Set Days to 5, press Enter, and save the scene.
                    4. Press Play, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class Shrine : MonoBehaviour
                    {
                        [field: SerializeField] public string Blessing { get; private set; } = "Swiftness";
                        [field: SerializeField] public int Days { get; private set; } = 3;

                        void Start()
                        {
                            Debug.Log($"The {name} grants {Blessing} for {Days} days.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Shrine (Script) shows Blessing, holding Swiftness, and Days, holding 3: labels made from the properties' names. After you set 5 and play, the Console window shows `The Old Shrine grants Swiftness for 5 days.`
                    """,
                Troubleshooting = """
                    - A red error CS0592 about SerializeField: `field:` is missing inside one of the brackets.
                    - The boxes are missing: check the file is saved, and that each property has `{ get; private set; }`, not a get of its own.
                    - The Console window says 3 days: the 5 wasn't kept. Set it again in Edit mode and press Enter, then save.
                    """,
            },
            new PcTask
            {
                Id = "5.5.4.pc2",
                Title = "Find the hidden field in the scene file",
                Steps = """
                    1. Make sure the scene is saved: the Hierarchy's top line says Woods, with no *.
                    2. In the Project window, open Assets, then Scenes. Right-click Woods and choose Show in Explorer.
                    3. In File Explorer, right-click Woods.unity and open it with Notepad.
                    4. Press Ctrl+F and search for `k__BackingField`.
                    5. Read the lines you find, then close Notepad without saving anything.
                    """,
                Expected = """
                    Notepad finds two lines, close together: `<Blessing>k__BackingField: Swiftness` and `<Days>k__BackingField: 5`. They're the Old Shrine's values, saved under the backing fields' real names. A few lines above them is a line starting `m_Script:`, which says which script they belong to.
                    """,
                Troubleshooting = """
                    - Notepad shows unreadable characters: the project isn't saving as text. Check Asset Serialization's Mode is Force Text (lesson 5.2.7), save the scene again, and reopen the file.
                    - The search finds nothing: the scene wasn't saved after you added Old Shrine. Save it with Ctrl+S in Unity, and open the file again.
                    - Woods isn't in a Scenes folder: search the Project window for Woods, and use Show in Explorer on what it finds.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.5.4.d1",
                Prompt = """
                    This won't build: **CS0592**, Attribute 'SerializeField' is not valid on this declaration type. It is only valid on 'field' declarations. Fix it so the property's hidden field is serialized, and it logs:

                    ```text
                    The Lantern has 6 hours of oil.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Lantern").AddComponent<Lantern>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        [SerializeField] public int Oil { get; private set; } = 6;

                        void Start()
                        {
                            Debug.Log($"The {name} has {Oil} hours of oil.");
                        }
                    }
                    """,
                ExpectedOutput = "The Lantern has 6 hours of oil.",
                Hint = "An attribute target sends the attribute somewhere else. Which word sends it to the backing field?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Lantern").AddComponent<Lantern>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        [field: SerializeField] public int Oil { get; private set; } = 6;

                        void Start()
                        {
                            Debug.Log($"The {name} has {Oil} hours of oil.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.5.4.d2",
                Prompt = """
                    This won't build: **CS0272**, The property or indexer 'Shrine.Days' cannot be used in this context because the set accessor is inaccessible. The set-up line stands for typing 5 into the Inspector; on your phone, put the 5 in the property's initial value instead, and take the set-up line out. It should log:

                    ```text
                    The Old Shrine blesses you for 5 days.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Shrine shrine = new GameObject("Old Shrine").AddComponent<Shrine>();
                    shrine.Days = 5;
                    Application.Run();

                    public class Shrine : MonoBehaviour
                    {
                        [field: SerializeField] public int Days { get; private set; } = 3;

                        void Start()
                        {
                            Debug.Log($"The {name} blesses you for {Days} days.");
                        }
                    }
                    """,
                ExpectedOutput = "The Old Shrine blesses you for 5 days.",
                Hint = "A private set keeps every other piece of code out, the set-up lines included. Only the Inspector, through the backing field, gets in.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Old Shrine").AddComponent<Shrine>();
                    Application.Run();

                    public class Shrine : MonoBehaviour
                    {
                        [field: SerializeField] public int Days { get; private set; } = 5;

                        void Start()
                        {
                            Debug.Log($"The {name} blesses you for {Days} days.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does field: do in [field: SerializeField]?",
                null,
                ["It puts the attribute on the auto-property's backing field instead of the property", "It makes the property a field", "It makes the field public", "It tells the Inspector to show the property's name"],
                0,
                "field: is an attribute target. SerializeField can only go on fields, and the backing field is the one Unity saves."),
            new QuizQuestion(
                "Why use { get; private set; } with [field: SerializeField]?",
                null,
                ["Other scripts can read it, only this script can change it, and the Inspector can still set it", "Unity needs a private set to save it", "A public set would stop the Inspector showing it", "It makes the property faster"],
                0,
                "The Inspector reaches the backing field directly. The private set keeps other code out."),
            new QuizQuestion(
                "Which property can take [field: SerializeField]?",
                null,
                ["public int Gold { get; private set; }", "public int Gold => _gold;", "public int Gold { get => _gold; }", "None: properties are never serialized"],
                0,
                "Only an auto-property has a backing field made by C#. The others use a field of your own, which can have [SerializeField] itself."),
            new QuizQuestion(
                "What name is a [field: SerializeField] property called MaxHealth saved under?",
                null,
                ["<MaxHealth>k__BackingField", "MaxHealth", "_maxHealth", "Max Health"],
                0,
                "That's the backing field's real name. The Inspector shows Max Health, but the scene file uses the real name."),
            new QuizQuestion(
                "Which other attribute target have you met?",
                null,
                ["property:, on a record's parameter, in lesson 4.8.5", "method:, on a Unity message", "class:, on a script", "event:, on a button"],
                0,
                "[property: JsonPropertyName(\"hp\")] put the attribute on the property a record's parameter makes."),
        ],
        RecapCards =
        [
            new RecapCard("5.5.4.c1", "How do you get an auto-property into the Inspector?", "[field: SerializeField] in front of it, which puts SerializeField on its backing field: [field: SerializeField] public int MaxHealth { get; private set; } = 30;"),
            new RecapCard("5.5.4.c2", "What is an attribute target?", "A word before an attribute saying what it goes on, such as field: or property:."),
            new RecapCard("5.5.4.c3", "What happens if you put [SerializeField] on a property without field:?", "CS0592: SerializeField is only valid on fields."),
            new RecapCard("5.5.4.c4", "What does Sharpen's Hierarchy view call a [field: SerializeField] property's field?", "<Name>k__BackingField, its real name, which is also how it's saved in the scene. Unity's Inspector shows a tidy label."),
        ],
    };

    private static LessonContent HeaderTooltipRangeAndSpace() => new()
    {
        LessonId = "5.5.5",
        Concept = """
            The Inspector lists a script's serialized fields one under another, in the order the code declares them, each with its label. For a hero with a dozen values, that's a long, plain list, and nothing in it says which numbers make sense. Unity has attributes for that.

            An **Inspector attribute** is an attribute that changes how the Inspector shows a field, such as [Header], [Tooltip], [Range] or [Space], and nothing else. They come from Unity, with `using UnityEngine;` (Sharpen.Engine on your phone):

            - `[Header("Stats")]` puts a bold heading, Stats, above the field.
            - `[Tooltip("Each point adds 10 health.")]` gives the field a **tooltip**: a short note that appears when the mouse pointer rests on its label.
            - `[Range(1, 20)]` shows a number as a **slider** from 1 to 20, with the number beside it.
            - `[Space]` leaves a gap above the field.
            - `[TextArea]` gives a string a taller box, for text that runs over several lines.
            - `[HideInInspector]` keeps a serialized field out of the Inspector. It's still saved, just not shown.

            **Why you'd want it.** A month from now, you'll open Emberfall's hero and need to know at a glance which values are stats, what Vigour does, and how high Might can go. Headings group the fields, tooltips explain them, and a slider makes 200 Might impossible to pick by accident.

            Think of a paper form. Headings, small print and boxes of the right size help you fill it in, but they don't change what your answers mean.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Ayla").AddComponent<Champion>();
            Application.Run();

            public class Champion : MonoBehaviour
            {
                [Header("Stats")]
                [Range(1, 20)]
                [SerializeField] private int _might = 12;

                [Tooltip("Each point adds 10 health.")]
                [Range(1, 20)]
                [SerializeField] private int _vigour = 11;

                [Space]
                [TextArea]
                [SerializeField] private string _story = "A ranger from the Ashwood.";

                void Start()
                {
                    Debug.Log($"{name}: Might {_might}, Vigour {_vigour}");
                    Debug.Log(_story);
                }
            }
            ```

            ```text
            Ayla: Might 12, Vigour 11
            A ranger from the Ashwood.
            ```

            **Piece by piece:**

            - A field can have several attributes, one to a line as here, or in one pair of brackets with commas between them: `[SerializeField, Range(1, 20)]`.
            - [Header] belongs to the field below it, and the heading stands over the fields after it too, until the next one.
            - [Tooltip] belongs to the one field it's on, so Vigour has a tooltip and Might doesn't.
            - [Space] and [TextArea] make a gap, then a big box for the story.

            **Only how it looks.** These attributes change how the Inspector draws a field, never how your code runs. [Range(1, 20)] keeps the slider between 1 and 20, but code can still set 25, and nothing stops it. When the game needs a value kept in a range, keep it there in code. Unity's maths class, Mathf, has Clamp for that: `Mathf.Clamp(might, 1, 20)` gives back `might` if it's between 1 and 20, and the nearer end if it isn't, like Math.Clamp (lesson 1.10.3). Unity scripts use Mathf because Math needs `using System;`, which they don't have.

            **On your phone.** Sharpen has no Inspector, so these change nothing you can see, except that the Hierarchy view leaves out [HideInInspector] fields, as the Inspector does. The exercises check what your scripts log; the PC tasks show what the attributes do to Unity's Inspector.

            **The rules:**

            1. An Inspector attribute changes how a field looks in the Inspector, and nothing else.
            2. [Header] groups, [Tooltip] explains, [Range] gives a slider, [Space] separates, [TextArea] makes room for long text, and [HideInInspector] hides a field that's still saved.
            3. Write several on separate lines, or in one pair of brackets with commas.
            4. [Range] doesn't limit code: clamp a value in code when the game depends on it.

            **Common mistakes:**

            - Expecting [Range] to stop a script setting a value outside it.
            - Putting [Header] or [Tooltip] on a field that isn't serialized. It isn't in the Inspector, so neither are they.
            - Using [HideInInspector] to stop a field being saved. It's still saved; [System.NonSerialized] (lesson 5.5.3) stops that.
            - Leaving out the text: `[Header]` with no brackets is **CS7036**, There is no argument given that corresponds to the required parameter 'header'.
            """,
        UnderTheHood = """
            **Who reads them.** Like every attribute, these do nothing by themselves (lesson 4.8.5). They're stored with the field in your compiled code. When the Inspector draws a script, it asks each serialized field for its attributes and draws it to suit: a heading here, a slider there. Your game never asks, so they make no difference to it, in the Editor or in the finished game.

            **Hidden, or not saved.** [HideInInspector] means saved but not shown: for a value a script works out and keeps itself, which nobody should type in by hand. [System.NonSerialized] means neither saved nor shown. A private field without [SerializeField] is neither, too.

            **More of them.** Unity has a few more Inspector attributes, such as [Multiline] for a taller text box, and [Min], which keeps a number from going below a value in the Inspector. Unity's Scripting Reference lists them all.
            """,
        Words =
        [
            new GlossaryWord("tooltip", "A short note that appears when the mouse pointer rests on something, saying what it is or does."),
            new GlossaryWord("slider", "A bar with a handle you drag to choose a number between its two ends."),
        ],
        Examples =
        [
            new WorkedExample(
                "A tidy hero",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Champion>();
                Application.Run();

                public class Champion : MonoBehaviour
                {
                    [Header("Stats")]
                    [Range(1, 20)]
                    [SerializeField] private int _might = 12;

                    [Tooltip("Each point adds 10 health.")]
                    [Range(1, 20)]
                    [SerializeField] private int _vigour = 11;

                    [Space]
                    [TextArea]
                    [SerializeField] private string _story = "A ranger from the Ashwood.";

                    void Start()
                    {
                        Debug.Log($"{name}: Might {_might}, Vigour {_vigour}");
                        Debug.Log(_story);
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla: Might 12, Vigour 11
                A ranger from the Ashwood.
                ```

                In Unity's Inspector: a bold Stats heading, two sliders with numbers beside them, a tooltip on Vigour's label, a gap, then a tall box for the story. In the code, three ordinary fields.

                **Try this:** combine Might's lines into one pair of brackets, `[Header("Stats"), Range(1, 20), SerializeField]`, in front of `private int _might = 12;`. It logs the same.
                """),
            new WorkedExample(
                "A slider doesn't stop code",
                """
                using Sharpen.Engine;

                Archer cora = new GameObject("Cora").AddComponent<Archer>();
                cora.Draw = 25;
                Application.Run();

                public class Archer : MonoBehaviour
                {
                    [Range(1, 20)]
                    public int Draw = 10;

                    void Start()
                    {
                        Debug.Log($"{name}'s bow draw: {Draw}");
                        int safe = Mathf.Clamp(Draw, 1, 20);
                        Debug.Log($"Clamped: {safe}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Cora's bow draw: 25
                Clamped: 20
                ```

                In the Inspector, the slider would only go to 20. But the set-up line is code, and code isn't stopped by an attribute, so Draw holds 25. Mathf.Clamp brings it back between 1 and 20.

                **Try this:** set Draw to -3 in the set-up line. Clamped gives 1, the lower end.
                """),
            new WorkedExample(
                "Saved, but hidden",
                """
                using Sharpen.Engine;

                new GameObject("Old Chest").AddComponent<Chest>();
                Application.Run();

                public class Chest : MonoBehaviour
                {
                    [Header("Contents")]
                    [SerializeField] private int _gold = 12;

                    [HideInInspector]
                    [SerializeField] private int _timesLooted;

                    void Start()
                    {
                        Loot();
                        Loot();
                    }

                    private void Loot()
                    {
                        _timesLooted++;
                        int taken = _timesLooted == 1 ? _gold : 0;
                        Debug.Log($"Looting the {name} ({_timesLooted}): {taken} gold.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Looting the Old Chest (1): 12 gold.
                Looting the Old Chest (2): 0 gold.
                ```

                The chest's gold is a setting, under a Contents heading. How often it's been looted is kept by the game: it's serialized, so Unity would save it with the scene, but hidden, so nobody types it in.

                **Try this:** pause it in Start, open the Hierarchy view, tap Continue and tap Old Chest. Chest lists `_gold`, and not `_timesLooted`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Torch torch = new GameObject("Torch").AddComponent<Torch>();
                torch.Hours = 15;
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    [Range(1, 10)]
                    public int Hours = 4;

                    void Start()
                    {
                        Debug.Log(Hours);
                    }
                }
                """,
                "What does this print?",
                ["15", "10", "4", "It doesn't compile: 15 is outside the range"],
                0,
                "[Range] only shapes the Inspector's slider. The set-up line is code, and nothing stops it setting 15."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Debug.Log(Mathf.Clamp(25, 1, 20));
                Debug.Log(Mathf.Clamp(-3, 0, 10));
                Debug.Log(Mathf.Clamp(7, 0, 10));
                """,
                "What does this print?",
                ["20, then 0, then 7", "25, then -3, then 7", "1, then 0, then 10", "20, then 10, then 7"],
                0,
                "Clamp gives back the value if it's inside the range, and the nearer end if it isn't."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Mill").AddComponent<Mill>();
                Application.Run();

                public class Mill : MonoBehaviour
                {
                    [HideInInspector]
                    public int SacksGround = 3;

                    void Start()
                    {
                        Debug.Log(SacksGround);
                    }
                }
                """,
                "What does Unity do with SacksGround?",
                ["Saves it with the scene, but doesn't show it in the Inspector", "Shows it, but doesn't save it", "Neither saves nor shows it", "Shows it greyed out"],
                0,
                "It's public, so it's serialized. [HideInInspector] only keeps it out of sight."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.5.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A heading and a slider",
                Prompt = """
                    Give the Fighter's `_might` a heading, `Combat`, and a slider from 1 to 20, each on its own line above the field. It still logs:

                    ```text
                    Brom swings with Might 14.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Fighter>();
                    Application.Run();

                    public class Fighter : MonoBehaviour
                    {
                        [SerializeField] private int _might = 14;

                        void Start()
                        {
                            Debug.Log($"{name} swings with Might {_might}.");
                        }
                    }
                    """,
                ExpectedOutput = "Brom swings with Might 14.",
                MustContain = ["[Header(\"Combat\")]", "[Range(1, 20)]"],
                Hint = "`[Header(\"Combat\")]` on one line, `[Range(1, 20)]` on the next, then the field.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Fighter>();
                    Application.Run();

                    public class Fighter : MonoBehaviour
                    {
                        [Header("Combat")]
                        [Range(1, 20)]
                        [SerializeField] private int _might = 14;

                        void Start()
                        {
                            Debug.Log($"{name} swings with Might {_might}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A torch with a tooltip",
                Prompt = """
                    Write a program with a script called `Torch` on a game object called `Wall Torch`. Its private serialized field `_hours` starts at 6, with a tooltip, `Hours it burns before going out.`, and a slider from 1 to 12. Start logs:

                    ```text
                    The Wall Torch will burn for 6 hours.
                    ```
                    """,
                ExpectedOutput = "The Wall Torch will burn for 6 hours.",
                MustContain = ["[Tooltip(\"Hours it burns before going out.\")]", "[Range(1, 12)]", "[SerializeField] private int _hours = 6;"],
                MustNotContain = ["6 hours"],
                Hint = "Three lines for the field: the Tooltip, the Range, then `[SerializeField] private int _hours = 6;`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Wall Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        [Tooltip("Hours it burns before going out.")]
                        [Range(1, 12)]
                        [SerializeField] private int _hours = 6;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {_hours} hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Clamp what the slider can't",
                Prompt = """
                    Write a program with a script called `Snare` on a game object called `Snare`. It has a public field `Chance`, starting at 50, with a slider from 0 to 100. The set-up lines set Chance to 140, which code is allowed to do. Start logs the chance as it was set, then as it's used, clamped between 0 and 100 with Mathf.Clamp:

                    ```text
                    Chance set: 140
                    Chance used: 100
                    ```
                    """,
                ExpectedOutput = "Chance set: 140\nChance used: 100",
                MustContain = ["[Range(0, 100)]", "public int Chance = 50;", ".Chance = 140;", "Mathf.Clamp(Chance, 0, 100)"],
                MustNotContain = ["used: 100"],
                Hint = "`int used = Mathf.Clamp(Chance, 0, 100);`, then log both.",
                Solution = """
                    using Sharpen.Engine;

                    Snare snare = new GameObject("Snare").AddComponent<Snare>();
                    snare.Chance = 140;
                    Application.Run();

                    public class Snare : MonoBehaviour
                    {
                        [Range(0, 100)]
                        public int Chance = 50;

                        void Start()
                        {
                            Debug.Log($"Chance set: {Chance}");
                            int used = Mathf.Clamp(Chance, 0, 100);
                            Debug.Log($"Chance used: {used}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the inn's sign",
                Prompt = """
                    Without looking back, write a program with a script called `Signboard` on a game object called `Inn Sign`. It has a private serialized `_title`, starting at `"The Sleeping Fox"`, under a heading `Sign`; then a gap, made with [Space]; then a private serialized `_text` with a [TextArea], starting at `"Rooms, 1 gold a night.\nHot stew."`, with \n making a new line. Start logs the title between == marks, then the text:

                    ```text
                    == The Sleeping Fox ==
                    Rooms, 1 gold a night.
                    Hot stew.
                    ```
                    """,
                ExpectedOutput = "== The Sleeping Fox ==\nRooms, 1 gold a night.\nHot stew.",
                MustContain = ["[Header(\"Sign\")]", "[Space]", "[TextArea]", "[SerializeField] private string _title = \"The Sleeping Fox\";", "[SerializeField] private string _text", "{_title}"],
                MustNotContain = ["== The"],
                Hint = "Header over `_title`; Space and TextArea over `_text`. Then `Debug.Log($\"== {_title} ==\");` and `Debug.Log(_text);`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Inn Sign").AddComponent<Signboard>();
                    Application.Run();

                    public class Signboard : MonoBehaviour
                    {
                        [Header("Sign")]
                        [SerializeField] private string _title = "The Sleeping Fox";

                        [Space]
                        [TextArea]
                        [SerializeField] private string _text = "Rooms, 1 gold a night.\nHot stew.";

                        void Start()
                        {
                            Debug.Log($"== {_title} ==");
                            Debug.Log(_text);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A stat block with sliders",
                Prompt = """
                    Write a program with a class `Stats`, marked as serializable, with four public int fields, each with a slider from 1 to 20: `Might`, `Finesse`, `Will` and `Vigour`, each starting at 10. Vigour also has the tooltip `Each point adds 10 health.`. A script called `Champion`, on a game object called `Cora`, has a private serialized Stats `_stats` under the heading `Stats`, holding Might 13, Finesse 8, Will 10 and Vigour 12. Start logs the four and their total:

                    ```text
                    Cora: Might 13, Finesse 8, Will 10, Vigour 12 (total 43)
                    ```
                    """,
                ExpectedOutput = "Cora: Might 13, Finesse 8, Will 10, Vigour 12 (total 43)",
                MustContain = ["Serializable]", "public class Stats", "[Range(1, 20)]", "[Tooltip(\"Each point adds 10 health.\")]", "[Header(\"Stats\")]", "[SerializeField] private Stats _stats"],
                MustNotContain = ["total 43", "Might 13"],
                Hint = "Inspector attributes work on the fields of a [Serializable] class too: each field of Stats gets its own `[Range(1, 20)]`. Add the four with + for the total.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cora").AddComponent<Champion>();
                    Application.Run();

                    [System.Serializable]
                    public class Stats
                    {
                        [Range(1, 20)] public int Might = 10;
                        [Range(1, 20)] public int Finesse = 10;
                        [Range(1, 20)] public int Will = 10;

                        [Tooltip("Each point adds 10 health.")]
                        [Range(1, 20)] public int Vigour = 10;
                    }

                    public class Champion : MonoBehaviour
                    {
                        [Header("Stats")]
                        [SerializeField] private Stats _stats = new Stats { Might = 13, Finesse = 8, Will = 10, Vigour = 12 };

                        void Start()
                        {
                            int total = _stats.Might + _stats.Finesse + _stats.Will + _stats.Vigour;
                            Debug.Log($"{name}: Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour} (total {total})");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A level that stays in range",
                Prompt = """
                    Write a program with a script called `Hero` on a game object called `Ayla`. Its private serialized field `_level` starts at 1, with a slider from 1 to 60. A public method `SetLevel(int level)` sets it, clamped between 1 and 60 with Mathf.Clamp, and logs the level it set. Start calls SetLevel with 75, then 0, then 12:

                    ```text
                    Level set to 60.
                    Level set to 1.
                    Level set to 12.
                    ```
                    """,
                ExpectedOutput = "Level set to 60.\nLevel set to 1.\nLevel set to 12.",
                MustContain = ["[Range(1, 60)]", "[SerializeField] private int _level = 1;", "public void SetLevel(int level)", "Mathf.Clamp(level, 1, 60)"],
                MustNotContain = ["set to 60", "set to 1."],
                Hint = "The slider keeps the Inspector in range; SetLevel keeps code in range: `_level = Mathf.Clamp(level, 1, 60);`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Hero>();
                    Application.Run();

                    public class Hero : MonoBehaviour
                    {
                        [Range(1, 60)]
                        [SerializeField] private int _level = 1;

                        void Start()
                        {
                            SetLevel(75);
                            SetLevel(0);
                            SetLevel(12);
                        }

                        public void SetLevel(int level)
                        {
                            _level = Mathf.Clamp(level, 1, 60);
                            Debug.Log($"Level set to {_level}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One pair of brackets",
                Prompt = """
                    Each of the Ranger's fields has its attributes on separate lines. Write each field's attributes in one pair of brackets instead, with commas between them, on the line with the field, keeping them in the same order: `[Header("Aim"), Range(1, 20), SerializeField] private int _finesse = 15;` for the first. It still logs:

                    ```text
                    Cora: Finesse 15, 12 arrows
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Cora").AddComponent<Ranger>();
                    Application.Run();

                    public class Ranger : MonoBehaviour
                    {
                        [Header("Aim")]
                        [Range(1, 20)]
                        [SerializeField]
                        private int _finesse = 15;

                        [Tooltip("Arrows in the quiver at the start.")]
                        [Range(0, 30)]
                        [SerializeField]
                        private int _arrows = 12;

                        void Start()
                        {
                            Debug.Log($"{name}: Finesse {_finesse}, {_arrows} arrows");
                        }
                    }
                    """,
                ExpectedOutput = "Cora: Finesse 15, 12 arrows",
                MustContain = ["[Header(\"Aim\"), Range(1, 20), SerializeField] private int _finesse = 15;", "[Tooltip(\"Arrows in the quiver at the start.\"), Range(0, 30), SerializeField] private int _arrows = 12;"],
                Hint = "Inside one pair of brackets, the attributes are separated by commas, each written as it was, without its own brackets.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cora").AddComponent<Ranger>();
                    Application.Run();

                    public class Ranger : MonoBehaviour
                    {
                        [Header("Aim"), Range(1, 20), SerializeField] private int _finesse = 15;

                        [Tooltip("Arrows in the quiver at the start."), Range(0, 30), SerializeField] private int _arrows = 12;

                        void Start()
                        {
                            Debug.Log($"{name}: Finesse {_finesse}, {_arrows} arrows");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A trainer's sheet",
                Prompt = """
                    Write a program with a class `Skill`, marked as serializable, with a string `Name` (starting at `""`) and an int `Rank` with a slider from 1 to 5. A script called `Trainer`, on a game object called `Ayla`, has a private serialized `List<Skill>` called `_skills` under the heading `Skills`: Archery at rank 3, Tracking at 5 and Herbalism at 1. Start logs a first line, then trains each skill once: its rank goes up by one, but never past 5 (use Mathf.Clamp), and a skill already at 5 is marked as mastered:

                    ```text
                    Training Ayla:
                    - Archery: rank 3 -> 4
                    - Tracking: rank 5 -> 5 (mastered)
                    - Herbalism: rank 1 -> 2
                    ```
                    """,
                ExpectedOutput = "Training Ayla:\n- Archery: rank 3 -> 4\n- Tracking: rank 5 -> 5 (mastered)\n- Herbalism: rank 1 -> 2",
                MustContain = ["Serializable]", "public class Skill", "[Range(1, 5)]", "[Header(\"Skills\")]", "[SerializeField] private List<Skill> _skills", "Mathf.Clamp(", "foreach"],
                MustNotContain = ["rank 3 -> 4", "-> 5 (mastered)"],
                Hint = "In the foreach: keep the old rank, set `skill.Rank = Mathf.Clamp(skill.Rank + 1, 1, 5);`, and add \" (mastered)\" when the old rank was already 5.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Trainer>();
                    Application.Run();

                    [System.Serializable]
                    public class Skill
                    {
                        public string Name = "";

                        [Range(1, 5)] public int Rank = 1;
                    }

                    public class Trainer : MonoBehaviour
                    {
                        [Header("Skills")]
                        [SerializeField] private List<Skill> _skills =
                        [
                            new Skill { Name = "Archery", Rank = 3 },
                            new Skill { Name = "Tracking", Rank = 5 },
                            new Skill { Name = "Herbalism", Rank = 1 },
                        ];

                        void Start()
                        {
                            Debug.Log($"Training {name}:");
                            foreach (Skill skill in _skills)
                            {
                                int before = skill.Rank;
                                skill.Rank = Mathf.Clamp(skill.Rank + 1, 1, 5);
                                string mastered = before == 5 ? " (mastered)" : "";
                                Debug.Log($"- {skill.Name}: rank {before} -> {skill.Rank}{mastered}");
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
                Id = "5.5.5.pc1",
                Title = "A tidy Inspector",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Champion, with the code below: the lesson's first example.
                    2. Choose GameObject > Create Empty, name it Champion, and add the Champion script.
                    3. In the Inspector, rest the mouse pointer on the Vigour label for a moment, then on Might's.
                    4. Drag Might's slider all the way to the right.
                    5. Click in Story's box, and add a second line: press Enter after the first, and type `She follows the river north.`
                    6. Save the scene. Press Play, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class Champion : MonoBehaviour
                    {
                        [Header("Stats")]
                        [Range(1, 20)]
                        [SerializeField] private int _might = 12;

                        [Tooltip("Each point adds 10 health.")]
                        [Range(1, 20)]
                        [SerializeField] private int _vigour = 11;

                        [Space]
                        [TextArea]
                        [SerializeField] private string _story = "A ranger from the Ashwood.";

                        void Start()
                        {
                            Debug.Log($"{name}: Might {_might}, Vigour {_vigour}");
                            Debug.Log(_story);
                        }
                    }
                    ```
                    """,
                Expected = """
                    Champion (Script) shows a bold Stats heading, then Might and Vigour as sliders with their numbers beside them, a gap, and a tall box for Story. Resting on Vigour's label shows `Each point adds 10 health.`; Might has no tooltip. The slider stops at 20. When you play, the Console window shows `Champion: Might 20, Vigour 11`, then the story: click that entry to read both its lines at the bottom of the window.
                    """,
                Troubleshooting = """
                    - No tooltip appears: keep the pointer still on the label itself, not on the slider, for a second or two.
                    - The fields look plain: the file isn't saved, or Unity hasn't finished reloading. Save, switch to Unity, and wait.
                    - A red error about Header: its text is missing. Write `[Header("Stats")]`.
                    """,
            },
            new PcTask
            {
                Id = "5.5.5.pc2",
                Title = "Code isn't stopped by a slider",
                Steps = """
                    1. Open Champion in your IDE. Make Start's first line `_might = 25;`, above the two logs, and save.
                    2. Press Play, read the Console window, and stop.
                    3. Change that line to `_might = Mathf.Clamp(25, 1, 20);`, and save.
                    4. Press Play again, read the Console window, and stop.
                    5. Take the line out again, and save.
                    """,
                Expected = """
                    The first time, the Console window shows `Champion: Might 25, Vigour 11`: the code set 25, and the Range didn't stop it. With Mathf.Clamp, it shows `Champion: Might 20, Vigour 11`. Once the line is gone, Might is the Inspector's value again.
                    """,
                Troubleshooting = """
                    - `The name 'Mathf' does not exist`: check the spelling, a capital M and a small f. It comes with `using UnityEngine;`.
                    - The Console window shows the Inspector's Might: the file wasn't saved before you pressed Play.
                    - Unity won't play: there's a red error. Read it, and check the line ends with a semicolon.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.5.5.d1",
                Prompt = """
                    The torch's hours have a slider from 1 to 12, so whoever wrote this expected the set-up line's 30 to come out as 12. It logs 30. Make Start clamp the hours between 1 and 12 with Mathf.Clamp before logging, so it logs:

                    ```text
                    The Torch will burn for 12 hours.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Torch").AddComponent<Torch>();
                    torch.Hours = 30;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        [Range(1, 12)]
                        public int Hours = 6;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Torch will burn for 12 hours.",
                Hint = "[Range] only shapes the Inspector's slider. Code has to keep the value in range itself: `Hours = Mathf.Clamp(Hours, 1, 12);`.",
                Solution = """
                    using Sharpen.Engine;

                    Torch torch = new GameObject("Torch").AddComponent<Torch>();
                    torch.Hours = 30;
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        [Range(1, 12)]
                        public int Hours = 6;

                        void Start()
                        {
                            Hours = Mathf.Clamp(Hours, 1, 12);
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.5.5.d2",
                Prompt = """
                    This won't build: **CS7036**, There is no argument given that corresponds to the required parameter 'header'. The heading was meant to say `Loot`. Fix it so it logs:

                    ```text
                    The Old Chest holds 12 gold.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Old Chest").AddComponent<Chest>();
                    Application.Run();

                    public class Chest : MonoBehaviour
                    {
                        [Header]
                        [SerializeField] private int _gold = 12;

                        void Start()
                        {
                            Debug.Log($"The {name} holds {_gold} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "The Old Chest holds 12 gold.",
                Hint = "A header needs its text, in brackets and quotes, like a method's argument.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Old Chest").AddComponent<Chest>();
                    Application.Run();

                    public class Chest : MonoBehaviour
                    {
                        [Header("Loot")]
                        [SerializeField] private int _gold = 12;

                        void Start()
                        {
                            Debug.Log($"The {name} holds {_gold} gold.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does an Inspector attribute such as [Range] change?",
                null,
                ["Only how the Inspector shows the field", "What values code can give the field", "Whether the field is saved", "How fast the field is read"],
                0,
                "It shapes the Inspector's drawing. The game never looks at it."),
            new QuizQuestion(
                "A field has [Range(1, 20)]. A script sets it to 25. What does it hold?",
                null,
                ["25", "20", "1", "Nothing: the script throws an exception"],
                0,
                "The slider only limits the Inspector. To keep code in range, clamp it, such as with Mathf.Clamp."),
            new QuizQuestion(
                "Which attribute keeps a field saved but out of the Inspector?",
                null,
                ["[HideInInspector]", "[System.NonSerialized]", "[Space]", "[Tooltip]"],
                0,
                "[HideInInspector] only hides it. [System.NonSerialized] stops it being saved too."),
            new QuizQuestion(
                "What does [Tooltip(\"Each point adds 10 health.\")] do?",
                null,
                ["Shows that note when the mouse pointer rests on the field's label", "Logs the note when the game starts", "Adds 10 health per point", "Puts the note above the field as a heading"],
                0,
                "A tooltip appears on demand, so the Inspector stays tidy until you want the explanation."),
            new QuizQuestion(
                "Why do Unity scripts use Mathf.Clamp rather than Math.Clamp?",
                null,
                ["Math needs using System;, which Unity scripts don't have, and Mathf comes with UnityEngine", "Math.Clamp doesn't exist", "Mathf.Clamp also changes the slider", "Math.Clamp only works on the phone"],
                0,
                "Both clamp the same way. Mathf is Unity's maths class for games, there with using UnityEngine;."),
        ],
        RecapCards =
        [
            new RecapCard("5.5.5.c1", "What do [Header], [Tooltip], [Range], [Space] and [TextArea] do?", "Change how the Inspector shows a field: a heading, a note on hover, a slider, a gap, a tall text box. Nothing else."),
            new RecapCard("5.5.5.c2", "Does [Range(1, 20)] stop code setting 25?", "No. It only shapes the slider. Clamp in code, such as with Mathf.Clamp(value, 1, 20), when the game depends on it."),
            new RecapCard("5.5.5.c3", "What's the difference between [HideInInspector] and [System.NonSerialized]?", "[HideInInspector] keeps a field saved but not shown; [System.NonSerialized] means neither saved nor shown."),
            new RecapCard("5.5.5.c4", "How do you put several attributes on one field?", "One to a line, or in one pair of brackets with commas: [SerializeField, Range(1, 20)]."),
        ],
    };

    private static LessonContent LinkingObjectsInTheInspector() => new()
    {
        LessonId = "5.5.6",
        Concept = """
            Scripts need each other: a hero needs her weapon, a lever needs its gate. Lesson 5.4.10 got hold of another script with GetComponent, or by being handed it. Unity's Inspector has a third way, and it's the one Unity is built around: a field that holds the other thing, filled in by dragging it there.

            A **reference field** is a serialized field that holds a game object, a component or an asset, filled in by dragging it there in the Inspector.

            **Why you'd want it.** The weapon can be anywhere in the scene, not only on the hero's game object or under it. Nothing is searched for by name while the game runs. And you can see the link in the Inspector, and change it with a drag.

            Think of a friend's number saved in your phone. You don't ask around the town every time you want to call them; you saved the number once, and it's there.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Weapon sword = new GameObject("Old Sword").AddComponent<Weapon>();
            Wielder ayla = new GameObject("Ayla").AddComponent<Wielder>();
            ayla.Wielded = sword;
            Application.Run();

            public class Weapon : MonoBehaviour
            {
                [field: SerializeField] public int Damage { get; private set; } = 7;
            }

            public class Wielder : MonoBehaviour
            {
                public Weapon? Wielded;

                void Start()
                {
                    if (Wielded == null)
                    {
                        Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                        return;
                    }

                    Debug.Log($"{name} draws the {Wielded.name}: {Wielded.Damage} damage.");
                }
            }
            ```

            ```text
            Ayla draws the Old Sword: 7 damage.
            ```

            **Piece by piece:**

            - Weapon is a script, so it's a component, and a serialized field of that type is a reference field. In the Inspector, Wielded shows a box saying None (Weapon) until you fill it. Drag a game object that has a Weapon onto the box, and it says Old Sword (Weapon).
            - `ayla.Wielded = sword;` On your phone, this set-up line is the drag.
            - An empty reference field is null, so check it with `== null` before using it, and if it's empty, log an error that says what to do.

            **Private in Unity, public on your phone.** In Unity, you'd write `[SerializeField] private Weapon _wielded;`, and the Inspector fills it just the same (lesson 5.5.2). Your phone's set-up lines are ordinary code, and can't reach a private field, so a reference field they link is public there. The `?` says it can be null; Unity's scripts have nullable reference types off, so they leave it out.

            **What a reference field can hold.**

            - A component, such as Weapon. Drag in any game object that has one, and Unity links its Weapon. A game object without one won't drop.
            - A GameObject: any game object.
            - An asset, such as the prefabs of unit 5.6 and the ScriptableObjects of unit 5.7.
            - Several: an array or a list of any of those, such as `public Torch[] Torches;`.

            **Ready before Awake, in Unity.** A link is a serialized field, so like every Inspector value it's in place before Awake, and a script can use it in Awake and OnEnable. On your phone, the set-up lines link after Awake, so use links from Start (lesson 5.4.2).

            **The Object Selector.** Beside each reference field, the Inspector has a small round button. It opens a window listing everything that fits, to choose from instead of dragging, with None at the top to empty the field.

            **The rules:**

            1. A serialized field of a game object, component or asset type is a reference field.
            2. Fill it by dragging in the Inspector, or with the Object Selector.
            3. Check it isn't null before using it, and log what's missing if it is.
            4. In Unity, make it [SerializeField] private; on your phone, public, so the set-up lines can link it.
            5. Prefer a link to Find (lesson 5.3.9) for anything already in the scene.

            **Common mistakes:**

            - Forgetting to fill it. On your phone, using it throws a NullReferenceException; Unity reports an UnassignedReferenceException that names the field. Check it first.
            - Dragging a game object that hasn't got the component. Unity won't drop it: add the component, or drag the right game object.
            - Keeping a link to something that's later destroyed. It becomes a fake null (lesson 5.4.9), and the Inspector shows Missing.
            """,
        UnderTheHood = """
            **What's saved.** Every game object and component in a scene file has an ID of its own within that file. A reference field is saved as the ID of what it links to, not as a copy of it. When the scene loads, Unity makes every object first, then fills in the links, which is why a link is ready in Awake, whichever object loads first.

            **Shared, not copied.** Unlike a [Serializable] class (lesson 5.5.3), a component isn't copied into the field. Two heroes linking the same sword share one sword: sharpen it through one, and the other sees it too.

            **On your phone.** Sharpen's Hierarchy view shows a reference field the way Unity's Inspector does: `Old Sword (Weapon)` for a link, None when it's empty, and Missing once what it links to is destroyed.

            **Why not Find.** GameObject.Find looks through every game object by name, every time it's called. A link is made once, in the Editor, and costs nothing to use. Renaming the sword doesn't break a link, but it breaks `GameObject.Find("Old Sword")`.
            """,
        Examples =
        [
            new WorkedExample(
                "A hero and her sword",
                """
                using Sharpen.Engine;

                Weapon sword = new GameObject("Old Sword").AddComponent<Weapon>();
                Wielder ayla = new GameObject("Ayla").AddComponent<Wielder>();
                ayla.Wielded = sword;
                Application.Run();

                public class Weapon : MonoBehaviour
                {
                    [field: SerializeField] public int Damage { get; private set; } = 7;
                }

                public class Wielder : MonoBehaviour
                {
                    public Weapon? Wielded;

                    void Start()
                    {
                        if (Wielded == null)
                        {
                            Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} draws the {Wielded.name}: {Wielded.Damage} damage.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla draws the Old Sword: 7 damage.
                ```

                The sword is its own game object, anywhere in the scene. Ayla's Wielder holds a link to its Weapon, and reads its name and damage through it.

                **Try this:** take out `ayla.Wielded = sword;`. The field stays empty, and the red error tells you what to do. Then put it back, pause in Start, and look at Ayla in the Hierarchy view: Wielder lists Wielded as Old Sword (Weapon).
                """),
            new WorkedExample(
                "A crank and a gate",
                """
                using Sharpen.Engine;

                GameObject gate = new GameObject("Portcullis");
                Crank crank = new GameObject("Winch Crank").AddComponent<Crank>();
                crank.Gate = gate;
                Application.Run();

                public class Crank : MonoBehaviour
                {
                    public GameObject? Gate;

                    void Start()
                    {
                        if (Gate == null)
                        {
                            Debug.LogError($"The {name} isn't linked to a gate.");
                            return;
                        }

                        Debug.Log($"You turn the {name}. The {Gate.name} rises.");
                        Gate.SetActive(false);
                        Debug.Log($"Is the {Gate.name} in the way? {Gate.activeSelf}");
                    }
                }
                """,
                """
                This prints:

                ```text
                You turn the Winch Crank. The Portcullis rises.
                Is the Portcullis in the way? False
                ```

                A GameObject field can hold any game object, with or without scripts: the portcullis has none. The crank switches it off with SetActive (lesson 5.3.7), so it's out of the way.

                **Try this:** make a second crank for a second gate, `Postern`. The Crank script doesn't change: only the link does.
                """),
            new WorkedExample(
                "Several links in an array",
                """
                using Sharpen.Engine;

                Torch north = new GameObject("North Torch").AddComponent<Torch>();
                Torch south = new GameObject("South Torch").AddComponent<Torch>();
                Brazier brazier = new GameObject("Great Brazier").AddComponent<Brazier>();
                brazier.Torches = [north, south];
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    public bool IsLit { get; private set; }

                    public void Light()
                    {
                        IsLit = true;
                    }
                }

                public class Brazier : MonoBehaviour
                {
                    public Torch[] Torches = [];

                    void Start()
                    {
                        Debug.Log($"The {name} flares up.");
                        foreach (Torch torch in Torches)
                        {
                            torch.Light();
                            Debug.Log($"The {torch.name} catches: lit? {torch.IsLit}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The Great Brazier flares up.
                The North Torch catches: lit? True
                The South Torch catches: lit? True
                ```

                An array of components is serializable, so in Unity the Inspector shows Torches as a list: press + and drag a torch onto each element. The brazier lights whatever it's linked to, however many there are.

                **Try this:** add a third torch, `West Torch`, to the scene and to the array.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Old Sword").AddComponent<Weapon>();
                new GameObject("Brom").AddComponent<Wielder>();
                Application.Run();

                public class Weapon : MonoBehaviour
                {
                    public int Damage = 7;
                }

                public class Wielder : MonoBehaviour
                {
                    public Weapon? Wielded;

                    void Start()
                    {
                        if (Wielded == null)
                        {
                            Debug.Log($"{name} has no weapon.");
                            return;
                        }

                        Debug.Log($"{name} draws the {Wielded.name}.");
                    }
                }
                """,
                "What does this print?",
                ["Brom has no weapon.", "Brom draws the Old Sword.", "Nothing: the game ends first", "It throws a NullReferenceException"],
                0,
                "The sword is in the scene, but nothing links it. An empty reference field is null; it's never filled in by itself."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Chest chest = new GameObject("Chest").AddComponent<Chest>();
                Ledger ledger = new GameObject("Ledger").AddComponent<Ledger>();
                ledger.First = chest;
                ledger.Second = chest;
                Application.Run();

                public class Chest : MonoBehaviour
                {
                    public int Gold = 10;
                }

                public class Ledger : MonoBehaviour
                {
                    public Chest? First;
                    public Chest? Second;

                    void Start()
                    {
                        if (First == null || Second == null)
                        {
                            return;
                        }

                        First.Gold += 5;
                        Debug.Log(Second.Gold);
                    }
                }
                """,
                "What does this print?",
                ["15", "10", "5", "20"],
                0,
                "Both fields link the same Chest. A link isn't a copy, so a change through one shows through the other."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Weapon axe = new GameObject("Axe").AddComponent<Weapon>();
                Wielder brom = new GameObject("Brom").AddComponent<Wielder>();
                brom.Wielded = axe;
                Application.Run();

                public class Weapon : MonoBehaviour
                {
                }

                public class Wielder : MonoBehaviour
                {
                    public Weapon? Wielded;

                    void Awake()
                    {
                        Debug.Log($"Awake: linked? {Wielded != null}");
                    }

                    void Start()
                    {
                        Debug.Log($"Start: linked? {Wielded != null}");
                    }
                }
                """,
                "What does this print on your phone?",
                ["Awake: linked? False, then Start: linked? True", "Awake: linked? True, then Start: linked? True", "Awake: linked? False, then Start: linked? False", "Start: linked? True only"],
                0,
                "On your phone, AddComponent calls Awake before the set-up line links the axe. In Unity, links are in place before Awake, so both would say True."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.5.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Hand Cora her bow",
                Prompt = """
                    The bow and Cora are both in the scene, but nothing links them, so Cora logs an error. Add the set-up line that links the bow to Cora's Wielded field, as dragging it there in the Inspector would. It should log:

                    ```text
                    Cora draws the Ashwood Bow: 9 damage.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Weapon bow = new GameObject("Ashwood Bow").AddComponent<Weapon>();
                    Wielder cora = new GameObject("Cora").AddComponent<Wielder>();
                    Application.Run();

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 9;
                    }

                    public class Wielder : MonoBehaviour
                    {
                        public Weapon? Wielded;

                        void Start()
                        {
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} draws the {Wielded.name}: {Wielded.Damage} damage.");
                        }
                    }
                    """,
                ExpectedOutput = "Cora draws the Ashwood Bow: 9 damage.",
                MustContain = ["cora.Wielded = bow;"],
                Hint = "The link is one line between the AddComponents and Application.Run: Cora's field, =, the bow.",
                Solution = """
                    using Sharpen.Engine;

                    Weapon bow = new GameObject("Ashwood Bow").AddComponent<Weapon>();
                    Wielder cora = new GameObject("Cora").AddComponent<Wielder>();
                    cora.Wielded = bow;
                    Application.Run();

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 9;
                    }

                    public class Wielder : MonoBehaviour
                    {
                        public Weapon? Wielded;

                        void Start()
                        {
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} draws the {Wielded.name}: {Wielded.Damage} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A lever and a door",
                Prompt = """
                    Write a program with a game object called `Cellar Door`, and a script called `Lever` on a game object called `Rusty Lever`. Lever has a public GameObject? field called `Door`, which the set-up lines link to the cellar door. Its Start logs an error and returns if Door is null; otherwise it logs the pull, switches the door off with SetActive, and logs that it swings aside:

                    ```text
                    You pull the Rusty Lever.
                    The Cellar Door swings aside.
                    ```
                    """,
                ExpectedOutput = "You pull the Rusty Lever.\nThe Cellar Door swings aside.",
                MustContain = ["public GameObject? Door;", ".Door = ", "Door == null", "SetActive(false)", "{Door.name}"],
                MustNotContain = ["Cellar Door swings"],
                Hint = "Keep the door's game object in a variable, and the Lever too, then link them: `lever.Door = door;`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Cellar Door");
                    Lever lever = new GameObject("Rusty Lever").AddComponent<Lever>();
                    lever.Door = door;
                    Application.Run();

                    public class Lever : MonoBehaviour
                    {
                        public GameObject? Door;

                        void Start()
                        {
                            if (Door == null)
                            {
                                Debug.LogError($"The {name} isn't linked to a door.");
                                return;
                            }

                            Debug.Log($"You pull the {name}.");
                            Door.SetActive(false);
                            Debug.Log($"The {Door.name} swings aside.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.6.e3",
                Tier = ExerciseTier.Core,
                Title = "From memory: a mage and her staff",
                Prompt = """
                    Without looking back, write a program with two scripts. `Staff`, on a game object called `Oak Staff`, has an auto-property `Power`, with a private set and [field: SerializeField], starting at 11. `Mage`, on a game object called `Ilse`, has a public reference field `Held` for a Staff, which the set-up lines link. Mage's Start logs an error and returns if nothing's linked; otherwise it logs:

                    ```text
                    Ilse raises the Oak Staff: 11 power.
                    ```
                    """,
                ExpectedOutput = "Ilse raises the Oak Staff: 11 power.",
                MustContain = ["[field: SerializeField] public int Power { get; private set; } = 11;", "public Staff? Held;", ".Held = ", "Held == null", "{Held.name}", "{Held.Power}"],
                MustNotContain = ["11 power", "Oak Staff:"],
                Hint = "The same shape as the lesson's sword: a script with the value, a script with the link, and one set-up line joining them.",
                Solution = """
                    using Sharpen.Engine;

                    Staff staff = new GameObject("Oak Staff").AddComponent<Staff>();
                    Mage ilse = new GameObject("Ilse").AddComponent<Mage>();
                    ilse.Held = staff;
                    Application.Run();

                    public class Staff : MonoBehaviour
                    {
                        [field: SerializeField] public int Power { get; private set; } = 11;
                    }

                    public class Mage : MonoBehaviour
                    {
                        public Staff? Held;

                        void Start()
                        {
                            if (Held == null)
                            {
                                Debug.LogError($"{name} has nothing to raise. Link a staff in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} raises the {Held.name}: {Held.Power} power.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The bell tower",
                Prompt = """
                    Write a program with a script called `Bell`, with a public string field `Note` starting at `"dong"`, on two game objects, `Great Bell` and `Small Bell`; the set-up lines set the small bell's Note to `"ding"`. A script called `Tower`, on a game object called `Bell Tower`, has a public array `Bells` of Bell, starting empty (`[]`), which the set-up lines link to both bells, great first. Its Start logs a first line, then each bell's name and note with a foreach:

                    ```text
                    The Bell Tower rings:
                    - Great Bell: dong
                    - Small Bell: ding
                    ```
                    """,
                ExpectedOutput = "The Bell Tower rings:\n- Great Bell: dong\n- Small Bell: ding",
                MustContain = ["public string Note = \"dong\";", "public Bell[] Bells = [];", ".Bells = [", "foreach (Bell bell in Bells)"],
                MustNotContain = ["- Great Bell", "- Small Bell"],
                Hint = "Link both at once with a collection expression: `tower.Bells = [great, small];`.",
                Solution = """
                    using Sharpen.Engine;

                    Bell great = new GameObject("Great Bell").AddComponent<Bell>();
                    Bell small = new GameObject("Small Bell").AddComponent<Bell>();
                    small.Note = "ding";
                    Tower tower = new GameObject("Bell Tower").AddComponent<Tower>();
                    tower.Bells = [great, small];
                    Application.Run();

                    public class Bell : MonoBehaviour
                    {
                        public string Note = "dong";
                    }

                    public class Tower : MonoBehaviour
                    {
                        public Bell[] Bells = [];

                        void Start()
                        {
                            Debug.Log($"The {name} rings:");
                            foreach (Bell bell in Bells)
                            {
                                Debug.Log($"- {bell.name}: {bell.Note}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The vault door",
                Prompt = """
                    Write a program with a script called `Door` on a game object called `Vault Door`: an auto-property `IsOpen` with a private set, and a public method `Open()`, which logs that it's already open if it is, and otherwise opens it and logs that it grinds open. A script called `Lever`, on a game object called `Iron Lever`, has a public reference field `Opens` for a Door, which the set-up lines link. Its Start returns if Opens is null; otherwise it pulls twice, logging each pull and calling Open:

                    ```text
                    You pull the Iron Lever.
                    The Vault Door grinds open.
                    You pull the Iron Lever.
                    The Vault Door is already open.
                    ```
                    """,
                ExpectedOutput = "You pull the Iron Lever.\nThe Vault Door grinds open.\nYou pull the Iron Lever.\nThe Vault Door is already open.",
                MustContain = ["public bool IsOpen { get; private set; }", "public void Open()", "public Door? Opens;", ".Opens = ", "Opens.Open();"],
                MustNotContain = ["You pull the Iron Lever."],
                Hint = "Lever logs `$\"You pull the {name}.\"` and calls `Opens.Open();`, twice. The Door does the rest of the talking.",
                Solution = """
                    using Sharpen.Engine;

                    Door vault = new GameObject("Vault Door").AddComponent<Door>();
                    Lever lever = new GameObject("Iron Lever").AddComponent<Lever>();
                    lever.Opens = vault;
                    Application.Run();

                    public class Door : MonoBehaviour
                    {
                        public bool IsOpen { get; private set; }

                        public void Open()
                        {
                            if (IsOpen)
                            {
                                Debug.Log($"The {name} is already open.");
                                return;
                            }

                            IsOpen = true;
                            Debug.Log($"The {name} grinds open.");
                        }
                    }

                    public class Lever : MonoBehaviour
                    {
                        public Door? Opens;

                        void Start()
                        {
                            if (Opens == null)
                            {
                                return;
                            }

                            Debug.Log($"You pull the {name}.");
                            Opens.Open();
                            Debug.Log($"You pull the {name}.");
                            Opens.Open();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A link instead of a search",
                Prompt = """
                    The Villager finds the well by searching for its name, which breaks the day someone renames it. Give Villager a public GameObject? field called `Well` instead, link it in the set-up lines, and use it in Start in place of the search. It still logs:

                    ```text
                    The Villager walks to the Old Well.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Old Well");
                    new GameObject("Villager").AddComponent<Villager>();
                    Application.Run();

                    public class Villager : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject? well = GameObject.Find("Old Well");
                            if (well == null)
                            {
                                return;
                            }

                            Debug.Log($"The {name} walks to the {well.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "The Villager walks to the Old Well.",
                MustContain = ["public GameObject? Well;", ".Well = ", "{Well.name}"],
                MustNotContain = ["GameObject.Find("],
                Hint = "Keep the well's game object and the Villager in variables, link them, and in Start check `Well == null` before using it.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject well = new GameObject("Old Well");
                    Villager villager = new GameObject("Villager").AddComponent<Villager>();
                    villager.Well = well;
                    Application.Run();

                    public class Villager : MonoBehaviour
                    {
                        public GameObject? Well;

                        void Start()
                        {
                            if (Well == null)
                            {
                                return;
                            }

                            Debug.Log($"The {name} walks to the {Well.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The party's health",
                Prompt = """
                    Write a program with a script called `Member`, with a public int field `Health` starting at 100, on three game objects: `Ayla` with 120, `Brom` with 150 and `Cora` with 95. A script called `Party`, on a game object called `Party`, has a public `List<Member>` called `Members`, starting empty, which the set-up lines link to all three. Its Start logs each member's health with a foreach, then the total:

                    ```text
                    Ayla: 120 health
                    Brom: 150 health
                    Cora: 95 health
                    The party has 365 health in all.
                    ```
                    """,
                ExpectedOutput = "Ayla: 120 health\nBrom: 150 health\nCora: 95 health\nThe party has 365 health in all.",
                MustContain = ["public int Health = 100;", "public List<Member> Members = [];", ".Members = [", "foreach"],
                MustNotContain = ["365", "120 health"],
                Hint = "Make each member, set its Health, then `party.Members = [ayla, brom, cora];`. Add up the healths in the foreach as you log them.",
                Solution = """
                    using Sharpen.Engine;

                    Member ayla = new GameObject("Ayla").AddComponent<Member>();
                    ayla.Health = 120;
                    Member brom = new GameObject("Brom").AddComponent<Member>();
                    brom.Health = 150;
                    Member cora = new GameObject("Cora").AddComponent<Member>();
                    cora.Health = 95;
                    Party party = new GameObject("Party").AddComponent<Party>();
                    party.Members = [ayla, brom, cora];
                    Application.Run();

                    public class Member : MonoBehaviour
                    {
                        public int Health = 100;
                    }

                    public class Party : MonoBehaviour
                    {
                        public List<Member> Members = [];

                        void Start()
                        {
                            int total = 0;
                            foreach (Member member in Members)
                            {
                                Debug.Log($"{member.name}: {member.Health} health");
                                total += member.Health;
                            }

                            Debug.Log($"The party has {total} health in all.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The pressure plate",
                Prompt = """
                    Write a program for a trap room. A script called `Trap` has a public int field `Damage`, starting at 5, and a public method `int Fire()` that logs and gives back its damage. Put it on `Dart Trap` with 4 damage and `Blade Trap` with 10. A game object called `Exit` stands for the way out.

                    A script called `PressurePlate`, on a game object called `Pressure Plate`, has a public array `Traps` of Trap, starting empty, and a public GameObject? field `Exit`, both linked by the set-up lines. Its Start logs a first line, fires every trap and adds up the damage, closes the exit with SetActive(true) if it's linked, logs whether the exit is open (that is, whether the Exit game object is inactive), and logs the total:

                    ```text
                    Ayla steps on the Pressure Plate.
                    The Dart Trap fires: 4 damage.
                    The Blade Trap fires: 10 damage.
                    Is the exit open? False
                    Ayla takes 14 damage in all.
                    ```

                    Start the Exit game object inactive (open) in the set-up lines, with SetActive(false).
                    """,
                ExpectedOutput = "Ayla steps on the Pressure Plate.\nThe Dart Trap fires: 4 damage.\nThe Blade Trap fires: 10 damage.\nIs the exit open? False\nAyla takes 14 damage in all.",
                MustContain = ["public int Damage = 5;", "public int Fire()", "public Trap[] Traps = [];", "public GameObject? Exit;", ".Traps = [", ".Exit = ", "SetActive(true)", "foreach"],
                MustNotContain = ["14 damage", "fires: 4"],
                Hint = "The exit is open while its game object is inactive, so `!Exit.activeSelf` says whether it's open. Fire returns the damage, so `total += trap.Fire();` adds it up.",
                Solution = """
                    using Sharpen.Engine;

                    Trap darts = new GameObject("Dart Trap").AddComponent<Trap>();
                    darts.Damage = 4;
                    Trap blades = new GameObject("Blade Trap").AddComponent<Trap>();
                    blades.Damage = 10;
                    GameObject exit = new GameObject("Exit");
                    exit.SetActive(false);
                    PressurePlate plate = new GameObject("Pressure Plate").AddComponent<PressurePlate>();
                    plate.Traps = [darts, blades];
                    plate.Exit = exit;
                    Application.Run();

                    public class Trap : MonoBehaviour
                    {
                        public int Damage = 5;

                        public int Fire()
                        {
                            Debug.Log($"The {name} fires: {Damage} damage.");
                            return Damage;
                        }
                    }

                    public class PressurePlate : MonoBehaviour
                    {
                        public Trap[] Traps = [];
                        public GameObject? Exit;

                        void Start()
                        {
                            Debug.Log($"Ayla steps on the {name}.");
                            int total = 0;
                            foreach (Trap trap in Traps)
                            {
                                total += trap.Fire();
                            }

                            if (Exit != null)
                            {
                                Exit.SetActive(true);
                                Debug.Log($"Is the exit open? {!Exit.activeSelf}");
                            }

                            Debug.Log($"Ayla takes {total} damage in all.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.5.6.pc1",
                Title = "Drag a sword into place",
                Steps = """
                    1. Open Practice. Make two MonoBehaviour Scripts, Weapon and Wielder, with the code below. In Unity, Wielder's link is a private serialized field, with no ?.
                    2. Choose GameObject > Create Empty, name it Old Sword, and add the Weapon script.
                    3. Make another empty game object called Brom, and add the Wielder script. Its Inspector shows Wielded: None (Weapon).
                    4. Drag Old Sword from the Hierarchy onto the Wielded box. Save the scene.
                    5. Press Play, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 7;
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Wielder : MonoBehaviour
                    {
                        [SerializeField] private Weapon _wielded;

                        void Start()
                        {
                            if (_wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} draws the {_wielded.name}: {_wielded.Damage} damage.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    After the drag, Wielded says Old Sword (Weapon). When you play, the Console window shows `Brom draws the Old Sword: 7 damage.`
                    """,
                Troubleshooting = """
                    - Old Sword won't drop onto the box: it hasn't got a Weapon script. Select it and add one.
                    - The Console window shows the red `Brom has no weapon.`: the link wasn't saved, or was made in Play mode. Drag it again in Edit mode, and save.
                    - A yellow warning, CS0649, that `_wielded` is never assigned: it's harmless here, as the Inspector fills the field, and Unity may not show it at all.
                    """,
            },
            new PcTask
            {
                Id = "5.5.6.pc2",
                Title = "Empty it, and choose again",
                Steps = """
                    1. Select Brom. Click the small round button at the right of the Wielded box, the Object Selector.
                    2. In the window that opens, choose None, at the top of the list, and close the window.
                    3. Press Play, read the Console window, and stop.
                    4. Click the round button again, and this time choose Old Sword from the list.
                    5. Try dragging Main Camera from the Hierarchy onto the Wielded box.
                    6. Save the scene.
                    """,
                Expected = """
                    With None, the Console window shows the red `Brom has no weapon. Link one in the Inspector.` The Object Selector lists only what fits a Weapon field, so Old Sword is there and Main Camera isn't, and dragging Main Camera onto the box doesn't drop. After choosing Old Sword, Wielded says Old Sword (Weapon) again.
                    """,
                Troubleshooting = """
                    - The list is empty: it may be showing assets. Look for the Scene tab at the top of the window, and click it.
                    - Nothing is logged at all: Brom hasn't got the Wielder script, or Clear on Play hid an earlier line. Press Play again.
                    - Main Camera does drop: check the field is a Weapon, not a GameObject.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.5.6.d1",
                Prompt = """
                    The crank should raise the portcullis, but it logs the red error `The Winch Crank isn't linked to a gate.` The portcullis is in the scene. Fix it so it logs:

                    ```text
                    You turn the Winch Crank. The Portcullis rises.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject gate = new GameObject("Portcullis");
                    new GameObject("Winch Crank").AddComponent<Crank>();
                    Application.Run();

                    public class Crank : MonoBehaviour
                    {
                        public GameObject? Gate;

                        void Start()
                        {
                            if (Gate == null)
                            {
                                Debug.LogError($"The {name} isn't linked to a gate.");
                                return;
                            }

                            Debug.Log($"You turn the {name}. The {Gate.name} rises.");
                        }
                    }
                    """,
                ExpectedOutput = "You turn the Winch Crank. The Portcullis rises.",
                Hint = "Being in the scene isn't the same as being linked. Keep the crank in a variable and link the gate to it.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject gate = new GameObject("Portcullis");
                    Crank crank = new GameObject("Winch Crank").AddComponent<Crank>();
                    crank.Gate = gate;
                    Application.Run();

                    public class Crank : MonoBehaviour
                    {
                        public GameObject? Gate;

                        void Start()
                        {
                            if (Gate == null)
                            {
                                Debug.LogError($"The {name} isn't linked to a gate.");
                                return;
                            }

                            Debug.Log($"You turn the {name}. The {Gate.name} rises.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.5.6.d2",
                Prompt = """
                    The sword is linked, but on your phone this logs the red error `Brom has no weapon.` In Unity, with the link made in the Inspector, it would work. Fix it so it works on both, and logs:

                    ```text
                    Brom draws the Axe.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Weapon axe = new GameObject("Axe").AddComponent<Weapon>();
                    Wielder brom = new GameObject("Brom").AddComponent<Wielder>();
                    brom.Wielded = axe;
                    Application.Run();

                    public class Weapon : MonoBehaviour
                    {
                    }

                    public class Wielder : MonoBehaviour
                    {
                        public Weapon? Wielded;

                        void Awake()
                        {
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon.");
                                return;
                            }

                            Debug.Log($"{name} draws the {Wielded.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Brom draws the Axe.",
                Hint = "On your phone, AddComponent calls Awake before the set-up line makes the link. Which message comes after the set-up lines, and is also safe in Unity?",
                Solution = """
                    using Sharpen.Engine;

                    Weapon axe = new GameObject("Axe").AddComponent<Weapon>();
                    Wielder brom = new GameObject("Brom").AddComponent<Wielder>();
                    brom.Wielded = axe;
                    Application.Run();

                    public class Weapon : MonoBehaviour
                    {
                    }

                    public class Wielder : MonoBehaviour
                    {
                        public Weapon? Wielded;

                        void Start()
                        {
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon.");
                                return;
                            }

                            Debug.Log($"{name} draws the {Wielded.name}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a reference field?",
                null,
                ["A serialized field that holds a game object, a component or an asset, filled in by dragging in the Inspector", "A field that holds a copy of another script", "A field that finds a game object by name", "Any field of type int"],
                0,
                "It holds a link to something else in the scene or the project. Unity fills it from the Inspector."),
            new QuizQuestion(
                "A Wielder has a Weapon field. You drag a game object onto it. Which game objects will drop?",
                null,
                ["Only ones that have a Weapon component", "Any game object", "Only children of the Wielder's game object", "Only ones called Weapon"],
                0,
                "Unity links the game object's Weapon. A game object without one won't drop."),
            new QuizQuestion(
                "In Unity, when is a link made in the Inspector ready to use?",
                null,
                ["From Awake, because serialized values are in place before Awake", "Only from Start", "Only after the first Update", "Only after you call GetComponent"],
                0,
                "Unity fills in every serialized field, links included, before Awake. On your phone, set-up lines link after Awake, so use links from Start."),
            new QuizQuestion(
                "Two heroes link the same sword, and one sharpens it. What does the other see?",
                null,
                ["The sharper sword: they share one sword", "The old sword: each has a copy", "An error: a sword can only be linked once", "Nothing: links can't be read"],
                0,
                "A reference field links to the object itself. It isn't copied, as a [Serializable] class is."),
            new QuizQuestion(
                "Why is a link better than GameObject.Find(\"Old Sword\")?",
                null,
                ["It's made once and costs nothing to use, and renaming the sword doesn't break it", "Find doesn't work in Unity", "A link finds the sword faster each frame by its name", "Find can only find cameras"],
                0,
                "Find searches every game object by name, every time. A link is set up once, and doesn't care about names."),
        ],
        RecapCards =
        [
            new RecapCard("5.5.6.c1", "What is a reference field?", "A serialized field holding a game object, component or asset, filled in by dragging it there in the Inspector."),
            new RecapCard("5.5.6.c2", "How do you write a reference field in Unity, and on your phone?", "In Unity, [SerializeField] private Weapon _wielded; on the phone, public Weapon? Wielded;, so the set-up lines can link it."),
            new RecapCard("5.5.6.c3", "What should a script do with a reference field before using it?", "Check it isn't null, and log an error that says what to link if it is."),
            new RecapCard("5.5.6.c4", "What's the Object Selector?", "The small round button beside a reference field. It lists what fits, to choose from instead of dragging, with None to empty it."),
        ],
    };

    private static LessonContent OnValidateCheckingValuesInTheEditor() => new()
    {
        LessonId = "5.5.7",
        Concept = """
            [Range] keeps one number between two ends in the Inspector. Some rules need more than that. A wolf's health can't be more than its max health, which is a rule between two fields. A merchant's name mustn't be blank, which is a rule about text. Unity has a message for checking values like these as you set them.

            OnValidate is a **Unity message** (lesson 5.4.1) that Unity calls only in the Editor: when the script is loaded, and when a value changes in the Inspector. Inside it, you fix any values that break your rules, and the Inspector shows the fixed value straight away.

            **Why you'd want it.** It catches a mistake the moment it's typed, not an hour into playing. Type 50 into a wolf's Health while its Max Health is 30, and it snaps back to 30 before you've looked away.

            Think of a form on a website that tidies a date as you type it, before you've even sent it. The mistake never gets as far as the bank.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Grey Wolf").AddComponent<Beast>();
            Application.Run();

            public class Beast : MonoBehaviour
            {
                [SerializeField] private int _maxHealth = 30;
                [SerializeField] private int _health = 45;

                void OnValidate()
                {
                    KeepInRange();
                }

                void Start()
                {
                    Debug.Log($"Before: {_health} of {_maxHealth}");
                    KeepInRange();
                    Debug.Log($"After: {_health} of {_maxHealth}");
                }

                private void KeepInRange()
                {
                    _maxHealth = Mathf.Max(1, _maxHealth);
                    _health = Mathf.Clamp(_health, 0, _maxHealth);
                }
            }
            ```

            ```text
            Before: 45 of 30
            After: 30 of 30
            ```

            **Piece by piece:**

            - `void OnValidate()` is a message like Start: no parameters, no access modifier, found by its name.
            - It calls KeepInRange, a method of your own that holds the rules: max health at least 1, and health between 0 and max health. Mathf.Max works like Math.Max, and Mathf.Clamp is lesson 5.5.5's.
            - `_health = 45` stands for a mistake typed into the Inspector.
            - Start calls KeepInRange too, only so you can see it work on your phone.

            **Only in the Editor.** OnValidate never runs in the finished game, and never when your own code changes a value while the game plays. It helps whoever edits the scene. A rule the game itself relies on still needs checking in code, where the value changes, such as in a method that sets it.

            **Never on your phone.** Sharpen has no Editor, so it never calls OnValidate. That's why the rules go in a method of their own: your phone can still run them, when you call it yourself, as this lesson's examples do. At your PC, Unity calls OnValidate for you, and the PC tasks show it.

            **Keep it small.** Unity's documentation warns that OnValidate is called often, at moments such as loading scenes and entering Play mode, and not always from the same place as your other messages. So in it, only check and fix the script's own values: don't make game objects, look for others, or do slow work.

            **The rules:**

            1. OnValidate is a message Unity calls in the Editor when the script loads or a value changes in the Inspector.
            2. Use it to fix values that break your rules, above all rules between fields.
            3. Keep the rules in a method of their own, so code can call them too.
            4. It never runs in the finished game or on your phone: check values in code wherever the game depends on them.
            5. Only check and fix: no new objects, no searching, no slow work.

            **Common mistakes:**

            - Misspelling it, as `OnValidated` or `onValidate`. It's never called, and nothing says so (lesson 5.4.1).
            - Relying on it in the finished game, where it never runs.
            - Doing other work in it, such as making game objects. It runs at moments you don't expect, and many times.
            """,
        UnderTheHood = """
            **When exactly.** Unity's documentation describes OnValidate as the Editor-only function Unity calls when the script is loaded or a value changes in the Inspector. Loaded includes the moment Unity reloads your code after you save a script. And it adds that OnValidate can also be called at other stages of the Editor's work: loading scenes, importing assets, building the game, and entering Play mode. So don't treat it as "the user just changed something": treat it as "check that everything's sensible".

            **Fixes and saving.** OnValidate saves nothing itself. A value it fixes while you edit is saved when you save the scene, like any change. But a value it fixes while the scene is loading isn't marked as a change, so it's only written to the file the next time you change something and save.

            **Why a method of its own.** OnValidate belongs to the Editor; the rules belong to the game. Keeping them in KeepInRange, and later in a plain C# class, lets the Editor, the game and your tests share one copy of each rule.

            **Range or OnValidate.** [Range] is quickest for one number between fixed ends, and it shows a slider too. OnValidate is for everything else: rules between fields, ends that depend on another value, and text.
            """,
        Examples =
        [
            new WorkedExample(
                "Health never above its max",
                """
                using Sharpen.Engine;

                new GameObject("Grey Wolf").AddComponent<Beast>();
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    [SerializeField] private int _maxHealth = 30;
                    [SerializeField] private int _health = 45;

                    void OnValidate()
                    {
                        KeepInRange();
                    }

                    void Start()
                    {
                        Debug.Log($"Before: {_health} of {_maxHealth}");
                        KeepInRange();
                        Debug.Log($"After: {_health} of {_maxHealth}");
                    }

                    private void KeepInRange()
                    {
                        _maxHealth = Mathf.Max(1, _maxHealth);
                        _health = Mathf.Clamp(_health, 0, _maxHealth);
                    }
                }
                """,
                """
                This prints:

                ```text
                Before: 45 of 30
                After: 30 of 30
                ```

                The first line shows the mistake: Sharpen never calls OnValidate, so nothing has fixed it yet. Start calls the rules itself, and the second line shows them fixed. In Unity, the fix would happen in the Inspector, the moment 45 was typed.

                **Try this:** set `_maxHealth` to -5 in the code. KeepInRange makes it 1, and then health 1 too.
                """),
            new WorkedExample(
                "A name and a sale price",
                """
                using Sharpen.Engine;

                new GameObject("Market Stall").AddComponent<Stall>();
                Application.Run();

                public class Stall : MonoBehaviour
                {
                    [SerializeField] private string _keeper = "   ";
                    [SerializeField] private int _price = 8;
                    [SerializeField] private int _salePrice = 12;

                    void OnValidate()
                    {
                        Check();
                    }

                    void Start()
                    {
                        Check();
                        Debug.Log($"{_keeper} sells at {_price} gold, {_salePrice} in the sale.");
                    }

                    private void Check()
                    {
                        _keeper = _keeper.Trim();
                        if (_keeper.Length == 0)
                        {
                            _keeper = "Nobody";
                        }

                        _price = Mathf.Max(0, _price);
                        _salePrice = Mathf.Clamp(_salePrice, 0, _price);
                    }
                }
                """,
                """
                This prints:

                ```text
                Nobody sells at 8 gold, 8 in the sale.
                ```

                Two rules [Range] couldn't keep: a keeper's name that isn't only spaces, and a sale price no higher than the price, an end that depends on another field. Trim (lesson 1.9.2) takes the spaces off, and an empty name becomes Nobody.

                **Try this:** give the keeper a name, `" Hester "`, with spaces round it. The log says Hester, with the spaces gone.
                """),
            new WorkedExample(
                "Code isn't checked",
                """
                using Sharpen.Engine;

                new GameObject("Grey Wolf").AddComponent<Beast>();
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    [SerializeField] private int _maxHealth = 30;
                    [SerializeField] private int _health = 30;

                    void OnValidate()
                    {
                        KeepInRange();
                    }

                    void Start()
                    {
                        _health = 99;
                        Debug.Log($"Set straight: {_health}");
                        SetHealth(99);
                        Debug.Log($"Set through SetHealth: {_health}");
                    }

                    public void SetHealth(int health)
                    {
                        _health = health;
                        KeepInRange();
                    }

                    private void KeepInRange()
                    {
                        _maxHealth = Mathf.Max(1, _maxHealth);
                        _health = Mathf.Clamp(_health, 0, _maxHealth);
                    }
                }
                """,
                """
                This prints:

                ```text
                Set straight: 99
                Set through SetHealth: 30
                ```

                In Unity it's the same: OnValidate runs for the Inspector, not for your code, so `_health = 99;` while playing isn't checked by anything. SetHealth calls the same rules itself, so whatever comes through it is kept in range.

                **Try this:** call `SetHealth(-20)`. It gives 0.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Owl").AddComponent<Owl>();
                Application.Run();

                public class Owl : MonoBehaviour
                {
                    void OnValidate()
                    {
                        Debug.Log("Checked.");
                    }

                    void Start()
                    {
                        Debug.Log("The owl hoots.");
                    }
                }
                """,
                "What does this print on your phone?",
                ["The owl hoots.", "Checked., then The owl hoots.", "The owl hoots., then Checked.", "Nothing"],
                0,
                "Sharpen has no Editor, so it never calls OnValidate. In Unity's Editor, it would run when the script loaded, not as part of the game."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Torch").AddComponent<Torch>();
                Application.Run();

                public class Torch : MonoBehaviour
                {
                    [SerializeField] private int _hours = 12;
                    [SerializeField] private int _hoursLeft = 20;

                    void Start()
                    {
                        KeepInRange();
                        Debug.Log($"{_hoursLeft} of {_hours}");
                    }

                    private void KeepInRange()
                    {
                        _hours = Mathf.Clamp(_hours, 1, 10);
                        _hoursLeft = Mathf.Clamp(_hoursLeft, 0, _hours);
                    }
                }
                """,
                "What does this print?",
                ["10 of 10", "12 of 12", "20 of 12", "10 of 12"],
                0,
                "_hours is clamped to 10 first. Then _hoursLeft is clamped between 0 and that 10."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.5.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A lantern's rules",
                Prompt = """
                    Write a program with a script called `Lantern` on a game object called `Lantern`. It has two private serialized fields: `_capacity`, starting at 0, and `_oil`, starting at 9. A private method `KeepInRange()` makes the capacity at least 1 with Mathf.Max, then keeps the oil between 0 and the capacity with Mathf.Clamp. OnValidate calls it. Start logs the values, calls KeepInRange, and logs them again:

                    ```text
                    Before: 9 oil, holds 0
                    After: 1 oil, holds 1
                    ```
                    """,
                ExpectedOutput = "Before: 9 oil, holds 0\nAfter: 1 oil, holds 1",
                MustContain = ["[SerializeField] private int _capacity = 0;", "[SerializeField] private int _oil = 9;", "void OnValidate()", "private void KeepInRange()", "Mathf.Max(1, _capacity)", "Mathf.Clamp(_oil, 0, _capacity)"],
                MustNotContain = ["After: 1"],
                Hint = "The order matters: fix the capacity first, so the oil is clamped to the new capacity.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Lantern").AddComponent<Lantern>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        [SerializeField] private int _capacity = 0;
                        [SerializeField] private int _oil = 9;

                        void OnValidate()
                        {
                            KeepInRange();
                        }

                        void Start()
                        {
                            Debug.Log($"Before: {_oil} oil, holds {_capacity}");
                            KeepInRange();
                            Debug.Log($"After: {_oil} oil, holds {_capacity}");
                        }

                        private void KeepInRange()
                        {
                            _capacity = Mathf.Max(1, _capacity);
                            _oil = Mathf.Clamp(_oil, 0, _capacity);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.7.e2",
                Tier = ExerciseTier.Core,
                Title = "One more rule",
                Prompt = """
                    The Shop's Check keeps the price from going below 0. Add a second rule: the stock is kept between 0 and 50 with Mathf.Clamp. It should log:

                    ```text
                    20 potions at 0 gold
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Apothecary").AddComponent<Shop>();
                    Application.Run();

                    public class Shop : MonoBehaviour
                    {
                        [SerializeField] private int _price = -4;
                        [SerializeField] private int _stock = 20;

                        void OnValidate()
                        {
                            Check();
                        }

                        void Start()
                        {
                            Check();
                            Debug.Log($"{_stock} potions at {_price} gold");
                        }

                        private void Check()
                        {
                            _price = Mathf.Max(0, _price);
                        }
                    }
                    """,
                ExpectedOutput = "20 potions at 0 gold",
                MustContain = ["_stock = Mathf.Clamp(_stock, 0, 50);"],
                Hint = "One more line in Check, under the price's.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Apothecary").AddComponent<Shop>();
                    Application.Run();

                    public class Shop : MonoBehaviour
                    {
                        [SerializeField] private int _price = -4;
                        [SerializeField] private int _stock = 20;

                        void OnValidate()
                        {
                            Check();
                        }

                        void Start()
                        {
                            Check();
                            Debug.Log($"{_stock} potions at {_price} gold");
                        }

                        private void Check()
                        {
                            _price = Mathf.Max(0, _price);
                            _stock = Mathf.Clamp(_stock, 0, 50);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.7.e3",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a name that's never blank",
                Prompt = """
                    Without looking back, write a program with a script called `Companion` on a game object called `Companion`. Its private serialized field `_calledBy` starts at `"  Wren  "`. A private method `Check()` trims it, and makes it `"Stranger"` if nothing's left. OnValidate calls Check, and so does Start, before logging:

                    ```text
                    Your companion is Wren.
                    ```
                    """,
                ExpectedOutput = "Your companion is Wren.",
                MustContain = ["[SerializeField] private string _calledBy", "void OnValidate()", "private void Check()", ".Trim()", "\"Stranger\""],
                MustNotContain = ["is Wren"],
                Hint = "`_calledBy = _calledBy.Trim();`, then `if (_calledBy.Length == 0) { _calledBy = \"Stranger\"; }`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Companion").AddComponent<Companion>();
                    Application.Run();

                    public class Companion : MonoBehaviour
                    {
                        [SerializeField] private string _calledBy = "  Wren  ";

                        void OnValidate()
                        {
                            Check();
                        }

                        void Start()
                        {
                            Check();
                            Debug.Log($"Your companion is {_calledBy}.");
                        }

                        private void Check()
                        {
                            _calledBy = _calledBy.Trim();
                            if (_calledBy.Length == 0)
                            {
                                _calledBy = "Stranger";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.7.e4",
                Tier = ExerciseTier.Challenge,
                Title = "Checked from the Inspector and from code",
                Prompt = """
                    Write a program with a script called `Beast` on a game object called `Cave Bear`. It has private serialized fields `_maxHealth`, starting at 90, and `_health`, starting at 90, and a private `KeepInRange()`: max health at least 1, health between 0 and max health. OnValidate calls it. A public method `SetHealth(int health)` sets the health and calls KeepInRange, then logs it, so code is checked too. Start calls SetHealth with 120, then -15, then 40:

                    ```text
                    Health: 90 of 90
                    Health: 0 of 90
                    Health: 40 of 90
                    ```
                    """,
                ExpectedOutput = "Health: 90 of 90\nHealth: 0 of 90\nHealth: 40 of 90",
                MustContain = ["void OnValidate()", "private void KeepInRange()", "public void SetHealth(int health)", "Mathf.Clamp(_health, 0, _maxHealth)"],
                MustNotContain = ["Health: 90", "Health: 0"],
                Hint = "SetHealth: `_health = health;`, `KeepInRange();`, then the log with `{_health}` and `{_maxHealth}`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cave Bear").AddComponent<Beast>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 90;
                        [SerializeField] private int _health = 90;

                        void OnValidate()
                        {
                            KeepInRange();
                        }

                        void Start()
                        {
                            SetHealth(120);
                            SetHealth(-15);
                            SetHealth(40);
                        }

                        public void SetHealth(int health)
                        {
                            _health = health;
                            KeepInRange();
                            Debug.Log($"Health: {_health} of {_maxHealth}");
                        }

                        private void KeepInRange()
                        {
                            _maxHealth = Mathf.Max(1, _maxHealth);
                            _health = Mathf.Clamp(_health, 0, _maxHealth);
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.5.7.pc1",
                Title = "Values that fix themselves",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Golem, with the code below, and save it.
                    2. Choose GameObject > Create Empty, name it Stone Golem, and add the Golem script.
                    3. In the Inspector, type 50 into Health, and press Enter.
                    4. Type 0 into Max Health, and press Enter. Read both values.
                    5. Type 40 into Max Health, then -5 into Health, pressing Enter after each.
                    6. Set Max Health to 40 and Health to 40, and save the scene.

                    ```
                    using UnityEngine;

                    public class Golem : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 30;
                        [SerializeField] private int _health = 30;

                        void OnValidate()
                        {
                            KeepInRange();
                        }

                        private void KeepInRange()
                        {
                            _maxHealth = Mathf.Max(1, _maxHealth);
                            _health = Mathf.Clamp(_health, 0, _maxHealth);
                        }
                    }
                    ```
                    """,
                Expected = """
                    When you press Enter after 50, Health goes back to 30, the max. After 0 in Max Health, Max Health shows 1, and Health 1 too, as it can't be above the max. After -5, Health shows 0. Nothing plays and nothing is logged: OnValidate runs in Edit mode, as you type.
                    """,
                Troubleshooting = """
                    - Health stays at 50: OnValidate isn't being called. Check its spelling, a capital O and V, and that the file is saved.
                    - Health changes only after you click somewhere else: that's when the box hands over its value. Press Enter, or click away; both work.
                    - A red error about Mathf: check the spelling and the capital M.
                    """,
            },
            new PcTask
            {
                Id = "5.5.7.pc2",
                Title = "Checked when the script loads",
                Steps = """
                    1. Open Golem in your IDE. Add a third field under the other two: `[SerializeField] private int _armour = 15;`
                    2. Add a rule at the end of KeepInRange: `_armour = Mathf.Clamp(_armour, 0, 10);`
                    3. Save, switch to Unity, wait for it to reload, and select Stone Golem.
                    """,
                Expected = """
                    The Inspector shows Armour, holding 10, not the 15 in the code. The field is new, so it started at 15; then Unity loaded the script, called OnValidate, and the rule brought it down to 10. Max Health and Health are still 40.
                    """,
                Troubleshooting = """
                    - Armour shows 15: the rule is missing from KeepInRange, or the file isn't saved. Check both, and switch back to Unity.
                    - There's no Armour at all: the field is missing [SerializeField].
                    - Max Health or Health changed too: they were outside the rules before. Set them to 40 again.
                    """,
            },
            new PcTask
            {
                Id = "5.5.7.pc3",
                Title = "Not for your code",
                Steps = """
                    1. Add the first Start below to Golem, and save.
                    2. Press Play. Read the Console window and the golem's Health in the Inspector while it plays, then stop.
                    3. Now replace that Start with the second code below: a Start that uses SetHealth, a public method that keeps code in range too. Save, play, and stop again.
                    4. Save the scene.

                    ```
                    void Start()
                    {
                        _health = 99;
                        Debug.Log($"Set straight: {_health}");
                    }
                    ```

                    ```
                    void Start()
                    {
                        SetHealth(99);
                        Debug.Log($"Set through SetHealth: {_health}");
                    }

                    public void SetHealth(int health)
                    {
                        _health = health;
                        KeepInRange();
                    }
                    ```
                    """,
                Expected = """
                    The first time, the Console window shows `Set straight: 99`, and while it plays the Inspector shows Health 99, above the max of 40: OnValidate didn't run for the code's change. With SetHealth, it shows `Set through SetHealth: 40`. Each time you stop, Health is back to 40 (lesson 5.1.5).
                    """,
                Troubleshooting = """
                    - `Set straight: 40`: OnValidate wasn't the reason; check that Start sets 99 before it logs.
                    - Two Starts: CS0111, Type 'Golem' already defines a member called 'Start' with the same parameter types. Replace the first Start with the second, rather than adding it.
                    - SetHealth gives 99: it's missing the call to KeepInRange.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "When does Unity call OnValidate?",
                null,
                ["In the Editor, when the script loads and when a value changes in the Inspector", "Every frame, before Update", "When the finished game starts", "When your code changes a serialized field"],
                0,
                "It's an Editor-only message. Unity's documentation adds other Editor moments too, such as loading scenes and entering Play mode."),
            new QuizQuestion(
                "Why keep OnValidate's rules in a method of their own?",
                null,
                ["So code can call the same rules where the game needs them, and the phone can run them too", "Because OnValidate can't contain code", "Unity requires it", "It makes OnValidate run in the finished game"],
                0,
                "OnValidate is the Editor's way in. A method such as KeepInRange can be called from anywhere."),
            new QuizQuestion(
                "Your script sets _health = 99 while the game plays. Does OnValidate fix it?",
                null,
                ["No: OnValidate runs for the Inspector and the Editor, not for your code", "Yes, at the end of the frame", "Yes, straight away", "Only in the finished game"],
                0,
                "Code that sets a value must keep it in range itself, such as through a method that calls the rules."),
            new QuizQuestion(
                "Which job suits OnValidate?",
                null,
                ["Keeping a sale price no higher than the price", "Making the enemies for a room", "Finding the player with FindWithTag", "Loading the next scene"],
                0,
                "Only check and fix the script's own values. It's called often, at moments you don't expect."),
            new QuizQuestion(
                "Does Sharpen call OnValidate?",
                null,
                ["No: there's no Editor, so call the checking method yourself to see it work", "Yes, before Awake", "Yes, after Start", "Only when the Hierarchy view is open"],
                0,
                "On your phone, OnValidate is never called. At your PC, Unity calls it as you edit."),
        ],
        RecapCards =
        [
            new RecapCard("5.5.7.c1", "What is OnValidate?", "A Unity message called only in the Editor, when the script loads or a value changes in the Inspector, for fixing values that break your rules."),
            new RecapCard("5.5.7.c2", "Does OnValidate check values your code sets while playing?", "No. Check those in code, such as in a method that sets the value and calls the same rules."),
            new RecapCard("5.5.7.c3", "Where do OnValidate's rules belong?", "In a method of their own, such as KeepInRange, which OnValidate calls, so code can use them too."),
            new RecapCard("5.5.7.c4", "What shouldn't OnValidate do?", "Anything but check and fix the script's own values: no making game objects, no searching, no slow work."),
        ],
    };

    private static LessonContent InspectorPitfalls() => new()
    {
        LessonId = "5.5.8",
        Concept = """
            The Inspector makes values easy to change, and that's exactly what makes them easy to get wrong. Four traps catch almost everyone who uses Unity. Most come from one fact: once a scene is saved, the values in it belong to the scene, not to your code.

            **Why you'd want to know them.** Each one looks like Unity ignoring you: you change a number in the code and nothing happens, or a value you set an hour ago is suddenly gone. Knowing the four turns an evening of confusion into a minute's fix.

            Think of a recipe card and a cake. Change the card, and the next cake comes out differently, but the cake already on the table doesn't change. The code is the card; each game object in a saved scene is a cake already baked.

            **1. The scene's value beats the code's.** When you add a script to a game object, its fields start with the code's values, and saving the scene saves them there. From then on, the scene's value wins. Change `public int MaxHealth = 30;` to `= 50` in the code, and every Beast already in a scene keeps its 30: only Beasts you add from now on start at 50. To give one the code's values again, choose Reset from its ⋮ menu in the Inspector, which resets every one of its values, or just type the new value in.

            **2. Renaming a field loses its value.** Unity finds each saved value by the field's name. Rename `_hp` to `_health`, and the saved `_hp: 45` no longer matches anything: `_health` gets the code's initial value, and the 45 is dropped the next time the scene is saved. Unity's answer is an attribute that tells it the field's old name, so the old value is loaded into the new field:

            ```
            using UnityEngine;
            using UnityEngine.Serialization;

            public class Beast : MonoBehaviour
            {
                [FormerlySerializedAs("_hp")]
                [SerializeField] private int _health = 30;
            }
            ```

            Sharpen Engine hasn't got FormerlySerializedAs, so it's for your PC only: the code above doesn't compile on your phone.

            **3. Code that overwrites the Inspector.** A line such as `_maxHealth = 30;` in Awake or Start throws away whatever the Inspector held: the game always gets 30, and the Inspector seems broken. A default belongs in the field's initial value. A value the game changes as it plays, such as health, goes in a field of its own that isn't serialized, filled from the serialized one.

            **4. Public fields anyone can change.** A public field can be set by any script, and sooner or later it is: a frost spell that takes its damage off MaxHealth instead of Health, by a slip of the keyboard. Finding which script did it means searching the whole project. A [SerializeField] private field with a read-only property (lessons 5.5.2 and 5.5.4) can be changed only by the Inspector and the script itself.

            And one you know already: changes made in Play mode are undone when you stop (lesson 5.1.5). Note a value you like, stop, and set it again.

            **On your phone.** Sharpen has no scene files, so the first two traps can only be seen at your PC, and this lesson's PC tasks walk you into both. The examples show the other two, and a small model of how a scene loads, in plain C#.

            **The rules:**

            1. Once a scene is saved, its values win over the code's initial values. Use Reset, or type the value, to change one already there.
            2. Renaming a serialized field loses its saved value, unless you add [FormerlySerializedAs] with the old name.
            3. Don't set serialized fields in Awake or Start. Keep values that change in play in fields of their own.
            4. Prefer [SerializeField] private to public fields.
            5. Changes made in Play mode don't last.

            **Common mistakes:**

            - Leaving out `using UnityEngine.Serialization;`: **CS0246**, The type or namespace name 'FormerlySerializedAs' could not be found, and the same for 'FormerlySerializedAsAttribute'.
            - Spelling the old name wrongly in [FormerlySerializedAs]. Nothing matches, and the value is lost all the same, with no error.
            - Changing the code's initial value and expecting the scene to follow.
            """,
        UnderTheHood = """
            **Why the scene wins.** Loading a scene runs each script's field initializers first, then puts in the saved values, which replace them (lesson 5.5.1). So the code's value only shows when the scene has nothing saved for that field: a new component, a new field, or a renamed one.

            **How FormerlySerializedAs works.** When Unity loads a saved value whose name matches no field, it looks for a field marked [FormerlySerializedAs] with that name, and loads the value there. Saving always uses the field's new name, so once every scene and prefab that used the old name has been saved again, the old name is gone from your files.

            **Properties too.** A [field: SerializeField] property is saved under its backing field's name, `<MaxHealth>k__BackingField` (lesson 5.5.4), so renaming the property loses its value in just the same way. The old name in the attribute is then that whole name, on the backing field: `[field: FormerlySerializedAs("<HitPoints>k__BackingField")]`.

            **Seeing it in Git.** Scenes are text (lesson 5.2.7), so git diff on a scene shows a value you typed as a changed line, such as `-  _health: 45` and `+  _health: 30`, and a rename as a line with the new name where the old one was. It's a good habit to read a scene's diff before committing, for values you didn't mean to change.
            """,
        Examples =
        [
            new WorkedExample(
                "Start overwrites the Inspector",
                """
                using Sharpen.Engine;

                Beast boar = new GameObject("Wild Boar").AddComponent<Beast>();
                boar.MaxHealth = 45;
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    public int MaxHealth;

                    void Start()
                    {
                        MaxHealth = 30;
                        Debug.Log($"The {name} has {MaxHealth} health.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Wild Boar has 30 health.
                ```

                The set-up line, standing for the Inspector, gives the boar 45. Then Start throws it away. In Unity you'd type 45, press Play, see 30, and think the Inspector was broken.

                **Try this:** move the 30 to the field, `public int MaxHealth = 30;`, and take the line out of Start. Now the boar has 45, and a beast nobody sets has 30.
                """),
            new WorkedExample(
                "Settings and state, kept apart",
                """
                using Sharpen.Engine;

                new GameObject("Grey Wolf").AddComponent<Beast>();
                Application.Run();

                public class Beast : MonoBehaviour
                {
                    [SerializeField] private int _maxHealth = 30;
                    private int _health;

                    public int MaxHealth => _maxHealth;

                    void Awake()
                    {
                        _health = _maxHealth;
                    }

                    void Start()
                    {
                        TakeDamage(12);
                        TakeDamage(5);
                        Debug.Log($"The {name}: {_health} of {MaxHealth} health.");
                    }

                    public void TakeDamage(int damage)
                    {
                        _health = Mathf.Max(0, _health - damage);
                    }
                }
                """,
                """
                This prints:

                ```text
                The Grey Wolf: 13 of 30 health.
                ```

                The max health is a setting: serialized and private, read through a read-only property. The health is what happens in play: a field of its own, not serialized, filled from the setting in Awake. Damage changes the health and never touches the setting, so the Inspector's value is the same at the end as at the start.

                **Try this:** make TakeDamage take the damage off `_maxHealth` instead. The log says 13 of 13: the setting itself has been spent.
                """),
            new WorkedExample(
                "A model of loading a scene",
                """
                Dictionary<string, int> savedScene = new() { ["_hp"] = 45 };

                Console.WriteLine($"_hp: {Load(savedScene, "_hp", 30)}");
                Console.WriteLine($"_health: {Load(savedScene, "_health", 30)}");
                Console.WriteLine($"_health, formerly _hp: {Load(savedScene, "_health", 30, formerly: "_hp")}");

                int Load(Dictionary<string, int> scene, string field, int initial, string? formerly = null)
                {
                    if (scene.TryGetValue(field, out int saved))
                    {
                        return saved;
                    }

                    if (formerly is not null && scene.TryGetValue(formerly, out int old))
                    {
                        return old;
                    }

                    return initial;
                }
                """,
                """
                This prints:

                ```text
                _hp: 45
                _health: 30
                _health, formerly _hp: 45
                ```

                Plain C#, no Unity: a saved scene is a dictionary from field names to values, and Load does what Unity does for one field. A saved value wins over the initial value. A renamed field finds nothing under its new name, so it gets the initial value. With the old name, the way [FormerlySerializedAs] gives it, the saved value is found again.

                **Try this:** load `"_armour"` with an initial value of 2. Nothing is saved under that name, so it's 2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Chest chest = new GameObject("Old Chest").AddComponent<Chest>();
                chest.Gold = 25;
                Application.Run();

                public class Chest : MonoBehaviour
                {
                    public int Gold = 10;

                    void Start()
                    {
                        Gold = 10;
                        Debug.Log($"The {name} holds {Gold} gold.");
                    }
                }
                """,
                "What does this print?",
                ["The Old Chest holds 10 gold.", "The Old Chest holds 25 gold.", "The Old Chest holds 35 gold.", "The Old Chest holds 0 gold."],
                0,
                "The set-up line gives 25, as the Inspector would, but Start sets 10 again before logging."),
            new PredictQuestion(
                """
                Dictionary<string, int> scene = new() { ["_hp"] = 45 };

                Console.WriteLine(Load(scene, "_health", 30));

                int Load(Dictionary<string, int> saved, string field, int initial) =>
                    saved.TryGetValue(field, out int value) ? value : initial;
                """,
                "In this model of loading, _hp was renamed _health. What does it print?",
                ["30", "45", "0", "75"],
                0,
                "Nothing is saved under _health, so the initial value is used. The 45 under _hp is never found."),
            new PredictQuestion(
                """
                // The scene was saved with a Beast on Grey Wolf, whose Max Health was 30.
                // Then this line in the code was changed from = 30 to = 50, and saved.
                public class Beast : MonoBehaviour
                {
                    public int MaxHealth = 50;
                }
                """,
                "In Unity, what's Grey Wolf's Max Health now?",
                ["30", "50", "80", "0"],
                0,
                "The scene's saved value wins. Only a Beast added from now on, or one you Reset, starts at 50."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.5.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Stop overwriting the Inspector",
                Prompt = """
                    Start sets MaxHealth to 30, so the 45 the set-up lines give, as the Inspector would, is thrown away. Move the 30 to the field's initial value, and take the line out of Start, so it logs:

                    ```text
                    The Wild Boar has 45 health.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Beast boar = new GameObject("Wild Boar").AddComponent<Beast>();
                    boar.MaxHealth = 45;
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        public int MaxHealth;

                        void Start()
                        {
                            MaxHealth = 30;
                            Debug.Log($"The {name} has {MaxHealth} health.");
                        }
                    }
                    """,
                ExpectedOutput = "The Wild Boar has 45 health.",
                MustContain = ["public int MaxHealth = 30;"],
                Hint = "A default goes where the field is declared. Code in Start should read the Inspector's value, not set it.",
                Solution = """
                    using Sharpen.Engine;

                    Beast boar = new GameObject("Wild Boar").AddComponent<Beast>();
                    boar.MaxHealth = 45;
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        public int MaxHealth = 30;

                        void Start()
                        {
                            Debug.Log($"The {name} has {MaxHealth} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Hurt and healed",
                Prompt = """
                    Write a program with a script called `Beast` on a game object called `Black Wolf`. Its max health is a setting: a private serialized field `_maxHealth`, starting at 40. Its health is a private field `_health`, not serialized, set to the max in Awake. Start logs the health, takes 15 off it, then heals 30, never above the max (use Mathf.Min, which works like Math.Min), logging each:

                    ```text
                    The Black Wolf starts with 40 health.
                    Hit for 15: 25 left.
                    Healed 30: 40 left.
                    ```
                    """,
                ExpectedOutput = "The Black Wolf starts with 40 health.\nHit for 15: 25 left.\nHealed 30: 40 left.",
                MustContain = ["[SerializeField] private int _maxHealth = 40;", "private int _health;", "_health = _maxHealth;", "Mathf.Min("],
                MustNotContain = ["[SerializeField] private int _health", "25 left", "40 left"],
                Hint = "The heal is `_health = Mathf.Min(_maxHealth, _health + 30);`. Nothing ever changes `_maxHealth`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Black Wolf").AddComponent<Beast>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 40;
                        private int _health;

                        void Awake()
                        {
                            _health = _maxHealth;
                        }

                        void Start()
                        {
                            Debug.Log($"The {name} starts with {_health} health.");
                            _health -= 15;
                            Debug.Log($"Hit for 15: {_health} left.");
                            _health = Mathf.Min(_maxHealth, _health + 30);
                            Debug.Log($"Healed 30: {_health} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Load a value",
                Prompt = """
                    In plain C#, write a method `int Load(Dictionary<string, int> scene, string field, int initial)` that gives back the value saved in the scene under the field's name, or the initial value if there's nothing saved under it. With a scene holding `["_maxHealth"] = 45`, load `_maxHealth` with an initial value of 30, and `_armour` with an initial value of 2:

                    ```text
                    _maxHealth: 45
                    _armour: 2
                    ```
                    """,
                ExpectedOutput = "_maxHealth: 45\n_armour: 2",
                MustContain = ["int Load(Dictionary<string, int> scene, string field, int initial)", "TryGetValue(", "\"_maxHealth\", 30)", "\"_armour\", 2)"],
                MustNotContain = ["_maxHealth: 45", "_armour: 2"],
                Hint = "`scene.TryGetValue(field, out int saved) ? saved : initial` is the whole of Load.",
                Solution = """
                    Dictionary<string, int> savedScene = new() { ["_maxHealth"] = 45 };

                    Console.WriteLine($"_maxHealth: {Load(savedScene, "_maxHealth", 30)}");
                    Console.WriteLine($"_armour: {Load(savedScene, "_armour", 2)}");

                    int Load(Dictionary<string, int> scene, string field, int initial) =>
                        scene.TryGetValue(field, out int saved) ? saved : initial;
                    """,
            },
            new Exercise
            {
                Id = "5.5.8.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: a value only the Inspector sets",
                Prompt = """
                    Without looking back, write a program with a game object called `Gargoyle` holding two scripts. `Gargoyle` has a private serialized field `_stoneSkin`, starting at 3, and a read-only property `StoneSkin` that gives it back. `Mason` gets the Gargoyle with GetComponent in its Start, returning if there's none, and logs:

                    ```text
                    The Gargoyle's stone skin turns 3 of every blow.
                    ```
                    """,
                ExpectedOutput = "The Gargoyle's stone skin turns 3 of every blow.",
                MustContain = ["[SerializeField] private int _stoneSkin = 3;", "public int StoneSkin => _stoneSkin;", "GetComponent<Gargoyle>()", ".StoneSkin}"],
                MustNotContain = ["turns 3", "public int StoneSkin = "],
                Hint = "The same shape as lesson 5.5.2's lantern and lamplighter: a private serialized field, a property with =>, and a second script that reads it.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject statue = new GameObject("Gargoyle");
                    statue.AddComponent<Gargoyle>();
                    statue.AddComponent<Mason>();
                    Application.Run();

                    public class Gargoyle : MonoBehaviour
                    {
                        [SerializeField] private int _stoneSkin = 3;

                        public int StoneSkin => _stoneSkin;
                    }

                    public class Mason : MonoBehaviour
                    {
                        void Start()
                        {
                            Gargoyle? gargoyle = GetComponent<Gargoyle>();
                            if (gargoyle == null)
                            {
                                return;
                            }

                            Debug.Log($"The {name}'s stone skin turns {gargoyle.StoneSkin} of every blow.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Formerly known as",
                Prompt = """
                    In plain C#, write `int Load(Dictionary<string, int> scene, string field, int initial, string? formerly = null)`. It gives back the value saved under the field's name if there is one; otherwise, if `formerly` isn't null, the value saved under that old name if there is one; otherwise the initial value. The scene holds `["_hp"] = 45`: a field saved before it was renamed `_health`. Load `_health` with an initial value of 30, first without an old name, then with `formerly: "_hp"`:

                    ```text
                    Renamed: 30
                    Renamed, with FormerlySerializedAs: 45
                    ```
                    """,
                ExpectedOutput = "Renamed: 30\nRenamed, with FormerlySerializedAs: 45",
                MustContain = ["string? formerly = null", "TryGetValue(", "formerly: \"_hp\""],
                MustNotContain = ["Renamed: 30", "FormerlySerializedAs: 45"],
                Hint = "Two ifs, each with TryGetValue, then `return initial;`. The second if starts `formerly is not null &&`.",
                Solution = """
                    Dictionary<string, int> savedScene = new() { ["_hp"] = 45 };

                    Console.WriteLine($"Renamed: {Load(savedScene, "_health", 30)}");
                    Console.WriteLine($"Renamed, with FormerlySerializedAs: {Load(savedScene, "_health", 30, formerly: "_hp")}");

                    int Load(Dictionary<string, int> scene, string field, int initial, string? formerly = null)
                    {
                        if (scene.TryGetValue(field, out int saved))
                        {
                            return saved;
                        }

                        if (formerly is not null && scene.TryGetValue(formerly, out int old))
                        {
                            return old;
                        }

                        return initial;
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The frost spell's slip",
                Prompt = """
                    Beast's fields are public, so the Frost script took its damage off MaxHealth by mistake, and the log reads `30 of 18`. Close Beast up: max health becomes a private serialized field `_maxHealth`, starting at 30, with a read-only property `MaxHealth`; Health becomes an auto-property with a private set, set from `_maxHealth` in Awake; and a public method `TakeDamage(int damage)` takes damage off Health, never below 0 (use Mathf.Max). Then Frost calls TakeDamage instead, and it logs:

                    ```text
                    Frost bites the Grey Wolf: 18 of 30 left.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject wolf = new GameObject("Grey Wolf");
                    wolf.AddComponent<Beast>();
                    wolf.AddComponent<Frost>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        public int MaxHealth = 30;
                        public int Health = 30;
                    }

                    public class Frost : MonoBehaviour
                    {
                        void Start()
                        {
                            Beast? beast = GetComponent<Beast>();
                            if (beast == null)
                            {
                                return;
                            }

                            beast.MaxHealth -= 12;
                            Debug.Log($"Frost bites the {name}: {beast.Health} of {beast.MaxHealth} left.");
                        }
                    }
                    """,
                ExpectedOutput = "Frost bites the Grey Wolf: 18 of 30 left.",
                MustContain = ["[SerializeField] private int _maxHealth = 30;", "public int MaxHealth => _maxHealth;", "public int Health { get; private set; }", "public void TakeDamage(int damage)", "beast.TakeDamage(12);"],
                MustNotContain = ["public int MaxHealth = 30;", "beast.MaxHealth -="],
                Hint = "Once MaxHealth is read-only and Health's set is private, `beast.MaxHealth -= 12;` won't compile: the only way in is TakeDamage.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject wolf = new GameObject("Grey Wolf");
                    wolf.AddComponent<Beast>();
                    wolf.AddComponent<Frost>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 30;

                        public int MaxHealth => _maxHealth;

                        public int Health { get; private set; }

                        void Awake()
                        {
                            Health = _maxHealth;
                        }

                        public void TakeDamage(int damage)
                        {
                            Health = Mathf.Max(0, Health - damage);
                        }
                    }

                    public class Frost : MonoBehaviour
                    {
                        void Start()
                        {
                            Beast? beast = GetComponent<Beast>();
                            if (beast == null)
                            {
                                return;
                            }

                            beast.TakeDamage(12);
                            Debug.Log($"Frost bites the {name}: {beast.Health} of {beast.MaxHealth} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Old wolves and new",
                Prompt = """
                    In plain C#, model what happens after the code's initial value for MaxHealth changes from 30 to 50. Use the Load method from exercise 3, with a local constant `CodeDefault` of 50. Three wolves' saved values are dictionaries: Grey Wolf saved `["MaxHealth"] = 30`, Black Wolf saved `["MaxHealth"] = 45`, and New Wolf, added after the change, has nothing saved. Load and log each. Then model Reset on the grey wolf, by saving the code's value under MaxHealth, and load it again:

                    ```text
                    Grey Wolf: 30
                    Black Wolf: 45
                    New Wolf: 50
                    Grey Wolf after Reset: 50
                    ```
                    """,
                ExpectedOutput = "Grey Wolf: 30\nBlack Wolf: 45\nNew Wolf: 50\nGrey Wolf after Reset: 50",
                MustContain = ["const int CodeDefault = 50;", "int Load(Dictionary<string, int> scene, string field, int initial)", "greyWolf[\"MaxHealth\"] = CodeDefault;"],
                MustNotContain = ["Wolf: 30", "Wolf: 45", "Wolf: 50"],
                Hint = "Make the three dictionaries, `greyWolf`, `blackWolf` and `newWolf`, then log `Load(greyWolf, \"MaxHealth\", CodeDefault)` and the others.",
                Solution = """
                    const int CodeDefault = 50;

                    Dictionary<string, int> greyWolf = new() { ["MaxHealth"] = 30 };
                    Dictionary<string, int> blackWolf = new() { ["MaxHealth"] = 45 };
                    Dictionary<string, int> newWolf = new();

                    Console.WriteLine($"Grey Wolf: {Load(greyWolf, "MaxHealth", CodeDefault)}");
                    Console.WriteLine($"Black Wolf: {Load(blackWolf, "MaxHealth", CodeDefault)}");
                    Console.WriteLine($"New Wolf: {Load(newWolf, "MaxHealth", CodeDefault)}");

                    greyWolf["MaxHealth"] = CodeDefault;
                    Console.WriteLine($"Grey Wolf after Reset: {Load(greyWolf, "MaxHealth", CodeDefault)}");

                    int Load(Dictionary<string, int> scene, string field, int initial) =>
                        scene.TryGetValue(field, out int saved) ? saved : initial;
                    """,
            },
            new Exercise
            {
                Id = "5.5.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Loading a whole script",
                Prompt = """
                    In plain C#, model loading one script after some of its fields were renamed. The saved scene holds:

                    ```
                    Dictionary<string, int> saved = new() { ["_hp"] = 45, ["_pace"] = 6, ["_mana"] = 20, ["_rage"] = 3 };
                    ```

                    The script's fields now are an array of `(string Name, int Initial, string? Formerly)`: `("_health", 30, "_hp")`, `("_armour", 2, null)` and `("_speed", 4, "_pace")`. For each field, log its loaded value and where it came from: `(saved)` if found under its name, `(saved as _pace)` if found under its old name, or `(code)`. Keep the names that were used in a list. Then log the saved names nothing used, which Unity would drop, in A to Z order with OrderBy:

                    ```text
                    _health: 45 (saved as _hp)
                    _armour: 2 (code)
                    _speed: 6 (saved as _pace)
                    Dropped: _mana, _rage
                    ```
                    """,
                ExpectedOutput = "_health: 45 (saved as _hp)\n_armour: 2 (code)\n_speed: 6 (saved as _pace)\nDropped: _mana, _rage",
                MustContain = ["(string Name, int Initial, string? Formerly)[]", "TryGetValue(", "OrderBy(", "foreach"],
                MustNotContain = ["Dropped: _mana", "45 (saved"],
                Hint = "In the foreach, try the name, then the old name, then fall back to the initial value, adding each name you find to `used`. At the end: `saved.Keys.Where(key => !used.Contains(key)).OrderBy(key => key)`.",
                Solution = """
                    Dictionary<string, int> saved = new() { ["_hp"] = 45, ["_pace"] = 6, ["_mana"] = 20, ["_rage"] = 3 };
                    (string Name, int Initial, string? Formerly)[] fields = [("_health", 30, "_hp"), ("_armour", 2, null), ("_speed", 4, "_pace")];
                    List<string> used = [];

                    foreach ((string Name, int Initial, string? Formerly) field in fields)
                    {
                        if (saved.TryGetValue(field.Name, out int value))
                        {
                            used.Add(field.Name);
                            Console.WriteLine($"{field.Name}: {value} (saved)");
                        }
                        else if (field.Formerly is not null && saved.TryGetValue(field.Formerly, out int old))
                        {
                            used.Add(field.Formerly);
                            Console.WriteLine($"{field.Name}: {old} (saved as {field.Formerly})");
                        }
                        else
                        {
                            Console.WriteLine($"{field.Name}: {field.Initial} (code)");
                        }
                    }

                    IEnumerable<string> dropped = saved.Keys.Where(key => !used.Contains(key)).OrderBy(key => key);
                    Console.WriteLine($"Dropped: {string.Join(", ", dropped)}");
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.5.8.pc1",
                Title = "The scene's value wins",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Gargoyle, with the code below.
                    2. Choose GameObject > Create Empty, name it Gargoyle, add the Gargoyle script, and save the scene.
                    3. In your IDE, change the 3 to 5, and save. Switch to Unity, wait for it to reload, and read Gargoyle's Stone Skin.
                    4. Make another empty game object called Second Gargoyle, add the Gargoyle script, and read its Stone Skin.
                    5. Select Gargoyle again. Click the ⋮ at the top right of Gargoyle (Script) in the Inspector, and choose Reset.
                    6. Save the scene.

                    ```
                    using UnityEngine;

                    public class Gargoyle : MonoBehaviour
                    {
                        [SerializeField] private int _stoneSkin = 3;

                        void Start()
                        {
                            Debug.Log($"The {name}'s stone skin turns {_stoneSkin} of every blow.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    After step 3, Gargoyle's Stone Skin still says 3: the scene's saved value beats the code's new 5. Second Gargoyle, added after the change, says 5. After Reset, Gargoyle says 5 too.
                    """,
                Troubleshooting = """
                    - Gargoyle says 5 after step 3: the scene wasn't saved in step 2, so there was no saved value yet. That's the trap the other way round; carry on.
                    - There's no Reset: you opened the game object's menu, not the script's. Use the ⋮ on the Gargoyle (Script) bar itself; right-clicking that bar opens the same menu.
                    - Second Gargoyle says 3: the code change wasn't saved, or Unity hadn't reloaded. Save, switch back, and wait.
                    """,
            },
            new PcTask
            {
                Id = "5.5.8.pc2",
                Title = "Lose a value to a rename, then keep one",
                Steps = """
                    1. Set Gargoyle's Stone Skin to 8, press Enter, and save the scene.
                    2. In your IDE, rename the field `_stoneSkin` to `_hide`, in both places it's used, and save. Switch to Unity, and read Gargoyle's script in the Inspector.
                    3. Set Hide to 8 again, press Enter, and save the scene.
                    4. Now rename `_hide` to `_armour`, in both places, and this time put `[FormerlySerializedAs("_hide")]` on the line above the field, and `using UnityEngine.Serialization;` at the top of the file. Save, switch to Unity, and read the Inspector again.

                    ```
                    using UnityEngine;
                    using UnityEngine.Serialization;

                    public class Gargoyle : MonoBehaviour
                    {
                        [FormerlySerializedAs("_hide")]
                        [SerializeField] private int _armour = 5;

                        void Start()
                        {
                            Debug.Log($"The {name}'s stone skin turns {_armour} of every blow.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    After step 2, the box is labelled Hide and holds 5, the code's value: the 8 saved under `_stoneSkin` matches nothing, and is lost. After step 4, the box is labelled Armour and holds 8: FormerlySerializedAs told Unity where the saved value belonged.
                    """,
                Troubleshooting = """
                    - CS0246, 'FormerlySerializedAs' could not be found: the `using UnityEngine.Serialization;` line is missing.
                    - Armour holds 5: the old name in the attribute doesn't match, letter for letter, or the scene wasn't saved in step 3. Check the spelling, including the underscore.
                    - A red error about `_stoneSkin` or `_hide`: you renamed the field but not where Start uses it.
                    """,
            },
            new PcTask
            {
                Id = "5.5.8.pc3",
                Title = "Code that overwrites the Inspector",
                Steps = """
                    1. In Gargoyle's Start, add `_armour = 1;` as the first line, and save.
                    2. Make sure Gargoyle's Armour says 8 in the Inspector. Press Play, read the Console window, and stop.
                    3. Take the line out again, save, press Play, read the Console window, and stop.
                    4. Save the scene.
                    """,
                Expected = """
                    With the line, the Console window shows `The Gargoyle's stone skin turns 1 of every blow.`, though the Inspector said 8: Start threw the Inspector's value away. Without it, it shows 8. Second Gargoyle logs a line of its own too, before or after: Unity promises no order between them.
                    """,
                Troubleshooting = """
                    - It says 8 with the line in: the file wasn't saved before you pressed Play.
                    - It says 5 without the line: the 8 was lost to a rename in the last task. Set it again in Edit mode, and save.
                    - Only one line is logged: Second Gargoyle's script is missing or disabled. That's fine for this task.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.5.8.d1",
                Prompt = """
                    The wolf's damage is taken off its max health, a setting from the Inspector, so the max is spent along with the health, and it logs `13 of 13`. Keep the health in a private field of its own, `_health`, not serialized, set from `_maxHealth` in Awake, and take damage off that instead, so it logs:

                    ```text
                    The Grey Wolf: 13 of 30 health.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Grey Wolf").AddComponent<Beast>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 30;

                        void Start()
                        {
                            TakeDamage(12);
                            TakeDamage(5);
                            Debug.Log($"The {name}: {_maxHealth} of {_maxHealth} health.");
                        }

                        private void TakeDamage(int damage)
                        {
                            _maxHealth -= damage;
                        }
                    }
                    """,
                ExpectedOutput = "The Grey Wolf: 13 of 30 health.",
                Hint = "A setting shouldn't change as the game plays. What changes is the health, which needs a field of its own.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Grey Wolf").AddComponent<Beast>();
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        [SerializeField] private int _maxHealth = 30;
                        private int _health;

                        void Awake()
                        {
                            _health = _maxHealth;
                        }

                        void Start()
                        {
                            TakeDamage(12);
                            TakeDamage(5);
                            Debug.Log($"The {name}: {_health} of {_maxHealth} health.");
                        }

                        private void TakeDamage(int damage)
                        {
                            _health -= damage;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A Beast is in a saved scene with Max Health 30. You change the code's = 30 to = 50. What does that Beast have now?",
                null,
                ["30: the scene's saved value wins", "50: the code always wins", "80", "It asks you which to keep"],
                0,
                "The code's initial value only shows where nothing is saved: a new component, or after Reset."),
            new QuizQuestion(
                "You rename a serialized field from _hp to _health. What happens to its saved value?",
                null,
                ["It's lost, unless you add [FormerlySerializedAs(\"_hp\")] to the field", "Unity moves it to the new name by itself", "The scene won't load", "It's kept as long as the type is the same"],
                0,
                "Unity finds saved values by name. FormerlySerializedAs, from UnityEngine.Serialization, gives it the old name too."),
            new QuizQuestion(
                "Why shouldn't Start set a serialized field, such as _maxHealth = 30;?",
                null,
                ["It throws away whatever the Inspector held, so the Inspector seems broken", "Start can't change fields", "It stops the field being saved", "It makes the field public"],
                0,
                "Put defaults in the initial value, and keep values that change in play in fields of their own."),
            new QuizQuestion(
                "What does Reset in a script's ⋮ menu do?",
                null,
                ["Gives every one of the script's values the code's initial value again", "Undoes the last change only", "Restarts the game", "Deletes the script"],
                0,
                "It's how to apply a new default from the code to a component that's already in a scene."),
            new QuizQuestion(
                "Why can't you try [FormerlySerializedAs] on your phone?",
                null,
                ["Sharpen Engine hasn't got it, and there are no scene files to load from", "It only works on properties", "It needs a breakpoint", "It's spelt differently in Sharpen"],
                0,
                "It's about loading saved scenes, which only Unity has. The PC tasks show it working."),
        ],
        RecapCards =
        [
            new RecapCard("5.5.8.c1", "Changing a field's initial value in code doesn't change the game object in your scene. Why?", "The scene's saved value wins. Only new components start with the new value; Reset or retype it for one already there."),
            new RecapCard("5.5.8.c2", "How do you rename a serialized field without losing its value?", "Add [FormerlySerializedAs(\"oldName\")] to it, with using UnityEngine.Serialization; at the top."),
            new RecapCard("5.5.8.c3", "Where do a default and a changing value each belong?", "The default in the serialized field's initial value; the changing value in a field of its own, not serialized, filled from it."),
            new RecapCard("5.5.8.c4", "What's the risk of a public field?", "Any script can change it, by mistake. A [SerializeField] private field with a read-only property can only be changed by the Inspector and the script."),
        ],
    };

    private static LessonContent ProjectTheHeroSetUpInTheInspector() => new()
    {
        LessonId = "5.5.9",
        Concept = """
            **What you'll build:** Ayla, Emberfall's hero, as a script you set up in the Inspector. A HeroSheet holds her calling, her level, a line of her story and a block of stats; works out her health from Emberfall's formula; and draws the weapon linked to it, with a bonus from the stat her calling fights with. It uses the whole unit: [SerializeField] private fields, an enum and a [System.Serializable] stat block, [field: SerializeField] on a property, Header, Tooltip, Range and TextArea, and a reference field.

            **A sample run:**

            ```text
            Ayla, a level 3 Ranger
            A ranger from the Ashwood, looking for her brother.
            Might 9, Finesse 14, Will 10, Vigour 12
            Health: 212
            Ayla draws the Ashwood Bow: each hit does 11 damage (9 + 2 from Finesse).
            ```

            On your phone, the values in the code are the Inspector's: they're what a new HeroSheet starts with. At your PC, you'll change them in the Inspector and watch the same lines change, with no change to the code.

            **The plan:**

            1. Who she is: a HeroSheet with a calling and a level.
            2. Her stats: a [System.Serializable] StatBlock, held by the sheet.
            3. Her health: Emberfall's formula, 50, plus 14 a level, plus 10 for each point of Vigour, with the numbers as constants.
            4. Her weapon: a Weapon script on the Ashwood Bow, her child, linked to the sheet's reference field.
            5. Her hit: the weapon's damage, plus half of how far her main stat is above 10.
            6. A tidy Inspector, and her story: headings, sliders, a tooltip and a text area.

            Each step is an exercise, and each starts from your code for the step before, with the comment `// Emberfall: the hero, set up in the Inspector` at the top. Then the PC tasks build the same hero in Emberfall's Unity project, set her up in the Inspector, and commit her to Git.
            """,
        UnderTheHood = """
            **One step at a time.** Each step adds one thing and one line, or changes one, so when a step's output is wrong, the mistake is in what you just wrote. The weapon comes before the hit, so you see the link working before the maths leans on it; the Inspector attributes come last, because they change nothing the game logs, only what the Inspector looks like.

            **Settings in the Inspector, rules in the code.** Everything a designer might change is serialized: calling, level, story, stats, the weapon. Everything that's a rule of the game isn't: the health formula's numbers are constants, and health and the hit are worked out from the settings each time. So the Inspector can change Ayla, but never the rules every hero follows.

            **Testing what you can't see.** On your phone, the attributes can't be checked by what's logged, so they're checked by eye in the Hierarchy view, and for real in Unity's Inspector at the PC. The numbers can be checked: work out the health and the hit by hand before you run each step, and compare.

            **What comes next.** The health formula and the hit are rules of the game, written inside a script for now. Unit 5.10 moves rules like these into a plain C# assembly, and unit 5.11 tests them; unit 5.7 moves data like the stat block into assets of its own.
            """,
        Examples =
        [
            new WorkedExample(
                "A beast's sheet",
                """
                using Sharpen.Engine;

                new GameObject("Marsh Lurker").AddComponent<BeastSheet>();
                Application.Run();

                public enum Family { Beast, Undead, Spirit }

                [System.Serializable]
                public class Senses
                {
                    [Range(0, 10)] public int Sight = 5;
                    [Range(0, 10)] public int Smell = 5;
                }

                public class BeastSheet : MonoBehaviour
                {
                    [Header("Who")]
                    [SerializeField] private Family _family = Family.Beast;
                    [Range(1, 60)]
                    [SerializeField] private int _level = 4;

                    [Header("Senses")]
                    [SerializeField] private Senses _senses = new Senses { Sight = 2, Smell = 9 };

                    void Start()
                    {
                        Debug.Log($"{name}, a level {_level} {_family}");
                        string hunts = _senses.Smell > _senses.Sight ? "by smell" : "by sight";
                        Debug.Log($"Sight {_senses.Sight}, Smell {_senses.Smell}: it hunts {hunts}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Marsh Lurker, a level 4 Beast
                Sight 2, Smell 9: it hunts by smell.
                ```

                The same shape as the hero's sheet, smaller: an enum, a level with a slider, and a [System.Serializable] block with sliders of its own, all under headings. Start reads the settings and works something out from them.

                **Try this:** swap the senses, Sight 9 and Smell 2. It hunts by sight.
                """),
            new WorkedExample(
                "A keeper and her lantern",
                """
                using Sharpen.Engine;

                GameObject keeper = new GameObject("Hester");
                GameObject lamp = new GameObject("Storm Lantern");
                lamp.transform.SetParent(keeper.transform);
                Lantern lantern = lamp.AddComponent<Lantern>();
                Keeper hester = keeper.AddComponent<Keeper>();
                hester.Carried = lantern;
                Application.Run();

                public class Lantern : MonoBehaviour
                {
                    [field: SerializeField] public int Oil { get; private set; } = 6;
                }

                public class Keeper : MonoBehaviour
                {
                    private const int HoursPerOil = 2;

                    [Header("Gear")]
                    [Tooltip("Drag the lantern's game object here.")]
                    public Lantern? Carried;

                    void Start()
                    {
                        if (Carried == null)
                        {
                            Debug.LogError($"{name} has no lantern. Link one in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} lights the {Carried.name}: {Carried.Oil * HoursPerOil} hours of light.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Hester lights the Storm Lantern: 12 hours of light.
                ```

                The lantern is Hester's child in the Hierarchy, but she doesn't search for it: the set-up lines link it, as you'd drag it in the Inspector. The oil is a setting on the lantern; how many hours each measure of oil lasts is a rule, so it's a constant.

                **Try this:** take out the link line. The red error says what to do.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Brom").AddComponent<HeroSheet>();
                Application.Run();

                public class HeroSheet : MonoBehaviour
                {
                    private const int BaseHealth = 50;

                    [SerializeField] private int _level = 2;
                    [SerializeField] private int _vigour = 13;

                    public int MaxHealth => BaseHealth + _level * 14 + _vigour * 10;

                    void Start()
                    {
                        Debug.Log($"{name}: {MaxHealth} health");
                    }
                }
                """,
                "What does this print?",
                ["Brom: 208 health", "Brom: 194 health", "Brom: 180 health", "Brom: 78 health"],
                0,
                "50 + 2 × 14 + 13 × 10 is 50 + 28 + 130, which is 208."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Debug.Log((14 - 10) / 2);
                Debug.Log((9 - 10) / 2);
                Debug.Log((17 - 10) / 2);
                """,
                "These are hit bonuses for stats of 14, 9 and 17. What does this print?",
                ["2, then 0, then 3", "2, then -1, then 3", "2, then 0, then 4", "2, then -0.5, then 3.5"],
                0,
                "Dividing whole numbers drops the part after the point, towards 0: 4 / 2 is 2, -1 / 2 is 0, and 7 / 2 is 3."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.5.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: who she is",
                Prompt = """
                    Start from an empty file. Write the comment `// Emberfall: the hero, set up in the Inspector`, then make a game object called `Ayla` holding a `HeroSheet` script. Declare an enum `Calling` with Guardian, Ranger and Cleric. HeroSheet has two private serialized fields: `_calling`, starting at Ranger, and `_level`, starting at 3. Start logs:

                    ```text
                    Ayla, a level 3 Ranger
                    ```
                    """,
                ExpectedOutput = "Ayla, a level 3 Ranger",
                MustContain = ["// Emberfall: the hero, set up in the Inspector", "enum Calling", "[SerializeField] private Calling _calling = Calling.Ranger;", "[SerializeField] private int _level = 3;", "AddComponent<HeroSheet>()", "{name}"],
                MustNotContain = ["level 3 Ranger"],
                Hint = "`GameObject ayla = new GameObject(\"Ayla\");`, then `ayla.AddComponent<HeroSheet>();`. Start logs `$\"{name}, a level {_level} {_calling}\"`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<HeroSheet>();
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    public class HeroSheet : MonoBehaviour
                    {
                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: her stats",
                Prompt = """
                    Add a class `StatBlock`, marked [System.Serializable], with four public int fields, `Might`, `Finesse`, `Will` and `Vigour`, each starting at 10. Give HeroSheet a private serialized field `_stats`, holding a StatBlock made with an object initializer: Might 9, Finesse 14, Will 10 and Vigour 12. Start logs them after the first line:

                    ```text
                    Ayla, a level 3 Ranger
                    Might 9, Finesse 14, Will 10, Vigour 12
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<HeroSheet>();
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    public class HeroSheet : MonoBehaviour
                    {
                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla, a level 3 Ranger\nMight 9, Finesse 14, Will 10, Vigour 12",
                MustContain = ["Serializable]", "public class StatBlock", "public int Vigour = 10;", "[SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };", "{_stats.Finesse}"],
                MustNotContain = ["Finesse 14"],
                Hint = "StatBlock goes beside the enum, after the set-up lines. The log reads each of `_stats.Might`, `_stats.Finesse`, `_stats.Will` and `_stats.Vigour`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<HeroSheet>();
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        public int Might = 10;
                        public int Finesse = 10;
                        public int Will = 10;
                        public int Vigour = 10;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: her health",
                Prompt = """
                    Emberfall's health is 50, plus 14 for each level, plus 10 for each point of Vigour. Give HeroSheet three private constants, `BaseHealth` (50), `HealthPerLevel` (14) and `HealthPerVigour` (10), at the top of the class, and a read-only property `MaxHealth` that works out the health from them, the level and the stats. Constants aren't serialized: they're rules, not settings. Start logs it last:

                    ```text
                    Ayla, a level 3 Ranger
                    Might 9, Finesse 14, Will 10, Vigour 12
                    Health: 212
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<HeroSheet>();
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        public int Might = 10;
                        public int Finesse = 10;
                        public int Will = 10;
                        public int Vigour = 10;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla, a level 3 Ranger\nMight 9, Finesse 14, Will 10, Vigour 12\nHealth: 212",
                MustContain = ["private const int BaseHealth = 50;", "private const int HealthPerLevel = 14;", "private const int HealthPerVigour = 10;", "public int MaxHealth =>", "{MaxHealth}"],
                MustNotContain = ["212"],
                Hint = "`public int MaxHealth => BaseHealth + _level * HealthPerLevel + _stats.Vigour * HealthPerVigour;`",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<HeroSheet>();
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        public int Might = 10;
                        public int Finesse = 10;
                        public int Will = 10;
                        public int Vigour = 10;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        public int MaxHealth => BaseHealth + _level * HealthPerLevel + _stats.Vigour * HealthPerVigour;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                            Debug.Log($"Health: {MaxHealth}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.9.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: her weapon",
                Prompt = """
                    Add a script `Weapon` with an auto-property `Damage`, with a private set and [field: SerializeField], starting at 9. In the set-up lines, make a game object called `Ashwood Bow`, make it Ayla's child with SetParent, and add a Weapon to it. Give HeroSheet a public reference field `Wielded` for a Weapon, which the set-up lines link to the bow, as dragging it there would. Start logs an error and returns if nothing's linked; otherwise it logs the weapon last:

                    ```text
                    Ayla, a level 3 Ranger
                    Might 9, Finesse 14, Will 10, Vigour 12
                    Health: 212
                    Ayla draws the Ashwood Bow: 9 damage.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<HeroSheet>();
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        public int Might = 10;
                        public int Finesse = 10;
                        public int Will = 10;
                        public int Vigour = 10;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        public int MaxHealth => BaseHealth + _level * HealthPerLevel + _stats.Vigour * HealthPerVigour;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                            Debug.Log($"Health: {MaxHealth}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla, a level 3 Ranger\nMight 9, Finesse 14, Will 10, Vigour 12\nHealth: 212\nAyla draws the Ashwood Bow: 9 damage.",
                MustContain = ["[field: SerializeField] public int Damage { get; private set; } = 9;", "new GameObject(\"Ashwood Bow\")", "SetParent(", "public Weapon? Wielded;", ".Wielded = ", "Wielded == null"],
                MustNotContain = ["9 damage"],
                Hint = "Set-up: make the bow, `bow.transform.SetParent(ayla.transform);`, keep `bow.AddComponent<Weapon>()` and `ayla.AddComponent<HeroSheet>()` in variables, then link them. In Start, the null check comes before the last log.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    GameObject bow = new GameObject("Ashwood Bow");
                    bow.transform.SetParent(ayla.transform);
                    Weapon weapon = bow.AddComponent<Weapon>();
                    HeroSheet sheet = ayla.AddComponent<HeroSheet>();
                    sheet.Wielded = weapon;
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        public int Might = 10;
                        public int Finesse = 10;
                        public int Will = 10;
                        public int Vigour = 10;
                    }

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 9;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        public Weapon? Wielded;

                        public int MaxHealth => BaseHealth + _level * HealthPerLevel + _stats.Vigour * HealthPerVigour;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                            Debug.Log($"Health: {MaxHealth}");
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} draws the {Wielded.name}: {Wielded.Damage} damage.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: her hit",
                Prompt = """
                    Each calling fights with one stat: a Guardian with Might, a Ranger with Finesse, and a Cleric with Will. Add a private method `(int Value, string Name) MainStat()` to HeroSheet: a switch expression on `_calling` that gives back the stat and its name. In Start, keep its result in a variable called `stat`, work out the bonus as `(stat.Value - 10) / 2`, and change the last line to show the whole hit:

                    ```text
                    Ayla, a level 3 Ranger
                    Might 9, Finesse 14, Will 10, Vigour 12
                    Health: 212
                    Ayla draws the Ashwood Bow: each hit does 11 damage (9 + 2 from Finesse).
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    GameObject bow = new GameObject("Ashwood Bow");
                    bow.transform.SetParent(ayla.transform);
                    Weapon weapon = bow.AddComponent<Weapon>();
                    HeroSheet sheet = ayla.AddComponent<HeroSheet>();
                    sheet.Wielded = weapon;
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        public int Might = 10;
                        public int Finesse = 10;
                        public int Will = 10;
                        public int Vigour = 10;
                    }

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 9;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        public Weapon? Wielded;

                        public int MaxHealth => BaseHealth + _level * HealthPerLevel + _stats.Vigour * HealthPerVigour;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                            Debug.Log($"Health: {MaxHealth}");
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} draws the {Wielded.name}: {Wielded.Damage} damage.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla, a level 3 Ranger\nMight 9, Finesse 14, Will 10, Vigour 12\nHealth: 212\nAyla draws the Ashwood Bow: each hit does 11 damage (9 + 2 from Finesse).",
                MustContain = ["private (int Value, string Name) MainStat()", "_calling switch", "(stat.Value - 10) / 2", "{stat.Name}"],
                MustNotContain = ["11 damage", "2 from Finesse"],
                Hint = "`private (int Value, string Name) MainStat() => _calling switch { Calling.Guardian => (_stats.Might, \"Might\"), Calling.Ranger => (_stats.Finesse, \"Finesse\"), _ => (_stats.Will, \"Will\") };`",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    GameObject bow = new GameObject("Ashwood Bow");
                    bow.transform.SetParent(ayla.transform);
                    Weapon weapon = bow.AddComponent<Weapon>();
                    HeroSheet sheet = ayla.AddComponent<HeroSheet>();
                    sheet.Wielded = weapon;
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        public int Might = 10;
                        public int Finesse = 10;
                        public int Will = 10;
                        public int Vigour = 10;
                    }

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 9;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        public Weapon? Wielded;

                        public int MaxHealth => BaseHealth + _level * HealthPerLevel + _stats.Vigour * HealthPerVigour;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                            Debug.Log($"Health: {MaxHealth}");
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            (int Value, string Name) stat = MainStat();
                            int bonus = (stat.Value - 10) / 2;
                            Debug.Log($"{name} draws the {Wielded.name}: each hit does {Wielded.Damage + bonus} damage ({Wielded.Damage} + {bonus} from {stat.Name}).");
                        }

                        private (int Value, string Name) MainStat() => _calling switch
                        {
                            Calling.Guardian => (_stats.Might, "Might"),
                            Calling.Ranger => (_stats.Finesse, "Finesse"),
                            _ => (_stats.Will, "Will"),
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.5.9.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: a tidy Inspector, and her story",
                Prompt = """
                    Finish the sheet for the Inspector, and the project:

                    - Put `[Header("Who")]` above `_calling`, a slider from 1 to 60 on `_level`, and, after `_level`, a private serialized string `_story` with a [TextArea], starting at `"A ranger from the Ashwood, looking for her brother."`.
                    - Put `[Header("Stats")]` above `_stats`. In StatBlock, give each stat a slider from 1 to 20, and Vigour the tooltip `Each point adds 10 health.`
                    - Put `[Header("Gear")]` and the tooltip `Drag the weapon's game object here.` above Wielded.
                    - Start logs the story with `Debug.Log(_story);` straight after the first line.

                    ```text
                    Ayla, a level 3 Ranger
                    A ranger from the Ashwood, looking for her brother.
                    Might 9, Finesse 14, Will 10, Vigour 12
                    Health: 212
                    Ayla draws the Ashwood Bow: each hit does 11 damage (9 + 2 from Finesse).
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    GameObject bow = new GameObject("Ashwood Bow");
                    bow.transform.SetParent(ayla.transform);
                    Weapon weapon = bow.AddComponent<Weapon>();
                    HeroSheet sheet = ayla.AddComponent<HeroSheet>();
                    sheet.Wielded = weapon;
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        public int Might = 10;
                        public int Finesse = 10;
                        public int Will = 10;
                        public int Vigour = 10;
                    }

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 9;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [SerializeField] private int _level = 3;
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        public Weapon? Wielded;

                        public int MaxHealth => BaseHealth + _level * HealthPerLevel + _stats.Vigour * HealthPerVigour;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                            Debug.Log($"Health: {MaxHealth}");
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            (int Value, string Name) stat = MainStat();
                            int bonus = (stat.Value - 10) / 2;
                            Debug.Log($"{name} draws the {Wielded.name}: each hit does {Wielded.Damage + bonus} damage ({Wielded.Damage} + {bonus} from {stat.Name}).");
                        }

                        private (int Value, string Name) MainStat() => _calling switch
                        {
                            Calling.Guardian => (_stats.Might, "Might"),
                            Calling.Ranger => (_stats.Finesse, "Finesse"),
                            _ => (_stats.Will, "Will"),
                        };
                    }
                    """,
                ExpectedOutput = "Ayla, a level 3 Ranger\nA ranger from the Ashwood, looking for her brother.\nMight 9, Finesse 14, Will 10, Vigour 12\nHealth: 212\nAyla draws the Ashwood Bow: each hit does 11 damage (9 + 2 from Finesse).",
                MustContain = ["[Header(\"Who\")]", "[Range(1, 60)]", "[TextArea]", "[SerializeField] private string _story", "[Header(\"Stats\")]", "[Range(1, 20)]", "[Tooltip(\"Each point adds 10 health.\")]", "[Header(\"Gear\")]", "[Tooltip(\"Drag the weapon's game object here.\")]", "Debug.Log(_story);"],
                MustNotContain = ["Debug.Log(\"A ranger"],
                Hint = "The attributes change nothing that's logged: only the story line is new in the output. In StatBlock, `[Range(1, 20)] public int Might = 10;` and the same for the others.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the hero, set up in the Inspector
                    GameObject ayla = new GameObject("Ayla");
                    GameObject bow = new GameObject("Ashwood Bow");
                    bow.transform.SetParent(ayla.transform);
                    Weapon weapon = bow.AddComponent<Weapon>();
                    HeroSheet sheet = ayla.AddComponent<HeroSheet>();
                    sheet.Wielded = weapon;
                    Application.Run();

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        [Range(1, 20)] public int Might = 10;
                        [Range(1, 20)] public int Finesse = 10;
                        [Range(1, 20)] public int Will = 10;

                        [Tooltip("Each point adds 10 health.")]
                        [Range(1, 20)] public int Vigour = 10;
                    }

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 9;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        [Header("Who")]
                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [Range(1, 60)]
                        [SerializeField] private int _level = 3;
                        [TextArea]
                        [SerializeField] private string _story = "A ranger from the Ashwood, looking for her brother.";

                        [Header("Stats")]
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        [Header("Gear")]
                        [Tooltip("Drag the weapon's game object here.")]
                        public Weapon? Wielded;

                        public int MaxHealth => BaseHealth + _level * HealthPerLevel + _stats.Vigour * HealthPerVigour;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log(_story);
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                            Debug.Log($"Health: {MaxHealth}");
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            (int Value, string Name) stat = MainStat();
                            int bonus = (stat.Value - 10) / 2;
                            Debug.Log($"{name} draws the {Wielded.name}: each hit does {Wielded.Damage + bonus} damage ({Wielded.Damage} + {bonus} from {stat.Name}).");
                        }

                        private (int Value, string Name) MainStat() => _calling switch
                        {
                            Calling.Guardian => (_stats.Might, "Might"),
                            Calling.Ranger => (_stats.Finesse, "Finesse"),
                            _ => (_stats.Will, "Will"),
                        };
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.5.9.pc1",
                Title = "The hero sheet and the weapon, as Unity has them",
                Steps = """
                    1. Open Emberfall from Unity Hub. In the Project window, click Assets.
                    2. Make two MonoBehaviour Scripts, HeroSheet and Weapon, and give each the code below: your step 6 classes, as Unity has them. HeroSheet.cs holds the enum and StatBlock too. The weapon's link is a private serialized field, `_wielded`, with no ?.
                    3. Save both, switch to Unity, and check the Console window has no red errors.

                    ```
                    using UnityEngine;

                    public enum Calling { Guardian, Ranger, Cleric }

                    [System.Serializable]
                    public class StatBlock
                    {
                        [Range(1, 20)] public int Might = 10;
                        [Range(1, 20)] public int Finesse = 10;
                        [Range(1, 20)] public int Will = 10;

                        [Tooltip("Each point adds 10 health.")]
                        [Range(1, 20)] public int Vigour = 10;
                    }

                    public class HeroSheet : MonoBehaviour
                    {
                        private const int BaseHealth = 50;
                        private const int HealthPerLevel = 14;
                        private const int HealthPerVigour = 10;

                        [Header("Who")]
                        [SerializeField] private Calling _calling = Calling.Ranger;
                        [Range(1, 60)]
                        [SerializeField] private int _level = 3;
                        [TextArea]
                        [SerializeField] private string _story = "A ranger from the Ashwood, looking for her brother.";

                        [Header("Stats")]
                        [SerializeField] private StatBlock _stats = new StatBlock { Might = 9, Finesse = 14, Will = 10, Vigour = 12 };

                        [Header("Gear")]
                        [Tooltip("Drag the weapon's game object here.")]
                        [SerializeField] private Weapon _wielded;

                        public int MaxHealth => BaseHealth + _level * HealthPerLevel + _stats.Vigour * HealthPerVigour;

                        void Start()
                        {
                            Debug.Log($"{name}, a level {_level} {_calling}");
                            Debug.Log(_story);
                            Debug.Log($"Might {_stats.Might}, Finesse {_stats.Finesse}, Will {_stats.Will}, Vigour {_stats.Vigour}");
                            Debug.Log($"Health: {MaxHealth}");
                            if (_wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            (int Value, string Name) stat = MainStat();
                            int bonus = (stat.Value - 10) / 2;
                            Debug.Log($"{name} draws the {_wielded.name}: each hit does {_wielded.Damage + bonus} damage ({_wielded.Damage} + {bonus} from {stat.Name}).");
                        }

                        private (int Value, string Name) MainStat() => _calling switch
                        {
                            Calling.Guardian => (_stats.Might, "Might"),
                            Calling.Ranger => (_stats.Finesse, "Finesse"),
                            _ => (_stats.Will, "Will"),
                        };
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 9;
                    }
                    ```
                    """,
                Expected = """
                    Assets holds HeroSheet and Weapon, beside the scripts from earlier units and the Scenes folder, and the Console window has no red errors.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Weapon' could not be found`, in HeroSheet: Weapon.cs is missing, misnamed, or has an error of its own. Fix it first.
                    - An error about `?` or `Weapon?`: you copied the phone's public field. In Unity it's `[SerializeField] private Weapon _wielded;`.
                    - An error about 'Serializable': write `[System.Serializable]`, with System. in front.
                    """,
            },
            new PcTask
            {
                Id = "5.5.9.pc2",
                Title = "Set Ayla up in the Inspector",
                Steps = """
                    1. Open Assets, then Scenes, and make sure FirstScene is open: the Hierarchy's top line says FirstScene.
                    2. Click Ayla in the Hierarchy, the game object unit 5.4's project gave a lantern. Click Add Component, and add HeroSheet.
                    3. Choose GameObject > Create Empty, name it Ashwood Bow, and drag it onto Ayla in the Hierarchy, so it's her child. Add the Weapon script to it.
                    4. Select Ayla again, and drag Ashwood Bow from the Hierarchy onto HeroSheet's Wielded box. Rest the mouse pointer on Vigour's label inside Stats, and on Wielded's. Save the scene with Ctrl+S.
                    5. Make sure Clear on Play is on. Press Play, read the Console window, and stop.
                    6. In Edit mode, drag Level's slider to 5, and open Stats and set Finesse to 16. Save, press Play, read the Console window again, and stop.
                    """,
                Expected = """
                    HeroSheet (Script) shows three bold headings, Who, Stats and Gear: a Calling drop-down set to Ranger, a Level slider, a Story box, a Stats fold-out with four sliders, and Wielded, saying Ashwood Bow (Weapon) after the drag. The tooltips say `Each point adds 10 health.` and `Drag the weapon's game object here.`

                    The first play logs the sample run's five lines, from `Ayla, a level 3 Ranger` to `Ayla draws the Ashwood Bow: each hit does 11 damage (9 + 2 from Finesse).` After your changes, with no change to the code: `Ayla, a level 5 Ranger`, the story, `Might 9, Finesse 16, Will 10, Vigour 12`, `Health: 240`, and `Ayla draws the Ashwood Bow: each hit does 12 damage (9 + 3 from Finesse).` Lines from the cellar, the torch and the lantern (units 5.3 and 5.4) come before, after or among them: Unity promises no order between scripts.
                    """,
                Troubleshooting = """
                    - The red `Ayla has no weapon.`: the drag wasn't kept. Drag Ashwood Bow onto Wielded again in Edit mode, and save.
                    - Ashwood Bow won't drop onto Wielded: it has no Weapon script. Add one.
                    - Other lines start with Ayla too, such as `Ayla climbs down into the Old Cellar.`: that's the cellar's Ayla, whom CellarBuilder makes while the game plays. The HeroSheet's lines are the five above.
                    - The changes are gone after you stop: you made them in Play mode. Make them again in Edit mode.
                    """,
            },
            new PcTask
            {
                Id = "5.5.9.pc3",
                Title = "Read the scene's diff, commit and push",
                Steps = """
                    1. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    2. Type the commands below, one at a time. Read the diff before adding anything: press Space to page through it, and q to leave it.

                    ```text
                    git status
                    git diff Assets/Scenes/FirstScene.unity
                    git add Assets
                    git status
                    git commit -m "Add Ayla's hero sheet and her bow, set up in the Inspector"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The first git status lists `modified:   Assets/Scenes/FirstScene.unity` and, as untracked, HeroSheet.cs and Weapon.cs, each with its .meta file. The diff shows added lines for Ayla's HeroSheet, among them `_calling: 1` (Ranger, saved as its number), `_level: 5`, the story, `Might: 9` and `Finesse: 16` under `_stats:`, and `_wielded:` with a fileID; and for the bow, `<Damage>k__BackingField: 9`. The second git status lists all five files under Changes to be committed. The commit says `5 files changed`, git push ends with `main -> main`, and git log --oneline shows the new commit at the top.
                    """,
                Troubleshooting = """
                    - A .cs file is listed without its .meta file: Unity hasn't made it yet. Switch to Unity, wait for it to finish, and add again.
                    - The diff shows values you didn't mean to change: set them back in the Inspector, save, and look at the diff again before committing.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.5.9.d1",
                Prompt = """
                    Brom is a Guardian with Might 15 and an axe of 8, so each hit should do 8 + 2, but this logs 18. The bonus is half of how far the stat is above 10. Fix it so it logs:

                    ```text
                    Brom swings the Old Axe: each hit does 10 damage (8 + 2 from Might).
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject brom = new GameObject("Brom");
                    GameObject axe = new GameObject("Old Axe");
                    axe.transform.SetParent(brom.transform);
                    Weapon weapon = axe.AddComponent<Weapon>();
                    Fighter fighter = brom.AddComponent<Fighter>();
                    fighter.Wielded = weapon;
                    Application.Run();

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 8;
                    }

                    public class Fighter : MonoBehaviour
                    {
                        [SerializeField] private int _might = 15;

                        public Weapon? Wielded;

                        void Start()
                        {
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            int bonus = _might - 10 / 2;
                            Debug.Log($"{name} swings the {Wielded.name}: each hit does {Wielded.Damage + bonus} damage ({Wielded.Damage} + {bonus} from Might).");
                        }
                    }
                    """,
                ExpectedOutput = "Brom swings the Old Axe: each hit does 10 damage (8 + 2 from Might).",
                Hint = "Division happens before subtraction (lesson 1.10.2), so `_might - 10 / 2` is 15 - 5. Brackets make the subtraction happen first.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject brom = new GameObject("Brom");
                    GameObject axe = new GameObject("Old Axe");
                    axe.transform.SetParent(brom.transform);
                    Weapon weapon = axe.AddComponent<Weapon>();
                    Fighter fighter = brom.AddComponent<Fighter>();
                    fighter.Wielded = weapon;
                    Application.Run();

                    public class Weapon : MonoBehaviour
                    {
                        [field: SerializeField] public int Damage { get; private set; } = 8;
                    }

                    public class Fighter : MonoBehaviour
                    {
                        [SerializeField] private int _might = 15;

                        public Weapon? Wielded;

                        void Start()
                        {
                            if (Wielded == null)
                            {
                                Debug.LogError($"{name} has no weapon. Link one in the Inspector.");
                                return;
                            }

                            int bonus = (_might - 10) / 2;
                            Debug.Log($"{name} swings the {Wielded.name}: each hit does {Wielded.Damage + bonus} damage ({Wielded.Damage} + {bonus} from Might).");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why are the health formula's numbers constants rather than serialized fields?",
                null,
                ["They're rules every hero follows, not settings for one hero, so the Inspector shouldn't change them", "Constants are faster to save", "Unity can't show ints", "So they can be changed in Play mode"],
                0,
                "Settings go in the Inspector; rules stay in the code. A const is never serialized."),
            new QuizQuestion(
                "In Unity, how is Ayla's bow linked to her HeroSheet?",
                null,
                ["By dragging Ashwood Bow onto the Wielded box in the Inspector", "By GetComponentInChildren in Awake", "By GameObject.Find(\"Ashwood Bow\")", "By making the bow her child, which links it by itself"],
                0,
                "Being her child doesn't link it. The reference field is filled by a drag, and the scene saves the link."),
            new QuizQuestion(
                "You set Level to 5 in the Inspector. What changes in the code?",
                null,
                ["Nothing: the scene saves 5, and the code's 3 is only where a new HeroSheet starts", "The 3 in the code becomes 5", "The constant HealthPerLevel changes", "The script has to be saved again"],
                0,
                "The Inspector's value is saved with the scene, and it beats the code's initial value."),
            new QuizQuestion(
                "What does `[Range(1, 20)]` on StatBlock's fields do in the Inspector?",
                null,
                ["Shows each stat as a slider from 1 to 20 inside the Stats fold-out", "Stops code setting a stat above 20", "Hides the stats outside that range", "Nothing: attributes on a [Serializable] class are ignored"],
                0,
                "Inspector attributes work on a [System.Serializable] class's fields too. They still don't limit code."),
            new QuizQuestion(
                "Ayla's Calling is saved in the scene as `_calling: 1`. Why 1?",
                null,
                ["An enum is saved as its number, and Ranger is the second value, counting from 0", "Because she's level 1", "Because Ranger was picked once", "Because the scene saves true as 1"],
                0,
                "Each enum value has an underlying value, a number (lesson 1.16.3): Guardian 0, Ranger 1, Cleric 2."),
        ],
        RecapCards =
        [
            new RecapCard("5.5.9.c1", "What goes in the Inspector, and what stays in the code?", "Settings for this hero, such as level, stats and weapon, are serialized. Rules every hero follows, such as the health formula's numbers, are constants in the code."),
            new RecapCard("5.5.9.c2", "How does a script use a linked weapon safely?", "It checks the reference field isn't null first, and logs an error saying what to link if it is."),
            new RecapCard("5.5.9.c3", "How can you check a scene's changed values before committing?", "git diff on the scene file shows each serialized value as a line, such as _level: 5."),
        ],
    };
}
