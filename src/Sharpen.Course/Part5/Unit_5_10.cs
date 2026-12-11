namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.10, Organising a Unity project: giving Emberfall's Unity project an order that lasts, for someone who has
/// finished Parts 1 to 4 and units 5.1 to 5.9. A folder for each kind of asset (Art, Data, Prefabs, Scenes, Scripts),
/// made when its first asset arrives, with assets moved in the Project window so their meta files go with them, and
/// Unity's reserved folder names (Editor, Resources, StreamingAssets, Plugins, Gizmos, Editor Default Resources and the
/// names Unity skips), each said only for what it's for; assembly definitions, made with Assets > Create > Scripting >
/// Assembly Definition, Assembly-CSharp as a predefined assembly, references that go one way, cyclic references, public
/// and internal across assemblies, and Library/ScriptAssemblies; an Emberfall.Rules assembly with No Engine References,
/// referenced by Emberfall.Game, whose rules hand back values, raise events or call an Action rather than log; packages,
/// the Package Manager (Window > Package Management > Package Manager, or Window > Package Manager in Unity 6.0), the
/// Input System, Unity UI with TextMeshPro inside it, the Test Framework, the project manifest, and package assemblies an
/// assembly definition must list; and Part 1 to 4's Damage, Fighter, saves and logger moved into Emberfall.Rules in C# 9
/// against .NET Standard 2.1, as Unity's manual for Unity 6 and the Unity 7 previews lists, with the logger renamed
/// GameLog because UnityEngine has a Logger, and saves as lines of text because the rules can use neither
/// System.Text.Json nor JsonUtility. It ends with Emberfall's folders tidied, a Rules and a Game assembly, the moved rules
/// and a sparring match that uses them, committed to Git.
///
/// Lessons 5.10.1, 5.10.2 and 5.10.4 are practised at the PC; their examples are small models in plain C#, logged with
/// Debug.Log, and the C# side in Sharpen Engine. On the phone a program is one file and one assembly, so assemblies can't
/// be shown there: namespaces, using and public are the part learners write, and the lessons say so. A program that never
/// mentions Sharpen.Engine gets no engine at all, which stands for No Engine References: rules-only programs print with
/// Console.WriteLine, and a rule that calls Debug.Log or Mathf there fails with CS0103, as it would in Unity. Rules live in
/// namespace Emberfall.Rules and are written in C# 9 without nullable annotations, so the same code is good in Unity and
/// on the phone; scripts stay in the global namespace, as Emberfall's are. Lessons 5.10.1 to 5.10.3 and 5.10.5 practise
/// in Practice, which gets the same Emberfall.Rules and Emberfall.Game assemblies as a rehearsal; lesson 5.10.4 only reads
/// Emberfall's packages, installing the Test Framework if it's missing; the project does the real work in Emberfall,
/// copying the rules files from Practice. Folders are made only when they'll hold something, since Git keeps no empty
/// folders. Unity code in PC tasks keeps to C# 9, without nullable annotations, collection expressions or records, and
/// writes the usings Unity needs.
/// </summary>
internal static class Unit_5_10
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        FoldersThatStayTidy(),
        AssemblyDefinitions(),
        AnAssemblyForTheRules(),
        PackagesAndThePackageManager(),
        MovingEmberfallIntoUnity(),
        ProjectEmberfallsProjectTidyAndSplit(),
    ];

    private static LessonContent FoldersThatStayTidy() => new()
    {
        LessonId = "5.10.1",
        Concept = """
            Since unit 5.1, every script you've made for Emberfall has landed at the top of its Assets folder, beside the folders for scenes, prefabs and data. That's nearly thirty scripts in one long list, and finding the one you want means reading them all. It only gets worse as the game grows. This lesson gives every kind of asset a home.

            **Emberfall's plan.** One folder for each kind of asset, at the top of Assets:

            ```text
            Assets
              Art        pictures
              Data       definition assets, such as Data/Monsters
              Prefabs    prefabs
              Scenes     scenes
              Scripts    C# files
            ```

            When a folder grows, group what's inside it by what each thing belongs to. Data already does: Data/Monsters and Data/Channels. Scripts is next: lessons 5.10.2 and 5.10.3 split it into Game and Rules. Sounds will get an Audio folder when the first one arrives.

            **Why you'd want it.** In a tidy project you know where a thing is before you look. A new monster's definition goes in Data/Monsters; a new screen's script goes in Scripts. It keeps git status short enough to read, too.

            Think of an adventurer's pack with pockets: potions in one, maps in another, the knife where your hand expects it. Everything still fits in a pack with no pockets. It just takes longer to find.

            **Move things in Unity, never in File Explorer.** Every asset has a meta file beside it, holding its ID (lesson 5.2.7). Drag an asset into another folder in the Project window, and Unity moves its meta file with it. The ID stays the same, so every scene and prefab that uses the asset still finds it. Move it in File Explorer, and the meta file stays behind: Unity gives the asset a new one, with a new ID, and the links break.

            **Names Unity treats specially.** A **reserved folder name** is a folder name Unity treats in its own way, such as Editor, Resources or StreamingAssets, so it's only for what Unity means by it. Unity's manual lists them:

            - Editor: scripts that add tools to the Unity Editor itself. They're left out of the built game, and a MonoBehaviour in an Editor folder can't be put on a game object. A project can have any number, anywhere in Assets.
            - Resources: assets a script loads by name while the game runs. Everything in a Resources folder is built into the game, used or not, so it makes the game bigger. Any number, anywhere.
            - StreamingAssets: files copied into the built game exactly as they are (lesson 5.7.6). One, at the top of Assets.
            - Plugins: code made outside the project, such as other people's libraries.
            - Gizmos and Editor Default Resources: pictures for icons in the Scene view, and files that Editor tools load. One of each, at the top of Assets.

            Unity also skips some names altogether: a file or folder whose name starts with a dot or ends with ~ isn't imported at all. Emberfall needs none of these yet, so its folders keep ordinary names.

            **The C# side.** A script's folder makes no difference to its code. Scenes find a script by its ID, and Unity finds the class inside it by its name. The exceptions are an Editor folder and, from the next lesson, a folder with an assembly definition in it. Your phone has no Project window, so this lesson's examples are small models of the plan in plain C#, logged with Debug.Log. The real work is at your PC.

            **The rules:**

            1. One folder for each kind of asset at the top of Assets: Art, Data, Prefabs, Scenes and Scripts.
            2. Inside a folder that grows, group things by what they belong to.
            3. Make a folder when its first asset arrives. Git keeps files, not folders, so an empty folder never reaches the repository.
            4. Move, rename and delete assets in Unity's Project window, never in File Explorer.
            5. Use a reserved folder name only for what Unity means by it.
            6. Leave the folders the template and packages made, such as Settings and TextMesh Pro, where they are.

            **Common mistakes:**

            - Moving a script in File Explorer. Its meta file stays behind, and every game object that used it now shows a missing script.
            - Calling a folder Editor because it holds, say, the scripts for a map maker in the game. They're left out of the built game, and Unity won't put them on game objects.
            - Putting assets in Resources just in case. Every one of them is built into the game, whether it's used or not.
            - Keeping old things in a folder called Old~ or .backup. Unity doesn't import it, so nothing in it can be used.
            """,
        UnderTheHood = """
            **What a move changes.** Moving Torch.cs into Scripts changes its path and nothing else. A scene saves the script it uses as the script's guid (lesson 5.2.7), not its path, so the scene file doesn't change at all. In Git, the old path disappears and the new one appears; once you've added both, git status reports each file and its meta file as renamed.

            **Folders have meta files too.** Scripts.meta, beside Scripts, holds the folder's own ID. That's why an empty folder is trouble in Git: Git keeps files, not folders, so the folder's meta file is committed but the folder isn't, and a clone has a meta file for a folder that isn't there. Unity warns about a meta file that has no asset.

            **Why Editor folders work as they do.** Unity compiles the scripts in Editor folders into an assembly of their own, which can use the Editor's own code and is never part of a built game. Lesson 5.10.2 explains assemblies, and how to make your own.

            **Why Resources is used sparingly.** Unity can't tell which Resources assets a script will ask for by name, so it builds them all into the game. An asset a scene or a prefab links to through the Inspector goes into the game only if a scene in the build uses it.
            """,
        Words =
        [
            new GlossaryWord("reserved folder name", "A folder name Unity treats in its own way, such as Editor, Resources or StreamingAssets, so it's only for what Unity means by it."),
        ],
        Examples =
        [
            new WorkedExample(
                "Which folder does it go in?",
                """
                using Sharpen.Engine;

                string[] files = ["Torch.cs", "Cellar.unity", "Monster.prefab", "Cellar Rat.asset", "Map.png"];

                foreach (string file in files)
                {
                    Debug.Log($"Assets/{FolderFor(file)}/{file}");
                }

                string FolderFor(string file) => Path.GetExtension(file) switch
                {
                    ".cs" => "Scripts",
                    ".unity" => "Scenes",
                    ".prefab" => "Prefabs",
                    ".asset" => "Data",
                    ".png" or ".jpg" => "Art",
                    _ => "Unsorted",
                };
                """,
                """
                This prints:

                ```text
                Assets/Scripts/Torch.cs
                Assets/Scenes/Cellar.unity
                Assets/Prefabs/Monster.prefab
                Assets/Data/Cellar Rat.asset
                Assets/Art/Map.png
                ```

                A model of Emberfall's plan, not something Unity runs: you move assets yourself, in the Project window. Path.GetExtension (lesson 4.7.1) gives the end of a file's name, dot and all, and the switch expression (lesson 1.12.2) turns it into a folder: scripts end .cs, scenes .unity, prefabs .prefab, and ScriptableObject assets .asset. Anything the plan doesn't know goes to Unsorted.

                **Try this:** add `"Rain.wav"` to the files. It goes to Unsorted: a sign the plan needs an Audio folder once sounds arrive.
                """),
            new WorkedExample(
                "Names Unity treats specially",
                """
                using Sharpen.Engine;

                string[] folders =
                [
                    "Assets/Scripts/Game",
                    "Assets/Scripts/Editor",
                    "Assets/Data/Resources",
                    "Assets/StreamingAssets",
                    "Assets/Art/Old~",
                ];

                foreach (string folder in folders)
                {
                    Debug.Log($"{folder}: {Meaning(Path.GetFileName(folder))}");
                }

                string Meaning(string name)
                {
                    if (name.StartsWith('.') || name.EndsWith('~'))
                    {
                        return "skipped, never imported";
                    }

                    return name switch
                    {
                        "Editor" => "Editor scripts only, left out of the built game",
                        "Resources" => "loaded by name while the game runs, and all built into the game",
                        "StreamingAssets" => "copied into the built game as it is",
                        "Plugins" => "code made outside the project",
                        _ => "an ordinary folder",
                    };
                }
                """,
                """
                This prints:

                ```text
                Assets/Scripts/Game: an ordinary folder
                Assets/Scripts/Editor: Editor scripts only, left out of the built game
                Assets/Data/Resources: loaded by name while the game runs, and all built into the game
                Assets/StreamingAssets: copied into the built game as it is
                Assets/Art/Old~: skipped, never imported
                ```

                Another model. Path.GetFileName gives the last part of a path, so each folder is judged by its own name, wherever it sits: an Editor folder deep inside Scripts is still an Editor folder. The check for a dot at the start or a ~ at the end comes first, because Unity doesn't look inside such a folder at all.

                **Try this:** add `"Assets/Scripts/.drafts"`. It's skipped too: a name starting with a dot is never imported.
                """),
            new WorkedExample(
                "Moving keeps the ID",
                """
                using Sharpen.Engine;

                Dictionary<string, string> pathOf = new()
                {
                    ["3b5c8e1f9a2d4c6e8f0a1b2c3d4e5f60"] = "Assets/Torch.cs",
                };
                string torchScript = "3b5c8e1f9a2d4c6e8f0a1b2c3d4e5f60";

                Debug.Log($"The scene's torch runs {pathOf[torchScript]}");
                pathOf[torchScript] = "Assets/Scripts/Torch.cs";
                Debug.Log($"After the move, it runs {pathOf[torchScript]}");
                """,
                """
                This prints:

                ```text
                The scene's torch runs Assets/Torch.cs
                After the move, it runs Assets/Scripts/Torch.cs
                ```

                A model of why moving in Unity is safe. The dictionary (lesson 3.2.1) stands for Unity's list of assets: each ID, from a meta file, and the path where that asset is now. The scene keeps only the ID, in torchScript. Moving the script in the Project window changes the path stored under the same ID, so the scene finds it at its new address.

                **Try this:** move it the File Explorer way instead. Replace the line that moves it with two: `pathOf.Remove(torchScript);` and `pathOf["9e8d7c6b5a4f3e2d1c0b9a8f7e6d5c4b"] = "Assets/Scripts/Torch.cs";`, a new ID for the same file. The last line throws a KeyNotFoundException: the scene's ID points at nothing, which is a broken link.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Debug.Log(FolderFor("Gate.cs"));
                Debug.Log(FolderFor("Trap Room.unity"));

                string FolderFor(string file) => Path.GetExtension(file) switch
                {
                    ".cs" => "Scripts",
                    ".unity" => "Scenes",
                    ".prefab" => "Prefabs",
                    _ => "Unsorted",
                };
                """,
                "What does this log?",
                ["Scripts, then Scenes", "Scenes, then Scripts", "Unsorted, twice", "Gate.cs, then Trap Room.unity"],
                0,
                "Path.GetExtension gives .cs for the gate's script and .unity for the scene, and the switch turns each into its folder."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Dictionary<string, string> pathOf = new()
                {
                    ["a1f3"] = "Assets/Fuse.cs",
                };
                string sceneUses = "a1f3";

                pathOf["a1f3"] = "Assets/Scripts/Fuse.cs";
                Debug.Log(pathOf[sceneUses]);
                """,
                "What does this log?",
                ["Assets/Scripts/Fuse.cs", "Assets/Fuse.cs", "a1f3", "Nothing: it throws, because the link is broken"],
                0,
                "The ID stays the same and only its path changes, so looking the ID up finds the script in its new folder. That's a move made in Unity."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string[] names = ["Scripts", "Backup~", ".notes", "Editor"];
                foreach (string name in names)
                {
                    if (name.StartsWith('.') || name.EndsWith('~'))
                    {
                        Debug.Log($"Unity skips {name}");
                    }
                }
                """,
                "How many lines does this log?",
                ["2: for Backup~ and .notes", "1: for Backup~", "3: for Backup~, .notes and Editor", "None"],
                0,
                "A name ending with ~ or starting with a dot is never imported. Editor is a reserved folder name, but Unity doesn't skip it: it treats it in its own way."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.10.1.pc1",
                Title = "A Scripts folder for Practice",
                Steps = """
                    1. Open Practice from Unity Hub. In the Project window, click Assets, and look at what's at the top: folders first, then loose files.
                    2. Right-click Assets, choose Create > Folder, and name it Scripts.
                    3. If any prefabs (blue cube icons) or ScriptableObject assets are lying loose at the top of Assets, make a Prefabs or Data folder for them, if there isn't one yet, and drag each into its folder.
                    """,
                Expected = """
                    Assets holds a new Scripts folder, beside Scenes and the other folders Practice already had from earlier lessons, such as Prefabs and StreamingAssets, and TextMesh Pro if you imported TMP Essentials. No prefab or data asset is loose at the top any more.
                    """,
                Troubleshooting = """
                    - The new folder appeared inside another folder: that folder was selected. Drag Scripts onto Assets in the folder list on the left.
                    - The name has a typo: click the folder, press F2, type the name again and press Enter.
                    - Unity opened the prefab, or made a copy in the scene: you dropped it on the Hierarchy. Drag it onto the folder in the Project window instead, and delete any copy from the Hierarchy.
                    """,
            },
            new PcTask
            {
                Id = "5.10.1.pc2",
                Title = "Move the scripts, the Unity way",
                Steps = """
                    1. Click Assets. In the right-hand side of the Project window, click the first script: a file with the C# icon. Hold Shift and click the last script, so everything between them is selected.
                    2. If anything that isn't a script got selected, such as a scene or a prefab, hold Ctrl and click it to leave it out.
                    3. Drag the selection onto the Scripts folder, and check the Console window for red errors.
                    4. Open Assets/Scenes and double-click Buttons, the scene from lesson 5.9.3. Press Play, click inside the Game view, and click Rest or press R a couple of times. Then stop.
                    5. Right-click Scripts, choose Show in Explorer, and open the Scripts folder in File Explorer.
                    """,
                Expected = """
                    The top of Assets holds folders and no scripts; Scripts holds them all. The Console window has no red errors, and Buttons plays exactly as before: Rest still heals, though Campfire.cs has moved. In File Explorer, every script in Scripts has its meta file beside it, such as Campfire.cs and Campfire.cs.meta.
                    """,
                Troubleshooting = """
                    - The selection took folders too: start the Shift-click from the first file after the folders, or Ctrl-click each folder to leave it out.
                    - A component shows as a missing script in the Inspector: that script was moved or renamed outside Unity at some point. Close Unity, put the .cs file and its .meta file back together in File Explorer, and open Practice again.
                    - Practice has no Buttons scene: play any scene from an earlier lesson whose game objects have scripts.
                    """,
            },
            new PcTask
            {
                Id = "5.10.1.pc3",
                Title = "A folder called Editor",
                Steps = """
                    1. Right-click Scripts, choose Create > Folder, and name it Editor.
                    2. Click Editor, choose Assets > Create > Scripting > MonoBehaviour Script, and name it WatchBell. Give it the code below, save it, and switch to Unity.
                    3. Open the Buttons scene. Choose GameObject > Create Empty, name it Bell, and drag WatchBell from the Project window onto Bell in the Hierarchy.
                    4. Drag WatchBell out of Editor and onto Scripts. Drag it onto Bell again, press Play, read the Console window, and stop.
                    5. Delete Bell from the Hierarchy and save the scene. In the Project window, delete WatchBell and the empty Editor folder.

                    ```
                    using UnityEngine;

                    public class WatchBell : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The watch bell rings.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    In step 3, Unity won't add the script: a message says it's an editor script, which has to be outside the Editor folder to go on a game object. In step 4, Bell takes it, and playing logs `The watch bell rings.` Afterwards, Scripts holds no Editor folder and no WatchBell.
                    """,
                Troubleshooting = """
                    - Unity added WatchBell in step 3: the folder isn't called Editor exactly, with a capital E. The name is all that matters. Rename it and try again.
                    - A red error about WatchBell: the code wasn't pasted in full. Check it against the box, and save again.
                    - Unity asks whether to delete: click Delete. Deleting in the Project window takes the meta file too.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "Why move a script in Unity's Project window rather than in File Explorer?",
                null,
                ["Unity moves its meta file with it, so its ID, and every link to it, stays the same", "File Explorer can't move .cs files", "Unity runs faster when scripts are moved in it", "Git can only see moves made in Unity"],
                0,
                "Scenes and prefabs point at an asset by the ID in its meta file. Moved without it, the asset gets a new ID and the links break."),
            new QuizQuestion(
                "What's special about a folder called Editor?",
                null,
                ["Its scripts are for the Editor only: they're left out of the built game and can't go on game objects", "Only the Editor can open it", "Unity skips it when importing", "It must be at the top of Assets"],
                0,
                "Editor is a reserved folder name. Any number of Editor folders can be anywhere in Assets, and all of them work this way."),
            new QuizQuestion(
                "Why use a Resources folder sparingly?",
                null,
                ["Everything in it is built into the game, used or not", "Unity can't read it while the game runs", "Its assets lose their meta files", "Only one script can use it"],
                0,
                "Unity can't tell which assets a script will ask for by name, so it builds them all in. Linked assets only go in when a scene uses them."),
            new QuizQuestion(
                "In Emberfall's plan, where does a new monster's definition asset go?",
                null,
                ["Data/Monsters", "Prefabs", "Scripts", "Resources"],
                0,
                "Definition assets live in Data, grouped by what they describe, as lesson 5.7.8 began."),
            new QuizQuestion(
                "Why make a folder only when its first asset arrives?",
                null,
                ["Git keeps files, not folders, so an empty folder never reaches the repository, though its meta file does", "Unity deletes empty folders", "Empty folders slow Unity down", "A folder can't be renamed once it's empty"],
                0,
                "A clone then has a meta file for a folder that isn't there, and Unity warns about it. A folder with something in it causes no trouble."),
        ],
        RecapCards =
        [
            new RecapCard("5.10.1.c1", "What are Emberfall's folders at the top of Assets?", "Art, Data, Prefabs, Scenes and Scripts: one for each kind of asset, grouped inside by what things belong to as they grow."),
            new RecapCard("5.10.1.c2", "Where do you move, rename and delete assets?", "In Unity's Project window, so each asset's meta file goes with it and its ID, and every link to it, stays the same."),
            new RecapCard("5.10.1.c3", "What is a reserved folder name?", "A folder name Unity treats in its own way, such as Editor, Resources or StreamingAssets, so it's only for what Unity means by it."),
            new RecapCard("5.10.1.c4", "Which names does Unity skip altogether?", "Files and folders whose names start with a dot or end with ~: they're never imported."),
        ],
    };

    private static LessonContent AssemblyDefinitions() => new()
    {
        LessonId = "5.10.2",
        Concept = """
            Every script you've written in Unity has ended up in one assembly (lesson 1.18.1): Unity compiles almost all of a project's scripts into a single file, Assembly-CSharp.dll. That's a **predefined assembly**: one Unity makes by itself, for scripts that aren't in an assembly definition's folder. It's fine while a project is small. Emberfall won't stay small.

            An **assembly definition** is an asset ending .asmdef that makes the scripts in its folder an assembly of their own, with a name and the assemblies it may use. Put one called Emberfall.Rules in Assets/Scripts/Rules, and every script in Rules, and in the folders inside it, is compiled into Emberfall.Rules.dll instead.

            **Why you'd want it.** Two reasons, and a bonus.

            1. Quicker compiles. With one assembly, Unity's manual says, every change to one script means compiling all the others again. With several, Unity rebuilds only the assembly you changed and the assemblies that use it. Change a menu's script, and the rules aren't compiled again.
            2. Dependencies that only go one way. An assembly can use another only if it lists it among its references. If Emberfall.Game lists Emberfall.Rules, the game's scripts can use the rules, but the rules can't use the game, so nothing you change in Game can break them. Unity refuses a **cyclic reference**: two assemblies that each use the other, directly or through others.
            3. The bonus: internal (lesson 2.16.6) means something now. An internal type can be used anywhere in its own assembly, and nowhere else.

            Think of an inn's kitchen and its common room. Orders go from the common room to the kitchen, never the other way: the cook doesn't need to know who's sitting where. So you can move every table in the common room and the kitchen never notices.

            **The C# side:**

            ```
            using Sharpen.Engine;
            using Emberfall.Rules;

            new GameObject("Marta's Stall").AddComponent<MarketStall>();
            Application.Run();

            public class MarketStall : MonoBehaviour
            {
                private readonly PriceList _prices = new PriceList(25);

                void Start()
                {
                    Debug.Log($"{name}: a lantern costs {_prices.PriceOf(10)} gold.");
                }
            }

            namespace Emberfall.Rules
            {
                public class PriceList
                {
                    private readonly int _markup;

                    public PriceList(int markup)
                    {
                        _markup = markup;
                    }

                    public int PriceOf(int value) => value + value * _markup / 100;
                }
            }
            ```

            ```text
            Marta's Stall: a lantern costs 12 gold.
            ```

            **Piece by piece:**

            - PriceList is in namespace Emberfall.Rules. In Unity, its file sits in Assets/Scripts/Rules, beside Emberfall.Rules.asmdef.
            - It's public, so another assembly may use it. Internal would keep it inside Emberfall.Rules.
            - MarketStall is a script in Assets/Scripts/Game, beside Emberfall.Game.asmdef, which lists Emberfall.Rules among its references.
            - `using Emberfall.Rules;` lets MarketStall write PriceList rather than Emberfall.Rules.PriceList. Without the reference in Unity, this line doesn't compile.

            On your phone, a program is one file compiled into one assembly, so there are no assembly definitions to make. The namespace, the using and public are the part you write; the references are Unity's part, set at your PC.

            **Making one in Unity.** In the Project window, click the folder, choose Assets > Create > Scripting > Assembly Definition, and name it after the assembly, such as Emberfall.Rules. Click it, and the Inspector shows its Name; General Options, such as Auto Referenced; and Assembly Definition References, a list with + and − buttons. A change counts once you click Apply, at the bottom.

            ```text
            Assets/Scripts/Rules/Emberfall.Rules.asmdef
            Assets/Scripts/Rules/PriceList.cs
            Assets/Scripts/Game/Emberfall.Game.asmdef    references Emberfall.Rules
            Assets/Scripts/Game/MarketStall.cs
            ```

            **Scripts with no assembly definition.** They stay in Assembly-CSharp. It can use your assemblies, because Auto Referenced is ticked on them, but your assemblies can't use Assembly-CSharp. So once some of a project's scripts have assemblies of their own, the rest should too: lesson 5.10.6 gives every Emberfall script one.

            **The rules:**

            1. An assembly definition takes in every script in its folder and the folders inside it, except those with an assembly definition of their own.
            2. Name an assembly as you'd name a namespace, starting with the game: Emberfall.Rules, Emberfall.Game. Each name must be unique in the project.
            3. To use another assembly's types, list it under Assembly Definition References, click Apply, and make sure the types are public.
            4. References go one way. Draw them as arrows, and never close a circle.
            5. Assembly-CSharp can use your assemblies; your assemblies can't use it.

            **Common mistakes:**

            - Forgetting the reference: **CS0246**, The type or namespace name 'Emberfall' could not be found (are you missing a using directive or an assembly reference?).
            - Leaving a type internal: **CS0122**, 'PriceList' is inaccessible due to its protection level.
            - Two assemblies that list each other: a red error that starts `Assembly with cyclic references detected`, and nothing compiles until you take one away.
            - Changing a reference and not clicking Apply. Nothing changes until you do.
            - An assembly definition in a folder with an Editor folder inside it. Unity's manual warns that the Editor scripts then go into your assembly, where they don't belong.
            """,
        UnderTheHood = """
            **Where the assemblies go.** Unity compiles each assembly into a .dll in the project's Library/ScriptAssemblies folder: Assembly-CSharp.dll, and one for each assembly definition, such as Emberfall.Rules.dll. Library isn't in Git (lesson 5.2.7), because Unity can always build it again.

            **In order.** Unity compiles assemblies in an order it works out from their references, so Emberfall.Rules is ready before Emberfall.Game needs it. You can't choose the order yourself. A circle has no order, which is one reason Unity refuses it.

            **The file.** An .asmdef is a small JSON file (unit 4.8) holding the assembly's name, its references and its settings, and it gets a meta file like any asset. With Use GUIDs ticked, a reference is saved as the other asset's ID, so renaming that asset doesn't break it.

            **Root Namespace.** An assembly definition can name a namespace for its scripts. Rider and Visual Studio then put the new scripts you make in that folder into that namespace for you.

            **Packages are assemblies too.** Unity's own add-ons, such as the Input System, are compiled into assemblies of their own, such as Unity.InputSystem.dll. Lesson 5.10.4 is about them.
            """,
        Words =
        [
            new GlossaryWord("predefined assembly", "An assembly Unity makes by itself for scripts outside any assembly definition's folder, such as Assembly-CSharp."),
            new GlossaryWord("cyclic reference", "Two assemblies that each use the other, directly or through others. Unity refuses to compile them."),
        ],
        Examples =
        [
            new WorkedExample(
                "A stall that uses the rules",
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Marta's Stall").AddComponent<MarketStall>();
                Application.Run();

                public class MarketStall : MonoBehaviour
                {
                    private readonly PriceList _prices = new PriceList(25);

                    void Start()
                    {
                        Debug.Log($"{name}: a lantern costs {_prices.PriceOf(10)} gold.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public class PriceList
                    {
                        private readonly int _markup;

                        public PriceList(int markup)
                        {
                            _markup = markup;
                        }

                        public int PriceOf(int value) => value + value * _markup / 100;
                    }
                }
                """,
                """
                This prints:

                ```text
                Marta's Stall: a lantern costs 12 gold.
                ```

                The rule is plain C# in its own namespace: a lantern worth 10 gold, with a 25 percent markup, costs 10 + 10 × 25 / 100, which is 12 in whole gold. The script makes a PriceList with a field initializer (lesson 5.4.8) and asks it for a price. In Unity the two halves are two files in two folders, compiled into two assemblies, and Emberfall.Game's reference to Emberfall.Rules is what lets the script's using line compile.

                **Try this:** take out `using Emberfall.Rules;`. It fails with **CS0246**: the script can't find PriceList by its short name. In Unity, a missing reference fails the same way.
                """),
            new WorkedExample(
                "What a change makes Unity compile",
                """
                using Sharpen.Engine;

                (string Name, string[] Uses)[] assemblies =
                [
                    ("Emberfall.Rules", []),
                    ("Emberfall.Game", ["Emberfall.Rules"]),
                    ("Emberfall.Tests", ["Emberfall.Rules"]),
                ];

                Changed("Emberfall.Game");
                Changed("Emberfall.Rules");

                void Changed(string changed)
                {
                    List<string> compiled = [changed];
                    foreach ((string Name, string[] Uses) assembly in assemblies)
                    {
                        if (assembly.Uses.Contains(changed))
                        {
                            compiled.Add(assembly.Name);
                        }
                    }

                    Debug.Log($"{changed} changed: compile {string.Join(", ", compiled)}");
                }
                """,
                """
                This prints:

                ```text
                Emberfall.Game changed: compile Emberfall.Game
                Emberfall.Rules changed: compile Emberfall.Rules, Emberfall.Game, Emberfall.Tests
                ```

                A model of what Unity does for you. Each assembly is a tuple of its name and the assemblies it uses. When one changes, it's compiled again, and so is every assembly that uses it. Nothing uses Game, so a change there is compiled alone. Rules is used by both the others, so a change to the rules reaches them too. That's why the rules are the assembly to keep steady.

                **Try this:** add `("Emberfall.Tools", [])` to the array and `Changed("Emberfall.Tools");` under the other two calls. It's compiled alone: nothing uses it. (Unity also compiles the assemblies that use those, all the way along; the model only looks one step.)
                """),
            new WorkedExample(
                "A circle of references",
                """
                using Sharpen.Engine;

                (string Name, string[] Uses)[] assemblies =
                [
                    ("Emberfall.Rules", ["Emberfall.Game"]),
                    ("Emberfall.Game", ["Emberfall.Rules"]),
                    ("Emberfall.Tests", ["Emberfall.Rules"]),
                ];

                foreach ((string Name, string[] Uses) assembly in assemblies)
                {
                    foreach (string used in assembly.Uses)
                    {
                        bool usesBack = assemblies.Any(other => other.Name == used && other.Uses.Contains(assembly.Name));
                        Debug.Log(usesBack ? $"{assembly.Name} and {used} use each other: a cyclic reference." : $"{assembly.Name} uses {used}: fine.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Emberfall.Rules and Emberfall.Game use each other: a cyclic reference.
                Emberfall.Game and Emberfall.Rules use each other: a cyclic reference.
                Emberfall.Tests uses Emberfall.Rules: fine.
                ```

                Someone gave the rules a reference to the game. For each reference, Any (lesson 3.8.6) asks whether the assembly it points at points straight back. Rules and Game do, so neither can be compiled first: Unity would stop with `Assembly with cyclic references detected`. The model only spots circles of two; Unity finds longer ones too.

                **Try this:** change the first line of the array to `("Emberfall.Rules", [])`. Every reference is fine: they all point one way, at the rules.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                (string Name, string[] Uses)[] assemblies =
                [
                    ("Emberfall.Rules", []),
                    ("Emberfall.Game", ["Emberfall.Rules"]),
                    ("Emberfall.Tests", ["Emberfall.Rules"]),
                ];

                List<string> compiled = ["Emberfall.Tests"];
                foreach ((string Name, string[] Uses) assembly in assemblies)
                {
                    if (assembly.Uses.Contains("Emberfall.Tests"))
                    {
                        compiled.Add(assembly.Name);
                    }
                }

                Debug.Log(string.Join(", ", compiled));
                """,
                "Emberfall.Tests has changed. What does this log?",
                ["Emberfall.Tests", "Emberfall.Tests, Emberfall.Rules", "Emberfall.Rules, Emberfall.Game, Emberfall.Tests", "Nothing"],
                0,
                "No assembly uses Emberfall.Tests, so only the tests are compiled again. A change can only reach assemblies that use the one that changed."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Stall").AddComponent<MarketStall>();
                Application.Run();

                public class MarketStall : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log(new PriceList(50).PriceOf(10));
                    }
                }

                namespace Emberfall.Rules
                {
                    internal class PriceList
                    {
                        private readonly int _markup;

                        public PriceList(int markup)
                        {
                            _markup = markup;
                        }

                        public int PriceOf(int value) => value + value * _markup / 100;
                    }
                }
                """,
                "On your phone, what does this log?",
                ["15", "Nothing: CS0122, PriceList is inaccessible due to its protection level", "10", "5"],
                0,
                "On your phone everything is one assembly, so internal hides nothing. In Unity, with PriceList in Emberfall.Rules and MarketStall in Emberfall.Game, it would be CS0122."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.10.2.pc1",
                Title = "Two assemblies of your own",
                Steps = """
                    1. Open Practice. In the Project window, open Scripts, from lesson 5.10.1, and make two folders inside it with Create > Folder: Rules and Game.
                    2. Click Rules. Choose Assets > Create > Scripting > Assembly Definition, type Emberfall.Rules, and press Enter. Click the new asset and look at the Inspector.
                    3. Click Game, and make an Assembly Definition called Emberfall.Game in the same way.
                    4. Click Rules, and make a MonoBehaviour Script called PriceList. Replace everything in it with the first file below: a plain class, not a script.
                    5. Click Game, and make a MonoBehaviour Script called MarketStall with the second file. Save both, switch to Unity, and read the Console window.

                    ```
                    namespace Emberfall.Rules
                    {
                        public class PriceList
                        {
                            private readonly int _markup;

                            public PriceList(int markup)
                            {
                                _markup = markup;
                            }

                            public int PriceOf(int value) => value + value * _markup / 100;
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class MarketStall : MonoBehaviour
                    {
                        private readonly PriceList _prices = new PriceList(25);

                        void Start()
                        {
                            Debug.Log($"{name}: a lantern costs {_prices.PriceOf(10)} gold.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Emberfall.Rules' Inspector shows Name: Emberfall.Rules; General Options with tick boxes such as Auto Referenced, ticked, and No Engine References; and an empty Assembly Definition References list. After step 5, the Console window shows red errors from MarketStall.cs, such as `error CS0246: The type or namespace name 'Emberfall' could not be found (are you missing a using directive or an assembly reference?)`. Emberfall.Game can't see Emberfall.Rules yet.
                    """,
                Troubleshooting = """
                    - The asset is called New Assembly or similar: it was named before you typed. Click it, press F2 and rename it, then set the Name field in the Inspector to match and click Apply.
                    - There are no errors in step 5: one of the scripts is in the wrong folder. PriceList.cs must be beside Emberfall.Rules, and MarketStall.cs beside Emberfall.Game.
                    - A red error in PriceList.cs: Unity's template code is still there, or a brace is missing. Replace everything in the file with the first box.
                    """,
            },
            new PcTask
            {
                Id = "5.10.2.pc2",
                Title = "Add the reference",
                Steps = """
                    1. Click Emberfall.Game. In the Inspector, under Assembly Definition References, click +.
                    2. Drag Emberfall.Rules from the Project window into the new empty slot. (Or click the small circle at the slot's right, and pick Emberfall.Rules from the list.)
                    3. Click Apply, at the bottom of the Inspector, and read the Console window.
                    4. Open Assets/Scenes, right-click an empty part of it, choose Create > Scene (and Scene again, if a smaller menu opens), and name it Market. Open it.
                    5. Make an empty game object called Marta's Stall and add MarketStall to it. Save the scene, press Play, read the Console window, and stop.
                    """,
                Expected = """
                    Emberfall.Game's Assembly Definition References lists Emberfall.Rules, and once you click Apply the red errors go. Playing Market logs `Marta's Stall: a lantern costs 12 gold.`
                    """,
                Troubleshooting = """
                    - The errors stay: Apply wasn't clicked, or the reference went onto Emberfall.Rules instead of Emberfall.Game. Check both lists.
                    - MarketStall isn't offered by Add Component: it hasn't compiled. Fix any red errors first.
                    - A different price: the markup in MarketStall's field isn't 25, or PriceOf's sum differs from the box.
                    """,
            },
            new PcTask
            {
                Id = "5.10.2.pc3",
                Title = "References go one way",
                Steps = """
                    1. Click Emberfall.Rules. Under Assembly Definition References, click +, put Emberfall.Game in the slot, and click Apply. Read the Console window, and try to press Play.
                    2. Click the Emberfall.Game entry in Emberfall.Rules' list, click −, and click Apply.
                    3. In PriceList.cs, change `public class PriceList` to `internal class PriceList`. Save, switch to Unity and read the Console window.
                    4. Change it back to public, and save.
                    """,
                Expected = """
                    In step 1, a red error starts `Assembly with cyclic references detected`, and Unity won't enter Play mode while there are compiler errors. In step 2 the error goes. In step 3, MarketStall.cs gets `error CS0122: 'PriceList' is inaccessible due to its protection level`: internal keeps PriceList inside Emberfall.Rules. In step 4 every error has gone.
                    """,
                Troubleshooting = """
                    - No cyclic error in step 1: Apply wasn't clicked, or Emberfall.Game went into Emberfall.Game's own list. It belongs in Emberfall.Rules' list, for this test only.
                    - The Console window shows no red lines at all: its error filter is off. Click the red icon in its bar.
                    - Errors stay after step 4: check the file says `public class PriceList` again, and that it's saved.
                    """,
            },
            new PcTask
            {
                Id = "5.10.2.pc4",
                Title = "The assemblies Unity built",
                Steps = """
                    1. In the Project window, right-click Assets and choose Show in Explorer.
                    2. In File Explorer, in Practice's folder, open Library, then ScriptAssemblies.
                    """,
                Expected = """
                    A list of .dll files: Assembly-CSharp.dll, Emberfall.Game.dll and Emberfall.Rules.dll, among many others for Unity's packages, such as Unity.InputSystem.dll. Each file is one assembly. Library isn't kept in Git, because Unity builds it again whenever it needs to.
                    """,
                Troubleshooting = """
                    - There's no Library folder: File Explorer opened Assets. Go up one folder, to Practice's own.
                    - There are no Emberfall .dll files: something still has a compiler error. Fix it in Unity, and look again.
                    - Your Unity keeps them somewhere else: type Emberfall.Rules.dll into File Explorer's search box while you're in Library.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is an assembly definition?",
                null,
                ["An asset ending .asmdef that makes the scripts in its folder an assembly of their own, with a name and the assemblies it may use", "A list of every script in the project", "A setting that makes Unity compile faster", "A namespace for Unity scripts"],
                0,
                "Scripts in its folder, and in folders inside it without their own, are compiled into an assembly with the name it gives."),
            new QuizQuestion(
                "Emberfall.Game lists Emberfall.Rules among its references. Which is true?",
                null,
                ["Game's scripts can use the rules' public types, but the rules can't use Game", "Each can use the other", "The rules can use Game, but not the other way", "Neither can use the other until they share a namespace"],
                0,
                "References go one way. Because the rules don't know Game exists, no change to Game can break them."),
            new QuizQuestion(
                "Why do assembly definitions make compiling quicker?",
                null,
                ["Unity rebuilds only the assembly that changed and those that use it, rather than every script", "Smaller files are compiled in parallel", "Assembly definitions turn off checks", "Unity stops compiling scripts in Assembly-CSharp"],
                0,
                "With one assembly, every change compiles everything. Split up, a change to the game's scripts leaves the rules alone."),
            new QuizQuestion(
                "What happens if Emberfall.Rules and Emberfall.Game each list the other?",
                null,
                ["Unity reports cyclic references, and nothing compiles until one is taken away", "Both compile, slowly", "Unity picks one to compile first", "Only the rules compile"],
                0,
                "A circle has no first assembly to compile. References must all point one way."),
            new QuizQuestion(
                "A script with no assembly definition, in Assembly-CSharp, uses a public class in Emberfall.Rules. Does it compile?",
                null,
                ["Yes: Assembly-CSharp uses your assemblies automatically, as Auto Referenced is ticked", "No: it needs a reference that Assembly-CSharp can't have", "Only if the class is internal", "Only in Play mode"],
                0,
                "The predefined assemblies reference every assembly with Auto Referenced ticked. It's the other way round that can't happen: your assemblies can't use Assembly-CSharp."),
        ],
        RecapCards =
        [
            new RecapCard("5.10.2.c1", "What is an assembly definition?", "An asset ending .asmdef that makes the scripts in its folder an assembly of their own, with a name and the assemblies it may use."),
            new RecapCard("5.10.2.c2", "How does one assembly use another's types?", "List the other under Assembly Definition References, click Apply, and make the types public."),
            new RecapCard("5.10.2.c3", "Why split a project into assemblies?", "Quicker compiles, since only the changed assembly and its users are rebuilt, and references that go one way, so the game can't break the rules."),
            new RecapCard("5.10.2.c4", "What is Assembly-CSharp?", "The predefined assembly Unity makes for scripts outside any assembly definition. It can use your assemblies; yours can't use it."),
        ],
    };

    private static LessonContent AnAssemblyForTheRules() => new()
    {
        LessonId = "5.10.3",
        Concept = """
            Emberfall's rules are the heart of the game: how much a blow takes off, how much a night's rest gives back, what a lantern costs. None of that needs Unity. A sword's damage is the same sum whether it's shown on a screen, checked by a test or worked out in your head.

            So Emberfall.Rules gets one more setting. In its Inspector, under General Options, tick No Engine References and click Apply. Unity's manual says that then Unity doesn't add references to UnityEngine or UnityEditor when it compiles the assembly. The rules can still use all of C# and .NET's library: Math, List, Dictionary, string methods, exceptions, events. But nothing from Unity: no Debug.Log, no MonoBehaviour, no Mathf, no Time. Write one by mistake, and the compiler stops you at once.

            Emberfall.Game references Emberfall.Rules, as in lesson 5.10.2, so the scripts use the rules. The rules reference nothing of yours, and now can't reach Unity either.

            **Why you'd want it.** Rules that can't use Unity can be written and tested anywhere: on your phone, in a test that needs no scene (unit 5.11), and in Unity unchanged. The screens can be rebuilt from scratch without touching a single rule. And a slip such as a Debug.Log in the damage sums is caught by the compiler the moment you make it, not found months later.

            Think of a rulebook and a game table. The rulebook says what a sword does; it doesn't care whether you play at a kitchen table, on a train or on a phone. The table holds the dice, the counters and the players, and looks things up in the rulebook. Scripts are the table.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            Console.WriteLine($"Ayla rests: {Healing.AfterRest(12, 50)} of 50.");
            Console.WriteLine($"Brom rests: {Healing.AfterRest(41, 60)} of 60.");

            namespace Emberfall.Rules
            {
                public static class Healing
                {
                    public static int AfterRest(int health, int max) => Math.Min(max, health + max * 25 / 100);
                }
            }
            ```

            ```text
            Ayla rests: 24 of 50.
            Brom rests: 56 of 60.
            ```

            **Piece by piece:**

            - There's no `using Sharpen.Engine;` anywhere, so Sharpen doesn't put its engine in at all: the program is plain C#. That's your phone's No Engine References. Had the rule called Debug.Log, the compiler would stop with **CS0103**, as Unity's would.
            - AfterRest is a rule: given the health now and the most there can be, it gives back the health after a rest, a quarter of the most more, but never over it. It works the answer out and hands it back. It doesn't print anything.
            - The top-level statements play the table's part: they call the rule and print what it gives back.

            **Then add the table.** The same Healing, used by a script:

            ```
            public class Bedroll : MonoBehaviour
            {
                public int Health { get; set; }
                public int MaxHealth { get; set; }

                void Start()
                {
                    Health = Healing.AfterRest(Health, MaxHealth);
                    Debug.Log($"{name} wakes with {Health} of {MaxHealth} health.");
                }
            }
            ```

            **How rules talk back.** The rules can't log, so they hand things back and let the scripts show them:

            - a value, such as a number or a line of text, which the script logs or puts on a screen;
            - a C# event (unit 3.7) the script listens to;
            - an Action the script hands in, such as `line => Debug.Log(line)`, which the rules call without knowing what it does.

            Use Math rather than Mathf, System.Random rather than Unity's Random, and take any time as a number the script hands in, rather than reading Time.time.

            **On your phone.** A program with rules and scripts is still one assembly, and `using Sharpen.Engine;` at the top of the file reaches into namespace Emberfall.Rules too. Nothing stops the rules using the engine there, so keep the habit yourself: nothing from the engine inside namespace Emberfall.Rules. In Unity, the setting keeps it for you.

            **The rules:**

            1. Tick No Engine References on Emberfall.Rules, and click Apply.
            2. Emberfall.Game lists Emberfall.Rules; Emberfall.Rules lists nothing of yours.
            3. The rules use only C# and .NET: Math rather than Mathf, System.Random rather than Random, and times handed in rather than Time.
            4. The rules hand back values, raise events or call an Action they're given. The scripts do the logging and the showing.
            5. Anything that needs a game object, a frame or the Inspector stays in a script.

            **Common mistakes:**

            - Logging from the rules. In a program with no engine, it's **CS0103**, The name 'Debug' does not exist in the current context. In Unity, a rules file with `using UnityEngine;` gets **CS0246**, The type or namespace name 'UnityEngine' could not be found.
            - Mathf or Time in the rules: **CS0103** the same way. Use Math, and a number from the script. Random.Range fails too, with **CS0117**: in the rules, Random means .NET's System.Random, which has no Range.
            - A MonoBehaviour among the rules: **CS0246**, The type or namespace name 'MonoBehaviour' could not be found. Scripts go in Game.
            - A script without `using Emberfall.Rules;`: **CS0103**, The name 'Healing' does not exist in the current context.
            """,
        UnderTheHood = """
            **What the setting changes.** In the .asmdef file it's `"noEngineReferences": true`. When Unity compiles the assembly, it hands the compiler .NET's library and the assemblies you listed, and leaves out the assemblies where Debug, MonoBehaviour and the rest of Unity live. A name the compiler can't find is an error, so Unity can't creep in.

            **Why the phone has no setting.** Sharpen decides whether a program gets its engine by whether the program mentions it at all. A program that never does is compiled as plain C#, which is what this lesson's rules-only programs are.

            **Why it pays later.** Unit 5.11 tests Emberfall's rules in Unity. A test of plain rules needs no scene, no game objects and no frames, so it runs in an instant. Tests of scripts need the game to play.

            **The same code in two places.** Rules you write on your phone run in Unity as they are, with one catch: Unity's C# is older than Sharpen's (lesson 5.1.2). Lesson 5.10.5 moves your rules from Parts 1 to 4 across and deals with it.
            """,
        Examples =
        [
            new WorkedExample(
                "The rules on their own",
                """
                using Emberfall.Rules;

                Console.WriteLine($"Ayla rests: {Healing.AfterRest(12, 50)} of 50.");
                Console.WriteLine($"Brom rests: {Healing.AfterRest(41, 60)} of 60.");

                namespace Emberfall.Rules
                {
                    public static class Healing
                    {
                        public static int AfterRest(int health, int max) => Math.Min(max, health + max * 25 / 100);
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla rests: 24 of 50.
                Brom rests: 56 of 60.
                ```

                No engine: just a rule in namespace Emberfall.Rules and two lines that use it. A quarter of Ayla's 50 is 12, so 12 health becomes 24. A quarter of Brom's 60 is 15, so 41 becomes 56. Math.Min keeps the answer at or under the most. Emberfall's design has a rest give back 20 to 30 percent; a quarter sits in the middle.

                **Try this:** call `Healing.AfterRest(55, 60)`. A quarter more would be 70, so Math.Min gives 60.
                """),
            new WorkedExample(
                "A script uses the rule",
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                Bedroll bedroll = new GameObject("Ayla").AddComponent<Bedroll>();
                bedroll.Health = 12;
                bedroll.MaxHealth = 50;
                Application.Run();

                public class Bedroll : MonoBehaviour
                {
                    public int Health { get; set; }
                    public int MaxHealth { get; set; }

                    void Start()
                    {
                        Health = Healing.AfterRest(Health, MaxHealth);
                        Debug.Log($"{name} wakes with {Health} of {MaxHealth} health.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Healing
                    {
                        public static int AfterRest(int health, int max) => Math.Min(max, health + max * 25 / 100);
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla wakes with 24 of 50 health.
                ```

                The rule is exactly as before, word for word. The script is the table: it holds Ayla's numbers, set by the set-up lines as the Inspector would set them, asks the rule, and logs the answer. In Unity, Healing.cs is in Assets/Scripts/Rules and Bedroll.cs in Assets/Scripts/Game, and Emberfall.Game's reference to Emberfall.Rules joins them.

                **Try this:** set MaxHealth to 80. A quarter is 20, so Ayla wakes with 32 of 80.
                """),
            new WorkedExample(
                "Rules that hand back words",
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Practice Yard").AddComponent<Yard>();
                Application.Run();

                public class Yard : MonoBehaviour
                {
                    private readonly Dummy _dummy = new Dummy("straw dummy", 20);

                    void Start()
                    {
                        Debug.Log(_dummy.Hit(8));
                        Debug.Log(_dummy.Hit(15));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Dummy
                    {
                        private readonly string _name;
                        private int _health;

                        public Dummy(string name, int health)
                        {
                            _name = name;
                            _health = health;
                        }

                        public string Hit(int damage)
                        {
                            _health = Math.Max(0, _health - damage);
                            return _health == 0 ? $"The {_name} falls apart." : $"The {_name} takes {damage}: {_health} left.";
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                The straw dummy takes 8: 12 left.
                The straw dummy falls apart.
                ```

                The dummy's rules decide what happened and say it in words, but don't say it to anyone: Hit gives the line back. The script decides where it goes, here the Console, and in unit 5.9's screens, a scrolling log. The rules would read the same on either.

                **Try this:** hit the dummy for 30 the first time. It falls apart at once, and the second hit says the same.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Console.WriteLine(Healing.AfterRest(30, 60));

                namespace Emberfall.Rules
                {
                    public static class Healing
                    {
                        public static int AfterRest(int health, int max) => Mathf.Min(max, health + max / 4);
                    }
                }
                """,
                "What happens?",
                ["It doesn't compile: CS0103, The name 'Mathf' does not exist in the current context", "It prints 45", "It prints 60", "It compiles, then throws when it runs"],
                0,
                "Mathf is Unity's, and this program has no engine, just as an assembly with No Engine References has no UnityEngine. Math.Min is .NET's, and works anywhere."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Practice Yard").AddComponent<Yard>();
                Application.Run();

                public class Yard : MonoBehaviour
                {
                    private readonly Dummy _dummy = new Dummy("straw dummy", 10);

                    void Start()
                    {
                        _dummy.Hit(4);
                        Debug.Log(_dummy.Hit(4));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Dummy
                    {
                        private readonly string _name;
                        private int _health;

                        public Dummy(string name, int health)
                        {
                            _name = name;
                            _health = health;
                        }

                        public string Hit(int damage)
                        {
                            _health = Math.Max(0, _health - damage);
                            return _health == 0 ? $"The {_name} falls apart." : $"The {_name} takes {damage}: {_health} left.";
                        }
                    }
                }
                """,
                "What does this log?",
                ["The straw dummy takes 4: 2 left.", "Two lines: 6 left, then 2 left", "Nothing: the rules can't log", "The straw dummy falls apart."],
                0,
                "Both hits land, but the first one's line is handed back and dropped. The rules never log, so only what the script logs is shown."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.10.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Finish the rest rule",
                Prompt = """
                    This program is the rules on their own, with no engine. Finish AfterRest: a rest adds a quarter of max (`max * 25 / 100`) to the health, but never goes over max. Use Math.Min. Then it prints:

                    ```text
                    Brom rests: 45 of 60.
                    Ayla rests: 50 of 50.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    Console.WriteLine($"Brom rests: {Healing.AfterRest(30, 60)} of 60.");
                    Console.WriteLine($"Ayla rests: {Healing.AfterRest(45, 50)} of 50.");

                    namespace Emberfall.Rules
                    {
                        public static class Healing
                        {
                            // A rest gives back a quarter of the most health there can be, but never more than that most.
                            public static int AfterRest(int health, int max) => health;
                        }
                    }
                    """,
                ExpectedOutput = "Brom rests: 45 of 60.\nAyla rests: 50 of 50.",
                MustContain = ["Math.Min("],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Work out health + max * 25 / 100, then let Math.Min pick the smaller of that and max.",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"Brom rests: {Healing.AfterRest(30, 60)} of 60.");
                    Console.WriteLine($"Ayla rests: {Healing.AfterRest(45, 50)} of 50.");

                    namespace Emberfall.Rules
                    {
                        public static class Healing
                        {
                            // A rest gives back a quarter of the most health there can be, but never more than that most.
                            public static int AfterRest(int health, int max) => Math.Min(max, health + max * 25 / 100);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Shares of the loot",
                Prompt = """
                    Write a program with no engine. In namespace Emberfall.Rules, write `public static class Loot` with two rules: `ShareOf(int gold, int heroes)`, each hero's share in whole gold, and `LeftOver(int gold, int heroes)`, what's left after sharing. The top-level statements use them for 47 gold and 3 heroes, and print:

                    ```text
                    47 gold between 3 heroes: 15 each, 2 left over.
                    ```
                    """,
                ExpectedOutput = "47 gold between 3 heroes: 15 each, 2 left over.",
                MustContain = ["namespace Emberfall.Rules", "public static class Loot", "Loot.ShareOf(", "Loot.LeftOver("],
                MustNotContain = ["Sharpen.Engine", "15 each", "2 left"],
                Hint = "Whole-number division gives the share, and % (lesson 1.10.1) gives what's left over. Keep 47 and 3 in variables, and put them in the line with $\"...\".",
                Solution = """
                    using Emberfall.Rules;

                    int gold = 47;
                    int heroes = 3;
                    Console.WriteLine($"{gold} gold between {heroes} heroes: {Loot.ShareOf(gold, heroes)} each, {Loot.LeftOver(gold, heroes)} left over.");

                    namespace Emberfall.Rules
                    {
                        public static class Loot
                        {
                            public static int ShareOf(int gold, int heroes) => gold / heroes;

                            public static int LeftOver(int gold, int heroes) => gold % heroes;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Health from the rulebook",
                Prompt = """
                    Write a program with a rule and a script. In namespace Emberfall.Rules, `public static class HealthRules` has `Max(int level, int vigour)`: Emberfall's 60, plus 14 a level, plus 10 a point of Vigour. A `Hero` script has `Level` and `Vigour` properties, and its Start logs the line below. Put it on a game object called `Ayla`, with level 3 and 4 Vigour:

                    ```text
                    Ayla, level 3 with 4 Vigour, has 142 health.
                    ```
                    """,
                ExpectedOutput = "Ayla, level 3 with 4 Vigour, has 142 health.",
                MustContain = ["namespace Emberfall.Rules", "public static class HealthRules", "HealthRules.Max(", "using Emberfall.Rules;", "AddComponent<Hero>()"],
                MustNotContain = ["142"],
                Hint = "Keep what AddComponent gives back, set Level and Vigour on it, then Application.Run. The rule is one line: 60 + level * 14 + vigour * 10.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    Hero ayla = new GameObject("Ayla").AddComponent<Hero>();
                    ayla.Level = 3;
                    ayla.Vigour = 4;
                    Application.Run();

                    public class Hero : MonoBehaviour
                    {
                        public int Level { get; set; }
                        public int Vigour { get; set; }

                        void Start()
                        {
                            Debug.Log($"{name}, level {Level} with {Vigour} Vigour, has {HealthRules.Max(Level, Vigour)} health.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class HealthRules
                        {
                            public static int Max(int level, int vigour) => 60 + level * 14 + vigour * 10;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Hand back the words",
                Prompt = """
                    This works on your phone, but in Unity the rules file wouldn't compile: Debug is Unity's, and Emberfall.Rules has No Engine References. Change Spring so it gives back the line as a `string` instead of logging it, and make the script log what Spring gives back. It still logs:

                    ```text
                    The spiked pit opens under Brom: 12 damage.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Cellar Floor").AddComponent<TrapDoor>();
                    Application.Run();

                    public class TrapDoor : MonoBehaviour
                    {
                        private readonly Trap _trap = new Trap("spiked pit", 12);

                        void Start()
                        {
                            _trap.Spring("Brom");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Trap
                        {
                            private readonly string _name;
                            private readonly int _damage;

                            public Trap(string name, int damage)
                            {
                                _name = name;
                                _damage = damage;
                            }

                            public void Spring(string victim)
                            {
                                Debug.Log($"The {_name} opens under {victim}: {_damage} damage.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The spiked pit opens under Brom: 12 damage.",
                MustContain = ["public string Spring(string victim)", "Debug.Log(_trap.Spring(\"Brom\"));"],
                MustNotContain = ["Debug.Log($\"The {_name}"],
                Hint = "Spring becomes `public string Spring(string victim) => $\"...\";` with the same text. The script's Start logs it: `Debug.Log(_trap.Spring(\"Brom\"));`.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Cellar Floor").AddComponent<TrapDoor>();
                    Application.Run();

                    public class TrapDoor : MonoBehaviour
                    {
                        private readonly Trap _trap = new Trap("spiked pit", 12);

                        void Start()
                        {
                            Debug.Log(_trap.Spring("Brom"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Trap
                        {
                            private readonly string _name;
                            private readonly int _damage;

                            public Trap(string name, int damage)
                            {
                                _name = name;
                                _damage = damage;
                            }

                            public string Spring(string victim) => $"The {_name} opens under {victim}: {_damage} damage.";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a locked chest",
                Prompt = """
                    Without looking back, write a rule and a script. In namespace Emberfall.Rules, `LockedChest` has a constructor taking its difficulty, a get-only `Difficulty` property, and `public bool OpensFor(int skill)`, true when the skill is at least the difficulty. A `Lockpicker` script on a game object called `Brom`, with a `Skill` property set to 7, tries a chest of difficulty 5 and one of difficulty 9:

                    ```text
                    Brom opens the chest (difficulty 5).
                    Brom can't open the chest (difficulty 9).
                    ```
                    """,
                ExpectedOutput = "Brom opens the chest (difficulty 5).\nBrom can't open the chest (difficulty 9).",
                MustContain = ["namespace Emberfall.Rules", "class LockedChest", "public bool OpensFor(int skill)", "using Emberfall.Rules;", "AddComponent<Lockpicker>()"],
                MustNotContain = ["difficulty 5)", "difficulty 9)"],
                Hint = "Give Lockpicker a private method that takes a LockedChest and logs one line or the other, using the chest's Difficulty. Start calls it twice, with new LockedChest(5) and new LockedChest(9).",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    Lockpicker brom = new GameObject("Brom").AddComponent<Lockpicker>();
                    brom.Skill = 7;
                    Application.Run();

                    public class Lockpicker : MonoBehaviour
                    {
                        public int Skill { get; set; }

                        void Start()
                        {
                            Attempt(new LockedChest(5));
                            Attempt(new LockedChest(9));
                        }

                        private void Attempt(LockedChest chest)
                        {
                            if (chest.OpensFor(Skill))
                            {
                                Debug.Log($"{name} opens the chest (difficulty {chest.Difficulty}).");
                            }
                            else
                            {
                                Debug.Log($"{name} can't open the chest (difficulty {chest.Difficulty}).");
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class LockedChest
                        {
                            public LockedChest(int difficulty)
                            {
                                Difficulty = difficulty;
                            }

                            public int Difficulty { get; }

                            public bool OpensFor(int skill) => skill >= Difficulty;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Rules that report through an Action",
                Prompt = """
                    Write a rule that reports without knowing where its words go. In namespace Emberfall.Rules, `Brazier` has a constructor taking its hours of fuel and an `Action<string>` to report through, kept in readonly fields. `public void Burn(int hours)` takes the hours off, never going below 0, and reports `The brazier goes out.` at 0, or else `The brazier burns: 2 hours of fuel left.` with the hours left. A `Watchfire` script makes a Brazier with 4 hours, handing it `line => Debug.Log(line)`, and burns it for 2 hours twice:

                    ```text
                    The brazier burns: 2 hours of fuel left.
                    The brazier goes out.
                    ```
                    """,
                ExpectedOutput = "The brazier burns: 2 hours of fuel left.\nThe brazier goes out.",
                MustContain = ["namespace Emberfall.Rules", "class Brazier", "Action<string>", "public void Burn(int hours)", "line => Debug.Log(line)"],
                MustNotContain = ["2 hours of fuel"],
                Hint = "The script can make its Brazier with a field initializer: `private readonly Brazier _brazier = new Brazier(4, line => Debug.Log(line));`. In Burn, call the Action like a method: `_report(...)`.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Watchtower").AddComponent<Watchfire>();
                    Application.Run();

                    public class Watchfire : MonoBehaviour
                    {
                        private readonly Brazier _brazier = new Brazier(4, line => Debug.Log(line));

                        void Start()
                        {
                            _brazier.Burn(2);
                            _brazier.Burn(2);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Brazier
                        {
                            private readonly Action<string> _report;
                            private int _hours;

                            public Brazier(int hours, Action<string> report)
                            {
                                _hours = hours;
                                _report = report;
                            }

                            public void Burn(int hours)
                            {
                                _hours = Math.Max(0, _hours - hours);
                                _report(_hours == 0 ? "The brazier goes out." : $"The brazier burns: {_hours} hours of fuel left.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Tested without Unity",
                Prompt = """
                    Rules with no engine can be tested with no engine. Write Healing's AfterRest again, in namespace Emberfall.Rules, and `public class HealingTests` with two [Fact] tests (lesson 4.4.2): `A_rest_restores_a_quarter` checks that AfterRest(30, 60) is 45, and `A_rest_never_goes_over_max` checks that AfterRest(45, 50) is 50. With tests in it, the program runs them:

                    ```text
                    Passed: HealingTests.A_rest_restores_a_quarter
                    Passed: HealingTests.A_rest_never_goes_over_max
                    ```
                    """,
                ExpectedOutput = "Passed: HealingTests.A_rest_restores_a_quarter\nPassed: HealingTests.A_rest_never_goes_over_max",
                MustContain = ["using Xunit;", "[Fact]", "namespace Emberfall.Rules", "Healing.AfterRest("],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Start with `using Xunit;` and `using Emberfall.Rules;`. Each test is one line: `Assert.Equal(45, Healing.AfterRest(30, 60));`. A file of only tests needs no top-level statements.",
                Solution = """
                    using Xunit;
                    using Emberfall.Rules;

                    public class HealingTests
                    {
                        [Fact]
                        public void A_rest_restores_a_quarter()
                        {
                            Assert.Equal(45, Healing.AfterRest(30, 60));
                        }

                        [Fact]
                        public void A_rest_never_goes_over_max()
                        {
                            Assert.Equal(50, Healing.AfterRest(45, 50));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Healing
                        {
                            public static int AfterRest(int health, int max) => Math.Min(max, health + max * 25 / 100);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Marta's shop",
                Prompt = """
                    Write a shop whose rules never mention the engine. In namespace Emberfall.Rules:

                    - `Purse`, with a constructor taking the gold, a `Gold` property with a private set, and `public bool Spend(int amount)`, which takes the gold and gives back true, or gives back false and changes nothing if there isn't enough.
                    - `Till`, with a `Takings` property with a private set, and `public string Sell(Purse buyer, string hero, string item, int price)`, which takes the price from the purse, adds it to the takings and gives back `Ayla buys Rope for 5 gold: 15 left.`, or, if the purse can't pay, gives back `Ayla can't afford Rations (4 gold).`

                    A `Shopkeeper` script on a game object called `Marta` has Ayla's Purse of 20 gold, a Till, and her wares in an array of tuples: Rope for 5, Lantern for 12 and Rations for 4. Its Start sells each to Ayla, logging what Sell gives back, then logs the takings:

                    ```text
                    Ayla buys Rope for 5 gold: 15 left.
                    Ayla buys Lantern for 12 gold: 3 left.
                    Ayla can't afford Rations (4 gold).
                    Marta takes 17 gold today.
                    ```
                    """,
                ExpectedOutput = "Ayla buys Rope for 5 gold: 15 left.\nAyla buys Lantern for 12 gold: 3 left.\nAyla can't afford Rations (4 gold).\nMarta takes 17 gold today.",
                MustContain = ["namespace Emberfall.Rules", "class Purse", "class Till", "public string Sell(Purse buyer, string hero, string item, int price)", "using Emberfall.Rules;"],
                MustNotContain = ["15 left", "17 gold"],
                Hint = "In Sell, try buyer.Spend(price) first: if it gives back false, return the can't-afford line straight away. The wares: `private readonly (string Item, int Price)[] _wares = [(\"Rope\", 5), (\"Lantern\", 12), (\"Rations\", 4)];`.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Marta").AddComponent<Shopkeeper>();
                    Application.Run();

                    public class Shopkeeper : MonoBehaviour
                    {
                        private readonly Purse _ayla = new Purse(20);
                        private readonly Till _till = new Till();
                        private readonly (string Item, int Price)[] _wares = [("Rope", 5), ("Lantern", 12), ("Rations", 4)];

                        void Start()
                        {
                            foreach ((string Item, int Price) ware in _wares)
                            {
                                Debug.Log(_till.Sell(_ayla, "Ayla", ware.Item, ware.Price));
                            }

                            Debug.Log($"{name} takes {_till.Takings} gold today.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Purse
                        {
                            public Purse(int gold)
                            {
                                Gold = gold;
                            }

                            public int Gold { get; private set; }

                            public bool Spend(int amount)
                            {
                                if (amount > Gold)
                                {
                                    return false;
                                }

                                Gold -= amount;
                                return true;
                            }
                        }

                        public class Till
                        {
                            public int Takings { get; private set; }

                            public string Sell(Purse buyer, string hero, string item, int price)
                            {
                                if (!buyer.Spend(price))
                                {
                                    return $"{hero} can't afford {item} ({price} gold).";
                                }

                                Takings += price;
                                return $"{hero} buys {item} for {price} gold: {buyer.Gold} left.";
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
                Id = "5.10.3.pc1",
                Title = "Keep Unity out of the rules",
                Steps = """
                    1. Open Practice. In the Project window, open Assets/Scripts/Rules and click Emberfall.Rules, the assembly definition from lesson 5.10.2.
                    2. In the Inspector, under General Options, tick No Engine References, and click Apply.
                    3. Read the Console window. Then open the Market scene, press Play, and stop.
                    """,
                Expected = """
                    No red errors: PriceList needs nothing from Unity. Market logs `Marta's Stall: a lantern costs 12 gold.` as before. Emberfall.Rules' Inspector shows No Engine References ticked.
                    """,
                Troubleshooting = """
                    - There's no No Engine References box: you clicked Emberfall.Game, or a script. Click the Emberfall.Rules asset itself.
                    - The tick goes when you click something else: Apply wasn't clicked. Tick it again and click Apply.
                    - Red errors from MarketStall.cs: Emberfall.Game has lost its reference to Emberfall.Rules. Add it again, as in lesson 5.10.2.
                    """,
            },
            new PcTask
            {
                Id = "5.10.3.pc2",
                Title = "Try to put Unity in the rules",
                Steps = """
                    1. Open PriceList.cs. At the very top, above the namespace, add `using UnityEngine;`. Save, switch to Unity, and read the Console window.
                    2. Take the line out again, save, and read the Console window again.
                    """,
                Expected = """
                    In step 1, PriceList.cs gets `error CS0246: The type or namespace name 'UnityEngine' could not be found (are you missing a using directive or an assembly reference?)`. With No Engine References, Unity never gives the rules' assembly a reference to UnityEngine. After step 2 the error has gone.
                    """,
                Troubleshooting = """
                    - No error in step 1: No Engine References isn't ticked and applied, or PriceList.cs isn't in Assets/Scripts/Rules. Do the first task again, and check where the file is.
                    - The error is in MarketStall.cs: you added the line to the wrong file. Scripts in Game are meant to use UnityEngine.
                    """,
            },
            new PcTask
            {
                Id = "5.10.3.pc3",
                Title = "A rule and a script that uses it",
                Steps = """
                    1. In Assets/Scripts/Rules, make a MonoBehaviour Script called Healing, and replace everything in it with the first file below. It needs `using System;` for Math, as Unity has no implicit usings (lesson 1.18.6).
                    2. In Assets/Scripts/Game, make a MonoBehaviour Script called Bedroll with the second file. As Unity has it, Ayla's numbers are private serialized fields, with the values the phone's set-up lines gave.
                    3. In the Market scene, make an empty game object called Ayla, and add Bedroll to it. Save the scene, press Play, read the Console window, and stop.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public static class Healing
                        {
                            public static int AfterRest(int health, int max) => Math.Min(max, health + max * 25 / 100);
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class Bedroll : MonoBehaviour
                    {
                        [SerializeField] private int _health = 12;
                        [SerializeField] private int _maxHealth = 50;

                        void Start()
                        {
                            _health = Healing.AfterRest(_health, _maxHealth);
                            Debug.Log($"{name} wakes with {_health} of {_maxHealth} health.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `Ayla wakes with 24 of 50 health.` and Marta's Stall's line, in either order: Unity promises no order between two scripts' Start. Healing compiles in Emberfall.Rules with No Engine References, because Math is .NET's.
                    """,
                Troubleshooting = """
                    - `error CS0103: The name 'Math' does not exist in the current context`, from Healing.cs: `using System;` is missing at the top.
                    - Bedroll.cs says Healing can't be found: Healing.cs isn't in Rules, or Bedroll.cs lacks `using Emberfall.Rules;`.
                    - The line says 12 of 50: Healing's sum is wrong. Check it against the box.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.10.3.d1",
                Prompt = """
                    This rules-only program doesn't compile: **CS0103**, The name 'Debug' does not exist in the current context. With no engine, the rules can't log, just as in an assembly with No Engine References. Fix it so Hit hands its line back and the top-level statement prints it:

                    ```text
                    The straw dummy takes 8: 12 left.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    Dummy dummy = new Dummy("straw dummy", 20);
                    dummy.Hit(8);

                    namespace Emberfall.Rules
                    {
                        public class Dummy
                        {
                            private readonly string _name;
                            private int _health;

                            public Dummy(string name, int health)
                            {
                                _name = name;
                                _health = health;
                            }

                            public void Hit(int damage)
                            {
                                _health = Math.Max(0, _health - damage);
                                Debug.Log($"The {_name} takes {damage}: {_health} left.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "The straw dummy takes 8: 12 left.",
                Hint = "Rules hand back; the table shows. Make Hit return a string, and print it at the top with Console.WriteLine.",
                Solution = """
                    using Emberfall.Rules;

                    Dummy dummy = new Dummy("straw dummy", 20);
                    Console.WriteLine(dummy.Hit(8));

                    namespace Emberfall.Rules
                    {
                        public class Dummy
                        {
                            private readonly string _name;
                            private int _health;

                            public Dummy(string name, int health)
                            {
                                _name = name;
                                _health = health;
                            }

                            public string Hit(int damage)
                            {
                                _health = Math.Max(0, _health - damage);
                                return $"The {_name} takes {damage}: {_health} left.";
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.10.3.d2",
                Prompt = """
                    This doesn't compile: **CS0103**, The name 'Healing' does not exist in the current context. Fix it so it logs:

                    ```text
                    Ayla wakes with 24 of 50 health.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    Bedroll bedroll = new GameObject("Ayla").AddComponent<Bedroll>();
                    bedroll.Health = 12;
                    bedroll.MaxHealth = 50;
                    Application.Run();

                    public class Bedroll : MonoBehaviour
                    {
                        public int Health { get; set; }
                        public int MaxHealth { get; set; }

                        void Start()
                        {
                            Health = Healing.AfterRest(Health, MaxHealth);
                            Debug.Log($"{name} wakes with {Health} of {MaxHealth} health.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Healing
                        {
                            public static int AfterRest(int health, int max) => Math.Min(max, health + max * 25 / 100);
                        }
                    }
                    """,
                ExpectedOutput = "Ayla wakes with 24 of 50 health.",
                Hint = "Bedroll is outside any namespace, and Healing is inside Emberfall.Rules. What line lets a file use a namespace's types by their short names?",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    Bedroll bedroll = new GameObject("Ayla").AddComponent<Bedroll>();
                    bedroll.Health = 12;
                    bedroll.MaxHealth = 50;
                    Application.Run();

                    public class Bedroll : MonoBehaviour
                    {
                        public int Health { get; set; }
                        public int MaxHealth { get; set; }

                        void Start()
                        {
                            Health = Healing.AfterRest(Health, MaxHealth);
                            Debug.Log($"{name} wakes with {Health} of {MaxHealth} health.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Healing
                        {
                            public static int AfterRest(int health, int max) => Math.Min(max, health + max * 25 / 100);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does ticking No Engine References on Emberfall.Rules do?",
                null,
                ["Unity compiles the assembly without UnityEngine and UnityEditor, so code there that uses Unity doesn't compile", "It stops the game's scripts using the rules", "It makes the rules run outside the game", "It turns off the rules' tests"],
                0,
                "The rules keep all of C# and .NET, and lose only Unity. A slip is caught as soon as it's made."),
            new QuizQuestion(
                "A rule needs to tell the player what happened. How does it, with no Debug.Log?",
                null,
                ["It hands back the words, raises an event, or calls an Action the script gave it, and the script shows them", "It writes to the Console window another way", "It can't: rules never say anything", "It adds a reference to UnityEngine just for that"],
                0,
                "The rules decide; the scripts show. The same words can go to the Console window, a screen or a test."),
            new QuizQuestion(
                "Which of these belongs in Emberfall.Rules?",
                null,
                ["A method that works out the damage from an attack and the armour", "A MonoBehaviour that logs every frame", "A script that reads the keyboard", "Code that finds game objects by their names"],
                0,
                "The damage sum needs nothing from Unity. The others need frames, keys or a scene, so they're scripts, in Emberfall.Game."),
            new QuizQuestion(
                "A rule needs the larger of two numbers. What does it use?",
                null,
                ["Math.Max, from .NET", "Mathf.Max, from Unity", "Debug.Max", "Random.Range"],
                0,
                "Mathf is UnityEngine's, so it isn't there with No Engine References. Math is part of .NET, and works everywhere."),
            new QuizQuestion(
                "On your phone, how can you show that some rules need no Unity at all?",
                null,
                ["Run them in a program that never mentions the engine: Sharpen leaves its engine out, so anything from it fails to compile", "Put them in a namespace called Rules", "Mark every class internal", "Call Application.Run before using them"],
                0,
                "A program with no using Sharpen.Engine gets no engine, just as a No Engine References assembly gets no UnityEngine."),
        ],
        RecapCards =
        [
            new RecapCard("5.10.3.c1", "What does No Engine References do?", "Unity compiles the assembly without UnityEngine and UnityEditor, so the rules can use C# and .NET but nothing from Unity."),
            new RecapCard("5.10.3.c2", "How do rules talk back without Debug.Log?", "They hand back values, raise events or call an Action they're given, and the scripts log or show the result."),
            new RecapCard("5.10.3.c3", "Which way do Emberfall's references go?", "Emberfall.Game lists Emberfall.Rules. The rules list nothing of yours and can't reach Unity."),
            new RecapCard("5.10.3.c4", "What do the rules use in place of Mathf, Random and Time?", "Math, System.Random, and times handed in by the script as numbers."),
        ],
    };

    private static LessonContent PackagesAndThePackageManager() => new()
    {
        LessonId = "5.10.4",
        Concept = """
            Some of the code Emberfall runs isn't yours. The Input System that reads keys (lesson 5.9.8), the canvases and buttons of unit 5.9, and the tools unit 5.11 tests with each come as a **package**: a bundle of code and assets added to a project, such as the Input System, kept apart from your own. The **Package Manager** is the Unity Editor window for adding, updating and removing a project's packages.

            **Why you'd want it.** Unity can do far more than one game needs. Packages let each project take only what it uses, at a version that suits it, and update each one on its own. And because a package is kept apart from your assets, you can't change it by accident.

            Think of a pantry stocked by a merchant. You write an order list, and the merchant brings exactly that, in sealed, labelled jars. You don't grind the flour yourself, and you don't copy the jars into your recipe book: you keep the order list, and anyone with the list gets the same pantry.

            **Emberfall's packages:**

            - Input System, `com.unity.inputsystem`: keys, through Keyboard.current. New Unity 6 projects come with it.
            - Unity UI, `com.unity.ugui`: Canvas, Button, ScrollRect and the rest. Since Unity 2023.2, before Unity 6, TextMeshPro is part of it, so there's no TextMeshPro package to add. Newer versions may list it as uGUI.
            - Test Framework, `com.unity.test-framework`: tests in Unity, built on NUnit. It's a core package, one that comes with each version of the Editor. Unit 5.11 uses it.

            Your template added others, such as the 2D packages and the Universal Render Pipeline, which draws the game. Leave them be. Each package has a display name, as the window shows it, and a package name, the `com.unity.` name Unity knows it by.

            **The Package Manager window.** Choose Window > Package Management > Package Manager (in Unity 6.0, Window > Package Manager). The list on the left chooses what the window shows:

            - In Project, called All Packages in the newest versions: the packages your project has.
            - Unity Registry: every package Unity offers, whether you have it or not.
            - Built-in: parts of Unity itself, which you can switch off.
            - My Assets: things you've got from the Asset Store.

            Click a package, and the details on the right show its name, its version, its package name and what it does. Install adds the package you've chosen from the Unity Registry; Remove, under Manage in newer versions, takes one out.

            **Packages and the Assets folder.** Your assets live in Assets: you make them, change them and commit every one. A package's files don't: Unity downloads them, keeps them in its own cache and shows them under Packages in the Project window, below Assets. They're read-only: you use them as they are. What your project keeps is the **project manifest**: the file Packages/manifest.json, which lists the packages a Unity project uses and the version of each. Part of Emberfall's looks like this, with numbers that suit your Editor:

            ```text
            {
              "dependencies": {
                "com.unity.inputsystem": "1.14.0",
                "com.unity.test-framework": "1.5.1",
                "com.unity.ugui": "2.0.0"
              }
            }
            ```

            The Packages folder is in Git (lesson 5.2.7), so a clone of Emberfall has the manifest, and Unity fetches the packages it lists.

            **A package's code is in assemblies.** Each package's scripts are compiled into assemblies of their own (lesson 5.10.2): the Input System's into Unity.InputSystem, Unity UI's into UnityEngine.UI and, for TextMeshPro, Unity.TextMeshPro. Assembly-CSharp uses them all automatically. An assembly definition of yours uses only the ones it lists, so a script in Emberfall.Game that reads keys needs Unity.InputSystem among Game's references. Lesson 5.10.6 adds them.

            **What about NuGet?** .NET's packages from NuGet (lesson 4.4.2) aren't Unity packages, and the Package Manager doesn't fetch them. Lesson 11.8.3 shows how a Unity project can use one.

            **On your phone.** Sharpen Engine has its own copies built in, with nothing to install: `using Sharpen.Engine.InputSystem;` stands for the Input System, and `using Sharpen.Engine.UI;` and `using TMPro;` for Unity UI.

            **The rules:**

            1. Add, update and remove packages in the Package Manager, never by copying files.
            2. Keep the Packages folder in Git: manifest.json and packages-lock.json.
            3. Use a package's code as it is, and write your own around it.
            4. An assembly definition lists the package assemblies its scripts use.
            5. Add only the packages the game needs.

            **Common mistakes:**

            - `The type or namespace name 'InputSystem' does not exist in the namespace 'UnityEngine'`, **CS0234**: the package isn't installed, or your assembly definition doesn't list Unity.InputSystem.
            - Hunting for a TextMeshPro package in Unity 6. It's inside Unity UI.
            - Copying a package's files into Assets to keep them. Now there are two copies, and yours never updates.
            - Installing a package to try it, then forgetting it. Every package is more for Unity to import and compile, so remove what you don't use.
            """,
        UnderTheHood = """
            **The lock file.** Beside the manifest, packages-lock.json records exactly which version of every package was installed, including packages that other packages need. Unity's manual says it's there so the packages are worked out the same way every time, which is why a clone gets the very same versions.

            **Packages that need packages.** A package can need others, and the Package Manager installs those too. They appear in the lock file rather than in your manifest.

            **Where the files are.** Unity downloads packages into a cache on your PC, and the files a project uses are kept in its Library folder, which Git leaves out. Delete Library, and Unity fetches them again.

            **Core packages.** Some packages, such as the Test Framework and Unity UI, are core packages: they come with each version of the Editor, and Unity's manual says you can't choose a different version of one for your Editor.

            **The Asset Store.** Some things from the Asset Store arrive as packages; others are imported into Assets as files. Those are then part of your project, kept and committed like your own.
            """,
        Words =
        [
            new GlossaryWord("project manifest", "The file Packages/manifest.json, which lists the packages a Unity project uses and the version of each."),
        ],
        Examples =
        [
            new WorkedExample(
                "Two packages' code at work",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.InputSystem;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                TextMeshProUGUI title = new GameObject("Title").AddComponent<TextMeshProUGUI>();
                title.transform.SetParent(canvas.transform);
                title.text = "Emberfall";
                title.fontSize = 72;
                Debug.Log(Keyboard.current == null ? "No keyboard." : "A keyboard is ready.");
                Application.Run();
                """,
                """
                This prints:

                ```text
                A keyboard is ready.
                == Emberfall ==
                ```

                Three usings, three sources. In Unity, Canvas and GameObject are Unity itself, TextMeshProUGUI comes from Unity UI's TextMeshPro, and Keyboard from the Input System package. On your phone, all three are part of Sharpen Engine, and Sharpen always has a keyboard. In Unity, Keyboard.current is null when no keyboard is plugged in, which is why scripts check it.

                **Try this:** take out `using Sharpen.Engine.InputSystem;`. It fails with **CS0103**: the name Keyboard isn't found. In a Unity project without the Input System package, `using UnityEngine.InputSystem;` fails the same way.
                """),
            new WorkedExample(
                "Reading a manifest",
                """"
                using System.Text.Json;
                using Sharpen.Engine;

                string manifest = """
                    {
                      "dependencies": {
                        "com.unity.inputsystem": "1.14.0",
                        "com.unity.ugui": "2.0.0",
                        "com.unity.2d.sprite": "1.0.0"
                      }
                    }
                    """;
                string[] needed = ["com.unity.inputsystem", "com.unity.test-framework", "com.unity.ugui"];

                using JsonDocument document = JsonDocument.Parse(manifest);
                JsonElement dependencies = document.RootElement.GetProperty("dependencies");
                foreach (string package in needed)
                {
                    Debug.Log(dependencies.TryGetProperty(package, out JsonElement version) ? $"{package} {version.GetString()}" : $"{package} is missing: install it");
                }
                """",
                """
                This prints:

                ```text
                com.unity.inputsystem 1.14.0
                com.unity.test-framework is missing: install it
                com.unity.ugui 2.0.0
                ```

                A model: Unity reads the manifest itself. The manifest is JSON (unit 4.8), so JsonDocument (lesson 4.8.9) can read it. GetProperty finds dependencies, and TryGetProperty asks for each package Emberfall needs, giving back its version if it's there. This manifest has no Test Framework, which is exactly what this lesson's second PC task checks for.

                **Try this:** add `"com.unity.test-framework": "1.5.1",` to the manifest's dependencies. All three are found.
                """),
            new WorkedExample(
                "Which package does a script need?",
                """
                using Sharpen.Engine;

                string[] usings = ["using TMPro;", "using UnityEngine;", "using UnityEngine.InputSystem;", "using UnityEngine.UI;"];

                foreach (string line in usings)
                {
                    string space = line.Replace("using ", "").TrimEnd(';');
                    Debug.Log($"{space}: {PackageFor(space)}");
                }

                string PackageFor(string space) => space switch
                {
                    "TMPro" => "Unity UI, in the assembly Unity.TextMeshPro",
                    "UnityEngine.UI" => "Unity UI, in the assembly UnityEngine.UI",
                    "UnityEngine.InputSystem" => "Input System, in the assembly Unity.InputSystem",
                    "NUnit.Framework" => "Test Framework",
                    _ => "Unity itself",
                };
                """,
                """
                This prints:

                ```text
                TMPro: Unity UI, in the assembly Unity.TextMeshPro
                UnityEngine: Unity itself
                UnityEngine.InputSystem: Input System, in the assembly Unity.InputSystem
                UnityEngine.UI: Unity UI, in the assembly UnityEngine.UI
                ```

                These are the using lines at the top of lesson 5.9.10's RoomScreen and MessageLog. Each namespace comes from somewhere: UnityEngine from Unity itself, the rest from packages. Replace takes out the word using and TrimEnd the semicolon, leaving the namespace, and the switch says where it comes from. The assembly is what an assembly definition has to list.

                **Try this:** add `"using NUnit.Framework;"`. It comes from the Test Framework, which unit 5.11 uses.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                Debug.Log(PackageFor("NUnit.Framework"));

                string PackageFor(string space) => space switch
                {
                    "TMPro" => "Unity UI",
                    "UnityEngine.InputSystem" => "Input System",
                    "NUnit.Framework" => "Test Framework",
                    _ => "Unity itself",
                };
                """,
                "What does this log?",
                ["Test Framework", "Unity itself", "NUnit.Framework", "Nothing: the switch has no match"],
                0,
                "NUnit.Framework is one of the switch's cases, so it gives Test Framework. Unity's tests use NUnit, which comes with that package."),
            new PredictQuestion(
                """"
                using System.Text.Json;
                using Sharpen.Engine;

                string manifest = """
                    {
                      "dependencies": {
                        "com.unity.inputsystem": "1.14.0",
                        "com.unity.ugui": "2.0.0"
                      }
                    }
                    """;

                using JsonDocument document = JsonDocument.Parse(manifest);
                JsonElement dependencies = document.RootElement.GetProperty("dependencies");
                Debug.Log(dependencies.TryGetProperty("com.unity.textmeshpro", out JsonElement version) ? $"TextMeshPro {version.GetString()}" : "No TextMeshPro package");
                """",
                "What does this log?",
                ["No TextMeshPro package", "TextMeshPro 2.0.0", "TextMeshPro 1.14.0", "Nothing: it throws, because the property isn't there"],
                0,
                "TryGetProperty gives back false when there's no such property, rather than throwing. And in Unity 6, that's right: TextMeshPro is inside com.unity.ugui."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.10.4.pc1",
                Title = "Emberfall's packages",
                Steps = """
                    1. Open Emberfall from Unity Hub. Choose Window > Package Management > Package Manager. In Unity 6.0, choose Window > Package Manager.
                    2. In the list on the left, click In Project. In the newest versions it's called All Packages.
                    3. Find Input System in the list and click it. On the right, read its version and, in its details, its package name.
                    4. Do the same for Unity UI, which newer versions may list as uGUI. Then look for Test Framework in the list.
                    """,
                Expected = """
                    Your project's list holds Input System and Unity UI (or uGUI), among others your template added, such as the 2D packages and the Universal Render Pipeline, and perhaps Test Framework. Input System's details show the package name com.unity.inputsystem and a version number; Unity UI's show com.unity.ugui. There's no separate TextMeshPro package: it's inside Unity UI.
                    """,
                Troubleshooting = """
                    - There's no Package Management in the Window menu: you have Unity 6.0. Use Window > Package Manager.
                    - The list shows hundreds of packages: you clicked Unity Registry, which lists everything Unity offers. Click In Project or All Packages.
                    - Input System isn't in your project's list: install it from Unity Registry, as in the next task. Lesson 5.9.10's RoomScreen needs it.
                    """,
            },
            new PcTask
            {
                Id = "5.10.4.pc2",
                Title = "Install the Test Framework",
                Steps = """
                    1. If Test Framework is already in your project's list, there's nothing to install: go on to the next task.
                    2. Otherwise, click Unity Registry on the left, type Test Framework into the search box, click it in the list, and click Install. Wait for the progress bar to finish.
                    3. Click In Project, or All Packages, again, and read the Console window.
                    """,
                Expected = """
                    Test Framework is in your project's list, and its details show the package name com.unity.test-framework. The Console window has no red errors. Unit 5.11 writes Emberfall's tests with it.
                    """,
                Troubleshooting = """
                    - There's no Install button: it's already installed. Check your project's list.
                    - The search finds nothing: make sure Unity Registry is chosen, and that you're online. The Package Manager downloads a package the first time.
                    - A red error appears after installing: let Unity finish compiling, then read it. If it names one of your scripts, the error was there before; fix it as usual.
                    """,
            },
            new PcTask
            {
                Id = "5.10.4.pc3",
                Title = "The manifest, on disk and in Git",
                Steps = """
                    1. In the Project window, right-click Assets and choose Show in Explorer. In File Explorer, open Packages, beside Assets.
                    2. Open manifest.json in Notepad, and find the lines for com.unity.inputsystem, com.unity.test-framework and com.unity.ugui. Close Notepad without changing anything.
                    3. Go back up to Emberfall's folder, right-click an empty space, choose Open Git Bash here, and type the commands below.

                    ```text
                    git status
                    git diff Packages/manifest.json
                    ```
                    """,
                Expected = """
                    Packages holds manifest.json and packages-lock.json, and none of the packages' own files: those are in Unity's cache. manifest.json lists the packages under "dependencies", each with a version, such as `"com.unity.inputsystem": "1.14.0",` with your own numbers. If you installed the Test Framework just now, git status lists Packages/manifest.json and Packages/packages-lock.json as modified, and git diff shows the new line with a + in front; if not, nothing in Packages is listed. Don't commit yet: lesson 5.10.6 commits it with the rest of the unit's changes.
                    """,
                Troubleshooting = """
                    - git status says it isn't a git repository: Git Bash opened in Packages or Assets. Type `cd ..` until pwd ends with /Emberfall.
                    - git diff ends with a colon and waits: press q.
                    - Notepad asks whether to save when you close it: click Don't Save. The manifest is the Package Manager's to change.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is a package?",
                null,
                ["A bundle of code and assets added to a project, such as the Input System, kept apart from your own", "A folder of your scripts", "A built copy of the game", "A Git commit of the Assets folder"],
                0,
                "Packages are added, updated and removed in the Package Manager, and listed in the project manifest."),
            new QuizQuestion(
                "In Unity 6, where is TextMeshPro?",
                null,
                ["Inside the Unity UI package, com.unity.ugui", "In a package of its own, com.unity.textmeshpro", "In the Input System", "Only in the Assets folder"],
                0,
                "Since Unity 2023.2, TextMeshPro is part of Unity UI. Importing TMP Essentials still puts its fonts and settings in Assets."),
            new QuizQuestion(
                "What does Git keep for Emberfall's packages?",
                null,
                ["The Packages folder: manifest.json and packages-lock.json. Unity fetches the packages they list", "Every package's files", "Nothing: packages can't be shared", "The Library folder"],
                0,
                "A clone has the order list, and Unity stocks the pantry from it."),
            new QuizQuestion(
                "A script in Emberfall.Game reads keys through the Input System. What must Emberfall.Game's assembly definition list?",
                null,
                ["Unity.InputSystem", "Assembly-CSharp", "com.unity.inputsystem", "Nothing: every assembly gets packages automatically"],
                0,
                "Only Assembly-CSharp gets package assemblies automatically. Yours list the assemblies they use, by assembly name, not package name."),
            new QuizQuestion(
                "Where do you see the packages your project already has?",
                null,
                ["In the Package Manager, under In Project, or All Packages in the newest versions", "Under Unity Registry", "Under Built-in", "In the Hierarchy"],
                0,
                "Unity Registry lists everything Unity offers, installed or not. Built-in is parts of Unity itself."),
        ],
        RecapCards =
        [
            new RecapCard("5.10.4.c1", "What is the Package Manager?", "The Unity Editor window for adding, updating and removing a project's packages: Window > Package Management > Package Manager, or Window > Package Manager in Unity 6.0."),
            new RecapCard("5.10.4.c2", "Which packages does Emberfall use?", "Input System (com.unity.inputsystem), Unity UI with TextMeshPro inside it (com.unity.ugui), and the Test Framework (com.unity.test-framework)."),
            new RecapCard("5.10.4.c3", "What is the project manifest?", "Packages/manifest.json: the list of a project's packages and their versions. Keep it in Git with packages-lock.json."),
            new RecapCard("5.10.4.c4", "How is a package different from your assets?", "Its files are kept in Unity's cache, shown under Packages and used as they are. Your assets live in Assets, and you change and commit them."),
        ],
    };

    private static LessonContent MovingEmberfallIntoUnity() => new()
    {
        LessonId = "5.10.5",
        Concept = """
            Parts 1 to 4 left you a shelf of Emberfall's rules, written and tested on your phone: Damage and Fighter from lesson 4.4.10, saves from unit 4.8, and the logger from unit 4.9. They belong in Emberfall.Rules, and moving them is mostly copying, because they never needed Unity. But they were written in Sharpen's C#, and Unity's is older.

            **What Unity builds scripts with.** Unity 6 understands C# up to C# 9, and so do Unity 7's previews (lesson 5.1.2). And Unity's manual, for both, lists **.NET Standard** 2.1 as what your scripts are built against: a list of .NET library features that many kinds of .NET share, which leaves out .NET's newer additions. So the rules keep their sums and change some of their words.

            **What changes when a rule moves:**

            - A primary constructor (lesson 2.4.7) becomes an ordinary constructor that sets readonly fields.
            - A collection expression such as `[]` becomes `new List<string>()`.
            - A record (unit 2.12) becomes a class whose constructor sets get-only properties. C# 9's records need extra code in Unity, and Unity's manual says not to use them in anything Unity saves.
            - ArgumentOutOfRangeException.ThrowIfNegative came with .NET 8, so each check becomes an if and a throw, with nameof (lesson 4.2.2).
            - TimeProvider (lesson 1.17.7) came with .NET 8 too, so the log leaves the time to whoever writes its lines.
            - System.Text.Json isn't part of .NET Standard 2.1 (lesson 5.7.6), and JsonUtility is Unity's, so the rules can use neither. A save becomes lines of text the rules write and read themselves. Unit 10.1 builds Emberfall's real saves.
            - Unity's nullable reference types are off, so the rules leave out `?` and are written so they don't need it.
            - Unity has no implicit usings (lesson 1.18.6): each file starts with `using System;` and whatever else it needs. On your phone, Sharpen adds them.
            - UnityEngine has a class called Logger of its own. A script with both `using UnityEngine;` and `using Emberfall.Rules;` couldn't tell which Logger it meant, **CS0104** (lesson 1.18.5), so Emberfall's is called GameLog.

            Code written this way is still good C# 14, so the same rules run on your phone and in Unity.

            **Why you'd want it.** Every rule you've already written and tested is one you don't write again. Moving them carefully, one at a time, gives Emberfall its rules in Unity on day one.

            Think of moving house. The furniture comes with you, every piece. A few plugs need an adapter, and one lamp gets a new name because the new house already has one like it. Nothing gets rebuilt.

            **The smallest program:** Damage.Hit, moved.

            ```
            using Sharpen.Engine;
            using Emberfall.Rules;

            new GameObject("Sparring Ground").AddComponent<Sparring>();
            Application.Run();

            public class Sparring : MonoBehaviour
            {
                void Start()
                {
                    Debug.Log($"11 through 3 armour: {Damage.Hit(11, 3)} damage.");
                    Debug.Log($"2 through 5 armour: {Damage.Hit(2, 5)} damage.");
                }
            }

            namespace Emberfall.Rules
            {
                public static class Damage
                {
                    public static int Hit(int attack, int armour)
                    {
                        if (attack < 0)
                        {
                            throw new ArgumentOutOfRangeException(nameof(attack));
                        }

                        if (armour < 0)
                        {
                            throw new ArgumentOutOfRangeException(nameof(armour));
                        }

                        return Math.Max(1, attack - armour);
                    }
                }
            }
            ```

            ```text
            11 through 3 armour: 8 damage.
            2 through 5 armour: 1 damage.
            ```

            **Piece by piece:**

            - The sum is lesson 4.4.10's, unchanged: the armour comes off the attack, but a blow always does at least 1.
            - In Part 4 the checks were `ArgumentOutOfRangeException.ThrowIfNegative(attack);`. Here each is an if and a throw, which is what ThrowIfNegative does for you on .NET 8 and later. `nameof(attack)` gives the text "attack", so the exception still names the parameter.
            - Damage is public, in namespace Emberfall.Rules, so the Game assembly's scripts can use it.
            - In Unity the file starts with `using System;`, for Math and ArgumentOutOfRangeException.

            **The rules:**

            1. Move one rule at a time, and check it still gives the same answers.
            2. Write the rules in C# 9, with no `?` on reference types, so one file works in Unity and on your phone.
            3. Replace what .NET Standard 2.1 lacks with older ways: checks by hand, no TimeProvider, saves written as text.
            4. Give a rule a new name if it clashes with one of Unity's.
            5. Keep every moved rule public, in namespace Emberfall.Rules.

            **Common mistakes:**

            - Leaving a primary constructor or a collection expression in. In Unity, the compiler reports that the feature isn't available in C# 9.0.
            - Moving a primary constructor's parameter and assigning it to itself, `name = name;`, rather than to the property, `Name = name;`. It compiles with a warning, and the name stays empty.
            - Leaving out `using System;` in Unity: **CS0103**, The name 'Math' does not exist in the current context.
            - Keeping the name Logger. A script using both UnityEngine and the rules gets **CS0104**, 'Logger' is an ambiguous reference.
            """,
        UnderTheHood = """
            **Why .NET Standard.** .NET Standard is a list of library features that many kinds of .NET promise to have, including the older ones Unity runs on. Code built against it runs on any of them. Newer .NET adds more, such as ThrowIfNegative and TimeProvider, but a library built for .NET Standard 2.1 can't count on them.

            **What ThrowIfNegative did.** It's a static method that checks its value, and throws an ArgumentOutOfRangeException naming the argument if it's below 0: the same if and throw, written once inside .NET. The checks you write by hand behave the same way, which is why Part 4's tests still pass.

            **Why the log lost its clock.** Part 4's logger asked a TimeProvider for the time, so tests could hand it a fake clock (lesson 4.5.5). Without TimeProvider, the rules could take a clock as a Func, but in Unity the Console window is where the lines go, and lesson 5.10.6's match logs its rounds in order without times. A log file that needs times can add them where it writes each line.

            **Saves as text.** Lines of `name=value` are the simplest format the rules can read back with Split, IndexOf and Substring (unit 1.9). Each line holds one value, and a version line first, so a later version can tell an old save from a new one (unit 10.3).
            """,
        Words =
        [
            new GlossaryWord(".NET Standard", "A list of .NET library features that many kinds of .NET share. Unity builds scripts against version 2.1 of it, which lacks newer .NET features."),
        ],
        Examples =
        [
            new WorkedExample(
                "Damage, moved",
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Sparring Ground").AddComponent<Sparring>();
                Application.Run();

                public class Sparring : MonoBehaviour
                {
                    void Start()
                    {
                        int hit = Damage.Hit(11, 3);
                        int critical = Damage.Critical(hit);
                        int resisted = Damage.Resist(critical, 25);
                        Debug.Log($"11 through 3 armour: {hit} damage.");
                        Debug.Log($"A critical {hit}: {critical} damage.");
                        Debug.Log($"{critical} against 25% resistance: {resisted} damage.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            if (attack < 0)
                            {
                                throw new ArgumentOutOfRangeException(nameof(attack));
                            }

                            if (armour < 0)
                            {
                                throw new ArgumentOutOfRangeException(nameof(armour));
                            }

                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;

                        public static int Resist(int damage, int percent)
                        {
                            if (percent < 0 || percent > 100)
                            {
                                throw new ArgumentOutOfRangeException(nameof(percent));
                            }

                            return damage * (100 - percent) / 100;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                11 through 3 armour: 8 damage.
                A critical 8: 16 damage.
                16 against 25% resistance: 12 damage.
                ```

                All of lesson 4.4.10's Damage. Hit and Resist lost ThrowIfNegative and ThrowIfGreaterThan; Resist's two checks share one if, with ||. Critical had no checks, so it moved word for word. The script chains the three the way a blow does: through the armour, doubled, then resisted.

                **Try this:** call `Damage.Resist(20, 101)` in Start. The game goes on, but the Console shows the ArgumentOutOfRangeException, as Unity reports an exception in a script (lesson 5.1.7).
                """),
            new WorkedExample(
                "Fighter, moved",
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Sparring Ground").AddComponent<Sparring>();
                Application.Run();

                public class Sparring : MonoBehaviour
                {
                    private readonly Fighter _rat = new Fighter("Cellar Rat", 40, 1, 0);

                    void Start()
                    {
                        Debug.Log(_rat.TakeBlow(11, false));
                        Debug.Log(_rat.TakeBlow(11, true));
                        Debug.Log($"{_rat.Name}: {_rat.Health} health left. Down: {_rat.IsDown}");
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Damage
                    {
                        public static int Hit(int attack, int armour)
                        {
                            if (attack < 0)
                            {
                                throw new ArgumentOutOfRangeException(nameof(attack));
                            }

                            if (armour < 0)
                            {
                                throw new ArgumentOutOfRangeException(nameof(armour));
                            }

                            return Math.Max(1, attack - armour);
                        }

                        public static int Critical(int damage) => damage * 2;

                        public static int Resist(int damage, int percent)
                        {
                            if (percent < 0 || percent > 100)
                            {
                                throw new ArgumentOutOfRangeException(nameof(percent));
                            }

                            return damage * (100 - percent) / 100;
                        }
                    }

                    public class Fighter
                    {
                        private readonly int _armour;
                        private readonly int _resistance;

                        public Fighter(string name, int maxHealth, int armour, int resistance)
                        {
                            Name = name;
                            Health = maxHealth;
                            _armour = armour;
                            _resistance = resistance;
                        }

                        public string Name { get; }

                        public int Health { get; private set; }

                        public bool IsDown => Health == 0;

                        public string TakeBlow(int attack, bool critical)
                        {
                            int damage = Damage.Hit(attack, _armour);
                            if (critical)
                            {
                                damage = Damage.Critical(damage);
                            }

                            damage = Damage.Resist(damage, _resistance);
                            Health = Math.Max(0, Health - damage);
                            return $"{Name} takes {damage} damage.";
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Cellar Rat takes 10 damage.
                Cellar Rat takes 20 damage.
                Cellar Rat: 10 health left. Down: False
                ```

                In Part 4, Fighter had a primary constructor, `class Fighter(string name, int maxHealth, int armour, int resistance)`. Now an ordinary constructor sets Name and Health, and keeps armour and resistance in readonly fields, which TakeBlow uses where it used the parameters. TakeBlow itself didn't change. One thing is new: IsDown, which lesson 5.10.6's sparring match asks before every blow.

                **Try this:** add a third blow of 11. The rat takes 10 more, its health reaches 0, and IsDown is True.
                """),
            new WorkedExample(
                "The log, renamed",
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Watchtower").AddComponent<Lookout>();
                Application.Run();

                public class Lookout : MonoBehaviour
                {
                    private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                    void Start()
                    {
                        _log.Debug("watch.checked", ("torches", 3));
                        _log.Info("watch.started", ("tower", name));
                        _log.Warning("wolves.sighted", ("count", 4), ("range", "near"));
                    }
                }

                namespace Emberfall.Rules
                {
                    public enum LogLevel
                    {
                        Debug,
                        Info,
                        Warning,
                        Error,
                    }

                    public sealed class GameLog
                    {
                        private readonly Action<string> _write;
                        private readonly LogLevel _minimum;

                        public GameLog(Action<string> write, LogLevel minimum)
                        {
                            _write = write;
                            _minimum = minimum;
                        }

                        public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                        public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                        public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                        public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                        public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                        {
                            if (level < _minimum)
                            {
                                return;
                            }

                            List<string> parts = new List<string> { $"[{level}]", name };
                            foreach ((string key, object value) in values)
                            {
                                parts.Add($"{key}={value}");
                            }

                            _write(string.Join(" ", parts));
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                [Info] watch.started tower=Watchtower
                [Warning] wolves.sighted count=4 range=near
                ```

                Unit 4.9's logger, with levels and named values, under a new name. It no longer asks a clock for the time, and where Part 4's wrote through an Action too, here the script decides what that Action does: `line => Debug.Log(line)` sends every line to the Console window. The Debug line is below the minimum, Info, so it's skipped. The list of parts is made with `new List<string> { ... }` rather than a collection expression, for C# 9.

                **Try this:** make the minimum LogLevel.Debug. The torches line appears first: `[Debug] watch.checked torches=3`.
                """),
            new WorkedExample(
                "A save as lines of text",
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Scribe").AddComponent<Scribe>();
                Application.Run();

                public class Scribe : MonoBehaviour
                {
                    void Start()
                    {
                        string text = SaveText.Write(new SaveGame("Ayla", 3, 40));
                        File.WriteAllText("ayla.txt", text);
                        Debug.Log(text);
                        SaveGame loaded = SaveText.Read(File.ReadAllText("ayla.txt"));
                        Debug.Log($"Loaded: {loaded.HeroName}, level {loaded.Level}, {loaded.Gold} gold.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public class SaveGame
                    {
                        public SaveGame(string heroName, int level, int gold)
                        {
                            HeroName = heroName;
                            Level = level;
                            Gold = gold;
                        }

                        public string HeroName { get; }

                        public int Level { get; }

                        public int Gold { get; }
                    }

                    public static class SaveText
                    {
                        public const int Version = 1;

                        public static string Write(SaveGame save) =>
                            $"version={Version}\nname={save.HeroName}\nlevel={save.Level}\ngold={save.Gold}";

                        public static SaveGame Read(string text)
                        {
                            Dictionary<string, string> values = new Dictionary<string, string>();
                            foreach (string line in text.Split('\n'))
                            {
                                int equals = line.IndexOf('=');
                                if (equals > 0)
                                {
                                    values[line.Substring(0, equals)] = line.Substring(equals + 1).Trim();
                                }
                            }

                            string version = values["version"];
                            if (version != Version.ToString())
                            {
                                throw new FormatException($"Unknown save version: {version}.");
                            }

                            return new SaveGame(values["name"], int.Parse(values["level"]), int.Parse(values["gold"]));
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                version=1
                name=Ayla
                level=3
                gold=40
                Loaded: Ayla, level 3, 40 gold.
                ```

                Part 4's SaveGame was a record; here it's a class with get-only properties, set by its constructor. SaveText writes one value a line, version first, and reads them back into a dictionary by splitting each line at its =. An unknown version is refused with a FormatException rather than read wrongly. The rules turn a save into text and back; the script decides where the file goes, as File (lesson 4.7.2) works the same in Unity.

                **Try this:** read a save from a later version, `SaveText.Read("version=2\nname=Ayla\nlevel=3\ngold=40")`, in Start. Read throws `Unknown save version: 2.`, and the Console reports the exception.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Sparring Ground").AddComponent<Sparring>();
                Application.Run();

                public class Sparring : MonoBehaviour
                {
                    void Start()
                    {
                        Fighter brom = new Fighter("Brom", 30, 2, 50);
                        Debug.Log(brom.TakeBlow(10, true));
                    }
                }

                // Damage and Fighter as in the second example.
                """,
                "Brom has 2 armour and 50% resistance. What does this log?",
                ["Brom takes 8 damage.", "Brom takes 16 damage.", "Brom takes 4 damage.", "Brom takes 10 damage."],
                0,
                "10 through 2 armour is 8, doubled for the critical is 16, and half of that is resisted, leaving 8."),
            new PredictQuestion(
                """
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Gate").AddComponent<Gatekeeper>();
                Application.Run();

                public class Gatekeeper : MonoBehaviour
                {
                    private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Warning);

                    void Start()
                    {
                        _log.Info("gate.opened");
                        _log.Warning("gate.forced", ("by", "bandits"));
                        _log.Error("gate.lost");
                    }
                }

                // LogLevel and GameLog as in the third example.
                """,
                "What does this log?",
                ["[Warning] gate.forced by=bandits, then [Error] gate.lost", "All three lines", "Only [Error] gate.lost", "[Info] gate.opened only"],
                0,
                "The minimum is Warning, so Info is skipped. Warning and Error are at or above it, and each line has its level, its name and its named values."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                try
                {
                    SaveGame save = SaveText.Read("version=2\nname=Ayla\nlevel=3\ngold=40");
                    Console.WriteLine($"Loaded {save.HeroName}.");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine(ex.Message);
                }

                // SaveGame and SaveText as in the fourth example.
                """,
                "What does this print?",
                ["Unknown save version: 2.", "Loaded Ayla.", "Nothing: Read skips the version line", "It doesn't compile"],
                0,
                "SaveText's Version is 1, so a save marked version 2 is refused before anything is read from it. Refusing is safer than loading it wrongly."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.10.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Checks by hand",
                Prompt = """
                    Damage.Hit still uses ThrowIfNegative, which .NET Standard 2.1 doesn't have. Rewrite its two checks by hand: if attack is below 0, `throw new ArgumentOutOfRangeException(nameof(attack));`, and the same for armour. What it logs doesn't change:

                    ```text
                    11 through 3 armour: 8 damage.
                    2 through 5 armour: 1 damage.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<Sparring>();
                    Application.Run();

                    public class Sparring : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"11 through 3 armour: {Damage.Hit(11, 3)} damage.");
                            Debug.Log($"2 through 5 armour: {Damage.Hit(2, 5)} damage.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                ArgumentOutOfRangeException.ThrowIfNegative(attack);
                                ArgumentOutOfRangeException.ThrowIfNegative(armour);
                                return Math.Max(1, attack - armour);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "11 through 3 armour: 8 damage.\n2 through 5 armour: 1 damage.",
                MustContain = ["throw new ArgumentOutOfRangeException(nameof(attack));", "throw new ArgumentOutOfRangeException(nameof(armour));"],
                MustNotContain = ["ThrowIfNegative"],
                Hint = "Each ThrowIfNegative line becomes an if with the throw inside its braces: `if (attack < 0) { ... }`.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<Sparring>();
                    Application.Run();

                    public class Sparring : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"11 through 3 armour: {Damage.Hit(11, 3)} damage.");
                            Debug.Log($"2 through 5 armour: {Damage.Hit(2, 5)} damage.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.5.e2",
                Tier = ExerciseTier.Core,
                Title = "An ordinary constructor",
                Prompt = """
                    Fighter still has lesson 4.4.10's primary constructor, which Unity's C# 9 doesn't know. Give it an ordinary constructor, `public Fighter(string name, int maxHealth, int armour, int resistance)`, that sets Name and Health, and keeps armour and resistance in `private readonly int _armour;` and `private readonly int _resistance;`, which TakeBlow uses. What it logs doesn't change:

                    ```text
                    Cellar Rat takes 10 damage.
                    Cellar Rat takes 20 damage.
                    Cellar Rat: 10 health left.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<Sparring>();
                    Application.Run();

                    public class Sparring : MonoBehaviour
                    {
                        private readonly Fighter _rat = new Fighter("Cellar Rat", 40, 1, 0);

                        void Start()
                        {
                            Debug.Log(_rat.TakeBlow(11, false));
                            Debug.Log(_rat.TakeBlow(11, true));
                            Debug.Log($"{_rat.Name}: {_rat.Health} health left.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter(string name, int maxHealth, int armour, int resistance)
                        {
                            public string Name { get; } = name;
                            public int Health { get; private set; } = maxHealth;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Cellar Rat takes 10 damage.\nCellar Rat takes 20 damage.\nCellar Rat: 10 health left.",
                MustContain = ["public Fighter(string name, int maxHealth, int armour, int resistance)", "private readonly int _armour;", "private readonly int _resistance;"],
                MustNotContain = ["class Fighter("],
                Hint = "In the constructor: `Name = name;`, `Health = maxHealth;`, `_armour = armour;` and `_resistance = resistance;`. Then TakeBlow uses `_armour` and `_resistance`.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<Sparring>();
                    Application.Run();

                    public class Sparring : MonoBehaviour
                    {
                        private readonly Fighter _rat = new Fighter("Cellar Rat", 40, 1, 0);

                        void Start()
                        {
                            Debug.Log(_rat.TakeBlow(11, false));
                            Debug.Log(_rat.TakeBlow(11, true));
                            Debug.Log($"{_rat.Name}: {_rat.Health} health left.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A log that writes where it's told",
                Prompt = """
                    Write a small GameLog from scratch. In namespace Emberfall.Rules: an enum `LogLevel` with Debug, Info, Warning and Error, and `public sealed class GameLog`, whose constructor takes an `Action<string>` to write through and the minimum level. `Info(string name)` and `Warning(string name)` both call `Log(LogLevel level, string name)`, which writes `[Info] watch.started`, with the level in square brackets, only when the level is at least the minimum. A `Lookout` script makes a GameLog with `line => Debug.Log(line)` and LogLevel.Info, and logs Info `watch.started` and then Warning `wolves.sighted`:

                    ```text
                    [Info] watch.started
                    [Warning] wolves.sighted
                    ```
                    """,
                ExpectedOutput = "[Info] watch.started\n[Warning] wolves.sighted",
                MustContain = ["namespace Emberfall.Rules", "enum LogLevel", "class GameLog", "Action<string>", "line => Debug.Log(line)"],
                MustNotContain = ["\"[Info] watch.started\"", "class Logger"],
                Hint = "Keep the Action and the minimum in readonly fields. In Log: `if (level >= _minimum)`, call the Action with `$\"[{level}] {name}\"`.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Watchtower").AddComponent<Lookout>();
                    Application.Run();

                    public class Lookout : MonoBehaviour
                    {
                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        void Start()
                        {
                            _log.Info("watch.started");
                            _log.Warning("wolves.sighted");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Info(string name) => Log(LogLevel.Info, name);

                            public void Warning(string name) => Log(LogLevel.Warning, name);

                            public void Log(LogLevel level, string name)
                            {
                                if (level >= _minimum)
                                {
                                    _write($"[{level}] {name}");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A save, written as text",
                Prompt = """
                    Write a save the rules can turn into text. In namespace Emberfall.Rules: a class `SaveGame` (not a record), whose constructor sets get-only properties `HeroName`, `Level` and `Gold`; and `public static class SaveText` with `public const int Version = 1;` and `public static string Write(SaveGame save)`, which gives back one value a line, version first. A `Scribe` script logs what Write gives back for Ayla, level 3, with 40 gold:

                    ```text
                    version=1
                    name=Ayla
                    level=3
                    gold=40
                    ```
                    """,
                ExpectedOutput = "version=1\nname=Ayla\nlevel=3\ngold=40",
                MustContain = ["class SaveGame", "public static string Write(SaveGame save)", "public const int Version = 1;", "namespace Emberfall.Rules"],
                MustNotContain = ["name=Ayla", "gold=40", "record SaveGame"],
                Hint = "Write is one interpolated string, with `\\n` between the lines: `$\"version={Version}\\nname={save.HeroName}...\"`. One Debug.Log of a string with line breaks logs several lines.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Scribe").AddComponent<Scribe>();
                    Application.Run();

                    public class Scribe : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log(SaveText.Write(new SaveGame("Ayla", 3, 40)));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class SaveGame
                        {
                            public SaveGame(string heroName, int level, int gold)
                            {
                                HeroName = heroName;
                                Level = level;
                                Gold = gold;
                            }

                            public string HeroName { get; }

                            public int Level { get; }

                            public int Gold { get; }
                        }

                        public static class SaveText
                        {
                            public const int Version = 1;

                            public static string Write(SaveGame save) =>
                                $"version={Version}\nname={save.HeroName}\nlevel={save.Level}\ngold={save.Gold}";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: resistance, moved",
                Prompt = """
                    Without looking back, write Damage.Resist as Unity needs it, in namespace Emberfall.Rules: a percent below 0 or above 100 throws an ArgumentOutOfRangeException naming percent, with an if and nameof, and otherwise it gives back `damage * (100 - percent) / 100`. A `Sparring` script logs it for 20 against 25 percent and 15 against 50 percent:

                    ```text
                    20 against 25% resistance: 15.
                    15 against 50% resistance: 7.
                    ```
                    """,
                ExpectedOutput = "20 against 25% resistance: 15.\n15 against 50% resistance: 7.",
                MustContain = ["namespace Emberfall.Rules", "throw new ArgumentOutOfRangeException(nameof(percent));"],
                MustNotContain = ["ThrowIfNegative", "ThrowIfGreaterThan", ": 15.", ": 7."],
                Hint = "One if can check both ends: `if (percent < 0 || percent > 100)`. Whole-number division rounds 7.5 down to 7.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<Sparring>();
                    Application.Run();

                    public class Sparring : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"20 against 25% resistance: {Damage.Resist(20, 25)}.");
                            Debug.Log($"15 against 50% resistance: {Damage.Resist(15, 50)}.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Read it back",
                Prompt = """
                    The Scribe saves Ayla to ayla.txt. Add `public static SaveGame Read(string text)` to SaveText: put each line's name and value, split at its first =, into a `Dictionary<string, string>`; if the version isn't 1, throw `new FormatException($"Unknown save version: {version}.")`; otherwise make a SaveGame from name, level and gold. Then the Scribe reads ayla.txt back with File.ReadAllText and logs:

                    ```text
                    Saved to ayla.txt.
                    Loaded: Ayla, level 3, 40 gold.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Scribe").AddComponent<Scribe>();
                    Application.Run();

                    public class Scribe : MonoBehaviour
                    {
                        void Start()
                        {
                            File.WriteAllText("ayla.txt", SaveText.Write(new SaveGame("Ayla", 3, 40)));
                            Debug.Log("Saved to ayla.txt.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class SaveGame
                        {
                            public SaveGame(string heroName, int level, int gold)
                            {
                                HeroName = heroName;
                                Level = level;
                                Gold = gold;
                            }

                            public string HeroName { get; }

                            public int Level { get; }

                            public int Gold { get; }
                        }

                        public static class SaveText
                        {
                            public const int Version = 1;

                            public static string Write(SaveGame save) =>
                                $"version={Version}\nname={save.HeroName}\nlevel={save.Level}\ngold={save.Gold}";
                        }
                    }
                    """,
                ExpectedOutput = "Saved to ayla.txt.\nLoaded: Ayla, level 3, 40 gold.",
                MustContain = ["public static SaveGame Read(string text)", "File.ReadAllText(\"ayla.txt\")", "Unknown save version"],
                MustNotContain = ["Loaded: Ayla"],
                Hint = "Go through `text.Split('\\n')`. For each line, `int equals = line.IndexOf('=');`, then the name is `line.Substring(0, equals)` and the value `line.Substring(equals + 1)`. Compare the version with `Version.ToString()`, and use int.Parse for level and gold.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Scribe").AddComponent<Scribe>();
                    Application.Run();

                    public class Scribe : MonoBehaviour
                    {
                        void Start()
                        {
                            File.WriteAllText("ayla.txt", SaveText.Write(new SaveGame("Ayla", 3, 40)));
                            Debug.Log("Saved to ayla.txt.");
                            SaveGame loaded = SaveText.Read(File.ReadAllText("ayla.txt"));
                            Debug.Log($"Loaded: {loaded.HeroName}, level {loaded.Level}, {loaded.Gold} gold.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class SaveGame
                        {
                            public SaveGame(string heroName, int level, int gold)
                            {
                                HeroName = heroName;
                                Level = level;
                                Gold = gold;
                            }

                            public string HeroName { get; }

                            public int Level { get; }

                            public int Gold { get; }
                        }

                        public static class SaveText
                        {
                            public const int Version = 1;

                            public static string Write(SaveGame save) =>
                                $"version={Version}\nname={save.HeroName}\nlevel={save.Level}\ngold={save.Gold}";

                            public static SaveGame Read(string text)
                            {
                                Dictionary<string, string> values = new Dictionary<string, string>();
                                foreach (string line in text.Split('\n'))
                                {
                                    int equals = line.IndexOf('=');
                                    if (equals > 0)
                                    {
                                        values[line.Substring(0, equals)] = line.Substring(equals + 1).Trim();
                                    }
                                }

                                string version = values["version"];
                                if (version != Version.ToString())
                                {
                                    throw new FormatException($"Unknown save version: {version}.");
                                }

                                return new SaveGame(values["name"], int.Parse(values["level"]), int.Parse(values["gold"]));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Part 4's tests still pass",
                Prompt = """
                    Moved rules should pass the tests they passed before. In a program with no engine, write the whole of Damage as Unity needs it (Hit, Critical and Resist, with checks by hand) in namespace Emberfall.Rules, and `public class DamageTests` with three of lesson 4.4.10's tests:

                    - a [Theory] `Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)`, with [InlineData(10, 3, 7)] and [InlineData(2, 5, 1)];
                    - a [Fact] `Negative_attack_is_refused`, which checks Hit(-1, 3) throws an ArgumentOutOfRangeException whose ParamName is attack;
                    - a [Theory] `Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)`, with [InlineData(20, 25, 15)].

                    ```text
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.Negative_attack_is_refused
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    ```
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(10, 3, 7)\nPassed: DamageTests.Hit_takes_armour_off_but_does_at_least_1(2, 5, 1)\nPassed: DamageTests.Negative_attack_is_refused\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)",
                MustContain = ["using Xunit;", "[Theory]", "[InlineData(10, 3, 7)]", "Assert.Throws<ArgumentOutOfRangeException>", "throw new ArgumentOutOfRangeException(nameof(attack));"],
                MustNotContain = ["ThrowIfNegative", "Sharpen.Engine"],
                Hint = "Assert.Throws gives back the exception, so `ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));`, then `Assert.Equal(\"attack\", ex.ParamName);`.",
                Solution = """
                    using Xunit;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [Theory]
                        [InlineData(10, 3, 7)]
                        [InlineData(2, 5, 1)]
                        public void Hit_takes_armour_off_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.Equal(expected, Damage.Hit(attack, armour));
                        }

                        [Fact]
                        public void Negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.Equal("attack", ex.ParamName);
                        }

                        [Theory]
                        [InlineData(20, 25, 15)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.Equal(expected, Damage.Resist(damage, percent));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Three blows, on the record",
                Prompt = """
                    Put three moved rules to work together. In namespace Emberfall.Rules write Damage, Fighter with an ordinary constructor, LogLevel and GameLog with named values: `Info`, `Warning` and the rest take `params (string Key, object Value)[] values`, and each value is written as `name=value` after the event's name. A `TrainingYard` script has a GameLog writing through `line => Debug.Log(line)` at Info, a Fighter for Ayla with 50 health, 3 armour and 25 percent resistance, and an array of blows: 11, then 11 critical, then 20 critical. For each blow it logs what TakeBlow gives back; then, if Ayla's health is under 20, a Warning `health.low`, or else an Info `health.left`, each with her name and health:

                    ```text
                    Ayla takes 6 damage.
                    [Info] health.left fighter=Ayla health=44
                    Ayla takes 12 damage.
                    [Info] health.left fighter=Ayla health=32
                    Ayla takes 25 damage.
                    [Warning] health.low fighter=Ayla health=7
                    ```
                    """,
                ExpectedOutput = "Ayla takes 6 damage.\n[Info] health.left fighter=Ayla health=44\nAyla takes 12 damage.\n[Info] health.left fighter=Ayla health=32\nAyla takes 25 damage.\n[Warning] health.low fighter=Ayla health=7",
                MustContain = ["class GameLog", "params (string Key, object Value)[] values", "public Fighter(string name, int maxHealth, int armour, int resistance)", "line => Debug.Log(line)", "namespace Emberfall.Rules"],
                MustNotContain = ["health=44", "class Fighter(", "ThrowIfNegative"],
                Hint = "The blows can be an array of tuples: `private readonly (int Attack, bool Critical)[] _blows = [(11, false), (11, true), (20, true)];`. In GameLog's Log, start a `List<string>` with the level and the name, add `$\"{key}={value}\"` for each value, and write them joined with spaces.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Training Yard").AddComponent<TrainingYard>();
                    Application.Run();

                    public class TrainingYard : MonoBehaviour
                    {
                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);
                        private readonly Fighter _ayla = new Fighter("Ayla", 50, 3, 25);
                        private readonly (int Attack, bool Critical)[] _blows = [(11, false), (11, true), (20, true)];

                        void Start()
                        {
                            foreach ((int Attack, bool Critical) blow in _blows)
                            {
                                Debug.Log(_ayla.TakeBlow(blow.Attack, blow.Critical));
                                if (_ayla.Health < 20)
                                {
                                    _log.Warning("health.low", ("fighter", _ayla.Name), ("health", _ayla.Health));
                                }
                                else
                                {
                                    _log.Info("health.left", ("fighter", _ayla.Name), ("health", _ayla.Health));
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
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
                Id = "5.10.5.pc1",
                Title = "Move the rules into Emberfall.Rules",
                Steps = """
                    1. Open Practice. In the Project window, open Assets/Scripts/Rules, where Emberfall.Rules, with No Engine References, has PriceList and Healing.
                    2. Make five MonoBehaviour Scripts there, Damage, Fighter, GameLog, SaveGame and SaveText, and replace everything in each with its file below. Each is a plain class, with the usings it needs at the top.
                    3. Save them all, switch to Unity, and read the Console window.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }
                    }
                    ```

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }
                    }
                    ```

                    ```
                    namespace Emberfall.Rules
                    {
                        public class SaveGame
                        {
                            public SaveGame(string heroName, int level, int gold)
                            {
                                HeroName = heroName;
                                Level = level;
                                Gold = gold;
                            }

                            public string HeroName { get; }

                            public int Level { get; }

                            public int Gold { get; }
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public static class SaveText
                        {
                            public const int Version = 1;

                            public static string Write(SaveGame save) =>
                                $"version={Version}\nname={save.HeroName}\nlevel={save.Level}\ngold={save.Gold}";

                            public static SaveGame Read(string text)
                            {
                                Dictionary<string, string> values = new Dictionary<string, string>();
                                foreach (string line in text.Split('\n'))
                                {
                                    int equals = line.IndexOf('=');
                                    if (equals > 0)
                                    {
                                        values[line.Substring(0, equals)] = line.Substring(equals + 1).Trim();
                                    }
                                }

                                string version = values["version"];
                                if (version != Version.ToString())
                                {
                                    throw new FormatException($"Unknown save version: {version}.");
                                }

                                return new SaveGame(values["name"], int.Parse(values["level"]), int.Parse(values["gold"]));
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets/Scripts/Rules holds Emberfall.Rules, PriceList, Healing, Damage, Fighter, GameLog, SaveGame and SaveText, and the Console window has no red errors: every rule compiles in C# 9, against .NET Standard 2.1, with no Unity at all.
                    """,
                Troubleshooting = """
                    - `The name 'Math' does not exist in the current context` or `The type or namespace name 'List<>' could not be found`: a file is missing `using System;` or `using System.Collections.Generic;` at the top.
                    - An error saying a feature isn't available in C# 9.0: something newer slipped in, such as `[]` for a new list or a primary constructor. Copy the file from the box again.
                    - Errors about Unity's template, such as Start or MonoBehaviour: the template's code is still in a file. Replace everything in it.
                    """,
            },
            new PcTask
            {
                Id = "5.10.5.pc2",
                Title = "Check the moved rules from a script",
                Steps = """
                    1. In Assets/Scripts/Game, make a MonoBehaviour Script called RulesCheck with the code below.
                    2. Open the Market scene. Make an empty game object called Rules Check, add RulesCheck to it, and save the scene.
                    3. Press Play, read the Console window, and stop.

                    ```
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class RulesCheck : MonoBehaviour
                    {
                        void Start()
                        {
                            GameLog log = new GameLog(line => Debug.Log(line), LogLevel.Info);
                            Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                            log.Info("check.started", ("foe", rat.Name));
                            Debug.Log(rat.TakeBlow(11, false));
                            Debug.Log(rat.TakeBlow(11, true));
                            SaveGame loaded = SaveText.Read(SaveText.Write(new SaveGame("Ayla", 1, 5)));
                            log.Info("save.checked", ("hero", loaded.HeroName), ("gold", loaded.Gold));
                        }
                    }
                    ```
                    """,
                Expected = """
                    Among the Market scene's other lines, in some order between the scripts, RulesCheck's four come together, in this order:

                    ```text
                    [Info] check.started foe=Cellar Rat
                    Cellar Rat takes 10 damage.
                    Cellar Rat takes 20 damage.
                    [Info] save.checked hero=Ayla gold=5
                    ```

                    The same answers your phone gives: the rules moved without changing a sum.
                    """,
                Troubleshooting = """
                    - `'Logger' is an ambiguous reference`: GameLog is still called Logger somewhere. Rename it to GameLog in GameLog.cs and here.
                    - RulesCheck.cs can't find GameLog or Fighter: it isn't in Assets/Scripts/Game, or Emberfall.Game has lost its reference to Emberfall.Rules.
                    - A KeyNotFoundException: SaveText.Read didn't find a name, usually because Write was changed. Check both against the boxes.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.10.5.d1",
                Prompt = """
                    These rules, moved and run on their own, don't compile: **CS0103**, The name 'Mathf' does not exist in the current context. Mathf is Unity's, and Emberfall.Rules has no Unity. Fix it so it prints:

                    ```text
                    11 through 3 armour: 8 damage.
                    2 through 5 armour: 1 damage.
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    Console.WriteLine($"11 through 3 armour: {Damage.Hit(11, 3)} damage.");
                    Console.WriteLine($"2 through 5 armour: {Damage.Hit(2, 5)} damage.");

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Mathf.Max(1, attack - armour);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "11 through 3 armour: 8 damage.\n2 through 5 armour: 1 damage.",
                Hint = "Which class does the same job, but belongs to .NET rather than to Unity?",
                Solution = """
                    using Emberfall.Rules;

                    Console.WriteLine($"11 through 3 armour: {Damage.Hit(11, 3)} damage.");
                    Console.WriteLine($"2 through 5 armour: {Damage.Hit(2, 5)} damage.");

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.10.5.d2",
                Prompt = """
                    Since Fighter lost its primary constructor, the rat has lost its name: the lines come out as ` takes 10 damage.` and `: 30 health left.` Fix it so it logs:

                    ```text
                    Cellar Rat takes 10 damage.
                    Cellar Rat: 30 health left.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<Sparring>();
                    Application.Run();

                    public class Sparring : MonoBehaviour
                    {
                        private readonly Fighter _rat = new Fighter("Cellar Rat", 40, 1, 0);

                        void Start()
                        {
                            Debug.Log(_rat.TakeBlow(11, false));
                            Debug.Log($"{_rat.Name}: {_rat.Health} health left.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Cellar Rat takes 10 damage.\nCellar Rat: 30 health left.",
                Hint = "Read the constructor's first line slowly. Which name is the parameter, and which is the property? C# tells them apart by the capital letter.",
                Solution = """
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<Sparring>();
                    Application.Run();

                    public class Sparring : MonoBehaviour
                    {
                        private readonly Fighter _rat = new Fighter("Cellar Rat", 40, 1, 0);

                        void Start()
                        {
                            Debug.Log(_rat.TakeBlow(11, false));
                            Debug.Log($"{_rat.Name}: {_rat.Health} health left.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why can't Part 4's rules go into Unity exactly as they were written?",
                null,
                ["Unity understands C# up to C# 9 and builds against .NET Standard 2.1, so newer C# and newer .NET features must be written the older way", "Unity can't run rules at all", "The rules use Debug.Log", "Unity only accepts MonoBehaviours"],
                0,
                "The sums move unchanged. Primary constructors, collection expressions, records, ThrowIfNegative, TimeProvider and System.Text.Json are what change."),
            new QuizQuestion(
                "What does `ArgumentOutOfRangeException.ThrowIfNegative(attack);` become?",
                null,
                ["if (attack < 0) { throw new ArgumentOutOfRangeException(nameof(attack)); }", "Debug.LogError(\"attack\");", "attack = Math.Max(0, attack);", "Nothing: the check can be dropped"],
                0,
                "ThrowIfNegative came with .NET 8. The check by hand does the same, and still names the parameter."),
            new QuizQuestion(
                "Why is Emberfall's logger called GameLog rather than Logger?",
                null,
                ["UnityEngine has a Logger class, so a script using both would get CS0104, an ambiguous reference", "Logger is a C# keyword", "Unity's rules forbid the name", "GameLog is shorter"],
                0,
                "Lesson 1.18.5's CS0104 again: two namespaces offering one name. A name of its own avoids it everywhere."),
            new QuizQuestion(
                "How does a moved Fighter replace its primary constructor?",
                null,
                ["An ordinary constructor sets Name and Health and keeps armour and resistance in readonly fields", "It makes every value public", "It uses init accessors", "It keeps the primary constructor and adds a using"],
                0,
                "Readonly fields set once by the constructor do what the primary constructor's parameters did."),
            new QuizQuestion(
                "Why do the moved rules save as lines of text rather than JSON?",
                null,
                ["System.Text.Json isn't in .NET Standard 2.1, and JsonUtility is Unity's, so the rules can use neither", "JSON is too slow", "Text files are smaller", "Unity can't write files"],
                0,
                "Unit 10.1 builds Emberfall's real saves. For now, one value a line, version first, keeps the rules Unity-free."),
        ],
        RecapCards =
        [
            new RecapCard("5.10.5.c1", "What do Unity's scripts build with?", "C# up to C# 9, in Unity 6 and Unity 7's previews, against .NET Standard 2.1, which lacks newer .NET features such as ThrowIfNegative and TimeProvider."),
            new RecapCard("5.10.5.c2", "What becomes of a primary constructor when a rule moves to Unity?", "An ordinary constructor that sets the properties and readonly fields the class uses."),
            new RecapCard("5.10.5.c3", "Why is the logger called GameLog in Unity?", "UnityEngine has a Logger class, so a script using both would get CS0104, an ambiguous reference."),
            new RecapCard("5.10.5.c4", "What does a moved rules file need at its top in Unity?", "The usings Unity doesn't add for you, such as using System; and using System.Collections.Generic;."),
        ],
    };

    private static LessonContent ProjectEmberfallsProjectTidyAndSplit() => new()
    {
        LessonId = "5.10.6",
        Concept = """
            **What you'll build:** Emberfall's Unity project, tidied and split. Its scripts get a folder of their own, and two assemblies: Emberfall.Rules, with No Engine References, holding the rules you moved in lesson 5.10.5, and Emberfall.Game, holding every script, with references to the rules and to the packages its scripts use. To prove the split works, a Sparring scene holds a match between Ayla and a cellar rat, fought with nothing but the moved rules: a round a second, every event in the GameLog, and the result saved as text. On your phone you build the match step by step; at your PC you split Emberfall for real, play it, and commit it.

            **A sample run:** the finished match.

            ```text
            [Info] match.started hero=Ayla foe=Cellar Rat
            [Info] round.started round=1
            Cellar Rat takes 10 damage.
            Ayla takes 3 damage.
            [Info] round.started round=2
            Cellar Rat takes 10 damage.
            Ayla takes 3 damage.
            [Info] round.started round=3
            Cellar Rat takes 20 damage.
            [Info] match.won hero=Ayla rounds=3 health=44
            [Info] game.saved hero=Ayla level=1 gold=17
            Loaded from sparring.txt: Ayla, level 1, 17 gold.
            ```

            Ayla hits for 11 through the rat's 1 armour, 10 a blow, doubled every third round; the rat bites for 6 through her 3 armour. The rat's 40 health and 6 bite are the Cellar Rat's numbers from lesson 5.7.8.

            **The plan:**

            1. The damage rules, on their own: Damage, in a program with no engine.
            2. Fighters: Fighter, with IsDown.
            3. The game's log: LogLevel and GameLog, writing to the console.
            4. The match: the engine comes in, and a SparringMatch script fights the rounds.
            5. A round a second: Start becomes a coroutine.
            6. A save to keep: SaveGame and SaveText, and the match saves Ayla's gold.

            Each step starts from your code for the step before, with the comment `// Emberfall: the sparring match` at the top. Steps 1 to 3 never mention the engine, which proves the rules need no Unity. From step 4 the rules don't change at all: only the script and the lines that build the scene. Then the PC tasks tidy Emberfall's folders, make its two assemblies, bring the rules across from Practice, play the match and the rest of the game, and commit it all to Git.
            """,
        UnderTheHood = """
            **Sort first.** Before moving anything, list every class and ask one question: does it need a game object, a frame, the Inspector or a key? Damage, Fighter, GameLog and the save don't, so they're rules. MainMenu, RoomScreen and SparringMatch do, so they're scripts. That list is the split.

            **Draw the arrows.** Game uses Rules; Game uses the Input System, Unity UI and TextMeshPro. Rules uses nothing. With the arrows drawn, the Inspector's references are just copying them in, and a circle shows on paper before Unity ever complains.

            **Rules without the engine first.** If the rules build and run in a program that never mentions the engine, they'll compile in an assembly with No Engine References. That's why the first three steps are plain C#: each one is a check you get for free.

            **One move at a time, and play after each.** Tidy the folders, then play. Add the rules' assembly, then check the Console window. Add the game's, fix its references, then play again. A problem found straight after one small change has only one place to be. Commit when the whole game plays, not before.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller split: the night watch",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Watchtower").AddComponent<NightWatch>();
                Application.Run();

                public class NightWatch : MonoBehaviour
                {
                    private readonly Watch _watch = new Watch(3, line => Debug.Log(line));

                    IEnumerator Start()
                    {
                        while (!_watch.IsOver)
                        {
                            _watch.PassHour();
                            yield return new WaitForSeconds(1f);
                        }

                        Debug.Log("Dawn.");
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Watch
                    {
                        private readonly Action<string> _report;
                        private readonly int _hours;
                        private int _passed;

                        public Watch(int hours, Action<string> report)
                        {
                            _hours = hours;
                            _report = report;
                        }

                        public bool IsOver => _passed == _hours;

                        public void PassHour()
                        {
                            _passed++;
                            _report($"Hour {_passed} of {_hours}: all quiet.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Hour 1 of 3: all quiet.
                Hour 2 of 3: all quiet.
                Hour 3 of 3: all quiet.
                Dawn.
                ```

                The project's shape in miniature. The rule, Watch, counts the hours and says what happened through the Action it was given; it knows nothing of frames or seconds. The script owns one, and its coroutine passes an hour, then waits a second, until the watch is over. In Unity, Watch would go in Emberfall.Rules and NightWatch in Emberfall.Game.

                **Try this:** make it a watch of 5 hours. Two more hours pass, a second apart, before dawn.
                """),
            new WorkedExample(
                "The rules first, on their own",
                """
                using Emberfall.Rules;

                Inn inn = new Inn(1);
                Console.WriteLine(inn.Stay("Ayla", 3));
                Console.WriteLine(inn.Stay("Brom", 0));

                namespace Emberfall.Rules
                {
                    public class Inn
                    {
                        private readonly int _pricePerNight;

                        public Inn(int pricePerNight)
                        {
                            _pricePerNight = pricePerNight;
                        }

                        public string Stay(string hero, int nights) =>
                            nights <= 0 ? $"{hero} doesn't stay." : $"{hero} stays {nights} nights for {nights * _pricePerNight} gold.";
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla stays 3 nights for 3 gold.
                Brom doesn't stay.
                ```

                A rule checked before any script exists, the way the project's first three steps work. With no engine in the program, the inn's rules can't lean on Unity by accident; once they give the right answers here, a script can use them. In Emberfall a night at the inn costs 1 gold at every level, which is why the Inn is made with 1.

                **Try this:** call `inn.Stay("Ayla", 1)`. It says `1 nights`: a rule worth fixing before any script depends on it.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Fighter rat = new Fighter("Cellar Rat", 30, 1, 0);
                int round = 0;
                while (!rat.IsDown)
                {
                    round++;
                    Console.WriteLine(rat.TakeBlow(11, round % 2 == 0));
                }

                Console.WriteLine($"Down in {round} rounds.");

                // Damage and Fighter as in step 2.
                """,
                "This rat has 30 health, and every second blow is critical. What's the last line?",
                ["Down in 2 rounds.", "Down in 3 rounds.", "Down in 4 rounds.", "Down in 1 rounds."],
                0,
                "The first blow does 10, leaving 20. The second is critical, 20, which takes the rat to 0, so the loop stops after round 2."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                SparringMatch match = new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                match.Gold = 20;
                Application.Run();

                public class SparringMatch : MonoBehaviour
                {
                    public int Gold = 12;
                    public int Prize = 5;

                    void Start()
                    {
                        Debug.Log($"Ayla would save {Gold + Prize} gold.");
                    }
                }
                """,
                "What does this log?",
                ["Ayla would save 25 gold.", "Ayla would save 17 gold.", "Ayla would save 20 gold.", "Ayla would save 12 gold."],
                0,
                "The set-up lines set Gold to 20 after AddComponent and before Start, as the Inspector would, so the field's 12 is replaced. 20 + 5 is 25."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.10.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the damage rules, on their own",
                Prompt = """
                    Start Emberfall's sparring match with its rules, in a program with no engine at all. Put `// Emberfall: the sparring match` at the top, then lesson 5.10.5's whole Damage, in namespace Emberfall.Rules: Hit, Critical and Resist, with their checks written by hand. The top-level statements print four sums:

                    ```text
                    11 through 1 armour: 10
                    6 through 3 armour: 3
                    A critical 10: 20
                    20 against 25% resistance: 15
                    ```
                    """,
                ExpectedOutput = "11 through 1 armour: 10\n6 through 3 armour: 3\nA critical 10: 20\n20 against 25% resistance: 15",
                MustContain = ["// Emberfall: the sparring match", "namespace Emberfall.Rules", "throw new ArgumentOutOfRangeException(nameof(attack));", "throw new ArgumentOutOfRangeException(nameof(percent));"],
                MustNotContain = ["Sharpen.Engine", "ThrowIfNegative", ": 10\")", ": 20\")"],
                Hint = "Each line is a Console.WriteLine with an interpolated string, such as $\"11 through 1 armour: {Damage.Hit(11, 1)}\". Resist's check is one if with ||.",
                Solution = """
                    // Emberfall: the sparring match
                    using Emberfall.Rules;

                    Console.WriteLine($"11 through 1 armour: {Damage.Hit(11, 1)}");
                    Console.WriteLine($"6 through 3 armour: {Damage.Hit(6, 3)}");
                    Console.WriteLine($"A critical 10: {Damage.Critical(10)}");
                    Console.WriteLine($"20 against 25% resistance: {Damage.Resist(20, 25)}");

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: fighters",
                Prompt = """
                    Add lesson 5.10.5's Fighter to the rules, with its ordinary constructor and `public bool IsDown => Health == 0;`. Replace the top-level statements: make a Cellar Rat with 40 health, 1 armour and no resistance, print what two blows of 11 give back, the second one critical, and then its health and IsDown:

                    ```text
                    Cellar Rat takes 10 damage.
                    Cellar Rat takes 20 damage.
                    Cellar Rat: 10 health left. Down: False
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the sparring match
                    using Emberfall.Rules;

                    Console.WriteLine($"11 through 1 armour: {Damage.Hit(11, 1)}");
                    Console.WriteLine($"6 through 3 armour: {Damage.Hit(6, 3)}");
                    Console.WriteLine($"A critical 10: {Damage.Critical(10)}");
                    Console.WriteLine($"20 against 25% resistance: {Damage.Resist(20, 25)}");

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Cellar Rat takes 10 damage.\nCellar Rat takes 20 damage.\nCellar Rat: 10 health left. Down: False",
                MustContain = ["// Emberfall: the sparring match", "public Fighter(string name, int maxHealth, int armour, int resistance)", "public bool IsDown => Health == 0;"],
                MustNotContain = ["Sharpen.Engine", "class Fighter("],
                Hint = "The last line is $\"{rat.Name}: {rat.Health} health left. Down: {rat.IsDown}\". A bool in an interpolated string prints as True or False.",
                Solution = """
                    // Emberfall: the sparring match
                    using Emberfall.Rules;

                    Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                    Console.WriteLine(rat.TakeBlow(11, false));
                    Console.WriteLine(rat.TakeBlow(11, true));
                    Console.WriteLine($"{rat.Name}: {rat.Health} health left. Down: {rat.IsDown}");

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the game's log",
                Prompt = """
                    Add LogLevel and GameLog to the rules, as in lesson 5.10.5, with named values. Replace the top-level statements: a GameLog that writes through `line => Console.WriteLine(line)` at Info, the Cellar Rat, an Info `match.started` with the hero Ayla and the foe's name, the first blow's line, a Debug `blow.checked` with the rat's health, and a Warning `foe.wounded` with its name and health:

                    ```text
                    [Info] match.started hero=Ayla foe=Cellar Rat
                    Cellar Rat takes 10 damage.
                    [Warning] foe.wounded foe=Cellar Rat health=30
                    ```

                    The Debug line is below Info, so it isn't written.
                    """,
                StarterCode = """
                    // Emberfall: the sparring match
                    using Emberfall.Rules;

                    Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                    Console.WriteLine(rat.TakeBlow(11, false));
                    Console.WriteLine(rat.TakeBlow(11, true));
                    Console.WriteLine($"{rat.Name}: {rat.Health} health left. Down: {rat.IsDown}");

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[Info] match.started hero=Ayla foe=Cellar Rat\nCellar Rat takes 10 damage.\n[Warning] foe.wounded foe=Cellar Rat health=30",
                MustContain = ["// Emberfall: the sparring match", "class GameLog", "params (string Key, object Value)[] values", "line => Console.WriteLine(line)"],
                MustNotContain = ["Sharpen.Engine", "class Logger", "health=30"],
                Hint = "A named value is a tuple, such as (\"foe\", rat.Name). Log puts the level in square brackets, then the name, then key=value for each value, joined with spaces.",
                Solution = """
                    // Emberfall: the sparring match
                    using Emberfall.Rules;

                    GameLog log = new GameLog(line => Console.WriteLine(line), LogLevel.Info);
                    Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                    log.Info("match.started", ("hero", "Ayla"), ("foe", rat.Name));
                    Console.WriteLine(rat.TakeBlow(11, false));
                    log.Debug("blow.checked", ("health", rat.Health));
                    log.Warning("foe.wounded", ("foe", rat.Name), ("health", rat.Health));

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the match",
                Prompt = """
                    Now the table. Replace the top-level statements with the engine's: add `using Sharpen.Engine;` under the comment, and a game object called Sparring Ground with a `SparringMatch` script. The script has a GameLog writing through `line => Debug.Log(line)` at Info. Its Start makes Ayla (50 health, 3 armour, no resistance) and the Cellar Rat, logs `match.started`, then fights rounds until one is down: each round Ayla hits the rat for 11, critical every third round (`round % 3 == 0`), and if the rat is still up, it bites Ayla for 6. At the end it logs Info `match.won` with the hero, the rounds and her health, or Warning `match.lost` with the hero and the rounds:

                    ```text
                    [Info] match.started hero=Ayla foe=Cellar Rat
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    Cellar Rat takes 20 damage.
                    [Info] match.won hero=Ayla rounds=3 health=44
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the sparring match
                    using Emberfall.Rules;

                    GameLog log = new GameLog(line => Console.WriteLine(line), LogLevel.Info);
                    Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                    log.Info("match.started", ("hero", "Ayla"), ("foe", rat.Name));
                    Console.WriteLine(rat.TakeBlow(11, false));
                    log.Debug("blow.checked", ("health", rat.Health));
                    log.Warning("foe.wounded", ("foe", rat.Name), ("health", rat.Health));

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[Info] match.started hero=Ayla foe=Cellar Rat\nCellar Rat takes 10 damage.\nAyla takes 3 damage.\nCellar Rat takes 10 damage.\nAyla takes 3 damage.\nCellar Rat takes 20 damage.\n[Info] match.won hero=Ayla rounds=3 health=44",
                MustContain = ["// Emberfall: the sparring match", "class SparringMatch : MonoBehaviour", "line => Debug.Log(line)", "round % 3 == 0", "while (!ayla.IsDown && !rat.IsDown)"],
                MustNotContain = ["rounds=3", "health=44"],
                Hint = "Keep a round counter outside the while, and add 1 at the start of each round. The rules don't change at all: only the top of the file and the new script.",
                Solution = """
                    // Emberfall: the sparring match
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                    Application.Run();

                    public class SparringMatch : MonoBehaviour
                    {
                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        void Start()
                        {
                            Fighter ayla = new Fighter("Ayla", 50, 3, 0);
                            Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                            _log.Info("match.started", ("hero", ayla.Name), ("foe", rat.Name));
                            int round = 0;
                            while (!ayla.IsDown && !rat.IsDown)
                            {
                                round++;
                                Debug.Log(rat.TakeBlow(11, round % 3 == 0));
                                if (!rat.IsDown)
                                {
                                    Debug.Log(ayla.TakeBlow(6, false));
                                }
                            }

                            if (ayla.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", ayla.Name), ("rounds", round));
                            }
                            else
                            {
                                _log.Info("match.won", ("hero", ayla.Name), ("rounds", round), ("health", ayla.Health));
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: a round a second",
                Prompt = """
                    Give the player time to read: make Start a coroutine, `IEnumerator Start()`, with `using System.Collections;` at the top. At the start of each round, log Info `round.started` with the round's number, and at the end of each round wait a second with `yield return new WaitForSeconds(1f);`:

                    ```text
                    [Info] match.started hero=Ayla foe=Cellar Rat
                    [Info] round.started round=1
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    [Info] round.started round=2
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    [Info] round.started round=3
                    Cellar Rat takes 20 damage.
                    [Info] match.won hero=Ayla rounds=3 health=44
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the sparring match
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                    Application.Run();

                    public class SparringMatch : MonoBehaviour
                    {
                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        void Start()
                        {
                            Fighter ayla = new Fighter("Ayla", 50, 3, 0);
                            Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                            _log.Info("match.started", ("hero", ayla.Name), ("foe", rat.Name));
                            int round = 0;
                            while (!ayla.IsDown && !rat.IsDown)
                            {
                                round++;
                                Debug.Log(rat.TakeBlow(11, round % 3 == 0));
                                if (!rat.IsDown)
                                {
                                    Debug.Log(ayla.TakeBlow(6, false));
                                }
                            }

                            if (ayla.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", ayla.Name), ("rounds", round));
                            }
                            else
                            {
                                _log.Info("match.won", ("hero", ayla.Name), ("rounds", round), ("health", ayla.Health));
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[Info] match.started hero=Ayla foe=Cellar Rat\n[Info] round.started round=1\nCellar Rat takes 10 damage.\nAyla takes 3 damage.\n[Info] round.started round=2\nCellar Rat takes 10 damage.\nAyla takes 3 damage.\n[Info] round.started round=3\nCellar Rat takes 20 damage.\n[Info] match.won hero=Ayla rounds=3 health=44",
                MustContain = ["// Emberfall: the sparring match", "IEnumerator Start()", "yield return new WaitForSeconds(1f);", "\"round.started\""],
                MustNotContain = ["round=1"],
                Hint = "Unity runs an IEnumerator Start as a coroutine (lesson 5.8.2). The wait goes inside the while, after the blows, so the end of the match comes a second after the last round.",
                Solution = """
                    // Emberfall: the sparring match
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                    Application.Run();

                    public class SparringMatch : MonoBehaviour
                    {
                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        IEnumerator Start()
                        {
                            Fighter ayla = new Fighter("Ayla", 50, 3, 0);
                            Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                            _log.Info("match.started", ("hero", ayla.Name), ("foe", rat.Name));
                            int round = 0;
                            while (!ayla.IsDown && !rat.IsDown)
                            {
                                round++;
                                _log.Info("round.started", ("round", round));
                                Debug.Log(rat.TakeBlow(11, round % 3 == 0));
                                if (!rat.IsDown)
                                {
                                    Debug.Log(ayla.TakeBlow(6, false));
                                }

                                yield return new WaitForSeconds(1f);
                            }

                            if (ayla.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", ayla.Name), ("rounds", round));
                            }
                            else
                            {
                                _log.Info("match.won", ("hero", ayla.Name), ("rounds", round), ("health", ayla.Health));
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.10.6.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: a save to keep",
                Prompt = """
                    Finish the match with a save. Add lesson 5.10.5's SaveGame and SaveText to the rules. Give SparringMatch four serialized fields, so the Inspector can change them: `_savePath` ("sparring.txt"), `_level` (1), `_gold` (12) and `_prize` (5). If Ayla loses, log the Warning and `yield break;`. If she wins, log `match.won`, then call a private `Save` method with a SaveGame for Ayla, her level and her gold plus the prize. Save writes SaveText's text to the save path with File.WriteAllText, logs Info `game.saved` with the hero, level and gold, reads the file back with SaveText.Read and logs what it loaded. The finished match:

                    ```text
                    [Info] match.started hero=Ayla foe=Cellar Rat
                    [Info] round.started round=1
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    [Info] round.started round=2
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    [Info] round.started round=3
                    Cellar Rat takes 20 damage.
                    [Info] match.won hero=Ayla rounds=3 health=44
                    [Info] game.saved hero=Ayla level=1 gold=17
                    Loaded from sparring.txt: Ayla, level 1, 17 gold.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the sparring match
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                    Application.Run();

                    public class SparringMatch : MonoBehaviour
                    {
                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        IEnumerator Start()
                        {
                            Fighter ayla = new Fighter("Ayla", 50, 3, 0);
                            Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                            _log.Info("match.started", ("hero", ayla.Name), ("foe", rat.Name));
                            int round = 0;
                            while (!ayla.IsDown && !rat.IsDown)
                            {
                                round++;
                                _log.Info("round.started", ("round", round));
                                Debug.Log(rat.TakeBlow(11, round % 3 == 0));
                                if (!rat.IsDown)
                                {
                                    Debug.Log(ayla.TakeBlow(6, false));
                                }

                                yield return new WaitForSeconds(1f);
                            }

                            if (ayla.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", ayla.Name), ("rounds", round));
                            }
                            else
                            {
                                _log.Info("match.won", ("hero", ayla.Name), ("rounds", round), ("health", ayla.Health));
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[Info] match.started hero=Ayla foe=Cellar Rat\n[Info] round.started round=1\nCellar Rat takes 10 damage.\nAyla takes 3 damage.\n[Info] round.started round=2\nCellar Rat takes 10 damage.\nAyla takes 3 damage.\n[Info] round.started round=3\nCellar Rat takes 20 damage.\n[Info] match.won hero=Ayla rounds=3 health=44\n[Info] game.saved hero=Ayla level=1 gold=17\nLoaded from sparring.txt: Ayla, level 1, 17 gold.",
                MustContain = ["// Emberfall: the sparring match", "class SaveText", "SaveText.Write(", "SaveText.Read(", "File.WriteAllText(_savePath", "[SerializeField] private int _prize = 5;"],
                MustNotContain = ["gold=17", "17 gold", "record SaveGame"],
                Hint = "yield break ends a coroutine early (lesson 3.4.4), so the winning lines can follow the if without an else. Save logs the loaded line as $\"Loaded from {_savePath}: {loaded.HeroName}, level {loaded.Level}, {loaded.Gold} gold.\".",
                Solution = """
                    // Emberfall: the sparring match
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                    Application.Run();

                    public class SparringMatch : MonoBehaviour
                    {
                        [SerializeField] private string _savePath = "sparring.txt";
                        [SerializeField] private int _level = 1;
                        [SerializeField] private int _gold = 12;
                        [SerializeField] private int _prize = 5;

                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        IEnumerator Start()
                        {
                            Fighter ayla = new Fighter("Ayla", 50, 3, 0);
                            Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                            _log.Info("match.started", ("hero", ayla.Name), ("foe", rat.Name));
                            int round = 0;
                            while (!ayla.IsDown && !rat.IsDown)
                            {
                                round++;
                                _log.Info("round.started", ("round", round));
                                Debug.Log(rat.TakeBlow(11, round % 3 == 0));
                                if (!rat.IsDown)
                                {
                                    Debug.Log(ayla.TakeBlow(6, false));
                                }

                                yield return new WaitForSeconds(1f);
                            }

                            if (ayla.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", ayla.Name), ("rounds", round));
                                yield break;
                            }

                            _log.Info("match.won", ("hero", ayla.Name), ("rounds", round), ("health", ayla.Health));
                            Save(new SaveGame(ayla.Name, _level, _gold + _prize));
                        }

                        private void Save(SaveGame save)
                        {
                            File.WriteAllText(_savePath, SaveText.Write(save));
                            _log.Info("game.saved", ("hero", save.HeroName), ("level", save.Level), ("gold", save.Gold));
                            SaveGame loaded = SaveText.Read(File.ReadAllText(_savePath));
                            Debug.Log($"Loaded from {_savePath}: {loaded.HeroName}, level {loaded.Level}, {loaded.Gold} gold.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }

                        public class SaveGame
                        {
                            public SaveGame(string heroName, int level, int gold)
                            {
                                HeroName = heroName;
                                Level = level;
                                Gold = gold;
                            }

                            public string HeroName { get; }

                            public int Level { get; }

                            public int Gold { get; }
                        }

                        public static class SaveText
                        {
                            public const int Version = 1;

                            public static string Write(SaveGame save) =>
                                $"version={Version}\nname={save.HeroName}\nlevel={save.Level}\ngold={save.Gold}";

                            public static SaveGame Read(string text)
                            {
                                Dictionary<string, string> values = new Dictionary<string, string>();
                                foreach (string line in text.Split('\n'))
                                {
                                    int equals = line.IndexOf('=');
                                    if (equals > 0)
                                    {
                                        values[line.Substring(0, equals)] = line.Substring(equals + 1).Trim();
                                    }
                                }

                                string version = values["version"];
                                if (version != Version.ToString())
                                {
                                    throw new FormatException($"Unknown save version: {version}.");
                                }

                                return new SaveGame(values["name"], int.Parse(values["level"]), int.Parse(values["gold"]));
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
                Id = "5.10.6.pc1",
                Title = "Tidy Emberfall's folders",
                Steps = """
                    1. Open Emberfall from Unity Hub. In the Project window, click Assets. It holds Data, Prefabs and Scenes from earlier units, folders the template and packages made, such as Settings and TextMesh Pro, and all of Emberfall's scripts, loose at the top.
                    2. Right-click Assets, choose Create > Folder, and name it Scripts. Inside Scripts, make two more folders, Game and Rules. Emberfall has no pictures yet, so Art waits for the first one.
                    3. Click Assets. In the right-hand side, click the first script, hold Shift and click the last, then hold Ctrl and click anything selected that isn't a script, such as an InputSystem_Actions asset the template made, to leave it out.
                    4. Drag the selection onto Scripts/Game in the folder list on the left. Read the Console window.
                    5. Open Assets/Scenes/Boot and press Play. Click New game, type a name and press Enter, look at the cellar's screen, and stop.
                    """,
                Expected = """
                    The top of Assets holds only folders, and whatever non-script assets the template made. Assets/Scripts/Game holds every script from units 5.1 to 5.9, such as Startup, CellarRoom, MainMenu and RoomScreen. The Console window has no red errors, and the game plays exactly as in lesson 5.9.10: scenes find their scripts by the IDs in the meta files, which moved with them.
                    """,
                Troubleshooting = """
                    - A script is still at the top of Assets: drag it into Scripts/Game too. Anything with the C# icon belongs there.
                    - A component shows as a missing script: that script was moved or renamed outside Unity at some point. Close Unity, put the .cs file and its .meta file back together in File Explorer, and open Emberfall again.
                    - Unity won't play, saying all compiler errors have to be fixed: read the first red error and fix that script. The move itself changes no code.
                    """,
            },
            new PcTask
            {
                Id = "5.10.6.pc2",
                Title = "The Rules assembly",
                Steps = """
                    1. Click Assets/Scripts/Rules. Choose Assets > Create > Scripting > Assembly Definition, and name it Emberfall.Rules.
                    2. Click Emberfall.Rules. In the Inspector, under General Options, tick No Engine References, and click Apply.
                    3. In File Explorer, open Practice's folder, then Assets/Scripts/Rules, where lesson 5.10.5 put the moved rules. Select Damage.cs, Fighter.cs, GameLog.cs, SaveGame.cs and SaveText.cs, the .cs files only, and copy them with Ctrl+C.
                    4. Open Emberfall's Assets/Scripts/Rules in File Explorer, and paste them with Ctrl+V.
                    5. Switch to Unity. It imports the five files and gives each a meta file of its own. Read the Console window.
                    """,
                Expected = """
                    Emberfall's Assets/Scripts/Rules holds Emberfall.Rules and the five rules: Damage, Fighter, GameLog, SaveGame and SaveText, each with a meta file Unity made. The Console window has no red errors: the rules need nothing from Unity, and compile in their own assembly.
                    """,
                Troubleshooting = """
                    - You didn't do lesson 5.10.5's PC tasks: in Emberfall's Rules, make the five scripts from that lesson's first task instead.
                    - PriceList or Healing came across as well: delete them from Emberfall in the Project window. They were Practice's.
                    - A red error from Fighter.cs about Damage: Damage.cs didn't come across. Copy it too.
                    """,
            },
            new PcTask
            {
                Id = "5.10.6.pc3",
                Title = "The Game assembly",
                Steps = """
                    1. Click Assets/Scripts/Game. Choose Assets > Create > Scripting > Assembly Definition, and name it Emberfall.Game. Read the Console window.
                    2. Click Emberfall.Game. Under Assembly Definition References, click + four times. For each new slot, click the small circle at its right and pick one of these from the list: Emberfall.Rules, Unity.InputSystem, Unity.TextMeshPro and UnityEngine.UI.
                    3. Click Apply, and read the Console window again.
                    4. Open Boot, press Play, and play as far as the cellar's screen, as in the first task. Stop.
                    """,
                Expected = """
                    After step 1, red errors such as `The type or namespace name 'TMPro' could not be found` and `The type or namespace name 'InputSystem' does not exist in the namespace 'UnityEngine'`: Emberfall's scripts are an assembly of their own now, which only gets the package assemblies it lists (lesson 5.10.4). After step 3, Assembly Definition References lists all four, and the errors have gone. The game plays exactly as before.
                    """,
                Troubleshooting = """
                    - An error about TMPro is left: Unity.TextMeshPro is missing, or you picked a TextMeshPro assembly whose name ends in Editor. Pick Unity.TextMeshPro itself.
                    - An error about UI in UnityEngine: add UnityEngine.UI. An error about InputSystem: add Unity.InputSystem.
                    - `Assembly with cyclic references detected`: Emberfall.Game went into Emberfall.Rules' list. Take it out there, and Apply.
                    """,
            },
            new PcTask
            {
                Id = "5.10.6.pc4",
                Title = "The sparring match",
                Steps = """
                    1. In Assets/Scripts/Game, make a MonoBehaviour Script called SparringMatch with the code below: your step 6 script, as Unity has it, with the usings Unity needs.
                    2. In Assets/Scenes, make a new scene called Sparring, and open it. Make an empty game object called Sparring Ground, add SparringMatch to it, and save the scene.
                    3. Make sure Clear on Play is on in the Console window. Press Play, wait for the last line, read the Console window, and stop.
                    4. Click Sparring Ground, set Gold to 20 in its Sparring Match component, and play again. Then set Gold back to 12, and save the scene.

                    ```
                    using System.Collections;
                    using System.IO;
                    using Emberfall.Rules;
                    using UnityEngine;

                    public class SparringMatch : MonoBehaviour
                    {
                        [SerializeField] private string _savePath = "sparring.txt";
                        [SerializeField] private int _level = 1;
                        [SerializeField] private int _gold = 12;
                        [SerializeField] private int _prize = 5;

                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        IEnumerator Start()
                        {
                            Fighter ayla = new Fighter("Ayla", 50, 3, 0);
                            Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                            _log.Info("match.started", ("hero", ayla.Name), ("foe", rat.Name));
                            int round = 0;
                            while (!ayla.IsDown && !rat.IsDown)
                            {
                                round++;
                                _log.Info("round.started", ("round", round));
                                Debug.Log(rat.TakeBlow(11, round % 3 == 0));
                                if (!rat.IsDown)
                                {
                                    Debug.Log(ayla.TakeBlow(6, false));
                                }

                                yield return new WaitForSeconds(1f);
                            }

                            if (ayla.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", ayla.Name), ("rounds", round));
                                yield break;
                            }

                            _log.Info("match.won", ("hero", ayla.Name), ("rounds", round), ("health", ayla.Health));
                            Save(new SaveGame(ayla.Name, _level, _gold + _prize));
                        }

                        private void Save(SaveGame save)
                        {
                            File.WriteAllText(_savePath, SaveText.Write(save));
                            _log.Info("game.saved", ("hero", save.HeroName), ("level", save.Level), ("gold", save.Gold));
                            SaveGame loaded = SaveText.Read(File.ReadAllText(_savePath));
                            Debug.Log($"Loaded from {_savePath}: {loaded.HeroName}, level {loaded.Level}, {loaded.Gold} gold.");
                        }
                    }
                    ```
                    """,
                Expected = """
                    The first play logs the sample run's twelve lines, a round about a second apart:

                    ```text
                    [Info] match.started hero=Ayla foe=Cellar Rat
                    [Info] round.started round=1
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    [Info] round.started round=2
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    [Info] round.started round=3
                    Cellar Rat takes 20 damage.
                    [Info] match.won hero=Ayla rounds=3 health=44
                    [Info] game.saved hero=Ayla level=1 gold=17
                    Loaded from sparring.txt: Ayla, level 1, 17 gold.
                    ```

                    A file called sparring.txt appears in Emberfall's folder, beside Assets. With Gold at 20, the save is `gold=25` and the last line says 25 gold. The Sparring scene isn't on the scene list: it plays on its own, like the trap room.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Emberfall' could not be found`, from SparringMatch.cs: it isn't in Scripts/Game, or Emberfall.Game has lost its reference to Emberfall.Rules.
                    - Only the first few lines appear: the game was stopped too soon. Each round waits a second; wait for the Loaded line.
                    - Gold went back to 12 by itself: you changed it while playing, and Play mode's changes are undone when it stops (lesson 5.1.5). Change it in Edit mode.
                    """,
            },
            new PcTask
            {
                Id = "5.10.6.pc5",
                Title = "Commit and push",
                Steps = """
                    1. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    2. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets Packages
                    git status
                    git commit -m "Tidy the folders and split the scripts into Rules and Game assemblies"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The first git status lists each moved script, with its .meta file, as deleted from the top of Assets; as untracked, Assets/Scripts/, Assets/Scripts.meta, and the Sparring scene with its .meta file; Packages/manifest.json and Packages/packages-lock.json as modified, if lesson 5.10.4 installed the Test Framework; and sparring.txt and save.txt as untracked. The second lists the moves as renamed, such as `renamed:    Assets/MainMenu.cs -> Assets/Scripts/Game/MainMenu.cs`, and as new files the two .asmdef files, the five rules, SparringMatch and the Sparring scene, each with its meta file. sparring.txt and save.txt stay untracked: they're saves, not the game. git push ends with `main -> main`, and git log --oneline shows the new commit at the top.
                    """,
                Troubleshooting = """
                    - A .cs, .asmdef or .unity file is listed without its .meta file: Unity hasn't finished saving. Switch to Unity, choose File > Save Project, and add again.
                    - sparring.txt is under Changes to be committed: you added more than Assets and Packages. Type `git restore --staged sparring.txt` before you commit (lesson 5.2.3).
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.10.6.d1",
                Prompt = """
                    Every blow comes out wrong: Ayla takes 5 a round where she should take 3, and the rat's last blow is 21 rather than 20. The sums in Damage are right, and so is the match. Find the mistake, and fix it so the match logs:

                    ```text
                    [Info] match.started hero=Ayla foe=Cellar Rat
                    [Info] round.started round=1
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    [Info] round.started round=2
                    Cellar Rat takes 10 damage.
                    Ayla takes 3 damage.
                    [Info] round.started round=3
                    Cellar Rat takes 20 damage.
                    [Info] match.won hero=Ayla rounds=3 health=44
                    [Info] game.saved hero=Ayla level=1 gold=17
                    Loaded from sparring.txt: Ayla, level 1, 17 gold.
                    ```
                    """,
                BrokenCode = """
                    // Emberfall: the sparring match
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                    Application.Run();

                    public class SparringMatch : MonoBehaviour
                    {
                        [SerializeField] private string _savePath = "sparring.txt";
                        [SerializeField] private int _level = 1;
                        [SerializeField] private int _gold = 12;
                        [SerializeField] private int _prize = 5;

                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        IEnumerator Start()
                        {
                            Fighter ayla = new Fighter("Ayla", 50, 3, 0);
                            Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                            _log.Info("match.started", ("hero", ayla.Name), ("foe", rat.Name));
                            int round = 0;
                            while (!ayla.IsDown && !rat.IsDown)
                            {
                                round++;
                                _log.Info("round.started", ("round", round));
                                Debug.Log(rat.TakeBlow(11, round % 3 == 0));
                                if (!rat.IsDown)
                                {
                                    Debug.Log(ayla.TakeBlow(6, false));
                                }

                                yield return new WaitForSeconds(1f);
                            }

                            if (ayla.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", ayla.Name), ("rounds", round));
                                yield break;
                            }

                            _log.Info("match.won", ("hero", ayla.Name), ("rounds", round), ("health", ayla.Health));
                            Save(new SaveGame(ayla.Name, _level, _gold + _prize));
                        }

                        private void Save(SaveGame save)
                        {
                            File.WriteAllText(_savePath, SaveText.Write(save));
                            _log.Info("game.saved", ("hero", save.HeroName), ("level", save.Level), ("gold", save.Gold));
                            SaveGame loaded = SaveText.Read(File.ReadAllText(_savePath));
                            Debug.Log($"Loaded from {_savePath}: {loaded.HeroName}, level {loaded.Level}, {loaded.Gold} gold.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = resistance;
                                _resistance = armour;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }

                        public class SaveGame
                        {
                            public SaveGame(string heroName, int level, int gold)
                            {
                                HeroName = heroName;
                                Level = level;
                                Gold = gold;
                            }

                            public string HeroName { get; }

                            public int Level { get; }

                            public int Gold { get; }
                        }

                        public static class SaveText
                        {
                            public const int Version = 1;

                            public static string Write(SaveGame save) =>
                                $"version={Version}\nname={save.HeroName}\nlevel={save.Level}\ngold={save.Gold}";

                            public static SaveGame Read(string text)
                            {
                                Dictionary<string, string> values = new Dictionary<string, string>();
                                foreach (string line in text.Split('\n'))
                                {
                                    int equals = line.IndexOf('=');
                                    if (equals > 0)
                                    {
                                        values[line.Substring(0, equals)] = line.Substring(equals + 1).Trim();
                                    }
                                }

                                string version = values["version"];
                                if (version != Version.ToString())
                                {
                                    throw new FormatException($"Unknown save version: {version}.");
                                }

                                return new SaveGame(values["name"], int.Parse(values["level"]), int.Parse(values["gold"]));
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[Info] match.started hero=Ayla foe=Cellar Rat\n[Info] round.started round=1\nCellar Rat takes 10 damage.\nAyla takes 3 damage.\n[Info] round.started round=2\nCellar Rat takes 10 damage.\nAyla takes 3 damage.\n[Info] round.started round=3\nCellar Rat takes 20 damage.\n[Info] match.won hero=Ayla rounds=3 health=44\n[Info] game.saved hero=Ayla level=1 gold=17\nLoaded from sparring.txt: Ayla, level 1, 17 gold.",
                Hint = "Ayla has 3 armour and no resistance, yet she takes 6 through 3 as 5: a little off, as if she had 3 percent resistance and no armour. Look at what Fighter's constructor stores where.",
                Solution = """
                    // Emberfall: the sparring match
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                    Application.Run();

                    public class SparringMatch : MonoBehaviour
                    {
                        [SerializeField] private string _savePath = "sparring.txt";
                        [SerializeField] private int _level = 1;
                        [SerializeField] private int _gold = 12;
                        [SerializeField] private int _prize = 5;

                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        IEnumerator Start()
                        {
                            Fighter ayla = new Fighter("Ayla", 50, 3, 0);
                            Fighter rat = new Fighter("Cellar Rat", 40, 1, 0);
                            _log.Info("match.started", ("hero", ayla.Name), ("foe", rat.Name));
                            int round = 0;
                            while (!ayla.IsDown && !rat.IsDown)
                            {
                                round++;
                                _log.Info("round.started", ("round", round));
                                Debug.Log(rat.TakeBlow(11, round % 3 == 0));
                                if (!rat.IsDown)
                                {
                                    Debug.Log(ayla.TakeBlow(6, false));
                                }

                                yield return new WaitForSeconds(1f);
                            }

                            if (ayla.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", ayla.Name), ("rounds", round));
                                yield break;
                            }

                            _log.Info("match.won", ("hero", ayla.Name), ("rounds", round), ("health", ayla.Health));
                            Save(new SaveGame(ayla.Name, _level, _gold + _prize));
                        }

                        private void Save(SaveGame save)
                        {
                            File.WriteAllText(_savePath, SaveText.Write(save));
                            _log.Info("game.saved", ("hero", save.HeroName), ("level", save.Level), ("gold", save.Gold));
                            SaveGame loaded = SaveText.Read(File.ReadAllText(_savePath));
                            Debug.Log($"Loaded from {_savePath}: {loaded.HeroName}, level {loaded.Level}, {loaded.Gold} gold.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour)
                            {
                                if (attack < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(attack));
                                }

                                if (armour < 0)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(armour));
                                }

                                return Math.Max(1, attack - armour);
                            }

                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent)
                            {
                                if (percent < 0 || percent > 100)
                                {
                                    throw new ArgumentOutOfRangeException(nameof(percent));
                                }

                                return damage * (100 - percent) / 100;
                            }
                        }

                        public class Fighter
                        {
                            private readonly int _armour;
                            private readonly int _resistance;

                            public Fighter(string name, int maxHealth, int armour, int resistance)
                            {
                                Name = name;
                                Health = maxHealth;
                                _armour = armour;
                                _resistance = resistance;
                            }

                            public string Name { get; }

                            public int Health { get; private set; }

                            public bool IsDown => Health == 0;

                            public string TakeBlow(int attack, bool critical)
                            {
                                int damage = Damage.Hit(attack, _armour);
                                if (critical)
                                {
                                    damage = Damage.Critical(damage);
                                }

                                damage = Damage.Resist(damage, _resistance);
                                Health = Math.Max(0, Health - damage);
                                return $"{Name} takes {damage} damage.";
                            }
                        }

                        public enum LogLevel
                        {
                            Debug,
                            Info,
                            Warning,
                            Error,
                        }

                        public sealed class GameLog
                        {
                            private readonly Action<string> _write;
                            private readonly LogLevel _minimum;

                            public GameLog(Action<string> write, LogLevel minimum)
                            {
                                _write = write;
                                _minimum = minimum;
                            }

                            public void Debug(string name, params (string Key, object Value)[] values) => Log(LogLevel.Debug, name, values);

                            public void Info(string name, params (string Key, object Value)[] values) => Log(LogLevel.Info, name, values);

                            public void Warning(string name, params (string Key, object Value)[] values) => Log(LogLevel.Warning, name, values);

                            public void Error(string name, params (string Key, object Value)[] values) => Log(LogLevel.Error, name, values);

                            public void Log(LogLevel level, string name, params (string Key, object Value)[] values)
                            {
                                if (level < _minimum)
                                {
                                    return;
                                }

                                List<string> parts = new List<string> { $"[{level}]", name };
                                foreach ((string key, object value) in values)
                                {
                                    parts.Add($"{key}={value}");
                                }

                                _write(string.Join(" ", parts));
                            }
                        }

                        public class SaveGame
                        {
                            public SaveGame(string heroName, int level, int gold)
                            {
                                HeroName = heroName;
                                Level = level;
                                Gold = gold;
                            }

                            public string HeroName { get; }

                            public int Level { get; }

                            public int Gold { get; }
                        }

                        public static class SaveText
                        {
                            public const int Version = 1;

                            public static string Write(SaveGame save) =>
                                $"version={Version}\nname={save.HeroName}\nlevel={save.Level}\ngold={save.Gold}";

                            public static SaveGame Read(string text)
                            {
                                Dictionary<string, string> values = new Dictionary<string, string>();
                                foreach (string line in text.Split('\n'))
                                {
                                    int equals = line.IndexOf('=');
                                    if (equals > 0)
                                    {
                                        values[line.Substring(0, equals)] = line.Substring(equals + 1).Trim();
                                    }
                                }

                                string version = values["version"];
                                if (version != Version.ToString())
                                {
                                    throw new FormatException($"Unknown save version: {version}.");
                                }

                                return new SaveGame(values["name"], int.Parse(values["level"]), int.Parse(values["gold"]));
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why are the project's first three steps programs with no engine?",
                null,
                ["If the rules run in a program that never mentions the engine, they'll compile in an assembly with No Engine References", "The engine is too slow for rules", "Unity can't run rules on their own", "So the steps are shorter"],
                0,
                "Each of those steps is a free check that the rules need nothing from Unity."),
            new QuizQuestion(
                "Which assembly does SparringMatch go in, and why?",
                null,
                ["Emberfall.Game: it's a MonoBehaviour, which needs Unity", "Emberfall.Rules: it uses the rules", "Assembly-CSharp: scripts can't go in assemblies of their own", "Its own assembly, Emberfall.Sparring"],
                0,
                "It needs a game object, frames and the Inspector, so it's a script. It uses the rules through Game's reference to Rules."),
            new QuizQuestion(
                "Which references does Emberfall.Game list?",
                null,
                ["Emberfall.Rules, Unity.InputSystem, Unity.TextMeshPro and UnityEngine.UI", "Only Emberfall.Rules", "Assembly-CSharp", "None: scripts get everything automatically"],
                0,
                "The rules, and the package assemblies its scripts use: keys, TextMeshPro text, and buttons, scroll views and layout groups."),
            new QuizQuestion(
                "Every script moved from the top of Assets into Scripts/Game. Why does the game still play?",
                null,
                ["Scenes find scripts by the IDs in their meta files, and Unity moved each meta file with its script", "Unity searches every folder for scripts by name", "The scenes were saved again with the new paths", "Git put the scripts back"],
                0,
                "A move in the Project window changes a path, not an ID, so no scene needs to change."),
            new QuizQuestion(
                "Why does SparringMatch wait a second at the end of each round?",
                null,
                ["So the rounds come one at a time, at a pace the player can read", "Because the rules need time to work out the damage", "Because Unity can only log once a second", "To keep Update from running"],
                0,
                "The rules work every sum at once. Pacing is the script's job, with a coroutine (unit 5.8)."),
        ],
        RecapCards =
        [
            new RecapCard("5.10.6.c1", "How do you plan a split into Rules and Game?", "List every class and ask whether it needs a game object, a frame, the Inspector or a key. Those that do are scripts; the rest are rules."),
            new RecapCard("5.10.6.c2", "How is Emberfall's project split?", "Emberfall.Rules, with No Engine References, holds the rules; Emberfall.Game holds every script and lists Emberfall.Rules, Unity.InputSystem, Unity.TextMeshPro and UnityEngine.UI."),
            new RecapCard("5.10.6.c3", "What's the safe order for a big change to a Unity project?", "One small change at a time, checking the Console window or playing after each, and a commit once the whole game plays."),
        ],
    };
}
