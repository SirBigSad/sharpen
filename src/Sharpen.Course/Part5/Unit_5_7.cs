namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.7, ScriptableObjects: data kept in assets rather than on game objects, for someone who has finished Parts 1 to
/// 4 and units 5.1 to 5.6. A ScriptableObject class, made on the phone with ScriptableObject.CreateInstance and filled in
/// by the set-up lines, which stands for an asset made in the Editor; [CreateAssetMenu], which lives in the Editor, so
/// lesson 5.7.2 is practised at the PC; definition assets, one class per sort of thing and one asset per kind, with
/// Emberfall's health bands and item budgets, whose values are private serialized fields read through read-only
/// properties, so the phone gives each definition a static MakeAsset that makes and fills a new asset (code inside the
/// class may set any of its objects' private fields), standing in for the Editor's menu and Inspector; reference fields to
/// assets, shared by every user and copied as links by Instantiate, read in Awake in Unity and in copies made with
/// Instantiate, and in Start for scripts the set-up lines link; the trap of changing an asset while playing, shown on the
/// phone by playing twice (Application.Run returns when the game ends, so the set-up lines rebuild the scene and call it
/// again, while the assets they made once are still there), with health kept on scripts, read-only definitions and copies
/// made with Instantiate, which Sharpen names with (Clone) and wakes as Unity does; ScriptableObjects or JSON, with mods
/// as files, System.Text.Json on the phone, and JsonUtility in Unity, since Unity's manual for Unity 7 lists .NET
/// Standard 2.1 and doesn't say System.Text.Json works there; and event channels, ScriptableObjects holding a C# event,
/// subscribed in OnEnable and unsubscribed in OnDisable, which the phone links by switching the listener's game object off
/// around AddComponent, so the link is there for OnEnable, as the Inspector's would be. It ends with the Old Cellar's
/// monsters as definition assets in a bestiary that a spawner reads, with one generic prefab, health on each monster and a
/// Monster Spawned channel, built in Emberfall's Unity project and committed to Git.
///
/// Programs that log from more than one script have a cause-and-effect order: one script logs and raises, or copies and
/// logs. From lesson 5.7.3, phone programs leave out [CreateAssetMenu], which changes nothing there. Unity code in PC
/// tasks keeps to C# 9, without nullable annotations, collection expressions or records, and uses private serialized
/// fields where the phone's set-up lines set public ones.
/// </summary>
internal static class Unit_5_7
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        DataThatLivesInAnAsset(),
        CreateAssetMenu(),
        OneAssetPerItemOrMonster(),
        UsingAssetsFromScripts(),
        ChangingAssetsWhilePlaying(),
        ScriptableObjectsOrJson(),
        EventChannelsAsAssets(),
        ProjectTheBestiaryAsAssets(),
    ];

    private static LessonContent DataThatLivesInAnAsset() => new()
    {
        LessonId = "5.7.1",
        Concept = """
            Emberfall will have hundreds of kinds of item: an iron sword, a healing draught, a coil of rope. Each kind has a name, a price and some stats. So far, values like these have lived on scripts, on game objects in a scene (unit 5.5) or on prefabs (unit 5.6). But an iron sword's price isn't a thing in a room. It's a fact about iron swords, wherever they turn up: in a shop, in a chest, in your bag.

            A **ScriptableObject** is a Unity class for data kept in an asset rather than on a game object, such as an item's name, price and stats. You write a class that inherits from ScriptableObject, with fields for the data. Then you make assets of that class: each one is a file in the Project window, holding its own values.

            **Why you'd want it.** The shop, the loot table and your bag can all read the iron sword's price from one asset. Change it there, once, and everything that reads it sees the new price. No game object has to exist to hold it, so it's there in every scene.

            Think of the recipe cards in an inn's kitchen. A card isn't a meal, and it isn't on any table. It describes a dish, and every cook who makes that dish reads the same card.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            ItemData sword = ScriptableObject.CreateInstance<ItemData>();
            sword.name = "Iron Sword";
            sword.Price = 12;
            Debug.Log($"{sword.name}: {sword.Price} gold");

            public class ItemData : ScriptableObject
            {
                public int Price = 1;
            }
            ```

            ```text
            Iron Sword: 12 gold
            ```

            **Piece by piece:**

            - `public class ItemData : ScriptableObject` is a class of your own that inherits from ScriptableObject, which comes from Unity, with `using UnityEngine;` (Sharpen.Engine on your phone). It's the same idea as a script inheriting MonoBehaviour.
            - `public int Price = 1;` is a serialized field (lesson 5.5.1): Unity saves it in the asset and shows it in the asset's Inspector. A ScriptableObject's fields follow exactly the same rules as a script's (lesson 5.5.3).
            - `ScriptableObject.CreateInstance<ItemData>()` makes an ItemData. It's a generic method (lesson 2.13.2): the type argument says which class to make. In Unity it's a real method, which makes one in memory while the game runs. On your phone, it stands for making the asset in the Editor, which lesson 5.7.2 does at your PC.
            - `sword.name = "Iron Sword";` Every Unity object has a name, and an asset's name is its file name in the Project window. A new one's name is empty until you set it.
            - `sword.Price = 12;` stands for typing 12 into the asset's Inspector, as the set-up lines have done since unit 5.5.

            **Read by a script.** A script reaches an asset through a reference field (lesson 5.5.6), just as it reached a prefab in unit 5.6: in Unity, you drag the asset from the Project window onto the field's box. The examples show it, and lesson 5.7.4 looks at it closely.

            **Not on a game object.** A ScriptableObject has no Transform, isn't listed in the Hierarchy, and can't be added to a game object. It isn't in the scene, so the game loop never calls it: a Start or an Update on it never runs. Unity calls only a few messages on it, such as Awake and OnEnable when it's loaded or made, and few ScriptableObjects need them.

            **The rules:**

            1. A ScriptableObject holds data in an asset, not on a game object.
            2. Write a class that inherits ScriptableObject, with serialized fields for its data.
            3. Make one with `ScriptableObject.CreateInstance<T>()`, never with new: like a script, it's a Unity object, which Unity must make itself. On your phone, CreateInstance stands for making the asset in the Editor.
            4. It has a name, but no Transform, and no Start or Update.
            5. Scripts reach it through reference fields.

            **Common mistakes:**

            - Adding it to a game object: `gameObject.AddComponent<ItemData>()` is **CS0311**, which says ItemData can't be used as AddComponent's T, because there's no conversion from ItemData to Component. AddComponent only takes components.
            - Leaving out `: ScriptableObject`: then `ScriptableObject.CreateInstance<ItemData>()` is **CS0311** too, as CreateInstance only makes ScriptableObjects.
            - Writing `CreateInstance<ItemData>()` on its own in the set-up lines: **CS0103**, The name 'CreateInstance' does not exist in the current context. Outside a ScriptableObject class, write `ScriptableObject.` in front.
            - Expecting its Start or Update to run. Only scripts on game objects in a scene get those.
            """,
        UnderTheHood = """
            **An asset file.** With Asset Serialization set to Force Text (lesson 5.2.7), a ScriptableObject asset is a text file ending .asset, written the same way as a scene or a prefab: a line for its name, a line linking it to the script file that defines its class, by the ID in that script's meta file, and a line for each serialized field, such as `Price: 12`. It has a meta file of its own, holding its ID, and that ID is how scenes and other assets point at it. Keep both in Git.

            **Made while playing.** In Unity, an ItemData made with CreateInstance while the game runs is only in memory. It's never saved: there's no file for it, and nothing of it is there the next time you press Play. That's useful for data the game works out as it goes, but most ScriptableObjects are assets, made in the Editor before the game runs.

            **A class like any other.** ScriptableObject is an ordinary C# class, so ItemData can have properties and methods too, and inherit from a class of your own. A variable holding one holds a reference (lesson 2.5.1), as for any class.

            **On your phone.** Sharpen's CreateInstance makes the object and calls its Awake and OnEnable, if it has them, as Unity does. It isn't on Sharpen's list of game objects, so nothing calls its Start or Update, and the Hierarchy view doesn't list it.
            """,
        Examples =
        [
            new WorkedExample(
                "A price on a card",
                """
                using Sharpen.Engine;

                ItemData draught = ScriptableObject.CreateInstance<ItemData>();
                draught.name = "Healing Draught";
                draught.Price = 4;
                draught.Weight = 1;
                Debug.Log($"{draught.name}: {draught.Price} gold, weighs {draught.Weight}");

                public class ItemData : ScriptableObject
                {
                    public int Price = 1;
                    public int Weight = 1;
                }
                """,
                """
                This prints:

                ```text
                Healing Draught: 4 gold, weighs 1
                ```

                The class says what an item holds: a price and a weight. The set-up lines make one item and fill it in, as you would in the Editor and its Inspector. There's no game object, and no Application.Run: nothing here needs to play.

                **Try this:** take out the line that sets the name. The line starts with a colon: a new ScriptableObject's name is empty until you give it one.
                """),
            new WorkedExample(
                "A merchant and her wares",
                """
                using Sharpen.Engine;

                ItemData sword = ScriptableObject.CreateInstance<ItemData>();
                sword.name = "Iron Sword";
                sword.Price = 12;
                Merchant hilda = new GameObject("Old Hilda").AddComponent<Merchant>();
                hilda.ForSale = sword;
                Application.Run();

                public class ItemData : ScriptableObject
                {
                    public int Price = 1;
                }

                public class Merchant : MonoBehaviour
                {
                    public ItemData? ForSale;

                    void Start()
                    {
                        if (ForSale == null)
                        {
                            Debug.LogError($"{name} has nothing to sell. Link an item in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} sells the {ForSale.name} for {ForSale.Price} gold.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Old Hilda sells the Iron Sword for 12 gold.
                ```

                The item is data, the merchant is a thing in the scene. Merchant has a reference field for an ItemData, which the set-up lines link, as dragging the asset onto its box would in Unity. In Start, `name` is the merchant's game object's name, and `ForSale.name` is the asset's.

                **Try this:** take out `hilda.ForSale = sword;`. The field stays null, and the red error says what to do.
                """),
            new WorkedExample(
                "Nothing calls its Start",
                """
                using Sharpen.Engine;

                ItemData rope = ScriptableObject.CreateInstance<ItemData>();
                rope.name = "Coil of Rope";
                Merchant pedlar = new GameObject("Pedlar").AddComponent<Merchant>();
                pedlar.ForSale = rope;
                Application.Run();

                public class ItemData : ScriptableObject
                {
                    public int Price = 2;

                    void Start()
                    {
                        Debug.Log($"The {name} wakes up.");
                    }
                }

                public class Merchant : MonoBehaviour
                {
                    public ItemData? ForSale;

                    void Start()
                    {
                        if (ForSale == null)
                        {
                            Debug.LogError($"{name} has nothing to sell. Link an item in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} offers a {ForSale.name} for {ForSale.Price} gold.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Pedlar offers a Coil of Rope for 2 gold.
                ```

                Both classes have a Start, but only the Merchant is on a game object in the scene. The rope is data: nothing ever calls its Start. The price comes from the field's starting value, 2, because the set-up lines don't change it.

                **Try this:** rename ItemData's Start to Awake. Now its line appears first, before the game plays, with an empty name: CreateInstance calls Awake as it makes the object, before the next line names it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                ItemData lamp = ScriptableObject.CreateInstance<ItemData>();
                lamp.Price = 3;
                Debug.Log($"[{lamp.name}] costs {lamp.Price}");

                public class ItemData : ScriptableObject
                {
                    public int Price = 1;
                }
                """,
                "What does this print?",
                ["[] costs 3", "[lamp] costs 3", "[ItemData] costs 3", "[] costs 1"],
                0,
                "Nothing set the asset's name, so it's empty. A variable's name isn't the object's name. The price was set to 3."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                QuestData quest = ScriptableObject.CreateInstance<QuestData>();
                quest.name = "Rats in the Cellar";
                Board board = new GameObject("Notice Board").AddComponent<Board>();
                board.Posted = quest;
                Application.Run();

                public class QuestData : ScriptableObject
                {
                    void Update()
                    {
                        Debug.Log("The quest ticks.");
                    }
                }

                public class Board : MonoBehaviour
                {
                    public QuestData? Posted;

                    void Start()
                    {
                        if (Posted != null)
                        {
                            Debug.Log($"Posted: {Posted.name}");
                        }
                    }
                }
                """,
                "What does this print?",
                ["Posted: Rats in the Cellar", "The quest ticks., over and over, then Posted: Rats in the Cellar", "Posted: Rats in the Cellar, then The quest ticks. once", "Nothing, because a ScriptableObject can't have an Update"],
                0,
                "Only scripts on game objects in a scene get Update. The quest is data, so nothing calls it, and the game ends after its first frame."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                ItemData sword = new GameObject("Iron Sword").AddComponent<ItemData>();
                Debug.Log(sword.name);

                public class ItemData : ScriptableObject
                {
                    public int Price = 12;
                }
                """,
                "What happens when you run this?",
                ["It doesn't compile: CS0311, because ItemData isn't a component", "It prints Iron Sword", "It prints an empty line", "It compiles, then AddComponent throws an exception"],
                0,
                "AddComponent only takes components. A ScriptableObject isn't one, so the compiler refuses."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.7.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Off the game object",
                Prompt = """
                    A rope's price is a fact about ropes, not a thing in the scene, but this program keeps it on a game object. Make ItemData a ScriptableObject, make the rope with `ScriptableObject.CreateInstance<ItemData>()` instead of a game object, and give it its name with `rope.name = "Coil of Rope";`. It still logs:

                    ```text
                    Coil of Rope: 2 gold
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject shelf = new GameObject("Coil of Rope");
                    ItemData rope = shelf.AddComponent<ItemData>();
                    rope.Price = 2;
                    Debug.Log($"{rope.name}: {rope.Price} gold");

                    public class ItemData : MonoBehaviour
                    {
                        public int Price = 1;
                    }
                    """,
                ExpectedOutput = "Coil of Rope: 2 gold",
                MustContain = [": ScriptableObject", "ScriptableObject.CreateInstance<ItemData>()", "rope.name = \"Coil of Rope\";"],
                MustNotContain = ["MonoBehaviour", "new GameObject", "AddComponent"],
                Hint = "Three changes: the class inherits ScriptableObject, the first two lines become one that calls CreateInstance, and a new line sets the name.",
                Solution = """
                    using Sharpen.Engine;

                    ItemData rope = ScriptableObject.CreateInstance<ItemData>();
                    rope.name = "Coil of Rope";
                    rope.Price = 2;
                    Debug.Log($"{rope.name}: {rope.Price} gold");

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Oil for the lantern",
                Prompt = """
                    Write a program with a ScriptableObject class `ItemData` with two public fields, `Price` and `Weight`, both starting at 1. Make one called `Lantern Oil`, with a price of 3 and a weight of 2, and log:

                    ```text
                    Lantern Oil: 3 gold, weighs 2
                    ```
                    """,
                ExpectedOutput = "Lantern Oil: 3 gold, weighs 2",
                MustContain = [": ScriptableObject", "ScriptableObject.CreateInstance<ItemData>()", "public int Price = 1;", "public int Weight = 1;", ".name = \"Lantern Oil\";", ".Price}", ".Weight}"],
                MustNotContain = ["3 gold", "weighs 2"],
                Hint = "Make it with CreateInstance, set its name and both fields, then log with string interpolation, reading each value from the item.",
                Solution = """
                    using Sharpen.Engine;

                    ItemData oil = ScriptableObject.CreateInstance<ItemData>();
                    oil.name = "Lantern Oil";
                    oil.Price = 3;
                    oil.Weight = 2;
                    Debug.Log($"{oil.name}: {oil.Price} gold, weighs {oil.Weight}");

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                        public int Weight = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.1.e3",
                Tier = ExerciseTier.Core,
                Title = "The smith's shield",
                Prompt = """
                    Write a program with a ScriptableObject class `ItemData` with a public field `Price`, starting at 1. Make an item called `Iron Shield` with a price of 15. A game object called `Brom the Smith` holds a `Merchant` script with a public reference field `ForSale` for an ItemData, which the set-up lines link to the shield. Merchant's Start logs an error and returns if nothing's linked; otherwise it logs:

                    ```text
                    Brom the Smith sells the Iron Shield for 15 gold.
                    ```
                    """,
                ExpectedOutput = "Brom the Smith sells the Iron Shield for 15 gold.",
                MustContain = [": ScriptableObject", "ScriptableObject.CreateInstance<ItemData>()", "public ItemData? ForSale;", ".ForSale = ", "ForSale == null", "{ForSale.name}", "{ForSale.Price}"],
                MustNotContain = ["15 gold", "Iron Shield for"],
                Hint = "The shape of the merchant example: make the item, make the game object and keep its Merchant, link them, then Application.Run. `{name}` is the smith; `{ForSale.name}` is the shield.",
                Solution = """
                    using Sharpen.Engine;

                    ItemData shield = ScriptableObject.CreateInstance<ItemData>();
                    shield.name = "Iron Shield";
                    shield.Price = 15;
                    Merchant brom = new GameObject("Brom the Smith").AddComponent<Merchant>();
                    brom.ForSale = shield;
                    Application.Run();

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }

                    public class Merchant : MonoBehaviour
                    {
                        public ItemData? ForSale;

                        void Start()
                        {
                            if (ForSale == null)
                            {
                                Debug.LogError($"{name} has nothing to sell. Link an item in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} sells the {ForSale.name} for {ForSale.Price} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.1.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the notice board",
                Prompt = """
                    Without looking back, write a program with a ScriptableObject class `QuestData` with two public fields: `Giver`, starting at `""`, and `Reward`, starting at 5. Make a quest called `Rats in the Cellar`, given by `Marta`, with a reward of 8. A game object called `Notice Board` holds a `Board` script with a public reference field `Posted` for a QuestData, linked to the quest. Board's Start logs an error and returns if nothing's linked; otherwise it logs:

                    ```text
                    Notice Board: Rats in the Cellar, for Marta, 8 gold.
                    ```
                    """,
                ExpectedOutput = "Notice Board: Rats in the Cellar, for Marta, 8 gold.",
                MustContain = [": ScriptableObject", "ScriptableObject.CreateInstance<QuestData>()", "public string Giver = \"\";", "public int Reward = 5;", "public QuestData? Posted;", ".Posted = ", "Posted == null", "{Posted.Giver}", "{Posted.Reward}"],
                MustNotContain = ["for Marta", "8 gold"],
                Hint = "The quest is made like an item: CreateInstance, then its name and fields. The board is a game object with a script whose reference field the set-up lines link.",
                Solution = """
                    using Sharpen.Engine;

                    QuestData rats = ScriptableObject.CreateInstance<QuestData>();
                    rats.name = "Rats in the Cellar";
                    rats.Giver = "Marta";
                    rats.Reward = 8;
                    Board board = new GameObject("Notice Board").AddComponent<Board>();
                    board.Posted = rats;
                    Application.Run();

                    public class QuestData : ScriptableObject
                    {
                        public string Giver = "";
                        public int Reward = 5;
                    }

                    public class Board : MonoBehaviour
                    {
                        public QuestData? Posted;

                        void Start()
                        {
                            if (Posted == null)
                            {
                                Debug.LogError($"{name} has no quest. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name}: {Posted.name}, for {Posted.Giver}, {Posted.Reward} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A price for three",
                Prompt = """
                    A ScriptableObject can have methods as well as data. Write a ScriptableObject class `ItemData` with a public field `Price`, starting at 1, and a method `public int PriceFor(int count)` that gives back the price of that many. Make a `Healing Draught` with a price of 4.

                    A game object called `Apothecary` holds a `Shop` script with a public reference field `ForSale` for an ItemData, linked to the draught, and a private serialized field `_count`, starting at 3. Shop's Start logs an error and returns if nothing's linked; otherwise it logs, using PriceFor:

                    ```text
                    3 Healing Draughts cost 12 gold.
                    ```
                    """,
                ExpectedOutput = "3 Healing Draughts cost 12 gold.",
                MustContain = [": ScriptableObject", "public int PriceFor(int count)", "[SerializeField] private int _count = 3;", "public ItemData? ForSale;", "ForSale.PriceFor(_count)"],
                MustNotContain = ["12 gold", "3 Healing"],
                Hint = "`public int PriceFor(int count) => Price * count;` In the log, `{_count} {ForSale.name}s` makes `3 Healing Draughts`.",
                Solution = """
                    using Sharpen.Engine;

                    ItemData draught = ScriptableObject.CreateInstance<ItemData>();
                    draught.name = "Healing Draught";
                    draught.Price = 4;
                    Shop shop = new GameObject("Apothecary").AddComponent<Shop>();
                    shop.ForSale = draught;
                    Application.Run();

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;

                        public int PriceFor(int count) => Price * count;
                    }

                    public class Shop : MonoBehaviour
                    {
                        public ItemData? ForSale;
                        [SerializeField] private int _count = 3;

                        void Start()
                        {
                            if (ForSale == null)
                            {
                                Debug.LogError($"{name} has nothing to sell. Link an item in the Inspector.");
                                return;
                            }

                            Debug.Log($"{_count} {ForSale.name}s cost {ForSale.PriceFor(_count)} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A shelf of wares",
                Prompt = """
                    Write a program with a ScriptableObject class `ItemData` with a public field `Price`, starting at 1. Make three items through a method among the top-level statements, `ItemData MakeItem(string itemName, int price)`, which makes one with CreateInstance, names it, sets its price and gives it back: `Iron Sword` (12), `Healing Draught` (4) and `Coil of Rope` (2).

                    A game object called `Old Hilda` holds a `Merchant` script with a public array `Wares` of ItemData, starting empty, which the set-up lines fill with the three items in that order. Its Start logs an error and returns if the array is empty; otherwise it logs each item and what they cost together:

                    ```text
                    Old Hilda has 3 wares:
                    - Iron Sword: 12 gold
                    - Healing Draught: 4 gold
                    - Coil of Rope: 2 gold
                    All of it: 18 gold
                    ```
                    """,
                ExpectedOutput = "Old Hilda has 3 wares:\n- Iron Sword: 12 gold\n- Healing Draught: 4 gold\n- Coil of Rope: 2 gold\nAll of it: 18 gold",
                MustContain = ["ItemData MakeItem(string itemName, int price)", "ScriptableObject.CreateInstance<ItemData>()", "public ItemData[] Wares", ".Wares = ", "foreach (ItemData"],
                MustNotContain = ["18 gold", "3 wares"],
                Hint = "An array of a ScriptableObject type is serializable, like the array of prefabs in lesson 5.6.1. Keep a running total in the loop.",
                Solution = """
                    using Sharpen.Engine;

                    Merchant hilda = new GameObject("Old Hilda").AddComponent<Merchant>();
                    hilda.Wares = [MakeItem("Iron Sword", 12), MakeItem("Healing Draught", 4), MakeItem("Coil of Rope", 2)];
                    Application.Run();

                    ItemData MakeItem(string itemName, int price)
                    {
                        ItemData item = ScriptableObject.CreateInstance<ItemData>();
                        item.name = itemName;
                        item.Price = price;
                        return item;
                    }

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }

                    public class Merchant : MonoBehaviour
                    {
                        public ItemData[] Wares = [];

                        void Start()
                        {
                            if (Wares.Length == 0)
                            {
                                Debug.LogError($"{name} has no wares. Link some items in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} has {Wares.Length} wares:");
                            int total = 0;
                            foreach (ItemData item in Wares)
                            {
                                Debug.Log($"- {item.name}: {item.Price} gold");
                                total += item.Price;
                            }

                            Debug.Log($"All of it: {total} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "What it's for",
                Prompt = """
                    Give ItemData an enum field. Add an enum `ItemKind` with `Junk`, `Weapon` and `Potion`, and a public field `Kind` on ItemData, starting at `ItemKind.Junk`. Give MakeItem a third parameter, `ItemKind kind`, that sets it: the sword is a Weapon, the draught a Potion, and the nail stays Junk. Then the merchant says what each is for, with a switch expression: a weapon is `for fighting`, a potion `for drinking`, and anything else `for selling`:

                    ```text
                    - Iron Sword: 12 gold, for fighting
                    - Healing Draught: 4 gold, for drinking
                    - Bent Nail: 1 gold, for selling
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Merchant hilda = new GameObject("Old Hilda").AddComponent<Merchant>();
                    hilda.Wares = [MakeItem("Iron Sword", 12), MakeItem("Healing Draught", 4), MakeItem("Bent Nail", 1)];
                    Application.Run();

                    ItemData MakeItem(string itemName, int price)
                    {
                        ItemData item = ScriptableObject.CreateInstance<ItemData>();
                        item.name = itemName;
                        item.Price = price;
                        return item;
                    }

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }

                    public class Merchant : MonoBehaviour
                    {
                        public ItemData[] Wares = [];

                        void Start()
                        {
                            foreach (ItemData item in Wares)
                            {
                                Debug.Log($"- {item.name}: {item.Price} gold");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "- Iron Sword: 12 gold, for fighting\n- Healing Draught: 4 gold, for drinking\n- Bent Nail: 1 gold, for selling",
                MustContain = ["enum ItemKind", "public ItemKind Kind = ItemKind.Junk;", "ItemKind kind", "item.Kind switch"],
                MustNotContain = ["Sword: 12 gold, for fighting"],
                Hint = "`string use = item.Kind switch { ItemKind.Weapon => \"for fighting\", ItemKind.Potion => \"for drinking\", _ => \"for selling\" };` Enums are serializable, so the Inspector would show Kind as a drop-down.",
                Solution = """
                    using Sharpen.Engine;

                    Merchant hilda = new GameObject("Old Hilda").AddComponent<Merchant>();
                    hilda.Wares =
                    [
                        MakeItem("Iron Sword", 12, ItemKind.Weapon),
                        MakeItem("Healing Draught", 4, ItemKind.Potion),
                        MakeItem("Bent Nail", 1, ItemKind.Junk),
                    ];
                    Application.Run();

                    ItemData MakeItem(string itemName, int price, ItemKind kind)
                    {
                        ItemData item = ScriptableObject.CreateInstance<ItemData>();
                        item.name = itemName;
                        item.Price = price;
                        item.Kind = kind;
                        return item;
                    }

                    public enum ItemKind
                    {
                        Junk,
                        Weapon,
                        Potion,
                    }

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                        public ItemKind Kind = ItemKind.Junk;
                    }

                    public class Merchant : MonoBehaviour
                    {
                        public ItemData[] Wares = [];

                        void Start()
                        {
                            foreach (ItemData item in Wares)
                            {
                                string use = item.Kind switch
                                {
                                    ItemKind.Weapon => "for fighting",
                                    ItemKind.Potion => "for drinking",
                                    _ => "for selling",
                                };
                                Debug.Log($"- {item.name}: {item.Price} gold, {use}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Ayla goes shopping",
                Prompt = """
                    Write a program with a ScriptableObject class `ItemData` with a public field `Price`, starting at 1, and a `MakeItem(string itemName, int price)` method among the top-level statements. Make four items: `Iron Sword` (12), `Healing Draught` (4), `Wolfhide Coat` (9) and `Coil of Rope` (2).

                    A game object called `Ayla` holds a `Shopper` script with a private serialized field `_gold`, starting at 20, and a public array `Wants` of ItemData, filled with the four items in that order. In Start, she goes down the list: if she can afford an item, she buys it and logs the gold she has left; if not, she logs that she can't afford it, and moves on:

                    ```text
                    Ayla buys the Iron Sword: 8 gold left.
                    Ayla buys the Healing Draught: 4 gold left.
                    Ayla can't afford the Wolfhide Coat (9 gold).
                    Ayla buys the Coil of Rope: 2 gold left.
                    ```
                    """,
                ExpectedOutput = "Ayla buys the Iron Sword: 8 gold left.\nAyla buys the Healing Draught: 4 gold left.\nAyla can't afford the Wolfhide Coat (9 gold).\nAyla buys the Coil of Rope: 2 gold left.",
                MustContain = [": ScriptableObject", "ScriptableObject.CreateInstance<ItemData>()", "[SerializeField] private int _gold = 20;", "public ItemData[] Wants", "foreach (ItemData"],
                MustNotContain = ["8 gold left", "(9 gold)"],
                Hint = "In the loop, `if (item.Price <= _gold)` buys: take the price off `_gold` and log. Otherwise, log that she can't afford it. The gold is hers, so it lives on her script, not on any item.",
                Solution = """
                    using Sharpen.Engine;

                    Shopper ayla = new GameObject("Ayla").AddComponent<Shopper>();
                    ayla.Wants =
                    [
                        MakeItem("Iron Sword", 12),
                        MakeItem("Healing Draught", 4),
                        MakeItem("Wolfhide Coat", 9),
                        MakeItem("Coil of Rope", 2),
                    ];
                    Application.Run();

                    ItemData MakeItem(string itemName, int price)
                    {
                        ItemData item = ScriptableObject.CreateInstance<ItemData>();
                        item.name = itemName;
                        item.Price = price;
                        return item;
                    }

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }

                    public class Shopper : MonoBehaviour
                    {
                        [SerializeField] private int _gold = 20;
                        public ItemData[] Wants = [];

                        void Start()
                        {
                            foreach (ItemData item in Wants)
                            {
                                if (item.Price <= _gold)
                                {
                                    _gold -= item.Price;
                                    Debug.Log($"{name} buys the {item.name}: {_gold} gold left.");
                                }
                                else
                                {
                                    Debug.Log($"{name} can't afford the {item.name} ({item.Price} gold).");
                                }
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
                Id = "5.7.1.pc1",
                Title = "A ScriptableObject class in Unity",
                Steps = """
                    1. Open Practice from Unity Hub, with Woods open. In the Project window, click Assets, and choose Assets > Create > Scripting > MonoBehaviour Script. Name it ItemData.
                    2. Open it in your IDE, replace everything Unity wrote with the first piece of code below, and save. The file's name and the class's name must match, as for any script.
                    3. Make another MonoBehaviour Script called ShopShelf, with the second piece of code. Save it, switch to Unity, and check the Console window has no red errors.
                    4. Choose GameObject > Create Empty, name it Shop Shelf, and add the ShopShelf script to it.
                    5. Save the scene, press Play, read the Console window, and press Play again to stop.

                    ```
                    using UnityEngine;

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class ShopShelf : MonoBehaviour
                    {
                        void Start()
                        {
                            ItemData sword = ScriptableObject.CreateInstance<ItemData>();
                            sword.name = "Iron Sword";
                            sword.Price = 12;
                            Debug.Log($"{name} holds the {sword.name}: {sword.Price} gold.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `Shop Shelf holds the Iron Sword: 12 gold.`, with lines from your earlier Practice scripts before or after it. This sword is made while the game plays and lives only in memory: it isn't in the Project window, and no file is ever made for it. Lesson 5.7.2 makes one that stays.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'ScriptableObject' could not be found`: the file is missing `using UnityEngine;` at the top.
                    - `The type or namespace name 'ItemData' could not be found` in ShopShelf: ItemData's file wasn't saved, or its class has another name. Check the class is called ItemData, in a file called ItemData.cs.
                    - No line in the Console window: Shop Shelf isn't in the open scene, or doesn't have the ShopShelf script, or Collapse is hiding the line.
                    """,
            },
            new PcTask
            {
                Id = "5.7.1.pc2",
                Title = "Not a component",
                Steps = """
                    1. Click Shop Shelf in the Hierarchy. In the Inspector, click Add Component, and type ItemData into its search box. Then type ShopShelf instead, and compare. Press Escape to close the search.
                    2. Drag the ItemData script from the Project window onto Shop Shelf's Inspector, below its components, and let go.
                    3. Drag the ShopShelf script onto it the same way, and see what's different. Then remove the second ShopShelf it added: click the three dots at the right of its header and choose Remove Component.
                    """,
                Expected = """
                    Add Component's search finds ShopShelf, but no ItemData. Dropping the ItemData script adds nothing: Unity shows a message that the script needs to derive from MonoBehaviour. Dropping ShopShelf adds a second ShopShelf component, which you then remove, so Shop Shelf ends with one.
                    """,
                Troubleshooting = """
                    - ItemData does appear in Add Component: its class still inherits MonoBehaviour. Check the first line of the class says `: ScriptableObject`, save, and wait for Unity to compile.
                    - Pressing Play now logs the Iron Sword line twice: the second ShopShelf is still there. Remove it.
                    - You dropped the script onto the Hierarchy instead: drag it onto the Inspector, with Shop Shelf selected.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.7.1.d1",
                Prompt = """
                    This won't build: **CS0311**, which ends `There is no implicit reference conversion from 'ItemData' to 'Sharpen.Engine.Component'.` Fix it so it logs:

                    ```text
                    Iron Sword: 12 gold
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    ItemData sword = new GameObject("Iron Sword").AddComponent<ItemData>();
                    sword.Price = 12;
                    Debug.Log($"{sword.name}: {sword.Price} gold");

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }
                    """,
                ExpectedOutput = "Iron Sword: 12 gold",
                Hint = "An item's data isn't a component, so AddComponent can't take it. What makes a ScriptableObject? It needs a name of its own then, too.",
                Solution = """
                    using Sharpen.Engine;

                    ItemData sword = ScriptableObject.CreateInstance<ItemData>();
                    sword.name = "Iron Sword";
                    sword.Price = 12;
                    Debug.Log($"{sword.name}: {sword.Price} gold");

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.7.1.d2",
                Prompt = """
                    This won't build: **CS0103**, The name 'CreateInstance' does not exist in the current context. Fix it so it logs:

                    ```text
                    Old Hilda sells the Healing Draught for 4 gold.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    ItemData draught = CreateInstance<ItemData>();
                    draught.name = "Healing Draught";
                    draught.Price = 4;
                    Merchant hilda = new GameObject("Old Hilda").AddComponent<Merchant>();
                    hilda.ForSale = draught;
                    Application.Run();

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }

                    public class Merchant : MonoBehaviour
                    {
                        public ItemData? ForSale;

                        void Start()
                        {
                            if (ForSale == null)
                            {
                                Debug.LogError($"{name} has nothing to sell. Link an item in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} sells the {ForSale.name} for {ForSale.Price} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "Old Hilda sells the Healing Draught for 4 gold.",
                Hint = "CreateInstance is a static method of ScriptableObject. The set-up lines aren't inside that class, so they need to say whose method it is.",
                Solution = """
                    using Sharpen.Engine;

                    ItemData draught = ScriptableObject.CreateInstance<ItemData>();
                    draught.name = "Healing Draught";
                    draught.Price = 4;
                    Merchant hilda = new GameObject("Old Hilda").AddComponent<Merchant>();
                    hilda.ForSale = draught;
                    Application.Run();

                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }

                    public class Merchant : MonoBehaviour
                    {
                        public ItemData? ForSale;

                        void Start()
                        {
                            if (ForSale == null)
                            {
                                Debug.LogError($"{name} has nothing to sell. Link an item in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} sells the {ForSale.name} for {ForSale.Price} gold.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a ScriptableObject?",
                null,
                ["A Unity class for data kept in an asset rather than on a game object", "A script that runs before every other script", "A game object with no components", "A scene that holds only data"],
                0,
                "You inherit from it to make a class of data, such as ItemData, then make assets of that class, each with its own values."),
            new QuizQuestion(
                "How does code make a new ItemData, a class that inherits ScriptableObject?",
                null,
                ["ScriptableObject.CreateInstance<ItemData>()", "new ItemData()", "gameObject.AddComponent<ItemData>()", "Instantiate<ItemData>()"],
                0,
                "Like a script, a ScriptableObject is a Unity object, which Unity must make itself. AddComponent is only for components."),
            new QuizQuestion(
                "A ScriptableObject class has an Update method. When does Unity call it?",
                null,
                ["Never: only scripts on game objects in a scene get Update", "Once a frame, like a script's", "Once, when the game starts", "Only in the Editor"],
                0,
                "A ScriptableObject isn't in the scene, so the game loop never calls it."),
            new QuizQuestion(
                "In Unity, how does a script in the scene get hold of an item asset?",
                null,
                ["Through a reference field, filled by dragging the asset from the Project window", "With GameObject.Find and the item's name", "With GetComponent<ItemData>()", "It can't: only other assets can use an asset"],
                0,
                "An asset fits a reference field of its type, as a prefab does. GetComponent and Find look at game objects."),
            new QuizQuestion(
                "On your phone, what does ScriptableObject.CreateInstance stand for, with its fields set by the set-up lines?",
                null,
                ["Making the asset in the Editor and filling in its Inspector", "Pressing Play", "Adding a script to a game object", "Saving the scene"],
                0,
                "There's no Editor on your phone, so the set-up lines make the asset and set its values, as you'd do at your PC."),
        ],
        RecapCards =
        [
            new RecapCard("5.7.1.c1", "What is a ScriptableObject?", "A Unity class for data kept in an asset rather than on a game object, such as an item's name, price and stats."),
            new RecapCard("5.7.1.c2", "How do you make one in code, and what does that stand for on your phone?", "ScriptableObject.CreateInstance<T>(), never new. On your phone, with the set-up lines filling it in, it stands for making the asset in the Editor."),
            new RecapCard("5.7.1.c3", "Does a ScriptableObject get Start or Update?", "No. It isn't on a game object in the scene, so the game loop never calls it."),
            new RecapCard("5.7.1.c4", "How does a script reach a ScriptableObject asset?", "Through a reference field, filled in Unity by dragging the asset from the Project window onto it."),
        ],
    };

    private static LessonContent CreateAssetMenu() => new()
    {
        LessonId = "5.7.2",
        Concept = """
            Lesson 5.7.1's iron sword was made in code, so in Unity it lasted only while the game played. A real item should be an asset: a file in the Project window, saved with the project, built into the game, and filled in with the Inspector. For that, Unity needs to know it may make assets of your class, and where to put the menu item that makes them.

            `[CreateAssetMenu]` is an attribute (lesson 1.16.4) from Unity that you put on a ScriptableObject class. It adds the class to the Create menu, both under Assets > Create in Unity's main menu and under Create when you right-click in the Project window, so you can make an asset of it with a click.

            **Why you'd want it.** Anyone working on the game can make a new item: choose the menu item, type a name, fill in the Inspector. A new sword needs no new code, and no programmer.

            Think of a new kind of form at a town hall. Once a stack of them sits in the rack, any clerk can take one, fill it in and file it. [CreateAssetMenu] puts your class's form in Unity's rack.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            ItemData sword = ScriptableObject.CreateInstance<ItemData>();
            sword.name = "Iron Sword";
            sword.Price = 12;
            Debug.Log($"{sword.name}: {sword.Price} gold");

            [CreateAssetMenu(fileName = "New Item", menuName = "Emberfall/Item")]
            public class ItemData : ScriptableObject
            {
                public int Price = 1;
            }
            ```

            ```text
            Iron Sword: 12 gold
            ```

            **Piece by piece:**

            - `[CreateAssetMenu(...)]` goes on the line above the class, like any attribute on a class.
            - `menuName = "Emberfall/Item"` says where the menu item goes. A slash makes a submenu, so this is Create > Emberfall > Item. Keep your game's assets under one submenu of their own, so they're easy to find among Unity's.
            - `fileName = "New Item"` is the name a new asset starts with, ready for you to type its real one.
            - Inside an attribute's brackets, `name = value` sets one of the attribute's properties, the way an object initializer does (lesson 2.4.5). Both are optional: `[CreateAssetMenu]` on its own works too, with a menu item and a starting name of Unity's choosing. A third property, `order`, is a number for its place in the menu, which you'll rarely need.

            **On your phone.** The attribute changes nothing: there's no Editor, so there's no menu. Like [SerializeField] (lesson 5.5.2), it's only a label, for Unity's Editor to read. So the program prints the same with it or without it, and CreateInstance in the set-up lines goes on standing for what you'll do at your PC.

            **At your PC.** Once the script is saved and Unity has compiled it, right-click a folder in the Project window and choose Create > Emberfall > Item. A new asset called New Item appears, with its name ready to change: type Iron Sword and press Enter. It's a file whose name ends .asset, though the Project window doesn't show the ending. Click it, and the Inspector shows its fields, Price here, to fill in, above which a greyed-out Script box names the class it's made from. Make as many as you like, each a file with its own values: that's the next lesson.

            **The rules:**

            1. Put [CreateAssetMenu] on a ScriptableObject class to make assets of it in the Editor.
            2. menuName says where it goes in the Create menu; a slash makes a submenu.
            3. fileName is a new asset's starting name.
            4. It does nothing while the game runs, so on your phone, CreateInstance stands for using it.
            5. Make the asset in the Project window, then fill in its values in the Inspector.

            **Common mistakes:**

            - Expecting the menu item before Unity has compiled the script. Save, switch to Unity, and check the Console window has no red errors first: until the script compiles, the menu doesn't change.
            - A file name that doesn't match the class name. As for a script, Unity finds a ScriptableObject's class by its file, so ItemData must be in ItemData.cs.
            - Putting it on a MonoBehaviour. It's for ScriptableObject classes: a script goes on a game object, not into a file of its own.
            - Making the asset while the game plays and expecting it to stay. Make assets in Edit mode.
            """,
        UnderTheHood = """
            **Who reads it.** As lesson 5.5.2 said of [SerializeField], an attribute does nothing by itself: it's stored with the class in the compiled assembly, for whoever asks. Unity's Editor asks. After every compile, it looks through your classes for [CreateAssetMenu] and builds a menu item for each. When you choose one, the Editor makes an object of the class, much as CreateInstance does, and saves it as a .asset file in the folder you right-clicked, with a meta file beside it holding its ID.

            **What's in the file.** Open Iron Sword.asset in a text editor and you'll find a line `m_Name: Iron Sword`, a line `m_Script:` that links it to ItemData.cs by the ID in that script's meta file, and a line for each serialized field, `Price: 12`. At the top, Unity's files call this kind of object MonoBehaviour, an old name it still uses for both scripts' and ScriptableObjects' data. A built game reads these files; your code never needs to.

            **One script, many assets.** Every item asset links to the same ItemData.cs by its ID, not its name, so renaming or moving the script in Unity's Project window keeps them all working, as long as the class keeps the file's name. Renaming the file outside Unity, without its meta file, breaks every one of them.
            """,
        Examples =
        [
            new WorkedExample(
                "An item with a menu",
                """
                using Sharpen.Engine;

                ItemData sword = ScriptableObject.CreateInstance<ItemData>();
                sword.name = "Iron Sword";
                sword.Price = 12;
                Debug.Log($"{sword.name}: {sword.Price} gold");

                [CreateAssetMenu(fileName = "New Item", menuName = "Emberfall/Item")]
                public class ItemData : ScriptableObject
                {
                    public int Price = 1;
                }
                """,
                """
                This prints:

                ```text
                Iron Sword: 12 gold
                ```

                Exactly what lesson 5.7.1's program printed: the attribute is for Unity's Editor, and your phone has none. At your PC, the same class gets a Create > Emberfall > Item menu item, and its assets start out called New Item.

                **Try this:** take the attribute line out and run it again. Nothing changes here. At your PC, the menu item would disappear.
                """),
            new WorkedExample(
                "Three menus for Emberfall",
                """
                using Sharpen.Engine;

                ItemData sword = ScriptableObject.CreateInstance<ItemData>();
                sword.name = "Iron Sword";
                sword.Price = 12;
                MonsterData wolf = ScriptableObject.CreateInstance<MonsterData>();
                wolf.name = "Grey Wolf";
                wolf.Health = 60;
                QuestData rats = ScriptableObject.CreateInstance<QuestData>();
                rats.name = "Rats in the Cellar";
                rats.Reward = 8;
                Debug.Log($"Item: {sword.name}, {sword.Price} gold");
                Debug.Log($"Monster: {wolf.name}, {wolf.Health} health");
                Debug.Log($"Quest: {rats.name}, {rats.Reward} gold");

                [CreateAssetMenu(fileName = "New Item", menuName = "Emberfall/Item")]
                public class ItemData : ScriptableObject
                {
                    public int Price = 1;
                }

                [CreateAssetMenu(fileName = "New Monster", menuName = "Emberfall/Monster")]
                public class MonsterData : ScriptableObject
                {
                    public int Health = 30;
                }

                [CreateAssetMenu(fileName = "New Quest", menuName = "Emberfall/Quest")]
                public class QuestData : ScriptableObject
                {
                    public int Reward = 5;
                }
                """,
                """
                This prints:

                ```text
                Item: Iron Sword, 12 gold
                Monster: Grey Wolf, 60 health
                Quest: Rats in the Cellar, 8 gold
                ```

                Three classes of data, three menu items, all under one Emberfall submenu: at your PC, Create > Emberfall holds Item, Monster and Quest. Each class has its own starting file name, so a new asset says what it is before you name it.

                **Try this:** change the monster's menuName to `"Emberfall/Monsters/Beast"`. Nothing changes on your phone; at your PC, Beast would sit in a Monsters submenu inside Emberfall.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                [CreateAssetMenu(fileName = "New Beast", menuName = "Emberfall/Monsters/Beast")]
                public class BeastData : ScriptableObject
                {
                    public int Health = 30;
                }
                """,
                "At your PC, where does this class's menu item appear?",
                ["Assets > Create > Emberfall > Monsters > Beast", "Assets > Create > Beast", "Assets > Emberfall > Monsters > Beast", "Assets > Create > Emberfall/Monsters/Beast, as one item"],
                0,
                "menuName is a path inside the Create menu, and each slash makes a submenu."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                PotionData draught = ScriptableObject.CreateInstance<PotionData>();
                draught.name = "Healing Draught";
                draught.Heals = 45;
                Debug.Log($"{draught.name} heals {draught.Heals}.");

                [CreateAssetMenu(fileName = "New Potion", menuName = "Emberfall/Potion")]
                public class PotionData : ScriptableObject
                {
                    public int Heals = 20;
                }
                """,
                "What does this print on your phone?",
                ["Healing Draught heals 45.", "New Potion heals 20.", "New Potion heals 45.", "Nothing, because the asset must be made from the menu first"],
                0,
                "The attribute only matters to Unity's Editor. CreateInstance makes the object, and the set-up lines give it its name and value."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                [CreateAssetMenu(fileName = "New Potion", menuName = "Emberfall/Potion")]
                public class PotionData : ScriptableObject
                {
                    public int Heals = 20;
                }
                """,
                "At your PC, you choose Create > Emberfall > Potion and press Enter without typing. What's the new asset called, and what does it heal?",
                ["New Potion, and 20", "PotionData, and 20", "New Potion, and 0", "Potion, and 20"],
                0,
                "fileName gives the starting name. A new asset's fields start with the values the class's code gives them."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.7.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A menu for monsters",
                Prompt = """
                    Write a program with a ScriptableObject class `MonsterData` with a public field `Health`, starting at 30, and this attribute on it, so that at your PC it has a menu item:

                    ```
                    [CreateAssetMenu(fileName = "New Monster", menuName = "Emberfall/Monster")]
                    ```

                    Make one called `Grey Wolf` with 60 health, standing for the asset you'd make from that menu, and log:

                    ```text
                    Grey Wolf: 60 health
                    ```
                    """,
                ExpectedOutput = "Grey Wolf: 60 health",
                MustContain = ["[CreateAssetMenu(fileName = \"New Monster\", menuName = \"Emberfall/Monster\")]", ": ScriptableObject", "public int Health = 30;", "ScriptableObject.CreateInstance<MonsterData>()", ".Health}"],
                MustNotContain = ["60 health"],
                Hint = "The attribute goes on the line straight above `public class MonsterData : ScriptableObject`. The rest is lesson 5.7.1's shape.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterData wolf = ScriptableObject.CreateInstance<MonsterData>();
                    wolf.name = "Grey Wolf";
                    wolf.Health = 60;
                    Debug.Log($"{wolf.name}: {wolf.Health} health");

                    [CreateAssetMenu(fileName = "New Monster", menuName = "Emberfall/Monster")]
                    public class MonsterData : ScriptableObject
                    {
                        public int Health = 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.2.e2",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two menus",
                Prompt = """
                    Without looking back, write two ScriptableObject classes, each with a [CreateAssetMenu] under an `Emberfall/Shop` submenu:

                    - `ItemData`, with fileName `New Item` and menuName `Emberfall/Shop/Item`, and a public field `Price` starting at 1;
                    - `ShopData`, with fileName `New Shop` and menuName `Emberfall/Shop/Shop`, and a public field `Purse` starting at 50.

                    Make an item called `Healing Draught` with a price of 4, and a shop called `Apothecary` with a purse of 80. Log how many draughts the shop could buy with its purse, using integer division:

                    ```text
                    The Apothecary could buy 20 Healing Draughts.
                    ```
                    """,
                ExpectedOutput = "The Apothecary could buy 20 Healing Draughts.",
                MustContain = ["[CreateAssetMenu(fileName = \"New Item\", menuName = \"Emberfall/Shop/Item\")]", "[CreateAssetMenu(fileName = \"New Shop\", menuName = \"Emberfall/Shop/Shop\")]", "public int Price = 1;", "public int Purse = 50;", ".Purse / "],
                MustNotContain = ["20 Healing"],
                Hint = "Each class gets its own attribute line. 80 / 4 is 20: divide the shop's Purse by the item's Price inside the interpolation.",
                Solution = """
                    using Sharpen.Engine;

                    ItemData draught = ScriptableObject.CreateInstance<ItemData>();
                    draught.name = "Healing Draught";
                    draught.Price = 4;
                    ShopData apothecary = ScriptableObject.CreateInstance<ShopData>();
                    apothecary.name = "Apothecary";
                    apothecary.Purse = 80;
                    Debug.Log($"The {apothecary.name} could buy {apothecary.Purse / draught.Price} {draught.name}s.");

                    [CreateAssetMenu(fileName = "New Item", menuName = "Emberfall/Shop/Item")]
                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }

                    [CreateAssetMenu(fileName = "New Shop", menuName = "Emberfall/Shop/Shop")]
                    public class ShopData : ScriptableObject
                    {
                        public int Purse = 50;
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.7.2.pc1",
                Title = "Give ItemData a menu",
                Steps = """
                    1. Open Practice from Unity Hub. Open the ItemData script from lesson 5.7.1 in your IDE.
                    2. Add the [CreateAssetMenu] line above the class, so it reads as below, and save.
                    3. Switch to Unity, wait for it to compile, and check the Console window has no red errors.
                    4. Choose Assets > Create from the main menu and look for Emberfall. Then right-click an empty part of the Project window, choose Create, and look again. Press Escape to close each menu without choosing.

                    ```
                    using UnityEngine;

                    [CreateAssetMenu(fileName = "New Item", menuName = "Emberfall/Item")]
                    public class ItemData : ScriptableObject
                    {
                        public int Price = 1;
                    }
                    ```
                    """,
                Expected = """
                    Both Create menus have an Emberfall item, and hovering over it opens a submenu holding Item. The ShopShelf script from lesson 5.7.1 still compiles: adding the attribute changed nothing it uses.
                    """,
                Troubleshooting = """
                    - There's no Emberfall item: Unity hasn't compiled the change. Check the script is saved, and fix any red error in the Console window first.
                    - The item is there but called something else: check menuName's spelling and the slash, `"Emberfall/Item"`.
                    - `The type or namespace name 'CreateAssetMenu' could not be found`: the file needs `using UnityEngine;`, and the name is CreateAssetMenu, with a capital A and M.
                    """,
            },
            new PcTask
            {
                Id = "5.7.2.pc2",
                Title = "Make two item assets",
                Steps = """
                    1. In the Project window, right-click Assets, choose Create > Folder, and name it Data. Inside Data, make another folder called Items.
                    2. Right-click the Items folder and choose Create > Emberfall > Item. A new asset appears, called New Item, with its name selected: type Iron Sword and press Enter.
                    3. With Iron Sword selected, set Price to 12 in the Inspector and press Enter.
                    4. Make a second item the same way, called Healing Draught, with a Price of 4.
                    5. Click each asset in turn and read its Inspector. Then choose File > Save Project.
                    """,
                Expected = """
                    Assets/Data/Items holds two assets, Healing Draught and Iron Sword. Clicking Iron Sword shows its name at the top of the Inspector, a greyed-out Script box saying ItemData, and Price 12; Healing Draught shows Price 4. They stay when you press Play and stop again, because they're files, not things in a scene.
                    """,
                Troubleshooting = """
                    - The asset is still called New Item: you clicked away before typing. Click it once, wait a moment, click its name again (or press F2) and type the new name.
                    - Price went back to 1: you clicked away without pressing Enter while editing. Set it again and press Enter.
                    - The new asset landed in the wrong folder: drag it into Items. Moving an asset inside Unity keeps everything that links to it working.
                    """,
            },
            new PcTask
            {
                Id = "5.7.2.pc3",
                Title = "A merchant sells an asset",
                Steps = """
                    1. Make a MonoBehaviour Script called Merchant, with the code below, and save it. In Unity, the link is a private serialized field, with no ?.
                    2. Choose GameObject > Create Empty, name it Old Hilda, and add the Merchant script.
                    3. With Old Hilda selected, drag Iron Sword from Assets/Data/Items onto the For Sale box in the Inspector.
                    4. Click once on the For Sale box, and see what Unity highlights.
                    5. Save the scene, press Play, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class Merchant : MonoBehaviour
                    {
                        [SerializeField] private ItemData _forSale;

                        void Start()
                        {
                            if (_forSale == null)
                            {
                                Debug.LogError($"{name} has nothing to sell. Link an item in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} sells the {_forSale.name} for {_forSale.Price} gold.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The For Sale box shows Iron Sword, and clicking it highlights the Iron Sword asset in the Items folder. The Console window shows `Old Hilda sells the Iron Sword for 12 gold.`, beside Shop Shelf's line and lines from your earlier Practice scripts.
                    """,
                Troubleshooting = """
                    - The red `Old Hilda has nothing to sell.`: the link wasn't kept. Drag the asset onto the box again in Edit mode, and save the scene.
                    - The asset won't drop onto the box: the box wants an ItemData. Check you're dragging the Iron Sword asset, not the ItemData script.
                    - It sells for 1 gold: Iron Sword's Price was never set to 12. Click the asset and set it.
                    """,
            },
            new PcTask
            {
                Id = "5.7.2.pc4",
                Title = "Look inside an asset",
                Steps = """
                    1. Right-click Iron Sword in the Project window and choose Show in Explorer. File Explorer opens the Items folder.
                    2. Right-click Iron Sword.asset, choose Open with, and pick Notepad. Read it, then close Notepad without saving.
                    3. Open Iron Sword.asset.meta the same way, read it, and close it.
                    """,
                Expected = """
                    Iron Sword.asset is text. Near the top is `MonoBehaviour:`, then lines including `m_Name: Iron Sword`, an `m_Script:` line with a long guid, and `Price: 12`. The meta file holds a `guid:` line of its own: the asset's ID, which links in scenes use. Both files belong in Git.
                    """,
                Troubleshooting = """
                    - The .asset file is unreadable, full of odd characters: the project saves assets as binary. Choose Edit > Project Settings > Editor and set Asset Serialization's Mode to Force Text, as in lesson 5.2.7.
                    - Show in Explorer isn't on the menu: you right-clicked an empty part of the Project window. Right-click the asset itself.
                    - Notepad isn't listed under Open with: choose Choose another app, then Notepad.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What does [CreateAssetMenu] do?",
                null,
                ["Adds a menu item to Unity's Create menu for making assets of a ScriptableObject class", "Makes an asset every time the game starts", "Lets a ScriptableObject be added to a game object", "Saves the ScriptableObject's fields when the game ends"],
                0,
                "It's for the Editor: it puts the class in Assets > Create and in the Project window's Create menu."),
            new QuizQuestion(
                "With menuName = \"Emberfall/Item\", where's the menu item?",
                null,
                ["Create > Emberfall > Item", "Create > Item", "Emberfall > Create > Item", "Create > Emberfall/Item, as one item"],
                0,
                "A slash in menuName makes a submenu."),
            new QuizQuestion(
                "What does fileName set?",
                null,
                ["The name a new asset starts with, before you type its real one", "The name of the script file", "The folder the asset goes in", "The name shown in the Inspector's Script box"],
                0,
                "A new asset starts with that name, selected, ready to be typed over."),
            new QuizQuestion(
                "Why does the program print the same on your phone with [CreateAssetMenu] or without it?",
                null,
                ["It's a label only Unity's Editor reads, and there's no Editor on your phone", "Sharpen ignores every attribute", "The attribute only works in a built game", "It only changes what the Inspector shows"],
                0,
                "An attribute does nothing by itself. The Editor reads this one to build its menu."),
            new QuizQuestion(
                "You add [CreateAssetMenu] to a class, but there's no menu item. What's the likeliest cause?",
                null,
                ["The script isn't saved, or a red error stops Unity compiling it", "The class has no Start method", "You need to press Play first", "The asset folder doesn't exist yet"],
                0,
                "Unity builds the menu from the compiled scripts, so the change appears only after a compile with no errors."),
        ],
        RecapCards =
        [
            new RecapCard("5.7.2.c1", "What does [CreateAssetMenu] do?", "It adds a ScriptableObject class to Unity's Create menu, so you can make assets of it in the Project window."),
            new RecapCard("5.7.2.c2", "What do menuName and fileName set?", "menuName is where the item goes in the Create menu, with a slash for each submenu. fileName is a new asset's starting name."),
            new RecapCard("5.7.2.c3", "What does [CreateAssetMenu] change on your phone?", "Nothing: there's no Editor. CreateInstance in the set-up lines stands for making the asset from the menu."),
            new RecapCard("5.7.2.c4", "Where do you fill in a new asset's values?", "In the Inspector, with the asset selected in the Project window."),
        ],
    };

    private static LessonContent OneAssetPerItemOrMonster() => new()
    {
        LessonId = "5.7.3",
        Concept = """
            Emberfall's design calls for 60 to 80 kinds of enemy and 600 to 900 items in its first version alone. Every grey wolf has the same numbers: 60 health, a bite that hits for 9, a pelt when it's beaten. Numbers like these belong in one place for each kind of thing.

            A **definition asset** is a ScriptableObject asset describing one kind of thing, such as an iron sword, shared by every iron sword in the game. One class, MonsterDefinition, says what a monster's definition holds. Then each kind of monster is one asset of that class: Grey Wolf, Cave Bear, Barrow Wight.

            **Why you'd want it.** A new monster is a new asset, filled in, with no new code. Making wolves tougher means changing one asset. And the scripts stay general: one Monster script reads whichever definition it's given, which is lesson 5.7.4.

            Think of a field guide to birds. It has one page for the robin, and every robin you'll ever see matches it. The page isn't a bird, and nobody tears out a new page for each robin they meet.

            **Read by all, changed by none.** A definition is shared, so no script should ever change it: a stray line that lowers the Grey Wolf's max health weakens every wolf in the game, and lesson 5.7.5 shows how badly that goes. So, as in lesson 5.5.2, write each value as a private serialized field, which the Inspector can set, with a read-only property for scripts to read it through:

            ```
            [SerializeField] private int _maxHealth = 40;

            public int MaxHealth => _maxHealth;
            ```

            **On your phone.** The set-up lines stand in for the Inspector, but they're ordinary code, so private keeps them out too. So a phone definition gets one more member: a static method, MakeAsset, that makes the asset and fills it in. Code inside MonsterDefinition may set the private fields of any MonsterDefinition, not only its own, because private belongs to the class, not to one object. MakeAsset only ever makes a new asset, so nothing can change one that's made.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            MonsterDefinition wolf = MonsterDefinition.MakeAsset("Grey Wolf", 60, 9);
            MonsterDefinition bear = MonsterDefinition.MakeAsset("Cave Bear", 110, 14);
            Debug.Log($"{wolf.name}: {wolf.MaxHealth} health, hits for {wolf.Hit}");
            Debug.Log($"{bear.name}: {bear.MaxHealth} health, hits for {bear.Hit}");

            public class MonsterDefinition : ScriptableObject
            {
                [SerializeField] private int _maxHealth = 40;
                [SerializeField] private int _hit = 6;

                public int MaxHealth => _maxHealth;
                public int Hit => _hit;

                public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                {
                    MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                    definition.name = assetName;
                    definition._maxHealth = maxHealth;
                    definition._hit = hit;
                    return definition;
                }
            }
            ```

            ```text
            Grey Wolf: 60 health, hits for 9
            Cave Bear: 110 health, hits for 14
            ```

            **Piece by piece:**

            - `[SerializeField] private int _maxHealth = 40;` is what the Inspector shows and saves, labelled Max Health. 40 is what a new asset starts with.
            - `public int MaxHealth => _maxHealth;` lets every script read it, and none set it.
            - `public static MonsterDefinition MakeAsset(...)` is static, so it's called on the class, `MonsterDefinition.MakeAsset(...)`, not on an asset. It makes one with CreateInstance, sets its name and its private fields, and gives it back.

            **At your PC.** Leave MakeAsset out: Create > Emberfall > Monster makes the asset, and the Inspector fills it in. From here on, phone programs leave out [CreateAssetMenu] too, as it changes nothing there; the PC tasks keep it.

            **What goes in one.** What every one of that kind shares and nothing changes: numbers such as max health, hit or price; words such as the tell an enemy gives before it strikes; its family; its loot. Not what one of them is doing right now: one wolf's health after a fight belongs to that wolf.

            **Emberfall's numbers.** Enemies for levels 1 to 9 have 40 to 110 health, and a normal enemy's hit costs the hero 6 to 9% of hers. An item's budget, the stat points it may carry, is its level × its rarity's multiplier × its slot's weight: common 1.0, uncommon 1.35, rare 1.8, epic 2.4; a weapon weighs 1.6, a chest piece 1.2. So a level 15 rare staff has 15 × 1.8 × 1.6 = 43 to spend.

            **The rules:**

            1. A definition asset describes one kind of thing, and everything of that kind shares it.
            2. One class for each sort of thing, such as MonsterDefinition; one asset for each kind, such as Grey Wolf.
            3. Keep its values in private serialized fields, read through read-only properties.
            4. On your phone, a static MakeAsset makes and fills one, standing in for the Editor.
            5. Leave out anything that changes while the game plays.

            **Common mistakes:**

            - A class for each kind: WolfDefinition, BearDefinition. They hold the same things, so they're one class with two assets.
            - Public fields on a definition, so any script can change every wolf at once.
            - Setting a value from outside: `wolf.MaxHealth = 60;` is **CS0200**, Property or indexer 'MonsterDefinition.MaxHealth' cannot be assigned to -- it is read only.
            - Reaching for the field instead: `wolf._maxHealth = 60;` in the set-up lines is **CS0122**, 'MonsterDefinition._maxHealth' is inaccessible due to its protection level.
            """,
        UnderTheHood = """
            **How the Inspector gets in.** Unity's serializer doesn't use your code to fill an asset in: it reads and writes the serialized fields directly, as lesson 5.5.2 said, so private doesn't stop it. MakeAsset is your phone's stand-in for that. Unity code sometimes has a method like it too, to make a definition in code, such as in a test.

            **Many assets, one script.** Each asset file holds only its own values and a link to MonsterDefinition.cs. Add a field to the class, and every asset has it at once, starting with the value in the code until someone changes it in that asset's Inspector.

            **Data-driven.** A game whose kinds of thing are data, made by filling in assets rather than writing classes, is called data-driven. It lets you add the 800th monster as easily as the 8th, and lets people who don't write code build the game's content. Unit 6.8 goes much further with it.

            **Why not constructors?** C# would let you write a constructor that takes the values, but Unity makes ScriptableObjects itself, with CreateInstance or from a file, and never passes arguments, just as for scripts (lesson 5.4.8). So the values come in through serialized fields.
            """,
        Examples =
        [
            new WorkedExample(
                "A wolf and a bear",
                """
                using Sharpen.Engine;

                MonsterDefinition wolf = MonsterDefinition.MakeAsset("Grey Wolf", 60, 9);
                MonsterDefinition bear = MonsterDefinition.MakeAsset("Cave Bear", 110, 14);
                Debug.Log($"{wolf.name}: {wolf.MaxHealth} health, hits for {wolf.Hit}");
                Debug.Log($"{bear.name}: {bear.MaxHealth} health, hits for {bear.Hit}");

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;
                    [SerializeField] private int _hit = 6;

                    public int MaxHealth => _maxHealth;
                    public int Hit => _hit;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        definition._hit = hit;
                        return definition;
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey Wolf: 60 health, hits for 9
                Cave Bear: 110 health, hits for 14
                ```

                Two definition assets of one class. MakeAsset stands for Create > Emberfall > Monster and the Inspector: it's the only code that can set a definition's values, and it only ever sets a brand new one's.

                **Try this:** add `wolf.MaxHealth = 5;` after the first line. It's **CS0200**: the property is read-only, so no code outside the class can weaken the wolves.
                """),
            new WorkedExample(
                "A page of the bestiary",
                """
                using Sharpen.Engine;

                MonsterDefinition wolf = MonsterDefinition.MakeAsset("Grey Wolf", MonsterFamily.Beast, 60, "Wolf Pelt");
                MonsterDefinition wight = MonsterDefinition.MakeAsset("Barrow Wight", MonsterFamily.Undead, 80, "Grave Dust");
                Describe(wolf);
                Describe(wight);

                void Describe(MonsterDefinition definition)
                {
                    string flees = definition.Flees ? "may flee when hurt" : "never flees";
                    Debug.Log($"{definition.name} ({definition.Family}): {definition.MaxHealth} health, drops {definition.Loot}, {flees}.");
                }

                public enum MonsterFamily
                {
                    Beast,
                    Undead,
                    Spirit,
                }

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private MonsterFamily _family = MonsterFamily.Beast;
                    [SerializeField] private int _maxHealth = 40;
                    [SerializeField] private string _loot = "";

                    public MonsterFamily Family => _family;
                    public int MaxHealth => _maxHealth;
                    public string Loot => _loot;
                    public bool Flees => _family != MonsterFamily.Undead;

                    public static MonsterDefinition MakeAsset(string assetName, MonsterFamily family, int maxHealth, string loot)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._family = family;
                        definition._maxHealth = maxHealth;
                        definition._loot = loot;
                        return definition;
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey Wolf (Beast): 60 health, drops Wolf Pelt, may flee when hurt.
                Barrow Wight (Undead): 80 health, drops Grave Dust, never flees.
                ```

                A fuller definition, close to the enemy sheet in Emberfall's design: a family, whose rules every member shares, health, and loot that makes sense, a pelt from a beast and never gold from a wolf. Flees is a computed property (lesson 2.3.6): it isn't stored, so it's not in the Inspector, and it works out a family rule from the stored family, so every undead obeys it.

                **Try this:** add a third monster, a Will-o'-Wisp, a Spirit with 50 health that drops Wisp Light. It may flee, as only the undead never do.
                """),
            new WorkedExample(
                "What an item may spend",
                """
                using Sharpen.Engine;

                ItemDefinition[] items =
                [
                    ItemDefinition.MakeAsset("Iron Sword", 5, ItemRarity.Common, 1.6),
                    ItemDefinition.MakeAsset("Wolfhide Coat", 4, ItemRarity.Uncommon, 1.2),
                    ItemDefinition.MakeAsset("Ember Staff", 15, ItemRarity.Rare, 1.6),
                ];
                foreach (ItemDefinition item in items)
                {
                    Debug.Log($"{item.name}: level {item.Level} {item.Rarity}, {item.Budget} to spend on stats");
                }

                public enum ItemRarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                }

                public class ItemDefinition : ScriptableObject
                {
                    [SerializeField] private int _level = 1;
                    [SerializeField] private ItemRarity _rarity = ItemRarity.Common;
                    [SerializeField] private double _slotWeight = 1.0;

                    public int Level => _level;
                    public ItemRarity Rarity => _rarity;

                    public double RarityMultiplier => _rarity switch
                    {
                        ItemRarity.Uncommon => 1.35,
                        ItemRarity.Rare => 1.8,
                        ItemRarity.Epic => 2.4,
                        _ => 1.0,
                    };

                    public int Budget => (int)(_level * RarityMultiplier * _slotWeight);

                    public static ItemDefinition MakeAsset(string assetName, int level, ItemRarity rarity, double slotWeight)
                    {
                        ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
                        definition.name = assetName;
                        definition._level = level;
                        definition._rarity = rarity;
                        definition._slotWeight = slotWeight;
                        return definition;
                    }
                }
                """,
                """
                This prints:

                ```text
                Iron Sword: level 5 Common, 8 to spend on stats
                Wolfhide Coat: level 4 Uncommon, 6 to spend on stats
                Ember Staff: level 15 Rare, 43 to spend on stats
                ```

                Emberfall's item budget, worked out from each definition: 5 × 1.0 × 1.6 is 8; 4 × 1.35 × 1.2 is 6.48, and the cast to int drops the part after the point (lesson 1.11.4); 15 × 1.8 × 1.6 is 43.2. The level, rarity and slot weight are stored and set in the Inspector; the multiplier and the budget are worked out, so they always agree with the rules.

                **Try this:** make the Ember Staff Epic. Its budget becomes 57: 15 × 2.4 × 1.6 is 57.6.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                MonsterDefinition wolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                wolf.MaxHealth = 5;
                Debug.Log(wolf.MaxHealth);

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }
                """,
                "What happens when you run this?",
                ["It doesn't compile: CS0200, MaxHealth is read-only", "It prints 5", "It prints 60", "It prints 40"],
                0,
                "MaxHealth has a get and no set, so no code can assign to it. Only MakeAsset, inside the class, sets the field behind it."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                MonsterDefinition rat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                MonsterDefinition giant = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                MonsterDefinition other = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                Debug.Log($"{giant.name}: {giant.Hit}, {rat.Hit}, {other.Hit}");

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;
                    [SerializeField] private int _hit = 6;

                    public int MaxHealth => _maxHealth;
                    public int Hit => _hit;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        definition._hit = hit;
                        return definition;
                    }
                }
                """,
                "What does this print, and how many assets does it stand for?",
                ["Giant Rat: 9, 6, 6, from three assets, two of them alike", "Giant Rat: 9, 6, 6, from two assets", "Giant Rat: 9, 9, 9, from one asset", "Giant Rat: 6, 6, 6, from three assets"],
                0,
                "Each MakeAsset makes a new asset with its own values. Two assets with the same name and numbers are still two assets: in the Editor, the second would be a mistake to delete."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                ItemDefinition coat = ItemDefinition.MakeAsset("Ridgeback Mail", 10, 1.8, 1.2);
                Debug.Log(coat.Budget);

                public class ItemDefinition : ScriptableObject
                {
                    [SerializeField] private int _level = 1;
                    [SerializeField] private double _rarityMultiplier = 1.0;
                    [SerializeField] private double _slotWeight = 1.0;

                    public int Budget => (int)(_level * _rarityMultiplier * _slotWeight);

                    public static ItemDefinition MakeAsset(string assetName, int level, double rarityMultiplier, double slotWeight)
                    {
                        ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
                        definition.name = assetName;
                        definition._level = level;
                        definition._rarityMultiplier = rarityMultiplier;
                        definition._slotWeight = slotWeight;
                        return definition;
                    }
                }
                """,
                "A level 10 rare chest piece: what does this print?",
                ["21", "22", "21.6", "18"],
                0,
                "10 × 1.8 × 1.2 is 21.6, and the cast to int drops the part after the point, giving 21."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.7.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Read-only potions",
                Prompt = """
                    This potion definition has public fields, so any script could change what every healing draught heals. Make it a proper definition:

                    - private serialized fields `_heals` (starting at 20) and `_price` (starting at 1);
                    - read-only properties `Heals` and `Price`;
                    - `public static PotionDefinition MakeAsset(string assetName, int heals, int price)`, which makes, names and fills one.

                    Then make the draught with `PotionDefinition.MakeAsset("Healing Draught", 45, 4)`. It still logs:

                    ```text
                    Healing Draught: heals 45 for 4 gold
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    PotionDefinition draught = ScriptableObject.CreateInstance<PotionDefinition>();
                    draught.name = "Healing Draught";
                    draught.Heals = 45;
                    draught.Price = 4;
                    Debug.Log($"{draught.name}: heals {draught.Heals} for {draught.Price} gold");

                    public class PotionDefinition : ScriptableObject
                    {
                        public int Heals = 20;
                        public int Price = 1;
                    }
                    """,
                ExpectedOutput = "Healing Draught: heals 45 for 4 gold",
                MustContain = ["[SerializeField] private int _heals = 20;", "[SerializeField] private int _price = 1;", "public int Heals => _heals;", "public int Price => _price;", "public static PotionDefinition MakeAsset(string assetName, int heals, int price)", "PotionDefinition.MakeAsset(\"Healing Draught\", 45, 4)"],
                MustNotContain = ["public int Heals = ", "public int Price = ", "draught.Heals = "],
                Hint = "MakeAsset follows the wolf's: CreateInstance, set the name, set `_heals` and `_price`, return it. The set-up then needs just one line to make the draught.",
                Solution = """
                    using Sharpen.Engine;

                    PotionDefinition draught = PotionDefinition.MakeAsset("Healing Draught", 45, 4);
                    Debug.Log($"{draught.name}: heals {draught.Heals} for {draught.Price} gold");

                    public class PotionDefinition : ScriptableObject
                    {
                        [SerializeField] private int _heals = 20;
                        [SerializeField] private int _price = 1;

                        public int Heals => _heals;
                        public int Price => _price;

                        public static PotionDefinition MakeAsset(string assetName, int heals, int price)
                        {
                            PotionDefinition definition = ScriptableObject.CreateInstance<PotionDefinition>();
                            definition.name = assetName;
                            definition._heals = heals;
                            definition._price = price;
                            return definition;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The marsh and the barrow",
                Prompt = """
                    Write a program with a definition class `MonsterDefinition`: private serialized fields `_maxHealth` (starting at 40) and `_hit` (starting at 6), read-only properties `MaxHealth` and `Hit`, and a static `MakeAsset(string assetName, int maxHealth, int hit)`. Make two definition assets, a `Marsh Lurker` with 70 health that hits for 11, and a `Barrow Wight` with 80 health that hits for 12, and log:

                    ```text
                    Marsh Lurker: 70 health, hits for 11
                    Barrow Wight: 80 health, hits for 12
                    ```
                    """,
                ExpectedOutput = "Marsh Lurker: 70 health, hits for 11\nBarrow Wight: 80 health, hits for 12",
                MustContain = [": ScriptableObject", "[SerializeField] private int _maxHealth = 40;", "[SerializeField] private int _hit = 6;", "public int MaxHealth => _maxHealth;", "public int Hit => _hit;", "public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)"],
                MustNotContain = ["70 health", "hits for 11"],
                Hint = "Each monster is one line: `MonsterDefinition lurker = MonsterDefinition.MakeAsset(\"Marsh Lurker\", 70, 11);`. Log each with its name, MaxHealth and Hit.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition lurker = MonsterDefinition.MakeAsset("Marsh Lurker", 70, 11);
                    MonsterDefinition wight = MonsterDefinition.MakeAsset("Barrow Wight", 80, 12);
                    Debug.Log($"{lurker.name}: {lurker.MaxHealth} health, hits for {lurker.Hit}");
                    Debug.Log($"{wight.name}: {wight.MaxHealth} health, hits for {wight.Hit}");

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.3.e3",
                Tier = ExerciseTier.Core,
                Title = "The smithy's wares",
                Prompt = """
                    Write a definition class `ItemDefinition` with private serialized fields `_slot` (starting at `"Weapon"`) and `_price` (starting at 1), read-only properties `Slot` and `Price`, and a static `MakeAsset(string assetName, string slot, int price)`.

                    A game object called `Smithy` holds a `Shop` script with a public array `Wares` of ItemDefinition, starting empty, which the set-up lines fill with an `Iron Sword` (Weapon, 12 gold), an `Iron Helm` (Head, 7 gold) and `Iron Greaves` (Legs, 7 gold). Shop's Start logs an error and returns if the array is empty; otherwise it logs:

                    ```text
                    The Smithy sells:
                    - Iron Sword (Weapon): 12 gold
                    - Iron Helm (Head): 7 gold
                    - Iron Greaves (Legs): 7 gold
                    ```
                    """,
                ExpectedOutput = "The Smithy sells:\n- Iron Sword (Weapon): 12 gold\n- Iron Helm (Head): 7 gold\n- Iron Greaves (Legs): 7 gold",
                MustContain = ["[SerializeField] private string _slot = \"Weapon\";", "[SerializeField] private int _price = 1;", "public string Slot => _slot;", "public int Price => _price;", "public static ItemDefinition MakeAsset(string assetName, string slot, int price)", "public ItemDefinition[] Wares", "foreach (ItemDefinition"],
                MustNotContain = ["12 gold", "(Head)"],
                Hint = "The set-up can fill the array in one statement: `smithy.Wares = [ItemDefinition.MakeAsset(\"Iron Sword\", \"Weapon\", 12), ...];`.",
                Solution = """
                    using Sharpen.Engine;

                    Shop smithy = new GameObject("Smithy").AddComponent<Shop>();
                    smithy.Wares =
                    [
                        ItemDefinition.MakeAsset("Iron Sword", "Weapon", 12),
                        ItemDefinition.MakeAsset("Iron Helm", "Head", 7),
                        ItemDefinition.MakeAsset("Iron Greaves", "Legs", 7),
                    ];
                    Application.Run();

                    public class ItemDefinition : ScriptableObject
                    {
                        [SerializeField] private string _slot = "Weapon";
                        [SerializeField] private int _price = 1;

                        public string Slot => _slot;
                        public int Price => _price;

                        public static ItemDefinition MakeAsset(string assetName, string slot, int price)
                        {
                            ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
                            definition.name = assetName;
                            definition._slot = slot;
                            definition._price = price;
                            return definition;
                        }
                    }

                    public class Shop : MonoBehaviour
                    {
                        public ItemDefinition[] Wares = [];

                        void Start()
                        {
                            if (Wares.Length == 0)
                            {
                                Debug.LogError($"{name} has no wares. Link some items in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {name} sells:");
                            foreach (ItemDefinition item in Wares)
                            {
                                Debug.Log($"- {item.name} ({item.Slot}): {item.Price} gold");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.3.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: two rats",
                Prompt = """
                    Without looking back, write a definition class `MonsterDefinition` with private serialized fields for max health (starting at 40) and hit (starting at 6), read-only properties `MaxHealth` and `Hit`, and a static `MakeAsset` taking the asset's name, its max health and its hit. Make a `Cellar Rat` (40 health, hits for 6) and a `Giant Rat` (90 health, hits for 9), and log:

                    ```text
                    Cellar Rat: 40 health, hits for 6
                    Giant Rat: 90 health, hits for 9
                    ```
                    """,
                ExpectedOutput = "Cellar Rat: 40 health, hits for 6\nGiant Rat: 90 health, hits for 9",
                MustContain = [": ScriptableObject", "[SerializeField] private int", "public int MaxHealth =>", "public int Hit =>", "public static MonsterDefinition MakeAsset(", "MonsterDefinition.MakeAsset(\"Giant Rat\", 90, 9)"],
                MustNotContain = ["90 health", "hits for 9"],
                Hint = "Two private fields, two read-only properties, and a static method that makes one with CreateInstance and sets its name and both fields.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition rat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giant = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    Debug.Log($"{rat.name}: {rat.MaxHealth} health, hits for {rat.Hit}");
                    Debug.Log($"{giant.name}: {giant.MaxHealth} health, hits for {giant.Hit}");

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Families and loot",
                Prompt = """
                    Write an enum `MonsterFamily` with `Beast`, `Undead` and `Spirit`, and a definition class `MonsterDefinition` with private serialized fields `_family` (starting at Beast) and `_loot` (starting at `""`), read-only properties `Family` and `Loot`, a computed property `public bool Flees` that's true unless the family is Undead, and a static `MakeAsset(string assetName, MonsterFamily family, string loot)`.

                    Make a `Grey Wolf` (Beast, Wolf Pelt), a `Barrow Wight` (Undead, Grave Dust) and a `Will-o'-Wisp` (Spirit, Wisp Light), and log each, saying `flees when beaten` or `never flees`:

                    ```text
                    Grey Wolf: Beast, drops Wolf Pelt, flees when beaten
                    Barrow Wight: Undead, drops Grave Dust, never flees
                    Will-o'-Wisp: Spirit, drops Wisp Light, flees when beaten
                    ```
                    """,
                ExpectedOutput = "Grey Wolf: Beast, drops Wolf Pelt, flees when beaten\nBarrow Wight: Undead, drops Grave Dust, never flees\nWill-o'-Wisp: Spirit, drops Wisp Light, flees when beaten",
                MustContain = ["enum MonsterFamily", "[SerializeField] private MonsterFamily _family = MonsterFamily.Beast;", "[SerializeField] private string _loot = \"\";", "public MonsterFamily Family => _family;", "public string Loot => _loot;", "public bool Flees =>"],
                MustNotContain = ["Wolf: Beast", "Wight: Undead"],
                Hint = "`public bool Flees => _family != MonsterFamily.Undead;`. A method among the top-level statements that logs one definition saves writing the line three times.",
                Solution = """
                    using Sharpen.Engine;

                    Describe(MonsterDefinition.MakeAsset("Grey Wolf", MonsterFamily.Beast, "Wolf Pelt"));
                    Describe(MonsterDefinition.MakeAsset("Barrow Wight", MonsterFamily.Undead, "Grave Dust"));
                    Describe(MonsterDefinition.MakeAsset("Will-o'-Wisp", MonsterFamily.Spirit, "Wisp Light"));

                    void Describe(MonsterDefinition definition)
                    {
                        string flees = definition.Flees ? "flees when beaten" : "never flees";
                        Debug.Log($"{definition.name}: {definition.Family}, drops {definition.Loot}, {flees}");
                    }

                    public enum MonsterFamily
                    {
                        Beast,
                        Undead,
                        Spirit,
                    }

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private MonsterFamily _family = MonsterFamily.Beast;
                        [SerializeField] private string _loot = "";

                        public MonsterFamily Family => _family;
                        public string Loot => _loot;
                        public bool Flees => _family != MonsterFamily.Undead;

                        public static MonsterDefinition MakeAsset(string assetName, MonsterFamily family, string loot)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._family = family;
                            definition._loot = loot;
                            return definition;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Budgets for three",
                Prompt = """
                    Write an enum `ItemRarity` with `Common`, `Uncommon`, `Rare` and `Epic`, and a definition class `ItemDefinition` with private serialized fields `_level` (starting at 1), `_rarity` (starting at Common) and `_slotWeight` (a double, starting at 1.0), a static `MakeAsset(string assetName, int level, ItemRarity rarity, double slotWeight)`, and two computed properties:

                    - `RarityMultiplier`, from a switch expression: Uncommon 1.35, Rare 1.8, Epic 2.4, anything else 1.0;
                    - `Budget`, the level × the multiplier × the slot weight, cast to int.

                    Make an `Ashwood Bow` (level 6, Uncommon, weapon 1.6), an `Iron Helm` (level 8, Common, head 1.0) and an `Ember Staff` (level 15, Rare, weapon 1.6), and log each one's budget:

                    ```text
                    Ashwood Bow: 12 to spend
                    Iron Helm: 8 to spend
                    Ember Staff: 43 to spend
                    ```
                    """,
                ExpectedOutput = "Ashwood Bow: 12 to spend\nIron Helm: 8 to spend\nEmber Staff: 43 to spend",
                MustContain = ["enum ItemRarity", "[SerializeField] private double _slotWeight = 1.0;", "public double RarityMultiplier => _rarity switch", "public int Budget => (int)(", "public static ItemDefinition MakeAsset(string assetName, int level, ItemRarity rarity, double slotWeight)"],
                MustNotContain = ["12 to spend", "43 to spend"],
                Hint = "`public int Budget => (int)(_level * RarityMultiplier * _slotWeight);`. The bow is 6 × 1.35 × 1.6, which is 12.96, so it gets 12.",
                Solution = """
                    using Sharpen.Engine;

                    ItemDefinition[] items =
                    [
                        ItemDefinition.MakeAsset("Ashwood Bow", 6, ItemRarity.Uncommon, 1.6),
                        ItemDefinition.MakeAsset("Iron Helm", 8, ItemRarity.Common, 1.0),
                        ItemDefinition.MakeAsset("Ember Staff", 15, ItemRarity.Rare, 1.6),
                    ];
                    foreach (ItemDefinition item in items)
                    {
                        Debug.Log($"{item.name}: {item.Budget} to spend");
                    }

                    public enum ItemRarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    public class ItemDefinition : ScriptableObject
                    {
                        [SerializeField] private int _level = 1;
                        [SerializeField] private ItemRarity _rarity = ItemRarity.Common;
                        [SerializeField] private double _slotWeight = 1.0;

                        public double RarityMultiplier => _rarity switch
                        {
                            ItemRarity.Uncommon => 1.35,
                            ItemRarity.Rare => 1.8,
                            ItemRarity.Epic => 2.4,
                            _ => 1.0,
                        };

                        public int Budget => (int)(_level * RarityMultiplier * _slotWeight);

                        public static ItemDefinition MakeAsset(string assetName, int level, ItemRarity rarity, double slotWeight)
                        {
                            ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
                            definition.name = assetName;
                            definition._level = level;
                            definition._rarity = rarity;
                            definition._slotWeight = slotWeight;
                            return definition;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One class, not two",
                Prompt = """
                    Somebody wrote a class for each kind of monster. They hold exactly the same things, so they should be one class with an asset for each kind. Replace WolfDefinition and BearDefinition with one `MonsterDefinition`, with a private serialized field `_maxHealth` (starting at 40), a read-only property `MaxHealth` and a static `MakeAsset(string assetName, int maxHealth)`, and make the two monsters with it. It still logs:

                    ```text
                    Grey Wolf: 60 health
                    Cave Bear: 110 health
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    WolfDefinition wolf = ScriptableObject.CreateInstance<WolfDefinition>();
                    wolf.name = "Grey Wolf";
                    BearDefinition bear = ScriptableObject.CreateInstance<BearDefinition>();
                    bear.name = "Cave Bear";
                    Debug.Log($"{wolf.name}: {wolf.MaxHealth} health");
                    Debug.Log($"{bear.name}: {bear.MaxHealth} health");

                    public class WolfDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 60;

                        public int MaxHealth => _maxHealth;
                    }

                    public class BearDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 110;

                        public int MaxHealth => _maxHealth;
                    }
                    """,
                ExpectedOutput = "Grey Wolf: 60 health\nCave Bear: 110 health",
                MustContain = ["public class MonsterDefinition : ScriptableObject", "[SerializeField] private int _maxHealth = 40;", "public static MonsterDefinition MakeAsset(string assetName, int maxHealth)", "MonsterDefinition.MakeAsset(\"Grey Wolf\", 60)", "MonsterDefinition.MakeAsset(\"Cave Bear\", 110)"],
                MustNotContain = ["WolfDefinition", "BearDefinition"],
                Hint = "The two classes become one, and the numbers 60 and 110 move out of the code and into the two assets, through MakeAsset.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition wolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                    MonsterDefinition bear = MonsterDefinition.MakeAsset("Cave Bear", 110);
                    Debug.Log($"{wolf.name}: {wolf.MaxHealth} health");
                    Debug.Log($"{bear.name}: {bear.MaxHealth} health");

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A balance pass",
                Prompt = """
                    Emberfall's design wants a normal enemy for levels 1 to 9 to fall in 3 or 4 rounds. Check some definitions against it.

                    Write a definition class `MonsterDefinition` with a private serialized `_maxHealth` (starting at 40), a read-only `MaxHealth` and a static `MakeAsset(string assetName, int maxHealth)`. A game object called `Balance Pass` holds a `BalancePass` script with a public array `Normals` of MonsterDefinition, filled with a `Cellar Rat` (40), a `Grey Wolf` (60), a `Marsh Lurker` (70) and a `Cave Bear` (110), and a private serialized `_heroHit` of 20.

                    In Start, work out how many rounds each takes to fall to hits of 20, rounding up, with whole numbers: `(MaxHealth + _heroHit - 1) / _heroHit`. Say `fits the band` for 3 or 4 rounds and `needs a look` otherwise, then count how many fit:

                    ```text
                    Cellar Rat: 2 rounds, needs a look
                    Grey Wolf: 3 rounds, fits the band
                    Marsh Lurker: 4 rounds, fits the band
                    Cave Bear: 6 rounds, needs a look
                    2 of 4 fit the band.
                    ```
                    """,
                ExpectedOutput = "Cellar Rat: 2 rounds, needs a look\nGrey Wolf: 3 rounds, fits the band\nMarsh Lurker: 4 rounds, fits the band\nCave Bear: 6 rounds, needs a look\n2 of 4 fit the band.",
                MustContain = ["[SerializeField] private int _maxHealth = 40;", "public int MaxHealth => _maxHealth;", "public static MonsterDefinition MakeAsset(string assetName, int maxHealth)", "public MonsterDefinition[] Normals", "[SerializeField] private int _heroHit = 20;", "_heroHit - 1) / _heroHit"],
                MustNotContain = ["2 rounds", "2 of 4"],
                Hint = "`int rounds = (definition.MaxHealth + _heroHit - 1) / _heroHit;` rounds up: 60 + 19 is 79, and 79 / 20 is 3. Then `rounds is 3 or 4` (lesson 1.12.3) decides the words.",
                Solution = """
                    using Sharpen.Engine;

                    BalancePass pass = new GameObject("Balance Pass").AddComponent<BalancePass>();
                    pass.Normals =
                    [
                        MonsterDefinition.MakeAsset("Cellar Rat", 40),
                        MonsterDefinition.MakeAsset("Grey Wolf", 60),
                        MonsterDefinition.MakeAsset("Marsh Lurker", 70),
                        MonsterDefinition.MakeAsset("Cave Bear", 110),
                    ];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class BalancePass : MonoBehaviour
                    {
                        public MonsterDefinition[] Normals = [];
                        [SerializeField] private int _heroHit = 20;

                        void Start()
                        {
                            int fitting = 0;
                            foreach (MonsterDefinition definition in Normals)
                            {
                                int rounds = (definition.MaxHealth + _heroHit - 1) / _heroHit;
                                bool fits = rounds is 3 or 4;
                                if (fits)
                                {
                                    fitting++;
                                }

                                string verdict = fits ? "fits the band" : "needs a look";
                                Debug.Log($"{definition.name}: {rounds} rounds, {verdict}");
                            }

                            Debug.Log($"{fitting} of {Normals.Length} fit the band.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.7.3.pc1",
                Title = "A bestiary page of definition assets",
                Steps = """
                    1. Open Practice. Make a script with Assets > Create > Scripting > ScriptableObject Script, call it MonsterDefinition, replace its code with the first piece below, and save. In Unity there's no MakeAsset: the Inspector fills the fields in.
                    2. Make a MonoBehaviour Script called BestiaryPage with the second piece of code, save it, and check the Console window has no red errors.
                    3. In Assets/Data, make a folder called Monsters. Right-click it and choose Create > Emberfall > Monster: name it Grey Wolf, and set Max Health 60 and Hit 9. Make another, Cave Bear, with Max Health 110 and Hit 14.
                    4. Choose GameObject > Create Empty, name it Bestiary Page, and add the BestiaryPage script. In its Entries list, click + twice, then drag Grey Wolf onto Element 0 and Cave Bear onto Element 1.
                    5. Save the scene, press Play, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    [CreateAssetMenu(fileName = "New Monster", menuName = "Emberfall/Monster")]
                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class BestiaryPage : MonoBehaviour
                    {
                        [SerializeField] private MonsterDefinition[] _entries;

                        void Start()
                        {
                            foreach (MonsterDefinition entry in _entries)
                            {
                                Debug.Log($"{entry.name}: {entry.MaxHealth} health, hits for {entry.Hit}");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets/Data/Monsters holds Cave Bear and Grey Wolf. Clicking Grey Wolf shows Max Health 60 and Hit 9 in the Inspector: the Inspector sets private serialized fields, which no script can. The Console window shows `Grey Wolf: 60 health, hits for 9` and `Cave Bear: 110 health, hits for 14`, in that order, among your earlier Practice lines.
                    """,
                Troubleshooting = """
                    - There's no Monster under Create > Emberfall: the script hasn't compiled, or its attribute's menuName differs. Fix any red error and check `"Emberfall/Monster"`.
                    - A red NullReferenceException from BestiaryPage: one of the Entries elements says None. Drag a definition onto it, or take the empty element out with the - button.
                    - A monster shows 40 health and hits for 6: you made the asset but didn't fill it in. Click it and set its values.
                    """,
            },
            new PcTask
            {
                Id = "5.7.3.pc2",
                Title = "The compiler guards the definition",
                Steps = """
                    1. In BestiaryPage's Start, add this line before the loop, and save: `_entries[0].MaxHealth = 5;`
                    2. Switch to Unity and read the Console window. Try pressing Play.
                    3. Take the line out again, save, and check the error has gone.
                    """,
                Expected = """
                    The Console window shows a red compile error, CS0200, saying 'MonsterDefinition.MaxHealth' cannot be assigned to because it's read-only, and Unity won't enter Play mode: it says all compiler errors have to be fixed first. Once the line is gone, the error goes, and Play works again.
                    """,
                Troubleshooting = """
                    - No error appeared: the line wasn't saved, or MaxHealth has a set. Check it reads `public int MaxHealth => _maxHealth;`.
                    - The error is CS0122 instead: you wrote `_maxHealth`, the private field. That's refused too, for a different reason.
                    - The error stays after removing the line: save the file again, and wait for Unity to finish compiling.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.7.3.d1",
                Prompt = """
                    This won't build: **CS0200**, Property or indexer 'MonsterDefinition.MaxHealth' cannot be assigned to -- it is read only, and the same for Hit. Don't make the properties settable: make the wolf the way definitions are made, so it logs:

                    ```text
                    Grey Wolf: 60 health, hits for 9
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    MonsterDefinition wolf = ScriptableObject.CreateInstance<MonsterDefinition>();
                    wolf.name = "Grey Wolf";
                    wolf.MaxHealth = 60;
                    wolf.Hit = 9;
                    Debug.Log($"{wolf.name}: {wolf.MaxHealth} health, hits for {wolf.Hit}");

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """,
                ExpectedOutput = "Grey Wolf: 60 health, hits for 9",
                Hint = "The class already has the one method allowed to fill in a definition. Use it in place of the first four lines.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition wolf = MonsterDefinition.MakeAsset("Grey Wolf", 60, 9);
                    Debug.Log($"{wolf.name}: {wolf.MaxHealth} health, hits for {wolf.Hit}");

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.7.3.d2",
                Prompt = """
                    The Cave Bear should hit for 14, but this logs `Cave Bear: 110 health, hits for 6`. Fix it so it logs:

                    ```text
                    Cave Bear: 110 health, hits for 14
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    MonsterDefinition bear = MonsterDefinition.MakeAsset("Cave Bear", 110, 14);
                    Debug.Log($"{bear.name}: {bear.MaxHealth} health, hits for {bear.Hit}");

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }
                    """,
                ExpectedOutput = "Cave Bear: 110 health, hits for 14",
                Hint = "6 is the field's starting value. Which of MakeAsset's parameters never reaches its field?",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition bear = MonsterDefinition.MakeAsset("Cave Bear", 110, 14);
                    Debug.Log($"{bear.name}: {bear.MaxHealth} health, hits for {bear.Hit}");

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a definition asset?",
                null,
                ["A ScriptableObject asset describing one kind of thing, shared by everything of that kind", "A script that defines a new kind of game object", "A prefab with a definition script on it", "A list of every asset in the project"],
                0,
                "One asset per kind, such as Grey Wolf, read by every grey wolf in the game."),
            new QuizQuestion(
                "Emberfall has wolves, bears and wights. How should their definitions be written?",
                null,
                ["One MonsterDefinition class, with an asset for each kind", "A class for each kind: WolfDefinition, BearDefinition, WightDefinition", "One asset holding every monster's numbers", "A prefab for each kind, with the numbers in its script"],
                0,
                "They all hold the same things, so they share a class. Each kind is an asset of it with its own values."),
            new QuizQuestion(
                "Why give a definition private serialized fields and read-only properties?",
                null,
                ["The Inspector can set them, but no script can change a definition everything shares", "So the Inspector can't show them", "Because ScriptableObjects can't have public fields", "So the definition loads faster"],
                0,
                "Unity's serializer sets private serialized fields; C# code can only read them through the properties."),
            new QuizQuestion(
                "On your phone, why does a definition have a static MakeAsset method?",
                null,
                ["The set-up lines can't reach private fields, so MakeAsset, inside the class, makes and fills each asset, standing in for the Editor", "Because CreateInstance doesn't work on your phone", "So scripts can change the definition while the game plays", "Unity needs it to load the asset"],
                0,
                "Private keeps all outside code out, set-up lines included. Code inside the class may set any object of the class's private fields."),
            new QuizQuestion(
                "Which belongs in a Grey Wolf definition?",
                null,
                ["Its max health and the loot it drops", "The health one wolf has left after a fight", "Which wolf the hero is fighting now", "How many wolves the hero has beaten"],
                0,
                "A definition holds what every grey wolf shares and nothing changes. What one wolf is doing right now belongs to that wolf."),
        ],
        RecapCards =
        [
            new RecapCard("5.7.3.c1", "What is a definition asset?", "A ScriptableObject asset describing one kind of thing, such as an iron sword, shared by everything of that kind."),
            new RecapCard("5.7.3.c2", "How many classes and assets for wolves, bears and wights?", "One class, MonsterDefinition, and one asset of it for each kind: Grey Wolf, Cave Bear, Barrow Wight."),
            new RecapCard("5.7.3.c3", "How should a definition's values be written?", "As private serialized fields, which the Inspector sets, with read-only properties for scripts to read them through."),
            new RecapCard("5.7.3.c4", "What does a definition's static MakeAsset do on your phone?", "It makes a new asset and fills in its private fields, standing in for the Editor's menu and Inspector. Unity code leaves it out."),
        ],
    };

    private static LessonContent UsingAssetsFromScripts() => new()
    {
        LessonId = "5.7.4",
        Concept = """
            Lesson 5.7.3 made the Grey Wolf's definition. Now the wolves in the game need it. A script reaches an asset the way it reaches anything it doesn't hold itself: through a reference field (lesson 5.5.6). In Unity, you drag the asset from the Project window onto the field's box, on a prefab or on a game object in a scene.

            **Shared, not copied.** Every wolf's field points at the same asset. Unity doesn't give each wolf its own copy of the numbers: there's one Grey Wolf definition, however many wolves refer to it. That's **aliasing** (lesson 2.5.2), many references to one object, and here it's exactly what you want. Unity's manual names this as a common use of ScriptableObjects: data shared by many objects, stored once, which saves memory.

            **Why you'd want it.** Change the Grey Wolf asset, and every wolf, in every scene, reads the new numbers. And a hundred wolves need the memory of only one set of numbers.

            Think of the timetable pinned up in a coaching inn. Every traveller reads the same sheet; nobody gets a copy of their own. When the coach times change, the innkeeper changes one sheet, and everyone knows.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
            Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
            wolfPrefab.Definition = greyWolf;
            Den den = new GameObject("Wolf Den").AddComponent<Den>();
            den.WolfPrefab = wolfPrefab;
            Application.Run();

            public class MonsterDefinition : ScriptableObject
            {
                [SerializeField] private int _maxHealth = 40;

                public int MaxHealth => _maxHealth;

                public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                {
                    MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                    definition.name = assetName;
                    definition._maxHealth = maxHealth;
                    return definition;
                }
            }

            public class Monster : MonoBehaviour
            {
                public MonsterDefinition? Definition;

                public int Health { get; private set; }

                void Awake()
                {
                    if (Definition == null)
                    {
                        Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                        return;
                    }

                    Health = Definition.MaxHealth;
                }
            }

            public class Den : MonoBehaviour
            {
                public Monster? WolfPrefab;

                void Start()
                {
                    if (WolfPrefab == null)
                    {
                        Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                        return;
                    }

                    Monster first = Instantiate(WolfPrefab, transform);
                    Monster second = Instantiate(WolfPrefab, transform);
                    Debug.Log($"Two wolves leave the {name}: {first.Health} and {second.Health} health.");
                    Debug.Log($"Same definition? {first.Definition == second.Definition}");
                }
            }
            ```

            ```text
            Two wolves leave the Wolf Den: 60 and 60 health.
            Same definition? True
            ```

            **Piece by piece:**

            - `public MonsterDefinition? Definition;` is a reference field for an asset. On your phone it's public, so the set-up lines can link it; in Unity, it's `[SerializeField] private`, as always.
            - `wolfPrefab.Definition = greyWolf;` links the prefab's Monster to the asset, as dragging the asset onto the prefab's box would.
            - Instantiate copies the link as it is: a reference to anything outside the copy still points at the same thing (lesson 5.6.2). So both wolves point at the one Grey Wolf.
            - `Health = Definition.MaxHealth;` in Awake: each wolf starts its own health from the shared number.
            - `first.Definition == second.Definition` is True: for Unity objects, == says whether two references point at the very same object.

            **What changes stays on the script.** The definition holds what all wolves share. Each wolf's Monster holds what's its own, such as its health right now. Wound one wolf, and you lower that wolf's Health: the definition, and every other wolf, stay as they were. Lesson 5.7.5 is about what goes wrong when code changes the definition instead.

            **When to read it.** In Unity, every link is in place before Awake (lesson 5.5.6), so read the definition in Awake. On your phone, the set-up lines link after AddComponent has run Awake, so a script they make reads its definition in Start. A copy made with Instantiate gets its links before its Awake, on your phone as in Unity, which is why these wolves can use Awake.

            **Assets outlive scenes.** A definition isn't in any scene, so loading another scene doesn't destroy it, and scripts in every scene can link the same one. A definition can link other assets too: a monster's loot can be an item definition.

            **The rules:**

            1. A script reaches an asset through a reference field; in Unity, drag the asset from the Project window onto it.
            2. Every field linked to an asset points at the same object. Nothing is copied, not even by Instantiate.
            3. Read what's shared from the asset; keep what changes on the script.
            4. In Unity, read links in Awake. On your phone, read them in Start, unless the object is a copy made with Instantiate.
            5. Check the link with == null, and log what's missing.

            **Common mistakes:**

            - On your phone, reading a definition in Awake when the set-up lines link it. It's still null there, so the red error appears though the link is made.
            - Mixing up the names. In a script, `name` is its game object's, such as Wolf 1; the asset's is `Definition.name`, Grey Wolf.
            - Keeping a second copy of the numbers in the script's own serialized fields. Then there are two places to change, and they drift apart.
            - Forgetting to link the prefab. Every copy logs the red error from its Awake.
            """,
        UnderTheHood = """
            **How a link is saved.** In a scene or prefab file, a field linked to an asset is saved as the asset's ID, from its meta file, not as its name. Rename the asset or move it to another folder in the Project window, and every link still finds it.

            **Loaded when needed.** Unity's documentation says a ScriptableObject in a reference field is loaded automatically, so a script can simply use the field. When a scene loads, Unity loads every asset its game objects link to, and a definition linked from fifty wolves is loaded once. A built game includes the assets its scenes link to, so a definition nothing links to is left out of it.

            **On your phone.** `greyWolf` is a variable holding a reference (lesson 2.5.1). Each set-up line that links it hands that same reference to another field, and Instantiate's copies get it too. That's why == says True: there's only ever one object.
            """,
        Examples =
        [
            new WorkedExample(
                "Two wolves, one definition",
                """
                using Sharpen.Engine;

                MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                wolfPrefab.Definition = greyWolf;
                Den den = new GameObject("Wolf Den").AddComponent<Den>();
                den.WolfPrefab = wolfPrefab;
                Application.Run();

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;

                    public int Health { get; private set; }

                    void Awake()
                    {
                        if (Definition == null)
                        {
                            Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                            return;
                        }

                        Health = Definition.MaxHealth;
                    }
                }

                public class Den : MonoBehaviour
                {
                    public Monster? WolfPrefab;

                    void Start()
                    {
                        if (WolfPrefab == null)
                        {
                            Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                            return;
                        }

                        Monster first = Instantiate(WolfPrefab, transform);
                        Monster second = Instantiate(WolfPrefab, transform);
                        Debug.Log($"Two wolves leave the {name}: {first.Health} and {second.Health} health.");
                        Debug.Log($"Same definition? {first.Definition == second.Definition}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Two wolves leave the Wolf Den: 60 and 60 health.
                Same definition? True
                ```

                The prefab's Monster is linked to the Grey Wolf asset, and each copy keeps that link, so both wolves read the same definition. Each copy's Awake runs during Instantiate, with the link already there, and fills in its own Health. The prefab's own Awake never runs: it isn't in the scene.

                **Try this:** take out `wolfPrefab.Definition = greyWolf;`. Each copy logs the red error from its Awake, both wolves have 0 health, and `Same definition? True` still prints: two nulls count as equal.
                """),
            new WorkedExample(
                "Loot as an asset",
                """
                using Sharpen.Engine;

                ItemDefinition pelt = ItemDefinition.MakeAsset("Wolf Pelt", 3);
                MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60, pelt);
                Monster greyback = new GameObject("Old Greyback").AddComponent<Monster>();
                greyback.Definition = greyWolf;
                Application.Run();

                public class ItemDefinition : ScriptableObject
                {
                    [SerializeField] private int _price = 1;

                    public int Price => _price;

                    public static ItemDefinition MakeAsset(string assetName, int price)
                    {
                        ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
                        definition.name = assetName;
                        definition._price = price;
                        return definition;
                    }
                }

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;
                    [SerializeField] private ItemDefinition? _loot;

                    public int MaxHealth => _maxHealth;
                    public ItemDefinition? Loot => _loot;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth, ItemDefinition? loot)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        definition._loot = loot;
                        return definition;
                    }
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;

                    void Start()
                    {
                        if (Definition == null)
                        {
                            Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} is a {Definition.name}: {Definition.MaxHealth} health.");
                        ItemDefinition? loot = Definition.Loot;
                        if (loot != null)
                        {
                            Debug.Log($"Beaten, it drops a {loot.name}, worth {loot.Price} gold.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Old Greyback is a Grey Wolf: 60 health.
                Beaten, it drops a Wolf Pelt, worth 3 gold.
                ```

                A definition can hold a reference field too: the Grey Wolf links the Wolf Pelt, as you'd drag one asset onto another's box in the Inspector. Old Greyback is made by the set-up lines, so his script reads its link in Start. His name is his game object's; Grey Wolf and Wolf Pelt are the assets'.

                **Try this:** make the wolf with `null` for its loot. The second line disappears: the loot field is empty, and the script checks before using it.
                """),
            new WorkedExample(
                "Each wolf its own health",
                """
                using Sharpen.Engine;

                MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                wolfPrefab.Definition = greyWolf;
                Den den = new GameObject("Wolf Den").AddComponent<Den>();
                den.WolfPrefab = wolfPrefab;
                Application.Run();

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;

                    public int Health { get; private set; }
                    public int MaxHealth => Definition == null ? 0 : Definition.MaxHealth;

                    void Awake()
                    {
                        Health = MaxHealth;
                    }

                    public void TakeHit(int damage)
                    {
                        Health = Math.Max(0, Health - damage);
                    }
                }

                public class Den : MonoBehaviour
                {
                    public Monster? WolfPrefab;

                    void Start()
                    {
                        if (WolfPrefab == null)
                        {
                            Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                            return;
                        }

                        List<Monster> pack = [];
                        for (int i = 1; i <= 3; i++)
                        {
                            Monster wolf = Instantiate(WolfPrefab, transform);
                            wolf.name = $"Wolf {i}";
                            pack.Add(wolf);
                        }

                        pack[1].TakeHit(25);
                        foreach (Monster wolf in pack)
                        {
                            Debug.Log($"{wolf.name}: {wolf.Health} of {wolf.MaxHealth}");
                        }

                        MonsterDefinition? shared = pack[0].Definition;
                        if (shared != null)
                        {
                            Debug.Log($"The {shared.name} definition still says {shared.MaxHealth}.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Wolf 1: 60 of 60
                Wolf 2: 35 of 60
                Wolf 3: 60 of 60
                The Grey Wolf definition still says 60.
                ```

                Three wolves share one definition, and each has a Health of its own. The arrow hits Wolf 2, so only Wolf 2's Health drops. Monster's MaxHealth is a computed property that reads the definition every time, so it can never disagree with it.

                **Try this:** hit Wolf 3 for 70 as well. Its Health stops at 0, thanks to Math.Max, and the definition still says 60.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                MonsterDefinition rat = MonsterDefinition.MakeAsset("Cellar Rat", 40);
                Monster ratPrefab = GameObject.CreatePrefab("Rat").AddComponent<Monster>();
                ratPrefab.Definition = rat;
                Monster a = Object.Instantiate(ratPrefab);
                Monster b = Object.Instantiate(ratPrefab);
                Debug.Log(a == b);
                Debug.Log(a.Definition == b.Definition);

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;
                }
                """,
                "What does this print?",
                ["False, then True", "True, then True", "False, then False", "True, then False"],
                0,
                "Instantiate makes two different rats, so a == b is False. Each copy's link still points at the one Cellar Rat asset, so their definitions are the same object."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                MonsterDefinition bear = MonsterDefinition.MakeAsset("Cave Bear", 110);
                Monster bearPrefab = GameObject.CreatePrefab("Bear").AddComponent<Monster>();
                bearPrefab.Definition = bear;
                Monster first = Object.Instantiate(bearPrefab);
                first.TakeHit(30);
                Monster second = Object.Instantiate(bearPrefab);
                Debug.Log($"{first.Health}, {second.Health}, {bear.MaxHealth}");

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;

                    public int Health { get; private set; }

                    void Awake()
                    {
                        Health = Definition == null ? 0 : Definition.MaxHealth;
                    }

                    public void TakeHit(int damage)
                    {
                        Health -= damage;
                    }
                }
                """,
                "What does this print?",
                ["80, 110, 110", "80, 80, 80", "80, 80, 110", "110, 110, 110"],
                0,
                "The hit lowers the first bear's own Health. The second bear starts from the definition, which nothing changed."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                MonsterDefinition troll = MonsterDefinition.MakeAsset("River Troll", 100);
                Monster gnasher = new GameObject("Old Gnasher").AddComponent<Monster>();
                gnasher.Definition = troll;
                Application.Run();

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;

                    public int Health { get; private set; }

                    void Awake()
                    {
                        if (Definition == null)
                        {
                            Debug.LogError($"{name} has no definition yet.");
                            return;
                        }

                        Health = Definition.MaxHealth;
                    }

                    void Start()
                    {
                        Debug.Log($"{name}: {Health} health");
                    }
                }
                """,
                "On your phone, what does this print?",
                ["Old Gnasher has no definition yet., then Old Gnasher: 0 health", "Old Gnasher: 100 health", "Old Gnasher has no definition yet., then Old Gnasher: 100 health", "Old Gnasher: 0 health"],
                0,
                "AddComponent runs Awake before the next set-up line links the troll. In Unity, the Inspector's link would be there before Awake, and it would say 100."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.7.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Link the rats",
                Prompt = """
                    The Old Cellar copies its rat prefab, but every rat comes out with 0 health and a red error: the prefab's Monster was never linked to the Cellar Rat definition. Add the one set-up line that links it, standing for the drag in the Inspector, so it logs:

                    ```text
                    Cellar Rat 1 creeps out: 40 health.
                    Cellar Rat 2 creeps out: 40 health.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40);
                    Monster ratPrefab = GameObject.CreatePrefab("Cellar Rat").AddComponent<Monster>();
                    Cellar cellar = new GameObject("Old Cellar").AddComponent<Cellar>();
                    cellar.RatPrefab = ratPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public int Health { get; private set; }

                        void Awake()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            Health = Definition.MaxHealth;
                        }
                    }

                    public class Cellar : MonoBehaviour
                    {
                        public Monster? RatPrefab;

                        void Start()
                        {
                            if (RatPrefab == null)
                            {
                                Debug.LogError($"{name} has no rat prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= 2; i++)
                            {
                                Monster rat = Instantiate(RatPrefab, transform);
                                rat.name = $"{RatPrefab.name} {i}";
                                Debug.Log($"{rat.name} creeps out: {rat.Health} health.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Cellar Rat 1 creeps out: 40 health.\nCellar Rat 2 creeps out: 40 health.",
                MustContain = ["ratPrefab.Definition = cellarRat;"],
                Hint = "The prefab is `ratPrefab`, and its reference field is Definition. Link it before Application.Run, so the copies inherit the link.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40);
                    Monster ratPrefab = GameObject.CreatePrefab("Cellar Rat").AddComponent<Monster>();
                    ratPrefab.Definition = cellarRat;
                    Cellar cellar = new GameObject("Old Cellar").AddComponent<Cellar>();
                    cellar.RatPrefab = ratPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public int Health { get; private set; }

                        void Awake()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            Health = Definition.MaxHealth;
                        }
                    }

                    public class Cellar : MonoBehaviour
                    {
                        public Monster? RatPrefab;

                        void Start()
                        {
                            if (RatPrefab == null)
                            {
                                Debug.LogError($"{name} has no rat prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= 2; i++)
                            {
                                Monster rat = Instantiate(RatPrefab, transform);
                                rat.name = $"{RatPrefab.name} {i}";
                                Debug.Log($"{rat.name} creeps out: {rat.Health} health.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Old Gnasher",
                Prompt = """
                    Write a definition class `MonsterDefinition` with private serialized `_maxHealth` (40) and `_hit` (6), read-only `MaxHealth` and `Hit`, and a static `MakeAsset(string assetName, int maxHealth, int hit)`. Make a `River Troll` with 100 health that hits for 13.

                    A game object called `Old Gnasher` holds a `Monster` script with a public reference field `Definition` for a MonsterDefinition, which the set-up lines link to the troll. The set-up lines link it, so Monster reads it in Start: it logs an error and returns if nothing's linked, and otherwise logs its own name and the asset's:

                    ```text
                    Old Gnasher is a River Troll: 100 health, hits for 13.
                    ```
                    """,
                ExpectedOutput = "Old Gnasher is a River Troll: 100 health, hits for 13.",
                MustContain = ["public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)", "public MonsterDefinition? Definition;", ".Definition = ", "void Start()", "Definition == null", "{name} is a {Definition.name}"],
                MustNotContain = ["100 health", "hits for 13", "void Awake()"],
                Hint = "`{name}` is the game object, Old Gnasher; `{Definition.name}` is the asset, River Troll.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition troll = MonsterDefinition.MakeAsset("River Troll", 100, 13);
                    Monster gnasher = new GameObject("Old Gnasher").AddComponent<Monster>();
                    gnasher.Definition = troll;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        void Start()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is a {Definition.name}: {Definition.MaxHealth} health, hits for {Definition.Hit}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Three from the den",
                Prompt = """
                    Write a program with a `MonsterDefinition` (private serialized `_maxHealth` starting at 40, read-only `MaxHealth`, static `MakeAsset(string assetName, int maxHealth)`) and a `Grey Wolf` asset with 60 health. A prefab called `Wolf` holds a `Monster` script with a public reference field `Definition`, linked to the Grey Wolf, and a property `Health` with a private set, which Awake fills from the definition (logging an error and returning if there's none).

                    A game object called `Wolf Den` holds a `Den` script with a public reference field `WolfPrefab`, linked to the prefab, and a private serialized `_count` of 3. Its Start logs an error and returns if nothing's linked; otherwise it copies the prefab `_count` times, under itself, names each copy `Wolf 1`, `Wolf 2` and so on, logs it, and keeps it in a list. Then it logs whether the first and last share a definition:

                    ```text
                    Wolf 1 leaves the Wolf Den: 60 health.
                    Wolf 2 leaves the Wolf Den: 60 health.
                    Wolf 3 leaves the Wolf Den: 60 health.
                    Wolf 1 and Wolf 3 share a definition: True
                    ```
                    """,
                ExpectedOutput = "Wolf 1 leaves the Wolf Den: 60 health.\nWolf 2 leaves the Wolf Den: 60 health.\nWolf 3 leaves the Wolf Den: 60 health.\nWolf 1 and Wolf 3 share a definition: True",
                MustContain = ["GameObject.CreatePrefab(\"Wolf\")", "public MonsterDefinition? Definition;", "void Awake()", "Health = Definition.MaxHealth;", "[SerializeField] private int _count = 3;", "Instantiate(WolfPrefab, transform)", ".Definition == "],
                MustNotContain = ["60 health", ": True"],
                Hint = "In Den's Start, `List<Monster> pack = [];`, then a for loop from 1 to `_count`. After it, `pack[0]` and `pack[^1]` are the first and last.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                    Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                    wolfPrefab.Definition = greyWolf;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public int Health { get; private set; }

                        void Awake()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            Health = Definition.MaxHealth;
                        }
                    }

                    public class Den : MonoBehaviour
                    {
                        public Monster? WolfPrefab;
                        [SerializeField] private int _count = 3;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            List<Monster> pack = [];
                            for (int i = 1; i <= _count; i++)
                            {
                                Monster wolf = Instantiate(WolfPrefab, transform);
                                wolf.name = $"Wolf {i}";
                                Debug.Log($"{wolf.name} leaves the {name}: {wolf.Health} health.");
                                pack.Add(wolf);
                            }

                            bool shared = pack[0].Definition == pack[^1].Definition;
                            Debug.Log($"{pack[0].name} and {pack[^1].name} share a definition: {shared}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the stone warden",
                Prompt = """
                    Without looking back, write a `MonsterDefinition` with a private serialized max health (starting at 40), a read-only `MaxHealth` and a static `MakeAsset` taking the asset's name and its max health, and make a `Barrow Golem` with 110 health. A game object called `Stone Warden` holds a `Monster` script with a public reference field `Definition`, linked by the set-up lines, which it reads in Start, logging an error and returning if there's none:

                    ```text
                    Stone Warden is a Barrow Golem: 110 health.
                    ```
                    """,
                ExpectedOutput = "Stone Warden is a Barrow Golem: 110 health.",
                MustContain = [": ScriptableObject", "public static MonsterDefinition MakeAsset(", "public MonsterDefinition? Definition;", "void Start()", "Definition == null", "{Definition.name}", "{Definition.MaxHealth}"],
                MustNotContain = ["110 health", "is a Barrow Golem"],
                Hint = "Three parts: the definition class with its MakeAsset, the Monster script with its reference field and Start, and four set-up lines ending with Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition golem = MonsterDefinition.MakeAsset("Barrow Golem", 110);
                    Monster warden = new GameObject("Stone Warden").AddComponent<Monster>();
                    warden.Definition = golem;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        void Start()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is a {Definition.name}: {Definition.MaxHealth} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "What each one drops",
                Prompt = """
                    Write an `ItemDefinition` (private serialized `_price` starting at 1, read-only `Price`, static `MakeAsset(string assetName, int price)`) and a `MonsterDefinition` that links its loot: a private serialized `ItemDefinition? _loot`, a read-only `Loot`, and a static `MakeAsset(string assetName, ItemDefinition? loot)`.

                    Make a `Grave Dust` worth 5 and a `Wolf Pelt` worth 3, then a `Barrow Wight` dropping the dust, a `Cellar Rat` dropping nothing (`null`), and a `Grey Wolf` dropping the pelt. A game object called `Bestiary` holds a `Bestiary` script with a public array `Entries` of MonsterDefinition, filled with the three monsters in that order. Its Start logs what each drops:

                    ```text
                    Barrow Wight drops Grave Dust, worth 5 gold.
                    Cellar Rat drops nothing.
                    Grey Wolf drops Wolf Pelt, worth 3 gold.
                    ```
                    """,
                ExpectedOutput = "Barrow Wight drops Grave Dust, worth 5 gold.\nCellar Rat drops nothing.\nGrey Wolf drops Wolf Pelt, worth 3 gold.",
                MustContain = ["[SerializeField] private ItemDefinition? _loot;", "public ItemDefinition? Loot => _loot;", "public static MonsterDefinition MakeAsset(string assetName, ItemDefinition? loot)", "public MonsterDefinition[] Entries", "ItemDefinition.MakeAsset(\"Grave Dust\", 5)"],
                MustNotContain = ["worth 5", "Cellar Rat drops"],
                Hint = "In the loop, keep `ItemDefinition? loot = entry.Loot;`, then an if: null drops nothing; otherwise log the loot's name and Price.",
                Solution = """
                    using Sharpen.Engine;

                    ItemDefinition dust = ItemDefinition.MakeAsset("Grave Dust", 5);
                    ItemDefinition pelt = ItemDefinition.MakeAsset("Wolf Pelt", 3);
                    Bestiary bestiary = new GameObject("Bestiary").AddComponent<Bestiary>();
                    bestiary.Entries =
                    [
                        MonsterDefinition.MakeAsset("Barrow Wight", dust),
                        MonsterDefinition.MakeAsset("Cellar Rat", null),
                        MonsterDefinition.MakeAsset("Grey Wolf", pelt),
                    ];
                    Application.Run();

                    public class ItemDefinition : ScriptableObject
                    {
                        [SerializeField] private int _price = 1;

                        public int Price => _price;

                        public static ItemDefinition MakeAsset(string assetName, int price)
                        {
                            ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
                            definition.name = assetName;
                            definition._price = price;
                            return definition;
                        }
                    }

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private ItemDefinition? _loot;

                        public ItemDefinition? Loot => _loot;

                        public static MonsterDefinition MakeAsset(string assetName, ItemDefinition? loot)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._loot = loot;
                            return definition;
                        }
                    }

                    public class Bestiary : MonoBehaviour
                    {
                        public MonsterDefinition[] Entries = [];

                        void Start()
                        {
                            foreach (MonsterDefinition entry in Entries)
                            {
                                ItemDefinition? loot = entry.Loot;
                                if (loot == null)
                                {
                                    Debug.Log($"{entry.name} drops nothing.");
                                }
                                else
                                {
                                    Debug.Log($"{entry.name} drops {loot.name}, worth {loot.Price} gold.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One bear in the trap",
                Prompt = """
                    Write a `MonsterDefinition` (private serialized `_maxHealth` at 40, read-only `MaxHealth`, static `MakeAsset(string assetName, int maxHealth)`) and a `Cave Bear` with 110 health. A prefab called `Bear` holds a `Monster` script with a public reference field `Definition`, linked to the Cave Bear, a `Health` property with a private set filled in Awake, a computed `MaxHealth` that reads the definition (0 if there's none), and `public void TakeHit(int damage)`, which lowers Health but never below 0.

                    A game object called `Bear Trap` holds a `Trap` script with a public reference field `BearPrefab`. Its Start copies the prefab twice, naming the copies `Bear 1` and `Bear 2`, hits Bear 1 for 30, and logs:

                    ```text
                    Bear 1 steps in the trap: 80 of 110 left.
                    Bear 2 is unhurt: 110 of 110.
                    The Cave Bear definition still says 110.
                    ```
                    """,
                ExpectedOutput = "Bear 1 steps in the trap: 80 of 110 left.\nBear 2 is unhurt: 110 of 110.\nThe Cave Bear definition still says 110.",
                MustContain = ["public void TakeHit(int damage)", "Math.Max(0, ", "public int MaxHealth => Definition == null ? 0 : Definition.MaxHealth;", "Instantiate(BearPrefab", ".TakeHit(30)"],
                MustNotContain = ["80 of", "says 110"],
                Hint = "Monster's Awake can be one line, `Health = MaxHealth;`. For the last line, keep `MonsterDefinition? shared = first.Definition;` and check it isn't null.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition caveBear = MonsterDefinition.MakeAsset("Cave Bear", 110);
                    Monster bearPrefab = GameObject.CreatePrefab("Bear").AddComponent<Monster>();
                    bearPrefab.Definition = caveBear;
                    Trap trap = new GameObject("Bear Trap").AddComponent<Trap>();
                    trap.BearPrefab = bearPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public int Health { get; private set; }
                        public int MaxHealth => Definition == null ? 0 : Definition.MaxHealth;

                        void Awake()
                        {
                            Health = MaxHealth;
                        }

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class Trap : MonoBehaviour
                    {
                        public Monster? BearPrefab;

                        void Start()
                        {
                            if (BearPrefab == null)
                            {
                                Debug.LogError($"{name} has no bear prefab. Link one in the Inspector.");
                                return;
                            }

                            Monster first = Instantiate(BearPrefab, transform);
                            first.name = "Bear 1";
                            Monster second = Instantiate(BearPrefab, transform);
                            second.name = "Bear 2";
                            first.TakeHit(30);
                            Debug.Log($"{first.name} steps in the trap: {first.Health} of {first.MaxHealth} left.");
                            Debug.Log($"{second.name} is unhurt: {second.Health} of {second.MaxHealth}.");
                            MonsterDefinition? shared = first.Definition;
                            if (shared != null)
                            {
                                Debug.Log($"The {shared.name} definition still says {shared.MaxHealth}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Numbers out of the script",
                Prompt = """
                    Here the wolf's numbers live on its script, in the prefab, so every prefab of a wolf would need them typed in again. Move them into a definition asset: write a `MonsterDefinition` with a private serialized `_maxHealth` (starting at 40), a read-only `MaxHealth` and a static `MakeAsset(string assetName, int maxHealth)`, make a `Grey Wolf` with 60, and replace Monster's `MaxHealth` field with a public reference field `Definition`, linked to it, which Awake reads (logging an error and returning if there's none). It still logs:

                    ```text
                    Wolf 1 leaves the Wolf Den: 60 health.
                    Wolf 2 leaves the Wolf Den: 60 health.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                    wolfPrefab.MaxHealth = 60;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Monster : MonoBehaviour
                    {
                        public int MaxHealth = 30;

                        public int Health { get; private set; }

                        void Awake()
                        {
                            Health = MaxHealth;
                        }
                    }

                    public class Den : MonoBehaviour
                    {
                        public Monster? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= 2; i++)
                            {
                                Monster wolf = Instantiate(WolfPrefab, transform);
                                wolf.name = $"Wolf {i}";
                                Debug.Log($"{wolf.name} leaves the {name}: {wolf.Health} health.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Wolf 1 leaves the Wolf Den: 60 health.\nWolf 2 leaves the Wolf Den: 60 health.",
                MustContain = ["public class MonsterDefinition : ScriptableObject", "MonsterDefinition.MakeAsset(\"Grey Wolf\", 60)", "public MonsterDefinition? Definition;", "wolfPrefab.Definition = ", "Health = Definition.MaxHealth;"],
                MustNotContain = ["public int MaxHealth = ", "wolfPrefab.MaxHealth"],
                Hint = "The prefab no longer holds a number: it holds a link. The 60 moves into the Grey Wolf asset, made with MakeAsset.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                    Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                    wolfPrefab.Definition = greyWolf;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public int Health { get; private set; }

                        void Awake()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            Health = Definition.MaxHealth;
                        }
                    }

                    public class Den : MonoBehaviour
                    {
                        public Monster? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= 2; i++)
                            {
                                Monster wolf = Instantiate(WolfPrefab, transform);
                                wolf.name = $"Wolf {i}";
                                Debug.Log($"{wolf.name} leaves the {name}: {wolf.Health} health.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A wave from one prefab",
                Prompt = """
                    One prefab can serve every monster, if each copy is told which definition it is. Write a `MonsterDefinition` (private serialized `_maxHealth` at 40, read-only `MaxHealth`, static `MakeAsset(string assetName, int maxHealth)`) and make a `Cellar Rat` (40) and a `Giant Rat` (90).

                    A prefab called `Monster` holds a `Monster` script, linked to no definition. It has a property `public MonsterDefinition? Definition { get; private set; }`, a `Health` property with a private set, and `public void Init(MonsterDefinition definition)`, which sets both. A game object called `Rat Nest` holds a `Nest` script with public reference fields `MonsterPrefab` and an array `Wave` of MonsterDefinition, filled with the Cellar Rat, the Cellar Rat again and the Giant Rat. Its Start copies the prefab once for each entry, under itself, calls Init, names the copy after its definition and its place in the wave, logs it, and ends with the wave's total health:

                    ```text
                    Cellar Rat 1 creeps out: 40 health.
                    Cellar Rat 2 creeps out: 40 health.
                    Giant Rat 3 creeps out: 90 health.
                    The wave has 170 health in all.
                    ```
                    """,
                ExpectedOutput = "Cellar Rat 1 creeps out: 40 health.\nCellar Rat 2 creeps out: 40 health.\nGiant Rat 3 creeps out: 90 health.\nThe wave has 170 health in all.",
                MustContain = ["public MonsterDefinition? Definition { get; private set; }", "public void Init(MonsterDefinition definition)", "public MonsterDefinition[] Wave", ".Init(", "Instantiate(MonsterPrefab, transform)"],
                MustNotContain = ["170", "90 health"],
                Hint = "Init sets `Definition = definition;` and `Health = definition.MaxHealth;`. Keep a counter for the place in the wave and a running total of Health.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90);
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();
                    Nest nest = new GameObject("Rat Nest").AddComponent<Nest>();
                    nest.MonsterPrefab = monsterPrefab;
                    nest.Wave = [cellarRat, cellarRat, giantRat];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition { get; private set; }
                        public int Health { get; private set; }

                        public void Init(MonsterDefinition definition)
                        {
                            Definition = definition;
                            Health = definition.MaxHealth;
                        }
                    }

                    public class Nest : MonoBehaviour
                    {
                        public Monster? MonsterPrefab;
                        public MonsterDefinition[] Wave = [];

                        void Start()
                        {
                            if (MonsterPrefab == null)
                            {
                                Debug.LogError($"{name} has no monster prefab. Link one in the Inspector.");
                                return;
                            }

                            int place = 0;
                            int total = 0;
                            foreach (MonsterDefinition definition in Wave)
                            {
                                place++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} {place}";
                                Debug.Log($"{monster.name} creeps out: {monster.Health} health.");
                                total += monster.Health;
                            }

                            Debug.Log($"The wave has {total} health in all.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.7.4.pc1",
                Title = "A lair of wolves sharing one asset",
                Steps = """
                    1. Open Practice. Make two MonoBehaviour Scripts, Monster and Lair, with the code below, and save them. In Unity the links are private serialized fields, read in Awake, where they're ready.
                    2. Choose GameObject > Create Empty, name it Pinewood Wolf, and add the Monster script. Drag the Grey Wolf asset from Assets/Data/Monsters onto its Definition box.
                    3. Drag Pinewood Wolf into the Prefabs folder to make it a prefab, then delete it from the Hierarchy: the lair makes its own copies.
                    4. Choose GameObject > Create Empty, name it Wolf Lair, and add the Lair script. Drag the Pinewood Wolf prefab onto its Wolf Prefab box.
                    5. Save the scene, press Play, and read the Console window. Leave the game playing for the next task.

                    ```
                    using UnityEngine;

                    public class Monster : MonoBehaviour
                    {
                        [SerializeField] private MonsterDefinition _definition;

                        public MonsterDefinition Definition => _definition;
                        public int Health { get; private set; }

                        void Awake()
                        {
                            if (_definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            Health = _definition.MaxHealth;
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    public class Lair : MonoBehaviour
                    {
                        [SerializeField] private Monster _wolfPrefab;
                        [SerializeField] private int _count = 3;

                        void Start()
                        {
                            if (_wolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            List<Monster> pack = new List<Monster>();
                            for (int i = 1; i <= _count; i++)
                            {
                                Monster wolf = Instantiate(_wolfPrefab, transform);
                                wolf.name = $"Wolf {i}";
                                Debug.Log($"{wolf.name} leaves the {name}: {wolf.Health} health.");
                                pack.Add(wolf);
                            }

                            bool shared = pack[0].Definition == pack[pack.Count - 1].Definition;
                            Debug.Log($"{pack[0].name} and {pack[pack.Count - 1].name} share a definition: {shared}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `Wolf 1 leaves the Wolf Lair: 60 health.`, the same for Wolf 2 and Wolf 3, and `Wolf 1 and Wolf 3 share a definition: True`, among your earlier Practice lines. While it plays, the Hierarchy shows Wolf Lair with Wolf 1, Wolf 2 and Wolf 3 under it.
                    """,
                Troubleshooting = """
                    - Red `has no definition` errors, and 0 health: the prefab's Definition box is empty. Open the Pinewood Wolf prefab, drag Grey Wolf onto it, and go back.
                    - The wolves have 40 health: the Grey Wolf asset's Max Health is still 40. Click it in Assets/Data/Monsters and set 60.
                    - `The type or namespace name 'List<>' could not be found`: Lair is missing `using System.Collections.Generic;`. Unity scripts have no implicit usings.
                    """,
            },
            new PcTask
            {
                Id = "5.7.4.pc2",
                Title = "Follow a link to its asset",
                Steps = """
                    1. While the game from the last task plays, click Wolf 2 under Wolf Lair in the Hierarchy.
                    2. In its Monster component, click once on the Definition box, and watch the Project window.
                    3. Click Wolf 3 and do the same. Then stop playing.
                    """,
                Expected = """
                    Each time, the Project window highlights the same asset, Grey Wolf in Assets/Data/Monsters: three copies, one definition. When you stop, the copies disappear from the Hierarchy, as everything made while playing does, but the Grey Wolf asset is still there.
                    """,
                Troubleshooting = """
                    - Nothing is highlighted: you double-clicked, which opens the asset in the Inspector instead. Click once.
                    - There's no Wolf 2: the game isn't playing, or the lair logged a red error. Press Play and check the Console window.
                    - The Definition box shows a different asset: the prefab was linked to it. Open the prefab and drag Grey Wolf in.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.7.4.d1",
                Prompt = """
                    The set-up lines link the troll, yet this logs the red `Old Gnasher has no definition. Link one in the Inspector.`, then `Old Gnasher: 0 health`. On your phone, fix it so it logs:

                    ```text
                    Old Gnasher: 100 health
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    MonsterDefinition troll = MonsterDefinition.MakeAsset("River Troll", 100);
                    Monster gnasher = new GameObject("Old Gnasher").AddComponent<Monster>();
                    gnasher.Definition = troll;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        private int _health;

                        void Awake()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            _health = Definition.MaxHealth;
                        }

                        void Start()
                        {
                            Debug.Log($"{name}: {_health} health");
                        }
                    }
                    """,
                ExpectedOutput = "Old Gnasher: 100 health",
                Hint = "AddComponent runs Awake before the next set-up line links the troll. Which message runs after the set-up lines are done?",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition troll = MonsterDefinition.MakeAsset("River Troll", 100);
                    Monster gnasher = new GameObject("Old Gnasher").AddComponent<Monster>();
                    gnasher.Definition = troll;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        private int _health;

                        void Start()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            _health = Definition.MaxHealth;
                            Debug.Log($"{name}: {_health} health");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.7.4.d2",
                Prompt = """
                    Each line should say which kind of monster the wolf is, but this logs `Wolf 1 is a Wolf 1.` and `Wolf 2 is a Wolf 2.`. Fix it so it logs:

                    ```text
                    Wolf 1 is a Grey Wolf.
                    Wolf 2 is a Grey Wolf.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                    Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                    wolfPrefab.Definition = greyWolf;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public string Kind => Definition == null ? "nothing" : name;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Monster? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= 2; i++)
                            {
                                Monster wolf = Instantiate(WolfPrefab, transform);
                                wolf.name = $"Wolf {i}";
                                Debug.Log($"{wolf.name} is a {wolf.Kind}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Wolf 1 is a Grey Wolf.\nWolf 2 is a Grey Wolf.",
                Hint = "Inside Monster, `name` is the wolf's own game object's name. Whose name is Grey Wolf?",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                    Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                    wolfPrefab.Definition = greyWolf;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public string Kind => Definition == null ? "nothing" : Definition.name;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Monster? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= 2; i++)
                            {
                                Monster wolf = Instantiate(WolfPrefab, transform);
                                wolf.name = $"Wolf {i}";
                                Debug.Log($"{wolf.name} is a {wolf.Kind}.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Fifty wolves are linked to the Grey Wolf definition. How many copies of its numbers are in memory?",
                null,
                ["One: every link points at the same asset", "Fifty: each wolf copies them when it's made", "Fifty-one: one per wolf, plus the asset", "None until a wolf reads them"],
                0,
                "A reference field holds a reference. Linking an asset never copies it, and neither does Instantiate."),
            new QuizQuestion(
                "In Unity, where should a Monster script read its linked definition to set up its health?",
                null,
                ["In Awake: Inspector links are in place before it", "Only in Update", "Only in OnDestroy", "In the class's constructor"],
                0,
                "Every serialized field, links included, is filled in before Awake. On your phone, set-up lines link after Awake, so scripts they make use Start."),
            new QuizQuestion(
                "A wolf takes 25 damage. What should change?",
                null,
                ["That wolf's own Health, on its script", "The Grey Wolf definition's max health", "Every wolf's Health", "The prefab's Health"],
                0,
                "The definition is shared, so it holds only what every wolf has in common. What happens to one wolf belongs to that wolf."),
            new QuizQuestion(
                "Inside a Monster script, what's the difference between name and Definition.name?",
                null,
                ["name is the monster's game object's name; Definition.name is the linked asset's", "There's none: both are the asset's name", "name is the script's class name", "Definition.name is the file name of the script"],
                0,
                "A script's name is its game object's, such as Wolf 2. The definition is a separate object, with its own name, such as Grey Wolf."),
            new QuizQuestion(
                "You load a new scene. What happens to the Grey Wolf definition?",
                null,
                ["Nothing: it's an asset, not in any scene, so scripts in the new scene can link it too", "It's destroyed with the old scene", "It's copied into the new scene", "It has to be made again with CreateInstance"],
                0,
                "Loading a scene removes the old scene's game objects. Assets aren't in scenes."),
        ],
        RecapCards =
        [
            new RecapCard("5.7.4.c1", "How does a script use a definition asset?", "Through a reference field linked to it: in Unity, by dragging the asset from the Project window onto the field's box."),
            new RecapCard("5.7.4.c2", "Do wolves linked to the Grey Wolf asset each get a copy of it?", "No. Every link points at the same object, and Instantiate copies the link, not the asset."),
            new RecapCard("5.7.4.c3", "Where does a monster's current health belong?", "On its own script, copied from the definition when it starts. The definition holds only what every monster of that kind shares."),
            new RecapCard("5.7.4.c4", "When can a script read a linked asset?", "In Unity, from Awake. On your phone, set-up lines link after Awake, so read it in Start, except in copies made with Instantiate."),
        ],
    };

    private static LessonContent ChangingAssetsWhilePlaying() => new()
    {
        LessonId = "5.7.5",
        Concept = """
            Lesson 5.1.5 showed that **Play mode** undoes your changes to the scene when you stop. It doesn't undo changes to assets. In the Editor, an asset is the same object while you edit and while you play, so a script that changes an asset while the game plays changes the asset itself.

            That has two effects, and both are bugs waiting to happen:

            - Everything that uses the asset sees the change at once. One wolf's wound, written into the Grey Wolf definition, is every wolf's wound.
            - The change outlives the play. Stop, and the asset still holds it; press Play again, and the game starts from the changed value. A built game behaves differently again: there, a change lasts only while the game runs, and the next time it starts, the asset is as it was built. So the same bug looks different in the Editor and in the finished game.

            **Why it matters.** Picture testing a fight: you play, the wolves bite and get bitten, you stop. Next time, every wolf starts on 35 health, and you spend an evening hunting for a bug in your combat code that isn't there.

            Think of the recipe card from lesson 5.7.1. A cook who's short of eggs crosses out "two eggs" and writes "one". He hasn't changed his own bowl: he's changed the dish for every cook, today and every day after.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            MonsterDefinition greyWolf = ScriptableObject.CreateInstance<MonsterDefinition>();
            greyWolf.name = "Grey Wolf";
            greyWolf.Health = 60;
            Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
            wolfPrefab.Definition = greyWolf;
            Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
            ayla.WolfPrefab = wolfPrefab;
            Application.Run();

            public class MonsterDefinition : ScriptableObject
            {
                public int Health = 40;
            }

            public class Monster : MonoBehaviour
            {
                public MonsterDefinition? Definition;

                public void TakeHit(int damage)
                {
                    if (Definition == null)
                    {
                        return;
                    }

                    Definition.Health -= damage;
                    Debug.Log($"{name} takes {damage}: {Definition.Health} health left.");
                }
            }

            public class Hunter : MonoBehaviour
            {
                public Monster? WolfPrefab;

                void Start()
                {
                    if (WolfPrefab == null)
                    {
                        Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                        return;
                    }

                    Monster first = Instantiate(WolfPrefab);
                    first.name = "Wolf 1";
                    Monster second = Instantiate(WolfPrefab);
                    second.name = "Wolf 2";
                    first.TakeHit(25);
                    second.TakeHit(10);
                }
            }
            ```

            ```text
            Wolf 1 takes 25: 35 health left.
            Wolf 2 takes 10: 25 health left.
            ```

            **Piece by piece:**

            - The definition here is written the way it's tempting to write it at first: a public field, called Health.
            - TakeHit lowers `Definition.Health`. That's the asset's number, which both wolves share, not the wolf's own.
            - Wolf 2 has never been hit, yet its 10 damage leaves 25, not 50: Wolf 1's 25 came off the shared asset first.

            **Out of the trap.** Three habits, one for each way in.

            **Keep what changes on the script.** Copy the starting value from the asset, then change only your copy:

            ```
            private int _health;

            void Awake()
            {
                _health = Definition == null ? 0 : Definition.MaxHealth;
            }

            public void TakeHit(int damage)
            {
                _health = Math.Max(0, _health - damage);
            }
            ```

            **Make definitions read-only.** As lesson 5.7.3 did. Then `Definition.MaxHealth -= damage;` is **CS0200**, and the compiler catches the trap before you ever play.

            **Copy what must change.** If something needs a whole asset it can change, such as a wand whose charges run down, give it a copy of its own. Instantiate copies a ScriptableObject too: a new one in memory, with the same serialized values, named with (Clone), with its Awake and OnEnable run. It isn't an asset, and it's gone when the game stops. Change the copy as much as you like; the asset stays as it was.

            ```
            WandData aylasWand = Instantiate(sparkWand);
            aylasWand.Charges -= 1;
            ```

            **Changes you mean.** An asset you change in its Inspector while the game plays keeps that change too, and that's useful: tweak the Grey Wolf's hit in the middle of a fight, and keep the value that feels right, which you can't do with a game object in the scene. Unity's manual puts it this way: in the Editor you can save data to ScriptableObjects in Edit mode and in Play mode, but a built game can only read them. Whether a change also reaches the asset's file is another matter. Unity writes an asset that's marked as changed, as an Inspector edit marks it, when the project is saved; a change made only by a script isn't marked, so it stays in memory, and reaches the file only if something else marks the asset as changed. Either way, while Unity stays open, the next play starts from it.

            **The rules:**

            1. Play mode undoes changes to the scene, not to assets.
            2. Never change a definition from a script. Keep what changes on the script.
            3. Make definitions read-only, so the compiler catches a slip.
            4. When something needs a changeable asset of its own, give it a copy with Instantiate, and change only the copy.
            5. Change assets on purpose, in the Inspector, not by accident in code.

            **Common mistakes:**

            - Keeping current health, charges, stock or quest progress in a definition.
            - Trusting that stopping Play mode undid it.
            - Making a copy, then changing the original: `Instantiate(sparkWand);` and then `sparkWand.Charges -= 1;`.
            - When values start out wrong on your second play, looking for the bug in your code. Look at the assets first.
            """,
        UnderTheHood = """
            **What Play mode keeps.** When you press Play, Unity keeps a copy of the open scenes as they were, and puts them back when you stop: that's how changes to the scene are undone. Assets aren't part of that copy. A playing game uses the very same asset objects the Project window shows, so whatever happens to them while it plays is still there afterwards.

            **What a copy costs.** Each Instantiate of a ScriptableObject makes a new object in memory. One for each hero's wand costs nothing worth counting; one for every wolf, every time one spawns, adds up. Destroy a copy you've finished with, as you would a game object you made.

            **On your phone.** Every run starts afresh, because the set-up lines make the assets again each time. To see an asset outlive a play, a program can play twice: Application.Run returns when the game ends, so the set-up lines can build the scene again and call it a second time, as the second example does. The assets, made once, are still there for the second play, as they would be in the Editor.
            """,
        Examples =
        [
            new WorkedExample(
                "Every wolf wounded",
                """
                using Sharpen.Engine;

                MonsterDefinition greyWolf = ScriptableObject.CreateInstance<MonsterDefinition>();
                greyWolf.name = "Grey Wolf";
                greyWolf.Health = 60;
                Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                wolfPrefab.Definition = greyWolf;
                Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                ayla.WolfPrefab = wolfPrefab;
                Application.Run();

                public class MonsterDefinition : ScriptableObject
                {
                    public int Health = 40;
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;

                    public void TakeHit(int damage)
                    {
                        if (Definition == null)
                        {
                            return;
                        }

                        Definition.Health -= damage;
                        Debug.Log($"{name} takes {damage}: {Definition.Health} health left.");
                    }
                }

                public class Hunter : MonoBehaviour
                {
                    public Monster? WolfPrefab;

                    void Start()
                    {
                        if (WolfPrefab == null)
                        {
                            Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                            return;
                        }

                        Monster first = Instantiate(WolfPrefab);
                        first.name = "Wolf 1";
                        Monster second = Instantiate(WolfPrefab);
                        second.name = "Wolf 2";
                        first.TakeHit(25);
                        second.TakeHit(10);
                    }
                }
                """,
                """
                This prints:

                ```text
                Wolf 1 takes 25: 35 health left.
                Wolf 2 takes 10: 25 health left.
                ```

                The trap, in one frame. Both wolves link the same asset, and TakeHit lowers the asset's number, so the second wolf starts its fight already wounded. Nothing in this code looks wrong line by line; the mistake is where the health is kept.

                **Try this:** make a third wolf and hit it for 5. It reports 20 left: it's been wounded by fights it was never in.
                """),
            new WorkedExample(
                "Two presses of Play",
                """
                using Sharpen.Engine;

                MonsterDefinition greyWolf = ScriptableObject.CreateInstance<MonsterDefinition>();
                greyWolf.name = "Grey Wolf";
                greyWolf.Health = 60;

                BuildWoods(greyWolf);
                Application.Run();
                BuildWoods(greyWolf);
                Application.Run();

                void BuildWoods(MonsterDefinition definition)
                {
                    Monster wolf = new GameObject("Wolf").AddComponent<Monster>();
                    wolf.Definition = definition;
                }

                public class MonsterDefinition : ScriptableObject
                {
                    public int Health = 40;
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;

                    void Start()
                    {
                        if (Definition == null)
                        {
                            Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                            return;
                        }

                        Debug.Log($"Play: the {name} starts with {Definition.Health} health.");
                        Definition.Health -= 25;
                        Debug.Log($"Ayla's arrow hits it: {Definition.Health} left.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Play: the Wolf starts with 60 health.
                Ayla's arrow hits it: 35 left.
                Play: the Wolf starts with 35 health.
                Ayla's arrow hits it: 10 left.
                ```

                BuildWoods stands for the scene you saved in the Editor, which Unity loads afresh each time you press Play. Each Application.Run is one press of Play: the game ends after its first frame, as there's nothing left to run, and its wolf is destroyed. But the asset was made once, by the set-up lines, so, like an asset in the Editor, it's the same object in both plays, and the second play starts from what the first did to it.

                **Try this:** add a third BuildWoods and Application.Run. The third wolf starts with 10, and ends on -15.
                """),
            new WorkedExample(
                "Health on the wolf",
                """
                using Sharpen.Engine;

                MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                wolfPrefab.Definition = greyWolf;
                Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                ayla.WolfPrefab = wolfPrefab;
                Application.Run();

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;

                    private int _health;

                    void Awake()
                    {
                        _health = Definition == null ? 0 : Definition.MaxHealth;
                    }

                    public void TakeHit(int damage)
                    {
                        _health = Math.Max(0, _health - damage);
                        Debug.Log($"{name} takes {damage}: {_health} health left.");
                    }
                }

                public class Hunter : MonoBehaviour
                {
                    public Monster? WolfPrefab;

                    void Start()
                    {
                        if (WolfPrefab == null)
                        {
                            Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                            return;
                        }

                        Monster first = Instantiate(WolfPrefab);
                        first.name = "Wolf 1";
                        Monster second = Instantiate(WolfPrefab);
                        second.name = "Wolf 2";
                        first.TakeHit(25);
                        second.TakeHit(10);
                    }
                }
                """,
                """
                This prints:

                ```text
                Wolf 1 takes 25: 35 health left.
                Wolf 2 takes 10: 50 health left.
                ```

                The same fight, out of the trap. Each wolf copies the shared max health into its own `_health` in Awake, and TakeHit changes only that. The definition is read-only, too, so the old mistake wouldn't even compile.

                **Try this:** inside TakeHit, write `Definition.MaxHealth -= damage;`. It's **CS0200**: the trap is closed.
                """),
            new WorkedExample(
                "A wand for each hero",
                """
                using Sharpen.Engine;

                WandData sparkWand = ScriptableObject.CreateInstance<WandData>();
                sparkWand.name = "Spark Wand";
                sparkWand.Charges = 3;

                WandData aylasWand = Object.Instantiate(sparkWand);
                WandData bromsWand = Object.Instantiate(sparkWand);
                aylasWand.Charges -= 1;
                Debug.Log($"Ayla's {aylasWand.name}: {aylasWand.Charges} charges");
                Debug.Log($"Brom's {bromsWand.name}: {bromsWand.Charges} charges");
                Debug.Log($"The {sparkWand.name} asset: {sparkWand.Charges} charges");

                public class WandData : ScriptableObject
                {
                    public int Charges = 1;
                }
                """,
                """
                This prints:

                ```text
                Ayla's Spark Wand(Clone): 2 charges
                Brom's Spark Wand(Clone): 3 charges
                The Spark Wand asset: 3 charges
                ```

                A wand's charges are meant to change, so here the asset is a starting point to copy. Each hero gets a copy with Instantiate, which is `Object.Instantiate` outside a script, as in lesson 5.6.2. Ayla's casting uses her copy's charges; Brom's copy and the asset are untouched.

                **Try this:** change `aylasWand.Charges -= 1;` to `sparkWand.Charges -= 1;`. Both heroes still have 3, because their copies were made first, but the asset now has 2: every wand copied from it from now on starts short.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                MonsterDefinition rat = ScriptableObject.CreateInstance<MonsterDefinition>();
                rat.name = "Cellar Rat";
                rat.Health = 40;
                Monster a = new GameObject("Rat A").AddComponent<Monster>();
                Monster b = new GameObject("Rat B").AddComponent<Monster>();
                a.Definition = rat;
                b.Definition = rat;
                a.TakeHit(15);
                b.TakeHit(5);
                Debug.Log(b.Health);

                public class MonsterDefinition : ScriptableObject
                {
                    public int Health = 40;
                }

                public class Monster : MonoBehaviour
                {
                    public MonsterDefinition? Definition;

                    public int Health => Definition == null ? 0 : Definition.Health;

                    public void TakeHit(int damage)
                    {
                        if (Definition != null)
                        {
                            Definition.Health -= damage;
                        }
                    }
                }
                """,
                "What does this print?",
                ["20", "35", "25", "40"],
                0,
                "Both rats read and change the one asset's Health: 40, minus 15 for A, minus 5 for B, leaves 20."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                PackData pack = ScriptableObject.CreateInstance<PackData>();
                pack.name = "Riverside Pack";
                pack.Wolves = 3;

                new GameObject("Ayla").AddComponent<Hunter>().Pack = pack;
                Application.Run();
                new GameObject("Ayla").AddComponent<Hunter>().Pack = pack;
                Application.Run();

                public class PackData : ScriptableObject
                {
                    public int Wolves = 1;
                }

                public class Hunter : MonoBehaviour
                {
                    public PackData? Pack;

                    void Start()
                    {
                        if (Pack != null)
                        {
                            Pack.Wolves -= 1;
                            Debug.Log($"{Pack.Wolves} wolves left");
                        }
                    }
                }
                """,
                "Each Application.Run stands for a press of Play. What does this print?",
                ["2 wolves left, then 1 wolves left", "2 wolves left, twice", "1 wolves left, twice", "2 wolves left only: the second play finds no pack"],
                0,
                "The pack is an asset, made once, so the second play finds it as the first left it. Only the scene is built afresh."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                WandData frost = ScriptableObject.CreateInstance<WandData>();
                frost.name = "Frost Wand";
                frost.Charges = 4;
                WandData mine = Object.Instantiate(frost);
                mine.Charges -= 3;
                Debug.Log($"{mine.name}: {mine.Charges}, {frost.name}: {frost.Charges}");

                public class WandData : ScriptableObject
                {
                    public int Charges = 1;
                }
                """,
                "What does this print?",
                ["Frost Wand(Clone): 1, Frost Wand: 4", "Frost Wand: 1, Frost Wand: 4", "Frost Wand(Clone): 1, Frost Wand: 1", "Frost Wand(Clone): -2, Frost Wand: 4"],
                0,
                "Instantiate makes a separate object with the same serialized values, named with (Clone). Only the copy loses charges."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.7.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Out of the trap",
                Prompt = """
                    Wolf 2 starts its fight already wounded, and the asset ends up changed. Keep each wolf's health on its own Monster: give Monster a private field `_health`, fill it from `Definition.MaxHealth` in Awake (logging an error and returning if there's no definition), and make TakeHit lower `_health`, never below 0, instead of the asset. Leave the definition as it is. Then it logs:

                    ```text
                    Wolf 1 takes 25: 35 health left.
                    Wolf 2 takes 10: 50 health left.
                    The Grey Wolf asset still says 60.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    MonsterDefinition greyWolf = ScriptableObject.CreateInstance<MonsterDefinition>();
                    greyWolf.name = "Grey Wolf";
                    greyWolf.MaxHealth = 60;
                    Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                    wolfPrefab.Definition = greyWolf;
                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        public int MaxHealth = 40;
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public void TakeHit(int damage)
                        {
                            if (Definition == null)
                            {
                                return;
                            }

                            Definition.MaxHealth -= damage;
                            Debug.Log($"{name} takes {damage}: {Definition.MaxHealth} health left.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public Monster? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Monster first = Instantiate(WolfPrefab);
                            first.name = "Wolf 1";
                            Monster second = Instantiate(WolfPrefab);
                            second.name = "Wolf 2";
                            first.TakeHit(25);
                            second.TakeHit(10);
                            MonsterDefinition? shared = WolfPrefab.Definition;
                            if (shared != null)
                            {
                                Debug.Log($"The {shared.name} asset still says {shared.MaxHealth}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Wolf 1 takes 25: 35 health left.\nWolf 2 takes 10: 50 health left.\nThe Grey Wolf asset still says 60.",
                MustContain = ["private int _health;", "void Awake()", "_health = Definition.MaxHealth;", "Math.Max(0, _health - damage)"],
                MustNotContain = ["Definition.MaxHealth -="],
                Hint = "The copies get their link before Awake, so Awake can read the definition. TakeHit then needs no definition at all: `_health = Math.Max(0, _health - damage);`.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition greyWolf = ScriptableObject.CreateInstance<MonsterDefinition>();
                    greyWolf.name = "Grey Wolf";
                    greyWolf.MaxHealth = 60;
                    Monster wolfPrefab = GameObject.CreatePrefab("Wolf").AddComponent<Monster>();
                    wolfPrefab.Definition = greyWolf;
                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        public int MaxHealth = 40;
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        private int _health;

                        void Awake()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            _health = Definition.MaxHealth;
                        }

                        public void TakeHit(int damage)
                        {
                            _health = Math.Max(0, _health - damage);
                            Debug.Log($"{name} takes {damage}: {_health} health left.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public Monster? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Monster first = Instantiate(WolfPrefab);
                            first.name = "Wolf 1";
                            Monster second = Instantiate(WolfPrefab);
                            second.name = "Wolf 2";
                            first.TakeHit(25);
                            second.TakeHit(10);
                            MonsterDefinition? shared = WolfPrefab.Definition;
                            if (shared != null)
                            {
                                Debug.Log($"The {shared.name} asset still says {shared.MaxHealth}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A torch that burns its own oil",
                Prompt = """
                    Write a definition class `TorchDefinition` with a private serialized `_hours` (starting at 4), a read-only `Hours` and a static `MakeAsset(string assetName, int hours)`, and make a `Pitch Torch` that burns for 6 hours.

                    A game object called `Wall Torch` holds a `Torch` script with a public reference field `Definition`, linked to it, and a private field `_hoursLeft`. In Start, it logs an error and returns if nothing's linked; otherwise it copies the hours into `_hoursLeft`, logs, then calls a private method `Burn(int hours)` twice with 2, which lowers `_hoursLeft` and logs, and ends by logging the definition's hours:

                    ```text
                    The Wall Torch is lit: 6 hours of oil.
                    It burns for 2 hours: 4 left.
                    It burns for 2 hours: 2 left.
                    The Pitch Torch definition still says 6 hours.
                    ```
                    """,
                ExpectedOutput = "The Wall Torch is lit: 6 hours of oil.\nIt burns for 2 hours: 4 left.\nIt burns for 2 hours: 2 left.\nThe Pitch Torch definition still says 6 hours.",
                MustContain = ["[SerializeField] private int _hours = 4;", "public int Hours => _hours;", "public static TorchDefinition MakeAsset(string assetName, int hours)", "private int _hoursLeft;", "_hoursLeft = Definition.Hours;", "private void Burn(int hours)"],
                MustNotContain = ["6 hours", "4 left"],
                Hint = "The torch is made by the set-up lines, so it reads its definition in Start. Burn changes only `_hoursLeft`: the definition is read-only, so it couldn't change that anyway.",
                Solution = """
                    using Sharpen.Engine;

                    TorchDefinition pitchTorch = TorchDefinition.MakeAsset("Pitch Torch", 6);
                    Torch torch = new GameObject("Wall Torch").AddComponent<Torch>();
                    torch.Definition = pitchTorch;
                    Application.Run();

                    public class TorchDefinition : ScriptableObject
                    {
                        [SerializeField] private int _hours = 4;

                        public int Hours => _hours;

                        public static TorchDefinition MakeAsset(string assetName, int hours)
                        {
                            TorchDefinition definition = ScriptableObject.CreateInstance<TorchDefinition>();
                            definition.name = assetName;
                            definition._hours = hours;
                            return definition;
                        }
                    }

                    public class Torch : MonoBehaviour
                    {
                        public TorchDefinition? Definition;

                        private int _hoursLeft;

                        void Start()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            _hoursLeft = Definition.Hours;
                            Debug.Log($"The {name} is lit: {_hoursLeft} hours of oil.");
                            Burn(2);
                            Burn(2);
                            Debug.Log($"The {Definition.name} definition still says {Definition.Hours} hours.");
                        }

                        private void Burn(int hours)
                        {
                            _hoursLeft -= hours;
                            Debug.Log($"It burns for {hours} hours: {_hoursLeft} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A wand of your own",
                Prompt = """
                    Write a ScriptableObject class `WandData` with a public field `Charges`, starting at 1: its charges are meant to change, so each user gets a copy. Make a `Frost Wand` with 4 charges. Copy it for Ayla with `Object.Instantiate`, use two of her copy's charges, and log her copy and the asset:

                    ```text
                    Ayla's Frost Wand(Clone): 2 charges left
                    The Frost Wand asset: 4 charges
                    ```
                    """,
                ExpectedOutput = "Ayla's Frost Wand(Clone): 2 charges left\nThe Frost Wand asset: 4 charges",
                MustContain = [": ScriptableObject", "public int Charges = 1;", "Object.Instantiate(", ".name}"],
                MustNotContain = ["(Clone)", "2 charges", "4 charges"],
                Hint = "`WandData aylasWand = Object.Instantiate(frostWand);` makes the copy, and names it for you. Take the charges off `aylasWand`.",
                Solution = """
                    using Sharpen.Engine;

                    WandData frostWand = ScriptableObject.CreateInstance<WandData>();
                    frostWand.name = "Frost Wand";
                    frostWand.Charges = 4;
                    WandData aylasWand = Object.Instantiate(frostWand);
                    aylasWand.Charges -= 2;
                    Debug.Log($"Ayla's {aylasWand.name}: {aylasWand.Charges} charges left");
                    Debug.Log($"The {frostWand.name} asset: {frostWand.Charges} charges");

                    public class WandData : ScriptableObject
                    {
                        public int Charges = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: health on the wolf",
                Prompt = """
                    Without looking back, write a read-only `MonsterDefinition` with a max health (starting at 40) and a static MakeAsset, and make a `Grey Wolf` with 60. A game object called `Old Greyback` holds a `Monster` script with a public reference field `Definition`, linked to it, and a private `_health`. Its Start logs an error and returns if nothing's linked; otherwise it copies the max health into `_health`, logs it, and calls `TakeHit(string what, int damage)` for an arrow (22) and a spear (15), each lowering `_health` and logging. It ends by logging the definition's max health:

                    ```text
                    Old Greyback has 60 health.
                    An arrow hits him for 22: 38 left.
                    A spear hits him for 15: 23 left.
                    The Grey Wolf definition still says 60.
                    ```
                    """,
                ExpectedOutput = "Old Greyback has 60 health.\nAn arrow hits him for 22: 38 left.\nA spear hits him for 15: 23 left.\nThe Grey Wolf definition still says 60.",
                MustContain = [": ScriptableObject", "public static MonsterDefinition MakeAsset(", "private int _health;", "_health = Definition.MaxHealth;", "TakeHit(string what, int damage)", "TakeHit(\"An arrow\", 22)"],
                MustNotContain = ["38 left", "says 60"],
                Hint = "TakeHit takes the words for what hit him as well as the damage: `Debug.Log($\"{what} hits him for {damage}: {_health} left.\");`.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                    Monster greyback = new GameObject("Old Greyback").AddComponent<Monster>();
                    greyback.Definition = greyWolf;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        private int _health;

                        void Start()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            _health = Definition.MaxHealth;
                            Debug.Log($"{name} has {_health} health.");
                            TakeHit("An arrow", 22);
                            TakeHit("A spear", 15);
                            Debug.Log($"The {Definition.name} definition still says {Definition.MaxHealth}.");
                        }

                        public void TakeHit(string what, int damage)
                        {
                            _health = Math.Max(0, _health - damage);
                            Debug.Log($"{what} hits him for {damage}: {_health} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Two plays, the same wolf",
                Prompt = """
                    Play twice and show the trap is gone. Write a read-only `MonsterDefinition` (max health starting at 40, static MakeAsset) and make a `Grey Wolf` with 60, once. Write a method among the top-level statements, `void BuildWoods(int play, MonsterDefinition definition)`, which makes a game object called `Wolf` with a `Monster` script and sets its public fields `Play` and `Definition`. Call BuildWoods then Application.Run, twice, for plays 1 and 2.

                    Monster's Start logs an error and returns if nothing's linked; otherwise it copies the max health into a private `_health`, logs it, takes 25 off `_health` for Ayla's arrow, and logs again. Both plays start the same:

                    ```text
                    Play 1: the Wolf starts with 60 health.
                    Ayla's arrow hits it: 35 left.
                    Play 2: the Wolf starts with 60 health.
                    Ayla's arrow hits it: 35 left.
                    ```
                    """,
                ExpectedOutput = "Play 1: the Wolf starts with 60 health.\nAyla's arrow hits it: 35 left.\nPlay 2: the Wolf starts with 60 health.\nAyla's arrow hits it: 35 left.",
                MustContain = ["void BuildWoods(int play, MonsterDefinition definition)", "BuildWoods(1, ", "BuildWoods(2, ", "private int _health;", "_health = Definition.MaxHealth;", "public int Play;"],
                MustNotContain = ["60 health", "35 left"],
                Hint = "The asset is made once, before the first BuildWoods; each play builds a new wolf. With the health on the wolf, the second play can't see what the first did.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                    BuildWoods(1, greyWolf);
                    Application.Run();
                    BuildWoods(2, greyWolf);
                    Application.Run();

                    void BuildWoods(int play, MonsterDefinition definition)
                    {
                        Monster wolf = new GameObject("Wolf").AddComponent<Monster>();
                        wolf.Play = play;
                        wolf.Definition = definition;
                    }

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;
                        public int Play;

                        private int _health;

                        void Start()
                        {
                            if (Definition == null)
                            {
                                Debug.LogError($"{name} has no definition. Link one in the Inspector.");
                                return;
                            }

                            _health = Definition.MaxHealth;
                            Debug.Log($"Play {Play}: the {name} starts with {_health} health.");
                            _health -= 25;
                            Debug.Log($"Ayla's arrow hits it: {_health} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two shops, one draught",
                Prompt = """
                    Selling at Hilda's shop empties Brom's too: the stock is kept in the item's definition, which both shops share. Fix it in two parts:

                    - Make ItemDefinition read-only: a private serialized `_startingStock` (starting at 1), a read-only `StartingStock`, and a static `MakeAsset(string assetName, int startingStock)`, used to make the draught with 3.
                    - Give Shop a private `_stock`, filled from `StartingStock` in Awake (the shops are copies, so the link is there), and make Sell lower `_stock`.

                    Then it logs:

                    ```text
                    Hilda sells a Healing Draught: 2 left.
                    Hilda sells a Healing Draught: 1 left.
                    Brom sells a Healing Draught: 2 left.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    ItemDefinition draught = ScriptableObject.CreateInstance<ItemDefinition>();
                    draught.name = "Healing Draught";
                    draught.Stock = 3;
                    Shop shopPrefab = GameObject.CreatePrefab("Shop").AddComponent<Shop>();
                    shopPrefab.Selling = draught;
                    Market market = new GameObject("Market").AddComponent<Market>();
                    market.ShopPrefab = shopPrefab;
                    Application.Run();

                    public class ItemDefinition : ScriptableObject
                    {
                        public int Stock = 1;
                    }

                    public class Shop : MonoBehaviour
                    {
                        public ItemDefinition? Selling;

                        public void Sell()
                        {
                            if (Selling == null)
                            {
                                return;
                            }

                            Selling.Stock -= 1;
                            Debug.Log($"{name} sells a {Selling.name}: {Selling.Stock} left.");
                        }
                    }

                    public class Market : MonoBehaviour
                    {
                        public Shop? ShopPrefab;

                        void Start()
                        {
                            if (ShopPrefab == null)
                            {
                                Debug.LogError($"{name} has no shop prefab. Link one in the Inspector.");
                                return;
                            }

                            Shop hilda = Instantiate(ShopPrefab, transform);
                            hilda.name = "Hilda";
                            Shop brom = Instantiate(ShopPrefab, transform);
                            brom.name = "Brom";
                            hilda.Sell();
                            hilda.Sell();
                            brom.Sell();
                        }
                    }
                    """,
                ExpectedOutput = "Hilda sells a Healing Draught: 2 left.\nHilda sells a Healing Draught: 1 left.\nBrom sells a Healing Draught: 2 left.",
                MustContain = ["[SerializeField] private int _startingStock = 1;", "public int StartingStock => _startingStock;", "ItemDefinition.MakeAsset(\"Healing Draught\", 3)", "private int _stock;", "_stock = Selling.StartingStock;"],
                MustNotContain = ["Selling.Stock", "draught.Stock"],
                Hint = "Shop's Awake: if Selling isn't null, `_stock = Selling.StartingStock;`. Sell then does `_stock -= 1;` and logs `_stock`.",
                Solution = """
                    using Sharpen.Engine;

                    ItemDefinition draught = ItemDefinition.MakeAsset("Healing Draught", 3);
                    Shop shopPrefab = GameObject.CreatePrefab("Shop").AddComponent<Shop>();
                    shopPrefab.Selling = draught;
                    Market market = new GameObject("Market").AddComponent<Market>();
                    market.ShopPrefab = shopPrefab;
                    Application.Run();

                    public class ItemDefinition : ScriptableObject
                    {
                        [SerializeField] private int _startingStock = 1;

                        public int StartingStock => _startingStock;

                        public static ItemDefinition MakeAsset(string assetName, int startingStock)
                        {
                            ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
                            definition.name = assetName;
                            definition._startingStock = startingStock;
                            return definition;
                        }
                    }

                    public class Shop : MonoBehaviour
                    {
                        public ItemDefinition? Selling;

                        private int _stock;

                        void Awake()
                        {
                            if (Selling != null)
                            {
                                _stock = Selling.StartingStock;
                            }
                        }

                        public void Sell()
                        {
                            if (Selling == null)
                            {
                                return;
                            }

                            _stock -= 1;
                            Debug.Log($"{name} sells a {Selling.name}: {_stock} left.");
                        }
                    }

                    public class Market : MonoBehaviour
                    {
                        public Shop? ShopPrefab;

                        void Start()
                        {
                            if (ShopPrefab == null)
                            {
                                Debug.LogError($"{name} has no shop prefab. Link one in the Inspector.");
                                return;
                            }

                            Shop hilda = Instantiate(ShopPrefab, transform);
                            hilda.name = "Hilda";
                            Shop brom = Instantiate(ShopPrefab, transform);
                            brom.name = "Brom";
                            hilda.Sell();
                            hilda.Sell();
                            brom.Sell();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A draught of strength",
                Prompt = """
                    Write a read-only `PotionDefinition` with a private serialized `_mightBonus` (starting at 2), a read-only `MightBonus` and a static `MakeAsset(string assetName, int mightBonus)`, and make a `Strength Draught` worth +5.

                    A game object called `Ayla` holds a `Hero` script with a public reference field `Draught`, linked to it, and a private serialized `_might` of 9. Its Start logs an error and returns if nothing's linked; otherwise it calls a private method `Drink(PotionDefinition potion)` twice, which adds the bonus to `_might` and logs, and ends by logging the potion's bonus:

                    ```text
                    Ayla drinks a Strength Draught: Might 14.
                    Ayla drinks a Strength Draught: Might 19.
                    The Strength Draught still gives +5.
                    ```
                    """,
                ExpectedOutput = "Ayla drinks a Strength Draught: Might 14.\nAyla drinks a Strength Draught: Might 19.\nThe Strength Draught still gives +5.",
                MustContain = ["[SerializeField] private int _mightBonus = 2;", "public int MightBonus => _mightBonus;", "[SerializeField] private int _might = 9;", "private void Drink(PotionDefinition potion)", "_might += potion.MightBonus;"],
                MustNotContain = ["Might 14", "+5."],
                Hint = "The hero's Might is hers, so it lives on her script; the draught only says how much it adds. In Start, call `Drink(Draught);` twice after the null check.",
                Solution = """
                    using Sharpen.Engine;

                    PotionDefinition strength = PotionDefinition.MakeAsset("Strength Draught", 5);
                    Hero ayla = new GameObject("Ayla").AddComponent<Hero>();
                    ayla.Draught = strength;
                    Application.Run();

                    public class PotionDefinition : ScriptableObject
                    {
                        [SerializeField] private int _mightBonus = 2;

                        public int MightBonus => _mightBonus;

                        public static PotionDefinition MakeAsset(string assetName, int mightBonus)
                        {
                            PotionDefinition definition = ScriptableObject.CreateInstance<PotionDefinition>();
                            definition.name = assetName;
                            definition._mightBonus = mightBonus;
                            return definition;
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public PotionDefinition? Draught;
                        [SerializeField] private int _might = 9;

                        void Start()
                        {
                            if (Draught == null)
                            {
                                Debug.LogError($"{name} has no draught. Link one in the Inspector.");
                                return;
                            }

                            Drink(Draught);
                            Drink(Draught);
                            Debug.Log($"The {Draught.name} still gives +{Draught.MightBonus}.");
                        }

                        private void Drink(PotionDefinition potion)
                        {
                            _might += potion.MightBonus;
                            Debug.Log($"{name} drinks a {potion.name}: Might {_might}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Wands for the party",
                Prompt = """
                    Write a ScriptableObject class `WandData` with a public field `Charges`, starting at 1, and make a `Spark Wand` with 3 charges. A game object called `Armoury` holds an `Armoury` script with a public reference field `WandAsset`, linked to the wand, and two public string arrays: `Party`, set to Ayla, Brom and Cass, and `Casts`, set to Ayla, Cass, Ayla, Ayla and Ayla.

                    In Start, after the null check, give each member of the party a copy of the wand with Instantiate, named `Ayla's Spark Wand` and so on, kept in a `Dictionary<string, WandData>` by member. Then go through Casts: a wand with charges left loses one; an empty one fizzles. End with the asset's charges:

                    ```text
                    Ayla gets a Spark Wand with 3 charges.
                    Brom gets a Spark Wand with 3 charges.
                    Cass gets a Spark Wand with 3 charges.
                    Ayla casts a spark: 2 left.
                    Cass casts a spark: 2 left.
                    Ayla casts a spark: 1 left.
                    Ayla casts a spark: 0 left.
                    Ayla's Spark Wand fizzles: no charges left.
                    The Spark Wand asset still holds 3.
                    ```
                    """,
                ExpectedOutput = "Ayla gets a Spark Wand with 3 charges.\nBrom gets a Spark Wand with 3 charges.\nCass gets a Spark Wand with 3 charges.\nAyla casts a spark: 2 left.\nCass casts a spark: 2 left.\nAyla casts a spark: 1 left.\nAyla casts a spark: 0 left.\nAyla's Spark Wand fizzles: no charges left.\nThe Spark Wand asset still holds 3.",
                MustContain = ["public WandData? WandAsset;", "Instantiate(WandAsset)", "Dictionary<string, WandData>", "public string[] Party", "public string[] Casts"],
                MustNotContain = ["still holds 3", "2 left"],
                Hint = "Look each caster's wand up with `wands[caster]`. Only ever change a copy's Charges, never WandAsset's.",
                Solution = """
                    using Sharpen.Engine;

                    WandData sparkWand = ScriptableObject.CreateInstance<WandData>();
                    sparkWand.name = "Spark Wand";
                    sparkWand.Charges = 3;
                    Armoury armoury = new GameObject("Armoury").AddComponent<Armoury>();
                    armoury.WandAsset = sparkWand;
                    armoury.Party = ["Ayla", "Brom", "Cass"];
                    armoury.Casts = ["Ayla", "Cass", "Ayla", "Ayla", "Ayla"];
                    Application.Run();

                    public class WandData : ScriptableObject
                    {
                        public int Charges = 1;
                    }

                    public class Armoury : MonoBehaviour
                    {
                        public WandData? WandAsset;
                        public string[] Party = [];
                        public string[] Casts = [];

                        void Start()
                        {
                            if (WandAsset == null)
                            {
                                Debug.LogError($"{name} has no wand. Link one in the Inspector.");
                                return;
                            }

                            Dictionary<string, WandData> wands = new Dictionary<string, WandData>();
                            foreach (string member in Party)
                            {
                                WandData wand = Instantiate(WandAsset);
                                wand.name = $"{member}'s {WandAsset.name}";
                                wands[member] = wand;
                                Debug.Log($"{member} gets a {WandAsset.name} with {wand.Charges} charges.");
                            }

                            foreach (string caster in Casts)
                            {
                                WandData wand = wands[caster];
                                if (wand.Charges == 0)
                                {
                                    Debug.Log($"{wand.name} fizzles: no charges left.");
                                }
                                else
                                {
                                    wand.Charges -= 1;
                                    Debug.Log($"{caster} casts a spark: {wand.Charges} left.");
                                }
                            }

                            Debug.Log($"The {WandAsset.name} asset still holds {WandAsset.Charges}.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.7.5.pc1",
                Title = "Fall into the trap",
                Steps = """
                    1. Open Practice. Make a ScriptableObject Script called PackData and a MonoBehaviour Script called Hunter, with the code below, and save them.
                    2. Right-click Assets/Data, choose Create > Emberfall > Pack, and name it Riverside Pack. Check its Wolves is 3.
                    3. Choose GameObject > Create Empty, name it Ayla, add the Hunter script, and drag Riverside Pack onto its Pack box. Save the scene.
                    4. Press Play, read the Console window, and stop. Click Riverside Pack in the Project window and read its Wolves.
                    5. Press Play once more, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    [CreateAssetMenu(fileName = "New Pack", menuName = "Emberfall/Pack")]
                    public class PackData : ScriptableObject
                    {
                        public int Wolves = 3;
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Hunter : MonoBehaviour
                    {
                        [SerializeField] private PackData _pack;

                        void Start()
                        {
                            if (_pack == null)
                            {
                                Debug.LogError($"{name} has no pack. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {_pack.name} has {_pack.Wolves} wolves.");
                            _pack.Wolves -= 1;
                            Debug.Log($"{name} drives one off: {_pack.Wolves} left.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first play logs `The Riverside Pack has 3 wolves.` and `Ayla drives one off: 2 left.`. After you stop, in Edit mode, Riverside Pack's Inspector says Wolves 2: stopping didn't undo it. The second play logs `The Riverside Pack has 2 wolves.` and `Ayla drives one off: 1 left.`, and the asset ends on 1.
                    """,
                Troubleshooting = """
                    - Both plays start with 3: check Hunter changes `_pack.Wolves`, and that Ayla's Pack box holds Riverside Pack, not another asset.
                    - There's no Pack under Create > Emberfall: PackData hasn't compiled. Fix any red error first.
                    - The red `Ayla has no pack.`: drag Riverside Pack onto the Pack box in Edit mode, and save the scene.
                    """,
            },
            new PcTask
            {
                Id = "5.7.5.pc2",
                Title = "Climb out of it",
                Steps = """
                    1. Give Hunter the code below: it copies the pack's size into its own field in Awake, and changes only that. Save it.
                    2. Click Riverside Pack and set its Wolves back to 3, pressing Enter.
                    3. Press Play, read the Console window, and stop. Do it once more. Then click Riverside Pack and read its Wolves.

                    ```
                    using UnityEngine;

                    public class Hunter : MonoBehaviour
                    {
                        [SerializeField] private PackData _pack;

                        private int _wolvesLeft;

                        void Awake()
                        {
                            if (_pack != null)
                            {
                                _wolvesLeft = _pack.Wolves;
                            }
                        }

                        void Start()
                        {
                            if (_pack == null)
                            {
                                Debug.LogError($"{name} has no pack. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {_pack.name} has {_wolvesLeft} wolves.");
                            _wolvesLeft -= 1;
                            Debug.Log($"{name} drives one off: {_wolvesLeft} left.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Both plays log `The Riverside Pack has 3 wolves.` and `Ayla drives one off: 2 left.`, and afterwards Riverside Pack still says Wolves 3. The number that changes now lives on Ayla's script, in the scene, and Play mode undoes it like any other change to the scene.
                    """,
                Troubleshooting = """
                    - The first play starts with 1 or 2: you didn't set the asset back to 3, or didn't press Enter. Set it in Edit mode.
                    - The asset still drops each play: the old line `_pack.Wolves -= 1;` is still there. Hunter should change only `_wolvesLeft`.
                    - It says 0 wolves: Awake ran before the pack was linked, which only happens if Ayla's Pack box is empty. Link it.
                    """,
            },
            new PcTask
            {
                Id = "5.7.5.pc3",
                Title = "Changes you mean",
                Steps = """
                    1. Press Play. While it plays, click Wolf Lair in the Hierarchy and change its Count from 3 to 5.
                    2. Still playing, click the Grey Wolf asset in Assets/Data/Monsters and change its Hit from 9 to 10, pressing Enter.
                    3. Stop. Read Wolf Lair's Count, then Grey Wolf's Hit.
                    4. Set Grey Wolf's Hit back to 9, and choose File > Save Project.
                    """,
                Expected = """
                    After you stop, Wolf Lair's Count is back to 3: it's in the scene, and Play mode undid it. Grey Wolf's Hit is still 10: it's an asset, and the change you made in its Inspector was kept, which is handy when you tune numbers while you play. Once set back, it says 9.
                    """,
                Troubleshooting = """
                    - Count stayed at 5: you changed it in Edit mode, not while playing. Watch for the Play button lit up before you change things.
                    - Hit went back to 9 on its own: you were in Edit mode when you changed it, or you changed a copy's value in the Hierarchy, not the asset. Click the asset in the Project window.
                    - There's no Wolf Lair: it's in Woods, from lesson 5.7.4. Open Woods first.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.7.5.d1",
                Prompt = """
                    The second rat should come out unhurt, but this logs `Rat 2 creeps out: 25 health.`: the first rat's wound was taken off the definition they share. Keep the health on the Monster instead, filled in Awake, so it logs:

                    ```text
                    Rat 1 takes 15: 25 left.
                    Rat 2 creeps out: 40 health.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = ScriptableObject.CreateInstance<MonsterDefinition>();
                    cellarRat.name = "Cellar Rat";
                    cellarRat.MaxHealth = 40;
                    Monster ratPrefab = GameObject.CreatePrefab("Rat").AddComponent<Monster>();
                    ratPrefab.Definition = cellarRat;
                    Cellar cellar = new GameObject("Old Cellar").AddComponent<Cellar>();
                    cellar.RatPrefab = ratPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        public int MaxHealth = 40;
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public int Health => Definition == null ? 0 : Definition.MaxHealth;

                        public void TakeHit(int damage)
                        {
                            if (Definition != null)
                            {
                                Definition.MaxHealth -= damage;
                            }
                        }
                    }

                    public class Cellar : MonoBehaviour
                    {
                        public Monster? RatPrefab;

                        void Start()
                        {
                            if (RatPrefab == null)
                            {
                                Debug.LogError($"{name} has no rat prefab. Link one in the Inspector.");
                                return;
                            }

                            Monster first = Instantiate(RatPrefab, transform);
                            first.name = "Rat 1";
                            first.TakeHit(15);
                            Debug.Log($"{first.name} takes 15: {first.Health} left.");
                            Monster second = Instantiate(RatPrefab, transform);
                            second.name = "Rat 2";
                            Debug.Log($"{second.name} creeps out: {second.Health} health.");
                        }
                    }
                    """,
                ExpectedOutput = "Rat 1 takes 15: 25 left.\nRat 2 creeps out: 40 health.",
                Hint = "Health reads the definition, and TakeHit writes to it. Make Health a property with a private set, fill it in Awake from MaxHealth, and lower it in TakeHit.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = ScriptableObject.CreateInstance<MonsterDefinition>();
                    cellarRat.name = "Cellar Rat";
                    cellarRat.MaxHealth = 40;
                    Monster ratPrefab = GameObject.CreatePrefab("Rat").AddComponent<Monster>();
                    ratPrefab.Definition = cellarRat;
                    Cellar cellar = new GameObject("Old Cellar").AddComponent<Cellar>();
                    cellar.RatPrefab = ratPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        public int MaxHealth = 40;
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition;

                        public int Health { get; private set; }

                        void Awake()
                        {
                            Health = Definition == null ? 0 : Definition.MaxHealth;
                        }

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class Cellar : MonoBehaviour
                    {
                        public Monster? RatPrefab;

                        void Start()
                        {
                            if (RatPrefab == null)
                            {
                                Debug.LogError($"{name} has no rat prefab. Link one in the Inspector.");
                                return;
                            }

                            Monster first = Instantiate(RatPrefab, transform);
                            first.name = "Rat 1";
                            first.TakeHit(15);
                            Debug.Log($"{first.name} takes 15: {first.Health} left.");
                            Monster second = Instantiate(RatPrefab, transform);
                            second.name = "Rat 2";
                            Debug.Log($"{second.name} creeps out: {second.Health} health.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.7.5.d2",
                Prompt = """
                    Ayla gets her own copy of the wand, but casting takes the charge off the asset: this logs `Ayla's wand: 3 charges` and `The Spark Wand asset: 2 charges`. Fix it so it logs:

                    ```text
                    Ayla's wand: 2 charges
                    The Spark Wand asset: 3 charges
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    WandData sparkWand = ScriptableObject.CreateInstance<WandData>();
                    sparkWand.name = "Spark Wand";
                    sparkWand.Charges = 3;
                    Armoury armoury = new GameObject("Armoury").AddComponent<Armoury>();
                    armoury.WandAsset = sparkWand;
                    Application.Run();

                    public class WandData : ScriptableObject
                    {
                        public int Charges = 1;
                    }

                    public class Armoury : MonoBehaviour
                    {
                        public WandData? WandAsset;

                        void Start()
                        {
                            if (WandAsset == null)
                            {
                                Debug.LogError($"{name} has no wand. Link one in the Inspector.");
                                return;
                            }

                            WandData aylasWand = Instantiate(WandAsset);
                            WandAsset.Charges -= 1;
                            Debug.Log($"Ayla's wand: {aylasWand.Charges} charges");
                            Debug.Log($"The {WandAsset.name} asset: {WandAsset.Charges} charges");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla's wand: 2 charges\nThe Spark Wand asset: 3 charges",
                Hint = "Two objects: the asset, and the copy Instantiate gave back. Which one should lose the charge?",
                Solution = """
                    using Sharpen.Engine;

                    WandData sparkWand = ScriptableObject.CreateInstance<WandData>();
                    sparkWand.name = "Spark Wand";
                    sparkWand.Charges = 3;
                    Armoury armoury = new GameObject("Armoury").AddComponent<Armoury>();
                    armoury.WandAsset = sparkWand;
                    Application.Run();

                    public class WandData : ScriptableObject
                    {
                        public int Charges = 1;
                    }

                    public class Armoury : MonoBehaviour
                    {
                        public WandData? WandAsset;

                        void Start()
                        {
                            if (WandAsset == null)
                            {
                                Debug.LogError($"{name} has no wand. Link one in the Inspector.");
                                return;
                            }

                            WandData aylasWand = Instantiate(WandAsset);
                            aylasWand.Charges -= 1;
                            Debug.Log($"Ayla's wand: {aylasWand.Charges} charges");
                            Debug.Log($"The {WandAsset.name} asset: {WandAsset.Charges} charges");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In the Editor, a script lowers an asset's value while the game plays. What happens when you stop?",
                null,
                ["The asset keeps the change, and the next play starts from it", "Play mode undoes it, as it does changes to the scene", "Unity asks whether to keep it", "The asset is deleted"],
                0,
                "Play mode puts the scene back as it was. Assets aren't part of the scene, so their changes stay."),
            new QuizQuestion(
                "In a built game, a script changes an asset while it runs. What happens the next time the game starts?",
                null,
                ["The asset is as it was built: a built game can only read assets, not save them", "The change is still there", "The game won't start", "The asset is reset to the code's values"],
                0,
                "Unity's manual says a built game can only read the data saved in ScriptableObject assets. So the bug behaves differently there and in the Editor."),
            new QuizQuestion(
                "Where should a wolf's current health live?",
                null,
                ["On the wolf's own script, copied from the definition when it starts", "In the Grey Wolf definition", "In a static field", "In the prefab"],
                0,
                "The definition is shared by every wolf. What one wolf goes through belongs to that wolf."),
            new QuizQuestion(
                "Each hero needs a wand whose charges run down. What's the safe way?",
                null,
                ["Give each hero a copy of the wand asset with Instantiate, and change only the copy", "Change the wand asset's charges directly", "Give each hero a reference to the same wand asset", "Make the charges a const"],
                0,
                "Instantiate makes a separate ScriptableObject with the same values. Changing it leaves the asset as it was."),
            new QuizQuestion(
                "Why make a definition's values read-only properties?",
                null,
                ["So the compiler stops any script from changing a shared asset by mistake", "So the Inspector can't change them", "Because Unity can't save public fields", "So the asset loads faster"],
                0,
                "Then `Definition.MaxHealth -= damage;` is CS0200, caught before you ever press Play."),
        ],
        RecapCards =
        [
            new RecapCard("5.7.5.c1", "Does Play mode undo a script's change to an asset?", "No. Play mode undoes changes to the scene; an asset keeps the change, and the next play starts from it."),
            new RecapCard("5.7.5.c2", "How do you keep a monster's changing health out of its definition?", "Copy the definition's max health into a field on the monster's script, and change only that."),
            new RecapCard("5.7.5.c3", "How does a user get an asset of its own that it can change?", "Instantiate the asset: the copy has the same values, is named with (Clone), and changing it leaves the asset alone."),
            new RecapCard("5.7.5.c4", "What happens in a built game when a script changes an asset?", "The change lasts while the game runs. Next time it starts, the asset is as it was built."),
        ],
    };

    private static LessonContent ScriptableObjectsOrJson() => new()
    {
        LessonId = "5.7.6",
        Concept = """"
            This unit has kept Emberfall's content in ScriptableObject assets. Unit 4.8 kept data in **JSON** files. Both get content out of your code, and plenty of games use both, so which goes where?

            **As assets.** ScriptableObjects are made in the Editor and filled in with the Inspector. Scripts link them by dragging, and Unity checks every link: a field that wants a MonsterDefinition takes nothing else. They're built into the game, they need no loading code, and players can't change them.

            **As files.** JSON is text, which anyone can write in any text editor, and your code reads it while the game runs, with a serializer. A file can sit beside the built game, where players can open it and change it. But you write the code that finds the file, reads it, and copes when it's wrong, and one piece of content can only point at another by a name written in the text, which nothing checks for you.

            A **mod** is a change to a game made by its players, such as new monsters or items, usually by adding or changing files the game reads.

            **Which to choose.** Content you make yourself, in the Editor, is easiest and safest as assets. Content that has to change outside the Editor, by players and their mods, or from a spreadsheet a designer keeps, has to be files. Many games do both: their own content as assets, and a mod's JSON turned into the very same definitions as the game starts, so every script reads them the same way.

            Think of a printed guidebook and a notice board. The guidebook is checked and bound before it's sold, and no reader can change it. The notice board takes a note from anyone: that's what it's for, and it's also why someone has to read what's pinned up.

            **The smallest program:**

            ```
            using System.Text.Json;
            using Sharpen.Engine;

            string json = """
                [
                  { "Name": "Grey Wolf", "MaxHealth": 60, "Hit": 9 },
                  { "Name": "Cave Bear", "MaxHealth": 110, "Hit": 14 }
                ]
                """;
            List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(json) ?? [];
            foreach (MonsterRow row in rows)
            {
                MonsterDefinition definition = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit);
                Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}");
            }

            public record MonsterRow(string Name, int MaxHealth, int Hit);

            public class MonsterDefinition : ScriptableObject
            {
                [SerializeField] private int _maxHealth = 40;
                [SerializeField] private int _hit = 6;

                public int MaxHealth => _maxHealth;
                public int Hit => _hit;

                public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                {
                    MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                    definition.name = assetName;
                    definition._maxHealth = maxHealth;
                    definition._hit = hit;
                    return definition;
                }
            }
            ```

            ```text
            Grey Wolf: 60 health, hits for 9
            Cave Bear: 110 health, hits for 14
            ```

            **Piece by piece:**

            - `json` stands for a file's text. A raw string (lesson 1.9.10) holds it as it would look in the file.
            - `MonsterRow` is a positional record (lesson 2.12.2) with one property for each value in the file: just the shape of the text, nothing more.
            - `JsonSerializer.Deserialize<List<MonsterRow>>(json)` turns the text into rows, as in lesson 4.8.3, and `?? []` turns a file holding `null` into an empty list.
            - MakeAsset turns each row into a MonsterDefinition, the same kind of object as one made in the Editor. Here it isn't only your phone's stand-in: Unity code that builds definitions from a file needs a method like it too.

            **JSON in Unity.** Unity has a JSON tool of its own, `JsonUtility`, in UnityEngine. It's older and smaller than System.Text.Json, and follows the Inspector's rules: it reads and writes the public and [SerializeField] fields of [System.Serializable] classes, not properties; it can't read an array on its own, only an object holding one; and it can fill in an existing ScriptableObject with its FromJsonOverwrite method. System.Text.Json, from unit 4.8, is part of .NET 10, which Sharpen runs. But Unity's manual for Unity 7 lists .NET Standard 2.1 as what your scripts are built against, which doesn't include System.Text.Json, and doesn't say System.Text.Json works. Until Unity's documentation for your version says it does, use JsonUtility in Unity. This lesson's PC tasks do.

            **The rules:**

            1. Content you make in the Editor: ScriptableObject assets.
            2. Content players, mods or outside tools change: JSON files, read while the game runs.
            3. Turn a file's rows into the same definitions assets are, so scripts can't tell the difference.
            4. Expect a file to be wrong sometimes: catch JsonException where you load it.
            5. In Unity, read JSON with JsonUtility, until Unity's docs say System.Text.Json works there.

            **Common mistakes:**

            - Moving everything to JSON so it "can be modded", and losing the Inspector, the checked links and the drag and drop for content only you will ever touch.
            - Trusting a file. A mod's file can be half-written or mistyped, and an uncaught JsonException stops your loading code.
            - A name in the JSON that doesn't match the record's, such as `"maxHealth"` for MaxHealth. System.Text.Json matches names exactly unless told otherwise (lesson 4.8.4), so the value is left at 0, with no error.
            - Giving JsonUtility a property or a top-level array. It sees only fields, inside an object.
            """",
        UnderTheHood = """
            **Files beside the game.** Unity copies everything in a folder called StreamingAssets, inside Assets, into the built game exactly as it is, and `Application.streamingAssetsPath` says where that folder is, in the Editor and in the built game. On a PC, players can open those files, which is why it's a home for JSON the game reads. Unit 10.1 finds the right place for files the game writes, such as saves.

            **Checked early, or late.** An asset's link can't be a typo: the Inspector won't take the wrong type, and a missing link shows as None. A typo in a JSON file, such as `"Maxhealth"`, is found only when the game reads it, if at all. That's the real price of files, and why code that loads them checks what it reads. Unit 6.8 does that properly, along with IDs that let one piece of content point at another.

            **One kind of object.** Because scripts only ever see MonsterDefinitions, they can't tell an asset from a definition built from a file. So the choice of where content lives stays in one place, the code that loads it, and can change later without touching a single monster script.
            """,
        Words =
        [
            new GlossaryWord("mod", "A change to a game made by its players, such as new monsters or items, usually by adding or changing files the game reads."),
        ],
        Examples =
        [
            new WorkedExample(
                "A bestiary from a file",
                """"
                using System.Text.Json;
                using Sharpen.Engine;

                string json = """
                    [
                      { "Name": "Grey Wolf", "MaxHealth": 60, "Hit": 9 },
                      { "Name": "Cave Bear", "MaxHealth": 110, "Hit": 14 }
                    ]
                    """;
                List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(json) ?? [];
                foreach (MonsterRow row in rows)
                {
                    MonsterDefinition definition = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit);
                    Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}");
                }

                public record MonsterRow(string Name, int MaxHealth, int Hit);

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;
                    [SerializeField] private int _hit = 6;

                    public int MaxHealth => _maxHealth;
                    public int Hit => _hit;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        definition._hit = hit;
                        return definition;
                    }
                }
                """",
                """
                This prints:

                ```text
                Grey Wolf: 60 health, hits for 9
                Cave Bear: 110 health, hits for 14
                ```

                The JSON says nothing about Unity: it's two rows of plain values. The record is the shape of a row, and MakeAsset turns each row into a definition, which is what the rest of the game uses.

                **Try this:** add a third row to the JSON, `{ "Name": "Barrow Wight", "MaxHealth": 80, "Hit": 12 }`, with a comma after the bear's. A new monster, and no new code.
                """),
            new WorkedExample(
                "Made in the Editor, or from a file",
                """"
                using System.Text.Json;
                using Sharpen.Engine;

                MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60);
                string modFile = """{ "Name": "Ghoul", "MaxHealth": 75 }""";
                MonsterRow row = JsonSerializer.Deserialize<MonsterRow>(modFile)
                    ?? throw new JsonException("The mod file holds no monster.");
                MonsterDefinition ghoul = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth);

                Bestiary bestiary = new GameObject("Bestiary").AddComponent<Bestiary>();
                bestiary.Entries = [greyWolf, ghoul];
                Application.Run();

                public record MonsterRow(string Name, int MaxHealth);

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }

                public class Bestiary : MonoBehaviour
                {
                    public MonsterDefinition[] Entries = [];

                    void Start()
                    {
                        foreach (MonsterDefinition entry in Entries)
                        {
                            Debug.Log($"{entry.name}: {entry.MaxHealth} health");
                        }
                    }
                }
                """",
                """
                This prints:

                ```text
                Grey Wolf: 60 health
                Ghoul: 75 health
                ```

                The wolf stands for an asset made in the Editor; the ghoul comes from a mod's file. By the time the Bestiary sees them, they're both MonsterDefinitions, and it treats them alike. The `?? throw` from lesson 4.8.3 turns a file holding `null` into a JsonException, so row can be a plain MonsterRow.

                **Try this:** take `"MaxHealth": 75` out of the mod file. The ghoul loads with 0 health and no error: a missing value isn't an error to System.Text.Json, which is why loading code checks what it reads.
                """),
            new WorkedExample(
                "A broken mod",
                """"
                using System.Text.Json;
                using Sharpen.Engine;

                List<MonsterDefinition> bestiary =
                [
                    MonsterDefinition.MakeAsset("Grey Wolf", 60),
                    MonsterDefinition.MakeAsset("Cave Bear", 110),
                ];

                string modFile = """[ { "Name": "Ghoul", "MaxHealth": } ]""";
                try
                {
                    List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(modFile) ?? [];
                    foreach (MonsterRow row in rows)
                    {
                        bestiary.Add(MonsterDefinition.MakeAsset(row.Name, row.MaxHealth));
                    }
                }
                catch (JsonException)
                {
                    Debug.LogWarning("The mod file is broken, so it's left out.");
                }

                foreach (MonsterDefinition entry in bestiary)
                {
                    Debug.Log($"{entry.name}: {entry.MaxHealth} health");
                }

                public record MonsterRow(string Name, int MaxHealth);

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }
                """",
                """
                This prints:

                ```text
                The mod file is broken, so it's left out.
                Grey Wolf: 60 health
                Cave Bear: 110 health
                ```

                The game's own monsters are assets, so they can't be broken this way. The mod's file is missing a value, so Deserialize throws a JsonException, which the loading code catches (lesson 4.1.2). The game warns and carries on without the mod, rather than stopping.

                **Try this:** mend the file by putting `75` after `"MaxHealth":`. The ghoul joins the bestiary, third.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """"
                using System.Text.Json;

                string json = """{ "Name": "Ghoul", "MaxHealth": 75, "Tell": "It sniffs the air." }""";
                MonsterRow? row = JsonSerializer.Deserialize<MonsterRow>(json);
                Console.WriteLine($"{row?.Name}: {row?.MaxHealth}");

                public record MonsterRow(string Name, int MaxHealth);
                """",
                "What does this print?",
                ["Ghoul: 75", "It throws a JsonException, because Tell isn't in the record", "Ghoul: 0", ": 75"],
                0,
                "A name in the JSON that the type doesn't have is skipped. Name and MaxHealth match, so they're read."),
            new PredictQuestion(
                """"
                using System.Text.Json;

                string json = """{ "Name": "Ghoul", "Health": 75 }""";
                MonsterRow? row = JsonSerializer.Deserialize<MonsterRow>(json);
                Console.WriteLine($"{row?.Name}: {row?.MaxHealth}");

                public record MonsterRow(string Name, int MaxHealth);
                """",
                "What does this print?",
                ["Ghoul: 0", "Ghoul: 75", "It throws a JsonException", "Ghoul: "],
                0,
                "Health isn't MaxHealth, so it's skipped, and MaxHealth gets the default for an int. No error: that's why loading code checks values."),
            new PredictQuestion(
                """"
                using System.Text.Json;

                string modFile = """[ { "Name": "Ghoul", "MaxHealth": 75 """;
                int loaded = 0;
                try
                {
                    List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(modFile) ?? [];
                    loaded = rows.Count;
                }
                catch (JsonException)
                {
                    Console.WriteLine("The mod is broken.");
                }

                Console.WriteLine($"Loaded {loaded}.");

                public record MonsterRow(string Name, int MaxHealth);
                """",
                "What does this print?",
                ["The mod is broken., then Loaded 0.", "Loaded 1.", "The mod is broken., then Loaded 1.", "It stops with an unhandled JsonException"],
                0,
                "The text ends before the object and the array are closed, so Deserialize throws. The catch handles it, and loaded is still 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.7.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the rows",
                Prompt = """
                    The rows list is always empty, so nothing is made from the file. Fill it from the JSON with `JsonSerializer.Deserialize<List<MonsterRow>>(json)`, turning a null into an empty list with `?? []`, so it logs:

                    ```text
                    Cellar Rat: 40 health, hits for 6
                    Giant Rat: 90 health, hits for 9
                    ```
                    """,
                StarterCode = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    string json = """
                        [
                          { "Name": "Cellar Rat", "MaxHealth": 40, "Hit": 6 },
                          { "Name": "Giant Rat", "MaxHealth": 90, "Hit": 9 }
                        ]
                        """;
                    List<MonsterRow> rows = [];
                    foreach (MonsterRow row in rows)
                    {
                        MonsterDefinition definition = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit);
                        Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}");
                    }

                    public record MonsterRow(string Name, int MaxHealth, int Hit);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """",
                ExpectedOutput = "Cellar Rat: 40 health, hits for 6\nGiant Rat: 90 health, hits for 9",
                MustContain = ["JsonSerializer.Deserialize<List<MonsterRow>>(json)", "MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit)"],
                Hint = "Only the line that makes `rows` changes. The type argument says what to build: a list of rows.",
                Solution = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    string json = """
                        [
                          { "Name": "Cellar Rat", "MaxHealth": 40, "Hit": 6 },
                          { "Name": "Giant Rat", "MaxHealth": 90, "Hit": 9 }
                        ]
                        """;
                    List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(json) ?? [];
                    foreach (MonsterRow row in rows)
                    {
                        MonsterDefinition definition = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit);
                        Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}");
                    }

                    public record MonsterRow(string Name, int MaxHealth, int Hit);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "5.7.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The marsh in a file",
                Prompt = """"
                    Write a program with a record `MonsterRow(string Name, int MaxHealth, int Hit)` and a read-only `MonsterDefinition` with a static `MakeAsset(string assetName, int maxHealth, int hit)`. Standing in for a modder, write this text to a file called `marsh.json` with File.WriteAllText:

                    ```text
                    [
                      { "Name": "Marsh Lurker", "MaxHealth": 70, "Hit": 11 },
                      { "Name": "Bog Hag", "MaxHealth": 85, "Hit": 12 }
                    ]
                    ```

                    Then read it back with File.ReadAllText, deserialize it into a `List<MonsterRow>`, make a definition from each row, log each, and say how many were loaded:

                    ```text
                    Marsh Lurker: 70 health, hits for 11
                    Bog Hag: 85 health, hits for 12
                    Loaded 2 monsters from marsh.json.
                    ```
                    """",
                ExpectedOutput = "Marsh Lurker: 70 health, hits for 11\nBog Hag: 85 health, hits for 12\nLoaded 2 monsters from marsh.json.",
                MustContain = ["public record MonsterRow(string Name, int MaxHealth, int Hit);", "File.WriteAllText(\"marsh.json\"", "File.ReadAllText(\"marsh.json\")", "JsonSerializer.Deserialize<List<MonsterRow>>(", "MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit)"],
                MustNotContain = ["Loaded 2", "70 health"],
                Hint = "Keep the text in a raw string, as in the lesson. After the loop, `rows.Count` is how many were loaded.",
                Solution = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    File.WriteAllText("marsh.json", """
                        [
                          { "Name": "Marsh Lurker", "MaxHealth": 70, "Hit": 11 },
                          { "Name": "Bog Hag", "MaxHealth": 85, "Hit": 12 }
                        ]
                        """);

                    List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(File.ReadAllText("marsh.json")) ?? [];
                    foreach (MonsterRow row in rows)
                    {
                        MonsterDefinition definition = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit);
                        Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}");
                    }

                    Debug.Log($"Loaded {rows.Count} monsters from marsh.json.");

                    public record MonsterRow(string Name, int MaxHealth, int Hit);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "5.7.6.e3",
                Tier = ExerciseTier.Core,
                Title = "One asset, one file",
                Prompt = """"
                    Write a record `MonsterRow(string Name, int MaxHealth, int Hit)` and a read-only `MonsterDefinition` with a static `MakeAsset(string assetName, int maxHealth, int hit)`. Make a `Grey Wolf` (60, 9) with MakeAsset, standing for an asset made in the Editor. Make a second definition from this mod file's text, deserialized into one MonsterRow, using `?? throw new JsonException("The mod file holds no monster.")`:

                    ```text
                    { "Name": "Cave Bear", "MaxHealth": 110, "Hit": 14 }
                    ```

                    A game object called `Bestiary` holds a `Bestiary` script with a public array `Entries`, filled with both. Its Start logs each entry the same way:

                    ```text
                    Grey Wolf: 60 health, hits for 9
                    Cave Bear: 110 health, hits for 14
                    ```
                    """",
                ExpectedOutput = "Grey Wolf: 60 health, hits for 9\nCave Bear: 110 health, hits for 14",
                MustContain = ["JsonSerializer.Deserialize<MonsterRow>(", "?? throw new JsonException(", "MonsterDefinition.MakeAsset(\"Grey Wolf\", 60, 9)", "public MonsterDefinition[] Entries", "foreach (MonsterDefinition"],
                MustNotContain = ["Bear: 110", "hits for 14"],
                Hint = "A single-line raw string holds the file: `string modFile = \"\"\"{ \"Name\": \"Cave Bear\", ... }\"\"\";`. The Bestiary never needs to know which entry came from where.",
                Solution = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    MonsterDefinition greyWolf = MonsterDefinition.MakeAsset("Grey Wolf", 60, 9);
                    string modFile = """{ "Name": "Cave Bear", "MaxHealth": 110, "Hit": 14 }""";
                    MonsterRow row = JsonSerializer.Deserialize<MonsterRow>(modFile)
                        ?? throw new JsonException("The mod file holds no monster.");
                    MonsterDefinition caveBear = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit);

                    Bestiary bestiary = new GameObject("Bestiary").AddComponent<Bestiary>();
                    bestiary.Entries = [greyWolf, caveBear];
                    Application.Run();

                    public record MonsterRow(string Name, int MaxHealth, int Hit);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : MonoBehaviour
                    {
                        public MonsterDefinition[] Entries = [];

                        void Start()
                        {
                            foreach (MonsterDefinition entry in Entries)
                            {
                                Debug.Log($"{entry.name}: {entry.MaxHealth} health, hits for {entry.Hit}");
                            }
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "5.7.6.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: wares from a file",
                Prompt = """"
                    Without looking back, write a record `ItemRow(string Name, int Price)` and a read-only `ItemDefinition` with a private serialized price (starting at 1), a read-only `Price` and a static `MakeAsset(string assetName, int price)`. Deserialize this text into a `List<ItemRow>`, make a definition from each row, and log each:

                    ```text
                    [
                      { "Name": "Iron Sword", "Price": 12 },
                      { "Name": "Healing Draught", "Price": 4 },
                      { "Name": "Coil of Rope", "Price": 2 }
                    ]
                    ```

                    ```text
                    - Iron Sword: 12 gold
                    - Healing Draught: 4 gold
                    - Coil of Rope: 2 gold
                    ```
                    """",
                ExpectedOutput = "- Iron Sword: 12 gold\n- Healing Draught: 4 gold\n- Coil of Rope: 2 gold",
                MustContain = ["record ItemRow(string Name, int Price)", "JsonSerializer.Deserialize<List<ItemRow>>(", "ItemDefinition.MakeAsset(row.Name, row.Price)", "public int Price => "],
                MustNotContain = ["12 gold", "- Iron Sword"],
                Hint = "The same three steps as the monsters: text, rows, definitions. Remember `using System.Text.Json;` at the top.",
                Solution = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    string json = """
                        [
                          { "Name": "Iron Sword", "Price": 12 },
                          { "Name": "Healing Draught", "Price": 4 },
                          { "Name": "Coil of Rope", "Price": 2 }
                        ]
                        """;
                    List<ItemRow> rows = JsonSerializer.Deserialize<List<ItemRow>>(json) ?? [];
                    foreach (ItemRow row in rows)
                    {
                        ItemDefinition item = ItemDefinition.MakeAsset(row.Name, row.Price);
                        Debug.Log($"- {item.name}: {item.Price} gold");
                    }

                    public record ItemRow(string Name, int Price);

                    public class ItemDefinition : ScriptableObject
                    {
                        [SerializeField] private int _price = 1;

                        public int Price => _price;

                        public static ItemDefinition MakeAsset(string assetName, int price)
                        {
                            ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
                            definition.name = assetName;
                            definition._price = price;
                            return definition;
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "5.7.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A broken mod file",
                Prompt = """"
                    Write a record `MonsterRow(string Name, int MaxHealth)` and a read-only `MonsterDefinition` with a static `MakeAsset(string assetName, int maxHealth)`. Start a `List<MonsterDefinition>` with the game's own `Grey Wolf` (60) and `Cave Bear` (110). Then try to load a mod's monsters from this text, which is broken, and add them to the list:

                    ```text
                    [ { "Name": "Ghoul", "MaxHealth": 75, "Hit": } ]
                    ```

                    Catch the JsonException and log a warning with Debug.LogWarning, then log the whole bestiary:

                    ```text
                    The mod file is broken, so it's left out.
                    Grey Wolf: 60 health
                    Cave Bear: 110 health
                    ```
                    """",
                ExpectedOutput = "The mod file is broken, so it's left out.\nGrey Wolf: 60 health\nCave Bear: 110 health",
                MustContain = ["List<MonsterDefinition>", "try", "catch (JsonException)", "Debug.LogWarning(", "JsonSerializer.Deserialize<List<MonsterRow>>("],
                MustNotContain = ["60 health", "110 health"],
                Hint = "Put the deserializing and the adding inside the try, so nothing from a broken file gets in. The log of the bestiary goes after the catch.",
                Solution = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    List<MonsterDefinition> bestiary =
                    [
                        MonsterDefinition.MakeAsset("Grey Wolf", 60),
                        MonsterDefinition.MakeAsset("Cave Bear", 110),
                    ];

                    string modFile = """[ { "Name": "Ghoul", "MaxHealth": 75, "Hit": } ]""";
                    try
                    {
                        List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(modFile) ?? [];
                        foreach (MonsterRow row in rows)
                        {
                            bestiary.Add(MonsterDefinition.MakeAsset(row.Name, row.MaxHealth));
                        }
                    }
                    catch (JsonException)
                    {
                        Debug.LogWarning("The mod file is broken, so it's left out.");
                    }

                    foreach (MonsterDefinition entry in bestiary)
                    {
                        Debug.Log($"{entry.name}: {entry.MaxHealth} health");
                    }

                    public record MonsterRow(string Name, int MaxHealth);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "5.7.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A file for modders to start from",
                Prompt = """
                    Modders need an example to copy. Write a record `MonsterRow(string Name, int MaxHealth, int Hit)` and a read-only `MonsterDefinition` with a static `MakeAsset(string assetName, int maxHealth, int hit)`. Make the game's own `Grey Wolf` (60, 9) and `Cave Bear` (110, 14) in an array. Turn them into rows with LINQ's Select and ToList (lesson 3.8.3), serialize the rows, and write them to `bestiary.json`. Then log the file's text and how many monsters it holds:

                    ```text
                    [{"Name":"Grey Wolf","MaxHealth":60,"Hit":9},{"Name":"Cave Bear","MaxHealth":110,"Hit":14}]
                    Wrote 2 monsters to bestiary.json.
                    ```
                    """,
                ExpectedOutput = "[{\"Name\":\"Grey Wolf\",\"MaxHealth\":60,\"Hit\":9},{\"Name\":\"Cave Bear\",\"MaxHealth\":110,\"Hit\":14}]\nWrote 2 monsters to bestiary.json.",
                MustContain = [".Select(", "new MonsterRow(", "JsonSerializer.Serialize(", "File.WriteAllText(\"bestiary.json\"", "File.ReadAllText(\"bestiary.json\")"],
                MustNotContain = ["\"Grey Wolf\",\"MaxHealth\"", "Wrote 2"],
                Hint = "`List<MonsterRow> rows = definitions.Select(d => new MonsterRow(d.name, d.MaxHealth, d.Hit)).ToList();`. A record's properties are written in the order its parameters are declared.",
                Solution = """
                    using System.Text.Json;
                    using Sharpen.Engine;

                    MonsterDefinition[] definitions =
                    [
                        MonsterDefinition.MakeAsset("Grey Wolf", 60, 9),
                        MonsterDefinition.MakeAsset("Cave Bear", 110, 14),
                    ];
                    List<MonsterRow> rows = definitions.Select(d => new MonsterRow(d.name, d.MaxHealth, d.Hit)).ToList();
                    File.WriteAllText("bestiary.json", JsonSerializer.Serialize(rows));
                    Debug.Log(File.ReadAllText("bestiary.json"));
                    Debug.Log($"Wrote {rows.Count} monsters to bestiary.json.");

                    public record MonsterRow(string Name, int MaxHealth, int Hit);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The modder says hp",
                Prompt = """
                    A modder's file says `"hp"` where the game says MaxHealth, so every monster loads with 0 health. Don't change the file: keep the record's MaxHealth, and give it the file's name with `[property: JsonPropertyName("hp")]` (lesson 4.8.5), which needs `using System.Text.Json.Serialization;`. Then it logs:

                    ```text
                    Ghoul: 75 health, hits for 11
                    Mire Hound: 55 health, hits for 8
                    ```
                    """,
                StarterCode = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    string modFile = """
                        [
                          { "Name": "Ghoul", "hp": 75, "Hit": 11 },
                          { "Name": "Mire Hound", "hp": 55, "Hit": 8 }
                        ]
                        """;
                    List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(modFile) ?? [];
                    foreach (MonsterRow row in rows)
                    {
                        MonsterDefinition definition = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit);
                        Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}");
                    }

                    public record MonsterRow(string Name, int MaxHealth, int Hit);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """",
                ExpectedOutput = "Ghoul: 75 health, hits for 11\nMire Hound: 55 health, hits for 8",
                MustContain = ["using System.Text.Json.Serialization;", "[property: JsonPropertyName(\"hp\")] int MaxHealth", "\"hp\": 75"],
                MustNotContain = ["\"MaxHealth\": 75"],
                Hint = "The attribute goes on the record's parameter, in front of its type: `public record MonsterRow(string Name, [property: JsonPropertyName(\"hp\")] int MaxHealth, int Hit);`.",
                Solution = """"
                    using System.Text.Json;
                    using System.Text.Json.Serialization;
                    using Sharpen.Engine;

                    string modFile = """
                        [
                          { "Name": "Ghoul", "hp": 75, "Hit": 11 },
                          { "Name": "Mire Hound", "hp": 55, "Hit": 8 }
                        ]
                        """;
                    List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(modFile) ?? [];
                    foreach (MonsterRow row in rows)
                    {
                        MonsterDefinition definition = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit);
                        Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}");
                    }

                    public record MonsterRow(string Name, [property: JsonPropertyName("hp")] int MaxHealth, int Hit);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """",
            },
            new Exercise
            {
                Id = "5.7.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The game's own, and a mod's",
                Prompt = """"
                    Write a record `MonsterRow(string Name, int MaxHealth)` and a read-only `MonsterDefinition` with a static `MakeAsset(string assetName, int maxHealth)`. Start a `List<MonsterDefinition>` with the game's own `Cave Bear` (110), `Cellar Rat` (40) and `Grey Wolf` (60). Then load a mod's monsters from this text:

                    ```text
                    [
                      { "Name": "Ghoul", "MaxHealth": 75 },
                      { "Name": "Paper Ghost", "MaxHealth": 0 }
                    ]
                    ```

                    A row whose MaxHealth isn't above 0 is skipped with a warning; the rest join the list. Then log how many there are, and each one from weakest to toughest, using OrderBy:

                    ```text
                    Skipped Paper Ghost: its health must be above 0.
                    The bestiary has 4 monsters:
                    - Cellar Rat: 40 health
                    - Grey Wolf: 60 health
                    - Ghoul: 75 health
                    - Cave Bear: 110 health
                    ```
                    """",
                ExpectedOutput = "Skipped Paper Ghost: its health must be above 0.\nThe bestiary has 4 monsters:\n- Cellar Rat: 40 health\n- Grey Wolf: 60 health\n- Ghoul: 75 health\n- Cave Bear: 110 health",
                MustContain = ["List<MonsterDefinition>", "JsonSerializer.Deserialize<List<MonsterRow>>(", "Debug.LogWarning(", ".OrderBy("],
                MustNotContain = ["4 monsters", "- Cellar Rat"],
                Hint = "In the loop over the rows, `if (row.MaxHealth <= 0)` warns and `continue`s (lesson 1.5.6). `bestiary.OrderBy(d => d.MaxHealth)` gives them weakest first.",
                Solution = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    List<MonsterDefinition> bestiary =
                    [
                        MonsterDefinition.MakeAsset("Cave Bear", 110),
                        MonsterDefinition.MakeAsset("Cellar Rat", 40),
                        MonsterDefinition.MakeAsset("Grey Wolf", 60),
                    ];

                    string modFile = """
                        [
                          { "Name": "Ghoul", "MaxHealth": 75 },
                          { "Name": "Paper Ghost", "MaxHealth": 0 }
                        ]
                        """;
                    List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(modFile) ?? [];
                    foreach (MonsterRow row in rows)
                    {
                        if (row.MaxHealth <= 0)
                        {
                            Debug.LogWarning($"Skipped {row.Name}: its health must be above 0.");
                            continue;
                        }

                        bestiary.Add(MonsterDefinition.MakeAsset(row.Name, row.MaxHealth));
                    }

                    Debug.Log($"The bestiary has {bestiary.Count} monsters:");
                    foreach (MonsterDefinition entry in bestiary.OrderBy(d => d.MaxHealth))
                    {
                        Debug.Log($"- {entry.name}: {entry.MaxHealth} health");
                    }

                    public record MonsterRow(string Name, int MaxHealth);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }
                    """",
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.7.6.pc1",
                Title = "Read monsters with JsonUtility",
                Steps = """
                    1. Open Practice. In the Project window, right-click Assets, choose Create > Folder, and name it StreamingAssets, spelled exactly so.
                    2. Right-click StreamingAssets and choose Show in Explorer. In File Explorer, open StreamingAssets, right-click an empty space, choose New > Text Document, and name it monsters.json. Open it in Notepad, type the first block below into it, and save.
                    3. Make a MonoBehaviour Script called MonsterFile, replace its code with the second block, and save. Its two classes are plain [System.Serializable] classes, the shape of the file, so they needn't match the file's name.
                    4. Make a MonoBehaviour Script called MonsterFileReader with the third block, and save. Check the Console window has no red errors.
                    5. Choose GameObject > Create Empty, name it Monster File Reader, and add the MonsterFileReader script. Save the scene, press Play, read the Console window, and stop.

                    ```text
                    {
                      "Monsters": [
                        { "Name": "Marsh Lurker", "MaxHealth": 70, "Hit": 11 },
                        { "Name": "Bog Hag", "MaxHealth": 85, "Hit": 12 }
                      ]
                    }
                    ```

                    ```
                    [System.Serializable]
                    public class MonsterRow
                    {
                        public string Name;
                        public int MaxHealth;
                        public int Hit;
                    }

                    [System.Serializable]
                    public class MonsterFile
                    {
                        public MonsterRow[] Monsters;
                    }
                    ```

                    ```
                    using System.IO;
                    using UnityEngine;

                    public class MonsterFileReader : MonoBehaviour
                    {
                        void Start()
                        {
                            string path = Path.Combine(Application.streamingAssetsPath, "monsters.json");
                            if (!File.Exists(path))
                            {
                                Debug.LogError($"There's no monster file at {path}.");
                                return;
                            }

                            MonsterFile file = JsonUtility.FromJson<MonsterFile>(File.ReadAllText(path));
                            foreach (MonsterRow row in file.Monsters)
                            {
                                Debug.Log($"{row.Name}: {row.MaxHealth} health, hits for {row.Hit}");
                            }

                            Debug.Log($"Read {file.Monsters.Length} monsters with JsonUtility.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `Marsh Lurker: 70 health, hits for 11`, `Bog Hag: 85 health, hits for 12` and `Read 2 monsters with JsonUtility.`, among your earlier Practice lines. The file is an object holding the array, because JsonUtility can't read an array on its own, and the classes have public fields, because JsonUtility, like the Inspector, reads fields, not properties.
                    """,
                Troubleshooting = """
                    - The red `There's no monster file at`: the folder isn't called StreamingAssets, or the file is really monsters.json.txt. In File Explorer, choose View > Show > File name extensions, and take off the .txt.
                    - A red ArgumentException mentioning a JSON parse error: the text isn't valid JSON. Check every quote, comma and bracket against the block above.
                    - Every value is 0 or empty: a name in the file doesn't match its field exactly, capitals included, such as `maxHealth` for MaxHealth.
                    """,
            },
            new PcTask
            {
                Id = "5.7.6.pc2",
                Title = "A new monster, no new code",
                Steps = """
                    1. Open monsters.json in Notepad again. After the Bog Hag's line, add a comma, then a new line for a third monster, as below, and save.
                    2. Switch back to Unity without changing any script. Press Play, read the Console window, and stop.

                    ```text
                        { "Name": "Mire Hound", "MaxHealth": 55, "Hit": 8 }
                    ```
                    """,
                Expected = """
                    The Console window shows the Marsh Lurker and the Bog Hag as before, then `Mire Hound: 55 health, hits for 8` and `Read 3 monsters with JsonUtility.`. Nothing was compiled: the game read the changed file as it started, which is exactly what a player's mod would do to your built game.
                    """,
                Troubleshooting = """
                    - A red ArgumentException mentioning a JSON parse error: the comma after the Bog Hag's line is missing, or there's one after the Mire Hound's. JSON wants a comma between items and none after the last.
                    - Still only 2 monsters: the file wasn't saved, or you edited a different copy. Open the one in Assets/StreamingAssets.
                    - The Mire Hound has 0 health: check `"MaxHealth"` is spelled exactly as the field.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.7.6.d1",
                Prompt = """
                    The mod file is broken, and instead of warning, the program stops with an unhandled JsonException: the catch is for the wrong kind of exception. Fix it so it logs:

                    ```text
                    The mod file is broken, so it's left out.
                    Grey Wolf: 60 health
                    ```
                    """,
                BrokenCode = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    List<MonsterDefinition> bestiary = [MonsterDefinition.MakeAsset("Grey Wolf", 60)];
                    string modFile = """[ { "Name": "Ghoul", "MaxHealth": 75 }, ]""";
                    try
                    {
                        List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(modFile) ?? [];
                        foreach (MonsterRow row in rows)
                        {
                            bestiary.Add(MonsterDefinition.MakeAsset(row.Name, row.MaxHealth));
                        }
                    }
                    catch (FileNotFoundException)
                    {
                        Debug.LogWarning("The mod file is broken, so it's left out.");
                    }

                    foreach (MonsterDefinition entry in bestiary)
                    {
                        Debug.Log($"{entry.name}: {entry.MaxHealth} health");
                    }

                    public record MonsterRow(string Name, int MaxHealth);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }
                    """",
                ExpectedOutput = "The mod file is broken, so it's left out.\nGrey Wolf: 60 health",
                Hint = "A file that's there but isn't valid JSON doesn't throw a FileNotFoundException. Which exception does Deserialize throw?",
                Solution = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    List<MonsterDefinition> bestiary = [MonsterDefinition.MakeAsset("Grey Wolf", 60)];
                    string modFile = """[ { "Name": "Ghoul", "MaxHealth": 75 }, ]""";
                    try
                    {
                        List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(modFile) ?? [];
                        foreach (MonsterRow row in rows)
                        {
                            bestiary.Add(MonsterDefinition.MakeAsset(row.Name, row.MaxHealth));
                        }
                    }
                    catch (JsonException)
                    {
                        Debug.LogWarning("The mod file is broken, so it's left out.");
                    }

                    foreach (MonsterDefinition entry in bestiary)
                    {
                        Debug.Log($"{entry.name}: {entry.MaxHealth} health");
                    }

                    public record MonsterRow(string Name, int MaxHealth);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }
                    """",
            },
            new DebugDrill
            {
                Id = "5.7.6.d2",
                Prompt = """
                    The file is right, but this logs `Grey Wolf: 9 health, hits for 60`. Fix it so it logs:

                    ```text
                    Grey Wolf: 60 health, hits for 9
                    ```
                    """,
                BrokenCode = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    string json = """[ { "Name": "Grey Wolf", "MaxHealth": 60, "Hit": 9 } ]""";
                    List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(json) ?? [];
                    foreach (MonsterRow row in rows)
                    {
                        MonsterDefinition definition = MonsterDefinition.MakeAsset(row.Name, row.Hit, row.MaxHealth);
                        Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}");
                    }

                    public record MonsterRow(string Name, int MaxHealth, int Hit);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """",
                ExpectedOutput = "Grey Wolf: 60 health, hits for 9",
                Hint = "Read MakeAsset's parameters in order, then the arguments the loop passes it.",
                Solution = """"
                    using System.Text.Json;
                    using Sharpen.Engine;

                    string json = """[ { "Name": "Grey Wolf", "MaxHealth": 60, "Hit": 9 } ]""";
                    List<MonsterRow> rows = JsonSerializer.Deserialize<List<MonsterRow>>(json) ?? [];
                    foreach (MonsterRow row in rows)
                    {
                        MonsterDefinition definition = MonsterDefinition.MakeAsset(row.Name, row.MaxHealth, row.Hit);
                        Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}");
                    }

                    public record MonsterRow(string Name, int MaxHealth, int Hit);

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """",
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Emberfall's own monsters, made and tuned in the Editor: assets or JSON?",
                null,
                ["ScriptableObject assets: the Inspector, checked links and no loading code", "JSON files, so everything is the same", "Constants in a script", "A prefab for each monster, with the numbers in its script"],
                0,
                "Content you make yourself in the Editor is easiest and safest as assets."),
            new QuizQuestion(
                "Players should be able to add their own monsters. Where do those come from?",
                null,
                ["JSON files the game reads as it starts, turned into the same definitions", "New ScriptableObject assets they make in the Editor", "A setting in the Inspector", "Nowhere: built games can't be changed"],
                0,
                "Players don't have your Editor, but they can write a text file. Turning it into definitions lets every script treat it like your own content."),
            new QuizQuestion(
                "What is JsonUtility?",
                null,
                ["Unity's own older, smaller JSON tool, which reads and writes fields of serializable classes by the Inspector's rules", "A part of System.Text.Json", "A Unity window for editing JSON", "A tool that only works in built games"],
                0,
                "It sees what the Inspector sees: public and [SerializeField] fields, not properties. It can't read an array on its own, only an object holding one."),
            new QuizQuestion(
                "Why catch JsonException when loading a mod's file?",
                null,
                ["A mod's file can be broken, and an uncaught exception would stop the loading", "JsonSerializer always throws one", "To make the file load faster", "Because Unity requires it"],
                0,
                "Files from outside can be anything. Catch the exception where you load, warn, and carry on without the broken file."),
            new QuizQuestion(
                "A record has MaxHealth, and the JSON says \"Health\": 75. What does System.Text.Json do?",
                null,
                ["Skips Health and leaves MaxHealth at 0, with no error", "Throws a JsonException", "Puts 75 in MaxHealth, as the names are close", "Asks which property you meant"],
                0,
                "Names must match exactly, unless you rename with JsonPropertyName or change the options (lesson 4.8.4)."),
        ],
        RecapCards =
        [
            new RecapCard("5.7.6.c1", "When are ScriptableObject assets the right home for content?", "When you make it in the Editor: the Inspector fills it in, links are checked, it's built into the game, and there's no loading code."),
            new RecapCard("5.7.6.c2", "When are JSON files the right home for content?", "When it must change outside the Editor: players and their mods, or data from a spreadsheet. The game reads the files as it runs."),
            new RecapCard("5.7.6.c3", "What is a mod?", "A change to a game made by its players, such as new monsters or items, usually by adding or changing files the game reads."),
            new RecapCard("5.7.6.c4", "Which JSON tool should Unity scripts use?", "JsonUtility, Unity's own, until Unity's docs for your version say System.Text.Json works there. It reads fields, not properties, and needs an object around an array."),
        ],
    };

    private static LessonContent EventChannelsAsAssets() => new()
    {
        LessonId = "5.7.7",
        Concept = """
            When the hero slays a wolf, plenty of the game wants to know: the quest log counts it, the codex fills in a page, the bard starts a song. Lesson 5.4.10 gave the thing with news a C# **event** for others to subscribe to. But then every listener needs a reference to that wolf, and the wolves are spawned while the game plays, so the listeners can't be linked to them in the Inspector. A static event, like lesson 5.4.5's Alarm, works, but it's **global state**: any script can reach it, and nothing in the Inspector shows who uses it.

            An **event channel** is a ScriptableObject asset holding an event, so scripts can raise it and listen to it without knowing about each other. Whatever slays a monster links the Monster Slain channel and raises it; the quest log links the same channel and listens. Neither knows the other exists. The channel is where they meet.

            **Why you'd want it.** You can add a listener without touching anything that raises the news, and the other way round. Something spawned mid-game can raise the channel without anyone holding a reference to it. And every link shows in the Inspector, where you can see which scripts use which channel.

            Think of the notice board in a market square. A hunter pins up "a wolf is slain", and whoever reads the board hears of it: the quest giver, the tanner, the bard. The hunter needn't know any of them, and they needn't know her.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
            slain.name = "Monster Slain";

            GameObject logObject = new GameObject("Quest Log");
            logObject.SetActive(false);
            QuestLog log = logObject.AddComponent<QuestLog>();
            log.Channel = slain;
            logObject.SetActive(true);

            Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
            ayla.Channel = slain;
            Application.Run();

            public class MonsterSlainChannel : ScriptableObject
            {
                public event Action<string>? Raised;

                public void Raise(string monsterName)
                {
                    Raised?.Invoke(monsterName);
                }
            }

            public class QuestLog : MonoBehaviour
            {
                public MonsterSlainChannel? Channel;

                void OnEnable()
                {
                    if (Channel != null)
                    {
                        Channel.Raised += OnMonsterSlain;
                    }
                }

                void OnDisable()
                {
                    if (Channel != null)
                    {
                        Channel.Raised -= OnMonsterSlain;
                    }
                }

                private void OnMonsterSlain(string monsterName)
                {
                    Debug.Log($"Quest log: a {monsterName} is slain.");
                }
            }

            public class Hunter : MonoBehaviour
            {
                public MonsterSlainChannel? Channel;

                void Start()
                {
                    if (Channel == null)
                    {
                        Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                        return;
                    }

                    Debug.Log($"{name} slays a Grey Wolf.");
                    Channel.Raise("Grey Wolf");
                }
            }
            ```

            ```text
            Ayla slays a Grey Wolf.
            Quest log: a Grey Wolf is slain.
            ```

            **Piece by piece:**

            - `MonsterSlainChannel` is a ScriptableObject holding an event (unit 3.7). Its type, `Action<string>` (lesson 3.5.4), carries the slain monster's name to every listener.
            - `Raise` calls the event with `?.Invoke`, so a channel nobody is listening to does nothing. Only code inside the class can call the event itself, so Raise is how everyone else raises it.
            - QuestLog subscribes in OnEnable and unsubscribes in OnDisable (lesson 5.4.5), so it hears the channel exactly while it's switched on.
            - Hunter raises the channel. It never mentions a quest log.
            - Both scripts link the same asset, as you'd drag the Monster Slain asset onto both of their boxes in the Inspector.

            **On your phone.** In Unity, the Inspector links the channel before Awake and OnEnable. Your phone's set-up lines link after AddComponent, which has already run OnEnable on an active game object, too early to subscribe. So the set-up lines switch the game object off first, add the script, link the channel, and switch it on again: Awake and OnEnable wait until it's active (lesson 5.4.2), and then the link is there, as it would be in Unity.

            **Unsubscribe, always.** The channel is an asset, so it outlives every scene. A listener that never unsubscribes stays on the channel's list after its game object is destroyed, and the next Raise still calls it: a **memory leak** (lesson 3.7.6), and a quest log that's gone, still counting wolves. Every += in OnEnable has its -= in OnDisable.

            **The rules:**

            1. An event channel is a ScriptableObject with an event and a method that raises it.
            2. Whatever raises the news and whatever listens each link the same channel asset.
            3. Listeners subscribe in OnEnable and unsubscribe in OnDisable.
            4. Raise with `?.Invoke`, so a channel with no listeners is fine.
            5. On your phone, link a listener's channel while its game object is switched off.

            **Common mistakes:**

            - Subscribing without unsubscribing. A destroyed listener still hears every Raise.
            - On your phone, linking a listener after AddComponent on an active game object. Its OnEnable ran with no channel, so it never hears anything.
            - Invoking the event from another class: `slain.Raised?.Invoke("Grey Wolf");` in Hunter is **CS0070**, The event 'MonsterSlainChannel.Raised' can only appear on the left hand side of += or -= (except when used from within the type 'MonsterSlainChannel'). Call Raise.
            - Making a channel for each listener. A channel is for one kind of news, however many hear it.
            """,
        UnderTheHood = """
            **Who's listening.** The event inside the channel is a **multicast delegate** (lesson 3.5.7): Raise calls each subscribed method in the order they subscribed, one after another, before Raise returns. Delegates aren't serialized, so the listeners aren't saved in the asset, and the Inspector doesn't show them.

            **One class per kind of news.** A channel for slain monsters carries a name; one for gold could carry an int; a plain one, with `Action` and no data, suits news like "the door is open". Each is a small class of its own, so the Inspector only lets you link the right kind. Unit 6.7 builds a whole game's messaging, including an event bus, from ideas like these.

            **UnityEvent.** Unity has its own kind of event, which unit 5.9 meets on buttons, and some channels use it so that listeners can be linked in the Inspector too. This unit's channels use the C# events you already know.

            **Why not a static event?** A static event is one per program: every script uses the same one, and a test can't give a script a different one. A channel is an asset, so a script uses whichever one its field links, and a test can make its own channel with CreateInstance and link that instead.
            """,
        Examples =
        [
            new WorkedExample(
                "A wolf slain, a log that hears",
                """
                using Sharpen.Engine;

                MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                slain.name = "Monster Slain";

                GameObject logObject = new GameObject("Quest Log");
                logObject.SetActive(false);
                QuestLog log = logObject.AddComponent<QuestLog>();
                log.Channel = slain;
                logObject.SetActive(true);

                Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                ayla.Channel = slain;
                Application.Run();

                public class MonsterSlainChannel : ScriptableObject
                {
                    public event Action<string>? Raised;

                    public void Raise(string monsterName)
                    {
                        Raised?.Invoke(monsterName);
                    }
                }

                public class QuestLog : MonoBehaviour
                {
                    public MonsterSlainChannel? Channel;

                    void OnEnable()
                    {
                        if (Channel != null)
                        {
                            Channel.Raised += OnMonsterSlain;
                        }
                    }

                    void OnDisable()
                    {
                        if (Channel != null)
                        {
                            Channel.Raised -= OnMonsterSlain;
                        }
                    }

                    private void OnMonsterSlain(string monsterName)
                    {
                        Debug.Log($"Quest log: a {monsterName} is slain.");
                    }
                }

                public class Hunter : MonoBehaviour
                {
                    public MonsterSlainChannel? Channel;

                    void Start()
                    {
                        if (Channel == null)
                        {
                            Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} slays a Grey Wolf.");
                        Channel.Raise("Grey Wolf");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla slays a Grey Wolf.
                Quest log: a Grey Wolf is slain.
                ```

                The quest log subscribes as it's switched on, during the set-up lines. When Ayla's Start raises the channel, the channel calls the log's method straight away, so its line follows hers. As the game ends, everything is switched off, so the log's OnDisable unsubscribes, quietly.

                **Try this:** take out `logObject.SetActive(false);`. Now the log's OnEnable runs inside AddComponent, before the channel is linked, so it never subscribes, and only Ayla's line appears.
                """),
            new WorkedExample(
                "Two listeners, one raiser",
                """
                using Sharpen.Engine;

                MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                slain.name = "Monster Slain";
                MakeListener<QuestLog>("Quest Log", slain);
                MakeListener<Codex>("Codex", slain);
                Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                ayla.Channel = slain;
                Application.Run();

                void MakeListener<T>(string objectName, MonsterSlainChannel channel) where T : Listener
                {
                    GameObject listenerObject = new GameObject(objectName);
                    listenerObject.SetActive(false);
                    listenerObject.AddComponent<T>().Channel = channel;
                    listenerObject.SetActive(true);
                }

                public class MonsterSlainChannel : ScriptableObject
                {
                    public event Action<string>? Raised;

                    public void Raise(string monsterName)
                    {
                        Raised?.Invoke(monsterName);
                    }
                }

                public abstract class Listener : MonoBehaviour
                {
                    public MonsterSlainChannel? Channel;

                    void OnEnable()
                    {
                        if (Channel != null)
                        {
                            Channel.Raised += OnMonsterSlain;
                        }
                    }

                    void OnDisable()
                    {
                        if (Channel != null)
                        {
                            Channel.Raised -= OnMonsterSlain;
                        }
                    }

                    protected abstract void OnMonsterSlain(string monsterName);
                }

                public class QuestLog : Listener
                {
                    protected override void OnMonsterSlain(string monsterName)
                    {
                        Debug.Log($"Quest log: a {monsterName} is slain.");
                    }
                }

                public class Codex : Listener
                {
                    protected override void OnMonsterSlain(string monsterName)
                    {
                        Debug.Log($"Codex: a page on the {monsterName} fills in.");
                    }
                }

                public class Hunter : MonoBehaviour
                {
                    public MonsterSlainChannel? Channel;

                    void Start()
                    {
                        if (Channel == null)
                        {
                            Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} slays a Barrow Wight.");
                        Channel.Raise("Barrow Wight");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla slays a Barrow Wight.
                Quest log: a Barrow Wight is slain.
                Codex: a page on the Barrow Wight fills in.
                ```

                Two listeners, and the hunter's code is exactly what it was with one. They share their subscribing in an abstract base class (lesson 2.8.7), and a generic method (lesson 2.13.2) does the switching off and on for each. The quest log subscribed first, so it hears first: a multicast delegate calls its methods in the order they were added.

                **Try this:** add a third listener, a Bard, that logs `Bard: a song about the Barrow Wight.`. One class and one MakeListener line; the hunter doesn't change.
                """),
            new WorkedExample(
                "Switched off, not listening",
                """
                using Sharpen.Engine;

                MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                slain.name = "Monster Slain";

                GameObject logObject = new GameObject("Quest Log");
                logObject.SetActive(false);
                logObject.AddComponent<QuestLog>().Channel = slain;
                logObject.SetActive(true);

                Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                ayla.Channel = slain;
                ayla.LogObject = logObject;
                Application.Run();

                public class MonsterSlainChannel : ScriptableObject
                {
                    public event Action<string>? Raised;

                    public void Raise(string monsterName)
                    {
                        Raised?.Invoke(monsterName);
                    }
                }

                public class QuestLog : MonoBehaviour
                {
                    public MonsterSlainChannel? Channel;

                    void OnEnable()
                    {
                        if (Channel != null)
                        {
                            Channel.Raised += OnMonsterSlain;
                        }
                    }

                    void OnDisable()
                    {
                        if (Channel != null)
                        {
                            Channel.Raised -= OnMonsterSlain;
                        }
                    }

                    private void OnMonsterSlain(string monsterName)
                    {
                        Debug.Log($"Quest log: a {monsterName} is slain.");
                    }
                }

                public class Hunter : MonoBehaviour
                {
                    public MonsterSlainChannel? Channel;
                    public GameObject? LogObject;

                    void Start()
                    {
                        if (Channel == null || LogObject == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link both in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} slays a Grey Wolf.");
                        Channel.Raise("Grey Wolf");
                        LogObject.SetActive(false);
                        Debug.Log($"{name} closes the quest log.");
                        Debug.Log($"{name} slays a Cave Bear.");
                        Channel.Raise("Cave Bear");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla slays a Grey Wolf.
                Quest log: a Grey Wolf is slain.
                Ayla closes the quest log.
                Ayla slays a Cave Bear.
                ```

                Switching the log's game object off runs its OnDisable at once, which unsubscribes it, so the second Raise has nobody to call. Switch it back on, and OnEnable subscribes it again: the listener hears exactly while it's on.

                **Try this:** add `LogObject.SetActive(true);` before the bear. The log hears the bear too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GoldChannel gold = ScriptableObject.CreateInstance<GoldChannel>();
                gold.Raised += amount => Debug.Log($"Purse: +{amount}");
                gold.Raised += amount => Debug.Log($"Ledger: +{amount}");
                gold.Raise(5);

                public class GoldChannel : ScriptableObject
                {
                    public event Action<int>? Raised;

                    public void Raise(int amount)
                    {
                        Raised?.Invoke(amount);
                    }
                }
                """,
                "What does this print?",
                ["Purse: +5, then Ledger: +5", "Ledger: +5, then Purse: +5", "Only Ledger: +5: the second subscription replaces the first", "Nothing, because there's no Application.Run"],
                0,
                "An event can hold several methods, and Raise calls them in the order they subscribed. It's an ordinary method call, so it needs no game loop."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                QuestLog log = new GameObject("Quest Log").AddComponent<QuestLog>();
                log.Channel = slain;
                slain.Raise("Grey Wolf");
                Debug.Log("Done.");

                public class MonsterSlainChannel : ScriptableObject
                {
                    public event Action<string>? Raised;

                    public void Raise(string monsterName)
                    {
                        Raised?.Invoke(monsterName);
                    }
                }

                public class QuestLog : MonoBehaviour
                {
                    public MonsterSlainChannel? Channel;

                    void OnEnable()
                    {
                        if (Channel != null)
                        {
                            Channel.Raised += OnMonsterSlain;
                        }
                    }

                    private void OnMonsterSlain(string monsterName)
                    {
                        Debug.Log($"Quest log: a {monsterName} is slain.");
                    }
                }
                """,
                "On your phone, what does this print?",
                ["Done.", "Quest log: a Grey Wolf is slain., then Done.", "Done., then Quest log: a Grey Wolf is slain.", "Nothing: OnEnable throws"],
                0,
                "AddComponent runs OnEnable on an active game object straight away, before the next line links the channel. So the log never subscribes."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                slain.Raised?.Invoke("Grey Wolf");

                public class MonsterSlainChannel : ScriptableObject
                {
                    public event Action<string>? Raised;

                    public void Raise(string monsterName)
                    {
                        Raised?.Invoke(monsterName);
                    }
                }
                """,
                "What happens when you run this?",
                ["It doesn't compile: CS0070, the event can only be invoked inside MonsterSlainChannel", "It runs and prints nothing", "It throws a NullReferenceException", "It prints Grey Wolf"],
                0,
                "Outside its class, an event can only be subscribed to and unsubscribed from. That's what the channel's Raise method is for."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.7.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Cross it off the list",
                Prompt = """
                    The quest log subscribes to the channel in OnEnable, but never unsubscribes, so if it were destroyed, the channel would still call it. Give QuestLog an OnDisable that unsubscribes the same method, with the same null check. The program still logs:

                    ```text
                    Ayla slays a Grey Wolf.
                    Quest log: a Grey Wolf is slain.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    GameObject logObject = new GameObject("Quest Log");
                    logObject.SetActive(false);
                    QuestLog log = logObject.AddComponent<QuestLog>();
                    log.Channel = slain;
                    logObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class QuestLog : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Quest log: a {monsterName} is slain.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Grey Wolf.");
                            Channel.Raise("Grey Wolf");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla slays a Grey Wolf.\nQuest log: a Grey Wolf is slain.",
                MustContain = ["void OnDisable()", "Channel.Raised -= OnMonsterSlain;"],
                Hint = "OnDisable mirrors OnEnable line for line, with -= in place of +=.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    GameObject logObject = new GameObject("Quest Log");
                    logObject.SetActive(false);
                    QuestLog log = logObject.AddComponent<QuestLog>();
                    log.Channel = slain;
                    logObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class QuestLog : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Quest log: a {monsterName} is slain.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Grey Wolf.");
                            Channel.Raise("Grey Wolf");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The door and the ghost",
                Prompt = """
                    Write a channel for news with no data: `DoorOpenedChannel`, a ScriptableObject with `public event Action? Raised;` and a `Raise()` method. Make one called `Door Opened`.

                    A game object called `Ghost` holds a `Ghost` script with a public reference field `Channel`, which subscribes a private method in OnEnable and unsubscribes it in OnDisable. Link it while the game object is switched off. A game object called `Ayla` holds a `Lever` script with its own `Channel` field, linked to the same asset; its Start logs an error and returns if nothing's linked, and otherwise logs and raises the channel. The ghost's method logs its line:

                    ```text
                    Ayla pulls the lever.
                    The ghost drifts through the open door.
                    ```
                    """,
                ExpectedOutput = "Ayla pulls the lever.\nThe ghost drifts through the open door.",
                MustContain = [": ScriptableObject", "public event Action? Raised;", "Raised?.Invoke();", "void OnEnable()", "void OnDisable()", ".SetActive(false);", ".Raise();"],
                MustNotContain = ["Raised?.Invoke(\""],
                Hint = "With no data, the event's type is a plain Action, and the listener's method takes no parameters. Switch the ghost's game object off before AddComponent, link, then switch it on.",
                Solution = """
                    using Sharpen.Engine;

                    DoorOpenedChannel doorOpened = ScriptableObject.CreateInstance<DoorOpenedChannel>();
                    doorOpened.name = "Door Opened";

                    GameObject ghostObject = new GameObject("Ghost");
                    ghostObject.SetActive(false);
                    Ghost ghost = ghostObject.AddComponent<Ghost>();
                    ghost.Channel = doorOpened;
                    ghostObject.SetActive(true);

                    Lever lever = new GameObject("Ayla").AddComponent<Lever>();
                    lever.Channel = doorOpened;
                    Application.Run();

                    public class DoorOpenedChannel : ScriptableObject
                    {
                        public event Action? Raised;

                        public void Raise()
                        {
                            Raised?.Invoke();
                        }
                    }

                    public class Ghost : MonoBehaviour
                    {
                        public DoorOpenedChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnDoorOpened;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnDoorOpened;
                            }
                        }

                        private void OnDoorOpened()
                        {
                            Debug.Log("The ghost drifts through the open door.");
                        }
                    }

                    public class Lever : MonoBehaviour
                    {
                        public DoorOpenedChannel? Channel;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} pulls the lever.");
                            Channel.Raise();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.7.e3",
                Tier = ExerciseTier.Core,
                Title = "The log and the codex",
                Prompt = """
                    Write a `MonsterSlainChannel` (a ScriptableObject with `public event Action<string>? Raised;` and `Raise(string monsterName)`). Two listeners link it, each switched off while it's linked, each subscribing in OnEnable and unsubscribing in OnDisable: a `QuestLog` on a game object called `Quest Log`, made first, and a `Codex` on one called `Codex`. A `Hunter` on `Ayla` raises the channel in Start for a Barrow Wight:

                    ```text
                    Ayla slays a Barrow Wight.
                    Quest log: a Barrow Wight is slain.
                    Codex: a page on the Barrow Wight fills in.
                    ```
                    """,
                ExpectedOutput = "Ayla slays a Barrow Wight.\nQuest log: a Barrow Wight is slain.\nCodex: a page on the Barrow Wight fills in.",
                MustContain = ["public event Action<string>? Raised;", "public class QuestLog : MonoBehaviour", "public class Codex : MonoBehaviour", "Channel.Raised += ", "Channel.Raised -= ", "Channel.Raise(\"Barrow Wight\")"],
                MustNotContain = ["Quest log: a Barrow", "Codex: a page on the Barrow"],
                Hint = "The quest log subscribes first, so it hears first. Each listener's method takes the monster's name as a string.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    GameObject logObject = new GameObject("Quest Log");
                    logObject.SetActive(false);
                    logObject.AddComponent<QuestLog>().Channel = slain;
                    logObject.SetActive(true);

                    GameObject codexObject = new GameObject("Codex");
                    codexObject.SetActive(false);
                    codexObject.AddComponent<Codex>().Channel = slain;
                    codexObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class QuestLog : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Quest log: a {monsterName} is slain.");
                        }
                    }

                    public class Codex : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Codex: a page on the {monsterName} fills in.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Barrow Wight.");
                            Channel.Raise("Barrow Wight");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.7.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the bard hears",
                Prompt = """
                    Without looking back, write an event channel `ItemFoundChannel`, carrying the item's name as a string, and make one called `Item Found`. A `Bard` script on a game object called `Bard`, linked while it's switched off, subscribes in OnEnable and unsubscribes in OnDisable. A `Finder` script on `Ayla` logs and raises the channel in Start, after checking its link:

                    ```text
                    Ayla finds an Ember Staff.
                    The bard starts a song about the Ember Staff.
                    ```
                    """,
                ExpectedOutput = "Ayla finds an Ember Staff.\nThe bard starts a song about the Ember Staff.",
                MustContain = [": ScriptableObject", "event Action<string>", "?.Invoke(", "void OnEnable()", "void OnDisable()", "+= ", "-= ", ".SetActive(false);"],
                MustNotContain = ["song about the Ember"],
                Hint = "The same three parts as the lesson's: the channel with its event and Raise, a listener that subscribes and unsubscribes, and a script that raises it.",
                Solution = """
                    using Sharpen.Engine;

                    ItemFoundChannel itemFound = ScriptableObject.CreateInstance<ItemFoundChannel>();
                    itemFound.name = "Item Found";

                    GameObject bardObject = new GameObject("Bard");
                    bardObject.SetActive(false);
                    bardObject.AddComponent<Bard>().Channel = itemFound;
                    bardObject.SetActive(true);

                    Finder ayla = new GameObject("Ayla").AddComponent<Finder>();
                    ayla.Channel = itemFound;
                    Application.Run();

                    public class ItemFoundChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string itemName)
                        {
                            Raised?.Invoke(itemName);
                        }
                    }

                    public class Bard : MonoBehaviour
                    {
                        public ItemFoundChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnItemFound;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnItemFound;
                            }
                        }

                        private void OnItemFound(string itemName)
                        {
                            Debug.Log($"The bard starts a song about the {itemName}.");
                        }
                    }

                    public class Finder : MonoBehaviour
                    {
                        public ItemFoundChannel? Channel;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} finds an Ember Staff.");
                            Channel.Raise("Ember Staff");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Gold in the purse",
                Prompt = """
                    Write a `GoldChannel` carrying an int, `public event Action<int>? Raised;`, with `Raise(int amount)`, and make one called `Gold Paid`. A `Purse` script on a game object called `Ayla's Purse`, linked while it's switched off, subscribes and unsubscribes as usual, and keeps a private running total that its method adds to and logs.

                    A `Shopkeeper` script on a game object called `Hilda` links the same channel, and has a public int array `Payments`, set to 12, 4 and 2. Its Start logs each payment and raises the channel with it:

                    ```text
                    Hilda pays 12 gold.
                    Purse: 12 gold.
                    Hilda pays 4 gold.
                    Purse: 16 gold.
                    Hilda pays 2 gold.
                    Purse: 18 gold.
                    ```
                    """,
                ExpectedOutput = "Hilda pays 12 gold.\nPurse: 12 gold.\nHilda pays 4 gold.\nPurse: 16 gold.\nHilda pays 2 gold.\nPurse: 18 gold.",
                MustContain = ["public event Action<int>? Raised;", "public void Raise(int amount)", "void OnEnable()", "void OnDisable()", "public int[] Payments", "Channel.Raise("],
                MustNotContain = ["18 gold", "Purse: 12"],
                Hint = "Each Raise calls the purse's method straight away, so its line comes right after each payment's. The total lives on the purse, never on the channel.",
                Solution = """
                    using Sharpen.Engine;

                    GoldChannel goldPaid = ScriptableObject.CreateInstance<GoldChannel>();
                    goldPaid.name = "Gold Paid";

                    GameObject purseObject = new GameObject("Ayla's Purse");
                    purseObject.SetActive(false);
                    purseObject.AddComponent<Purse>().Channel = goldPaid;
                    purseObject.SetActive(true);

                    Shopkeeper hilda = new GameObject("Hilda").AddComponent<Shopkeeper>();
                    hilda.Channel = goldPaid;
                    hilda.Payments = [12, 4, 2];
                    Application.Run();

                    public class GoldChannel : ScriptableObject
                    {
                        public event Action<int>? Raised;

                        public void Raise(int amount)
                        {
                            Raised?.Invoke(amount);
                        }
                    }

                    public class Purse : MonoBehaviour
                    {
                        public GoldChannel? Channel;

                        private int _total;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnGoldPaid;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnGoldPaid;
                            }
                        }

                        private void OnGoldPaid(int amount)
                        {
                            _total += amount;
                            Debug.Log($"Purse: {_total} gold.");
                        }
                    }

                    public class Shopkeeper : MonoBehaviour
                    {
                        public GoldChannel? Channel;
                        public int[] Payments = [];

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            foreach (int payment in Payments)
                            {
                                Debug.Log($"{name} pays {payment} gold.");
                                Channel.Raise(payment);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Closing the log",
                Prompt = """
                    Write a `MonsterSlainChannel` and a `QuestLog` that subscribes in OnEnable and unsubscribes in OnDisable, on a game object called `Quest Log`, linked while it's switched off. A `Hunter` on `Ayla` links the channel and has a public reference field `LogObject` for a GameObject, linked to the quest log's game object. In Start, after checking both links, it slays a Grey Wolf, switches the log's game object off with SetActive, logs that, slays a Cave Bear, switches it back on, logs that, and slays a Marsh Lurker:

                    ```text
                    Ayla slays a Grey Wolf.
                    Quest log: a Grey Wolf is slain.
                    Ayla closes the quest log.
                    Ayla slays a Cave Bear.
                    Ayla opens the quest log.
                    Ayla slays a Marsh Lurker.
                    Quest log: a Marsh Lurker is slain.
                    ```
                    """,
                ExpectedOutput = "Ayla slays a Grey Wolf.\nQuest log: a Grey Wolf is slain.\nAyla closes the quest log.\nAyla slays a Cave Bear.\nAyla opens the quest log.\nAyla slays a Marsh Lurker.\nQuest log: a Marsh Lurker is slain.",
                MustContain = ["public GameObject? LogObject;", "LogObject.SetActive(false);", "LogObject.SetActive(true);", "void OnDisable()", "Channel.Raised -= "],
                MustNotContain = ["Quest log: a Grey", "Quest log: a Marsh"],
                Hint = "A private method `Slay(string monsterName)` that logs and raises saves writing it three times. Switching off runs OnDisable straight away; switching on runs OnEnable.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    GameObject logObject = new GameObject("Quest Log");
                    logObject.SetActive(false);
                    logObject.AddComponent<QuestLog>().Channel = slain;
                    logObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    ayla.LogObject = logObject;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class QuestLog : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Quest log: a {monsterName} is slain.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;
                        public GameObject? LogObject;

                        void Start()
                        {
                            if (Channel == null || LogObject == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both in the Inspector.");
                                return;
                            }

                            Slay(Channel, "Grey Wolf");
                            LogObject.SetActive(false);
                            Debug.Log($"{name} closes the quest log.");
                            Slay(Channel, "Cave Bear");
                            LogObject.SetActive(true);
                            Debug.Log($"{name} opens the quest log.");
                            Slay(Channel, "Marsh Lurker");
                        }

                        private void Slay(MonsterSlainChannel channel, string monsterName)
                        {
                            Debug.Log($"{name} slays a {monsterName}.");
                            channel.Raise(monsterName);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "News with two parts",
                Prompt = """
                    The channel only carries the monster's name, but the XP tracker needs the XP too. Change the channel's event to `Action<string, int>` and its method to `Raise(string monsterName, int xp)`. Give XpTracker a private `_xp` that its method adds to, and have it log against the 165 XP that level 2 needs, from Emberfall's design. The hunter raises a Grey Wolf for 2 XP and a Giant Rat, an elite, for 7:

                    ```text
                    Ayla slays a Grey Wolf.
                    XP: 2 of 165 to level 2.
                    Ayla slays a Giant Rat.
                    XP: 9 of 165 to level 2.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    GameObject trackerObject = new GameObject("XP Tracker");
                    trackerObject.SetActive(false);
                    trackerObject.AddComponent<XpTracker>().Channel = slain;
                    trackerObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class XpTracker : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Tracker hears: {monsterName}");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Grey Wolf.");
                            Channel.Raise("Grey Wolf");
                            Debug.Log($"{name} slays a Giant Rat.");
                            Channel.Raise("Giant Rat");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla slays a Grey Wolf.\nXP: 2 of 165 to level 2.\nAyla slays a Giant Rat.\nXP: 9 of 165 to level 2.",
                MustContain = ["public event Action<string, int>? Raised;", "public void Raise(string monsterName, int xp)", "Channel.Raise(\"Grey Wolf\", 2)", "Channel.Raise(\"Giant Rat\", 7)", "private int _xp;"],
                MustNotContain = ["XP: 2 of", "XP: 9 of"],
                Hint = "Action<string, int> calls methods taking a string and an int, so OnMonsterSlain needs both parameters. 165 can be a const on the tracker.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    GameObject trackerObject = new GameObject("XP Tracker");
                    trackerObject.SetActive(false);
                    trackerObject.AddComponent<XpTracker>().Channel = slain;
                    trackerObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string, int>? Raised;

                        public void Raise(string monsterName, int xp)
                        {
                            Raised?.Invoke(monsterName, xp);
                        }
                    }

                    public class XpTracker : MonoBehaviour
                    {
                        private const int XpForLevelTwo = 165;

                        public MonsterSlainChannel? Channel;

                        private int _xp;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName, int xp)
                        {
                            _xp += xp;
                            Debug.Log($"XP: {_xp} of {XpForLevelTwo} to level 2.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Grey Wolf.");
                            Channel.Raise("Grey Wolf", 2);
                            Debug.Log($"{name} slays a Giant Rat.");
                            Channel.Raise("Giant Rat", 7);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Wolves of the Pinewood",
                Prompt = """
                    Chain two channels. Write a `MonsterSlainChannel` and a `QuestCompletedChannel`, both carrying a string. A `WolfQuest` script, on a game object called `Wolf Quest`, links both: it listens to Monster Slain, counts only Grey Wolves, logs its count each time, and when the count reaches 3 it raises Quest Completed with its quest's name, `Wolves of the Pinewood`, once, ignoring every wolf after. A `Herald` script, on `Herald`, listens to Quest Completed. Link both listeners while they're switched off.

                    A `Hunter` on `Ayla` links Monster Slain and has a public string array `Kills`, set to Grey Wolf, Cave Bear, Grey Wolf, Grey Wolf and Grey Wolf. Its Start logs and raises each kill:

                    ```text
                    Ayla slays a Grey Wolf.
                    Quest: 1 of 3 wolves.
                    Ayla slays a Cave Bear.
                    Ayla slays a Grey Wolf.
                    Quest: 2 of 3 wolves.
                    Ayla slays a Grey Wolf.
                    Quest: 3 of 3 wolves.
                    Herald: Wolves of the Pinewood is complete!
                    Ayla slays a Grey Wolf.
                    ```
                    """,
                ExpectedOutput = "Ayla slays a Grey Wolf.\nQuest: 1 of 3 wolves.\nAyla slays a Cave Bear.\nAyla slays a Grey Wolf.\nQuest: 2 of 3 wolves.\nAyla slays a Grey Wolf.\nQuest: 3 of 3 wolves.\nHerald: Wolves of the Pinewood is complete!\nAyla slays a Grey Wolf.",
                MustContain = ["class MonsterSlainChannel : ScriptableObject", "class QuestCompletedChannel : ScriptableObject", "void OnEnable()", "void OnDisable()", "public string[] Kills"],
                MustNotContain = ["1 of 3", "Wolves of the Pinewood is"],
                Hint = "WolfQuest needs a count and a done flag. In its method, return early if it's done or the monster isn't a Grey Wolf; otherwise count, log, and raise Quest Completed when the count reaches 3.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";
                    QuestCompletedChannel completed = ScriptableObject.CreateInstance<QuestCompletedChannel>();
                    completed.name = "Quest Completed";

                    GameObject questObject = new GameObject("Wolf Quest");
                    questObject.SetActive(false);
                    WolfQuest quest = questObject.AddComponent<WolfQuest>();
                    quest.Slain = slain;
                    quest.Completed = completed;
                    questObject.SetActive(true);

                    GameObject heraldObject = new GameObject("Herald");
                    heraldObject.SetActive(false);
                    heraldObject.AddComponent<Herald>().Completed = completed;
                    heraldObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Slain = slain;
                    ayla.Kills = ["Grey Wolf", "Cave Bear", "Grey Wolf", "Grey Wolf", "Grey Wolf"];
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class QuestCompletedChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string questName)
                        {
                            Raised?.Invoke(questName);
                        }
                    }

                    public class WolfQuest : MonoBehaviour
                    {
                        private const int Needed = 3;

                        public MonsterSlainChannel? Slain;
                        public QuestCompletedChannel? Completed;
                        [SerializeField] private string _questName = "Wolves of the Pinewood";

                        private int _count;
                        private bool _done;

                        void OnEnable()
                        {
                            if (Slain != null)
                            {
                                Slain.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Slain != null)
                            {
                                Slain.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            if (_done || monsterName != "Grey Wolf")
                            {
                                return;
                            }

                            _count++;
                            Debug.Log($"Quest: {_count} of {Needed} wolves.");
                            if (_count == Needed && Completed != null)
                            {
                                _done = true;
                                Completed.Raise(_questName);
                            }
                        }
                    }

                    public class Herald : MonoBehaviour
                    {
                        public QuestCompletedChannel? Completed;

                        void OnEnable()
                        {
                            if (Completed != null)
                            {
                                Completed.Raised += OnQuestCompleted;
                            }
                        }

                        void OnDisable()
                        {
                            if (Completed != null)
                            {
                                Completed.Raised -= OnQuestCompleted;
                            }
                        }

                        private void OnQuestCompleted(string questName)
                        {
                            Debug.Log($"Herald: {questName} is complete!");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Slain;
                        public string[] Kills = [];

                        void Start()
                        {
                            if (Slain == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            foreach (string kill in Kills)
                            {
                                Debug.Log($"{name} slays a {kill}.");
                                Slain.Raise(kill);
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
                Id = "5.7.7.pc1",
                Title = "A channel between two scripts",
                Steps = """
                    1. Open Practice. Make a ScriptableObject Script called MonsterSlainChannel and two MonoBehaviour Scripts, QuestLog and Slayer, with the code below, and save them. The channel needs `using System;` for Action: Unity scripts have no implicit usings.
                    2. In Assets/Data, make a folder called Channels. Right-click it and choose Create > Emberfall > Monster Slain Channel, and name it Monster Slain.
                    3. Make an empty game object called Quest Log with the QuestLog script, and another called Brom with the Slayer script. Drag the Monster Slain asset onto the Channel box of each.
                    4. Save the scene, press Play, read the Console window, and stop.

                    ```
                    using System;
                    using UnityEngine;

                    [CreateAssetMenu(fileName = "New Monster Slain Channel", menuName = "Emberfall/Monster Slain Channel")]
                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string> Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class QuestLog : MonoBehaviour
                    {
                        [SerializeField] private MonsterSlainChannel _channel;

                        void OnEnable()
                        {
                            if (_channel != null)
                            {
                                _channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (_channel != null)
                            {
                                _channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Quest log: a {monsterName} is slain.");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Slayer : MonoBehaviour
                    {
                        [SerializeField] private MonsterSlainChannel _channel;

                        void Start()
                        {
                            if (_channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Grey Wolf.");
                            _channel.Raise("Grey Wolf");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `Brom slays a Grey Wolf.` followed straight away by `Quest log: a Grey Wolf is slain.`, among your earlier Practice lines. In Unity the Inspector's links are in place before OnEnable, so the quest log subscribes without any switching off and on, and every OnEnable runs before any Start, so it's listening before Brom raises the channel.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Action<>' could not be found`: the channel's file is missing `using System;`.
                    - Only Brom's line: Quest Log's Channel box is empty, or holds another asset. Drag Monster Slain onto it in Edit mode, and save.
                    - The red `Brom has no channel.`: Brom's Channel box is empty. Link it the same way.
                    """,
            },
            new PcTask
            {
                Id = "5.7.7.pc2",
                Title = "A listener switched off",
                Steps = """
                    1. Click Quest Log in the Hierarchy and clear the tick box beside its name, at the top of the Inspector, to make it inactive.
                    2. Press Play, read the Console window, and stop.
                    3. Tick the box again, and save the scene.
                    """,
                Expected = """
                    With Quest Log inactive, only `Brom slays a Grey Wolf.` appears: an inactive game object's scripts get no OnEnable, so the log never subscribed, and Brom didn't need to know. With the box ticked again, both lines come back next time you play.
                    """,
                Troubleshooting = """
                    - Both lines still appear: you cleared the tick box beside the QuestLog component, or on another game object. The one to clear is beside the name Quest Log, at the very top.
                    - Nothing appears at all: you made Brom inactive instead. Tick Brom's box.
                    - You can't find the tick box: it's to the left of the name field at the top of the Inspector, with Quest Log selected.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.7.7.d1",
                Prompt = """
                    The quest log is torn up after the first kill, yet it still hears the second: this ends with `Quest log: a Cave Bear is slain.`. A destroyed listener must stop listening. Fix it so it logs:

                    ```text
                    Ayla slays a Grey Wolf.
                    Quest log: a Grey Wolf is slain.
                    The quest log is torn up.
                    Ayla slays a Cave Bear.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    GameObject logObject = new GameObject("Quest Log");
                    logObject.SetActive(false);
                    logObject.AddComponent<QuestLog>().Channel = slain;
                    logObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    ayla.LogObject = logObject;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class QuestLog : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Quest log: a {monsterName} is slain.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;
                        public GameObject? LogObject;

                        private bool _waited;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Grey Wolf.");
                            Channel.Raise("Grey Wolf");
                            Destroy(LogObject);
                            Debug.Log("The quest log is torn up.");
                        }

                        void Update()
                        {
                            if (!_waited)
                            {
                                _waited = true;
                                return;
                            }

                            if (Channel != null)
                            {
                                Debug.Log($"{name} slays a Cave Bear.");
                                Channel.Raise("Cave Bear");
                            }

                            enabled = false;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla slays a Grey Wolf.\nQuest log: a Grey Wolf is slain.\nThe quest log is torn up.\nAyla slays a Cave Bear.",
                Hint = "Destroy happens at the end of the frame, and the bear comes a frame later. What does a destroyed script get called on its way out, and what should it do there?",
                Solution = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    GameObject logObject = new GameObject("Quest Log");
                    logObject.SetActive(false);
                    logObject.AddComponent<QuestLog>().Channel = slain;
                    logObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    ayla.LogObject = logObject;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class QuestLog : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Quest log: a {monsterName} is slain.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;
                        public GameObject? LogObject;

                        private bool _waited;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Grey Wolf.");
                            Channel.Raise("Grey Wolf");
                            Destroy(LogObject);
                            Debug.Log("The quest log is torn up.");
                        }

                        void Update()
                        {
                            if (!_waited)
                            {
                                _waited = true;
                                return;
                            }

                            if (Channel != null)
                            {
                                Debug.Log($"{name} slays a Cave Bear.");
                                Channel.Raise("Cave Bear");
                            }

                            enabled = false;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.7.7.d2",
                Prompt = """
                    On your phone, the quest log never hears anything: this logs only `Ayla slays a Grey Wolf.`. Its OnEnable runs before the channel is linked. Fix the set-up lines, not the scripts, so it logs:

                    ```text
                    Ayla slays a Grey Wolf.
                    Quest log: a Grey Wolf is slain.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    QuestLog log = new GameObject("Quest Log").AddComponent<QuestLog>();
                    log.Channel = slain;

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class QuestLog : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Quest log: a {monsterName} is slain.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Grey Wolf.");
                            Channel.Raise("Grey Wolf");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla slays a Grey Wolf.\nQuest log: a Grey Wolf is slain.",
                Hint = "Make the quest log's game object in its own line, switch it off before AddComponent, link the channel, then switch it on.",
                Solution = """
                    using Sharpen.Engine;

                    MonsterSlainChannel slain = ScriptableObject.CreateInstance<MonsterSlainChannel>();
                    slain.name = "Monster Slain";

                    GameObject logObject = new GameObject("Quest Log");
                    logObject.SetActive(false);
                    QuestLog log = logObject.AddComponent<QuestLog>();
                    log.Channel = slain;
                    logObject.SetActive(true);

                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Channel = slain;
                    Application.Run();

                    public class MonsterSlainChannel : ScriptableObject
                    {
                        public event Action<string>? Raised;

                        public void Raise(string monsterName)
                        {
                            Raised?.Invoke(monsterName);
                        }
                    }

                    public class QuestLog : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSlain;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSlain;
                            }
                        }

                        private void OnMonsterSlain(string monsterName)
                        {
                            Debug.Log($"Quest log: a {monsterName} is slain.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public MonsterSlainChannel? Channel;

                        void Start()
                        {
                            if (Channel == null)
                            {
                                Debug.LogError($"{name} has no channel. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} slays a Grey Wolf.");
                            Channel.Raise("Grey Wolf");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an event channel?",
                null,
                ["A ScriptableObject asset holding an event, so scripts can raise it and listen without knowing about each other", "A static class every script can reach", "A component that copies events between game objects", "A Unity window that lists events"],
                0,
                "Raisers and listeners each link the same asset, and meet there."),
            new QuizQuestion(
                "Where does a listener subscribe to a channel, and where does it unsubscribe?",
                null,
                ["Subscribe in OnEnable, unsubscribe in OnDisable", "Subscribe in Start, never unsubscribe", "Subscribe in Update, unsubscribe in LateUpdate", "Subscribe in OnDisable, unsubscribe in OnEnable"],
                0,
                "Then it hears exactly while it's switched on, and a destroyed listener is always removed."),
            new QuizQuestion(
                "Why is forgetting to unsubscribe from a channel worse than from an object's event?",
                null,
                ["The channel is an asset that outlives every scene, so it keeps calling listeners long after they're gone", "Channels throw an exception when they're raised twice", "A channel can only hold one listener", "Assets can't hold events"],
                0,
                "A wolf's event dies with the wolf. A channel lasts as long as the game, keeping every forgotten listener alive."),
            new QuizQuestion(
                "Why does a channel have a Raise method?",
                null,
                ["Outside its class, an event can only be subscribed to or unsubscribed from, so other scripts raise it through a method", "Unity calls Raise every frame", "Raise saves the event in the asset", "Because events can't take parameters"],
                0,
                "Invoking the event from another class is CS0070. Raise invokes it from inside."),
            new QuizQuestion(
                "On your phone, why do the set-up lines switch a listener's game object off before AddComponent?",
                null,
                ["So OnEnable waits until the channel is linked, as the Inspector's link would be in Unity", "Because channels only work on inactive game objects", "To stop the listener's Update", "So the listener is destroyed at the end"],
                0,
                "AddComponent on an active game object runs OnEnable at once. Switched off, the script waits, and switching on runs Awake and OnEnable with the link in place."),
        ],
        RecapCards =
        [
            new RecapCard("5.7.7.c1", "What is an event channel?", "A ScriptableObject asset holding an event, so scripts can raise it and listen to it without knowing about each other."),
            new RecapCard("5.7.7.c2", "What does an event channel class hold?", "An event, such as Action<string>, and a method that raises it with ?.Invoke, because only its own class can invoke the event."),
            new RecapCard("5.7.7.c3", "When does a listener subscribe and unsubscribe?", "It subscribes in OnEnable and unsubscribes in OnDisable, so it hears exactly while it's switched on."),
            new RecapCard("5.7.7.c4", "On your phone, how do you link a listener's channel in time for OnEnable?", "Switch its game object off, add the script, link the channel, then switch it back on."),
        ],
    };

    private static LessonContent ProjectTheBestiaryAsAssets() => new()
    {
        LessonId = "5.7.8",
        Concept = """
            **What you'll build:** the Old Cellar from lesson 5.6.8, with its monsters' numbers moved out of the code and into assets. Each kind of monster is a definition asset; a bestiary asset lists the kinds the cellar can hold; and the cellar's spawner reads a wave of names, finds each in the bestiary, and copies one generic Monster prefab for it, telling the copy which definition it is. Each monster keeps its own health, so an arrow wounds one rat and not the asset every rat shares, and an event channel tells a cellar log about each monster as it arrives. It uses the whole unit: ScriptableObjects, definition assets with read-only properties, reference fields to assets, health kept off the asset, and an event channel.

            **A sample run:**

            ```text
            The Old Cellar Bestiary has 3 entries.
            Cellar Rat #1 creeps out of the dark: 40 health, hits for 6.
            Cellar log: 1 monster in the cellar, 40 health in all.
            Cellar Rat #2 creeps out of the dark: 40 health, hits for 6.
            Cellar log: 2 monsters in the cellar, 80 health in all.
            No Cave Bear in the Old Cellar Bestiary: skipped.
            Giant Rat #3 creeps out of the dark: 90 health, hits for 9.
            Cellar log: 3 monsters in the cellar, 170 health in all.
            Cellar Spider #4 creeps out of the dark: 50 health, hits for 7.
            Cellar log: 4 monsters in the cellar, 220 health in all.
            Ayla's arrow hits Cellar Rat #1: 18 of 40 left.
            Cellar Rat #2 is unhurt: 40 of 40.
            ```

            The rats get Emberfall's real numbers this time: enemies for levels 1 to 9 have 40 to 110 health, and the Giant Rat is an elite. The Cave Bear in the wave isn't in the cellar's bestiary, so it's skipped with a yellow warning.

            **The plan:**

            1. Definitions: a MonsterDefinition with read-only properties, and three assets.
            2. A bestiary: a ScriptableObject holding the definitions, which others can read but not change.
            3. A spawner: the Old Cellar copies a generic Monster prefab for each entry, and tells each copy its definition.
            4. A wave by name: the cellar reads a list of names and finds each in the bestiary, skipping any it can't find.
            5. Health of their own: Ayla's arrow wounds one rat, and the others, and the asset, are untouched.
            6. A channel: the cellar raises Monster Spawned for each monster, and a cellar log counts them.

            Each step is an exercise, and each starts from your code for the step before, with the comment `// Emberfall: the bestiary as assets` at the top. Then the PC tasks build the same assets and scripts in Emberfall's Unity project, play the cellar from Boot, and commit it all to Git.
            """,
        UnderTheHood = """
            **Data first.** The definitions and the bestiary come first, and are checked by logging them, before anything spawns. When monsters come out with the wrong numbers later, you'll know the assets are right, and the mistake is in the spawner.

            **One prefab, many monsters.** Lesson 5.6.8 had a prefab for each kind of rat. Here, one generic Monster prefab serves every kind, and its definition says which kind a copy is. A new monster is a new asset and a line in the bestiary; the prefab and the code don't change. Unity's own ScriptableObject example does the same, giving each vehicle its type with an Initialize method.

            **Assets or files.** Lesson 5.7.6 asked where content should live. The cellar's monsters are made in the Editor by you, so they're assets. If players are ever to add monsters of their own, a loader can turn their JSON into more MonsterDefinitions, and nothing here will notice.

            **Testing what you can't see.** On your phone, the Editor's work is done by the set-up lines, so test the assets as data, by logging them. Work out each line of the sample run by hand before you run a step: 40 and 40 is 80, 80 and 90 is 170, and 40 less the arrow's 22 is 18.
            """,
        Examples =
        [
            new WorkedExample(
                "A catalogue the shop reads",
                """
                using Sharpen.Engine;

                ItemDefinition sword = ItemDefinition.MakeAsset("Iron Sword", 12);
                ItemDefinition draught = ItemDefinition.MakeAsset("Healing Draught", 4);
                Catalogue catalogue = Catalogue.MakeAsset("Smithy Catalogue", [sword, draught]);
                Shop shop = new GameObject("Smithy").AddComponent<Shop>();
                shop.Catalogue = catalogue;
                shop.Orders = ["Healing Draught", "Iron Shield", "Iron Sword"];
                Application.Run();

                public class ItemDefinition : ScriptableObject
                {
                    [SerializeField] private int _price = 1;

                    public int Price => _price;

                    public static ItemDefinition MakeAsset(string assetName, int price)
                    {
                        ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
                        definition.name = assetName;
                        definition._price = price;
                        return definition;
                    }
                }

                public class Catalogue : ScriptableObject
                {
                    [SerializeField] private ItemDefinition[] _items = [];

                    public IReadOnlyList<ItemDefinition> Items => _items;

                    public static Catalogue MakeAsset(string assetName, ItemDefinition[] items)
                    {
                        Catalogue catalogue = ScriptableObject.CreateInstance<Catalogue>();
                        catalogue.name = assetName;
                        catalogue._items = items;
                        return catalogue;
                    }

                    public ItemDefinition? Find(string itemName)
                    {
                        foreach (ItemDefinition item in _items)
                        {
                            if (item.name == itemName)
                            {
                                return item;
                            }
                        }

                        return null;
                    }
                }

                public class Shop : MonoBehaviour
                {
                    public Catalogue? Catalogue;
                    public string[] Orders = [];

                    void Start()
                    {
                        if (Catalogue == null)
                        {
                            Debug.LogError($"{name} has no catalogue. Link one in the Inspector.");
                            return;
                        }

                        foreach (string order in Orders)
                        {
                            ItemDefinition? item = Catalogue.Find(order);
                            if (item == null)
                            {
                                Debug.LogWarning($"The {name} doesn't sell the {order}.");
                                continue;
                            }

                            Debug.Log($"The {name} sells the {item.name} for {item.Price} gold.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The Smithy sells the Healing Draught for 4 gold.
                The Smithy doesn't sell the Iron Shield.
                The Smithy sells the Iron Sword for 12 gold.
                ```

                The project's first half, with items: definition assets, an asset that lists them, and a script that finds them by name. The catalogue's array is private, and Items gives others a read-only view of it (lesson 3.4.3), so no shop can swap an item out of the asset. A name that isn't in the catalogue gets a warning, not an exception. The field is named after its type, `Catalogue`, which C# allows.

                **Try this:** add an `Iron Shield` costing 15 to the catalogue. The warning becomes a sale.
                """),
            new WorkedExample(
                "A herald for each arrival",
                """
                using Sharpen.Engine;

                TravellerArrivedChannel arrived = ScriptableObject.CreateInstance<TravellerArrivedChannel>();
                arrived.name = "Traveller Arrived";

                GameObject innObject = new GameObject("Innkeeper");
                innObject.SetActive(false);
                innObject.AddComponent<Innkeeper>().Channel = arrived;
                innObject.SetActive(true);

                Traveller travellerPrefab = GameObject.CreatePrefab("Traveller").AddComponent<Traveller>();
                Gate gate = new GameObject("Town Gate").AddComponent<Gate>();
                gate.TravellerPrefab = travellerPrefab;
                gate.Arrived = arrived;
                gate.Names = ["Brom", "Cass"];
                Application.Run();

                public class TravellerArrivedChannel : ScriptableObject
                {
                    public event Action<Traveller>? Raised;

                    public void Raise(Traveller traveller)
                    {
                        Raised?.Invoke(traveller);
                    }
                }

                public class Traveller : MonoBehaviour
                {
                }

                public class Innkeeper : MonoBehaviour
                {
                    public TravellerArrivedChannel? Channel;

                    private int _guests;

                    void OnEnable()
                    {
                        if (Channel != null)
                        {
                            Channel.Raised += OnArrived;
                        }
                    }

                    void OnDisable()
                    {
                        if (Channel != null)
                        {
                            Channel.Raised -= OnArrived;
                        }
                    }

                    private void OnArrived(Traveller traveller)
                    {
                        _guests++;
                        Debug.Log($"The innkeeper makes up a bed for {traveller.name}: {_guests} tonight.");
                    }
                }

                public class Gate : MonoBehaviour
                {
                    public Traveller? TravellerPrefab;
                    public TravellerArrivedChannel? Arrived;
                    public string[] Names = [];

                    void Start()
                    {
                        if (TravellerPrefab == null || Arrived == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link both in the Inspector.");
                            return;
                        }

                        foreach (string travellerName in Names)
                        {
                            Traveller traveller = Instantiate(TravellerPrefab, transform);
                            traveller.name = travellerName;
                            Debug.Log($"{traveller.name} comes through the {name}.");
                            Arrived.Raise(traveller);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Brom comes through the Town Gate.
                The innkeeper makes up a bed for Brom: 1 tonight.
                Cass comes through the Town Gate.
                The innkeeper makes up a bed for Cass: 2 tonight.
                ```

                The project's second half, in a town: a gate copies a prefab and raises a channel for each copy, passing the copy itself, and a listener that knows nothing of gates keeps count. The channel carries a Traveller, so the listener can read whatever it needs from the one who arrived.

                **Try this:** add a third name. The innkeeper counts three, and the gate's code doesn't change.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                MonsterDefinition rat = MonsterDefinition.MakeAsset("Cellar Rat", 40);
                Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [rat]);
                MonsterDefinition? bear = bestiary.Find("Cave Bear");
                MonsterDefinition? found = bestiary.Find("Cellar Rat");
                Debug.Log($"{bear == null}, {found == rat}");

                public class MonsterDefinition : ScriptableObject
                {
                    [SerializeField] private int _maxHealth = 40;

                    public int MaxHealth => _maxHealth;

                    public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                    {
                        MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                        definition.name = assetName;
                        definition._maxHealth = maxHealth;
                        return definition;
                    }
                }

                public class Bestiary : ScriptableObject
                {
                    [SerializeField] private MonsterDefinition[] _entries = [];

                    public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                    {
                        Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                        bestiary.name = assetName;
                        bestiary._entries = entries;
                        return bestiary;
                    }

                    public MonsterDefinition? Find(string monsterName)
                    {
                        foreach (MonsterDefinition entry in _entries)
                        {
                            if (entry.name == monsterName)
                            {
                                return entry;
                            }
                        }

                        return null;
                    }
                }
                """,
                "What does this print?",
                ["True, True", "False, True", "True, False", "It throws, because there's no Cave Bear"],
                0,
                "Find gives back null for a name it doesn't have. For the rat, it gives back the very asset in the list, so == says True."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                bestiary.Entries[0] = ScriptableObject.CreateInstance<MonsterDefinition>();

                public class MonsterDefinition : ScriptableObject
                {
                }

                public class Bestiary : ScriptableObject
                {
                    [SerializeField] private MonsterDefinition[] _entries = [];

                    public IReadOnlyList<MonsterDefinition> Entries => _entries;
                }
                """,
                "What happens when you run this?",
                ["It doesn't compile: CS0200, an IReadOnlyList's items can't be assigned", "It replaces the first entry", "It throws, because the array is empty", "It adds a new entry"],
                0,
                "IReadOnlyList has an indexer with a get and no set, so no script can swap an entry out of the bestiary."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.7.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the definitions",
                Prompt = """
                    Start from an empty file. Write the comment `// Emberfall: the bestiary as assets`, then a definition class `MonsterDefinition`: private serialized fields `_maxHealth` (starting at 40) and `_hit` (starting at 6), read-only properties `MaxHealth` and `Hit`, and `public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)`.

                    Make three definition assets, `cellarRat`, `giantRat` and `cellarSpider`: a Cellar Rat (40 health, hits for 6), a Giant Rat (90, 9) and a Cellar Spider (50, 7). Log each:

                    ```text
                    Cellar Rat: 40 health, hits for 6.
                    Giant Rat: 90 health, hits for 9.
                    Cellar Spider: 50 health, hits for 7.
                    ```
                    """,
                ExpectedOutput = "Cellar Rat: 40 health, hits for 6.\nGiant Rat: 90 health, hits for 9.\nCellar Spider: 50 health, hits for 7.",
                MustContain = ["// Emberfall: the bestiary as assets", "[SerializeField] private int _maxHealth = 40;", "[SerializeField] private int _hit = 6;", "public int MaxHealth => _maxHealth;", "public int Hit => _hit;", "public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)"],
                MustNotContain = ["40 health", "hits for 9"],
                Hint = "A method among the top-level statements, `void Describe(MonsterDefinition definition)`, saves writing the log line three times.",
                Solution = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Describe(cellarRat);
                    Describe(giantRat);
                    Describe(cellarSpider);

                    void Describe(MonsterDefinition definition)
                    {
                        Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}.");
                    }

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the bestiary",
                Prompt = """
                    Add a ScriptableObject class `Bestiary` that holds the definitions: a private serialized array `_entries`, starting empty; a read-only view of it for others, `public IReadOnlyList<MonsterDefinition> Entries => _entries;`; and `public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)`.

                    Make one called `Old Cellar Bestiary` holding the three definitions, in order, and log it in place of the three lines, through Entries:

                    ```text
                    The Old Cellar Bestiary has 3 entries:
                    - Cellar Rat: 40 health, hits for 6.
                    - Giant Rat: 90 health, hits for 9.
                    - Cellar Spider: 50 health, hits for 7.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Describe(cellarRat);
                    Describe(giantRat);
                    Describe(cellarSpider);

                    void Describe(MonsterDefinition definition)
                    {
                        Debug.Log($"{definition.name}: {definition.MaxHealth} health, hits for {definition.Hit}.");
                    }

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }
                    """,
                ExpectedOutput = "The Old Cellar Bestiary has 3 entries:\n- Cellar Rat: 40 health, hits for 6.\n- Giant Rat: 90 health, hits for 9.\n- Cellar Spider: 50 health, hits for 7.",
                MustContain = ["public class Bestiary : ScriptableObject", "[SerializeField] private MonsterDefinition[] _entries = [];", "public IReadOnlyList<MonsterDefinition> Entries => _entries;", "public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)", "Bestiary.MakeAsset(\"Old Cellar Bestiary\", [cellarRat, giantRat, cellarSpider])", "Entries.Count"],
                MustNotContain = ["3 entries"],
                Hint = "A bestiary is an asset that links other assets, like the monster that linked its loot in lesson 5.7.4. Loop over `bestiary.Entries` for the list.",
                Solution = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [cellarRat, giantRat, cellarSpider]);
                    Debug.Log($"The {bestiary.name} has {bestiary.Entries.Count} entries:");
                    foreach (MonsterDefinition entry in bestiary.Entries)
                    {
                        Debug.Log($"- {entry.name}: {entry.MaxHealth} health, hits for {entry.Hit}.");
                    }

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the spawner",
                Prompt = """
                    Now the cellar spawns from the bestiary. Add a `Monster` script with `public MonsterDefinition? Definition { get; private set; }`, a `Health` property with a private set, and `public void Init(MonsterDefinition definition)`, which sets both. Make a prefab called `Monster` holding one, linked to no definition: one prefab serves every kind.

                    Add a `CellarRoom` script on a game object called `Old Cellar`, with public reference fields `Bestiary` (a field can share its type's name) and `MonsterPrefab`. Replace the top-level logging with it: in Start, it logs an error and returns if either is missing; otherwise it logs how many entries the bestiary has, then, for each entry, copies the prefab under itself, calls Init, names the copy after its definition and its number, and logs it:

                    ```text
                    The Old Cellar Bestiary has 3 entries.
                    Cellar Rat #1 creeps out of the dark: 40 health, hits for 6.
                    Giant Rat #2 creeps out of the dark: 90 health, hits for 9.
                    Cellar Spider #3 creeps out of the dark: 50 health, hits for 7.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [cellarRat, giantRat, cellarSpider]);
                    Debug.Log($"The {bestiary.name} has {bestiary.Entries.Count} entries:");
                    foreach (MonsterDefinition entry in bestiary.Entries)
                    {
                        Debug.Log($"- {entry.name}: {entry.MaxHealth} health, hits for {entry.Hit}.");
                    }

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }
                    }
                    """,
                ExpectedOutput = "The Old Cellar Bestiary has 3 entries.\nCellar Rat #1 creeps out of the dark: 40 health, hits for 6.\nGiant Rat #2 creeps out of the dark: 90 health, hits for 9.\nCellar Spider #3 creeps out of the dark: 50 health, hits for 7.",
                MustContain = ["GameObject.CreatePrefab(\"Monster\")", "public void Init(MonsterDefinition definition)", "public Bestiary? Bestiary;", "public Monster? MonsterPrefab;", "Instantiate(MonsterPrefab, transform)", ".Init(definition)"],
                MustNotContain = ["Cellar Rat #1", "3 entries"],
                Hint = "In Start, `int number = 0;`, then `foreach (MonsterDefinition definition in Bestiary.Entries)`: add 1 to number, copy, Init, then name it `$\"{definition.name} #{number}\"`.",
                Solution = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [cellarRat, giantRat, cellarSpider]);
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.Bestiary = bestiary;
                    cellar.MonsterPrefab = monsterPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition { get; private set; }
                        public int Health { get; private set; }

                        public void Init(MonsterDefinition definition)
                        {
                            Definition = definition;
                            Health = definition.MaxHealth;
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Bestiary? Bestiary;
                        public Monster? MonsterPrefab;

                        void Start()
                        {
                            if (Bestiary == null || MonsterPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its bestiary and monster prefab in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {Bestiary.name} has {Bestiary.Entries.Count} entries.");
                            int number = 0;
                            foreach (MonsterDefinition definition in Bestiary.Entries)
                            {
                                number++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} #{number}";
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health, hits for {definition.Hit}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: a wave by name",
                Prompt = """
                    The cellar shouldn't just spawn one of everything. Give Bestiary `public MonsterDefinition? Find(string monsterName)`, which gives back the entry with that name, or null. Give CellarRoom a public string array `Wave`, which the set-up lines fill with Cellar Rat, Cellar Rat, Cave Bear, Giant Rat and Cellar Spider. In Start, loop over Wave instead of the entries: a name the bestiary can't find gets a warning, with Debug.LogWarning, and is skipped, and only spawned monsters are numbered:

                    ```text
                    The Old Cellar Bestiary has 3 entries.
                    Cellar Rat #1 creeps out of the dark: 40 health, hits for 6.
                    Cellar Rat #2 creeps out of the dark: 40 health, hits for 6.
                    No Cave Bear in the Old Cellar Bestiary: skipped.
                    Giant Rat #3 creeps out of the dark: 90 health, hits for 9.
                    Cellar Spider #4 creeps out of the dark: 50 health, hits for 7.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [cellarRat, giantRat, cellarSpider]);
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.Bestiary = bestiary;
                    cellar.MonsterPrefab = monsterPrefab;
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition { get; private set; }
                        public int Health { get; private set; }

                        public void Init(MonsterDefinition definition)
                        {
                            Definition = definition;
                            Health = definition.MaxHealth;
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Bestiary? Bestiary;
                        public Monster? MonsterPrefab;

                        void Start()
                        {
                            if (Bestiary == null || MonsterPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its bestiary and monster prefab in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {Bestiary.name} has {Bestiary.Entries.Count} entries.");
                            int number = 0;
                            foreach (MonsterDefinition definition in Bestiary.Entries)
                            {
                                number++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} #{number}";
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health, hits for {definition.Hit}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The Old Cellar Bestiary has 3 entries.\nCellar Rat #1 creeps out of the dark: 40 health, hits for 6.\nCellar Rat #2 creeps out of the dark: 40 health, hits for 6.\nNo Cave Bear in the Old Cellar Bestiary: skipped.\nGiant Rat #3 creeps out of the dark: 90 health, hits for 9.\nCellar Spider #4 creeps out of the dark: 50 health, hits for 7.",
                MustContain = ["public MonsterDefinition? Find(string monsterName)", "public string[] Wave", "cellar.Wave = ", "Bestiary.Find(", "Debug.LogWarning("],
                MustNotContain = ["No Cave Bear in"],
                Hint = "Find loops over `_entries` and returns the one whose `name` matches. In Start, `MonsterDefinition? definition = Bestiary.Find(monsterName);`, then warn and `continue` if it's null.",
                Solution = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [cellarRat, giantRat, cellarSpider]);
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.Bestiary = bestiary;
                    cellar.MonsterPrefab = monsterPrefab;
                    cellar.Wave = ["Cellar Rat", "Cellar Rat", "Cave Bear", "Giant Rat", "Cellar Spider"];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }

                        public MonsterDefinition? Find(string monsterName)
                        {
                            foreach (MonsterDefinition entry in _entries)
                            {
                                if (entry.name == monsterName)
                                {
                                    return entry;
                                }
                            }

                            return null;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition { get; private set; }
                        public int Health { get; private set; }

                        public void Init(MonsterDefinition definition)
                        {
                            Definition = definition;
                            Health = definition.MaxHealth;
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Bestiary? Bestiary;
                        public Monster? MonsterPrefab;
                        public string[] Wave = [];

                        void Start()
                        {
                            if (Bestiary == null || MonsterPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its bestiary and monster prefab in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {Bestiary.name} has {Bestiary.Entries.Count} entries.");
                            int number = 0;
                            foreach (string monsterName in Wave)
                            {
                                MonsterDefinition? definition = Bestiary.Find(monsterName);
                                if (definition == null)
                                {
                                    Debug.LogWarning($"No {monsterName} in the {Bestiary.name}: skipped.");
                                    continue;
                                }

                                number++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} #{number}";
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health, hits for {definition.Hit}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: health of their own",
                Prompt = """
                    Ayla looses an arrow at the first monster out. Give Monster a computed `public int MaxHealth`, read from its definition (0 if there's none), and `public void TakeHit(int damage)`, which lowers its own Health, never below 0. In CellarRoom, add a constant `ArrowDamage` of 22, keep each spawned monster in a `List<Monster>`, and after the wave, if at least two came out, hit the first and log it and the second:

                    ```text
                    The Old Cellar Bestiary has 3 entries.
                    Cellar Rat #1 creeps out of the dark: 40 health, hits for 6.
                    Cellar Rat #2 creeps out of the dark: 40 health, hits for 6.
                    No Cave Bear in the Old Cellar Bestiary: skipped.
                    Giant Rat #3 creeps out of the dark: 90 health, hits for 9.
                    Cellar Spider #4 creeps out of the dark: 50 health, hits for 7.
                    Ayla's arrow hits Cellar Rat #1: 18 of 40 left.
                    Cellar Rat #2 is unhurt: 40 of 40.
                    ```

                    Both rats share one definition, so the second line shows the arrow touched only the first rat.
                    """,
                StarterCode = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [cellarRat, giantRat, cellarSpider]);
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.Bestiary = bestiary;
                    cellar.MonsterPrefab = monsterPrefab;
                    cellar.Wave = ["Cellar Rat", "Cellar Rat", "Cave Bear", "Giant Rat", "Cellar Spider"];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }

                        public MonsterDefinition? Find(string monsterName)
                        {
                            foreach (MonsterDefinition entry in _entries)
                            {
                                if (entry.name == monsterName)
                                {
                                    return entry;
                                }
                            }

                            return null;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition { get; private set; }
                        public int Health { get; private set; }

                        public void Init(MonsterDefinition definition)
                        {
                            Definition = definition;
                            Health = definition.MaxHealth;
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Bestiary? Bestiary;
                        public Monster? MonsterPrefab;
                        public string[] Wave = [];

                        void Start()
                        {
                            if (Bestiary == null || MonsterPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its bestiary and monster prefab in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {Bestiary.name} has {Bestiary.Entries.Count} entries.");
                            int number = 0;
                            foreach (string monsterName in Wave)
                            {
                                MonsterDefinition? definition = Bestiary.Find(monsterName);
                                if (definition == null)
                                {
                                    Debug.LogWarning($"No {monsterName} in the {Bestiary.name}: skipped.");
                                    continue;
                                }

                                number++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} #{number}";
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health, hits for {definition.Hit}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The Old Cellar Bestiary has 3 entries.\nCellar Rat #1 creeps out of the dark: 40 health, hits for 6.\nCellar Rat #2 creeps out of the dark: 40 health, hits for 6.\nNo Cave Bear in the Old Cellar Bestiary: skipped.\nGiant Rat #3 creeps out of the dark: 90 health, hits for 9.\nCellar Spider #4 creeps out of the dark: 50 health, hits for 7.\nAyla's arrow hits Cellar Rat #1: 18 of 40 left.\nCellar Rat #2 is unhurt: 40 of 40.",
                MustContain = ["public int MaxHealth => Definition == null ? 0 : Definition.MaxHealth;", "public void TakeHit(int damage)", "Math.Max(0, Health - damage)", "private const int ArrowDamage = 22;", "List<Monster>", ".TakeHit(ArrowDamage)"],
                MustNotContain = ["18 of", "40 of 40"],
                Hint = "`List<Monster> spawned = [];` before the loop, and `spawned.Add(monster);` in it. After the loop, `if (spawned.Count >= 2)`, then use `spawned[0]` and `spawned[1]`.",
                Solution = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [cellarRat, giantRat, cellarSpider]);
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.Bestiary = bestiary;
                    cellar.MonsterPrefab = monsterPrefab;
                    cellar.Wave = ["Cellar Rat", "Cellar Rat", "Cave Bear", "Giant Rat", "Cellar Spider"];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }

                        public MonsterDefinition? Find(string monsterName)
                        {
                            foreach (MonsterDefinition entry in _entries)
                            {
                                if (entry.name == monsterName)
                                {
                                    return entry;
                                }
                            }

                            return null;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition { get; private set; }
                        public int Health { get; private set; }
                        public int MaxHealth => Definition == null ? 0 : Definition.MaxHealth;

                        public void Init(MonsterDefinition definition)
                        {
                            Definition = definition;
                            Health = definition.MaxHealth;
                        }

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        private const int ArrowDamage = 22;

                        public Bestiary? Bestiary;
                        public Monster? MonsterPrefab;
                        public string[] Wave = [];

                        void Start()
                        {
                            if (Bestiary == null || MonsterPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its bestiary and monster prefab in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {Bestiary.name} has {Bestiary.Entries.Count} entries.");
                            List<Monster> spawned = [];
                            int number = 0;
                            foreach (string monsterName in Wave)
                            {
                                MonsterDefinition? definition = Bestiary.Find(monsterName);
                                if (definition == null)
                                {
                                    Debug.LogWarning($"No {monsterName} in the {Bestiary.name}: skipped.");
                                    continue;
                                }

                                number++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} #{number}";
                                spawned.Add(monster);
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health, hits for {definition.Hit}.");
                            }

                            if (spawned.Count >= 2)
                            {
                                Monster first = spawned[0];
                                first.TakeHit(ArrowDamage);
                                Debug.Log($"Ayla's arrow hits {first.name}: {first.Health} of {first.MaxHealth} left.");
                                Monster second = spawned[1];
                                Debug.Log($"{second.name} is unhurt: {second.Health} of {second.MaxHealth}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.7.8.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: the cellar log",
                Prompt = """
                    Last, the news. Add a `MonsterSpawnedChannel`, a ScriptableObject with `public event Action<Monster>? Raised;` and `Raise(Monster monster)`, and make one called `Monster Spawned`. Give CellarRoom a public reference field `Spawned` for it, required like the others, and raise it with each monster, straight after its line.

                    Add a `CellarLog` script on a game object called `Cellar Log`, linked while it's switched off, made before the Old Cellar. It subscribes in OnEnable and unsubscribes in OnDisable, and keeps a count and a total of the monsters' health, logging both each time:

                    ```text
                    The Old Cellar Bestiary has 3 entries.
                    Cellar Rat #1 creeps out of the dark: 40 health, hits for 6.
                    Cellar log: 1 monster in the cellar, 40 health in all.
                    Cellar Rat #2 creeps out of the dark: 40 health, hits for 6.
                    Cellar log: 2 monsters in the cellar, 80 health in all.
                    No Cave Bear in the Old Cellar Bestiary: skipped.
                    Giant Rat #3 creeps out of the dark: 90 health, hits for 9.
                    Cellar log: 3 monsters in the cellar, 170 health in all.
                    Cellar Spider #4 creeps out of the dark: 50 health, hits for 7.
                    Cellar log: 4 monsters in the cellar, 220 health in all.
                    Ayla's arrow hits Cellar Rat #1: 18 of 40 left.
                    Cellar Rat #2 is unhurt: 40 of 40.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [cellarRat, giantRat, cellarSpider]);
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.Bestiary = bestiary;
                    cellar.MonsterPrefab = monsterPrefab;
                    cellar.Wave = ["Cellar Rat", "Cellar Rat", "Cave Bear", "Giant Rat", "Cellar Spider"];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }

                        public MonsterDefinition? Find(string monsterName)
                        {
                            foreach (MonsterDefinition entry in _entries)
                            {
                                if (entry.name == monsterName)
                                {
                                    return entry;
                                }
                            }

                            return null;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition { get; private set; }
                        public int Health { get; private set; }
                        public int MaxHealth => Definition == null ? 0 : Definition.MaxHealth;

                        public void Init(MonsterDefinition definition)
                        {
                            Definition = definition;
                            Health = definition.MaxHealth;
                        }

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        private const int ArrowDamage = 22;

                        public Bestiary? Bestiary;
                        public Monster? MonsterPrefab;
                        public string[] Wave = [];

                        void Start()
                        {
                            if (Bestiary == null || MonsterPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its bestiary and monster prefab in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {Bestiary.name} has {Bestiary.Entries.Count} entries.");
                            List<Monster> spawned = [];
                            int number = 0;
                            foreach (string monsterName in Wave)
                            {
                                MonsterDefinition? definition = Bestiary.Find(monsterName);
                                if (definition == null)
                                {
                                    Debug.LogWarning($"No {monsterName} in the {Bestiary.name}: skipped.");
                                    continue;
                                }

                                number++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} #{number}";
                                spawned.Add(monster);
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health, hits for {definition.Hit}.");
                            }

                            if (spawned.Count >= 2)
                            {
                                Monster first = spawned[0];
                                first.TakeHit(ArrowDamage);
                                Debug.Log($"Ayla's arrow hits {first.name}: {first.Health} of {first.MaxHealth} left.");
                                Monster second = spawned[1];
                                Debug.Log($"{second.name} is unhurt: {second.Health} of {second.MaxHealth}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The Old Cellar Bestiary has 3 entries.\nCellar Rat #1 creeps out of the dark: 40 health, hits for 6.\nCellar log: 1 monster in the cellar, 40 health in all.\nCellar Rat #2 creeps out of the dark: 40 health, hits for 6.\nCellar log: 2 monsters in the cellar, 80 health in all.\nNo Cave Bear in the Old Cellar Bestiary: skipped.\nGiant Rat #3 creeps out of the dark: 90 health, hits for 9.\nCellar log: 3 monsters in the cellar, 170 health in all.\nCellar Spider #4 creeps out of the dark: 50 health, hits for 7.\nCellar log: 4 monsters in the cellar, 220 health in all.\nAyla's arrow hits Cellar Rat #1: 18 of 40 left.\nCellar Rat #2 is unhurt: 40 of 40.",
                MustContain = ["public class MonsterSpawnedChannel : ScriptableObject", "public event Action<Monster>? Raised;", "public void Raise(Monster monster)", "public MonsterSpawnedChannel? Spawned;", "Spawned.Raise(monster);", "void OnEnable()", "void OnDisable()", "logObject.SetActive(false);"],
                MustNotContain = ["220", "1 monster in"],
                Hint = "Add `Spawned == null` to the cellar's check, so Spawned is safe to use. The log's method takes the Monster, so it can add `monster.Health` to its total; `_count == 1 ? \"monster\" : \"monsters\"` picks the word.",
                Solution = """
                    // Emberfall: the bestiary as assets
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40, 6);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90, 9);
                    MonsterDefinition cellarSpider = MonsterDefinition.MakeAsset("Cellar Spider", 50, 7);
                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary", [cellarRat, giantRat, cellarSpider]);
                    MonsterSpawnedChannel spawnedChannel = ScriptableObject.CreateInstance<MonsterSpawnedChannel>();
                    spawnedChannel.name = "Monster Spawned";
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();

                    GameObject logObject = new GameObject("Cellar Log");
                    logObject.SetActive(false);
                    logObject.AddComponent<CellarLog>().Channel = spawnedChannel;
                    logObject.SetActive(true);

                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.Bestiary = bestiary;
                    cellar.MonsterPrefab = monsterPrefab;
                    cellar.Spawned = spawnedChannel;
                    cellar.Wave = ["Cellar Rat", "Cellar Rat", "Cave Bear", "Giant Rat", "Cellar Spider"];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth, int hit)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            definition._hit = hit;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }

                        public MonsterDefinition? Find(string monsterName)
                        {
                            foreach (MonsterDefinition entry in _entries)
                            {
                                if (entry.name == monsterName)
                                {
                                    return entry;
                                }
                            }

                            return null;
                        }
                    }

                    public class MonsterSpawnedChannel : ScriptableObject
                    {
                        public event Action<Monster>? Raised;

                        public void Raise(Monster monster)
                        {
                            Raised?.Invoke(monster);
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition? Definition { get; private set; }
                        public int Health { get; private set; }
                        public int MaxHealth => Definition == null ? 0 : Definition.MaxHealth;

                        public void Init(MonsterDefinition definition)
                        {
                            Definition = definition;
                            Health = definition.MaxHealth;
                        }

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }
                    }

                    public class CellarLog : MonoBehaviour
                    {
                        public MonsterSpawnedChannel? Channel;

                        private int _count;
                        private int _totalHealth;

                        void OnEnable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised += OnMonsterSpawned;
                            }
                        }

                        void OnDisable()
                        {
                            if (Channel != null)
                            {
                                Channel.Raised -= OnMonsterSpawned;
                            }
                        }

                        private void OnMonsterSpawned(Monster monster)
                        {
                            _count++;
                            _totalHealth += monster.Health;
                            string word = _count == 1 ? "monster" : "monsters";
                            Debug.Log($"Cellar log: {_count} {word} in the cellar, {_totalHealth} health in all.");
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        private const int ArrowDamage = 22;

                        public Bestiary? Bestiary;
                        public Monster? MonsterPrefab;
                        public MonsterSpawnedChannel? Spawned;
                        public string[] Wave = [];

                        void Start()
                        {
                            if (Bestiary == null || MonsterPrefab == null || Spawned == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its bestiary, monster prefab and channel in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {Bestiary.name} has {Bestiary.Entries.Count} entries.");
                            List<Monster> spawned = [];
                            int number = 0;
                            foreach (string monsterName in Wave)
                            {
                                MonsterDefinition? definition = Bestiary.Find(monsterName);
                                if (definition == null)
                                {
                                    Debug.LogWarning($"No {monsterName} in the {Bestiary.name}: skipped.");
                                    continue;
                                }

                                number++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} #{number}";
                                spawned.Add(monster);
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health, hits for {definition.Hit}.");
                                Spawned.Raise(monster);
                            }

                            if (spawned.Count >= 2)
                            {
                                Monster first = spawned[0];
                                first.TakeHit(ArrowDamage);
                                Debug.Log($"Ayla's arrow hits {first.name}: {first.Health} of {first.MaxHealth} left.");
                                Monster second = spawned[1];
                                Debug.Log($"{second.name} is unhurt: {second.Health} of {second.MaxHealth}.");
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
                Id = "5.7.8.pc1",
                Title = "The definitions, the bestiary and the channel",
                Steps = """
                    1. Open Emberfall from Unity Hub. In Assets, make three ScriptableObject Scripts, MonsterDefinition, Bestiary and MonsterSpawnedChannel, with the code below, and save them. As Unity has them, there's no MakeAsset and no ?.
                    2. In the Project window, make a folder Assets/Data, and inside it Monsters and Channels.
                    3. In Monsters, make three definitions with Create > Emberfall > Monster: Cellar Rat (Max Health 40, Hit 6), Giant Rat (90, 9) and Cellar Spider (50, 7).
                    4. In Data, choose Create > Emberfall > Bestiary, name it Old Cellar Bestiary, and give its Entries the three definitions, in that order.
                    5. In Channels, choose Create > Emberfall > Monster Spawned Channel, and name it Monster Spawned.

                    ```
                    using UnityEngine;

                    [CreateAssetMenu(fileName = "New Monster", menuName = "Emberfall/Monster")]
                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;
                        [SerializeField] private int _hit = 6;

                        public int MaxHealth => _maxHealth;
                        public int Hit => _hit;
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    [CreateAssetMenu(fileName = "New Bestiary", menuName = "Emberfall/Bestiary")]
                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries;

                        public IReadOnlyList<MonsterDefinition> Entries => _entries;

                        public MonsterDefinition Find(string monsterName)
                        {
                            foreach (MonsterDefinition entry in _entries)
                            {
                                if (entry.name == monsterName)
                                {
                                    return entry;
                                }
                            }

                            return null;
                        }
                    }
                    ```

                    ```
                    using System;
                    using UnityEngine;

                    [CreateAssetMenu(fileName = "New Monster Spawned Channel", menuName = "Emberfall/Monster Spawned Channel")]
                    public class MonsterSpawnedChannel : ScriptableObject
                    {
                        public event Action<Monster> Raised;

                        public void Raise(Monster monster)
                        {
                            Raised?.Invoke(monster);
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets/Data/Monsters holds Cellar Rat, Cellar Spider and Giant Rat, each with its numbers in the Inspector. Old Cellar Bestiary's Entries list Cellar Rat, Giant Rat and Cellar Spider, as Element 0 to 2. Assets/Data/Channels holds Monster Spawned. Monster still has lesson 5.6.8's code for now, which compiles, so the Create menu works.
                    """,
                Troubleshooting = """
                    - There's no Emberfall > Monster in the Create menu: a script has a red error. Fix it first; nothing new reaches the menu until every script compiles.
                    - You can't drag a definition onto Entries: open the list with its arrow, click + to add an element, and drop the definition onto the element's box.
                    - You made them in Practice: close it, open Emberfall, and make them there. Practice's MonsterDefinition, from lesson 5.7.3, stays where it is.
                    """,
            },
            new PcTask
            {
                Id = "5.7.8.pc2",
                Title = "The cellar spawns from the bestiary",
                Steps = """
                    1. Give Monster and CellarRoom the code below, replacing lesson 5.6.8's, and make a MonoBehaviour Script called CellarLog with the third block. Save them, and check the Console window has no red errors.
                    2. In the Prefabs folder, rename the Cellar Rat prefab to Monster: one prefab now serves every kind. Right-click the Giant Rat variant and choose Delete: its numbers live in the Giant Rat definition now.
                    3. Open the Cellar scene. Make an empty game object called Cellar Log with the CellarLog script, and drag Monster Spawned onto its Channel box.
                    4. Click Old Cellar. Drag Old Cellar Bestiary onto its Bestiary box, the Monster prefab onto Monster Prefab, and Monster Spawned onto Spawned. Check its Wave lists the five names from the code. Save the scene.

                    ```
                    using UnityEngine;

                    public class Monster : MonoBehaviour
                    {
                        public MonsterDefinition Definition { get; private set; }
                        public int Health { get; private set; }
                        public int MaxHealth => Definition == null ? 0 : Definition.MaxHealth;

                        public void Init(MonsterDefinition definition)
                        {
                            Definition = definition;
                            Health = definition.MaxHealth;
                        }

                        public void TakeHit(int damage)
                        {
                            Health = Mathf.Max(0, Health - damage);
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;
                    using UnityEngine.SceneManagement;

                    public class CellarRoom : MonoBehaviour
                    {
                        private const int ArrowDamage = 22;

                        [SerializeField] private Bestiary _bestiary;
                        [SerializeField] private Monster _monsterPrefab;
                        [SerializeField] private MonsterSpawnedChannel _spawned;
                        [SerializeField] private string[] _wave = { "Cellar Rat", "Cellar Rat", "Cave Bear", "Giant Rat", "Cellar Spider" };

                        void Start()
                        {
                            GameSession session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            if (_bestiary == null || _monsterPrefab == null || _spawned == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its bestiary, monster prefab and channel in the Inspector.");
                                return;
                            }

                            Debug.Log($"{session.HeroName} climbs down into the {name}.");
                            Debug.Log($"The {_bestiary.name} has {_bestiary.Entries.Count} entries.");
                            List<Monster> spawned = new List<Monster>();
                            int number = 0;
                            foreach (string monsterName in _wave)
                            {
                                MonsterDefinition definition = _bestiary.Find(monsterName);
                                if (definition == null)
                                {
                                    Debug.LogWarning($"No {monsterName} in the {_bestiary.name}: skipped.");
                                    continue;
                                }

                                number++;
                                Monster monster = Instantiate(_monsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} #{number}";
                                spawned.Add(monster);
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health, hits for {definition.Hit}.");
                                _spawned.Raise(monster);
                            }

                            if (spawned.Count >= 2)
                            {
                                Monster first = spawned[0];
                                first.TakeHit(ArrowDamage);
                                Debug.Log($"{session.HeroName}'s arrow hits {first.name}: {first.Health} of {first.MaxHealth} left.");
                                Monster second = spawned[1];
                                Debug.Log($"{second.name} is unhurt: {second.Health} of {second.MaxHealth}.");
                            }
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class CellarLog : MonoBehaviour
                    {
                        [SerializeField] private MonsterSpawnedChannel _channel;

                        private int _count;
                        private int _totalHealth;

                        void OnEnable()
                        {
                            if (_channel != null)
                            {
                                _channel.Raised += OnMonsterSpawned;
                            }
                        }

                        void OnDisable()
                        {
                            if (_channel != null)
                            {
                                _channel.Raised -= OnMonsterSpawned;
                            }
                        }

                        private void OnMonsterSpawned(Monster monster)
                        {
                            _count++;
                            _totalHealth += monster.Health;
                            string word = _count == 1 ? "monster" : "monsters";
                            Debug.Log($"Cellar log: {_count} {word} in the cellar, {_totalHealth} health in all.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window has no red errors. The Prefabs folder holds one prefab, Monster, whose Monster component shows only its Script box: a copy learns its kind from Init. Old Cellar's Inspector shows Bestiary as Old Cellar Bestiary, Monster Prefab as Monster, Spawned as Monster Spawned, and a Wave of five names; Cellar Log's Channel shows Monster Spawned.
                    """,
                Troubleshooting = """
                    - A red error saying Monster has no definition for Cry, or that Health can't be assigned: a script still has lesson 5.6.8's code. Check CellarRoom has the new code, and that nothing else in Assets uses Cry.
                    - Wave is empty or different: set its size to 5 and type the five names, exactly as in the code.
                    - The Monster prefab won't drop onto Monster Prefab: the box wants a Monster, so check the prefab still has the Monster script on it.
                    """,
            },
            new PcTask
            {
                Id = "5.7.8.pc3",
                Title = "Play the cellar from Boot",
                Steps = """
                    1. Open the Boot scene, make sure Clear on Play is on, and press Play.
                    2. Wait until the cellar has loaded, read the Console window, and look at Old Cellar in the Hierarchy. Stop.
                    3. Click the Cellar Rat definition: its Max Health is still 40, though a cellar rat was wounded while you played.
                    """,
                Expected = """
                    The Console window shows, in order: lesson 5.6.8's lines from Boot and the title, from `Scene loaded: Boot` to `Scene loaded: Cellar`; then `Ayla climbs down into the Old Cellar.`; then the sample run's twelve lines, from `The Old Cellar Bestiary has 3 entries.` to `Cellar Rat #2 is unhurt: 40 of 40.`, with the Cave Bear's line in yellow. While it plays, Old Cellar holds Cellar Rat #1, Cellar Rat #2, Giant Rat #3 and Cellar Spider #4.
                    """,
                Troubleshooting = """
                    - No `Cellar log:` lines: Cellar Log's Channel box is empty, or Cellar Log isn't in the Cellar scene. Link it in Edit mode and save.
                    - Every monster is skipped: the definitions' names don't match the wave's. An asset's name is its file name, so Cellar Rat must be spelled exactly so, in both places.
                    - The arrow line says 0 of 0: Init never ran, or the prefab you linked isn't the Monster prefab. Check Old Cellar's Monster Prefab box.
                    """,
            },
            new PcTask
            {
                Id = "5.7.8.pc4",
                Title = "Commit and push",
                Steps = """
                    1. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    2. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Move the cellar's monsters into definition assets"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The first git status lists as modified Monster.cs, CellarRoom.cs and Cellar.unity; as deleted the Cellar Rat and Giant Rat prefabs, with their meta files; and as untracked the new scripts, the Monster prefab and the Data folder. The second lists everything under Changes to be committed, each new asset with its .meta file, with the Giant Rat prefab deleted and the Cellar Rat prefab either renamed to Monster or shown as one file deleted and one new. git push ends with `main -> main`, and git log --oneline shows the new commit at the top.
                    """,
                Troubleshooting = """
                    - An .asset, .cs or .prefab file is listed without its .meta file: Unity hasn't finished saving. Switch to Unity, choose File > Save Project, and add again.
                    - Nothing is listed as changed: you made the changes in Practice, or didn't save the Cellar scene. Check, save, and run git status again.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.7.8.d1",
                Prompt = """
                    Every monster creeps out with 0 health: this logs `Cellar Rat #1 creeps out of the dark: 0 health.` and so on. Fix it so it logs:

                    ```text
                    Cellar Rat #1 creeps out of the dark: 40 health.
                    Giant Rat #2 creeps out of the dark: 90 health.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90);
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.MonsterPrefab = monsterPrefab;
                    cellar.Wave = [cellarRat, giantRat];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public int Health { get; private set; }

                        public void Init(MonsterDefinition definition)
                        {
                            Health = definition.MaxHealth;
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Monster? MonsterPrefab;
                        public MonsterDefinition[] Wave = [];

                        void Start()
                        {
                            if (MonsterPrefab == null)
                            {
                                Debug.LogError($"{name} has no monster prefab. Link one in the Inspector.");
                                return;
                            }

                            int number = 0;
                            foreach (MonsterDefinition definition in Wave)
                            {
                                number++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.name = $"{definition.name} #{number}";
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health.");
                                monster.Init(definition);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Cellar Rat #1 creeps out of the dark: 40 health.\nGiant Rat #2 creeps out of the dark: 90 health.",
                Hint = "A copy of the generic prefab knows nothing until Init tells it its kind. Is it told before or after its line is logged?",
                Solution = """
                    using Sharpen.Engine;

                    MonsterDefinition cellarRat = MonsterDefinition.MakeAsset("Cellar Rat", 40);
                    MonsterDefinition giantRat = MonsterDefinition.MakeAsset("Giant Rat", 90);
                    Monster monsterPrefab = GameObject.CreatePrefab("Monster").AddComponent<Monster>();
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.MonsterPrefab = monsterPrefab;
                    cellar.Wave = [cellarRat, giantRat];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public int Health { get; private set; }

                        public void Init(MonsterDefinition definition)
                        {
                            Health = definition.MaxHealth;
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Monster? MonsterPrefab;
                        public MonsterDefinition[] Wave = [];

                        void Start()
                        {
                            if (MonsterPrefab == null)
                            {
                                Debug.LogError($"{name} has no monster prefab. Link one in the Inspector.");
                                return;
                            }

                            int number = 0;
                            foreach (MonsterDefinition definition in Wave)
                            {
                                number++;
                                Monster monster = Instantiate(MonsterPrefab, transform);
                                monster.Init(definition);
                                monster.name = $"{definition.name} #{number}";
                                Debug.Log($"{monster.name} creeps out of the dark: {monster.Health} health.");
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.7.8.d2",
                Prompt = """
                    The wave asks for a Giant Rat, and the bestiary has one, but this warns `No Giant rat in the Old Cellar Bestiary: skipped.`. A wave's names must match the assets' names exactly. Fix the wave, not the bestiary, so it logs:

                    ```text
                    Cellar Rat creeps out: 40 health.
                    Giant Rat creeps out: 90 health.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary",
                        [MonsterDefinition.MakeAsset("Cellar Rat", 40), MonsterDefinition.MakeAsset("Giant Rat", 90)]);
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.Bestiary = bestiary;
                    cellar.Wave = ["Cellar Rat", "Giant rat"];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }

                        public MonsterDefinition? Find(string monsterName)
                        {
                            foreach (MonsterDefinition entry in _entries)
                            {
                                if (entry.name == monsterName)
                                {
                                    return entry;
                                }
                            }

                            return null;
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Bestiary? Bestiary;
                        public string[] Wave = [];

                        void Start()
                        {
                            if (Bestiary == null)
                            {
                                Debug.LogError($"{name} has no bestiary. Link one in the Inspector.");
                                return;
                            }

                            foreach (string monsterName in Wave)
                            {
                                MonsterDefinition? definition = Bestiary.Find(monsterName);
                                if (definition == null)
                                {
                                    Debug.LogWarning($"No {monsterName} in the {Bestiary.name}: skipped.");
                                    continue;
                                }

                                Debug.Log($"{definition.name} creeps out: {definition.MaxHealth} health.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Cellar Rat creeps out: 40 health.\nGiant Rat creeps out: 90 health.",
                Hint = "Find compares names with ==, which is ordinal: every letter must match, capitals included (lesson 1.9.7).",
                Solution = """
                    using Sharpen.Engine;

                    Bestiary bestiary = Bestiary.MakeAsset("Old Cellar Bestiary",
                        [MonsterDefinition.MakeAsset("Cellar Rat", 40), MonsterDefinition.MakeAsset("Giant Rat", 90)]);
                    CellarRoom cellar = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    cellar.Bestiary = bestiary;
                    cellar.Wave = ["Cellar Rat", "Giant Rat"];
                    Application.Run();

                    public class MonsterDefinition : ScriptableObject
                    {
                        [SerializeField] private int _maxHealth = 40;

                        public int MaxHealth => _maxHealth;

                        public static MonsterDefinition MakeAsset(string assetName, int maxHealth)
                        {
                            MonsterDefinition definition = ScriptableObject.CreateInstance<MonsterDefinition>();
                            definition.name = assetName;
                            definition._maxHealth = maxHealth;
                            return definition;
                        }
                    }

                    public class Bestiary : ScriptableObject
                    {
                        [SerializeField] private MonsterDefinition[] _entries = [];

                        public static Bestiary MakeAsset(string assetName, MonsterDefinition[] entries)
                        {
                            Bestiary bestiary = ScriptableObject.CreateInstance<Bestiary>();
                            bestiary.name = assetName;
                            bestiary._entries = entries;
                            return bestiary;
                        }

                        public MonsterDefinition? Find(string monsterName)
                        {
                            foreach (MonsterDefinition entry in _entries)
                            {
                                if (entry.name == monsterName)
                                {
                                    return entry;
                                }
                            }

                            return null;
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Bestiary? Bestiary;
                        public string[] Wave = [];

                        void Start()
                        {
                            if (Bestiary == null)
                            {
                                Debug.LogError($"{name} has no bestiary. Link one in the Inspector.");
                                return;
                            }

                            foreach (string monsterName in Wave)
                            {
                                MonsterDefinition? definition = Bestiary.Find(monsterName);
                                if (definition == null)
                                {
                                    Debug.LogWarning($"No {monsterName} in the {Bestiary.name}: skipped.");
                                    continue;
                                }

                                Debug.Log($"{definition.name} creeps out: {definition.MaxHealth} health.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does one generic Monster prefab serve every kind of monster here?",
                null,
                ["Each copy is told its definition with Init, so the kind lives in the asset, not the prefab", "Prefabs can't hold different values", "Unity allows only one prefab per scene", "The definitions are prefabs too"],
                0,
                "A new kind of monster is then a new asset and a line in the bestiary, with no new prefab or code."),
            new QuizQuestion(
                "Why does Bestiary give others an IReadOnlyList rather than its array?",
                null,
                ["So no script can swap or change the asset's entries, which everything shares", "Because Unity can't serialize arrays", "So the Inspector shows a list", "Because IReadOnlyList is faster"],
                0,
                "The array stays private and serialized for the Inspector; others get a read-only view, as definitions give read-only properties."),
            new QuizQuestion(
                "Ayla's arrow wounds Cellar Rat #1. Why is Cellar Rat #2 still on 40?",
                null,
                ["Each monster keeps its own Health; the shared definition is only read", "The arrow missed", "Each copy has its own copy of the definition", "Health resets every frame"],
                0,
                "Both rats link the same Cellar Rat definition, but the arrow changes only the first rat's own Health."),
            new QuizQuestion(
                "What does the Monster Spawned channel let the cellar log do?",
                null,
                ["Hear about each monster as it arrives, without the cellar knowing the log exists", "Spawn monsters itself", "Change the monsters' definitions", "Save the monsters to a file"],
                0,
                "The cellar raises the channel; whatever links it and listens hears the news."),
        ],
        RecapCards =
        [
            new RecapCard("5.7.8.c1", "How does a spawner make a monster of a given kind from one generic prefab?", "It copies the prefab with Instantiate, then calls the copy's Init with the definition, which sets its kind and its starting health."),
            new RecapCard("5.7.8.c2", "What does a bestiary asset hold, and how do others read it?", "A private serialized array of definitions, shown in the Inspector, and a read-only IReadOnlyList view of it for scripts, plus a Find by name."),
            new RecapCard("5.7.8.c3", "Where do the monsters' numbers live in the Old Cellar now?", "In definition assets, one per kind, listed in the cellar's bestiary. The prefab and the scripts hold no numbers."),
        ],
    };
}
