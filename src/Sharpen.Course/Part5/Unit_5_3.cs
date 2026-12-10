namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.3, GameObjects and components: what a Unity scene is made of, for someone who has finished Parts 1 to 4 and
/// units 5.1 and 5.2. Game objects made with new GameObject and named, seen live in the Hierarchy view on Sharpen's Run
/// screen; components, with scripts as components you wrote and Transform as a built-in one, and gameObject, transform and
/// name from inside a script; parents and children with SetParent, parent, childCount, GetChild and a foreach over a
/// Transform; AddComponent's return value, set up before the game plays, and components added while it runs;
/// GetComponent, which gives null when there's none, and TryGetComponent; [RequireComponent]; SetActive, activeSelf,
/// activeInHierarchy and a script's enabled; Destroy, at the end of the frame or after a delay, with DestroyImmediate
/// only in words; and GameObject.Find, FindAnyObjectByType, Unity tags with CompareTag and FindWithTag, and why a
/// reference you keep is better. It ends with a cellar built of game objects and components, described, searched and
/// emptied, then built in Emberfall's Unity project and committed to Git. Scripts use Start and methods of their own:
/// Awake, Update and the rest wait for unit 5.4, so every game ends by itself after its first frame, unless a delayed
/// Destroy keeps it going until it's done. Every program that logs from more than one script says that Unity promises no
/// order between them; the project has one script that drives the rest. FindFirstObjectByType is only mentioned, as
/// Unity 7 deprecates it. Unity code in PC tasks keeps to C# 9, without nullable annotations, as Unity's own examples do.
/// </summary>
internal static class Unit_5_3
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        EverythingIsAGameObject(),
        ComponentsWhatAThingCanDo(),
        TransformParentsAndChildren(),
        AddingComponents(),
        GetComponentAndTryGetComponent(),
        RequireComponentPartsThatComeTogether(),
        ActiveAndEnabled(),
        DestroyRemovingObjects(),
        FindingObjectsAndWhyToAvoidIt(),
        ProjectTheRoomAndEverythingInIt(),
    ];

    private static LessonContent EverythingIsAGameObject() => new()
    {
        LessonId = "5.3.1",
        Concept = """
            In lesson 5.1.4 you made game objects in the Editor, and in lesson 5.1.6 one line of code made a game object to hold a script. This unit looks at game objects properly, starting with the game object itself.

            Everything in a Unity scene is a game object: the camera, a torch on the wall, the chest in the corner, and the unseen things that only hold a script, such as Emberfall's Startup. Each has a name, which the Hierarchy shows, and a place in the scene.

            **Why you'd want it.** A text game still has things in it. Emberfall's cellar holds a torch, a chest and a rat. When each is a game object, the game can list them, look inside them, switch them off and take them away, and this unit shows how.

            Think of the props in a theatre's store room. Every prop has a label tied to it with its name: Torch, Chest, Rat. A prop with nothing fitted to it yet is still a prop, with a label and a place on a shelf.

            **Making one in code:**

            ```
            using Sharpen.Engine;

            GameObject torch = new GameObject("Torch");
            Debug.Log(torch.name);
            ```

            ```text
            Torch
            ```

            **Piece by piece:**

            - `GameObject` is Unity's class for game objects, so `torch` is a variable that holds one.
            - `new GameObject("Torch")` makes a game object (new, from lesson 2.1.3), and the string is its name. It goes straight into the scene, at the top level of the Hierarchy: you don't add it anywhere. That's why lesson 5.1.6's `new GameObject("Greeter")` worked without a variable.
            - `torch.name` is the game object's name: a string property you can read and change. Unity's own properties start with a small letter, so it's name, not Name.

            **An empty game object.** Torch has nothing added to it yet, so it's an **empty game object**: a game object with nothing added to it, used to group others or to hold a script. In the Editor, GameObject > Create Empty makes one, as does Create Empty in the Hierarchy's + menu. `new GameObject("Torch")` makes exactly the same thing in code.

            **Changing the name.** `torch.name = "Lit Torch";` renames it, and the Hierarchy shows the new name straight away.

            **Names aren't unique.** Two game objects can have the same name. They're still two game objects, and == tells them apart (reference equality, lesson 2.15.1). A name is for people to read, so make it say what the thing is.

            **In a script.** A script can make game objects as the game runs, with the same `new GameObject(...)`. Inside a script, `name` on its own is the name of the game object the script is on; the next lesson shows why.

            **Seeing them on your phone.** When a Sharpen Engine game runs, the bar at the top of the Run screen has a Hierarchy button, with a small tree on it. Tap it, and Sharpen shows the game's scene the way Unity's Hierarchy and Inspector windows do:

            - The top line names the scene, the frame and the game's time, such as `Untitled · frame 1 · 0.0s`. Untitled is the scene Sharpen Engine starts in; unit 5.6 makes scenes of your own.
            - Under it is every game object, one a line, with objects inside others indented under them.
            - Tap a game object, and below the list you see its name and its parts, with their values. The next lesson names those parts.

            On Windows, it's the Hierarchy tab beside Output, in the panel that shows your program's output.

            **Catching a quick game.** The view shows the game as it runs. But a game whose scripts only have Start is over after its first frame, the first small step of the game (unit 5.4 explains frames), which lasts about a thirtieth of a second. That's over before you can tap anything. To look at one, pause it with a breakpoint (lesson 1.6.2), in Sharpen's editor:

            1. Put a breakpoint on the first line inside Start.
            2. Tap Run. The game stops at the breakpoint.
            3. Tap the Hierarchy button. It says it's waiting for the game's next frame.
            4. Tap Continue. The frame finishes, the game sends its scene, and the Hierarchy view shows it. It keeps showing it after the game has ended.

            **The rules:**

            1. `new GameObject("Name")` makes a game object in the scene, with that name.
            2. Keep it in a GameObject variable when you'll use it again.
            3. Read or change its name with `.name`, with a small n.
            4. Log a game object's name, not the game object. `Debug.Log(torch)` logs its name with its type after it: `Torch (Sharpen.Engine.GameObject)` on your phone.

            **Common mistakes:**

            - `torch.Name`, with a capital N: **CS1061**, 'GameObject' does not contain a definition for 'Name'.
            - `new Gameobject("Torch")`, with a small o: **CS0246**, The type or namespace name 'Gameobject' could not be found.
            - Leaving out the quotes, `new GameObject(Torch)`: **CS0103**, The name 'Torch' does not exist in the current context. A name is a string.
            """,
        UnderTheHood = """
            **Two halves of one game object.** In Unity, the GameObject you hold in C# is the smaller half. The real game object lives inside Unity's engine, which is written in C++, and the C# object holds a link to it. `new GameObject` asks the engine to make the real one in the open scene, which is why it's in the Hierarchy without you putting it anywhere. Lesson 5.4.9 shows what happens to the C# half when the real one is destroyed.

            **On your phone.** Sharpen Engine is plain C#, so it has no second half: it keeps a list of every game object in the scene, and `new GameObject` adds the new one to that list. The Hierarchy view is that list, drawn.

            **How the view gets its picture.** While the Hierarchy view is open, Sharpen asks the game for its scene a few times a second. The game answers at the end of its next frame, writing every game object and its parts out as JSON (lesson 4.8.2), and Sharpen draws it. Nothing is written while no one is looking, so the view costs the game nothing when it's closed. That's also why a game paused at a breakpoint makes the view wait: the scene is sent when the frame ends, and the frame ends when you tap Continue.
            """,
        Examples =
        [
            new WorkedExample(
                "Making game objects",
                """
                using Sharpen.Engine;

                GameObject torch = new GameObject("Torch");
                GameObject chest = new GameObject("Chest");

                Debug.Log(torch.name);
                Debug.Log(chest.name);
                """,
                """
                This prints:

                ```text
                Torch
                Chest
                ```

                Each `new GameObject` makes one game object in the scene and gives it a name. The variables keep hold of them, so the last two lines can read their names. Nothing here needs Application.Run: there are no scripts, so there's no game to play, only a scene to build.

                **Try this:** make a third game object called Rat, and log its name.
                """),
            new WorkedExample(
                "A new name",
                """
                using Sharpen.Engine;

                GameObject door = new GameObject("Door");
                Debug.Log($"Before: {door.name}");

                door.name = "Open Door";
                Debug.Log($"After: {door.name}");
                """,
                """
                This prints:

                ```text
                Before: Door
                After: Open Door
                ```

                name is a property you can set as well as read (lesson 2.3.1). Setting it is what typing a new name into the Inspector's name box does, and the Hierarchy shows the new name at once.

                **Try this:** rename the door a second time, to `Broken Door`, and log it again.
                """),
            new WorkedExample(
                "A script that makes game objects",
                """
                using Sharpen.Engine;

                new GameObject("Cellar").AddComponent<CellarBuilder>();
                Application.Run();

                public class CellarBuilder : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"Building the {name}.");
                        string[] things = ["Barrel", "Rat", "Cobweb"];
                        foreach (string thing in things)
                        {
                            GameObject made = new GameObject(thing);
                            Debug.Log($"Made: {made.name}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Building the Cellar.
                Made: Barrel
                Made: Rat
                Made: Cobweb
                ```

                The CellarBuilder script is on a game object called Cellar, so inside it `name` is `Cellar`. Its Start makes a game object for each string in the array while the game is running, just as a Unity script can.

                **See them.** Copy this into the Scratchpad, and put a breakpoint on the line `Debug.Log($"Building the {name}.");`. Tap Run, then the Hierarchy button, then Continue. The Hierarchy view lists Cellar, Barrel, Rat and Cobweb, none of them indented: each one is at the top level of the scene. Tap Barrel to see what it holds.

                **Try this:** add `"Lantern"` to the array. A fourth game object is made and listed.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject rat = new GameObject("Rat");
                rat.name = "Giant Rat";
                Debug.Log(rat.name);
                """,
                "What does this print?",
                ["Giant Rat", "Rat", "Rat, then Giant Rat", "Nothing: a game object needs Application.Run"],
                0,
                "The second line replaces the name before it's logged. A scene with no scripts needs no Application.Run, so Debug.Log runs as the line is reached."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject left = new GameObject("Torch");
                GameObject right = new GameObject("Torch");
                Debug.Log(left.name == right.name);
                Debug.Log(left == right);
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "Nothing: it doesn't compile, because two game objects can't share a name"],
                0,
                "The two names are the same text, so the first is True. But they're two different game objects, so == on the game objects themselves is False."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Smithy").AddComponent<Sign>();
                Application.Run();

                public class Sign : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"Welcome to the {name}.");
                    }
                }
                """,
                "What does this print?",
                ["Welcome to the Smithy.", "Welcome to the Sign.", "Welcome to the .", "Welcome to the Sign (Smithy)."],
                0,
                "Inside a script, name is the name of the game object the script is on, and Sign is on the game object called Smithy."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Add a chest",
                Prompt = """
                    This makes a torch and logs its name. Add a second game object, called `Chest`, kept in a variable called `chest`, and log its name after the torch's:

                    ```text
                    Torch
                    Chest
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    Debug.Log(torch.name);
                    """,
                ExpectedOutput = "Torch\nChest",
                MustContain = ["new GameObject(\"Chest\")", "Debug.Log(chest.name)"],
                MustNotContain = ["Debug.Log(\"Chest\")"],
                Hint = "Copy the two lines that make and log the torch, and change the variable and the name.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    Debug.Log(torch.name);

                    GameObject chest = new GameObject("Chest");
                    Debug.Log(chest.name);
                    """,
            },
            new Exercise
            {
                Id = "5.3.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A campfire, from scratch",
                Prompt = """
                    Write a program that makes a game object called `Campfire`, keeps it in a variable, and logs its name from the game object:

                    ```text
                    Campfire
                    ```
                    """,
                ExpectedOutput = "Campfire",
                MustContain = ["using Sharpen.Engine;", "new GameObject(\"Campfire\")", ".name"],
                MustNotContain = ["Debug.Log(\"Campfire\")"],
                Hint = "Two lines after the using line: one makes the game object and keeps it in a GameObject variable, one logs its .name.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject campfire = new GameObject("Campfire");
                    Debug.Log(campfire.name);
                    """,
            },
            new Exercise
            {
                Id = "5.3.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Rename the door",
                Prompt = """
                    Write a program that makes a game object called `Door` and logs its name. Then change its name to `Broken Door`, and log its name again:

                    ```text
                    Door
                    Broken Door
                    ```
                    """,
                ExpectedOutput = "Door\nBroken Door",
                MustContain = [".name = \"Broken Door\""],
                MustNotContain = ["Debug.Log(\"", "new GameObject(\"Broken Door\")"],
                Hint = "Make one game object, log its name, set its name property to the new string, and log it again.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Door");
                    Debug.Log(door.name);

                    door.name = "Broken Door";
                    Debug.Log(door.name);
                    """,
            },
            new Exercise
            {
                Id = "5.3.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A name in a sentence",
                Prompt = """
                    Log this line, with the well's name taken from the game object:

                    ```text
                    You see an Old Well.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject well = new GameObject("Old Well");
                    """,
                ExpectedOutput = "You see an Old Well.",
                MustContain = ["{well.name}"],
                MustNotContain = ["an Old Well"],
                Hint = "Use a $ string with {well.name} where the name goes.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject well = new GameObject("Old Well");
                    Debug.Log($"You see an {well.name}.");
                    """,
            },
            new Exercise
            {
                Id = "5.3.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a program that makes a game object called `Lantern` and logs its name inside a sentence:

                    ```text
                    The Lantern is ready.
                    ```
                    """,
                ExpectedOutput = "The Lantern is ready.",
                MustContain = ["new GameObject(\"Lantern\")", ".name}"],
                MustNotContain = ["The Lantern is"],
                Hint = "The using line, a GameObject variable made with new, then Debug.Log with a $ string.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject lantern = new GameObject("Lantern");
                    Debug.Log($"The {lantern.name} is ready.");
                    """,
            },
            new Exercise
            {
                Id = "5.3.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The cellar builder",
                Prompt = """
                    Write a program with a script called `CellarBuilder`, on a game object called `Cellar`. Its Start logs a line built from `name`, then makes a game object called `Barrel` and one called `Rat`, logging each one's name as it's made:

                    ```text
                    Building the Cellar.
                    Made: Barrel
                    Made: Rat
                    ```
                    """,
                ExpectedOutput = "Building the Cellar.\nMade: Barrel\nMade: Rat",
                MustContain = ["AddComponent<CellarBuilder>()", "Application.Run();", "{name}", "new GameObject(\"Barrel\")", "new GameObject(\"Rat\")"],
                MustNotContain = ["Building the Cellar", "Made: Barrel", "Made: Rat"],
                Hint = "In Start, `name` is Cellar. Make each game object, keep it in a variable, and log `$\"Made: {barrel.name}\"`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cellar").AddComponent<CellarBuilder>();
                    Application.Run();

                    public class CellarBuilder : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"Building the {name}.");

                            GameObject barrel = new GameObject("Barrel");
                            Debug.Log($"Made: {barrel.name}");

                            GameObject rat = new GameObject("Rat");
                            Debug.Log($"Made: {rat.name}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A row of torches",
                Prompt = """
                    Use a for loop to make four game objects, `Torch 1` to `Torch 4`, adding each to the list. Then log every torch's name from the list, and how many there are, worked out from the list:

                    ```text
                    Torch 1
                    Torch 2
                    Torch 3
                    Torch 4
                    4 torches on the wall.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    List<GameObject> torches = [];
                    """,
                ExpectedOutput = "Torch 1\nTorch 2\nTorch 3\nTorch 4\n4 torches on the wall.",
                MustContain = ["for (", "new GameObject($\"Torch {", "torches.Count"],
                MustNotContain = ["\"Torch 1\"", "4 torches"],
                Hint = "Inside the loop, `torches.Add(new GameObject($\"Torch {i}\"));`. Then a foreach over the list logs each name.",
                Solution = """
                    using Sharpen.Engine;

                    List<GameObject> torches = [];
                    for (int i = 1; i <= 4; i++)
                    {
                        torches.Add(new GameObject($"Torch {i}"));
                    }

                    foreach (GameObject torch in torches)
                    {
                        Debug.Log(torch.name);
                    }

                    Debug.Log($"{torches.Count} torches on the wall.");
                    """,
            },
            new Exercise
            {
                Id = "5.3.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Pitching camp",
                Prompt = """
                    Write a program with a script called `CampBuilder`, on a game object called `Camp`. Its Start splits the text `"Tent;Campfire;Bedroll"` at each `;` and makes a game object for each part, logging `Pitched: ` and its name. Then it renames its own game object to say how many things it pitched, worked out from the parts, and logs the new name:

                    ```text
                    Pitched: Tent
                    Pitched: Campfire
                    Pitched: Bedroll
                    Camp (3 things)
                    ```
                    """,
                ExpectedOutput = "Pitched: Tent\nPitched: Campfire\nPitched: Bedroll\nCamp (3 things)",
                MustContain = ["AddComponent<CampBuilder>()", ".Split(';')", "new GameObject(", "name = $\""],
                MustNotContain = ["Pitched: Tent", "Camp (3", "(3 things)"],
                Hint = "Split gives an array (lesson 1.9.5). Make a game object in a foreach over it. Inside a script, `name = ...;` renames the game object it's on: build the new name from name and the array's Length.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Camp").AddComponent<CampBuilder>();
                    Application.Run();

                    public class CampBuilder : MonoBehaviour
                    {
                        void Start()
                        {
                            string[] parts = "Tent;Campfire;Bedroll".Split(';');
                            foreach (string part in parts)
                            {
                                GameObject thing = new GameObject(part);
                                Debug.Log($"Pitched: {thing.name}");
                            }

                            name = $"{name} ({parts.Length} things)";
                            Debug.Log(name);
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.3.1.pc1",
                Title = "Game objects made while playing",
                Steps = """
                    1. Open Practice from Unity Hub. The Woods scene is open.
                    2. In the Project window, click Assets, choose Assets > Create > Scripting > MonoBehaviour Script, and name it CellarBuilder.
                    3. Open it in your IDE, replace everything in the file with the code below, and save. The array is written the older way, as Unity 6 needs (lesson 5.1.2).
                    4. In Unity, choose GameObject > Create Empty. Name the new game object Cellar, and drag CellarBuilder onto it.
                    5. Press Play. Look at the Hierarchy and the Console window.
                    6. Press Play again to stop, and look at the Hierarchy again. Then save the scene with Ctrl+S.

                    ```
                    using UnityEngine;

                    public class CellarBuilder : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"Building the {name}.");
                            string[] things = new string[] { "Barrel", "Rat", "Cobweb" };
                            foreach (string thing in things)
                            {
                                GameObject made = new GameObject(thing);
                                Debug.Log($"Made: {made.name}");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    While the game plays, the Console window shows `Building the Cellar.`, then `Made: Barrel`, `Made: Rat` and `Made: Cobweb`, and the Hierarchy lists Barrel, Rat and Cobweb at the bottom of Woods, not indented. When you stop, they're gone again: Play mode's changes are undone (lesson 5.1.5). Cellar stays, because you made it in Edit mode.
                    """,
                Troubleshooting = """
                    - Nothing appears in the Console window: check CellarBuilder is on Cellar (its Inspector shows CellarBuilder (Script)) and Start has a capital S.
                    - A red error about the array: you typed `["Barrel", "Rat", "Cobweb"]`. Unity 6 understands C# up to C# 9, so write it as above.
                    - You can't see Barrel, Rat and Cobweb: they're at the bottom of Woods, after everything you made in earlier lessons. Scroll the Hierarchy down while the game plays.
                    """,
            },
            new PcTask
            {
                Id = "5.3.1.pc2",
                Title = "A script that renames its game object",
                Steps = """
                    1. Make a MonoBehaviour Script called Lighter with the code below.
                    2. Choose GameObject > Create Empty, name the game object Torch, and drag Lighter onto it.
                    3. Press Play, and look at the Hierarchy and the Inspector with Torch selected. Press Play again to stop.

                    ```
                    using UnityEngine;

                    public class Lighter : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"You light the {name}.");
                            name = $"Lit {name}";
                            Debug.Log($"It's called {name} now.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `You light the Torch.` and `It's called Lit Torch now.` While the game plays, the Hierarchy and the Inspector's name box say Lit Torch. When you stop, the name goes back to Torch.
                    """,
                Troubleshooting = """
                    - The name doesn't change in the Hierarchy: click Torch in the Hierarchy while playing; it's listed as Lit Torch.
                    - The name stays Lit Torch after stopping: that only happens if you renamed it by hand in Edit mode. Rename it back to Torch.
                    - The Console window shows lines from earlier tasks too: CellarBuilder is still in the scene. That's fine, or turn on Clear on Play (lesson 5.1.7).
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.1.d1",
                Prompt = """
                    This won't build: **CS1061**, 'GameObject' does not contain a definition for 'Name'. Fix it so it logs:

                    ```text
                    Chest
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject chest = new GameObject("Chest");
                    Debug.Log(chest.Name);
                    """,
                ExpectedOutput = "Chest",
                Hint = "Unity's properties start with a small letter.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject chest = new GameObject("Chest");
                    Debug.Log(chest.name);
                    """,
            },
            new DebugDrill
            {
                Id = "5.3.1.d2",
                Prompt = """
                    This should log `A Rat scurries past.`, but it logs `A Rat (Sharpen.Engine.GameObject) scurries past.` Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject rat = new GameObject("Rat");
                    Debug.Log($"A {rat} scurries past.");
                    """,
                ExpectedOutput = "A Rat scurries past.",
                Hint = "The string has the whole game object in it, which comes out as its name and its type. Which property holds only the name?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject rat = new GameObject("Rat");
                    Debug.Log($"A {rat.name} scurries past.");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `new GameObject(\"Torch\")` do?",
                null,
                ["Makes a game object called Torch in the scene", "Makes a script called Torch", "Makes a Torch asset in the Project window", "Nothing, until you add it to the scene"],
                0,
                "The new game object goes straight into the scene, at the top level of the Hierarchy, with the name you gave it."),
            new QuizQuestion(
                "Which line logs the chest's name?",
                "GameObject chest = new GameObject(\"Chest\");",
                ["Debug.Log(chest.name);", "Debug.Log(chest.Name);", "Debug.Log(chest);", "Debug.Log(\"chest\");"],
                0,
                "name, with a small n, is the property that holds the name. Logging the game object itself adds its type after the name."),
            new QuizQuestion(
                "What is an empty game object?",
                null,
                ["A game object with nothing added to it, used to group others or to hold a script", "A game object with no name", "A game object that has been destroyed", "A scene with no game objects in it"],
                0,
                "GameObject > Create Empty makes one in the Editor, and new GameObject(...) makes one in code."),
            new QuizQuestion(
                "Inside a script's Start, what is `name`?",
                null,
                ["The name of the game object the script is on", "The script's class name", "The name of the scene", "The name of the script's file"],
                0,
                "A script reads and changes its game object's name through name."),
            new QuizQuestion(
                "Why might the Hierarchy view on your phone have nothing to show for a game whose scripts only have Start?",
                null,
                ["The game is over after its first frame, before you can look, so you pause it with a breakpoint first", "Sharpen Engine has no Hierarchy", "Start-only scripts don't make game objects", "The view only works on Windows"],
                0,
                "A breakpoint in Start pauses the game. Open the Hierarchy view, tap Continue, and the scene is sent at the end of that frame."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.1.c1", "How do you make a game object in code?", "new GameObject(\"Torch\"), kept in a GameObject variable if you'll use it again. It goes straight into the scene."),
            new RecapCard("5.3.1.c2", "What is an empty game object?", "A game object with nothing added to it, used to group others or to hold a script. GameObject > Create Empty makes one."),
            new RecapCard("5.3.1.c3", "How do you read or change a game object's name?", "With its name property, small n: torch.name, or torch.name = \"Lit Torch\". In a script, name is its game object's name."),
            new RecapCard("5.3.1.c4", "How do you see a running game's objects on your phone?", "The Hierarchy button on the Run screen. For a game with only Start, pause it at a breakpoint first, open the view, then tap Continue."),
        ],
    };

    private static LessonContent ComponentsWhatAThingCanDo() => new()
    {
        LessonId = "5.3.2",
        Concept = """
            A game object on its own is a name and a place, and does nothing. What makes a torch a torch is what's on it.

            A **component** is a part on a game object that gives it data or behaviour, such as its position or a script. A game object is mostly a holder for components.

            **Why you'd want it.** A torch in Emberfall's cellar burns, runs out of oil, and can be picked up: three jobs. Give each job its own component, and each stays small. Change how oil works, and you change one component. Want a lantern that burns oil too? Put the same oil component on it.

            Think of a hero's belt. On its own it holds nothing. Clip a pouch to it, and it carries coins; clip a scabbard, and it carries a sword; clip a lamp, and it lights the way. The belt is the game object, and each thing clipped to it is a component.

            **Two kinds of component:**

            - A **built-in component** is a component that comes with Unity, such as Transform, rather than a script you wrote. Every game object has a Transform from the moment it's made, holding its position and its place in the Hierarchy; lesson 5.3.3 is about it. In Practice, Main Camera has a Camera component too, which is what makes it a camera.
            - A script is a component you wrote. That's what AddComponent's name says: `AddComponent<Greeter>()` adds a component, of type Greeter, to the game object. MonoBehaviour inherits from Unity's Component class, so every script is a component.

            **A game object with three components:**

            ```
            using Sharpen.Engine;

            GameObject torch = new GameObject("Torch");
            torch.AddComponent<Flame>();
            torch.AddComponent<Fuel>();
            Application.Run();

            public class Flame : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log($"{name}: the flame catches.");
                }
            }

            public class Fuel : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log($"{name}: oil for 3 hours.");
                }
            }
            ```

            ```text
            Torch: the flame catches.
            Torch: oil for 3 hours.
            ```

            Torch now holds three components: its Transform, a Flame and a Fuel. Unity's Inspector lists them in that order, and so does the Hierarchy view on your phone when you tap Torch: Transform with its position, then Flame, then Fuel. Each script got its own Start.

            **What a script can reach.** Every component knows the game object it's on. A script inherits three properties from Component for it, all with small letters:

            - `gameObject` is the game object the script is on.
            - `transform` is that game object's Transform.
            - `name` is that game object's name. Every component on a game object shares its name, which is why `name` in a script has meant the game object's name.

            So in Flame, `name`, `gameObject.name` and `transform.name` are all `Torch`.

            **The rules:**

            1. A game object holds components, and every one has a Transform.
            2. A script is a component; AddComponent puts one on a game object.
            3. Give each component one job, and put as many on a game object as it needs.
            4. A component belongs to one game object for its whole life.
            5. Inside a script, gameObject, transform and name reach the game object it's on.
            6. Each script on a game object gets its own Start. Unity doesn't promise which goes first (lesson 5.1.7); Sharpen Engine starts them in the order they were added.

            **Common mistakes:**

            - Writing `GameObject.name` inside a script, with a capital G: **CS0120**, An object reference is required for the non-static field, method, or property. GameObject is the class; gameObject, with a small g, is the game object the script is on.
            - Expecting `name` to be the script's class name. It's always the game object's name.
            - Putting every job in one big script. It works, until you want just one of those jobs somewhere else.
            """,
        UnderTheHood = """
            **The family of classes.** Unity's classes are a family tree (lesson 2.8.1). At the top is Unity's Object. Component inherits from it, and gives every component gameObject, transform and name. Behaviour inherits from Component, adding a switch that lesson 5.3.7 is about, and MonoBehaviour inherits from Behaviour. Transform inherits straight from Component. Your scripts inherit from MonoBehaviour, so they get everything above them.

            **Composition, not a family tree of things.** Unity could have had a Torch class inheriting from LightSource inheriting from Item. Then a lantern that burns but can't be picked up would fit nowhere. Instead, a game object is built from the parts it holds: composition (lesson 2.7.1), and composition over inheritance (lesson 2.19.6). Any mix of components can go on any game object.

            **Where they're shown.** The Inspector always shows the Transform first, and a component you add appears at the bottom. Sharpen Engine keeps the same order in a list, which is the order its Hierarchy view shows them in. `transform` is a shortcut to a game object's Transform, so it's there to use whenever you need it.
            """,
        Examples =
        [
            new WorkedExample(
                "One game object, two jobs",
                """
                using Sharpen.Engine;

                GameObject torch = new GameObject("Torch");
                torch.AddComponent<Flame>();
                torch.AddComponent<Fuel>();
                Application.Run();

                public class Flame : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name}: the flame catches.");
                    }
                }

                public class Fuel : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{name}: oil for 3 hours.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Torch: the flame catches.
                Torch: oil for 3 hours.
                ```

                Two AddComponent lines put two scripts on the same game object, so Torch holds a Transform, a Flame and a Fuel. Each script gets its own Start, and in each, name is the game object's name, Torch. On your phone they start in the order they were added; Unity doesn't promise that, so neither script should count on the other having started.

                **Try this:** put a breakpoint on Flame's Debug.Log line in the Scratchpad, open the Hierarchy view and tap Continue. Tap Torch: its Transform, Flame and Fuel are listed.
                """),
            new WorkedExample(
                "What a script can reach",
                """
                using Sharpen.Engine;

                new GameObject("Brazier").AddComponent<Flame>();
                Application.Run();

                public class Flame : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{GetType().Name} is on {gameObject.name}.");
                        Debug.Log($"{transform.GetType().Name} is on {transform.gameObject.name}.");
                        Debug.Log($"Same game object: {transform.gameObject == gameObject}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Flame is on Brazier.
                Transform is on Brazier.
                Same game object: True
                ```

                GetType().Name gives a class's name (lesson 2.8.9). The script is a Flame, and gameObject is the game object it's on. The script's transform is a component too, of type Transform, and its gameObject is the same Brazier, so == says True. Every component on a game object reaches the same game object.

                **Try this:** add `Debug.Log(transform.name);`. It's Brazier too: components share their game object's name.
                """),
            new WorkedExample(
                "One script, two game objects",
                """
                using Sharpen.Engine;

                new GameObject("North Torch").AddComponent<Flame>();
                new GameObject("South Torch").AddComponent<Flame>();
                Application.Run();

                public class Flame : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"The {name} flickers.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The North Torch flickers.
                The South Torch flickers.
                ```

                One class, two components: each game object gets a Flame of its own (lesson 5.1.6), and each Flame's name is its own game object's name. That's how one script serves every torch in a dungeon.

                **Try this:** add a third torch, called West Torch.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Lantern").AddComponent<Wick>();
                Application.Run();

                public class Wick : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log(name);
                    }
                }
                """,
                "What does this print?",
                ["Lantern", "Wick", "Wick (Lantern)", "Nothing: a component has no name"],
                0,
                "Every component shares its game object's name, so a Wick on a game object called Lantern has the name Lantern."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject chest = new GameObject("Chest");
                chest.AddComponent<Lock>();
                chest.AddComponent<Loot>();

                public class Lock : MonoBehaviour
                {
                }

                public class Loot : MonoBehaviour
                {
                }
                """,
                "How many components does Chest hold?",
                ["3: a Transform, a Lock and a Loot", "2: a Lock and a Loot", "1: the last one added", "0: empty scripts aren't components"],
                0,
                "Every game object starts with a Transform, and each AddComponent adds one more."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the fuel",
                Prompt = """
                    The torch has a Flame, but the Fuel script isn't on anything yet. Put a Fuel on the torch too, after the Flame, so the game logs:

                    ```text
                    Torch: the flame catches.
                    Torch: oil for 3 hours.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    torch.AddComponent<Flame>();
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: the flame catches.");
                        }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: oil for 3 hours.");
                        }
                    }
                    """,
                ExpectedOutput = "Torch: the flame catches.\nTorch: oil for 3 hours.",
                MustContain = ["torch.AddComponent<Fuel>();"],
                Hint = "One more AddComponent line on the same game object, before Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    torch.AddComponent<Flame>();
                    torch.AddComponent<Fuel>();
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: the flame catches.");
                        }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: oil for 3 hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The smithy's sign",
                Prompt = """
                    Write a program with a script called `Sign`, on a game object called `Smithy`. Its Start logs this, with the game object's name taken from `name`:

                    ```text
                    Welcome to the Smithy.
                    ```
                    """,
                ExpectedOutput = "Welcome to the Smithy.",
                MustContain = ["AddComponent<Sign>()", "{name}"],
                MustNotContain = ["the Smithy."],
                Hint = "Inside the script, name is the name of the game object it's on.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Smithy").AddComponent<Sign>();
                    Application.Run();

                    public class Sign : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"Welcome to the {name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The bell's game object",
                Prompt = """
                    Write a program with a script called `Bell`, on a game object called `Bell Tower`. Its Start logs this, reaching the name through `gameObject`:

                    ```text
                    The Bell Tower rings.
                    ```
                    """,
                ExpectedOutput = "The Bell Tower rings.",
                MustContain = ["AddComponent<Bell>()", "gameObject.name"],
                MustNotContain = ["The Bell Tower"],
                Hint = "gameObject, with a small g, is the game object the script is on. Its name goes in the $ string.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bell Tower").AddComponent<Bell>();
                    Application.Run();

                    public class Bell : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {gameObject.name} rings.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.2.e4",
                Tier = ExerciseTier.Core,
                Title = "A second job for the chest",
                Prompt = """
                    The chest has a Lock. Write a second script, `Loot`, whose Start logs the line below, with the chest's name from `name`. Put it on the chest after the Lock, so the game logs:

                    ```text
                    Chest: locked.
                    Chest: 12 gold inside.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject chest = new GameObject("Chest");
                    chest.AddComponent<Lock>();
                    Application.Run();

                    public class Lock : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: locked.");
                        }
                    }
                    """,
                ExpectedOutput = "Chest: locked.\nChest: 12 gold inside.",
                MustContain = ["class Loot : MonoBehaviour", "chest.AddComponent<Loot>();"],
                MustNotContain = ["\"Chest:"],
                Hint = "Loot looks just like Lock, with its own line. Then one more AddComponent on chest.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject chest = new GameObject("Chest");
                    chest.AddComponent<Lock>();
                    chest.AddComponent<Loot>();
                    Application.Run();

                    public class Lock : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: locked.");
                        }
                    }

                    public class Loot : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: 12 gold inside.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a program with one game object, called `Torch`, holding two scripts: `Flame`, whose Start logs `Torch burns.`, and then `Smoke`, whose Start logs `Torch smokes.`. Build both lines from `name`:

                    ```text
                    Torch burns.
                    Torch smokes.
                    ```
                    """,
                ExpectedOutput = "Torch burns.\nTorch smokes.",
                MustContain = ["AddComponent<Flame>()", "AddComponent<Smoke>()", "{name}"],
                MustNotContain = ["Torch burns", "Torch smokes"],
                Hint = "Keep the game object in a variable, and call AddComponent on it twice before Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    torch.AddComponent<Flame>();
                    torch.AddComponent<Smoke>();
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} burns.");
                        }
                    }

                    public class Smoke : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} smokes.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "What's on the rune stone?",
                Prompt = """
                    Write a program with a script called `Inspect`, on a game object called `Rune Stone`. Its Start logs what kind of component it is and what it's on, then the same for its Transform, using `GetType().Name` both times:

                    ```text
                    Inspect is on Rune Stone.
                    Transform is on Rune Stone.
                    ```
                    """,
                ExpectedOutput = "Inspect is on Rune Stone.\nTransform is on Rune Stone.",
                MustContain = ["AddComponent<Inspect>()", "{GetType().Name}", "transform.GetType().Name"],
                MustNotContain = ["Inspect is on", "Transform is on", "Rune Stone."],
                Hint = "GetType().Name is the script's class. transform.GetType().Name is the Transform's. Both are on the game object called name.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Rune Stone").AddComponent<Inspect>();
                    Application.Run();

                    public class Inspect : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{GetType().Name} is on {name}.");
                            Debug.Log($"{transform.GetType().Name} is on {transform.name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Every light in the hall",
                Prompt = """
                    Write a program that keeps three names in an array, `Left Torch`, `Right Torch` and `Altar Candle`, and in a foreach makes a game object for each, with a `Flame` script on it. Flame's Start logs its game object's name:

                    ```text
                    Left Torch is lit.
                    Right Torch is lit.
                    Altar Candle is lit.
                    ```
                    """,
                ExpectedOutput = "Left Torch is lit.\nRight Torch is lit.\nAltar Candle is lit.",
                MustContain = ["foreach", "AddComponent<Flame>()", "{name}"],
                MustNotContain = ["Torch is lit", "Candle is lit"],
                Hint = "Inside the loop, `new GameObject(light).AddComponent<Flame>();`. One Flame class serves all three.",
                Solution = """
                    using Sharpen.Engine;

                    string[] lights = ["Left Torch", "Right Torch", "Altar Candle"];
                    foreach (string light in lights)
                    {
                        new GameObject(light).AddComponent<Flame>();
                    }

                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} is lit.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The campfire's jobs",
                Prompt = """
                    Write a program with one game object, `Campfire`, holding three scripts, added in this order, each with one job:

                    - `Fire` logs that the fire is lit.
                    - `Cooking` keeps two meals in an array, `a rabbit` and `two trout`, and logs a line for each.
                    - `Warmth` has a constant, `Seats`, set to 4, and logs how many heroes can rest.

                    Every line starts with the game object's name, from `name`:

                    ```text
                    Campfire: the fire is lit.
                    Campfire: roasting a rabbit.
                    Campfire: roasting two trout.
                    Campfire: 4 heroes can rest here.
                    ```
                    """,
                ExpectedOutput = "Campfire: the fire is lit.\nCampfire: roasting a rabbit.\nCampfire: roasting two trout.\nCampfire: 4 heroes can rest here.",
                MustContain = ["AddComponent<Fire>()", "AddComponent<Cooking>()", "AddComponent<Warmth>()", "const int Seats = 4;", "{Seats}", "foreach"],
                MustNotContain = ["\"Campfire:", "4 heroes"],
                Hint = "Three small classes, each inheriting MonoBehaviour, each with its own Start. The constant goes in Warmth, outside Start: `private const int Seats = 4;`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject campfire = new GameObject("Campfire");
                    campfire.AddComponent<Fire>();
                    campfire.AddComponent<Cooking>();
                    campfire.AddComponent<Warmth>();
                    Application.Run();

                    public class Fire : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: the fire is lit.");
                        }
                    }

                    public class Cooking : MonoBehaviour
                    {
                        void Start()
                        {
                            string[] meals = ["a rabbit", "two trout"];
                            foreach (string meal in meals)
                            {
                                Debug.Log($"{name}: roasting {meal}.");
                            }
                        }
                    }

                    public class Warmth : MonoBehaviour
                    {
                        private const int Seats = 4;

                        void Start()
                        {
                            Debug.Log($"{name}: {Seats} heroes can rest here.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.3.2.pc1",
                Title = "A game object's components in the Inspector",
                Steps = """
                    1. Open Practice. Click Main Camera in the Hierarchy, and read the Inspector from top to bottom.
                    2. Make two MonoBehaviour Scripts, Flame and Fuel, with the code below, one class in each file.
                    3. Choose GameObject > Create Empty, and name the game object Brazier.
                    4. Drag Flame onto Brazier, then drag Fuel onto it. Click Brazier and read its Inspector.
                    5. Press Play, read the Console window, and press Play again to stop. Save the scene with Ctrl+S.

                    ```
                    using UnityEngine;

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: the flame catches.");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Fuel : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name}: oil for 3 hours.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Main Camera's Inspector starts with Transform, then Camera and more built-in components. Brazier's lists three components: Transform, Flame (Script) and Fuel (Script). While playing, the Console window shows `Brazier: the flame catches.` and `Brazier: oil for 3 hours.`, in either order: Unity doesn't promise which Start comes first.
                    """,
                Troubleshooting = """
                    - Unity can't add a script: its file name and class name must match, so Flame.cs holds class Flame and Fuel.cs holds class Fuel.
                    - A script is on the wrong game object: in its Inspector, open the ⋮ menu at the right of the script's title and choose Remove Component, then drag it onto Brazier.
                    - Each line appears twice: the script is on two game objects. Click each game object to find the extra one.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.2.d1",
                Prompt = """
                    This won't build: **CS0120**, An object reference is required for the non-static field, method, or property. Fix it so it logs:

                    ```text
                    Welcome to the Smithy.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Smithy").AddComponent<Sign>();
                    Application.Run();

                    public class Sign : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"Welcome to the {GameObject.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Welcome to the Smithy.",
                Hint = "GameObject with a capital G is the class, not the game object this script is on.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Smithy").AddComponent<Sign>();
                    Application.Run();

                    public class Sign : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"Welcome to the {gameObject.name}.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.3.2.d2",
                Prompt = """
                    This should log `The Old Mill creaks.`, but it logs `The Creak creaks.` Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Old Mill").AddComponent<Creak>();
                    Application.Run();

                    public class Creak : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {GetType().Name} creaks.");
                        }
                    }
                    """,
                ExpectedOutput = "The Old Mill creaks.",
                Hint = "GetType().Name is the script's class. Which property is the game object's name?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Old Mill").AddComponent<Creak>();
                    Application.Run();

                    public class Creak : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} creaks.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a component?",
                null,
                ["A part on a game object that gives it data or behaviour, such as its Transform or a script", "A game object inside another one", "A file in the Assets folder", "A copy of a game object"],
                0,
                "A game object is mostly a holder for components. Its components decide what it is and what it does."),
            new QuizQuestion(
                "Which component does every game object have?",
                null,
                ["Transform", "Camera", "MonoBehaviour", "None: a new game object is empty"],
                0,
                "Transform comes with every game object and holds its position and its place in the Hierarchy. An empty game object has nothing but its Transform."),
            new QuizQuestion(
                "In a script on a game object called Gate, what does this log?",
                "Debug.Log(transform.name);",
                ["Gate", "Transform", "The script's class name", "Nothing: a Transform has no name"],
                0,
                "Every component on a game object shares its name, the Transform included."),
            new QuizQuestion(
                "Two scripts on one game object both log in Start. Which logs first in Unity?",
                null,
                ["Unity doesn't promise an order, so neither should count on it", "The one whose class name comes first", "The one added first, always", "The longer one"],
                0,
                "Sharpen Engine starts them in the order they were added, but Unity makes no such promise."),
            new QuizQuestion(
                "Why build a torch from a Flame and a Fuel rather than one Torch script?",
                null,
                ["Each part stays small, and Fuel can go on a lantern too", "Unity only allows one Start per script", "Scripts with two jobs don't compile", "It makes the game run faster"],
                0,
                "Components are composition: small parts, each with one job, mixed on whichever game objects need them."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.2.c1", "What is a component?", "A part on a game object that gives it data or behaviour, such as its position or a script. A game object is mostly a holder for components."),
            new RecapCard("5.3.2.c2", "What's the difference between a built-in component and a script?", "A built-in component, such as Transform or Camera, comes with Unity. A script is a component you wrote."),
            new RecapCard("5.3.2.c3", "Inside a script, what are gameObject, transform and name?", "The game object the script is on, that game object's Transform, and its name, which every component on it shares."),
        ],
    };

    private static LessonContent TransformParentsAndChildren() => new()
    {
        LessonId = "5.3.3",
        Concept = """
            A room holds a chest; the chest holds a ring. In Unity, things inside other things are game objects inside game objects, and the component that keeps track of it is the one every game object has.

            **Transform** is the component every game object has, holding its position and its place in the Hierarchy: its parent and its children. A **parent**, in Unity, is the game object another one is inside. Switching off or destroying a parent does the same to everything under it (lessons 5.3.7 and 5.3.8). A **child**, in Unity, is a game object inside another one, its parent, and listed under it in the Hierarchy.

            **Why you'd want it.** Emberfall's cellar is a game object, and everything in it is its child. To describe the cellar, go through its children. To leave the cellar, switch it off, and everything in it goes with it. A chest's loot is the chest's children, so opening the chest means looking at them.

            Think of folders on your PC. A folder can hold files and other folders, and moving or deleting it takes everything inside with it. The Hierarchy is the same, with game objects for folders.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            GameObject cellar = new GameObject("Cellar");
            GameObject chest = new GameObject("Chest");
            chest.transform.SetParent(cellar.transform);

            Debug.Log(cellar.transform.childCount);
            Debug.Log(cellar.transform.GetChild(0).name);
            ```

            ```text
            1
            Chest
            ```

            **Piece by piece:**

            - `chest.transform` is the chest's Transform. The family tree is kept in Transforms, not game objects, so a parent or a child is always a Transform.
            - `SetParent(cellar.transform)` makes the cellar the chest's parent. The chest moves inside the cellar, as dragging it onto Cellar in the Hierarchy does.
            - `childCount` is how many children a Transform has. Only its own children count, not their children.
            - `GetChild(0)` is the first child, counting from 0 as arrays do (lesson 1.8.2), in the order the Hierarchy lists them: the order they were put in, unless you drag them about. It gives a Transform, and its `name` is its game object's name.

            **Going up.** `chest.transform.parent` is the parent's Transform, or null for a game object at the top of the Hierarchy. On your phone its type is `Transform?`, because it can be null (lesson 2.5.6), so check it first:

            ```
            using Sharpen.Engine;

            GameObject chest = new GameObject("Chest");
            GameObject ring = new GameObject("Ring");
            ring.transform.SetParent(chest.transform);

            Transform? holder = ring.transform.parent;
            if (holder != null)
            {
                Debug.Log($"The {ring.name} is in the {holder.name}.");
            }
            ```

            ```text
            The Ring is in the Chest.
            ```

            **Every child.** A foreach over a Transform goes through its children, in order:

            ```
            foreach (Transform thing in cellar.transform)
            {
                Debug.Log(thing.name);
            }
            ```

            Write the type, Transform, rather than var. In Unity, a Transform hands its children over as plain objects, so var would make thing an object, with no name to read. Sharpen Engine hands over Transforms either way, but write it Unity's way.

            **Taking something out.** `ring.transform.SetParent(null)` moves the ring back to the top of the Hierarchy, with no parent.

            **Positions, briefly.** Transform also holds a game object's position, as three numbers: x, y and z. A child's position is kept relative to its parent, so when a parent moves, its children move with it. Emberfall is a text game, so positions matter little to it; the family tree matters a lot.

            **The rules:**

            1. Every game object has exactly one Transform, reached with `.transform`.
            2. Parents and children are Transforms: SetParent takes one, and parent and GetChild give one.
            3. A game object has at most one parent, and any number of children.
            4. Children keep the order they were put in: GetChild(0) is the first.
            5. A foreach over a Transform gives its children; write the type, Transform.
            6. SetParent(null) takes a game object back to the top of the Hierarchy.

            **Common mistakes:**

            - `chest.transform.SetParent(cellar)`: **CS1503**, Argument 1: cannot convert from 'Sharpen.Engine.GameObject'. SetParent wants the cellar's Transform: `cellar.transform`.
            - `cellar.childCount`: **CS1061**, 'GameObject' does not contain a definition for 'childCount'. It's the Transform that has children.
            - `GetChild(2)` when there are only two children, 0 and 1: an exception, as with an array.
            """,
        UnderTheHood = """
            **Why the Transform keeps the tree.** A child's position is relative to its parent, so the component that holds positions has to know the parent. Unity puts both in one component: the Transform holds a position, a link to its parent, and a list of its children in order.

            **How the Hierarchy is drawn.** The Hierarchy window lists each top-level game object, then its children indented under it, then their children indented further: the same recursion as lesson 5.1.4's Show, walking down the Transforms. Sharpen's Hierarchy view does exactly that.

            **What SetParent does.** It takes the Transform out of its old parent's list of children, if it had one, puts it at the end of the new parent's list, and points its parent link at the new parent. Sharpen Engine's Transform is a small class with that list and that link.

            **Why var gives object in Unity.** A foreach works on anything with a GetEnumerator method (lesson 3.4.1). Unity's Transform has the older, non-generic kind, whose items are typed object. Writing `foreach (Transform thing in ...)` tells C# to cast each item to Transform, which is why the type must be there.
            """,
        Examples =
        [
            new WorkedExample(
                "A cellar with things in it",
                """
                using Sharpen.Engine;

                GameObject cellar = new GameObject("Cellar");
                GameObject chest = new GameObject("Chest");
                GameObject barrel = new GameObject("Barrel");
                chest.transform.SetParent(cellar.transform);
                barrel.transform.SetParent(cellar.transform);

                Debug.Log($"The {cellar.name} holds {cellar.transform.childCount} things.");
                Debug.Log($"The first is the {cellar.transform.GetChild(0).name}.");

                foreach (Transform thing in cellar.transform)
                {
                    Debug.Log($"- {thing.name}");
                }
                """,
                """
                This prints:

                ```text
                The Cellar holds 2 things.
                The first is the Chest.
                - Chest
                - Barrel
                ```

                Two SetParent calls put the chest and the barrel inside the cellar, in that order. childCount counts them, GetChild(0) is the one put in first, and the foreach visits both in order.

                **Try this:** put the barrel in first, by swapping the two SetParent lines. Now Barrel is first everywhere.
                """),
            new WorkedExample(
                "Up to the parent, and out again",
                """
                using Sharpen.Engine;

                GameObject chest = new GameObject("Chest");
                GameObject potion = new GameObject("Potion");
                potion.transform.SetParent(chest.transform);

                Transform? holder = potion.transform.parent;
                if (holder != null)
                {
                    Debug.Log($"The {potion.name} is in the {holder.name}.");
                }

                potion.transform.SetParent(null);
                Debug.Log($"Things in the chest: {chest.transform.childCount}");
                Debug.Log($"The potion has a parent: {potion.transform.parent != null}");
                """,
                """
                This prints:

                ```text
                The Potion is in the Chest.
                Things in the chest: 0
                The potion has a parent: False
                ```

                parent goes up the tree, to the chest's Transform. After SetParent(null), the potion is back at the top of the Hierarchy: the chest has no children, and the potion's parent is null.

                **Try this:** log `holder.childCount` inside the if. It's 1: the chest, seen from its child.
                """),
            new WorkedExample(
                "The whole tree",
                """
                using Sharpen.Engine;

                GameObject cellar = new GameObject("Cellar");
                GameObject chest = new GameObject("Chest");
                chest.transform.SetParent(cellar.transform);
                new GameObject("Gold Coins").transform.SetParent(chest.transform);
                new GameObject("Potion").transform.SetParent(chest.transform);
                new GameObject("Rat").transform.SetParent(cellar.transform);
                cellar.AddComponent<RoomList>();
                Application.Run();

                public class RoomList : MonoBehaviour
                {
                    void Start()
                    {
                        Show(transform, 0);
                    }

                    private void Show(Transform thing, int depth)
                    {
                        Debug.Log(new string(' ', depth * 2) + thing.name);
                        foreach (Transform inside in thing)
                        {
                            Show(inside, depth + 1);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Cellar
                  Chest
                    Gold Coins
                    Potion
                  Rat
                ```

                RoomList is on the cellar, so its transform is the top of the tree. Show logs a Transform's name with two spaces for each level down, then calls itself for each child (recursion, unit 1.14). That's how the Hierarchy is drawn.

                **Try this:** in the Scratchpad, put a breakpoint on `Show(transform, 0);`, open the Hierarchy view and tap Continue. It shows the same tree, indented the same way.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject chest = new GameObject("Chest");
                new GameObject("Rope").transform.SetParent(chest.transform);
                new GameObject("Lamp").transform.SetParent(chest.transform);
                Debug.Log(chest.transform.GetChild(1).name);
                """,
                "What does this print?",
                ["Lamp", "Rope", "Chest", "Nothing: an exception, as there's no child 1"],
                0,
                "Children are counted from 0, in the order they were put in: Rope is 0 and Lamp is 1."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject room = new GameObject("Room");
                GameObject table = new GameObject("Table");
                GameObject cup = new GameObject("Cup");
                table.transform.SetParent(room.transform);
                cup.transform.SetParent(table.transform);
                Debug.Log(room.transform.childCount);
                """,
                "What does this print?",
                ["1", "2", "3", "0"],
                0,
                "childCount counts only the room's own children. The cup is the table's child, not the room's."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Into the cellar",
                Prompt = """
                    The barrel isn't in the cellar yet, so this logs `holds 0 thing`. Make the cellar the barrel's parent, so it logs:

                    ```text
                    The Cellar holds 1 thing.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Cellar");
                    GameObject barrel = new GameObject("Barrel");

                    Debug.Log($"The {cellar.name} holds {cellar.transform.childCount} thing.");
                    """,
                ExpectedOutput = "The Cellar holds 1 thing.",
                MustContain = ["barrel.transform.SetParent(cellar.transform)"],
                Hint = "Call SetParent on the barrel's Transform, with the cellar's Transform, before the log.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Cellar");
                    GameObject barrel = new GameObject("Barrel");
                    barrel.transform.SetParent(cellar.transform);

                    Debug.Log($"The {cellar.name} holds {cellar.transform.childCount} thing.");
                    """,
            },
            new Exercise
            {
                Id = "5.3.3.e2",
                Tier = ExerciseTier.Core,
                Title = "What's in the chest?",
                Prompt = """
                    Write a program with a game object called `Chest`, and two more, `Rope` and `Lantern`, put inside it in that order. Then log the name of each thing in the chest with a foreach over its Transform:

                    ```text
                    Rope
                    Lantern
                    ```
                    """,
                ExpectedOutput = "Rope\nLantern",
                MustContain = ["SetParent(", "foreach (Transform"],
                MustNotContain = ["Debug.Log(\""],
                Hint = "Make three game objects, call SetParent on the rope's and the lantern's Transforms, then `foreach (Transform thing in chest.transform)`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject chest = new GameObject("Chest");
                    GameObject rope = new GameObject("Rope");
                    GameObject lantern = new GameObject("Lantern");
                    rope.transform.SetParent(chest.transform);
                    lantern.transform.SetParent(chest.transform);

                    foreach (Transform thing in chest.transform)
                    {
                        Debug.Log(thing.name);
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.3.e3",
                Tier = ExerciseTier.Core,
                Title = "First and last on the shelf",
                Prompt = """
                    Write a program with a game object called `Shelf` holding three books, `Atlas`, `Bestiary` and `Cookbook`, put in that order. Log the first and the last with GetChild, working out the last one's index from childCount:

                    ```text
                    First: Atlas
                    Last: Cookbook
                    ```
                    """,
                ExpectedOutput = "First: Atlas\nLast: Cookbook",
                MustContain = ["GetChild(0)", "childCount - 1"],
                MustNotContain = ["First: Atlas", "Last: Cookbook", "GetChild(2)"],
                Hint = "The last child's index is one less than childCount, as with an array's Length.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject shelf = new GameObject("Shelf");
                    string[] books = ["Atlas", "Bestiary", "Cookbook"];
                    foreach (string book in books)
                    {
                        new GameObject(book).transform.SetParent(shelf.transform);
                    }

                    Debug.Log($"First: {shelf.transform.GetChild(0).name}");
                    Debug.Log($"Last: {shelf.transform.GetChild(shelf.transform.childCount - 1).name}");
                    """,
            },
            new Exercise
            {
                Id = "5.3.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Where's the rope?",
                Prompt = """
                    The rope is in the backpack. Log where it is, finding the backpack through the rope's parent, not the backpack variable:

                    ```text
                    The Rope is in the Backpack.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject backpack = new GameObject("Backpack");
                    GameObject rope = new GameObject("Rope");
                    rope.transform.SetParent(backpack.transform);
                    """,
                ExpectedOutput = "The Rope is in the Backpack.",
                MustContain = ["rope.transform.parent", "!= null"],
                MustNotContain = ["backpack.name", "in the Backpack"],
                Hint = "Keep `rope.transform.parent` in a `Transform?` variable, check it isn't null, and log its name.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject backpack = new GameObject("Backpack");
                    GameObject rope = new GameObject("Rope");
                    rope.transform.SetParent(backpack.transform);

                    Transform? holder = rope.transform.parent;
                    if (holder != null)
                    {
                        Debug.Log($"The {rope.name} is in the {holder.name}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a program with a game object called `Armoury` holding `Spear` and then `Shield`. Log how many things it holds, from childCount, then each one with a foreach:

                    ```text
                    The Armoury holds 2 things:
                    - Spear
                    - Shield
                    ```
                    """,
                ExpectedOutput = "The Armoury holds 2 things:\n- Spear\n- Shield",
                MustContain = ["SetParent(", "childCount", "foreach (Transform"],
                MustNotContain = ["holds 2", "- Spear"],
                Hint = "SetParent on each child's Transform, then a $ string with childCount, then a foreach over the armoury's Transform.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject armoury = new GameObject("Armoury");
                    new GameObject("Spear").transform.SetParent(armoury.transform);
                    new GameObject("Shield").transform.SetParent(armoury.transform);

                    Debug.Log($"The {armoury.name} holds {armoury.transform.childCount} things:");
                    foreach (Transform thing in armoury.transform)
                    {
                        Debug.Log($"- {thing.name}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Take the ring",
                Prompt = """
                    The chest holds a ring and a map. Take the ring out of the chest with SetParent, then log what you took, how many things are left in the chest, and whether the ring still has a parent:

                    ```text
                    You take the Ring.
                    Left in the chest: 1
                    The Ring has a parent: False
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject chest = new GameObject("Chest");
                    GameObject ring = new GameObject("Ring");
                    GameObject map = new GameObject("Map");
                    ring.transform.SetParent(chest.transform);
                    map.transform.SetParent(chest.transform);
                    """,
                ExpectedOutput = "You take the Ring.\nLeft in the chest: 1\nThe Ring has a parent: False",
                MustContain = ["SetParent(null)", "childCount", "parent != null"],
                MustNotContain = ["chest: 1", "parent: False"],
                Hint = "SetParent(null) takes it out. Then childCount for what's left, and `ring.transform.parent != null` for the last line.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject chest = new GameObject("Chest");
                    GameObject ring = new GameObject("Ring");
                    GameObject map = new GameObject("Map");
                    ring.transform.SetParent(chest.transform);
                    map.transform.SetParent(chest.transform);

                    ring.transform.SetParent(null);
                    Debug.Log($"You take the {ring.name}.");
                    Debug.Log($"Left in the chest: {chest.transform.childCount}");
                    Debug.Log($"The {ring.name} has a parent: {ring.transform.parent != null}");
                    """,
            },
            new Exercise
            {
                Id = "5.3.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The guard room",
                Prompt = """
                    Write a program with a game object called `Guard Room`. Put three children in it from an array, `Table`, `Bench` and `Weapon Rack`, then put a script called `Room` on it. Room's Start goes through its own children, collects their names in a list, and logs them in one line with string.Join:

                    ```text
                    The Guard Room holds: Table, Bench, Weapon Rack
                    ```
                    """,
                ExpectedOutput = "The Guard Room holds: Table, Bench, Weapon Rack",
                MustContain = ["AddComponent<Room>()", "foreach (Transform", "string.Join"],
                MustNotContain = ["holds: Table"],
                Hint = "In Room, transform is the guard room's Transform. Add each child's name to a List<string>, then join them with \", \".",
                Solution = """
                    using Sharpen.Engine;

                    GameObject guardRoom = new GameObject("Guard Room");
                    string[] furniture = ["Table", "Bench", "Weapon Rack"];
                    foreach (string piece in furniture)
                    {
                        new GameObject(piece).transform.SetParent(guardRoom.transform);
                    }

                    guardRoom.AddComponent<Room>();
                    Application.Run();

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            List<string> names = [];
                            foreach (Transform thing in transform)
                            {
                                names.Add(thing.name);
                            }

                            Debug.Log($"The {name} holds: {string.Join(", ", names)}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The atlas",
                Prompt = """
                    Build this map of places as game objects: `Emberfall` holds `Ember Road` and then `Old Mill`; Ember Road holds `Sleeping Fox Inn` and then `Well`; the inn holds `Cellar`. Put a script called `Atlas` on Emberfall. Its Start prints the tree, two spaces deeper for each level, with a method that calls itself, and counts every place it prints in a field:

                    ```text
                    Emberfall
                      Ember Road
                        Sleeping Fox Inn
                          Cellar
                        Well
                      Old Mill
                    Places: 6
                    ```
                    """,
                ExpectedOutput = "Emberfall\n  Ember Road\n    Sleeping Fox Inn\n      Cellar\n    Well\n  Old Mill\nPlaces: 6",
                MustContain = ["AddComponent<Atlas>()", "foreach (Transform", "SetParent("],
                MustNotContain = ["Places: 6", "\"  Ember Road\""],
                Hint = "Put each child in its parent in the order given. In Atlas, a method takes a Transform and a depth, logs the name after `new string(' ', depth * 2)`, adds 1 to a field, and calls itself for each child at depth + 1.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject world = new GameObject("Emberfall");
                    GameObject road = new GameObject("Ember Road");
                    GameObject inn = new GameObject("Sleeping Fox Inn");
                    road.transform.SetParent(world.transform);
                    inn.transform.SetParent(road.transform);
                    new GameObject("Cellar").transform.SetParent(inn.transform);
                    new GameObject("Well").transform.SetParent(road.transform);
                    new GameObject("Old Mill").transform.SetParent(world.transform);
                    world.AddComponent<Atlas>();
                    Application.Run();

                    public class Atlas : MonoBehaviour
                    {
                        private int _places;

                        void Start()
                        {
                            Show(transform, 0);
                            Debug.Log($"Places: {_places}");
                        }

                        private void Show(Transform place, int depth)
                        {
                            Debug.Log(new string(' ', depth * 2) + place.name);
                            _places++;
                            foreach (Transform inside in place)
                            {
                                Show(inside, depth + 1);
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
                Id = "5.3.3.pc1",
                Title = "Parents and children in the Hierarchy",
                Steps = """
                    1. Open Practice. Choose GameObject > Create Empty, and name the game object Storeroom.
                    2. Right-click Storeroom in the Hierarchy and choose Create Empty. Name the new game object Shelf: it's made inside Storeroom.
                    3. Make another empty game object at the top level, called Crate, and drag it onto Storeroom.
                    4. Drag Crate out of Storeroom, onto an empty part of the Hierarchy, then drag it back onto Storeroom.
                    5. Click Shelf and look at its Transform in the Inspector. Then click Storeroom and type a new number into its Transform's Position X. Click Shelf again.
                    6. Save the scene with Ctrl+S.
                    """,
                Expected = """
                    The Hierarchy shows Storeroom with Shelf and then Crate indented under it. Dragging Crate out puts it back at the top level, and dragging it in again puts it last inside Storeroom. Shelf's Position doesn't change when Storeroom moves: a child's position is kept relative to its parent, so the whole Storeroom moved, Shelf with it.
                    """,
                Troubleshooting = """
                    - Crate landed between two lines instead of inside Storeroom: drag it again, and let go when Storeroom itself is highlighted.
                    - Shelf isn't indented: you made it with GameObject > Create Empty with nothing selected. Drag it onto Storeroom.
                    - You can't see Shelf and Crate: click the small arrow beside Storeroom to open it.
                    """,
            },
            new PcTask
            {
                Id = "5.3.3.pc2",
                Title = "A script that lists its children",
                Steps = """
                    1. Right-click Shelf and choose Create Empty twice, naming the new game objects Atlas and Bestiary.
                    2. Make a MonoBehaviour Script called RoomList with the code below, and drag it onto Storeroom.
                    3. Press Play, read the Console window, and press Play to stop. Save the scene.

                    ```
                    using UnityEngine;

                    public class RoomList : MonoBehaviour
                    {
                        void Start()
                        {
                            Show(transform, 0);
                        }

                        private void Show(Transform thing, int depth)
                        {
                            Debug.Log(new string(' ', depth * 2) + thing.name);
                            foreach (Transform inside in thing)
                            {
                                Show(inside, depth + 1);
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows five lines, in the Hierarchy's order: Storeroom, Shelf, Atlas, Bestiary and Crate, each indented two spaces more for every level down.
                    """,
                Troubleshooting = """
                    - A red error, 'object' does not contain a definition for 'name': the foreach says var. Write Transform instead.
                    - Only Storeroom is logged: the others aren't inside it. Check the Hierarchy indents them under Storeroom.
                    - The order is different: the Hierarchy's order is the order the lines come in. Drag children up or down to change it.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.3.d1",
                Prompt = """
                    This won't build: **CS1503**, Argument 1: cannot convert from 'Sharpen.Engine.GameObject'. Fix it so it logs:

                    ```text
                    The Cellar holds 1 thing.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Cellar");
                    GameObject barrel = new GameObject("Barrel");
                    barrel.transform.SetParent(cellar);

                    Debug.Log($"The {cellar.name} holds {cellar.transform.childCount} thing.");
                    """,
                ExpectedOutput = "The Cellar holds 1 thing.",
                Hint = "Parents and children are Transforms. What does SetParent need from the cellar?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Cellar");
                    GameObject barrel = new GameObject("Barrel");
                    barrel.transform.SetParent(cellar.transform);

                    Debug.Log($"The {cellar.name} holds {cellar.transform.childCount} thing.");
                    """,
            },
            new DebugDrill
            {
                Id = "5.3.3.d2",
                Prompt = """
                    The cup should be on the table, and the table in the room. This should log:

                    ```text
                    Things in the Room: 1
                    Things on the Table: 1
                    ```

                    But it logs 2 and 0. Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject room = new GameObject("Room");
                    GameObject table = new GameObject("Table");
                    GameObject cup = new GameObject("Cup");
                    table.transform.SetParent(room.transform);
                    cup.transform.SetParent(room.transform);

                    Debug.Log($"Things in the Room: {room.transform.childCount}");
                    Debug.Log($"Things on the Table: {table.transform.childCount}");
                    """,
                ExpectedOutput = "Things in the Room: 1\nThings on the Table: 1",
                Hint = "childCount only counts a Transform's own children. Whose child should the cup be?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject room = new GameObject("Room");
                    GameObject table = new GameObject("Table");
                    GameObject cup = new GameObject("Cup");
                    table.transform.SetParent(room.transform);
                    cup.transform.SetParent(table.transform);

                    Debug.Log($"Things in the Room: {room.transform.childCount}");
                    Debug.Log($"Things on the Table: {table.transform.childCount}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which line puts the ring inside the chest?",
                null,
                ["ring.transform.SetParent(chest.transform);", "chest.transform.SetParent(ring.transform);", "ring.SetParent(chest);", "chest.childCount = 1;"],
                0,
                "SetParent is called on the child's Transform, and is handed the parent's Transform."),
            new QuizQuestion(
                "A tower holds a bell, and the bell holds a rope. What is the tower's childCount?",
                null,
                ["1", "2", "3", "0"],
                0,
                "childCount counts only a Transform's own children. The rope is the bell's child."),
            new QuizQuestion(
                "Why write `foreach (Transform thing in room.transform)` rather than `foreach (var thing in room.transform)`?",
                null,
                ["In Unity, a Transform hands over its children as plain objects, so var would make thing an object", "var isn't allowed in Unity", "A foreach always needs a type", "var would visit the children in reverse"],
                0,
                "Writing Transform casts each child to a Transform, so its name and children can be read."),
            new QuizQuestion(
                "What does `potion.transform.SetParent(null)` do?",
                null,
                ["Takes the potion out of its parent, back to the top of the Hierarchy", "Destroys the potion", "Switches the potion off", "Removes the potion's Transform"],
                0,
                "With no parent, the potion is a top-level game object, listed at the top level of the Hierarchy."),
            new QuizQuestion(
                "A child's position is kept relative to its parent. What happens when the parent moves?",
                null,
                ["Its children move with it", "Its children stay where they were", "Its children are taken out of it", "Nothing: only the Hierarchy changes"],
                0,
                "That's what a group is for: move the parent, and everything inside it comes too."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.3.c1", "What does a Transform hold?", "A game object's position and its place in the Hierarchy: its parent and its children."),
            new RecapCard("5.3.3.c2", "How do you put one game object inside another?", "child.transform.SetParent(parent.transform). SetParent(null) takes it back out to the top."),
            new RecapCard("5.3.3.c3", "How do you go through a game object's children?", "foreach (Transform child in thing.transform), or childCount with GetChild(i), counting from 0."),
            new RecapCard("5.3.3.c4", "How do you find a game object's parent?", "thing.transform.parent: the parent's Transform, or null at the top of the Hierarchy."),
        ],
    };

    private static LessonContent AddingComponents() => new()
    {
        LessonId = "5.3.4",
        Concept = """
            Since lesson 5.1.6, `AddComponent<T>()` has put a script on a game object, and the line ended there. But AddComponent gives something back: the component it just added. Keep it, and you can set it up.

            `AddComponent<T>()` adds a new component of type T to a game object and gives that component back. It's a generic method (lesson 2.13.2): the type in the angle brackets says which component, and what comes back is that type, ready to use.

            **Why you'd want it.** A torch burns for 3 hours and a lantern for 8, with the same Flame script. Each game object gets its own Flame, and each Flame needs its own number. And a game changes as it plays: a hero is poisoned, a torch catches fire. In Emberfall, an effect such as poison can be a component, added to the hero while the game runs and taken off when it ends.

            Think of hiring a guard. You don't only hire them: you tell them which door to watch. AddComponent is the hiring; setting its properties is telling it its post, before its first shift.

            **Keeping what AddComponent gives back:**

            ```
            using Sharpen.Engine;

            GameObject torch = new GameObject("Torch");
            Flame flame = torch.AddComponent<Flame>();
            flame.Hours = 3;
            Application.Run();

            public class Flame : MonoBehaviour
            {
                public int Hours { get; set; } = 2;

                void Start()
                {
                    Debug.Log($"The {name} will burn for {Hours} hours.");
                }
            }
            ```

            ```text
            The Torch will burn for 3 hours.
            ```

            **Piece by piece:**

            - `Flame flame = torch.AddComponent<Flame>();` puts a Flame on the torch and keeps it in a Flame variable.
            - `flame.Hours = 3;` sets a property of that one component: this torch's Flame, not every Flame. It's what you'll do in the Inspector from unit 5.5, typing a value into a script's box.
            - Start runs when the game plays, after the set-up lines, so it sees 3, not the 2 Hours starts with.

            **When the new script starts.** AddComponent puts the component on straight away, but it doesn't call Start. Unity calls the new script's Start later: after the method that added it has finished, and before the script does anything else (unit 5.4 says exactly when). So set it up straight after AddComponent, and its Start sees your values.

            **Adding while the game runs.** A script can add components too, to its own game object or any other it has:

            ```
            Burning burning = gameObject.AddComponent<Burning>();
            burning.Heat = 4;
            ```

            **One script, twice.** A game object can hold two components of the same script. They're separate components, each with its own values, such as a chest with two locks.

            **In the Editor.** The Inspector has an Add Component button at the bottom: click it, type the script's name, and choose it. Dragging a script onto a game object, as you've been doing, adds it too. To take a component off, open the ⋮ menu at the right of its title in the Inspector and choose Remove Component.

            **The rules:**

            1. `AddComponent<T>()` adds a new T to a game object and gives it back.
            2. Set the component up straight after adding it; its Start runs later.
            3. Scripts can add components while the game runs.
            4. Each component has its own values, even two of the same script on one game object.
            5. Only AddComponent makes a component. Never make one with new.

            **Common mistakes:**

            - `Flame flame = new Flame();`. That makes a Flame that isn't on any game object, so Unity never runs it. On your phone, nothing happens; Unity warns in the Console window that a MonoBehaviour can only be added with AddComponent. Lesson 5.4.8 explains why.
            - Setting a value after `Application.Run();` on your phone. By then the game has played, and Start has long since used the old value.
            - Expecting the new script's Start to have run by the next line. AddComponent never calls Start.
            """,
        UnderTheHood = """
            **What AddComponent does.** It makes an instance of the script's class, links it to the game object, adds it to the game object's components, and hands it back. Unity also calls two methods unit 5.4 teaches, Awake and OnEnable, there and then, if the script has them. Start waits, so the code that added the script gets the chance to set it up first.

            **Why each one has its own values.** A script is a class, and each component is an instance of it (lesson 2.1.3), with its own copy of every property. Two Locks on one chest are two Lock objects, just as two `new Hero()` calls make two heroes.

            **Effects as components.** Big RPGs keep a list of effects on every character: poisoned, blessed, burning, each with its own numbers and its own end. In Unity, one natural way to build that is a component per effect: add it when the effect starts, read its values while it lasts, and remove it when it ends (lesson 5.3.8 shows how).
            """,
        Examples =
        [
            new WorkedExample(
                "Set it up before it starts",
                """
                using Sharpen.Engine;

                GameObject torch = new GameObject("Torch");
                Flame flame = torch.AddComponent<Flame>();
                flame.Hours = 3;
                Application.Run();

                public class Flame : MonoBehaviour
                {
                    public int Hours { get; set; } = 2;

                    void Start()
                    {
                        Debug.Log($"The {name} will burn for {Hours} hours.");
                    }
                }
                """,
                """
                This prints `The Torch will burn for 3 hours.`

                AddComponent hands back the new Flame, and the next line sets its Hours. When the game plays, Start reads the value it was given, not the 2 it began with.

                **Try this:** delete the line `flame.Hours = 3;`. The torch burns for 2 hours, the property's starting value.
                """),
            new WorkedExample(
                "Two of the same",
                """
                using Sharpen.Engine;

                GameObject chest = new GameObject("Iron Chest");
                Lock top = chest.AddComponent<Lock>();
                top.Key = "brass key";
                Lock side = chest.AddComponent<Lock>();
                side.Key = "bone key";
                Application.Run();

                public class Lock : MonoBehaviour
                {
                    public string Key { get; set; } = "";

                    void Start()
                    {
                        Debug.Log($"The {name} has a lock that needs the {Key}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Iron Chest has a lock that needs the brass key.
                The Iron Chest has a lock that needs the bone key.
                ```

                Two AddComponent calls, two Lock components on one game object, each with its own Key. On your phone they start in the order they were added; Unity doesn't promise an order, so in Unity the lines could swap.

                **Try this:** add a third lock that needs the `glass key`.
                """),
            new WorkedExample(
                "Catching fire",
                """
                using Sharpen.Engine;

                new GameObject("Torch").AddComponent<Flint>();
                Application.Run();

                public class Flint : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"You strike a flint over the {name}.");
                        Burning burning = gameObject.AddComponent<Burning>();
                        burning.Heat = 4;
                        Debug.Log("Sparks fly.");
                    }
                }

                public class Burning : MonoBehaviour
                {
                    public int Heat { get; set; }

                    void Start()
                    {
                        Debug.Log($"The {name} burns with heat {Heat}.");
                    }
                }
                """,
                """
                This prints:

                ```text
                You strike a flint over the Torch.
                Sparks fly.
                The Torch burns with heat 4.
                ```

                Flint's Start adds a Burning to its own game object while the game runs, and sets its Heat. Burning's Start doesn't run inside AddComponent, so `Sparks fly.` comes first. Once Flint's Start has finished, Unity starts the new script, and it sees Heat 4.

                **Try this:** move `burning.Heat = 4;` below the `Sparks fly.` line. Nothing changes: Start still hasn't run when Heat is set.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Altar").AddComponent<Prayer>();
                Application.Run();

                public class Prayer : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("You pray.");
                        gameObject.AddComponent<Answer>();
                        Debug.Log("You wait.");
                    }
                }

                public class Answer : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("A bell rings.");
                    }
                }
                """,
                "In what order are the lines logged?",
                ["You pray., You wait., A bell rings.", "You pray., A bell rings., You wait.", "A bell rings., You pray., You wait.", "You pray., You wait., and no bell: Start isn't called for added scripts"],
                0,
                "AddComponent doesn't call Start. Answer's Start runs once Prayer's Start has finished."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject well = new GameObject("Well");
                Bucket bucket = well.AddComponent<Bucket>();
                bucket.Litres = 5;
                Debug.Log($"Set up: {bucket.Litres}");
                Application.Run();

                public class Bucket : MonoBehaviour
                {
                    public int Litres { get; set; }

                    void Start()
                    {
                        Litres += 1;
                        Debug.Log($"Start: {Litres}");
                    }
                }
                """,
                "What does this print?",
                ["Set up: 5, then Start: 6", "Start: 1, then Set up: 5", "Set up: 5, then Start: 1", "Set up: 6, then Start: 6"],
                0,
                "The set-up lines run first, setting Litres to 5 and logging it. Start runs when the game plays, and adds 1 to the 5."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A longer-lasting lantern",
                Prompt = """
                    Keep the Flame that AddComponent gives back in a variable called `flame`, and set its Hours to 5 before the game plays, so it logs:

                    ```text
                    The Lantern will burn for 5 hours.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject lantern = new GameObject("Lantern");
                    lantern.AddComponent<Flame>();
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Lantern will burn for 5 hours.",
                MustContain = ["Flame flame = lantern.AddComponent<Flame>();", "flame.Hours = 5;"],
                MustNotContain = ["} = 5;"],
                Hint = "Put `Flame flame =` in front of the AddComponent line, then set flame.Hours on the next line, before Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject lantern = new GameObject("Lantern");
                    Flame flame = lantern.AddComponent<Flame>();
                    flame.Hours = 5;
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The signpost",
                Prompt = """
                    Write a program with a script called `Signpost`, with a string property called `Text`. Put it on a game object called `Crossroads`, keep it, and set its Text to `North: Ember Road` before the game plays. Its Start logs:

                    ```text
                    The Crossroads sign reads: North: Ember Road
                    ```
                    """,
                ExpectedOutput = "The Crossroads sign reads: North: Ember Road",
                MustContain = ["AddComponent<Signpost>()", ".Text = \"North: Ember Road\";", "{Text}"],
                MustNotContain = ["reads: North"],
                Hint = "`public string Text { get; set; } = \"\";` in the script. Keep what AddComponent gives back, and set its Text on the next line.",
                Solution = """
                    using Sharpen.Engine;

                    Signpost sign = new GameObject("Crossroads").AddComponent<Signpost>();
                    sign.Text = "North: Ember Road";
                    Application.Run();

                    public class Signpost : MonoBehaviour
                    {
                        public string Text { get; set; } = "";

                        void Start()
                        {
                            Debug.Log($"The {name} sign reads: {Text}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Two guards, two posts",
                Prompt = """
                    Write a program with a script called `Guard`, with a string property called `Post`. Put two Guards on one game object, `Gatehouse`, the first with its Post set to `left door` and the second to `right door`. Guard's Start logs:

                    ```text
                    A guard in the Gatehouse watches the left door.
                    A guard in the Gatehouse watches the right door.
                    ```
                    """,
                ExpectedOutput = "A guard in the Gatehouse watches the left door.\nA guard in the Gatehouse watches the right door.",
                MustContain = ["AddComponent<Guard>()", ".Post = \"left door\";", ".Post = \"right door\";"],
                MustNotContain = ["watches the left", "watches the right"],
                Hint = "Keep the game object in a variable, and call AddComponent<Guard>() on it twice, keeping each Guard to set its Post.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject gatehouse = new GameObject("Gatehouse");
                    Guard left = gatehouse.AddComponent<Guard>();
                    left.Post = "left door";
                    Guard right = gatehouse.AddComponent<Guard>();
                    right.Post = "right door";
                    Application.Run();

                    public class Guard : MonoBehaviour
                    {
                        public string Post { get; set; } = "";

                        void Start()
                        {
                            Debug.Log($"A guard in the {name} watches the {Post}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A blessing",
                Prompt = """
                    In Prayer's Start, after the line it logs, add a Blessed component to its own game object, with Amount set to 10, so the game logs:

                    ```text
                    Ayla kneels at the shrine.
                    Ayla is blessed: +10 health.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Prayer>();
                    Application.Run();

                    public class Prayer : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} kneels at the shrine.");
                        }
                    }

                    public class Blessed : MonoBehaviour
                    {
                        public int Amount { get; set; }

                        void Start()
                        {
                            Debug.Log($"{name} is blessed: +{Amount} health.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla kneels at the shrine.\nAyla is blessed: +10 health.",
                MustContain = ["gameObject.AddComponent<Blessed>()", ".Amount = 10;"],
                Hint = "Inside a script, gameObject is its own game object. Keep the Blessed that AddComponent gives back, and set its Amount.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Prayer>();
                    Application.Run();

                    public class Prayer : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{name} kneels at the shrine.");
                            Blessed blessed = gameObject.AddComponent<Blessed>();
                            blessed.Amount = 10;
                        }
                    }

                    public class Blessed : MonoBehaviour
                    {
                        public int Amount { get; set; }

                        void Start()
                        {
                            Debug.Log($"{name} is blessed: +{Amount} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a program with a script called `Flame`, with an int property `Hours` that starts at 2. Put it on a game object called `Hearth`, and set its Hours to 6 before the game plays. Its Start logs:

                    ```text
                    The Hearth will burn for 6 hours.
                    ```
                    """,
                ExpectedOutput = "The Hearth will burn for 6 hours.",
                MustContain = ["AddComponent<Flame>()", ".Hours = 6;", "{Hours}"],
                MustNotContain = ["for 6"],
                Hint = "Make the game object, keep what AddComponent gives back, set Hours, then Application.Run. The class has the property and Start.",
                Solution = """
                    using Sharpen.Engine;

                    Flame flame = new GameObject("Hearth").AddComponent<Flame>();
                    flame.Hours = 6;
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Poisoned",
                Prompt = """
                    Write a program with an effect script called `Poisoned`, with two int properties, `Damage` and `Turns`. Put one on a game object called `Brom`, with Damage 3 and Turns 4. Its Start logs the damage, the turns, and the total, worked out from the two:

                    ```text
                    Brom is poisoned: 3 damage for 4 turns, 12 in all.
                    ```
                    """,
                ExpectedOutput = "Brom is poisoned: 3 damage for 4 turns, 12 in all.",
                MustContain = ["AddComponent<Poisoned>()", ".Damage = 3;", ".Turns = 4;", "Damage * Turns"],
                MustNotContain = ["12 in all", "3 damage"],
                Hint = "Keep the Poisoned that AddComponent gives back, and set both properties before Application.Run. In Start, {Damage * Turns} works out the total.",
                Solution = """
                    using Sharpen.Engine;

                    Poisoned poison = new GameObject("Brom").AddComponent<Poisoned>();
                    poison.Damage = 3;
                    poison.Turns = 4;
                    Application.Run();

                    public class Poisoned : MonoBehaviour
                    {
                        public int Damage { get; set; }
                        public int Turns { get; set; }

                        void Start()
                        {
                            Debug.Log($"{name} is poisoned: {Damage} damage for {Turns} turns, {Damage * Turns} in all.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Lights from a list",
                Prompt = """
                    Each tuple holds a light's name and how long it burns. In a foreach, make a game object for each, put a Flame on it, and set the Flame's Hours from the tuple:

                    ```text
                    The Torch will burn for 3 hours.
                    The Lantern will burn for 8 hours.
                    The Candle will burn for 2 hours.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    (string Name, int Hours)[] lights = [("Torch", 3), ("Lantern", 8), ("Candle", 2)];
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Torch will burn for 3 hours.\nThe Lantern will burn for 8 hours.\nThe Candle will burn for 2 hours.",
                MustContain = ["foreach", "AddComponent<Flame>()", ".Hours = "],
                MustNotContain = ["for 3 hours", "\"The Torch"],
                Hint = "Inside the loop: make the game object with the tuple's Name, add a Flame and keep it, and set its Hours to the tuple's Hours. The loop goes before Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    (string Name, int Hours)[] lights = [("Torch", 3), ("Lantern", 8), ("Candle", 2)];
                    foreach ((string Name, int Hours) light in lights)
                    {
                        Flame flame = new GameObject(light.Name).AddComponent<Flame>();
                        flame.Hours = light.Hours;
                    }

                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Setting the traps",
                Prompt = """
                    Write a program with a game object called `Trap Room` holding a script called `TrapRoom`. Its Start keeps three traps in an array of tuples, a name and a damage each: `Spike Pit` 6, `Dart Wall` 4 and `Falling Net` 0. For each, it makes a game object and adds a `Trap` component to it with its Damage set. Then it logs how many traps it set, from the array. Each Trap's Start logs its damage, or for 0 says you're caught:

                    ```text
                    Trap Room: 3 traps set.
                    Spike Pit: 6 damage.
                    Dart Wall: 4 damage.
                    Falling Net: no damage, but you're caught.
                    ```
                    """,
                ExpectedOutput = "Trap Room: 3 traps set.\nSpike Pit: 6 damage.\nDart Wall: 4 damage.\nFalling Net: no damage, but you're caught.",
                MustContain = ["AddComponent<TrapRoom>()", "AddComponent<Trap>()", ".Damage = ", ".Length"],
                MustNotContain = ["3 traps", "Spike Pit: 6", "6 damage"],
                Hint = "TrapRoom's Start runs to the end before any Trap starts, so its line comes first. Trap's Start can use ?: to choose between its two lines.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Trap Room").AddComponent<TrapRoom>();
                    Application.Run();

                    public class TrapRoom : MonoBehaviour
                    {
                        void Start()
                        {
                            (string Title, int Damage)[] traps = [("Spike Pit", 6), ("Dart Wall", 4), ("Falling Net", 0)];
                            foreach ((string Title, int Damage) trap in traps)
                            {
                                Trap made = new GameObject(trap.Title).AddComponent<Trap>();
                                made.Damage = trap.Damage;
                            }

                            Debug.Log($"{name}: {traps.Length} traps set.");
                        }
                    }

                    public class Trap : MonoBehaviour
                    {
                        public int Damage { get; set; }

                        void Start()
                        {
                            Debug.Log(Damage > 0 ? $"{name}: {Damage} damage." : $"{name}: no damage, but you're caught.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.3.4.pc1",
                Title = "Add Component, and a component added in play",
                Steps = """
                    1. Open Practice. Make two MonoBehaviour Scripts, Flint and Burning, with the code below.
                    2. Choose GameObject > Create Empty, and name the game object Campfire.
                    3. With Campfire selected, click Add Component at the bottom of the Inspector, type Flint, and click Flint in the list.
                    4. Press Play. Read the Console window, and look at Campfire's Inspector while the game plays.
                    5. Press Play to stop, and look at the Inspector again. Save the scene.

                    ```
                    using UnityEngine;

                    public class Flint : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"You strike a flint over the {name}.");
                            Burning burning = gameObject.AddComponent<Burning>();
                            burning.Heat = 4;
                            Debug.Log("Sparks fly.");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Burning : MonoBehaviour
                    {
                        public int Heat { get; set; }

                        void Start()
                        {
                            Debug.Log($"The {name} burns with heat {Heat}.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `You strike a flint over the Campfire.`, `Sparks fly.` and `The Campfire burns with heat 4.`, in that order. While playing, Campfire's Inspector has Burning (Script) under Flint (Script). After you stop, Burning is gone again: it was added in Play mode.
                    """,
                Troubleshooting = """
                    - Flint isn't in the Add Component list: check its file is called Flint.cs and the Console window has no red errors.
                    - Burning (Script) is there before you press Play: you added it by hand. Remove it with the ⋮ menu's Remove Component.
                    - The heat says 0: the line `burning.Heat = 4;` is missing or sets a different variable.
                    """,
            },
            new PcTask
            {
                Id = "5.3.4.pc2",
                Title = "Remove a component",
                Steps = """
                    1. Click Campfire. In the Inspector, open the ⋮ menu at the right of Flint (Script)'s title, and choose Remove Component.
                    2. Press Play, read the Console window, and press Play to stop.
                    3. Press Ctrl+Z to undo the removal, and press Play once more. Save the scene.
                    """,
                Expected = """
                    With Flint removed, Campfire's Inspector shows only Transform, and playing logs nothing from it. After Ctrl+Z, Flint (Script) is back, and playing logs the three lines again.
                    """,
                Troubleshooting = """
                    - You opened Transform's menu instead: Transform can't be removed from a game object. Use the menu on Flint's title.
                    - Ctrl+Z did nothing: click into the Hierarchy or the Inspector first, so Unity has the focus, then press it again.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.4.d1",
                Prompt = """
                    This should log `The Torch will burn for 3 hours.`, but it logs `The Torch will burn for 2 hours.` Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    Flame flame = torch.AddComponent<Flame>();
                    Application.Run();
                    flame.Hours = 3;

                    public class Flame : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Torch will burn for 3 hours.",
                Hint = "When does Start run, and when is Hours set?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    Flame flame = torch.AddComponent<Flame>();
                    flame.Hours = 3;
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.3.4.d2",
                Prompt = """
                    This should log `The Torch will burn for 3 hours.`, but it logs nothing at all, with no error. Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    Flame flame = new Flame();
                    flame.Hours = 3;
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Torch will burn for 3 hours.",
                Hint = "Is the Flame on the torch? Only one method puts a component on a game object.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    Flame flame = torch.AddComponent<Flame>();
                    flame.Hours = 3;
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        public int Hours { get; set; } = 2;

                        void Start()
                        {
                            Debug.Log($"The {name} will burn for {Hours} hours.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `torch.AddComponent<Flame>()` give back?",
                null,
                ["The new Flame component, ready to set up", "Nothing: it's a void method", "The torch game object", "A copy of the Flame class"],
                0,
                "AddComponent adds the component and hands it back, so you can keep it in a variable and set its values."),
            new QuizQuestion(
                "When does a script added with AddComponent run its Start?",
                null,
                ["Later: after the method that added it has finished", "Inside AddComponent, straight away", "Only when you call Start yourself", "Never: only scripts added in the Editor start"],
                0,
                "AddComponent never calls Start, which gives you the chance to set the new component up first."),
            new QuizQuestion(
                "A chest gets two Lock components. How many Key values are there?",
                null,
                ["Two: each component has its own", "One, shared by both", "None: a game object can't hold two of one script", "It depends on the order they were added"],
                0,
                "Each component is a separate instance of the class, with its own properties."),
            new QuizQuestion(
                "How do you add a script to a game object in the Unity Editor, without dragging it?",
                null,
                ["Click Add Component at the bottom of the Inspector, type its name and choose it", "Double-click the script", "Choose File > Add Script", "Rename the game object after the script"],
                0,
                "The Add Component button searches every component, Unity's and yours."),
            new QuizQuestion(
                "What's wrong with `Flame flame = new Flame();`?",
                null,
                ["The Flame isn't on any game object, so Unity never runs it", "Nothing: it's the same as AddComponent", "It makes two Flames", "Flame has no constructor, so it doesn't compile"],
                0,
                "Only AddComponent makes a component and puts it on a game object."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.4.c1", "What does AddComponent<T>() give back?", "The new component of type T, so you can keep it in a variable and set it up."),
            new RecapCard("5.3.4.c2", "When does an added script's Start run?", "Later, after the method that added it has finished, never inside AddComponent. Set it up straight after adding it."),
            new RecapCard("5.3.4.c3", "How do you add and remove components in the Editor?", "Add Component at the bottom of the Inspector, or drag a script on. Remove Component from the ⋮ menu on its title."),
        ],
    };

    private static LessonContent GetComponentAndTryGetComponent() => new()
    {
        LessonId = "5.3.5",
        Concept = """
            AddComponent gives you a component as you add it. Often, though, the component you need is already there: a Flame wants the Fuel on its own game object, and a hero at a door wants the door's Lock. This lesson is how a script asks for one.

            `GetComponent<T>()` looks on a game object for a component of type T, and gives back the first it finds, or null if there isn't one. Called on its own in a script, it looks on the script's own game object. Called on another game object, or on any of its components, it looks there.

            **Why you'd want it.** Components each do one job, so they often need each other. Emberfall's torch has a Flame and a Fuel; the Flame burns as long as the Fuel lasts, so it asks for the Fuel. A chest may or may not have a Lock, and the game has to find out which before the hero can open it.

            Think of reaching into a toolbag for a hammer. Usually it's there and you take it. But sometimes it isn't, and swinging an empty hand at a nail does no good: you look first.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            GameObject torch = new GameObject("Torch");
            torch.AddComponent<Fuel>();
            torch.AddComponent<Flame>();
            Application.Run();

            public class Fuel : MonoBehaviour
            {
                public int Hours { get; set; } = 3;
            }

            public class Flame : MonoBehaviour
            {
                void Start()
                {
                    Fuel? fuel = GetComponent<Fuel>();
                    if (fuel == null)
                    {
                        Debug.LogWarning($"The {name} has no fuel.");
                        return;
                    }

                    Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                }
            }
            ```

            ```text
            The Torch burns for 3 hours.
            ```

            **Piece by piece:**

            - Fuel has no Start: it only holds data. A component doesn't have to do anything by itself.
            - `GetComponent<Fuel>()` looks on the Flame's own game object for a Fuel, and finds the one added in the set-up.
            - The variable is `Fuel?`, because GetComponent gives null when there's no Fuel (lesson 2.5.6). Unity projects usually leave nullable reference types switched off, so Unity's own examples write `Fuel fuel`, and so do this unit's PC tasks.
            - `if (fuel == null)` checks before using it. Using null would throw a NullReferenceException, which Unity logs in the Console window, skipping the rest of Start (lesson 5.1.7).

            **Compare with == null.** Unity gives its objects their own == (lesson 2.14.1), so for game objects and components, check with `== null` and `!= null` rather than `is null`. Lesson 5.4.9 explains why.

            **TryGetComponent.** It's the Try pattern (lesson 4.2.5), like int.TryParse (lesson 1.4.8): it gives back true, with the component in an out variable, or false if there's none.

            ```
            if (TryGetComponent(out Fuel fuel))
            {
                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
            }
            ```

            It says the same thing in one line, and in the Unity Editor it does a little less work than GetComponent when the component is missing. Use whichever reads better.

            **Another game object's component.** Call it on that game object: `door.GetComponent<Lock>()`, or `door.TryGetComponent(out Lock doorLock)`. You can call both on a Transform or any other component too, and they look on its game object.

            **Ask once, keep it.** GetComponent searches the game object each time you call it. If a script needs the same component again and again, get it once in Start, keep it in a field, and use the field.

            **The rules:**

            1. `GetComponent<T>()` gives the first T on the game object, or null.
            2. Check for null with `== null` before using what it gives you, or use TryGetComponent.
            3. Called in a script, they look on its own game object; called on another game object or component, they look there.
            4. If there are several of one type, GetComponent gives one of them, and Unity doesn't promise which.
            5. Get a component you'll use often once, and keep it in a field.

            **Common mistakes:**

            - Leaving off the brackets, `GetComponent<Fuel>;`: **CS0428**, Cannot convert method group 'GetComponent' to non-delegate type. It's a method: call it with ().
            - Using what GetComponent gave without checking. If the component is missing, Unity logs `NullReferenceException: Object reference not set to an instance of an object.`, and the rest of that Start never runs.
            - `Fuel fuel = GetComponent<Fuel>();` on your phone: warning **CS8600**, because it may be null. Use `Fuel?`, or TryGetComponent.
            """,
        UnderTheHood = """
            **What GetComponent does.** It goes through the game object's components and checks each one's type. The first that is a T, or inherits from T, is the answer; if none is, the answer is null. Because it checks types, `GetComponent<MonoBehaviour>()` would find any script at all. That search is quick, but not free, which is why a component used often is kept in a field.

            **Why TryGetComponent exists.** In the Unity Editor, a GetComponent that finds nothing makes a small object behind the scenes, so it can report the problem more helpfully if you use it. TryGetComponent doesn't, as Unity's documentation notes. In a finished game there's no difference.

            **Why the generic version.** There's an older GetComponent that takes a Type (lesson 4.8.7's typeof) and gives back a plain Component, which you then cast. Unity's documentation calls the generic version the more efficient one, and it needs no cast.
            """,
        Examples =
        [
            new WorkedExample(
                "The flame asks for its fuel",
                """
                using Sharpen.Engine;

                GameObject torch = new GameObject("Torch");
                torch.AddComponent<Fuel>();
                torch.AddComponent<Flame>();
                Application.Run();

                public class Fuel : MonoBehaviour
                {
                    public int Hours { get; set; } = 3;
                }

                public class Flame : MonoBehaviour
                {
                    void Start()
                    {
                        Fuel? fuel = GetComponent<Fuel>();
                        if (fuel == null)
                        {
                            Debug.LogWarning($"The {name} has no fuel.");
                            return;
                        }

                        Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                    }
                }
                """,
                """
                This prints `The Torch burns for 3 hours.`

                Flame's Start asks its own game object for a Fuel, checks it got one, and reads its Hours. The early return (lesson 1.12.5) handles the missing case first, so the rest of Start can use fuel safely.

                **Try this:** delete `torch.AddComponent<Fuel>();`. GetComponent gives null, and the warning `The Torch has no fuel.` is logged instead.
                """),
            new WorkedExample(
                "Locked or not",
                """
                using Sharpen.Engine;

                GameObject cellarDoor = new GameObject("Cellar Door");
                cellarDoor.AddComponent<Lock>().Needs = "iron key";
                GameObject gardenGate = new GameObject("Garden Gate");

                Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                hero.Doors = [cellarDoor, gardenGate];
                Application.Run();

                public class Lock : MonoBehaviour
                {
                    public string Needs { get; set; } = "";
                }

                public class Hero : MonoBehaviour
                {
                    public GameObject[] Doors { get; set; } = [];

                    void Start()
                    {
                        foreach (GameObject door in Doors)
                        {
                            if (door.TryGetComponent(out Lock doorLock))
                            {
                                Debug.Log($"The {door.name} is locked. It needs the {doorLock.Needs}.");
                            }
                            else
                            {
                                Debug.Log($"The {door.name} swings open.");
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The Cellar Door is locked. It needs the iron key.
                The Garden Gate swings open.
                ```

                The set-up hands the hero an array of doors, the way unit 5.5 will link them in the Inspector. For each door, TryGetComponent looks on that door's game object: the cellar door has a Lock, so the out variable holds it; the gate hasn't, so TryGetComponent gives false. The variable is called doorLock because lock is one of C#'s keywords.

                **Try this:** give the garden gate a Lock that needs the `rusty key`.
                """),
            new WorkedExample(
                "Built-in components too",
                """
                using Sharpen.Engine;

                new GameObject("Gate").AddComponent<Check>();
                Application.Run();

                public class Loot : MonoBehaviour
                {
                }

                public class Check : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"Its Transform: {GetComponent<Transform>() == transform}");
                        Debug.Log($"This script: {GetComponent<Check>() == this}");
                        Debug.Log($"No loot: {GetComponent<Loot>() == null}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Its Transform: True
                This script: True
                No loot: True
                ```

                GetComponent finds built-in components as well as scripts: asking for the Transform gives the same one `transform` does. Asking for the script's own type finds the script itself, `this` (lesson 2.1.8). Asking for one that isn't there gives null.

                **Try this:** add a Loot to the gate in the set-up. The last line becomes False.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject rock = new GameObject("Rock");
                Debug.Log(rock.GetComponent<Loot>() == null);

                public class Loot : MonoBehaviour
                {
                }
                """,
                "What does this print?",
                ["True", "False", "Nothing: an exception, because the rock has no Loot", "Nothing: it doesn't compile"],
                0,
                "GetComponent gives null when there's no such component. It's only using that null that would throw."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject chest = new GameObject("Chest");
                chest.AddComponent<Trap>();
                chest.AddComponent<Opener>();
                Application.Run();

                public class Lock : MonoBehaviour
                {
                }

                public class Trap : MonoBehaviour
                {
                }

                public class Opener : MonoBehaviour
                {
                    void Start()
                    {
                        if (TryGetComponent(out Lock found))
                        {
                            Debug.Log("It's locked.");
                        }
                        else if (TryGetComponent(out Trap trap))
                        {
                            Debug.Log("It's trapped!");
                        }
                        else
                        {
                            Debug.Log("It opens.");
                        }
                    }
                }
                """,
                "What does this print?",
                ["It's trapped!", "It's locked.", "It opens.", "It's locked., then It's trapped!"],
                0,
                "There's no Lock, so the first TryGetComponent is false. There is a Trap, so the second is true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The flame finds its fuel",
                Prompt = """
                    In Flame's Start, get the Fuel on its own game object with GetComponent, check it isn't null, and log how long the torch burns from the Fuel's Hours:

                    ```text
                    The Torch burns for 3 hours.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    torch.AddComponent<Fuel>();
                    torch.AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            // Get the Fuel on this game object, and log how long it burns.
                        }
                    }
                    """,
                ExpectedOutput = "The Torch burns for 3 hours.",
                MustContain = ["GetComponent<Fuel>()", "!= null", ".Hours}"],
                MustNotContain = ["3 hours"],
                Hint = "`Fuel? fuel = GetComponent<Fuel>();`, then log inside `if (fuel != null)`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    torch.AddComponent<Fuel>();
                    torch.AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel? fuel = GetComponent<Fuel>();
                            if (fuel != null)
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The strongbox's lock",
                Prompt = """
                    Write a program with a game object called `Strongbox`, holding a `Lock` script, whose string property `Needs` is set to `silver key`, and then an `Inspect` script. Inspect's Start uses TryGetComponent to find the Lock, and logs:

                    ```text
                    The Strongbox needs the silver key.
                    ```
                    """,
                ExpectedOutput = "The Strongbox needs the silver key.",
                MustContain = ["AddComponent<Lock>()", "AddComponent<Inspect>()", "TryGetComponent(out Lock"],
                MustNotContain = ["the silver key."],
                Hint = "Name the out variable something other than lock, which is a C# keyword: `if (TryGetComponent(out Lock found))`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject strongbox = new GameObject("Strongbox");
                    Lock boxLock = strongbox.AddComponent<Lock>();
                    boxLock.Needs = "silver key";
                    strongbox.AddComponent<Inspect>();
                    Application.Run();

                    public class Lock : MonoBehaviour
                    {
                        public string Needs { get; set; } = "";
                    }

                    public class Inspect : MonoBehaviour
                    {
                        void Start()
                        {
                            if (TryGetComponent(out Lock found))
                            {
                                Debug.Log($"The {name} needs the {found.Needs}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A bare shelf",
                Prompt = """
                    Write a program with a `Loot` script that has an int property `Gold`, and an `Inspect` script. Put only Inspect on a game object called `Bare Shelf`. Inspect's Start gets the Loot with GetComponent and checks it with `== null`, logging that there's none, or else how much gold it holds:

                    ```text
                    The Bare Shelf holds no loot.
                    ```
                    """,
                ExpectedOutput = "The Bare Shelf holds no loot.",
                MustContain = ["GetComponent<Loot>()", "== null", "else"],
                MustNotContain = ["\"The Bare Shelf"],
                Hint = "`Loot? loot = GetComponent<Loot>();` Then if it's null, log one line; else log the gold.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bare Shelf").AddComponent<Inspect>();
                    Application.Run();

                    public class Loot : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Inspect : MonoBehaviour
                    {
                        void Start()
                        {
                            Loot? loot = GetComponent<Loot>();
                            if (loot == null)
                            {
                                Debug.Log($"The {name} holds no loot.");
                            }
                            else
                            {
                                Debug.Log($"The {name} holds {loot.Gold} gold.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Look into the well",
                Prompt = """
                    The traveller is handed the well. In Start, check Well isn't null and use TryGetComponent on it to find its Bucket, then log:

                    ```text
                    Ayla looks into the Well: 4 litres.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject well = new GameObject("Well");
                    well.AddComponent<Bucket>().Litres = 4;

                    Traveller traveller = new GameObject("Ayla").AddComponent<Traveller>();
                    traveller.Well = well;
                    Application.Run();

                    public class Bucket : MonoBehaviour
                    {
                        public int Litres { get; set; }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        public GameObject? Well { get; set; }

                        void Start()
                        {
                            // Find the Bucket on Well, and log how much it holds.
                        }
                    }
                    """,
                ExpectedOutput = "Ayla looks into the Well: 4 litres.",
                MustContain = ["Well.TryGetComponent(out Bucket", "Well != null"],
                MustNotContain = ["4 litres", "the Well:"],
                Hint = "`if (Well != null && Well.TryGetComponent(out Bucket bucket))`, then log with name, Well.name and bucket.Litres.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject well = new GameObject("Well");
                    well.AddComponent<Bucket>().Litres = 4;

                    Traveller traveller = new GameObject("Ayla").AddComponent<Traveller>();
                    traveller.Well = well;
                    Application.Run();

                    public class Bucket : MonoBehaviour
                    {
                        public int Litres { get; set; }
                    }

                    public class Traveller : MonoBehaviour
                    {
                        public GameObject? Well { get; set; }

                        void Start()
                        {
                            if (Well != null && Well.TryGetComponent(out Bucket bucket))
                            {
                                Debug.Log($"{name} looks into the {Well.name}: {bucket.Litres} litres.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a program with a game object called `Torch`, holding a `Fuel` script, whose int property `Hours` starts at 3, and then a `Flame` script. Flame's Start uses TryGetComponent to find the Fuel and log how long the torch burns, or else logs a warning, `The Torch has no fuel.`, with Debug.LogWarning:

                    ```text
                    The Torch burns for 3 hours.
                    ```
                    """,
                ExpectedOutput = "The Torch burns for 3 hours.",
                MustContain = ["TryGetComponent(out Fuel", "LogWarning", "else"],
                MustNotContain = ["3 hours"],
                Hint = "if (TryGetComponent(out Fuel fuel)) logs the hours; the else logs the warning.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    torch.AddComponent<Fuel>();
                    torch.AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            if (TryGetComponent(out Fuel fuel))
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                            else
                            {
                                Debug.LogWarning($"The {name} has no fuel.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Ilsa loots the vault",
                Prompt = """
                    Ilsa is handed three targets; some hold Loot and some don't. In Start, go through the targets: log each one's gold and add it to the total, or log that it's empty. The last line is already there:

                    ```text
                    Old Chest: 12 gold
                    Broken Crate: empty
                    Iron Chest: 30 gold
                    Total: 42 gold
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject oldChest = new GameObject("Old Chest");
                    oldChest.AddComponent<Loot>().Gold = 12;
                    GameObject crate = new GameObject("Broken Crate");
                    GameObject ironChest = new GameObject("Iron Chest");
                    ironChest.AddComponent<Loot>().Gold = 30;

                    Looter looter = new GameObject("Ilsa").AddComponent<Looter>();
                    looter.Targets = [oldChest, crate, ironChest];
                    Application.Run();

                    public class Loot : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Looter : MonoBehaviour
                    {
                        public GameObject[] Targets { get; set; } = [];

                        void Start()
                        {
                            int total = 0;
                            // Log each target's gold, or that it's empty, and add up the total.
                            Debug.Log($"Total: {total} gold");
                        }
                    }
                    """,
                ExpectedOutput = "Old Chest: 12 gold\nBroken Crate: empty\nIron Chest: 30 gold\nTotal: 42 gold",
                MustContain = ["foreach", "TryGetComponent(out Loot", "total += "],
                MustNotContain = ["12 gold\"", "42"],
                Hint = "A foreach over Targets; inside it, `if (target.TryGetComponent(out Loot loot))` logs and adds loot.Gold, and the else logs `empty`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject oldChest = new GameObject("Old Chest");
                    oldChest.AddComponent<Loot>().Gold = 12;
                    GameObject crate = new GameObject("Broken Crate");
                    GameObject ironChest = new GameObject("Iron Chest");
                    ironChest.AddComponent<Loot>().Gold = 30;

                    Looter looter = new GameObject("Ilsa").AddComponent<Looter>();
                    looter.Targets = [oldChest, crate, ironChest];
                    Application.Run();

                    public class Loot : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Looter : MonoBehaviour
                    {
                        public GameObject[] Targets { get; set; } = [];

                        void Start()
                        {
                            int total = 0;
                            foreach (GameObject target in Targets)
                            {
                                if (target.TryGetComponent(out Loot loot))
                                {
                                    Debug.Log($"{target.name}: {loot.Gold} gold");
                                    total += loot.Gold;
                                }
                                else
                                {
                                    Debug.Log($"{target.name}: empty");
                                }
                            }

                            Debug.Log($"Total: {total} gold");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ask once, keep it",
                Prompt = """
                    Write a program with a `Fuel` script, with an int property `Hours`, and a `Lantern` script. Put both on a game object called `Lantern`, with the Fuel's Hours set to 5. Lantern keeps the Fuel in a field, `private Fuel? _fuel;`, which Start fills once with GetComponent. A method, `Burn(int hours)`, uses the field: it logs a warning if there's no fuel, says there isn't enough oil if Hours is less than hours, and otherwise takes the hours off and says what's left. Start calls Burn(2) three times:

                    ```text
                    Burned 2 hours. 3 left.
                    Burned 2 hours. 1 left.
                    Not enough oil: 1 left.
                    ```
                    """,
                ExpectedOutput = "Burned 2 hours. 3 left.\nBurned 2 hours. 1 left.\nNot enough oil: 1 left.",
                MustContain = ["private Fuel? _fuel;", "_fuel = GetComponent<Fuel>()", "void Burn(int hours)"],
                MustNotContain = ["3 left", "1 left"],
                Hint = "Burn starts with `if (_fuel == null)` and returns. Then a second check for not enough oil, and then `_fuel.Hours -= hours;`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject lantern = new GameObject("Lantern");
                    lantern.AddComponent<Fuel>().Hours = 5;
                    lantern.AddComponent<Lantern>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; }
                    }

                    public class Lantern : MonoBehaviour
                    {
                        private Fuel? _fuel;

                        void Start()
                        {
                            _fuel = GetComponent<Fuel>();
                            Burn(2);
                            Burn(2);
                            Burn(2);
                        }

                        private void Burn(int hours)
                        {
                            if (_fuel == null)
                            {
                                Debug.LogWarning($"The {name} has no fuel.");
                                return;
                            }

                            if (_fuel.Hours < hours)
                            {
                                Debug.Log($"Not enough oil: {_fuel.Hours} left.");
                                return;
                            }

                            _fuel.Hours -= hours;
                            Debug.Log($"Burned {hours} hours. {_fuel.Hours} left.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The healer's round",
                Prompt = """
                    Write a program with a `Health` script, with int properties `Current` and `Max` (Max starts at 30), and a `Healer` script on a game object called `Priestess`. The healer is handed three patients: `Brom`, with Health and Current 12; a `Training Dummy`, with no Health; and `Ayla`, with Health and Current 30. Healer has a constant `Power` of 10. For each patient, it logs that they can't be healed, that they're already at full health, or heals them by Power, but never past Max, and logs their new health. Last, it logs how many it healed:

                    ```text
                    Brom heals 10: 22/30.
                    The Training Dummy can't be healed.
                    Ayla is already at full health.
                    Healed 1 of 3.
                    ```
                    """,
                ExpectedOutput = "Brom heals 10: 22/30.\nThe Training Dummy can't be healed.\nAyla is already at full health.\nHealed 1 of 3.",
                MustContain = ["AddComponent<Healer>()", "TryGetComponent(out Health", "const int Power = 10;"],
                MustNotContain = ["22/30", "Healed 1"],
                Hint = "`if (!patient.TryGetComponent(out Health health))` handles the dummy first. Then compare Current with Max. The amount to heal is `Math.Min(Power, health.Max - health.Current)`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject brom = new GameObject("Brom");
                    brom.AddComponent<Health>().Current = 12;
                    GameObject dummy = new GameObject("Training Dummy");
                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<Health>().Current = 30;

                    Healer healer = new GameObject("Priestess").AddComponent<Healer>();
                    healer.Patients = [brom, dummy, ayla];
                    Application.Run();

                    public class Health : MonoBehaviour
                    {
                        public int Current { get; set; }
                        public int Max { get; set; } = 30;
                    }

                    public class Healer : MonoBehaviour
                    {
                        private const int Power = 10;

                        public GameObject[] Patients { get; set; } = [];

                        void Start()
                        {
                            int healed = 0;
                            foreach (GameObject patient in Patients)
                            {
                                if (!patient.TryGetComponent(out Health health))
                                {
                                    Debug.Log($"The {patient.name} can't be healed.");
                                }
                                else if (health.Current >= health.Max)
                                {
                                    Debug.Log($"{patient.name} is already at full health.");
                                }
                                else
                                {
                                    int amount = Math.Min(Power, health.Max - health.Current);
                                    health.Current += amount;
                                    healed++;
                                    Debug.Log($"{patient.name} heals {amount}: {health.Current}/{health.Max}.");
                                }
                            }

                            Debug.Log($"Healed {healed} of {Patients.Length}.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.3.5.pc1",
                Title = "The flame asks for its fuel, in Unity",
                Steps = """
                    1. Open Practice. Change Fuel and Flame, from lesson 5.3.2, to the code below, and save both. Fuel now only holds data.
                    2. In Unity, click Brazier, which holds both. Press Play, read the Console window, and press Play to stop.
                    3. Remove Fuel from Brazier with the ⋮ menu on its title, and Remove Component. Press Play again, then stop.
                    4. Press Ctrl+Z to put Fuel back, and save the scene.

                    ```
                    using UnityEngine;

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            if (TryGetComponent(out Fuel fuel))
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                            else
                            {
                                Debug.LogWarning($"The {name} has no fuel.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    With both components, the Console window shows `The Brazier burns for 3 hours.`, among the lines from earlier lessons' game objects. With Fuel removed, it shows a yellow warning instead: `The Brazier has no fuel.`
                    """,
                Troubleshooting = """
                    - There's no Brazier: make one with GameObject > Create Empty, and add Flame and Fuel with Add Component.
                    - The old lines, such as `oil for 3 hours`, still appear: a script wasn't saved. Save it in your IDE and switch back to Unity.
                    - Nothing is logged: check Flame is on Brazier and its Start has a capital S.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.5.d1",
                Prompt = """
                    This should log `The Torch burns for 3 hours.`, but it logs `NullReferenceException: Object reference not set to an instance of an object.` Give the torch its fuel, and make Flame check what GetComponent gives, logging the warning `The Torch has no fuel.` when there's none.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    torch.AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel? fuel = GetComponent<Fuel>();
                            Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Torch burns for 3 hours.",
                Hint = "Two changes: an AddComponent<Fuel>() in the set-up, and an `if (fuel == null)` with a warning and a return before fuel is used.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject torch = new GameObject("Torch");
                    torch.AddComponent<Fuel>();
                    torch.AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel? fuel = GetComponent<Fuel>();
                            if (fuel == null)
                            {
                                Debug.LogWarning($"The {name} has no fuel.");
                                return;
                            }

                            Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.3.5.d2",
                Prompt = """
                    This won't build: **CS0428**, Cannot convert method group 'GetComponent' to non-delegate type. Fix it so it logs:

                    ```text
                    The Lantern burns for 8 hours.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject lantern = new GameObject("Lantern");
                    lantern.AddComponent<Fuel>().Hours = 8;
                    lantern.AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; }
                    }

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel? fuel = GetComponent<Fuel>;
                            if (fuel != null)
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The Lantern burns for 8 hours.",
                Hint = "GetComponent is a method. What does a method call always end with?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject lantern = new GameObject("Lantern");
                    lantern.AddComponent<Fuel>().Hours = 8;
                    lantern.AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; }
                    }

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel? fuel = GetComponent<Fuel>();
                            if (fuel != null)
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does GetComponent<Lock>() give when the game object has no Lock?",
                null,
                ["null", "A new Lock, added for you", "An exception, straight away", "The game object's Transform"],
                0,
                "It gives null. Only using that null throws, which is why you check first."),
            new QuizQuestion(
                "In a script, where does a plain `GetComponent<Fuel>()` look?",
                null,
                ["On the game object the script is on", "On every game object in the scene", "On the script's parent", "In the Project window"],
                0,
                "To look on another game object, call it on that game object: `door.GetComponent<Lock>()`."),
            new QuizQuestion(
                "What does this do?",
                "if (chest.TryGetComponent(out Lock found)) { Debug.Log(found.Needs); }",
                ["Logs what the chest's lock needs, if it has a Lock, and does nothing if not", "Adds a Lock to the chest", "Throws if the chest has no Lock", "Logs null when there's no Lock"],
                0,
                "TryGetComponent gives true and the component, or false, so the if only runs when there is one."),
            new QuizQuestion(
                "Why check a Unity object with `== null` rather than `is null`?",
                null,
                ["Unity gives its objects their own ==, which is the check Unity means; lesson 5.4.9 explains why", "is null doesn't compile in Unity", "== null is faster to type", "They always give the same answer"],
                0,
                "Unity's == knows things about its objects that is null doesn't."),
            new QuizQuestion(
                "A script needs its game object's Fuel many times. What's the best way?",
                null,
                ["Get it once in Start, keep it in a field, and use the field", "Call GetComponent every time", "Add a new Fuel every time", "Make it with new Fuel()"],
                0,
                "GetComponent searches each time it's called. A field remembers the answer."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.5.c1", "What does GetComponent<T>() give?", "The first component of type T on the game object, or null if there's none. Check with == null before using it."),
            new RecapCard("5.3.5.c2", "How does TryGetComponent work?", "if (TryGetComponent(out Fuel fuel)) { ... }: true with the component in fuel, or false if there's none."),
            new RecapCard("5.3.5.c3", "How do you get a component on another game object?", "Call GetComponent or TryGetComponent on that game object, or on any of its components: door.GetComponent<Lock>()."),
        ],
    };

    private static LessonContent RequireComponentPartsThatComeTogether() => new()
    {
        LessonId = "5.3.6",
        Concept = """
            A Flame is no use without a Fuel. Last lesson, Flame checked for one and warned when it was missing. Better still is a Flame that can't be added without a Fuel at all.

            `[RequireComponent(typeof(Fuel))]`, written above a script's class, tells Unity that the script needs a Fuel on the same game object. Whenever a Flame is added, Unity adds a Fuel first, if the game object doesn't have one already.

            **Why you'd want it.** Emberfall will have dozens of components that only work in pairs: a hero's sheet needs health, a lantern needs oil, a door needs hinges. Forgetting one is an easy mistake, and it only shows up when the game runs. RequireComponent makes the mistake impossible to make.

            Think of buying a torch that comes with its batteries in the box. You can't forget them, because they arrive with it.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Torch").AddComponent<Flame>();
            Application.Run();

            public class Fuel : MonoBehaviour
            {
                public int Hours { get; set; } = 3;
            }

            [RequireComponent(typeof(Fuel))]
            public class Flame : MonoBehaviour
            {
                void Start()
                {
                    Fuel fuel = GetComponent<Fuel>()!;
                    Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                }
            }
            ```

            ```text
            The Torch burns for 3 hours.
            ```

            **Piece by piece:**

            - `[RequireComponent(...)]` is an attribute (lesson 1.16.4): a note on the Flame class that Unity reads when a Flame is added.
            - `typeof(Fuel)` hands over the Fuel type as a value (lesson 4.8.7), since an attribute can only be given values the compiler knows as it compiles.
            - The set-up only adds a Flame, but the torch ends up with a Transform, a Fuel and a Flame.
            - `GetComponent<Fuel>()!` uses the null-forgiving operator (lesson 2.5.9): the attribute promises a Fuel is there, and the ! tells the compiler so. In Unity, without nullable reference types switched on, it's just `GetComponent<Fuel>()`.

            **If there's one already.** Unity only adds the required component when the game object hasn't got one. Add a Fuel with Hours 8 first, then the Flame, and the Flame uses that Fuel. `GetComponents<T>()`, with an s, gives every T on a game object as an array, so `GetComponents<Fuel>().Length` would say 1.

            **More than one.** One attribute can name up to three types, such as `[RequireComponent(typeof(Health), typeof(Mana))]`, and a class can have more than one RequireComponent above it.

            **In the Editor.** Add a Flame with Add Component, and the Fuel appears in the Inspector with it. Try to remove the Fuel while the Flame is there, and Unity refuses, with a message that Flame depends on it.

            **Only when it's added.** Unity checks the requirement when the component is added, and only then. Put the attribute on Flame after you've already set up game objects with a Flame and no Fuel, and they stay that way: remove the Flame and add it again to get its Fuel.

            **The rules:**

            1. Put `[RequireComponent(typeof(Other))]` above the class that needs the other one.
            2. Adding the class adds the other first, unless it's already there.
            3. Up to three types in one attribute, and as many attributes as you need.
            4. It's checked when the component is added, not afterwards.

            **Common mistakes:**

            - `[RequireComponent(Fuel)]`, without typeof: **CS0119**, 'Fuel' is a type, which is not valid in the given context.
            - Putting it above the wrong class: the attribute goes on the one that needs the other, Flame, naming the one it needs, Fuel.
            - Expecting it to fix game objects set up before you wrote it.
            """,
        UnderTheHood = """
            **How Unity knows.** An attribute is stored with the class, as data that code can read while the program runs. That reading is called reflection. AddComponent reads the class's RequireComponent attributes before it adds the component, adds each required type the game object hasn't got, and only then adds the one you asked for. The Inspector's Add Component button does the same, and so does Sharpen Engine's AddComponent.

            **Why only when added.** Unity doesn't go back over every game object each time a script changes. The requirement is a rule about adding, so a game object set up before the rule existed isn't touched. That's why a script can still check for the component, as lesson 5.3.5 did, when being wrong would be costly.

            **A sibling attribute.** Unity has another attribute for components, DisallowMultipleComponent, which stops a game object holding two of the same script. Sharpen Engine has it too.
            """,
        Examples =
        [
            new WorkedExample(
                "A flame that brings its fuel",
                """
                using Sharpen.Engine;

                new GameObject("Torch").AddComponent<Flame>();
                Application.Run();

                public class Fuel : MonoBehaviour
                {
                    public int Hours { get; set; } = 3;
                }

                [RequireComponent(typeof(Fuel))]
                public class Flame : MonoBehaviour
                {
                    void Start()
                    {
                        Fuel fuel = GetComponent<Fuel>()!;
                        Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                    }
                }
                """,
                """
                This prints `The Torch burns for 3 hours.`

                Only a Flame is added, but the attribute makes AddComponent add a Fuel first. So when Flame's Start asks for the Fuel, it's there, with its starting Hours.

                **Try this:** delete the attribute line. GetComponent gives null, and the ! only silenced the compiler: Start throws a NullReferenceException, which is logged.
                """),
            new WorkedExample(
                "One there already",
                """
                using Sharpen.Engine;

                GameObject lantern = new GameObject("Lantern");
                lantern.AddComponent<Fuel>().Hours = 8;
                lantern.AddComponent<Flame>();
                Debug.Log($"Fuel components: {lantern.GetComponents<Fuel>().Length}");
                Application.Run();

                public class Fuel : MonoBehaviour
                {
                    public int Hours { get; set; } = 3;
                }

                [RequireComponent(typeof(Fuel))]
                public class Flame : MonoBehaviour
                {
                    void Start()
                    {
                        Fuel fuel = GetComponent<Fuel>()!;
                        Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Fuel components: 1
                The Lantern burns for 8 hours.
                ```

                The lantern already has a Fuel, with Hours 8, when the Flame is added, so no second Fuel is added. GetComponents, with an s, gives every Fuel on the lantern as an array, and there's one.

                **Try this:** swap the two AddComponent lines. Now the Flame brings a Fuel with 3 Hours, and the second line adds another Fuel, with 8. The count is 2. On your phone the flame burns for 3 hours, because Sharpen Engine's GetComponent gives the first; Unity doesn't promise which of the two it gives.
                """),
            new WorkedExample(
                "Two requirements",
                """
                using Sharpen.Engine;

                new GameObject("Brom").AddComponent<Hero>();
                Application.Run();

                public class Health : MonoBehaviour
                {
                    public int Max { get; set; } = 30;
                }

                public class Stats : MonoBehaviour
                {
                    public int Might { get; set; } = 6;
                }

                [RequireComponent(typeof(Health), typeof(Stats))]
                public class Hero : MonoBehaviour
                {
                    void Start()
                    {
                        Health health = GetComponent<Health>()!;
                        Stats stats = GetComponent<Stats>()!;
                        Debug.Log($"{name}: {health.Max} health, might {stats.Might}.");
                    }
                }
                """,
                """
                This prints `Brom: 30 health, might 6.`

                One attribute names two types, so adding a Hero adds a Health and a Stats first. Brom ends up with four components: Transform, Health, Stats and Hero.

                **Try this:** add a third class, Purse, with an int Gold, and add `typeof(Purse)` to the attribute. Log the gold too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject torch = new GameObject("Torch");
                torch.AddComponent<Flame>();
                Debug.Log(torch.GetComponent<Fuel>() == null);

                public class Fuel : MonoBehaviour
                {
                }

                [RequireComponent(typeof(Fuel))]
                public class Flame : MonoBehaviour
                {
                }
                """,
                "What does this print?",
                ["False", "True", "Nothing: it doesn't compile", "Nothing: an exception"],
                0,
                "Adding the Flame added a Fuel first, so GetComponent finds one and the answer isn't null."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject lantern = new GameObject("Lantern");
                lantern.AddComponent<Fuel>();
                lantern.AddComponent<Flame>();
                lantern.AddComponent<Flame>();
                Debug.Log(lantern.GetComponents<Fuel>().Length);

                public class Fuel : MonoBehaviour
                {
                }

                [RequireComponent(typeof(Fuel))]
                public class Flame : MonoBehaviour
                {
                }
                """,
                "What does this print?",
                ["1", "2", "3", "0"],
                0,
                "The lantern has a Fuel before either Flame is added, so neither Flame adds another."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Fuel included",
                Prompt = """
                    Only a Flame is added, so this warns `The Torch has no fuel.` Without adding the Fuel in the set-up, make Flame require a Fuel, so it logs:

                    ```text
                    The Torch burns for 3 hours.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            if (TryGetComponent(out Fuel fuel))
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                            else
                            {
                                Debug.LogWarning($"The {name} has no fuel.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The Torch burns for 3 hours.",
                MustContain = ["[RequireComponent(typeof(Fuel))]"],
                MustNotContain = ["AddComponent<Fuel>"],
                Hint = "The attribute goes on the line above `public class Flame`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            if (TryGetComponent(out Fuel fuel))
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                            else
                            {
                                Debug.LogWarning($"The {name} has no fuel.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A door needs hinges",
                Prompt = """
                    Write a program with a `Hinges` script, with a bool property `Creaky` that starts true, and a `Door` script that requires Hinges. Add only a Door, to a game object called `Cellar Door`. Door's Start gets the Hinges and logs whether the door creaks:

                    ```text
                    The Cellar Door creaks open.
                    ```

                    If Creaky were false, it would log `The Cellar Door opens quietly.`
                    """,
                ExpectedOutput = "The Cellar Door creaks open.",
                MustContain = ["[RequireComponent(typeof(Hinges))]", "GetComponent<Hinges>()", "AddComponent<Door>()"],
                MustNotContain = ["AddComponent<Hinges>", "\"The Cellar Door"],
                Hint = "Use ?: to choose the line: `hinges.Creaky ? ... : ...`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Cellar Door").AddComponent<Door>();
                    Application.Run();

                    public class Hinges : MonoBehaviour
                    {
                        public bool Creaky { get; set; } = true;
                    }

                    [RequireComponent(typeof(Hinges))]
                    public class Door : MonoBehaviour
                    {
                        void Start()
                        {
                            Hinges hinges = GetComponent<Hinges>()!;
                            Debug.Log(hinges.Creaky ? $"The {name} creaks open." : $"The {name} opens quietly.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Every hero has health",
                Prompt = """
                    Write a program with a `Health` script, with an int property `Max` that starts at 30, and a `Hero` script that requires Health. Add only a Hero, to a game object called `Brom`. Hero's Start logs:

                    ```text
                    Brom has 30 health.
                    ```
                    """,
                ExpectedOutput = "Brom has 30 health.",
                MustContain = ["[RequireComponent(typeof(Health))]", "GetComponent<Health>()", "AddComponent<Hero>()"],
                MustNotContain = ["AddComponent<Health>", "30 health"],
                Hint = "The attribute goes above Hero. In Start, `Health health = GetComponent<Health>()!;`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Brom").AddComponent<Hero>();
                    Application.Run();

                    public class Health : MonoBehaviour
                    {
                        public int Max { get; set; } = 30;
                    }

                    [RequireComponent(typeof(Health))]
                    public class Hero : MonoBehaviour
                    {
                        void Start()
                        {
                            Health health = GetComponent<Health>()!;
                            Debug.Log($"{name} has {health.Max} health.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.6.e4",
                Tier = ExerciseTier.Core,
                Title = "How many straps?",
                Prompt = """
                    The shield already has a Strap when the Shield script, which requires one, is added. After both lines, log how many Straps it has, worked out with GetComponents:

                    ```text
                    Straps: 1
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject shield = new GameObject("Oak Shield");
                    shield.AddComponent<Strap>();
                    shield.AddComponent<Shield>();

                    public class Strap : MonoBehaviour
                    {
                    }

                    [RequireComponent(typeof(Strap))]
                    public class Shield : MonoBehaviour
                    {
                    }
                    """,
                ExpectedOutput = "Straps: 1",
                MustContain = ["GetComponents<Strap>().Length"],
                MustNotContain = ["Straps: 1"],
                Hint = "GetComponents, with an s, gives an array. Its Length is the count.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject shield = new GameObject("Oak Shield");
                    shield.AddComponent<Strap>();
                    shield.AddComponent<Shield>();
                    Debug.Log($"Straps: {shield.GetComponents<Strap>().Length}");

                    public class Strap : MonoBehaviour
                    {
                    }

                    [RequireComponent(typeof(Strap))]
                    public class Shield : MonoBehaviour
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a program with a `Fuel` script, whose int property `Hours` starts at 3, and a `Flame` script that requires a Fuel. Add only a Flame, to a game object called `Brazier`. Flame's Start gets the Fuel and logs:

                    ```text
                    The Brazier burns for 3 hours.
                    ```
                    """,
                ExpectedOutput = "The Brazier burns for 3 hours.",
                MustContain = ["[RequireComponent(typeof(Fuel))]", "GetComponent<Fuel>()", "AddComponent<Flame>()"],
                MustNotContain = ["AddComponent<Fuel>", "3 hours"],
                Hint = "An attribute with typeof above Flame, and GetComponent with ! inside Start.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Brazier").AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel fuel = GetComponent<Fuel>()!;
                            Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A mage's two needs",
                Prompt = """
                    Write a program with a `Health` script, whose int property `Max` starts at 24, a `Mana` script, whose int property `Max` starts at 40, and a `Mage` script that requires both, in one attribute. Add only a Mage, to a game object called `Ilsa`. Mage's Start logs:

                    ```text
                    Ilsa: 24 health, 40 mana.
                    ```
                    """,
                ExpectedOutput = "Ilsa: 24 health, 40 mana.",
                MustContain = ["[RequireComponent(typeof(Health), typeof(Mana))]", "AddComponent<Mage>()"],
                MustNotContain = ["AddComponent<Health>", "AddComponent<Mana>", "24 health", "40 mana"],
                Hint = "Separate the two typeof values with a comma inside one attribute. In Start, get each with GetComponent and !.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ilsa").AddComponent<Mage>();
                    Application.Run();

                    public class Health : MonoBehaviour
                    {
                        public int Max { get; set; } = 24;
                    }

                    public class Mana : MonoBehaviour
                    {
                        public int Max { get; set; } = 40;
                    }

                    [RequireComponent(typeof(Health), typeof(Mana))]
                    public class Mage : MonoBehaviour
                    {
                        void Start()
                        {
                            Health health = GetComponent<Health>()!;
                            Mana mana = GetComponent<Mana>()!;
                            Debug.Log($"{name}: {health.Max} health, {mana.Max} mana.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Set up the fuel that came with it",
                Prompt = """
                    Adding the Flame brings a Fuel with 3 Hours. Before the game plays, get that Fuel from the watchfire and set its Hours to 12, without adding another, so it logs:

                    ```text
                    The Watchfire burns for 12 hours.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject watchfire = new GameObject("Watchfire");
                    watchfire.AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel fuel = GetComponent<Fuel>()!;
                            Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Watchfire burns for 12 hours.",
                MustContain = ["watchfire.GetComponent<Fuel>()", ".Hours = 12;"],
                MustNotContain = ["AddComponent<Fuel>", "} = 12;"],
                Hint = "After the AddComponent line, `watchfire.GetComponent<Fuel>()!.Hours = 12;`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject watchfire = new GameObject("Watchfire");
                    watchfire.AddComponent<Flame>();
                    watchfire.GetComponent<Fuel>()!.Hours = 12;
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel fuel = GetComponent<Fuel>()!;
                            Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A hero, assembled",
                Prompt = """
                    Write a program with three data scripts, `Health` (int `Max`), `Stats` (int `Might`) and `Purse` (int `Gold`), and a `Hero` script that requires all three in one attribute. Add only a Hero, to a game object called `Ayla`. Then, before the game plays, get each of the three from Ayla and set Max to 34, Might to 7 and Gold to 15. Hero's Start logs a character sheet, ending with how many components Ayla holds, from `GetComponents<Component>()`:

                    ```text
                    == Ayla ==
                    Health: 34
                    Might: 7
                    Gold: 15
                    Components: 5
                    ```
                    """,
                ExpectedOutput = "== Ayla ==\nHealth: 34\nMight: 7\nGold: 15\nComponents: 5",
                MustContain = ["[RequireComponent(typeof(Health), typeof(Stats), typeof(Purse))]", "GetComponents<Component>().Length", "AddComponent<Hero>()"],
                MustNotContain = ["AddComponent<Health>", "AddComponent<Stats>", "AddComponent<Purse>", "Components: 5", "Health: 34"],
                Hint = "After adding the Hero, `ayla.GetComponent<Health>()!.Max = 34;` and the same for the others. Component is the class every component inherits, so GetComponents<Component>() gives them all, Transform included.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    ayla.AddComponent<Hero>();
                    ayla.GetComponent<Health>()!.Max = 34;
                    ayla.GetComponent<Stats>()!.Might = 7;
                    ayla.GetComponent<Purse>()!.Gold = 15;
                    Application.Run();

                    public class Health : MonoBehaviour
                    {
                        public int Max { get; set; }
                    }

                    public class Stats : MonoBehaviour
                    {
                        public int Might { get; set; }
                    }

                    public class Purse : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    [RequireComponent(typeof(Health), typeof(Stats), typeof(Purse))]
                    public class Hero : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"== {name} ==");
                            Debug.Log($"Health: {GetComponent<Health>()!.Max}");
                            Debug.Log($"Might: {GetComponent<Stats>()!.Might}");
                            Debug.Log($"Gold: {GetComponent<Purse>()!.Gold}");
                            Debug.Log($"Components: {GetComponents<Component>().Length}");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.3.6.pc1",
                Title = "A flame that brings its fuel, in the Editor",
                Steps = """
                    1. Open Practice. Change Flame to the code below, and save. It keeps its check, for game objects set up before the attribute.
                    2. Choose GameObject > Create Empty, and name it Watchfire. Click Add Component, and add Flame.
                    3. Look at Watchfire's Inspector. Then open the ⋮ menu on Fuel's title and choose Remove Component.
                    4. Press Play, read the Console window, and press Play to stop. Save the scene.

                    ```
                    using UnityEngine;

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            if (TryGetComponent(out Fuel fuel))
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                            else
                            {
                                Debug.LogWarning($"The {name} has no fuel.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Adding Flame added Fuel (Script) too, so Watchfire holds Transform, Fuel and Flame. Removing Fuel is refused, with a message that Flame depends on it. Playing logs `The Watchfire burns for 3 hours.`, among the lines from earlier lessons' game objects, such as `The Brazier burns for 3 hours.`
                    """,
                Troubleshooting = """
                    - No Fuel appeared: the script wasn't saved before you added Flame, or there's a red error. Save, fix any error, then remove Flame and add it again.
                    - A red error about RequireComponent: check the spelling and the brackets, `[RequireComponent(typeof(Fuel))]`, on the line above the class.
                    - Fuel was removed after all: there's no Flame on that game object. Click the right one.
                    """,
            },
            new PcTask
            {
                Id = "5.3.6.pc2",
                Title = "Only checked when it's added",
                Steps = """
                    1. In your IDE, put `//` in front of the RequireComponent line, so it's a comment, and save.
                    2. In Unity, make an empty game object called Old Torch, and add Flame to it. No Fuel comes with it.
                    3. Take the `//` off again, and save. Look at Old Torch's Inspector, then press Play and stop.
                    4. Remove Flame from Old Torch, and add it again with Add Component. Look at the Inspector, and save the scene.
                    """,
                Expected = """
                    After step 3, Old Torch still holds only Transform and Flame, and playing logs the yellow warning `The Old Torch has no fuel.`: the requirement wasn't there when Flame was added. After step 4, adding Flame brings its Fuel.
                    """,
                Troubleshooting = """
                    - A Fuel came with Flame in step 2: the comment wasn't saved, or Unity hadn't compiled it yet. Wait for Unity to finish, then remove both and try again.
                    - The warning doesn't appear: Clear on Play may be off, so look further down, or turn it on (lesson 5.1.7).
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.6.d1",
                Prompt = """
                    This won't build: **CS0119**, 'Fuel' is a type, which is not valid in the given context. Fix it so it logs:

                    ```text
                    The Torch burns for 3 hours.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(Fuel)]
                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel fuel = GetComponent<Fuel>()!;
                            Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                        }
                    }
                    """,
                ExpectedOutput = "The Torch burns for 3 hours.",
                Hint = "An attribute takes a type as a value. Which operator turns a type into a value?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            Fuel fuel = GetComponent<Fuel>()!;
                            Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.3.6.d2",
                Prompt = """
                    This should log `The Torch burns for 3 hours.`, but it logs the warning `The Torch has no fuel.` The attribute is there, but it's in the wrong place. Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Flame>();
                    Application.Run();

                    [RequireComponent(typeof(Flame))]
                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            if (TryGetComponent(out Fuel fuel))
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                            else
                            {
                                Debug.LogWarning($"The {name} has no fuel.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The Torch burns for 3 hours.",
                Hint = "The attribute goes on the class that needs the other one, and names the one it needs. Which is added in the set-up?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Flame>();
                    Application.Run();

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            if (TryGetComponent(out Fuel fuel))
                            {
                                Debug.Log($"The {name} burns for {fuel.Hours} hours.");
                            }
                            else
                            {
                                Debug.LogWarning($"The {name} has no fuel.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `[RequireComponent(typeof(Fuel))]` above Flame do?",
                null,
                ["Whenever a Flame is added, a Fuel is added first if the game object hasn't got one", "It adds a Flame whenever a Fuel is added", "It checks for a Fuel every frame", "It stops a game object holding two Flames"],
                0,
                "The attribute goes on the class that needs the other one, and Unity reads it when that class is added."),
            new QuizQuestion(
                "A lantern already has a Fuel when a Flame, which requires one, is added. How many Fuels does it have?",
                null,
                ["One", "Two", "None: the old one is replaced", "It depends on the Fuel's Hours"],
                0,
                "Unity only adds the required component when the game object hasn't got one."),
            new QuizQuestion(
                "Why is typeof needed in `[RequireComponent(typeof(Fuel))]`?",
                null,
                ["An attribute needs the type as a value, and typeof turns a type into one", "typeof makes a new Fuel", "It's only needed in Sharpen, not Unity", "It makes the attribute faster"],
                0,
                "Without typeof, Fuel is a type in a place that wants a value: CS0119."),
            new QuizQuestion(
                "You add RequireComponent to Flame after setting up a torch with a Flame and no Fuel. What happens to that torch?",
                null,
                ["Nothing: it still has no Fuel, because the requirement is only checked when Flame is added", "Unity adds a Fuel to it straight away", "Unity removes its Flame", "It won't play until you fix it"],
                0,
                "Remove the Flame and add it again, and the Fuel comes with it."),
            new QuizQuestion(
                "In the Editor, you try to remove a Fuel that a Flame on the same game object requires. What happens?",
                null,
                ["Unity refuses, saying Flame depends on it", "The Flame is removed too", "The Fuel is removed, and Flame breaks when you play", "Unity asks for a new Fuel"],
                0,
                "RequireComponent guards the requirement in the Editor too."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.6.c1", "What does [RequireComponent(typeof(Fuel))] do, and where does it go?", "Above the class that needs a Fuel: adding that class adds a Fuel first, if the game object hasn't got one."),
            new RecapCard("5.3.6.c2", "When does Unity check RequireComponent?", "Only when the component is added, in the Editor or with AddComponent. Game objects set up earlier aren't changed."),
            new RecapCard("5.3.6.c3", "How many types can one RequireComponent name?", "Up to three, such as [RequireComponent(typeof(Health), typeof(Mana))]. Use more attributes for more."),
        ],
    };

    private static LessonContent ActiveAndEnabled() => new()
    {
        LessonId = "5.3.7",
        Concept = """
            Not everything in a scene should be in play all the time. A hidden passage waits until the lever is pulled; the room you've left shouldn't keep running. Unity has two switches for this: one for a whole game object, and one for a single component.

            **Active** is whether a game object is switched on. An inactive game object, and everything under it, is left out of the game until it's active again: its scripts aren't run, and the Hierarchy shows it greyed out. **Enabled** is whether one component is switched on. A disabled script stops running its Update (unit 5.4), and its Start waits until it's enabled, while its game object, and every other component on it, stays active.

            **Why you'd want it.** Switching something off isn't the same as getting rid of it. A hidden passage can be built with the rest of the dungeon and switched on when it's found, with all its contents ready. A torch's Flame can be disabled when it's snuffed out, and enabled again when it's relit, keeping its values.

            Think of a house's main switch and the switch on each lamp. Turn off the main switch, and every lamp goes dark, even the ones whose own switch is on. A game object's active is the main switch for everything under it; a component's enabled is one lamp's switch.

            **Switching a game object off and on:**

            ```
            using Sharpen.Engine;

            GameObject passage = new GameObject("Hidden Passage");
            passage.SetActive(false);
            Debug.Log(passage.activeSelf);

            passage.SetActive(true);
            Debug.Log(passage.activeSelf);
            ```

            ```text
            False
            True
            ```

            - `SetActive(false)` switches the game object off, and `SetActive(true)` switches it on. A new game object starts active.
            - `activeSelf` is the game object's own switch: true or false. It's read-only; SetActive is how you change it.

            **Its own switch, or really in play?** `activeInHierarchy` is whether the game object is really in the game: its own switch is on, and so is every parent's. Switch a room off, and the chest inside it still has activeSelf true, because its own switch hasn't moved, but its activeInHierarchy is false, because the room's is off. When you want to know whether something is in play, ask activeInHierarchy.

            **Scripts on inactive game objects.** A script on an inactive game object doesn't start. When the game object is switched on, Unity starts it then, after the method that switched it on has finished. That's how a hidden passage can announce itself only when it's found.

            **Enabled.** Scripts, and other components that can be switched, have an `enabled` property: `whisper.enabled = false;`. It belongs to Behaviour, the class between Component and MonoBehaviour (lesson 5.3.2), which is why a Transform has none: it can't be switched off. A disabled script is still on its game object: GetComponent finds it, and you can call its methods yourself. Unity just doesn't call it.

            **In the Editor.** The checkbox to the left of a game object's name, at the top of the Inspector, is its active switch. The checkbox to the left of a script's title is its enabled switch; Unity only shows it for scripts with methods it would stop calling, such as Start. On your phone, the Hierarchy view greys out inactive game objects too, and marks a disabled component `(disabled)`.

            **The rules:**

            1. `SetActive(false)` and `SetActive(true)` switch a game object, and everything under it, off and on.
            2. `activeSelf` is its own switch; `activeInHierarchy` is whether it's really in play.
            3. `enabled` switches one component off and on; its game object stays active.
            4. A script on an inactive game object, or a disabled script, waits to start until it's switched on.
            5. Switched off isn't gone: its values are kept, ready for when it's switched on again.

            **Common mistakes:**

            - `door.activeSelf = false;`: **CS0200**, Property or indexer 'GameObject.activeSelf' cannot be assigned to -- it is read only. Use SetActive.
            - `door.enabled = false;` on a game object: **CS1061**, 'GameObject' does not contain a definition for 'enabled'. Game objects are active; components are enabled.
            - Checking activeSelf when a parent might be off. Ask activeInHierarchy.
            """,
        UnderTheHood = """
            **What switching off does.** When a game object becomes inactive, Unity stops calling its scripts and leaves them out of everything the game does each moment, and the same for every game object under it. Its components and values stay exactly as they were. When it's switched on again, its scripts carry on; any that never started get their Start.

            **Why two answers.** activeSelf is stored on the game object itself. activeInHierarchy is worked out by walking up the parents: the game object is in play only if every switch on the way up is on. That's why a child keeps its own switch when a parent is switched off, and is in play again the moment the parent is switched back on.

            **OnEnable and OnDisable.** Unity has two methods it calls on a script as it's switched on and off. Unit 5.4 teaches them, along with Update, which is what enabled mostly controls.
            """,
        Examples =
        [
            new WorkedExample(
                "The vault and the chest",
                """
                using Sharpen.Engine;

                GameObject vault = new GameObject("Vault");
                GameObject chest = new GameObject("Chest");
                chest.transform.SetParent(vault.transform);

                vault.SetActive(false);
                Debug.Log($"Chest activeSelf: {chest.activeSelf}");
                Debug.Log($"Chest activeInHierarchy: {chest.activeInHierarchy}");

                vault.SetActive(true);
                Debug.Log($"After opening the vault: {chest.activeInHierarchy}");
                """,
                """
                This prints:

                ```text
                Chest activeSelf: True
                Chest activeInHierarchy: False
                After opening the vault: True
                ```

                Only the vault was switched off. The chest's own switch was never touched, so its activeSelf stays True, while its activeInHierarchy is False, because its parent is off. Switching the vault back on puts the chest back in play.

                **Try this:** switch the chest itself off too, then switch the vault on. activeInHierarchy stays False, because now the chest's own switch is off.
                """),
            new WorkedExample(
                "The lever and the hidden passage",
                """
                using Sharpen.Engine;

                GameObject passage = new GameObject("Hidden Passage");
                passage.AddComponent<Passage>();
                passage.SetActive(false);

                Lever lever = new GameObject("Lever").AddComponent<Lever>();
                lever.Opens = passage;
                Application.Run();

                public class Lever : MonoBehaviour
                {
                    public GameObject? Opens { get; set; }

                    void Start()
                    {
                        Debug.Log("You pull the lever. Stone grinds on stone.");
                        if (Opens != null)
                        {
                            Opens.SetActive(true);
                        }
                    }
                }

                public class Passage : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"A {name} opens in the wall.");
                    }
                }
                """,
                """
                This prints:

                ```text
                You pull the lever. Stone grinds on stone.
                A Hidden Passage opens in the wall.
                ```

                The passage is built switched off, so its script doesn't start when the game plays. The lever is handed the passage in the set-up, the way unit 5.5 will link them in the Inspector. Its Start switches the passage on, and once that Start has finished, Unity starts the Passage script.

                **Try this:** take out the line `Opens.SetActive(true);`. Only the lever's line is logged: the passage never comes into play.
                """),
            new WorkedExample(
                "A statue with one voice switched off",
                """
                using Sharpen.Engine;

                GameObject statue = new GameObject("Statue");
                statue.AddComponent<Glow>();
                statue.AddComponent<Whisper>().enabled = false;
                Application.Run();

                public class Glow : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"The {name} glows faintly.");
                        if (TryGetComponent(out Whisper whisper))
                        {
                            Debug.Log($"Its whisper is enabled: {whisper.enabled}");
                        }
                    }
                }

                public class Whisper : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"The {name} whispers your name.");
                    }
                }
                """,
                """
                This prints:

                ```text
                The Statue glows faintly.
                Its whisper is enabled: False
                ```

                The Whisper is disabled as soon as it's added, so its Start never runs. It's still on the statue, though: Glow's TryGetComponent finds it, and reads its enabled.

                **Try this:** in Glow's Start, after the check, set `whisper.enabled = true;`. The whisper starts once Glow's Start has finished.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject tower = new GameObject("Tower");
                GameObject bell = new GameObject("Bell");
                bell.transform.SetParent(tower.transform);
                tower.SetActive(false);

                Debug.Log(bell.activeSelf);
                Debug.Log(bell.activeInHierarchy);
                """,
                "What does this print?",
                ["True, then False", "False, then False", "True, then True", "False, then True"],
                0,
                "The bell's own switch is still on, so activeSelf is True. Its parent is off, so it isn't in play: activeInHierarchy is False."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject shrine = new GameObject("Shrine");
                shrine.AddComponent<Chime>();
                shrine.AddComponent<Echo>().enabled = false;
                Application.Run();

                public class Chime : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Chime.");
                    }
                }

                public class Echo : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("Echo.");
                    }
                }
                """,
                "What does this print?",
                ["Chime.", "Chime., then Echo.", "Echo.", "Nothing: a disabled component switches off the whole game object"],
                0,
                "Echo is disabled, so Unity doesn't start it. The shrine itself, and its Chime, are still active."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Hide the secret door",
                Prompt = """
                    Switch the secret door off before it's logged, so this prints:

                    ```text
                    False
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Secret Door");
                    Debug.Log(door.activeSelf);
                    """,
                ExpectedOutput = "False",
                MustContain = ["door.SetActive(false);", "door.activeSelf"],
                MustNotContain = ["Debug.Log(false)"],
                Hint = "One line between the two: SetActive with false.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Secret Door");
                    door.SetActive(false);
                    Debug.Log(door.activeSelf);
                    """,
            },
            new Exercise
            {
                Id = "5.3.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The trapdoor",
                Prompt = """
                    Write a program with a game object called `Trapdoor`. Log its name and activeSelf, switch it off and log again, then switch it on and log again:

                    ```text
                    Trapdoor active: True
                    Trapdoor active: False
                    Trapdoor active: True
                    ```
                    """,
                ExpectedOutput = "Trapdoor active: True\nTrapdoor active: False\nTrapdoor active: True",
                MustContain = ["SetActive(false)", "SetActive(true)", ".activeSelf"],
                MustNotContain = ["active: True", "active: False"],
                Hint = "Each line is `$\"{trapdoor.name} active: {trapdoor.activeSelf}\"`, logged after each change.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject trapdoor = new GameObject("Trapdoor");
                    Debug.Log($"{trapdoor.name} active: {trapdoor.activeSelf}");

                    trapdoor.SetActive(false);
                    Debug.Log($"{trapdoor.name} active: {trapdoor.activeSelf}");

                    trapdoor.SetActive(true);
                    Debug.Log($"{trapdoor.name} active: {trapdoor.activeSelf}");
                    """,
            },
            new Exercise
            {
                Id = "5.3.7.e3",
                Tier = ExerciseTier.Core,
                Title = "The bell in the dark tower",
                Prompt = """
                    Write a program with a game object called `Tower`, holding a child called `Bell`. Switch the tower off, then log the bell's activeSelf and activeInHierarchy:

                    ```text
                    Bell activeSelf: True
                    Bell activeInHierarchy: False
                    ```
                    """,
                ExpectedOutput = "Bell activeSelf: True\nBell activeInHierarchy: False",
                MustContain = ["SetParent(", "SetActive(false)", ".activeSelf}", ".activeInHierarchy}"],
                MustNotContain = [": True\"", ": False\""],
                Hint = "Put the bell in the tower with SetParent, switch the tower off, and log both properties of the bell.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject tower = new GameObject("Tower");
                    GameObject bell = new GameObject("Bell");
                    bell.transform.SetParent(tower.transform);

                    tower.SetActive(false);
                    Debug.Log($"Bell activeSelf: {bell.activeSelf}");
                    Debug.Log($"Bell activeInHierarchy: {bell.activeInHierarchy}");
                    """,
            },
            new Exercise
            {
                Id = "5.3.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Silence the whisper",
                Prompt = """
                    Keep both scripts on the statue, but disable the Whisper before the game plays, so only the glow is logged:

                    ```text
                    The Statue glows faintly.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject statue = new GameObject("Statue");
                    statue.AddComponent<Glow>();
                    statue.AddComponent<Whisper>();
                    Application.Run();

                    public class Glow : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} glows faintly.");
                        }
                    }

                    public class Whisper : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} whispers your name.");
                        }
                    }
                    """,
                ExpectedOutput = "The Statue glows faintly.",
                MustContain = ["AddComponent<Whisper>()", ".enabled = false;"],
                Hint = "AddComponent gives back the Whisper. Set its enabled to false.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject statue = new GameObject("Statue");
                    statue.AddComponent<Glow>();
                    statue.AddComponent<Whisper>().enabled = false;
                    Application.Run();

                    public class Glow : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} glows faintly.");
                        }
                    }

                    public class Whisper : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} whispers your name.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a program with a game object called `Hidden Stair`, holding a `Stair` script, switched off. A game object called `Lever` holds a `Lever` script, with a `GameObject?` property `Opens` set to the stair. The lever's Start logs a line and switches the stair on, and the stair's Start logs the second line:

                    ```text
                    You pull the lever.
                    A Hidden Stair opens in the floor.
                    ```
                    """,
                ExpectedOutput = "You pull the lever.\nA Hidden Stair opens in the floor.",
                MustContain = ["SetActive(false)", "SetActive(true)", "AddComponent<Lever>()", "AddComponent<Stair>()"],
                MustNotContain = ["A Hidden Stair"],
                Hint = "Add the Stair script before switching the stair off. In Lever's Start, check Opens isn't null before switching it on.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject stair = new GameObject("Hidden Stair");
                    stair.AddComponent<Stair>();
                    stair.SetActive(false);

                    Lever lever = new GameObject("Lever").AddComponent<Lever>();
                    lever.Opens = stair;
                    Application.Run();

                    public class Lever : MonoBehaviour
                    {
                        public GameObject? Opens { get; set; }

                        void Start()
                        {
                            Debug.Log("You pull the lever.");
                            if (Opens != null)
                            {
                                Opens.SetActive(true);
                            }
                        }
                    }

                    public class Stair : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"A {name} opens in the floor.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The blessing wakes",
                Prompt = """
                    The Blessing starts disabled. In Prayer's Start, after its line, find the Blessing on the altar and enable it, so the game logs:

                    ```text
                    You kneel at the Altar.
                    A warm light fills the Altar.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject altar = new GameObject("Altar");
                    altar.AddComponent<Prayer>();
                    altar.AddComponent<Blessing>().enabled = false;
                    Application.Run();

                    public class Prayer : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"You kneel at the {name}.");
                        }
                    }

                    public class Blessing : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"A warm light fills the {name}.");
                        }
                    }
                    """,
                ExpectedOutput = "You kneel at the Altar.\nA warm light fills the Altar.",
                MustContain = ["Blessing", ".enabled = true;", "enabled = false"],
                Hint = "`if (TryGetComponent(out Blessing blessing))`, then set its enabled to true.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject altar = new GameObject("Altar");
                    altar.AddComponent<Prayer>();
                    altar.AddComponent<Blessing>().enabled = false;
                    Application.Run();

                    public class Prayer : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"You kneel at the {name}.");
                            if (TryGetComponent(out Blessing blessing))
                            {
                                blessing.enabled = true;
                            }
                        }
                    }

                    public class Blessing : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"A warm light fills the {name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Lit torches",
                Prompt = """
                    Write a program with a game object called `Great Hall`. Use a for loop to put four torches in it, `Torch 1` to `Torch 4`, switching off the even-numbered ones. Then put a `Hall` script on the hall, whose Start counts the children whose activeSelf is true:

                    ```text
                    Lit torches: 2 of 4
                    ```
                    """,
                ExpectedOutput = "Lit torches: 2 of 4",
                MustContain = ["for (", "SetActive(false)", "foreach (Transform", ".activeSelf", "childCount"],
                MustNotContain = ["2 of 4"],
                Hint = "`i % 2 == 0` picks out the even numbers. In Hall, each child is a Transform: its game object's activeSelf is `torch.gameObject.activeSelf`.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject hall = new GameObject("Great Hall");
                    for (int i = 1; i <= 4; i++)
                    {
                        GameObject torch = new GameObject($"Torch {i}");
                        torch.transform.SetParent(hall.transform);
                        if (i % 2 == 0)
                        {
                            torch.SetActive(false);
                        }
                    }

                    hall.AddComponent<Hall>();
                    Application.Run();

                    public class Hall : MonoBehaviour
                    {
                        void Start()
                        {
                            int lit = 0;
                            foreach (Transform torch in transform)
                            {
                                if (torch.gameObject.activeSelf)
                                {
                                    lit++;
                                }
                            }

                            Debug.Log($"Lit torches: {lit} of {transform.childCount}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Leaving the cellar",
                Prompt = """
                    Write a program with two rooms: `Cellar`, holding `Rat` and then `Barrel`, and `Kitchen`, holding `Stove`, with the kitchen switched off. A game object called `Door` holds a `Door` script with two `GameObject?` properties, `From` and `To`, set to the cellar and the kitchen. Door's Start logs an error and returns if either is missing. Otherwise it logs the move, switches From off and To on, then reports every thing in From and then in To with activeInHierarchy:

                    ```text
                    You leave the Cellar for the Kitchen.
                    Rat in play: False
                    Barrel in play: False
                    Stove in play: True
                    ```
                    """,
                ExpectedOutput = "You leave the Cellar for the Kitchen.\nRat in play: False\nBarrel in play: False\nStove in play: True",
                MustContain = ["AddComponent<Door>()", "SetActive(false)", "SetActive(true)", ".activeInHierarchy", "foreach (Transform"],
                MustNotContain = ["in play: False", "in play: True", "the Cellar for"],
                Hint = "A method that takes a room and loops through its Transform saves writing the loop twice. Check `From == null || To == null` first.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Cellar");
                    new GameObject("Rat").transform.SetParent(cellar.transform);
                    new GameObject("Barrel").transform.SetParent(cellar.transform);
                    GameObject kitchen = new GameObject("Kitchen");
                    new GameObject("Stove").transform.SetParent(kitchen.transform);
                    kitchen.SetActive(false);

                    Door door = new GameObject("Door").AddComponent<Door>();
                    door.From = cellar;
                    door.To = kitchen;
                    Application.Run();

                    public class Door : MonoBehaviour
                    {
                        public GameObject? From { get; set; }
                        public GameObject? To { get; set; }

                        void Start()
                        {
                            if (From == null || To == null)
                            {
                                Debug.LogError($"The {name} doesn't lead anywhere.");
                                return;
                            }

                            Debug.Log($"You leave the {From.name} for the {To.name}.");
                            From.SetActive(false);
                            To.SetActive(true);
                            Report(From);
                            Report(To);
                        }

                        private void Report(GameObject room)
                        {
                            foreach (Transform thing in room.transform)
                            {
                                Debug.Log($"{thing.name} in play: {thing.gameObject.activeInHierarchy}");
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
                Id = "5.3.7.pc1",
                Title = "Switch a game object off",
                Steps = """
                    1. Open Practice. Click Storeroom, from lesson 5.3.3, which holds the RoomList script.
                    2. In the Inspector, untick the checkbox to the left of the name Storeroom. Look at the Hierarchy.
                    3. Press Play, read the Console window, and stop.
                    4. Tick Storeroom's checkbox again. Now untick Shelf's instead, press Play, and stop.
                    5. Tick Shelf's checkbox again, and save the scene.
                    """,
                Expected = """
                    With Storeroom unticked, it and everything under it are greyed out in the Hierarchy, and playing logs nothing from RoomList: its game object isn't active. With only Shelf unticked, Shelf, Atlas and Bestiary are greyed, but RoomList still lists all five: an inactive game object is still a child.
                    """,
                Troubleshooting = """
                    - You unticked the wrong checkbox: the active one is at the very top of the Inspector, left of the name box. Tick it again.
                    - RoomList still logs with Storeroom unticked: the checkbox didn't change. Click it once, so it shows empty.
                    """,
            },
            new PcTask
            {
                Id = "5.3.7.pc2",
                Title = "Disable a script",
                Steps = """
                    1. Click Brazier. In the Inspector, untick the checkbox to the left of the title Flame (Script).
                    2. Press Play, read the Console window, and stop.
                    3. Tick Flame's checkbox again, and save the scene.
                    """,
                Expected = """
                    With Flame disabled, Brazier stays active and keeps its Fuel, but `The Brazier burns for 3 hours.` isn't logged: a disabled script isn't started. Ticked again, the line comes back.
                    """,
                Troubleshooting = """
                    - There's no checkbox beside Flame (Script): Unity only shows it for scripts with methods such as Start. Check Flame has its Start, spelt with a capital S.
                    - Fuel (Script) has no checkbox: it has no Start or other method Unity would call, so there's nothing to switch off.
                    """,
            },
            new PcTask
            {
                Id = "5.3.7.pc3",
                Title = "A lever and a hidden passage",
                Steps = """
                    1. Make two MonoBehaviour Scripts, Lever and Passage, with the code below.
                    2. Make an empty game object called Lever, and add the Lever script.
                    3. Right-click Lever and choose Create Empty. Name the child Hidden Passage, add the Passage script, and untick its active checkbox.
                    4. Press Play. Look at the Console window and the Hierarchy, then stop, and save the scene.

                    ```
                    using UnityEngine;

                    public class Lever : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("You pull the lever. Stone grinds on stone.");
                            transform.GetChild(0).gameObject.SetActive(true);
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Passage : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"A {name} opens in the wall.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `You pull the lever. Stone grinds on stone.` and then `A Hidden Passage opens in the wall.` While playing, Hidden Passage isn't greyed out in the Hierarchy. When you stop, it's greyed again: the switch was changed in Play mode.
                    """,
                Troubleshooting = """
                    - An exception about a child out of bounds: Hidden Passage isn't inside Lever. Drag it onto Lever.
                    - The passage's line comes first, or twice: its checkbox is still ticked, so it started on its own. Untick it.
                    - Nothing from the passage: the Passage script isn't on Hidden Passage. Add it with Add Component.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.7.d1",
                Prompt = """
                    This won't build: **CS0200**, Property or indexer 'GameObject.activeSelf' cannot be assigned to -- it is read only. Fix it so it logs:

                    ```text
                    False
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Secret Door");
                    door.activeSelf = false;
                    Debug.Log(door.activeSelf);
                    """,
                ExpectedOutput = "False",
                Hint = "activeSelf only reports the switch. Which method moves it?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Secret Door");
                    door.SetActive(false);
                    Debug.Log(door.activeSelf);
                    """,
            },
            new DebugDrill
            {
                Id = "5.3.7.d2",
                Prompt = """
                    The tower is switched off, so the bell isn't in play. This should log `Bell in play: False`, but it logs `Bell in play: True`. Fix it.
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject tower = new GameObject("Tower");
                    GameObject bell = new GameObject("Bell");
                    bell.transform.SetParent(tower.transform);
                    tower.SetActive(false);

                    Debug.Log($"Bell in play: {bell.activeSelf}");
                    """,
                ExpectedOutput = "Bell in play: False",
                Hint = "activeSelf is only the bell's own switch. Which property takes its parents into account?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject tower = new GameObject("Tower");
                    GameObject bell = new GameObject("Bell");
                    bell.transform.SetParent(tower.transform);
                    tower.SetActive(false);

                    Debug.Log($"Bell in play: {bell.activeInHierarchy}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How do you switch a game object called passage off?",
                null,
                ["passage.SetActive(false);", "passage.activeSelf = false;", "passage.enabled = false;", "passage.active = false;"],
                0,
                "SetActive changes a game object's switch. activeSelf only reports it."),
            new QuizQuestion(
                "A room is switched off. What's true of the chest inside it, whose own switch is on?",
                null,
                ["activeSelf is true, activeInHierarchy is false", "Both are false", "Both are true", "activeSelf is false, activeInHierarchy is true"],
                0,
                "activeSelf is the chest's own switch; activeInHierarchy also takes every parent into account."),
            new QuizQuestion(
                "What's the difference between active and enabled?",
                null,
                ["A game object is active or not; a single component, such as a script, is enabled or not", "They mean the same", "Active is for scripts, enabled for game objects", "Enabled switches off everything under it"],
                0,
                "Disable one script, and its game object and other components carry on. Switch off a game object, and everything on it and under it stops."),
            new QuizQuestion(
                "A script is on a game object that starts switched off. When does its Start run?",
                null,
                ["When the game object is switched on", "When the game starts, as usual", "Never", "Straight after AddComponent"],
                0,
                "Unity starts a script once it's in play, which for this one is when its game object is switched on."),
            new QuizQuestion(
                "Where is a game object's active switch in the Unity Editor?",
                null,
                ["The checkbox to the left of its name at the top of the Inspector", "In the Project window", "The ⋮ menu on its Transform", "The Hierarchy's + menu"],
                0,
                "Untick it, and the game object, and everything under it, is greyed out in the Hierarchy."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.7.c1", "What do SetActive, activeSelf and activeInHierarchy do?", "SetActive(false/true) switches a game object off and on; activeSelf is its own switch; activeInHierarchy is whether it and all its parents are on."),
            new RecapCard("5.3.7.c2", "What does a script's enabled do?", "Switches that one component off and on. A disabled script isn't started or updated, while its game object stays active."),
            new RecapCard("5.3.7.c3", "What happens to a switched-off game object's values?", "They're kept. Switch it on again, and it carries on as it was; scripts that never started get their Start."),
        ],
    };

    private static LessonContent DestroyRemovingObjects() => new()
    {
        LessonId = "5.3.8",
        Concept = """
            Switching something off keeps it, ready to come back. Sometimes you want it gone: the rat is chased off, the potion is drunk, the smoke clears.

            To **destroy** is to remove a game object or a component from the scene for good, with Destroy. `Destroy(rat)` removes the rat game object, with all its components and everything under it. `Destroy(poison)` removes just that one component, and leaves its game object. Destroy belongs to Unity's Object class, which every script inherits, so in a script you just write Destroy.

            **Why you'd want it.** A game makes and removes things all the time. In Emberfall, a monster that's defeated, an item that's picked up and a spell effect that wears off all leave the scene, and each is a Destroy.

            Think of putting something in the bin. It doesn't vanish when you drop it in: it's still there, in the bin, until the bin is emptied. Unity empties its bin at the end of every frame.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            GameObject cellar = new GameObject("Cellar");
            new GameObject("Rat").transform.SetParent(cellar.transform);
            cellar.AddComponent<RatCatcher>();
            Application.Run();

            public class RatCatcher : MonoBehaviour
            {
                void Start()
                {
                    Transform rat = transform.GetChild(0);
                    Destroy(rat.gameObject);
                    Debug.Log($"You chase the {rat.name} away.");
                    Debug.Log($"Gone yet? {rat.gameObject == null}");
                    Debug.Log($"Things in the {name} this frame: {transform.childCount}");
                }
            }
            ```

            ```text
            You chase the Rat away.
            Gone yet? False
            Things in the Cellar this frame: 1
            ```

            **Piece by piece:**

            - `transform.GetChild(0)` is the rat's Transform, so `rat.gameObject` is the rat itself. Destroy is given the game object: destroying a Transform on its own isn't allowed.
            - `Destroy(rat.gameObject)` marks the rat to be destroyed. It isn't gone yet: Unity removes it at the end of the frame. A frame is one small step of the running game; there are many each second, and unit 5.4 is about them.
            - So the rest of Start still sees the rat: its name, `== null` giving False, and the cellar's childCount still 1.
            - Once the frame ends, the rat is gone from the scene and the Hierarchy, and `== null` on it would give True. Lesson 5.4.9 explains how something that's gone can still be compared.

            **Why wait for the end of the frame?** Other scripts may be in the middle of using the rat this frame. Unity lets the frame finish, then removes everything that was destroyed in it, all at once and before the screen is drawn.

            **Later.** `Destroy(smoke, 3f)` destroys the smoke after 3 seconds of game time, counted from when you call it. While it waits, the game keeps going, even with only Start in its scripts.

            **The rules:**

            1. `Destroy(someGameObject)` removes it, its components and everything under it.
            2. `Destroy(someComponent)` removes only that component, and `Destroy(this)` removes the script itself.
            3. It happens at the end of the frame, so the rest of the method still sees it.
            4. `Destroy(thing, seconds)` waits that many seconds first.
            5. Destroyed is gone for good. If it should come back, switch it off with SetActive instead (lesson 5.3.7).

            **DestroyImmediate.** You'll see a DestroyImmediate method in Unity's documentation. It's for Editor tools: code that runs in Edit mode, where Destroy's end-of-frame clean-up doesn't happen. In your game's code, always use Destroy.

            **Common mistakes:**

            - Destroying the Transform, `Destroy(rat)` with rat a Transform: Unity refuses with an error in the Console window, and the rat stays. Destroy `rat.gameObject`.
            - Counting right after a Destroy. The thing is still there until the frame ends, so childCount hasn't changed. Take it out of its parent first, with SetParent(null), if you need the count now.
            - Destroying something you'll want again, such as a room the hero will come back to. Switch it off instead.
            """,
        UnderTheHood = """
            **Unity's bin.** Destroy adds the object to a list. At the end of the frame, Unity goes through the list: for a game object, it destroys its children first, then its components, then the game object itself, and takes it out of the scene. A delayed Destroy goes on a second list with a time, and moves to the first list when its time comes. Sharpen Engine keeps the same two lists.

            **Why destroying inside a loop is safe.** `foreach (Transform child in transform) { Destroy(child.gameObject); }` is the usual way to clear out a game object's children. Because nothing is removed until the frame ends, the loop sees every child exactly once.

            **What's left behind.** In Unity, the C# object you were holding isn't destroyed: the real game object inside the engine is. The C# object stays, cut off from it, and Unity's == says it equals null. Lesson 5.4.9 is about that, and why ?. and ?? don't see it the same way.
            """,
        Examples =
        [
            new WorkedExample(
                "Chasing off the rat",
                """
                using Sharpen.Engine;

                GameObject cellar = new GameObject("Cellar");
                new GameObject("Rat").transform.SetParent(cellar.transform);
                cellar.AddComponent<RatCatcher>();
                Application.Run();

                public class RatCatcher : MonoBehaviour
                {
                    void Start()
                    {
                        Transform rat = transform.GetChild(0);
                        Destroy(rat.gameObject);
                        Debug.Log($"You chase the {rat.name} away.");
                        Debug.Log($"Gone yet? {rat.gameObject == null}");
                        Debug.Log($"Things in the {name} this frame: {transform.childCount}");
                    }
                }
                """,
                """
                This prints:

                ```text
                You chase the Rat away.
                Gone yet? False
                Things in the Cellar this frame: 1
                ```

                Destroy marks the rat, and the frame carries on: every line after it still sees the rat. At the end of the frame, it's removed.

                **See it go.** In the Scratchpad, put a breakpoint on the Destroy line, tap Run, open the Hierarchy view, and tap Continue. The scene is sent after the frame's clean-up, so the view shows Cellar with nothing under it.
                """),
            new WorkedExample(
                "Dousing the flames",
                """
                using Sharpen.Engine;

                GameObject torch = new GameObject("Torch");
                torch.AddComponent<Burning>().Heat = 4;
                torch.AddComponent<Water>();
                Application.Run();

                public class Burning : MonoBehaviour
                {
                    public int Heat { get; set; }
                }

                public class Water : MonoBehaviour
                {
                    void Start()
                    {
                        if (TryGetComponent(out Burning burning))
                        {
                            Debug.Log($"You douse the {name}. Its heat was {burning.Heat}.");
                            Destroy(burning);
                        }
                    }
                }
                """,
                """
                This prints `You douse the Torch. Its heat was 4.`

                Destroy is given a component this time, so only the Burning goes. The torch stays, with its Transform and its Water. That's how an effect is taken off a hero when it wears off.

                **Try this:** change `Destroy(burning)` to `Destroy(gameObject)`. The line is the same, but at the end of the frame the whole torch goes.
                """),
            new WorkedExample(
                "Smoke that clears",
                """
                using Sharpen.Engine;

                new GameObject("Campfire").AddComponent<Campfire>();
                Application.Run();

                public class Campfire : MonoBehaviour
                {
                    void Start()
                    {
                        GameObject smoke = new GameObject("Smoke");
                        GameObject embers = new GameObject("Embers");
                        Destroy(smoke, 2f);
                        Destroy(embers, 4f);
                        Debug.Log($"{smoke.name} rises from the {name}. It will clear in 2 seconds.");
                        Debug.Log($"The {embers.name} glow. They'll be cold in 4 seconds.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Smoke rises from the Campfire. It will clear in 2 seconds.
                The Embers glow. They'll be cold in 4 seconds.
                ```

                Both destroys wait. The game keeps going while they do, so this game lasts 4 seconds, not one frame.

                **Watch it.** Run it in the Scratchpad, and tap the Hierarchy button straight away; no breakpoint is needed, because the game lasts long enough. The top line counts the frames and the seconds. Smoke disappears at 2 seconds and Embers at 4, and then the game ends, with nothing left to do.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Crypt").AddComponent<Exorcist>();
                Application.Run();

                public class Exorcist : MonoBehaviour
                {
                    void Start()
                    {
                        GameObject ghost = new GameObject("Ghost");
                        Destroy(ghost);
                        Debug.Log(ghost == null);
                    }
                }
                """,
                "What does this print?",
                ["False", "True", "Nothing: an exception, because the ghost is gone", "Ghost"],
                0,
                "Destroy waits for the end of the frame, so on the next line the ghost is still there, and == null is False."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Bell").AddComponent<Ring>();
                Application.Run();

                public class Ring : MonoBehaviour
                {
                    void Start()
                    {
                        Destroy(this);
                        Debug.Log("Still running.");
                    }
                }
                """,
                "What does this print?",
                ["Still running.", "Nothing: the script destroyed itself", "Nothing: an exception", "Bell"],
                0,
                "Destroy(this) marks the script to be removed at the end of the frame. The rest of Start runs as normal."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Chase off the rat",
                Prompt = """
                    In RatCatcher's Start, destroy the rat's game object, then, after the line that's there, log whether the rat is gone yet, with `== null`:

                    ```text
                    You chase the Rat away.
                    Gone yet? False
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Cellar");
                    new GameObject("Rat").transform.SetParent(cellar.transform);
                    cellar.AddComponent<RatCatcher>();
                    Application.Run();

                    public class RatCatcher : MonoBehaviour
                    {
                        void Start()
                        {
                            Transform rat = transform.GetChild(0);
                            Debug.Log($"You chase the {rat.name} away.");
                        }
                    }
                    """,
                ExpectedOutput = "You chase the Rat away.\nGone yet? False",
                MustContain = ["Destroy(rat.gameObject);", "== null"],
                MustNotContain = ["Gone yet? False"],
                Hint = "Destroy the game object, not the Transform: `Destroy(rat.gameObject);`. Then log `rat.gameObject == null` in a $ string.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Cellar");
                    new GameObject("Rat").transform.SetParent(cellar.transform);
                    cellar.AddComponent<RatCatcher>();
                    Application.Run();

                    public class RatCatcher : MonoBehaviour
                    {
                        void Start()
                        {
                            Transform rat = transform.GetChild(0);
                            Destroy(rat.gameObject);
                            Debug.Log($"You chase the {rat.name} away.");
                            Debug.Log($"Gone yet? {rat.gameObject == null}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.8.e2",
                Tier = ExerciseTier.Core,
                Title = "A one-time greeting",
                Prompt = """
                    Write a program with a script called `Greeting`, on a game object called `Inn Door`. Its Start logs a welcome, destroys the script itself, and then logs that it's removing itself, using GetType().Name and name:

                    ```text
                    Welcome to the Sleeping Fox.
                    Greeting removes itself from the Inn Door.
                    ```
                    """,
                ExpectedOutput = "Welcome to the Sleeping Fox.\nGreeting removes itself from the Inn Door.",
                MustContain = ["AddComponent<Greeting>()", "Destroy(this)", "GetType().Name"],
                MustNotContain = ["Greeting removes", "the Inn Door."],
                Hint = "Destroy(this) marks the script itself. The line after it still runs.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Inn Door").AddComponent<Greeting>();
                    Application.Run();

                    public class Greeting : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Welcome to the Sleeping Fox.");
                            Destroy(this);
                            Debug.Log($"{GetType().Name} removes itself from the {name}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.8.e3",
                Tier = ExerciseTier.Core,
                Title = "The antidote",
                Prompt = """
                    Write a program with a `Poisoned` script, with an int property `Damage`, and an `Antidote` script. Put both on a game object called `Brom`, with Damage 3. Antidote's Start finds the Poisoned with TryGetComponent, logs the line below, and destroys that component, leaving Brom himself in the scene:

                    ```text
                    Brom drinks the antidote. The poison (3 damage) fades.
                    ```
                    """,
                ExpectedOutput = "Brom drinks the antidote. The poison (3 damage) fades.",
                MustContain = ["TryGetComponent(out Poisoned", "Destroy("],
                MustNotContain = ["Destroy(gameObject)", "Destroy(this)", "(3 damage)"],
                Hint = "Inside `if (TryGetComponent(out Poisoned poison))`, log, then Destroy(poison).",
                Solution = """
                    using Sharpen.Engine;

                    GameObject brom = new GameObject("Brom");
                    brom.AddComponent<Poisoned>().Damage = 3;
                    brom.AddComponent<Antidote>();
                    Application.Run();

                    public class Poisoned : MonoBehaviour
                    {
                        public int Damage { get; set; }
                    }

                    public class Antidote : MonoBehaviour
                    {
                        void Start()
                        {
                            if (TryGetComponent(out Poisoned poison))
                            {
                                Debug.Log($"{name} drinks the antidote. The poison ({poison.Damage} damage) fades.");
                                Destroy(poison);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.8.e4",
                Tier = ExerciseTier.Core,
                Title = "The smoke clears",
                Prompt = """
                    Destroy the smoke after `clearsIn` seconds, and log a second line built from the variable:

                    ```text
                    Smoke rises from the Campfire.
                    It will clear in 3 seconds.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Campfire").AddComponent<Campfire>();
                    Application.Run();

                    public class Campfire : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject smoke = new GameObject("Smoke");
                            float clearsIn = 3f;
                            Debug.Log($"{smoke.name} rises from the {name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Smoke rises from the Campfire.\nIt will clear in 3 seconds.",
                MustContain = ["Destroy(smoke, clearsIn);", "{clearsIn}"],
                MustNotContain = ["in 3 seconds"],
                Hint = "Destroy takes a second value: the delay in seconds.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Campfire").AddComponent<Campfire>();
                    Application.Run();

                    public class Campfire : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject smoke = new GameObject("Smoke");
                            float clearsIn = 3f;
                            Destroy(smoke, clearsIn);
                            Debug.Log($"{smoke.name} rises from the {name}.");
                            Debug.Log($"It will clear in {clearsIn} seconds.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a program with a game object called `Hall` holding `Dust`, `Cobweb` and `Bones`, in that order, and a `Sweeper` script on the hall. Sweeper's Start destroys every child's game object in a foreach, logging each:

                    ```text
                    Swept away: Dust
                    Swept away: Cobweb
                    Swept away: Bones
                    ```
                    """,
                ExpectedOutput = "Swept away: Dust\nSwept away: Cobweb\nSwept away: Bones",
                MustContain = ["AddComponent<Sweeper>()", "foreach (Transform", "Destroy(", ".gameObject)"],
                MustNotContain = ["Swept away: Dust"],
                Hint = "Nothing is removed until the frame ends, so destroying inside the loop is safe: every child is visited once.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject hall = new GameObject("Hall");
                    new GameObject("Dust").transform.SetParent(hall.transform);
                    new GameObject("Cobweb").transform.SetParent(hall.transform);
                    new GameObject("Bones").transform.SetParent(hall.transform);
                    hall.AddComponent<Sweeper>();
                    Application.Run();

                    public class Sweeper : MonoBehaviour
                    {
                        void Start()
                        {
                            foreach (Transform child in transform)
                            {
                                Destroy(child.gameObject);
                                Debug.Log($"Swept away: {child.name}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Clearing the pantry",
                Prompt = """
                    Write a program with a game object called `Pantry` holding four children from an array: `Bread`, `Rotten Apple`, `Cheese` and `Rotten Egg`. A `Cleaner` script on the pantry destroys every child whose name starts with `Rotten`, logging each, and counts the ones it keeps:

                    ```text
                    Thrown out: Rotten Apple
                    Thrown out: Rotten Egg
                    Kept: 2
                    ```
                    """,
                ExpectedOutput = "Thrown out: Rotten Apple\nThrown out: Rotten Egg\nKept: 2",
                MustContain = ["AddComponent<Cleaner>()", "StartsWith(\"Rotten\")", "Destroy("],
                MustNotContain = ["Kept: 2", "Thrown out: Rotten"],
                Hint = "Count in the loop with a variable: childCount wouldn't change until the frame ends.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject pantry = new GameObject("Pantry");
                    string[] food = ["Bread", "Rotten Apple", "Cheese", "Rotten Egg"];
                    foreach (string item in food)
                    {
                        new GameObject(item).transform.SetParent(pantry.transform);
                    }

                    pantry.AddComponent<Cleaner>();
                    Application.Run();

                    public class Cleaner : MonoBehaviour
                    {
                        void Start()
                        {
                            int kept = 0;
                            foreach (Transform item in transform)
                            {
                                if (item.name.StartsWith("Rotten"))
                                {
                                    Destroy(item.gameObject);
                                    Debug.Log($"Thrown out: {item.name}");
                                }
                                else
                                {
                                    kept++;
                                }
                            }

                            Debug.Log($"Kept: {kept}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Bandits on the road",
                Prompt = """
                    The bandits are handed the wagon. In Raid's Start, return if Target is null; otherwise collect the names of everything on it, log them, and destroy the wagon, which takes its cargo with it:

                    ```text
                    The Bandits burn the Wagon and everything on it: Barrel, Crate.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    GameObject wagon = new GameObject("Wagon");
                    new GameObject("Barrel").transform.SetParent(wagon.transform);
                    new GameObject("Crate").transform.SetParent(wagon.transform);

                    Raid raid = new GameObject("Bandits").AddComponent<Raid>();
                    raid.Target = wagon;
                    Application.Run();

                    public class Raid : MonoBehaviour
                    {
                        public GameObject? Target { get; set; }

                        void Start()
                        {
                            // List what's on the target, then destroy the target.
                        }
                    }
                    """,
                ExpectedOutput = "The Bandits burn the Wagon and everything on it: Barrel, Crate.",
                MustContain = ["Destroy(Target)", "string.Join", "foreach (Transform"],
                MustNotContain = ["Barrel, Crate", "the Wagon and"],
                Hint = "A List<string> filled in a foreach over Target.transform, joined with \", \". One Destroy on the wagon removes its children too.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject wagon = new GameObject("Wagon");
                    new GameObject("Barrel").transform.SetParent(wagon.transform);
                    new GameObject("Crate").transform.SetParent(wagon.transform);

                    Raid raid = new GameObject("Bandits").AddComponent<Raid>();
                    raid.Target = wagon;
                    Application.Run();

                    public class Raid : MonoBehaviour
                    {
                        public GameObject? Target { get; set; }

                        void Start()
                        {
                            if (Target == null)
                            {
                                return;
                            }

                            List<string> cargo = [];
                            foreach (Transform thing in Target.transform)
                            {
                                cargo.Add(thing.name);
                            }

                            Debug.Log($"The {name} burn the {Target.name} and everything on it: {string.Join(", ", cargo)}.");
                            Destroy(Target);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rogue in the crypt",
                Prompt = """
                    Write a program with a game object called `Crypt` holding, in order: `Spike Pit` and `Dart Wall`, each with a `Trap` script whose int `Damage` is 6 and 4; then `Old Coffin` and `Rubble`, with no scripts. A `Rogue` script on a game object called `Ilsa` is handed the crypt in a `GameObject?` property, `Room`. For each thing in the room, the rogue destroys a Trap component but leaves its game object, destroys the Rubble's whole game object, and leaves anything else alone, logging each. Last, she sums up:

                    ```text
                    Ilsa disarms the Spike Pit (6 damage).
                    Ilsa disarms the Dart Wall (4 damage).
                    Ilsa leaves the Old Coffin alone.
                    Ilsa clears the Rubble.
                    Disarmed: 2, cleared: 1.
                    ```
                    """,
                ExpectedOutput = "Ilsa disarms the Spike Pit (6 damage).\nIlsa disarms the Dart Wall (4 damage).\nIlsa leaves the Old Coffin alone.\nIlsa clears the Rubble.\nDisarmed: 2, cleared: 1.",
                MustContain = ["AddComponent<Rogue>()", "TryGetComponent(out Trap", "Destroy("],
                MustNotContain = ["Disarmed: 2", "(6 damage)", "Ilsa disarms"],
                Hint = "In the loop: `if (thing.TryGetComponent(out Trap trap))` destroys trap; `else if (thing.name == \"Rubble\")` destroys thing.gameObject; else leaves it. Count with two variables.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject crypt = new GameObject("Crypt");
                    GameObject pit = new GameObject("Spike Pit");
                    pit.transform.SetParent(crypt.transform);
                    pit.AddComponent<Trap>().Damage = 6;
                    GameObject darts = new GameObject("Dart Wall");
                    darts.transform.SetParent(crypt.transform);
                    darts.AddComponent<Trap>().Damage = 4;
                    new GameObject("Old Coffin").transform.SetParent(crypt.transform);
                    new GameObject("Rubble").transform.SetParent(crypt.transform);

                    Rogue rogue = new GameObject("Ilsa").AddComponent<Rogue>();
                    rogue.Room = crypt;
                    Application.Run();

                    public class Trap : MonoBehaviour
                    {
                        public int Damage { get; set; }
                    }

                    public class Rogue : MonoBehaviour
                    {
                        public GameObject? Room { get; set; }

                        void Start()
                        {
                            if (Room == null)
                            {
                                return;
                            }

                            int disarmed = 0;
                            int cleared = 0;
                            foreach (Transform thing in Room.transform)
                            {
                                if (thing.TryGetComponent(out Trap trap))
                                {
                                    Debug.Log($"{name} disarms the {thing.name} ({trap.Damage} damage).");
                                    Destroy(trap);
                                    disarmed++;
                                }
                                else if (thing.name == "Rubble")
                                {
                                    Debug.Log($"{name} clears the {thing.name}.");
                                    Destroy(thing.gameObject);
                                    cleared++;
                                }
                                else
                                {
                                    Debug.Log($"{name} leaves the {thing.name} alone.");
                                }
                            }

                            Debug.Log($"Disarmed: {disarmed}, cleared: {cleared}.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.3.8.pc1",
                Title = "Destroyed at the end of the frame",
                Steps = """
                    1. Open Practice. Make an empty game object called Rat Hole, and right-click it to make an empty child called Rat.
                    2. Make a MonoBehaviour Script called RatCatcher with the code below, and add it to Rat Hole.
                    3. Press Play. Read the Console window, and open Rat Hole in the Hierarchy.
                    4. Press Play to stop, and look at the Hierarchy again. Save the scene.

                    ```
                    using UnityEngine;

                    public class RatCatcher : MonoBehaviour
                    {
                        void Start()
                        {
                            Transform rat = transform.GetChild(0);
                            Destroy(rat.gameObject);
                            Debug.Log($"You chase the {rat.name} away.");
                            Debug.Log($"Gone yet? {rat.gameObject == null}");
                            Debug.Log($"Things in the {name} this frame: {transform.childCount}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `You chase the Rat away.`, `Gone yet? False` and `Things in the Rat Hole this frame: 1`. While playing, Rat Hole has nothing under it: the rat was removed at the end of the first frame. After you stop, Rat is back, because it was destroyed in Play mode.
                    """,
                Troubleshooting = """
                    - An exception about a child out of bounds: Rat isn't inside Rat Hole. Drag it onto Rat Hole.
                    - A red error, `Destroying the transform component is not allowed`, or similar: the code says `Destroy(rat)`. Destroy `rat.gameObject`.
                    - Rat is gone after you stop too: you deleted it in Edit mode. Make it again.
                    """,
            },
            new PcTask
            {
                Id = "5.3.8.pc2",
                Title = "Destroyed after a delay",
                Steps = """
                    1. Make a MonoBehaviour Script called Bonfire with the code below.
                    2. Make an empty game object called Bonfire, and add the script.
                    3. Press Play, and watch the bottom of the Hierarchy for five seconds. Then stop, and save the scene.

                    ```
                    using UnityEngine;

                    public class Bonfire : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject smoke = new GameObject("Smoke");
                            GameObject embers = new GameObject("Embers");
                            Destroy(smoke, 2f);
                            Destroy(embers, 4f);
                            Debug.Log($"{smoke.name} rises from the {name}. It will clear in 2 seconds.");
                            Debug.Log($"The {embers.name} glow. They'll be cold in 4 seconds.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows both lines at once. Smoke and Embers appear at the bottom of the Hierarchy; Smoke disappears after 2 seconds, and Embers after 4. Unlike your phone, Unity keeps playing until you stop it.
                    """,
                Troubleshooting = """
                    - They disappear at once: the delay is missing from Destroy. Check the 2f and 4f.
                    - They never disappear: the game is paused. Check the Pause button, beside Play, isn't pressed.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.8.d1",
                Prompt = """
                    This logs an error, `Can't destroy the Transform of 'Rat'. To destroy the game object, call Destroy on the game object instead.`, and the rat stays. Fix it, so it only logs:

                    ```text
                    You chase the Rat away.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Cellar");
                    new GameObject("Rat").transform.SetParent(cellar.transform);
                    cellar.AddComponent<RatCatcher>();
                    Application.Run();

                    public class RatCatcher : MonoBehaviour
                    {
                        void Start()
                        {
                            Transform rat = transform.GetChild(0);
                            Destroy(rat);
                            Debug.Log($"You chase the {rat.name} away.");
                        }
                    }
                    """,
                ExpectedOutput = "You chase the Rat away.",
                Hint = "GetChild gives a Transform. What should Destroy be given instead?",
                Solution = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Cellar");
                    new GameObject("Rat").transform.SetParent(cellar.transform);
                    cellar.AddComponent<RatCatcher>();
                    Application.Run();

                    public class RatCatcher : MonoBehaviour
                    {
                        void Start()
                        {
                            Transform rat = transform.GetChild(0);
                            Destroy(rat.gameObject);
                            Debug.Log($"You chase the {rat.name} away.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.3.8.d2",
                Prompt = """
                    This should log `Left in the Chest: 2`, but it logs `Left in the Chest: 3`, because the ring isn't removed until the frame ends. Take the ring out of the chest before destroying it, so the count is right straight away:

                    ```text
                    You take the Ring.
                    Left in the Chest: 2
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject chest = new GameObject("Chest");
                    string[] loot = ["Ring", "Map", "Coin"];
                    foreach (string item in loot)
                    {
                        new GameObject(item).transform.SetParent(chest.transform);
                    }

                    chest.AddComponent<Looter>();
                    Application.Run();

                    public class Looter : MonoBehaviour
                    {
                        void Start()
                        {
                            Transform ring = transform.GetChild(0);
                            Destroy(ring.gameObject);
                            Debug.Log($"You take the {ring.name}.");
                            Debug.Log($"Left in the {name}: {transform.childCount}");
                        }
                    }
                    """,
                ExpectedOutput = "You take the Ring.\nLeft in the Chest: 2",
                Hint = "SetParent(null) takes a game object out of its parent at once (lesson 5.3.3).",
                Solution = """
                    using Sharpen.Engine;

                    GameObject chest = new GameObject("Chest");
                    string[] loot = ["Ring", "Map", "Coin"];
                    foreach (string item in loot)
                    {
                        new GameObject(item).transform.SetParent(chest.transform);
                    }

                    chest.AddComponent<Looter>();
                    Application.Run();

                    public class Looter : MonoBehaviour
                    {
                        void Start()
                        {
                            Transform ring = transform.GetChild(0);
                            ring.SetParent(null);
                            Destroy(ring.gameObject);
                            Debug.Log($"You take the {ring.name}.");
                            Debug.Log($"Left in the {name}: {transform.childCount}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is a game object passed to Destroy actually removed?",
                null,
                ["At the end of the current frame", "Straight away, on the same line", "When the game ends", "When the scene is saved"],
                0,
                "The rest of the frame still sees it; Unity removes everything destroyed in a frame when the frame ends."),
            new QuizQuestion(
                "What does `Destroy(poison)` do, when poison is a component on Brom?",
                null,
                ["Removes only that component; Brom stays", "Removes Brom and everything on him", "Switches the component off", "Removes every Poisoned in the scene"],
                0,
                "Destroy removes whatever it's given: a component on its own, or a whole game object with its components and children."),
            new QuizQuestion(
                "What does `Destroy(smoke, 3f)` do?",
                null,
                ["Destroys the smoke 3 seconds of game time after the call", "Destroys 3 smoke game objects", "Destroys the smoke 3 frames later", "Switches the smoke off for 3 seconds"],
                0,
                "The second value is a delay in seconds, counted from when Destroy is called."),
            new QuizQuestion(
                "When should game code use DestroyImmediate?",
                null,
                ["Never: it's for Editor tools in Edit mode, and game code uses Destroy", "Whenever you need something gone fast", "For components, while Destroy is for game objects", "At the end of every frame"],
                0,
                "Unity's documentation says to use Destroy in code that runs in the game."),
            new QuizQuestion(
                "A room the hero will come back to: destroy it or switch it off?",
                null,
                ["Switch it off with SetActive(false), so it can come back with everything in it", "Destroy it, and make it again later", "Destroy it with a delay", "Either: they do the same"],
                0,
                "Destroyed is gone for good. Switched off is kept, ready for when it's needed."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.8.c1", "What does Destroy remove?", "A game object with all its components and children, or just one component. Destroy(this) removes the script itself."),
            new RecapCard("5.3.8.c2", "When does Destroy happen?", "At the end of the current frame, so the rest of the method still sees the object. Destroy(thing, 2f) waits 2 seconds first."),
            new RecapCard("5.3.8.c3", "Destroy or SetActive(false)?", "Destroy for gone for good; SetActive(false) for something that should come back with its values."),
            new RecapCard("5.3.8.c4", "What is DestroyImmediate for?", "Editor tools in Edit mode, where Destroy's end-of-frame clean-up doesn't happen. Game code uses Destroy."),
        ],
    };

    private static LessonContent FindingObjectsAndWhyToAvoidIt() => new()
    {
        LessonId = "5.3.9",
        Concept = """
            So far, every script has reached other game objects through something it already had: a game object it made, a component AddComponent gave back, its own children, or a property the set-up handed it. Unity can also search the whole scene for you. You'll meet searching in lots of Unity code, so this lesson shows how it works, and why a reference you keep is usually better.

            **By name.** `GameObject.Find("Old Well")` searches the scene for an active game object with that name, and gives the first it finds, or null if there's none. A name with a / in it is a path through the Hierarchy: `GameObject.Find("Cellar/Chest")` finds a Chest inside a Cellar.

            **By component.** `FindAnyObjectByType<Lantern>()` searches every active game object for a Lantern component, and gives one it finds, or null. As the name says, if there are several, you get any one of them. Older code uses FindFirstObjectByType, which Unity 7's documentation marks as deprecated, so use FindAnyObjectByType. In a script you can write it on its own; elsewhere, it's `Object.FindAnyObjectByType<Lantern>()`.

            **By tag.** A **Unity tag** is a label on a game object, such as Player or Enemy, that code can check or search for. Every game object has exactly one, kept in its `tag` property, and a new one's is Untagged.

            ```
            using Sharpen.Engine;

            GameObject ayla = new GameObject("Ayla");
            ayla.tag = "Player";
            GameObject wolf = new GameObject("Wolf");

            Debug.Log(ayla.CompareTag("Player"));
            Debug.Log(wolf.CompareTag("Player"));
            Debug.Log(wolf.tag);
            ```

            ```text
            True
            False
            Untagged
            ```

            - `ayla.tag = "Player";` gives Ayla the Player tag.
            - `CompareTag("Player")` says whether a game object has that tag. It's Unity's way to check one, rather than `tag == "Player"`.
            - `GameObject.FindWithTag("Player")` searches for an active game object with that tag, and `GameObject.FindGameObjectsWithTag("Enemy")` gives an array of all of them, in no promised order.

            In Unity, a tag must exist before you use it. Unity comes with a few, such as Untagged, Player, Respawn, Finish and EditorOnly, and you add your own, such as Enemy, in the Tag Manager; the PC tasks show how. Unity reports an error if code sets a tag it doesn't know. Sharpen Engine accepts any tag, so on your phone, keep to the ones you'd add in Unity. Once made, a tag can't be renamed.

            **Why to avoid searching.** Each of these searches the whole scene, game object by game object, every time it's called; Unity's documentation warns that it gets slow in a big scene, above all if it's done many times a second. And a search depends on things that change: rename Old Well to Village Well in the Hierarchy, and `GameObject.Find("Old Well")` quietly gives null. Two game objects with the same name or the same component, and which one you get isn't promised.

            **What to do instead.** Keep a reference: the game object you made, the component AddComponent gave you, a child, or a property handed to the script, as the lever was handed its passage in lesson 5.3.7. Lesson 5.5.6 links them in the Inspector, by dragging one game object onto another's script. If you must search, search once, in Start, and keep what you found in a field. Tags are the better search when you can: CompareTag answers "is this the player?" without caring what the player is called.

            **The rules:**

            1. GameObject.Find, FindAnyObjectByType and FindWithTag only find active game objects, and give null if there's none.
            2. Check what they give with `== null` before using it.
            3. Prefer a reference you already have. Search only when you can't, and then only once.
            4. Check a tag with CompareTag. In Unity, add the tag in the Tag Manager first.
            5. When several match, which one you get isn't promised: sort anything you print.

            **Common mistakes:**

            - Searching for a name with different capitals, `GameObject.Find("old well")`: it gives null. Names are case-sensitive.
            - Searching for a game object that's switched off: it gives null, however exactly the name matches.
            - Searching in a method that runs many times, when once in Start would do.
            """,
        UnderTheHood = """
            **What a search costs.** GameObject.Find goes through every game object in every loaded scene, comparing names, and with a path it walks down the Hierarchy as well. Nothing is remembered between calls, so the second search costs the same as the first. A reference costs nothing to use: it already points at the game object.

            **Why the order isn't promised.** Unity keeps its objects in its own order, which can change as objects come and go, and a search reports them in whatever order it meets them. That's why FindFirstObjectByType, which promised the first by an ID number, was deprecated in favour of FindAnyObjectByType, which promises nothing and can be faster. Sharpen Engine searches in the order game objects were made, so on your phone the answer is always the same, but write code that doesn't count on it.

            **Where tags live.** Unity keeps a project's tags in a list in its settings, which is why a tag must be added there before a game object can have it. Reading `tag` gives you a new string every time you ask, while CompareTag checks without making one, which is why CompareTag is the way to check.
            """,
        Examples =
        [
            new WorkedExample(
                "Searching by name",
                """
                using Sharpen.Engine;

                new GameObject("Old Well");
                new GameObject("Ayla").AddComponent<Traveller>();
                Application.Run();

                public class Traveller : MonoBehaviour
                {
                    void Start()
                    {
                        GameObject? well = GameObject.Find("Old Well");
                        if (well != null)
                        {
                            Debug.Log($"{name} finds the {well.name}.");
                        }

                        GameObject? bridge = GameObject.Find("Old Bridge");
                        Debug.Log($"Old Bridge found: {bridge != null}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla finds the Old Well.
                Old Bridge found: False
                ```

                The first search finds the well by its name. The second finds nothing, and gives null: there's no game object called Old Bridge. On your phone the variables are `GameObject?`, because a search can give null.

                **Try this:** rename the well in the set-up to `Village Well`. The traveller's first line disappears, with no error: that's how a search breaks.
                """),
            new WorkedExample(
                "Tags: who's the player?",
                """
                using Sharpen.Engine;

                GameObject ayla = new GameObject("Ayla");
                ayla.tag = "Player";
                GameObject wolf = new GameObject("Wolf");
                wolf.tag = "Enemy";
                new GameObject("Watchtower").AddComponent<Watch>();
                Application.Run();

                public class Watch : MonoBehaviour
                {
                    void Start()
                    {
                        GameObject? player = GameObject.FindWithTag("Player");
                        if (player != null)
                        {
                            Debug.Log($"The {name} sees {player.name}.");
                            Debug.Log($"Is {player.name} an enemy? {player.CompareTag("Enemy")}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The Watchtower sees Ayla.
                Is Ayla an enemy? False
                ```

                FindWithTag finds the one game object tagged Player, whatever it's called, and CompareTag checks a tag without comparing strings yourself. In Unity, Enemy would have to be added in the Tag Manager first; Player comes with Unity.

                **Try this:** rename Ayla to Brom in the set-up. The watchtower still finds the player, because it searches by tag, not name.
                """),
            new WorkedExample(
                "Searching by component",
                """
                using Sharpen.Engine;

                new GameObject("Torn Map").AddComponent<Map>().Marks = 3;
                new GameObject("Explorer").AddComponent<Explorer>();
                Application.Run();

                public class Map : MonoBehaviour
                {
                    public int Marks { get; set; }
                }

                public class Explorer : MonoBehaviour
                {
                    void Start()
                    {
                        Map? map = FindAnyObjectByType<Map>();
                        if (map != null)
                        {
                            Debug.Log($"The {name} found the {map.name}: {map.Marks} marks.");
                        }
                    }
                }
                """,
                """
                This prints `The Explorer found the Torn Map: 3 marks.`

                FindAnyObjectByType searches every active game object for a Map component, and gives one back, or null. It gives the component, not the game object, so its Marks can be read straight away.

                **Try this:** add a second map, `Old Map`, with 5 marks. On your phone you'll still get the Torn Map, the first one made, but Unity doesn't promise which: with two, a search is the wrong tool.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject door = new GameObject("Secret Door");
                door.SetActive(false);
                Debug.Log(GameObject.Find("Secret Door") == null);
                """,
                "What does this print?",
                ["True", "False", "Secret Door", "Nothing: an exception"],
                0,
                "GameObject.Find only finds active game objects. The door is switched off, so the search gives null."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject rock = new GameObject("Rock");
                Debug.Log(rock.CompareTag("Untagged"));
                rock.tag = "Finish";
                Debug.Log(rock.CompareTag("Untagged"));
                """,
                "What does this print?",
                ["True, then False", "False, then False", "True, then True", "False, then True"],
                0,
                "A new game object's tag is Untagged. A game object has exactly one tag, so once it's Finish, it isn't Untagged any more."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Read the signpost",
                Prompt = """
                    In Reader's Start, find the game object called `Signpost` with GameObject.Find, check it isn't null, and log:

                    ```text
                    Ayla reads the Signpost.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Signpost");
                    new GameObject("Ayla").AddComponent<Reader>();
                    Application.Run();

                    public class Reader : MonoBehaviour
                    {
                        void Start()
                        {
                            // Find the game object called Signpost, and log that Ayla reads it.
                        }
                    }
                    """,
                ExpectedOutput = "Ayla reads the Signpost.",
                MustContain = ["GameObject.Find(\"Signpost\")", "!= null"],
                MustNotContain = ["the Signpost."],
                Hint = "`GameObject? signpost = GameObject.Find(\"Signpost\");`, then log inside an if that checks it.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Signpost");
                    new GameObject("Ayla").AddComponent<Reader>();
                    Application.Run();

                    public class Reader : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject? signpost = GameObject.Find("Signpost");
                            if (signpost != null)
                            {
                                Debug.Log($"{name} reads the {signpost.name}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Who's the player?",
                Prompt = """
                    Write a program with two game objects, `Ayla`, tagged `Player`, and `Rat`, with no tag. Log whether each has the Player tag, with CompareTag:

                    ```text
                    Ayla is the player: True
                    The Rat is the player: False
                    ```
                    """,
                ExpectedOutput = "Ayla is the player: True\nThe Rat is the player: False",
                MustContain = [".tag = \"Player\";", "CompareTag(\"Player\")"],
                MustNotContain = ["player: True", "player: False"],
                Hint = "Set Ayla's tag property. Then put `{ayla.CompareTag(\"Player\")}` in the first $ string, and the same for the rat.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject ayla = new GameObject("Ayla");
                    ayla.tag = "Player";
                    GameObject rat = new GameObject("Rat");

                    Debug.Log($"{ayla.name} is the player: {ayla.CompareTag("Player")}");
                    Debug.Log($"The {rat.name} is the player: {rat.CompareTag("Player")}");
                    """,
            },
            new Exercise
            {
                Id = "5.3.9.e3",
                Tier = ExerciseTier.Core,
                Title = "A companion follows",
                Prompt = """
                    Write a program with a game object called `Ayla`, tagged `Player`, and a game object called `Brom` holding a `Companion` script. Companion's Start finds the player with FindWithTag and logs:

                    ```text
                    Brom follows Ayla.
                    ```
                    """,
                ExpectedOutput = "Brom follows Ayla.",
                MustContain = [".tag = \"Player\"", "FindWithTag(\"Player\")", "AddComponent<Companion>()"],
                MustNotContain = ["follows Ayla"],
                Hint = "The search gives a GameObject? to check. Its name is the player's.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").tag = "Player";
                    new GameObject("Brom").AddComponent<Companion>();
                    Application.Run();

                    public class Companion : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject? player = GameObject.FindWithTag("Player");
                            if (player != null)
                            {
                                Debug.Log($"{name} follows {player.name}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.9.e4",
                Tier = ExerciseTier.Core,
                Title = "The miner's lantern",
                Prompt = """
                    In Miner's Start, find the Lantern component with FindAnyObjectByType, check it, and log:

                    ```text
                    The Miner takes the Brass Lantern: 6 hours of oil.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Brass Lantern").AddComponent<Lantern>().Oil = 6;
                    new GameObject("Miner").AddComponent<Miner>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        public int Oil { get; set; }
                    }

                    public class Miner : MonoBehaviour
                    {
                        void Start()
                        {
                            // Find the Lantern anywhere in the scene, and log what it holds.
                        }
                    }
                    """,
                ExpectedOutput = "The Miner takes the Brass Lantern: 6 hours of oil.",
                MustContain = ["FindAnyObjectByType<Lantern>()"],
                MustNotContain = ["6 hours", "Brass Lantern:"],
                Hint = "`Lantern? lantern = FindAnyObjectByType<Lantern>();`. The lantern's name is its game object's name.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Brass Lantern").AddComponent<Lantern>().Oil = 6;
                    new GameObject("Miner").AddComponent<Miner>();
                    Application.Run();

                    public class Lantern : MonoBehaviour
                    {
                        public int Oil { get; set; }
                    }

                    public class Miner : MonoBehaviour
                    {
                        void Start()
                        {
                            Lantern? lantern = FindAnyObjectByType<Lantern>();
                            if (lantern != null)
                            {
                                Debug.Log($"The {name} takes the {lantern.name}: {lantern.Oil} hours of oil.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory",
                Prompt = """
                    Without looking back, write a program with a game object called `Ford` and a game object called `Ayla` holding a `Traveller` script. Traveller's Start searches by name for `Bridge`, which isn't there, and logs a warning with Debug.LogWarning; then it searches for `Ford`, and logs where Ayla crosses:

                    ```text
                    There's no Bridge here.
                    Ayla crosses at the Ford.
                    ```
                    """,
                ExpectedOutput = "There's no Bridge here.\nAyla crosses at the Ford.",
                MustContain = ["GameObject.Find(\"Bridge\")", "GameObject.Find(\"Ford\")", "LogWarning", "== null"],
                MustNotContain = ["at the Ford"],
                Hint = "Two searches, each kept in a GameObject?. The first is checked with == null, the second with != null.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ford");
                    new GameObject("Ayla").AddComponent<Traveller>();
                    Application.Run();

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject? bridge = GameObject.Find("Bridge");
                            if (bridge == null)
                            {
                                Debug.LogWarning("There's no Bridge here.");
                            }

                            GameObject? ford = GameObject.Find("Ford");
                            if (ford != null)
                            {
                                Debug.Log($"{name} crosses at the {ford.name}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Search once, keep it",
                Prompt = """
                    This searches the whole scene every time the bard sings. Search once instead: in Start, find the inn and keep it in a field, `private GameObject? _inn;`, and have Sing use the field. It still logs:

                    ```text
                    Verse 1 rings through the Sleeping Fox.
                    Verse 2 rings through the Sleeping Fox.
                    Verse 3 rings through the Sleeping Fox.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Sleeping Fox");
                    new GameObject("Bard").AddComponent<Bard>();
                    Application.Run();

                    public class Bard : MonoBehaviour
                    {
                        void Start()
                        {
                            Sing(1);
                            Sing(2);
                            Sing(3);
                        }

                        private void Sing(int verse)
                        {
                            GameObject? inn = GameObject.Find("Sleeping Fox");
                            if (inn != null)
                            {
                                Debug.Log($"Verse {verse} rings through the {inn.name}.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Verse 1 rings through the Sleeping Fox.\nVerse 2 rings through the Sleeping Fox.\nVerse 3 rings through the Sleeping Fox.",
                MustContain = ["private GameObject? _inn;", "_inn = GameObject.Find(\"Sleeping Fox\");", "_inn.name"],
                MustNotContain = ["GameObject? inn ="],
                Hint = "Move the search into Start, putting what it finds in the field. Sing checks `_inn != null` and reads `_inn.name`.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Sleeping Fox");
                    new GameObject("Bard").AddComponent<Bard>();
                    Application.Run();

                    public class Bard : MonoBehaviour
                    {
                        private GameObject? _inn;

                        void Start()
                        {
                            _inn = GameObject.Find("Sleeping Fox");
                            Sing(1);
                            Sing(2);
                            Sing(3);
                        }

                        private void Sing(int verse)
                        {
                            if (_inn != null)
                            {
                                Debug.Log($"Verse {verse} rings through the {_inn.name}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Friend or foe",
                Prompt = """
                    Write a program with a game object called `Crossroads` holding three children, in order: `Ayla`, tagged `Player`; `Wolf`, tagged `Enemy`; and `Signpost`, with no tag. A `Watcher` script on the crossroads goes through its children and sorts them with CompareTag. (In Unity, you'd add the Enemy tag in the Tag Manager first.)

                    ```text
                    Ayla: a friend
                    Wolf: a foe
                    Signpost: scenery
                    ```
                    """,
                ExpectedOutput = "Ayla: a friend\nWolf: a foe\nSignpost: scenery",
                MustContain = ["AddComponent<Watcher>()", "foreach (Transform", "CompareTag(\"Player\")", "CompareTag(\"Enemy\")"],
                MustNotContain = ["Ayla: a friend", "Wolf: a foe"],
                Hint = "Each child is a Transform, and a Transform has CompareTag too. An if, an else if and an else choose the line.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject crossroads = new GameObject("Crossroads");
                    GameObject ayla = new GameObject("Ayla");
                    ayla.tag = "Player";
                    GameObject wolf = new GameObject("Wolf");
                    wolf.tag = "Enemy";
                    GameObject signpost = new GameObject("Signpost");
                    ayla.transform.SetParent(crossroads.transform);
                    wolf.transform.SetParent(crossroads.transform);
                    signpost.transform.SetParent(crossroads.transform);
                    crossroads.AddComponent<Watcher>();
                    Application.Run();

                    public class Watcher : MonoBehaviour
                    {
                        void Start()
                        {
                            foreach (Transform thing in transform)
                            {
                                if (thing.CompareTag("Player"))
                                {
                                    Debug.Log($"{thing.name}: a friend");
                                }
                                else if (thing.CompareTag("Enemy"))
                                {
                                    Debug.Log($"{thing.name}: a foe");
                                }
                                else
                                {
                                    Debug.Log($"{thing.name}: scenery");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Ambushed",
                Prompt = """
                    Write a program with these game objects, made in this order: `Ayla`, tagged `Player`; `Wolf`, `Bandit` and, after an untagged `Barrel`, `Wolf Pup`, all tagged `Enemy`; and `Sleeping Bear`, tagged `Enemy` but switched off. A game object called `Battle` holds a `Battle` script. Its Start finds the player with FindWithTag, logging an error and returning if there's none. Then it finds every enemy with FindGameObjectsWithTag, and since their order isn't promised, sorts their names with LINQ before logging:

                    ```text
                    Ayla faces 3 enemies: Bandit, Wolf, Wolf Pup.
                    ```
                    """,
                ExpectedOutput = "Ayla faces 3 enemies: Bandit, Wolf, Wolf Pup.",
                MustContain = ["FindWithTag(\"Player\")", "FindGameObjectsWithTag(\"Enemy\")", "OrderBy(", "SetActive(false)"],
                MustNotContain = ["Bandit, Wolf", "3 enemies"],
                Hint = "The bear is switched off, so the search doesn't find it. `enemies.Select(enemy => enemy.name).OrderBy(enemyName => enemyName)` gives the names sorted; string.Join puts them in one line.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").tag = "Player";
                    new GameObject("Wolf").tag = "Enemy";
                    new GameObject("Bandit").tag = "Enemy";
                    new GameObject("Barrel");
                    new GameObject("Wolf Pup").tag = "Enemy";
                    GameObject bear = new GameObject("Sleeping Bear");
                    bear.tag = "Enemy";
                    bear.SetActive(false);
                    new GameObject("Battle").AddComponent<Battle>();
                    Application.Run();

                    public class Battle : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject? player = GameObject.FindWithTag("Player");
                            if (player == null)
                            {
                                Debug.LogError("There's no player.");
                                return;
                            }

                            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
                            List<string> names = enemies.Select(enemy => enemy.name).OrderBy(enemyName => enemyName).ToList();
                            Debug.Log($"{player.name} faces {enemies.Length} enemies: {string.Join(", ", names)}.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.3.9.pc1",
                Title = "Give game objects tags",
                Steps = """
                    1. Open Practice. Make an empty game object called Ayla. In the Inspector, under the name, open the Tag drop-down and choose Player.
                    2. Make an empty game object called Wolf. Open its Tag drop-down and choose Add Tag... at the bottom.
                    3. The Inspector shows the Tag and Layer Manager. Under Tags, click the + at the bottom right of the list, type Enemy as the new tag's name, and save it.
                    4. Click Wolf in the Hierarchy again, open the Tag drop-down, and choose Enemy. Save the scene.
                    """,
                Expected = """
                    Ayla's Inspector shows Tag: Player, and Wolf's shows Tag: Enemy. The Tag drop-down lists Untagged, Respawn, Finish, EditorOnly, MainCamera, Player and GameController, with Enemy at the end.
                    """,
                Troubleshooting = """
                    - Enemy isn't in Wolf's drop-down: it wasn't saved. Choose Add Tag... again and check Enemy is in the Tags list.
                    - You typed the tag's name wrong: a tag can't be renamed. Remove it with the − button, and add it again.
                    - You can't find the Tag drop-down: it's at the top of the Inspector, just under the game object's name, beside Layer.
                    """,
            },
            new PcTask
            {
                Id = "5.3.9.pc2",
                Title = "Searching from a script",
                Steps = """
                    1. Make a MonoBehaviour Script called Watchtower with the code below. Without nullable reference types switched on, the variables have no ?.
                    2. Make an empty game object called Watchtower, and add the script.
                    3. Press Play, read the Console window, and stop.

                    ```
                    using UnityEngine;

                    public class Watchtower : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject player = GameObject.FindWithTag("Player");
                            if (player != null)
                            {
                                Debug.Log($"The {name} sees {player.name}.");
                            }

                            GameObject wolf = GameObject.Find("Wolf");
                            if (wolf == null)
                            {
                                Debug.LogWarning("No game object called Wolf.");
                            }
                            else if (wolf.CompareTag("Enemy"))
                            {
                                Debug.Log($"The {wolf.name} is an enemy.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `The Watchtower sees Ayla.` and `The Wolf is an enemy.`, among the lines from earlier lessons' game objects.
                    """,
                Troubleshooting = """
                    - `The Watchtower sees` a different game object: something else is tagged Player too. Give it back the Untagged tag.
                    - The wolf isn't an enemy: check its Tag drop-down says Enemy, spelt the same as in the code.
                    """,
            },
            new PcTask
            {
                Id = "5.3.9.pc3",
                Title = "How a search breaks",
                Steps = """
                    1. Rename Wolf to Grey Wolf in the Hierarchy.
                    2. Press Play, read the Console window, and stop.
                    3. Untick Ayla's active checkbox, press Play again, and stop.
                    4. Tick Ayla's checkbox again, rename Grey Wolf back to Wolf, and save the scene.
                    """,
                Expected = """
                    After the rename, the yellow warning `No game object called Wolf.` appears, though the wolf is still there: the search was by name. With Ayla switched off, `The Watchtower sees Ayla.` is missing, with no error at all: searches don't find inactive game objects.
                    """,
                Troubleshooting = """
                    - The wolf is still found after renaming: the rename wasn't kept. Click the name in the Hierarchy, press F2, and type it again.
                    - Ayla is still seen: her checkbox is still ticked. It's the one at the top of the Inspector, left of her name.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.9.d1",
                Prompt = """
                    There is a well, but this logs the warning `Ayla can't find the well.` Fix it so it logs:

                    ```text
                    Ayla draws water from the Old Well.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Old Well");
                    new GameObject("Ayla").AddComponent<Traveller>();
                    Application.Run();

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject? well = GameObject.Find("Old well");
                            if (well == null)
                            {
                                Debug.LogWarning($"{name} can't find the well.");
                                return;
                            }

                            Debug.Log($"{name} draws water from the {well.name}.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla draws water from the Old Well.",
                Hint = "Compare the name searched for with the name the well was given, letter by letter.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Old Well");
                    new GameObject("Ayla").AddComponent<Traveller>();
                    Application.Run();

                    public class Traveller : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject? well = GameObject.Find("Old Well");
                            if (well == null)
                            {
                                Debug.LogWarning($"{name} can't find the well.");
                                return;
                            }

                            Debug.Log($"{name} draws water from the {well.name}.");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.3.9.d2",
                Prompt = """
                    The lever is handed its door, but it searches for it instead, and the search can't see a door that's switched off. It logs `You pull the lever. Nothing happens.` Make the lever use the door it was handed, so it logs:

                    ```text
                    You pull the lever.
                    The Secret Door slides open.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Secret Door");
                    door.AddComponent<SecretDoor>();
                    door.SetActive(false);

                    Lever lever = new GameObject("Lever").AddComponent<Lever>();
                    lever.Opens = door;
                    Application.Run();

                    public class Lever : MonoBehaviour
                    {
                        public GameObject? Opens { get; set; }

                        void Start()
                        {
                            GameObject? door = GameObject.Find("Secret Door");
                            if (door == null)
                            {
                                Debug.Log("You pull the lever. Nothing happens.");
                                return;
                            }

                            Debug.Log("You pull the lever.");
                            door.SetActive(true);
                        }
                    }

                    public class SecretDoor : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} slides open.");
                        }
                    }
                    """,
                ExpectedOutput = "You pull the lever.\nThe Secret Door slides open.",
                Hint = "GameObject.Find only finds active game objects. The lever already has a reference: Opens.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject door = new GameObject("Secret Door");
                    door.AddComponent<SecretDoor>();
                    door.SetActive(false);

                    Lever lever = new GameObject("Lever").AddComponent<Lever>();
                    lever.Opens = door;
                    Application.Run();

                    public class Lever : MonoBehaviour
                    {
                        public GameObject? Opens { get; set; }

                        void Start()
                        {
                            if (Opens == null)
                            {
                                Debug.Log("You pull the lever. Nothing happens.");
                                return;
                            }

                            Debug.Log("You pull the lever.");
                            Opens.SetActive(true);
                        }
                    }

                    public class SecretDoor : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"The {name} slides open.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `GameObject.Find(\"Old Well\")` give if the well is switched off?",
                null,
                ["null", "The well", "An exception", "The first game object in the scene"],
                0,
                "GameObject.Find only finds active game objects."),
            new QuizQuestion(
                "Why is a reference you keep better than searching?",
                null,
                ["A search goes through the whole scene each time, and breaks quietly when a name changes or there are two matches", "References are newer C#", "Searching only works in Sharpen", "A search can't find components"],
                0,
                "A reference already points at the game object, costs nothing to use, and doesn't care what it's called."),
            new QuizQuestion(
                "How should a script check whether a game object is the player?",
                null,
                ["thing.CompareTag(\"Player\")", "thing.name == \"Player\"", "thing.tag.Contains(\"Play\")", "GameObject.Find(\"Player\") == thing"],
                0,
                "Tags label what a game object is, whatever it's called, and CompareTag is Unity's way to check one."),
            new QuizQuestion(
                "In Unity, what must you do before tagging a game object Enemy?",
                null,
                ["Add Enemy in the Tag Manager, from the Tag drop-down's Add Tag...", "Nothing: any text works", "Make a script called Enemy", "Rename the game object Enemy"],
                0,
                "Unity only knows the tags in its list. Player, Respawn, Finish and a few others come with it."),
            new QuizQuestion(
                "Several game objects have a Lantern. What does FindAnyObjectByType<Lantern>() give?",
                null,
                ["One of them, with no promise which", "Always the first one made", "All of them, in an array", "null, because there's more than one"],
                0,
                "As its name says, it gives any one. With more than one match, a search is the wrong tool."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.9.c1", "How can a script search the scene?", "GameObject.Find(\"Name\") by name, FindAnyObjectByType<T>() by component, GameObject.FindWithTag(\"Tag\") by Unity tag. Each finds only active game objects, or gives null."),
            new RecapCard("5.3.9.c2", "What is a Unity tag, and how do you check one?", "A label on a game object, such as Player or Enemy. Check it with CompareTag(\"Player\"); in Unity, add new tags in the Tag Manager first."),
            new RecapCard("5.3.9.c3", "Why avoid searching?", "It goes through the whole scene each call, and breaks quietly when names change or several match. Keep a reference instead, or search once in Start and keep it in a field."),
        ],
    };

    private static LessonContent ProjectTheRoomAndEverythingInIt() => new()
    {
        LessonId = "5.3.10",
        Concept = """
            **What you'll build:** the Old Cellar under the Sleeping Fox inn, built the way Unity builds a place: a game object for the room, a child for everything in it, and components that say what each thing is. A torch with a Flame that needs Fuel, a chest that holds loot, a key hidden in the dust. Then Ayla climbs down, and her Hero script describes the room, takes what can be taken, searches, empties the chest, and destroys what she carries off. It uses the whole unit: game objects and their names, components, parents and children, AddComponent, TryGetComponent, RequireComponent, SetActive and Destroy, with no searching at all.

            **A sample run:**

            ```text
            Ayla climbs down into the Old Cellar.
            You are in the Old Cellar.
            - Torch: 2 gold, burning for 3 more hours
            - Rusty Sword: 5 gold
            - Chest: holds 2 things
            - Rat
            Something here is hidden.
            You take the Rusty Sword (5 gold).
            You can't take the Rat.
            There's no Lantern here.
            Searching the dust, you find the Old Key.
            You take the Old Key (1 gold).
            You open the Chest.
            You take the Silver Ring (12 gold).
            You take the Healing Potion (4 gold).
            You are in the Old Cellar.
            - Torch: 2 gold, burning for 3 more hours
            - Chest: empty
            - Rat
            In Ayla's bag: Rusty Sword, Old Key, Silver Ring, Healing Potion. Worth 22 gold.
            ```

            **The plan:**

            1. The cellar and what's in it, with a Room script that lists its children.
            2. An Item component for what things are worth.
            3. A torch with a Flame that requires a Fuel, and a chest with a Container and loot.
            4. A key hidden in the dust, switched off.
            5. Ayla, with a Hero script that's handed the room.
            6. Taking things: out of the room, and destroyed.
            7. Searching for what's hidden.
            8. Emptying the chest.

            Each step is an exercise, and each starts from your code for the step before, with the comment `// Emberfall: the room and everything in it` at the top. Then the PC tasks build the same cellar in Emberfall's Unity project, play it, and commit it to Git.
            """,
        UnderTheHood = """
            **One script drives.** Only Hero has a Start. Room, Item, Flame and the rest hold data and answer questions when asked. If Room described itself in its own Start while Hero took things in hers, Unity, which promises no order between scripts, could log the two stories in either order. With one script calling the others' methods, the story always reads the same.

            **Things describe themselves.** Room doesn't know what a Flame is for: it asks each component it finds, and Flame and Container each say what they are. Add a new kind of part, a Lock, say, and the description grows by one more TryGetComponent, without touching the rest. That's components at work: small parts, each with one job (lesson 5.3.2).

            **Take out, then destroy.** Destroy waits for the end of the frame, so a destroyed thing still counts as the room's child until then (lesson 5.3.8). Taking it out with SetParent(null) first means the second description, later in the same frame, is right.

            **Collect, then change.** In Unity, a foreach over a Transform goes through its children by position: the first, then the second, and so on. Take a child out during the loop, and the ones after it move up a place, so the loop skips one. Sharpen Engine goes through a copy of the list, so on your phone nothing is skipped, but code that collects the names first and then takes them works in both. Destroy on its own is safe inside such a loop, because nothing moves until the frame ends; SetParent moves things at once.

            **A builder, until the Inspector.** On your phone, the set-up lines build the scene. In Unity you'd build it in the Hierarchy, but Hero's Here and Item's Gold are properties, and the Inspector only shows fields, which unit 5.5 is about. Until then, a CellarBuilder script does in its Start exactly what the phone's set-up lines do. It runs when you press Play, and Unity starts Ayla's Hero after it, because Hero is added while CellarBuilder's Start is running.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller room: taking a book",
                """
                using Sharpen.Engine;

                GameObject shelf = new GameObject("Bookshelf");
                string[] titles = ["Atlas", "Bestiary", "Cookbook"];
                foreach (string title in titles)
                {
                    new GameObject(title).transform.SetParent(shelf.transform);
                }

                Reader reader = new GameObject("Brom").AddComponent<Reader>();
                reader.Shelf = shelf.transform;
                Application.Run();

                public class Reader : MonoBehaviour
                {
                    public Transform? Shelf { get; set; }

                    void Start()
                    {
                        if (Shelf == null)
                        {
                            return;
                        }

                        ShowShelf(Shelf);
                        Transform book = Shelf.GetChild(1);
                        book.SetParent(null);
                        Destroy(book.gameObject);
                        Debug.Log($"{name} takes the {book.name}.");
                        ShowShelf(Shelf);
                    }

                    private static void ShowShelf(Transform shelf)
                    {
                        List<string> titles = [];
                        foreach (Transform book in shelf)
                        {
                            titles.Add(book.name);
                        }

                        Debug.Log($"On the {shelf.name}: {string.Join(", ", titles)}");
                    }
                }
                """,
                """
                This prints:

                ```text
                On the Bookshelf: Atlas, Bestiary, Cookbook
                Brom takes the Bestiary.
                On the Bookshelf: Atlas, Cookbook
                ```

                The same shape as the cellar, smaller: one script drives, handed the place it works on. It lists the shelf, takes the second book out of it and destroys it, then lists the shelf again. Because the book was taken out before it was destroyed, the second list is right in the same frame.

                **Try this:** delete `book.SetParent(null);`. The second list still shows the Bestiary: it's only removed at the end of the frame.
                """),
            new WorkedExample(
                "Each part describes itself",
                """
                using Sharpen.Engine;

                GameObject lantern = new GameObject("Lantern");
                lantern.AddComponent<Price>().Gold = 7;
                lantern.AddComponent<Oil>().Hours = 5;
                GameObject rope = new GameObject("Rope");
                rope.AddComponent<Price>().Gold = 1;
                GameObject boulder = new GameObject("Boulder");

                Debug.Log(Line(lantern));
                Debug.Log(Line(rope));
                Debug.Log(Line(boulder));

                string Line(GameObject thing)
                {
                    List<string> parts = [];
                    if (thing.TryGetComponent(out Price price))
                    {
                        parts.Add($"{price.Gold} gold");
                    }

                    if (thing.TryGetComponent(out Oil oil))
                    {
                        parts.Add(oil.Describe());
                    }

                    return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                }

                public class Price : MonoBehaviour
                {
                    public int Gold { get; set; }
                }

                public class Oil : MonoBehaviour
                {
                    public int Hours { get; set; }

                    public string Describe() => $"oil for {Hours} hours";
                }
                """,
                """
                This prints:

                ```text
                Lantern: 7 gold, oil for 5 hours
                Rope: 1 gold
                Boulder
                ```

                Line asks a game object for each kind of component it knows, and collects what each says. The lantern has both, the rope only a price, and the boulder nothing, so it's just its name. Oil describes itself with a method of its own, so Line needn't know what oil means.

                **Try this:** give the boulder a Price of 0. It says `Boulder: 0 gold`, which is why the cellar's Thing only adds an Item when there's gold to add.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject chest = new GameObject("Chest");
                new GameObject("Ring").transform.SetParent(chest.transform);
                new GameObject("Map").transform.SetParent(chest.transform);

                Transform ring = chest.transform.GetChild(0);
                ring.SetParent(null);
                Debug.Log(chest.transform.childCount);
                Debug.Log(chest.transform.GetChild(0).name);
                """,
                "What does this print?",
                ["1, then Map", "2, then Ring", "1, then Ring", "2, then Map"],
                0,
                "SetParent(null) takes the ring out at once, so the chest has one child left, and the map moves up to be child 0."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                GameObject cellar = new GameObject("Cellar");
                GameObject key = new GameObject("Old Key");
                key.transform.SetParent(cellar.transform);
                key.SetActive(false);

                int seen = 0;
                foreach (Transform thing in cellar.transform)
                {
                    if (thing.gameObject.activeSelf)
                    {
                        seen++;
                    }
                }

                Debug.Log($"Children: {cellar.transform.childCount}, seen: {seen}");
                """,
                "What does this print?",
                ["Children: 1, seen: 0", "Children: 0, seen: 0", "Children: 1, seen: 1", "Children: 0, seen: 1"],
                0,
                "A switched-off game object is still a child, so childCount counts it. The loop only counts the active ones."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.3.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the cellar",
                Prompt = """
                    Start from an empty file. Write the comment `// Emberfall: the room and everything in it`, then build the cellar: a game object called `Old Cellar` holding `Torch`, `Rusty Sword`, `Chest` and `Rat`, in that order. Write a method, `GameObject Thing(string thingName, Transform parent)`, that makes a game object, puts it in the parent and gives it back, and use it for all four. Put a script called `Room` on the cellar, with a method `public void Describe()` that logs where you are and lists every child. Room's Start calls Describe:

                    ```text
                    You are in the Old Cellar.
                    - Torch
                    - Rusty Sword
                    - Chest
                    - Rat
                    ```
                    """,
                ExpectedOutput = "You are in the Old Cellar.\n- Torch\n- Rusty Sword\n- Chest\n- Rat",
                MustContain = ["// Emberfall: the room and everything in it", "AddComponent<Room>()", "GameObject Thing(string thingName, Transform parent", "SetParent(parent)", "public void Describe()", "foreach (Transform"],
                MustNotContain = ["- Torch", "Old Cellar."],
                Hint = "Thing has three lines: make the game object, SetParent, return it. Describe logs `You are in the {name}.`, then a foreach over transform logs `- ` and each child's name.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    cellar.AddComponent<Room>();
                    Thing("Torch", cellar.transform);
                    Thing("Rusty Sword", cellar.transform);
                    Thing("Chest", cellar.transform);
                    Thing("Rat", cellar.transform);
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        return thing;
                    }

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            Describe();
                        }

                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            foreach (Transform thing in transform)
                            {
                                Debug.Log($"- {thing.name}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: what things are worth",
                Prompt = """
                    Write an `Item` script with an int property `Gold`. Give Thing a third parameter, `int gold`, and when it's more than 0, add an Item with that Gold: 2 for the torch, 5 for the sword, and 0 for the chest and the rat. In Room, write `private static string Line(Transform thing)`, which collects what a thing's components say in a list of strings (for now, its gold, found with TryGetComponent) and gives back the thing's name, with a colon and the parts joined by `, ` after it if there are any. Describe logs each thing's Line:

                    ```text
                    You are in the Old Cellar.
                    - Torch: 2 gold
                    - Rusty Sword: 5 gold
                    - Chest
                    - Rat
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    cellar.AddComponent<Room>();
                    Thing("Torch", cellar.transform);
                    Thing("Rusty Sword", cellar.transform);
                    Thing("Chest", cellar.transform);
                    Thing("Rat", cellar.transform);
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        return thing;
                    }

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            Describe();
                        }

                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            foreach (Transform thing in transform)
                            {
                                Debug.Log($"- {thing.name}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "You are in the Old Cellar.\n- Torch: 2 gold\n- Rusty Sword: 5 gold\n- Chest\n- Rat",
                MustContain = ["class Item : MonoBehaviour", "AddComponent<Item>()", "private static string Line(Transform thing)", "TryGetComponent(out Item", "string.Join"],
                MustNotContain = ["2 gold", "Torch:"],
                Hint = "In Thing, `if (gold > 0) { thing.AddComponent<Item>().Gold = gold; }`. Line ends with `return parts.Count == 0 ? thing.name : $\"{thing.name}: {string.Join(\", \", parts)}\";`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    cellar.AddComponent<Room>();
                    Thing("Torch", cellar.transform, 2);
                    Thing("Rusty Sword", cellar.transform, 5);
                    Thing("Chest", cellar.transform, 0);
                    Thing("Rat", cellar.transform, 0);
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            Describe();
                        }

                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            foreach (Transform thing in transform)
                            {
                                Debug.Log($"- {Line(thing)}");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: a burning torch and a full chest",
                Prompt = """
                    Add a `Fuel` script (int `Hours`, starting at 3), a `Flame` script that requires a Fuel, and a `Container` script. Flame and Container each have a method `public string Describe()`: Flame's says it's burning for its Fuel's Hours, and Container's says `empty`, or how many things it holds, from childCount. Keep the torch and the chest in variables, add a Flame to the torch and a Container to the chest, and put a `Silver Ring` (12 gold) and then a `Healing Potion` (4 gold) in the chest, before the rat is made. Line adds what a Flame and a Container say, in that order, after the gold:

                    ```text
                    You are in the Old Cellar.
                    - Torch: 2 gold, burning for 3 more hours
                    - Rusty Sword: 5 gold
                    - Chest: holds 2 things
                    - Rat
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    cellar.AddComponent<Room>();
                    Thing("Torch", cellar.transform, 2);
                    Thing("Rusty Sword", cellar.transform, 5);
                    Thing("Chest", cellar.transform, 0);
                    Thing("Rat", cellar.transform, 0);
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            Describe();
                        }

                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            foreach (Transform thing in transform)
                            {
                                Debug.Log($"- {Line(thing)}");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }
                    """,
                ExpectedOutput = "You are in the Old Cellar.\n- Torch: 2 gold, burning for 3 more hours\n- Rusty Sword: 5 gold\n- Chest: holds 2 things\n- Rat",
                MustContain = ["[RequireComponent(typeof(Fuel))]", "class Container : MonoBehaviour", "TryGetComponent(out Flame", "TryGetComponent(out Container", "childCount"],
                MustNotContain = ["AddComponent<Fuel>", "holds 2", "3 more hours"],
                Hint = "Flame requires a Fuel, so its Describe can use `GetComponent<Fuel>()!.Hours`. Container's is `transform.childCount == 0 ? \"empty\" : $\"holds {transform.childCount} things\"`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            Describe();
                        }

                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            foreach (Transform thing in transform)
                            {
                                Debug.Log($"- {Line(thing)}");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: something hidden",
                Prompt = """
                    Add an `Old Key` (1 gold) to the cellar, after the rat, and switch it off. Describe leaves out things that aren't active, counts them instead, and if there are any, logs `Something here is hidden.` after the list:

                    ```text
                    You are in the Old Cellar.
                    - Torch: 2 gold, burning for 3 more hours
                    - Rusty Sword: 5 gold
                    - Chest: holds 2 things
                    - Rat
                    Something here is hidden.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            Describe();
                        }

                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            foreach (Transform thing in transform)
                            {
                                Debug.Log($"- {Line(thing)}");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }
                    """,
                ExpectedOutput = "You are in the Old Cellar.\n- Torch: 2 gold, burning for 3 more hours\n- Rusty Sword: 5 gold\n- Chest: holds 2 things\n- Rat\nSomething here is hidden.",
                MustContain = ["SetActive(false)", ".activeSelf", "Something here is hidden."],
                Hint = "Thing gives back the key's game object, so `Thing(\"Old Key\", cellar.transform, 1).SetActive(false);` does it in one line. In Describe's foreach, check `thing.gameObject.activeSelf`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Thing("Old Key", cellar.transform, 1).SetActive(false);
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            Describe();
                        }

                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: Ayla arrives",
                Prompt = """
                    The room shouldn't describe itself any more: delete Room's Start. Keep the Room that AddComponent gives back, in a variable called `room`. Write a `Hero` script with a property `public Room? Here { get; set; }`, put it on a game object called `Ayla`, and hand it the room before the game plays. Hero's Start logs an error and returns if Here is null; otherwise it logs her arrival, then calls Here.Describe():

                    ```text
                    Ayla climbs down into the Old Cellar.
                    You are in the Old Cellar.
                    - Torch: 2 gold, burning for 3 more hours
                    - Rusty Sword: 5 gold
                    - Chest: holds 2 things
                    - Rat
                    Something here is hidden.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Thing("Old Key", cellar.transform, 1).SetActive(false);
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        void Start()
                        {
                            Describe();
                        }

                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }
                    """,
                ExpectedOutput = "Ayla climbs down into the Old Cellar.\nYou are in the Old Cellar.\n- Torch: 2 gold, burning for 3 more hours\n- Rusty Sword: 5 gold\n- Chest: holds 2 things\n- Rat\nSomething here is hidden.",
                MustContain = ["class Hero : MonoBehaviour", "public Room? Here", "Here.Describe()", "AddComponent<Hero>()"],
                MustNotContain = ["climbs down into the Old"],
                Hint = "`Room room = cellar.AddComponent<Room>();` at the top, and `Hero hero = new GameObject(\"Ayla\").AddComponent<Hero>(); hero.Here = room;` just before Application.Run.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    Room room = cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Thing("Old Key", cellar.transform, 1).SetActive(false);

                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Here = room;
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Room? Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Debug.Log($"{name} climbs down into the {Here.name}.");
                            Here.Describe();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: taking things",
                Prompt = """
                    Give Hero a bag, `private readonly List<string> _bag = [];`, and `private int _gold;`. Write `private static Transform? FindThing(Transform place, string thingName)`, which gives the active child with that name, or null. Write `private void Take(Transform place, string thingName)`: if there's no such thing, it says so; if it has no Item, it can't be taken; otherwise it takes it out of its parent, destroys it, adds its name and its gold to the bag, and says what was taken. In Start, after the first description, Ayla takes the Rusty Sword, the Rat and a Lantern, in that order, from `Here.transform`. Then the room is described again, and her bag summed up:

                    ```text
                    Ayla climbs down into the Old Cellar.
                    You are in the Old Cellar.
                    - Torch: 2 gold, burning for 3 more hours
                    - Rusty Sword: 5 gold
                    - Chest: holds 2 things
                    - Rat
                    Something here is hidden.
                    You take the Rusty Sword (5 gold).
                    You can't take the Rat.
                    There's no Lantern here.
                    You are in the Old Cellar.
                    - Torch: 2 gold, burning for 3 more hours
                    - Chest: holds 2 things
                    - Rat
                    Something here is hidden.
                    In Ayla's bag: Rusty Sword. Worth 5 gold.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    Room room = cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Thing("Old Key", cellar.transform, 1).SetActive(false);

                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Here = room;
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Room? Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Debug.Log($"{name} climbs down into the {Here.name}.");
                            Here.Describe();
                        }
                    }
                    """,
                ExpectedOutput = "Ayla climbs down into the Old Cellar.\nYou are in the Old Cellar.\n- Torch: 2 gold, burning for 3 more hours\n- Rusty Sword: 5 gold\n- Chest: holds 2 things\n- Rat\nSomething here is hidden.\nYou take the Rusty Sword (5 gold).\nYou can't take the Rat.\nThere's no Lantern here.\nYou are in the Old Cellar.\n- Torch: 2 gold, burning for 3 more hours\n- Chest: holds 2 things\n- Rat\nSomething here is hidden.\nIn Ayla's bag: Rusty Sword. Worth 5 gold.",
                MustContain = ["void Take(Transform place, string thingName)", "FindThing(", "SetParent(null)", "Destroy(thing.gameObject)", "_bag.Add("],
                MustNotContain = ["Worth 5", "Rusty Sword (5"],
                Hint = "In Take, use `if (!thing.TryGetComponent(out Item item))` for things that can't be taken. Take it out with `thing.SetParent(null);` before destroying it, so the second description is right in the same frame.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    Room room = cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Thing("Old Key", cellar.transform, 1).SetActive(false);

                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Here = room;
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        private readonly List<string> _bag = [];
                        private int _gold;

                        public Room? Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Debug.Log($"{name} climbs down into the {Here.name}.");
                            Here.Describe();
                            Transform room = Here.transform;
                            Take(room, "Rusty Sword");
                            Take(room, "Rat");
                            Take(room, "Lantern");
                            Here.Describe();
                            Debug.Log($"In {name}'s bag: {string.Join(", ", _bag)}. Worth {_gold} gold.");
                        }

                        private void Take(Transform place, string thingName)
                        {
                            Transform? thing = FindThing(place, thingName);
                            if (thing == null)
                            {
                                Debug.Log($"There's no {thingName} here.");
                                return;
                            }

                            if (!thing.TryGetComponent(out Item item))
                            {
                                Debug.Log($"You can't take the {thing.name}.");
                                return;
                            }

                            thing.SetParent(null);
                            Destroy(thing.gameObject);
                            _bag.Add(thing.name);
                            _gold += item.Gold;
                            Debug.Log($"You take the {thing.name} ({item.Gold} gold).");
                        }

                        private static Transform? FindThing(Transform place, string thingName)
                        {
                            foreach (Transform thing in place)
                            {
                                if (thing.gameObject.activeSelf && thing.name == thingName)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: searching",
                Prompt = """
                    Write `private static void Search(Transform place)`, which switches on everything in the place that's switched off, and says what was found. After the three Takes, Ayla searches the room, then takes the Old Key:

                    ```text
                    Ayla climbs down into the Old Cellar.
                    You are in the Old Cellar.
                    - Torch: 2 gold, burning for 3 more hours
                    - Rusty Sword: 5 gold
                    - Chest: holds 2 things
                    - Rat
                    Something here is hidden.
                    You take the Rusty Sword (5 gold).
                    You can't take the Rat.
                    There's no Lantern here.
                    Searching the dust, you find the Old Key.
                    You take the Old Key (1 gold).
                    You are in the Old Cellar.
                    - Torch: 2 gold, burning for 3 more hours
                    - Chest: holds 2 things
                    - Rat
                    In Ayla's bag: Rusty Sword, Old Key. Worth 6 gold.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    Room room = cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Thing("Old Key", cellar.transform, 1).SetActive(false);

                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Here = room;
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        private readonly List<string> _bag = [];
                        private int _gold;

                        public Room? Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Debug.Log($"{name} climbs down into the {Here.name}.");
                            Here.Describe();
                            Transform room = Here.transform;
                            Take(room, "Rusty Sword");
                            Take(room, "Rat");
                            Take(room, "Lantern");
                            Here.Describe();
                            Debug.Log($"In {name}'s bag: {string.Join(", ", _bag)}. Worth {_gold} gold.");
                        }

                        private void Take(Transform place, string thingName)
                        {
                            Transform? thing = FindThing(place, thingName);
                            if (thing == null)
                            {
                                Debug.Log($"There's no {thingName} here.");
                                return;
                            }

                            if (!thing.TryGetComponent(out Item item))
                            {
                                Debug.Log($"You can't take the {thing.name}.");
                                return;
                            }

                            thing.SetParent(null);
                            Destroy(thing.gameObject);
                            _bag.Add(thing.name);
                            _gold += item.Gold;
                            Debug.Log($"You take the {thing.name} ({item.Gold} gold).");
                        }

                        private static Transform? FindThing(Transform place, string thingName)
                        {
                            foreach (Transform thing in place)
                            {
                                if (thing.gameObject.activeSelf && thing.name == thingName)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla climbs down into the Old Cellar.\nYou are in the Old Cellar.\n- Torch: 2 gold, burning for 3 more hours\n- Rusty Sword: 5 gold\n- Chest: holds 2 things\n- Rat\nSomething here is hidden.\nYou take the Rusty Sword (5 gold).\nYou can't take the Rat.\nThere's no Lantern here.\nSearching the dust, you find the Old Key.\nYou take the Old Key (1 gold).\nYou are in the Old Cellar.\n- Torch: 2 gold, burning for 3 more hours\n- Chest: holds 2 things\n- Rat\nIn Ayla's bag: Rusty Sword, Old Key. Worth 6 gold.",
                MustContain = ["void Search(Transform place)", "SetActive(true)", "Take(room, \"Old Key\")"],
                MustNotContain = ["Worth 6", "find the Old Key"],
                Hint = "In Search's foreach, `if (!thing.gameObject.activeSelf)`, switch it on and log `Searching the dust, you find the {thing.name}.`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    Room room = cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Thing("Old Key", cellar.transform, 1).SetActive(false);

                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Here = room;
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        private readonly List<string> _bag = [];
                        private int _gold;

                        public Room? Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Debug.Log($"{name} climbs down into the {Here.name}.");
                            Here.Describe();
                            Transform room = Here.transform;
                            Take(room, "Rusty Sword");
                            Take(room, "Rat");
                            Take(room, "Lantern");
                            Search(room);
                            Take(room, "Old Key");
                            Here.Describe();
                            Debug.Log($"In {name}'s bag: {string.Join(", ", _bag)}. Worth {_gold} gold.");
                        }

                        private void Take(Transform place, string thingName)
                        {
                            Transform? thing = FindThing(place, thingName);
                            if (thing == null)
                            {
                                Debug.Log($"There's no {thingName} here.");
                                return;
                            }

                            if (!thing.TryGetComponent(out Item item))
                            {
                                Debug.Log($"You can't take the {thing.name}.");
                                return;
                            }

                            thing.SetParent(null);
                            Destroy(thing.gameObject);
                            _bag.Add(thing.name);
                            _gold += item.Gold;
                            Debug.Log($"You take the {thing.name} ({item.Gold} gold).");
                        }

                        private static void Search(Transform place)
                        {
                            foreach (Transform thing in place)
                            {
                                if (!thing.gameObject.activeSelf)
                                {
                                    thing.gameObject.SetActive(true);
                                    Debug.Log($"Searching the dust, you find the {thing.name}.");
                                }
                            }
                        }

                        private static Transform? FindThing(Transform place, string thingName)
                        {
                            foreach (Transform thing in place)
                            {
                                if (thing.gameObject.activeSelf && thing.name == thingName)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.3.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: emptying the chest",
                Prompt = """
                    Write `private void Empty(Transform place, string containerName)`, which finds the container with FindThing, says it opens it, and takes everything inside. Collect the names of the things inside in a list first, then take each by name: in Unity, taking a child out of a Transform while a foreach goes through it would skip some. After the key, Ayla empties the Chest. This is the finished project:

                    ```text
                    Ayla climbs down into the Old Cellar.
                    You are in the Old Cellar.
                    - Torch: 2 gold, burning for 3 more hours
                    - Rusty Sword: 5 gold
                    - Chest: holds 2 things
                    - Rat
                    Something here is hidden.
                    You take the Rusty Sword (5 gold).
                    You can't take the Rat.
                    There's no Lantern here.
                    Searching the dust, you find the Old Key.
                    You take the Old Key (1 gold).
                    You open the Chest.
                    You take the Silver Ring (12 gold).
                    You take the Healing Potion (4 gold).
                    You are in the Old Cellar.
                    - Torch: 2 gold, burning for 3 more hours
                    - Chest: empty
                    - Rat
                    In Ayla's bag: Rusty Sword, Old Key, Silver Ring, Healing Potion. Worth 22 gold.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    Room room = cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Thing("Old Key", cellar.transform, 1).SetActive(false);

                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Here = room;
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        private readonly List<string> _bag = [];
                        private int _gold;

                        public Room? Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Debug.Log($"{name} climbs down into the {Here.name}.");
                            Here.Describe();
                            Transform room = Here.transform;
                            Take(room, "Rusty Sword");
                            Take(room, "Rat");
                            Take(room, "Lantern");
                            Search(room);
                            Take(room, "Old Key");
                            Here.Describe();
                            Debug.Log($"In {name}'s bag: {string.Join(", ", _bag)}. Worth {_gold} gold.");
                        }

                        private void Take(Transform place, string thingName)
                        {
                            Transform? thing = FindThing(place, thingName);
                            if (thing == null)
                            {
                                Debug.Log($"There's no {thingName} here.");
                                return;
                            }

                            if (!thing.TryGetComponent(out Item item))
                            {
                                Debug.Log($"You can't take the {thing.name}.");
                                return;
                            }

                            thing.SetParent(null);
                            Destroy(thing.gameObject);
                            _bag.Add(thing.name);
                            _gold += item.Gold;
                            Debug.Log($"You take the {thing.name} ({item.Gold} gold).");
                        }

                        private static void Search(Transform place)
                        {
                            foreach (Transform thing in place)
                            {
                                if (!thing.gameObject.activeSelf)
                                {
                                    thing.gameObject.SetActive(true);
                                    Debug.Log($"Searching the dust, you find the {thing.name}.");
                                }
                            }
                        }

                        private static Transform? FindThing(Transform place, string thingName)
                        {
                            foreach (Transform thing in place)
                            {
                                if (thing.gameObject.activeSelf && thing.name == thingName)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla climbs down into the Old Cellar.\nYou are in the Old Cellar.\n- Torch: 2 gold, burning for 3 more hours\n- Rusty Sword: 5 gold\n- Chest: holds 2 things\n- Rat\nSomething here is hidden.\nYou take the Rusty Sword (5 gold).\nYou can't take the Rat.\nThere's no Lantern here.\nSearching the dust, you find the Old Key.\nYou take the Old Key (1 gold).\nYou open the Chest.\nYou take the Silver Ring (12 gold).\nYou take the Healing Potion (4 gold).\nYou are in the Old Cellar.\n- Torch: 2 gold, burning for 3 more hours\n- Chest: empty\n- Rat\nIn Ayla's bag: Rusty Sword, Old Key, Silver Ring, Healing Potion. Worth 22 gold.",
                MustContain = ["void Empty(Transform place, string containerName)", "Take(container", "Empty(room, \"Chest\")"],
                MustNotContain = ["Worth 22", "Silver Ring (12"],
                Hint = "A List<string> filled in a foreach over the container, then a second foreach over the list that calls `Take(container, thingName)`.",
                Solution = """
                    using Sharpen.Engine;

                    // Emberfall: the room and everything in it
                    GameObject cellar = new GameObject("Old Cellar");
                    Room room = cellar.AddComponent<Room>();
                    GameObject torch = Thing("Torch", cellar.transform, 2);
                    torch.AddComponent<Flame>();
                    Thing("Rusty Sword", cellar.transform, 5);
                    GameObject chest = Thing("Chest", cellar.transform, 0);
                    chest.AddComponent<Container>();
                    Thing("Silver Ring", chest.transform, 12);
                    Thing("Healing Potion", chest.transform, 4);
                    Thing("Rat", cellar.transform, 0);
                    Thing("Old Key", cellar.transform, 1).SetActive(false);

                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Here = room;
                    Application.Run();

                    GameObject Thing(string thingName, Transform parent, int gold)
                    {
                        GameObject thing = new GameObject(thingName);
                        thing.transform.SetParent(parent);
                        if (gold > 0)
                        {
                            thing.AddComponent<Item>().Gold = gold;
                        }

                        return thing;
                    }

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>()!.Hours} more hours";
                    }

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = [];
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        private readonly List<string> _bag = [];
                        private int _gold;

                        public Room? Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Debug.Log($"{name} climbs down into the {Here.name}.");
                            Here.Describe();
                            Transform room = Here.transform;
                            Take(room, "Rusty Sword");
                            Take(room, "Rat");
                            Take(room, "Lantern");
                            Search(room);
                            Take(room, "Old Key");
                            Empty(room, "Chest");
                            Here.Describe();
                            Debug.Log($"In {name}'s bag: {string.Join(", ", _bag)}. Worth {_gold} gold.");
                        }

                        private void Take(Transform place, string thingName)
                        {
                            Transform? thing = FindThing(place, thingName);
                            if (thing == null)
                            {
                                Debug.Log($"There's no {thingName} here.");
                                return;
                            }

                            if (!thing.TryGetComponent(out Item item))
                            {
                                Debug.Log($"You can't take the {thing.name}.");
                                return;
                            }

                            thing.SetParent(null);
                            Destroy(thing.gameObject);
                            _bag.Add(thing.name);
                            _gold += item.Gold;
                            Debug.Log($"You take the {thing.name} ({item.Gold} gold).");
                        }

                        private static void Search(Transform place)
                        {
                            foreach (Transform thing in place)
                            {
                                if (!thing.gameObject.activeSelf)
                                {
                                    thing.gameObject.SetActive(true);
                                    Debug.Log($"Searching the dust, you find the {thing.name}.");
                                }
                            }
                        }

                        private void Empty(Transform place, string containerName)
                        {
                            Transform? container = FindThing(place, containerName);
                            if (container == null)
                            {
                                Debug.Log($"There's no {containerName} here.");
                                return;
                            }

                            Debug.Log($"You open the {container.name}.");
                            List<string> inside = [];
                            foreach (Transform thing in container)
                            {
                                inside.Add(thing.name);
                            }

                            foreach (string thingName in inside)
                            {
                                Take(container, thingName);
                            }
                        }

                        private static Transform? FindThing(Transform place, string thingName)
                        {
                            foreach (Transform thing in place)
                            {
                                if (thing.gameObject.activeSelf && thing.name == thingName)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }
                    }
                    """,
            },

        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.3.10.pc1",
                Title = "The cellar's parts",
                Steps = """
                    1. Open Emberfall from Unity Hub. In the Project window, click Assets.
                    2. Make four MonoBehaviour Scripts, Item, Fuel, Flame and Container, and give each the code below. They're your step 8 classes, as Unity has them: with nullable reference types off, Flame's GetComponent needs no !.
                    3. Save each, switch to Unity, and check the Console window has no red errors.

                    ```
                    using UnityEngine;

                    public class Item : MonoBehaviour
                    {
                        public int Gold { get; set; }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Fuel : MonoBehaviour
                    {
                        public int Hours { get; set; } = 3;
                    }
                    ```

                    ```
                    using UnityEngine;

                    [RequireComponent(typeof(Fuel))]
                    public class Flame : MonoBehaviour
                    {
                        public string Describe() => $"burning for {GetComponent<Fuel>().Hours} more hours";
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Container : MonoBehaviour
                    {
                        public string Describe() => transform.childCount == 0 ? "empty" : $"holds {transform.childCount} things";
                    }
                    ```
                    """,
                Expected = """
                    Assets holds Item, Fuel, Flame and Container, beside Startup and the Scenes folder, and the Console window has no red errors.
                    """,
                Troubleshooting = """
                    - A script is called NewMonoBehaviourScript: rename the file, and make the class name inside match it.
                    - A red error in Flame about Fuel: Fuel.cs is missing or misnamed. Make it first; Flame needs it.
                    - You made them in Practice: close it, open Emberfall, and make them there.
                    """,
            },
            new PcTask
            {
                Id = "5.3.10.pc2",
                Title = "The room, the hero and the builder",
                Steps = """
                    1. Make three more MonoBehaviour Scripts in Assets, Room, Hero and CellarBuilder, with the code below.
                    2. Room and Hero use List, so they start with `using System.Collections.Generic;`: Unity has no implicit usings (lesson 1.18.6). The lists are made the older way, for Unity 6, and nothing is marked with ?.
                    3. CellarBuilder does what your phone's set-up lines did: until unit 5.5, properties such as Here and Gold can't be set in the Inspector, so a script sets them.
                    4. Save all three, switch to Unity, and check the Console window has no red errors.

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            int hidden = 0;
                            foreach (Transform thing in transform)
                            {
                                if (thing.gameObject.activeSelf)
                                {
                                    Debug.Log($"- {Line(thing)}");
                                }
                                else
                                {
                                    hidden++;
                                }
                            }

                            if (hidden > 0)
                            {
                                Debug.Log("Something here is hidden.");
                            }
                        }

                        private static string Line(Transform thing)
                        {
                            List<string> parts = new List<string>();
                            if (thing.TryGetComponent(out Item item))
                            {
                                parts.Add($"{item.Gold} gold");
                            }

                            if (thing.TryGetComponent(out Flame flame))
                            {
                                parts.Add(flame.Describe());
                            }

                            if (thing.TryGetComponent(out Container container))
                            {
                                parts.Add(container.Describe());
                            }

                            return parts.Count == 0 ? thing.name : $"{thing.name}: {string.Join(", ", parts)}";
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using UnityEngine;

                    public class Hero : MonoBehaviour
                    {
                        private readonly List<string> _bag = new List<string>();
                        private int _gold;

                        public Room Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Debug.Log($"{name} climbs down into the {Here.name}.");
                            Here.Describe();
                            Transform room = Here.transform;
                            Take(room, "Rusty Sword");
                            Take(room, "Rat");
                            Take(room, "Lantern");
                            Search(room);
                            Take(room, "Old Key");
                            Empty(room, "Chest");
                            Here.Describe();
                            Debug.Log($"In {name}'s bag: {string.Join(", ", _bag)}. Worth {_gold} gold.");
                        }

                        private void Take(Transform place, string thingName)
                        {
                            Transform thing = FindThing(place, thingName);
                            if (thing == null)
                            {
                                Debug.Log($"There's no {thingName} here.");
                                return;
                            }

                            if (!thing.TryGetComponent(out Item item))
                            {
                                Debug.Log($"You can't take the {thing.name}.");
                                return;
                            }

                            thing.SetParent(null);
                            Destroy(thing.gameObject);
                            _bag.Add(thing.name);
                            _gold += item.Gold;
                            Debug.Log($"You take the {thing.name} ({item.Gold} gold).");
                        }

                        private static void Search(Transform place)
                        {
                            foreach (Transform thing in place)
                            {
                                if (!thing.gameObject.activeSelf)
                                {
                                    thing.gameObject.SetActive(true);
                                    Debug.Log($"Searching the dust, you find the {thing.name}.");
                                }
                            }
                        }

                        private void Empty(Transform place, string containerName)
                        {
                            Transform container = FindThing(place, containerName);
                            if (container == null)
                            {
                                Debug.Log($"There's no {containerName} here.");
                                return;
                            }

                            Debug.Log($"You open the {container.name}.");
                            List<string> inside = new List<string>();
                            foreach (Transform thing in container)
                            {
                                inside.Add(thing.name);
                            }

                            foreach (string thingName in inside)
                            {
                                Take(container, thingName);
                            }
                        }

                        private static Transform FindThing(Transform place, string thingName)
                        {
                            foreach (Transform thing in place)
                            {
                                if (thing.gameObject.activeSelf && thing.name == thingName)
                                {
                                    return thing;
                                }
                            }

                            return null;
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class CellarBuilder : MonoBehaviour
                    {
                        void Start()
                        {
                            GameObject cellar = new GameObject("Old Cellar");
                            Room room = cellar.AddComponent<Room>();
                            GameObject torch = Thing("Torch", cellar.transform, 2);
                            torch.AddComponent<Flame>();
                            Thing("Rusty Sword", cellar.transform, 5);
                            GameObject chest = Thing("Chest", cellar.transform, 0);
                            chest.AddComponent<Container>();
                            Thing("Silver Ring", chest.transform, 12);
                            Thing("Healing Potion", chest.transform, 4);
                            Thing("Rat", cellar.transform, 0);
                            Thing("Old Key", cellar.transform, 1).SetActive(false);

                            Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                            hero.Here = room;
                        }

                        private static GameObject Thing(string thingName, Transform parent, int gold)
                        {
                            GameObject thing = new GameObject(thingName);
                            thing.transform.SetParent(parent);
                            if (gold > 0)
                            {
                                thing.AddComponent<Item>().Gold = gold;
                            }

                            return thing;
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets holds all seven scripts, and the Console window has no red errors.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'List<>' could not be found`: the file is missing `using System.Collections.Generic;` at the top.
                    - An error about `[]` or a collection expression: you copied a line from your phone. Write `new List<string>()`, as above.
                    - An error that Room or Hero can't be found in CellarBuilder: those scripts have an error of their own, or a different class name. Fix the first red error first.
                    """,
            },
            new PcTask
            {
                Id = "5.3.10.pc3",
                Title = "Build the cellar, and play",
                Steps = """
                    1. Open Assets, then Scenes, and make sure FirstScene is open: the Hierarchy's top line says FirstScene.
                    2. Choose GameObject > Create Empty, name the game object Cellar Builder, and add the CellarBuilder script.
                    3. Make sure Clear on Play is on in the Console window. Press Play, and read the Console window.
                    4. While the game plays, open Old Cellar in the Hierarchy, and click Torch to read its Inspector.
                    5. Press Play to stop, and save the scene with Ctrl+S.
                    """,
                Expected = """
                    The Console window shows the twenty lines of the sample run, in order, from `Ayla climbs down into the Old Cellar.` to `In Ayla's bag: Rusty Sword, Old Key, Silver Ring, Healing Potion. Worth 22 gold.` Startup's lines from lesson 5.1.10 come before or after them: Unity doesn't promise which of Startup and CellarBuilder starts first. While playing, the Hierarchy shows Old Cellar holding Torch, Chest and Rat, with Ayla at the top level, and Torch's Inspector lists Transform, Item, Fuel and Flame. After you stop, the cellar and Ayla are gone and Cellar Builder is still there: the cellar is built afresh every time the game plays.
                    """,
                Troubleshooting = """
                    - `Ayla isn't in a room.`: the line `hero.Here = room;` is missing from CellarBuilder.
                    - The second description still lists the Rusty Sword: Take is missing `thing.SetParent(null);` before Destroy.
                    - Only the Silver Ring is taken from the chest: Empty takes the things out inside the foreach over the chest. Collect the names first, as above.
                    - Nothing about the cellar appears: Cellar Builder hasn't got the CellarBuilder script, or it's in a different scene.
                    """,
            },
            new PcTask
            {
                Id = "5.3.10.pc4",
                Title = "Commit the cellar, and push",
                Steps = """
                    1. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    2. Type the commands below, one at a time. Read the second git status before committing.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add the cellar, built from game objects"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The first git status lists `modified:   Assets/Scenes/FirstScene.unity` and, as untracked, the seven new scripts, each with its .meta file. The second lists all fifteen under Changes to be committed. The commit starts with something like `[main 6f1c2ab] Add the cellar, built from game objects`, with your own hash, and says `15 files changed`. git push ends with `main -> main`, and git log --oneline shows the new commit at the top.
                    """,
                Troubleshooting = """
                    - A .cs file is listed without its .meta file: Unity hasn't made it yet. Switch to Unity, wait for it to finish, and add again.
                    - More files are listed, such as files in ProjectSettings: Unity saved a setting. Look at git diff for each; if it's only Unity's own change, it's fine to commit it too.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.3.10.d1",
                Prompt = """
                    Ayla should describe the cellar, but this logs the error `Ayla isn't in a room.` The room is made and Ayla is made, but something is missing between them. Fix it so it logs:

                    ```text
                    You are in the Old Cellar.
                    - Torch
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Old Cellar");
                    Room room = cellar.AddComponent<Room>();
                    new GameObject("Torch").transform.SetParent(cellar.transform);
                    new GameObject("Ayla").AddComponent<Hero>();
                    Application.Run();

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            foreach (Transform thing in transform)
                            {
                                Debug.Log($"- {thing.name}");
                            }
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Room? Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Here.Describe();
                        }
                    }
                    """,
                ExpectedOutput = "You are in the Old Cellar.\n- Torch",
                Hint = "Keep the Hero that AddComponent gives back, and hand it the room before the game plays.",
                Solution = """
                    using Sharpen.Engine;

                    GameObject cellar = new GameObject("Old Cellar");
                    Room room = cellar.AddComponent<Room>();
                    new GameObject("Torch").transform.SetParent(cellar.transform);
                    Hero hero = new GameObject("Ayla").AddComponent<Hero>();
                    hero.Here = room;
                    Application.Run();

                    public class Room : MonoBehaviour
                    {
                        public void Describe()
                        {
                            Debug.Log($"You are in the {name}.");
                            foreach (Transform thing in transform)
                            {
                                Debug.Log($"- {thing.name}");
                            }
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Room? Here { get; set; }

                        void Start()
                        {
                            if (Here == null)
                            {
                                Debug.LogError($"{name} isn't in a room.");
                                return;
                            }

                            Here.Describe();
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does only Hero have a Start in the finished cellar?",
                null,
                ["Unity promises no order between scripts' Starts, so one script calling the others' methods keeps the story in order", "Scripts with Start can't hold data", "Unity allows only one Start per scene", "Room can't have a Start because it has children"],
                0,
                "Room, Item, Flame and Container answer when asked. Hero asks, in the order the story needs."),
            new QuizQuestion(
                "Why does Take call SetParent(null) before Destroy?",
                null,
                ["Destroy waits for the end of the frame, so without it the room would still count the thing in the next description", "Destroy only works on game objects with no parent", "SetParent(null) is what destroys it", "It stops the thing's Start running"],
                0,
                "Taking it out happens at once; the destroying waits for the frame to end."),
            new QuizQuestion(
                "Why does Empty collect the names of the chest's contents before taking them?",
                null,
                ["In Unity, taking children out during a foreach over the Transform makes the loop skip some", "Take can only be called once per frame", "The names change when things are taken", "A foreach can't call methods"],
                0,
                "Unity's loop goes through children by position, and taking one out moves the rest up a place."),
            new QuizQuestion(
                "In Unity, what does the CellarBuilder script stand in for?",
                null,
                ["The phone's set-up lines, since Hero's Here and Item's Gold are properties the Inspector can't set until unit 5.5", "The Play button", "Unity's Hierarchy window", "The Git commit"],
                0,
                "Once unit 5.5 brings serialized fields, the cellar can be built in the Hierarchy and set up in the Inspector."),
            new QuizQuestion(
                "How does Room describe a Flame without knowing what flames are?",
                null,
                ["It asks the Flame with TryGetComponent, and the Flame's Describe says what it is", "It searches the scene for fire", "It reads the game object's name", "It checks the Flame's tag"],
                0,
                "Each component describes itself, so a new kind of part needs only one more TryGetComponent in Line."),
        ],
        RecapCards =
        [
            new RecapCard("5.3.10.c1", "How is a place built from game objects?", "A game object for the place, a child for each thing in it, and components on each thing saying what it is: an Item, a Flame, a Container."),
            new RecapCard("5.3.10.c2", "How do you take a thing and destroy it so counts are right at once?", "thing.SetParent(null), then Destroy(thing.gameObject): taking it out is immediate, destroying waits for the frame's end."),
            new RecapCard("5.3.10.c3", "How do you take every child out of a Transform safely?", "Collect their names (or Transforms) in a list first, then take each one, so the loop isn't going through the children as they move."),
        ],
    };
}
