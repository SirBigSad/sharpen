namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.6, Prefabs and scenes: building a game from reusable parts and separate places, for someone who has finished
/// Parts 1 to 4 and units 5.1 to 5.5. Prefabs as game objects saved as assets, made on the phone with
/// GameObject.CreatePrefab (Sharpen's stand-in for dragging a game object into the Project window) and reached through
/// reference fields, with their scripts never running; prefab instances placed in the Editor, and Instantiate, which
/// copies what Unity saves (lesson 5.5.3), names the copy with (Clone), runs Awake and OnEnable before it returns, and
/// makes no link to the prefab; overrides and variants, which live in the Editor, so lesson 5.6.3 is practised at the PC
/// and its examples copy a base and change values, with a plain C# model of how an override wins; scenes, with the
/// Build Profiles window's scene list, SceneManager.AddScene as Sharpen's stand-in for a scene built in the Editor, and
/// the first LoadScene before Application.Run standing for the first scene on the list; LoadScene while playing, which
/// waits for the end of the frame, closes every open scene and raises sceneLoaded after OnEnable and before Start, with
/// LoadSceneMode.Additive and LoadSceneAsync in words only; DontDestroyOnLoad, the DontDestroyOnLoad scene, a static
/// Instance to reach a persistent object from other scenes, and the check in Awake that destroys a second one; and a
/// bootstrap scene that makes the game session once and loads the title, with scenes that load Boot themselves when
/// played first in the Editor. It ends with Emberfall's Boot, Title and Cellar scenes, a session that outlives them and
/// rats copied from a prefab and a variant, built in Emberfall's Unity project and committed to Git.
///
/// On the phone, once a program has scenes, every game object is made in a scene's method, and prefabs come first in
/// the set-up lines. Programs that log from more than one script have a cause-and-effect order (one script logs, or
/// messages and loads come in an order Unity documents). Timings are chosen so no wait ends on a frame boundary at 30
/// frames a second. Unity code in PC tasks keeps to C# 9, without nullable annotations, and uses private serialized
/// fields where the phone's set-up lines set public ones. The scene list's place in the Build Profiles window differs
/// between Unity versions, so its PC tasks say how to find it in either.
/// </summary>
internal static class Unit_5_6
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        PrefabsReusableObjects(),
        InstantiateMakingCopies(),
        PrefabVariantsAndOverrides(),
        Scenes(),
        LoadingScenes(),
        ObjectsThatOutliveAScene(),
        ABootstrapScene(),
        ProjectFromTheTitleToTheFirstRoom(),
    ];

    private static LessonContent PrefabsReusableObjects() => new()
    {
        LessonId = "5.6.1",
        Concept = """
            Emberfall's Pinewood needs wolves: a pack by the river, two at the den, one more on the road at night. Each has the same Wolf script with the same values. You could build every one by hand, but then making wolves bite harder means finding and changing every one of them. Unity has a better way.

            A **prefab** is a game object saved as an asset, with its components and children, ready to be copied into scenes as often as you like. The name is short for prefabricated: made in advance, like the walls of a house built in a workshop and put up on site.

            **Why you'd want it.** Set a wolf up once, and the Pinewood can have as many as it needs. Change the prefab, and every wolf linked to it changes with it. And while the game plays, your code can make a new wolf from the prefab whenever one is needed, which is the next lesson.

            Think of a blacksmith's mould. She shapes it once, with every detail, then pours as many horseshoes as she needs, all alike. The mould itself never goes on a horse.

            **In Unity.** You make a prefab by dragging a game object from the Hierarchy into the Project window. Unity saves it as an asset whose file name ends .prefab, shown with a blue cube icon. The game object you dragged stays in the scene, and its name turns blue: it's now a copy linked to the prefab, which lesson 5.6.2 explains. To change the prefab itself, double-click it: Unity opens it in **prefab editing mode**, where the Hierarchy shows only the prefab, and every change you make reaches everything linked to it.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
            wolfPrefab.Health = 40;
            Den den = new GameObject("Wolf Den").AddComponent<Den>();
            den.WolfPrefab = wolfPrefab;
            Application.Run();

            public class Wolf : MonoBehaviour
            {
                public int Health = 30;

                void Start()
                {
                    Debug.Log($"{name} prowls the woods.");
                }
            }

            public class Den : MonoBehaviour
            {
                public Wolf? WolfPrefab;

                void Start()
                {
                    if (WolfPrefab == null)
                    {
                        Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                        return;
                    }

                    Debug.Log($"{name} is linked to the {WolfPrefab.name} prefab: {WolfPrefab.Health} health.");
                }
            }
            ```

            ```text
            Wolf Den is linked to the Grey Wolf prefab: 40 health.
            ```

            **Piece by piece:**

            - `GameObject.CreatePrefab("Grey Wolf")` makes a game object that's in no scene. It's Sharpen's stand-in for the prefab asset you'd make in the Editor: Unity itself has no CreatePrefab, as its prefabs are made by dragging.
            - `.AddComponent<Wolf>()` sets it up like any other game object. Its result is the prefab's Wolf, kept in `wolfPrefab`.
            - `wolfPrefab.Health = 40;` stands for typing 40 into the prefab's Inspector.
            - `public Wolf? WolfPrefab;` is a **reference field** (lesson 5.5.6) for a Wolf. In Unity you'd fill it by dragging the prefab from the Project window onto its box. A prefab fits any reference field whose type it has: this one wants a Wolf, and the prefab has one.
            - `den.WolfPrefab = wolfPrefab;` is that drag.
            - Den's Start reads the prefab's name and health as it would any object's.

            **Not in the scene.** The wolf's Start never runs, and nor would its Awake or Update: a prefab is an asset, like a script file, not a thing in the game. Only copies of it are in scenes, and their scripts run. That's why the program logs one line, not two. On your phone, the Hierarchy view doesn't list the prefab either.

            **Its parts.** A prefab can hold children, as any game object can. Make a game object, put it under the prefab with SetParent, and only then add its components. In that order, because a game object made with new GameObject starts out in the scene: components added before it moves would wake up there first.

            **The rules:**

            1. A prefab is a game object saved as an asset, with its components and children.
            2. In Unity, drag a game object from the Hierarchy into the Project window to make one, and double-click it to change it.
            3. On your phone, `GameObject.CreatePrefab(name)` makes one, which you set up like any game object.
            4. A prefab isn't in any scene, so its scripts never run.
            5. A script in the scene reaches a prefab through a reference field.

            **Common mistakes:**

            - Making it with new GameObject. Then it's in the scene, and its scripts run.
            - Expecting a prefab's Start to run. Only copies run.
            - Forgetting AddComponent: `Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf");` is **CS0029**, Cannot implicitly convert type 'Sharpen.Engine.GameObject' to 'Wolf'. CreatePrefab gives back a game object; AddComponent gives back its Wolf.
            - In Unity, dragging the scene's copy from the Hierarchy into the field, rather than the prefab from the Project window. That links one game object in the scene, not the prefab.
            """,
        UnderTheHood = """
            **A prefab file.** With Asset Serialization set to Force Text (lesson 5.2.7), a .prefab file is text, written the same way as a scene: a block for the game object, one for each component, and a line for each serialized field, such as `Health: 40`. Like every asset it has a meta file beside it, holding its ID, and that ID is how a scene or a reference field points at it. Keep both in Git.

            **Linked copies.** A copy dragged into a scene isn't saved as a whole copy. The scene saves a link to the prefab, by its ID, and only what's different about this copy. That's how a change to the prefab reaches every copy, and lesson 5.6.3 is about the differences.

            **On your phone.** Sharpen keeps a list of the game objects in the scene, and runs the scripts on those. CreatePrefab makes a game object that isn't on the list, so nothing ever calls its messages, and nothing finds it: GameObject.Find (lesson 5.3.9) gives null for a prefab.
            """,
        Words =
        [
            new GlossaryWord("prefab editing mode", "The Unity Editor's view for changing a prefab asset itself, opened by double-clicking it. Changes made there reach every copy linked to it."),
        ],
        Examples =
        [
            new WorkedExample(
                "A wolf that waits",
                """
                using Sharpen.Engine;

                GameObject wolfPrefab = GameObject.CreatePrefab("Grey Wolf");
                wolfPrefab.AddComponent<Wolf>();
                new GameObject("Hunter").AddComponent<Hunter>();
                Application.Run();

                public class Wolf : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name} howls.");
                    }
                }

                public class Hunter : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name} listens, but the woods are quiet.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Hunter listens, but the woods are quiet.
                ```

                Two game objects, each with a script that logs in Start, but only one of them is in the scene. The Grey Wolf is a prefab: it waits to be copied, and nothing calls its Start. The Hunter is in the scene, so its Start runs.

                **Try this:** change `GameObject.CreatePrefab("Grey Wolf")` to `new GameObject("Grey Wolf")`. Now the wolf is in the scene too, and `Grey Wolf howls.` appears. Unity promises no order between the two Starts (lesson 5.4.7); on your phone, the wolf goes first, as it was made first.
                """),
            new WorkedExample(
                "A den and its prefab",
                """
                using Sharpen.Engine;

                Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                wolfPrefab.Health = 40;
                Den den = new GameObject("Wolf Den").AddComponent<Den>();
                den.WolfPrefab = wolfPrefab;
                Application.Run();

                public class Wolf : MonoBehaviour
                {
                    public int Health = 30;

                    void Start()
                    {
                        Debug.Log($"{name} prowls the woods.");
                    }
                }

                public class Den : MonoBehaviour
                {
                    public Wolf? WolfPrefab;

                    void Start()
                    {
                        if (WolfPrefab == null)
                        {
                            Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} is linked to the {WolfPrefab.name} prefab: {WolfPrefab.Health} health.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Wolf Den is linked to the Grey Wolf prefab: 40 health.
                ```

                The set-up lines make the prefab, give it 40 health as its Inspector would, and link it to the den's reference field, as dragging it there would. The den reads the prefab like any object. The prefab's own Start, with its `prowls the woods`, never runs.

                **Try this:** take out the line `den.WolfPrefab = wolfPrefab;`. The field stays null, and the red error says what to do.
                """),
            new WorkedExample(
                "A goblin and its dagger",
                """
                using Sharpen.Engine;

                GameObject goblinPrefab = GameObject.CreatePrefab("Goblin");
                Goblin goblin = goblinPrefab.AddComponent<Goblin>();
                goblin.Health = 25;
                GameObject dagger = new GameObject("Rusty Dagger");
                dagger.transform.SetParent(goblinPrefab.transform);
                Weapon weapon = dagger.AddComponent<Weapon>();
                weapon.Damage = 4;
                Camp camp = new GameObject("Goblin Camp").AddComponent<Camp>();
                camp.GoblinPrefab = goblin;
                Application.Run();

                public class Weapon : MonoBehaviour
                {
                    public int Damage = 2;
                }

                public class Goblin : MonoBehaviour
                {
                    public int Health = 20;
                }

                public class Camp : MonoBehaviour
                {
                    public Goblin? GoblinPrefab;

                    void Start()
                    {
                        if (GoblinPrefab == null)
                        {
                            Debug.LogError($"{name} has no goblin prefab. Link one in the Inspector.");
                            return;
                        }

                        Debug.Log($"{name} is linked to the {GoblinPrefab.name} prefab: {GoblinPrefab.Health} health.");
                        Weapon? carried = GoblinPrefab.GetComponentInChildren<Weapon>();
                        if (carried != null)
                        {
                            Debug.Log($"Each goblin carries a {carried.name}: {carried.Damage} damage.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Goblin Camp is linked to the Goblin prefab: 25 health.
                Each goblin carries a Rusty Dagger: 4 damage.
                ```

                The prefab has a child, the Rusty Dagger, made in the order the lesson gives: made, put under the prefab, then given its Weapon. Every copy of the goblin will have its own dagger. GetComponentInChildren (lesson 5.4.10) works on a prefab as on any game object.

                **Try this:** give the prefab a second child, a `Shield` with no components, and log `GoblinPrefab.transform.childCount`. It says 2.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                new GameObject("Old Den").AddComponent<Den>();
                Application.Run();

                public class Wolf : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Grey Wolf howls.");
                    }
                }

                public class Den : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Old Den waits.");
                    }
                }
                """,
                "What does this print?",
                ["Old Den waits.", "Grey Wolf howls., then Old Den waits.", "Grey Wolf howls.", "Nothing: a prefab stops the game"],
                0,
                "The wolf is a prefab, which isn't in any scene, so its Start never runs. The den is in the scene, so its Start does."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                wolfPrefab.Health = 45;
                Den den = new GameObject("Den").AddComponent<Den>();
                den.WolfPrefab = wolfPrefab;
                Application.Run();

                public class Wolf : MonoBehaviour
                {
                    public int Health = 30;
                }

                public class Den : MonoBehaviour
                {
                    public Wolf? WolfPrefab;

                    void Start()
                    {
                        if (WolfPrefab != null)
                        {
                            Debug.Log($"{WolfPrefab.name}: {WolfPrefab.Health}");
                        }
                    }
                }
                """,
                "What does this print?",
                ["Grey Wolf: 45", "Grey Wolf: 30", "Den: 45", "Nothing, because a prefab's values can't be read"],
                0,
                "The prefab is set up like any game object: its Health is 45. The den reads it through the reference field."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject.CreatePrefab("Grey Wolf");
                Debug.Log(GameObject.Find("Grey Wolf") == null);
                """,
                "What does this print?",
                ["True", "False", "Grey Wolf", "Nothing, because Find only works in Start"],
                0,
                "GameObject.Find searches the game objects in the scene, and a prefab isn't in one, so Find gives null."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.6.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Into the Project window",
                Prompt = """
                    The Cave Bear should be a prefab, waiting to be copied, not a bear in the scene. Change the line that makes it, so it's made with GameObject.CreatePrefab. Then only the hunter logs:

                    ```text
                    Hunter waits by the cave mouth.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Bear bear = new GameObject("Cave Bear").AddComponent<Bear>();
                    bear.Health = 90;
                    new GameObject("Hunter").AddComponent<Hunter>();
                    Application.Run();

                    public class Bear : MonoBehaviour
                    {
                        public int Health = 60;

                        void Start()
                        {
                            Debug.Log($"The {name} roars: {Health} health.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} waits by the cave mouth.");
                        }
                    }
                    """,
                ExpectedOutput = "Hunter waits by the cave mouth.",
                MustContain = ["GameObject.CreatePrefab(\"Cave Bear\")"],
                MustNotContain = ["new GameObject(\"Cave Bear\")"],
                Hint = "Only the first line changes: `GameObject.CreatePrefab(\"Cave Bear\")` takes the place of `new GameObject(\"Cave Bear\")`, and AddComponent stays.",
                Solution = """
                    using Sharpen.Engine;

                    Bear bear = GameObject.CreatePrefab("Cave Bear").AddComponent<Bear>();
                    bear.Health = 90;
                    new GameObject("Hunter").AddComponent<Hunter>();
                    Application.Run();

                    public class Bear : MonoBehaviour
                    {
                        public int Health = 60;

                        void Start()
                        {
                            Debug.Log($"The {name} roars: {Health} health.");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} waits by the cave mouth.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A den linked to its prefab",
                Prompt = """
                    Write a program with a prefab called `Grey Wolf`, holding a `Wolf` script with two public fields: `Health`, starting at 30, and `Bite`, starting at 4. The set-up lines set the prefab's Health to 40. A game object called `Wolf Den` holds a `Den` script, with a public reference field `WolfPrefab` for a Wolf, which the set-up lines link to the prefab. Den's Start logs an error and returns if nothing's linked; otherwise it logs:

                    ```text
                    Wolf Den is linked to the Grey Wolf prefab: 40 health, bites for 4.
                    ```
                    """,
                ExpectedOutput = "Wolf Den is linked to the Grey Wolf prefab: 40 health, bites for 4.",
                MustContain = ["GameObject.CreatePrefab(\"Grey Wolf\")", "public int Health = 30;", "public int Bite = 4;", "public Wolf? WolfPrefab;", ".WolfPrefab = ", "WolfPrefab == null", "{WolfPrefab.Health}", "{WolfPrefab.Bite}"],
                MustNotContain = ["40 health", "new GameObject(\"Grey Wolf\")"],
                Hint = "`Wolf wolfPrefab = GameObject.CreatePrefab(\"Grey Wolf\").AddComponent<Wolf>();` keeps the prefab's Wolf. Then set its Health, make the den, and link the two.",
                Solution = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 40;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                        public int Bite = 4;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {WolfPrefab.name} prefab: {WolfPrefab.Health} health, bites for {WolfPrefab.Bite}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A potion on the shelf",
                Prompt = """
                    Write a program with a prefab called `Healing Potion`, holding a `Potion` script with two public fields: `Heals`, starting at 20, and `Price`, starting at 3. The set-up lines set Heals to 25 and Price to 4. A game object called `Apothecary` holds a `Shop` script, with a public reference field `PotionPrefab` for a Potion, linked to the prefab. Shop's Start logs an error and returns if nothing's linked; otherwise it logs:

                    ```text
                    The Apothecary sells the Healing Potion: heals 25 for 4 gold.
                    ```
                    """,
                ExpectedOutput = "The Apothecary sells the Healing Potion: heals 25 for 4 gold.",
                MustContain = ["GameObject.CreatePrefab(\"Healing Potion\")", "public int Heals = 20;", "public int Price = 3;", "public Potion? PotionPrefab;", ".PotionPrefab = ", "PotionPrefab == null", "{PotionPrefab.Heals}", "{PotionPrefab.Price}"],
                MustNotContain = ["heals 25", "4 gold"],
                Hint = "The same shape as the den: make the prefab and keep its Potion, set its two fields, make the Apothecary, and link them. The log reads `{PotionPrefab.name}`, `{PotionPrefab.Heals}` and `{PotionPrefab.Price}`.",
                Solution = """
                    using Sharpen.Engine;

                    Potion potionPrefab = GameObject.CreatePrefab("Healing Potion").AddComponent<Potion>();
                    potionPrefab.Heals = 25;
                    potionPrefab.Price = 4;
                    Shop shop = new GameObject("Apothecary").AddComponent<Shop>();
                    shop.PotionPrefab = potionPrefab;
                    Application.Run();

                    public class Potion : MonoBehaviour
                    {
                        public int Heals = 20;
                        public int Price = 3;
                    }

                    public class Shop : MonoBehaviour
                    {
                        public Potion? PotionPrefab;

                        void Start()
                        {
                            if (PotionPrefab == null)
                            {
                                Debug.LogError($"{name} has no potion prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {name} sells the {PotionPrefab.name}: heals {PotionPrefab.Heals} for {PotionPrefab.Price} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.1.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the graveyard",
                Prompt = """
                    Without looking back, write a program with a prefab called `Skeleton`, holding an `Undead` script with a public field `Health`, starting at 35. The set-up lines set the prefab's Health to 45. A game object called `Old Graveyard` holds a `Graveyard` script, with a public reference field `SkeletonPrefab` for an Undead, linked to the prefab. Its Start logs an error and returns if nothing's linked; otherwise it logs:

                    ```text
                    Old Graveyard is linked to the Skeleton prefab: 45 health.
                    ```
                    """,
                ExpectedOutput = "Old Graveyard is linked to the Skeleton prefab: 45 health.",
                MustContain = ["GameObject.CreatePrefab(\"Skeleton\")", "public int Health = 35;", "public Undead? SkeletonPrefab;", ".SkeletonPrefab = ", "SkeletonPrefab == null", "{SkeletonPrefab.Health}"],
                MustNotContain = ["45 health", "new GameObject(\"Skeleton\")"],
                Hint = "Four set-up lines and Application.Run: make the prefab and keep its Undead, set its Health, make the graveyard and keep its Graveyard, and link them.",
                Solution = """
                    using Sharpen.Engine;

                    Undead skeletonPrefab = GameObject.CreatePrefab("Skeleton").AddComponent<Undead>();
                    skeletonPrefab.Health = 45;
                    Graveyard graveyard = new GameObject("Old Graveyard").AddComponent<Graveyard>();
                    graveyard.SkeletonPrefab = skeletonPrefab;
                    Application.Run();

                    public class Undead : MonoBehaviour
                    {
                        public int Health = 35;
                    }

                    public class Graveyard : MonoBehaviour
                    {
                        public Undead? SkeletonPrefab;

                        void Start()
                        {
                            if (SkeletonPrefab == null)
                            {
                                Debug.LogError($"{name} has no skeleton prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {SkeletonPrefab.name} prefab: {SkeletonPrefab.Health} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A bandit and his bow",
                Prompt = """
                    Give the Bandit prefab a child called `Short Bow`, holding the Weapon script, with its Damage set to 5. Make the child, put it under the prefab with SetParent, and only then add its Weapon. Then the hideout logs a second line about it, found with GetComponentInChildren:

                    ```text
                    Bandit Hideout is linked to the Bandit prefab: 30 health.
                    Each bandit carries a Short Bow: 5 damage.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject banditPrefab = GameObject.CreatePrefab("Bandit");
                    Bandit bandit = banditPrefab.AddComponent<Bandit>();
                    bandit.Health = 30;
                    Hideout hideout = new GameObject("Bandit Hideout").AddComponent<Hideout>();
                    hideout.BanditPrefab = bandit;
                    Application.Run();

                    public class Weapon : MonoBehaviour
                    {
                        public int Damage = 3;
                    }

                    public class Bandit : MonoBehaviour
                    {
                        public int Health = 20;
                    }

                    public class Hideout : MonoBehaviour
                    {
                        public Bandit? BanditPrefab;

                        void Start()
                        {
                            if (BanditPrefab == null)
                            {
                                Debug.LogError($"{name} has no bandit prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {BanditPrefab.name} prefab: {BanditPrefab.Health} health.");
                        }
                    }
                    """,
                ExpectedOutput = "Bandit Hideout is linked to the Bandit prefab: 30 health.\nEach bandit carries a Short Bow: 5 damage.",
                MustContain = ["new GameObject(\"Short Bow\")", "SetParent(banditPrefab.transform)", ".Damage = 5;", "GetComponentInChildren<Weapon>()"],
                MustNotContain = ["5 damage", "carries a Short Bow"],
                Hint = "Set-up: `GameObject bow = new GameObject(\"Short Bow\");`, then `bow.transform.SetParent(banditPrefab.transform);`, then add the Weapon and set its Damage. In Start, `Weapon? carried = BanditPrefab.GetComponentInChildren<Weapon>();`, and log it if it isn't null.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject banditPrefab = GameObject.CreatePrefab("Bandit");
                    Bandit bandit = banditPrefab.AddComponent<Bandit>();
                    bandit.Health = 30;
                    GameObject bow = new GameObject("Short Bow");
                    bow.transform.SetParent(banditPrefab.transform);
                    Weapon weapon = bow.AddComponent<Weapon>();
                    weapon.Damage = 5;
                    Hideout hideout = new GameObject("Bandit Hideout").AddComponent<Hideout>();
                    hideout.BanditPrefab = bandit;
                    Application.Run();

                    public class Weapon : MonoBehaviour
                    {
                        public int Damage = 3;
                    }

                    public class Bandit : MonoBehaviour
                    {
                        public int Health = 20;
                    }

                    public class Hideout : MonoBehaviour
                    {
                        public Bandit? BanditPrefab;

                        void Start()
                        {
                            if (BanditPrefab == null)
                            {
                                Debug.LogError($"{name} has no bandit prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {BanditPrefab.name} prefab: {BanditPrefab.Health} health.");
                            Weapon? carried = BanditPrefab.GetComponentInChildren<Weapon>();
                            if (carried != null)
                            {
                                Debug.Log($"Each bandit carries a {carried.name}: {carried.Damage} damage.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A troll in two parts",
                Prompt = """
                    Write a program with a prefab called `River Troll` holding two scripts: `Stats`, with a public field `Health` starting at 80, and `Loot`, with public fields `Item` starting at `"Troll Hide"` and `Count` starting at 1. The set-up lines set Health to 110 and Count to 3.

                    A game object called `Bestiary` holds a `Bestiary` script whose public reference field `TrollPrefab` is a GameObject, linked to the prefab itself. Its Start logs an error and returns if nothing's linked. Then it gets the prefab's Stats and Loot with GetComponent, logs an error and returns if either is missing, and otherwise logs:

                    ```text
                    River Troll: 110 health, drops 3 Troll Hide.
                    ```
                    """,
                ExpectedOutput = "River Troll: 110 health, drops 3 Troll Hide.",
                MustContain = ["GameObject.CreatePrefab(\"River Troll\")", "public int Health = 80;", "public string Item = \"Troll Hide\";", "public int Count = 1;", "public GameObject? TrollPrefab;", "GetComponent<Stats>()", "GetComponent<Loot>()"],
                MustNotContain = ["110 health", "drops 3"],
                Hint = "Keep the prefab's game object in a variable, so you can add both scripts to it and link it. In Start: `Stats? stats = TrollPrefab.GetComponent<Stats>();`, the same for Loot, then `if (stats == null || loot == null)`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject trollPrefab = GameObject.CreatePrefab("River Troll");
                    Stats trollStats = trollPrefab.AddComponent<Stats>();
                    trollStats.Health = 110;
                    Loot trollLoot = trollPrefab.AddComponent<Loot>();
                    trollLoot.Count = 3;
                    Bestiary bestiary = new GameObject("Bestiary").AddComponent<Bestiary>();
                    bestiary.TrollPrefab = trollPrefab;
                    Application.Run();

                    public class Stats : MonoBehaviour
                    {
                        public int Health = 80;
                    }

                    public class Loot : MonoBehaviour
                    {
                        public string Item = "Troll Hide";
                        public int Count = 1;
                    }

                    public class Bestiary : MonoBehaviour
                    {
                        public GameObject? TrollPrefab;

                        void Start()
                        {
                            if (TrollPrefab == null)
                            {
                                Debug.LogError($"{name} has no troll prefab. Link one in the Inspector.");
                                return;
                            }

                            Stats? stats = TrollPrefab.GetComponent<Stats>();
                            Loot? loot = TrollPrefab.GetComponent<Loot>();
                            if (stats == null || loot == null)
                            {
                                Debug.LogError($"The {TrollPrefab.name} prefab needs Stats and Loot.");
                                return;
                            }

                            Debug.Log($"{TrollPrefab.name}: {stats.Health} health, drops {loot.Count} {loot.Item}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "What the smuggler carries",
                Prompt = """
                    Write a program with a prefab called `Smuggler` with three children, in this order: `Lantern`, `Rope` and `Crate of Salt`. They need no components. A game object called `Smugglers' Cove` holds a `Cove` script whose public reference field `SmugglerPrefab` is a GameObject, linked to the prefab. Its Start logs an error and returns if nothing's linked; otherwise it logs how many children the prefab has, with childCount, and then each child's name, with a foreach over the prefab's Transform (lesson 5.3.3):

                    ```text
                    Each Smuggler carries 3 things:
                    - Lantern
                    - Rope
                    - Crate of Salt
                    ```
                    """,
                ExpectedOutput = "Each Smuggler carries 3 things:\n- Lantern\n- Rope\n- Crate of Salt",
                MustContain = ["GameObject.CreatePrefab(\"Smuggler\")", "public GameObject? SmugglerPrefab;", "childCount", "foreach (Transform"],
                MustNotContain = ["3 things", "- Lantern"],
                Hint = "Each child is `new GameObject(\"Rope\").transform.SetParent(smugglerPrefab.transform);`. In Start, `foreach (Transform part in SmugglerPrefab.transform)` visits the children in order.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject smugglerPrefab = GameObject.CreatePrefab("Smuggler");
                    new GameObject("Lantern").transform.SetParent(smugglerPrefab.transform);
                    new GameObject("Rope").transform.SetParent(smugglerPrefab.transform);
                    new GameObject("Crate of Salt").transform.SetParent(smugglerPrefab.transform);
                    Cove cove = new GameObject("Smugglers' Cove").AddComponent<Cove>();
                    cove.SmugglerPrefab = smugglerPrefab;
                    Application.Run();

                    public class Cove : MonoBehaviour
                    {
                        public GameObject? SmugglerPrefab;

                        void Start()
                        {
                            if (SmugglerPrefab == null)
                            {
                                Debug.LogError($"{name} has no smuggler prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"Each {SmugglerPrefab.name} carries {SmugglerPrefab.transform.childCount} things:");
                            foreach (Transform part in SmugglerPrefab.transform)
                            {
                                Debug.Log($"- {part.name}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The Pinewood bestiary",
                Prompt = """
                    Write a program with a `Beast` script, with public fields `Health`, starting at 30, and `Sound`, starting at `"growls"`. Make three prefabs with it, through a method of your own among the top-level statements, `Beast MakeBeast(string beastName, int health, string sound)`, which makes the prefab, sets both fields and gives back its Beast: `Grey Wolf` (40, howls), `Cave Bear` (90, roars) and `Marsh Lurker` (70, hisses).

                    A game object called `Pinewood Bestiary` holds a `Bestiary` script with a public array of Beasts, `Entries`, starting empty, which the set-up lines fill with the three prefabs in that order. Its Start logs an error and returns if the array is empty. Otherwise it logs how many entries there are, then each beast, then the one with the most health:

                    ```text
                    The Pinewood Bestiary has 3 entries:
                    - Grey Wolf howls: 40 health
                    - Cave Bear roars: 90 health
                    - Marsh Lurker hisses: 70 health
                    Toughest: Cave Bear
                    ```
                    """,
                ExpectedOutput = "The Pinewood Bestiary has 3 entries:\n- Grey Wolf howls: 40 health\n- Cave Bear roars: 90 health\n- Marsh Lurker hisses: 70 health\nToughest: Cave Bear",
                MustContain = ["Beast MakeBeast(string beastName, int health, string sound)", "GameObject.CreatePrefab(beastName)", "public int Health = 30;", "public string Sound = \"growls\";", "public Beast[] Entries", ".Entries = ", "foreach (Beast"],
                MustNotContain = ["90 health", "Toughest: Cave Bear"],
                Hint = "An array of a script's type is serializable (lesson 5.5.3), so the Inspector would show it as a list to drag prefabs into. Keep the toughest so far in a variable, starting with `Entries[0]`, and swap it in the loop when a beast has more health.",
                Solution = """
                    using Sharpen.Engine;

                    Beast wolf = MakeBeast("Grey Wolf", 40, "howls");
                    Beast bear = MakeBeast("Cave Bear", 90, "roars");
                    Beast lurker = MakeBeast("Marsh Lurker", 70, "hisses");
                    Bestiary bestiary = new GameObject("Pinewood Bestiary").AddComponent<Bestiary>();
                    bestiary.Entries = [wolf, bear, lurker];
                    Application.Run();

                    Beast MakeBeast(string beastName, int health, string sound)
                    {
                        Beast beast = GameObject.CreatePrefab(beastName).AddComponent<Beast>();
                        beast.Health = health;
                        beast.Sound = sound;
                        return beast;
                    }

                    public class Beast : MonoBehaviour
                    {
                        public int Health = 30;
                        public string Sound = "growls";
                    }

                    public class Bestiary : MonoBehaviour
                    {
                        public Beast[] Entries = [];

                        void Start()
                        {
                            if (Entries.Length == 0)
                            {
                                Debug.LogError($"{name} has no entries. Link some prefabs in the Inspector.");
                                return;
                            }

                            Debug.Log($"The {name} has {Entries.Length} entries:");
                            Beast toughest = Entries[0];
                            foreach (Beast entry in Entries)
                            {
                                Debug.Log($"- {entry.name} {entry.Sound}: {entry.Health} health");
                                if (entry.Health > toughest.Health)
                                {
                                    toughest = entry;
                                }
                            }

                            Debug.Log($"Toughest: {toughest.name}");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.6.1.pc1",
                Title = "Make the Grey Wolf prefab",
                Steps = """
                    1. Open Practice from Unity Hub, with Woods open. In the Project window, right-click the Assets folder, choose Create > Folder, and name it Prefabs.
                    2. Click Assets, make a MonoBehaviour Script called Wolf, give it the code below, and save it.
                    3. Choose GameObject > Create Empty, name it Grey Wolf, and drag the Wolf script onto it. In the Inspector, set its Health to 40 and press Enter.
                    4. Drag Grey Wolf from the Hierarchy into the Prefabs folder in the Project window, and let go.
                    5. Save the scene with Ctrl+S.

                    ```
                    using UnityEngine;

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                        public int Bite = 4;

                        void Start()
                        {
                            Debug.Log($"{name} prowls: {Health} health, bites for {Bite}.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Prefabs folder holds a Grey Wolf asset with a blue cube icon. In the Hierarchy, Grey Wolf's name and icon have turned blue, as it's now linked to the prefab. Click the prefab in the Project window: the Inspector shows its Wolf with Health 40 and Bite 4.
                    """,
                Troubleshooting = """
                    - The Hierarchy's Grey Wolf didn't turn blue, and no asset appeared: you let go over the Hierarchy or the Scene view. Drag it again and let go over the Prefabs folder.
                    - Unity asks whether to make an original prefab or a variant: you dragged a game object that's already a prefab. Press Escape, and check you dragged the plain Grey Wolf.
                    - Health is 30 on the prefab: you typed 40 without pressing Enter before dragging. Set it on the prefab now: the next task shows how.
                    """,
            },
            new PcTask
            {
                Id = "5.6.1.pc2",
                Title = "Change the prefab in prefab editing mode",
                Steps = """
                    1. Double-click the Grey Wolf prefab in the Prefabs folder. Unity opens it in prefab editing mode.
                    2. Look at the Hierarchy: it shows only Grey Wolf, with a bar at its top. At the top of the Scene view there's a bar with the prefab's name, and at the Scene view's top right, an Auto Save tick box. Leave Auto Save ticked.
                    3. Click Grey Wolf in the Hierarchy, and in the Inspector set Bite to 6, pressing Enter.
                    4. Click the back arrow at the left of the Hierarchy's bar, to go back to Woods.
                    5. Click Grey Wolf in Woods' Hierarchy, and read its Bite. Then press Play, read the Console window, and press Play again to stop.
                    """,
                Expected = """
                    In prefab editing mode, the Hierarchy lists only the prefab. Back in Woods, the scene's Grey Wolf bites for 6 too, though you changed only the prefab. The Console window shows `Grey Wolf prowls: 40 health, bites for 6.`, with lines from your earlier Practice scripts before or after it.
                    """,
                Troubleshooting = """
                    - The scene's wolf still bites for 4: you changed the scene's Grey Wolf, not the prefab, or Auto Save was off and you didn't save when asked. Open the prefab again, set Bite to 6, and go back.
                    - Double-clicking opened the Wolf script in your IDE: you double-clicked the script, not the prefab. The prefab is in the Prefabs folder, with the blue cube icon.
                    - No line in the Console window: the scene's Grey Wolf was deleted, or Collapse is hiding it. Drag the prefab from the Project window into the Hierarchy to put a copy back.
                    """,
            },
            new PcTask
            {
                Id = "5.6.1.pc3",
                Title = "Link the prefab to a den",
                Steps = """
                    1. Make a MonoBehaviour Script called Den, with the code below. In Unity, the link is a private serialized field, with no ?.
                    2. Choose GameObject > Create Empty, name it Wolf Den, and add the Den script to it.
                    3. With Wolf Den selected, drag the Grey Wolf prefab from the Prefabs folder, in the Project window, onto the Wolf Prefab box in the Inspector.
                    4. Click once on the Wolf Prefab box, and see what Unity highlights.
                    5. Save the scene, press Play, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class Den : MonoBehaviour
                    {
                        [SerializeField] private Wolf _wolfPrefab;

                        void Start()
                        {
                            if (_wolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {_wolfPrefab.name} prefab: {_wolfPrefab.Health} health.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Wolf Prefab box says Grey Wolf (Wolf), and clicking it highlights the prefab in the Prefabs folder. The Console window shows `Wolf Den is linked to the Grey Wolf prefab: 40 health.` and the scene wolf's `Grey Wolf prowls: 40 health, bites for 6.`, in either order: Unity promises no order between their Starts.
                    """,
                Troubleshooting = """
                    - Clicking the box highlights the Grey Wolf in the Hierarchy: you linked the scene's copy, not the prefab. Drag the one from the Prefabs folder onto the box instead.
                    - The red `Wolf Den has no wolf prefab.`: the drag wasn't kept. Drag it again in Edit mode, and save.
                    - The prefab won't drop onto the box: the box wants a Wolf, so check the prefab has the Wolf script, and that Den's field is of type Wolf.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.6.1.d1",
                Prompt = """
                    The Grey Wolf should be a prefab, waiting to be copied, but it's prowling the scene: this logs `Grey Wolf prowls the den.` before the den's line. Fix it so only the den logs:

                    ```text
                    Wolf Den is linked to the Grey Wolf prefab: 40 health.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = new GameObject("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 40;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;

                        void Start()
                        {
                            Debug.Log($"{name} prowls the den.");
                        }
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {WolfPrefab.name} prefab: {WolfPrefab.Health} health.");
                        }
                    }
                    """,
                ExpectedOutput = "Wolf Den is linked to the Grey Wolf prefab: 40 health.",
                Hint = "A game object made with new GameObject is in the scene, so its scripts run. Which method makes one that isn't?",
                Solution = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 40;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;

                        void Start()
                        {
                            Debug.Log($"{name} prowls the den.");
                        }
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {WolfPrefab.name} prefab: {WolfPrefab.Health} health.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.6.1.d2",
                Prompt = """
                    This won't build: **CS0029**, Cannot implicitly convert type 'Sharpen.Engine.GameObject' to 'Wolf'. Fix it so it logs:

                    ```text
                    Wolf Den is linked to the Grey Wolf prefab: 40 health.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf");
                    wolfPrefab.Health = 40;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {WolfPrefab.name} prefab: {WolfPrefab.Health} health.");
                        }
                    }
                    """,
                ExpectedOutput = "Wolf Den is linked to the Grey Wolf prefab: 40 health.",
                Hint = "CreatePrefab gives back the prefab's game object, which has no Wolf yet. What adds one, and gives it back?",
                Solution = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 40;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {WolfPrefab.name} prefab: {WolfPrefab.Health} health.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a prefab?",
                null,
                ["A game object saved as an asset, with its components and children, ready to be copied into scenes", "A script that runs before every other script", "A scene that loads first", "A game object that can't be changed"],
                0,
                "A prefab is set up once and saved in the Project window. Scenes hold copies of it."),
            new QuizQuestion(
                "How do you make a prefab in Unity?",
                null,
                ["Drag a game object from the Hierarchy into the Project window", "Right-click a script and choose Make Prefab", "Add a Prefab component to a game object", "Save the scene under a new name"],
                0,
                "Dropping a game object into the Project window saves it, with its components and children, as a .prefab asset."),
            new QuizQuestion(
                "A prefab has a Wolf script with a Start that logs a line. When does that Start run?",
                null,
                ["Never: a prefab isn't in a scene, so only its copies' scripts run", "When the game starts", "When the scene is saved", "Once for every scene in the game"],
                0,
                "Scripts run on game objects in a scene. The prefab is an asset; a copy of it in a scene runs its own Start."),
            new QuizQuestion(
                "A script in the scene needs the wolf prefab. How does it get it in Unity?",
                null,
                ["A reference field, filled by dragging the prefab from the Project window onto it", "GameObject.Find(\"Grey Wolf\")", "A copy of the prefab's code inside the script", "It can't: scripts can't use prefabs"],
                0,
                "A prefab goes into a reference field like any object. Find wouldn't work: it only searches the scene, and a prefab isn't in one."),
            new QuizQuestion(
                "What does double-clicking a prefab in the Project window do?",
                null,
                ["Opens it in prefab editing mode, where changes reach every copy linked to it", "Puts a copy in the scene", "Opens its script in your IDE", "Deletes it"],
                0,
                "In prefab editing mode the Hierarchy shows only the prefab. What you change there, every linked copy gets."),
        ],
        RecapCards =
        [
            new RecapCard("5.6.1.c1", "What is a prefab?", "A game object saved as an asset, with its components and children, ready to be copied into scenes as often as you like."),
            new RecapCard("5.6.1.c2", "How is a prefab made in Unity, and on your phone?", "In Unity, by dragging a game object from the Hierarchy into the Project window. On your phone, with GameObject.CreatePrefab(name), then set up like any game object."),
            new RecapCard("5.6.1.c3", "Do a prefab's scripts run?", "No. A prefab isn't in any scene, so its Awake, Start and Update never run. Copies of it in a scene run their own."),
            new RecapCard("5.6.1.c4", "How does a script in the scene reach a prefab?", "Through a reference field, filled in Unity by dragging the prefab from the Project window onto it."),
        ],
    };

    private static LessonContent InstantiateMakingCopies() => new()
    {
        LessonId = "5.6.2",
        Concept = """
            A prefab waits in the Project window. This lesson gets copies of it into the game, in two ways: placed in the Editor as you build a scene, and made by your code while the game plays.

            **Placed in the Editor.** Drag a prefab from the Project window into the Hierarchy or the Scene view, and Unity puts a copy in the scene. That copy is a **prefab instance**: a copy of a prefab in a scene, linked to it, so changes to the prefab reach the copy too. Its name is blue in the Hierarchy, like the Grey Wolf that became one in lesson 5.6.1. Use instances for what's always there: the three wolves asleep in the den, the inn's tables.

            **Made while playing.** In C#, to **instantiate** a class is to make an instance of it with new (lesson 2.1.3). Unity's `Instantiate` makes an object by copying another one: a game object, or the game object a component is on, with all its components and children. It puts the copy in the scene and gives it back. Use it for what the game decides as it goes: a wolf that comes at nightfall, the loot a chest drops, a second wave of rats.

            **Why you'd want it.** A den that breeds wolves can make as many as the night needs, two on a quiet night and six in a storm, each one a fresh copy of the prefab you set up once.

            Think of a woodcut. You carve the block once, then print as many pages as you like. Each page is its own: scribble on one, and the block and the other pages stay as they were.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
            wolfPrefab.Health = 40;
            Den den = new GameObject("Wolf Den").AddComponent<Den>();
            den.WolfPrefab = wolfPrefab;
            Application.Run();

            public class Wolf : MonoBehaviour
            {
                public int Health = 30;

                void Awake()
                {
                    Debug.Log($"A wolf wakes with {Health} health.");
                }
            }

            public class Den : MonoBehaviour
            {
                public Wolf? WolfPrefab;

                void Start()
                {
                    if (WolfPrefab == null)
                    {
                        Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                        return;
                    }

                    Wolf wolf = Instantiate(WolfPrefab);
                    Debug.Log($"{wolf.name} leaves the {name}.");
                }
            }
            ```

            ```text
            A wolf wakes with 40 health.
            Grey Wolf(Clone) leaves the Wolf Den.
            ```

            **Piece by piece:**

            - `Instantiate(WolfPrefab)` copies the prefab's game object, with its Wolf and everything else on it and under it, and puts the copy in the scene. Inside a script you write it on its own, as you do Destroy (lesson 5.3.8); anywhere else, such as the set-up lines, it's `Object.Instantiate(...)`.
            - What it gives back has the type of what you gave it. Hand it the prefab's Wolf, and you get the copy's Wolf, with no GetComponent needed. Hand it a GameObject, and you get a GameObject.
            - Unity names the copy after the original, with (Clone) on the end: `Grey Wolf(Clone)`.
            - The copy's Awake runs before Instantiate returns, which is why its line comes first, and so does its OnEnable, if it has one. Both run only if the copy is active. Its Start comes later, before its first Update, as for any script.
            - The copy goes into the scene that's playing.

            **What a copy gets.** Exactly what Unity saves (lesson 5.5.3). Every serialized field's value comes from the original: the copy's Health is 40, not the 30 in the code. Anything Unity doesn't save, such as a property or a private field without [SerializeField], starts at the value its code gives it, as in a brand new script. Lists and arrays are copied too, so each copy has its own. A reference field pointing at part of the original, such as one of its own children, points at the matching part of the copy; one pointing at anything else still points at the same thing.

            **Telling copies apart.** Give each copy a name of its own: `wolf.name = $"Grey Wolf {i}";`. And `Instantiate(WolfPrefab, transform)` puts the copy under a parent, here the game object the script is on, which keeps the Hierarchy tidy.

            **Copies are their own.** Changing a copy changes only that copy. And Unity's documentation says Instantiate doesn't link the copy to its prefab, so changing the prefab later doesn't change copies already made. Only instances you place in the Editor are linked.

            **The rules:**

            1. A prefab instance is a copy placed in a scene in the Editor, linked to its prefab.
            2. `Instantiate(original)` copies a game object with its components and children, puts the copy in the scene, and gives it back, typed as what you gave it.
            3. Awake and OnEnable run during Instantiate; Start runs later.
            4. A copy gets the original's serialized values; everything else starts as its code says.
            5. `Instantiate(original, parent)` puts the copy under a parent.
            6. To change one copy, change the copy, never the prefab.

            **Common mistakes:**

            - Changing the prefab instead of the copy. `WolfPrefab.Health -= 10;` wounds no wolf already made, and every wolf made after it.
            - Expecting a property's value to be copied. It isn't saved, so it isn't copied.
            - Writing Instantiate on its own outside a script, such as in the set-up lines: **CS0103**, The name 'Instantiate' does not exist in the current context. Write `Object.Instantiate(...)` there.
            """,
        UnderTheHood = """
            **Copying by saving.** Unity's manual explains that Instantiate works through Unity's serializer: it writes the original out as it would into a scene file, then reads that into a new game object. That's why a copy has exactly what a scene would keep, and nothing else. It's also why the copy's Awake already sees the prefab's values, unlike a script made with AddComponent on your phone, whose set-up lines come after Awake.

            **Where copies live.** A prefab instance's link to its prefab is saved in the scene file. A copy made while playing is saved nowhere: it exists while the game runs, and goes when its scene closes or you stop playing.

            **On your phone.** Sharpen's Instantiate copies the same fields Unity would. It builds the copy outside the scene, fills in its values, and only then puts it in, so Awake sees it whole. The Hierarchy view lists the copies, under their parents, but never the prefab.
            """,
        Examples =
        [
            new WorkedExample(
                "One wolf from the den",
                """
                using Sharpen.Engine;

                Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                wolfPrefab.Health = 40;
                Den den = new GameObject("Wolf Den").AddComponent<Den>();
                den.WolfPrefab = wolfPrefab;
                Application.Run();

                public class Wolf : MonoBehaviour
                {
                    public int Health = 30;

                    void Awake()
                    {
                        Debug.Log($"A wolf wakes with {Health} health.");
                    }
                }

                public class Den : MonoBehaviour
                {
                    public Wolf? WolfPrefab;

                    void Start()
                    {
                        if (WolfPrefab == null)
                        {
                            Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                            return;
                        }

                        Wolf wolf = Instantiate(WolfPrefab);
                        Debug.Log($"{wolf.name} leaves the {name}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                A wolf wakes with 40 health.
                Grey Wolf(Clone) leaves the Wolf Den.
                ```

                The prefab's Awake never runs. The copy's does, inside Instantiate, and it already has the prefab's 40. Then Instantiate returns the copy's Wolf, and the den logs its name, with Unity's (Clone).

                **Try this:** call Instantiate twice. Two wolves wake, and both are called Grey Wolf(Clone): that's why the next example names them.
                """),
            new WorkedExample(
                "Three wolves, each its own",
                """
                using Sharpen.Engine;

                Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                wolfPrefab.Health = 40;
                Den den = new GameObject("Wolf Den").AddComponent<Den>();
                den.WolfPrefab = wolfPrefab;
                Application.Run();

                public class Wolf : MonoBehaviour
                {
                    public int Health = 30;
                }

                public class Den : MonoBehaviour
                {
                    public Wolf? WolfPrefab;
                    public int Count = 3;

                    void Start()
                    {
                        if (WolfPrefab == null)
                        {
                            Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                            return;
                        }

                        for (int i = 1; i <= Count; i++)
                        {
                            Wolf wolf = Instantiate(WolfPrefab, transform);
                            wolf.name = $"Grey Wolf {i}";
                            if (i == 2)
                            {
                                wolf.Health -= 10;
                            }

                            Debug.Log($"{wolf.name} pads out of the {name}: {wolf.Health} health.");
                        }

                        Debug.Log($"The {name} holds {transform.childCount} wolves. The prefab still has {WolfPrefab.Health} health.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey Wolf 1 pads out of the Wolf Den: 40 health.
                Grey Wolf 2 pads out of the Wolf Den: 30 health.
                Grey Wolf 3 pads out of the Wolf Den: 40 health.
                The Wolf Den holds 3 wolves. The prefab still has 40 health.
                ```

                Each time round the loop, Instantiate makes a copy under the den, and the den names it. The second wolf is wounded, and only the second: changing a copy touches nothing else, and the prefab still has 40. All three lines come from one script, so their order is sure.

                **Try this:** set the den's Count to 5 in the set-up lines, as the Inspector would. Five wolves come out, and childCount says 5.
                """),
            new WorkedExample(
                "What a copy keeps",
                """
                using Sharpen.Engine;

                Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                wolfPrefab.Health = 40;
                wolfPrefab.Mood = "hungry";
                wolfPrefab.Drops.Add("fang");
                Wolf copy = Object.Instantiate(wolfPrefab);
                copy.Drops.Add("claw");
                Debug.Log($"Copy: {copy.Health} health, {copy.Mood}, drops {string.Join(", ", copy.Drops)}");
                Debug.Log($"Prefab: {wolfPrefab.Health} health, {wolfPrefab.Mood}, drops {string.Join(", ", wolfPrefab.Drops)}");

                public class Wolf : MonoBehaviour
                {
                    public int Health = 30;
                    public List<string> Drops = ["pelt"];

                    public string Mood { get; set; } = "calm";
                }
                """,
                """
                This prints:

                ```text
                Copy: 40 health, calm, drops pelt, fang, claw
                Prefab: 40 health, hungry, drops pelt, fang
                ```

                Health and Drops are public fields, so Unity saves them, and the copy gets the prefab's values: 40, and a list of its own holding pelt and fang. Mood is a property, so it isn't saved or copied: the copy's Mood is the code's `calm`. Adding a claw to the copy's list leaves the prefab's alone. The set-up lines use `Object.Instantiate`, as they aren't inside a script, and there's no Application.Run, as nothing here waits for a frame.

                **Try this:** mark Mood `[field: SerializeField]` (lesson 5.5.4). Now Unity saves it, and the copy is hungry too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject prefab = GameObject.CreatePrefab("Cave Bear");
                GameObject bear = Object.Instantiate(prefab);
                Debug.Log(bear.name);
                """,
                "What does this print?",
                ["Cave Bear(Clone)", "Cave Bear", "Cave Bear 1", "Cave Bear (Copy)"],
                0,
                "Unity names a copy after its original, with (Clone) on the end. Give it a name of its own if you need one."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Bear prefab = GameObject.CreatePrefab("Cave Bear").AddComponent<Bear>();
                prefab.Health = 90;
                prefab.Temper = 8;
                Bear copy = Object.Instantiate(prefab);
                Debug.Log($"{copy.Health} {copy.Temper}");

                public class Bear : MonoBehaviour
                {
                    public int Health = 60;

                    public int Temper { get; set; } = 3;
                }
                """,
                "What does this print?",
                ["90 3", "90 8", "60 3", "60 8"],
                0,
                "Health is a public field, so it's saved and copied: 90. Temper is a property, which Unity doesn't save, so the copy starts with the code's 3."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Bear prefab = GameObject.CreatePrefab("Cave Bear").AddComponent<Bear>();
                Bear first = Object.Instantiate(prefab);
                first.Health = 5;
                Bear second = Object.Instantiate(prefab);
                Debug.Log($"{first.Health} {second.Health} {prefab.Health}");

                public class Bear : MonoBehaviour
                {
                    public int Health = 60;
                }
                """,
                "What does this print?",
                ["5 60 60", "5 5 60", "5 5 5", "60 60 60"],
                0,
                "Each copy is its own. Wounding the first changes nothing else, so the second is copied from the untouched prefab."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.6.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Out of the den",
                Prompt = """
                    The den only says it's linked. Change its Start so that, after the null check, it makes one copy of the prefab with Instantiate, keeps it in a variable called `wolf`, and logs the copy's name:

                    ```text
                    Grey Wolf(Clone) leaves the Wolf Den.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} is linked to the {WolfPrefab.name} prefab.");
                        }
                    }
                    """,
                ExpectedOutput = "Grey Wolf(Clone) leaves the Wolf Den.",
                MustContain = ["Wolf wolf = Instantiate(WolfPrefab);", "{wolf.name}"],
                MustNotContain = ["(Clone) leaves"],
                Hint = "`Wolf wolf = Instantiate(WolfPrefab);` takes the place of the log line, and the new log is `$\"{wolf.name} leaves the {name}.\"`.",
                Solution = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Wolf wolf = Instantiate(WolfPrefab);
                            Debug.Log($"{wolf.name} leaves the {name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Three skeletons",
                Prompt = """
                    Write a program with a prefab called `Skeleton`, holding an `Undead` script with a public field `Health`, starting at 35. A game object called `Old Graveyard` holds a `Graveyard` script with a public reference field `SkeletonPrefab`, linked to the prefab, and a public field `Count`, starting at 3. Its Start logs an error and returns if nothing's linked. Otherwise a for loop makes Count copies, names them `Skeleton 1`, `Skeleton 2` and so on, and logs each:

                    ```text
                    Skeleton 1 climbs out of the Old Graveyard.
                    Skeleton 2 climbs out of the Old Graveyard.
                    Skeleton 3 climbs out of the Old Graveyard.
                    ```
                    """,
                ExpectedOutput = "Skeleton 1 climbs out of the Old Graveyard.\nSkeleton 2 climbs out of the Old Graveyard.\nSkeleton 3 climbs out of the Old Graveyard.",
                MustContain = ["GameObject.CreatePrefab(\"Skeleton\")", "public Undead? SkeletonPrefab;", "public int Count = 3;", "Instantiate(SkeletonPrefab", ".name = $\"", "for ("],
                MustNotContain = ["Skeleton 1", "Skeleton 2"],
                Hint = "Inside `for (int i = 1; i <= Count; i++)`: make the copy, set `skeleton.name = $\"Skeleton {i}\";`, then log it.",
                Solution = """
                    using Sharpen.Engine;

                    Undead skeletonPrefab = GameObject.CreatePrefab("Skeleton").AddComponent<Undead>();
                    Graveyard graveyard = new GameObject("Old Graveyard").AddComponent<Graveyard>();
                    graveyard.SkeletonPrefab = skeletonPrefab;
                    Application.Run();

                    public class Undead : MonoBehaviour
                    {
                        public int Health = 35;
                    }

                    public class Graveyard : MonoBehaviour
                    {
                        public Undead? SkeletonPrefab;
                        public int Count = 3;

                        void Start()
                        {
                            if (SkeletonPrefab == null)
                            {
                                Debug.LogError($"{name} has no skeleton prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= Count; i++)
                            {
                                Undead skeleton = Instantiate(SkeletonPrefab);
                                skeleton.name = $"Skeleton {i}";
                                Debug.Log($"{skeleton.name} climbs out of the {name}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A nest of rats",
                Prompt = """
                    Write a program with a prefab called `Cellar Rat`, holding a `Rat` script with a public field `Health`, starting at 12. A game object called `Rat Nest` holds a `Nest` script with a public reference field `RatPrefab`, linked to the prefab, and a public field `Count`, set to 4 by the set-up lines (its code starts it at 2). Its Start logs an error and returns if nothing's linked. Otherwise it makes Count copies under itself, with `Instantiate(RatPrefab, transform)`, logging each by the name Unity gives it, and finally logs how many children it has:

                    ```text
                    Cellar Rat(Clone) squeezes out of the Rat Nest.
                    Cellar Rat(Clone) squeezes out of the Rat Nest.
                    Cellar Rat(Clone) squeezes out of the Rat Nest.
                    Cellar Rat(Clone) squeezes out of the Rat Nest.
                    The Rat Nest holds 4 rats.
                    ```
                    """,
                ExpectedOutput = "Cellar Rat(Clone) squeezes out of the Rat Nest.\nCellar Rat(Clone) squeezes out of the Rat Nest.\nCellar Rat(Clone) squeezes out of the Rat Nest.\nCellar Rat(Clone) squeezes out of the Rat Nest.\nThe Rat Nest holds 4 rats.",
                MustContain = ["GameObject.CreatePrefab(\"Cellar Rat\")", "public Rat? RatPrefab;", "public int Count = 2;", ".Count = 4;", "Instantiate(RatPrefab, transform)", "transform.childCount"],
                MustNotContain = ["(Clone) squeezes", "holds 4"],
                Hint = "Each copy made with `Instantiate(RatPrefab, transform)` becomes the nest's child, so after the loop, `transform.childCount` counts them.",
                Solution = """
                    using Sharpen.Engine;

                    Rat ratPrefab = GameObject.CreatePrefab("Cellar Rat").AddComponent<Rat>();
                    Nest nest = new GameObject("Rat Nest").AddComponent<Nest>();
                    nest.RatPrefab = ratPrefab;
                    nest.Count = 4;
                    Application.Run();

                    public class Rat : MonoBehaviour
                    {
                        public int Health = 12;
                    }

                    public class Nest : MonoBehaviour
                    {
                        public Rat? RatPrefab;
                        public int Count = 2;

                        void Start()
                        {
                            if (RatPrefab == null)
                            {
                                Debug.LogError($"{name} has no rat prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Rat rat = Instantiate(RatPrefab, transform);
                                Debug.Log($"{rat.name} squeezes out of the {name}.");
                            }

                            Debug.Log($"The {name} holds {transform.childCount} rats.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.2.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: potions on the shelf",
                Prompt = """
                    Without looking back, write a program with a prefab called `Healing Potion`, holding a `Potion` script with a public field `Heals`, starting at 20, which the set-up lines set to 25. A game object called `Apothecary` holds a `Shop` script with a public reference field `PotionPrefab`, linked to the prefab, and a public field `Stock`, starting at 2. Its Start logs an error and returns if nothing's linked. Otherwise it makes Stock copies under itself, names them `Healing Potion 1` and so on, and logs each, then how much healing is on the shelf in all:

                    ```text
                    Healing Potion 1 goes on the shelf: heals 25.
                    Healing Potion 2 goes on the shelf: heals 25.
                    The Apothecary's shelf holds 50 healing.
                    ```
                    """,
                ExpectedOutput = "Healing Potion 1 goes on the shelf: heals 25.\nHealing Potion 2 goes on the shelf: heals 25.\nThe Apothecary's shelf holds 50 healing.",
                MustContain = ["GameObject.CreatePrefab(\"Healing Potion\")", "public Potion? PotionPrefab;", "public int Stock = 2;", "Instantiate(PotionPrefab, transform)", "+= potion.Heals"],
                MustNotContain = ["heals 25", "50 healing"],
                Hint = "Add up the copies' Heals as you make them, in a variable that starts at 0: `total += potion.Heals;`.",
                Solution = """
                    using Sharpen.Engine;

                    Potion potionPrefab = GameObject.CreatePrefab("Healing Potion").AddComponent<Potion>();
                    potionPrefab.Heals = 25;
                    Shop shop = new GameObject("Apothecary").AddComponent<Shop>();
                    shop.PotionPrefab = potionPrefab;
                    Application.Run();

                    public class Potion : MonoBehaviour
                    {
                        public int Heals = 20;
                    }

                    public class Shop : MonoBehaviour
                    {
                        public Potion? PotionPrefab;
                        public int Stock = 2;

                        void Start()
                        {
                            if (PotionPrefab == null)
                            {
                                Debug.LogError($"{name} has no potion prefab. Link one in the Inspector.");
                                return;
                            }

                            int total = 0;
                            for (int i = 1; i <= Stock; i++)
                            {
                                Potion potion = Instantiate(PotionPrefab, transform);
                                potion.name = $"{PotionPrefab.name} {i}";
                                total += potion.Heals;
                                Debug.Log($"{potion.name} goes on the shelf: heals {potion.Heals}.");
                            }

                            Debug.Log($"The {name}'s shelf holds {total} healing.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Make it copy",
                Prompt = """
                    The prefab has 45 health, but the copy wakes with 30: Health is a property, which Unity doesn't save, so Instantiate doesn't copy it. Keep it a property, as other code sets it, but make Unity save it with lesson 5.5.4's attribute. Then:

                    ```text
                    A wolf wakes with 45 health.
                    Grey Wolf(Clone) leaves the Wolf Den.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 45;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health { get; set; } = 30;

                        void Awake()
                        {
                            Debug.Log($"A wolf wakes with {Health} health.");
                        }
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Wolf wolf = Instantiate(WolfPrefab);
                            Debug.Log($"{wolf.name} leaves the {name}.");
                        }
                    }
                    """,
                ExpectedOutput = "A wolf wakes with 45 health.\nGrey Wolf(Clone) leaves the Wolf Den.",
                MustContain = ["[field: SerializeField] public int Health { get; set; } = 30;"],
                Hint = "`[field: SerializeField]` in front of the property puts SerializeField on its hidden field, so Unity saves that field, and Instantiate copies it.",
                Solution = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 45;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        [field: SerializeField] public int Health { get; set; } = 30;

                        void Awake()
                        {
                            Debug.Log($"A wolf wakes with {Health} health.");
                        }
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Wolf wolf = Instantiate(WolfPrefab);
                            Debug.Log($"{wolf.name} leaves the {name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Scarred wolves",
                Prompt = """
                    Write a program with a prefab called `Grey Wolf`, holding a `Wolf` script with a public field `Health`, which the set-up lines set to 40 (its code starts it at 30). A game object called `Wolf Den` holds a `Den` script with a public reference field `WolfPrefab`, linked to the prefab, and a public int array `Scars`, starting as `[0, 5, 12]`.

                    Its Start logs an error and returns if nothing's linked. Otherwise, for each number in Scars, it makes a copy under itself, names it `Grey Wolf 1`, `Grey Wolf 2` and so on, takes the scar off the copy's Health and logs it. Last, it logs the prefab's Health, which hasn't changed:

                    ```text
                    Grey Wolf 1: 40 health
                    Grey Wolf 2: 35 health
                    Grey Wolf 3: 28 health
                    The prefab still has 40 health.
                    ```
                    """,
                ExpectedOutput = "Grey Wolf 1: 40 health\nGrey Wolf 2: 35 health\nGrey Wolf 3: 28 health\nThe prefab still has 40 health.",
                MustContain = ["GameObject.CreatePrefab(\"Grey Wolf\")", "public Wolf? WolfPrefab;", "public int[] Scars = [0, 5, 12];", "Instantiate(WolfPrefab, transform)", ".Health -= Scars[i];", "{WolfPrefab.Health}"],
                MustNotContain = ["35 health", "still has 40"],
                Hint = "A for loop over the array's indexes, `for (int i = 0; i < Scars.Length; i++)`, gives both the scar, `Scars[i]`, and the number in the name, `i + 1`.",
                Solution = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 40;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;
                        public int[] Scars = [0, 5, 12];

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 0; i < Scars.Length; i++)
                            {
                                Wolf wolf = Instantiate(WolfPrefab, transform);
                                wolf.name = $"Grey Wolf {i + 1}";
                                wolf.Health -= Scars[i];
                                Debug.Log($"{wolf.name}: {wolf.Health} health");
                            }

                            Debug.Log($"The prefab still has {WolfPrefab.Health} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Each pedlar's own pack",
                Prompt = """
                    Write a program with a prefab called `Pedlar`, holding a `Pedlar` script with a public `List<string>` field `Wares`, starting as `["needles", "thread"]`. A game object called `Market` holds a `Market` script with a public reference field `PedlarPrefab`, linked to the prefab. Its Start logs an error and returns if nothing's linked. Otherwise it makes two copies, named `Pedlar 1` and `Pedlar 2`, adds `"lamp oil"` to the first copy's Wares only, and logs both copies' wares and then the prefab's:

                    ```text
                    Pedlar 1 sells needles, thread, lamp oil
                    Pedlar 2 sells needles, thread
                    The prefab sells needles, thread
                    ```
                    """,
                ExpectedOutput = "Pedlar 1 sells needles, thread, lamp oil\nPedlar 2 sells needles, thread\nThe prefab sells needles, thread",
                MustContain = ["GameObject.CreatePrefab(\"Pedlar\")", "public List<string> Wares = [\"needles\", \"thread\"];", "public Pedlar? PedlarPrefab;", "Instantiate(PedlarPrefab", ".Wares.Add(\"lamp oil\");", "string.Join(\", \","],
                MustNotContain = ["thread, lamp oil", "sells needles"],
                Hint = "A list is copied, not shared, so adding to one copy's Wares changes only that copy. `string.Join(\", \", first.Wares)` makes the comma-separated list.",
                Solution = """
                    using Sharpen.Engine;

                    Pedlar pedlarPrefab = GameObject.CreatePrefab("Pedlar").AddComponent<Pedlar>();
                    Market market = new GameObject("Market").AddComponent<Market>();
                    market.PedlarPrefab = pedlarPrefab;
                    Application.Run();

                    public class Pedlar : MonoBehaviour
                    {
                        public List<string> Wares = ["needles", "thread"];
                    }

                    public class Market : MonoBehaviour
                    {
                        public Pedlar? PedlarPrefab;

                        void Start()
                        {
                            if (PedlarPrefab == null)
                            {
                                Debug.LogError($"{name} has no pedlar prefab. Link one in the Inspector.");
                                return;
                            }

                            Pedlar first = Instantiate(PedlarPrefab);
                            first.name = "Pedlar 1";
                            Pedlar second = Instantiate(PedlarPrefab);
                            second.name = "Pedlar 2";
                            first.Wares.Add("lamp oil");
                            Debug.Log($"{first.name} sells {string.Join(", ", first.Wares)}");
                            Debug.Log($"{second.name} sells {string.Join(", ", second.Wares)}");
                            Debug.Log($"The prefab sells {string.Join(", ", PedlarPrefab.Wares)}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "An encounter on the road",
                Prompt = """
                    Write a program with a `Beast` script with a public field `Health`, starting at 30, and two prefabs: `Grey Wolf` with 40 health and `Cave Bear` with 90. A game object called `Ambush` holds an `Encounter` script with two public arrays: `Prefabs`, of Beasts, and `Counts`, of ints, both starting empty. The set-up lines fill them with the wolf and the bear, and with 2 and 1, so the encounter is two wolves and one bear.

                    Its Start logs an error and returns if the arrays' lengths differ. Otherwise, for each prefab, it makes its count of copies under itself, names them after the prefab with a number, such as `Grey Wolf 2`, and logs each. Last, it logs how many beasts there are and their health in all:

                    ```text
                    Grey Wolf 1 joins the fight: 40 health.
                    Grey Wolf 2 joins the fight: 40 health.
                    Cave Bear 1 joins the fight: 90 health.
                    3 beasts, 170 health in all.
                    ```
                    """,
                ExpectedOutput = "Grey Wolf 1 joins the fight: 40 health.\nGrey Wolf 2 joins the fight: 40 health.\nCave Bear 1 joins the fight: 90 health.\n3 beasts, 170 health in all.",
                MustContain = ["public Beast[] Prefabs", "public int[] Counts", "Prefabs.Length != Counts.Length", "Instantiate(", "transform.childCount"],
                MustNotContain = ["170 health", "joins the fight: 40"],
                Hint = "Two loops, one inside the other: the outer over the prefabs' indexes, the inner from 1 to `Counts[i]`. Add each copy's Health to a total as you go, and count the beasts with `transform.childCount` at the end.",
                Solution = """
                    using Sharpen.Engine;

                    Beast wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Beast>();
                    wolfPrefab.Health = 40;
                    Beast bearPrefab = GameObject.CreatePrefab("Cave Bear").AddComponent<Beast>();
                    bearPrefab.Health = 90;
                    Encounter ambush = new GameObject("Ambush").AddComponent<Encounter>();
                    ambush.Prefabs = [wolfPrefab, bearPrefab];
                    ambush.Counts = [2, 1];
                    Application.Run();

                    public class Beast : MonoBehaviour
                    {
                        public int Health = 30;
                    }

                    public class Encounter : MonoBehaviour
                    {
                        public Beast[] Prefabs = [];
                        public int[] Counts = [];

                        void Start()
                        {
                            if (Prefabs.Length != Counts.Length)
                            {
                                Debug.LogError($"{name} needs one count for each prefab.");
                                return;
                            }

                            int totalHealth = 0;
                            for (int i = 0; i < Prefabs.Length; i++)
                            {
                                for (int n = 1; n <= Counts[i]; n++)
                                {
                                    Beast beast = Instantiate(Prefabs[i], transform);
                                    beast.name = $"{Prefabs[i].name} {n}";
                                    totalHealth += beast.Health;
                                    Debug.Log($"{beast.name} joins the fight: {beast.Health} health.");
                                }
                            }

                            Debug.Log($"{transform.childCount} beasts, {totalHealth} health in all.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.6.2.pc1",
                Title = "Prefab instances, linked to the prefab",
                Steps = """
                    1. Open Practice, with Woods open. Drag the Grey Wolf prefab from the Prefabs folder into an empty part of the Hierarchy, and let go. Do it once more.
                    2. Look at the Hierarchy: there are now three wolves with blue names, the one from lesson 5.6.1 and two new ones. Unity may add a number to the new ones' names.
                    3. Double-click the Grey Wolf prefab to open it in prefab editing mode, set Health to 45, and click the back arrow in the Hierarchy's bar.
                    4. Click each of the three wolves in turn, and read its Health.
                    5. Save the scene, press Play, read the Console window, and stop.
                    """,
                Expected = """
                    All three wolves show Health 45 and Bite 6, though you changed only the prefab: they're prefab instances, linked to it. The Console window shows three `prowls: 45 health, bites for 6.` lines, one per wolf, with the den's line among them.
                    """,
                Troubleshooting = """
                    - A new wolf's name isn't blue: you dragged the Wolf script, not the prefab. Delete it, and drag the asset with the blue cube icon.
                    - One wolf still says 40: you changed that wolf in the scene at some point, so it keeps its own value. Lesson 5.6.3 explains why, and how to put it back.
                    - The wolves landed inside Wolf Den: you let go over it. Drag them out to an empty part of the Hierarchy.
                    """,
            },
            new PcTask
            {
                Id = "5.6.2.pc2",
                Title = "Copies made while playing",
                Steps = """
                    1. Open the Den script in your IDE, and replace everything in it with the code below. The field `_wolfPrefab` keeps its name, so the link you dragged in lesson 5.6.1 stays.
                    2. Save, switch to Unity, and wait for it to reload. Click Wolf Den: its Inspector now has a Count box, holding 3.
                    3. Press Play. In the Hierarchy, click the arrow beside Wolf Den to open it. Read the Console window.
                    4. Press Play to stop, and look under Wolf Den again.
                    5. In Edit mode, set Count to 5, save, and play once more.

                    ```
                    using UnityEngine;

                    public class Den : MonoBehaviour
                    {
                        [SerializeField] private Wolf _wolfPrefab;
                        [SerializeField] private int _count = 3;

                        void Start()
                        {
                            if (_wolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= _count; i++)
                            {
                                Wolf wolf = Instantiate(_wolfPrefab, transform);
                                wolf.name = $"Grey Wolf {i}";
                                Debug.Log($"{wolf.name} pads out of the {name}: {wolf.Health} health.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    While playing, Wolf Den holds Grey Wolf 1, Grey Wolf 2 and Grey Wolf 3, with names in the usual colour, not blue: copies made by Instantiate aren't linked to the prefab. The Console window shows `Grey Wolf 1 pads out of the Wolf Den: 45 health.` and the same for 2 and 3, in that order, as one Start logs them all. Each copy's own `prowls` line comes after them, as a copy can't start before it's made; the scene wolves' lines can come anywhere. After stopping, the copies are gone. With Count 5, there are five.
                    """,
                Troubleshooting = """
                    - The red `Wolf Den has no wolf prefab.`: the field was renamed, which loses the link (lesson 5.5.8). Drag the prefab onto Wolf Prefab again.
                    - The copies appear at the top of the Hierarchy, not under Wolf Den: the Instantiate line is missing `, transform`.
                    - All the copies are called Grey Wolf(Clone): the line that sets `wolf.name` is missing.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.6.2.d1",
                Prompt = """
                    The first wolf should limp out with 10 less health, and the others should be whole. Instead the first is whole and the other two are hurt. Fix it so it logs:

                    ```text
                    Grey Wolf 1: 30 health
                    Grey Wolf 2: 40 health
                    Grey Wolf 3: 40 health
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 40;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= 3; i++)
                            {
                                Wolf wolf = Instantiate(WolfPrefab, transform);
                                wolf.name = $"Grey Wolf {i}";
                                if (i == 1)
                                {
                                    WolfPrefab.Health -= 10;
                                }

                                Debug.Log($"{wolf.name}: {wolf.Health} health");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Grey Wolf 1: 30 health\nGrey Wolf 2: 40 health\nGrey Wolf 3: 40 health",
                Hint = "Which object loses the 10 health: the copy just made, or the prefab every later copy is made from?",
                Solution = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 40;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= 3; i++)
                            {
                                Wolf wolf = Instantiate(WolfPrefab, transform);
                                wolf.name = $"Grey Wolf {i}";
                                if (i == 1)
                                {
                                    wolf.Health -= 10;
                                }

                                Debug.Log($"{wolf.name}: {wolf.Health} health");
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.6.2.d2",
                Prompt = """
                    This won't build: **CS0103**, The name 'Instantiate' does not exist in the current context. Fix it so it logs:

                    ```text
                    Cave Bear(Clone): 90 health
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Bear bearPrefab = GameObject.CreatePrefab("Cave Bear").AddComponent<Bear>();
                    Bear bear = Instantiate(bearPrefab);
                    Debug.Log($"{bear.name}: {bear.Health} health");

                    public class Bear : MonoBehaviour
                    {
                        public int Health = 90;
                    }
                    """,
                ExpectedOutput = "Cave Bear(Clone): 90 health",
                Hint = "Inside a script, Instantiate is inherited, so it can stand alone. These lines aren't inside a script: which class does Instantiate belong to?",
                Solution = """
                    using Sharpen.Engine;

                    Bear bearPrefab = GameObject.CreatePrefab("Cave Bear").AddComponent<Bear>();
                    Bear bear = Object.Instantiate(bearPrefab);
                    Debug.Log($"{bear.name}: {bear.Health} health");

                    public class Bear : MonoBehaviour
                    {
                        public int Health = 90;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a prefab instance?",
                null,
                ["A copy of a prefab placed in a scene, linked to the prefab so its changes reach the copy", "Any game object with a script on it", "The prefab's file in the Project window", "A copy made while the game plays, which follows every change to the prefab"],
                0,
                "Dragging a prefab into a scene in the Editor makes an instance, linked to it. Unity's documentation says copies made by Instantiate aren't linked."),
            new QuizQuestion(
                "Inside a script, what does this give back?",
                "Wolf wolf = Instantiate(WolfPrefab);",
                ["The copy's Wolf, on a new game object in the scene", "The prefab's own Wolf", "A GameObject, which needs GetComponent to get the Wolf", "Nothing until the next frame"],
                0,
                "Instantiate gives back the same type as what you gave it. Given the prefab's Wolf, it gives the copy's Wolf."),
            new QuizQuestion(
                "When does a copy's Awake run?",
                null,
                ["During Instantiate, before it returns, if the copy is active", "At the start of the next frame", "Only when you call it yourself", "Never: copies only get Start"],
                0,
                "Awake and OnEnable run as the copy is made. Start runs later, before the copy's first Update."),
            new QuizQuestion(
                "A prefab's script has a public field and a property, both changed on the prefab. What does a copy get?",
                null,
                ["The field's changed value, and the property's value from its code", "Both changed values", "Both values from the code", "The property's changed value only"],
                0,
                "A copy gets what Unity saves. A public field is saved; a property isn't, unless it's marked [field: SerializeField]."),
            new QuizQuestion(
                "You want the second wolf to be wounded. Which line is right?",
                null,
                ["wolf.Health -= 10;, on the copy Instantiate gave back", "WolfPrefab.Health -= 10;, on the prefab", "Either: they're the same object", "Neither: a copy's fields can't change"],
                0,
                "The copy is its own object. Changing the prefab would leave this wolf alone and hurt every wolf made after it."),
        ],
        RecapCards =
        [
            new RecapCard("5.6.2.c1", "What's the difference between a prefab instance and a copy made by Instantiate?", "A prefab instance is placed in the Editor and stays linked to its prefab. A copy made by Instantiate while playing isn't linked: it's a copy of how the prefab was then."),
            new RecapCard("5.6.2.c2", "What does Instantiate(original) do and give back?", "It copies the game object, with its components and children, puts the copy in the scene, runs its Awake and OnEnable, and gives back the copy, typed as what you gave it."),
            new RecapCard("5.6.2.c3", "What does a copy get from its original?", "The values of its serialized fields. Properties and other unsaved fields start as their code says. Lists and arrays are copied, so each copy has its own."),
            new RecapCard("5.6.2.c4", "How do you put a copy under a parent?", "Instantiate(original, parent), such as Instantiate(WolfPrefab, transform) to put it under this game object."),
        ],
    };

    private static LessonContent PrefabVariantsAndOverrides() => new()
    {
        LessonId = "5.6.3",
        Concept = """
            Not every wolf in the Pinewood should be the same. The pack leader is bigger; the old wolf by the ford bites feebly. Emberfall's design gives monsters variants, such as elite, aged and named ones, and Unity's Editor has two tools for exactly this: overrides and variants. This lesson is practised at your PC, as both live in the Editor.

            **Overrides.** A **prefab override** is a value a prefab instance or variant changes from its prefab. Select a prefab instance in the Hierarchy and change a value, such as its Health, and that value becomes an override. The Inspector shows it in bold, with a blue line at its left. An override wins: if the prefab's Health changes later, this instance keeps its own. Every value it doesn't override still follows the prefab.

            **Keeping or dropping them.** Select an instance, and near the top of its Inspector, in the Prefab row, open the Overrides drop-down. It lists what this instance changes. Apply All sends the overrides to the prefab, so every instance gets them; Revert All throws them away, so the instance matches the prefab again. For a single value, right-click its name in the Inspector: Revert drops it, and Apply sends it to the prefab.

            **Variants.** A **prefab variant** is a prefab made from another, such as an elite wolf from a wolf, that keeps the other's values except those it changes. It's a prefab with overrides of its own: the Elite Grey Wolf overrides Health, and takes everything else from the Grey Wolf, its base, now and whenever the Grey Wolf changes. To make one, right-click a prefab in the Project window and choose Create > Prefab Variant; or drag a changed instance into the Project window, and choose Prefab Variant when Unity asks. A variant's icon is a blue cube with one hashed side. A variant can be the base of another: Old Greymuzzle, a named wolf, from the elite.

            **Why you'd want them.** Make wolves bite harder by changing one prefab, and every wolf, plain or elite, bites harder. The elite only says what's different about it, so it can never fall out of step with the plain wolf by accident.

            Think of a recipe card with a note clipped to it. The baker's bread recipe is the master; your note says "as the baker's, with walnuts". When the baker changes the flour, your loaf changes too. The walnuts stay yours.

            **On your phone.** There's no Editor, so there are no links: a copy made by Instantiate never follows its prefab. What you can do on your phone is what an override does to a value: start from the prefab's and change a few.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
            wolfPrefab.Health = 40;
            wolfPrefab.Bite = 5;
            Den den = new GameObject("Wolf Den").AddComponent<Den>();
            den.WolfPrefab = wolfPrefab;
            Application.Run();

            public class Wolf : MonoBehaviour
            {
                public int Health = 30;
                public int Bite = 4;
            }

            public class Den : MonoBehaviour
            {
                public Wolf? WolfPrefab;

                void Start()
                {
                    if (WolfPrefab == null)
                    {
                        Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                        return;
                    }

                    Wolf plain = Instantiate(WolfPrefab, transform);
                    plain.name = "Grey Wolf";
                    Wolf elite = Instantiate(WolfPrefab, transform);
                    elite.name = "Elite Grey Wolf";
                    elite.Health = 70;
                    Report(plain);
                    Report(elite);
                }

                private static void Report(Wolf wolf)
                {
                    Debug.Log($"{wolf.name}: {wolf.Health} health, bites for {wolf.Bite}");
                }
            }
            ```

            ```text
            Grey Wolf: 40 health, bites for 5
            Elite Grey Wolf: 70 health, bites for 5
            ```

            **Piece by piece:**

            - Both wolves are copies of the same prefab, so both start with its 40 health and its bite of 5.
            - `elite.Health = 70;` changes one value on one copy. That's what an override is: the elite's Health is its own, and its Bite is still the prefab's.
            - Report is a small method of the den's own, so both lines are written the same way.

            **The rules:**

            1. A prefab override is a value an instance or variant changes from its prefab. The Inspector shows it in bold, with a blue line.
            2. An overridden value stays when the prefab changes; every other value follows the prefab.
            3. Apply sends an override to the prefab; Revert throws it away.
            4. A prefab variant is a prefab made from another, its base, with overrides of its own.
            5. Make a variant with Create > Prefab Variant, or by dragging a changed instance into the Project window.

            **Common mistakes:**

            - Changing one instance when you meant to change every wolf. It becomes an override on that wolf alone: apply it, or change the prefab instead.
            - Forgetting an override is there. The prefab changes and one wolf doesn't follow: look for bold values, or open the Overrides drop-down.
            - Duplicating a prefab in the Project window when you wanted a variant. The duplicate is a new prefab with no link, so changes to the original never reach it.
            """,
        UnderTheHood = """
            **What the scene saves.** Unity's manual describes a prefab instance as a reference to its prefab plus a list of modifications: what Unity has to do to the prefab to make this instance. Each override is an entry in that list, naming the value and what it's set to. Anything not on the list is read from the prefab, which is why the prefab's changes reach every value an instance doesn't override. A variant's .prefab file is the same thing: a reference to its base and its own list.

            **Only in the Editor.** The manual adds that a prefab instance only exists while you edit the project. In the game itself, each instance is plain game objects, made from the prefab and the list together. Links are for you, while you build.

            **Lists and overrides.** An override on a list or an array is kept by position: the second item is overridden, not "the axe". The manual warns that adding or removing items on the prefab can shift which item an override lands on, so check an instance's lists after reordering its prefab's.
            """,
        Examples =
        [
            new WorkedExample(
                "An elite from the den",
                """
                using Sharpen.Engine;

                Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                wolfPrefab.Health = 40;
                wolfPrefab.Bite = 5;
                Den den = new GameObject("Wolf Den").AddComponent<Den>();
                den.WolfPrefab = wolfPrefab;
                Application.Run();

                public class Wolf : MonoBehaviour
                {
                    public int Health = 30;
                    public int Bite = 4;
                }

                public class Den : MonoBehaviour
                {
                    public Wolf? WolfPrefab;

                    void Start()
                    {
                        if (WolfPrefab == null)
                        {
                            Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                            return;
                        }

                        Wolf plain = Instantiate(WolfPrefab, transform);
                        plain.name = "Grey Wolf";
                        Wolf elite = Instantiate(WolfPrefab, transform);
                        elite.name = "Elite Grey Wolf";
                        elite.Health = 70;
                        Report(plain);
                        Report(elite);
                    }

                    private static void Report(Wolf wolf)
                    {
                        Debug.Log($"{wolf.name}: {wolf.Health} health, bites for {wolf.Bite}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey Wolf: 40 health, bites for 5
                Elite Grey Wolf: 70 health, bites for 5
                ```

                Two copies of one prefab; the elite changes one value. In the Editor, you'd make the elite a variant, and set its Health in its Inspector, where 70 would show in bold.

                **Try this:** give the elite a bite of its own too, `elite.Bite = 7;`. Now it overrides two values; any field you add to Wolf later still comes from the prefab.
                """),
            new WorkedExample(
                "Variants from a recipe",
                """
                using Sharpen.Engine;

                Wolf greyWolf = MakeGreyWolf("Grey Wolf");
                Wolf elite = MakeEliteGreyWolf();
                Debug.Log($"{greyWolf.name}: {greyWolf.Health} health, bites for {greyWolf.Bite}");
                Debug.Log($"{elite.name}: {elite.Health} health, bites for {elite.Bite}");

                Wolf MakeGreyWolf(string prefabName)
                {
                    Wolf wolf = GameObject.CreatePrefab(prefabName).AddComponent<Wolf>();
                    wolf.Health = 40;
                    wolf.Bite = 5;
                    return wolf;
                }

                Wolf MakeEliteGreyWolf()
                {
                    Wolf wolf = MakeGreyWolf("Elite Grey Wolf");
                    wolf.Health = 70;
                    return wolf;
                }

                public class Wolf : MonoBehaviour
                {
                    public int Health = 30;
                    public int Bite = 4;
                }
                """,
                """
                This prints:

                ```text
                Grey Wolf: 40 health, bites for 5
                Elite Grey Wolf: 70 health, bites for 5
                ```

                Two prefabs this time, made by methods among the top-level statements. MakeEliteGreyWolf starts from MakeGreyWolf, the base's recipe, and changes one value, as a variant does. There's no Application.Run, as nothing here plays: the program only builds the two prefabs and reads them.

                **Try this:** change the base's bite to 6 in MakeGreyWolf. Both prefabs now bite for 6, and the elite keeps its 70, just as a variant follows its base in the Editor.
                """),
            new WorkedExample(
                "How Unity picks a value: a model",
                """
                using Sharpen.Engine;

                WolfPrefab greyWolf = new WolfPrefab { Health = 40, Bite = 5 };
                WolfInstance first = new WolfInstance(greyWolf);
                WolfInstance elite = new WolfInstance(greyWolf) { HealthOverride = 70 };
                Debug.Log($"First: {first.Health} health, bites for {first.Bite}");
                Debug.Log($"Elite: {elite.Health} health, bites for {elite.Bite}");

                greyWolf.Health = 45;
                greyWolf.Bite = 6;
                Debug.Log("The prefab changes to 45 health and a bite of 6.");
                Debug.Log($"First: {first.Health} health, bites for {first.Bite}");
                Debug.Log($"Elite: {elite.Health} health, bites for {elite.Bite}");

                public class WolfPrefab
                {
                    public int Health { get; set; }
                    public int Bite { get; set; }
                }

                public class WolfInstance(WolfPrefab prefab)
                {
                    public int? HealthOverride { get; init; }
                    public int? BiteOverride { get; init; }

                    public int Health => HealthOverride ?? prefab.Health;
                    public int Bite => BiteOverride ?? prefab.Bite;
                }
                """,
                """
                This prints:

                ```text
                First: 40 health, bites for 5
                Elite: 70 health, bites for 5
                The prefab changes to 45 health and a bite of 6.
                First: 45 health, bites for 6
                Elite: 70 health, bites for 6
                ```

                This is a model, in plain C#, of how the Editor works out an instance's values: it isn't how Unity is written, but it follows the same rule. Each instance holds its prefab and its overrides, each an int? (lesson 2.5.5) that's null when there's no override. A value is the override if there is one, and the prefab's if not, which is just what `??` says. When the prefab changes, the first wolf follows on both values; the elite follows on Bite and keeps its 70.

                **Try this:** give the first wolf `{ BiteOverride = 3 }`, an aged wolf's feeble bite. It keeps 3 when the prefab's bite changes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                WolfPrefab greyWolf = new WolfPrefab { Health = 40, Bite = 5 };
                WolfInstance leader = new WolfInstance(greyWolf) { HealthOverride = 70 };
                greyWolf.Health = 50;
                greyWolf.Bite = 7;
                Debug.Log($"{leader.Health} {leader.Bite}");

                public class WolfPrefab
                {
                    public int Health { get; set; }
                    public int Bite { get; set; }
                }

                public class WolfInstance(WolfPrefab prefab)
                {
                    public int? HealthOverride { get; init; }
                    public int? BiteOverride { get; init; }

                    public int Health => HealthOverride ?? prefab.Health;
                    public int Bite => BiteOverride ?? prefab.Bite;
                }
                """,
                "What does this print?",
                ["70 7", "50 7", "70 5", "50 5"],
                0,
                "Health is overridden, so the leader keeps 70. Bite isn't, so it follows the prefab's new 7."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Wolf elite = MakeElite();
                Debug.Log($"{elite.name}: {elite.Health}, {elite.Bite}");

                Wolf MakeGreyWolf(string prefabName)
                {
                    Wolf wolf = GameObject.CreatePrefab(prefabName).AddComponent<Wolf>();
                    wolf.Health = 40;
                    wolf.Bite = 6;
                    return wolf;
                }

                Wolf MakeElite()
                {
                    Wolf wolf = MakeGreyWolf("Elite Grey Wolf");
                    wolf.Health = 70;
                    return wolf;
                }

                public class Wolf : MonoBehaviour
                {
                    public int Health = 30;
                    public int Bite = 4;
                }
                """,
                "What does this print?",
                ["Elite Grey Wolf: 70, 6", "Elite Grey Wolf: 40, 6", "Elite Grey Wolf: 70, 4", "Elite Grey Wolf: 30, 4"],
                0,
                "The elite starts from the base's recipe, 40 and 6, then changes its Health to 70. Its bite is the base's 6."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.6.3.e1",
                Tier = ExerciseTier.Core,
                Title = "An override for the bite",
                Prompt = """
                    In this model, an instance can only override Health, so the aged wolf won't build: **CS0117**, 'WolfInstance' does not contain a definition for 'BiteOverride'. Give WolfInstance a `BiteOverride` the same way as HealthOverride, and make Bite use it when it's set. Then the aged wolf keeps its feeble bite when the prefab's changes:

                    ```text
                    Aged: 30 health, bites for 3
                    Aged: 30 health, bites for 3
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    WolfPrefab greyWolf = new WolfPrefab { Health = 40, Bite = 5 };
                    WolfInstance aged = new WolfInstance(greyWolf) { HealthOverride = 30, BiteOverride = 3 };
                    Debug.Log($"Aged: {aged.Health} health, bites for {aged.Bite}");
                    greyWolf.Bite = 6;
                    Debug.Log($"Aged: {aged.Health} health, bites for {aged.Bite}");

                    public class WolfPrefab
                    {
                        public int Health { get; set; }
                        public int Bite { get; set; }
                    }

                    public class WolfInstance(WolfPrefab prefab)
                    {
                        public int? HealthOverride { get; init; }

                        public int Health => HealthOverride ?? prefab.Health;
                        public int Bite => prefab.Bite;
                    }
                    """,
                ExpectedOutput = "Aged: 30 health, bites for 3\nAged: 30 health, bites for 3",
                MustContain = ["public int? BiteOverride { get; init; }", "BiteOverride ?? prefab.Bite"],
                Hint = "Copy the HealthOverride line for Bite, then make Bite `BiteOverride ?? prefab.Bite`.",
                Solution = """
                    using Sharpen.Engine;

                    WolfPrefab greyWolf = new WolfPrefab { Health = 40, Bite = 5 };
                    WolfInstance aged = new WolfInstance(greyWolf) { HealthOverride = 30, BiteOverride = 3 };
                    Debug.Log($"Aged: {aged.Health} health, bites for {aged.Bite}");
                    greyWolf.Bite = 6;
                    Debug.Log($"Aged: {aged.Health} health, bites for {aged.Bite}");

                    public class WolfPrefab
                    {
                        public int Health { get; set; }
                        public int Bite { get; set; }
                    }

                    public class WolfInstance(WolfPrefab prefab)
                    {
                        public int? HealthOverride { get; init; }
                        public int? BiteOverride { get; init; }

                        public int Health => HealthOverride ?? prefab.Health;
                        public int Bite => BiteOverride ?? prefab.Bite;
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.3.e2",
                Tier = ExerciseTier.Core,
                Title = "An aged wolf from the den",
                Prompt = """
                    Write a program with a prefab called `Grey Wolf`, holding a `Wolf` script with public fields `Health` and `Bite`, which the set-up lines set to 40 and 5 (the code starts them at 30 and 4). A game object called `Wolf Den` holds a `Den` script with a public reference field `WolfPrefab`, linked to the prefab. Its Start logs an error and returns if nothing's linked. Otherwise it makes two copies under itself: one named `Grey Wolf`, left as the prefab has it, and one named `Aged Grey Wolf`, with Health 30 and Bite 3. It logs both, the plain one first:

                    ```text
                    Grey Wolf: 40 health, bites for 5
                    Aged Grey Wolf: 30 health, bites for 3
                    ```
                    """,
                ExpectedOutput = "Grey Wolf: 40 health, bites for 5\nAged Grey Wolf: 30 health, bites for 3",
                MustContain = ["GameObject.CreatePrefab(\"Grey Wolf\")", "public Wolf? WolfPrefab;", "Instantiate(WolfPrefab, transform)", ".Health = 30;", ".Bite = 3;"],
                MustNotContain = ["40 health", "bites for 3"],
                Hint = "Make both copies, name them, set the aged one's two values, then log each with `{wolf.name}`, `{wolf.Health}` and `{wolf.Bite}`. A small method that logs one wolf saves writing the line twice.",
                Solution = """
                    using Sharpen.Engine;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    wolfPrefab.Health = 40;
                    wolfPrefab.Bite = 5;
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                    Application.Run();

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                        public int Bite = 4;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            Wolf plain = Instantiate(WolfPrefab, transform);
                            plain.name = "Grey Wolf";
                            Wolf aged = Instantiate(WolfPrefab, transform);
                            aged.name = "Aged Grey Wolf";
                            aged.Health = 30;
                            aged.Bite = 3;
                            Report(plain);
                            Report(aged);
                        }

                        private static void Report(Wolf wolf)
                        {
                            Debug.Log($"{wolf.name}: {wolf.Health} health, bites for {wolf.Bite}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.3.e3",
                Tier = ExerciseTier.Stretch,
                Title = "A variant of a variant",
                Prompt = """
                    Write a program with a `Wolf` script with public fields `Health` and `Bite`, starting at 30 and 4, and three methods among the top-level statements that each make a prefab and give back its Wolf:

                    - `MakeGreyWolf(string prefabName)`: Health 40, Bite 5.
                    - `MakeEliteGreyWolf(string prefabName)`: starts from MakeGreyWolf, then Health 70.
                    - `MakeOldGreymuzzle()`: starts from MakeEliteGreyWolf with the name `Old Greymuzzle`, then Bite 8.

                    Make one of each, named `Grey Wolf`, `Elite Grey Wolf` and `Old Greymuzzle`, and log them:

                    ```text
                    Grey Wolf: 40 health, bites for 5
                    Elite Grey Wolf: 70 health, bites for 5
                    Old Greymuzzle: 70 health, bites for 8
                    ```
                    """,
                ExpectedOutput = "Grey Wolf: 40 health, bites for 5\nElite Grey Wolf: 70 health, bites for 5\nOld Greymuzzle: 70 health, bites for 8",
                MustContain = ["Wolf MakeGreyWolf(string prefabName)", "Wolf MakeEliteGreyWolf(string prefabName)", "Wolf MakeOldGreymuzzle()", "MakeGreyWolf(prefabName)", "MakeEliteGreyWolf(\"Old Greymuzzle\")", "GameObject.CreatePrefab(prefabName)"],
                MustNotContain = ["70 health", "bites for 8"],
                Hint = "Each method calls the one before it, then changes one value: `Wolf wolf = MakeGreyWolf(prefabName); wolf.Health = 70; return wolf;`.",
                Solution = """
                    using Sharpen.Engine;

                    Wolf[] pack = [MakeGreyWolf("Grey Wolf"), MakeEliteGreyWolf("Elite Grey Wolf"), MakeOldGreymuzzle()];
                    foreach (Wolf wolf in pack)
                    {
                        Debug.Log($"{wolf.name}: {wolf.Health} health, bites for {wolf.Bite}");
                    }

                    Wolf MakeGreyWolf(string prefabName)
                    {
                        Wolf wolf = GameObject.CreatePrefab(prefabName).AddComponent<Wolf>();
                        wolf.Health = 40;
                        wolf.Bite = 5;
                        return wolf;
                    }

                    Wolf MakeEliteGreyWolf(string prefabName)
                    {
                        Wolf wolf = MakeGreyWolf(prefabName);
                        wolf.Health = 70;
                        return wolf;
                    }

                    Wolf MakeOldGreymuzzle()
                    {
                        Wolf wolf = MakeEliteGreyWolf("Old Greymuzzle");
                        wolf.Bite = 8;
                        return wolf;
                    }

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 30;
                        public int Bite = 4;
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.6.3.pc1",
                Title = "Override a value on an instance",
                Steps = """
                    1. Open Practice, with Woods open. Click one of the blue Grey Wolf instances in the Hierarchy, not the one inside Wolf Den's copies (those only exist while playing).
                    2. In the Inspector, set its Health to 70 and press Enter. Look at the Health line.
                    3. Near the top of the Inspector, in the Prefab row, open the Overrides drop-down, and read what it lists.
                    4. Click Revert All, and read Health again.
                    5. Set Health to 70 once more, press Enter, and save the scene.
                    """,
                Expected = """
                    After step 2, Health's name and 70 are in bold, with a blue line at the left of the Inspector beside it: it's an override. The Overrides drop-down lists this wolf's Wolf (Script) as changed. Revert All puts Health back to the prefab's 45, in normal type. After step 5 it's 70 and bold again.
                    """,
                Troubleshooting = """
                    - Nothing goes bold: you're changing the prefab itself, in prefab editing mode, or a game object that isn't a prefab instance. Go back to Woods, and pick a wolf whose name is blue.
                    - There's no Overrides drop-down: the selected game object isn't a prefab instance. Its name in the Hierarchy should be blue.
                    - You clicked Apply All by mistake: every Grey Wolf now has 70. Open the prefab, set Health back to 45, and override this one wolf again.
                    """,
            },
            new PcTask
            {
                Id = "5.6.3.pc2",
                Title = "Change the prefab under an override",
                Steps = """
                    1. Double-click the Grey Wolf prefab, set its Health to 50 and its Bite to 7, and click the back arrow.
                    2. Click each Grey Wolf instance in turn, and read its Health and Bite.
                    3. Press Play, read the Console window, and stop.
                    """,
                Expected = """
                    The wolf you overrode has Health 70, still in bold, and Bite 7. The others have Health 50 and Bite 7. Every value an instance doesn't override follows the prefab; the override stays. In the Console window, one `prowls` line says `70 health, bites for 7.` and the others `50 health, bites for 7.`, and the den's copies pad out with 50.
                    """,
                Troubleshooting = """
                    - Every wolf has 50, the overridden one too: its override was reverted, or never saved. Set it to 70 again in Edit mode, and save.
                    - No wolf changed: the prefab's changes weren't saved. Turn Auto Save on in prefab editing mode, or save when Unity asks as you leave.
                    """,
            },
            new PcTask
            {
                Id = "5.6.3.pc3",
                Title = "Apply one override to the prefab",
                Steps = """
                    1. Click a Grey Wolf instance that has no overrides, set its Bite to 8 and press Enter. Bite goes bold.
                    2. Right-click the word Bite in the Inspector. In the menu, choose the Apply item, which sends the value to the prefab.
                    3. Click each instance in turn, and read its Bite. Then click the prefab in the Project window and read its Bite.
                    """,
                Expected = """
                    After applying, Bite is no longer bold on that wolf: its value is now the prefab's. The prefab, and every instance, bites for 8, including the one that overrides Health, as it doesn't override Bite.
                    """,
                Troubleshooting = """
                    - The menu has no Apply item: you right-clicked the box, not the word Bite, or the value wasn't changed. Change it, then right-click its name.
                    - Only this wolf bites for 8: you chose Revert, or pressed Escape. Change Bite again, and choose Apply.
                    """,
            },
            new PcTask
            {
                Id = "5.6.3.pc4",
                Title = "Make the Elite Grey Wolf variant",
                Steps = """
                    1. In the Prefabs folder, right-click the Grey Wolf prefab and choose Create > Prefab Variant. Unity makes a variant beside it, with a name ending Variant. Rename it Elite Grey Wolf.
                    2. Double-click Elite Grey Wolf to open it. Click its root in the Hierarchy, set Health to 90 and press Enter, then click the back arrow.
                    3. Drag Elite Grey Wolf from the Prefabs folder into an empty part of Woods' Hierarchy.
                    4. Double-click the base, Grey Wolf, set Bite to 9, and go back.
                    5. Click the elite in the Hierarchy and read its Health and Bite. Save the scene, press Play, read the Console window, and stop.
                    """,
                Expected = """
                    The variant's icon is a blue cube with one hashed side. In its prefab editing mode, Health 90 shows in bold: it's an override of the base. After the base changes, the elite has Health 90 and Bite 9, and plain wolves without overrides have Health 50 and Bite 9. The Console window shows `Elite Grey Wolf prowls: 90 health, bites for 9.` among the other wolves' lines.
                    """,
                Troubleshooting = """
                    - The menu has no Prefab Variant: you right-clicked the Wolf script, or an empty space. Right-click the Grey Wolf prefab itself, with the blue cube icon.
                    - The elite's Bite stayed 7 or 8: you set Bite in the variant too, so it overrides it. Open the variant, right-click Bite, and choose Revert.
                    - The elite bites for 9, but its Health is 50: the 90 was set on an instance in the scene, not in the variant. Open the variant itself, from the Prefabs folder, and set it there.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is a prefab override?",
                null,
                ["A value a prefab instance or variant changes from its prefab", "A script that replaces the prefab's script", "A second prefab with the same name", "A setting that stops a prefab being copied"],
                0,
                "Change a value on an instance and it becomes an override, shown in bold. Everything else still comes from the prefab."),
            new QuizQuestion(
                "One wolf overrides Health. You change the prefab's Health and Bite. What does that wolf end up with?",
                null,
                ["Its own Health, and the prefab's new Bite", "The prefab's new Health and Bite", "Its old Health and old Bite", "Nothing changes until you press Apply"],
                0,
                "An override wins over the prefab, so Health stays. Bite isn't overridden, so it follows."),
            new QuizQuestion(
                "What is a prefab variant?",
                null,
                ["A prefab made from another, keeping its values except those it changes", "A copy made with Instantiate", "A duplicate of a prefab with no link to it", "A prefab with no components"],
                0,
                "A variant is a prefab with overrides of its own, on top of its base. Changes to the base reach it, except where it overrides."),
            new QuizQuestion(
                "You changed an instance's Bite, and now want every wolf to have it. What do you do?",
                null,
                ["Right-click Bite and choose Apply, or use Apply All in the Overrides drop-down", "Choose Revert All", "Duplicate the instance", "Nothing: every instance gets it already"],
                0,
                "Apply sends the override to the prefab, so every instance that doesn't override Bite gets it."),
            new QuizQuestion(
                "How does a scene file keep a prefab instance?",
                null,
                ["As a reference to the prefab and a list of what this instance changes", "As a full copy of every value", "As the prefab's file pasted in", "It doesn't: instances are made again each time you open Unity"],
                0,
                "Unity's manual describes an instance as a link to its prefab plus a list of modifications. Values not on the list come from the prefab."),
        ],
        RecapCards =
        [
            new RecapCard("5.6.3.c1", "What is a prefab override, and how does the Inspector show it?", "A value a prefab instance or variant changes from its prefab. It's shown in bold, with a blue line at its left."),
            new RecapCard("5.6.3.c2", "What happens to an override when the prefab changes?", "The override stays. Every value the instance doesn't override follows the prefab's change."),
            new RecapCard("5.6.3.c3", "What is a prefab variant, and how do you make one?", "A prefab made from another, with overrides of its own. Right-click a prefab and choose Create > Prefab Variant, or drag a changed instance into the Project window."),
            new RecapCard("5.6.3.c4", "What do Apply and Revert do?", "Apply sends overrides to the prefab, so every instance gets them. Revert throws them away, so the instance matches its prefab again."),
        ],
    };

    private static LessonContent Scenes() => new()
    {
        LessonId = "5.6.4",
        Concept = """
            Emberfall isn't one place. There's a title screen, the town of Ashford, the Pinewood, the Old Cellar under the inn. Put all of them in one scene, and every wolf, shopkeeper and torch in the game would exist at once, all the time. So Unity splits a game into scenes (lesson 5.1.3): each one an asset holding one place's game objects. Only the scenes that are loaded have their game objects in the game.

            **Why you'd want it.** The town's scripts run only while the player is in the town. Each scene can be built, played and changed on its own, and a change to the town never touches the forest's file, so its Git history stays readable too.

            Think of the sets in a theatre. The stage is the game, and each act brings on a set: the inn, the forest, the castle. One set is on stage at a time; the others wait in the wings until they're needed.

            **The scene list.** A built game includes only the scenes on its **scene list**, set in Unity's Build Profiles window, which File > Build Profiles opens. A scene that isn't on it can't be loaded. The first scene on the list is the one the built game starts in. You add the scenes you have open with Add Open Scenes, or drag scenes onto the list from the Project window, and drag them up and down to put them in order.

            **In the Editor, Play plays what's open.** Pressing Play doesn't look at the list's order: it plays the scene you have open. Only the built game starts with the first scene on the list. Lesson 5.6.7 comes back to this.

            **On your phone.** There's no Editor to build scenes in, so Sharpen has one method Unity doesn't.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using Sharpen.Engine.SceneManagement;

            SceneManager.AddScene("Hamlet", BuildHamlet);
            SceneManager.LoadScene("Hamlet");
            Application.Run();

            void BuildHamlet()
            {
                new GameObject("Old Well").AddComponent<Landmark>();
            }

            public class Landmark : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log($"The {name} stands in {gameObject.scene.name}.");
                }
            }
            ```

            ```text
            The Old Well stands in Hamlet.
            ```

            **Piece by piece:**

            - `using Sharpen.Engine.SceneManagement;` SceneManager, Unity's class for scenes, lives in a namespace of its own. In Unity it's `using UnityEngine.SceneManagement;`.
            - `SceneManager.AddScene("Hamlet", BuildHamlet);` is Sharpen's stand-in for a scene you've built in the Editor and put on the scene list. It takes the scene's name, and a method that makes its game objects. Unity has no AddScene: you build scenes in the Editor.
            - `BuildHamlet` without brackets is a **method group** (lesson 3.5.3): it hands over the method itself, as an Action (lesson 3.5.4), for Sharpen to call when the scene loads. AddScene doesn't call it.
            - `void BuildHamlet()` is a method among the top-level statements (lesson 1.13.6), written after Application.Run. It makes what you'd place in the scene in the Editor: here, the Old Well and its script.
            - `SceneManager.LoadScene("Hamlet");` before Application.Run stands for the built game starting in the first scene on its list. Before the game plays, it loads the scene at once. Loading a scene while the game plays is the next lesson.
            - `gameObject.scene.name` is the name of the scene a game object is in. `SceneManager.GetActiveScene().name` is the name of the scene that's playing.

            **Everything lives in a scene.** In Unity, every game object belongs to some scene. So once a program has scenes, make every game object in a scene's method. One made in the set-up lines before LoadScene would be in an untitled scene of Sharpen's, and loading Hamlet closes that, destroying everything in it. Prefabs are the exception: they're assets, in no scene, so they're made first, in the set-up lines, and any scene's method can use them.

            **The rules:**

            1. A scene is an asset holding one part of the game; only loaded scenes' game objects are in the game.
            2. A built game includes only the scenes on its scene list, in the Build Profiles window, and starts with the first.
            3. In the Editor, Play plays the scene that's open.
            4. On your phone, `SceneManager.AddScene(name, method)` stands for a scene you've built, and LoadScene before Application.Run for the first scene on the list.
            5. Once there are scenes, every game object is made in a scene's method. Prefabs come first, in the set-up lines.

            **Common mistakes:**

            - Forgetting the using: **CS0103**, The name 'SceneManager' does not exist in the current context.
            - Brackets after the method's name: `SceneManager.AddScene("Hamlet", BuildHamlet());` calls the method straight away and hands over what it returns, which is nothing: **CS1503**, Argument 2: cannot convert from 'void' to 'System.Action'.
            - A name that doesn't match. On your phone, `SceneManager.LoadScene("Hamelt");` logs `Scene 'Hamelt' couldn't be loaded because it hasn't been added. Add it with SceneManager.AddScene first.`, and nothing loads. In Unity, loading a scene that isn't on the scene list fails the same way, with a red error in the Console window.
            - Making game objects in the set-up lines before LoadScene. They're gone once the scene loads.
            """,
        UnderTheHood = """
            **A scene file.** A .unity file is text, like a prefab's (lesson 5.6.1): every game object in the scene, with its components and serialized fields, and each prefab instance as a link with its list of changes (lesson 5.6.3). Loading a scene reads that file and makes the game objects from it, which is why Awake already sees the values you typed into the Inspector (lesson 5.5.1).

            **The list in a file.** Unity keeps the scene list in a file in the project's ProjectSettings folder, so it goes into Git with everything else, and a clone of the project builds with the same scenes.

            **On your phone.** AddScene keeps the name and the method. LoadScene closes every open scene, destroying what's in it, makes the new scene the active one, and calls its method: every game object made while that runs goes into the new scene. Before the first LoadScene, game objects go into a scene Sharpen calls Untitled. The Hierarchy view's top line names the active scene.
            """,
        Examples =
        [
            new WorkedExample(
                "One scene",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Hamlet", BuildHamlet);
                SceneManager.LoadScene("Hamlet");
                Application.Run();

                void BuildHamlet()
                {
                    new GameObject("Old Well").AddComponent<Landmark>();
                }

                public class Landmark : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"The {name} stands in {gameObject.scene.name}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Old Well stands in Hamlet.
                ```

                AddScene hands Sharpen the scene's name and its method. LoadScene, before the game plays, loads Hamlet at once: it calls BuildHamlet, which makes the Old Well, and the well is in Hamlet. Then Application.Run plays, and the well's Start logs the name of its scene.

                **Try this:** take out the LoadScene line. Nothing is logged: the scene was added, but never loaded, so BuildHamlet never ran and there's no well.
                """),
            new WorkedExample(
                "Two scenes, one loaded",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.AddScene("Pinewood", BuildPinewood);
                SceneManager.LoadScene("Pinewood");
                Application.Run();

                void BuildAshford()
                {
                    new GameObject("Smith").AddComponent<Greeter>();
                }

                void BuildPinewood()
                {
                    new GameObject("Woodcutter").AddComponent<Greeter>();
                }

                public class Greeter : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"The {name} waves from {gameObject.scene.name}.");
                        Debug.Log($"The scene playing is {SceneManager.GetActiveScene().name}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Woodcutter waves from Pinewood.
                The scene playing is Pinewood.
                ```

                Two scenes are added, as two scenes would be on the list, but only Pinewood is loaded. BuildAshford never runs, so there's no smith anywhere. One Greeter script serves both scenes, as one script can be used in many scenes in Unity.

                **Try this:** load Ashford instead. Now it's the smith who waves, from Ashford.
                """),
            new WorkedExample(
                "Prefab copies in a scene",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                SceneManager.AddScene("Pinewood", BuildPinewood);
                SceneManager.LoadScene("Pinewood");
                Application.Run();

                void BuildPinewood()
                {
                    Den den = new GameObject("Wolf Den").AddComponent<Den>();
                    den.WolfPrefab = wolfPrefab;
                }

                public class Wolf : MonoBehaviour
                {
                    public int Health = 40;
                }

                public class Den : MonoBehaviour
                {
                    public Wolf? WolfPrefab;

                    void Start()
                    {
                        if (WolfPrefab == null)
                        {
                            Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                            return;
                        }

                        for (int i = 1; i <= 2; i++)
                        {
                            Wolf wolf = Instantiate(WolfPrefab, transform);
                            wolf.name = $"Grey Wolf {i}";
                            Debug.Log($"{wolf.name} prowls {wolf.gameObject.scene.name}.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Grey Wolf 1 prowls Pinewood.
                Grey Wolf 2 prowls Pinewood.
                ```

                The prefab is made first, in the set-up lines, as it's an asset in no scene. Pinewood's method makes the den and links the prefab, as you'd drag it onto the den in Pinewood's Inspector. Copies made while Pinewood plays go into Pinewood.

                **Try this:** move the line that makes the prefab below LoadScene. It no longer builds: the compiler sees that BuildPinewood would run, and use wolfPrefab, before it has been given a value.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.AddScene("Mirewick", BuildMirewick);
                SceneManager.LoadScene("Ashford");
                Application.Run();

                void BuildAshford()
                {
                    new GameObject("Baker").AddComponent<Greeter>();
                }

                void BuildMirewick()
                {
                    new GameObject("Ferryman").AddComponent<Greeter>();
                }

                public class Greeter : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name}, {gameObject.scene.name}");
                    }
                }
                """,
                "What does this print?",
                ["Baker, Ashford", "Baker, Ashford, then Ferryman, Mirewick", "Ferryman, Mirewick", "Nothing, because two scenes can't be added"],
                0,
                "Both scenes are added, but only Ashford is loaded, so only BuildAshford runs."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                new GameObject("Ayla").AddComponent<Traveller>();
                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.LoadScene("Ashford");
                Application.Run();

                void BuildAshford()
                {
                    new GameObject("Signpost").AddComponent<Traveller>();
                }

                public class Traveller : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name} is here.");
                    }
                }
                """,
                "What does this print?",
                ["Signpost is here.", "Ayla is here., then Signpost is here.", "Ayla is here.", "Nothing"],
                0,
                "Ayla is made before any scene is loaded, in Sharpen's untitled scene. Loading Ashford closes it, destroying her before the game plays."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Hamlet", BuildHamlet);
                Application.Run();

                void BuildHamlet()
                {
                    new GameObject("Old Well").AddComponent<Landmark>();
                }

                public class Landmark : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("The well is here.");
                    }
                }
                """,
                "What does this print?",
                ["Nothing", "The well is here.", "An error saying Hamlet hasn't been added", "The well is here. every frame"],
                0,
                "Adding a scene doesn't load it. Nothing calls LoadScene, so BuildHamlet never runs and there's no well."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.6.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Load the mill",
                Prompt = """
                    Millbrook is added, but nothing appears. Add the line that loads it before the game plays, so it logs:

                    ```text
                    The Old Mill turns in Millbrook.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Millbrook", BuildMillbrook);
                    Application.Run();

                    void BuildMillbrook()
                    {
                        new GameObject("Old Mill").AddComponent<Landmark>();
                    }

                    public class Landmark : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} turns in {gameObject.scene.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "The Old Mill turns in Millbrook.",
                MustContain = ["SceneManager.LoadScene(\"Millbrook\");"],
                Hint = "`SceneManager.LoadScene(\"Millbrook\");` goes between AddScene and Application.Run.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Millbrook", BuildMillbrook);
                    SceneManager.LoadScene("Millbrook");
                    Application.Run();

                    void BuildMillbrook()
                    {
                        new GameObject("Old Mill").AddComponent<Landmark>();
                    }

                    public class Landmark : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} turns in {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A scene of your own",
                Prompt = """
                    Write a program with a scene called `Ashford`, made by a method `BuildAshford`, holding a game object called `Town Crier` with a `Crier` script. Load Ashford before the game plays. Crier's Start logs its name and the name of its scene, with `gameObject.scene.name`:

                    ```text
                    The Town Crier calls out in Ashford.
                    ```
                    """,
                ExpectedOutput = "The Town Crier calls out in Ashford.",
                MustContain = ["using Sharpen.Engine.SceneManagement;", "SceneManager.AddScene(\"Ashford\", BuildAshford);", "SceneManager.LoadScene(\"Ashford\");", "void BuildAshford()", "gameObject.scene.name"],
                MustNotContain = ["out in Ashford"],
                Hint = "Copy the shape of the first example: AddScene, LoadScene, Application.Run, then the method that makes the crier, then the script.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Town Crier").AddComponent<Crier>();
                    }

                    public class Crier : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} calls out in {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Two scenes, one loaded",
                Prompt = """
                    Write a program with two scenes and a `Greeter` script whose Start logs `The {name} waves from {gameObject.scene.name}.`: `Ashford`, holding a game object called `Smith` with a Greeter, and `Pinewood`, holding one called `Woodcutter` with a Greeter. Add both, but load only Pinewood:

                    ```text
                    The Woodcutter waves from Pinewood.
                    ```
                    """,
                ExpectedOutput = "The Woodcutter waves from Pinewood.",
                MustContain = ["SceneManager.AddScene(\"Ashford\", BuildAshford);", "SceneManager.AddScene(\"Pinewood\", BuildPinewood);", "SceneManager.LoadScene(\"Pinewood\");", "new GameObject(\"Smith\")", "gameObject.scene.name"],
                MustNotContain = ["from Pinewood"],
                Hint = "Two methods, BuildAshford and BuildPinewood, each making one game object with a Greeter. Only the scene you load has its method called.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Pinewood");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Smith").AddComponent<Greeter>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Woodcutter").AddComponent<Greeter>();
                    }

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} waves from {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the ferryman",
                Prompt = """
                    Without looking back, write a program with a scene called `Mirewick`, holding a game object called `Ferryman` with a `Ferry` script, and load it before the game plays. Ferry's Start logs its name, and the name of the scene that's playing, from `SceneManager.GetActiveScene()`:

                    ```text
                    The Ferryman waits at the jetty. This is Mirewick.
                    ```
                    """,
                ExpectedOutput = "The Ferryman waits at the jetty. This is Mirewick.",
                MustContain = ["using Sharpen.Engine.SceneManagement;", "SceneManager.AddScene(\"Mirewick\",", "SceneManager.LoadScene(\"Mirewick\");", "SceneManager.GetActiveScene().name"],
                MustNotContain = ["This is Mirewick"],
                Hint = "Two usings, AddScene, LoadScene, Application.Run, the scene's method, and the script. The log reads `{SceneManager.GetActiveScene().name}`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Mirewick", BuildMirewick);
                    SceneManager.LoadScene("Mirewick");
                    Application.Run();

                    void BuildMirewick()
                    {
                        new GameObject("Ferryman").AddComponent<Ferry>();
                    }

                    public class Ferry : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} waits at the jetty. This is {SceneManager.GetActiveScene().name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Into the scene",
                Prompt = """
                    Ayla should arrive in Ashford, but nothing is logged: she's made in the set-up lines before Ashford loads, so loading it destroys her. Move the line that makes her into Ashford's method, so she's part of the scene:

                    ```text
                    Ayla arrives in Ashford.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    new GameObject("Ayla").AddComponent<Traveller>();
                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Market Cross");
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} arrives in {gameObject.scene.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla arrives in Ashford.",
                MustContain = ["new GameObject(\"Ayla\").AddComponent<Traveller>();", "new GameObject(\"Market Cross\");"],
                Hint = "The first line moves inside BuildAshford's braces, beside the Market Cross. The set-up lines then start with AddScene.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Market Cross");
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} arrives in {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A den in the Pinewood",
                Prompt = """
                    Write a program with a prefab called `Grey Wolf`, holding a `Wolf` script with a public field `Health` starting at 40, made first, in the set-up lines. A scene called `Pinewood` holds a game object called `Wolf Den` with a `Den` script, whose public reference field `WolfPrefab` the scene's method links to the prefab. Load Pinewood before the game plays.

                    Den's Start logs an error and returns if nothing's linked. Otherwise it makes two copies under itself, named `Grey Wolf 1` and `Grey Wolf 2`, and logs each with the name of its scene:

                    ```text
                    Grey Wolf 1 prowls Pinewood.
                    Grey Wolf 2 prowls Pinewood.
                    ```
                    """,
                ExpectedOutput = "Grey Wolf 1 prowls Pinewood.\nGrey Wolf 2 prowls Pinewood.",
                MustContain = ["GameObject.CreatePrefab(\"Grey Wolf\")", "SceneManager.AddScene(\"Pinewood\", BuildPinewood);", "public Wolf? WolfPrefab;", "Instantiate(WolfPrefab, transform)", ".gameObject.scene.name"],
                MustNotContain = ["prowls Pinewood"],
                Hint = "The prefab line comes before AddScene. Inside BuildPinewood, make the den, keep its Den in a variable, and set its WolfPrefab. Each copy's scene is `wolf.gameObject.scene.name`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    Wolf wolfPrefab = GameObject.CreatePrefab("Grey Wolf").AddComponent<Wolf>();
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Pinewood");
                    Application.Run();

                    void BuildPinewood()
                    {
                        Den den = new GameObject("Wolf Den").AddComponent<Den>();
                        den.WolfPrefab = wolfPrefab;
                    }

                    public class Wolf : MonoBehaviour
                    {
                        public int Health = 40;
                    }

                    public class Den : MonoBehaviour
                    {
                        public Wolf? WolfPrefab;

                        void Start()
                        {
                            if (WolfPrefab == null)
                            {
                                Debug.LogError($"{name} has no wolf prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= 2; i++)
                            {
                                Wolf wolf = Instantiate(WolfPrefab, transform);
                                wolf.name = $"Grey Wolf {i}";
                                Debug.Log($"{wolf.name} prowls {wolf.gameObject.scene.name}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Inside the Sleeping Fox",
                Prompt = """
                    Write a program with a scene called `Sleeping Fox`. Its method makes a game object called `Common Room` with a `Room` script, and three children of it, in this order: `Innkeeper`, `Bard` and `Hearth`. Load the scene before the game plays. Room's Start logs its name and its scene's name, then each child, with a foreach over its Transform:

                    ```text
                    The Common Room, in the Sleeping Fox:
                    - Innkeeper
                    - Bard
                    - Hearth
                    ```
                    """,
                ExpectedOutput = "The Common Room, in the Sleeping Fox:\n- Innkeeper\n- Bard\n- Hearth",
                MustContain = ["SceneManager.AddScene(\"Sleeping Fox\",", "SceneManager.LoadScene(\"Sleeping Fox\");", "gameObject.scene.name", "foreach (Transform"],
                MustNotContain = ["in the Sleeping Fox:", "- Innkeeper"],
                Hint = "In the scene's method, keep the room in a variable, and put each child under it with `new GameObject(\"Bard\").transform.SetParent(room.transform);`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Sleeping Fox", BuildSleepingFox);
                    SceneManager.LoadScene("Sleeping Fox");
                    Application.Run();

                    void BuildSleepingFox()
                    {
                        GameObject room = new GameObject("Common Room");
                        room.AddComponent<Room>();
                        new GameObject("Innkeeper").transform.SetParent(room.transform);
                        new GameObject("Bard").transform.SetParent(room.transform);
                        new GameObject("Hearth").transform.SetParent(room.transform);
                    }

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name}, in the {gameObject.scene.name}:");
                            foreach (Transform part in transform)
                            {
                                Debug.Log($"- {part.name}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The Old Cellar",
                Prompt = """
                    Write a program with a prefab called `Cellar Rat`, holding a `Rat` script with a public field `Health` starting at 12, and a scene called `Cellar`. The scene's method makes a game object called `Old Cellar`, gives it two children from a string array, `Barrel` and `Crate`, with a foreach, then adds a `CellarRoom` script, links its public reference field `RatPrefab` to the prefab, and sets its public field `RatCount` to 2 (its code starts it at 1). Load Cellar before the game plays.

                    CellarRoom's Start logs an error and returns if nothing's linked. Otherwise it makes RatCount copies under itself, named `Cellar Rat 1` and so on, then logs its name and its scene's, and every child:

                    ```text
                    Old Cellar, in the Cellar scene:
                    - Barrel
                    - Crate
                    - Cellar Rat 1
                    - Cellar Rat 2
                    ```
                    """,
                ExpectedOutput = "Old Cellar, in the Cellar scene:\n- Barrel\n- Crate\n- Cellar Rat 1\n- Cellar Rat 2",
                MustContain = ["GameObject.CreatePrefab(\"Cellar Rat\")", "SceneManager.AddScene(\"Cellar\", BuildCellar);", "public Rat? RatPrefab;", "public int RatCount = 1;", ".RatCount = 2;", "Instantiate(RatPrefab, transform)", "foreach (string", "foreach (Transform", "gameObject.scene.name"],
                MustNotContain = ["- Barrel", "Cellar scene:"],
                Hint = "Children made in the scene's method come first; the rats join them when Start runs. Name each copy with `$\"{RatPrefab.name} {i}\"`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    Rat ratPrefab = GameObject.CreatePrefab("Cellar Rat").AddComponent<Rat>();
                    SceneManager.AddScene("Cellar", BuildCellar);
                    SceneManager.LoadScene("Cellar");
                    Application.Run();

                    void BuildCellar()
                    {
                        GameObject cellar = new GameObject("Old Cellar");
                        string[] things = ["Barrel", "Crate"];
                        foreach (string thing in things)
                        {
                            new GameObject(thing).transform.SetParent(cellar.transform);
                        }

                        CellarRoom room = cellar.AddComponent<CellarRoom>();
                        room.RatPrefab = ratPrefab;
                        room.RatCount = 2;
                    }

                    public class Rat : MonoBehaviour
                    {
                        public int Health = 12;
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Rat? RatPrefab;
                        public int RatCount = 1;

                        void Start()
                        {
                            if (RatPrefab == null)
                            {
                                Debug.LogError($"{name} has no rat prefab. Link one in the Inspector.");
                                return;
                            }

                            for (int i = 1; i <= RatCount; i++)
                            {
                                Rat rat = Instantiate(RatPrefab, transform);
                                rat.name = $"{RatPrefab.name} {i}";
                            }

                            Debug.Log($"{name}, in the {gameObject.scene.name} scene:");
                            foreach (Transform part in transform)
                            {
                                Debug.Log($"- {part.name}");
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
                Id = "5.6.4.pc1",
                Title = "A second scene",
                Steps = """
                    1. Open Practice. In the Project window, open Assets, then Scenes, where Woods is.
                    2. Right-click an empty part of the Scenes folder's contents, and choose Create > Scene. If Scene opens a smaller menu, choose Scene in it. Name the new scene Hamlet.
                    3. Double-click Hamlet to open it. If Unity asks whether to save Woods, choose Save.
                    4. Make a MonoBehaviour Script called Landmark in Assets, with the code below.
                    5. Choose GameObject > Create Empty, name it Old Well, and add the Landmark script to it. Save the scene with Ctrl+S.
                    6. Press Play, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class Landmark : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} stands in {gameObject.scene.name}.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Scenes folder holds Woods and Hamlet. With Hamlet open, the Hierarchy's top line says Hamlet, and it lists Old Well, with anything Unity's template put in a new scene, such as a camera. The Console window shows `The Old Well stands in Hamlet.` and nothing from Woods' wolves: Woods isn't loaded.
                    """,
                Troubleshooting = """
                    - The menu has no Scene: you right-clicked a file, not an empty space. Right-click the white space beside Woods.
                    - The Console window still shows wolves: Woods is still open. Double-click Hamlet in the Scenes folder, and check the Hierarchy's top line.
                    - The scene is called New Scene: you pressed Enter before typing. Right-click it, choose Rename, and type Hamlet.
                    """,
            },
            new PcTask
            {
                Id = "5.6.4.pc2",
                Title = "Put both scenes on the scene list",
                Steps = """
                    1. With Hamlet open, choose File > Build Profiles.
                    2. Find the Scene List. At the top of the list on the window's left, under Add Build Profile, click Scene List. If your version of Unity has no Scene List there, click the profile marked Active, and use the Scene List section on its right.
                    3. Click Add Open Scenes. Hamlet joins the list.
                    4. If Woods isn't on the list, drag it from the Scenes folder in the Project window onto the list.
                    5. Drag Woods up, above Hamlet, so it's first. Close the window.
                    """,
                Expected = """
                    The Scene List shows Scenes/Woods first and Scenes/Hamlet below it, each with a tick. Woods may already have been there, if Unity put the project's first scene on the list when it made the project.
                    """,
                Troubleshooting = """
                    - Hamlet appears twice: you added it twice. Right-click one and choose Remove Selection.
                    - A scene has no tick beside it: it's on the list but left out of the build. Tick it.
                    - A scene you no longer use, such as SampleScene, is listed: right-click it and choose Remove Selection. Removing it from the list doesn't delete the scene.
                    """,
            },
            new PcTask
            {
                Id = "5.6.4.pc3",
                Title = "Play plays the scene that's open",
                Steps = """
                    1. With Hamlet open, press Play, read the Console window, and stop.
                    2. Double-click Woods in the Scenes folder to open it. Press Play, read the Console window, and stop.
                    3. Open File > Build Profiles again, and look at which scene is first.
                    """,
                Expected = """
                    With Hamlet open, Play plays Hamlet: only `The Old Well stands in Hamlet.`, though Woods is first on the list. With Woods open, Play plays Woods: the wolves and the den, and no well. The list's order is for the built game; in the Editor, Play plays what's open.
                    """,
                Troubleshooting = """
                    - Both scenes' lines appear together: both scenes are open, one below the other in the Hierarchy. Right-click the one you don't want in the Hierarchy and choose Remove Scene, or double-click the other in the Project window, which opens it alone.
                    - Unity asks to save as you open Woods: choose Save, so Hamlet keeps its Old Well.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.6.4.d1",
                Prompt = """
                    This won't build: **CS0103**, The name 'SceneManager' does not exist in the current context. Fix it so it logs:

                    ```text
                    The Old Well stands in Hamlet.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    SceneManager.AddScene("Hamlet", BuildHamlet);
                    SceneManager.LoadScene("Hamlet");
                    Application.Run();

                    void BuildHamlet()
                    {
                        new GameObject("Old Well").AddComponent<Landmark>();
                    }

                    public class Landmark : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} stands in {gameObject.scene.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "The Old Well stands in Hamlet.",
                Hint = "SceneManager isn't in Sharpen.Engine itself, but in a namespace inside it, as it is in Unity.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Hamlet", BuildHamlet);
                    SceneManager.LoadScene("Hamlet");
                    Application.Run();

                    void BuildHamlet()
                    {
                        new GameObject("Old Well").AddComponent<Landmark>();
                    }

                    public class Landmark : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} stands in {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.6.4.d2",
                Prompt = """
                    This won't build: **CS1503**, Argument 2: cannot convert from 'void' to 'System.Action'. Fix it so it logs:

                    ```text
                    The Old Well stands in Hamlet.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Hamlet", BuildHamlet());
                    SceneManager.LoadScene("Hamlet");
                    Application.Run();

                    void BuildHamlet()
                    {
                        new GameObject("Old Well").AddComponent<Landmark>();
                    }

                    public class Landmark : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} stands in {gameObject.scene.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "The Old Well stands in Hamlet.",
                Hint = "AddScene wants the method itself, to call later. With brackets, it's called now, and AddScene gets what it returns.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Hamlet", BuildHamlet);
                    SceneManager.LoadScene("Hamlet");
                    Application.Run();

                    void BuildHamlet()
                    {
                        new GameObject("Old Well").AddComponent<Landmark>();
                    }

                    public class Landmark : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} stands in {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is the scene list?",
                null,
                ["The scenes a built game includes, set in the Build Profiles window; a scene not on it can't be loaded", "Every scene in the Project window", "The scenes that are open in the Hierarchy", "The order Unity saves scenes in"],
                0,
                "Only scenes on the list go into the built game and can be loaded. The first on it is where the built game starts."),
            new QuizQuestion(
                "Woods is first on the scene list, but Hamlet is open in the Editor. What does pressing Play play?",
                null,
                ["Hamlet, the scene that's open", "Woods, the first on the list", "Both, one after the other", "Nothing until Hamlet is first"],
                0,
                "In the Editor, Play plays the open scene. The list's order decides where the built game starts."),
            new QuizQuestion(
                "On your phone, what does SceneManager.AddScene(\"Hamlet\", BuildHamlet) stand for?",
                null,
                ["A scene you've built in the Editor and put on the scene list", "Loading Hamlet straight away", "Making a prefab called Hamlet", "Unity's own AddScene method"],
                0,
                "Unity has no AddScene: you build scenes in the Editor. On your phone, the method does that building when the scene loads."),
            new QuizQuestion(
                "Why make every game object in a scene's method, once a program has scenes?",
                null,
                ["Every game object belongs to a scene, and one made before LoadScene is destroyed when the scene loads", "Because game objects can't be made in the set-up lines", "So the scene loads faster", "Because Start only runs in methods"],
                0,
                "Before the first LoadScene, Sharpen puts game objects in an untitled scene, which loading another scene closes. Prefabs are the exception: they're in no scene."),
            new QuizQuestion(
                "Which line gives the name of the scene a script's game object is in?",
                null,
                ["gameObject.scene.name", "SceneManager.name", "scene.gameObject.name", "name.scene"],
                0,
                "Every game object has a scene, and the scene has a name. SceneManager.GetActiveScene().name gives the scene that's playing."),
        ],
        RecapCards =
        [
            new RecapCard("5.6.4.c1", "What is a scene, and which game objects are in the game?", "An asset holding one part of the game, such as a town. Only the game objects of scenes that are loaded are in the game."),
            new RecapCard("5.6.4.c2", "What is the scene list, and where is it?", "The scenes a built game includes, set in the Build Profiles window (File > Build Profiles). A scene not on it can't be loaded, and the first on it is where the built game starts."),
            new RecapCard("5.6.4.c3", "What does Play play in the Editor?", "The scene that's open, whatever the scene list's order."),
            new RecapCard("5.6.4.c4", "How are scenes made on your phone?", "SceneManager.AddScene(name, method) stands for a scene built in the Editor; the method makes its game objects when it loads. LoadScene before Application.Run stands for the first scene on the list."),
        ],
    };

    private static LessonContent LoadingScenes() => new()
    {
        LessonId = "5.6.5",
        Concept = """
            Lesson 5.6.4 started the game in a scene. Now the player moves on: out of the town gate and into the Pinewood. A script loads the next scene with `SceneManager.LoadScene("Pinewood")`, by the name of a scene on the scene list.

            **Why you'd want it.** Every journey in Emberfall is a scene loading: through a door, down a ladder, from the title screen into the game.

            Think of a stage crew between two acts. The actors finish their lines, the curtain comes down, the old set is carried off, the new set comes on, and the curtain rises on the next act.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using Sharpen.Engine.SceneManagement;

            SceneManager.AddScene("Ashford", BuildAshford);
            SceneManager.AddScene("Pinewood", BuildPinewood);
            SceneManager.LoadScene("Ashford");
            Application.Run();

            void BuildAshford()
            {
                new GameObject("Ayla").AddComponent<Traveller>();
            }

            void BuildPinewood()
            {
                new GameObject("Hunter's Hut").AddComponent<Landmark>();
            }

            public class Traveller : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log($"{name} sets off from {gameObject.scene.name}.");
                    SceneManager.LoadScene("Pinewood");
                    Debug.Log("The gate creaks shut behind her.");
                }

                void OnDestroy()
                {
                    Debug.Log("Ashford fades behind her.");
                }
            }

            public class Landmark : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log($"The {name} stands in {gameObject.scene.name}.");
                }
            }
            ```

            ```text
            Ayla sets off from Ashford.
            The gate creaks shut behind her.
            Ashford fades behind her.
            The Hunter's Hut stands in Pinewood.
            ```

            **What happens, in order:**

            1. The rest of this frame runs. LoadScene doesn't change scenes at once: Unity's documentation says the scene loads in the next frame. So the line after the call still runs, and the old scene's game objects are all still there until the frame ends.
            2. Every open scene closes. All its game objects are destroyed, so their scripts' OnDisable and OnDestroy run (lessons 5.4.5 and 5.4.6). That's Ashford fading.
            3. The new scene opens. Its scripts' Awake and OnEnable run, then the sceneLoaded event below is raised, and then, before their first Update, their Start. That's the hut.

            **References to the old scene.** A field that held a game object from the old scene now holds a destroyed one, Unity's fake null (lesson 5.4.9). So don't keep references from one scene to the next.

            **Hearing a scene load.** `SceneManager.sceneLoaded` is a static **event** (lesson 3.7.1), raised each time a scene has loaded. Its handlers take the Scene and how it was loaded:

            ```
            void OnEnable()
            {
                SceneManager.sceneLoaded += OnSceneLoaded;
            }

            void OnDisable()
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }

            void OnSceneLoaded(Scene scene, LoadSceneMode mode)
            {
                Debug.Log($"{scene.name} has loaded.");
            }
            ```

            Subscribe in OnEnable and unsubscribe in OnDisable, as lesson 5.4.5 taught. sceneLoaded is static, so it outlives every scene: forget to unsubscribe, and it goes on calling a destroyed script's method, lesson 3.7.6's memory leak. A script in the scene that's loading hears its own scene load, because its OnEnable runs before the event is raised. Scene and LoadSceneMode are in the same namespace as SceneManager.

            **One scene at a time.** Loading this way closes every open scene: that's LoadSceneMode.Single, which is what you get unless you say otherwise. LoadSceneMode.Additive opens the new scene beside those already open, for a game built from pieces; Emberfall loads one place at a time, so it doesn't need it. Unity can also load a scene by its number on the list, but a name says what it means. And LoadScene does all its loading at once, which can make a big scene stutter; SceneManager.LoadSceneAsync, which spreads the work over several frames, waits for Part 9.

            **The rules:**

            1. `SceneManager.LoadScene(name)` loads a scene on the scene list, by its name.
            2. The rest of the frame runs before the scene changes.
            3. Every open scene closes: its game objects are destroyed, with OnDisable and OnDestroy.
            4. The new scene's scripts get Awake and OnEnable, then sceneLoaded is raised, then each gets Start.
            5. Subscribe to sceneLoaded in OnEnable, and unsubscribe in OnDisable.

            **Common mistakes:**

            - Expecting the lines after LoadScene not to run. They do, to the end of the frame.
            - Using a game object from the old scene after the load. It's destroyed.
            - Forgetting to unsubscribe from sceneLoaded. A destroyed script's method runs when the next scene loads.
            - A name that isn't on the scene list, or is misspelt. The load fails with a red error, and the old scene stays.
            """,
        UnderTheHood = """
            **Why not at once?** Closing the scene in the middle of a script's Start would pull the floor out from under it: the script, its game object and the other scripts still waiting their turn this frame would be gone mid-run. Waiting for the frame to finish lets every script finish first.

            **Tidying up.** Unity's documentation says that after a Single load it also frees the assets nothing uses any more. There's a second event, SceneManager.sceneUnloaded, raised as each old scene closes, which takes only the Scene.

            **On your phone.** LoadScene, called while the game plays, remembers the name and returns. At the end of the frame, after the frame's Destroys, Sharpen closes every open scene, then makes the new scene active, calls its method, and raises sceneLoaded. The new scene's Starts run at the start of the next frame. Called before Application.Run, as in lesson 5.6.4, LoadScene does all that at once, as there's no frame to wait for.
            """,
        Examples =
        [
            new WorkedExample(
                "Out of the gate",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.AddScene("Pinewood", BuildPinewood);
                SceneManager.LoadScene("Ashford");
                Application.Run();

                void BuildAshford()
                {
                    new GameObject("Ayla").AddComponent<Traveller>();
                }

                void BuildPinewood()
                {
                    new GameObject("Hunter's Hut").AddComponent<Landmark>();
                }

                public class Traveller : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name} sets off from {gameObject.scene.name}.");
                        SceneManager.LoadScene("Pinewood");
                        Debug.Log("The gate creaks shut behind her.");
                    }

                    void OnDestroy()
                    {
                        Debug.Log("Ashford fades behind her.");
                    }
                }

                public class Landmark : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"The {name} stands in {gameObject.scene.name}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla sets off from Ashford.
                The gate creaks shut behind her.
                Ashford fades behind her.
                The Hunter's Hut stands in Pinewood.
                ```

                Read it as the three steps. Start asks for Pinewood, and carries on: the gate line still runs. When the frame ends, Ashford closes, and Ayla's OnDestroy runs. Then Pinewood opens, and on the next frame the hut's Start runs.

                **Try this:** add a third scene, Mirewick, and make the hut load it from its Start. The hut's scene closes in turn.
                """),
            new WorkedExample(
                "Hearing it load",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.AddScene("Pinewood", BuildPinewood);
                SceneManager.LoadScene("Ashford");
                Application.Run();

                void BuildAshford()
                {
                    new GameObject("Ayla").AddComponent<Traveller>();
                }

                void BuildPinewood()
                {
                    new GameObject("Herald").AddComponent<Herald>();
                }

                public class Traveller : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name} walks into the Pinewood.");
                        SceneManager.LoadScene("Pinewood");
                    }
                }

                public class Herald : MonoBehaviour
                {
                    void Awake()
                    {
                        Debug.Log("Herald: Awake");
                    }

                    void OnEnable()
                    {
                        Debug.Log("Herald: OnEnable");
                        SceneManager.sceneLoaded += OnSceneLoaded;
                    }

                    void OnDisable()
                    {
                        SceneManager.sceneLoaded -= OnSceneLoaded;
                    }

                    void Start()
                    {
                        Debug.Log("Herald: Start");
                    }

                    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                    {
                        Debug.Log($"Herald: {scene.name} has loaded ({mode})");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla walks into the Pinewood.
                Herald: Awake
                Herald: OnEnable
                Herald: Pinewood has loaded (Single)
                Herald: Start
                ```

                The herald is in the scene that loads. Its Awake and OnEnable run as Pinewood opens, and OnEnable subscribes in time to hear sceneLoaded, which comes before Start: the same order as the example in Unity's documentation for sceneLoaded. The mode logs as Single, the way Ashford was closed. When the game ends, OnDisable unsubscribes.

                **Try this:** move the subscribe line into Start. The herald no longer hears Pinewood load: Start comes after the event.
                """),
            new WorkedExample(
                "Leaving after a while",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.AddScene("Pinewood", BuildPinewood);
                SceneManager.LoadScene("Ashford");
                Application.Run();

                void BuildAshford()
                {
                    Wayfarer ayla = new GameObject("Ayla").AddComponent<Wayfarer>();
                    ayla.NextScene = "Pinewood";
                }

                void BuildPinewood()
                {
                    new GameObject("Ayla").AddComponent<Arrival>();
                }

                public class Wayfarer : MonoBehaviour
                {
                    public string NextScene = "";
                    public float Delay = 1.25f;

                    private float _leaveAt;

                    void Start()
                    {
                        _leaveAt = Time.time + Delay;
                        Debug.Log($"{Time.time:F2}s: {name} rests in {gameObject.scene.name}.");
                    }

                    void Update()
                    {
                        if (Time.time >= _leaveAt)
                        {
                            Debug.Log($"{Time.time:F2}s: {name} sets off for {NextScene}.");
                            enabled = false;
                            SceneManager.LoadScene(NextScene);
                        }
                    }
                }

                public class Arrival : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{Time.time:F2}s: {name} reaches {gameObject.scene.name}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                0.00s: Ayla rests in Ashford.
                1.27s: Ayla sets off for Pinewood.
                1.30s: Ayla reaches Pinewood.
                ```

                A timer in Update, as in lesson 5.4.4: Start notes when to leave, and Update waits for Time.time to get there. 1.25 seconds isn't a whole number of frames at 30 a second, so the first frame past it is at 1.27. `enabled = false` stops Update, so the wayfarer asks for the scene once. The next frame, Pinewood is playing. Each scene has its own Ayla: Ashford's was destroyed with Ashford, and Pinewood's is new. Lesson 5.6.6 shows how one game object can travel.

                **Try this:** set Delay to 0.5 in Ashford's method. Ayla leaves at 0.50 seconds and arrives at 0.53.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Mill", BuildMill);
                SceneManager.AddScene("Ford", BuildFord);
                SceneManager.LoadScene("Mill");
                Application.Run();

                void BuildMill()
                {
                    new GameObject("Miller").AddComponent<Miller>();
                }

                void BuildFord()
                {
                    new GameObject("Ford").AddComponent<Ford>();
                }

                public class Miller : MonoBehaviour
                {
                    void Start()
                    {
                        SceneManager.LoadScene("Ford");
                        Debug.Log("A");
                    }

                    void OnDestroy()
                    {
                        Debug.Log("B");
                    }
                }

                public class Ford : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("C");
                    }
                }
                """,
                "In what order are A, B and C logged?",
                ["A, B, C", "B, C, A", "B, A, C", "A, C, B"],
                0,
                "The rest of the frame runs first, so A. Then the Mill closes, so the miller's OnDestroy logs B. Then the Ford opens, and its Start logs C."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ford", BuildFord);
                SceneManager.LoadScene("Ford");
                Application.Run();

                void BuildFord()
                {
                    new GameObject("Ferryman").AddComponent<Ferryman>();
                }

                public class Ferryman : MonoBehaviour
                {
                    void OnEnable()
                    {
                        SceneManager.sceneLoaded += OnSceneLoaded;
                        Debug.Log("1");
                    }

                    void OnDisable()
                    {
                        SceneManager.sceneLoaded -= OnSceneLoaded;
                    }

                    void Start()
                    {
                        Debug.Log("3");
                    }

                    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                    {
                        Debug.Log("2");
                    }
                }
                """,
                "What does this print?",
                ["1, then 2, then 3", "1, then 3, then 2", "2, then 1, then 3", "1, then 3"],
                0,
                "OnEnable runs as the scene loads, then sceneLoaded is raised, then Start: the order Unity's documentation gives."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Mill", BuildMill);
                SceneManager.AddScene("Ford", BuildFord);
                SceneManager.LoadScene("Mill");
                Application.Run();

                void BuildMill()
                {
                    new GameObject("Guard").AddComponent<Listener>();
                    new GameObject("Miller").AddComponent<Walker>();
                }

                void BuildFord()
                {
                    new GameObject("Ford");
                }

                public class Walker : MonoBehaviour
                {
                    void Start()
                    {
                        SceneManager.LoadScene("Ford");
                    }
                }

                public class Listener : MonoBehaviour
                {
                    void OnEnable()
                    {
                        SceneManager.sceneLoaded += OnSceneLoaded;
                    }

                    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                    {
                        Debug.Log($"{name} hears {scene.name}");
                    }
                }
                """,
                "What does this print on your phone?",
                ["Guard hears Mill, then Guard hears Ford", "Guard hears Mill", "Guard hears Ford", "Nothing"],
                0,
                "The guard never unsubscribes, so although it's destroyed with the Mill, its method still runs when the Ford loads. In Unity, reading a destroyed object's name throws a MissingReferenceException instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.6.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Through the gate",
                Prompt = """
                    Ayla says she's leaving, but she never gets to the Pinewood. Add the line that loads it, after her log, so the woodcutter greets her:

                    ```text
                    Ayla leaves Ashford.
                    The Woodcutter waves from Pinewood.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Woodcutter").AddComponent<Greeter>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} leaves {gameObject.scene.name}.");
                        }
                    }

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} waves from {gameObject.scene.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla leaves Ashford.\nThe Woodcutter waves from Pinewood.",
                MustContain = ["SceneManager.LoadScene(\"Pinewood\");"],
                Hint = "Inside Traveller's Start, after the log: `SceneManager.LoadScene(\"Pinewood\");`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Woodcutter").AddComponent<Greeter>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} leaves {gameObject.scene.name}.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} waves from {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.5.e2",
                Tier = ExerciseTier.Core,
                Title = "From the town to the woods",
                Prompt = """
                    Write a program with two scenes. `Ashford` holds a game object called `Ayla` with a `Traveller` script, whose Start logs where she's leaving and then loads `Pinewood`. Pinewood holds a game object called `Woodcutter` with a `Greeter` script, whose Start logs a welcome. Load Ashford before the game plays:

                    ```text
                    Ayla sets off from Ashford.
                    The Woodcutter waves from Pinewood.
                    ```
                    """,
                ExpectedOutput = "Ayla sets off from Ashford.\nThe Woodcutter waves from Pinewood.",
                MustContain = ["SceneManager.AddScene(\"Ashford\",", "SceneManager.AddScene(\"Pinewood\",", "SceneManager.LoadScene(\"Ashford\");", "SceneManager.LoadScene(\"Pinewood\");", "gameObject.scene.name"],
                MustNotContain = ["off from Ashford", "from Pinewood."],
                Hint = "Two scene methods and two scripts. Only the first LoadScene goes in the set-up lines; the second goes in Traveller's Start.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Woodcutter").AddComponent<Greeter>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} sets off from {gameObject.scene.name}.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} waves from {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The campfire left behind",
                Prompt = """
                    Write a program with two scenes. `Camp` holds, in this order, a game object called `Campfire` with a `Campfire` script, whose OnDestroy logs `The campfire is left to burn out.`, and one called `Ayla` with a `Traveller` script, whose Start logs `Ayla leaves the camp.` and loads `Pinewood`. Pinewood holds a `Woodcutter` with a `Greeter` script that logs a welcome. Load Camp before the game plays:

                    ```text
                    Ayla leaves the camp.
                    The campfire is left to burn out.
                    The Woodcutter waves from Pinewood.
                    ```
                    """,
                ExpectedOutput = "Ayla leaves the camp.\nThe campfire is left to burn out.\nThe Woodcutter waves from Pinewood.",
                MustContain = ["void OnDestroy()", "SceneManager.LoadScene(\"Camp\");", "SceneManager.LoadScene(\"Pinewood\");"],
                MustNotContain = ["from Pinewood."],
                Hint = "The campfire needs no Start: closing the Camp destroys it, and that runs its OnDestroy, after Ayla's Start and before the Pinewood opens.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Camp", BuildCamp);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Camp");
                    Application.Run();

                    void BuildCamp()
                    {
                        new GameObject("Campfire").AddComponent<Campfire>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Woodcutter").AddComponent<Greeter>();
                    }

                    public class Campfire : MonoBehaviour
                    {
                        void OnDestroy()
                        {
                            Debug.Log("The campfire is left to burn out.");
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} leaves the camp.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} waves from {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the herald of Mirewick",
                Prompt = """
                    Without looking back, write a program with two scenes. `Ashford` holds `Ayla` with a `Traveller` script, whose Start logs `Ayla takes the road to Mirewick.` and loads `Mirewick`. Mirewick holds a game object called `Herald` with a `Herald` script that subscribes to SceneManager.sceneLoaded in OnEnable and unsubscribes in OnDisable. Its handler logs the loaded scene's name, and its Start logs a welcome:

                    ```text
                    Ayla takes the road to Mirewick.
                    Mirewick has loaded.
                    The herald welcomes Ayla to Mirewick.
                    ```
                    """,
                ExpectedOutput = "Ayla takes the road to Mirewick.\nMirewick has loaded.\nThe herald welcomes Ayla to Mirewick.",
                MustContain = ["SceneManager.sceneLoaded += OnSceneLoaded;", "SceneManager.sceneLoaded -= OnSceneLoaded;", "void OnSceneLoaded(Scene scene, LoadSceneMode mode)", "{scene.name} has loaded."],
                MustNotContain = ["Mirewick has loaded", "Ayla to Mirewick"],
                Hint = "The handler takes a Scene and a LoadSceneMode, and logs `$\"{scene.name} has loaded.\"`. Start logs `$\"The herald welcomes Ayla to {gameObject.scene.name}.\"`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Mirewick", BuildMirewick);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildMirewick()
                    {
                        new GameObject("Herald").AddComponent<Herald>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} takes the road to Mirewick.");
                            SceneManager.LoadScene("Mirewick");
                        }
                    }

                    public class Herald : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        void Start()
                        {
                            Debug.Log($"The herald welcomes Ayla to {gameObject.scene.name}.");
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"{scene.name} has loaded.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Rest first",
                Prompt = """
                    Ayla sets off the moment she arrives. Make her rest first: give Wayfarer a public float `Delay`, starting at 1.25, and a private float `_leaveAt`. Start sets `_leaveAt` to Time.time plus Delay and logs the rest line only. A new Update logs the setting-off line and loads NextScene once Time.time reaches `_leaveAt`, setting `enabled = false` so it happens once:

                    ```text
                    0.00s: Ayla rests in Ashford.
                    1.27s: Ayla sets off for Pinewood.
                    1.30s: Ayla reaches Pinewood.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        Wayfarer ayla = new GameObject("Ayla").AddComponent<Wayfarer>();
                        ayla.NextScene = "Pinewood";
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Ayla").AddComponent<Arrival>();
                    }

                    public class Wayfarer : MonoBehaviour
                    {
                        public string NextScene = "";

                        void Start()
                        {
                            Debug.Log($"{Time.time:F2}s: {name} rests in {gameObject.scene.name}.");
                            Debug.Log($"{Time.time:F2}s: {name} sets off for {NextScene}.");
                            SceneManager.LoadScene(NextScene);
                        }
                    }

                    public class Arrival : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F2}s: {name} reaches {gameObject.scene.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "0.00s: Ayla rests in Ashford.\n1.27s: Ayla sets off for Pinewood.\n1.30s: Ayla reaches Pinewood.",
                MustContain = ["public float Delay = 1.25f;", "private float _leaveAt;", "_leaveAt = Time.time + Delay;", "void Update()", "Time.time >= _leaveAt", "enabled = false;"],
                MustNotContain = ["1.27s", "1.30s"],
                Hint = "Start keeps only its first log. The other two lines move into `if (Time.time >= _leaveAt) { ... }` inside Update, with `enabled = false;` before LoadScene.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        Wayfarer ayla = new GameObject("Ayla").AddComponent<Wayfarer>();
                        ayla.NextScene = "Pinewood";
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Ayla").AddComponent<Arrival>();
                    }

                    public class Wayfarer : MonoBehaviour
                    {
                        public string NextScene = "";
                        public float Delay = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            _leaveAt = Time.time + Delay;
                            Debug.Log($"{Time.time:F2}s: {name} rests in {gameObject.scene.name}.");
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                Debug.Log($"{Time.time:F2}s: {name} sets off for {NextScene}.");
                                enabled = false;
                                SceneManager.LoadScene(NextScene);
                            }
                        }
                    }

                    public class Arrival : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F2}s: {name} reaches {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One script, three waymarks",
                Prompt = """
                    Write a program with three scenes, `Ashford`, `Pinewood` and `Mirewick`, each holding a game object called `Ayla` with the same `Waymark` script. Waymark has a public string field `NextScene`, starting empty, which Ashford's method sets to `Pinewood` and Pinewood's to `Mirewick`. Its Start logs that Ayla passes through and loads NextScene, unless NextScene is empty, when it logs that the road ends. Load Ashford before the game plays:

                    ```text
                    Ayla passes through Ashford.
                    Ayla passes through Pinewood.
                    Ayla reaches Mirewick. The road ends here.
                    ```
                    """,
                ExpectedOutput = "Ayla passes through Ashford.\nAyla passes through Pinewood.\nAyla reaches Mirewick. The road ends here.",
                MustContain = ["public string NextScene = \"\";", ".NextScene = \"Pinewood\";", ".NextScene = \"Mirewick\";", "SceneManager.LoadScene(NextScene);"],
                MustNotContain = ["through Ashford", "through Pinewood", "reaches Mirewick"],
                Hint = "One script set up three ways, as one script can be in many scenes with different values in each Inspector. In Start: `if (NextScene == \"\")` logs the end and returns; otherwise log and load.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.AddScene("Mirewick", BuildMirewick);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        Waymark waymark = new GameObject("Ayla").AddComponent<Waymark>();
                        waymark.NextScene = "Pinewood";
                    }

                    void BuildPinewood()
                    {
                        Waymark waymark = new GameObject("Ayla").AddComponent<Waymark>();
                        waymark.NextScene = "Mirewick";
                    }

                    void BuildMirewick()
                    {
                        new GameObject("Ayla").AddComponent<Waymark>();
                    }

                    public class Waymark : MonoBehaviour
                    {
                        public string NextScene = "";

                        void Start()
                        {
                            if (NextScene == "")
                            {
                                Debug.Log($"{name} reaches {gameObject.scene.name}. The road ends here.");
                                return;
                            }

                            Debug.Log($"{name} passes through {gameObject.scene.name}.");
                            SceneManager.LoadScene(NextScene);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Who hears what",
                Prompt = """
                    Write a program with a `Listener` script that subscribes to SceneManager.sceneLoaded in OnEnable, unsubscribes in OnDisable, and logs `{name} hears that {scene.name} has loaded.` in its handler. `Ashford` holds, in this order, a game object called `Old Mill Guard` with a Listener, and `Ayla` with a `Traveller` script, whose Start logs `Ayla walks to Pinewood.` and loads `Pinewood`. Pinewood holds a `Forest Warden` with a Listener. Load Ashford before the game plays.

                    The guard hears its own scene load, but not Pinewood's, as it unsubscribes when Ashford closes:

                    ```text
                    Old Mill Guard hears that Ashford has loaded.
                    Ayla walks to Pinewood.
                    Forest Warden hears that Pinewood has loaded.
                    ```
                    """,
                ExpectedOutput = "Old Mill Guard hears that Ashford has loaded.\nAyla walks to Pinewood.\nForest Warden hears that Pinewood has loaded.",
                MustContain = ["SceneManager.sceneLoaded += OnSceneLoaded;", "SceneManager.sceneLoaded -= OnSceneLoaded;", "{name} hears that {scene.name} has loaded."],
                MustNotContain = ["Guard hears", "Warden hears"],
                Hint = "The first line comes from loading Ashford before the game plays: the guard's OnEnable runs as Ashford is built, then sceneLoaded is raised.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Old Mill Guard").AddComponent<Listener>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Forest Warden").AddComponent<Listener>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} walks to Pinewood.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Listener : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"{name} hears that {scene.name} has loaded.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The timed road",
                Prompt = """
                    Write a program with three scenes, `Ashford`, `Pinewood` and `Mirewick`, each holding a game object called `Ayla` with a `Wayfarer` script. Wayfarer has a public string `NextScene`, starting empty, a public float `Delay`, starting at 0.45, and a private float `_leaveAt`. Ashford's method sets NextScene to Pinewood, and Pinewood's to Mirewick.

                    Start logs the time and the scene, and where the road leads. If NextScene is empty, it logs that the road ends instead, and sets `enabled = false` so Update never runs. Otherwise it sets `_leaveAt` to Time.time plus Delay, and Update logs the time and loads NextScene once Time.time reaches it, setting `enabled = false` first. Every time is logged with `{Time.time:F2}`. Load Ashford before the game plays:

                    ```text
                    0.00s: Ashford. The road leads on to Pinewood.
                    0.47s: leaving Ashford.
                    0.50s: Pinewood. The road leads on to Mirewick.
                    0.97s: leaving Pinewood.
                    1.00s: Mirewick. The road ends here.
                    ```
                    """,
                ExpectedOutput = "0.00s: Ashford. The road leads on to Pinewood.\n0.47s: leaving Ashford.\n0.50s: Pinewood. The road leads on to Mirewick.\n0.97s: leaving Pinewood.\n1.00s: Mirewick. The road ends here.",
                MustContain = ["public string NextScene = \"\";", "public float Delay = 0.45f;", "private float _leaveAt;", "{Time.time:F2}", "Time.time >= _leaveAt", "enabled = false;", "SceneManager.LoadScene(NextScene);"],
                MustNotContain = ["0.47s", "0.97s", "1.00s"],
                Hint = "Each scene's Ayla starts her timer in her own Start, from the time her scene began, so the waits add up: 0.45 seconds rounds up to the next frame each time.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.AddScene("Mirewick", BuildMirewick);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        Wayfarer ayla = new GameObject("Ayla").AddComponent<Wayfarer>();
                        ayla.NextScene = "Pinewood";
                    }

                    void BuildPinewood()
                    {
                        Wayfarer ayla = new GameObject("Ayla").AddComponent<Wayfarer>();
                        ayla.NextScene = "Mirewick";
                    }

                    void BuildMirewick()
                    {
                        new GameObject("Ayla").AddComponent<Wayfarer>();
                    }

                    public class Wayfarer : MonoBehaviour
                    {
                        public string NextScene = "";
                        public float Delay = 0.45f;

                        private float _leaveAt;

                        void Start()
                        {
                            string here = gameObject.scene.name;
                            if (NextScene == "")
                            {
                                Debug.Log($"{Time.time:F2}s: {here}. The road ends here.");
                                enabled = false;
                                return;
                            }

                            _leaveAt = Time.time + Delay;
                            Debug.Log($"{Time.time:F2}s: {here}. The road leads on to {NextScene}.");
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                Debug.Log($"{Time.time:F2}s: leaving {gameObject.scene.name}.");
                                enabled = false;
                                SceneManager.LoadScene(NextScene);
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
                Id = "5.6.5.pc1",
                Title = "Walk from Woods to Hamlet",
                Steps = """
                    1. Open Practice, and open Woods. Woods and Hamlet are on the scene list from lesson 5.6.4.
                    2. Make a MonoBehaviour Script called Wayfarer, with the code below. It needs `using UnityEngine.SceneManagement;` for SceneManager.
                    3. Choose GameObject > Create Empty, name it Wayfarer, and add the Wayfarer script. Its Inspector shows Next Scene, holding Hamlet, and Delay, holding 1.25. Save the scene.
                    4. Press Play, and watch the Hierarchy's top line. Read the Console window, then stop.

                    ```
                    using UnityEngine;
                    using UnityEngine.SceneManagement;

                    public class Wayfarer : MonoBehaviour
                    {
                        [SerializeField] private string _nextScene = "Hamlet";
                        [SerializeField] private float _delay = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            _leaveAt = Time.time + _delay;
                            Debug.Log($"{Time.time:F2}s: resting in {gameObject.scene.name}.");
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                Debug.Log($"{Time.time:F2}s: setting off for {_nextScene}.");
                                enabled = false;
                                SceneManager.LoadScene(_nextScene);
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Hierarchy shows Woods, with its wolves, then after about a second and a quarter it shows Hamlet, with the Old Well. In the Console window: a `resting in Woods.` line, then a `setting off for Hamlet.` line about 1.25 seconds later, then `The Old Well stands in Hamlet.` The times won't be the phone's exact ones: the Editor's frames aren't all the same length. When you stop, the Editor goes back to Woods.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'SceneManager' could not be found`, or 'SceneManagement' isn't found: the second using line is missing or misspelt.
                    - A red error says Hamlet couldn't be loaded: it isn't on the scene list, or its name differs. Check File > Build Profiles, and the Next Scene box.
                    - Nothing happens after the resting line: the script's Update isn't running. Check its tick box in the Inspector is on.
                    """,
            },
            new PcTask
            {
                Id = "5.6.5.pc2",
                Title = "Hear the scene load",
                Steps = """
                    1. Make a MonoBehaviour Script called SceneHerald, with the code below.
                    2. Open Hamlet. Choose GameObject > Create Empty, name it Herald, add SceneHerald to it, and save the scene.
                    3. Open Woods again, press Play, wait for Hamlet, read the Console window, and stop.

                    ```
                    using UnityEngine;
                    using UnityEngine.SceneManagement;

                    public class SceneHerald : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Herald: {scene.name} has loaded ({mode}).");
                        }
                    }
                    ```
                    """,
                Expected = """
                    After `setting off for Hamlet.`, the Console window shows `Herald: Hamlet has loaded (Single).` and then `The Old Well stands in Hamlet.`: sceneLoaded comes after OnEnable and before Start, so the herald's line is first.
                    """,
                Troubleshooting = """
                    - No herald line: the Herald game object was made in Woods, not Hamlet, or Hamlet wasn't saved. Open Hamlet, check it's there, and save.
                    - `The type or namespace name 'Scene' could not be found`: the using for UnityEngine.SceneManagement is missing.
                    - You played with Hamlet open: then the herald hears Hamlet load as Play starts, with no Woods first. Open Woods and play again.
                    """,
            },
            new PcTask
            {
                Id = "5.6.5.pc3",
                Title = "A scene left out of the build",
                Steps = """
                    1. Choose File > Build Profiles, open the Scene List as in lesson 5.6.4, and clear the tick beside Hamlet. Close the window.
                    2. With Woods open, press Play, wait a couple of seconds, read the Console window, and stop.
                    3. Open the Scene List again, and tick Hamlet.
                    """,
                Expected = """
                    After the `setting off for Hamlet.` line, the Console window shows a red error saying Hamlet couldn't be loaded, as it hasn't been added to the build. The Hierarchy stays on Woods. Once Hamlet is ticked again, the walk works as before.
                    """,
                Troubleshooting = """
                    - Hamlet loaded anyway: the tick you cleared belongs to another profile's list. Check the Scene List you clear is the one Unity uses, as in lesson 5.6.4's task.
                    - You can't find the tick boxes: each scene's line in the Scene List starts with one.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.6.5.d1",
                Prompt = """
                    The guard stays behind in Ashford, so it shouldn't hear Pinewood load. But this logs `Old Mill Guard hears that Pinewood has loaded.` as well. In Unity it would be worse: reading the destroyed guard's name would throw a MissingReferenceException. Fix the Listener so it logs:

                    ```text
                    Old Mill Guard hears that Ashford has loaded.
                    Ayla walks to Pinewood.
                    Forest Warden hears that Pinewood has loaded.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Old Mill Guard").AddComponent<Listener>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Forest Warden").AddComponent<Listener>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} walks to Pinewood.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Listener : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"{name} hears that {scene.name} has loaded.");
                        }
                    }
                    """,
                ExpectedOutput = "Old Mill Guard hears that Ashford has loaded.\nAyla walks to Pinewood.\nForest Warden hears that Pinewood has loaded.",
                Hint = "sceneLoaded is static, so it outlives the guard. What should every subscribe in OnEnable have, in OnDisable?",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Old Mill Guard").AddComponent<Listener>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Forest Warden").AddComponent<Listener>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} walks to Pinewood.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Listener : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"{name} hears that {scene.name} has loaded.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.6.5.d2",
                Prompt = """
                    Ayla sets off, but never arrives. Instead this logs `Scene 'Pinewod' couldn't be loaded because it hasn't been added. Add it with SceneManager.AddScene first.`, and the game ends in Ashford. Fix it so it logs:

                    ```text
                    Ayla sets off from Ashford.
                    The Woodcutter waves from Pinewood.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Woodcutter").AddComponent<Greeter>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} sets off from {gameObject.scene.name}.");
                            SceneManager.LoadScene("Pinewod");
                        }
                    }

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} waves from {gameObject.scene.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla sets off from Ashford.\nThe Woodcutter waves from Pinewood.",
                Hint = "Compare the name LoadScene asks for with the name the scene was added under, letter by letter.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Woodcutter").AddComponent<Greeter>();
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} sets off from {gameObject.scene.name}.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Greeter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} waves from {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A script calls SceneManager.LoadScene(\"Pinewood\") in the middle of its Start. What happens to the rest of that Start?",
                null,
                ["It runs: the scene changes when the frame is over", "It's skipped: the scene changes at once", "It runs in the new scene", "It throws an exception"],
                0,
                "LoadScene doesn't change scenes at once. Unity's documentation says the scene loads in the next frame, so the rest of this frame runs first."),
            new QuizQuestion(
                "What happens to the old scene's game objects when a scene loads?",
                null,
                ["They're destroyed, so their scripts' OnDisable and OnDestroy run", "They move into the new scene", "They're hidden until you come back", "Nothing: both scenes stay open"],
                0,
                "Loading a scene the usual way closes every open scene, destroying its game objects. Lesson 5.6.6 shows how to keep one."),
            new QuizQuestion(
                "In a scene that's loading, in what order do these come?",
                null,
                ["Awake, OnEnable, sceneLoaded, Start", "sceneLoaded, Awake, OnEnable, Start", "Awake, Start, sceneLoaded, OnEnable", "Start, sceneLoaded, Awake, OnEnable"],
                0,
                "Unity's documentation for sceneLoaded gives this order: the event comes after OnEnable and before Start."),
            new QuizQuestion(
                "Why unsubscribe from sceneLoaded in OnDisable?",
                null,
                ["It's a static event that outlives every scene, so it would go on calling a destroyed script's method", "Because Unity unsubscribes everyone at each load", "So the next scene loads faster", "Because OnDestroy can't use -="],
                0,
                "A static event keeps every method subscribed to it, whatever happens to the object, until it's taken off with -=."),
            new QuizQuestion(
                "What does LoadSceneMode.Additive do?",
                null,
                ["Opens the new scene beside the scenes already open, rather than closing them", "Loads the scene twice", "Adds the scene to the scene list", "Loads it a little each frame"],
                0,
                "Single, what you get unless you say otherwise, closes the others. Emberfall loads one place at a time, so it uses Single."),
        ],
        RecapCards =
        [
            new RecapCard("5.6.5.c1", "How does a script load another scene?", "SceneManager.LoadScene(\"Pinewood\"), with the name of a scene on the scene list, and using UnityEngine.SceneManagement (Sharpen.Engine.SceneManagement on your phone)."),
            new RecapCard("5.6.5.c2", "What happens, in order, when a scene loads?", "The rest of the frame runs. Every open scene closes, destroying its game objects (OnDisable, OnDestroy). The new scene's scripts get Awake and OnEnable, then sceneLoaded is raised, then Start."),
            new RecapCard("5.6.5.c3", "How do you hear a scene load?", "Subscribe a method taking (Scene scene, LoadSceneMode mode) to SceneManager.sceneLoaded in OnEnable, and unsubscribe it in OnDisable."),
            new RecapCard("5.6.5.c4", "Can you keep using a game object from the old scene?", "No. It's destroyed when its scene closes, so a field holding it holds Unity's fake null."),
        ],
    };

    private static LessonContent ObjectsThatOutliveAScene() => new()
    {
        LessonId = "5.6.6",
        Concept = """
            When Ashford closes, everything in it goes: that's what lesson 5.6.5 showed. But some things must travel with the player: her purse, her quest log, the music that plays wherever she is. Unity lets a game object stay behind when its scene closes.

            `DontDestroyOnLoad(gameObject)` tells Unity to keep a game object when a new scene loads. A game object kept this way is a **persistent object**: one kept when a new scene loads, with DontDestroyOnLoad, such as one holding the player's progress.

            **Why you'd want it.** Ayla's gold has to be the same in the Pinewood as it was in Ashford. A persistent purse holds it, whatever scene she's in.

            Think of a traveller's satchel. She sleeps in a different room at every inn, but the satchel comes along each morning, with everything in it.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using Sharpen.Engine.SceneManagement;

            SceneManager.AddScene("Ashford", BuildAshford);
            SceneManager.AddScene("Pinewood", BuildPinewood);
            SceneManager.LoadScene("Ashford");
            Application.Run();

            void BuildAshford()
            {
                new GameObject("Purse").AddComponent<Purse>();
                new GameObject("Ayla").AddComponent<Traveller>();
            }

            void BuildPinewood()
            {
                new GameObject("Woodcutter").AddComponent<Woodcutter>();
            }

            public class Purse : MonoBehaviour
            {
                public static Purse? Instance { get; private set; }

                [SerializeField] private int _gold = 12;

                public int Gold => _gold;

                void Awake()
                {
                    Instance = this;
                    DontDestroyOnLoad(gameObject);
                }

                public void Spend(int amount)
                {
                    _gold -= amount;
                }
            }

            public class Traveller : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log($"{name} sets off from {gameObject.scene.name}.");
                    SceneManager.LoadScene("Pinewood");
                }
            }

            public class Woodcutter : MonoBehaviour
            {
                void Start()
                {
                    Purse? purse = Purse.Instance;
                    if (purse == null)
                    {
                        Debug.LogError("There's no purse. Start the game in Ashford.");
                        return;
                    }

                    purse.Spend(2);
                    Debug.Log($"The {name} sells Ayla a walking stick. Gold left: {purse.Gold}");
                    Debug.Log($"The purse is in the {purse.gameObject.scene.name} scene.");
                }
            }
            ```

            ```text
            Ayla sets off from Ashford.
            The Woodcutter sells Ayla a walking stick. Gold left: 10
            The purse is in the DontDestroyOnLoad scene.
            ```

            **Piece by piece:**

            - `DontDestroyOnLoad(gameObject);` in Awake keeps the purse's game object when Ashford closes. Inside a script you write it on its own; anywhere else it's `Object.DontDestroyOnLoad(...)`. Given a component, it keeps the component's game object.
            - Unity moves the game object into a scene of its own, called DontDestroyOnLoad, which no load closes. That's what `gameObject.scene.name` now says. In Unity, while the game plays, the Hierarchy shows a DontDestroyOnLoad heading with the purse under it. On your phone, the purse stays in the Hierarchy view's list as the scenes change.
            - `public static Purse? Instance { get; private set; }` is how the woodcutter finds the purse. The Inspector can't link a game object in one scene to a field in another, so a persistent object is usually reached as a **singleton** (lesson 2.6.5): a static property that Awake sets to this.
            - The woodcutter copies Instance into a variable and checks it for null first: if the game started somewhere else, there's no purse.
            - The gold is a private serialized field with a read-only property and a method that changes it, so the Inspector can set it, but no other script can set it by accident (lesson 5.5.2).

            **Only a root.** Unity's documentation says DontDestroyOnLoad only works for root game objects, those with no parent, or components on them. Its children come along with it. On a child it keeps nothing, and logs a warning.

            **The second purse.** If the scene that makes the purse loads again, as when Ayla comes home, its Awake runs again, on a new purse. Without care, she'd have two. So a persistent object's Awake usually checks first:

            ```
            void Awake()
            {
                if (Instance != null)
                {
                    Destroy(gameObject);
                    return;
                }

                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            ```

            The first purse stays; any later one destroys itself before it's kept. Lesson 5.6.7 shows a way to make it only once, so there's never a second.

            **The rules:**

            1. `DontDestroyOnLoad(gameObject)` keeps a game object when scenes load. It's then a persistent object, in the DontDestroyOnLoad scene.
            2. Only a root game object can be kept, and its children come with it.
            3. Other scenes reach it through a static Instance property, set in Awake.
            4. If Instance is already set, a new one destroys itself.
            5. It stays until it's destroyed with Destroy, or the game ends.

            **Common mistakes:**

            - Calling it on a child. On your phone the warning reads `DontDestroyOnLoad only works for root game objects, and components on them.`; Unity warns too, and the child is destroyed with its scene.
            - Leaving out static: `public Purse? Instance` makes `Purse.Instance` **CS0120**, An object reference is required for the non-static field, method, or property 'Purse.Instance'.
            - No check in Awake: a new purse every time its scene loads again.
            - A persistent object holding references to the old scene's game objects. They're destroyed when it closes.
            """,
        UnderTheHood = """
            **A scene that never closes.** Unity keeps persistent objects in their own scene, loaded for as long as the game runs. A Single load closes every other scene (lesson 5.6.5), but never that one.

            **Statics outlive scenes too.** A static property belongs to the class, not to any game object (lesson 2.6.1), so Instance keeps its value through every load. If the purse is ever destroyed, Instance holds a fake null, which `== null` sees (lesson 5.4.9), so the check in Awake lets a new purse take over.

            **In the Editor.** When you stop playing, persistent objects go, like everything else made while playing.

            **On your phone.** DontDestroyOnLoad moves the game object and everything under it into a scene called DontDestroyOnLoad, which LoadScene never closes. A Destroy called inside Awake while the game plays waits for the end of a frame, as every Destroy does (lesson 5.3.8), so the second purse lingers for a moment; nothing reaches it, as Instance still points at the first.
            """,
        Examples =
        [
            new WorkedExample(
                "A purse that travels",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.AddScene("Pinewood", BuildPinewood);
                SceneManager.LoadScene("Ashford");
                Application.Run();

                void BuildAshford()
                {
                    new GameObject("Purse").AddComponent<Purse>();
                    new GameObject("Ayla").AddComponent<Traveller>();
                }

                void BuildPinewood()
                {
                    new GameObject("Woodcutter").AddComponent<Woodcutter>();
                }

                public class Purse : MonoBehaviour
                {
                    public static Purse? Instance { get; private set; }

                    [SerializeField] private int _gold = 12;

                    public int Gold => _gold;

                    void Awake()
                    {
                        Instance = this;
                        DontDestroyOnLoad(gameObject);
                    }

                    public void Spend(int amount)
                    {
                        _gold -= amount;
                    }
                }

                public class Traveller : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name} sets off from {gameObject.scene.name}.");
                        SceneManager.LoadScene("Pinewood");
                    }
                }

                public class Woodcutter : MonoBehaviour
                {
                    void Start()
                    {
                        Purse? purse = Purse.Instance;
                        if (purse == null)
                        {
                            Debug.LogError("There's no purse. Start the game in Ashford.");
                            return;
                        }

                        purse.Spend(2);
                        Debug.Log($"The {name} sells Ayla a walking stick. Gold left: {purse.Gold}");
                        Debug.Log($"The purse is in the {purse.gameObject.scene.name} scene.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla sets off from Ashford.
                The Woodcutter sells Ayla a walking stick. Gold left: 10
                The purse is in the DontDestroyOnLoad scene.
                ```

                Ashford closes, and Ayla goes with it, but the purse has left Ashford for the DontDestroyOnLoad scene, so it's still there when the woodcutter looks for it through Purse.Instance.

                **Try this:** take out the DontDestroyOnLoad line. The purse is destroyed with Ashford, Instance holds a fake null, and the woodcutter logs the red error.
                """),
            new WorkedExample(
                "Home again, and a second purse",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.AddScene("Pinewood", BuildPinewood);
                SceneManager.LoadScene("Ashford");
                Application.Run();

                void BuildAshford()
                {
                    new GameObject("Purse").AddComponent<Purse>();
                    new GameObject("Ayla").AddComponent<Traveller>();
                }

                void BuildPinewood()
                {
                    new GameObject("Woodcutter").AddComponent<Woodcutter>();
                }

                public class Purse : MonoBehaviour
                {
                    public static Purse? Instance { get; private set; }

                    [SerializeField] private int _gold = 12;

                    public int Gold => _gold;

                    void Awake()
                    {
                        Debug.Log($"A purse appears in {gameObject.scene.name}.");
                        if (Instance == null)
                        {
                            Instance = this;
                        }

                        DontDestroyOnLoad(gameObject);
                    }

                    public void Spend(int amount)
                    {
                        _gold -= amount;
                    }
                }

                public class Traveller : MonoBehaviour
                {
                    private const int TripCost = 10;

                    void Start()
                    {
                        Purse? purse = Purse.Instance;
                        if (purse == null)
                        {
                            Debug.LogError("There's no purse. Start the game in Ashford.");
                            return;
                        }

                        if (purse.Gold < TripCost)
                        {
                            Debug.Log($"{name} stays home with {purse.Gold} gold.");
                            return;
                        }

                        Debug.Log($"{name} sets off with {purse.Gold} gold.");
                        SceneManager.LoadScene("Pinewood");
                    }
                }

                public class Woodcutter : MonoBehaviour
                {
                    private const int StickPrice = 5;

                    void Start()
                    {
                        Purse? purse = Purse.Instance;
                        if (purse == null)
                        {
                            Debug.LogError("There's no purse. Start the game in Ashford.");
                            return;
                        }

                        purse.Spend(StickPrice);
                        Debug.Log($"The {name} takes {StickPrice} gold for a walking stick. Ayla heads home.");
                        SceneManager.LoadScene("Ashford");
                    }
                }
                """,
                """
                This prints:

                ```text
                A purse appears in Ashford.
                Ayla sets off with 12 gold.
                The Woodcutter takes 5 gold for a walking stick. Ayla heads home.
                A purse appears in Ashford.
                Ayla stays home with 7 gold.
                ```

                Ayla walks to the Pinewood and back. Coming home loads Ashford again, and Ashford makes a purse, so now there are two, both kept, the new one with a fresh 12 gold. This Awake only sets Instance when it's empty, so the gold Ayla sees is right, but every trip home would leave one more forgotten purse in the DontDestroyOnLoad scene.

                **Try this:** make Awake set `Instance = this;` every time. Now the new purse takes over, Ayla has 12 gold again, and she sets off again, and again: the gold she spent keeps coming back, and the game never ends. Stop it with the Stop button.
                """),
            new WorkedExample(
                "One purse, however often she comes home",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.AddScene("Pinewood", BuildPinewood);
                SceneManager.LoadScene("Ashford");
                Application.Run();

                void BuildAshford()
                {
                    new GameObject("Purse").AddComponent<Purse>();
                    new GameObject("Ayla").AddComponent<Traveller>();
                }

                void BuildPinewood()
                {
                    new GameObject("Woodcutter").AddComponent<Woodcutter>();
                }

                public class Purse : MonoBehaviour
                {
                    public static Purse? Instance { get; private set; }

                    [SerializeField] private int _gold = 12;

                    public int Gold => _gold;

                    void Awake()
                    {
                        if (Instance != null)
                        {
                            Debug.Log("A second purse appears: it's destroyed.");
                            Destroy(gameObject);
                            return;
                        }

                        Instance = this;
                        DontDestroyOnLoad(gameObject);
                    }

                    public void Spend(int amount)
                    {
                        _gold -= amount;
                    }
                }

                public class Traveller : MonoBehaviour
                {
                    private const int TripCost = 10;

                    void Start()
                    {
                        Purse? purse = Purse.Instance;
                        if (purse == null)
                        {
                            Debug.LogError("There's no purse. Start the game in Ashford.");
                            return;
                        }

                        if (purse.Gold < TripCost)
                        {
                            Debug.Log($"{name} stays home with {purse.Gold} gold.");
                            return;
                        }

                        Debug.Log($"{name} sets off with {purse.Gold} gold.");
                        SceneManager.LoadScene("Pinewood");
                    }
                }

                public class Woodcutter : MonoBehaviour
                {
                    private const int StickPrice = 5;

                    void Start()
                    {
                        Purse? purse = Purse.Instance;
                        if (purse == null)
                        {
                            Debug.LogError("There's no purse. Start the game in Ashford.");
                            return;
                        }

                        purse.Spend(StickPrice);
                        Debug.Log($"The {name} takes {StickPrice} gold for a walking stick. Ayla heads home.");
                        SceneManager.LoadScene("Ashford");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla sets off with 12 gold.
                The Woodcutter takes 5 gold for a walking stick. Ayla heads home.
                A second purse appears: it's destroyed.
                Ayla stays home with 7 gold.
                ```

                The same journey, with the check in Awake. The first purse finds Instance empty, so it becomes the one and is kept. When Ayla comes home, Ashford's new purse finds Instance already set, says so, and destroys itself. There's only ever one purse.

                **Try this:** give the Woodcutter a StickPrice of 1. Ayla has 11 gold when she gets home, so she sets off again; the second time, the woodcutter leaves her 10, and she goes round once more before she stays home with 9. Each homecoming destroys one more new purse.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Ashford", BuildAshford);
                SceneManager.AddScene("Pinewood", BuildPinewood);
                SceneManager.LoadScene("Ashford");
                Application.Run();

                void BuildAshford()
                {
                    new GameObject("Purse").AddComponent<Purse>();
                    new GameObject("Ayla").AddComponent<Traveller>();
                }

                void BuildPinewood()
                {
                    new GameObject("Woodcutter").AddComponent<Woodcutter>();
                }

                public class Purse : MonoBehaviour
                {
                    public static Purse? Instance { get; private set; }

                    void Awake()
                    {
                        Instance = this;
                    }
                }

                public class Traveller : MonoBehaviour
                {
                    void Start()
                    {
                        SceneManager.LoadScene("Pinewood");
                    }
                }

                public class Woodcutter : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log(Purse.Instance == null ? "No purse." : "A purse.");
                    }
                }
                """,
                "What does this print?",
                ["No purse.", "A purse.", "Nothing", "An error, because Instance is static"],
                0,
                "Nothing kept the purse, so it was destroyed with Ashford. Instance still holds it, but a destroyed object == null, Unity's fake null."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject pack = new GameObject("Pack");
                GameObject rope = new GameObject("Rope");
                rope.transform.SetParent(pack.transform);
                Object.DontDestroyOnLoad(pack);
                Debug.Log(rope.scene.name);
                """,
                "What does this print?",
                ["DontDestroyOnLoad", "Rope", "Pack", "A warning, because the rope is a child"],
                0,
                "The pack is a root game object, so it can be kept, and its children come with it: the rope is in the DontDestroyOnLoad scene too."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Inn", BuildInn);
                SceneManager.LoadScene("Inn");
                Application.Run();

                void BuildInn()
                {
                    new GameObject("Lute").AddComponent<Music>();
                    new GameObject("Drum").AddComponent<Music>();
                }

                public class Music : MonoBehaviour
                {
                    public static Music? Instance { get; private set; }

                    void Awake()
                    {
                        if (Instance != null)
                        {
                            Debug.Log($"{name} goes quiet.");
                            Destroy(gameObject);
                            return;
                        }

                        Instance = this;
                        DontDestroyOnLoad(gameObject);
                        Debug.Log($"{name} plays on.");
                    }
                }
                """,
                "What does this print?",
                ["Lute plays on., then Drum goes quiet.", "Drum plays on., then Lute goes quiet.", "Lute plays on., then Drum plays on.", "Lute goes quiet., then Drum goes quiet."],
                0,
                "The lute's Awake runs first and finds Instance empty, so it stays. The drum's finds the lute there, and destroys itself."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.6.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Don't leave the lantern",
                Prompt = """
                    Ayla lights her lantern in Ashford, but in the Pinewood it's gone: it was destroyed with Ashford. Add one line to the Lantern's Awake so it's kept:

                    ```text
                    Ayla lights her lantern in Ashford.
                    The lantern still burns in Pinewood: 3 hours of oil.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Lantern").AddComponent<Lantern>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Ayla").AddComponent<NightWalker>();
                    }

                    public class Lantern : MonoBehaviour
                    {
                        public static Lantern? Instance { get; private set; }

                        [SerializeField] private int _oil = 3;

                        public int Oil => _oil;

                        void Awake()
                        {
                            Instance = this;
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} lights her lantern in {gameObject.scene.name}.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class NightWalker : MonoBehaviour
                    {
                        void Start()
                        {
                            Lantern? lantern = Lantern.Instance;
                            if (lantern == null)
                            {
                                Debug.LogError("The lantern was left behind.");
                                return;
                            }

                            Debug.Log($"The lantern still burns in {gameObject.scene.name}: {lantern.Oil} hours of oil.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla lights her lantern in Ashford.\nThe lantern still burns in Pinewood: 3 hours of oil.",
                MustContain = ["DontDestroyOnLoad(gameObject);"],
                Hint = "Inside a script, `DontDestroyOnLoad(gameObject);` needs nothing in front of it. It goes in Awake, after Instance is set.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Lantern").AddComponent<Lantern>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Ayla").AddComponent<NightWalker>();
                    }

                    public class Lantern : MonoBehaviour
                    {
                        public static Lantern? Instance { get; private set; }

                        [SerializeField] private int _oil = 3;

                        public int Oil => _oil;

                        void Awake()
                        {
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} lights her lantern in {gameObject.scene.name}.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class NightWalker : MonoBehaviour
                    {
                        void Start()
                        {
                            Lantern? lantern = Lantern.Instance;
                            if (lantern == null)
                            {
                                Debug.LogError("The lantern was left behind.");
                                return;
                            }

                            Debug.Log($"The lantern still burns in {gameObject.scene.name}: {lantern.Oil} hours of oil.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A loaf in the Pinewood",
                Prompt = """
                    Write a program with two scenes. `Ashford` holds a game object called `Purse` with a `Purse` script, and one called `Ayla` with a `Traveller` script. Pinewood holds a `Baker` with a `Baker` script.

                    Purse has a static `Instance` property with a private set, a private serialized `_gold` starting at 10, a read-only `Gold` property and a `Spend(int amount)` method. Its Awake sets Instance and keeps the purse with DontDestroyOnLoad. Traveller's Start logs the gold she leaves with and loads Pinewood. Baker's Start logs an error and returns if there's no purse; otherwise it spends 3 and logs:

                    ```text
                    Ayla sets off from Ashford with 10 gold.
                    The Baker sells Ayla a loaf for 3 gold. Gold left: 7
                    ```
                    """,
                ExpectedOutput = "Ayla sets off from Ashford with 10 gold.\nThe Baker sells Ayla a loaf for 3 gold. Gold left: 7",
                MustContain = ["public static Purse? Instance { get; private set; }", "[SerializeField] private int _gold = 10;", "public int Gold => _gold;", "public void Spend(int amount)", "DontDestroyOnLoad(gameObject);", "Purse.Instance"],
                MustNotContain = ["10 gold", "Gold left: 7"],
                Hint = "Both scripts that use the purse copy `Purse.Instance` into a variable and check it isn't null. The Baker can keep the price in a constant.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Purse").AddComponent<Purse>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Baker").AddComponent<Baker>();
                    }

                    public class Purse : MonoBehaviour
                    {
                        public static Purse? Instance { get; private set; }

                        [SerializeField] private int _gold = 10;

                        public int Gold => _gold;

                        void Awake()
                        {
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        public void Spend(int amount)
                        {
                            _gold -= amount;
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Purse? purse = Purse.Instance;
                            if (purse == null)
                            {
                                Debug.LogError("There's no purse.");
                                return;
                            }

                            Debug.Log($"{name} sets off from {gameObject.scene.name} with {purse.Gold} gold.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Baker : MonoBehaviour
                    {
                        private const int LoafPrice = 3;

                        void Start()
                        {
                            Purse? purse = Purse.Instance;
                            if (purse == null)
                            {
                                Debug.LogError("There's no purse. Start the game in Ashford.");
                                return;
                            }

                            purse.Spend(LoafPrice);
                            Debug.Log($"The {name} sells Ayla a loaf for {LoafPrice} gold. Gold left: {purse.Gold}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Where the music plays",
                Prompt = """
                    Write a program with two scenes. `Ashford` holds a game object called `Music Box` with a `MusicBox` script, and `Ayla` with a `Traveller` script whose Start only loads `Pinewood`. Pinewood holds a `Bard` with a `Bard` script.

                    MusicBox has a static `Instance` property with a private set. Its Awake logs the scene it starts in, sets Instance, keeps itself with DontDestroyOnLoad, and logs its scene again. Bard's Start logs an error and returns if there's no music box; otherwise it logs its own scene and the music box's:

                    ```text
                    The Music Box starts in Ashford.
                    Now it's in DontDestroyOnLoad.
                    The Bard plays in Pinewood. The music box is in DontDestroyOnLoad.
                    ```
                    """,
                ExpectedOutput = "The Music Box starts in Ashford.\nNow it's in DontDestroyOnLoad.\nThe Bard plays in Pinewood. The music box is in DontDestroyOnLoad.",
                MustContain = ["public static MusicBox? Instance { get; private set; }", "DontDestroyOnLoad(gameObject);", "gameObject.scene.name", "MusicBox.Instance"],
                MustNotContain = ["in DontDestroyOnLoad.", "starts in Ashford"],
                Hint = "Every scene name comes from `.scene.name`: the music box's own in Awake, before and after DontDestroyOnLoad; the bard's and the music box's in Start.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Music Box").AddComponent<MusicBox>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Bard").AddComponent<Bard>();
                    }

                    public class MusicBox : MonoBehaviour
                    {
                        public static MusicBox? Instance { get; private set; }

                        void Awake()
                        {
                            Debug.Log($"The {name} starts in {gameObject.scene.name}.");
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                            Debug.Log($"Now it's in {gameObject.scene.name}.");
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Bard : MonoBehaviour
                    {
                        void Start()
                        {
                            MusicBox? musicBox = MusicBox.Instance;
                            if (musicBox == null)
                            {
                                Debug.LogError("There's no music box. Start the game in Ashford.");
                                return;
                            }

                            Debug.Log($"The {name} plays in {gameObject.scene.name}. The music box is in {musicBox.gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.6.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the quest log",
                Prompt = """
                    Without looking back, write a program with two scenes. `Ashford` holds a game object called `Quest Log` with a `QuestLog` script, and an `Elder` with an `Elder` script. Pinewood holds a `Hunter` with a `Hunter` script.

                    QuestLog is a persistent object reached through a static `Instance`, with a private serialized `List<string>` `_quests`, starting empty, a method `Add(string quest)`, and a read-only property `Quests` giving the list as an IReadOnlyList (lesson 3.4.3). The Elder's Start adds `Find the lost lamb`, logs it and loads Pinewood. The Hunter's Start adds `Bring back three pelts`, logs it, and logs every quest:

                    ```text
                    The Elder asks: Find the lost lamb.
                    The Hunter asks: Bring back three pelts.
                    Quests: Find the lost lamb, Bring back three pelts
                    ```
                    """,
                ExpectedOutput = "The Elder asks: Find the lost lamb.\nThe Hunter asks: Bring back three pelts.\nQuests: Find the lost lamb, Bring back three pelts",
                MustContain = ["public static QuestLog? Instance { get; private set; }", "[SerializeField] private List<string> _quests = [];", "public IReadOnlyList<string> Quests => _quests;", "public void Add(string quest)", "DontDestroyOnLoad(gameObject);", "QuestLog.Instance"],
                MustNotContain = ["Quests: Find"],
                Hint = "The Elder and the Hunter each copy QuestLog.Instance into a variable, check it, call Add, and log. The last line is `$\"Quests: {string.Join(\", \", log.Quests)}\"`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Quest Log").AddComponent<QuestLog>();
                        new GameObject("Elder").AddComponent<Elder>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Hunter").AddComponent<Hunter>();
                    }

                    public class QuestLog : MonoBehaviour
                    {
                        public static QuestLog? Instance { get; private set; }

                        [SerializeField] private List<string> _quests = [];

                        public IReadOnlyList<string> Quests => _quests;

                        void Awake()
                        {
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        public void Add(string quest)
                        {
                            _quests.Add(quest);
                        }
                    }

                    public class Elder : MonoBehaviour
                    {
                        void Start()
                        {
                            QuestLog? log = QuestLog.Instance;
                            if (log == null)
                            {
                                Debug.LogError("There's no quest log.");
                                return;
                            }

                            string quest = "Find the lost lamb";
                            log.Add(quest);
                            Debug.Log($"The {name} asks: {quest}.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        void Start()
                        {
                            QuestLog? log = QuestLog.Instance;
                            if (log == null)
                            {
                                Debug.LogError("There's no quest log. Start the game in Ashford.");
                                return;
                            }

                            string quest = "Bring back three pelts";
                            log.Add(quest);
                            Debug.Log($"The {name} asks: {quest}.");
                            Debug.Log($"Quests: {string.Join(", ", log.Quests)}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "In the satchel",
                Prompt = """
                    The Satchel is kept, but the Rope isn't: it's a game object of its own in Ashford, so it's destroyed with Ashford, and the climber finds the satchel empty. Make the Rope the satchel's child, with SetParent, in Ashford's method. Children come along with a persistent object, so then:

                    ```text
                    Ayla pulls a Rope from her satchel.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Cliffs", BuildCliffs);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        GameObject satchel = new GameObject("Satchel");
                        satchel.AddComponent<Satchel>();
                        new GameObject("Rope");
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildCliffs()
                    {
                        new GameObject("Ayla").AddComponent<Climber>();
                    }

                    public class Satchel : MonoBehaviour
                    {
                        public static Satchel? Instance { get; private set; }

                        void Awake()
                        {
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            SceneManager.LoadScene("Cliffs");
                        }
                    }

                    public class Climber : MonoBehaviour
                    {
                        void Start()
                        {
                            Satchel? satchel = Satchel.Instance;
                            if (satchel == null)
                            {
                                Debug.LogError("There's no satchel. Start the game in Ashford.");
                                return;
                            }

                            if (satchel.transform.childCount == 0)
                            {
                                Debug.Log("The satchel is empty.");
                                return;
                            }

                            foreach (Transform thing in satchel.transform)
                            {
                                Debug.Log($"{name} pulls a {thing.name} from her satchel.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Ayla pulls a Rope from her satchel.",
                MustContain = ["new GameObject(\"Rope\").transform.SetParent(satchel.transform);"],
                Hint = "Change the Rope's line to `new GameObject(\"Rope\").transform.SetParent(satchel.transform);`. Only the root needs DontDestroyOnLoad.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Cliffs", BuildCliffs);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        GameObject satchel = new GameObject("Satchel");
                        satchel.AddComponent<Satchel>();
                        new GameObject("Rope").transform.SetParent(satchel.transform);
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildCliffs()
                    {
                        new GameObject("Ayla").AddComponent<Climber>();
                    }

                    public class Satchel : MonoBehaviour
                    {
                        public static Satchel? Instance { get; private set; }

                        void Awake()
                        {
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            SceneManager.LoadScene("Cliffs");
                        }
                    }

                    public class Climber : MonoBehaviour
                    {
                        void Start()
                        {
                            Satchel? satchel = Satchel.Instance;
                            if (satchel == null)
                            {
                                Debug.LogError("There's no satchel. Start the game in Ashford.");
                                return;
                            }

                            if (satchel.transform.childCount == 0)
                            {
                                Debug.Log("The satchel is empty.");
                                return;
                            }

                            foreach (Transform thing in satchel.transform)
                            {
                                Debug.Log($"{name} pulls a {thing.name} from her satchel.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One journal",
                Prompt = """
                    Write a program with a `Journal` script: a persistent object reached through a static `Instance`, with a private serialized `_pages`, a read-only `Pages` property and a `Write()` method that adds a page. Its Awake checks first: if Instance is already set, it logs `A second journal appears: it's destroyed.`, destroys its game object and returns.

                    A `Scribe` script has a public string `NextScene`, starting empty, and a constant `MaxPages` of 3. Its Start writes a page and logs it; then, if the journal has MaxPages pages, it logs that the journal is full, and otherwise it loads NextScene.

                    `Ashford` holds a `Journal` game object with a Journal, then `Ayla` with a Scribe whose NextScene is Pinewood. Pinewood holds `Ayla` with a Scribe whose NextScene is Ashford. Load Ashford before the game plays:

                    ```text
                    Ayla writes page 1 in Ashford.
                    Ayla writes page 2 in Pinewood.
                    A second journal appears: it's destroyed.
                    Ayla writes page 3 in Ashford.
                    The journal is full. Ayla stays in Ashford.
                    ```
                    """,
                ExpectedOutput = "Ayla writes page 1 in Ashford.\nAyla writes page 2 in Pinewood.\nA second journal appears: it's destroyed.\nAyla writes page 3 in Ashford.\nThe journal is full. Ayla stays in Ashford.",
                MustContain = ["public static Journal? Instance { get; private set; }", "if (Instance != null)", "Destroy(gameObject);", "DontDestroyOnLoad(gameObject);", "private const int MaxPages = 3;", "SceneManager.LoadScene(NextScene);"],
                MustNotContain = ["page 1", "page 3"],
                Hint = "Awake: `if (Instance != null) { Debug.Log(...); Destroy(gameObject); return; }`, then set Instance and keep it. The Scribe logs `$\"{name} writes page {journal.Pages} in {gameObject.scene.name}.\"` after Write.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Journal").AddComponent<Journal>();
                        Scribe scribe = new GameObject("Ayla").AddComponent<Scribe>();
                        scribe.NextScene = "Pinewood";
                    }

                    void BuildPinewood()
                    {
                        Scribe scribe = new GameObject("Ayla").AddComponent<Scribe>();
                        scribe.NextScene = "Ashford";
                    }

                    public class Journal : MonoBehaviour
                    {
                        public static Journal? Instance { get; private set; }

                        [SerializeField] private int _pages;

                        public int Pages => _pages;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Debug.Log("A second journal appears: it's destroyed.");
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        public void Write()
                        {
                            _pages++;
                        }
                    }

                    public class Scribe : MonoBehaviour
                    {
                        private const int MaxPages = 3;

                        public string NextScene = "";

                        void Start()
                        {
                            Journal? journal = Journal.Instance;
                            if (journal == null)
                            {
                                Debug.LogError("There's no journal. Start the game in Ashford.");
                                return;
                            }

                            journal.Write();
                            Debug.Log($"{name} writes page {journal.Pages} in {gameObject.scene.name}.");
                            if (journal.Pages == MaxPages)
                            {
                                Debug.Log($"The journal is full. {name} stays in {gameObject.scene.name}.");
                                return;
                            }

                            SceneManager.LoadScene(NextScene);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A herald who travels",
                Prompt = """
                    Write a program with three scenes, `Ashford`, `Pinewood` and `Mirewick`. Ashford holds a game object called `Herald` with a `Herald` script, which keeps itself with DontDestroyOnLoad in Awake, subscribes to SceneManager.sceneLoaded in OnEnable, unsubscribes in OnDisable, and logs `Herald: ` and the scene's name each time one loads.

                    Each scene also holds `Ayla` with a `Waymark` script, with a public string `NextScene`, starting empty: Ashford's leads to Pinewood and Pinewood's to Mirewick. Its Start logs that she passes through and loads NextScene, or, if it's empty, that she's arrived. Make the herald first in Ashford, and load Ashford before the game plays:

                    ```text
                    Herald: Ashford
                    Ayla passes through Ashford.
                    Herald: Pinewood
                    Ayla passes through Pinewood.
                    Herald: Mirewick
                    Ayla reaches Mirewick.
                    ```
                    """,
                ExpectedOutput = "Herald: Ashford\nAyla passes through Ashford.\nHerald: Pinewood\nAyla passes through Pinewood.\nHerald: Mirewick\nAyla reaches Mirewick.",
                MustContain = ["DontDestroyOnLoad(gameObject);", "SceneManager.sceneLoaded += OnSceneLoaded;", "SceneManager.sceneLoaded -= OnSceneLoaded;", "public string NextScene = \"\";"],
                MustNotContain = ["Herald: Ashford", "Herald: Pinewood"],
                Hint = "The herald is made only in Ashford, but it hears every load after that: it's kept, and still subscribed. Each scene's sceneLoaded comes before that scene's Start.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.AddScene("Mirewick", BuildMirewick);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Herald").AddComponent<Herald>();
                        Waymark waymark = new GameObject("Ayla").AddComponent<Waymark>();
                        waymark.NextScene = "Pinewood";
                    }

                    void BuildPinewood()
                    {
                        Waymark waymark = new GameObject("Ayla").AddComponent<Waymark>();
                        waymark.NextScene = "Mirewick";
                    }

                    void BuildMirewick()
                    {
                        new GameObject("Ayla").AddComponent<Waymark>();
                    }

                    public class Herald : MonoBehaviour
                    {
                        void Awake()
                        {
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"{name}: {scene.name}");
                        }
                    }

                    public class Waymark : MonoBehaviour
                    {
                        public string NextScene = "";

                        void Start()
                        {
                            if (NextScene == "")
                            {
                                Debug.Log($"{name} reaches {gameObject.scene.name}.");
                                return;
                            }

                            Debug.Log($"{name} passes through {gameObject.scene.name}.");
                            SceneManager.LoadScene(NextScene);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Tolls on the road",
                Prompt = """
                    Write a program with three scenes. `Ashford` holds a `Purse` and `Ayla` with a `Traveller` script; `Pinewood` holds a `Woodcutter` and `Mirewick` a `Ferryman`, each with a `Toll` script.

                    Purse is a persistent object reached through a static Instance, with the check in Awake for a second purse, a private serialized `_gold` starting at 10, a read-only `Gold`, and a `TrySpend(int amount)` method that gives back false, spending nothing, if there isn't enough, and otherwise spends it and gives back true.

                    Traveller's Start logs the gold Ayla leaves with and loads Pinewood. Toll has public fields `Price`, an int, and `NextScene`, a string starting empty. The woodcutter's Price is 3 and NextScene Mirewick; the ferryman's Price is 8. Toll's Start tries to take the price: if it can, it logs what's left and loads NextScene unless that's empty; if it can't, it logs what Ayla is short of:

                    ```text
                    Ayla leaves Ashford with 10 gold.
                    The Woodcutter takes a toll of 3 gold. Gold left: 7
                    The Ferryman wants 8 gold, but Ayla has only 7.
                    ```
                    """,
                ExpectedOutput = "Ayla leaves Ashford with 10 gold.\nThe Woodcutter takes a toll of 3 gold. Gold left: 7\nThe Ferryman wants 8 gold, but Ayla has only 7.",
                MustContain = ["public static Purse? Instance { get; private set; }", "if (Instance != null)", "DontDestroyOnLoad(gameObject);", "public bool TrySpend(int amount)", "public int Price;", "public string NextScene = \"\";", "TrySpend(Price)"],
                MustNotContain = ["Gold left: 7", "has only 7"],
                Hint = "TrySpend: `if (amount > _gold) { return false; }`, then spend and return true. In Toll's Start, `if (!purse.TrySpend(Price))` logs the shortfall and returns.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.AddScene("Mirewick", BuildMirewick);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Purse").AddComponent<Purse>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        Toll woodcutter = new GameObject("Woodcutter").AddComponent<Toll>();
                        woodcutter.Price = 3;
                        woodcutter.NextScene = "Mirewick";
                    }

                    void BuildMirewick()
                    {
                        Toll ferryman = new GameObject("Ferryman").AddComponent<Toll>();
                        ferryman.Price = 8;
                    }

                    public class Purse : MonoBehaviour
                    {
                        public static Purse? Instance { get; private set; }

                        [SerializeField] private int _gold = 10;

                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        public bool TrySpend(int amount)
                        {
                            if (amount > _gold)
                            {
                                return false;
                            }

                            _gold -= amount;
                            return true;
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            Purse? purse = Purse.Instance;
                            if (purse == null)
                            {
                                Debug.LogError("There's no purse.");
                                return;
                            }

                            Debug.Log($"{name} leaves {gameObject.scene.name} with {purse.Gold} gold.");
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Toll : MonoBehaviour
                    {
                        public int Price;
                        public string NextScene = "";

                        void Start()
                        {
                            Purse? purse = Purse.Instance;
                            if (purse == null)
                            {
                                Debug.LogError("There's no purse. Start the game in Ashford.");
                                return;
                            }

                            if (!purse.TrySpend(Price))
                            {
                                Debug.Log($"The {name} wants {Price} gold, but Ayla has only {purse.Gold}.");
                                return;
                            }

                            Debug.Log($"The {name} takes a toll of {Price} gold. Gold left: {purse.Gold}");
                            if (NextScene != "")
                            {
                                SceneManager.LoadScene(NextScene);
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
                Id = "5.6.6.pc1",
                Title = "A satchel that travels",
                Steps = """
                    1. Open Practice. Make two MonoBehaviour Scripts, Satchel and Pedlar, with the code below. In Unity, Instance has no ?, and Pedlar needs no using for SceneManager, as it doesn't load scenes.
                    2. Open Woods. Choose GameObject > Create Empty, name it Satchel, add the Satchel script, and save the scene.
                    3. Open Hamlet. Make an empty game object called Pedlar, add the Pedlar script, and save the scene.
                    4. Open Woods again and press Play. Watch the Hierarchy as Hamlet loads, then read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class Satchel : MonoBehaviour
                    {
                        public static Satchel Instance { get; private set; }

                        [SerializeField] private int _gold = 12;

                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Debug.Log("A second satchel appears: it's destroyed.");
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        public void Spend(int amount)
                        {
                            _gold -= amount;
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Pedlar : MonoBehaviour
                    {
                        void Start()
                        {
                            Satchel satchel = Satchel.Instance;
                            if (satchel == null)
                            {
                                Debug.LogError("There's no satchel. Start the game in Woods.");
                                return;
                            }

                            satchel.Spend(2);
                            Debug.Log($"The {name} sells you a candle. Gold left: {satchel.Gold}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    As soon as you press Play, the Hierarchy shows a second heading, DontDestroyOnLoad, with Satchel under it, and Satchel is no longer under Woods. When Hamlet replaces Woods, the DontDestroyOnLoad heading and its Satchel stay. The Console window shows, among the other lines, `The Pedlar sells you a candle. Gold left: 10`. When you stop, the DontDestroyOnLoad heading goes.
                    """,
                Troubleshooting = """
                    - The red `There's no satchel.`: the Satchel game object isn't in Woods, or you played with Hamlet open. Check Woods holds it, open Woods, and play from there.
                    - A warning that DontDestroyOnLoad only works for root game objects: Satchel is inside another game object in the Hierarchy. Drag it out to the top level.
                    - An error about `Satchel?`: you copied the phone's version. In Unity, Instance is `public static Satchel Instance`.
                    """,
            },
            new PcTask
            {
                Id = "5.6.6.pc2",
                Title = "Back to Woods, and the check in Awake",
                Steps = """
                    1. Open Hamlet, make an empty game object called Wayfarer, and add the Wayfarer script from lesson 5.6.5. In its Inspector, set Next Scene to Woods. Save the scene.
                    2. Open Woods and press Play. Let Unity walk from Woods to Hamlet and back to Woods twice, watching the DontDestroyOnLoad heading in the Hierarchy, then stop.
                    3. Read the Console window from the top.
                    """,
                Expected = """
                    The walk goes back and forth every second and a quarter, until you stop it. Each time Woods loads again, the Console window shows `A second satchel appears: it's destroyed.`, and the DontDestroyOnLoad heading still holds one Satchel. Each visit to Hamlet, the pedlar's line shows two gold fewer: 10, then 8, then 6. One satchel, kept the whole time.
                    """,
                Troubleshooting = """
                    - The gold goes back to 10 each visit: the check in Awake is missing or wrong, so a new satchel takes over. Compare Awake with the code above.
                    - Two Satchels under DontDestroyOnLoad: the `return;` after Destroy is missing, so the new one is kept too.
                    - The walk stops in Hamlet: Hamlet's Wayfarer has Hamlet, not Woods, as its Next Scene.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.6.6.d1",
                Prompt = """
                    The lantern should go with Ayla into the Pinewood. Instead this logs the warning `DontDestroyOnLoad only works for root game objects, and components on them.`, and then `The lantern was left behind.` Fix it so it logs:

                    ```text
                    The lantern still burns in Pinewood.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        GameObject ayla = new GameObject("Ayla");
                        ayla.AddComponent<Traveller>();
                        GameObject lantern = new GameObject("Lantern");
                        lantern.transform.SetParent(ayla.transform);
                        lantern.AddComponent<Lantern>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Ayla").AddComponent<NightWalker>();
                    }

                    public class Lantern : MonoBehaviour
                    {
                        public static Lantern? Instance { get; private set; }

                        void Awake()
                        {
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class NightWalker : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log(Lantern.Instance == null ? "The lantern was left behind." : $"The lantern still burns in {gameObject.scene.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "The lantern still burns in Pinewood.",
                Hint = "Only a root game object can be kept. The lantern is Ayla's child, and Ayla stays in Ashford. Does it need a parent at all?",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        GameObject ayla = new GameObject("Ayla");
                        ayla.AddComponent<Traveller>();
                        GameObject lantern = new GameObject("Lantern");
                        lantern.AddComponent<Lantern>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Ayla").AddComponent<NightWalker>();
                    }

                    public class Lantern : MonoBehaviour
                    {
                        public static Lantern? Instance { get; private set; }

                        void Awake()
                        {
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class NightWalker : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log(Lantern.Instance == null ? "The lantern was left behind." : $"The lantern still burns in {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.6.6.d2",
                Prompt = """
                    This won't build: **CS0120**, An object reference is required for the non-static field, method, or property 'Purse.Instance'. Fix it so it logs:

                    ```text
                    The Woodcutter sees 12 gold in Ayla's purse.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Purse").AddComponent<Purse>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Woodcutter").AddComponent<Woodcutter>();
                    }

                    public class Purse : MonoBehaviour
                    {
                        public Purse? Instance { get; private set; }

                        [SerializeField] private int _gold = 12;

                        public int Gold => _gold;

                        void Awake()
                        {
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Woodcutter : MonoBehaviour
                    {
                        void Start()
                        {
                            Purse? purse = Purse.Instance;
                            if (purse == null)
                            {
                                Debug.LogError("There's no purse. Start the game in Ashford.");
                                return;
                            }

                            Debug.Log($"The {name} sees {purse.Gold} gold in Ayla's purse.");
                        }
                    }
                    """,
                ExpectedOutput = "The Woodcutter sees 12 gold in Ayla's purse.",
                Hint = "`Purse.Instance` asks the class, not one purse, for its Instance. What makes a property belong to the class (lesson 2.6.1)?",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.AddScene("Pinewood", BuildPinewood);
                    SceneManager.LoadScene("Ashford");
                    Application.Run();

                    void BuildAshford()
                    {
                        new GameObject("Purse").AddComponent<Purse>();
                        new GameObject("Ayla").AddComponent<Traveller>();
                    }

                    void BuildPinewood()
                    {
                        new GameObject("Woodcutter").AddComponent<Woodcutter>();
                    }

                    public class Purse : MonoBehaviour
                    {
                        public static Purse? Instance { get; private set; }

                        [SerializeField] private int _gold = 12;

                        public int Gold => _gold;

                        void Awake()
                        {
                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            SceneManager.LoadScene("Pinewood");
                        }
                    }

                    public class Woodcutter : MonoBehaviour
                    {
                        void Start()
                        {
                            Purse? purse = Purse.Instance;
                            if (purse == null)
                            {
                                Debug.LogError("There's no purse. Start the game in Ashford.");
                                return;
                            }

                            Debug.Log($"The {name} sees {purse.Gold} gold in Ayla's purse.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a persistent object?",
                null,
                ["A game object kept when a new scene loads, with DontDestroyOnLoad", "A game object that can't be destroyed at all", "A prefab", "A game object saved to a file"],
                0,
                "DontDestroyOnLoad moves it into a scene that no load closes. It still goes if you destroy it, or when the game ends."),
            new QuizQuestion(
                "Which game objects can DontDestroyOnLoad keep?",
                null,
                ["Root game objects, with everything under them", "Any game object, wherever it is in the Hierarchy", "Only game objects with no components", "Only prefabs"],
                0,
                "Unity's documentation says it only works for root game objects, or components on them. Their children come along."),
            new QuizQuestion(
                "How does a script in the Pinewood usually reach a persistent purse made in Ashford?",
                null,
                ["Through a static Instance property the purse sets in Awake", "By dragging the purse onto its field in the Inspector", "With new Purse()", "It can't"],
                0,
                "The Inspector can't link game objects across scenes. A static property belongs to the class, so it's there in every scene."),
            new QuizQuestion(
                "Ashford makes a persistent purse, and Ayla comes back to Ashford. What happens without a check in Awake?",
                null,
                ["A second purse is made and kept too", "Ashford reuses the first purse", "Unity refuses to load Ashford", "The first purse is destroyed"],
                0,
                "Loading Ashford again makes everything in it again, purse included. The check destroys the new one if Instance is already set."),
            new QuizQuestion(
                "While the game plays, where does Unity's Hierarchy show a persistent object?",
                null,
                ["Under a heading of its own, DontDestroyOnLoad", "Under the scene that made it", "Nowhere", "Only in the Project window"],
                0,
                "Unity moves it to the DontDestroyOnLoad scene, and gameObject.scene.name says so."),
        ],
        RecapCards =
        [
            new RecapCard("5.6.6.c1", "How do you keep a game object when a new scene loads?", "Call DontDestroyOnLoad(gameObject), usually in Awake. It must be a root game object; its children come with it."),
            new RecapCard("5.6.6.c2", "Where does a persistent object go?", "Into a scene called DontDestroyOnLoad, which no load closes. The Hierarchy shows it under that heading while playing."),
            new RecapCard("5.6.6.c3", "How do other scenes find a persistent object?", "Through a static Instance property it sets in Awake, as the Inspector can't link game objects across scenes. Copy it into a variable and check it for null."),
            new RecapCard("5.6.6.c4", "How do you stop a second one being made when its scene loads again?", "In Awake, if Instance is already set, destroy this game object and return before setting Instance or calling DontDestroyOnLoad."),
        ],
    };

    private static LessonContent ABootstrapScene() => new()
    {
        LessonId = "5.6.7",
        Concept = """
            Lesson 5.6.6 kept a purse alive, but Ashford had to check for a second purse every time Ayla came home. There's a tidier way: make what the whole game needs in a scene the game only ever loads once.

            A **bootstrap scene** is the first scene a game loads, which sets up what the whole game needs and then loads the title screen. It's usually called Boot, and it's first on the scene list. It makes the persistent objects, such as a game session holding the player's progress, then loads the title. Nothing ever loads Boot again, so there's never a second session.

            The name comes from the old saying about pulling yourself up by your own bootstraps, which is also why starting a computer is called booting it.

            **Why you'd want it.** Every scene after Boot can count on the session being there. The title screen can greet the player by name, and the town can read her gold, without any scene making its own.

            Think of opening a shop in the morning. Before the first customer, the keeper unlocks the door, lights the lamps and fills the till, once, then turns the sign to Open. Nobody lights the lamps again for each customer.

            **The smallest program:**

            ```
            using Sharpen.Engine;
            using Sharpen.Engine.SceneManagement;

            SceneManager.AddScene("Boot", BuildBoot);
            SceneManager.AddScene("Title", BuildTitle);
            SceneManager.LoadScene("Boot");
            Application.Run();

            void BuildBoot()
            {
                new GameObject("Game Session").AddComponent<GameSession>();
                new GameObject("Boot Loader").AddComponent<BootLoader>();
            }

            void BuildTitle()
            {
                new GameObject("Title Screen").AddComponent<TitleScreen>();
            }

            public class GameSession : MonoBehaviour
            {
                public static GameSession? Instance { get; private set; }

                [SerializeField] private string _heroName = "Ayla";

                public string HeroName => _heroName;

                void Awake()
                {
                    if (Instance != null)
                    {
                        Destroy(gameObject);
                        return;
                    }

                    Instance = this;
                    DontDestroyOnLoad(gameObject);
                }
            }

            public class BootLoader : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log("Emberfall is starting.");
                    SceneManager.LoadScene("Title");
                }
            }

            public class TitleScreen : MonoBehaviour
            {
                void Start()
                {
                    GameSession? session = GameSession.Instance;
                    if (session == null)
                    {
                        Debug.LogError("No game session. Start the game from the Boot scene.");
                        return;
                    }

                    Debug.Log("EMBERFALL");
                    Debug.Log($"Welcome, {session.HeroName}.");
                }
            }
            ```

            ```text
            Emberfall is starting.
            EMBERFALL
            Welcome, Ayla.
            ```

            **Piece by piece:**

            - Boot and Title are added like any scenes. Boot is loaded first, before the game plays: on your phone, that stands for Boot being first on the scene list, where the built game starts.
            - Boot holds two game objects. The Game Session is persistent, with lesson 5.6.6's Instance and its check in Awake. The Boot Loader's Start loads the title. Boot shows the player nothing, and it's over within one frame.
            - The check in Awake can never fire while Boot is loaded only once. It stays because it costs a few lines, and catches the mistake if a session ever turns up somewhere else.
            - TitleScreen copies GameSession.Instance into a variable and checks it, then greets the player from the session.

            **Playing in the Editor.** Play plays the open scene, not the first on the list (lesson 5.6.4). So open Boot before you press Play. Press Play with Title open, and Boot never runs, so there's no session. A scene can put that right itself: if there's no session, it loads Boot, which makes one and comes back to the title.

            ```
            GameSession? session = GameSession.Instance;
            if (session == null)
            {
                Debug.LogWarning("No game session yet: loading Boot first.");
                SceneManager.LoadScene("Boot");
                return;
            }
            ```

            **What goes in Boot.** Only what the whole game needs and what lives as long as the game: the session, the settings, and later things such as the game's log. What belongs to one place, such as the town's shopkeepers, stays in that place's scene.

            **The rules:**

            1. A bootstrap scene, usually called Boot, is first on the scene list.
            2. It makes what the whole game needs, as persistent objects, then loads the title screen.
            3. Nothing loads Boot again in normal play, so its objects are made once.
            4. Other scenes reach Boot's objects through their static Instance, and check it for null.
            5. In the Editor, open Boot before pressing Play, or let a scene load Boot when the session is missing.

            **Common mistakes:**

            - Pressing Play with another scene open. Boot never runs, so there's no session, and scenes that need it fail.
            - Boot not first on the scene list. The built game starts somewhere else, with no session.
            - Forgetting DontDestroyOnLoad on the session. It's destroyed with Boot as soon as the title loads.
            - Putting a session in the title scene as well. The title loads again whenever the player goes back to the menu, which is the second purse all over again.
            """,
        UnderTheHood = """
            **Why not the title scene?** The title screen is loaded again whenever the player goes back to the menu, so a session made there is made again each time: the second purse of lesson 5.6.6. Boot runs once, at the start, and the title can come and go as often as it likes.

            **A real Boot.** A finished game's Boot might load the player's settings, make the game's log, and check its data before anything else runs, like the start-up script of lesson 5.1.10. Emberfall's will grow the same way, a little each unit, and every new thing the whole game needs goes there.

            **Starting Play from Boot.** Unity can be told, by a small script for the Editor, to start Play from a chosen scene whatever's open. That's beyond this unit; until then, open Boot, or let scenes load Boot themselves.

            **On your phone.** The first LoadScene in the set-up lines stands for the scene list's first scene. Load another scene there instead, and you've pressed Play with that scene open.
            """,
        Examples =
        [
            new WorkedExample(
                "Boot, then the title",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Boot", BuildBoot);
                SceneManager.AddScene("Title", BuildTitle);
                SceneManager.LoadScene("Boot");
                Application.Run();

                void BuildBoot()
                {
                    new GameObject("Game Session").AddComponent<GameSession>();
                    new GameObject("Boot Loader").AddComponent<BootLoader>();
                }

                void BuildTitle()
                {
                    new GameObject("Title Screen").AddComponent<TitleScreen>();
                }

                public class GameSession : MonoBehaviour
                {
                    public static GameSession? Instance { get; private set; }

                    [SerializeField] private string _heroName = "Ayla";

                    public string HeroName => _heroName;

                    void Awake()
                    {
                        if (Instance != null)
                        {
                            Destroy(gameObject);
                            return;
                        }

                        Instance = this;
                        DontDestroyOnLoad(gameObject);
                    }
                }

                public class BootLoader : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Emberfall is starting.");
                        SceneManager.LoadScene("Title");
                    }
                }

                public class TitleScreen : MonoBehaviour
                {
                    void Start()
                    {
                        GameSession? session = GameSession.Instance;
                        if (session == null)
                        {
                            Debug.LogError("No game session. Start the game from the Boot scene.");
                            return;
                        }

                        Debug.Log("EMBERFALL");
                        Debug.Log($"Welcome, {session.HeroName}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Emberfall is starting.
                EMBERFALL
                Welcome, Ayla.
                ```

                Boot loads first. As it's built, the session's Awake keeps it. On the first frame, the Boot Loader's Start logs and asks for Title. When the frame ends, Boot closes, taking the Boot Loader with it, and Title opens; the session stays. On the next frame the title screen finds the session and greets Ayla.

                **Try this:** load Title first instead of Boot. Nothing ran Boot, so the title screen logs its red error.
                """),
            new WorkedExample(
                "Boot sets up two things",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Boot", BuildBoot);
                SceneManager.AddScene("Title", BuildTitle);
                SceneManager.LoadScene("Boot");
                Application.Run();

                void BuildBoot()
                {
                    new GameObject("Game Session").AddComponent<GameSession>();
                    new GameObject("Game Settings").AddComponent<GameSettings>();
                    new GameObject("Boot Loader").AddComponent<BootLoader>();
                }

                void BuildTitle()
                {
                    new GameObject("Title Screen").AddComponent<TitleScreen>();
                }

                public class GameSession : MonoBehaviour
                {
                    public static GameSession? Instance { get; private set; }

                    [SerializeField] private string _heroName = "Ayla";

                    public string HeroName => _heroName;

                    void Awake()
                    {
                        if (Instance != null)
                        {
                            Destroy(gameObject);
                            return;
                        }

                        Instance = this;
                        DontDestroyOnLoad(gameObject);
                    }
                }

                public class GameSettings : MonoBehaviour
                {
                    public static GameSettings? Instance { get; private set; }

                    [SerializeField] private string _textSpeed = "steady";

                    public string TextSpeed => _textSpeed;

                    void Awake()
                    {
                        if (Instance != null)
                        {
                            Destroy(gameObject);
                            return;
                        }

                        Instance = this;
                        DontDestroyOnLoad(gameObject);
                    }
                }

                public class BootLoader : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Emberfall is starting.");
                        SceneManager.LoadScene("Title");
                    }
                }

                public class TitleScreen : MonoBehaviour
                {
                    void Start()
                    {
                        GameSession? session = GameSession.Instance;
                        GameSettings? settings = GameSettings.Instance;
                        if (session == null || settings == null)
                        {
                            Debug.LogError("Start the game from the Boot scene.");
                            return;
                        }

                        Debug.Log("EMBERFALL");
                        Debug.Log($"Welcome, {session.HeroName}. Text speed: {settings.TextSpeed}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Emberfall is starting.
                EMBERFALL
                Welcome, Ayla. Text speed: steady.
                ```

                Boot makes two persistent objects: the session, which is about this playthrough, and the settings, which are about how the player likes the game. Both are made once, in the one scene that runs once, and the title reads both.

                **Try this:** add a third scene, Ashford, and make the title load it. A script there can read the hero's name and the text speed too, without making anything.
                """),
            new WorkedExample(
                "Played from the wrong scene",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Boot", BuildBoot);
                SceneManager.AddScene("Title", BuildTitle);
                SceneManager.LoadScene("Title");
                Application.Run();

                void BuildBoot()
                {
                    new GameObject("Game Session").AddComponent<GameSession>();
                    new GameObject("Boot Loader").AddComponent<BootLoader>();
                }

                void BuildTitle()
                {
                    new GameObject("Title Screen").AddComponent<TitleScreen>();
                }

                public class GameSession : MonoBehaviour
                {
                    public static GameSession? Instance { get; private set; }

                    [SerializeField] private string _heroName = "Ayla";

                    public string HeroName => _heroName;

                    void Awake()
                    {
                        if (Instance != null)
                        {
                            Destroy(gameObject);
                            return;
                        }

                        Instance = this;
                        DontDestroyOnLoad(gameObject);
                    }
                }

                public class BootLoader : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Emberfall is starting.");
                        SceneManager.LoadScene("Title");
                    }
                }

                public class TitleScreen : MonoBehaviour
                {
                    void Start()
                    {
                        GameSession? session = GameSession.Instance;
                        if (session == null)
                        {
                            Debug.LogWarning("No game session yet: loading Boot first.");
                            SceneManager.LoadScene("Boot");
                            return;
                        }

                        Debug.Log("EMBERFALL");
                        Debug.Log($"Welcome, {session.HeroName}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                No game session yet: loading Boot first.
                Emberfall is starting.
                EMBERFALL
                Welcome, Ayla.
                ```

                The set-up lines load Title first, as pressing Play with Title open would. The title screen finds no session, warns, and loads Boot. Boot makes the session and sends the game back to the title, which now finds it.

                **Try this:** change the set-up lines to load Boot first again. The warning goes: Boot runs first, as it would in the built game.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Boot", BuildBoot);
                SceneManager.AddScene("Title", BuildTitle);
                SceneManager.LoadScene("Boot");
                Application.Run();

                void BuildBoot()
                {
                    new GameObject("Game Session").AddComponent<GameSession>();
                    new GameObject("Boot Loader").AddComponent<BootLoader>();
                }

                void BuildTitle()
                {
                    new GameObject("Title Screen").AddComponent<TitleScreen>();
                }

                public class GameSession : MonoBehaviour
                {
                    public static GameSession? Instance { get; private set; }

                    void Awake()
                    {
                        Instance = this;
                    }
                }

                public class BootLoader : MonoBehaviour
                {
                    void Start()
                    {
                        SceneManager.LoadScene("Title");
                    }
                }

                public class TitleScreen : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log(GameSession.Instance == null ? "No session." : "Session ready.");
                    }
                }
                """,
                "What does this print?",
                ["No session.", "Session ready.", "Nothing", "No session., then Session ready."],
                0,
                "Without DontDestroyOnLoad, the session is destroyed with Boot when the title loads. Instance holds a fake null."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Boot", BuildBoot);
                SceneManager.AddScene("Title", BuildTitle);
                SceneManager.LoadScene("Title");
                Application.Run();

                void BuildBoot()
                {
                    new GameObject("Boot Loader").AddComponent<BootLoader>();
                }

                void BuildTitle()
                {
                    new GameObject("Title Screen").AddComponent<TitleScreen>();
                }

                public class BootLoader : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Booting.");
                    }
                }

                public class TitleScreen : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Title.");
                    }
                }
                """,
                "What does this print?",
                ["Title.", "Booting., then Title.", "Booting.", "Nothing, because Boot must come first"],
                0,
                "Only Title is loaded, and nothing loads Boot, so Boot's scripts never run. Being called Boot doesn't make a scene run first: being loaded first does."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.6.7.e1",
                Tier = ExerciseTier.Core,
                Title = "On to the title",
                Prompt = """
                    Boot makes the session, but the game never gets past it. Add the line to the Boot Loader's Start that loads the title, after its log:

                    ```text
                    Emberfall is starting.
                    Welcome, Ayla.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
                ExpectedOutput = "Emberfall is starting.\nWelcome, Ayla.",
                MustContain = ["SceneManager.LoadScene(\"Title\");"],
                Hint = "In BootLoader's Start, after the log: `SceneManager.LoadScene(\"Title\");`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A session with gold",
                Prompt = """
                    Write a program with a bootstrap scene, `Boot`, and a `Title` scene. Boot holds a `Game Session` with a `GameSession` script, a persistent object reached through a static Instance, with the check in Awake, private serialized `_heroName` (`"Ayla"`) and `_gold` (10), and read-only `HeroName` and `Gold` properties. Boot also holds a `Boot Loader`, whose Start logs `Emberfall is starting.` and loads Title.

                    Title holds a `Title Screen` whose Start logs an error and returns if there's no session; otherwise it logs:

                    ```text
                    Emberfall is starting.
                    EMBERFALL
                    Welcome, Ayla. You have 10 gold.
                    ```
                    """,
                ExpectedOutput = "Emberfall is starting.\nEMBERFALL\nWelcome, Ayla. You have 10 gold.",
                MustContain = ["SceneManager.LoadScene(\"Boot\");", "public static GameSession? Instance { get; private set; }", "[SerializeField] private int _gold = 10;", "if (Instance != null)", "DontDestroyOnLoad(gameObject);", "SceneManager.LoadScene(\"Title\");", "GameSession.Instance"],
                MustNotContain = ["10 gold", "Welcome, Ayla"],
                Hint = "The shape of the lesson's first example, with a second field and property for the gold. The last line is `$\"Welcome, {session.HeroName}. You have {session.Gold} gold.\"`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log("EMBERFALL");
                            Debug.Log($"Welcome, {session.HeroName}. You have {session.Gold} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.7.e3",
                Tier = ExerciseTier.Core,
                Title = "The difficulty, set once",
                Prompt = """
                    Write a program with `Boot` and `Title` scenes. Boot holds, in this order, a `Game Session` with a `GameSession` script (a hero name, `"Ayla"`), a `Game Settings` with a `GameSettings` script (a difficulty, `"Classic"`), and a `Boot Loader` that logs `Emberfall is starting.` and loads Title. GameSession and GameSettings are each a persistent object with a static Instance, the check in Awake, a private serialized field and a read-only property, `HeroName` and `Difficulty`.

                    Title's `Title Screen` logs an error and returns if either is missing; otherwise it logs:

                    ```text
                    Emberfall is starting.
                    Welcome, Ayla. Difficulty: Classic.
                    ```
                    """,
                ExpectedOutput = "Emberfall is starting.\nWelcome, Ayla. Difficulty: Classic.",
                MustContain = ["public static GameSession? Instance { get; private set; }", "public static GameSettings? Instance { get; private set; }", "[SerializeField] private string _difficulty = \"Classic\";", "public string Difficulty => _difficulty;", "GameSettings.Instance", "GameSession.Instance"],
                MustNotContain = ["Difficulty: Classic"],
                Hint = "GameSettings is GameSession again, with a different field and property. Title Screen checks both with `if (session == null || settings == null)`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Game Settings").AddComponent<GameSettings>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class GameSettings : MonoBehaviour
                    {
                        public static GameSettings? Instance { get; private set; }

                        [SerializeField] private string _difficulty = "Classic";

                        public string Difficulty => _difficulty;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            GameSettings? settings = GameSettings.Instance;
                            if (session == null || settings == null)
                            {
                                Debug.LogError("Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}. Difficulty: {settings.Difficulty}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.7.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: Brom's Boot",
                Prompt = """
                    Without looking back, write a program with a bootstrap scene, `Boot`, holding a `Game Session` (a persistent `GameSession` with a static Instance, the check in Awake, and a hero name, `"Brom"`, behind a read-only `HeroName`) and a `Boot Loader` that logs and loads `Title`. Title holds a `Title Screen` that logs an error and returns if there's no session, and otherwise welcomes the hero. Load Boot before the game plays:

                    ```text
                    Emberfall is starting.
                    Welcome, Brom.
                    ```
                    """,
                ExpectedOutput = "Emberfall is starting.\nWelcome, Brom.",
                MustContain = ["SceneManager.LoadScene(\"Boot\");", "public static GameSession? Instance { get; private set; }", "[SerializeField] private string _heroName = \"Brom\";", "DontDestroyOnLoad(gameObject);", "SceneManager.LoadScene(\"Title\");", "GameSession.Instance"],
                MustNotContain = ["Welcome, Brom"],
                Hint = "Two scenes, three scripts: the session, the loader, the title screen. The welcome reads `{session.HeroName}`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Brom";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Back to Boot",
                Prompt = """
                    This program starts in Title, as pressing Play with Title open would, so the title screen logs its red error. Change the title screen so that, with no session, it logs the warning `No game session yet: loading Boot first.` with Debug.LogWarning, loads Boot and returns. Boot sends the game back to the title, which then finds the session:

                    ```text
                    No game session yet: loading Boot first.
                    Emberfall is starting.
                    Welcome, Ayla.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Title");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
                ExpectedOutput = "No game session yet: loading Boot first.\nEmberfall is starting.\nWelcome, Ayla.",
                MustContain = ["Debug.LogWarning(\"No game session yet: loading Boot first.\");", "SceneManager.LoadScene(\"Boot\");"],
                MustNotContain = ["Debug.LogError(\"No game session"],
                Hint = "Inside `if (session == null)`, the LogError becomes the LogWarning, followed by `SceneManager.LoadScene(\"Boot\");`, then return. Leave the set-up lines loading Title: that's the point.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Title");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The session keeps count",
                Prompt = """
                    Write a program with three scenes: `Boot`, `Title` and `Ashford`. Boot holds a `Game Session` and a `Boot Loader` that logs `Emberfall is starting.` and loads Title. Title's `Title Screen` logs `EMBERFALL` and loads Ashford. Ashford holds `Ayla` with an `Arrival` script that logs her arrival, using the session's hero name.

                    GameSession is persistent, with a static Instance and the check in Awake, a hero name, and a private int `_scenesLoaded`. It subscribes to SceneManager.sceneLoaded in OnEnable and unsubscribes in OnDisable; its handler adds one to the count and logs it. It hears Boot load too, as its OnEnable runs while Boot is built:

                    ```text
                    Session: Boot loaded (1 so far).
                    Emberfall is starting.
                    Session: Title loaded (2 so far).
                    EMBERFALL
                    Session: Ashford loaded (3 so far).
                    Ayla walks into Ashford.
                    ```
                    """,
                ExpectedOutput = "Session: Boot loaded (1 so far).\nEmberfall is starting.\nSession: Title loaded (2 so far).\nEMBERFALL\nSession: Ashford loaded (3 so far).\nAyla walks into Ashford.",
                MustContain = ["private int _scenesLoaded;", "SceneManager.sceneLoaded += OnSceneLoaded;", "SceneManager.sceneLoaded -= OnSceneLoaded;", "_scenesLoaded++;", "SceneManager.LoadScene(\"Ashford\");", "GameSession.Instance"],
                MustNotContain = ["(1 so far)", "(3 so far)"],
                Hint = "The handler is `_scenesLoaded++;` then `Debug.Log($\"Session: {scene.name} loaded ({_scenesLoaded} so far).\");`. The count isn't serialized: it's about this run, not a setting.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    void BuildAshford()
                    {
                        new GameObject("Ayla").AddComponent<Arrival>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        private int _scenesLoaded;

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            _scenesLoaded++;
                            Debug.Log($"Session: {scene.name} loaded ({_scenesLoaded} so far).");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("EMBERFALL");
                            SceneManager.LoadScene("Ashford");
                        }
                    }

                    public class Arrival : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"{session.HeroName} walks into {gameObject.scene.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A companion from Boot",
                Prompt = """
                    Write a program with a prefab called `Fox`, holding a `Companion` script with a static `Instance` property (private set), which its Awake sets to this, and a public field `Kind`, starting at `"fox"`. A `Boot` scene holds a `Boot Loader` whose `BootLoader` script has a public reference field `CompanionPrefab`, linked to the prefab.

                    BootLoader's Start logs `Emberfall is starting.`, logs an error and returns if nothing's linked, and otherwise makes a copy, names it `Ember`, keeps it with DontDestroyOnLoad, logs that it joins you, and loads `Title`. Title's `Title Screen` logs an error and returns if there's no companion; otherwise it logs:

                    ```text
                    Emberfall is starting.
                    Ember the fox joins you.
                    EMBERFALL
                    Ember the fox curls up by the fire.
                    ```
                    """,
                ExpectedOutput = "Emberfall is starting.\nEmber the fox joins you.\nEMBERFALL\nEmber the fox curls up by the fire.",
                MustContain = ["GameObject.CreatePrefab(\"Fox\")", "public static Companion? Instance { get; private set; }", "public Companion? CompanionPrefab;", "Instantiate(CompanionPrefab)", "DontDestroyOnLoad(", "Companion.Instance"],
                MustNotContain = ["Ember the fox"],
                Hint = "The prefab's Awake never runs, but the copy's does, during Instantiate, so Instance is the copy. DontDestroyOnLoad takes the copy, or its game object.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    Companion foxPrefab = GameObject.CreatePrefab("Fox").AddComponent<Companion>();
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        BootLoader loader = new GameObject("Boot Loader").AddComponent<BootLoader>();
                        loader.CompanionPrefab = foxPrefab;
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class Companion : MonoBehaviour
                    {
                        public static Companion? Instance { get; private set; }

                        public string Kind = "fox";

                        void Awake()
                        {
                            Instance = this;
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        public Companion? CompanionPrefab;

                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            if (CompanionPrefab == null)
                            {
                                Debug.LogError($"{name} has no companion prefab. Link one in the Inspector.");
                                return;
                            }

                            Companion companion = Instantiate(CompanionPrefab);
                            companion.name = "Ember";
                            DontDestroyOnLoad(companion.gameObject);
                            Debug.Log($"{companion.name} the {companion.Kind} joins you.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            Companion? companion = Companion.Instance;
                            if (companion == null)
                            {
                                Debug.LogError("There's no companion. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log("EMBERFALL");
                            Debug.Log($"{companion.name} the {companion.Kind} curls up by the fire.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "From Boot to the bakery",
                Prompt = """
                    Write a program with three scenes, `Boot`, `Title` and `Ashford`, logging every line with the time first, `{Time.time:F2}s: `.

                    - Boot holds a `Game Session`, a persistent `GameSession` with a static Instance and the check in Awake, a hero name `"Ayla"`, a private serialized `_gold` of 10 behind a read-only `Gold`, and `TrySpend(int amount)`, which gives back false if there isn't enough gold and otherwise spends it and gives back true. Boot's `Boot Loader` logs `Emberfall is starting.` and loads Title.
                    - Title's `Title Screen` has a constant `ShowFor` of 0.45 seconds and a private `_leaveAt`. If there's no session, it logs a warning, sets `enabled = false`, loads Boot and returns. Otherwise it logs `EMBERFALL` and sets `_leaveAt`; its Update loads Ashford once Time.time reaches it, setting `enabled = false` first.
                    - Ashford's `Baker` logs the hero walking in with her gold, then sells her a loaf for 2 gold with TrySpend, logging the gold left, or that she can't pay.

                    ```text
                    0.00s: Emberfall is starting.
                    0.03s: EMBERFALL
                    0.53s: Ayla walks into Ashford with 10 gold.
                    0.53s: The Baker sells Ayla a loaf for 2 gold. Gold left: 8
                    ```
                    """,
                ExpectedOutput = "0.00s: Emberfall is starting.\n0.03s: EMBERFALL\n0.53s: Ayla walks into Ashford with 10 gold.\n0.53s: The Baker sells Ayla a loaf for 2 gold. Gold left: 8",
                MustContain = ["public static GameSession? Instance { get; private set; }", "public bool TrySpend(int amount)", "private const float ShowFor = 0.45f;", "Time.time >= _leaveAt", "enabled = false;", "SceneManager.LoadScene(\"Ashford\");", "{Time.time:F2}"],
                MustNotContain = ["0.53s", "Gold left: 8"],
                Hint = "Boot runs on frame 1 and the title opens on frame 2, so its timer starts at 0.03 seconds. The first frame at or past 0.48 is at 0.50; Ashford's Start runs a frame later.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.AddScene("Ashford", BuildAshford);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    void BuildAshford()
                    {
                        new GameObject("Baker").AddComponent<Baker>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        public bool TrySpend(int amount)
                        {
                            if (amount > _gold)
                            {
                                return false;
                            }

                            _gold -= amount;
                            return true;
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F2}s: Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        private const float ShowFor = 0.45f;

                        private float _leaveAt;

                        void Start()
                        {
                            if (GameSession.Instance == null)
                            {
                                Debug.LogWarning($"{Time.time:F2}s: No game session yet: loading Boot first.");
                                enabled = false;
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log($"{Time.time:F2}s: EMBERFALL");
                            _leaveAt = Time.time + ShowFor;
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                enabled = false;
                                SceneManager.LoadScene("Ashford");
                            }
                        }
                    }

                    public class Baker : MonoBehaviour
                    {
                        private const int LoafPrice = 2;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"{Time.time:F2}s: {session.HeroName} walks into {gameObject.scene.name} with {session.Gold} gold.");
                            if (!session.TrySpend(LoafPrice))
                            {
                                Debug.Log($"{Time.time:F2}s: {session.HeroName} can't pay for a loaf.");
                                return;
                            }

                            Debug.Log($"{Time.time:F2}s: The {name} sells {session.HeroName} a loaf for {LoafPrice} gold. Gold left: {session.Gold}");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.6.7.pc1",
                Title = "A Boot scene for Practice",
                Steps = """
                    1. Open Practice. In Assets/Scenes, make a new scene called Boot, as in lesson 5.6.4, and open it.
                    2. Make a MonoBehaviour Script called BootLoader, with the code below.
                    3. In Boot, make an empty game object called Boot Loader with the BootLoader script, and another called Satchel with lesson 5.6.6's Satchel script. Save the scene.
                    4. Open Woods, click its Satchel in the Hierarchy, and delete it: Boot makes the satchel now. Save the scene.
                    5. Open the Pedlar script and change its error to `There's no satchel. Start the game from Boot.` Save it.

                    ```
                    using UnityEngine;
                    using UnityEngine.SceneManagement;

                    public class BootLoader : MonoBehaviour
                    {
                        [SerializeField] private string _firstScene = "Woods";

                        void Start()
                        {
                            Debug.Log("Practice is starting.");
                            SceneManager.LoadScene(_firstScene);
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Scenes folder holds Boot, Hamlet and Woods. Boot's Hierarchy lists Boot Loader and Satchel, beside anything Unity's template put there. Woods no longer has a Satchel.
                    """,
                Troubleshooting = """
                    - You deleted the Satchel script from the Project window instead of the game object: the Satchel game object in Boot shows a missing script. Make the script again from lesson 5.6.6's code.
                    - The Boot Loader's Inspector says First Scene is empty: the field's initial value only applies when the script is first added. Type Woods into the box.
                    """,
            },
            new PcTask
            {
                Id = "5.6.7.pc2",
                Title = "Boot first on the scene list",
                Steps = """
                    1. With Boot open, choose File > Build Profiles and open the Scene List, as in lesson 5.6.4.
                    2. Click Add Open Scenes, so Boot joins the list.
                    3. Drag Boot to the top. Close the window.
                    """,
                Expected = """
                    The Scene List reads Scenes/Boot, Scenes/Woods, Scenes/Hamlet, from the top, each ticked. A built game would now start in Boot.
                    """,
                Troubleshooting = """
                    - Boot isn't added: it wasn't the open scene. Open it, or drag it from the Project window onto the list.
                    - Boot appears twice: right-click one and choose Remove Selection.
                    """,
            },
            new PcTask
            {
                Id = "5.6.7.pc3",
                Title = "Play from Boot, then from Woods",
                Steps = """
                    1. With Boot open, press Play. Watch the Hierarchy, let the walk go to Hamlet and back to Woods once, read the Console window, and stop.
                    2. Open Woods, press Play, wait for Hamlet, read the Console window, and stop.
                    """,
                Expected = """
                    From Boot: the Hierarchy shows Boot for a moment, then Woods, with Satchel under the DontDestroyOnLoad heading. The Console window starts with `Practice is starting.`, the pedlar sells a candle with 10 gold left, then 8 on the next visit, and there's no `A second satchel appears` line any more: Woods doesn't make one. From Woods: no satchel exists, so the pedlar logs the red `There's no satchel. Start the game from Boot.`
                    """,
                Troubleshooting = """
                    - Playing from Boot shows only `Practice is starting.` and nothing loads: Woods isn't on the scene list, or First Scene is misspelt in the Boot Loader's Inspector.
                    - A second satchel line still appears: Woods still has a Satchel game object. Delete it, and save Woods.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.6.7.d1",
                Prompt = """
                    This logs the red `No game session. Start the game from the Boot scene.` and nothing else. The scripts are right; it's how the game starts that isn't. Fix it so it logs:

                    ```text
                    Emberfall is starting.
                    Welcome, Ayla.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Title");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
                ExpectedOutput = "Emberfall is starting.\nWelcome, Ayla.",
                Hint = "Which scene does the game start in? On your phone, the first LoadScene in the set-up lines stands for the first scene on the scene list.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.6.7.d2",
                Prompt = """
                    The game starts in Boot, and Boot makes the session, but the title still logs the red `No game session. Start the game from the Boot scene.` Fix the session so it logs:

                    ```text
                    Emberfall is starting.
                    Welcome, Ayla.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
                ExpectedOutput = "Emberfall is starting.\nWelcome, Ayla.",
                Hint = "Loading the title closes Boot, destroying everything in it that isn't kept. What keeps a game object?",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";

                        public string HeroName => _heroName;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is starting.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError("No game session. Start the game from the Boot scene.");
                                return;
                            }

                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a bootstrap scene?",
                null,
                ["The first scene a game loads, which sets up what the whole game needs and then loads the title screen", "The title screen", "A scene that loads every other scene at once", "A scene used only for testing"],
                0,
                "It runs once, makes the persistent objects, and moves on. It's usually called Boot and is first on the scene list."),
            new QuizQuestion(
                "Why make the game session in Boot rather than in the title scene?",
                null,
                ["The title loads again whenever the player goes back to the menu, which would make another session; Boot loads once", "Boot loads faster", "The title scene can't hold scripts", "Unity only allows DontDestroyOnLoad in the first scene"],
                0,
                "A scene that loads more than once makes its objects more than once. Boot is loaded once, at the start."),
            new QuizQuestion(
                "You press Play with the Title scene open. Why is there no session?",
                null,
                ["Play plays the open scene, so Boot never ran", "Sessions only exist in built games", "The title destroys it", "DontDestroyOnLoad doesn't work in the Editor"],
                0,
                "In the Editor, Play starts in the open scene, not the first on the list. Open Boot first, or let the title load Boot when it finds no session."),
            new QuizQuestion(
                "Where must Boot be on the scene list?",
                null,
                ["First, so the built game starts there", "Last, so it loads after everything else", "Anywhere: its name makes it run first", "Nowhere: Boot doesn't need to be on the list"],
                0,
                "The built game starts with the first scene on the list. The name Boot means nothing to Unity."),
            new QuizQuestion(
                "What belongs in Boot?",
                null,
                ["What the whole game needs for as long as it runs, such as the session and the settings", "Every game object in the game", "The town's shopkeepers", "The title screen's text"],
                0,
                "Boot is for things that live as long as the game. Things that belong to one place stay in that place's scene."),
        ],
        RecapCards =
        [
            new RecapCard("5.6.7.c1", "What is a bootstrap scene?", "The first scene a game loads, usually called Boot: it makes what the whole game needs, as persistent objects, then loads the title screen."),
            new RecapCard("5.6.7.c2", "Why does a bootstrap scene stop second sessions appearing?", "Nothing loads Boot again, so the objects it makes are made once. The title can load as often as it likes."),
            new RecapCard("5.6.7.c3", "How do you start the game properly in the Editor?", "Open Boot before pressing Play, as Play plays the open scene. Or let a scene that finds no session load Boot itself."),
        ],
    };

    private static LessonContent ProjectFromTheTitleToTheFirstRoom() => new()
    {
        LessonId = "5.6.8",
        Concept = """
            **What you'll build:** the start of Emberfall, as Unity games start. A Boot scene makes a game session that outlives every scene, holding the hero's name and gold, and hears each scene load. Then the title screen greets the hero, waits a moment, and opens the first room, the Old Cellar, where rats come out of the dark: copies of a Cellar Rat prefab, and one Giant Rat, the Cellar Rat changed. It uses the whole unit: prefabs, Instantiate, a variant's idea, scenes, LoadScene and sceneLoaded, DontDestroyOnLoad, and a bootstrap scene.

            **A sample run:**

            ```text
            Scene loaded: Boot
            Emberfall is waking up.
            Game session ready: Ayla, 10 gold.
            Scene loaded: Title
            == EMBERFALL ==
            Welcome, Ayla.
            Scene loaded: Cellar
            Ayla climbs down into the Old Cellar.
            Cellar Rat 1 squeaks in the dark: 12 health.
            Cellar Rat 2 squeaks in the dark: 12 health.
            Giant Rat bares its teeth: 30 health.
            3 rats block the way. Ayla grips her bow.
            ```

            Between `Welcome, Ayla.` and the cellar, the title stays up for 1.25 seconds of game time. Nothing is printed while it waits.

            **The plan:**

            1. Boot: a game session that's kept, and a loader that checks it's there.
            2. The title: Boot loads it, and it greets the hero from the session, loading Boot itself if there's no session.
            3. The session hears every scene load.
            4. The first room: the title waits, then loads the Cellar, where the hero climbs down.
            5. Rats: a Cellar Rat prefab, copied into the cellar.
            6. A Giant Rat, made from the Cellar Rat's recipe with two values changed, and a last line counting the rats.

            Each step is an exercise, and each starts from your code for the step before, with the comment `// Emberfall: from the title to the first room` at the top. Then the PC tasks build the same three scenes in Emberfall's Unity project, with the Giant Rat as a real prefab variant, play them from Boot, and commit them to Git.
            """,
        UnderTheHood = """
            **Build in the order the game runs.** Boot runs first, so it's built first, and the session first of all, because every later scene leans on it. Each step adds one link in the chain and is run before the next is written: when the title greets Ayla, you know Boot, the session and the load all work, so if the cellar then goes wrong, the mistake is in the cellar.

            **Check the ways in.** A scene that needs the session can be reached the right way, from Boot, or the wrong way, by pressing Play with it open. Once a step works, try the wrong way too: change the set-up lines to load Title, or Cellar, first. Each scene that needs the session loads Boot itself, so the game still comes out right.

            **Rules in one place.** The rats' numbers live in one method, MakeRat, and the giant only says how it differs: change the Cellar Rat's health there, and the giant's other values follow, as a variant follows its base at your PC. The cellar knows nothing about rats but their prefabs, which come in through reference fields, as they would from the Inspector.

            **What comes next.** The session holds only a name and some gold for now. Unit 5.7 moves monsters' numbers into assets of their own, and unit 5.9 puts the title and the cellar on screen with Unity UI, in place of the Console window.
            """,
        Examples =
        [
            new WorkedExample(
                "A watchtower that keeps a log",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                Sentry sentryPrefab = GameObject.CreatePrefab("Sentry").AddComponent<Sentry>();
                SceneManager.AddScene("Boot", BuildBoot);
                SceneManager.AddScene("Watchtower", BuildWatchtower);
                SceneManager.LoadScene("Boot");
                Application.Run();

                void BuildBoot()
                {
                    new GameObject("Watch Log").AddComponent<WatchLog>();
                    new GameObject("Boot Loader").AddComponent<BootLoader>();
                }

                void BuildWatchtower()
                {
                    Tower tower = new GameObject("Watchtower").AddComponent<Tower>();
                    tower.SentryPrefab = sentryPrefab;
                }

                public class WatchLog : MonoBehaviour
                {
                    public static WatchLog? Instance { get; private set; }

                    void Awake()
                    {
                        if (Instance != null)
                        {
                            Destroy(gameObject);
                            return;
                        }

                        Instance = this;
                        DontDestroyOnLoad(gameObject);
                    }

                    void OnEnable()
                    {
                        SceneManager.sceneLoaded += OnSceneLoaded;
                    }

                    void OnDisable()
                    {
                        SceneManager.sceneLoaded -= OnSceneLoaded;
                    }

                    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                    {
                        Debug.Log($"Log: {scene.name}");
                    }
                }

                public class BootLoader : MonoBehaviour
                {
                    void Start()
                    {
                        SceneManager.LoadScene("Watchtower");
                    }
                }

                public class Sentry : MonoBehaviour
                {
                    public string Post = "the gate";
                }

                public class Tower : MonoBehaviour
                {
                    public Sentry? SentryPrefab;

                    void Start()
                    {
                        if (SentryPrefab == null)
                        {
                            Debug.LogError($"{name} has no sentry prefab. Link one in the Inspector.");
                            return;
                        }

                        string[] posts = ["the gate", "the wall"];
                        foreach (string post in posts)
                        {
                            Sentry sentry = Instantiate(SentryPrefab, transform);
                            sentry.Post = post;
                            Debug.Log($"A sentry takes {sentry.Post}.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Log: Boot
                Log: Watchtower
                A sentry takes the gate.
                A sentry takes the wall.
                ```

                The project's shape, smaller: a Boot scene that makes a persistent log and moves on, a log that hears each scene load, and a second scene whose script copies a prefab. The log hears Boot itself, as its OnEnable runs while Boot is built. Each sentry is a copy with one value changed after it's made.

                **Try this:** load Watchtower first in the set-up lines. There's no log, so no `Log:` lines: nothing in the tower checks for it, which is what the project's scenes do.
                """),
            new WorkedExample(
                "A title that waits",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Title", BuildTitle);
                SceneManager.AddScene("Harbour", BuildHarbour);
                SceneManager.LoadScene("Title");
                Application.Run();

                void BuildTitle()
                {
                    new GameObject("Title Screen").AddComponent<TitleCard>();
                }

                void BuildHarbour()
                {
                    new GameObject("Harbour Master").AddComponent<Greeter>();
                }

                public class TitleCard : MonoBehaviour
                {
                    private const float ShowFor = 0.75f;

                    private float _leaveAt;

                    void Start()
                    {
                        Debug.Log($"{Time.time:F2}s: THE GREY COAST");
                        _leaveAt = Time.time + ShowFor;
                    }

                    void Update()
                    {
                        if (Time.time >= _leaveAt)
                        {
                            enabled = false;
                            SceneManager.LoadScene("Harbour");
                        }
                    }
                }

                public class Greeter : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{Time.time:F2}s: The {name} waves from the quay.");
                    }
                }
                """,
                """
                This prints:

                ```text
                0.00s: THE GREY COAST
                0.80s: The Harbour Master waves from the quay.
                ```

                A title card that stays up for a while, using a timer in Update (lesson 5.4.4), then loads the first place. The first frame at or past 0.75 seconds is at 0.77, when the load is asked for; the harbour's Start runs a frame later. `enabled = false` makes sure the load is asked for only once.

                **Try this:** set ShowFor to 2. The harbour master waves at 2.03 seconds.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Monster ratPrefab = MakeRat("Cellar Rat");
                Monster giantPrefab = MakeRat("Giant Rat");
                giantPrefab.Health = 30;
                Monster giant = Object.Instantiate(giantPrefab);
                Debug.Log($"{giant.name}: {giant.Health}, {giant.Cry}");

                Monster MakeRat(string prefabName)
                {
                    Monster rat = GameObject.CreatePrefab(prefabName).AddComponent<Monster>();
                    rat.Health = 12;
                    rat.Cry = "squeaks";
                    return rat;
                }

                public class Monster : MonoBehaviour
                {
                    public int Health = 10;
                    public string Cry = "growls";
                }
                """,
                "What does this print?",
                ["Giant Rat(Clone): 30, squeaks", "Giant Rat: 30, squeaks", "Giant Rat(Clone): 12, squeaks", "Giant Rat(Clone): 30, growls"],
                0,
                "The giant prefab starts from the rat's recipe, 12 and squeaks, then changes its Health to 30. The copy gets both serialized values, and Unity's (Clone) on its name."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Sharpen.Engine.SceneManagement;

                SceneManager.AddScene("Boot", BuildBoot);
                SceneManager.AddScene("Title", BuildTitle);
                SceneManager.LoadScene("Boot");
                Application.Run();

                void BuildBoot()
                {
                    new GameObject("Session").AddComponent<Session>();
                    new GameObject("Loader").AddComponent<Loader>();
                }

                void BuildTitle()
                {
                    new GameObject("Title");
                }

                public class Session : MonoBehaviour
                {
                    void Awake()
                    {
                        DontDestroyOnLoad(gameObject);
                    }

                    void OnEnable()
                    {
                        SceneManager.sceneLoaded += OnSceneLoaded;
                    }

                    void OnDisable()
                    {
                        SceneManager.sceneLoaded -= OnSceneLoaded;
                    }

                    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                    {
                        Debug.Log(scene.name);
                    }
                }

                public class Loader : MonoBehaviour
                {
                    void Start()
                    {
                        SceneManager.LoadScene("Title");
                    }
                }
                """,
                "What does this print?",
                ["Boot, then Title", "Title", "Boot", "Nothing, because the session subscribes too late"],
                0,
                "The session subscribes in OnEnable while Boot is being built, so it hears Boot load, and it's kept, so it hears Title load too."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.6.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: Boot and the game session",
                Prompt = """
                    Start from an empty file. Write the comment `// Emberfall: from the title to the first room`, then a scene called `Boot`, made by a method `BuildBoot`, and load it before the game plays. Boot holds two game objects: `Game Session`, with a `GameSession` script, and `Boot Loader`, with a `BootLoader` script.

                    GameSession is a persistent object reached through a static `Instance`, with the check in Awake for a second one (lesson 5.6.6), private serialized fields `_heroName` (`"Ayla"`) and `_gold` (10), and read-only properties `HeroName` and `Gold`. BootLoader's Start logs `Emberfall is waking up.`, then logs an error and returns if there's no session, and otherwise logs what the session holds:

                    ```text
                    Emberfall is waking up.
                    Game session ready: Ayla, 10 gold.
                    ```
                    """,
                ExpectedOutput = "Emberfall is waking up.\nGame session ready: Ayla, 10 gold.",
                MustContain = ["// Emberfall: from the title to the first room", "SceneManager.AddScene(\"Boot\", BuildBoot);", "SceneManager.LoadScene(\"Boot\");", "public static GameSession? Instance { get; private set; }", "if (Instance != null)", "DontDestroyOnLoad(gameObject);", "[SerializeField] private int _gold = 10;", "GameSession.Instance"],
                MustNotContain = ["10 gold", "ready: Ayla"],
                Hint = "Lesson 5.6.7's first example has this shape. The second log is `$\"Game session ready: {session.HeroName}, {session.Gold} gold.\"`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the title",
                Prompt = """
                    Add a `Title` scene, made by `BuildTitle`, holding a `Title Screen` with a `TitleScreen` script, and make BootLoader load Title after its last log. TitleScreen's Start copies the session into a variable; if there's none, it logs the warning `No game session yet: loading Boot first.`, loads Boot and returns. Otherwise it logs the title and a welcome:

                    ```text
                    Emberfall is waking up.
                    Game session ready: Ayla, 10 gold.
                    == EMBERFALL ==
                    Welcome, Ayla.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "Emberfall is waking up.\nGame session ready: Ayla, 10 gold.\n== EMBERFALL ==\nWelcome, Ayla.",
                MustContain = ["SceneManager.AddScene(\"Title\", BuildTitle);", "SceneManager.LoadScene(\"Title\");", "Debug.LogWarning(\"No game session yet: loading Boot first.\");", "{session.HeroName}"],
                MustNotContain = ["Welcome, Ayla"],
                Hint = "The title's fallback is lesson 5.6.7's third example. The welcome reads `{session.HeroName}`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the session hears every scene",
                Prompt = """
                    Make the session hear every scene load. GameSession subscribes a method `OnSceneLoaded(Scene scene, LoadSceneMode mode)` to SceneManager.sceneLoaded in OnEnable, unsubscribes it in OnDisable, and logs `Scene loaded: ` and the scene's name. It hears Boot too, as its OnEnable runs while Boot is being built:

                    ```text
                    Scene loaded: Boot
                    Emberfall is waking up.
                    Game session ready: Ayla, 10 gold.
                    Scene loaded: Title
                    == EMBERFALL ==
                    Welcome, Ayla.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
                ExpectedOutput = "Scene loaded: Boot\nEmberfall is waking up.\nGame session ready: Ayla, 10 gold.\nScene loaded: Title\n== EMBERFALL ==\nWelcome, Ayla.",
                MustContain = ["SceneManager.sceneLoaded += OnSceneLoaded;", "SceneManager.sceneLoaded -= OnSceneLoaded;", "private void OnSceneLoaded(Scene scene, LoadSceneMode mode)"],
                MustNotContain = ["Scene loaded: Boot", "Scene loaded: Title"],
                Hint = "Three methods in GameSession, after Awake: OnEnable with `+=`, OnDisable with `-=`, and the handler, logging `$\"Scene loaded: {scene.name}\"`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.8.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the first room",
                Prompt = """
                    Add the first room: a `Cellar` scene, made by `BuildCellar`, holding a game object called `Old Cellar` with a `CellarRoom` script. CellarRoom's Start makes the same session check as the title, then logs the hero climbing down into the room, by its name.

                    The title stays up a while first: give TitleScreen a constant `ShowFor` of 1.25 seconds and a private `_leaveAt`, set in Start after the welcome, and an Update that sets `enabled = false` and loads the Cellar once Time.time reaches it. Add `enabled = false;` to the title's no-session branch too, before it loads Boot, so its Update can't also ask for the Cellar:

                    ```text
                    Scene loaded: Boot
                    Emberfall is waking up.
                    Game session ready: Ayla, 10 gold.
                    Scene loaded: Title
                    == EMBERFALL ==
                    Welcome, Ayla.
                    Scene loaded: Cellar
                    Ayla climbs down into the Old Cellar.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                        }
                    }
                    """,
                ExpectedOutput = "Scene loaded: Boot\nEmberfall is waking up.\nGame session ready: Ayla, 10 gold.\nScene loaded: Title\n== EMBERFALL ==\nWelcome, Ayla.\nScene loaded: Cellar\nAyla climbs down into the Old Cellar.",
                MustContain = ["SceneManager.AddScene(\"Cellar\", BuildCellar);", "private const float ShowFor = 1.25f;", "_leaveAt = Time.time + ShowFor;", "Time.time >= _leaveAt", "enabled = false;", "SceneManager.LoadScene(\"Cellar\");"],
                MustNotContain = ["climbs down into the Old Cellar"],
                Hint = "The title's timer is lesson 5.6.5's: note when to leave in Start, check in Update. The cellar's log is `$\"{session.HeroName} climbs down into the {name}.\"`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.AddScene("Cellar", BuildCellar);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    void BuildCellar()
                    {
                        new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        private const float ShowFor = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                enabled = false;
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                            _leaveAt = Time.time + ShowFor;
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                enabled = false;
                                SceneManager.LoadScene("Cellar");
                            }
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log($"{session.HeroName} climbs down into the {name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: rats from a prefab",
                Prompt = """
                    Now the rats. Add a `Monster` script with public fields `Health`, starting at 10, and `Cry`, starting at `"growls"`, and a method among the top-level statements, `Monster MakeRat(string prefabName)`, that makes a prefab with a Monster, sets its Health to 12 and its Cry to `"squeaks"`, and gives back the Monster. Make the `Cellar Rat` prefab with it first of all, in the set-up lines.

                    CellarRoom gets a public reference field `RatPrefab` and a public `RatCount`, starting at 1, which BuildCellar links and sets to 2. After the session check, Start logs an error and returns if there's no rat prefab; after the climbing line, it makes RatCount copies under itself, names them after the prefab with a number, and logs each:

                    ```text
                    Scene loaded: Boot
                    Emberfall is waking up.
                    Game session ready: Ayla, 10 gold.
                    Scene loaded: Title
                    == EMBERFALL ==
                    Welcome, Ayla.
                    Scene loaded: Cellar
                    Ayla climbs down into the Old Cellar.
                    Cellar Rat 1 squeaks in the dark: 12 health.
                    Cellar Rat 2 squeaks in the dark: 12 health.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.AddScene("Cellar", BuildCellar);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    void BuildCellar()
                    {
                        new GameObject("Old Cellar").AddComponent<CellarRoom>();
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        private const float ShowFor = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                enabled = false;
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                            _leaveAt = Time.time + ShowFor;
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                enabled = false;
                                SceneManager.LoadScene("Cellar");
                            }
                        }
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log($"{session.HeroName} climbs down into the {name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Scene loaded: Boot\nEmberfall is waking up.\nGame session ready: Ayla, 10 gold.\nScene loaded: Title\n== EMBERFALL ==\nWelcome, Ayla.\nScene loaded: Cellar\nAyla climbs down into the Old Cellar.\nCellar Rat 1 squeaks in the dark: 12 health.\nCellar Rat 2 squeaks in the dark: 12 health.",
                MustContain = ["public class Monster : MonoBehaviour", "public int Health = 10;", "public string Cry = \"growls\";", "Monster MakeRat(string prefabName)", "GameObject.CreatePrefab(prefabName)", "public Monster? RatPrefab;", "public int RatCount = 1;", ".RatCount = 2;", "Instantiate(RatPrefab, transform)"],
                MustNotContain = ["Cellar Rat 1", "12 health"],
                Hint = "The prefab must exist before any scene's method uses it, so its line comes before the AddScene lines. Each copy's name is `$\"{RatPrefab.name} {i}\"`.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    Monster ratPrefab = MakeRat("Cellar Rat");
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.AddScene("Cellar", BuildCellar);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    Monster MakeRat(string prefabName)
                    {
                        Monster rat = GameObject.CreatePrefab(prefabName).AddComponent<Monster>();
                        rat.Health = 12;
                        rat.Cry = "squeaks";
                        return rat;
                    }

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    void BuildCellar()
                    {
                        CellarRoom room = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                        room.RatPrefab = ratPrefab;
                        room.RatCount = 2;
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        private const float ShowFor = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                enabled = false;
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                            _leaveAt = Time.time + ShowFor;
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                enabled = false;
                                SceneManager.LoadScene("Cellar");
                            }
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public int Health = 10;
                        public string Cry = "growls";
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Monster? RatPrefab;
                        public int RatCount = 1;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            if (RatPrefab == null)
                            {
                                Debug.LogError($"{name} has no rat prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{session.HeroName} climbs down into the {name}.");
                            for (int i = 1; i <= RatCount; i++)
                            {
                                Monster rat = Instantiate(RatPrefab, transform);
                                rat.name = $"{RatPrefab.name} {i}";
                                Debug.Log($"{rat.name} {rat.Cry} in the dark: {rat.Health} health.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.6.8.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: the Giant Rat",
                Prompt = """
                    Last, the Giant Rat: a second prefab made by MakeRat, called `Giant Rat`, with its Health changed to 30 and its Cry to `"bares its teeth"`, as a variant changes its base. CellarRoom gets a public `GiantRatPrefab`, which BuildCellar links; its prefab check covers both prefabs, and after the cellar rats it makes one giant under itself, named after its prefab, logs it, and logs how many rats there are, with childCount:

                    ```text
                    Scene loaded: Boot
                    Emberfall is waking up.
                    Game session ready: Ayla, 10 gold.
                    Scene loaded: Title
                    == EMBERFALL ==
                    Welcome, Ayla.
                    Scene loaded: Cellar
                    Ayla climbs down into the Old Cellar.
                    Cellar Rat 1 squeaks in the dark: 12 health.
                    Cellar Rat 2 squeaks in the dark: 12 health.
                    Giant Rat bares its teeth: 30 health.
                    3 rats block the way. Ayla grips her bow.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    Monster ratPrefab = MakeRat("Cellar Rat");
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.AddScene("Cellar", BuildCellar);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    Monster MakeRat(string prefabName)
                    {
                        Monster rat = GameObject.CreatePrefab(prefabName).AddComponent<Monster>();
                        rat.Health = 12;
                        rat.Cry = "squeaks";
                        return rat;
                    }

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    void BuildCellar()
                    {
                        CellarRoom room = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                        room.RatPrefab = ratPrefab;
                        room.RatCount = 2;
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        private const float ShowFor = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                enabled = false;
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                            _leaveAt = Time.time + ShowFor;
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                enabled = false;
                                SceneManager.LoadScene("Cellar");
                            }
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public int Health = 10;
                        public string Cry = "growls";
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Monster? RatPrefab;
                        public int RatCount = 1;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            if (RatPrefab == null)
                            {
                                Debug.LogError($"{name} has no rat prefab. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{session.HeroName} climbs down into the {name}.");
                            for (int i = 1; i <= RatCount; i++)
                            {
                                Monster rat = Instantiate(RatPrefab, transform);
                                rat.name = $"{RatPrefab.name} {i}";
                                Debug.Log($"{rat.name} {rat.Cry} in the dark: {rat.Health} health.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Scene loaded: Boot\nEmberfall is waking up.\nGame session ready: Ayla, 10 gold.\nScene loaded: Title\n== EMBERFALL ==\nWelcome, Ayla.\nScene loaded: Cellar\nAyla climbs down into the Old Cellar.\nCellar Rat 1 squeaks in the dark: 12 health.\nCellar Rat 2 squeaks in the dark: 12 health.\nGiant Rat bares its teeth: 30 health.\n3 rats block the way. Ayla grips her bow.",
                MustContain = ["Monster giantRatPrefab = MakeRat(\"Giant Rat\");", "giantRatPrefab.Health = 30;", "giantRatPrefab.Cry = \"bares its teeth\";", "public Monster? GiantRatPrefab;", "Instantiate(GiantRatPrefab, transform)", "transform.childCount"],
                MustNotContain = ["3 rats", "30 health"],
                Hint = "The check becomes `if (RatPrefab == null || GiantRatPrefab == null)`. The giant's line is `$\"{giant.name} {giant.Cry}: {giant.Health} health.\"`, and the last counts the cellar's children.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    Monster ratPrefab = MakeRat("Cellar Rat");
                    Monster giantRatPrefab = MakeRat("Giant Rat");
                    giantRatPrefab.Health = 30;
                    giantRatPrefab.Cry = "bares its teeth";
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.AddScene("Cellar", BuildCellar);
                    SceneManager.LoadScene("Boot");
                    Application.Run();

                    Monster MakeRat(string prefabName)
                    {
                        Monster rat = GameObject.CreatePrefab(prefabName).AddComponent<Monster>();
                        rat.Health = 12;
                        rat.Cry = "squeaks";
                        return rat;
                    }

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    void BuildCellar()
                    {
                        CellarRoom room = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                        room.RatPrefab = ratPrefab;
                        room.GiantRatPrefab = giantRatPrefab;
                        room.RatCount = 2;
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        private const float ShowFor = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                enabled = false;
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                            _leaveAt = Time.time + ShowFor;
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                enabled = false;
                                SceneManager.LoadScene("Cellar");
                            }
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public int Health = 10;
                        public string Cry = "growls";
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Monster? RatPrefab;
                        public Monster? GiantRatPrefab;
                        public int RatCount = 1;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            if (RatPrefab == null || GiantRatPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a rat prefab. Link both in the Inspector.");
                                return;
                            }

                            Debug.Log($"{session.HeroName} climbs down into the {name}.");
                            for (int i = 1; i <= RatCount; i++)
                            {
                                Monster rat = Instantiate(RatPrefab, transform);
                                rat.name = $"{RatPrefab.name} {i}";
                                Debug.Log($"{rat.name} {rat.Cry} in the dark: {rat.Health} health.");
                            }

                            Monster giant = Instantiate(GiantRatPrefab, transform);
                            giant.name = GiantRatPrefab.name;
                            Debug.Log($"{giant.name} {giant.Cry}: {giant.Health} health.");
                            Debug.Log($"{transform.childCount} rats block the way. {session.HeroName} grips her bow.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.6.8.pc1",
                Title = "Boot, Title and the game session",
                Steps = """
                    1. Open Emberfall from Unity Hub. In the Project window, click Assets.
                    2. Make three MonoBehaviour Scripts, GameSession, BootLoader and TitleScreen, and give each the code below: your step 6 classes, as Unity has them, with no ? on the types. Save them, switch to Unity, and check the Console window has no red errors.
                    3. In Assets/Scenes, make two new scenes, Boot and Title, as in lesson 5.6.4.
                    4. Open Boot. Make an empty game object called Game Session with the GameSession script, and another called Boot Loader with the BootLoader script. Save the scene.
                    5. Open Title. Make an empty game object called Title Screen with the TitleScreen script. Save the scene.

                    ```
                    using UnityEngine;
                    using UnityEngine.SceneManagement;

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;
                    using UnityEngine.SceneManagement;

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;
                    using UnityEngine.SceneManagement;

                    public class TitleScreen : MonoBehaviour
                    {
                        private const float ShowFor = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            GameSession session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                enabled = false;
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                            _leaveAt = Time.time + ShowFor;
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                enabled = false;
                                SceneManager.LoadScene("Cellar");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets holds GameSession, BootLoader and TitleScreen, beside your earlier scripts, and the Console window has no red errors. Assets/Scenes holds Boot, Title and FirstScene. Boot's Hierarchy lists Game Session and Boot Loader, and Title's lists Title Screen, each beside anything Unity's template put in a new scene.
                    """,
                Troubleshooting = """
                    - An error about `GameSession?` or `session?`: you copied the phone's version. In Unity the types have no ?.
                    - `The type or namespace name 'Scene' could not be found`: a script is missing `using UnityEngine.SceneManagement;`.
                    - You made them in Practice: close it, open Emberfall, and make them there. Practice has a BootLoader of its own, from lesson 5.6.7, which stays where it is.
                    """,
            },
            new PcTask
            {
                Id = "5.6.8.pc2",
                Title = "The Old Cellar and its rats",
                Steps = """
                    1. Make two MonoBehaviour Scripts, Monster and CellarRoom, with the code below. In Unity, the cellar's links are private serialized fields, and its RatCount starts at 2, where the phone's set-up lines set it.
                    2. Make a new scene called Cellar in Assets/Scenes, and open it. Make an empty game object called Old Cellar with the CellarRoom script.
                    3. In the Project window, right-click Assets, choose Create > Folder, and name it Prefabs.
                    4. Choose GameObject > Create Empty, name it Cellar Rat, and add the Monster script. Set its Health to 12 and its Cry to squeaks. Drag it into the Prefabs folder, then delete Cellar Rat from the Hierarchy: the cellar makes its own copies.
                    5. Right-click the Cellar Rat prefab, choose Create > Prefab Variant, and rename the variant Giant Rat. Double-click it, set Health to 30 and Cry to bares its teeth, and click the back arrow.
                    6. Click Old Cellar. Drag Cellar Rat from the Prefabs folder onto Rat Prefab, and Giant Rat onto Giant Rat Prefab. Save the scene.

                    ```
                    using UnityEngine;

                    public class Monster : MonoBehaviour
                    {
                        public int Health = 10;
                        public string Cry = "growls";
                    }
                    ```

                    ```
                    using UnityEngine;
                    using UnityEngine.SceneManagement;

                    public class CellarRoom : MonoBehaviour
                    {
                        [SerializeField] private Monster _ratPrefab;
                        [SerializeField] private Monster _giantRatPrefab;
                        [SerializeField] private int _ratCount = 2;

                        void Start()
                        {
                            GameSession session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            if (_ratPrefab == null || _giantRatPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a rat prefab. Link both in the Inspector.");
                                return;
                            }

                            Debug.Log($"{session.HeroName} climbs down into the {name}.");
                            for (int i = 1; i <= _ratCount; i++)
                            {
                                Monster rat = Instantiate(_ratPrefab, transform);
                                rat.name = $"{_ratPrefab.name} {i}";
                                Debug.Log($"{rat.name} {rat.Cry} in the dark: {rat.Health} health.");
                            }

                            Monster giant = Instantiate(_giantRatPrefab, transform);
                            giant.name = _giantRatPrefab.name;
                            Debug.Log($"{giant.name} {giant.Cry}: {giant.Health} health.");
                            Debug.Log($"{transform.childCount} rats block the way. {session.HeroName} grips her bow.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Prefabs folder holds Cellar Rat, with a blue cube icon, and Giant Rat, with the variant's icon, a blue cube with one hashed side. In Giant Rat's prefab editing mode, Health 30 and Cry show in bold: they're its overrides of the Cellar Rat. Old Cellar's Inspector shows Rat Prefab as Cellar Rat (Monster), Giant Rat Prefab as Giant Rat (Monster), and Rat Count 2.
                    """,
                Troubleshooting = """
                    - Cellar Rat won't drop onto Rat Prefab: the box wants a Monster, so the prefab needs the Monster script. Open the prefab and add it.
                    - Giant Rat says 12 health: you set 30 on a copy in a scene, not in the variant. Open the variant from the Prefabs folder and set it there.
                    - Rat Count isn't 2: it was changed in the Inspector, and the scene's value beats the code's (lesson 5.5.8). Type 2 into the box, and save.
                    """,
            },
            new PcTask
            {
                Id = "5.6.8.pc3",
                Title = "Boot first, and play the opening",
                Steps = """
                    1. Choose File > Build Profiles and open the Scene List, as in lesson 5.6.4. Add Boot, Title and Cellar, by dragging them from the Project window if they aren't there, and drag them into that order, Boot first.
                    2. If FirstScene is on the list, clear its tick: it stays in the project, with your earlier work, but the game no longer starts there. Close the window.
                    3. Open Boot and make sure Clear on Play is on. Press Play. Watch the Hierarchy, wait until the cellar has loaded, read the Console window, and stop.
                    4. Open Cellar, press Play, wait for the cellar to come round again, read the Console window, and stop.
                    """,
                Expected = """
                    The Scene List reads Scenes/Boot, Scenes/Title, Scenes/Cellar, from the top. Played from Boot, the Console window shows the sample run's twelve lines, in order, from `Scene loaded: Boot` to `3 rats block the way. Ayla grips her bow.`, with the title's pause of about a second and a quarter before `Scene loaded: Cellar`. The Hierarchy shows Game Session under a DontDestroyOnLoad heading the whole time, and at the end, Cellar's Old Cellar holding Cellar Rat 1, Cellar Rat 2 and Giant Rat. Played from Cellar, the yellow `No game session yet: loading Boot first.` comes first, then the same twelve lines.
                    """,
                Troubleshooting = """
                    - The red `Old Cellar is missing a rat prefab.`: a link wasn't kept. Open Cellar, drag both prefabs onto Old Cellar's boxes again, and save.
                    - A red error says Title or Cellar couldn't be loaded: it isn't on the Scene List, or isn't ticked, or its name differs from the one in the code.
                    - Lines from the old cellar, the torch or the hero sheet appear: FirstScene was loaded. Check Boot is first on the list, and that you pressed Play with Boot open.
                    """,
            },
            new PcTask
            {
                Id = "5.6.8.pc4",
                Title = "Commit and push",
                Steps = """
                    1. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    2. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets ProjectSettings
                    git status
                    git commit -m "Add Boot, Title and Cellar scenes with rat prefabs"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The first git status lists, as untracked, the five scripts, the three scenes and the Prefabs folder, and as modified, a file in ProjectSettings, where Unity keeps the scene list. The second lists all of them under Changes to be committed, each new asset with its .meta file: Unity made a .meta for the Prefabs folder and each prefab too (lesson 5.2.7). git push ends with `main -> main`, and git log --oneline shows the new commit at the top.
                    """,
                Troubleshooting = """
                    - A .cs, .unity or .prefab file is listed without its .meta file: Unity hasn't finished making it. Switch to Unity, wait, and add again.
                    - Nothing in ProjectSettings is listed: the Scene List wasn't saved. Open File > Build Profiles, check the list, and close the window; Unity saves it as you change it.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.6.8.d1",
                Prompt = """
                    Played from the Title scene, this warns twice: the title asks for Boot, but its Update asks for the Cellar in the same frame, so the Cellar opens with no session and warns again before Boot ever runs. Asking for two scenes in one frame is never what you want. Fix the title so that, played from Title, it logs:

                    ```text
                    No game session yet: loading Boot first.
                    Scene loaded: Boot
                    Emberfall is waking up.
                    Game session ready: Ayla, 10 gold.
                    Scene loaded: Title
                    == EMBERFALL ==
                    Welcome, Ayla.
                    Scene loaded: Cellar
                    Ayla climbs down into the Old Cellar.
                    Cellar Rat 1 squeaks in the dark: 12 health.
                    Cellar Rat 2 squeaks in the dark: 12 health.
                    Giant Rat bares its teeth: 30 health.
                    3 rats block the way. Ayla grips her bow.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    Monster ratPrefab = MakeRat("Cellar Rat");
                    Monster giantRatPrefab = MakeRat("Giant Rat");
                    giantRatPrefab.Health = 30;
                    giantRatPrefab.Cry = "bares its teeth";
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.AddScene("Cellar", BuildCellar);
                    SceneManager.LoadScene("Title");
                    Application.Run();

                    Monster MakeRat(string prefabName)
                    {
                        Monster rat = GameObject.CreatePrefab(prefabName).AddComponent<Monster>();
                        rat.Health = 12;
                        rat.Cry = "squeaks";
                        return rat;
                    }

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    void BuildCellar()
                    {
                        CellarRoom room = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                        room.RatPrefab = ratPrefab;
                        room.GiantRatPrefab = giantRatPrefab;
                        room.RatCount = 2;
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        private const float ShowFor = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                            _leaveAt = Time.time + ShowFor;
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                enabled = false;
                                SceneManager.LoadScene("Cellar");
                            }
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public int Health = 10;
                        public string Cry = "growls";
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Monster? RatPrefab;
                        public Monster? GiantRatPrefab;
                        public int RatCount = 1;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            if (RatPrefab == null || GiantRatPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a rat prefab. Link both in the Inspector.");
                                return;
                            }

                            Debug.Log($"{session.HeroName} climbs down into the {name}.");
                            for (int i = 1; i <= RatCount; i++)
                            {
                                Monster rat = Instantiate(RatPrefab, transform);
                                rat.name = $"{RatPrefab.name} {i}";
                                Debug.Log($"{rat.name} {rat.Cry} in the dark: {rat.Health} health.");
                            }

                            Monster giant = Instantiate(GiantRatPrefab, transform);
                            giant.name = GiantRatPrefab.name;
                            Debug.Log($"{giant.name} {giant.Cry}: {giant.Health} health.");
                            Debug.Log($"{transform.childCount} rats block the way. {session.HeroName} grips her bow.");
                        }
                    }
                    """,
                ExpectedOutput = "No game session yet: loading Boot first.\nScene loaded: Boot\nEmberfall is waking up.\nGame session ready: Ayla, 10 gold.\nScene loaded: Title\n== EMBERFALL ==\nWelcome, Ayla.\nScene loaded: Cellar\nAyla climbs down into the Old Cellar.\nCellar Rat 1 squeaks in the dark: 12 health.\nCellar Rat 2 squeaks in the dark: 12 health.\nGiant Rat bares its teeth: 30 health.\n3 rats block the way. Ayla grips her bow.",
                Hint = "When Start returns early, Update still runs that same frame, and _leaveAt is still 0. What stops a script's Update?",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.SceneManagement;

                    // Emberfall: from the title to the first room
                    Monster ratPrefab = MakeRat("Cellar Rat");
                    Monster giantRatPrefab = MakeRat("Giant Rat");
                    giantRatPrefab.Health = 30;
                    giantRatPrefab.Cry = "bares its teeth";
                    SceneManager.AddScene("Boot", BuildBoot);
                    SceneManager.AddScene("Title", BuildTitle);
                    SceneManager.AddScene("Cellar", BuildCellar);
                    SceneManager.LoadScene("Title");
                    Application.Run();

                    Monster MakeRat(string prefabName)
                    {
                        Monster rat = GameObject.CreatePrefab(prefabName).AddComponent<Monster>();
                        rat.Health = 12;
                        rat.Cry = "squeaks";
                        return rat;
                    }

                    void BuildBoot()
                    {
                        new GameObject("Game Session").AddComponent<GameSession>();
                        new GameObject("Boot Loader").AddComponent<BootLoader>();
                    }

                    void BuildTitle()
                    {
                        new GameObject("Title Screen").AddComponent<TitleScreen>();
                    }

                    void BuildCellar()
                    {
                        CellarRoom room = new GameObject("Old Cellar").AddComponent<CellarRoom>();
                        room.RatPrefab = ratPrefab;
                        room.GiantRatPrefab = giantRatPrefab;
                        room.RatCount = 2;
                    }

                    public class GameSession : MonoBehaviour
                    {
                        public static GameSession? Instance { get; private set; }

                        [SerializeField] private string _heroName = "Ayla";
                        [SerializeField] private int _gold = 10;

                        public string HeroName => _heroName;
                        public int Gold => _gold;

                        void Awake()
                        {
                            if (Instance != null)
                            {
                                Destroy(gameObject);
                                return;
                            }

                            Instance = this;
                            DontDestroyOnLoad(gameObject);
                        }

                        void OnEnable()
                        {
                            SceneManager.sceneLoaded += OnSceneLoaded;
                        }

                        void OnDisable()
                        {
                            SceneManager.sceneLoaded -= OnSceneLoaded;
                        }

                        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
                        {
                            Debug.Log($"Scene loaded: {scene.name}");
                        }
                    }

                    public class BootLoader : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Emberfall is waking up.");
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogError($"{name} found no game session. Put one in the Boot scene.");
                                return;
                            }

                            Debug.Log($"Game session ready: {session.HeroName}, {session.Gold} gold.");
                            SceneManager.LoadScene("Title");
                        }
                    }

                    public class TitleScreen : MonoBehaviour
                    {
                        private const float ShowFor = 1.25f;

                        private float _leaveAt;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                enabled = false;
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            Debug.Log("== EMBERFALL ==");
                            Debug.Log($"Welcome, {session.HeroName}.");
                            _leaveAt = Time.time + ShowFor;
                        }

                        void Update()
                        {
                            if (Time.time >= _leaveAt)
                            {
                                enabled = false;
                                SceneManager.LoadScene("Cellar");
                            }
                        }
                    }

                    public class Monster : MonoBehaviour
                    {
                        public int Health = 10;
                        public string Cry = "growls";
                    }

                    public class CellarRoom : MonoBehaviour
                    {
                        public Monster? RatPrefab;
                        public Monster? GiantRatPrefab;
                        public int RatCount = 1;

                        void Start()
                        {
                            GameSession? session = GameSession.Instance;
                            if (session == null)
                            {
                                Debug.LogWarning("No game session yet: loading Boot first.");
                                SceneManager.LoadScene("Boot");
                                return;
                            }

                            if (RatPrefab == null || GiantRatPrefab == null)
                            {
                                Debug.LogError($"{name} is missing a rat prefab. Link both in the Inspector.");
                                return;
                            }

                            Debug.Log($"{session.HeroName} climbs down into the {name}.");
                            for (int i = 1; i <= RatCount; i++)
                            {
                                Monster rat = Instantiate(RatPrefab, transform);
                                rat.name = $"{RatPrefab.name} {i}";
                                Debug.Log($"{rat.name} {rat.Cry} in the dark: {rat.Health} health.");
                            }

                            Monster giant = Instantiate(GiantRatPrefab, transform);
                            giant.name = GiantRatPrefab.name;
                            Debug.Log($"{giant.name} {giant.Cry}: {giant.Health} health.");
                            Debug.Log($"{transform.childCount} rats block the way. {session.HeroName} grips her bow.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is the game session made in Boot, not in the Title or Cellar scene?",
                null,
                ["Boot is loaded once, so the session is made once; the title and the cellar can load again", "Boot loads faster than other scenes", "Only the first scene can call DontDestroyOnLoad", "The Title scene can't hold scripts"],
                0,
                "A scene that loads again makes its objects again. Boot runs once, at the start, so there's only ever one session."),
            new QuizQuestion(
                "Why does the session hear Boot load, though it's made in Boot?",
                null,
                ["Its OnEnable subscribes while Boot is being built, and sceneLoaded is raised after that", "Boot loads twice", "sceneLoaded is raised before Awake", "Because it's a static event"],
                0,
                "Awake and OnEnable run as each game object is made; sceneLoaded comes once the scene is built, then Start."),
            new QuizQuestion(
                "Why does the title's no-session branch set enabled = false before loading Boot?",
                null,
                ["So its Update doesn't run that frame and ask for the Cellar as well", "So Boot loads faster", "Because LoadScene needs the script switched off", "So the warning is shown in yellow"],
                0,
                "Start returning early doesn't stop Update. With _leaveAt still 0, Update would ask for the Cellar in the same frame."),
            new QuizQuestion(
                "At your PC, how is the Giant Rat made?",
                null,
                ["As a prefab variant of the Cellar Rat, overriding Health and Cry", "As a copy of the Cellar Rat prefab, made with Ctrl+D", "By Instantiate while the game plays", "As a second Monster script on the Cellar Rat"],
                0,
                "A variant keeps its base's values except those it overrides, so a later change to the Cellar Rat reaches the giant too. On your phone, MakeRat plays that part."),
        ],
        RecapCards =
        [
            new RecapCard("5.6.8.c1", "In what order are Emberfall's first scenes loaded?", "Boot, first on the scene list, makes the game session and loads Title; Title greets the hero, waits, and loads the Cellar."),
            new RecapCard("5.6.8.c2", "How does a scene that needs the session cope with being played first in the Editor?", "It checks GameSession.Instance; if it's null, it logs a warning and loads Boot, which makes the session and leads back round."),
            new RecapCard("5.6.8.c3", "How do the cellar's rats get into the scene?", "The cellar holds the rat prefabs in reference fields, and its Start copies them with Instantiate, under itself, naming each copy."),
        ],
    };
}
