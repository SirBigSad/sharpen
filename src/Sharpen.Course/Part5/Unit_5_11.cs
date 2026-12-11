namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.11, Testing in Unity: Emberfall's rules and scripts checked by Unity's own tests, for someone who has finished
/// Parts 1 to 4 and units 5.1 to 5.10. The Unity Test Framework, its Test Runner window (Window > General > Test Runner)
/// and test assemblies, made with Assets > Create > Testing > Test Assembly Folder, named and given a reference to the
/// assembly they test, because a test assembly can't reference Assembly-CSharp; NUnit as the same ideas as unit 4.4's
/// xUnit with Unity's names ([Test] for [Fact], Assert.That with Is, the actual value first, and NUnit's "Expected" and
/// "But was" lines); [TestCase] for [InlineData]; the test fixture, one object for all its tests, so each test's fresh
/// state comes from [SetUp], with [TearDown] after each test and [OneTimeSetUp] once; Edit mode tests, in a test assembly
/// whose only platform is the Editor, for code that needs no frames, with time handed in and Within for floats; Play mode
/// tests, [UnityTest] methods that yield as coroutines do, in an assembly for Any Platform, with margins rather than exact
/// frames, == null rather than Is.Null for destroyed objects, and [TearDown] destroying what a test made; humble objects,
/// scripts that only pass clicks and keys to tested rules and show what they say; and running every test before every
/// commit, in the Test Runner and from the command line with -runTests, -batchmode, -projectPath, -testPlatform and
/// -testResults. It ends with Emberfall's rules tested in Unity, the sparring match made humble, and all of it committed.
///
/// On the phone, code with tests runs its tests, and its output is their report, a line for each test in the order
/// written; a failure's message is shown but not compared. A test file that never mentions Sharpen.Engine has no engine
/// at all, which stands for an Edit mode test assembly. Sharpen Engine plays a [UnityTest] from the first frame, running
/// its code up to the first yield there, so a script it adds has its Start in that frame; Unity's comes a frame later.
/// So no check depends on exact frames: tests yield before they look, wait with a margin of at least a fifth of a second,
/// and never read Time.time or Time.frameCount as absolute values, which Sharpen resets for each test and Unity doesn't.
/// Sharpen clears the scene after each Play mode test; Unity's lessons destroy what a test made in [TearDown]. Unity fails
/// a test that logs an error or an exception, and Sharpen only shows it, so no Play mode test here logs one. Tests in
/// Sharpen run in the order written, and Unity's Test Runner promises no order, so no test depends on another. Rules are
/// written in C# 9 without nullable annotations, as unit 5.10 moved them, so they're the same on the phone and in Unity;
/// test fixtures on the phone fill their fields in [SetUp] from `= null!`, and in Unity, where nullable checks are off,
/// they're plain fields. Lessons 5.11.1 and 5.11.8 are practised at the PC; lessons 5.11.1 to 5.11.8 practise in Practice,
/// and the project does the real work in Emberfall. Unity code in PC tasks keeps to C# 9, without nullable annotations,
/// collection expressions or records, writes the usings Unity needs, and leaves out using System where a file uses
/// Object.Destroy, whose name it would make ambiguous.
/// </summary>
internal static class Unit_5_11
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TheUnityTestFramework(),
        NUnitTestAndAssert(),
        ManyCasesTestCase(),
        AFreshStartSetUpAndTearDown(),
        EditModeTests(),
        PlayModeTestsUnityTest(),
        ThinScriptsTestedRules(),
        RunningTheTestsOften(),
        ProjectTestsForEmberfallsRules(),
    ];

    private static LessonContent TheUnityTestFramework() => new()
    {
        LessonId = "5.11.1",
        Concept = """
            In Part 4 you tested Emberfall's rules on your phone: [Fact] methods that Sharpen's Test button found and ran. Since unit 5.10, those rules live in Unity, in an assembly of their own, Emberfall.Rules. They deserve the same safety net there, run with a click, inside the Editor.

            The **Unity Test Framework** is Unity's package for writing and running tests, built on NUnit, with a Test Runner window in the Editor. It's the Test Framework, `com.unity.test-framework`, that lesson 5.10.4 made sure Emberfall has.

            **Why you'd want it.** The tests live in the same project as the code they check, and run against exactly what the game runs. Change a damage sum, click Run All, and a moment later every check you've written about damage has run. And because the tests are Unity's own, they can even play the game, frame by frame, to check scripts: lesson 5.11.6 shows how.

            Think of a smithy with a proving post in its yard. Every blade the smith makes is struck against the post before it leaves, right there beside the forge, rather than carried across town to be tried.

            **The Test Runner window.** Choose Window > General > Test Runner. It's Unity's **test runner**, like Sharpen's Test button, with a window of its own:

            - Two tabs at the top, EditMode and PlayMode, for the two kinds of Unity test (lessons 5.11.5 and 5.11.6).
            - A tree of tests: each assembly of tests, each class in it, and each test in that.
            - Run All and Run Selected, at the bottom. Double-click one test, or right-click it and choose Run, to run just that one.
            - Once a test has run, a green tick beside it if it passed, or a red cross if it failed, and a counter at the top right.

            **Tests live in a test assembly.** Unity keeps tests apart from the game's own assemblies, so a built game never carries them. A **test assembly** is an assembly that holds tests: Unity treats any assembly that references NUnit as one, and the Test Runner lists the tests in it. Making one is a single menu. Click a folder in the Project window, then choose Assets > Create > Testing > Test Assembly Folder. Unity makes a folder called Tests, holding an assembly definition (lesson 5.10.2) that's already set up:

            ```text
            Assets/Scripts/Tests/Tests.asmdef
                Assembly Definition References: UnityEngine.TestRunner, UnityEditor.TestRunner
                Assembly References: nunit.framework.dll
                Platforms: Editor
            ```

            Those references are what make it a test assembly. The Editor as its only platform means its tests run in the Editor and are never built into the game. The Test Runner window has a button that does the same: Create a new Test Assembly Folder in the active path.

            **Tests reach the rules through a reference.** A test assembly is an assembly like any other: to test Emberfall.Rules, it lists Emberfall.Rules among its Assembly Definition References. Unity's manual says a test assembly can't reference Assembly-CSharp, the predefined assembly, so code you want to test needs an assembly of its own. That's one more reason lesson 5.10.6 gave every Emberfall script one.

            ```text
            Emberfall.Game   -->  Emberfall.Rules
            Emberfall.Tests  -->  Emberfall.Rules
            ```

            The arrows still go one way: the tests know the rules, and the rules know nothing of the tests.

            **Your first tests.** Click the Tests folder and choose Assets > Create > Testing > C# Test Script. Unity writes a class with two sample tests that check nothing yet, so both pass. The next lessons explain every line. For now, click Run All and watch them turn green.

            **The C# side, on your phone.** Sharpen's Test button is your phone's test runner. This lesson's examples use unit 4.4's xUnit to show the shape that carries across: the rules in one place, and the tests in a class of their own that uses them. Sharpen has NUnit too, the library Unity's tests use, and the next lesson moves to it.

            **The rules:**

            1. Open the Test Runner with Window > General > Test Runner.
            2. Keep tests in a test assembly: click a folder, then Assets > Create > Testing > Test Assembly Folder.
            3. Name it as you'd name any assembly, such as Emberfall.Tests, in the Inspector, and click Apply.
            4. List the assemblies it tests, such as Emberfall.Rules, under Assembly Definition References.
            5. Run All, and read every tick and cross.

            **Common mistakes:**

            - A test script outside the test assembly's folder. It isn't part of the test assembly, so it doesn't get NUnit: Unity reports errors for it, or the Test Runner never lists it. Move it into the Tests folder.
            - Forgetting the reference to Emberfall.Rules: **CS0246**, The type or namespace name 'Emberfall' could not be found, just as in lesson 5.10.2.
            - Renaming the .asmdef file and expecting the assembly's name to change. Unity's manual says the Name in the Inspector is what counts: set it there, and click Apply.
            - Making the folder with Game or Rules selected, so Tests ends up inside it. Click Scripts first.
            """,
        UnderTheHood = """
            **How Unity finds tests.** When Unity compiles a test assembly, the Test Runner reads it for methods marked as tests, the way Sharpen reads your code for [Fact] (lesson 4.4.2). Each one becomes a line in the tree, under its assembly and its class. Nothing runs until you ask.

            **The file.** A test assembly's .asmdef is JSON (unit 4.8) like any other. Unity's manual shows the line that makes its tests Edit mode tests, `"includePlatforms": ["Editor"]`: the Editor as its only platform. The references to UnityEngine.TestRunner and UnityEditor.TestRunner bring in Unity's part of the framework, and nunit.framework.dll brings in NUnit itself, as a ready-built assembly listed under Assembly References.

            **Why tests stay out of the game.** A player never needs your tests, and an assembly for the Editor alone is never built into a game. So tests can be as many and as long as you like.

            **NUnit came first.** NUnit is older than xUnit. One of xUnit's makers had worked on NUnit, and made xUnit to change a few of its ideas, such as how many objects of a test class there are. Unity chose NUnit, so its test tools use NUnit's names. The next lesson translates, and lesson 5.11.4 deals with the one difference that bites.
            """,
        Words =
        [
            new GlossaryWord("test assembly", "An assembly that holds tests. Unity treats any assembly that references NUnit as one, and its Test Runner window lists the tests in it."),
        ],
        Examples =
        [
            new WorkedExample(
                "The rules in one place, the tests in another",
                """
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
                """
                The report:

                ```text
                Passed: HealingTests.A_rest_restores_a_quarter
                Passed: HealingTests.A_rest_never_goes_over_max
                ```

                Lesson 5.10.3's rest rule, with two of its tests in xUnit. The rule sits in namespace Emberfall.Rules and knows nothing of tests. The tests sit in a class of their own and reach the rule through `using Emberfall.Rules;`. In Unity this file becomes two: Healing.cs in Assets/Scripts/Rules, part of Emberfall.Rules, and HealingTests.cs in Assets/Scripts/Tests, part of Emberfall.Tests, whose reference to Emberfall.Rules lets that using line compile.

                **Try this:** make the rule give back `health + max * 25 / 100` without Math.Min. The second test fails: 45 plus a quarter of 50 is 57, over the most.
                """),
            new WorkedExample(
                "Which tab a test assembly's tests go in",
                """
                using Sharpen.Engine;

                (string Name, string[] Platforms)[] assemblies =
                [
                    ("Emberfall.Tests", ["Editor"]),
                    ("Emberfall.PlayTests", []),
                ];

                foreach ((string Name, string[] Platforms) assembly in assemblies)
                {
                    Debug.Log($"{assembly.Name}: the {TabFor(assembly.Platforms)} tab");
                }

                string TabFor(string[] platforms) => platforms is ["Editor"] ? "EditMode" : "PlayMode";
                """,
                """
                This prints:

                ```text
                Emberfall.Tests: the EditMode tab
                Emberfall.PlayTests: the PlayMode tab
                ```

                A model of how the Test Runner sorts test assemblies, not something Unity runs. Each assembly is a tuple of its name and its platforms, as its .asmdef keeps them. The list pattern `["Editor"]` (lesson 2.17.6) matches an array holding exactly one item, Editor: a test assembly for the Editor alone, whose tests are Edit mode tests. An empty list is what an .asmdef saves when Any Platform is ticked, and Unity's manual says that any platform beyond the Editor makes a test assembly a Play mode one. Lesson 5.11.6 makes Emberfall.PlayTests for real.

                **Try this:** give Emberfall.Tests a second platform, `["Editor", "StandaloneWindows64"]`. It moves to the PlayMode tab.
                """),
            new WorkedExample(
                "Which assemblies hold tests",
                """
                using Sharpen.Engine;

                (string Name, string[] References)[] assemblies =
                [
                    ("Emberfall.Rules", []),
                    ("Emberfall.Game", ["Emberfall.Rules", "Unity.InputSystem", "Unity.TextMeshPro", "UnityEngine.UI"]),
                    ("Emberfall.Tests", ["UnityEngine.TestRunner", "UnityEditor.TestRunner", "nunit.framework.dll", "Emberfall.Rules"]),
                ];

                foreach ((string Name, string[] References) assembly in assemblies)
                {
                    if (assembly.References.Contains("nunit.framework.dll"))
                    {
                        Debug.Log($"{assembly.Name} holds tests: the Test Runner lists them.");
                    }
                    else
                    {
                        Debug.Log($"{assembly.Name} is part of the game.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Emberfall.Rules is part of the game.
                Emberfall.Game is part of the game.
                Emberfall.Tests holds tests: the Test Runner lists them.
                ```

                Another model, with all of an assembly's references in one list for short. In Unity, nunit.framework.dll is under Assembly References and the rest under Assembly Definition References, but the rule is the same: an assembly that references NUnit is a test assembly. Emberfall.Tests also lists Emberfall.Rules, which is what lets its tests use the rules. Nothing lists Emberfall.Tests, so nothing in the game can depend on a test.

                **Try this:** add `("Emberfall.PlayTests", ["nunit.framework.dll", "Emberfall.Game", "Emberfall.Rules"])` to the array. It holds tests too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                string[] platforms = ["Editor", "StandaloneWindows64"];
                Debug.Log(platforms is ["Editor"] ? "EditMode" : "PlayMode");
                """,
                "A test assembly has these platforms. What does this log?",
                ["PlayMode", "EditMode", "EditMode, then PlayMode", "Nothing: it doesn't compile"],
                0,
                "The list pattern matches only an array holding exactly one item, Editor. This one has two, so it's a Play mode test assembly, as any platform beyond the Editor makes it."),
            new PredictQuestion(
                """
                using Xunit;
                using Emberfall.Rules;

                public class HealingTests
                {
                    [Fact]
                    public void A_rest_at_full_health_changes_nothing()
                    {
                        Assert.Equal(50, Healing.AfterRest(50, 50));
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
                "What does the report say?",
                ["Passed: HealingTests.A_rest_at_full_health_changes_nothing", "Failed: HealingTests.A_rest_at_full_health_changes_nothing", "Passed: A_rest_at_full_health_changes_nothing", "Nothing: the file has no top-level statements"],
                0,
                "50 plus a quarter of 50 is 62, and Math.Min brings it back to 50, so the test passes. A test is named by its class, a dot and its method, and a file of only tests needs no top-level statements."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.11.1.pc1",
                Title = "Open the Test Runner",
                Steps = """
                    1. Open Practice from Unity Hub.
                    2. Choose Window > General > Test Runner.
                    3. Drag the Test Runner's tab onto the bar beside the Console window's tab, so it stays docked while you work.
                    4. Click EditMode at the top of the window, then PlayMode, and read what each shows.
                    """,
                Expected = """
                    A window called Test Runner, docked beside the Console window, with EditMode and PlayMode at the top. Neither lists any tests yet: Practice has no test assembly. The next task makes one.
                    """,
                Troubleshooting = """
                    - There's no Test Runner under Window > General: the Test Framework package is missing. Install it from the Package Manager's Unity Registry, as in lesson 5.10.4.
                    - The window floats on top of everything: drag it by its tab onto the bar with the Console window's tab.
                    - You closed it by mistake: choose Window > General > Test Runner again.
                    """,
            },
            new PcTask
            {
                Id = "5.11.1.pc2",
                Title = "A test assembly for the rules",
                Steps = """
                    1. In the Project window, click Assets/Scripts, the folder that holds Game and Rules from lesson 5.10.2.
                    2. Choose Assets > Create > Testing > Test Assembly Folder. Unity makes a folder called Tests inside Scripts. Open it.
                    3. Click Tests, the assembly definition inside the new folder, and read its Inspector.
                    4. Change its Name to Emberfall.Tests and click Apply. Then, with it still selected in the Project window, press F2 and rename the asset Emberfall.Tests too, so the file says what it is.
                    5. Under Assembly Definition References, click +. Click the small circle at the new slot's right, pick Emberfall.Rules, and click Apply. Read the Console window.
                    """,
                Expected = """
                    Assets/Scripts/Tests holds the assembly definition Emberfall.Tests. Its Inspector shows Name: Emberfall.Tests; Assembly Definition References listing UnityEngine.TestRunner, UnityEditor.TestRunner and Emberfall.Rules; Assembly References, with Override References ticked, listing nunit.framework.dll; and, under Platforms, only Editor ticked. The Console window has no red errors.
                    """,
                Troubleshooting = """
                    - There's no Testing under Assets > Create: the Test Framework package is missing. Install it, as in lesson 5.10.4.
                    - The Tests folder appeared inside Game or Rules: that folder was selected. Delete the new folder in the Project window, click Scripts itself, and try again.
                    - The Name still says Tests after you renamed the file: Unity's manual says the file's name doesn't change it. Type the Name in the Inspector, and click Apply.
                    """,
            },
            new PcTask
            {
                Id = "5.11.1.pc3",
                Title = "Unity's sample tests",
                Steps = """
                    1. Click the Tests folder. Choose Assets > Create > Testing > C# Test Script, and press Enter to keep the name NewTestScript.
                    2. Double-click NewTestScript to open it in your code editor, and look without changing anything: a class with two methods, one marked [Test] and one marked [UnityTest]. The next lessons explain both. Close it.
                    3. In the Test Runner, click EditMode. Open the tree with its arrows until you can see both tests, and click Run All, at the bottom.
                    """,
                Expected = """
                    The EditMode tab lists Emberfall.Tests, with NewTestScript under it and its two tests under that. After Run All, each test has a green tick, and the counter at the top right counts them. The sample tests check nothing yet, so they pass.
                    """,
                Troubleshooting = """
                    - The tests aren't listed: NewTestScript isn't inside the Tests folder, beside Emberfall.Tests. Drag it there in the Project window.
                    - Red errors from NewTestScript.cs about NUnit: it's outside the test assembly's folder, so it doesn't get NUnit. Move it into Tests.
                    - Nothing changes when you click Run All: Unity was still compiling. Wait until it has finished, then click Run All again.
                    """,
            },
            new PcTask
            {
                Id = "5.11.1.pc4",
                Title = "One test at a time, and the PlayMode tab",
                Steps = """
                    1. In the Test Runner's EditMode tab, double-click one of the two tests.
                    2. Right-click NewTestScript in the tree and choose Run.
                    3. Click PlayMode at the top of the window.
                    """,
                Expected = """
                    Double-clicking a test runs only that test. Run on NewTestScript runs both of its tests. The PlayMode tab still lists no tests: Emberfall.Tests has only the Editor as its platform, so its tests are Edit mode tests (lesson 5.11.5). Lesson 5.11.6 makes a test assembly for Play mode.
                    """,
                Troubleshooting = """
                    - Double-clicking opened your code editor: you double-clicked in the Project window. Double-click the test's name inside the Test Runner.
                    - The PlayMode tab lists NewTestScript: Any Platform is ticked on Emberfall.Tests. Untick it, tick only Editor, and click Apply.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "What is the Unity Test Framework?",
                null,
                ["Unity's package for writing and running tests, built on NUnit, with a Test Runner window in the Editor", "A window that makes the game run faster", "A setting that checks your code for errors as you type", "Unity's name for xUnit"],
                0,
                "It's the Test Framework package, com.unity.test-framework. Its tests are written with NUnit and run from the Test Runner window."),
            new QuizQuestion(
                "Where do you open the Test Runner?",
                null,
                ["Window > General > Test Runner", "Assets > Create > Testing", "Edit > Project Settings > Tests", "File > Build Profiles"],
                0,
                "Assets > Create > Testing makes test assemblies and test scripts; the window that runs them is under Window > General."),
            new QuizQuestion(
                "What makes an assembly a test assembly?",
                null,
                ["It references NUnit: nunit.framework.dll, with UnityEngine.TestRunner and UnityEditor.TestRunner", "Its name ends in Tests", "It's in a folder called Tests", "It has No Engine References ticked"],
                0,
                "Unity treats any assembly that references NUnit as a test assembly. The menu sets those references up for you; the name and the folder are up to you."),
            new QuizQuestion(
                "Why can't a test assembly test a script that's still in Assembly-CSharp?",
                null,
                ["A test assembly can't reference Assembly-CSharp, so code under test needs an assembly of its own", "Assembly-CSharp holds no scripts", "Assembly-CSharp only exists in Play mode", "It can: Assembly-CSharp is referenced automatically"],
                0,
                "Unity's manual says so. It's one more reason Emberfall's scripts went into Emberfall.Game and its rules into Emberfall.Rules."),
            new QuizQuestion(
                "Emberfall.Tests has only the Editor ticked under Platforms. What does that mean?",
                null,
                ["Its tests run in the Editor, as Edit mode tests, and are never built into the game", "Its tests only run in a built game", "It can't reference Emberfall.Rules", "Its tests run in Play mode"],
                0,
                "An assembly for the Editor alone never goes into a build, and its tests show under the EditMode tab."),
        ],
        RecapCards =
        [
            new RecapCard("5.11.1.c1", "What is the Unity Test Framework?", "Unity's package for writing and running tests, built on NUnit, with a Test Runner window: Window > General > Test Runner."),
            new RecapCard("5.11.1.c2", "How do you make a test assembly?", "Click a folder, choose Assets > Create > Testing > Test Assembly Folder, then set its Name in the Inspector and click Apply."),
            new RecapCard("5.11.1.c3", "How does a test assembly reach the rules?", "It lists Emberfall.Rules under Assembly Definition References, as any assembly would. It can't reference Assembly-CSharp."),
            new RecapCard("5.11.1.c4", "What does Run All do in the Test Runner?", "Runs every test in the open tab, and marks each with a green tick if it passed or a red cross if it failed."),
        ],
    };

    private static LessonContent NUnitTestAndAssert() => new()
    {
        LessonId = "5.11.2",
        Concept = """
            Unity's tests are written with **NUnit**: a library for writing tests in C#, like xUnit, that Unity's tests are built on. A test is marked [Test]. Everything unit 4.4 taught still holds: arrange, act, assert; one behaviour a test; names that say what broke. Mostly, only the words change.

            **Why you'd want it.** It's what Unity's Test Runner runs. Tests you write in NUnit on your phone go into Emberfall's test assembly as they are.

            Think of a recipe written in another country's measures: cups instead of grams, a different oven scale. It's the same cake, made the same way, with different words for each step.

            **The smallest test:**

            ```
            using NUnit.Framework;
            using Emberfall.Rules;

            public class DamageTests
            {
                [Test]
                public void Hit_takes_off_the_armour()
                {
                    Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));
                }
            }

            namespace Emberfall.Rules
            {
                public static class Damage
                {
                    public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                }
            }
            ```

            ```text
            Passed: DamageTests.Hit_takes_off_the_armour
            ```

            **Piece by piece:**

            - `using NUnit.Framework;` brings in NUnit's names. Unity's test scripts start with the same line.
            - `[Test]` marks a test, as [Fact] did: a public void method with no parameters.
            - `Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));` reads almost as a sentence: assert that the hit is equal to 7. The value the code gives comes first, then what it should be. That's the other way round from xUnit's `Assert.Equal(7, ...)`, so take care when you translate.
            - `Is.EqualTo(7)` says what the value must be. Is has more: `Is.True`, `Is.False`, `Is.Not.EqualTo(0)`, `Is.GreaterThan(8)`, `Is.LessThan(20)` and `Is.Null`.
            - `public class DamageTests` is a **test fixture**: NUnit's name for a class of tests. Unlike xUnit, NUnit makes one object of it and runs all its tests on that one object. `[TestFixture]` on the line above the class says it holds tests, but NUnit finds them without it.

            **When a test fails.** Change the 7 to an 8, and the report says:

            ```text
            Failed: DamageTests.Hit_takes_off_the_armour
                Expected: 8
                But was:  7
            ```

            Expected is what you wrote in Is.EqualTo; But was is what the code gave. In Unity, click a failed test in the Test Runner, and the same lines show at the bottom of the window, with where in the file it failed.

            **From xUnit to NUnit:**

            - `using Xunit;` becomes `using NUnit.Framework;`.
            - `[Fact]` becomes `[Test]`.
            - `Assert.Equal(7, hit)` becomes `Assert.That(hit, Is.EqualTo(7))`.
            - `Assert.True(down)` becomes `Assert.That(down, Is.True)`.
            - `Assert.Throws<ArgumentOutOfRangeException>(() => ...)` stays as it is (lesson 4.4.7).

            You'll meet an older NUnit style in other people's code, such as `Assert.AreEqual(7, hit)`, with the expected value first. It works, but write Assert.That: it's the style NUnit's own guides use.

            **One object, so no leftovers.** Because the fixture is one object, a field that one test changes is still changed when the next test runs. Lesson 5.11.4 shows the fix. Until then, make everything a test needs inside the test itself.

            **The rules:**

            1. `using NUnit.Framework;` at the top.
            2. A public test fixture, named after what it tests, with Tests on the end.
            3. Each test is a public void method with no parameters, marked [Test].
            4. `Assert.That`: the code's value first, then Is and what it should be.
            5. For now, make what each test needs inside that test.

            **Common mistakes:**

            - No `using NUnit.Framework;`: **CS0246**, The type or namespace name 'Test' could not be found (and again for 'TestAttribute', the attribute's full name), and **CS0103**, The name 'Assert' does not exist in the current context.
            - `using Xunit;` left in beside it, on your phone: **CS0104**, 'Assert' is an ambiguous reference, because both libraries have one. Unity has only NUnit.
            - The values swapped: `Assert.That(7, Is.EqualTo(Damage.Hit(10, 3)))`. It passes and fails just the same, but if the code gives 6, the failure says Expected: 6, But was: 7, the wrong way round.
            - No [Test]: it's an ordinary method, and nothing runs it.
            """,
        UnderTheHood = """
            **What Assert.That does.** `Is.EqualTo(7)` makes a small object that knows how to check a value and how to describe what it wanted. Assert.That hands it the value. If the check fails, it throws an exception, an AssertionException, whose message is the Expected and But was lines. The test runner catches it and fails that one test, as xUnit's did, then carries on with the next.

            **Why the value comes first.** Assert.That reads left to right as a sentence about the value: that the hit is equal to 7, that the rat is down. The check comes last, so a new kind of check is just another Is.

            **One object.** NUnit makes the fixture's object before its first test, runs every test on it, and lets it go after the last. xUnit's makers chose a new object for every test instead, so that no test could leave anything behind for the next. Lesson 5.11.4 shows NUnit's way of starting each test afresh.

            **Names in the report.** A test is named by its fixture and its method, as in xUnit. In Unity's Test Runner, each fixture is a line in the tree, with its tests under it.
            """,
        Examples =
        [
            new WorkedExample(
                "Your first NUnit test",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DamageTests
                {
                    [Test]
                    public void Hit_takes_off_the_armour()
                    {
                        Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DamageTests.Hit_takes_off_the_armour
                ```

                Unit 4.4's first test, in NUnit's words: `using NUnit.Framework;`, [Test], and Assert.That with the code's value first. The fixture, DamageTests, needs no attribute of its own. There are no top-level statements, so Run runs the tests, as Run tests does in the editor.

                **Try this:** change the 7 to an 8. The report says Failed, with `Expected: 8` and `But was:  7` under it. Put it back.
                """),
            new WorkedExample(
                "A test that finds a bug",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class PotionTests
                {
                    [Test]
                    public void A_potion_heals_25()
                    {
                        Assert.That(Potion.Heal(40, 100, 25), Is.EqualTo(65));
                    }

                    [Test]
                    public void Healing_stops_at_the_most()
                    {
                        Assert.That(Potion.Heal(90, 100, 25), Is.EqualTo(100));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Potion
                    {
                        public static int Heal(int health, int maxHealth, int amount) => Math.Min(maxHealth, health) + amount;
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: PotionTests.A_potion_heals_25
                Failed: PotionTests.Healing_stops_at_the_most
                    Expected: 100
                    But was:  115
                ```

                Unit 4.4's potion bug, found by NUnit. The first test passes. The second fails, and the lines under it come from Assert.That: it wanted 100, and Heal gave 115, because Math.Min is applied before the healing is added rather than after. Each test passes or fails on its own; the failure doesn't stop the other test.

                **Try this:** fix Heal with `Math.Min(maxHealth, health + amount)`. Both pass.
                """),
            new WorkedExample(
                "More ways to check",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DummyTests
                {
                    [Test]
                    public void A_new_dummy_is_whole()
                    {
                        Dummy dummy = new Dummy(20);

                        Assert.That(dummy.IsBroken, Is.False);
                    }

                    [Test]
                    public void A_hit_takes_some_health()
                    {
                        Dummy dummy = new Dummy(20);

                        dummy.Hit(8);

                        Assert.That(dummy.Health, Is.LessThan(20));
                    }

                    [Test]
                    public void Health_stops_at_0()
                    {
                        Dummy dummy = new Dummy(20);

                        dummy.Hit(50);

                        Assert.That(dummy.Health, Is.EqualTo(0));
                        Assert.That(dummy.IsBroken, Is.True);
                    }

                    [Test]
                    public void A_negative_hit_is_refused()
                    {
                        Dummy dummy = new Dummy(20);

                        Assert.Throws<ArgumentOutOfRangeException>(() => dummy.Hit(-5));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Dummy
                    {
                        public Dummy(int health)
                        {
                            Health = health;
                        }

                        public int Health { get; private set; }

                        public bool IsBroken => Health == 0;

                        public void Hit(int damage)
                        {
                            if (damage < 0)
                            {
                                throw new ArgumentOutOfRangeException(nameof(damage));
                            }

                            Health = Math.Max(0, Health - damage);
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DummyTests.A_new_dummy_is_whole
                Passed: DummyTests.A_hit_takes_some_health
                Passed: DummyTests.Health_stops_at_0
                Passed: DummyTests.A_negative_hit_is_refused
                ```

                A practice dummy, tested four ways. Is.False and Is.True check a bool. Is.LessThan checks only the direction, which is all the second test cares about. The third asserts twice, because both facts are part of one behaviour: at 0 health the dummy is broken. And Assert.Throws works just as it did in xUnit. Each test makes its own dummy, as this lesson's rules say: the fixture is one object, so nothing is kept in it.

                **Try this:** change `Is.LessThan(20)` to `Is.GreaterThan(20)`. It fails with `Expected: greater than 20` and `But was:  12`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DamageTests
                {
                    [Test]
                    public void A_hit_always_does_at_least_1()
                    {
                        Assert.That(Damage.Hit(2, 5), Is.EqualTo(1));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }
                }
                """,
                "What does the report say?",
                ["Passed: DamageTests.A_hit_always_does_at_least_1", "Failed, with Expected: 1 and But was: -3", "Failed, with Expected: -3 and But was: 1", "Nothing: an NUnit test needs [TestFixture] on its class"],
                0,
                "2 minus 5 is -3, and Math.Max makes it 1, which is what the test expects. NUnit finds the test without [TestFixture]."),
            new PredictQuestion(
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DamageTests
                {
                    [Test]
                    public void Hit_takes_off_the_armour()
                    {
                        Assert.That(Damage.Hit(10, 3), Is.EqualTo(6));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }
                }
                """,
                "The test fails. What are the lines under it?",
                ["Expected: 6, then But was: 7", "Expected: 7, then But was: 6", "Expected: 6, then Actual: 7", "Assert.That() failed"],
                0,
                "Expected is the value inside Is.EqualTo, and But was is what the code gave: 10 through 3 armour is 7. NUnit says But was where xUnit said Actual."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.11.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first NUnit test",
                Prompt = """
                    Write your first NUnit test from an empty file. Start with `using NUnit.Framework;` and `using Emberfall.Rules;`. In namespace Emberfall.Rules, write `public static class Damage` with `Hit(int attack, int armour)`: the attack minus the armour, but never less than 1. Then a test fixture, `public class DamageTests`, with one test, `Hit_takes_off_the_armour`, which asserts that `Damage.Hit(10, 3)` is equal to 7. Its report:

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour
                    ```
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour",
                MustContain = ["using NUnit.Framework;", "[Test]", "Assert.That(", "Damage.Hit(10, 3)", "Is.EqualTo(7)"],
                MustNotContain = ["using Xunit;"],
                Hint = "The test is a public void method with [Test] on the line above it. Inside, the code's value goes first: `Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));`.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [Test]
                        public void Hit_takes_off_the_armour()
                        {
                            Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.2.e2",
                Tier = ExerciseTier.Core,
                Title = "From xUnit to NUnit",
                Prompt = """
                    These are lesson 5.10.3's tests, in xUnit. Unity runs NUnit, so translate them: the using line, the attribute on each test, and each assert, with the code's value first. The report doesn't change:

                    ```text
                    Passed: HealingTests.A_rest_restores_a_quarter
                    Passed: HealingTests.A_rest_never_goes_over_max
                    ```
                    """,
                StarterCode = """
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
                ExpectedOutput = "Passed: HealingTests.A_rest_restores_a_quarter\nPassed: HealingTests.A_rest_never_goes_over_max",
                MustContain = ["using NUnit.Framework;", "[Test]", "Assert.That(Healing.AfterRest(30, 60), Is.EqualTo(45));"],
                MustNotContain = ["using Xunit;", "[Fact]", "Assert.Equal("],
                Hint = "Three swaps: the using line, each [Fact] for [Test], and each `Assert.Equal(expected, actual)` for `Assert.That(actual, Is.EqualTo(expected))`. Mind the order.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class HealingTests
                    {
                        [Test]
                        public void A_rest_restores_a_quarter()
                        {
                            Assert.That(Healing.AfterRest(30, 60), Is.EqualTo(45));
                        }

                        [Test]
                        public void A_rest_never_goes_over_max()
                        {
                            Assert.That(Healing.AfterRest(45, 50), Is.EqualTo(50));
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
                Id = "5.11.2.e3",
                Tier = ExerciseTier.Core,
                Title = "True or false",
                Prompt = """
                    Write a rule and two tests from an empty file. In namespace Emberfall.Rules, `Purse` has a constructor taking its gold, a get-only `Gold` property, and `public bool CanAfford(int price)`, true when the price is no more than the gold. `PurseTests` has `A_purse_can_afford_exactly_what_it_holds`, which checks with Is.True that a purse of 10 can afford 10, and `A_purse_cannot_afford_more_than_it_holds`, which checks with Is.False that it can't afford 11:

                    ```text
                    Passed: PurseTests.A_purse_can_afford_exactly_what_it_holds
                    Passed: PurseTests.A_purse_cannot_afford_more_than_it_holds
                    ```
                    """,
                ExpectedOutput = "Passed: PurseTests.A_purse_can_afford_exactly_what_it_holds\nPassed: PurseTests.A_purse_cannot_afford_more_than_it_holds",
                MustContain = ["using NUnit.Framework;", "public bool CanAfford(int price)", "Is.True", "Is.False"],
                Hint = "CanAfford is one line: `price <= Gold`. Each test makes its own `new Purse(10)` and asserts on what CanAfford gives back.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class PurseTests
                    {
                        [Test]
                        public void A_purse_can_afford_exactly_what_it_holds()
                        {
                            Purse purse = new Purse(10);

                            Assert.That(purse.CanAfford(10), Is.True);
                        }

                        [Test]
                        public void A_purse_cannot_afford_more_than_it_holds()
                        {
                            Purse purse = new Purse(10);

                            Assert.That(purse.CanAfford(11), Is.False);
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

                            public int Gold { get; }

                            public bool CanAfford(int price) => price <= Gold;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Bigger and smaller",
                Prompt = """
                    Some rules are best checked by which way they go. In namespace Emberfall.Rules, `Damage` has `Critical(int damage)`, double the damage, and `Resist(int damage, int percent)`, the damage less its percent, rounded down: `damage * (100 - percent) / 100`. `DamageTests` has `A_critical_does_more_damage`, which asserts with Is.GreaterThan that Critical(8) is greater than 8, and `Resistance_takes_some_off`, which asserts with Is.LessThan that Resist(20, 25) is less than 20:

                    ```text
                    Passed: DamageTests.A_critical_does_more_damage
                    Passed: DamageTests.Resistance_takes_some_off
                    ```
                    """,
                ExpectedOutput = "Passed: DamageTests.A_critical_does_more_damage\nPassed: DamageTests.Resistance_takes_some_off",
                MustContain = ["using NUnit.Framework;", "Is.GreaterThan(8)", "Is.LessThan(20)"],
                Hint = "Both rules are one line each, with =>. The tests read: `Assert.That(Damage.Critical(8), Is.GreaterThan(8));` and the same shape for Resist.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [Test]
                        public void A_critical_does_more_damage()
                        {
                            Assert.That(Damage.Critical(8), Is.GreaterThan(8));
                        }

                        [Test]
                        public void Resistance_takes_some_off()
                        {
                            Assert.That(Damage.Resist(20, 25), Is.LessThan(20));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Critical(int damage) => damage * 2;

                            public static int Resist(int damage, int percent) => damage * (100 - percent) / 100;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a lantern",
                Prompt = """
                    Without looking back, write a rule and two NUnit tests. In namespace Emberfall.Rules, `Lantern` has a constructor taking its hours of oil, a `HoursLeft` property with a private set, `public bool IsLit => HoursLeft > 0;`, and `Burn(int hours)`, which takes the hours off but never goes below 0. `LanternTests` has `Burning_uses_oil` (a lantern of 5 hours, burnt for 2, has 3 left) and `A_lantern_with_no_oil_goes_out` (a lantern of 5 hours, burnt for 5, isn't lit):

                    ```text
                    Passed: LanternTests.Burning_uses_oil
                    Passed: LanternTests.A_lantern_with_no_oil_goes_out
                    ```
                    """,
                ExpectedOutput = "Passed: LanternTests.Burning_uses_oil\nPassed: LanternTests.A_lantern_with_no_oil_goes_out",
                MustContain = ["using NUnit.Framework;", "[Test]", "Is.EqualTo(3)", "Is.False"],
                Hint = "Arrange, act, assert in each test: make a Lantern(5), burn it, then Assert.That on HoursLeft or IsLit. Burn uses Math.Max(0, ...).",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LanternTests
                    {
                        [Test]
                        public void Burning_uses_oil()
                        {
                            Lantern lantern = new Lantern(5);

                            lantern.Burn(2);

                            Assert.That(lantern.HoursLeft, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_lantern_with_no_oil_goes_out()
                        {
                            Lantern lantern = new Lantern(5);

                            lantern.Burn(5);

                            Assert.That(lantern.IsLit, Is.False);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Lantern
                        {
                            public Lantern(int hours)
                            {
                                HoursLeft = hours;
                            }

                            public int HoursLeft { get; private set; }

                            public bool IsLit => HoursLeft > 0;

                            public void Burn(int hours)
                            {
                                HoursLeft = Math.Max(0, HoursLeft - hours);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A rule that refuses",
                Prompt = """
                    Rules refuse bad values with exceptions, and tests check they do. In namespace Emberfall.Rules, write lesson 5.10.5's `Damage.Hit`, with its two checks written by hand: an attack or an armour below 0 throws an ArgumentOutOfRangeException made with `nameof`. `DamageTests` has `Hit_takes_off_the_armour` (Hit(10, 3) is 7) and `A_negative_attack_is_refused`, which uses `Assert.Throws<ArgumentOutOfRangeException>` on Hit(-1, 3), then asserts that the exception's ParamName is `"attack"`:

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour
                    Passed: DamageTests.A_negative_attack_is_refused
                    ```
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour\nPassed: DamageTests.A_negative_attack_is_refused",
                MustContain = ["Assert.Throws<ArgumentOutOfRangeException>(", ".ParamName, Is.EqualTo(\"attack\"));", "throw new ArgumentOutOfRangeException(nameof(attack));"],
                Hint = "Assert.Throws gives back the exception it caught: `ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));`, then `Assert.That(ex.ParamName, Is.EqualTo(\"attack\"));`.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [Test]
                        public void Hit_takes_off_the_armour()
                        {
                            Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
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
                Id = "5.11.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Prove the bug, then fix it",
                Prompt = """
                    Marta says a hero with exactly enough gold can't buy from her. Prove it with a regression test (lesson 4.4.9): add `Exact_gold_is_enough` to the fixture, asserting that `Shop.CanBuy(5, 5)` is true. Run it, and watch it fail: that's the bug, caught. Then fix CanBuy so both tests pass:

                    ```text
                    Passed: ShopTests.A_hero_with_more_gold_can_buy
                    Passed: ShopTests.Exact_gold_is_enough
                    ```
                    """,
                StarterCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ShopTests
                    {
                        [Test]
                        public void A_hero_with_more_gold_can_buy()
                        {
                            Assert.That(Shop.CanBuy(20, 5), Is.True);
                        }

                        // Add Exact_gold_is_enough here: a hero with 5 gold can buy something that costs 5.
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Shop
                        {
                            public static bool CanBuy(int gold, int price) => gold > price;
                        }
                    }
                    """,
                ExpectedOutput = "Passed: ShopTests.A_hero_with_more_gold_can_buy\nPassed: ShopTests.Exact_gold_is_enough",
                MustContain = ["public void Exact_gold_is_enough()", "Shop.CanBuy(5, 5)", "Is.True"],
                Hint = "Write the test first: it fails with `Expected: True` and `But was:  False`. The bug is in the comparison: should 5 gold buy something priced 5?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ShopTests
                    {
                        [Test]
                        public void A_hero_with_more_gold_can_buy()
                        {
                            Assert.That(Shop.CanBuy(20, 5), Is.True);
                        }

                        [Test]
                        public void Exact_gold_is_enough()
                        {
                            Assert.That(Shop.CanBuy(5, 5), Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Shop
                        {
                            public static bool CanBuy(int gold, int price) => gold >= price;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Saves you can trust",
                Prompt = """
                    Test Emberfall's saves. In namespace Emberfall.Rules, write lesson 5.10.5's `SaveGame`, a class whose constructor takes the hero's name, level and gold, with get-only `HeroName`, `Level` and `Gold`, and its `SaveText`: `public const int Version = 1;`, Write, which gives back `version=1`, `name=`, `level=` and `gold=` lines, and Read, which refuses any other version with a FormatException saying `Unknown save version: 2.`. `SaveTextTests` has three tests:

                    - `A_save_comes_back_as_it_was`: write a SaveGame for Ayla, level 3, 40 gold, read the text back, and assert all three values.
                    - `A_save_starts_with_its_version`: the written text starts with `version=1`, checked with StartsWith and Is.True.
                    - `An_unknown_version_is_refused`: reading `"version=2\nname=Ayla\nlevel=3\ngold=40"` throws a FormatException whose Message is `Unknown save version: 2.`

                    ```text
                    Passed: SaveTextTests.A_save_comes_back_as_it_was
                    Passed: SaveTextTests.A_save_starts_with_its_version
                    Passed: SaveTextTests.An_unknown_version_is_refused
                    ```
                    """,
                ExpectedOutput = "Passed: SaveTextTests.A_save_comes_back_as_it_was\nPassed: SaveTextTests.A_save_starts_with_its_version\nPassed: SaveTextTests.An_unknown_version_is_refused",
                MustContain = ["using NUnit.Framework;", "class SaveTextTests", "Assert.Throws<FormatException>(", "StartsWith(\"version=1\")", "Is.True"],
                Hint = "Read splits the text into lines and each line at its = sign, into a Dictionary (lesson 5.10.5). In the first test, keep what Read gives back in a variable and assert on its HeroName, Level and Gold.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class SaveTextTests
                    {
                        [Test]
                        public void A_save_comes_back_as_it_was()
                        {
                            string text = SaveText.Write(new SaveGame("Ayla", 3, 40));

                            SaveGame loaded = SaveText.Read(text);

                            Assert.That(loaded.HeroName, Is.EqualTo("Ayla"));
                            Assert.That(loaded.Level, Is.EqualTo(3));
                            Assert.That(loaded.Gold, Is.EqualTo(40));
                        }

                        [Test]
                        public void A_save_starts_with_its_version()
                        {
                            string text = SaveText.Write(new SaveGame("Ayla", 3, 40));

                            Assert.That(text.StartsWith("version=1"), Is.True);
                        }

                        [Test]
                        public void An_unknown_version_is_refused()
                        {
                            FormatException ex = Assert.Throws<FormatException>(() => SaveText.Read("version=2\nname=Ayla\nlevel=3\ngold=40"));

                            Assert.That(ex.Message, Is.EqualTo("Unknown save version: 2."));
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
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.11.2.pc1",
                Title = "Damage's tests, in NUnit",
                Steps = """
                    1. Open Practice. In the Project window, open Assets/Scripts/Tests, right-click NewTestScript, choose Delete, and confirm: its sample tests have done their job.
                    2. Click the Tests folder, choose Assets > Create > Testing > C# Test Script, and name it DamageTests.
                    3. Open it, replace everything in it with the code below, and save. Practice's Damage, from lesson 5.10.5, is in Emberfall.Rules, which Emberfall.Tests references. ArgumentOutOfRangeException needs `using System;`, as Unity adds no usings for you.
                    4. In the Test Runner's EditMode tab, click Run All.

                    ```
                    using System;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class DamageTests
                    {
                        [Test]
                        public void Hit_takes_off_the_armour()
                        {
                            Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));
                        }

                        [Test]
                        public void A_hit_always_does_at_least_1()
                        {
                            Assert.That(Damage.Hit(2, 5), Is.EqualTo(1));
                        }

                        [Test]
                        public void A_critical_does_more_damage()
                        {
                            Assert.That(Damage.Critical(8), Is.GreaterThan(8));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists Emberfall.Tests, with DamageTests under it and its four tests under that: Hit_takes_off_the_armour, A_hit_always_does_at_least_1, A_critical_does_more_damage and A_negative_attack_is_refused. After Run All, all four have green ticks. NewTestScript has gone from the tree.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Emberfall' could not be found`: Emberfall.Tests doesn't list Emberfall.Rules. Add it, as in lesson 5.11.1's second task.
                    - `The type or namespace name 'ArgumentOutOfRangeException' could not be found`: `using System;` is missing from the top.
                    - DamageTests isn't in the tree: the file isn't in the Tests folder, or Unity is still compiling. Check the Console window for red errors first.
                    """,
            },
            new PcTask
            {
                Id = "5.11.2.pc2",
                Title = "Watch one fail",
                Steps = """
                    1. In DamageTests, change `Is.EqualTo(7)` to `Is.EqualTo(8)`, save, and switch to Unity.
                    2. Click Run All. Then click the test with the red cross, and read the bottom of the Test Runner.
                    3. Change the 8 back to 7, save, and click Run All again.
                    """,
                Expected = """
                    After step 2, Hit_takes_off_the_armour has a red cross and the other three still have green ticks. The bottom of the window shows `Expected: 8` and `But was:  7`, and where in DamageTests.cs the test failed. After step 3, all four are green again.
                    """,
                Troubleshooting = """
                    - Every test is still green: the file isn't saved, or Unity hasn't compiled the change yet. Save, switch to Unity, wait, and run again.
                    - Nothing shows at the bottom of the window: click once on the failed test's name in the tree.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.11.2.d1",
                Prompt = """
                    This doesn't compile: **CS0246**, The type or namespace name 'Test' could not be found, and **CS0103**, The name 'Assert' does not exist in the current context. Fix it so the report says:

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour
                    ```
                    """,
                BrokenCode = """
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [Test]
                        public void Hit_takes_off_the_armour()
                        {
                            Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour",
                Hint = "Test, Assert and Is all come from one library. Which using line brings in its names?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [Test]
                        public void Hit_takes_off_the_armour()
                        {
                            Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.11.2.d2",
                Prompt = """
                    Half-way through moving these tests from xUnit, the file stopped compiling: **CS0104**, 'Assert' is an ambiguous reference. Fix it so the report says:

                    ```text
                    Passed: HealingTests.A_rest_restores_a_quarter
                    ```
                    """,
                BrokenCode = """
                    using Xunit;
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class HealingTests
                    {
                        [Test]
                        public void A_rest_restores_a_quarter()
                        {
                            Assert.That(Healing.AfterRest(30, 60), Is.EqualTo(45));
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
                ExpectedOutput = "Passed: HealingTests.A_rest_restores_a_quarter",
                Hint = "Both xUnit and NUnit have a class called Assert, so with both usings, C# can't tell which you mean. Which library does this file use now?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class HealingTests
                    {
                        [Test]
                        public void A_rest_restores_a_quarter()
                        {
                            Assert.That(Healing.AfterRest(30, 60), Is.EqualTo(45));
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
            new DebugDrill
            {
                Id = "5.11.2.d3",
                Prompt = """
                    The fixture has two tests, but the report has only one line. Fix it so the report says:

                    ```text
                    Passed: LanternTests.Burning_uses_oil
                    Passed: LanternTests.A_lantern_with_no_oil_goes_out
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LanternTests
                    {
                        [Test]
                        public void Burning_uses_oil()
                        {
                            Lantern lantern = new Lantern(5);

                            lantern.Burn(2);

                            Assert.That(lantern.HoursLeft, Is.EqualTo(3));
                        }

                        public void A_lantern_with_no_oil_goes_out()
                        {
                            Lantern lantern = new Lantern(5);

                            lantern.Burn(5);

                            Assert.That(lantern.IsLit, Is.False);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Lantern
                        {
                            public Lantern(int hours)
                            {
                                HoursLeft = hours;
                            }

                            public int HoursLeft { get; private set; }

                            public bool IsLit => HoursLeft > 0;

                            public void Burn(int hours)
                            {
                                HoursLeft = Math.Max(0, HoursLeft - hours);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: LanternTests.Burning_uses_oil\nPassed: LanternTests.A_lantern_with_no_oil_goes_out",
                Hint = "The test runner only runs methods it can tell are tests. What does the first method have that the second lacks?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LanternTests
                    {
                        [Test]
                        public void Burning_uses_oil()
                        {
                            Lantern lantern = new Lantern(5);

                            lantern.Burn(2);

                            Assert.That(lantern.HoursLeft, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_lantern_with_no_oil_goes_out()
                        {
                            Lantern lantern = new Lantern(5);

                            lantern.Burn(5);

                            Assert.That(lantern.IsLit, Is.False);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Lantern
                        {
                            public Lantern(int hours)
                            {
                                HoursLeft = hours;
                            }

                            public int HoursLeft { get; private set; }

                            public bool IsLit => HoursLeft > 0;

                            public void Burn(int hours)
                            {
                                HoursLeft = Math.Max(0, HoursLeft - hours);
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How is xUnit's `Assert.Equal(7, hit)` written in NUnit?",
                null,
                ["Assert.That(hit, Is.EqualTo(7))", "Assert.That(7, Is.EqualTo(hit))", "Assert.Equal(hit, Is.EqualTo(7))", "Test.That(hit, 7)"],
                0,
                "The code's value comes first, then the check. Swapping them still passes and fails, but a failure's Expected and But was come out the wrong way round."),
            new QuizQuestion(
                "What is a test fixture?",
                null,
                ["NUnit's name for a class of tests, which NUnit makes one object of and runs all its tests on", "A test that never changes", "A test that needs the scene", "The attribute that marks a test"],
                0,
                "xUnit makes a new object for every test; NUnit makes one for the whole fixture. That's why, for now, each test makes what it needs itself."),
            new QuizQuestion(
                "`Assert.That(Damage.Hit(10, 3), Is.EqualTo(8));` fails. What does its message say?",
                null,
                ["Expected: 8, then But was: 7", "Expected: 7, then But was: 8", "Expected: 8, then Actual: 7", "Assert.That() failed"],
                0,
                "Expected is the value in Is.EqualTo, and But was is what the code gave."),
            new QuizQuestion(
                "Which attribute marks an NUnit test?",
                null,
                ["[Test]", "[Fact]", "[TestFixture]", "[Theory]"],
                0,
                "[Fact] and [Theory] are xUnit's. [TestFixture] can go on the class, but NUnit finds tests without it."),
            new QuizQuestion(
                "On your phone, a file has both `using Xunit;` and `using NUnit.Framework;`. What happens?",
                null,
                ["CS0104: 'Assert' is ambiguous, because both libraries have one", "xUnit wins, because it comes first", "NUnit wins, because Unity uses it", "Both kinds of test run"],
                0,
                "C# can't choose between two classes with the same name. Use one library per file; in Unity, there's only NUnit."),
        ],
        RecapCards =
        [
            new RecapCard("5.11.2.c1", "What is NUnit?", "A library for writing tests in C#, like xUnit, that Unity's tests are built on. A test is a public void method marked [Test]."),
            new RecapCard("5.11.2.c2", "How do you write xUnit's Assert.Equal(7, hit) in NUnit?", "Assert.That(hit, Is.EqualTo(7)): the code's value first, then what it should be."),
            new RecapCard("5.11.2.c3", "What is a test fixture, and what's different about it?", "NUnit's name for a class of tests. NUnit makes one object of it and runs all its tests on that object, where xUnit makes one per test."),
            new RecapCard("5.11.2.c4", "What does a failed Assert.That report?", "An Expected line with what you wrote in the check, and a But was line with what the code gave."),
        ],
    };

    private static LessonContent ManyCasesTestCase() => new()
    {
        LessonId = "5.11.3",
        Concept = """
            A rule is right only if it's right for every value it meets, and copying a test for each value is a lot of copying. NUnit's answer is [TestCase], its version of xUnit's [InlineData] (lesson 4.4.6): `[TestCase(10, 3, 7)]` above a test method with three parameters runs it once with 10, 3 and 7. Each [TestCase] is a test of its own, with a line of its own in the report. It's how NUnit writes a **parameterised test**.

            **Why you'd want it.** The same rule, checked at many values: an ordinary one, the edges where its answer changes, and the odd ones, such as 0. Each new case is one line, not a new test.

            Think of a market inspector checking a trader's scales with a set of weights. The check is the same every time; only the weight changes, and each gets its own line in the inspector's book.

            **The smallest program:**

            ```
            using NUnit.Framework;
            using Emberfall.Rules;

            public class DamageTests
            {
                [TestCase(10, 3, 7)]
                [TestCase(2, 5, 1)]
                [TestCase(6, 6, 1)]
                public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                {
                    Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                }
            }

            namespace Emberfall.Rules
            {
                public static class Damage
                {
                    public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                }
            }
            ```

            ```text
            Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(10, 3, 7)
            Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
            Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 6, 1)
            ```

            **Piece by piece:**

            - `[TestCase(10, 3, 7)]` hands its values to the method's parameters in order: attack 10, armour 3, expected 7.
            - There's no [Test]: a method with [TestCase] is already a test. Writing [Test] as well does no harm.
            - The method has parameters, which a plain [Test] can't. The last is usually the answer the case expects.
            - The report gives each case a line, with its values in brackets. Unity's Test Runner lists the method with each case under it, written without spaces, such as `Hit_takes_off_the_armour_but_does_at_least_1(10,3,7)`.

            **From xUnit:** a [Theory] with `[InlineData(10, 3, 7)]` under it becomes just `[TestCase(10, 3, 7)]`.

            **What a case can hold.** Values written into the code: numbers, text, true and false. Not objects, such as a new Fighter: attributes only take constants. Work out each expected value by hand, not by running the rule, or the test checks the rule against itself.

            **Choosing cases.** One ordinary case; one at each edge, where the rule's answer changes (6 through 6 armour is exactly where the least damage, 1, takes over); and the odd ones, such as 0, or a number past the end.

            **The rules:**

            1. Give the test method parameters, with the expected value last.
            2. Put a `[TestCase(...)]` above it for each set of values, in the parameters' order.
            3. Use only constants in a case: numbers, text, true and false.
            4. Cover an ordinary case, each edge, and the odd ones.
            5. Work out every expected value by hand.

            **Common mistakes:**

            - Values in a different order from the parameters. The cases fail, or, worse, pass for the wrong reason.
            - A case with too few or too many values. It can't run, and is reported as failed without testing anything.
            - Only ordinary cases. Bugs live at the edges, so a rule tested only in the middle can still be wrong where it matters.
            - `[TestCase(new Fighter("Ayla", 50, 3, 0))]`: **CS0182**, An attribute argument must be a constant expression, typeof expression or array creation expression of an attribute parameter type.
            """,
        UnderTheHood = """
            **How cases become tests.** When NUnit builds its list of tests, it reads each [TestCase] on a method and makes a test from it, named after the method and the values. Every case runs on its own, with its own pass or fail, so one bad case doesn't hide the others. They all run on the fixture's one object, like any other test.

            **Why only constants.** An attribute is stored in the compiled assembly beside the method it labels (lesson 1.16.4), so its values have to be known when the code is compiled. A Fighter only exists once the program runs. NUnit has other ways to hand a test richer values, but Emberfall's rules never need them: their inputs are numbers and words.

            **The names in Unity.** Unity's Test Runner writes a case's values as NUnit does, without a space after each comma, such as `(10,3,7)`. Sharpen's report adds the spaces, as C# is usually written. The values are the same either way.
            """,
        Examples =
        [
            new WorkedExample(
                "One test, three cases",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DamageTests
                {
                    [TestCase(10, 3, 7)]
                    [TestCase(2, 5, 1)]
                    [TestCase(6, 6, 1)]
                    public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                    {
                        Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Damage
                    {
                        public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(10, 3, 7)
                Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
                Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 6, 1)
                ```

                Three tests from one method. The first case is an ordinary blow. The second is armour bigger than the attack, where the least damage takes over. The third sits exactly on the edge: 6 through 6 would be 0, so it's 1. The method's body is written once, and reads the same for every case.

                **Try this:** add `[TestCase(0, 0, 1)]`. A fourth line appears: even no attack at all does 1, which might be worth asking the game's designer about.
                """),
            new WorkedExample(
                "Text and true or false",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class ExitTests
                {
                    [TestCase("north", true)]
                    [TestCase("East", true)]
                    [TestCase("WEST", true)]
                    [TestCase("sword", false)]
                    public void Only_the_four_directions_are_directions(string word, bool expected)
                    {
                        Assert.That(Exits.IsDirection(word), Is.EqualTo(expected));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Exits
                    {
                        public static bool IsDirection(string word) => word.ToLowerInvariant() is "north" or "south" or "east" or "west";
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: ExitTests.Only_the_four_directions_are_directions("north", true)
                Passed: ExitTests.Only_the_four_directions_are_directions("East", true)
                Passed: ExitTests.Only_the_four_directions_are_directions("WEST", true)
                Passed: ExitTests.Only_the_four_directions_are_directions("sword", false)
                ```

                Cases can hold text and bools too. The text shows in quotes in the report, as it's written in the code. The cases try each way a player might type a direction, in any case, and one word that isn't a direction at all. IsDirection lowers the word with ToLowerInvariant (lesson 1.4.9), then checks it against the four with `or` patterns (lesson 1.12.3).

                **Try this:** add `[TestCase("up", false)]`. It passes: Emberfall's exits are the four compass words, for now.
                """),
            new WorkedExample(
                "The edge case that finds the bug",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class InnTests
                {
                    [TestCase(1, 1)]
                    [TestCase(3, 3)]
                    [TestCase(0, 0)]
                    public void A_night_costs_1_gold(int nights, int expected)
                    {
                        Assert.That(Inn.Bill(nights), Is.EqualTo(expected));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Inn
                    {
                        public static int Bill(int nights) => Math.Max(1, nights);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: InnTests.A_night_costs_1_gold(1, 1)
                Passed: InnTests.A_night_costs_1_gold(3, 3)
                Failed: InnTests.A_night_costs_1_gold(0, 0)
                    Expected: 0
                    But was:  1
                ```

                In Emberfall a night at the inn is 1 gold at every level. Someone made sure a stay is never free, and forgot the guest who doesn't stay at all. The ordinary cases pass; the odd one, 0 nights, catches it. The failure is reported on its own case, so you can see exactly which values broke the rule.

                **Try this:** fix Bill so it gives back `nights`. All three pass.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DamageTests
                {
                    [TestCase(20, 25, 15)]
                    [TestCase(15, 50, 7)]
                    [TestCase(20, 100, 0)]
                    [TestCase(20, 0, 20)]
                    public void Resistance_takes_off_its_share(int damage, int percent, int expected)
                    {
                        Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Damage
                    {
                        public static int Resist(int damage, int percent) => damage * (100 - percent) / 100;
                    }
                }
                """,
                "How many lines does the report have, and how many passed?",
                ["4 lines, all Passed", "1 line, Passed", "4 lines, with (15, 50, 7) Failed", "1 line for the method, with 4 cases inside it"],
                0,
                "Each case is a test with its own line. 15 × 50 / 100 is 7.5, and whole-number division rounds it down to 7, so that case passes too."),
            new PredictQuestion(
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class ExitTests
                {
                    [TestCase("north", true)]
                    public void Only_the_four_directions_are_directions(string word, bool expected)
                    {
                        Assert.That(Exits.IsDirection(word), Is.EqualTo(expected));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Exits
                    {
                        public static bool IsDirection(string word) => word.ToLowerInvariant() is "north" or "south" or "east" or "west";
                    }
                }
                """,
                "What is the report's line?",
                ["Passed: ExitTests.Only_the_four_directions_are_directions(\"north\", true)", "Passed: ExitTests.Only_the_four_directions_are_directions", "Passed: ExitTests.Only_the_four_directions_are_directions(north, true)", "Nothing: the method needs [Test] as well"],
                0,
                "A case's line is the test's name with its values in brackets, text in quotes. [TestCase] makes the method a test without [Test]."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.11.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Three tests into one",
                Prompt = """
                    These three tests are the same test with different values. Replace them with one method, `A_rest_restores_a_quarter_up_to_max(int health, int max, int expected)`, and three [TestCase]s with the same values, in the same order:

                    ```text
                    Passed: HealingTests.A_rest_restores_a_quarter_up_to_max(30, 60, 45)
                    Passed: HealingTests.A_rest_restores_a_quarter_up_to_max(45, 50, 50)
                    Passed: HealingTests.A_rest_restores_a_quarter_up_to_max(0, 40, 10)
                    ```
                    """,
                StarterCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class HealingTests
                    {
                        [Test]
                        public void Rest_from_30_of_60()
                        {
                            Assert.That(Healing.AfterRest(30, 60), Is.EqualTo(45));
                        }

                        [Test]
                        public void Rest_from_45_of_50()
                        {
                            Assert.That(Healing.AfterRest(45, 50), Is.EqualTo(50));
                        }

                        [Test]
                        public void Rest_from_0_of_40()
                        {
                            Assert.That(Healing.AfterRest(0, 40), Is.EqualTo(10));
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
                ExpectedOutput = "Passed: HealingTests.A_rest_restores_a_quarter_up_to_max(30, 60, 45)\nPassed: HealingTests.A_rest_restores_a_quarter_up_to_max(45, 50, 50)\nPassed: HealingTests.A_rest_restores_a_quarter_up_to_max(0, 40, 10)",
                MustContain = ["[TestCase(30, 60, 45)]", "[TestCase(45, 50, 50)]", "[TestCase(0, 40, 10)]", "int expected)"],
                MustNotContain = ["[Test]"],
                Hint = "The method's body is one line: Assert.That(Healing.AfterRest(health, max), Is.EqualTo(expected));. Each case's values go in the parameters' order: health, max, expected.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class HealingTests
                    {
                        [TestCase(30, 60, 45)]
                        [TestCase(45, 50, 50)]
                        [TestCase(0, 40, 10)]
                        public void A_rest_restores_a_quarter_up_to_max(int health, int max, int expected)
                        {
                            Assert.That(Healing.AfterRest(health, max), Is.EqualTo(expected));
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
                Id = "5.11.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Health by level",
                Prompt = """
                    In namespace Emberfall.Rules, write `public static class HealthRules` with `Max(int level, int vigour)`: Emberfall's 60, plus 14 a level, plus 10 a point of Vigour. Test it with one method, `Health_grows_with_level_and_vigour(int level, int vigour, int expected)`, and three cases: level 1 with no Vigour, level 3 with 4, and level 10 with 5. Work the answers out by hand:

                    ```text
                    Passed: HealthTests.Health_grows_with_level_and_vigour(1, 0, 74)
                    Passed: HealthTests.Health_grows_with_level_and_vigour(3, 4, 142)
                    Passed: HealthTests.Health_grows_with_level_and_vigour(10, 5, 250)
                    ```
                    """,
                ExpectedOutput = "Passed: HealthTests.Health_grows_with_level_and_vigour(1, 0, 74)\nPassed: HealthTests.Health_grows_with_level_and_vigour(3, 4, 142)\nPassed: HealthTests.Health_grows_with_level_and_vigour(10, 5, 250)",
                MustContain = ["using NUnit.Framework;", "[TestCase(1, 0, 74)]", "HealthRules.Max(level, vigour)"],
                Hint = "Max is one line: 60 + level * 14 + vigour * 10. The test class is called HealthTests, and its one method asserts that HealthRules.Max(level, vigour) is equal to expected.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class HealthTests
                    {
                        [TestCase(1, 0, 74)]
                        [TestCase(3, 4, 142)]
                        [TestCase(10, 5, 250)]
                        public void Health_grows_with_level_and_vigour(int level, int vigour, int expected)
                        {
                            Assert.That(HealthRules.Max(level, vigour), Is.EqualTo(expected));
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
                Id = "5.11.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A colour for every rarity",
                Prompt = """
                    In namespace Emberfall.Rules, write `public static class Rarity` with `ColourOf(string rarity)`, a switch expression: common is white, uncommon green, rare blue, epic purple, and anything else grey. Test it with `Each_rarity_has_its_colour(string rarity, string colour)` and four cases, one of them a rarity that doesn't exist:

                    ```text
                    Passed: RarityTests.Each_rarity_has_its_colour("common", "white")
                    Passed: RarityTests.Each_rarity_has_its_colour("rare", "blue")
                    Passed: RarityTests.Each_rarity_has_its_colour("epic", "purple")
                    Passed: RarityTests.Each_rarity_has_its_colour("cursed", "grey")
                    ```
                    """,
                ExpectedOutput = "Passed: RarityTests.Each_rarity_has_its_colour(\"common\", \"white\")\nPassed: RarityTests.Each_rarity_has_its_colour(\"rare\", \"blue\")\nPassed: RarityTests.Each_rarity_has_its_colour(\"epic\", \"purple\")\nPassed: RarityTests.Each_rarity_has_its_colour(\"cursed\", \"grey\")",
                MustContain = ["using NUnit.Framework;", "[TestCase(\"common\", \"white\")]", "[TestCase(\"cursed\", \"grey\")]", "Rarity.ColourOf(rarity)"],
                Hint = "A case can hold text: `[TestCase(\"rare\", \"blue\")]`. The switch's last arm, `_ => \"grey\"`, catches everything else.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class RarityTests
                    {
                        [TestCase("common", "white")]
                        [TestCase("rare", "blue")]
                        [TestCase("epic", "purple")]
                        [TestCase("cursed", "grey")]
                        public void Each_rarity_has_its_colour(string rarity, string colour)
                        {
                            Assert.That(Rarity.ColourOf(rarity), Is.EqualTo(colour));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Rarity
                        {
                            public static string ColourOf(string rarity) => rarity switch
                            {
                                "common" => "white",
                                "uncommon" => "green",
                                "rare" => "blue",
                                "epic" => "purple",
                                _ => "grey",
                            };
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Shares of the loot",
                Prompt = """
                    In namespace Emberfall.Rules, `Loot` has `ShareOf(int gold, int heroes)`: each hero's share, in whole gold. Test it with `Each_hero_gets_an_equal_share_in_whole_gold(int gold, int heroes, int expected)` and three cases: 47 gold between 3, 12 between 4, and 5 between 6:

                    ```text
                    Passed: LootTests.Each_hero_gets_an_equal_share_in_whole_gold(47, 3, 15)
                    Passed: LootTests.Each_hero_gets_an_equal_share_in_whole_gold(12, 4, 3)
                    Passed: LootTests.Each_hero_gets_an_equal_share_in_whole_gold(5, 6, 0)
                    ```
                    """,
                ExpectedOutput = "Passed: LootTests.Each_hero_gets_an_equal_share_in_whole_gold(47, 3, 15)\nPassed: LootTests.Each_hero_gets_an_equal_share_in_whole_gold(12, 4, 3)\nPassed: LootTests.Each_hero_gets_an_equal_share_in_whole_gold(5, 6, 0)",
                MustContain = ["using NUnit.Framework;", "[TestCase(47, 3, 15)]", "[TestCase(5, 6, 0)]", "Loot.ShareOf(gold, heroes)"],
                Hint = "Whole-number division gives the share and drops what's left over. The third case is the odd one: more heroes than gold.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LootTests
                    {
                        [TestCase(47, 3, 15)]
                        [TestCase(12, 4, 3)]
                        [TestCase(5, 6, 0)]
                        public void Each_hero_gets_an_equal_share_in_whole_gold(int gold, int heroes, int expected)
                        {
                            Assert.That(Loot.ShareOf(gold, heroes), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Loot
                        {
                            public static int ShareOf(int gold, int heroes) => gold / heroes;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: resistance at the edges",
                Prompt = """
                    Without looking back, write `Damage.Resist(int damage, int percent)`, which takes the percent off, rounded down, in namespace Emberfall.Rules, and one test method, `Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)`, with four cases: an ordinary one, one that rounds down, full resistance and none:

                    ```text
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)
                    ```
                    """,
                ExpectedOutput = "Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 100, 0)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 0, 20)",
                MustContain = ["using NUnit.Framework;", "[TestCase(15, 50, 7)]", "[TestCase(20, 100, 0)]", "Damage.Resist(damage, percent)"],
                Hint = "Resist is `damage * (100 - percent) / 100`. Four [TestCase]s go above the one method, in the order shown.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        [TestCase(20, 100, 0)]
                        [TestCase(20, 0, 20)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Resist(int damage, int percent) => damage * (100 - percent) / 100;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Cases that should be refused",
                Prompt = """
                    In namespace Emberfall.Rules, `Damage.Resist(int damage, int percent)` throws an ArgumentOutOfRangeException, made with `nameof(percent)`, when the percent is below 0 or over 100. Test both sides of each edge. `A_percent_outside_0_to_100_is_refused(int percent)` has cases -1 and 101, and uses Assert.Throws with a damage of 20. `The_edges_are_allowed(int percent, int expected)` has cases 0 and 100, each with what 20 damage comes to:

                    ```text
                    Passed: DamageTests.A_percent_outside_0_to_100_is_refused(-1)
                    Passed: DamageTests.A_percent_outside_0_to_100_is_refused(101)
                    Passed: DamageTests.The_edges_are_allowed(0, 20)
                    Passed: DamageTests.The_edges_are_allowed(100, 0)
                    ```
                    """,
                ExpectedOutput = "Passed: DamageTests.A_percent_outside_0_to_100_is_refused(-1)\nPassed: DamageTests.A_percent_outside_0_to_100_is_refused(101)\nPassed: DamageTests.The_edges_are_allowed(0, 20)\nPassed: DamageTests.The_edges_are_allowed(100, 0)",
                MustContain = ["[TestCase(-1)]", "[TestCase(101)]", "Assert.Throws<ArgumentOutOfRangeException>(", "throw new ArgumentOutOfRangeException(nameof(percent));"],
                Hint = "A case can hold one value: `[TestCase(-1)]` above a method with one parameter. Inside, `Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Resist(20, percent));`.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(-1)]
                        [TestCase(101)]
                        public void A_percent_outside_0_to_100_is_refused(int percent)
                        {
                            Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Resist(20, percent));
                        }

                        [TestCase(0, 20)]
                        [TestCase(100, 0)]
                        public void The_edges_are_allowed(int percent, int expected)
                        {
                            Assert.That(Damage.Resist(20, percent), Is.EqualTo(expected));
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
                Id = "5.11.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Edges find bugs",
                Prompt = """
                    Emberfall's first levels need 0, 165, 345 and 540 XP. The two cases here are both in the middle of a level, and both pass. Add four cases under them, at the edges: 0 XP (level 1), 164 (still level 1), 165 (level 2) and 345 (level 3). Some fail: the rule has a bug right at the edges. Fix it, so every case passes:

                    ```text
                    Passed: LevelTests.Xp_sets_the_level(100, 1)
                    Passed: LevelTests.Xp_sets_the_level(200, 2)
                    Passed: LevelTests.Xp_sets_the_level(0, 1)
                    Passed: LevelTests.Xp_sets_the_level(164, 1)
                    Passed: LevelTests.Xp_sets_the_level(165, 2)
                    Passed: LevelTests.Xp_sets_the_level(345, 3)
                    ```
                    """,
                StarterCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTests
                    {
                        [TestCase(100, 1)]
                        [TestCase(200, 2)]
                        public void Xp_sets_the_level(int xp, int expected)
                        {
                            Assert.That(Levels.ForXp(xp), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Levels
                        {
                            private static readonly int[] XpNeeded = { 0, 165, 345, 540 };

                            // A level is gained for each amount of XP the hero has reached.
                            public static int ForXp(int xp)
                            {
                                int level = 0;
                                foreach (int needed in XpNeeded)
                                {
                                    if (xp > needed)
                                    {
                                        level++;
                                    }
                                }

                                return level;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: LevelTests.Xp_sets_the_level(100, 1)\nPassed: LevelTests.Xp_sets_the_level(200, 2)\nPassed: LevelTests.Xp_sets_the_level(0, 1)\nPassed: LevelTests.Xp_sets_the_level(164, 1)\nPassed: LevelTests.Xp_sets_the_level(165, 2)\nPassed: LevelTests.Xp_sets_the_level(345, 3)",
                MustContain = ["[TestCase(0, 1)]", "[TestCase(164, 1)]", "[TestCase(165, 2)]", "[TestCase(345, 3)]"],
                Hint = "With the new cases in, three fail: 0, 165 and 345. Each is exactly the XP a level needs. Does reaching 165 count, or only going past it?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LevelTests
                    {
                        [TestCase(100, 1)]
                        [TestCase(200, 2)]
                        [TestCase(0, 1)]
                        [TestCase(164, 1)]
                        [TestCase(165, 2)]
                        [TestCase(345, 3)]
                        public void Xp_sets_the_level(int xp, int expected)
                        {
                            Assert.That(Levels.ForXp(xp), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Levels
                        {
                            private static readonly int[] XpNeeded = { 0, 165, 345, 540 };

                            // A level is gained for each amount of XP the hero has reached.
                            public static int ForXp(int xp)
                            {
                                int level = 0;
                                foreach (int needed in XpNeeded)
                                {
                                    if (xp >= needed)
                                    {
                                        level++;
                                    }
                                }

                                return level;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Item budgets",
                Prompt = """
                    Emberfall gives every item a budget of stats: its level × its rarity's multiplier × its slot's weight, rounded down. In namespace Emberfall.Rules, write `public static class ItemBudget` with `For(int level, string rarity, string slot)`, giving back an int. Keep the multipliers and weights as decimals (lesson 1.10.5), so the sums are exact, in two private methods with switch expressions:

                    - Rarity: common 1.0, uncommon 1.35, rare 1.8, epic 2.4.
                    - Slot: weapon 1.6, chest 1.2, head 1.0, trinket 0.6.
                    - Anything else throws an ArgumentException.

                    Test it with `The_budget_is_level_times_rarity_times_slot(int level, string rarity, string slot, int expected)` and four cases, and `An_unknown_rarity_is_refused(string rarity)` with one, which asks for a level 10 head:

                    ```text
                    Passed: ItemBudgetTests.The_budget_is_level_times_rarity_times_slot(15, "rare", "weapon", 43)
                    Passed: ItemBudgetTests.The_budget_is_level_times_rarity_times_slot(10, "common", "chest", 12)
                    Passed: ItemBudgetTests.The_budget_is_level_times_rarity_times_slot(20, "epic", "trinket", 28)
                    Passed: ItemBudgetTests.The_budget_is_level_times_rarity_times_slot(8, "uncommon", "head", 10)
                    Passed: ItemBudgetTests.An_unknown_rarity_is_refused("cursed")
                    ```
                    """,
                ExpectedOutput = "Passed: ItemBudgetTests.The_budget_is_level_times_rarity_times_slot(15, \"rare\", \"weapon\", 43)\nPassed: ItemBudgetTests.The_budget_is_level_times_rarity_times_slot(10, \"common\", \"chest\", 12)\nPassed: ItemBudgetTests.The_budget_is_level_times_rarity_times_slot(20, \"epic\", \"trinket\", 28)\nPassed: ItemBudgetTests.The_budget_is_level_times_rarity_times_slot(8, \"uncommon\", \"head\", 10)\nPassed: ItemBudgetTests.An_unknown_rarity_is_refused(\"cursed\")",
                MustContain = ["using NUnit.Framework;", "[TestCase(15, \"rare\", \"weapon\", 43)]", "[TestCase(\"cursed\")]", "1.8m", "Assert.Throws<ArgumentException>("],
                Hint = "For is one line: `(int)(level * Multiplier(rarity) * Weight(slot))`, where each private method is a switch on the text whose last arm is `_ => throw new ArgumentException(...)`. A decimal is written with an m, such as 1.35m.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ItemBudgetTests
                    {
                        [TestCase(15, "rare", "weapon", 43)]
                        [TestCase(10, "common", "chest", 12)]
                        [TestCase(20, "epic", "trinket", 28)]
                        [TestCase(8, "uncommon", "head", 10)]
                        public void The_budget_is_level_times_rarity_times_slot(int level, string rarity, string slot, int expected)
                        {
                            Assert.That(ItemBudget.For(level, rarity, slot), Is.EqualTo(expected));
                        }

                        [TestCase("cursed")]
                        public void An_unknown_rarity_is_refused(string rarity)
                        {
                            Assert.Throws<ArgumentException>(() => ItemBudget.For(10, rarity, "head"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class ItemBudget
                        {
                            public static int For(int level, string rarity, string slot) => (int)(level * Multiplier(rarity) * Weight(slot));

                            private static decimal Multiplier(string rarity) => rarity switch
                            {
                                "common" => 1.0m,
                                "uncommon" => 1.35m,
                                "rare" => 1.8m,
                                "epic" => 2.4m,
                                _ => throw new ArgumentException($"Unknown rarity: {rarity}.", nameof(rarity)),
                            };

                            private static decimal Weight(string slot) => slot switch
                            {
                                "weapon" => 1.6m,
                                "chest" => 1.2m,
                                "head" => 1.0m,
                                "trinket" => 0.6m,
                                _ => throw new ArgumentException($"Unknown slot: {slot}.", nameof(slot)),
                            };
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.11.3.pc1",
                Title = "Cases in Unity's Test Runner",
                Steps = """
                    1. Open Practice, and open Assets/Scripts/Tests/DamageTests in your code editor.
                    2. Replace everything in it with the code below: Hit's two tests become one method with three cases, and Resist gets cases of its own. Save, and switch to Unity.
                    3. In the Test Runner's EditMode tab, open DamageTests and both of the methods with cases, and click Run All.

                    ```
                    using System;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class DamageTests
                    {
                        [TestCase(10, 3, 7)]
                        [TestCase(2, 5, 1)]
                        [TestCase(6, 6, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        [TestCase(20, 100, 0)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_more_damage()
                        {
                            Assert.That(Damage.Critical(8), Is.GreaterThan(8));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }
                    ```
                    """,
                Expected = """
                    DamageTests holds four entries: the two plain tests, and the two methods with cases, each of which opens to show its cases, such as `Hit_takes_off_the_armour_but_does_at_least_1(10,3,7)` and `Resistance_takes_off_its_share_rounded_down(15,50,7)`. After Run All, every case has a green tick of its own: eight tests in all.
                    """,
                Troubleshooting = """
                    - A case has a red cross: compare its values with the box. The order is attack, armour, expected, and damage, percent, expected.
                    - The methods with cases don't open: they have no cases. Check each [TestCase] line is directly above its method.
                    - Red errors about TestCase: the file is missing `using NUnit.Framework;`.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.11.3.d1",
                Prompt = """
                    One case fails, but the rule is right: 15 damage against 50 percent resistance is 7.5, which the rule rounds down to 7. Fix the test, not the rule, so the report says:

                    ```text
                    Passed: DamageTests.Resistance_takes_off_its_share(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share(15, 50, 7)
                    Passed: DamageTests.Resistance_takes_off_its_share(20, 100, 0)
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 8)]
                        [TestCase(20, 100, 0)]
                        public void Resistance_takes_off_its_share(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Resist(int damage, int percent) => damage * (100 - percent) / 100;
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Resistance_takes_off_its_share(20, 25, 15)\nPassed: DamageTests.Resistance_takes_off_its_share(15, 50, 7)\nPassed: DamageTests.Resistance_takes_off_its_share(20, 100, 0)",
                Hint = "A failing test isn't always a broken rule. Work out the second case by hand: what is 15 × 50 / 100 in whole numbers?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        [TestCase(20, 100, 0)]
                        public void Resistance_takes_off_its_share(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Resist(int damage, int percent) => damage * (100 - percent) / 100;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.11.3.d2",
                Prompt = """
                    Both cases fail, though the rule is lesson 5.10.5's and the expected values are right: 10 through 3 armour is 7, and 2 through 5 is the least, 1. Fix it so the report says:

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(10, 3, 7)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(10, 3, 7)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int armour, int attack, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(10, 3, 7)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)",
                Hint = "A case hands its values to the parameters in order. In the first case, which parameter gets the 10?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(10, 3, 7)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Damage
                        {
                            public static int Hit(int attack, int armour) => Math.Max(1, attack - armour);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `[TestCase(10, 3, 7)]` above a test method do?",
                null,
                ["Runs the method once as a test of its own, with 10, 3 and 7 for its parameters", "Runs the test 10 times, then 3, then 7", "Checks that the method gives back 10, 3 or 7", "Marks the method as slow"],
                0,
                "Each [TestCase] is one set of values, handed to the parameters in order, and one line in the report."),
            new QuizQuestion(
                "How is xUnit's [Theory] with `[InlineData(10, 3, 7)]` written in NUnit?",
                null,
                ["[TestCase(10, 3, 7)], with no [Theory]", "[Theory] with [TestCase(10, 3, 7)]", "[Test(10, 3, 7)]", "[InlineData(10, 3, 7)] with [Test]"],
                0,
                "A method with [TestCase] is already a test, so NUnit needs nothing like [Theory]."),
            new QuizQuestion(
                "Why can't a [TestCase] hold `new Fighter(\"Ayla\", 50, 3, 0)`?",
                null,
                ["Attribute values must be constants, known when the code is compiled; a Fighter only exists when it runs", "Fighters are too big for a test", "TestCase only takes numbers", "It can, if the Fighter is public"],
                0,
                "Numbers, text and true or false are fine. An object is made while the program runs, too late for an attribute."),
            new QuizQuestion(
                "One case of four fails. What happens to the other three?",
                null,
                ["They run and report on their own, as separate tests", "They're skipped", "They're all reported as failed", "The method stops at the failing case"],
                0,
                "Each case is its own test with its own line, so the report shows exactly which values broke the rule."),
            new QuizQuestion(
                "A level-up rule changes at 165 XP. Which cases test it best?",
                null,
                ["164 and 165, as well as an ordinary value and 0", "100 and 200", "165 only", "As many random values as possible"],
                0,
                "Bugs live at edges. The values either side of where the answer changes catch the commonest mistake, > where >= was meant."),
        ],
        RecapCards =
        [
            new RecapCard("5.11.3.c1", "What does [TestCase] do?", "Gives a test method one set of values for its parameters. The method runs once for each [TestCase], as a test of its own."),
            new RecapCard("5.11.3.c2", "How does a case show in the report?", "As the test's name with its values in brackets, such as Hit_takes_off_the_armour_but_does_at_least_1(10, 3, 7)."),
            new RecapCard("5.11.3.c3", "What can a [TestCase] hold?", "Constants only: numbers, text, and true or false. Not objects, which only exist when the program runs."),
            new RecapCard("5.11.3.c4", "Which cases should a parameterised test cover?", "An ordinary value, each edge where the answer changes, and odd values such as 0, each worked out by hand."),
        ],
    };

    private static LessonContent AFreshStartSetUpAndTearDown() => new()
    {
        LessonId = "5.11.4",
        Concept = """
            Lesson 5.11.2 said NUnit makes one object of a test fixture and runs all its tests on it. Here's why that matters. Give a fixture a field, and every one of its tests shares it:

            ```
            public class DummyTests
            {
                private readonly Dummy _dummy = new Dummy(40);

                [Test]
                public void A_hit_of_10_leaves_30()
                {
                    _dummy.Hit(10);

                    Assert.That(_dummy.Health, Is.EqualTo(30));
                }

                [Test]
                public void A_hit_of_20_leaves_20()
                {
                    _dummy.Hit(20);

                    Assert.That(_dummy.Health, Is.EqualTo(20));
                }
            }
            ```

            ```text
            Passed: DummyTests.A_hit_of_10_leaves_30
            Failed: DummyTests.A_hit_of_20_leaves_20
                Expected: 20
                But was:  10
            ```

            The field initializer ran once, when NUnit made the fixture, so the second test hit a dummy the first had already hit. In xUnit both would pass, because each test gets a new object (lesson 4.4.8). And Unity's Test Runner doesn't promise to run tests in the order they're written, so in Unity it could be either test that fails.

            **The fix: [SetUp].** It marks a method NUnit runs before each test in the fixture. It's NUnit's **test setup**, where xUnit used the constructor. Make each test's fresh objects there:

            ```
            public class DummyTests
            {
                private Dummy _dummy = null!;

                [SetUp]
                public void MakeAFreshDummy()
                {
                    _dummy = new Dummy(40);
                }

                // The two tests, exactly as before.
            }
            ```

            Now both pass: each test starts with a dummy of 40.

            **Why you'd want it.** Every test starts from the same clean place, whatever the others did, and in any order. The arrange that every test shares is written once.

            Think of an inn. Before each guest arrives, the room is made up fresh; after each one leaves, the sheets are stripped. The building itself was put up once, long before any guest.

            **Piece by piece:**

            - `[SetUp]` goes on a public void method with no parameters, named for what it prepares.
            - The field isn't readonly any more: SetUp gives it a new object before every test.
            - `= null!`: on your phone, nullable reference types are on, and the compiler can't see that SetUp fills the field before any test reads it. `null!` (lesson 2.5.9) promises that it will. In Unity, where nullable checks are off, the field is just `private Dummy _dummy;`.

            **Tidying up: [TearDown].** It marks a method NUnit runs after each test, even one that failed: NUnit's **teardown**, where xUnit used Dispose (lesson 4.6.7). It tidies what a test leaves outside the fixture, such as a file it wrote, and, from lesson 5.11.6, the game objects it made.

            **Once for the fixture: [OneTimeSetUp] and [OneTimeTearDown].** They run once for the whole fixture: before its first test, and after its last. Use them for something slow to make that no test changes, such as a price list read from a big file. Anything a test changes belongs in [SetUp].

            For a fixture with two tests, NUnit runs: [OneTimeSetUp]; [SetUp], the first test, [TearDown]; [SetUp], the second test, [TearDown]; then [OneTimeTearDown].

            **The rules:**

            1. Make what each test changes in a [SetUp] method, into fields.
            2. Tidy what a test leaves behind outside the fixture, such as files, in [TearDown].
            3. Use [OneTimeSetUp] only for what no test changes.
            4. No test may depend on another having run, or on their order.
            5. On your phone, a field SetUp fills starts as `= null!`; in Unity, it's a plain field.

            **Common mistakes:**

            - `[Setup]`, with a small u: **CS0246**, The type or namespace name 'Setup' could not be found. NUnit spells them SetUp and TearDown.
            - Leaving readonly on a field SetUp assigns: **CS0191**, A readonly field cannot be assigned to (except in a constructor or init-only setter of the type in which the field is defined or a variable initializer).
            - Making something a test changes in [OneTimeSetUp]. It leaks from test to test, just like the field initializer.
            - A test that only passes when another has run first. In Unity's Test Runner, it may not have.
            """,
        UnderTheHood = """
            **Why one object.** Making the fixture once lets [OneTimeSetUp] build something expensive a single time for all its tests. The price is that fields carry over from test to test, and [SetUp] is how NUnit asks you to pay it.

            **When things go wrong.** If [SetUp] throws, the test fails without running, because it would start from a broken place. If the test itself fails, [TearDown] still runs, so a failing test can't leave a file behind to break the next one.

            **Static fields leak everywhere.** A static field belongs to the class, not to any object (lesson 2.6.1), so it's shared in xUnit and NUnit alike. [SetUp] can reset one, but it's simpler not to keep test state in static fields at all.

            **Order.** Sharpen runs a fixture's tests in the order they're written, which keeps reports easy to compare. Unity's Test Runner promises no order. A test that's only right in one order is a **flaky test** waiting to happen: it passes on your phone and fails at your PC, or one day after you rename it.
            """,
        Examples =
        [
            new WorkedExample(
                "One object, two tests",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DummyTests
                {
                    private readonly Dummy _dummy = new Dummy(40);

                    [Test]
                    public void A_hit_of_10_leaves_30()
                    {
                        _dummy.Hit(10);

                        Assert.That(_dummy.Health, Is.EqualTo(30));
                    }

                    [Test]
                    public void A_hit_of_20_leaves_20()
                    {
                        _dummy.Hit(20);

                        Assert.That(_dummy.Health, Is.EqualTo(20));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Dummy
                    {
                        public Dummy(int health)
                        {
                            Health = health;
                        }

                        public int Health { get; private set; }

                        public void Hit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DummyTests.A_hit_of_10_leaves_30
                Failed: DummyTests.A_hit_of_20_leaves_20
                    Expected: 20
                    But was:  10
                ```

                Both tests are right; the fixture is the problem. The field initializer made one dummy, with 40 health, when NUnit made the fixture's one object. The first test took it to 30. The second hit that same dummy for 20, leaving 10. Run the second test on its own, and it passes, which is exactly what makes this kind of bug hard to spot.

                **Try this:** swap the two tests round. Now the other one fails: whichever runs second sees the leftovers.
                """),
            new WorkedExample(
                "A fresh dummy for every test",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DummyTests
                {
                    private Dummy _dummy = null!;

                    [SetUp]
                    public void MakeAFreshDummy()
                    {
                        _dummy = new Dummy(40);
                    }

                    [Test]
                    public void A_hit_of_10_leaves_30()
                    {
                        _dummy.Hit(10);

                        Assert.That(_dummy.Health, Is.EqualTo(30));
                    }

                    [Test]
                    public void A_hit_of_20_leaves_20()
                    {
                        _dummy.Hit(20);

                        Assert.That(_dummy.Health, Is.EqualTo(20));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Dummy
                    {
                        public Dummy(int health)
                        {
                            Health = health;
                        }

                        public int Health { get; private set; }

                        public void Hit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DummyTests.A_hit_of_10_leaves_30
                Passed: DummyTests.A_hit_of_20_leaves_20
                ```

                The same tests, and one change: the dummy is made in MakeAFreshDummy, which NUnit runs before each test. The fixture is still one object, but its field holds a new dummy every time a test starts, so the order no longer matters.

                **Try this:** add a third test, `Health_stops_at_0`, that hits for 50 and expects 0. It passes, whatever ran before it.
                """),
            new WorkedExample(
                "Tidying up after each test",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class BookmarkTests
                {
                    private const string BookmarkFile = "bookmark.txt";

                    [TearDown]
                    public void DeleteTheBookmark()
                    {
                        File.Delete(BookmarkFile);
                    }

                    [Test]
                    public void A_saved_page_comes_back()
                    {
                        Bookmark.Save(BookmarkFile, 12);

                        Assert.That(Bookmark.Load(BookmarkFile), Is.EqualTo(12));
                    }

                    [Test]
                    public void With_no_bookmark_a_book_opens_at_page_1()
                    {
                        Assert.That(Bookmark.Load(BookmarkFile), Is.EqualTo(1));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Bookmark
                    {
                        public static void Save(string path, int page) => File.WriteAllText(path, page.ToString());

                        public static int Load(string path) => File.Exists(path) ? int.Parse(File.ReadAllText(path)) : 1;
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: BookmarkTests.A_saved_page_comes_back
                Passed: BookmarkTests.With_no_bookmark_a_book_opens_at_page_1
                ```

                A file isn't part of the fixture, so [SetUp] making a new object wouldn't help: what one test writes to disk is still there for the next. DeleteTheBookmark runs after each test, so the second test starts with no bookmark. File.Delete (lesson 4.7.2) does nothing if there's no file, so it's safe after a test that never wrote one.

                **Try this:** take out `[TearDown]`. The second test fails with `Expected: 1` and `But was:  12`: it found the first test's bookmark.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class PurseTests
                {
                    private readonly Purse _purse = new Purse(20);

                    [Test]
                    public void Rope_costs_5()
                    {
                        _purse.Spend(5);

                        Assert.That(_purse.Gold, Is.EqualTo(15));
                    }

                    [Test]
                    public void A_torch_costs_5_too()
                    {
                        _purse.Spend(5);

                        Assert.That(_purse.Gold, Is.EqualTo(15));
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

                        public void Spend(int amount)
                        {
                            Gold -= amount;
                        }
                    }
                }
                """,
                "What does the report say?",
                ["Rope_costs_5 passes; A_torch_costs_5_too fails, with But was: 10", "Both pass", "Both fail", "Rope_costs_5 fails, with But was: 20"],
                0,
                "One fixture object, one purse of 20. The first test spends 5, leaving 15. The second spends 5 more from the same purse, leaving 10."),
            new PredictQuestion(
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class BookmarkTests
                {
                    [TearDown]
                    public void DeleteTheBookmark()
                    {
                        File.Delete("bookmark.txt");
                    }

                    [Test]
                    public void A_saved_page_comes_back()
                    {
                        Bookmark.Save("bookmark.txt", 12);

                        Assert.That(Bookmark.Load("bookmark.txt"), Is.EqualTo(13));
                    }

                    [Test]
                    public void With_no_bookmark_a_book_opens_at_page_1()
                    {
                        Assert.That(Bookmark.Load("bookmark.txt"), Is.EqualTo(1));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Bookmark
                    {
                        public static void Save(string path, int page) => File.WriteAllText(path, page.ToString());

                        public static int Load(string path) => File.Exists(path) ? int.Parse(File.ReadAllText(path)) : 1;
                    }
                }
                """,
                "The first test fails. What happens to the second?",
                ["It passes: TearDown ran after the failed test and deleted the file", "It fails: the failed test left its file behind", "It's skipped after a failure", "It fails with Expected: 1, But was: 13"],
                0,
                "TearDown runs after every test, even one that failed, which is exactly why tidying belongs there rather than at the end of the test."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.11.4.e1",
                Tier = ExerciseTier.Core,
                Title = "A fresh purse",
                Prompt = """
                    The second test fails, though the rule is right: the fixture's one purse has already paid 5 when it runs. Give every test a fresh purse of 20: make the field `private Purse _purse = null!;`, and fill it in a [SetUp] method called `GiveAyla20Gold`. Then the report says:

                    ```text
                    Passed: PurseTests.Spending_takes_the_gold
                    Passed: PurseTests.A_purse_of_20_can_pay_20
                    ```
                    """,
                StarterCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class PurseTests
                    {
                        private readonly Purse _purse = new Purse(20);

                        [Test]
                        public void Spending_takes_the_gold()
                        {
                            Assert.That(_purse.Spend(5), Is.True);
                            Assert.That(_purse.Gold, Is.EqualTo(15));
                        }

                        [Test]
                        public void A_purse_of_20_can_pay_20()
                        {
                            Assert.That(_purse.Spend(20), Is.True);
                            Assert.That(_purse.Gold, Is.EqualTo(0));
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
                    }
                    """,
                ExpectedOutput = "Passed: PurseTests.Spending_takes_the_gold\nPassed: PurseTests.A_purse_of_20_can_pay_20",
                MustContain = ["[SetUp]", "public void GiveAyla20Gold()", "_purse = new Purse(20);"],
                MustNotContain = ["private readonly Purse"],
                Hint = "A field SetUp assigns can't be readonly. The method is `[SetUp] public void GiveAyla20Gold() { _purse = new Purse(20); }`, written out over several lines.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class PurseTests
                    {
                        private Purse _purse = null!;

                        [SetUp]
                        public void GiveAyla20Gold()
                        {
                            _purse = new Purse(20);
                        }

                        [Test]
                        public void Spending_takes_the_gold()
                        {
                            Assert.That(_purse.Spend(5), Is.True);
                            Assert.That(_purse.Gold, Is.EqualTo(15));
                        }

                        [Test]
                        public void A_purse_of_20_can_pay_20()
                        {
                            Assert.That(_purse.Spend(20), Is.True);
                            Assert.That(_purse.Gold, Is.EqualTo(0));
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
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.4.e2",
                Tier = ExerciseTier.Core,
                Title = "An empty bag every time",
                Prompt = """
                    In namespace Emberfall.Rules, `Bag` keeps its items in a `private readonly List<string>`, with a `Count` property and an `Add(string item)` method. `BagTests` makes a new Bag in a [SetUp] method called `MakeAnEmptyBag`, and has three tests: `A_new_bag_is_empty` (Count is 0), `An_item_goes_in` (one Add, Count is 1) and `Two_items_go_in` (two Adds, Count is 2):

                    ```text
                    Passed: BagTests.A_new_bag_is_empty
                    Passed: BagTests.An_item_goes_in
                    Passed: BagTests.Two_items_go_in
                    ```
                    """,
                ExpectedOutput = "Passed: BagTests.A_new_bag_is_empty\nPassed: BagTests.An_item_goes_in\nPassed: BagTests.Two_items_go_in",
                MustContain = ["using NUnit.Framework;", "[SetUp]", "public void MakeAnEmptyBag()", "private Bag _bag = null!;"],
                Hint = "Count is `public int Count => _items.Count;`. Without SetUp, the third test would find the second test's rope still in the bag.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class BagTests
                    {
                        private Bag _bag = null!;

                        [SetUp]
                        public void MakeAnEmptyBag()
                        {
                            _bag = new Bag();
                        }

                        [Test]
                        public void A_new_bag_is_empty()
                        {
                            Assert.That(_bag.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void An_item_goes_in()
                        {
                            _bag.Add("rope");

                            Assert.That(_bag.Count, Is.EqualTo(1));
                        }

                        [Test]
                        public void Two_items_go_in()
                        {
                            _bag.Add("rope");
                            _bag.Add("lantern");

                            Assert.That(_bag.Count, Is.EqualTo(2));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Bag
                        {
                            private readonly List<string> _items = new List<string>();

                            public int Count => _items.Count;

                            public void Add(string item)
                            {
                                _items.Add(item);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.4.e3",
                Tier = ExerciseTier.Core,
                Title = "One lantern, three tests",
                Prompt = """
                    Write lesson 5.11.2's `Lantern` in namespace Emberfall.Rules: a constructor taking its hours of oil, `HoursLeft` with a private set, `IsLit => HoursLeft > 0`, and `Burn(int hours)`, never below 0. `LanternTests` fills a lantern of 5 hours in a [SetUp] method called `FillTheLantern`, and has three tests: `Burning_uses_oil` (burn 2, 3 left), `A_lantern_with_no_oil_goes_out` (burn 5, not lit) and `Oil_never_drops_below_0` (burn 8, 0 left):

                    ```text
                    Passed: LanternTests.Burning_uses_oil
                    Passed: LanternTests.A_lantern_with_no_oil_goes_out
                    Passed: LanternTests.Oil_never_drops_below_0
                    ```
                    """,
                ExpectedOutput = "Passed: LanternTests.Burning_uses_oil\nPassed: LanternTests.A_lantern_with_no_oil_goes_out\nPassed: LanternTests.Oil_never_drops_below_0",
                MustContain = ["using NUnit.Framework;", "[SetUp]", "public void FillTheLantern()", "_lantern = new Lantern(5);"],
                Hint = "The field is `private Lantern _lantern = null!;`. Each test now starts at its act: `_lantern.Burn(2);`, then its assert.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LanternTests
                    {
                        private Lantern _lantern = null!;

                        [SetUp]
                        public void FillTheLantern()
                        {
                            _lantern = new Lantern(5);
                        }

                        [Test]
                        public void Burning_uses_oil()
                        {
                            _lantern.Burn(2);

                            Assert.That(_lantern.HoursLeft, Is.EqualTo(3));
                        }

                        [Test]
                        public void A_lantern_with_no_oil_goes_out()
                        {
                            _lantern.Burn(5);

                            Assert.That(_lantern.IsLit, Is.False);
                        }

                        [Test]
                        public void Oil_never_drops_below_0()
                        {
                            _lantern.Burn(8);

                            Assert.That(_lantern.HoursLeft, Is.EqualTo(0));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Lantern
                        {
                            public Lantern(int hours)
                            {
                                HoursLeft = hours;
                            }

                            public int HoursLeft { get; private set; }

                            public bool IsLit => HoursLeft > 0;

                            public void Burn(int hours)
                            {
                                HoursLeft = Math.Max(0, HoursLeft - hours);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A journal that's wiped after each test",
                Prompt = """
                    In namespace Emberfall.Rules, `public static class Journal` has `Write(string path, string entry)`, which adds the entry and a new line to the end of the file with File.AppendAllText, and `CountLines(string path)`, the file's number of lines, or 0 if there's no file. `JournalTests` keeps the file's name in `private const string JournalFile = "journal.txt";` and has two tests: `One_entry_makes_one_line` and `Two_entries_make_two_lines`. Without tidying, the second would count 3. Give the fixture a [TearDown] method, `DeleteTheJournal`, that deletes the file:

                    ```text
                    Passed: JournalTests.One_entry_makes_one_line
                    Passed: JournalTests.Two_entries_make_two_lines
                    ```
                    """,
                ExpectedOutput = "Passed: JournalTests.One_entry_makes_one_line\nPassed: JournalTests.Two_entries_make_two_lines",
                MustContain = ["using NUnit.Framework;", "[TearDown]", "public void DeleteTheJournal()", "File.Delete(JournalFile);", "File.AppendAllText("],
                Hint = "CountLines is `File.Exists(path) ? File.ReadAllLines(path).Length : 0`. The entries can be anything, such as \"Found the cellar key.\".",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class JournalTests
                    {
                        private const string JournalFile = "journal.txt";

                        [TearDown]
                        public void DeleteTheJournal()
                        {
                            File.Delete(JournalFile);
                        }

                        [Test]
                        public void One_entry_makes_one_line()
                        {
                            Journal.Write(JournalFile, "Found the cellar key.");

                            Assert.That(Journal.CountLines(JournalFile), Is.EqualTo(1));
                        }

                        [Test]
                        public void Two_entries_make_two_lines()
                        {
                            Journal.Write(JournalFile, "Found the cellar key.");
                            Journal.Write(JournalFile, "The rats are gone.");

                            Assert.That(Journal.CountLines(JournalFile), Is.EqualTo(2));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Journal
                        {
                            public static void Write(string path, string entry) => File.AppendAllText(path, entry + "\n");

                            public static int CountLines(string path) => File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a full quiver",
                Prompt = """
                    Without looking back, write a rule and a fixture. In namespace Emberfall.Rules, `Quiver` has a constructor taking its arrows, `Arrows` with a private set, and `public bool Shoot()`, which takes an arrow and gives back true, or gives back false if there are none. `QuiverTests` fills a quiver of 3 in a [SetUp] method called `FillTheQuiver`, and has three tests: `A_new_quiver_holds_its_arrows` (3), `Shooting_uses_an_arrow` (one shot leaves 2) and `An_empty_quiver_cannot_shoot` (after three shots, a fourth gives back false):

                    ```text
                    Passed: QuiverTests.A_new_quiver_holds_its_arrows
                    Passed: QuiverTests.Shooting_uses_an_arrow
                    Passed: QuiverTests.An_empty_quiver_cannot_shoot
                    ```
                    """,
                ExpectedOutput = "Passed: QuiverTests.A_new_quiver_holds_its_arrows\nPassed: QuiverTests.Shooting_uses_an_arrow\nPassed: QuiverTests.An_empty_quiver_cannot_shoot",
                MustContain = ["using NUnit.Framework;", "[SetUp]", "public void FillTheQuiver()", "Is.False"],
                Hint = "Shoot checks for 0 arrows first and returns false; otherwise it takes one with -- and returns true. The last test can assert straight on the fourth shot: `Assert.That(_quiver.Shoot(), Is.False);`.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class QuiverTests
                    {
                        private Quiver _quiver = null!;

                        [SetUp]
                        public void FillTheQuiver()
                        {
                            _quiver = new Quiver(3);
                        }

                        [Test]
                        public void A_new_quiver_holds_its_arrows()
                        {
                            Assert.That(_quiver.Arrows, Is.EqualTo(3));
                        }

                        [Test]
                        public void Shooting_uses_an_arrow()
                        {
                            _quiver.Shoot();

                            Assert.That(_quiver.Arrows, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_empty_quiver_cannot_shoot()
                        {
                            _quiver.Shoot();
                            _quiver.Shoot();
                            _quiver.Shoot();

                            Assert.That(_quiver.Shoot(), Is.False);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Quiver
                        {
                            public Quiver(int arrows)
                            {
                                Arrows = arrows;
                            }

                            public int Arrows { get; private set; }

                            public bool Shoot()
                            {
                                if (Arrows == 0)
                                {
                                    return false;
                                }

                                Arrows--;
                                return true;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Once for the fixture, once for each test",
                Prompt = """
                    Imagine Marta's price list is slow to make, read from a big file: make it once for the whole fixture, in a [OneTimeSetUp] method called `WriteThePriceList`, as a `Dictionary<string, int>` with Rope at 5 and Lantern at 12. A purse is changed by every test, so give each test a fresh `Purse` of 20 (lesson 5.11.4's first exercise) in a [SetUp] method called `GiveAyla20Gold`. `ShopTests` has `Buying_a_lantern_leaves_8` and `Buying_rope_leaves_15`, each spending the item's price from the list:

                    ```text
                    Passed: ShopTests.Buying_a_lantern_leaves_8
                    Passed: ShopTests.Buying_rope_leaves_15
                    ```
                    """,
                ExpectedOutput = "Passed: ShopTests.Buying_a_lantern_leaves_8\nPassed: ShopTests.Buying_rope_leaves_15",
                MustContain = ["[OneTimeSetUp]", "public void WriteThePriceList()", "[SetUp]", "public void GiveAyla20Gold()", "_prices[\"Lantern\"]"],
                Hint = "Both fields start as `= null!`. The list: `_prices = new Dictionary<string, int> { [\"Rope\"] = 5, [\"Lantern\"] = 12 };`. A test spends with `_purse.Spend(_prices[\"Lantern\"]);`, then checks Gold.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class ShopTests
                    {
                        private Dictionary<string, int> _prices = null!;
                        private Purse _purse = null!;

                        [OneTimeSetUp]
                        public void WriteThePriceList()
                        {
                            _prices = new Dictionary<string, int> { ["Rope"] = 5, ["Lantern"] = 12 };
                        }

                        [SetUp]
                        public void GiveAyla20Gold()
                        {
                            _purse = new Purse(20);
                        }

                        [Test]
                        public void Buying_a_lantern_leaves_8()
                        {
                            _purse.Spend(_prices["Lantern"]);

                            Assert.That(_purse.Gold, Is.EqualTo(8));
                        }

                        [Test]
                        public void Buying_rope_leaves_15()
                        {
                            _purse.Spend(_prices["Rope"]);

                            Assert.That(_purse.Gold, Is.EqualTo(15));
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
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A fake for the game's log",
                Prompt = """
                    Lesson 5.10.5's GameLog writes each line through an Action it's given. A test can hand it a fake (lesson 4.5.3): a lambda that adds each line to a list. In namespace Emberfall.Rules, write `LogLevel` and `GameLog` as lesson 5.10.5 has them. In `GameLogTests`, a [SetUp] method called `StartAnEmptyLog` makes a fresh `List<string>` and a GameLog at Info that writes into it with `line => _lines.Add(line)`. Two tests: `An_info_line_has_its_level_name_and_values` logs Info `gold.found` with `("amount", 12)` and checks the first line; `A_debug_line_is_skipped_at_info` logs Debug `torches.checked` with `("count", 3)` and checks no line was written:

                    ```text
                    Passed: GameLogTests.An_info_line_has_its_level_name_and_values
                    Passed: GameLogTests.A_debug_line_is_skipped_at_info
                    ```
                    """,
                ExpectedOutput = "Passed: GameLogTests.An_info_line_has_its_level_name_and_values\nPassed: GameLogTests.A_debug_line_is_skipped_at_info",
                MustContain = ["[SetUp]", "public void StartAnEmptyLog()", "line => _lines.Add(line)", "Is.EqualTo(\"[Info] gold.found amount=12\")"],
                Hint = "Both the list and the log are fields filled in SetUp, so each test gets an empty list. The first test's assert: `Assert.That(_lines[0], Is.EqualTo(\"[Info] gold.found amount=12\"));`.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class GameLogTests
                    {
                        private List<string> _lines = null!;
                        private GameLog _log = null!;

                        [SetUp]
                        public void StartAnEmptyLog()
                        {
                            _lines = new List<string>();
                            _log = new GameLog(line => _lines.Add(line), LogLevel.Info);
                        }

                        [Test]
                        public void An_info_line_has_its_level_name_and_values()
                        {
                            _log.Info("gold.found", ("amount", 12));

                            Assert.That(_lines[0], Is.EqualTo("[Info] gold.found amount=12"));
                        }

                        [Test]
                        public void A_debug_line_is_skipped_at_info()
                        {
                            _log.Debug("torches.checked", ("count", 3));

                            Assert.That(_lines.Count, Is.EqualTo(0));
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
            },
            new Exercise
            {
                Id = "5.11.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A save slot, set up and tidied",
                Prompt = """
                    In namespace Emberfall.Rules, `SaveSlot` keeps a file's path, given to its constructor, in a readonly field. `HasSave` is true when the file exists; `Save(string hero, int gold)` writes the hero's name and gold on two lines with File.WriteAllText; `LoadHero()` and `LoadGold()` read them back with File.ReadAllLines. `SaveSlotTests` keeps `private const string SlotFile = "slot1.txt";`, makes a SaveSlot for it in a [SetUp] method called `UseSlotOne`, and deletes the file in a [TearDown] method called `EmptySlotOne`. Its tests, in this order: `A_saved_hero_loads_back` (save Ayla with 12 gold, load both), `Saving_again_keeps_only_the_last` (save 12, then 30, load 30) and `A_new_slot_is_empty` (HasSave is false):

                    ```text
                    Passed: SaveSlotTests.A_saved_hero_loads_back
                    Passed: SaveSlotTests.Saving_again_keeps_only_the_last
                    Passed: SaveSlotTests.A_new_slot_is_empty
                    ```
                    """,
                ExpectedOutput = "Passed: SaveSlotTests.A_saved_hero_loads_back\nPassed: SaveSlotTests.Saving_again_keeps_only_the_last\nPassed: SaveSlotTests.A_new_slot_is_empty",
                MustContain = ["[SetUp]", "public void UseSlotOne()", "[TearDown]", "public void EmptySlotOne()", "File.Delete(SlotFile);", "class SaveSlot"],
                Hint = "Save writes `$\"{hero}\\n{gold}\"`. LoadHero gives back `File.ReadAllLines(_path)[0]`, and LoadGold parses line [1]. Without the teardown, the last test would find the others' file.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class SaveSlotTests
                    {
                        private const string SlotFile = "slot1.txt";

                        private SaveSlot _slot = null!;

                        [SetUp]
                        public void UseSlotOne()
                        {
                            _slot = new SaveSlot(SlotFile);
                        }

                        [TearDown]
                        public void EmptySlotOne()
                        {
                            File.Delete(SlotFile);
                        }

                        [Test]
                        public void A_saved_hero_loads_back()
                        {
                            _slot.Save("Ayla", 12);

                            Assert.That(_slot.LoadHero(), Is.EqualTo("Ayla"));
                            Assert.That(_slot.LoadGold(), Is.EqualTo(12));
                        }

                        [Test]
                        public void Saving_again_keeps_only_the_last()
                        {
                            _slot.Save("Ayla", 12);
                            _slot.Save("Ayla", 30);

                            Assert.That(_slot.LoadGold(), Is.EqualTo(30));
                        }

                        [Test]
                        public void A_new_slot_is_empty()
                        {
                            Assert.That(_slot.HasSave, Is.False);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class SaveSlot
                        {
                            private readonly string _path;

                            public SaveSlot(string path)
                            {
                                _path = path;
                            }

                            public bool HasSave => File.Exists(_path);

                            public void Save(string hero, int gold) => File.WriteAllText(_path, $"{hero}\n{gold}");

                            public string LoadHero() => File.ReadAllLines(_path)[0];

                            public int LoadGold() => int.Parse(File.ReadAllLines(_path)[1]);
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.11.4.pc1",
                Title = "A fresh fighter for every test",
                Steps = """
                    1. Open Practice. Click Assets/Scripts/Tests, choose Assets > Create > Testing > C# Test Script, and name it FighterTests.
                    2. Replace everything in it with the code below, and save. Practice's Fighter, from lesson 5.10.5, takes a name, the most health, armour and resistance. As Unity has no nullable checks, the field is a plain field, with no `= null!`.
                    3. In the Test Runner's EditMode tab, click Run All.

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class FighterTests
                    {
                        private Fighter _rat;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            _rat.TakeBlow(11, false);

                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.IsDown, Is.True);
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists FighterTests beside DamageTests, with its three tests, and Run All gives all of them green ticks, whichever order Unity runs them in: each test meets a fresh rat with 40 health.
                    """,
                Troubleshooting = """
                    - `'Fighter' does not contain a constructor that takes 4 arguments`: Practice's Fighter isn't lesson 5.10.5's. Copy Fighter.cs from that lesson's first PC task.
                    - A test fails with `But was:  10` or `But was:  0`: the [SetUp] line is missing, so the tests share one rat.
                    - `The type or namespace name 'Setup' could not be found`: it's SetUp, with a capital U.
                    """,
            },
            new PcTask
            {
                Id = "5.11.4.pc2",
                Title = "A test that tidies up after itself",
                Steps = """
                    1. In Assets/Scripts/Tests, make a C# Test Script called SaveFileTests with the code below, and save. It writes a save file, reads it back, and its [TearDown] deletes the file. File needs `using System.IO;`.
                    2. Click Run All. Then open Practice's own folder in File Explorer, the one holding Assets, and look for test-save.txt.
                    3. Put `//` in front of `[TearDown]`, save, click Run All, and look in Practice's folder again.
                    4. Take the `//` out, save, click Run All, and look a third time.

                    ```
                    using System.IO;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class SaveFileTests
                    {
                        private const string SaveFile = "test-save.txt";

                        [TearDown]
                        public void DeleteTheSave()
                        {
                            File.Delete(SaveFile);
                        }

                        [Test]
                        public void A_save_written_to_a_file_reads_back()
                        {
                            File.WriteAllText(SaveFile, SaveText.Write(new SaveGame("Ayla", 3, 40)));

                            SaveGame loaded = SaveText.Read(File.ReadAllText(SaveFile));

                            Assert.That(loaded.Gold, Is.EqualTo(40));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The test passes every time. After step 2 there's no test-save.txt in Practice's folder: the teardown deleted it. After step 3 it's there, left behind by the test. After step 4 it's gone again. In the Editor, a file name with no folder in it means the project's own folder, beside Assets.
                    """,
                Troubleshooting = """
                    - `The name 'File' does not exist in the current context`: `using System.IO;` is missing.
                    - SaveText or SaveGame can't be found: they're lesson 5.10.5's, in Practice's Assets/Scripts/Rules. Copy them from that lesson's first PC task.
                    - test-save.txt is still there after step 4: the test ran before you saved the change. Save, wait for Unity to compile, and click Run All again.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.11.4.d1",
                Prompt = """
                    This doesn't compile: **CS0246**, The type or namespace name 'Setup' could not be found. Fix it so the report says:

                    ```text
                    Passed: DummyTests.A_hit_of_10_leaves_30
                    Passed: DummyTests.A_hit_of_20_leaves_20
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DummyTests
                    {
                        private Dummy _dummy = null!;

                        [Setup]
                        public void MakeAFreshDummy()
                        {
                            _dummy = new Dummy(40);
                        }

                        [Test]
                        public void A_hit_of_10_leaves_30()
                        {
                            _dummy.Hit(10);

                            Assert.That(_dummy.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_hit_of_20_leaves_20()
                        {
                            _dummy.Hit(20);

                            Assert.That(_dummy.Health, Is.EqualTo(20));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Dummy
                        {
                            public Dummy(int health)
                            {
                                Health = health;
                            }

                            public int Health { get; private set; }

                            public void Hit(int damage)
                            {
                                Health = Math.Max(0, Health - damage);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DummyTests.A_hit_of_10_leaves_30\nPassed: DummyTests.A_hit_of_20_leaves_20",
                Hint = "C# names are case-sensitive. NUnit's attribute is two words run together, each starting with a capital.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DummyTests
                    {
                        private Dummy _dummy = null!;

                        [SetUp]
                        public void MakeAFreshDummy()
                        {
                            _dummy = new Dummy(40);
                        }

                        [Test]
                        public void A_hit_of_10_leaves_30()
                        {
                            _dummy.Hit(10);

                            Assert.That(_dummy.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_hit_of_20_leaves_20()
                        {
                            _dummy.Hit(20);

                            Assert.That(_dummy.Health, Is.EqualTo(20));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Dummy
                        {
                            public Dummy(int health)
                            {
                                Health = health;
                            }

                            public int Health { get; private set; }

                            public void Hit(int damage)
                            {
                                Health = Math.Max(0, Health - damage);
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.11.4.d2",
                Prompt = """
                    Each test passes on its own, but run together the second fails with `Expected: 2` and `But was:  3`. Fix the fixture, not the tests, so the report says:

                    ```text
                    Passed: JournalTests.One_entry_makes_one_line
                    Passed: JournalTests.Two_entries_make_two_lines
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class JournalTests
                    {
                        private const string JournalFile = "journal.txt";

                        [Test]
                        public void One_entry_makes_one_line()
                        {
                            Journal.Write(JournalFile, "Found the cellar key.");

                            Assert.That(Journal.CountLines(JournalFile), Is.EqualTo(1));
                        }

                        [Test]
                        public void Two_entries_make_two_lines()
                        {
                            Journal.Write(JournalFile, "Found the cellar key.");
                            Journal.Write(JournalFile, "The rats are gone.");

                            Assert.That(Journal.CountLines(JournalFile), Is.EqualTo(2));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Journal
                        {
                            public static void Write(string path, string entry) => File.AppendAllText(path, entry + "\n");

                            public static int CountLines(string path) => File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }
                    }
                    """,
                ExpectedOutput = "Passed: JournalTests.One_entry_makes_one_line\nPassed: JournalTests.Two_entries_make_two_lines",
                Hint = "The journal file isn't part of the fixture's object, so nothing clears it between tests. Which kind of method runs after every test?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class JournalTests
                    {
                        private const string JournalFile = "journal.txt";

                        [TearDown]
                        public void DeleteTheJournal()
                        {
                            File.Delete(JournalFile);
                        }

                        [Test]
                        public void One_entry_makes_one_line()
                        {
                            Journal.Write(JournalFile, "Found the cellar key.");

                            Assert.That(Journal.CountLines(JournalFile), Is.EqualTo(1));
                        }

                        [Test]
                        public void Two_entries_make_two_lines()
                        {
                            Journal.Write(JournalFile, "Found the cellar key.");
                            Journal.Write(JournalFile, "The rats are gone.");

                            Assert.That(Journal.CountLines(JournalFile), Is.EqualTo(2));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class Journal
                        {
                            public static void Write(string path, string entry) => File.AppendAllText(path, entry + "\n");

                            public static int CountLines(string path) => File.Exists(path) ? File.ReadAllLines(path).Length : 0;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A fixture makes its dummy with a field initializer, and two tests hit it. Why does the second fail?",
                null,
                ["NUnit makes one object of the fixture, so the field initializer ran once and both tests hit the same dummy", "Field initializers don't run in tests", "The second test runs before the first", "NUnit only runs one test per fixture"],
                0,
                "xUnit would make a new object, and a new dummy, for each test. NUnit doesn't, so each test's fresh start comes from [SetUp]."),
            new QuizQuestion(
                "When does a [SetUp] method run?",
                null,
                ["Before each test in its fixture", "Once, before the fixture's first test", "After each test", "Only when a test fails"],
                0,
                "[OneTimeSetUp] is the one that runs once. [SetUp] runs before every test, so each starts fresh."),
            new QuizQuestion(
                "A test fails. Does its fixture's [TearDown] still run?",
                null,
                ["Yes: it runs after every test, failed or not", "No: a failure ends the fixture", "Only if the test threw an exception", "Only in Unity"],
                0,
                "That's what makes TearDown the right place to tidy up: a failing test can't leave its file behind for the next one."),
            new QuizQuestion(
                "What belongs in [OneTimeSetUp]?",
                null,
                ["Something slow to make that no test changes, such as a price list read from a file", "Each test's fresh fighter", "Deleting the files tests wrote", "The tests' asserts"],
                0,
                "It runs once for the fixture, so anything a test changes would leak into the next test."),
            new QuizQuestion(
                "On your phone, why is a field that SetUp fills written `private Dummy _dummy = null!;`?",
                null,
                ["Nullable checks are on, and null! promises the compiler that SetUp fills it before any test reads it", "NUnit needs every field to start as null", "Without it, SetUp doesn't run", "So the field can be readonly"],
                0,
                "In Unity, where nullable checks are off, it's just `private Dummy _dummy;`."),
        ],
        RecapCards =
        [
            new RecapCard("5.11.4.c1", "Why does an NUnit fixture need [SetUp]?", "NUnit makes one object of the fixture for all its tests, so fields carry over. [SetUp] runs before each test and makes its fresh objects."),
            new RecapCard("5.11.4.c2", "What is [TearDown] for?", "Tidying what a test leaves outside the fixture, such as a file it wrote. It runs after every test, even one that failed."),
            new RecapCard("5.11.4.c3", "What's the difference between [OneTimeSetUp] and [SetUp]?", "[OneTimeSetUp] runs once, before the fixture's first test, for what no test changes. [SetUp] runs before every test."),
            new RecapCard("5.11.4.c4", "In what order does NUnit run a fixture with two tests?", "OneTimeSetUp; SetUp, test, TearDown; SetUp, test, TearDown; then OneTimeTearDown."),
        ],
    };

    private static LessonContent EditModeTests() => new()
    {
        LessonId = "5.11.5",
        Concept = """
            Every test you've written in this unit runs without the game playing. That makes it an **Edit mode test**: a Unity test that runs in the Editor without playing the game, for code that doesn't need frames. Its test assembly has the Editor as its only platform, as Emberfall.Tests does, and the Test Runner lists its tests under the EditMode tab.

            **What "without playing" means.** No frames go by. Update never runs, and Unity's manual says you can't run coroutines in Edit mode tests. It also says that, by default, MonoBehaviours only run in Play mode, so a script's Start isn't called either. What's left is plain C#: the rules. That's most of Emberfall, and it's why unit 5.10 kept the rules apart from the scripts.

            **Why you'd want it.** Edit mode tests are quick. There's no scene to load and nothing to wait for, so a whole fixture runs in a moment, and you can have hundreds of them and run them all every few minutes.

            Think of a clockmaker. To check a clock's gears, she doesn't wait a whole day to see whether it keeps time: she turns the gears by hand on her bench, a day's worth in a minute.

            **Time, handed in.** A rule that changes over time takes the time as a number (lesson 5.10.3), so a test can hand it any amount at once: a fuse's three seconds, a night at the inn, a whole day.

            ```
            using NUnit.Framework;
            using Emberfall.Rules;

            public class FuseTests
            {
                [Test]
                public void A_fuse_burns_down_by_the_seconds_handed_in()
                {
                    Fuse fuse = new Fuse(3f);

                    fuse.Burn(1f);

                    Assert.That(fuse.SecondsLeft, Is.EqualTo(2f));
                }

                [Test]
                public void A_fuse_blows_when_its_time_is_up()
                {
                    Fuse fuse = new Fuse(3f);

                    fuse.Burn(3f);

                    Assert.That(fuse.HasBlown, Is.True);
                }
            }

            namespace Emberfall.Rules
            {
                public class Fuse
                {
                    public Fuse(float seconds)
                    {
                        SecondsLeft = seconds;
                    }

                    public float SecondsLeft { get; private set; }

                    public bool HasBlown => SecondsLeft <= 0f;

                    public void Burn(float seconds)
                    {
                        SecondsLeft = Math.Max(0f, SecondsLeft - seconds);
                    }
                }
            }
            ```

            ```text
            Passed: FuseTests.A_fuse_burns_down_by_the_seconds_handed_in
            Passed: FuseTests.A_fuse_blows_when_its_time_is_up
            ```

            **Piece by piece:**

            - There's no `using Sharpen.Engine;`, so on your phone there's no engine at all: no frames, no scene. That's your phone's Edit mode test.
            - `Burn(float seconds)` takes the time as a number. In the game, a script calls `fuse.Burn(Time.deltaTime)` in Update; in the test, `fuse.Burn(1f)` and a second has gone by.
            - Three seconds of fuse are tested in no time at all.

            **Floats need a margin.** Hand a float rule many small steps, and the answer can come out a hair off, because floats can't hold most fractions exactly (lesson 1.10.5). Burn 0.1 ten times from 3, and 2.000001 is left, not 2. So check a float with Within: `Assert.That(fuse.SecondsLeft, Is.EqualTo(2f).Within(0.001));` passes when the value is no further than 0.001 from 2.

            **The rules:**

            1. Edit mode tests are for code that needs no frames: Emberfall's rules.
            2. Hand time in as a number; an Edit mode test never waits.
            3. Check floats with Within.
            4. Keep them quick, and write lots of them.
            5. A script's Start, its Update or a coroutine needs a Play mode test, the next lesson's.

            **Common mistakes:**

            - Comparing floats exactly. It fails with something like `Expected: 2` and `But was:  2.000001`.
            - Making a game object with a script in an Edit mode test, and expecting its Start or Update to run. In Edit mode, they don't.
            - A rule that reads the time itself, such as Time.time or DateTime.Now. It can't be tested without really waiting: hand the time in instead (lesson 4.5.5).
            - Choosing numbers whose answers you haven't worked out by hand.
            """,
        UnderTheHood = """
            **Where Edit mode tests run.** Unity's manual says Edit mode tests run in the Editor's own update loop, the one that keeps its windows working, rather than in the game's frames. They can use the Editor's own code too, which is how Unity's tools for the Editor are tested.

            **Why the rules don't notice.** Emberfall.Rules has No Engine References, so its code is the same in a test, in the game and on your phone. A rule doesn't know whether a second of game time passed in a frame or in one line of a test: it just gets a number.

            **What Within does.** `Is.EqualTo(2f).Within(0.001)` passes when the difference between the value and 2 is 0.001 or less, either side. Choose the margin from what matters to the game: a thousandth of a second is far shorter than any frame.

            **Why so many.** Lesson 4.5.8's **test pyramid** has many small tests at the bottom, fewer that join pieces together above them, and very few at the top that play the whole game. In Unity, Edit mode tests are the bottom row: cheap enough to have hundreds.
            """,
        Examples =
        [
            new WorkedExample(
                "Seconds, handed in",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class FuseTests
                {
                    [Test]
                    public void A_fuse_burns_down_by_the_seconds_handed_in()
                    {
                        Fuse fuse = new Fuse(3f);

                        fuse.Burn(1f);

                        Assert.That(fuse.SecondsLeft, Is.EqualTo(2f));
                    }

                    [Test]
                    public void A_fuse_blows_when_its_time_is_up()
                    {
                        Fuse fuse = new Fuse(3f);

                        fuse.Burn(3f);

                        Assert.That(fuse.HasBlown, Is.True);
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Fuse
                    {
                        public Fuse(float seconds)
                        {
                            SecondsLeft = seconds;
                        }

                        public float SecondsLeft { get; private set; }

                        public bool HasBlown => SecondsLeft <= 0f;

                        public void Burn(float seconds)
                        {
                            SecondsLeft = Math.Max(0f, SecondsLeft - seconds);
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: FuseTests.A_fuse_burns_down_by_the_seconds_handed_in
                Passed: FuseTests.A_fuse_blows_when_its_time_is_up
                ```

                The trap room's fuse from unit 5.8, as a rule. It knows nothing of frames: Burn is told how many seconds went by. 3 minus 1 is exactly 2 in floats, so the first test can use Is.EqualTo on its own. Math.Max has a version for floats, and keeps the fuse from going below 0.

                **Try this:** burn the fuse for 10 seconds in the second test. It still blows, and SecondsLeft is 0, not -7.
                """),
            new WorkedExample(
                "Floats need a margin",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class FuseTests
                {
                    [Test]
                    public void Ten_tenths_of_a_second_burn_one_second()
                    {
                        Fuse fuse = new Fuse(3f);

                        for (int i = 0; i < 10; i++)
                        {
                            fuse.Burn(0.1f);
                        }

                        Assert.That(fuse.SecondsLeft, Is.EqualTo(2f).Within(0.001));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Fuse
                    {
                        public Fuse(float seconds)
                        {
                            SecondsLeft = seconds;
                        }

                        public float SecondsLeft { get; private set; }

                        public bool HasBlown => SecondsLeft <= 0f;

                        public void Burn(float seconds)
                        {
                            SecondsLeft = Math.Max(0f, SecondsLeft - seconds);
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: FuseTests.Ten_tenths_of_a_second_burn_one_second
                ```

                Ten burns of a tenth of a second, the way a game's frames hand time to a rule, a little at a time. A float can't hold 0.1 exactly, so each burn takes off a hair more or less than a tenth, and after ten of them the fuse has 2.000001 seconds left. Within(0.001) accepts anything from 1.999 to 2.001.

                **Try this:** take out `.Within(0.001)`. The test fails with `Expected: 2` and `But was:  2.000001`. The rule is fine; the test asked for more exactness than floats have.
                """),
            new WorkedExample(
                "Checking what a rule reports",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class BrazierTests
                {
                    private List<string> _reports = null!;
                    private Brazier _brazier = null!;

                    [SetUp]
                    public void LightTheBrazier()
                    {
                        _reports = new List<string>();
                        _brazier = new Brazier(4, line => _reports.Add(line));
                    }

                    [Test]
                    public void Burning_reports_the_hours_left()
                    {
                        _brazier.Burn(2);

                        Assert.That(_reports[0], Is.EqualTo("The brazier burns: 2 hours of fuel left."));
                    }

                    [Test]
                    public void A_whole_night_burns_it_out()
                    {
                        _brazier.Burn(2);
                        _brazier.Burn(2);

                        Assert.That(_reports[1], Is.EqualTo("The brazier goes out."));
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
                """
                The report:

                ```text
                Passed: BrazierTests.Burning_reports_the_hours_left
                Passed: BrazierTests.A_whole_night_burns_it_out
                ```

                Lesson 5.10.3's brazier reports through an Action, so in the game a script hands it `line => Debug.Log(line)`. Here the test hands it a fake (lesson 4.5.3) that adds each line to a list, and then reads the list. SetUp makes a new list and a new brazier for each test, so the second test's lines start at 0. A whole night of watch-fire is tested without a single frame.

                **Try this:** make the list in the field's initializer instead of in SetUp. The second test fails: its list still holds the first test's line, so the line at 1 is the wrong one.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class FuseTests
                {
                    [Test]
                    public void Four_half_seconds_blow_a_two_second_fuse()
                    {
                        Fuse fuse = new Fuse(2f);

                        for (int i = 0; i < 4; i++)
                        {
                            fuse.Burn(0.5f);
                        }

                        Assert.That(fuse.HasBlown, Is.True);
                    }
                }

                // Fuse as in the first example.
                """,
                "What does the report say?",
                ["Passed: the fuse has exactly 0 seconds left", "Failed: floats never come out exact", "Failed: Edit mode tests can't pass time", "It waits two seconds, then passes"],
                0,
                "A half is a fraction a float holds exactly, so four of them take 2 down to exactly 0, and HasBlown is true. Nothing waits: the test hands the time in."),
            new PredictQuestion(
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class FuseTests
                {
                    [Test]
                    public void Three_tenths_burn_from_a_one_second_fuse()
                    {
                        Fuse fuse = new Fuse(1f);

                        fuse.Burn(0.1f);
                        fuse.Burn(0.1f);
                        fuse.Burn(0.1f);

                        Assert.That(fuse.SecondsLeft, Is.EqualTo(0.7f));
                    }
                }

                // Fuse as in the first example.
                """,
                "What does the report say?",
                ["Failed, with Expected: 0.7 and But was: 0.6999999", "Passed", "Failed, with Expected: 0.6999999 and But was: 0.7", "Failed, because the fuse has blown"],
                0,
                "A float can't hold 0.1 exactly, so three of them don't add up to exactly 0.3. Within(0.001) would let it pass."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.11.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A cooldown, tested",
                Prompt = """
                    A cooldown stops an ability being used again too soon. The rule and its first test are written. Add two more Edit mode tests, each making its own `Cooldown(2.5f)`: `A_used_ability_must_wait`, which calls Use and asserts IsReady is false, and `Ready_again_once_its_time_has_passed`, which calls Use, then Tick(2.5f), and asserts IsReady is true:

                    ```text
                    Passed: CooldownTests.A_new_cooldown_is_ready
                    Passed: CooldownTests.A_used_ability_must_wait
                    Passed: CooldownTests.Ready_again_once_its_time_has_passed
                    ```
                    """,
                StarterCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class CooldownTests
                    {
                        [Test]
                        public void A_new_cooldown_is_ready()
                        {
                            Cooldown cooldown = new Cooldown(2.5f);

                            Assert.That(cooldown.IsReady, Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Cooldown
                        {
                            private readonly float _seconds;

                            public Cooldown(float seconds)
                            {
                                _seconds = seconds;
                            }

                            public float SecondsLeft { get; private set; }

                            public bool IsReady => SecondsLeft <= 0f;

                            public void Use()
                            {
                                SecondsLeft = _seconds;
                            }

                            public void Tick(float seconds)
                            {
                                SecondsLeft = Math.Max(0f, SecondsLeft - seconds);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: CooldownTests.A_new_cooldown_is_ready\nPassed: CooldownTests.A_used_ability_must_wait\nPassed: CooldownTests.Ready_again_once_its_time_has_passed",
                MustContain = ["public void A_used_ability_must_wait()", "public void Ready_again_once_its_time_has_passed()", "Tick(2.5f)", "Is.False"],
                Hint = "Arrange, act, assert: make the cooldown, call Use (and Tick, in the third test), then Assert.That on IsReady. Two and a half seconds pass in one call.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class CooldownTests
                    {
                        [Test]
                        public void A_new_cooldown_is_ready()
                        {
                            Cooldown cooldown = new Cooldown(2.5f);

                            Assert.That(cooldown.IsReady, Is.True);
                        }

                        [Test]
                        public void A_used_ability_must_wait()
                        {
                            Cooldown cooldown = new Cooldown(2.5f);

                            cooldown.Use();

                            Assert.That(cooldown.IsReady, Is.False);
                        }

                        [Test]
                        public void Ready_again_once_its_time_has_passed()
                        {
                            Cooldown cooldown = new Cooldown(2.5f);

                            cooldown.Use();
                            cooldown.Tick(2.5f);

                            Assert.That(cooldown.IsReady, Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Cooldown
                        {
                            private readonly float _seconds;

                            public Cooldown(float seconds)
                            {
                                _seconds = seconds;
                            }

                            public float SecondsLeft { get; private set; }

                            public bool IsReady => SecondsLeft <= 0f;

                            public void Use()
                            {
                                SecondsLeft = _seconds;
                            }

                            public void Tick(float seconds)
                            {
                                SecondsLeft = Math.Max(0f, SecondsLeft - seconds);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A five-second fuse",
                Prompt = """
                    Write the Fuse rule in namespace Emberfall.Rules: a constructor taking its seconds, `SecondsLeft` with a private set, `HasBlown`, true at 0, and `Burn(float seconds)`, never below 0. `FuseTests` has two Edit mode tests, each with a fuse of 5 seconds: `Burning_2_seconds_leaves_3` and `Burning_5_seconds_blows_it`:

                    ```text
                    Passed: FuseTests.Burning_2_seconds_leaves_3
                    Passed: FuseTests.Burning_5_seconds_blows_it
                    ```
                    """,
                ExpectedOutput = "Passed: FuseTests.Burning_2_seconds_leaves_3\nPassed: FuseTests.Burning_5_seconds_blows_it",
                MustContain = ["using NUnit.Framework;", "public void Burn(float seconds)", "Burn(2f)", "Is.EqualTo(3f)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Burn is `SecondsLeft = Math.Max(0f, SecondsLeft - seconds);`. 5 minus 2 is exactly 3 in floats, so Is.EqualTo(3f) needs no Within.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class FuseTests
                    {
                        [Test]
                        public void Burning_2_seconds_leaves_3()
                        {
                            Fuse fuse = new Fuse(5f);

                            fuse.Burn(2f);

                            Assert.That(fuse.SecondsLeft, Is.EqualTo(3f));
                        }

                        [Test]
                        public void Burning_5_seconds_blows_it()
                        {
                            Fuse fuse = new Fuse(5f);

                            fuse.Burn(5f);

                            Assert.That(fuse.HasBlown, Is.True);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Fuse
                        {
                            public Fuse(float seconds)
                            {
                                SecondsLeft = seconds;
                            }

                            public float SecondsLeft { get; private set; }

                            public bool HasBlown => SecondsLeft <= 0f;

                            public void Burn(float seconds)
                            {
                                SecondsLeft = Math.Max(0f, SecondsLeft - seconds);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Healing a little at a time",
                Prompt = """
                    In namespace Emberfall.Rules, `Regeneration` has a constructor taking the health now, the most there can be and the health healed each second, all floats; a `Health` property with a private set; and `Tick(float seconds)`, which adds the health for those seconds but never goes over the most. `RegenerationTests` has two tests, each starting at 20 of 30, healing 1.5 a second: `Ten_tenths_of_a_second_heal_one_and_a_half`, which ticks 0.1 ten times in a for loop and checks 21.5 with Within(0.001), and `Health_stops_at_the_most`, which ticks 100 seconds and checks exactly 30:

                    ```text
                    Passed: RegenerationTests.Ten_tenths_of_a_second_heal_one_and_a_half
                    Passed: RegenerationTests.Health_stops_at_the_most
                    ```
                    """,
                ExpectedOutput = "Passed: RegenerationTests.Ten_tenths_of_a_second_heal_one_and_a_half\nPassed: RegenerationTests.Health_stops_at_the_most",
                MustContain = ["using NUnit.Framework;", "Is.EqualTo(21.5f).Within(0.001)", "Tick(0.1f)", "Is.EqualTo(30f)"],
                Hint = "Tick is `Health = Math.Min(_max, Health + _perSecond * seconds);`. The second test can check exactly, because Math.Min gives back the most exactly as it was stored.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class RegenerationTests
                    {
                        [Test]
                        public void Ten_tenths_of_a_second_heal_one_and_a_half()
                        {
                            Regeneration regeneration = new Regeneration(20f, 30f, 1.5f);

                            for (int i = 0; i < 10; i++)
                            {
                                regeneration.Tick(0.1f);
                            }

                            Assert.That(regeneration.Health, Is.EqualTo(21.5f).Within(0.001));
                        }

                        [Test]
                        public void Health_stops_at_the_most()
                        {
                            Regeneration regeneration = new Regeneration(20f, 30f, 1.5f);

                            regeneration.Tick(100f);

                            Assert.That(regeneration.Health, Is.EqualTo(30f));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Regeneration
                        {
                            private readonly float _max;
                            private readonly float _perSecond;

                            public Regeneration(float health, float max, float perSecond)
                            {
                                Health = health;
                                _max = max;
                                _perSecond = perSecond;
                            }

                            public float Health { get; private set; }

                            public void Tick(float seconds)
                            {
                                Health = Math.Min(_max, Health + _perSecond * seconds);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.5.e4",
                Tier = ExerciseTier.Core,
                Title = "A day in a moment",
                Prompt = """
                    Emberfall's world has a clock. In namespace Emberfall.Rules, `WorldClock` has a constructor taking the hour it starts at, an `Hour` property with a private set, and `Pass(int hours)`, which moves the hour on and wraps round at midnight, so 22 plus 5 is 3. Test it with one method, `Hours_pass_and_wrap_at_midnight(int start, int hours, int expected)`, and three cases:

                    ```text
                    Passed: WorldClockTests.Hours_pass_and_wrap_at_midnight(8, 4, 12)
                    Passed: WorldClockTests.Hours_pass_and_wrap_at_midnight(22, 5, 3)
                    Passed: WorldClockTests.Hours_pass_and_wrap_at_midnight(0, 24, 0)
                    ```
                    """,
                ExpectedOutput = "Passed: WorldClockTests.Hours_pass_and_wrap_at_midnight(8, 4, 12)\nPassed: WorldClockTests.Hours_pass_and_wrap_at_midnight(22, 5, 3)\nPassed: WorldClockTests.Hours_pass_and_wrap_at_midnight(0, 24, 0)",
                MustContain = ["using NUnit.Framework;", "[TestCase(22, 5, 3)]", "% 24"],
                Hint = "The remainder after dividing by 24 (lesson 1.10.1) wraps the hour: `Hour = (Hour + hours) % 24;`. The test makes a clock at start, passes the hours, and checks Hour.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class WorldClockTests
                    {
                        [TestCase(8, 4, 12)]
                        [TestCase(22, 5, 3)]
                        [TestCase(0, 24, 0)]
                        public void Hours_pass_and_wrap_at_midnight(int start, int hours, int expected)
                        {
                            WorldClock clock = new WorldClock(start);

                            clock.Pass(hours);

                            Assert.That(clock.Hour, Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class WorldClock
                        {
                            public WorldClock(int hour)
                            {
                                Hour = hour;
                            }

                            public int Hour { get; private set; }

                            public void Pass(int hours)
                            {
                                Hour = (Hour + hours) % 24;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a candle",
                Prompt = """
                    Without looking back, write a rule and its Edit mode tests. In namespace Emberfall.Rules, `Candle` has a constructor taking its minutes of wax as a float, `MinutesLeft` with a private set, `IsLit`, true while there's wax left, and `Burn(float minutes)`, never below 0. `CandleTests` lights a candle of 10 minutes in a [SetUp] method called `LightACandle`, and has three tests: `Burning_uses_wax` (burn 4, 6 left), `A_burnt_out_candle_is_dark` (burn 10, not lit) and `Wax_never_drops_below_0` (burn 15, 0 left):

                    ```text
                    Passed: CandleTests.Burning_uses_wax
                    Passed: CandleTests.A_burnt_out_candle_is_dark
                    Passed: CandleTests.Wax_never_drops_below_0
                    ```
                    """,
                ExpectedOutput = "Passed: CandleTests.Burning_uses_wax\nPassed: CandleTests.A_burnt_out_candle_is_dark\nPassed: CandleTests.Wax_never_drops_below_0",
                MustContain = ["using NUnit.Framework;", "[SetUp]", "public void LightACandle()", "public void Burn(float minutes)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "IsLit is `MinutesLeft > 0f`. Each test starts from the candle SetUp made, burns it, and asserts once.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class CandleTests
                    {
                        private Candle _candle = null!;

                        [SetUp]
                        public void LightACandle()
                        {
                            _candle = new Candle(10f);
                        }

                        [Test]
                        public void Burning_uses_wax()
                        {
                            _candle.Burn(4f);

                            Assert.That(_candle.MinutesLeft, Is.EqualTo(6f));
                        }

                        [Test]
                        public void A_burnt_out_candle_is_dark()
                        {
                            _candle.Burn(10f);

                            Assert.That(_candle.IsLit, Is.False);
                        }

                        [Test]
                        public void Wax_never_drops_below_0()
                        {
                            _candle.Burn(15f);

                            Assert.That(_candle.MinutesLeft, Is.EqualTo(0f));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Candle
                        {
                            public Candle(float minutes)
                            {
                                MinutesLeft = minutes;
                            }

                            public float MinutesLeft { get; private set; }

                            public bool IsLit => MinutesLeft > 0f;

                            public void Burn(float minutes)
                            {
                                MinutesLeft = Math.Max(0f, MinutesLeft - minutes);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A night watch, heard by a fake",
                Prompt = """
                    Lesson 5.10.6's night watch is a rule that reports through an Action. In namespace Emberfall.Rules, `Watch` has a constructor taking its hours and an `Action<string>`; `PassHour()` reports `Hour 1 of 3: all quiet.` with the hour it has reached; and `IsOver` is true once every hour has passed. `WatchTests` makes a fresh list and a watch of 3 hours that adds each report to it, in a [SetUp] method called `PostTheWatch`. Two tests: `Each_hour_is_reported` (two hours pass, and the second line is `Hour 2 of 3: all quiet.`) and `The_watch_ends_after_its_hours` (three pass, and IsOver is true):

                    ```text
                    Passed: WatchTests.Each_hour_is_reported
                    Passed: WatchTests.The_watch_ends_after_its_hours
                    ```
                    """,
                ExpectedOutput = "Passed: WatchTests.Each_hour_is_reported\nPassed: WatchTests.The_watch_ends_after_its_hours",
                MustContain = ["[SetUp]", "public void PostTheWatch()", "line => _lines.Add(line)", "Is.EqualTo(\"Hour 2 of 3: all quiet.\")"],
                Hint = "The watch counts passed hours in a private field. PassHour adds one, then calls `_report($\"Hour {_passed} of {_hours}: all quiet.\");`. IsOver is `_passed == _hours`.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class WatchTests
                    {
                        private List<string> _lines = null!;
                        private Watch _watch = null!;

                        [SetUp]
                        public void PostTheWatch()
                        {
                            _lines = new List<string>();
                            _watch = new Watch(3, line => _lines.Add(line));
                        }

                        [Test]
                        public void Each_hour_is_reported()
                        {
                            _watch.PassHour();
                            _watch.PassHour();

                            Assert.That(_lines[1], Is.EqualTo("Hour 2 of 3: all quiet."));
                        }

                        [Test]
                        public void The_watch_ends_after_its_hours()
                        {
                            _watch.PassHour();
                            _watch.PassHour();
                            _watch.PassHour();

                            Assert.That(_watch.IsOver, Is.True);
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
            },
            new Exercise
            {
                Id = "5.11.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hungry by evening",
                Prompt = """
                    In namespace Emberfall.Rules, `Hunger` has a `Level` with a private set, starting at 0; `Pass(int hours)`, which adds 5 an hour but never goes over 100; and `Describe()`, which gives back `full` below 30, `hungry` below 70, and `starving` from 70. `HungerTests` makes a new Hunger in a [SetUp] method called `StartFed`, and one method, `Hunger_grows_with_the_hours(int hours, string expected)`, with three cases: a fresh start, a working day of 8 hours, and a whole day of 24:

                    ```text
                    Passed: HungerTests.Hunger_grows_with_the_hours(0, "full")
                    Passed: HungerTests.Hunger_grows_with_the_hours(8, "hungry")
                    Passed: HungerTests.Hunger_grows_with_the_hours(24, "starving")
                    ```
                    """,
                ExpectedOutput = "Passed: HungerTests.Hunger_grows_with_the_hours(0, \"full\")\nPassed: HungerTests.Hunger_grows_with_the_hours(8, \"hungry\")\nPassed: HungerTests.Hunger_grows_with_the_hours(24, \"starving\")",
                MustContain = ["[SetUp]", "public void StartFed()", "[TestCase(24, \"starving\")]", "Math.Min(100,"],
                Hint = "SetUp runs before each case, so every case starts at 0. Describe can be one line with two ?: (lesson 1.12.1): `Level < 30 ? \"full\" : Level < 70 ? \"hungry\" : \"starving\"`.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class HungerTests
                    {
                        private Hunger _hunger = null!;

                        [SetUp]
                        public void StartFed()
                        {
                            _hunger = new Hunger();
                        }

                        [TestCase(0, "full")]
                        [TestCase(8, "hungry")]
                        [TestCase(24, "starving")]
                        public void Hunger_grows_with_the_hours(int hours, string expected)
                        {
                            _hunger.Pass(hours);

                            Assert.That(_hunger.Describe(), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Hunger
                        {
                            public int Level { get; private set; }

                            public void Pass(int hours)
                            {
                                Level = Math.Min(100, Level + hours * 5);
                            }

                            public string Describe() => Level < 30 ? "full" : Level < 70 ? "hungry" : "starving";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The trap room, without a frame",
                Prompt = """
                    Unit 5.8's trap room, as a rule that's tested in Edit mode. In namespace Emberfall.Rules, `TrapRoom` has a constructor taking the fuse's seconds and an `Action<string>`, and an `IsShut` property with a private set.

                    - `Tick(float seconds)` burns the fuse, never below 0. The moment it reaches 0, the gate shuts and it reports `The fuse burns out. The gate slams shut.` Once the gate is shut, or the fuse stamped out, Tick does nothing.
                    - `StampOut()` stops the fuse for good and reports `Ayla stamps out the fuse.`, unless the gate is already shut or the fuse already stamped out.

                    `TrapRoomTests` makes a fresh list and a room with a 3 second fuse that reports into it, in a [SetUp] method called `EnterTheTrapRoom`. Three tests:

                    - `The_gate_shuts_when_the_fuse_burns_out`: tick 1.5 twice; the gate is shut.
                    - `A_stamped_fuse_never_shuts_the_gate`: tick 1, stamp it out, tick 10; the gate isn't shut, and the only line is the stamping one.
                    - `The_gate_slams_only_once`: tick 5 twice; there's exactly one line.

                    ```text
                    Passed: TrapRoomTests.The_gate_shuts_when_the_fuse_burns_out
                    Passed: TrapRoomTests.A_stamped_fuse_never_shuts_the_gate
                    Passed: TrapRoomTests.The_gate_slams_only_once
                    ```
                    """,
                ExpectedOutput = "Passed: TrapRoomTests.The_gate_shuts_when_the_fuse_burns_out\nPassed: TrapRoomTests.A_stamped_fuse_never_shuts_the_gate\nPassed: TrapRoomTests.The_gate_slams_only_once",
                MustContain = ["[SetUp]", "public void EnterTheTrapRoom()", "public void Tick(float seconds)", "public void StampOut()", "_reports.Count, Is.EqualTo(1)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Keep the fuse's seconds and whether it's been stamped out in private fields. Both methods start with `if (IsShut || _stamped) { return; }`, so nothing happens twice.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TrapRoomTests
                    {
                        private List<string> _reports = null!;
                        private TrapRoom _room = null!;

                        [SetUp]
                        public void EnterTheTrapRoom()
                        {
                            _reports = new List<string>();
                            _room = new TrapRoom(3f, line => _reports.Add(line));
                        }

                        [Test]
                        public void The_gate_shuts_when_the_fuse_burns_out()
                        {
                            _room.Tick(1.5f);
                            _room.Tick(1.5f);

                            Assert.That(_room.IsShut, Is.True);
                        }

                        [Test]
                        public void A_stamped_fuse_never_shuts_the_gate()
                        {
                            _room.Tick(1f);
                            _room.StampOut();
                            _room.Tick(10f);

                            Assert.That(_room.IsShut, Is.False);
                            Assert.That(_reports.Count, Is.EqualTo(1));
                            Assert.That(_reports[0], Is.EqualTo("Ayla stamps out the fuse."));
                        }

                        [Test]
                        public void The_gate_slams_only_once()
                        {
                            _room.Tick(5f);
                            _room.Tick(5f);

                            Assert.That(_reports.Count, Is.EqualTo(1));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TrapRoom
                        {
                            private readonly Action<string> _report;
                            private float _fuse;
                            private bool _stamped;

                            public TrapRoom(float fuseSeconds, Action<string> report)
                            {
                                _fuse = fuseSeconds;
                                _report = report;
                            }

                            public bool IsShut { get; private set; }

                            public void Tick(float seconds)
                            {
                                if (IsShut || _stamped)
                                {
                                    return;
                                }

                                _fuse = Math.Max(0f, _fuse - seconds);
                                if (_fuse == 0f)
                                {
                                    IsShut = true;
                                    _report("The fuse burns out. The gate slams shut.");
                                }
                            }

                            public void StampOut()
                            {
                                if (IsShut || _stamped)
                                {
                                    return;
                                }

                                _stamped = true;
                                _report("Ayla stamps out the fuse.");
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
                Id = "5.11.5.pc1",
                Title = "A wick, tested in Edit mode",
                Steps = """
                    1. Open Practice. It already has a Fuse script, from unit 5.8, so this lesson's rule gets a name of its own: Wick. In Assets/Scripts/Rules, make a MonoBehaviour Script called Wick, and replace everything in it with the first file below: a rule, not a script.
                    2. In Assets/Scripts/Tests, make a C# Test Script called WickTests with the second file.
                    3. Save both, switch to Unity, and in the Test Runner's EditMode tab, click Run All.

                    ```
                    using System;

                    namespace Emberfall.Rules
                    {
                        public class Wick
                        {
                            public Wick(float seconds)
                            {
                                SecondsLeft = seconds;
                            }

                            public float SecondsLeft { get; private set; }

                            public bool IsBurntOut => SecondsLeft <= 0f;

                            public void Burn(float seconds)
                            {
                                SecondsLeft = Math.Max(0f, SecondsLeft - seconds);
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class WickTests
                    {
                        private Wick _wick;

                        [SetUp]
                        public void LightAThreeSecondWick()
                        {
                            _wick = new Wick(3f);
                        }

                        [Test]
                        public void A_wick_burns_down_by_the_seconds_handed_in()
                        {
                            _wick.Burn(1f);

                            Assert.That(_wick.SecondsLeft, Is.EqualTo(2f));
                        }

                        [Test]
                        public void Ten_tenths_of_a_second_burn_one_second()
                        {
                            for (int i = 0; i < 10; i++)
                            {
                                _wick.Burn(0.1f);
                            }

                            Assert.That(_wick.SecondsLeft, Is.EqualTo(2f).Within(0.001));
                        }

                        [Test]
                        public void A_wick_burns_out_when_its_time_is_up()
                        {
                            _wick.Burn(3f);

                            Assert.That(_wick.IsBurntOut, Is.True);
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists WickTests beside DamageTests, FighterTests and SaveFileTests, and Run All gives every test a green tick at once: no Play mode, no waiting, though the wick burns for three seconds. The Console window has no red errors from Wick.cs, which compiles in Emberfall.Rules with No Engine References, because Math is .NET's.
                    """,
                Troubleshooting = """
                    - `The name 'Math' does not exist in the current context`, from Wick.cs: `using System;` is missing.
                    - WickTests can't find Wick: Wick.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules. If it finds unit 5.8's Fuse script instead, check you typed Wick everywhere.
                    - Ten_tenths_of_a_second_burn_one_second fails with `But was:  2.000001`: `.Within(0.001)` is missing.
                    """,
            },
            new PcTask
            {
                Id = "5.11.5.pc2",
                Title = "What makes a test an Edit mode test",
                Steps = """
                    1. Click Emberfall.Tests in Assets/Scripts/Tests. In the Inspector, under Platforms, tick Any Platform, and click Apply.
                    2. Look at the Test Runner's EditMode tab, then its PlayMode tab.
                    3. Untick Any Platform, make sure only Editor is ticked, and click Apply. Look at both tabs again.
                    """,
                Expected = """
                    With Any Platform ticked, Emberfall.Tests and all its tests leave the EditMode tab and show under PlayMode instead: a platform other than the Editor makes them Play mode tests. Put back to the Editor alone, they're back under EditMode, and the PlayMode tab is empty again.
                    """,
                Troubleshooting = """
                    - Nothing moves: Apply wasn't clicked, or Unity is still compiling. Click Apply and wait.
                    - After step 3, the tests are still under PlayMode: another platform is still ticked. Untick every platform but Editor, and click Apply.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.11.5.d1",
                Prompt = """
                    The fuse rule is right, but its test fails with `Expected: 0.7` and `But was:  0.6999999`. Fix the test, so the report says:

                    ```text
                    Passed: FuseTests.Three_tenths_burn_from_a_one_second_fuse
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class FuseTests
                    {
                        [Test]
                        public void Three_tenths_burn_from_a_one_second_fuse()
                        {
                            Fuse fuse = new Fuse(1f);

                            fuse.Burn(0.1f);
                            fuse.Burn(0.1f);
                            fuse.Burn(0.1f);

                            Assert.That(fuse.SecondsLeft, Is.EqualTo(0.7f));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Fuse
                        {
                            public Fuse(float seconds)
                            {
                                SecondsLeft = seconds;
                            }

                            public float SecondsLeft { get; private set; }

                            public bool HasBlown => SecondsLeft <= 0f;

                            public void Burn(float seconds)
                            {
                                SecondsLeft = Math.Max(0f, SecondsLeft - seconds);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: FuseTests.Three_tenths_burn_from_a_one_second_fuse",
                Hint = "0.6999999 is as close to 0.7 as the game could ever care about. How do you tell Is.EqualTo that a float may be a hair off?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class FuseTests
                    {
                        [Test]
                        public void Three_tenths_burn_from_a_one_second_fuse()
                        {
                            Fuse fuse = new Fuse(1f);

                            fuse.Burn(0.1f);
                            fuse.Burn(0.1f);
                            fuse.Burn(0.1f);

                            Assert.That(fuse.SecondsLeft, Is.EqualTo(0.7f).Within(0.001));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Fuse
                        {
                            public Fuse(float seconds)
                            {
                                SecondsLeft = seconds;
                            }

                            public float SecondsLeft { get; private set; }

                            public bool HasBlown => SecondsLeft <= 0f;

                            public void Burn(float seconds)
                            {
                                SecondsLeft = Math.Max(0f, SecondsLeft - seconds);
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.11.5.d2",
                Prompt = """
                    Each test passes on its own, but together the second fails: its line at 1 is `The brazier burns: 2 hours of fuel left.`. Fix the fixture so the report says:

                    ```text
                    Passed: BrazierTests.Burning_reports_the_hours_left
                    Passed: BrazierTests.A_whole_night_burns_it_out
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class BrazierTests
                    {
                        private readonly List<string> _reports = new List<string>();
                        private Brazier _brazier = null!;

                        [SetUp]
                        public void LightTheBrazier()
                        {
                            _brazier = new Brazier(4, line => _reports.Add(line));
                        }

                        [Test]
                        public void Burning_reports_the_hours_left()
                        {
                            _brazier.Burn(2);

                            Assert.That(_reports[0], Is.EqualTo("The brazier burns: 2 hours of fuel left."));
                        }

                        [Test]
                        public void A_whole_night_burns_it_out()
                        {
                            _brazier.Burn(2);
                            _brazier.Burn(2);

                            Assert.That(_reports[1], Is.EqualTo("The brazier goes out."));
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
                ExpectedOutput = "Passed: BrazierTests.Burning_reports_the_hours_left\nPassed: BrazierTests.A_whole_night_burns_it_out",
                Hint = "The brazier is new for each test, but is the list? The fixture is one object, and its field initializer ran once.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class BrazierTests
                    {
                        private List<string> _reports = null!;
                        private Brazier _brazier = null!;

                        [SetUp]
                        public void LightTheBrazier()
                        {
                            _reports = new List<string>();
                            _brazier = new Brazier(4, line => _reports.Add(line));
                        }

                        [Test]
                        public void Burning_reports_the_hours_left()
                        {
                            _brazier.Burn(2);

                            Assert.That(_reports[0], Is.EqualTo("The brazier burns: 2 hours of fuel left."));
                        }

                        [Test]
                        public void A_whole_night_burns_it_out()
                        {
                            _brazier.Burn(2);
                            _brazier.Burn(2);

                            Assert.That(_reports[1], Is.EqualTo("The brazier goes out."));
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
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is an Edit mode test?",
                null,
                ["A Unity test that runs in the Editor without playing the game, for code that doesn't need frames", "A test you edit while the game plays", "A test of the Unity Editor's menus", "A test that only runs in a built game"],
                0,
                "Its test assembly has the Editor as its only platform, and the Test Runner lists it under EditMode."),
            new QuizQuestion(
                "Which of these needs a Play mode test rather than an Edit mode test?",
                null,
                ["A script whose Update burns a torch down every frame", "Damage.Hit's sum", "A Fuse rule whose Burn takes the seconds", "SaveText writing a save as text"],
                0,
                "In Edit mode no frames pass, so Update never runs. The other three are rules: hand them their numbers, and they answer at once."),
            new QuizQuestion(
                "How does an Edit mode test check a fuse that burns for three seconds?",
                null,
                ["It calls Burn(3f): the rule takes the time as a number, so no waiting is needed", "It waits three seconds of real time", "It plays three seconds of frames", "It can't: time needs Play mode"],
                0,
                "Time handed in as a number is what makes time-based rules testable in an instant."),
            new QuizQuestion(
                "Ten burns of 0.1 leave a fuse with 2.000001 seconds, not 2. How should the test check it?",
                null,
                ["Is.EqualTo(2f).Within(0.001)", "Is.EqualTo(2f)", "Is.EqualTo(2.000001f)", "Is.GreaterThan(2f)"],
                0,
                "Floats can't hold most fractions exactly. Within says how close is close enough, and passes on either side."),
            new QuizQuestion(
                "In an Edit mode test, a test makes a game object and adds a script to it. What does Unity call?",
                null,
                ["Not its Start or its Update: by default, scripts only run in Play mode", "Start, then Update every frame", "Only Update", "Start, but not Update"],
                0,
                "Unity's manual says MonoBehaviours run only in Play mode, by default. Testing a script's messages is Play mode's job."),
        ],
        RecapCards =
        [
            new RecapCard("5.11.5.c1", "What is an Edit mode test?", "A Unity test that runs in the Editor without playing the game, for code that doesn't need frames, in a test assembly whose only platform is the Editor."),
            new RecapCard("5.11.5.c2", "What doesn't run in an Edit mode test?", "Anything that needs the game to play: no frames pass, so Update and coroutines don't run, and a script's Start isn't called."),
            new RecapCard("5.11.5.c3", "How do Edit mode tests check rules that change over time?", "The rules take the time as a number, so a test hands in seconds or hours at once, and nothing waits."),
            new RecapCard("5.11.5.c4", "How do you check a float in a test?", "With Within: Is.EqualTo(2f).Within(0.001) passes when the value is no further than 0.001 from 2."),
        ],
    };

    private static LessonContent PlayModeTestsUnityTest() => new()
    {
        LessonId = "5.11.6",
        Concept = """
            Scripts need the game to play: Start before the first frame, Update every frame, coroutines that wait, Destroy at the end of a frame. An Edit mode test can't see any of that. A **Play mode test** is a Unity test that plays the game, frame by frame, for code that needs Update, coroutines or scenes. It's written as a [UnityTest]: a test method that returns IEnumerator and yields as a coroutine does (unit 5.8), so frames go by while it runs.

            **The smallest program:**

            ```
            using System.Collections;
            using NUnit.Framework;
            using Sharpen.Engine;
            using Sharpen.Engine.TestTools;

            public class LanternTests
            {
                [UnityTest]
                public IEnumerator A_lantern_is_lit_once_it_starts()
                {
                    Lantern lantern = new GameObject("Lantern").AddComponent<Lantern>();

                    yield return null;

                    Assert.That(lantern.IsLit, Is.True);
                }
            }

            public class Lantern : MonoBehaviour
            {
                public bool IsLit { get; private set; }

                void Start()
                {
                    IsLit = true;
                }
            }
            ```

            ```text
            Passed: LanternTests.A_lantern_is_lit_once_it_starts
            ```

            **Piece by piece:**

            - `using Sharpen.Engine.TestTools;` brings in [UnityTest], as `using UnityEngine.TestTools;` does in Unity. `using System.Collections;` is for IEnumerator, as in unit 5.8.
            - `[UnityTest]` marks the test, and it returns IEnumerator rather than void.
            - The arrange makes what the test needs: a game object with the script, as the Editor would place it in a scene.
            - `yield return null;` lets a frame go by, so Start runs. `yield return new WaitForSeconds(2f);` would let two seconds of game time go by, with Update running every frame.
            - The assert comes after the frames it needs.
            - There's no Application.Run. Running the test plays the game: on your phone, Sharpen Engine plays a [UnityTest] from its first frame, ends the game when the test ends, and clears the scene for the next test. In Unity, the Test Runner enters Play mode for the Play mode tests, and leaves it when they're done.

            **Why you'd want it.** The rules have their Edit mode tests, but the scripts that run them need checking too. Does Start wire things up? Does Update really burn the torch down? Does the gate's coroutine shut it after two seconds?

            Think of a play's dress rehearsal: on the real stage, with the lights and the curtain. It's slower than reading the script round a table, but it's the only way to see whether the curtain falls on cue.

            **A test assembly for Play mode.** In Unity, Play mode tests need a test assembly whose platforms go beyond the Editor: make another Test Assembly Folder, tick Any Platform, and list the assemblies its tests use, Emberfall.Game for the scripts and Emberfall.Rules. The Test Runner lists its tests under PlayMode.

            **Leave a margin.** Frames are a different length on every computer (lesson 5.4.3), and Unity and Sharpen even start a test's first frame differently. So never test one exact frame. After one yield, Start has run; after 3 seconds, a 2 second fuse has blown. A check that hangs on one exact frame is a **flaky test**.

            **Tidy up in [TearDown].** Destroy what each test made with Object.Destroy, so the next test starts with an empty scene. Sharpen Engine clears its scene after each Play mode test anyway; in Unity, tidying is your job.

            **Destroyed objects and Is.Null.** A destroyed object is a **fake null** (lesson 5.4.9): == null says it's null, but C# still holds it. Is.Null asks C# itself, so it fails. Check `Assert.That(rat == null, Is.True);` instead.

            **The rules:**

            1. Mark the test [UnityTest], make it return IEnumerator, and add the TestTools using.
            2. Make what it needs, yield, then assert.
            3. Wait with room to spare: a yield for a frame, WaitForSeconds with a margin of seconds.
            4. In Unity, destroy what each test made, in [TearDown].
            5. Whatever doesn't need frames gets an Edit mode [Test] instead. Unity's manual recommends [Test] unless you need to skip a frame or wait.

            **Common mistakes:**

            - Asserting before the first yield. Start hasn't run yet, so a check that depends on it fails.
            - Waiting exactly as long as the timer. A frame early, and the test fails on some computers.
            - `Assert.That(rat, Is.Null)` on a destroyed rat. It fails: use `rat == null` with Is.True.
            - No `using System.Collections;`: **CS0246**, The type or namespace name 'IEnumerator' could not be found.
            - A [UnityTest] that checks Update, in the Edit mode test assembly. No frames run in Edit mode, so Update never does.
            - In Unity, a script that logs an error while a test runs. Unity's manual says any error or exception logged during a test fails it. Sharpen only shows the line, so read the Console window too.
            """,
        UnderTheHood = """
            **How a [UnityTest] runs.** The test runner starts the test method as a coroutine on a game object of its own, so each yield inside it works exactly as a coroutine's does: null waits a frame, WaitForSeconds waits game time, and the steps after it carry on in a later frame. When the method ends, so does the test.

            **The first frame.** On your phone, a test's first steps run in its first frame, and a script the test adds has its Start later in that same frame. In Unity, the script's Start comes a frame later. Either way, after one yield, Start has run, which is why tests are written to need nothing more than that.

            **Game time.** Sharpen starts game time at 0 for every Play mode test. In Unity it needn't, so never assert on Time.time itself: measure from when the test began, or just wait and look.

            **Few and slow.** Play mode tests wait for real frames, so they're the slow, top part of the test pyramid (lesson 4.5.8). Keep them few: one or two for each script, checking that it's wired up and paced right, while Edit mode tests check the rules' sums. Lesson 5.11.7 shows how to arrange code so that works.

            **In Edit mode.** A [UnityTest] can also go in an Edit mode test assembly, as Unity's sample test showed, but there no game is playing: `yield return null` waits for the Editor's next update, not a game frame. This course uses [UnityTest] for Play mode.
            """,
        Examples =
        [
            new WorkedExample(
                "Start has run after one frame",
                """
                using System.Collections;
                using NUnit.Framework;
                using Sharpen.Engine;
                using Sharpen.Engine.TestTools;

                public class LanternTests
                {
                    [UnityTest]
                    public IEnumerator A_lantern_is_lit_once_it_starts()
                    {
                        Lantern lantern = new GameObject("Lantern").AddComponent<Lantern>();

                        yield return null;

                        Assert.That(lantern.IsLit, Is.True);
                    }
                }

                public class Lantern : MonoBehaviour
                {
                    public bool IsLit { get; private set; }

                    void Start()
                    {
                        IsLit = true;
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: LanternTests.A_lantern_is_lit_once_it_starts
                ```

                The test plays a tiny game: one lantern, one frame. It makes the lantern, yields so a frame goes by and Start runs, then asserts. There's no Application.Run and no set-up lines: running the test plays it, and Sharpen clears the scene when it ends.

                **Try this:** move the assert above `yield return null;`. It fails with `Expected: True` and `But was:  False`: Start hasn't run yet.
                """),
            new WorkedExample(
                "Seconds of game time",
                """
                using System.Collections;
                using NUnit.Framework;
                using Sharpen.Engine;
                using Sharpen.Engine.TestTools;

                public class TorchTests
                {
                    [UnityTest]
                    public IEnumerator A_torch_burns_while_it_has_fuel()
                    {
                        Torch torch = new GameObject("Torch").AddComponent<Torch>();

                        yield return new WaitForSeconds(1f);

                        Assert.That(torch.IsLit, Is.True);
                        Assert.That(torch.Fuel, Is.LessThan(2f));
                    }

                    [UnityTest]
                    public IEnumerator A_torch_goes_out_when_its_fuel_is_gone()
                    {
                        Torch torch = new GameObject("Torch").AddComponent<Torch>();

                        yield return new WaitForSeconds(3f);

                        Assert.That(torch.IsLit, Is.False);
                    }
                }

                public class Torch : MonoBehaviour
                {
                    public float Fuel = 2f;

                    public bool IsLit => Fuel > 0f;

                    void Update()
                    {
                        Fuel = Mathf.Max(0f, Fuel - Time.deltaTime);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: TorchTests.A_torch_burns_while_it_has_fuel
                Passed: TorchTests.A_torch_goes_out_when_its_fuel_is_gone
                ```

                Update burns the torch by delta time (lesson 5.4.4), so the tests wait real game seconds while it does. After one second, some fuel has gone but the torch is still lit: the test checks only that the fuel is less than 2, not an exact amount, because how many frames make a second differs from computer to computer. After three seconds, a two second torch is out, with a whole second to spare.

                **Try this:** make the second test wait 2 seconds exactly. On your phone it may still pass, but it's a test that hangs on the last frame: exactly the kind that fails on someone else's computer.
                """),
            new WorkedExample(
                "Destroyed, tidied and checked the right way",
                """
                using System.Collections;
                using NUnit.Framework;
                using Sharpen.Engine;
                using Sharpen.Engine.TestTools;

                public class RatTests
                {
                    private Rat _rat = null!;

                    [SetUp]
                    public void MakeARat()
                    {
                        _rat = new GameObject("Cellar Rat").AddComponent<Rat>();
                    }

                    [TearDown]
                    public void ClearAway()
                    {
                        if (_rat != null)
                        {
                            Object.Destroy(_rat.gameObject);
                        }
                    }

                    [UnityTest]
                    public IEnumerator A_rat_at_0_health_is_gone_by_the_next_frame()
                    {
                        _rat.TakeHit(10);
                        Assert.That(_rat == null, Is.False);

                        yield return null;

                        Assert.That(_rat == null, Is.True);
                    }

                    [UnityTest]
                    public IEnumerator A_wounded_rat_stays()
                    {
                        _rat.TakeHit(4);

                        yield return null;

                        Assert.That(_rat.Health, Is.EqualTo(6));
                        Assert.That(_rat == null, Is.False);
                    }
                }

                public class Rat : MonoBehaviour
                {
                    public int Health = 10;

                    public void TakeHit(int damage)
                    {
                        Health -= damage;
                        if (Health <= 0)
                        {
                            Destroy(gameObject);
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: RatTests.A_rat_at_0_health_is_gone_by_the_next_frame
                Passed: RatTests.A_wounded_rat_stays
                ```

                SetUp makes each test a fresh rat, and TearDown destroys whatever's left of it: in Unity, that's what keeps one test's rat out of the next test's scene. The first test shows Destroy's timing (lesson 5.3.8): straight after TakeHit the rat is still there, and by the next frame it's gone, which `_rat == null` sees and Is.Null wouldn't. TearDown checks first, with Unity's own == null, so it never destroys a rat that's already gone.

                **Try this:** change the first test's last assert to `Assert.That(_rat, Is.Null);`. It fails: C# still holds the destroyed rat, so it isn't C#'s null.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using NUnit.Framework;
                using Sharpen.Engine;
                using Sharpen.Engine.TestTools;

                public class LanternTests
                {
                    [UnityTest]
                    public IEnumerator A_lantern_is_lit_once_it_starts()
                    {
                        Lantern lantern = new GameObject("Lantern").AddComponent<Lantern>();

                        Assert.That(lantern.IsLit, Is.True);

                        yield return null;
                    }
                }

                // Lantern as in the first example: Start sets IsLit to true.
                """,
                "What does the report say?",
                ["Failed, with Expected: True and But was: False", "Passed", "Failed, because a [UnityTest] must end with an assert", "Nothing: the test never starts"],
                0,
                "The assert runs in the test's first steps, before a frame has gone by, so the lantern's Start hasn't run and IsLit is still false."),
            new PredictQuestion(
                """
                using System.Collections;
                using NUnit.Framework;
                using Sharpen.Engine;
                using Sharpen.Engine.TestTools;

                public class TorchTests
                {
                    [UnityTest]
                    public IEnumerator Half_a_second_in()
                    {
                        Torch torch = new GameObject("Torch").AddComponent<Torch>();

                        yield return new WaitForSeconds(0.5f);

                        Assert.That(torch.IsLit, Is.True);
                    }
                }

                // Torch as in the second example: 2 seconds of fuel, burnt in Update.
                """,
                "What does the report say?",
                ["Passed: half a second burns a quarter of the fuel", "Failed: the torch is out", "Failed: WaitForSeconds doesn't work in tests", "Passed, but only on your phone"],
                0,
                "WaitForSeconds works in a [UnityTest] just as in a coroutine. Half a second of Update leaves about 1.5 seconds of fuel, so the torch is lit, on any computer."),
            new PredictQuestion(
                """
                using System.Collections;
                using NUnit.Framework;
                using Sharpen.Engine;
                using Sharpen.Engine.TestTools;

                public class RatTests
                {
                    [UnityTest]
                    public IEnumerator Right_after_the_blow()
                    {
                        Rat rat = new GameObject("Cellar Rat").AddComponent<Rat>();

                        rat.TakeHit(10);

                        Assert.That(rat == null, Is.True);
                        yield return null;
                    }
                }

                // Rat as in the third example: TakeHit destroys it at 0 health.
                """,
                "What does the report say?",
                ["Failed: Destroy waits for the end of the frame, so the rat is still there", "Passed: the rat is destroyed at once", "Failed: == null never sees destroyed objects", "Passed, because Is.True accepts anything"],
                0,
                "Destroy removes an object at the end of the frame (lesson 5.3.8). Until then, == null is false. After a yield, it's true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.11.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A bell that rings when it starts",
                Prompt = """
                    Write a script and a Play mode test from an empty file. A `Bell` script has a `HasRung` property with a private set, which its Start sets to true. `BellTests` has one [UnityTest], `A_bell_rings_once_it_starts`: it makes a game object called Bell with the script, lets a frame go by, and asserts that HasRung is true. Remember the four usings:

                    ```text
                    Passed: BellTests.A_bell_rings_once_it_starts
                    ```
                    """,
                ExpectedOutput = "Passed: BellTests.A_bell_rings_once_it_starts",
                MustContain = ["using Sharpen.Engine.TestTools;", "[UnityTest]", "public IEnumerator A_bell_rings_once_it_starts()", "yield return null;", "Is.True"],
                Hint = "The usings are System.Collections, NUnit.Framework, Sharpen.Engine and Sharpen.Engine.TestTools. Make, yield, then assert.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class BellTests
                    {
                        [UnityTest]
                        public IEnumerator A_bell_rings_once_it_starts()
                        {
                            Bell bell = new GameObject("Bell").AddComponent<Bell>();

                            yield return null;

                            Assert.That(bell.HasRung, Is.True);
                        }
                    }

                    public class Bell : MonoBehaviour
                    {
                        public bool HasRung { get; private set; }

                        void Start()
                        {
                            HasRung = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A candle that burns out",
                Prompt = """
                    The candle burns 3 seconds of wax in Update, and its first test is written. Add a second [UnityTest], `A_candle_goes_out_when_its_wax_is_gone`, that waits 4 seconds of game time, a second more than the wax lasts, and asserts IsLit is false:

                    ```text
                    Passed: CandleTests.A_candle_burns_while_it_has_wax
                    Passed: CandleTests.A_candle_goes_out_when_its_wax_is_gone
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class CandleTests
                    {
                        [UnityTest]
                        public IEnumerator A_candle_burns_while_it_has_wax()
                        {
                            Candle candle = new GameObject("Candle").AddComponent<Candle>();

                            yield return new WaitForSeconds(1f);

                            Assert.That(candle.IsLit, Is.True);
                        }

                        // Add A_candle_goes_out_when_its_wax_is_gone here.
                    }

                    public class Candle : MonoBehaviour
                    {
                        public float Wax = 3f;

                        public bool IsLit => Wax > 0f;

                        void Update()
                        {
                            Wax = Mathf.Max(0f, Wax - Time.deltaTime);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: CandleTests.A_candle_burns_while_it_has_wax\nPassed: CandleTests.A_candle_goes_out_when_its_wax_is_gone",
                MustContain = ["public IEnumerator A_candle_goes_out_when_its_wax_is_gone()", "new WaitForSeconds(4f)", "Is.False"],
                Hint = "Copy the first test's shape: make a candle, `yield return new WaitForSeconds(4f);`, then assert on IsLit.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class CandleTests
                    {
                        [UnityTest]
                        public IEnumerator A_candle_burns_while_it_has_wax()
                        {
                            Candle candle = new GameObject("Candle").AddComponent<Candle>();

                            yield return new WaitForSeconds(1f);

                            Assert.That(candle.IsLit, Is.True);
                        }

                        [UnityTest]
                        public IEnumerator A_candle_goes_out_when_its_wax_is_gone()
                        {
                            Candle candle = new GameObject("Candle").AddComponent<Candle>();

                            yield return new WaitForSeconds(4f);

                            Assert.That(candle.IsLit, Is.False);
                        }
                    }

                    public class Candle : MonoBehaviour
                    {
                        public float Wax = 3f;

                        public bool IsLit => Wax > 0f;

                        void Update()
                        {
                            Wax = Mathf.Max(0f, Wax - Time.deltaTime);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A drawbridge on a timer",
                Prompt = """
                    A `Drawbridge` script has an `IsLowered` property with a private set, and an `IEnumerator Start()` that waits 2 seconds, then lowers it. Write it and two Play mode tests, each with a drawbridge of its own: `Still_raised_after_1_second` and `Lowered_after_3_seconds`:

                    ```text
                    Passed: DrawbridgeTests.Still_raised_after_1_second
                    Passed: DrawbridgeTests.Lowered_after_3_seconds
                    ```
                    """,
                ExpectedOutput = "Passed: DrawbridgeTests.Still_raised_after_1_second\nPassed: DrawbridgeTests.Lowered_after_3_seconds",
                MustContain = ["[UnityTest]", "IEnumerator Start()", "new WaitForSeconds(2f)", "new WaitForSeconds(3f)"],
                Hint = "Start is a coroutine (lesson 5.8.2): `yield return new WaitForSeconds(2f);`, then `IsLowered = true;`. Each test waits a second either side of those 2.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class DrawbridgeTests
                    {
                        [UnityTest]
                        public IEnumerator Still_raised_after_1_second()
                        {
                            Drawbridge bridge = new GameObject("Drawbridge").AddComponent<Drawbridge>();

                            yield return new WaitForSeconds(1f);

                            Assert.That(bridge.IsLowered, Is.False);
                        }

                        [UnityTest]
                        public IEnumerator Lowered_after_3_seconds()
                        {
                            Drawbridge bridge = new GameObject("Drawbridge").AddComponent<Drawbridge>();

                            yield return new WaitForSeconds(3f);

                            Assert.That(bridge.IsLowered, Is.True);
                        }
                    }

                    public class Drawbridge : MonoBehaviour
                    {
                        public bool IsLowered { get; private set; }

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(2f);
                            IsLowered = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Gone by the next frame",
                Prompt = """
                    A `Barrel` script has a `Smash()` method that destroys its game object. Write it and one Play mode test, `A_smashed_barrel_is_gone_by_the_next_frame`: make a barrel, smash it, let a frame go by, then check it's gone. A destroyed barrel is a fake null, so check with `== null` and Is.True, not Is.Null:

                    ```text
                    Passed: BarrelTests.A_smashed_barrel_is_gone_by_the_next_frame
                    ```
                    """,
                ExpectedOutput = "Passed: BarrelTests.A_smashed_barrel_is_gone_by_the_next_frame",
                MustContain = ["[UnityTest]", "Destroy(gameObject);", "barrel == null", "Is.True"],
                MustNotContain = ["Is.Null"],
                Hint = "Smash is one line, `Destroy(gameObject);`. The object goes at the end of the frame, so the yield has to come between Smash and the assert.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class BarrelTests
                    {
                        [UnityTest]
                        public IEnumerator A_smashed_barrel_is_gone_by_the_next_frame()
                        {
                            Barrel barrel = new GameObject("Barrel").AddComponent<Barrel>();

                            barrel.Smash();
                            yield return null;

                            Assert.That(barrel == null, Is.True);
                        }
                    }

                    public class Barrel : MonoBehaviour
                    {
                        public void Smash()
                        {
                            Destroy(gameObject);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: healing over time",
                Prompt = """
                    Without looking back, write a script and two Play mode tests. A `Regeneration` script has three public float fields, `Health` (10), `MaxHealth` (20) and `PerSecond` (2), and an Update that adds `PerSecond * Time.deltaTime` to Health but never goes over MaxHealth. `RegenerationTests` has `Health_climbs_as_time_passes`, which waits 2 seconds and checks Health is greater than 10, and `Health_stops_at_the_most`, which waits 6 seconds and checks it's exactly 20:

                    ```text
                    Passed: RegenerationTests.Health_climbs_as_time_passes
                    Passed: RegenerationTests.Health_stops_at_the_most
                    ```
                    """,
                ExpectedOutput = "Passed: RegenerationTests.Health_climbs_as_time_passes\nPassed: RegenerationTests.Health_stops_at_the_most",
                MustContain = ["[UnityTest]", "Time.deltaTime", "Is.GreaterThan(10f)", "Is.EqualTo(20f)"],
                Hint = "Update is `Health = Mathf.Min(MaxHealth, Health + PerSecond * Time.deltaTime);`. After 6 seconds it has been at the most for a while, and Mathf.Min gives back MaxHealth exactly.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class RegenerationTests
                    {
                        [UnityTest]
                        public IEnumerator Health_climbs_as_time_passes()
                        {
                            Regeneration regeneration = new GameObject("Ayla").AddComponent<Regeneration>();

                            yield return new WaitForSeconds(2f);

                            Assert.That(regeneration.Health, Is.GreaterThan(10f));
                        }

                        [UnityTest]
                        public IEnumerator Health_stops_at_the_most()
                        {
                            Regeneration regeneration = new GameObject("Ayla").AddComponent<Regeneration>();

                            yield return new WaitForSeconds(6f);

                            Assert.That(regeneration.Health, Is.EqualTo(20f));
                        }
                    }

                    public class Regeneration : MonoBehaviour
                    {
                        public float Health = 10f;
                        public float MaxHealth = 20f;
                        public float PerSecond = 2f;

                        void Update()
                        {
                            Health = Mathf.Min(MaxHealth, Health + PerSecond * Time.deltaTime);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Tidy up after each test",
                Prompt = """
                    These tests pass, but in Unity each leaves its torch burning in the scene for the next test to find. Add a [TearDown] method, `PutOutTheTorch`, that destroys the torch's game object with Object.Destroy, if `_torch != null`, so it never destroys one that's already gone. The report doesn't change:

                    ```text
                    Passed: TorchTests.A_torch_burns_while_it_has_fuel
                    Passed: TorchTests.A_torch_goes_out_when_its_fuel_is_gone
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class TorchTests
                    {
                        private Torch _torch = null!;

                        [SetUp]
                        public void LightATorch()
                        {
                            _torch = new GameObject("Torch").AddComponent<Torch>();
                        }

                        // Add PutOutTheTorch here.

                        [UnityTest]
                        public IEnumerator A_torch_burns_while_it_has_fuel()
                        {
                            yield return new WaitForSeconds(1f);

                            Assert.That(_torch.IsLit, Is.True);
                        }

                        [UnityTest]
                        public IEnumerator A_torch_goes_out_when_its_fuel_is_gone()
                        {
                            yield return new WaitForSeconds(3f);

                            Assert.That(_torch.IsLit, Is.False);
                        }
                    }

                    public class Torch : MonoBehaviour
                    {
                        public float Fuel = 2f;

                        public bool IsLit => Fuel > 0f;

                        void Update()
                        {
                            Fuel = Mathf.Max(0f, Fuel - Time.deltaTime);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: TorchTests.A_torch_burns_while_it_has_fuel\nPassed: TorchTests.A_torch_goes_out_when_its_fuel_is_gone",
                MustContain = ["[TearDown]", "public void PutOutTheTorch()", "_torch != null", "Object.Destroy(_torch.gameObject);"],
                Hint = "Destroy the game object, not the script: `Object.Destroy(_torch.gameObject);`, inside `if (_torch != null) { ... }`.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class TorchTests
                    {
                        private Torch _torch = null!;

                        [SetUp]
                        public void LightATorch()
                        {
                            _torch = new GameObject("Torch").AddComponent<Torch>();
                        }

                        [TearDown]
                        public void PutOutTheTorch()
                        {
                            if (_torch != null)
                            {
                                Object.Destroy(_torch.gameObject);
                            }
                        }

                        [UnityTest]
                        public IEnumerator A_torch_burns_while_it_has_fuel()
                        {
                            yield return new WaitForSeconds(1f);

                            Assert.That(_torch.IsLit, Is.True);
                        }

                        [UnityTest]
                        public IEnumerator A_torch_goes_out_when_its_fuel_is_gone()
                        {
                            yield return new WaitForSeconds(3f);

                            Assert.That(_torch.IsLit, Is.False);
                        }
                    }

                    public class Torch : MonoBehaviour
                    {
                        public float Fuel = 2f;

                        public bool IsLit => Fuel > 0f;

                        void Update()
                        {
                            Fuel = Mathf.Max(0f, Fuel - Time.deltaTime);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A tripwire and a bell",
                Prompt = """
                    Two scripts that talk through an event (unit 3.7). A `Tripwire` has `public event Action? Tripped;` and a `Trip()` method that raises it. An `AlarmBell` has a link, `public Tripwire? Wire;`, an `IsRinging` property with a private set, and a Start that subscribes a private `Ring` method to the wire's Tripped, which sets IsRinging; its OnDestroy unsubscribes. The test, `A_tripped_wire_rings_the_bell`, makes both, links them, lets a frame go by so the bell's Start can subscribe, trips the wire, and checks the bell rings:

                    ```text
                    Passed: AlarmTests.A_tripped_wire_rings_the_bell
                    ```
                    """,
                ExpectedOutput = "Passed: AlarmTests.A_tripped_wire_rings_the_bell",
                MustContain = ["[UnityTest]", "public event Action? Tripped;", "Wire.Tripped += Ring;", "Wire.Tripped -= Ring;", "wire.Trip();"],
                Hint = "In the test, `bell.Wire = wire;` comes before the yield, and `wire.Trip();` after it. Trip the wire before the yield, and nobody's listening yet.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class AlarmTests
                    {
                        [UnityTest]
                        public IEnumerator A_tripped_wire_rings_the_bell()
                        {
                            Tripwire wire = new GameObject("Tripwire").AddComponent<Tripwire>();
                            AlarmBell bell = new GameObject("Alarm Bell").AddComponent<AlarmBell>();
                            bell.Wire = wire;

                            yield return null;
                            wire.Trip();

                            Assert.That(bell.IsRinging, Is.True);
                        }
                    }

                    public class Tripwire : MonoBehaviour
                    {
                        public event Action? Tripped;

                        public void Trip()
                        {
                            Tripped?.Invoke();
                        }
                    }

                    public class AlarmBell : MonoBehaviour
                    {
                        public Tripwire? Wire;

                        public bool IsRinging { get; private set; }

                        void Start()
                        {
                            if (Wire != null)
                            {
                                Wire.Tripped += Ring;
                            }
                        }

                        void OnDestroy()
                        {
                            if (Wire != null)
                            {
                                Wire.Tripped -= Ring;
                            }
                        }

                        private void Ring()
                        {
                            IsRinging = true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The trap room, played",
                Prompt = """
                    Unit 5.8's trap room, tested in Play mode. A `Portcullis` script has `IsShut`, with a private set, and a public `Shut()` method. A `FuseLine` script has a link, `public Portcullis? Gate;`, a public float `Seconds` of 2, a private bool for whether it's been stamped out, a public `StampOut()` that sets it, and an `IEnumerator Start()` that waits its seconds, then shuts the gate unless the fuse was stamped out.

                    `TrapRoomTests` makes a portcullis and a fuse linked to it in a [SetUp] method called `LightTheFuse`, and destroys both game objects, if they're still there, in a [TearDown] method called `ClearTheRoom`. Three tests: `The_gate_is_open_while_the_fuse_burns` (after 1 second), `The_gate_shuts_when_the_fuse_burns_out` (after 3 seconds) and `A_stamped_fuse_leaves_the_gate_open` (stamp it out at once, then 3 seconds later the gate is still open):

                    ```text
                    Passed: TrapRoomTests.The_gate_is_open_while_the_fuse_burns
                    Passed: TrapRoomTests.The_gate_shuts_when_the_fuse_burns_out
                    Passed: TrapRoomTests.A_stamped_fuse_leaves_the_gate_open
                    ```
                    """,
                ExpectedOutput = "Passed: TrapRoomTests.The_gate_is_open_while_the_fuse_burns\nPassed: TrapRoomTests.The_gate_shuts_when_the_fuse_burns_out\nPassed: TrapRoomTests.A_stamped_fuse_leaves_the_gate_open",
                MustContain = ["[SetUp]", "public void LightTheFuse()", "[TearDown]", "public void ClearTheRoom()", "[UnityTest]", "_fuse.StampOut();"],
                Hint = "The fields are `private Portcullis _gate = null!;` and `private FuseLine _fuse = null!;`. In FuseLine's Start, after the wait: `if (!_stamped && Gate != null) { Gate.Shut(); }`.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class TrapRoomTests
                    {
                        private Portcullis _gate = null!;
                        private FuseLine _fuse = null!;

                        [SetUp]
                        public void LightTheFuse()
                        {
                            _gate = new GameObject("Portcullis").AddComponent<Portcullis>();
                            _fuse = new GameObject("Fuse").AddComponent<FuseLine>();
                            _fuse.Gate = _gate;
                        }

                        [TearDown]
                        public void ClearTheRoom()
                        {
                            if (_gate != null)
                            {
                                Object.Destroy(_gate.gameObject);
                            }

                            if (_fuse != null)
                            {
                                Object.Destroy(_fuse.gameObject);
                            }
                        }

                        [UnityTest]
                        public IEnumerator The_gate_is_open_while_the_fuse_burns()
                        {
                            yield return new WaitForSeconds(1f);

                            Assert.That(_gate.IsShut, Is.False);
                        }

                        [UnityTest]
                        public IEnumerator The_gate_shuts_when_the_fuse_burns_out()
                        {
                            yield return new WaitForSeconds(3f);

                            Assert.That(_gate.IsShut, Is.True);
                        }

                        [UnityTest]
                        public IEnumerator A_stamped_fuse_leaves_the_gate_open()
                        {
                            _fuse.StampOut();

                            yield return new WaitForSeconds(3f);

                            Assert.That(_gate.IsShut, Is.False);
                        }
                    }

                    public class Portcullis : MonoBehaviour
                    {
                        public bool IsShut { get; private set; }

                        public void Shut()
                        {
                            IsShut = true;
                        }
                    }

                    public class FuseLine : MonoBehaviour
                    {
                        public Portcullis? Gate;
                        public float Seconds = 2f;

                        private bool _stamped;

                        public void StampOut()
                        {
                            _stamped = true;
                        }

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(Seconds);

                            if (!_stamped && Gate != null)
                            {
                                Gate.Shut();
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
                Id = "5.11.6.pc1",
                Title = "A test assembly for Play mode",
                Steps = """
                    1. Open Practice. In the Project window, click Assets/Scripts.
                    2. Choose Assets > Create > Testing > Test Assembly Folder. Unity makes a second folder, called Tests 1. Click it, press F2, and rename it PlayTests.
                    3. Open PlayTests and click the assembly definition inside it. Set its Name to Emberfall.PlayTests and click Apply. Press F2 and rename the asset Emberfall.PlayTests too.
                    4. Under Platforms, tick Any Platform, and click Apply.
                    5. Under Assembly Definition References, click + twice, pick Emberfall.Game for one new slot and Emberfall.Rules for the other, and click Apply. Read the Console window.
                    """,
                Expected = """
                    Assets/Scripts holds Game, PlayTests, Rules and Tests. Emberfall.PlayTests' Inspector shows Any Platform ticked, and Assembly Definition References listing UnityEngine.TestRunner, UnityEditor.TestRunner, Emberfall.Game and Emberfall.Rules. The Console window has no red errors. It holds no tests yet: the next task adds some.
                    """,
                Troubleshooting = """
                    - The new folder appeared inside Tests: Tests was selected. Delete it, click Scripts itself, and try again.
                    - The Name still says Tests 1: renaming the file doesn't change it. Type the Name in the Inspector, and click Apply.
                    - There's no Emberfall.Game to pick: Practice's Assets/Scripts/Game needs the assembly definition from lesson 5.10.2.
                    """,
            },
            new PcTask
            {
                Id = "5.11.6.pc2",
                Title = "A firebrand, played by its tests",
                Steps = """
                    1. In Assets/Scripts/Game, make a MonoBehaviour Script called Firebrand, and give it the first file below: a torch that burns its fuel in Update.
                    2. In Assets/Scripts/PlayTests, make a C# Test Script called FirebrandTests, and give it the second file. It has no `using System;`, so Object means UnityEngine's.
                    3. Save both and switch to Unity. In the Test Runner, click PlayMode, then Run All. Watch the Play button at the top of the Editor while the tests run.

                    ```
                    using UnityEngine;

                    public class Firebrand : MonoBehaviour
                    {
                        [SerializeField] private float _fuel = 2f;

                        public float Fuel => _fuel;

                        public bool IsLit => _fuel > 0f;

                        void Update()
                        {
                            _fuel = Mathf.Max(0f, _fuel - Time.deltaTime);
                        }
                    }
                    ```

                    ```
                    using System.Collections;
                    using NUnit.Framework;
                    using UnityEngine;
                    using UnityEngine.TestTools;

                    public class FirebrandTests
                    {
                        private Firebrand _firebrand;

                        [SetUp]
                        public void LightAFirebrand()
                        {
                            _firebrand = new GameObject("Firebrand").AddComponent<Firebrand>();
                        }

                        [TearDown]
                        public void PutItOut()
                        {
                            if (_firebrand != null)
                            {
                                Object.Destroy(_firebrand.gameObject);
                            }
                        }

                        [UnityTest]
                        public IEnumerator A_firebrand_burns_while_it_has_fuel()
                        {
                            yield return new WaitForSeconds(1f);

                            Assert.That(_firebrand.IsLit, Is.True);
                            Assert.That(_firebrand.Fuel, Is.LessThan(2f));
                        }

                        [UnityTest]
                        public IEnumerator A_firebrand_goes_out_when_its_fuel_is_gone()
                        {
                            yield return new WaitForSeconds(3f);

                            Assert.That(_firebrand.IsLit, Is.False);
                        }
                    }
                    ```
                    """,
                Expected = """
                    The PlayMode tab lists Emberfall.PlayTests, with FirebrandTests and its two tests. Run All puts the Editor into Play mode, and the Play button lights up for a few seconds while the tests wait their one and three seconds. Then Unity leaves Play mode, and both tests have green ticks. The EditMode tab still lists all the Edit mode tests, untouched.
                    """,
                Troubleshooting = """
                    - FirebrandTests can't find Firebrand: Firebrand.cs isn't in Assets/Scripts/Game, or Emberfall.PlayTests doesn't list Emberfall.Game.
                    - The tests show under EditMode: Any Platform isn't ticked on Emberfall.PlayTests. Tick it, and click Apply.
                    - `'Object' is an ambiguous reference`: a `using System;` line crept into FirebrandTests. Take it out.
                    - Unity asks whether to save the open scene first: save it, so nothing is lost while the tests play.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.11.6.d1",
                Prompt = """
                    The lantern's Start lights it, but the test fails with `Expected: True` and `But was:  False`. Fix the test so the report says:

                    ```text
                    Passed: LanternTests.A_lantern_is_lit_once_it_starts
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class LanternTests
                    {
                        [UnityTest]
                        public IEnumerator A_lantern_is_lit_once_it_starts()
                        {
                            Lantern lantern = new GameObject("Lantern").AddComponent<Lantern>();

                            Assert.That(lantern.IsLit, Is.True);

                            yield return null;
                        }
                    }

                    public class Lantern : MonoBehaviour
                    {
                        public bool IsLit { get; private set; }

                        void Start()
                        {
                            IsLit = true;
                        }
                    }
                    """,
                ExpectedOutput = "Passed: LanternTests.A_lantern_is_lit_once_it_starts",
                Hint = "When does a script's Start run: the moment it's added, or once a frame has begun? Where should the yield go?",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class LanternTests
                    {
                        [UnityTest]
                        public IEnumerator A_lantern_is_lit_once_it_starts()
                        {
                            Lantern lantern = new GameObject("Lantern").AddComponent<Lantern>();

                            yield return null;

                            Assert.That(lantern.IsLit, Is.True);
                        }
                    }

                    public class Lantern : MonoBehaviour
                    {
                        public bool IsLit { get; private set; }

                        void Start()
                        {
                            IsLit = true;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.11.6.d2",
                Prompt = """
                    The barrel is destroyed, but the test fails with `Expected: null`. Fix the check so the report says:

                    ```text
                    Passed: BarrelTests.A_smashed_barrel_is_gone_by_the_next_frame
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class BarrelTests
                    {
                        [UnityTest]
                        public IEnumerator A_smashed_barrel_is_gone_by_the_next_frame()
                        {
                            Barrel barrel = new GameObject("Barrel").AddComponent<Barrel>();

                            barrel.Smash();
                            yield return null;

                            Assert.That(barrel, Is.Null);
                        }
                    }

                    public class Barrel : MonoBehaviour
                    {
                        public void Smash()
                        {
                            Destroy(gameObject);
                        }
                    }
                    """,
                ExpectedOutput = "Passed: BarrelTests.A_smashed_barrel_is_gone_by_the_next_frame",
                Hint = "A destroyed Unity object is a fake null (lesson 5.4.9): C# still holds it. Which check asks Unity rather than C#?",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class BarrelTests
                    {
                        [UnityTest]
                        public IEnumerator A_smashed_barrel_is_gone_by_the_next_frame()
                        {
                            Barrel barrel = new GameObject("Barrel").AddComponent<Barrel>();

                            barrel.Smash();
                            yield return null;

                            Assert.That(barrel == null, Is.True);
                        }
                    }

                    public class Barrel : MonoBehaviour
                    {
                        public void Smash()
                        {
                            Destroy(gameObject);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.11.6.d3",
                Prompt = """
                    The drawbridge lowers 2 seconds after it starts, but its test fails with `Expected: True` and `But was:  False`. The script is right. Fix the test, leaving a margin, so the report says:

                    ```text
                    Passed: DrawbridgeTests.Lowered_once_its_time_has_passed
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class DrawbridgeTests
                    {
                        [UnityTest]
                        public IEnumerator Lowered_once_its_time_has_passed()
                        {
                            Drawbridge bridge = new GameObject("Drawbridge").AddComponent<Drawbridge>();

                            yield return new WaitForSeconds(1f);

                            Assert.That(bridge.IsLowered, Is.True);
                        }
                    }

                    public class Drawbridge : MonoBehaviour
                    {
                        public bool IsLowered { get; private set; }

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(2f);
                            IsLowered = true;
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DrawbridgeTests.Lowered_once_its_time_has_passed",
                Hint = "How long does the drawbridge take, and how long does the test wait? Wait long enough, with a second to spare.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;

                    public class DrawbridgeTests
                    {
                        [UnityTest]
                        public IEnumerator Lowered_once_its_time_has_passed()
                        {
                            Drawbridge bridge = new GameObject("Drawbridge").AddComponent<Drawbridge>();

                            yield return new WaitForSeconds(3f);

                            Assert.That(bridge.IsLowered, Is.True);
                        }
                    }

                    public class Drawbridge : MonoBehaviour
                    {
                        public bool IsLowered { get; private set; }

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(2f);
                            IsLowered = true;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a Play mode test?",
                null,
                ["A Unity test that plays the game, frame by frame, for code that needs Update, coroutines or scenes", "A test you write while the game is playing", "Any test in the EditMode tab", "A test of a built game on another computer"],
                0,
                "It's written as a [UnityTest] that yields, so frames go by while it runs, and lives in a test assembly for Any Platform."),
            new QuizQuestion(
                "What does `yield return null;` do inside a [UnityTest]?",
                null,
                ["Lets one frame go by, so scripts' Start and Update run before the test carries on", "Ends the test", "Makes the test pass", "Waits one second"],
                0,
                "A [UnityTest] runs as a coroutine, so its yields work exactly as a coroutine's do (unit 5.8)."),
            new QuizQuestion(
                "Why check a destroyed rat with `rat == null` and Is.True, rather than Is.Null?",
                null,
                ["A destroyed object is a fake null: Unity's == says null, but C# still holds it, so Is.Null fails", "Is.Null doesn't exist in NUnit", "== null is faster", "Is.Null only works in Edit mode"],
                0,
                "Lesson 5.4.9's fake null. Is.Null asks C#, which still has the object; == asks Unity, which knows it's destroyed."),
            new QuizQuestion(
                "What makes a test assembly's tests Play mode tests?",
                null,
                ["A platform beyond the Editor, such as Any Platform, ticked under Platforms", "A name ending in PlayTests", "Being in a folder called PlayMode", "Having [UnityTest] in it"],
                0,
                "Unity sorts test assemblies by their platforms. A [UnityTest] can live in either kind; it only plays the game in a Play mode assembly."),
            new QuizQuestion(
                "A fuse burns for 2 seconds. How long should its test wait before checking it has blown?",
                null,
                ["3 seconds, leaving a margin", "Exactly 2 seconds", "60 frames", "1 second"],
                0,
                "Frames differ from computer to computer, so a test that waits exactly as long as the timer is flaky. A margin makes it pass everywhere."),
        ],
        RecapCards =
        [
            new RecapCard("5.11.6.c1", "What is a Play mode test?", "A Unity test that plays the game, frame by frame, for code that needs Update, coroutines or scenes, in a test assembly whose platforms go beyond the Editor."),
            new RecapCard("5.11.6.c2", "How do you write a Play mode test?", "A [UnityTest] method that returns IEnumerator: make what it needs, yield (null for a frame, WaitForSeconds for game time), then assert."),
            new RecapCard("5.11.6.c3", "How do you check that a game object was destroyed?", "Yield a frame, then Assert.That(thing == null, Is.True). Is.Null fails, because a destroyed object is a fake null."),
            new RecapCard("5.11.6.c4", "What goes in a Play mode fixture's [TearDown]?", "Object.Destroy for whatever the test made, if it's still there, so the next test starts with an empty scene."),
        ],
    };

    private static LessonContent ThinScriptsTestedRules() => new()
    {
        LessonId = "5.11.7",
        Concept = """
            Look at a script that does everything itself: it hears the clicks, decides what they mean, works out the sums and shows the answer. To test any of that, you'd need a canvas, buttons and Play mode, which are slow to write and slow to run. So most of it never gets tested.

            A **humble object** is a class kept so simple it hardly needs testing, such as a script that only passes clicks to tested rules and shows their results. Every decision about the game moves into a rules class, tested in Edit mode. The script is left humble: it wires buttons and keys to the rules' methods, and after each one, shows what the rules say. It's lesson 3.10.8's **functional core, imperative shell**, in Unity's clothes.

            **Why you'd want it.** Each decision gets quick Edit mode tests, as many as it needs. The script has so little in it that a glance, a playtest or one Play mode test checks it. And the rules can be rebuilt, rebalanced and retested without opening a scene.

            Think of a town crier. He rings his bell and reads out exactly what the council decided, word for word. Nobody checks the crier's judgement: he has none. The thinking, and the checking, happen in the council.

            **The smallest program:** the shop from lesson 5.9.3, split in two.

            ```
            public class ShopScreen : MonoBehaviour
            {
                public TextMeshProUGUI? GoldText;
                public TextMeshProUGUI? MessageText;
                public Button? PotionButton;
                public Button? TorchButton;

                private readonly Shop _shop = new Shop(8);

                void Start()
                {
                    if (GoldText == null || MessageText == null || PotionButton == null || TorchButton == null)
                    {
                        Debug.LogError($"{name} is missing a link. Link its two texts and both buttons.");
                        return;
                    }

                    PotionButton.onClick.AddListener(() => Buy("potion", 4));
                    TorchButton.onClick.AddListener(() => Buy("torch", 2));
                    Show();
                }

                private void Buy(string item, int price)
                {
                    _shop.Buy(item, price);
                    Show();
                }

                private void Show()
                {
                    if (GoldText != null && MessageText != null)
                    {
                        GoldText.text = $"Gold: {_shop.Gold}";
                        MessageText.text = _shop.Message;
                    }
                }
            }

            namespace Emberfall.Rules
            {
                public class Shop
                {
                    public Shop(int gold)
                    {
                        Gold = gold;
                        Message = "Welcome, traveller.";
                    }

                    public int Gold { get; private set; }

                    public string Message { get; private set; }

                    public void Buy(string item, int price)
                    {
                        if (Gold < price)
                        {
                            Message = $"Not enough gold for a {item}.";
                            return;
                        }

                        Gold -= price;
                        Message = $"Ayla buys a {item}.";
                    }
                }
            }
            ```

            **Piece by piece:**

            - Shop is the rules: the gold, the message, and the one real decision, whether Ayla can afford it. Nothing in it needs Unity, so in Unity it goes in Emberfall.Rules, with Edit mode tests.
            - ShopScreen is the humble object. Start wires each button to Buy; Buy passes the click to the rules, then shows; Show copies the rules' answers onto the screen. There's no if about gold in it, and no sum.
            - Checking that Ayla can't buy what she can't afford is now three lines in an Edit mode test, rather than a canvas and two clicks in Play mode.

            **What goes where.** Ask of every line: is this a decision about the game, or about the screen? Prices, damage, whether a door opens, what a message says: rules. Which button calls what, which key does what, which text shows what: the script.

            **Keys are clicks too.** A humble script that reads keys (lesson 5.9.8) does the same: in Update, it sees the key and calls the rules' method, just as a button would.

            **Testing the humble script.** One Play mode test that presses a button and reads a text proves the wiring; the rules' tests prove the sums. Often, playing the screen yourself is check enough.

            **The rules:**

            1. Every decision about the game goes in a rules class: its sums, its ifs, what its messages say.
            2. The script wires clicks and keys to the rules' methods.
            3. After each, the script shows what the rules say, from one Show method.
            4. Test the rules in Edit mode, thoroughly. Check the script's wiring with a Play mode test, or by playing.
            5. When a script grows an if about the game, move the if into the rules.

            **Common mistakes:**

            - A sum creeping back into the script, such as showing `_shop.Gold - price`. The screen and the rules can now disagree, and no test looks at the screen's sum.
            - Keeping the same state twice: gold in the script and gold in the rules. The rules own it; the script only shows it.
            - Rules that reach for the screen. A rules class with a TextMeshProUGUI field can't be tested in Edit mode, and in Emberfall.Rules, with No Engine References, it doesn't compile at all.
            - Testing how the screen looks, its fonts and places, in Play mode. Look at it instead.
            """,
        UnderTheHood = """
            **The name.** Humble object comes from a well-known book of testing patterns. The object is humble because it does so little: everything worth testing has been taken out of it, and what's left is too simple to go wrong quietly.

            **Why it pays in Unity.** A script can only be tested by playing the game, which needs a scene, frames and time. A rule can be tested by calling it. So every line moved from a script into the rules moves from the slow, few Play mode tests to the quick, many Edit mode ones: the test pyramid (lesson 4.5.8) the right way up.

            **Not every script.** A script that only logs a line on Start doesn't need splitting. The sign to split is the first if about the game, or the first sum.

            **It's the shape of Emberfall.** Unit 5.10 split the project into Emberfall.Rules and Emberfall.Game. Humble scripts are what that split looks like inside each screen: Game holds the humble half, and Rules holds everything the tests check.
            """,
        Examples =
        [
            new WorkedExample(
                "The humble shop at work",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;
                using Emberfall.Rules;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                ShopScreen screen = canvas.gameObject.AddComponent<ShopScreen>();
                screen.GoldText = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                Button potion = AddButton(canvas.transform, "Potion, 4 gold");
                Button torch = AddButton(canvas.transform, "Torch, 2 gold");
                screen.PotionButton = potion;
                screen.TorchButton = torch;
                new GameObject("Playtest").AddComponent<Playtest>().Presses = [potion, torch, potion];
                Application.Run();

                T AddChild<T>(Transform parent, string name) where T : Component
                {
                    GameObject child = new GameObject(name);
                    child.transform.SetParent(parent);
                    return child.AddComponent<T>();
                }

                Button AddButton(Transform parent, string label)
                {
                    Button button = AddChild<Button>(parent, label);
                    AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                    return button;
                }

                public class ShopScreen : MonoBehaviour
                {
                    public TextMeshProUGUI? GoldText;
                    public TextMeshProUGUI? MessageText;
                    public Button? PotionButton;
                    public Button? TorchButton;

                    private readonly Shop _shop = new Shop(8);

                    void Start()
                    {
                        if (GoldText == null || MessageText == null || PotionButton == null || TorchButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its two texts and both buttons.");
                            return;
                        }

                        PotionButton.onClick.AddListener(() => Buy("potion", 4));
                        TorchButton.onClick.AddListener(() => Buy("torch", 2));
                        Show();
                    }

                    private void Buy(string item, int price)
                    {
                        _shop.Buy(item, price);
                        Show();
                    }

                    private void Show()
                    {
                        if (GoldText != null && MessageText != null)
                        {
                            GoldText.text = $"Gold: {_shop.Gold}";
                            MessageText.text = _shop.Message;
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Presses = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Presses)
                        {
                            yield return null;
                            button.onClick.Invoke();
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Shop
                    {
                        public Shop(int gold)
                        {
                            Gold = gold;
                            Message = "Welcome, traveller.";
                        }

                        public int Gold { get; private set; }

                        public string Message { get; private set; }

                        public void Buy(string item, int price)
                        {
                            if (Gold < price)
                            {
                                Message = $"Not enough gold for a {item}.";
                                return;
                            }

                            Gold -= price;
                            Message = $"Ayla buys a {item}.";
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Gold: 8
                Welcome, traveller.
                [1] Potion, 4 gold
                [2] Torch, 2 gold

                Gold: 4
                Ayla buys a potion.
                [1] Potion, 4 gold
                [2] Torch, 2 gold

                Gold: 2
                Ayla buys a torch.
                [1] Potion, 4 gold
                [2] Torch, 2 gold

                Gold: 2
                Not enough gold for a potion.
                [1] Potion, 4 gold
                [2] Torch, 2 gold
                ```

                Exactly what lesson 5.9.3's shop printed, from the same set-up lines and playtest: a split like this changes where the code lives, not what the player sees. The gold and the message now belong to Shop, in namespace Emberfall.Rules, and ShopScreen keeps none of its own: after every click it asks the rules and shows their answer.

                **Try this:** add a third button, `Bread, 1 gold`, with its own field and lambda. Shop doesn't change at all: a new button is wiring.
                """),
            new WorkedExample(
                "The shop's rules, tested in Edit mode",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class ShopTests
                {
                    private Shop _shop = null!;

                    [SetUp]
                    public void OpenTheShop()
                    {
                        _shop = new Shop(8);
                    }

                    [Test]
                    public void A_new_shop_says_welcome()
                    {
                        Assert.That(_shop.Message, Is.EqualTo("Welcome, traveller."));
                    }

                    [Test]
                    public void Buying_takes_the_price()
                    {
                        _shop.Buy("potion", 4);

                        Assert.That(_shop.Gold, Is.EqualTo(4));
                        Assert.That(_shop.Message, Is.EqualTo("Ayla buys a potion."));
                    }

                    [Test]
                    public void Without_the_gold_nothing_changes_hands()
                    {
                        _shop.Buy("lantern", 12);

                        Assert.That(_shop.Gold, Is.EqualTo(8));
                        Assert.That(_shop.Message, Is.EqualTo("Not enough gold for a lantern."));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Shop
                    {
                        public Shop(int gold)
                        {
                            Gold = gold;
                            Message = "Welcome, traveller.";
                        }

                        public int Gold { get; private set; }

                        public string Message { get; private set; }

                        public void Buy(string item, int price)
                        {
                            if (Gold < price)
                            {
                                Message = $"Not enough gold for a {item}.";
                                return;
                            }

                            Gold -= price;
                            Message = $"Ayla buys a {item}.";
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: ShopTests.A_new_shop_says_welcome
                Passed: ShopTests.Buying_takes_the_price
                Passed: ShopTests.Without_the_gold_nothing_changes_hands
                ```

                Every decision the shop makes, checked without a canvas, a button or a frame. The third test is the one that would have needed two clicks in Play mode: here it's one call. These are Edit mode tests, so on your phone the file never mentions the engine.

                **Try this:** add a test that buys something for exactly 8 gold. It should leave 0 and say Ayla buys it: the edge where `Gold < price` stops being true.
                """),
            new WorkedExample(
                "One Play mode test for the wiring",
                """
                using System.Collections;
                using NUnit.Framework;
                using Sharpen.Engine;
                using Sharpen.Engine.TestTools;
                using Sharpen.Engine.UI;
                using TMPro;
                using Emberfall.Rules;

                public class ShopScreenTests
                {
                    [UnityTest]
                    public IEnumerator Pressing_a_button_shows_what_the_shop_says()
                    {
                        Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                        ShopScreen screen = canvas.gameObject.AddComponent<ShopScreen>();
                        TextMeshProUGUI gold = Make<TextMeshProUGUI>(canvas.transform, "Gold");
                        TextMeshProUGUI message = Make<TextMeshProUGUI>(canvas.transform, "Message");
                        Button potion = Make<Button>(canvas.transform, "Potion");
                        screen.GoldText = gold;
                        screen.MessageText = message;
                        screen.PotionButton = potion;
                        screen.TorchButton = Make<Button>(canvas.transform, "Torch");

                        yield return null;
                        potion.onClick.Invoke();

                        Assert.That(gold.text, Is.EqualTo("Gold: 4"));
                        Assert.That(message.text, Is.EqualTo("Ayla buys a potion."));
                    }

                    private static T Make<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }
                }

                public class ShopScreen : MonoBehaviour
                {
                    public TextMeshProUGUI? GoldText;
                    public TextMeshProUGUI? MessageText;
                    public Button? PotionButton;
                    public Button? TorchButton;

                    private readonly Shop _shop = new Shop(8);

                    void Start()
                    {
                        if (GoldText == null || MessageText == null || PotionButton == null || TorchButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link its two texts and both buttons.");
                            return;
                        }

                        PotionButton.onClick.AddListener(() => Buy("potion", 4));
                        TorchButton.onClick.AddListener(() => Buy("torch", 2));
                        Show();
                    }

                    private void Buy(string item, int price)
                    {
                        _shop.Buy(item, price);
                        Show();
                    }

                    private void Show()
                    {
                        if (GoldText != null && MessageText != null)
                        {
                            GoldText.text = $"Gold: {_shop.Gold}";
                            MessageText.text = _shop.Message;
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Shop
                    {
                        public Shop(int gold)
                        {
                            Gold = gold;
                            Message = "Welcome, traveller.";
                        }

                        public int Gold { get; private set; }

                        public string Message { get; private set; }

                        public void Buy(string item, int price)
                        {
                            if (Gold < price)
                            {
                                Message = $"Not enough gold for a {item}.";
                                return;
                            }

                            Gold -= price;
                            Message = $"Ayla buys a {item}.";
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: ShopScreenTests.Pressing_a_button_shows_what_the_shop_says
                ```

                The test builds the screen in code, the way the Editor would, links it, lets a frame go by so Start can wire the buttons, then presses Potion and reads both texts. It doesn't check what happens without enough gold, or the torch's price: the Edit mode tests did that. This one only proves the click reaches the rules and their answer reaches the screen. Make is the same helper as AddChild, kept in the test class as a private static method, because a file of tests has no top-level statements.

                **Try this:** press `potion` twice before the asserts, and expect `Gold: 0`. It still passes; any more and you'd be testing the rules again, in the slow place.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                public class Forge : MonoBehaviour
                {
                    public TextMeshProUGUI? Status;
                    private int _ore = 3;

                    public void Smelt()
                    {
                        if (_ore >= 2)
                        {
                            _ore -= 2;
                        }

                        if (Status != null)
                        {
                            Status.text = $"Ore: {_ore}";
                        }
                    }
                }
                """,
                "To make Forge a humble object, which part moves into a rules class?",
                ["The ore and the if that decides whether there's enough to smelt", "The line that sets Status.text", "The Status field", "Nothing: a script this short is already humble"],
                0,
                "Whether there's enough ore, and how much a smelt takes, are decisions about the game. Setting the text is showing, which the script keeps."),
            new PredictQuestion(
                """
                private void Buy(string item, int price)
                {
                    _shop.Buy(item, price);
                    if (GoldText != null)
                    {
                        GoldText.text = $"Gold: {_shop.Gold - price}";
                    }
                }

                // _shop is lesson 5.11.7's Shop, made with 8 gold.
                """,
                "The rules' tests all pass. After buying a potion for 4, what does the screen show?",
                ["Gold: 0, though the shop holds 4", "Gold: 4", "Gold: 8", "Gold: -4"],
                0,
                "The rules took the 4 already, leaving 4, and the script takes it again on the screen. No rules test can see a sum done in the script: that's why the script should only show."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.11.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Move the camp's rules out",
                Prompt = """
                    This is lesson 5.9.3's campfire, with its rules inside the script. Move them out: in namespace Emberfall.Rules, write `Camp`, with a constructor taking the health and the most there can be, get-only `Health` (with a private set) and `Max`, `CanRest`, true while Health is below Max, and `Rest()`, which adds 5 but never goes over Max (use Math.Min). Campfire keeps `private readonly Camp _camp = new Camp(20, 30);` instead of its own health and MaxHealth: Rest calls `_camp.Rest();` then Show, and Show shows `_camp.Health`, `_camp.Max` and `_camp.CanRest`. What it prints doesn't change:

                    ```text
                    Health: 20/30
                    [1] Rest

                    Health: 25/30
                    [1] Rest

                    Health: 30/30
                    [-] Rest
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI health = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Button rest = AddButton(canvas.transform, "Rest");
                    Campfire campfire = canvas.gameObject.AddComponent<Campfire>();
                    campfire.HealthText = health;
                    campfire.RestButton = rest;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [rest, rest];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class Campfire : MonoBehaviour
                    {
                        public TextMeshProUGUI? HealthText;
                        public Button? RestButton;
                        public int MaxHealth = 30;

                        private int _health = 20;

                        void Start()
                        {
                            if (HealthText == null || RestButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its health text and its rest button.");
                                return;
                            }

                            RestButton.onClick.AddListener(Rest);
                            Show();
                        }

                        private void Rest()
                        {
                            _health = Mathf.Min(_health + 5, MaxHealth);
                            Show();
                        }

                        private void Show()
                        {
                            if (HealthText == null || RestButton == null)
                            {
                                return;
                            }

                            HealthText.text = $"Health: {_health}/{MaxHealth}";
                            RestButton.interactable = _health < MaxHealth;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Health: 20/30\n[1] Rest\n\nHealth: 25/30\n[1] Rest\n\nHealth: 30/30\n[-] Rest",
                MustContain = ["namespace Emberfall.Rules", "class Camp", "_camp.Rest();", "_camp.CanRest", "using Emberfall.Rules;"],
                MustNotContain = ["Mathf.Min", "private int _health"],
                Hint = "Camp is plain C#, so it uses Math.Min, not Mathf. In Show: `HealthText.text = $\"Health: {_camp.Health}/{_camp.Max}\";` and `RestButton.interactable = _camp.CanRest;`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TextMeshProUGUI health = AddChild<TextMeshProUGUI>(canvas.transform, "Health");
                    Button rest = AddButton(canvas.transform, "Rest");
                    Campfire campfire = canvas.gameObject.AddComponent<Campfire>();
                    campfire.HealthText = health;
                    campfire.RestButton = rest;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [rest, rest];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class Campfire : MonoBehaviour
                    {
                        public TextMeshProUGUI? HealthText;
                        public Button? RestButton;

                        private readonly Camp _camp = new Camp(20, 30);

                        void Start()
                        {
                            if (HealthText == null || RestButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its health text and its rest button.");
                                return;
                            }

                            RestButton.onClick.AddListener(Rest);
                            Show();
                        }

                        private void Rest()
                        {
                            _camp.Rest();
                            Show();
                        }

                        private void Show()
                        {
                            if (HealthText == null || RestButton == null)
                            {
                                return;
                            }

                            HealthText.text = $"Health: {_camp.Health}/{_camp.Max}";
                            RestButton.interactable = _camp.CanRest;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Camp
                        {
                            public Camp(int health, int max)
                            {
                                Health = health;
                                Max = max;
                            }

                            public int Health { get; private set; }

                            public int Max { get; }

                            public bool CanRest => Health < Max;

                            public void Rest()
                            {
                                Health = Math.Min(Health + 5, Max);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.7.e2",
                Tier = ExerciseTier.Core,
                Title = "The camp's rules, tested",
                Prompt = """
                    Now that the camp's rules are on their own, test them in Edit mode, with no engine. Write `Camp` again in namespace Emberfall.Rules, as in the last exercise, and `CampTests` with three tests, each making its own camp: `Resting_heals_5` (20 of 30 rests to 25), `Resting_stops_at_the_most` (28 of 30 rests to 30) and `At_full_health_there_is_no_need_to_rest` (30 of 30 can't rest):

                    ```text
                    Passed: CampTests.Resting_heals_5
                    Passed: CampTests.Resting_stops_at_the_most
                    Passed: CampTests.At_full_health_there_is_no_need_to_rest
                    ```
                    """,
                ExpectedOutput = "Passed: CampTests.Resting_heals_5\nPassed: CampTests.Resting_stops_at_the_most\nPassed: CampTests.At_full_health_there_is_no_need_to_rest",
                MustContain = ["using NUnit.Framework;", "class Camp", "CanRest", "Is.False"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Each test is arrange, act, assert: `Camp camp = new Camp(28, 30);`, `camp.Rest();`, then `Assert.That(camp.Health, Is.EqualTo(30));`.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class CampTests
                    {
                        [Test]
                        public void Resting_heals_5()
                        {
                            Camp camp = new Camp(20, 30);

                            camp.Rest();

                            Assert.That(camp.Health, Is.EqualTo(25));
                        }

                        [Test]
                        public void Resting_stops_at_the_most()
                        {
                            Camp camp = new Camp(28, 30);

                            camp.Rest();

                            Assert.That(camp.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void At_full_health_there_is_no_need_to_rest()
                        {
                            Camp camp = new Camp(30, 30);

                            Assert.That(camp.CanRest, Is.False);
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Camp
                        {
                            public Camp(int health, int max)
                            {
                                Health = health;
                                Max = max;
                            }

                            public int Health { get; private set; }

                            public int Max { get; }

                            public bool CanRest => Health < Max;

                            public void Rest()
                            {
                                Health = Math.Min(Health + 5, Max);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A key passed to the rules",
                Prompt = """
                    Keys are clicks too. In namespace Emberfall.Rules, `Door` has a constructor taking how many knocks open it, `IsOpen`, and `Knock()`, which counts a knock and gives back `The door creaks open.` once there have been enough, or `Nobody answers.` before that. A humble `DoorKnocker` script makes a Door that needs 3 knocks. In Update it reads the keyboard as lesson 5.9.8 does: when K is pressed, it logs what Knock gives back. Then, if the door is open, or 20 seconds have passed, it calls Application.Quit. Put it on a game object called `Door`. With the keys K, K and K, it logs:

                    ```text
                    Nobody answers.
                    Nobody answers.
                    The door creaks open.
                    ```
                    """,
                Input = ["k", "k", "k"],
                ExpectedOutput = "Nobody answers.\nNobody answers.\nThe door creaks open.",
                MustContain = ["using Sharpen.Engine.InputSystem;", "namespace Emberfall.Rules", "class Door", "kKey.wasPressedThisFrame", "Debug.Log(_door.Knock());"],
                MustNotContain = ["Input.GetKeyDown"],
                Hint = "Door counts knocks in a private field; IsOpen is `_knocks >= _knocksNeeded`. Knock adds one, then gives back one line or the other with ?:. The script decides nothing: it passes the key on and logs the answer.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;
                    using Emberfall.Rules;

                    new GameObject("Door").AddComponent<DoorKnocker>();
                    Application.Run();

                    public class DoorKnocker : MonoBehaviour
                    {
                        private readonly Door _door = new Door(3);

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.kKey.wasPressedThisFrame)
                            {
                                Debug.Log(_door.Knock());
                            }

                            if (_door.IsOpen || Time.time >= 20f)
                            {
                                Application.Quit();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Door
                        {
                            private readonly int _knocksNeeded;
                            private int _knocks;

                            public Door(int knocksNeeded)
                            {
                                _knocksNeeded = knocksNeeded;
                            }

                            public bool IsOpen => _knocks >= _knocksNeeded;

                            public string Knock()
                            {
                                _knocks++;
                                return IsOpen ? "The door creaks open." : "Nobody answers.";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.7.e4",
                Tier = ExerciseTier.Core,
                Title = "A sum in the wrong place",
                Prompt = """
                    Marta's stall works out its prices inside the script, where no Edit mode test can reach them. Move the sum into lesson 5.10.2's rule: in namespace Emberfall.Rules, `PriceList` takes the markup in percent in its constructor, and `PriceOf(int value)` gives back the value plus its markup, in whole gold. The script keeps `private readonly PriceList _prices = new PriceList(25);` instead of its Markup field, and asks it for both prices. It still logs:

                    ```text
                    Marta's Stall: a lantern costs 12 gold.
                    Marta's Stall: a rope costs 5 gold.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Marta's Stall").AddComponent<MarketStall>();
                    Application.Run();

                    public class MarketStall : MonoBehaviour
                    {
                        public int Markup = 25;

                        void Start()
                        {
                            Debug.Log($"{name}: a lantern costs {10 + 10 * Markup / 100} gold.");
                            Debug.Log($"{name}: a rope costs {4 + 4 * Markup / 100} gold.");
                        }
                    }
                    """,
                ExpectedOutput = "Marta's Stall: a lantern costs 12 gold.\nMarta's Stall: a rope costs 5 gold.",
                MustContain = ["namespace Emberfall.Rules", "class PriceList", "_prices.PriceOf(10)", "_prices.PriceOf(4)", "using Emberfall.Rules;"],
                MustNotContain = ["* Markup"],
                Hint = "PriceOf is `value + value * _markup / 100`, with the markup kept in a readonly field. The script's two lines become `{_prices.PriceOf(10)}` and `{_prices.PriceOf(4)}`.",
                Solution = """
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
                            Debug.Log($"{name}: a rope costs {_prices.PriceOf(4)} gold.");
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
            },
            new Exercise
            {
                Id = "5.11.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a lever's rules",
                Prompt = """
                    Without looking back, write the rules for a lever and test them in Edit mode. In namespace Emberfall.Rules, `Lever` has `IsUp`, with a private set, and `Pull()`, which flips IsUp and gives back `The gate rises.` when the lever goes up, or `The gate falls.` when it comes down. `LeverTests` makes a fresh lever in a [SetUp] method called `FindTheLever`, and has `The_first_pull_raises_the_gate` (checking both what Pull gives back and IsUp) and `A_second_pull_lowers_it` (checking what the second Pull gives back):

                    ```text
                    Passed: LeverTests.The_first_pull_raises_the_gate
                    Passed: LeverTests.A_second_pull_lowers_it
                    ```
                    """,
                ExpectedOutput = "Passed: LeverTests.The_first_pull_raises_the_gate\nPassed: LeverTests.A_second_pull_lowers_it",
                MustContain = ["using NUnit.Framework;", "[SetUp]", "public void FindTheLever()", "public string Pull()", "Is.EqualTo(\"The gate falls.\")"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Pull is `IsUp = !IsUp;`, then a ?: on IsUp. In the second test, pull once and throw the answer away, then assert on the second pull.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class LeverTests
                    {
                        private Lever _lever = null!;

                        [SetUp]
                        public void FindTheLever()
                        {
                            _lever = new Lever();
                        }

                        [Test]
                        public void The_first_pull_raises_the_gate()
                        {
                            string said = _lever.Pull();

                            Assert.That(said, Is.EqualTo("The gate rises."));
                            Assert.That(_lever.IsUp, Is.True);
                        }

                        [Test]
                        public void A_second_pull_lowers_it()
                        {
                            _lever.Pull();

                            Assert.That(_lever.Pull(), Is.EqualTo("The gate falls."));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Lever
                        {
                            public bool IsUp { get; private set; }

                            public string Pull()
                            {
                                IsUp = !IsUp;
                                return IsUp ? "The gate rises." : "The gate falls.";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One test for the lever's wiring",
                Prompt = """
                    Give the lever a humble screen and one Play mode test. Write `Lever` as in the last exercise, in namespace Emberfall.Rules. A `LeverScreen` script has links `public Button? PullButton;` and `public TextMeshProUGUI? StatusText;`, and a private Lever. Its Start wires PullButton to a private Pull method, which shows what the lever says in StatusText. `LeverScreenTests` has one [UnityTest], `Pulling_shows_what_the_lever_says`: it makes a canvas holding the screen, a button and a text with a private static `Make<T>` helper, links them, lets a frame go by, presses the button, and checks the text:

                    ```text
                    Passed: LeverScreenTests.Pulling_shows_what_the_lever_says
                    ```
                    """,
                ExpectedOutput = "Passed: LeverScreenTests.Pulling_shows_what_the_lever_says",
                MustContain = ["[UnityTest]", "using Sharpen.Engine.TestTools;", "PullButton.onClick.AddListener(Pull);", ".onClick.Invoke();", "Is.EqualTo(\"The gate rises.\")"],
                Hint = "Keep the button and the text in locals when you make them, so the test can press one and read the other after the yield. Make is lesson 5.11.7's helper: a new game object under the parent, with the component added.",
                Solution = """
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    public class LeverScreenTests
                    {
                        [UnityTest]
                        public IEnumerator Pulling_shows_what_the_lever_says()
                        {
                            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                            LeverScreen screen = canvas.gameObject.AddComponent<LeverScreen>();
                            Button pull = Make<Button>(canvas.transform, "Pull");
                            TextMeshProUGUI status = Make<TextMeshProUGUI>(canvas.transform, "Status");
                            screen.PullButton = pull;
                            screen.StatusText = status;

                            yield return null;
                            pull.onClick.Invoke();

                            Assert.That(status.text, Is.EqualTo("The gate rises."));
                        }

                        private static T Make<T>(Transform parent, string name) where T : Component
                        {
                            GameObject child = new GameObject(name);
                            child.transform.SetParent(parent);
                            return child.AddComponent<T>();
                        }
                    }

                    public class LeverScreen : MonoBehaviour
                    {
                        public Button? PullButton;
                        public TextMeshProUGUI? StatusText;

                        private readonly Lever _lever = new Lever();

                        void Start()
                        {
                            if (PullButton == null || StatusText == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its button and its text.");
                                return;
                            }

                            PullButton.onClick.AddListener(Pull);
                        }

                        private void Pull()
                        {
                            string said = _lever.Pull();
                            if (StatusText != null)
                            {
                                StatusText.text = said;
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Lever
                        {
                            public bool IsUp { get; private set; }

                            public string Pull()
                            {
                                IsUp = !IsUp;
                                return IsUp ? "The gate rises." : "The gate falls.";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A name, checked by the rules",
                Prompt = """
                    Lesson 5.9.10's name entry decides inside the menu script whether a name will do. Write that decision as a rule, ready for a humble menu to call. In namespace Emberfall.Rules, `public static class NameRules` has `Check(string typed)`, which trims the name, then gives back `A hero needs a name.` if nothing's left, `That name is too long.` if it's over 12 letters, or else `Welcome, Ayla.` with the trimmed name. Test it with one method, `Each_name_gets_its_answer(string typed, string expected)`, and four cases:

                    ```text
                    Passed: NameRulesTests.Each_name_gets_its_answer("", "A hero needs a name.")
                    Passed: NameRulesTests.Each_name_gets_its_answer("   ", "A hero needs a name.")
                    Passed: NameRulesTests.Each_name_gets_its_answer("  Ayla ", "Welcome, Ayla.")
                    Passed: NameRulesTests.Each_name_gets_its_answer("Bartholomew the Bold", "That name is too long.")
                    ```
                    """,
                ExpectedOutput = "Passed: NameRulesTests.Each_name_gets_its_answer(\"\", \"A hero needs a name.\")\nPassed: NameRulesTests.Each_name_gets_its_answer(\"   \", \"A hero needs a name.\")\nPassed: NameRulesTests.Each_name_gets_its_answer(\"  Ayla \", \"Welcome, Ayla.\")\nPassed: NameRulesTests.Each_name_gets_its_answer(\"Bartholomew the Bold\", \"That name is too long.\")",
                MustContain = ["using NUnit.Framework;", "public static string Check(string typed)", "[TestCase(\"\", \"A hero needs a name.\")]", ".Trim()"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Trim first and keep the result: `string name = typed.Trim();`. Then two ifs that return early, and the welcome last.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class NameRulesTests
                    {
                        [TestCase("", "A hero needs a name.")]
                        [TestCase("   ", "A hero needs a name.")]
                        [TestCase("  Ayla ", "Welcome, Ayla.")]
                        [TestCase("Bartholomew the Bold", "That name is too long.")]
                        public void Each_name_gets_its_answer(string typed, string expected)
                        {
                            Assert.That(NameRules.Check(typed), Is.EqualTo(expected));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public static class NameRules
                        {
                            public static string Check(string typed)
                            {
                                string name = typed.Trim();
                                if (name.Length == 0)
                                {
                                    return "A hero needs a name.";
                                }

                                if (name.Length > 12)
                                {
                                    return "That name is too long.";
                                }

                                return $"Welcome, {name}.";
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A night at the inn",
                Prompt = """
                    Build a humble screen for the inn. In namespace Emberfall.Rules, `Inn` has a constructor taking Ayla's gold, health and most health; `Gold` and `Health` with private sets, a get-only `MaxHealth`, and `Message`, starting as `The innkeeper nods.`. `Rest()` decides everything: at full health, the message is `Ayla is already rested.`; without a gold coin, `Ayla can't pay for a bed.`; otherwise a night costs 1 gold, Ayla wakes at full health, and the message is `Ayla sleeps soundly.`.

                    A humble `InnScreen` script, on the canvas, has links `StatusText`, `MessageText` and `RestButton`, and a private `Inn` made with 1 gold and 12 of 30 health. Start wires the button and shows; showing writes `Ayla: 12/30 health, 1 gold` and the message. Build the screen with lesson 5.9.3's AddChild and AddButton, in that order: status, message, then a button labelled `Rest`. A playtest presses Rest twice:

                    ```text
                    Ayla: 12/30 health, 1 gold
                    The innkeeper nods.
                    [1] Rest

                    Ayla: 30/30 health, 0 gold
                    Ayla sleeps soundly.
                    [1] Rest

                    Ayla: 30/30 health, 0 gold
                    Ayla is already rested.
                    [1] Rest
                    ```
                    """,
                ExpectedOutput = "Ayla: 12/30 health, 1 gold\nThe innkeeper nods.\n[1] Rest\n\nAyla: 30/30 health, 0 gold\nAyla sleeps soundly.\n[1] Rest\n\nAyla: 30/30 health, 0 gold\nAyla is already rested.\n[1] Rest",
                MustContain = ["namespace Emberfall.Rules", "class Inn", "public void Rest()", "_inn.Rest();", "class InnScreen"],
                Hint = "Rest checks full health first, then the gold, returning early from each. InnScreen's own Rest is two lines: `_inn.Rest();` and `Show();`, and Show copies the inn's numbers and message onto the texts.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    InnScreen screen = canvas.gameObject.AddComponent<InnScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button rest = AddButton(canvas.transform, "Rest");
                    screen.RestButton = rest;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [rest, rest];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class InnScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? RestButton;

                        private readonly Inn _inn = new Inn(1, 12, 30);

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || RestButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its two texts and its button.");
                                return;
                            }

                            RestButton.onClick.AddListener(Rest);
                            Show();
                        }

                        private void Rest()
                        {
                            _inn.Rest();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText != null && MessageText != null)
                            {
                                StatusText.text = $"Ayla: {_inn.Health}/{_inn.MaxHealth} health, {_inn.Gold} gold";
                                MessageText.text = _inn.Message;
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Inn
                        {
                            public Inn(int gold, int health, int maxHealth)
                            {
                                Gold = gold;
                                Health = health;
                                MaxHealth = maxHealth;
                                Message = "The innkeeper nods.";
                            }

                            public int Gold { get; private set; }

                            public int Health { get; private set; }

                            public int MaxHealth { get; }

                            public string Message { get; private set; }

                            public void Rest()
                            {
                                if (Health == MaxHealth)
                                {
                                    Message = "Ayla is already rested.";
                                    return;
                                }

                                if (Gold < 1)
                                {
                                    Message = "Ayla can't pay for a bed.";
                                    return;
                                }

                                Gold -= 1;
                                Health = MaxHealth;
                                Message = "Ayla sleeps soundly.";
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
                Id = "5.11.7.pc1",
                Title = "The shop's rules and their tests",
                Steps = """
                    1. Open Practice. In Assets/Scripts/Rules, make a MonoBehaviour Script called Shop, and replace everything in it with the first file below.
                    2. In Assets/Scripts/Tests, make a C# Test Script called ShopTests with the second file. As Unity has no nullable checks, the field is a plain field.
                    3. Save both, switch to Unity, and in the Test Runner's EditMode tab, click Run All.

                    ```
                    namespace Emberfall.Rules
                    {
                        public class Shop
                        {
                            public Shop(int gold)
                            {
                                Gold = gold;
                                Message = "Welcome, traveller.";
                            }

                            public int Gold { get; private set; }

                            public string Message { get; private set; }

                            public void Buy(string item, int price)
                            {
                                if (Gold < price)
                                {
                                    Message = $"Not enough gold for a {item}.";
                                    return;
                                }

                                Gold -= price;
                                Message = $"Ayla buys a {item}.";
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class ShopTests
                    {
                        private Shop _shop;

                        [SetUp]
                        public void OpenTheShop()
                        {
                            _shop = new Shop(8);
                        }

                        [Test]
                        public void A_new_shop_says_welcome()
                        {
                            Assert.That(_shop.Message, Is.EqualTo("Welcome, traveller."));
                        }

                        [Test]
                        public void Buying_takes_the_price()
                        {
                            _shop.Buy("potion", 4);

                            Assert.That(_shop.Gold, Is.EqualTo(4));
                            Assert.That(_shop.Message, Is.EqualTo("Ayla buys a potion."));
                        }

                        [Test]
                        public void Without_the_gold_nothing_changes_hands()
                        {
                            _shop.Buy("lantern", 12);

                            Assert.That(_shop.Gold, Is.EqualTo(8));
                            Assert.That(_shop.Message, Is.EqualTo("Not enough gold for a lantern."));
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists ShopTests with its three tests, and Run All gives them green ticks, along with every test from the earlier lessons. Every decision the shop makes is checked, though no shop screen exists yet.
                    """,
                Troubleshooting = """
                    - Red errors from Shop.cs about MonoBehaviour or Start: Unity's template is still in the file. Replace everything in it with the first box.
                    - ShopTests can't find Shop: Shop.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - A test fails: compare the messages in Shop.cs with the test's, character by character, full stop included.
                    """,
            },
            new PcTask
            {
                Id = "5.11.7.pc2",
                Title = "The humble screen",
                Steps = """
                    1. Click Emberfall.Game in Assets/Scripts/Game. Under Assembly Definition References, add Unity.TextMeshPro and UnityEngine.UI with + and the small circle, beside Emberfall.Rules, and click Apply. Practice's Game assembly hasn't needed them until now.
                    2. In Assets/Scripts/Game, make a MonoBehaviour Script called ShopScreen with the code below, and save it.
                    3. In Assets/Scenes, make a new scene called Trading Post, and open it. Choose GameObject > UI (Canvas) > Text - TextMeshPro twice, and rename the texts Gold and Message. Then choose GameObject > UI (Canvas) > Button - TextMeshPro twice; rename the buttons Potion and Torch, and change their labels to `Potion, 4 gold` and `Torch, 2 gold`. Give each a different Pos Y, so they don't sit on top of each other.
                    4. Add ShopScreen to Canvas, drag Gold, Message, Potion and Torch onto its four boxes, and save the scene.
                    5. Press Play. Click Potion, Torch, then Potion again, and stop.

                    ```
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class ShopScreen : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _goldText;
                        [SerializeField] private TextMeshProUGUI _messageText;
                        [SerializeField] private Button _potionButton;
                        [SerializeField] private Button _torchButton;

                        private readonly Shop _shop = new Shop(8);

                        void Start()
                        {
                            if (_goldText == null || _messageText == null || _potionButton == null || _torchButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its two texts and both buttons.");
                                return;
                            }

                            _potionButton.onClick.AddListener(() => Buy("potion", 4));
                            _torchButton.onClick.AddListener(() => Buy("torch", 2));
                            Show();
                        }

                        private void Buy(string item, int price)
                        {
                            _shop.Buy(item, price);
                            Show();
                        }

                        private void Show()
                        {
                            if (_goldText != null && _messageText != null)
                            {
                                _goldText.text = $"Gold: {_shop.Gold}";
                                _messageText.text = _shop.Message;
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    On Play, the texts say `Gold: 8` and `Welcome, traveller.` Potion makes them `Gold: 4` and `Ayla buys a potion.`; Torch, `Gold: 2` and `Ayla buys a torch.`; and Potion again, `Gold: 2` and `Not enough gold for a potion.` The screen does exactly what the shop's Edit mode tests say it should, and ShopScreen has no if about gold in it.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'TMPro' could not be found`, or 'UI' doesn't exist in 'UnityEngine': step 1's references are missing. Add them, and click Apply.
                    - Clicks do nothing: the scene has no EventSystem. Unity makes one with the first canvas; if it's gone, choose GameObject > UI (Canvas) > Event System.
                    - The Console window says ShopScreen is missing a link: one of its four boxes is empty. Drag the right object onto it, and save the scene.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.11.7.d1",
                Prompt = """
                    The shop's rules pass every test, but the screen shows the wrong gold: `Gold: 0` after the first potion, though the shop holds 4. The bug is in the one place no test looks. Make the script humble again, showing only what the rules say, so it prints:

                    ```text
                    Gold: 8
                    Welcome, traveller.
                    [1] Potion, 4 gold
                    [2] Torch, 2 gold

                    Gold: 4
                    Ayla buys a potion.
                    [1] Potion, 4 gold
                    [2] Torch, 2 gold

                    Gold: 2
                    Ayla buys a torch.
                    [1] Potion, 4 gold
                    [2] Torch, 2 gold

                    Gold: 2
                    Not enough gold for a potion.
                    [1] Potion, 4 gold
                    [2] Torch, 2 gold
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ShopScreen screen = canvas.gameObject.AddComponent<ShopScreen>();
                    screen.GoldText = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button potion = AddButton(canvas.transform, "Potion, 4 gold");
                    Button torch = AddButton(canvas.transform, "Torch, 2 gold");
                    screen.PotionButton = potion;
                    screen.TorchButton = torch;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [potion, torch, potion];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class ShopScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? GoldText;
                        public TextMeshProUGUI? MessageText;
                        public Button? PotionButton;
                        public Button? TorchButton;

                        private readonly Shop _shop = new Shop(8);

                        void Start()
                        {
                            if (GoldText == null || MessageText == null || PotionButton == null || TorchButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its two texts and both buttons.");
                                return;
                            }

                            PotionButton.onClick.AddListener(() => Buy("potion", 4));
                            TorchButton.onClick.AddListener(() => Buy("torch", 2));
                            Show(0);
                        }

                        private void Buy(string item, int price)
                        {
                            _shop.Buy(item, price);
                            Show(price);
                        }

                        private void Show(int spent)
                        {
                            if (GoldText != null && MessageText != null)
                            {
                                GoldText.text = $"Gold: {_shop.Gold - spent}";
                                MessageText.text = _shop.Message;
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Shop
                        {
                            public Shop(int gold)
                            {
                                Gold = gold;
                                Message = "Welcome, traveller.";
                            }

                            public int Gold { get; private set; }

                            public string Message { get; private set; }

                            public void Buy(string item, int price)
                            {
                                if (Gold < price)
                                {
                                    Message = $"Not enough gold for a {item}.";
                                    return;
                                }

                                Gold -= price;
                                Message = $"Ayla buys a {item}.";
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Gold: 8\nWelcome, traveller.\n[1] Potion, 4 gold\n[2] Torch, 2 gold\n\nGold: 4\nAyla buys a potion.\n[1] Potion, 4 gold\n[2] Torch, 2 gold\n\nGold: 2\nAyla buys a torch.\n[1] Potion, 4 gold\n[2] Torch, 2 gold\n\nGold: 2\nNot enough gold for a potion.\n[1] Potion, 4 gold\n[2] Torch, 2 gold",
                Hint = "The rules have already taken the price by the time Show runs. Should the script be doing any sum with the gold at all?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    ShopScreen screen = canvas.gameObject.AddComponent<ShopScreen>();
                    screen.GoldText = AddChild<TextMeshProUGUI>(canvas.transform, "Gold");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button potion = AddButton(canvas.transform, "Potion, 4 gold");
                    Button torch = AddButton(canvas.transform, "Torch, 2 gold");
                    screen.PotionButton = potion;
                    screen.TorchButton = torch;
                    new GameObject("Playtest").AddComponent<Playtest>().Presses = [potion, torch, potion];
                    Application.Run();

                    T AddChild<T>(Transform parent, string name) where T : Component
                    {
                        GameObject child = new GameObject(name);
                        child.transform.SetParent(parent);
                        return child.AddComponent<T>();
                    }

                    Button AddButton(Transform parent, string label)
                    {
                        Button button = AddChild<Button>(parent, label);
                        AddChild<TextMeshProUGUI>(button.transform, "Text (TMP)").text = label;
                        return button;
                    }

                    public class ShopScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? GoldText;
                        public TextMeshProUGUI? MessageText;
                        public Button? PotionButton;
                        public Button? TorchButton;

                        private readonly Shop _shop = new Shop(8);

                        void Start()
                        {
                            if (GoldText == null || MessageText == null || PotionButton == null || TorchButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its two texts and both buttons.");
                                return;
                            }

                            PotionButton.onClick.AddListener(() => Buy("potion", 4));
                            TorchButton.onClick.AddListener(() => Buy("torch", 2));
                            Show();
                        }

                        private void Buy(string item, int price)
                        {
                            _shop.Buy(item, price);
                            Show();
                        }

                        private void Show()
                        {
                            if (GoldText != null && MessageText != null)
                            {
                                GoldText.text = $"Gold: {_shop.Gold}";
                                MessageText.text = _shop.Message;
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Presses = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Presses)
                            {
                                yield return null;
                                button.onClick.Invoke();
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Shop
                        {
                            public Shop(int gold)
                            {
                                Gold = gold;
                                Message = "Welcome, traveller.";
                            }

                            public int Gold { get; private set; }

                            public string Message { get; private set; }

                            public void Buy(string item, int price)
                            {
                                if (Gold < price)
                                {
                                    Message = $"Not enough gold for a {item}.";
                                    return;
                                }

                                Gold -= price;
                                Message = $"Ayla buys a {item}.";
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a humble object?",
                null,
                ["A class kept so simple it hardly needs testing, such as a script that only passes clicks to tested rules and shows their results", "A script with no fields", "A rules class with no tests", "An object that's destroyed straight away"],
                0,
                "Everything worth testing moves into the rules, where Edit mode tests check it; what's left in the script is wiring and showing."),
            new QuizQuestion(
                "Which of these belongs in a humble shop script?",
                null,
                ["Wiring the Potion button to call the shop's Buy", "Deciding whether Ayla can afford a potion", "Taking the price from her gold", "Choosing the message when she can't pay"],
                0,
                "The other three are decisions about the game, so they're the rules' job, and their tests'."),
            new QuizQuestion(
                "Why move a script's decisions into a rules class?",
                null,
                ["The rules can be tested quickly in Edit mode, without a scene, frames or clicks", "Scripts can't contain ifs", "It makes the game run faster", "Unity won't compile long scripts"],
                0,
                "A decision left in a script can only be tested by playing the game. In the rules, it's one call in a quick test."),
            new QuizQuestion(
                "How is a humble script's wiring best checked?",
                null,
                ["With one Play mode test that presses a button and reads a text, or by playing the screen", "With a Play mode test for every rule", "With Edit mode tests of the script's Start", "It can't be checked at all"],
                0,
                "The rules' many Edit mode tests check the sums. The script needs only enough checking to show the click reaches the rules and their answer reaches the screen."),
            new QuizQuestion(
                "A humble script shows `Gold: {_shop.Gold - price}`. What's wrong?",
                null,
                ["It does a sum, so the screen can disagree with the rules, and no rules test sees it", "Nothing: it's only showing", "It should use Mathf", "Gold can't be shown in a string"],
                0,
                "A humble script shows exactly what the rules say. Any sum in it is a decision hiding where the tests don't look."),
        ],
        RecapCards =
        [
            new RecapCard("5.11.7.c1", "What is a humble object?", "A class kept so simple it hardly needs testing, such as a script that only passes clicks and keys to tested rules and shows what they say."),
            new RecapCard("5.11.7.c2", "How do you decide what goes in the rules and what stays in the script?", "Ask whether each line is a decision about the game (rules) or about the screen: which button, key or text (script)."),
            new RecapCard("5.11.7.c3", "How is a humble screen tested?", "Its rules get many Edit mode tests; its wiring gets one Play mode test, or a playtest at your PC."),
            new RecapCard("5.11.7.c4", "What's the sign that a script needs splitting?", "Its first if or sum about the game. Move it into the rules, where an Edit mode test can reach it."),
        ],
    };

    private static LessonContent RunningTheTestsOften() => new()
    {
        LessonId = "5.11.8",
        Concept = """
            Tests only protect you when they run. So here's the habit that makes them pay: run every test, Edit mode and Play mode, before every commit. Then every commit in Emberfall's history is a version in which every test passed. And when one fails, you know the change that broke it is one you haven't committed yet.

            **Why you'd want it.** A rule fixed today can break tomorrow, from a change somewhere else entirely: a **regression** (lesson 4.3.10). A test that runs an hour after the change points at that one change. A test that first runs a month later points at a month of changes.

            Think of a ship's quartermaster, who counts the stores before the ship leaves every port. A missing barrel found at the dock is a short walk back; found in mid-ocean, it's a hungry voyage.

            **When to run them:**

            - Before every commit: all of them, in both tabs.
            - Before you start a change, so you know they all pass already.
            - While you work on a rule: its fixture, every few minutes. Double-click it in the Test Runner.
            - After bringing in commits from elsewhere, such as a git pull from GitHub on another computer.

            **In the Test Runner.** Click EditMode, then Run All; click PlayMode, then Run All. If every tick is green, commit. If one is red, don't.

            **From the command line.** Unity can also run its tests from a command, with no one at the keyboard. Close the Editor first: Unity's manual says only one Unity can open a project at a time. Then, in Git Bash, the whole command goes on one line:

            ```text
            "/c/Program Files/Unity/Hub/Editor/6000.3.2f1/Editor/Unity.exe" -runTests -batchmode -projectPath "C:/Users/Ayla/Documents/Emberfall" -testPlatform EditMode -testResults "C:/temp/edit-results.xml"
            ```

            **Piece by piece:**

            - The path to Unity.exe, in quotes because of the space in Program Files. Unity Hub installs each Editor in `C:\Program Files\Unity\Hub\Editor`, in a folder named after its version (lesson 5.1.2): use your own.
            - `-runTests` runs the project's tests.
            - `-batchmode` runs Unity in **batch mode**: from a command, with no one at the keyboard, so it does its job without waiting for clicks. Unity's manual says to use it when you run tests from the command line.
            - `-projectPath` says which project, in quotes, written with `/`.
            - `-testPlatform` is EditMode or PlayMode, the same as the two tabs. Leave it out, and Unity runs the Edit mode tests.
            - `-testResults` says where to write the report: an XML file (lesson 4.8.10) in NUnit's format. Writing it outside the project, in C:/temp, keeps it out of Git.

            Don't add `-quit`, which ends Unity once it's done other jobs: Unity's manual says it isn't supported while tests are running. Unity closes by itself when the run ends, and Git Bash's prompt comes back.

            **Reading the results.** Near the top of the file, a test-run element counts everything:

            ```text
            <test-run ... result="Passed" total="14" passed="14" failed="0" ...>
            ```

            Further down, each test is a test-case element with its name and its own result. A run with any failure says result="Failed".

            **When a test fails before a commit.** Don't commit. Read the failure, decide whether the rule or the test is wrong, fix the one that is, and run everything again. Never delete a failing test, or change its expected value without working it out by hand, just to see green.

            **The rules:**

            1. Run every test, in both tabs, before every commit.
            2. Commit only when every test passes.
            3. Run a rule's fixture every few minutes while you change it.
            4. From the command line: close the Editor, then run Unity.exe with -runTests, -batchmode, -projectPath, -testPlatform and -testResults.
            5. A failing test is a stop sign. Fix the cause, never the tick.

            **Common mistakes:**

            - Running only the test you just wrote. A change to one rule can break another's tests.
            - Running the command with the Editor still open on the project. Unity can't open one project twice.
            - Adding `-quit`. It isn't supported while tests run.
            - Writing the results file inside the project, then committing it. It's a report, not part of the game.
            - Trusting the command alone. Unity's manual says there's no common meaning for the number Unity gives back when it ends, so read the results file.
            """,
        UnderTheHood = """
            **What a run from the command line does.** It's the same Editor, run from a command. It opens the project, compiles every script, runs the tests for the platform you named, writes the results file and closes. Nothing appears for you to click, which is the point.

            **Why only one Unity at a time.** Unity's manual says a project can't be opened in batch mode while the Editor already has it open: only one Unity can run a project at a time. Close the Editor, and the command can have it.

            **NUnit's results file.** The file is the format NUnit itself writes, so other tools can read it too. Big projects run the same command on a computer of their own after every git push, so a failing test is found even when someone forgets to run them. For Emberfall, your own habit does the job.

            **Exit codes.** A program gives back a number when it ends: its **exit code** (lesson 1.18.3). Unity's manual says there's no common meaning for the codes Unity gives back after a test run, and points you at the messages instead. The results file says exactly what passed and what didn't.
            """,
        Words =
        [
            new GlossaryWord("batch mode", "Running Unity from a command with no one at the keyboard, so it does its job, such as running the tests, without waiting for clicks."),
        ],
        Examples =
        [
            new WorkedExample(
                "A change that breaks someone else's test",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DamageTests
                {
                    [Test]
                    public void Hit_takes_off_the_armour()
                    {
                        Assert.That(Damage.Hit(10, 3), Is.EqualTo(7));
                    }

                    [Test]
                    public void A_hit_always_does_at_least_1()
                    {
                        Assert.That(Damage.Hit(2, 5), Is.EqualTo(1));
                    }

                    [Test]
                    public void Thick_armour_stops_a_weak_blow()
                    {
                        Assert.That(Damage.Hit(2, 5), Is.EqualTo(0));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Damage
                    {
                        // Changed today, so armour can stop a blow completely.
                        public static int Hit(int attack, int armour) => Math.Max(0, attack - armour);
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DamageTests.Hit_takes_off_the_armour
                Failed: DamageTests.A_hit_always_does_at_least_1
                    Expected: 1
                    But was:  0
                Passed: DamageTests.Thick_armour_stops_a_weak_blow
                ```

                Someone changed Hit so armour can stop a blow, and wrote a test for it, which passes. Running only that test, they'd have committed. Running all of them shows the change contradicts an older rule: a hit always does at least 1. One of the two tests is now wrong, and that's a decision about the game, made before the commit rather than discovered months later.

                **Try this:** decide that Emberfall keeps the old rule. Put `Math.Max(1, attack - armour)` back, and delete Thick_armour_stops_a_weak_blow. Every test passes, and the commit can go ahead.
                """),
            new WorkedExample(
                "Reading a results file",
                """"
                using System.Xml.Linq;
                using Sharpen.Engine;

                string results = """
                    <test-run id="2" testcasecount="3" result="Failed" total="3" passed="2" failed="1" skipped="0">
                      <test-suite type="TestFixture" name="DamageTests">
                        <test-case name="Hit_takes_off_the_armour" fullname="DamageTests.Hit_takes_off_the_armour" result="Passed" />
                        <test-case name="A_hit_always_does_at_least_1" fullname="DamageTests.A_hit_always_does_at_least_1" result="Failed" />
                        <test-case name="Thick_armour_stops_a_weak_blow" fullname="DamageTests.Thick_armour_stops_a_weak_blow" result="Passed" />
                      </test-suite>
                    </test-run>
                    """;

                XDocument document = XDocument.Parse(results);
                XElement run = document.Root!;
                Debug.Log($"{run.Attribute("passed")?.Value} of {run.Attribute("total")?.Value} passed.");

                foreach (XElement test in run.Descendants("test-case"))
                {
                    if (test.Attribute("result")?.Value == "Failed")
                    {
                        Debug.Log($"Failed: {test.Attribute("fullname")?.Value}");
                    }
                }

                Debug.Log(run.Attribute("result")?.Value == "Passed" ? "Safe to commit." : "Don't commit: fix the failure first.");
                """",
                """
                This prints:

                ```text
                2 of 3 passed.
                Failed: DamageTests.A_hit_always_does_at_least_1
                Don't commit: fix the failure first.
                ```

                A shortened copy of the kind of file -testResults writes, for the first example's three tests: Unity's has more attributes, and more levels of test-suite. XDocument (lesson 4.8.10) reads it. The test-run element's attributes give the counts; Descendants finds every test-case element, however deep, and each has its full name and its result. The last line is the whole habit in one ?: the run passed, or it didn't.

                **Try this:** change the second test-case's result to Passed, and the test-run's result to Passed, its passed to 3 and its failed to 0. It says `3 of 3 passed.` and `Safe to commit.`
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """"
                using System.Xml.Linq;
                using Sharpen.Engine;

                string results = """
                    <test-run result="Passed" total="14" passed="14" failed="0">
                    </test-run>
                    """;

                XElement run = XDocument.Parse(results).Root!;
                Debug.Log(run.Attribute("failed")?.Value == "0" ? "Commit." : "Fix it first.");
                """",
                "What does this log?",
                ["Commit.", "Fix it first.", "14", "Nothing: the file has no test-case elements"],
                0,
                "The failed attribute is 0, so every test passed. Attribute reads an attribute of the element whether or not it has anything inside it."),
            new PredictQuestion(
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class HealingTests
                {
                    [Test]
                    public void A_rest_restores_a_quarter()
                    {
                        Assert.That(Healing.AfterRest(30, 60), Is.EqualTo(45));
                    }

                    [Test]
                    public void A_rest_restores_a_third()
                    {
                        Assert.That(Healing.AfterRest(30, 60), Is.EqualTo(50));
                    }
                }

                namespace Emberfall.Rules
                {
                    public static class Healing
                    {
                        // Changed today: a rest gives back a third.
                        public static int AfterRest(int health, int max) => Math.Min(max, health + max / 3);
                    }
                }
                """,
                "Before committing the change, you run every test. What does the report say?",
                ["The new test passes and the old one fails: the two disagree about how much a rest gives back", "Both pass", "Both fail", "Only the new test runs"],
                0,
                "A third of 60 is 20, so 30 becomes 50. The old test still expects a quarter. Decide which rule Emberfall wants, then fix the other test, before committing."),
        ],
        Exercises = [],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.11.8.pc1",
                Title = "Everything, before every commit",
                Steps = """
                    1. Open Practice and the Test Runner. Click EditMode, then Run All. Click PlayMode, then Run All.
                    2. Open Assets/Scripts/Rules/Damage. In Hit, change `Math.Max(1, attack - armour)` to `Math.Max(0, attack - armour)`, as if you meant armour to stop weak blows. Save, and switch to Unity.
                    3. Click EditMode, then Run All, and click each red cross to read why it failed.
                    4. Put the 1 back, save, and click Run All in both tabs again.
                    """,
                Expected = """
                    In step 1, every test in both tabs has a green tick. In step 3, two cases fail, `Hit_takes_off_the_armour_but_does_at_least_1(2,5,1)` and `Hit_takes_off_the_armour_but_does_at_least_1(6,6,1)`, each with `Expected: 1` and `But was:  0`, while every other test still passes. That's the change you'd have committed had you only run one test. In step 4, everything is green again.
                    """,
                Troubleshooting = """
                    - Nothing fails in step 3: the change isn't saved, or Unity hasn't compiled it. Save, switch to Unity, wait, and run again.
                    - Many more tests fail: something else changed in Damage.cs. Compare it with lesson 5.10.5's, and change only the 1.
                    - The PlayMode tab lists nothing: Emberfall.PlayTests and FirebrandTests are lesson 5.11.6's. Do its PC tasks first.
                    """,
            },
            new PcTask
            {
                Id = "5.11.8.pc2",
                Title = "Find Unity.exe and your project",
                Steps = """
                    1. Open Unity Hub, click Installs, and note the version Practice uses, such as 6000.3.2f1.
                    2. In File Explorer, open `C:\Program Files\Unity\Hub\Editor`, then the folder with that version's name, then Editor. Find Unity.exe.
                    3. Open Practice's own folder, the one holding Assets. Click File Explorer's address bar, and note the path it shows, such as `C:\Users\Ayla\Documents\Practice`.
                    4. Open `C:\` in File Explorer. If there's no folder called temp, right-click an empty space, choose New > Folder, and name it temp.
                    """,
                Expected = """
                    You have two paths written down: Unity.exe's, such as `C:\Program Files\Unity\Hub\Editor\6000.3.2f1\Editor\Unity.exe`, and Practice's. There's a folder called temp at the top of C:, where the test results will go.
                    """,
                Troubleshooting = """
                    - There's no Hub folder in Program Files: Unity was installed somewhere else. In Unity Hub's Installs, open the menu beside the version (a gear or three dots) and choose Show in Explorer.
                    - Windows says you need permission to make a folder in C:: make it in your own Documents folder instead, and use that path in place of C:/temp in the next tasks.
                    """,
            },
            new PcTask
            {
                Id = "5.11.8.pc3",
                Title = "The Edit mode tests, from Git Bash",
                Steps = """
                    1. Close Unity completely: Practice can't be open while the command runs.
                    2. In File Explorer, open Practice's folder, right-click an empty space and choose Open Git Bash here.
                    3. Type the command below on one line, with your version in place of 6000.3.2f1 and your path to Practice in place of `C:/Users/Ayla/Documents/Practice`, written with `/`. Press Enter, and wait for the $ prompt to come back. Unity has to open the project first, so it can take a minute or two.
                    4. Open `C:\temp\edit-results.xml` in Notepad, and find the line that starts `<test-run`.

                    ```text
                    "/c/Program Files/Unity/Hub/Editor/6000.3.2f1/Editor/Unity.exe" -runTests -batchmode -projectPath "C:/Users/Ayla/Documents/Practice" -testPlatform EditMode -testResults "C:/temp/edit-results.xml"
                    ```
                    """,
                Expected = """
                    The prompt comes back after a while. edit-results.xml is in C:\temp. Its test-run line says `result="Passed"`, with `total` and `passed` the same as the number of Edit mode tests the Test Runner listed, and `failed="0"`. Further down, each test has a test-case element, such as one whose name is `A_wick_burns_out_when_its_time_is_up`.
                    """,
                Troubleshooting = """
                    - `No such file or directory`: the path to Unity.exe is wrong. Check the version in it against the folder's name, and keep the quotes.
                    - The command ends at once and there's no results file: Practice was still open in Unity, or a script has a compiler error. Close Unity, or open Practice, fix the red error, close it again, and rerun.
                    - Git Bash shows a `>` and waits: a quote is missing. Press Ctrl+C, and type the command again.
                    """,
            },
            new PcTask
            {
                Id = "5.11.8.pc4",
                Title = "The Play mode tests, too",
                Steps = """
                    1. In the same Git Bash, run the same command with two changes: `-testPlatform PlayMode`, and `"C:/temp/play-results.xml"` after -testResults. Press the up arrow to bring the last command back, and edit it.
                    2. When the prompt comes back, open `C:\temp\play-results.xml` in Notepad and find `<test-run`.

                    ```text
                    "/c/Program Files/Unity/Hub/Editor/6000.3.2f1/Editor/Unity.exe" -runTests -batchmode -projectPath "C:/Users/Ayla/Documents/Practice" -testPlatform PlayMode -testResults "C:/temp/play-results.xml"
                    ```
                    """,
                Expected = """
                    play-results.xml says `result="Passed"`, `total="2"`, `passed="2"` and `failed="0"`: FirebrandTests' two tests, played by Unity with nobody watching. Between the two files, every test in Practice has run.
                    """,
                Troubleshooting = """
                    - total is 0: Emberfall.PlayTests has no tests, or isn't set to Any Platform. Open Practice and check, as in lesson 5.11.6.
                    - The run takes much longer than the Edit mode one: that's expected. Play mode tests wait for real frames.
                    """,
            },
            new PcTask
            {
                Id = "5.11.8.pc5",
                Title = "A run that fails",
                Steps = """
                    1. With Unity still closed, open Practice's Assets/Scripts/Rules/Damage.cs in your code editor, and make step 2 of the first task's change again: `Math.Max(0, attack - armour)`. Save.
                    2. Run the Edit mode command again, and open edit-results.xml when the prompt comes back.
                    3. Put the 1 back, save, run the command once more, and look again.
                    """,
                Expected = """
                    After step 2, the test-run line says `result="Failed"` and `failed="2"`, and two test-case elements say `result="Failed"`: the two cases of Hit_takes_off_the_armour_but_does_at_least_1 from the first task. After step 3, it says `result="Passed"` and `failed="0"` again. This is the check to run before every commit, without even opening Unity.
                    """,
                Troubleshooting = """
                    - The file still says Passed after step 2: the change isn't saved, or Notepad still shows the old file. Notepad doesn't reload a file by itself: close it and open the file again.
                    - The file didn't change at all: the scripts didn't compile, so no tests ran. Open Practice, read the red error in the Console window, fix it, close Unity, and run the command again.
                    """,
            },
        ],
        DebugDrills = [],
        Quiz =
        [
            new QuizQuestion(
                "When should you run all of Emberfall's tests?",
                null,
                ["Before every commit, in both the EditMode and PlayMode tabs", "Once, when the game is finished", "Only after a test has failed", "Only the new test, after each change"],
                0,
                "Then every commit is a version in which every test passed, and a failure always points at uncommitted changes."),
            new QuizQuestion(
                "Why must the Editor be closed before running the tests from the command line?",
                null,
                ["Only one Unity can open a project at a time", "The command line is faster than the Editor", "Batch mode deletes the Editor's settings", "The tests would run twice"],
                0,
                "Unity's manual says a project can't be opened in batch mode while the Editor has it open."),
            new QuizQuestion(
                "What does -testPlatform PlayMode do?",
                null,
                ["Runs the Play mode tests, as the PlayMode tab's Run All would", "Plays the game in a window", "Runs the tests on a phone", "Builds the game for every platform"],
                0,
                "EditMode or PlayMode match the Test Runner's two tabs. Without -testPlatform, Unity runs the Edit mode tests."),
            new QuizQuestion(
                "Why not add -quit to the command?",
                null,
                ["Unity's manual says it isn't supported while tests are running; Unity closes by itself when the run ends", "It deletes the results file", "It skips the Play mode tests", "It makes the tests pass"],
                0,
                "The test run ends Unity when it's done, after writing the results file."),
            new QuizQuestion(
                "A test fails just before a commit. What do you do?",
                null,
                ["Don't commit: find whether the rule or the test is wrong, fix it, and run everything again", "Commit, and fix it later", "Delete the test", "Change the expected value to what the code gives"],
                0,
                "A failing test is a stop sign. Changing a test to match the code without working the answer out by hand only hides the bug."),
        ],
        RecapCards =
        [
            new RecapCard("5.11.8.c1", "What's the testing habit before every commit?", "Run every test, in both the EditMode and PlayMode tabs, and commit only when every one passes."),
            new RecapCard("5.11.8.c2", "How do you run Unity's tests from the command line?", "Close the Editor, then run Unity.exe with -runTests -batchmode -projectPath \"...\" -testPlatform EditMode (or PlayMode) -testResults \"...\"."),
            new RecapCard("5.11.8.c3", "What is batch mode?", "Running Unity from a command with no one at the keyboard, so it does its job, such as running the tests, without waiting for clicks."),
            new RecapCard("5.11.8.c4", "How do you tell whether a command-line run passed?", "Open the -testResults file: its test-run element says result=\"Passed\" or \"Failed\", with total, passed and failed counts."),
        ],
    };

    private static LessonContent ProjectTestsForEmberfallsRules() => new()
    {
        LessonId = "5.11.9",
        Concept = """
            **What you'll build:** tests for Emberfall's rules, in Unity, all passing, and committed. The rules you moved in unit 5.10, Damage, Fighter, GameLog and the save, get Edit mode tests. The sparring match becomes a humble script: its rounds move into a new rule, Bout, with tests of its own, and one Play mode test checks that the script fights a round a second and ends with a winner. On your phone you build the tests a fixture at a time. At your PC you give Emberfall its two test assemblies, add the tests, make the match humble, run every test from the Test Runner and from the command line, and commit.

            **A sample run:** the finished file's report.

            ```text
            Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)
            Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)
            Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
            Passed: DamageTests.A_critical_does_double
            Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
            Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
            Passed: DamageTests.A_negative_attack_is_refused
            Passed: FighterTests.A_blow_goes_through_the_armour
            Passed: FighterTests.A_critical_blow_does_double
            Passed: FighterTests.A_fighter_at_0_health_is_down
            Passed: GameLogTests.An_info_line_has_its_level_name_and_values
            Passed: GameLogTests.Lines_below_the_minimum_are_skipped
            Passed: GameLogTests.A_warning_gets_through_an_info_minimum
            Passed: SaveTextTests.A_save_comes_back_as_it_was
            Passed: SaveTextTests.An_unknown_version_is_refused
            Passed: SaveTextTests.A_save_written_to_a_file_reads_back
            Passed: BoutTests.The_first_round_is_a_blow_each_way
            Passed: BoutTests.A_downed_foe_strikes_no_blow
            Passed: BoutTests.Ayla_wins_in_3_rounds_with_44_health
            Passed: SparringMatchTests.One_round_is_fought_each_second
            Passed: SparringMatchTests.Ayla_wins_the_match
            ```

            That's nineteen Edit mode tests and two Play mode tests. In Unity, the nineteen go in Emberfall.Tests, and the two in Emberfall.PlayTests.

            **The plan:**

            1. Damage's tests: cases for Hit and Resist, a critical, and a refused attack.
            2. Fighter's tests, with a fresh rat from [SetUp] for each.
            3. GameLog's tests, with a fake list that catches its lines.
            4. The save's tests: text there and back, an unknown version, and a real file, deleted in [TearDown].
            5. The match as a rule: Bout, and its tests.
            6. The humble match: SparringMatch asks Bout for everything, and a Play mode test watches it.

            Each step starts from your code for the step before, with the comment `// Emberfall: tests for the rules` at the top. Steps 1 to 5 never mention the engine: they're Edit mode tests of rules with no Unity in them. Step 6 brings the engine in, for the script and its Play mode test. Then the PC tasks put the same files into Emberfall, run every test, and commit.
            """,
        UnderTheHood = """
            **Start from a test list.** Before writing a test, list what each rule promises, as lesson 4.5.6 did: a hit takes off the armour but always does at least 1; a critical doubles; resistance rounds down; bad values are refused. Each promise becomes a test, or a case of one.

            **Test what's there before changing it.** Steps 1 to 4 test the rules exactly as unit 5.10 moved them, and change nothing. Only then does step 5 change the design, pulling the rounds out of the script into Bout, while every earlier test still runs after each change. Changing code with tests already watching it is the safe way to change anything.

            **Make the script humble last.** Once Bout's tests pass, SparringMatch has nothing left to decide: it paces the rounds and shows what Bout says. One Play mode test is enough for that.

            **Run everything, every step.** Each step's report holds every test so far, so a new step that breaks an old test shows up straight away, in the same report. At the PC, it's the habit from lesson 5.11.8: both tabs, then the command line, then the commit.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller suite: the night watch",
                """
                using System.Collections;
                using NUnit.Framework;
                using Sharpen.Engine;
                using Sharpen.Engine.TestTools;
                using Emberfall.Rules;

                public class WatchTests
                {
                    private List<string> _lines = null!;
                    private Watch _watch = null!;

                    [SetUp]
                    public void PostTheWatch()
                    {
                        _lines = new List<string>();
                        _watch = new Watch(3, line => _lines.Add(line));
                    }

                    [Test]
                    public void Each_hour_is_reported()
                    {
                        _watch.PassHour();

                        Assert.That(_lines[0], Is.EqualTo("Hour 1 of 3: all quiet."));
                    }

                    [Test]
                    public void The_watch_ends_after_its_hours()
                    {
                        _watch.PassHour();
                        _watch.PassHour();
                        _watch.PassHour();

                        Assert.That(_watch.IsOver, Is.True);
                    }
                }

                public class NightWatchTests
                {
                    private NightWatch _nightWatch = null!;

                    [SetUp]
                    public void ClimbTheTower()
                    {
                        _nightWatch = new GameObject("Watchtower").AddComponent<NightWatch>();
                    }

                    [TearDown]
                    public void LeaveTheTower()
                    {
                        if (_nightWatch != null)
                        {
                            Object.Destroy(_nightWatch.gameObject);
                        }
                    }

                    [UnityTest]
                    public IEnumerator The_watch_is_over_by_dawn()
                    {
                        yield return new WaitForSeconds(4f);

                        Assert.That(_nightWatch.Watch.IsOver, Is.True);
                    }
                }

                public class NightWatch : MonoBehaviour
                {
                    public Watch Watch { get; } = new Watch(3, line => Debug.Log(line));

                    IEnumerator Start()
                    {
                        while (!Watch.IsOver)
                        {
                            Watch.PassHour();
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
                The report:

                ```text
                Passed: WatchTests.Each_hour_is_reported
                Passed: WatchTests.The_watch_ends_after_its_hours
                Passed: NightWatchTests.The_watch_is_over_by_dawn
                ```

                The project's shape in miniature, on lesson 5.10.6's night watch. The rule, Watch, gets Edit mode tests, with a fake list catching what it reports. The script, NightWatch, is humble: its coroutine passes the hours and waits, and it hands its Watch a lambda that logs. One Play mode test checks the pacing: after four seconds of game time, the three-hour watch is over. The property `Watch` has the same name as its type, which C# allows; the project's `Bout Bout` does the same.

                **Try this:** make the Play mode test wait 1.5 seconds instead. It fails: only two hours have passed. The rule is fine; the script paces it a second at a time, and the test looked too soon.
                """),
            new WorkedExample(
                "A test first, then the fix",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class InnTests
                {
                    [TestCase("Ayla", 3, "Ayla stays 3 nights for 3 gold.")]
                    [TestCase("Ayla", 1, "Ayla stays 1 night for 1 gold.")]
                    [TestCase("Brom", 0, "Brom doesn't stay.")]
                    public void A_stay_is_described_and_priced(string hero, int nights, string expected)
                    {
                        Inn inn = new Inn(1);

                        Assert.That(inn.Stay(hero, nights), Is.EqualTo(expected));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class Inn
                    {
                        private readonly int _pricePerNight;

                        public Inn(int pricePerNight)
                        {
                            _pricePerNight = pricePerNight;
                        }

                        public string Stay(string hero, int nights)
                        {
                            if (nights <= 0)
                            {
                                return $"{hero} doesn't stay.";
                            }

                            string word = nights == 1 ? "night" : "nights";
                            return $"{hero} stays {nights} {word} for {nights * _pricePerNight} gold.";
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: InnTests.A_stay_is_described_and_priced("Ayla", 3, "Ayla stays 3 nights for 3 gold.")
                Passed: InnTests.A_stay_is_described_and_priced("Ayla", 1, "Ayla stays 1 night for 1 gold.")
                Passed: InnTests.A_stay_is_described_and_priced("Brom", 0, "Brom doesn't stay.")
                ```

                Lesson 5.10.6 ended its inn with a rule worth fixing: one night came out as `1 nights`. Here, the case for one night was written first, and failed, which proved the bug. Then the fix, a word chosen with ?:, made it pass. The case stays in the suite as a regression test (lesson 4.4.9): if anyone ever breaks it again, it fails again. Steps 1 to 4 of the project work the same way, starting from rules that already exist.

                **Try this:** give back `nights` alone, without the word, as the old rule did. Only the one-night case fails.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                Bout bout = new Bout(new Fighter("Ayla", 50, 3, 0), 11, new Fighter("Cellar Rat", 20, 1, 0), 6);
                while (!bout.IsOver)
                {
                    bout.FightRound();
                }

                Console.WriteLine($"Round {bout.Round}: Ayla has {bout.Hero.Health} health.");

                // Damage, Fighter and Bout as in step 5.
                """,
                "This rat has only 20 health. What does it print?",
                ["Round 2: Ayla has 47 health.", "Round 3: Ayla has 44 health.", "Round 2: Ayla has 44 health.", "Round 1: Ayla has 47 health."],
                0,
                "Two blows of 10 take the rat's 20 by round 2, before any critical. Ayla takes 3 in round 1, but a downed foe strikes no blow, so round 2 costs her nothing."),
            new PredictQuestion(
                """
                [UnityTest]
                public IEnumerator Two_rounds_by_one_and_a_half_seconds()
                {
                    yield return new WaitForSeconds(1.5f);

                    Assert.That(_match.Bout.Round, Is.EqualTo(2));
                }

                // In step 6's SparringMatchTests, where SetUp makes the match.
                """,
                "Does this test pass?",
                ["Yes: round 1 is fought at once, round 2 a second later, and round 3 not until two seconds", "No: only one round is fought in the first two seconds", "No: rounds are only counted once the match is over", "Yes, but only because it waits exactly on a round"],
                0,
                "The match fights a round, then waits a second. Half a second either side of round 2 is a safe margin."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.11.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: Damage's tests",
                Prompt = """
                    Start the project from an empty file, with `// Emberfall: tests for the rules` at the top, then `using NUnit.Framework;` and `using Emberfall.Rules;`. In namespace Emberfall.Rules, write lesson 5.10.5's whole Damage: Hit, with its two checks written by hand, Critical, and Resist, with its check. Then the test fixture `DamageTests`, with four tests, in this order:

                    - `Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)`, with three cases: Ayla's 11 through the rat's 1 armour, the rat's 6 through Ayla's 3, and 2 through 5.
                    - `A_critical_does_double`, for a critical 10.
                    - `Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)`, with 20 against 25 percent, and 15 against 50.
                    - `A_negative_attack_is_refused`, which checks the exception's ParamName is `"attack"`.

                    There's no engine: these are Edit mode tests. The report:

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.A_critical_does_double
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.A_negative_attack_is_refused
                    ```
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)\nPassed: DamageTests.A_critical_does_double\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)\nPassed: DamageTests.A_negative_attack_is_refused",
                MustContain = ["// Emberfall: tests for the rules", "using NUnit.Framework;", "[TestCase(11, 1, 10)]", "Assert.Throws<ArgumentOutOfRangeException>(", "throw new ArgumentOutOfRangeException(nameof(percent));"],
                MustNotContain = ["Sharpen.Engine", "ThrowIfNegative"],
                Hint = "The cases come straight from the report's brackets, in the parameters' order. Assert.Throws gives back the exception it caught, so its ParamName can be checked with Assert.That.",
                Solution = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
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
                Id = "5.11.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: Fighter's tests",
                Prompt = """
                    Add lesson 5.10.5's Fighter to the rules: an ordinary constructor taking a name, the most health, armour and resistance; Name; Health, with a private set; IsDown; and `TakeBlow(int attack, bool critical)`, which gives back a line such as `Cellar Rat takes 10 damage.`. Then `FighterTests`, under DamageTests, with a fresh Cellar Rat (40 health, 1 armour, no resistance) made in a [SetUp] method called `MeetTheCellarRat`, and three tests:

                    - `A_blow_goes_through_the_armour`: a blow of 11 says `Cellar Rat takes 10 damage.` and leaves 30 health.
                    - `A_critical_blow_does_double`: a critical 11 leaves 20.
                    - `A_fighter_at_0_health_is_down`: a blow of 50 leaves 0 health, and the rat down.

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.A_critical_does_double
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.A_negative_attack_is_refused
                    Passed: FighterTests.A_blow_goes_through_the_armour
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.A_fighter_at_0_health_is_down
                    ```
                    """,
                StarterCode = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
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
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)\nPassed: DamageTests.A_critical_does_double\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)\nPassed: DamageTests.A_negative_attack_is_refused\nPassed: FighterTests.A_blow_goes_through_the_armour\nPassed: FighterTests.A_critical_blow_does_double\nPassed: FighterTests.A_fighter_at_0_health_is_down",
                MustContain = ["// Emberfall: tests for the rules", "[SetUp]", "public void MeetTheCellarRat()", "private Fighter _rat = null!;", "Is.EqualTo(\"Cellar Rat takes 10 damage.\")"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Fighter goes in namespace Emberfall.Rules, beside Damage. The fixture's field starts as `= null!`, and SetUp gives it a new rat before every test, so no test sees another's blows.",
                Solution = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }

                    public class FighterTests
                    {
                        private Fighter _rat = null!;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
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
            },
            new Exercise
            {
                Id = "5.11.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the log's tests",
                Prompt = """
                    Add LogLevel and GameLog to the rules, as lesson 5.10.5 has them. `GameLogTests` catches the log's lines with a fake: a [SetUp] method called `StartAnEmptyLog` makes a new `List<string>` and a GameLog at Info that adds each line to it. Three tests:

                    - `An_info_line_has_its_level_name_and_values`: Info `match.started` with the hero Ayla and the foe Cellar Rat writes `[Info] match.started hero=Ayla foe=Cellar Rat`.
                    - `Lines_below_the_minimum_are_skipped`: a Debug line writes nothing.
                    - `A_warning_gets_through_an_info_minimum`: Warning `health.low` with a health of 8 writes `[Warning] health.low health=8`.

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.A_critical_does_double
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.A_negative_attack_is_refused
                    Passed: FighterTests.A_blow_goes_through_the_armour
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.A_fighter_at_0_health_is_down
                    Passed: GameLogTests.An_info_line_has_its_level_name_and_values
                    Passed: GameLogTests.Lines_below_the_minimum_are_skipped
                    Passed: GameLogTests.A_warning_gets_through_an_info_minimum
                    ```
                    """,
                StarterCode = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }

                    public class FighterTests
                    {
                        private Fighter _rat = null!;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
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
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)\nPassed: DamageTests.A_critical_does_double\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)\nPassed: DamageTests.A_negative_attack_is_refused\nPassed: FighterTests.A_blow_goes_through_the_armour\nPassed: FighterTests.A_critical_blow_does_double\nPassed: FighterTests.A_fighter_at_0_health_is_down\nPassed: GameLogTests.An_info_line_has_its_level_name_and_values\nPassed: GameLogTests.Lines_below_the_minimum_are_skipped\nPassed: GameLogTests.A_warning_gets_through_an_info_minimum",
                MustContain = ["// Emberfall: tests for the rules", "public void StartAnEmptyLog()", "line => _lines.Add(line)", "Is.EqualTo(\"[Info] match.started hero=Ayla foe=Cellar Rat\")", "Is.EqualTo(\"[Warning] health.low health=8\")"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Both the list and the log are fields filled in SetUp, so every test starts with an empty list. The Debug test checks that _lines.Count is 0.",
                Solution = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }

                    public class FighterTests
                    {
                        private Fighter _rat = null!;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
                        }
                    }

                    public class GameLogTests
                    {
                        private List<string> _lines = null!;
                        private GameLog _log = null!;

                        [SetUp]
                        public void StartAnEmptyLog()
                        {
                            _lines = new List<string>();
                            _log = new GameLog(line => _lines.Add(line), LogLevel.Info);
                        }

                        [Test]
                        public void An_info_line_has_its_level_name_and_values()
                        {
                            _log.Info("match.started", ("hero", "Ayla"), ("foe", "Cellar Rat"));

                            Assert.That(_lines[0], Is.EqualTo("[Info] match.started hero=Ayla foe=Cellar Rat"));
                        }

                        [Test]
                        public void Lines_below_the_minimum_are_skipped()
                        {
                            _log.Debug("torches.checked", ("count", 3));

                            Assert.That(_lines.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_warning_gets_through_an_info_minimum()
                        {
                            _log.Warning("health.low", ("health", 8));

                            Assert.That(_lines[0], Is.EqualTo("[Warning] health.low health=8"));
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
                Id = "5.11.9.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the save's tests",
                Prompt = """
                    Add SaveGame and SaveText to the rules, as lesson 5.10.5 has them. `SaveTextTests` keeps `private const string SaveFile = "test-save.txt";` and deletes that file in a [TearDown] method called `DeleteTheSave`. Three tests:

                    - `A_save_comes_back_as_it_was`: Ayla, level 1, 17 gold, written as text and read back, keeps all three values.
                    - `An_unknown_version_is_refused`: reading `"version=2\nname=Ayla\nlevel=1\ngold=17"` throws a FormatException whose Message is `Unknown save version: 2.`
                    - `A_save_written_to_a_file_reads_back`: the same save, written to SaveFile with File.WriteAllText and read back with File.ReadAllText, has 17 gold.

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.A_critical_does_double
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.A_negative_attack_is_refused
                    Passed: FighterTests.A_blow_goes_through_the_armour
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.A_fighter_at_0_health_is_down
                    Passed: GameLogTests.An_info_line_has_its_level_name_and_values
                    Passed: GameLogTests.Lines_below_the_minimum_are_skipped
                    Passed: GameLogTests.A_warning_gets_through_an_info_minimum
                    Passed: SaveTextTests.A_save_comes_back_as_it_was
                    Passed: SaveTextTests.An_unknown_version_is_refused
                    Passed: SaveTextTests.A_save_written_to_a_file_reads_back
                    ```
                    """,
                StarterCode = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }

                    public class FighterTests
                    {
                        private Fighter _rat = null!;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
                        }
                    }

                    public class GameLogTests
                    {
                        private List<string> _lines = null!;
                        private GameLog _log = null!;

                        [SetUp]
                        public void StartAnEmptyLog()
                        {
                            _lines = new List<string>();
                            _log = new GameLog(line => _lines.Add(line), LogLevel.Info);
                        }

                        [Test]
                        public void An_info_line_has_its_level_name_and_values()
                        {
                            _log.Info("match.started", ("hero", "Ayla"), ("foe", "Cellar Rat"));

                            Assert.That(_lines[0], Is.EqualTo("[Info] match.started hero=Ayla foe=Cellar Rat"));
                        }

                        [Test]
                        public void Lines_below_the_minimum_are_skipped()
                        {
                            _log.Debug("torches.checked", ("count", 3));

                            Assert.That(_lines.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_warning_gets_through_an_info_minimum()
                        {
                            _log.Warning("health.low", ("health", 8));

                            Assert.That(_lines[0], Is.EqualTo("[Warning] health.low health=8"));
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
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)\nPassed: DamageTests.A_critical_does_double\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)\nPassed: DamageTests.A_negative_attack_is_refused\nPassed: FighterTests.A_blow_goes_through_the_armour\nPassed: FighterTests.A_critical_blow_does_double\nPassed: FighterTests.A_fighter_at_0_health_is_down\nPassed: GameLogTests.An_info_line_has_its_level_name_and_values\nPassed: GameLogTests.Lines_below_the_minimum_are_skipped\nPassed: GameLogTests.A_warning_gets_through_an_info_minimum\nPassed: SaveTextTests.A_save_comes_back_as_it_was\nPassed: SaveTextTests.An_unknown_version_is_refused\nPassed: SaveTextTests.A_save_written_to_a_file_reads_back",
                MustContain = ["// Emberfall: tests for the rules", "[TearDown]", "public void DeleteTheSave()", "File.Delete(SaveFile);", "Assert.Throws<FormatException>(", "File.WriteAllText(SaveFile,"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "TearDown runs after every test, even a failed one, so the file never outlives its test. File.Delete does nothing when there's no file, so it's safe after the two tests that never write one.",
                Solution = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }

                    public class FighterTests
                    {
                        private Fighter _rat = null!;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
                        }
                    }

                    public class GameLogTests
                    {
                        private List<string> _lines = null!;
                        private GameLog _log = null!;

                        [SetUp]
                        public void StartAnEmptyLog()
                        {
                            _lines = new List<string>();
                            _log = new GameLog(line => _lines.Add(line), LogLevel.Info);
                        }

                        [Test]
                        public void An_info_line_has_its_level_name_and_values()
                        {
                            _log.Info("match.started", ("hero", "Ayla"), ("foe", "Cellar Rat"));

                            Assert.That(_lines[0], Is.EqualTo("[Info] match.started hero=Ayla foe=Cellar Rat"));
                        }

                        [Test]
                        public void Lines_below_the_minimum_are_skipped()
                        {
                            _log.Debug("torches.checked", ("count", 3));

                            Assert.That(_lines.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_warning_gets_through_an_info_minimum()
                        {
                            _log.Warning("health.low", ("health", 8));

                            Assert.That(_lines[0], Is.EqualTo("[Warning] health.low health=8"));
                        }
                    }

                    public class SaveTextTests
                    {
                        private const string SaveFile = "test-save.txt";

                        [TearDown]
                        public void DeleteTheSave()
                        {
                            File.Delete(SaveFile);
                        }

                        [Test]
                        public void A_save_comes_back_as_it_was()
                        {
                            SaveGame loaded = SaveText.Read(SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            Assert.That(loaded.HeroName, Is.EqualTo("Ayla"));
                            Assert.That(loaded.Level, Is.EqualTo(1));
                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }

                        [Test]
                        public void An_unknown_version_is_refused()
                        {
                            FormatException ex = Assert.Throws<FormatException>(() => SaveText.Read("version=2\nname=Ayla\nlevel=1\ngold=17"));

                            Assert.That(ex.Message, Is.EqualTo("Unknown save version: 2."));
                        }

                        [Test]
                        public void A_save_written_to_a_file_reads_back()
                        {
                            File.WriteAllText(SaveFile, SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            SaveGame loaded = SaveText.Read(File.ReadAllText(SaveFile));

                            Assert.That(loaded.Gold, Is.EqualTo(17));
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
            new Exercise
            {
                Id = "5.11.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the match as a rule",
                Prompt = """
                    Lesson 5.10.6's sparring match fought its rounds inside a script, where no Edit mode test can reach. Make the fighting a rule. In namespace Emberfall.Rules, `Bout` has:

                    - a constructor taking the hero, the hero's attack, the foe and the foe's attack, keeping the attacks in readonly fields;
                    - get-only `Hero` and `Foe`, `Round` with a private set, and `IsOver`, true when either fighter is down;
                    - `public List<string> FightRound()`, which counts the round, has the foe take the hero's blow (critical every third round), then, if the foe is still standing, has the hero take the foe's, and gives back the lines TakeBlow said.

                    `BoutTests` makes a bout in a [SetUp] method called `MeetInTheSparringRing`: Ayla (50 health, 3 armour, no resistance) attacking for 11, and the Cellar Rat (40, 1 armour, none) biting for 6. Three tests:

                    - `The_first_round_is_a_blow_each_way`: two lines, `Cellar Rat takes 10 damage.` then `Ayla takes 3 damage.`
                    - `A_downed_foe_strikes_no_blow`: the third round gives back one line, and the rat is down.
                    - `Ayla_wins_in_3_rounds_with_44_health`: fight rounds in a while loop until the bout is over, then check the round and Ayla's health.

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.A_critical_does_double
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.A_negative_attack_is_refused
                    Passed: FighterTests.A_blow_goes_through_the_armour
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.A_fighter_at_0_health_is_down
                    Passed: GameLogTests.An_info_line_has_its_level_name_and_values
                    Passed: GameLogTests.Lines_below_the_minimum_are_skipped
                    Passed: GameLogTests.A_warning_gets_through_an_info_minimum
                    Passed: SaveTextTests.A_save_comes_back_as_it_was
                    Passed: SaveTextTests.An_unknown_version_is_refused
                    Passed: SaveTextTests.A_save_written_to_a_file_reads_back
                    Passed: BoutTests.The_first_round_is_a_blow_each_way
                    Passed: BoutTests.A_downed_foe_strikes_no_blow
                    Passed: BoutTests.Ayla_wins_in_3_rounds_with_44_health
                    ```
                    """,
                StarterCode = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }

                    public class FighterTests
                    {
                        private Fighter _rat = null!;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
                        }
                    }

                    public class GameLogTests
                    {
                        private List<string> _lines = null!;
                        private GameLog _log = null!;

                        [SetUp]
                        public void StartAnEmptyLog()
                        {
                            _lines = new List<string>();
                            _log = new GameLog(line => _lines.Add(line), LogLevel.Info);
                        }

                        [Test]
                        public void An_info_line_has_its_level_name_and_values()
                        {
                            _log.Info("match.started", ("hero", "Ayla"), ("foe", "Cellar Rat"));

                            Assert.That(_lines[0], Is.EqualTo("[Info] match.started hero=Ayla foe=Cellar Rat"));
                        }

                        [Test]
                        public void Lines_below_the_minimum_are_skipped()
                        {
                            _log.Debug("torches.checked", ("count", 3));

                            Assert.That(_lines.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_warning_gets_through_an_info_minimum()
                        {
                            _log.Warning("health.low", ("health", 8));

                            Assert.That(_lines[0], Is.EqualTo("[Warning] health.low health=8"));
                        }
                    }

                    public class SaveTextTests
                    {
                        private const string SaveFile = "test-save.txt";

                        [TearDown]
                        public void DeleteTheSave()
                        {
                            File.Delete(SaveFile);
                        }

                        [Test]
                        public void A_save_comes_back_as_it_was()
                        {
                            SaveGame loaded = SaveText.Read(SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            Assert.That(loaded.HeroName, Is.EqualTo("Ayla"));
                            Assert.That(loaded.Level, Is.EqualTo(1));
                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }

                        [Test]
                        public void An_unknown_version_is_refused()
                        {
                            FormatException ex = Assert.Throws<FormatException>(() => SaveText.Read("version=2\nname=Ayla\nlevel=1\ngold=17"));

                            Assert.That(ex.Message, Is.EqualTo("Unknown save version: 2."));
                        }

                        [Test]
                        public void A_save_written_to_a_file_reads_back()
                        {
                            File.WriteAllText(SaveFile, SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            SaveGame loaded = SaveText.Read(File.ReadAllText(SaveFile));

                            Assert.That(loaded.Gold, Is.EqualTo(17));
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
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)\nPassed: DamageTests.A_critical_does_double\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)\nPassed: DamageTests.A_negative_attack_is_refused\nPassed: FighterTests.A_blow_goes_through_the_armour\nPassed: FighterTests.A_critical_blow_does_double\nPassed: FighterTests.A_fighter_at_0_health_is_down\nPassed: GameLogTests.An_info_line_has_its_level_name_and_values\nPassed: GameLogTests.Lines_below_the_minimum_are_skipped\nPassed: GameLogTests.A_warning_gets_through_an_info_minimum\nPassed: SaveTextTests.A_save_comes_back_as_it_was\nPassed: SaveTextTests.An_unknown_version_is_refused\nPassed: SaveTextTests.A_save_written_to_a_file_reads_back\nPassed: BoutTests.The_first_round_is_a_blow_each_way\nPassed: BoutTests.A_downed_foe_strikes_no_blow\nPassed: BoutTests.Ayla_wins_in_3_rounds_with_44_health",
                MustContain = ["// Emberfall: tests for the rules", "class Bout", "public List<string> FightRound()", "Round % 3 == 0", "public void MeetInTheSparringRing()", "while (!_bout.IsOver)"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "FightRound starts with `Round++;`, then makes its list with the foe's line in it: `new List<string> { Foe.TakeBlow(_heroAttack, Round % 3 == 0) }`. Two hits of 10 and a critical 20 take the rat's 40.",
                Solution = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }

                    public class FighterTests
                    {
                        private Fighter _rat = null!;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
                        }
                    }

                    public class GameLogTests
                    {
                        private List<string> _lines = null!;
                        private GameLog _log = null!;

                        [SetUp]
                        public void StartAnEmptyLog()
                        {
                            _lines = new List<string>();
                            _log = new GameLog(line => _lines.Add(line), LogLevel.Info);
                        }

                        [Test]
                        public void An_info_line_has_its_level_name_and_values()
                        {
                            _log.Info("match.started", ("hero", "Ayla"), ("foe", "Cellar Rat"));

                            Assert.That(_lines[0], Is.EqualTo("[Info] match.started hero=Ayla foe=Cellar Rat"));
                        }

                        [Test]
                        public void Lines_below_the_minimum_are_skipped()
                        {
                            _log.Debug("torches.checked", ("count", 3));

                            Assert.That(_lines.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_warning_gets_through_an_info_minimum()
                        {
                            _log.Warning("health.low", ("health", 8));

                            Assert.That(_lines[0], Is.EqualTo("[Warning] health.low health=8"));
                        }
                    }

                    public class SaveTextTests
                    {
                        private const string SaveFile = "test-save.txt";

                        [TearDown]
                        public void DeleteTheSave()
                        {
                            File.Delete(SaveFile);
                        }

                        [Test]
                        public void A_save_comes_back_as_it_was()
                        {
                            SaveGame loaded = SaveText.Read(SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            Assert.That(loaded.HeroName, Is.EqualTo("Ayla"));
                            Assert.That(loaded.Level, Is.EqualTo(1));
                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }

                        [Test]
                        public void An_unknown_version_is_refused()
                        {
                            FormatException ex = Assert.Throws<FormatException>(() => SaveText.Read("version=2\nname=Ayla\nlevel=1\ngold=17"));

                            Assert.That(ex.Message, Is.EqualTo("Unknown save version: 2."));
                        }

                        [Test]
                        public void A_save_written_to_a_file_reads_back()
                        {
                            File.WriteAllText(SaveFile, SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            SaveGame loaded = SaveText.Read(File.ReadAllText(SaveFile));

                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }
                    }

                    public class BoutTests
                    {
                        private Bout _bout = null!;

                        [SetUp]
                        public void MeetInTheSparringRing()
                        {
                            _bout = new Bout(new Fighter("Ayla", 50, 3, 0), 11, new Fighter("Cellar Rat", 40, 1, 0), 6);
                        }

                        [Test]
                        public void The_first_round_is_a_blow_each_way()
                        {
                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(2));
                            Assert.That(lines[0], Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(lines[1], Is.EqualTo("Ayla takes 3 damage."));
                        }

                        [Test]
                        public void A_downed_foe_strikes_no_blow()
                        {
                            _bout.FightRound();
                            _bout.FightRound();

                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(1));
                            Assert.That(_bout.Foe.IsDown, Is.True);
                        }

                        [Test]
                        public void Ayla_wins_in_3_rounds_with_44_health()
                        {
                            while (!_bout.IsOver)
                            {
                                _bout.FightRound();
                            }

                            Assert.That(_bout.Round, Is.EqualTo(3));
                            Assert.That(_bout.Hero.Health, Is.EqualTo(44));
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

                        public class Bout
                        {
                            private readonly int _heroAttack;
                            private readonly int _foeAttack;

                            public Bout(Fighter hero, int heroAttack, Fighter foe, int foeAttack)
                            {
                                Hero = hero;
                                Foe = foe;
                                _heroAttack = heroAttack;
                                _foeAttack = foeAttack;
                            }

                            public Fighter Hero { get; }

                            public Fighter Foe { get; }

                            public int Round { get; private set; }

                            public bool IsOver => Hero.IsDown || Foe.IsDown;

                            public List<string> FightRound()
                            {
                                Round++;
                                List<string> lines = new List<string> { Foe.TakeBlow(_heroAttack, Round % 3 == 0) };
                                if (!Foe.IsDown)
                                {
                                    lines.Add(Hero.TakeBlow(_foeAttack, false));
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.11.9.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: the humble match",
                Prompt = """
                    Now the engine comes in, for the script and its Play mode test. Add `using System.Collections;`, `using Sharpen.Engine;` and `using Sharpen.Engine.TestTools;` with the other usings. Write lesson 5.10.6's SparringMatch again, as a humble script, between the tests and the rules:

                    - the same serialized fields and GameLog as before, and `public Bout Bout { get; } = new Bout(...)`, with step 5's two fighters and attacks;
                    - an `IEnumerator Start()` that logs Info `match.started` with the hero and the foe; then, while the bout isn't over, logs Info `round.started` with the round about to be fought, `Bout.Round + 1`, logs each line FightRound gives back, and waits a second; then logs Warning `match.lost` and stops, if the hero is down, or else logs `match.won` and saves, as lesson 5.10.6's did.

                    `SparringMatchTests`, under BoutTests, makes the match on a game object called `Sparring Ground` in a [SetUp] method called `OpenTheSparringGround`. A [TearDown] method called `ClearTheSparringGround` destroys that game object, if it's still there, and deletes sparring.txt. Two Play mode tests: `One_round_is_fought_each_second` (after half a second, the bout's Round is 1) and `Ayla_wins_the_match` (after 4 seconds, the bout is over and the hero isn't down). The whole report:

                    ```text
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)
                    Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)
                    Passed: DamageTests.A_critical_does_double
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)
                    Passed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)
                    Passed: DamageTests.A_negative_attack_is_refused
                    Passed: FighterTests.A_blow_goes_through_the_armour
                    Passed: FighterTests.A_critical_blow_does_double
                    Passed: FighterTests.A_fighter_at_0_health_is_down
                    Passed: GameLogTests.An_info_line_has_its_level_name_and_values
                    Passed: GameLogTests.Lines_below_the_minimum_are_skipped
                    Passed: GameLogTests.A_warning_gets_through_an_info_minimum
                    Passed: SaveTextTests.A_save_comes_back_as_it_was
                    Passed: SaveTextTests.An_unknown_version_is_refused
                    Passed: SaveTextTests.A_save_written_to_a_file_reads_back
                    Passed: BoutTests.The_first_round_is_a_blow_each_way
                    Passed: BoutTests.A_downed_foe_strikes_no_blow
                    Passed: BoutTests.Ayla_wins_in_3_rounds_with_44_health
                    Passed: SparringMatchTests.One_round_is_fought_each_second
                    Passed: SparringMatchTests.Ayla_wins_the_match
                    ```
                    """,
                StarterCode = """
                    // Emberfall: tests for the rules
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }

                    public class FighterTests
                    {
                        private Fighter _rat = null!;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
                        }
                    }

                    public class GameLogTests
                    {
                        private List<string> _lines = null!;
                        private GameLog _log = null!;

                        [SetUp]
                        public void StartAnEmptyLog()
                        {
                            _lines = new List<string>();
                            _log = new GameLog(line => _lines.Add(line), LogLevel.Info);
                        }

                        [Test]
                        public void An_info_line_has_its_level_name_and_values()
                        {
                            _log.Info("match.started", ("hero", "Ayla"), ("foe", "Cellar Rat"));

                            Assert.That(_lines[0], Is.EqualTo("[Info] match.started hero=Ayla foe=Cellar Rat"));
                        }

                        [Test]
                        public void Lines_below_the_minimum_are_skipped()
                        {
                            _log.Debug("torches.checked", ("count", 3));

                            Assert.That(_lines.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_warning_gets_through_an_info_minimum()
                        {
                            _log.Warning("health.low", ("health", 8));

                            Assert.That(_lines[0], Is.EqualTo("[Warning] health.low health=8"));
                        }
                    }

                    public class SaveTextTests
                    {
                        private const string SaveFile = "test-save.txt";

                        [TearDown]
                        public void DeleteTheSave()
                        {
                            File.Delete(SaveFile);
                        }

                        [Test]
                        public void A_save_comes_back_as_it_was()
                        {
                            SaveGame loaded = SaveText.Read(SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            Assert.That(loaded.HeroName, Is.EqualTo("Ayla"));
                            Assert.That(loaded.Level, Is.EqualTo(1));
                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }

                        [Test]
                        public void An_unknown_version_is_refused()
                        {
                            FormatException ex = Assert.Throws<FormatException>(() => SaveText.Read("version=2\nname=Ayla\nlevel=1\ngold=17"));

                            Assert.That(ex.Message, Is.EqualTo("Unknown save version: 2."));
                        }

                        [Test]
                        public void A_save_written_to_a_file_reads_back()
                        {
                            File.WriteAllText(SaveFile, SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            SaveGame loaded = SaveText.Read(File.ReadAllText(SaveFile));

                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }
                    }

                    public class BoutTests
                    {
                        private Bout _bout = null!;

                        [SetUp]
                        public void MeetInTheSparringRing()
                        {
                            _bout = new Bout(new Fighter("Ayla", 50, 3, 0), 11, new Fighter("Cellar Rat", 40, 1, 0), 6);
                        }

                        [Test]
                        public void The_first_round_is_a_blow_each_way()
                        {
                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(2));
                            Assert.That(lines[0], Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(lines[1], Is.EqualTo("Ayla takes 3 damage."));
                        }

                        [Test]
                        public void A_downed_foe_strikes_no_blow()
                        {
                            _bout.FightRound();
                            _bout.FightRound();

                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(1));
                            Assert.That(_bout.Foe.IsDown, Is.True);
                        }

                        [Test]
                        public void Ayla_wins_in_3_rounds_with_44_health()
                        {
                            while (!_bout.IsOver)
                            {
                                _bout.FightRound();
                            }

                            Assert.That(_bout.Round, Is.EqualTo(3));
                            Assert.That(_bout.Hero.Health, Is.EqualTo(44));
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

                        public class Bout
                        {
                            private readonly int _heroAttack;
                            private readonly int _foeAttack;

                            public Bout(Fighter hero, int heroAttack, Fighter foe, int foeAttack)
                            {
                                Hero = hero;
                                Foe = foe;
                                _heroAttack = heroAttack;
                                _foeAttack = foeAttack;
                            }

                            public Fighter Hero { get; }

                            public Fighter Foe { get; }

                            public int Round { get; private set; }

                            public bool IsOver => Hero.IsDown || Foe.IsDown;

                            public List<string> FightRound()
                            {
                                Round++;
                                List<string> lines = new List<string> { Foe.TakeBlow(_heroAttack, Round % 3 == 0) };
                                if (!Foe.IsDown)
                                {
                                    lines.Add(Hero.TakeBlow(_foeAttack, false));
                                }

                                return lines;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(11, 1, 10)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(6, 3, 3)\nPassed: DamageTests.Hit_takes_off_the_armour_but_does_at_least_1(2, 5, 1)\nPassed: DamageTests.A_critical_does_double\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(20, 25, 15)\nPassed: DamageTests.Resistance_takes_off_its_share_rounded_down(15, 50, 7)\nPassed: DamageTests.A_negative_attack_is_refused\nPassed: FighterTests.A_blow_goes_through_the_armour\nPassed: FighterTests.A_critical_blow_does_double\nPassed: FighterTests.A_fighter_at_0_health_is_down\nPassed: GameLogTests.An_info_line_has_its_level_name_and_values\nPassed: GameLogTests.Lines_below_the_minimum_are_skipped\nPassed: GameLogTests.A_warning_gets_through_an_info_minimum\nPassed: SaveTextTests.A_save_comes_back_as_it_was\nPassed: SaveTextTests.An_unknown_version_is_refused\nPassed: SaveTextTests.A_save_written_to_a_file_reads_back\nPassed: BoutTests.The_first_round_is_a_blow_each_way\nPassed: BoutTests.A_downed_foe_strikes_no_blow\nPassed: BoutTests.Ayla_wins_in_3_rounds_with_44_health\nPassed: SparringMatchTests.One_round_is_fought_each_second\nPassed: SparringMatchTests.Ayla_wins_the_match",
                MustContain = ["// Emberfall: tests for the rules", "using Sharpen.Engine.TestTools;", "public Bout Bout { get; } = new Bout(", "[UnityTest]", "new WaitForSeconds(0.5f)", "Object.Destroy(_match.gameObject);", "File.Delete(\"sparring.txt\");"],
                MustNotContain = ["int round = 0;"],
                Hint = "The script keeps no round count and no fighters of its own: everything it logs, it asks Bout. In TearDown, check `_match != null` before destroying, as lesson 5.11.6's tests did.",
                Solution = """
                    // Emberfall: tests for the rules
                    using System.Collections;
                    using NUnit.Framework;
                    using Sharpen.Engine;
                    using Sharpen.Engine.TestTools;
                    using Emberfall.Rules;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }

                    public class FighterTests
                    {
                        private Fighter _rat = null!;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
                        }
                    }

                    public class GameLogTests
                    {
                        private List<string> _lines = null!;
                        private GameLog _log = null!;

                        [SetUp]
                        public void StartAnEmptyLog()
                        {
                            _lines = new List<string>();
                            _log = new GameLog(line => _lines.Add(line), LogLevel.Info);
                        }

                        [Test]
                        public void An_info_line_has_its_level_name_and_values()
                        {
                            _log.Info("match.started", ("hero", "Ayla"), ("foe", "Cellar Rat"));

                            Assert.That(_lines[0], Is.EqualTo("[Info] match.started hero=Ayla foe=Cellar Rat"));
                        }

                        [Test]
                        public void Lines_below_the_minimum_are_skipped()
                        {
                            _log.Debug("torches.checked", ("count", 3));

                            Assert.That(_lines.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_warning_gets_through_an_info_minimum()
                        {
                            _log.Warning("health.low", ("health", 8));

                            Assert.That(_lines[0], Is.EqualTo("[Warning] health.low health=8"));
                        }
                    }

                    public class SaveTextTests
                    {
                        private const string SaveFile = "test-save.txt";

                        [TearDown]
                        public void DeleteTheSave()
                        {
                            File.Delete(SaveFile);
                        }

                        [Test]
                        public void A_save_comes_back_as_it_was()
                        {
                            SaveGame loaded = SaveText.Read(SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            Assert.That(loaded.HeroName, Is.EqualTo("Ayla"));
                            Assert.That(loaded.Level, Is.EqualTo(1));
                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }

                        [Test]
                        public void An_unknown_version_is_refused()
                        {
                            FormatException ex = Assert.Throws<FormatException>(() => SaveText.Read("version=2\nname=Ayla\nlevel=1\ngold=17"));

                            Assert.That(ex.Message, Is.EqualTo("Unknown save version: 2."));
                        }

                        [Test]
                        public void A_save_written_to_a_file_reads_back()
                        {
                            File.WriteAllText(SaveFile, SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            SaveGame loaded = SaveText.Read(File.ReadAllText(SaveFile));

                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }
                    }

                    public class BoutTests
                    {
                        private Bout _bout = null!;

                        [SetUp]
                        public void MeetInTheSparringRing()
                        {
                            _bout = new Bout(new Fighter("Ayla", 50, 3, 0), 11, new Fighter("Cellar Rat", 40, 1, 0), 6);
                        }

                        [Test]
                        public void The_first_round_is_a_blow_each_way()
                        {
                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(2));
                            Assert.That(lines[0], Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(lines[1], Is.EqualTo("Ayla takes 3 damage."));
                        }

                        [Test]
                        public void A_downed_foe_strikes_no_blow()
                        {
                            _bout.FightRound();
                            _bout.FightRound();

                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(1));
                            Assert.That(_bout.Foe.IsDown, Is.True);
                        }

                        [Test]
                        public void Ayla_wins_in_3_rounds_with_44_health()
                        {
                            while (!_bout.IsOver)
                            {
                                _bout.FightRound();
                            }

                            Assert.That(_bout.Round, Is.EqualTo(3));
                            Assert.That(_bout.Hero.Health, Is.EqualTo(44));
                        }
                    }

                    public class SparringMatchTests
                    {
                        private SparringMatch _match = null!;

                        [SetUp]
                        public void OpenTheSparringGround()
                        {
                            _match = new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                        }

                        [TearDown]
                        public void ClearTheSparringGround()
                        {
                            if (_match != null)
                            {
                                Object.Destroy(_match.gameObject);
                            }

                            File.Delete("sparring.txt");
                        }

                        [UnityTest]
                        public IEnumerator One_round_is_fought_each_second()
                        {
                            yield return new WaitForSeconds(0.5f);

                            Assert.That(_match.Bout.Round, Is.EqualTo(1));
                        }

                        [UnityTest]
                        public IEnumerator Ayla_wins_the_match()
                        {
                            yield return new WaitForSeconds(4f);

                            Assert.That(_match.Bout.IsOver, Is.True);
                            Assert.That(_match.Bout.Hero.IsDown, Is.False);
                        }
                    }

                    public class SparringMatch : MonoBehaviour
                    {
                        [SerializeField] private string _savePath = "sparring.txt";
                        [SerializeField] private int _level = 1;
                        [SerializeField] private int _gold = 12;
                        [SerializeField] private int _prize = 5;

                        private readonly GameLog _log = new GameLog(line => Debug.Log(line), LogLevel.Info);

                        public Bout Bout { get; } = new Bout(new Fighter("Ayla", 50, 3, 0), 11, new Fighter("Cellar Rat", 40, 1, 0), 6);

                        IEnumerator Start()
                        {
                            _log.Info("match.started", ("hero", Bout.Hero.Name), ("foe", Bout.Foe.Name));
                            while (!Bout.IsOver)
                            {
                                _log.Info("round.started", ("round", Bout.Round + 1));
                                foreach (string line in Bout.FightRound())
                                {
                                    Debug.Log(line);
                                }

                                yield return new WaitForSeconds(1f);
                            }

                            if (Bout.Hero.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", Bout.Hero.Name), ("rounds", Bout.Round));
                                yield break;
                            }

                            _log.Info("match.won", ("hero", Bout.Hero.Name), ("rounds", Bout.Round), ("health", Bout.Hero.Health));
                            Save(new SaveGame(Bout.Hero.Name, _level, _gold + _prize));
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

                        public class Bout
                        {
                            private readonly int _heroAttack;
                            private readonly int _foeAttack;

                            public Bout(Fighter hero, int heroAttack, Fighter foe, int foeAttack)
                            {
                                Hero = hero;
                                Foe = foe;
                                _heroAttack = heroAttack;
                                _foeAttack = foeAttack;
                            }

                            public Fighter Hero { get; }

                            public Fighter Foe { get; }

                            public int Round { get; private set; }

                            public bool IsOver => Hero.IsDown || Foe.IsDown;

                            public List<string> FightRound()
                            {
                                Round++;
                                List<string> lines = new List<string> { Foe.TakeBlow(_heroAttack, Round % 3 == 0) };
                                if (!Foe.IsDown)
                                {
                                    lines.Add(Hero.TakeBlow(_foeAttack, false));
                                }

                                return lines;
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
                Id = "5.11.9.pc1",
                Title = "Emberfall's two test assemblies",
                Steps = """
                    1. Open Emberfall from Unity Hub, and open the Test Runner with Window > General > Test Runner.
                    2. Click Assets/Scripts, then choose Assets > Create > Testing > Test Assembly Folder. In the new Tests folder, click the assembly definition, set its Name to Emberfall.Tests, click Apply, and rename the asset to match with F2. Under Assembly Definition References, add Emberfall.Rules, and click Apply.
                    3. Click Assets/Scripts again, and make a second Test Assembly Folder. Unity calls it Tests 1: press F2 and rename it PlayTests. Inside it, set the assembly definition's Name to Emberfall.PlayTests, click Apply, and rename the asset to match.
                    4. Under Platforms, tick Any Platform. Under Assembly Definition References, add Emberfall.Game and Emberfall.Rules. Click Apply, and read the Console window.
                    """,
                Expected = """
                    Assets/Scripts holds Game, PlayTests, Rules and Tests. Emberfall.Tests has only Editor ticked under Platforms, and references UnityEngine.TestRunner, UnityEditor.TestRunner and Emberfall.Rules. Emberfall.PlayTests has Any Platform ticked, and references the same two TestRunner assemblies, Emberfall.Game and Emberfall.Rules. The Console window has no red errors.
                    """,
                Troubleshooting = """
                    - There's no Testing under Assets > Create: Emberfall is missing the Test Framework. Install it, as in lesson 5.10.4.
                    - A new folder appeared inside Game, Rules or Tests: that folder was selected. Delete it, click Scripts itself, and try again.
                    - The Name still says Tests or Tests 1: renaming the file doesn't change it. Type the Name in the Inspector, and click Apply.
                    """,
            },
            new PcTask
            {
                Id = "5.11.9.pc2",
                Title = "Damage's and Fighter's tests",
                Steps = """
                    1. Click Assets/Scripts/Tests. Choose Assets > Create > Testing > C# Test Script, and name it DamageTests; then do it again for FighterTests. Replace everything in each with its file below: your steps 1 and 2, as Unity has them, with the usings Unity needs and plain fields.
                    2. Save both, switch to Unity, and in the Test Runner's EditMode tab, click Run All.

                    ```
                    using System;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class DamageTests
                    {
                        [TestCase(11, 1, 10)]
                        [TestCase(6, 3, 3)]
                        [TestCase(2, 5, 1)]
                        public void Hit_takes_off_the_armour_but_does_at_least_1(int attack, int armour, int expected)
                        {
                            Assert.That(Damage.Hit(attack, armour), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_critical_does_double()
                        {
                            Assert.That(Damage.Critical(10), Is.EqualTo(20));
                        }

                        [TestCase(20, 25, 15)]
                        [TestCase(15, 50, 7)]
                        public void Resistance_takes_off_its_share_rounded_down(int damage, int percent, int expected)
                        {
                            Assert.That(Damage.Resist(damage, percent), Is.EqualTo(expected));
                        }

                        [Test]
                        public void A_negative_attack_is_refused()
                        {
                            ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => Damage.Hit(-1, 3));

                            Assert.That(ex.ParamName, Is.EqualTo("attack"));
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class FighterTests
                    {
                        private Fighter _rat;

                        [SetUp]
                        public void MeetTheCellarRat()
                        {
                            _rat = new Fighter("Cellar Rat", 40, 1, 0);
                        }

                        [Test]
                        public void A_blow_goes_through_the_armour()
                        {
                            string said = _rat.TakeBlow(11, false);

                            Assert.That(said, Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(_rat.Health, Is.EqualTo(30));
                        }

                        [Test]
                        public void A_critical_blow_does_double()
                        {
                            _rat.TakeBlow(11, true);

                            Assert.That(_rat.Health, Is.EqualTo(20));
                        }

                        [Test]
                        public void A_fighter_at_0_health_is_down()
                        {
                            _rat.TakeBlow(50, false);

                            Assert.That(_rat.Health, Is.EqualTo(0));
                            Assert.That(_rat.IsDown, Is.True);
                        }
                    }
                    ```
                    """,
                Expected = """
                    The EditMode tab lists Emberfall.Tests, with DamageTests and FighterTests in it. Run All gives every test and every case a green tick: ten tests in all, the same as your phone's report for step 2.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Emberfall' could not be found`: Emberfall.Tests doesn't list Emberfall.Rules. Add it, and click Apply.
                    - FighterTests can't find Fighter: Emberfall's Rules folder needs the five rules lesson 5.10.6 copied across. Check Fighter.cs is in Assets/Scripts/Rules.
                    - A case fails: compare its values with the box. They're the same as your step 1's.
                    """,
            },
            new PcTask
            {
                Id = "5.11.9.pc3",
                Title = "The log's and the save's tests",
                Steps = """
                    1. In Assets/Scripts/Tests, make two more C# Test Scripts, GameLogTests and SaveTextTests, and replace everything in each with its file below.
                    2. Save both, switch to Unity, and click Run All in the EditMode tab.
                    3. Open Emberfall's own folder in File Explorer, the one holding Assets, and look for test-save.txt.

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class GameLogTests
                    {
                        private List<string> _lines;
                        private GameLog _log;

                        [SetUp]
                        public void StartAnEmptyLog()
                        {
                            _lines = new List<string>();
                            _log = new GameLog(line => _lines.Add(line), LogLevel.Info);
                        }

                        [Test]
                        public void An_info_line_has_its_level_name_and_values()
                        {
                            _log.Info("match.started", ("hero", "Ayla"), ("foe", "Cellar Rat"));

                            Assert.That(_lines[0], Is.EqualTo("[Info] match.started hero=Ayla foe=Cellar Rat"));
                        }

                        [Test]
                        public void Lines_below_the_minimum_are_skipped()
                        {
                            _log.Debug("torches.checked", ("count", 3));

                            Assert.That(_lines.Count, Is.EqualTo(0));
                        }

                        [Test]
                        public void A_warning_gets_through_an_info_minimum()
                        {
                            _log.Warning("health.low", ("health", 8));

                            Assert.That(_lines[0], Is.EqualTo("[Warning] health.low health=8"));
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.IO;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class SaveTextTests
                    {
                        private const string SaveFile = "test-save.txt";

                        [TearDown]
                        public void DeleteTheSave()
                        {
                            File.Delete(SaveFile);
                        }

                        [Test]
                        public void A_save_comes_back_as_it_was()
                        {
                            SaveGame loaded = SaveText.Read(SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            Assert.That(loaded.HeroName, Is.EqualTo("Ayla"));
                            Assert.That(loaded.Level, Is.EqualTo(1));
                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }

                        [Test]
                        public void An_unknown_version_is_refused()
                        {
                            FormatException ex = Assert.Throws<FormatException>(() => SaveText.Read("version=2\nname=Ayla\nlevel=1\ngold=17"));

                            Assert.That(ex.Message, Is.EqualTo("Unknown save version: 2."));
                        }

                        [Test]
                        public void A_save_written_to_a_file_reads_back()
                        {
                            File.WriteAllText(SaveFile, SaveText.Write(new SaveGame("Ayla", 1, 17)));

                            SaveGame loaded = SaveText.Read(File.ReadAllText(SaveFile));

                            Assert.That(loaded.Gold, Is.EqualTo(17));
                        }
                    }
                    ```
                    """,
                Expected = """
                    Every test in the EditMode tab has a green tick, sixteen in all: DamageTests', FighterTests', GameLogTests' and SaveTextTests'. There's no test-save.txt in Emberfall's folder: SaveTextTests' teardown deleted it after the test that wrote it.
                    """,
                Troubleshooting = """
                    - `The name 'File' does not exist in the current context`: SaveTextTests is missing `using System.IO;`.
                    - `The type or namespace name 'List<>' could not be found`: GameLogTests is missing `using System.Collections.Generic;`.
                    - An_info_line_has_its_level_name_and_values fails: compare Emberfall's GameLog.cs with lesson 5.10.5's. The expected line has one space between each part.
                    """,
            },
            new PcTask
            {
                Id = "5.11.9.pc4",
                Title = "Bout, and the match made humble",
                Steps = """
                    1. In Assets/Scripts/Rules, make a MonoBehaviour Script called Bout, and replace everything in it with the first file below.
                    2. In Assets/Scripts/Tests, make a C# Test Script called BoutTests, and replace everything in it with the second file.
                    3. Open Assets/Scripts/Game/SparringMatch, and replace everything in it with the third file: lesson 5.10.6's match, made humble.
                    4. Save all three, switch to Unity, and click Run All in the EditMode tab.
                    5. Open Assets/Scenes/Sparring, make sure Clear on Play is on in the Console window, press Play, wait for the last line, and stop.

                    ```
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class Bout
                        {
                            private readonly int _heroAttack;
                            private readonly int _foeAttack;

                            public Bout(Fighter hero, int heroAttack, Fighter foe, int foeAttack)
                            {
                                Hero = hero;
                                Foe = foe;
                                _heroAttack = heroAttack;
                                _foeAttack = foeAttack;
                            }

                            public Fighter Hero { get; }

                            public Fighter Foe { get; }

                            public int Round { get; private set; }

                            public bool IsOver => Hero.IsDown || Foe.IsDown;

                            public List<string> FightRound()
                            {
                                Round++;
                                List<string> lines = new List<string> { Foe.TakeBlow(_heroAttack, Round % 3 == 0) };
                                if (!Foe.IsDown)
                                {
                                    lines.Add(Hero.TakeBlow(_foeAttack, false));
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

                    public class BoutTests
                    {
                        private Bout _bout;

                        [SetUp]
                        public void MeetInTheSparringRing()
                        {
                            _bout = new Bout(new Fighter("Ayla", 50, 3, 0), 11, new Fighter("Cellar Rat", 40, 1, 0), 6);
                        }

                        [Test]
                        public void The_first_round_is_a_blow_each_way()
                        {
                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(2));
                            Assert.That(lines[0], Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(lines[1], Is.EqualTo("Ayla takes 3 damage."));
                        }

                        [Test]
                        public void A_downed_foe_strikes_no_blow()
                        {
                            _bout.FightRound();
                            _bout.FightRound();

                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(1));
                            Assert.That(_bout.Foe.IsDown, Is.True);
                        }

                        [Test]
                        public void Ayla_wins_in_3_rounds_with_44_health()
                        {
                            while (!_bout.IsOver)
                            {
                                _bout.FightRound();
                            }

                            Assert.That(_bout.Round, Is.EqualTo(3));
                            Assert.That(_bout.Hero.Health, Is.EqualTo(44));
                        }
                    }
                    ```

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

                        public Bout Bout { get; } = new Bout(new Fighter("Ayla", 50, 3, 0), 11, new Fighter("Cellar Rat", 40, 1, 0), 6);

                        IEnumerator Start()
                        {
                            _log.Info("match.started", ("hero", Bout.Hero.Name), ("foe", Bout.Foe.Name));
                            while (!Bout.IsOver)
                            {
                                _log.Info("round.started", ("round", Bout.Round + 1));
                                foreach (string line in Bout.FightRound())
                                {
                                    Debug.Log(line);
                                }

                                yield return new WaitForSeconds(1f);
                            }

                            if (Bout.Hero.IsDown)
                            {
                                _log.Warning("match.lost", ("hero", Bout.Hero.Name), ("rounds", Bout.Round));
                                yield break;
                            }

                            _log.Info("match.won", ("hero", Bout.Hero.Name), ("rounds", Bout.Round), ("health", Bout.Hero.Health));
                            Save(new SaveGame(Bout.Hero.Name, _level, _gold + _prize));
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
                    Every test in the EditMode tab has a green tick, nineteen in all, BoutTests' three among them. The Sparring scene plays exactly as in lesson 5.10.6, a round about a second apart:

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

                    The match plays the same, but every decision in it is now Bout's, and tested.
                    """,
                Troubleshooting = """
                    - Red errors from Bout.cs about MonoBehaviour: Unity's template is still in the file. Replace everything in it with the first box.
                    - `The type or namespace name 'List<>' could not be found`, from Bout.cs: its first line, `using System.Collections.Generic;`, is missing. Unity has no implicit usings.
                    - The rounds come all at once: the `yield return new WaitForSeconds(1f);` line is missing from the loop.
                    """,
            },
            new PcTask
            {
                Id = "5.11.9.pc5",
                Title = "The match's Play mode test",
                Steps = """
                    1. In Assets/Scripts/PlayTests, make a C# Test Script called SparringMatchTests, and replace everything in it with the code below. It has no `using System;`, so Object means UnityEngine's.
                    2. Save it, switch to Unity, click PlayMode in the Test Runner, and click Run All. Watch the Play button and the Console window while it runs.

                    ```
                    using System.Collections;
                    using System.IO;
                    using NUnit.Framework;
                    using UnityEngine;
                    using UnityEngine.TestTools;

                    public class SparringMatchTests
                    {
                        private SparringMatch _match;

                        [SetUp]
                        public void OpenTheSparringGround()
                        {
                            _match = new GameObject("Sparring Ground").AddComponent<SparringMatch>();
                        }

                        [TearDown]
                        public void ClearTheSparringGround()
                        {
                            if (_match != null)
                            {
                                Object.Destroy(_match.gameObject);
                            }

                            File.Delete("sparring.txt");
                        }

                        [UnityTest]
                        public IEnumerator One_round_is_fought_each_second()
                        {
                            yield return new WaitForSeconds(0.5f);

                            Assert.That(_match.Bout.Round, Is.EqualTo(1));
                        }

                        [UnityTest]
                        public IEnumerator Ayla_wins_the_match()
                        {
                            yield return new WaitForSeconds(4f);

                            Assert.That(_match.Bout.IsOver, Is.True);
                            Assert.That(_match.Bout.Hero.IsDown, Is.False);
                        }
                    }
                    ```
                    """,
                Expected = """
                    The PlayMode tab lists Emberfall.PlayTests, with SparringMatchTests and its two tests. Run All puts the Editor into Play mode for a few seconds; the Console window shows the match's lines as each test plays it. Then Unity leaves Play mode, and both tests have green ticks. Afterwards there's no sparring.txt in Emberfall's folder: the teardown deleted the save the test's match made.
                    """,
                Troubleshooting = """
                    - The tests show under EditMode: Emberfall.PlayTests doesn't have Any Platform ticked.
                    - SparringMatchTests can't find SparringMatch: Emberfall.PlayTests doesn't list Emberfall.Game. Add it, and click Apply.
                    - `'Object' is an ambiguous reference`: a `using System;` line crept in. Take it out.
                    """,
            },
            new PcTask
            {
                Id = "5.11.9.pc6",
                Title = "Every test, then commit and push",
                Steps = """
                    1. In the Test Runner, click Run All in the EditMode tab, then in the PlayMode tab. Every tick must be green before you go on.
                    2. Close Unity. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    3. Run the tests from the command line, as in lesson 5.11.8, with your Unity version and your path to Emberfall: the first command below, then the second. Open each results file in Notepad and read its test-run line.
                    4. Then type the Git commands below, one at a time. Read the second git status before you commit.

                    ```text
                    "/c/Program Files/Unity/Hub/Editor/6000.3.2f1/Editor/Unity.exe" -runTests -batchmode -projectPath "C:/Users/Ayla/Documents/Emberfall" -testPlatform EditMode -testResults "C:/temp/emberfall-edit.xml"
                    "/c/Program Files/Unity/Hub/Editor/6000.3.2f1/Editor/Unity.exe" -runTests -batchmode -projectPath "C:/Users/Ayla/Documents/Emberfall" -testPlatform PlayMode -testResults "C:/temp/emberfall-play.xml"
                    ```

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Test Emberfall's rules, and make the sparring match humble"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    Both tabs are all green. emberfall-edit.xml's test-run line says `result="Passed"`, `total="19"` and `failed="0"`; emberfall-play.xml's says `result="Passed"`, `total="2"` and `failed="0"`. The first git status lists, among anything else Unity changed, Assets/Scripts/Tests/, Assets/Scripts/PlayTests/, their .meta files, and Bout.cs with its .meta file as untracked, and SparringMatch.cs as modified. save.txt may still be listed as untracked: it's a save, not the game, and stays out. The second lists the new folders' files, the two .asmdef files and six test scripts each with its .meta, and Bout and SparringMatch, under Changes to be committed. git push ends with `main -> main`, and git log --oneline shows the new commit at the top. Emberfall's rules are tested, in Unity, and every test passes.
                    """,
                Troubleshooting = """
                    - A test fails in step 1 or step 3: don't commit. Read the failure, fix the rule or the test, whichever is wrong, and run everything again.
                    - The command ends at once with no results file: Unity was still open, or something didn't compile. Close Unity, or open it and fix the red error first.
                    - A .cs or .asmdef file is listed without its .meta file: Unity hadn't finished saving. Open Emberfall, choose File > Save Project, close it, and add again.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.11.9.d1",
                Prompt = """
                    BoutTests' last test fails, yet Bout is right: fought from a fresh start, Ayla does win in 3 rounds with 44 health. The first two tests pass. Find the mistake in the tests, and fix it so the report says:

                    ```text
                    Passed: BoutTests.The_first_round_is_a_blow_each_way
                    Passed: BoutTests.A_downed_foe_strikes_no_blow
                    Passed: BoutTests.Ayla_wins_in_3_rounds_with_44_health
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class BoutTests
                    {
                        private readonly Bout _bout = new Bout(new Fighter("Ayla", 50, 3, 0), 11, new Fighter("Cellar Rat", 40, 1, 0), 6);

                        [Test]
                        public void The_first_round_is_a_blow_each_way()
                        {
                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(2));
                            Assert.That(lines[0], Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(lines[1], Is.EqualTo("Ayla takes 3 damage."));
                        }

                        [Test]
                        public void A_downed_foe_strikes_no_blow()
                        {
                            _bout.FightRound();
                            _bout.FightRound();

                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(1));
                            Assert.That(_bout.Foe.IsDown, Is.True);
                        }

                        [Test]
                        public void Ayla_wins_in_3_rounds_with_44_health()
                        {
                            while (!_bout.IsOver)
                            {
                                _bout.FightRound();
                            }

                            Assert.That(_bout.Round, Is.EqualTo(3));
                            Assert.That(_bout.Hero.Health, Is.EqualTo(44));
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

                        public class Bout
                        {
                            private readonly int _heroAttack;
                            private readonly int _foeAttack;

                            public Bout(Fighter hero, int heroAttack, Fighter foe, int foeAttack)
                            {
                                Hero = hero;
                                Foe = foe;
                                _heroAttack = heroAttack;
                                _foeAttack = foeAttack;
                            }

                            public Fighter Hero { get; }

                            public Fighter Foe { get; }

                            public int Round { get; private set; }

                            public bool IsOver => Hero.IsDown || Foe.IsDown;

                            public List<string> FightRound()
                            {
                                Round++;
                                List<string> lines = new List<string> { Foe.TakeBlow(_heroAttack, Round % 3 == 0) };
                                if (!Foe.IsDown)
                                {
                                    lines.Add(Hero.TakeBlow(_foeAttack, false));
                                }

                                return lines;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: BoutTests.The_first_round_is_a_blow_each_way\nPassed: BoutTests.A_downed_foe_strikes_no_blow\nPassed: BoutTests.Ayla_wins_in_3_rounds_with_44_health",
                Hint = "NUnit makes one BoutTests object for all three tests, so they share one bout. How many rounds has it fought by the time the last test starts? Give each test a fresh bout from a [SetUp] method, as step 5 did.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class BoutTests
                    {
                        private Bout _bout = null!;

                        [SetUp]
                        public void MeetInTheSparringRing()
                        {
                            _bout = new Bout(new Fighter("Ayla", 50, 3, 0), 11, new Fighter("Cellar Rat", 40, 1, 0), 6);
                        }

                        [Test]
                        public void The_first_round_is_a_blow_each_way()
                        {
                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(2));
                            Assert.That(lines[0], Is.EqualTo("Cellar Rat takes 10 damage."));
                            Assert.That(lines[1], Is.EqualTo("Ayla takes 3 damage."));
                        }

                        [Test]
                        public void A_downed_foe_strikes_no_blow()
                        {
                            _bout.FightRound();
                            _bout.FightRound();

                            List<string> lines = _bout.FightRound();

                            Assert.That(lines.Count, Is.EqualTo(1));
                            Assert.That(_bout.Foe.IsDown, Is.True);
                        }

                        [Test]
                        public void Ayla_wins_in_3_rounds_with_44_health()
                        {
                            while (!_bout.IsOver)
                            {
                                _bout.FightRound();
                            }

                            Assert.That(_bout.Round, Is.EqualTo(3));
                            Assert.That(_bout.Hero.Health, Is.EqualTo(44));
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

                        public class Bout
                        {
                            private readonly int _heroAttack;
                            private readonly int _foeAttack;

                            public Bout(Fighter hero, int heroAttack, Fighter foe, int foeAttack)
                            {
                                Hero = hero;
                                Foe = foe;
                                _heroAttack = heroAttack;
                                _foeAttack = foeAttack;
                            }

                            public Fighter Hero { get; }

                            public Fighter Foe { get; }

                            public int Round { get; private set; }

                            public bool IsOver => Hero.IsDown || Foe.IsDown;

                            public List<string> FightRound()
                            {
                                Round++;
                                List<string> lines = new List<string> { Foe.TakeBlow(_heroAttack, Round % 3 == 0) };
                                if (!Foe.IsDown)
                                {
                                    lines.Add(Hero.TakeBlow(_foeAttack, false));
                                }

                                return lines;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why do steps 1 to 5 never mention the engine?",
                null,
                ["They're Edit mode tests of rules with no Unity in them, so they need no engine, just as Emberfall.Rules has No Engine References", "The engine is too slow for tests", "NUnit doesn't work with the engine", "So the steps are shorter"],
                0,
                "A test file with no engine is your phone's Edit mode. If the rules' tests pass there, the rules need nothing from Unity."),
            new QuizQuestion(
                "Why does the project move the match's rounds out of SparringMatch into Bout?",
                null,
                ["So the fighting can be tested quickly in Edit mode, leaving the script humble: pacing the rounds and logging what Bout says", "Because scripts can't use Fighter", "To make the match faster", "Because coroutines can't hold loops"],
                0,
                "A decision inside a script can only be tested by playing. In Bout, three Edit mode tests check it; the script needs just one Play mode test."),
            new QuizQuestion(
                "In Unity, which test assembly does BoutTests go in?",
                null,
                ["Emberfall.Tests, the Edit mode assembly that references Emberfall.Rules", "Emberfall.PlayTests, because it tests the match", "Emberfall.Game, beside SparringMatch", "Emberfall.Rules, beside Bout"],
                0,
                "BoutTests needs no frames, so it's an Edit mode test. Only SparringMatchTests, which plays the match, goes in Emberfall.PlayTests."),
            new QuizQuestion(
                "What does SparringMatchTests' [TearDown] do, and why?",
                null,
                ["Destroys the match's game object and deletes sparring.txt, so no test leaves anything behind", "Ends Play mode", "Resets the bout to round 0", "Deletes every save in the project"],
                0,
                "The match saves when Ayla wins, so the test's run makes a file. Tidying it away, along with the game object, keeps each test's mess to itself."),
            new QuizQuestion(
                "What must be true before Emberfall's commit?",
                null,
                ["Every test passes, in both tabs and from the command line", "The Edit mode tests pass; Play mode tests are optional", "The new tests pass", "The game plays without errors"],
                0,
                "Lesson 5.11.8's habit: every commit is a version in which every test passed."),
        ],
        RecapCards =
        [
            new RecapCard("5.11.9.c1", "How are Emberfall's tests split between its test assemblies?", "Emberfall.Tests, for the Editor only, holds the rules' Edit mode tests and references Emberfall.Rules. Emberfall.PlayTests, for Any Platform, holds the Play mode tests and references Emberfall.Game and Emberfall.Rules."),
            new RecapCard("5.11.9.c2", "What makes the humble SparringMatch humble?", "Bout decides everything: the blows, the criticals and when the match is over. The script only paces the rounds a second apart, logs what Bout says, and saves."),
            new RecapCard("5.11.9.c3", "In what order do you add tests to rules that already exist?", "Test the rules as they are first, changing nothing; then change the design with those tests watching; then make the scripts humble, with a Play mode test or two."),
        ],
    };
}
