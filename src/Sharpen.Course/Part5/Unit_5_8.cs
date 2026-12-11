namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 5.8, Coroutines and timing: things that happen over time, for someone who has finished Parts 1 to 4 and units 5.1
/// to 5.7. Coroutines as iterators (lesson 3.4.4) returning the old IEnumerator, with using System.Collections, that
/// Unity walks a step at a time, started with StartCoroutine and run to their first yield return at once, then carried on
/// after Update in a later frame; yield return null; yield instructions: WaitForSeconds, WaitUntil, WaitWhile,
/// WaitForSecondsRealtime and a Coroutine to wait for, with Time.timeScale and Time.unscaledTime explained only far enough
/// to show game time against real time (pausing waits for lesson 6.1.4), and IEnumerator Start; StopCoroutine with the
/// Coroutine StartCoroutine returned, kept in a field and checked for null, StopAllCoroutines, and the manual's rule that
/// a coroutine stops when its game object's activeSelf becomes false or its script is destroyed, but not when the script
/// is disabled; choosing between a coroutine and Update, with the manual's advice on starting coroutines; timers counted
/// down and up in Update with delta time, and Invoke, CancelInvoke, IsInvoking and InvokeRepeating with nameof; and a
/// typewriter that reveals a line a letter at a time and hands each step to a C# event or a callback, logged on the phone
/// (unit 5.9 puts it on a screen). It ends with a trap room run by timed events: a fuse the hero stamps out, a gate that
/// falls on a timer, and narration told a letter at a time, built in Emberfall's Unity project and committed to Git.
///
/// On the phone, frames are a thirtieth of a second of game time, and of real time too (Time.unscaledTime), so every wait
/// ends on a frame the lessons can name: a 1 second wait started on frame 1 ends on frame 31. Timers counted in Update add
/// up float delta times, so their lengths are chosen so no sum lands on a frame boundary, or so the line they print is the
/// same either way. No checked output depends on the order two coroutines resume in within one frame, which Unity doesn't
/// promise; coroutines resume after every script's Update, as Unity's manual says, and that order is used. Programs that
/// log from more than one script have a cause-and-effect order. No checked solution or example yields a WaitUntil or
/// WaitWhile whose condition is already met, since Sharpen then carries on in the same frame where Unity waits for the
/// next. Unity code in PC tasks keeps to C# 9, without nullable annotations, collection expressions or ranges, writes
/// using System and using System.Collections where it needs them, and uses private serialized fields where the phone's
/// set-up lines set public ones; its Expected gives Unity's times as close to the phone's, or logs times measured from
/// the script's own start.
/// </summary>
internal static class Unit_5_8
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        CoroutinesMethodsThatWait(),
        WaitForSecondsAndOtherWaits(),
        StoppingCoroutines(),
        CoroutinesOrUpdate(),
        TimersWithoutCoroutines(),
        ATypewriterEffect(),
        ProjectTheTrapRoom(),
    ];

    private static LessonContent CoroutinesMethodsThatWait() => new()
    {
        LessonId = "5.8.1",
        Concept = """
            Everything a script has done so far happens inside one call. Start runs from top to bottom, and it's over. Update does a little, then waits for Unity to call it again next frame. But much of a game is a small story told over time: a trapdoor creaks, creaks again, then falls open. You could keep a step number in a field and check it in Update, but then the story is chopped into pieces.

            A **coroutine** is a method that can pause at a yield return and carry on in a later frame, started with StartCoroutine. You write the story from top to bottom, and say where it pauses.

            **Why you'd want it.** Traps, doors, spells and speeches all happen in steps: this, then a moment later that. A coroutine keeps the steps in order, in one method, the way you'd tell them.

            Think of reading a long tale aloud over several nights. You stop at the end of a chapter and put in a bookmark. The next night you carry on from the bookmark, not from the start, and you still remember who everyone is.

            **The smallest program:**

            ```
            using System.Collections;
            using Sharpen.Engine;

            new GameObject("Trapdoor").AddComponent<Trapdoor>();
            Application.Run();

            public class Trapdoor : MonoBehaviour
            {
                void Start()
                {
                    StartCoroutine(Creak());
                }

                private IEnumerator Creak()
                {
                    Debug.Log($"Frame {Time.frameCount}: the trapdoor creaks.");
                    yield return null;
                    Debug.Log($"Frame {Time.frameCount}: it creaks again.");
                    yield return null;
                    Debug.Log($"Frame {Time.frameCount}: it falls open!");
                }
            }
            ```

            ```text
            Frame 1: the trapdoor creaks.
            Frame 2: it creaks again.
            Frame 3: it falls open!
            ```

            **Piece by piece:**

            - `private IEnumerator Creak()` is an iterator (lesson 3.4.4), but its return type is the old IEnumerator, without the <T> (lesson 3.4.6). That's what Unity's coroutines are. It lives in System.Collections, so the file starts with `using System.Collections;`, in Unity as on your phone.
            - `yield return null;` is where the method pauses. In a foreach, the items an iterator yields are the point. Unity doesn't want items: what a coroutine yields tells Unity how long to wait, and null means until the next frame.
            - `Creak()` on its own runs none of Creak's code. Like any iterator, it only makes an enumerator, waiting at the start (lesson 3.4.5).
            - `StartCoroutine(Creak())` hands that enumerator to Unity. StartCoroutine is a method every script inherits from MonoBehaviour.

            **How Unity walks it.** StartCoroutine calls MoveNext straight away, which runs Creak up to its first yield return, and then StartCoroutine returns. After that, Unity calls MoveNext once a frame, after every script's Update, and Creak carries on from where it paused, up to the next yield return. When MoveNext gives back false, because Creak has reached its end, the coroutine is over. Its local variables and parameters keep their values all the way through, as an iterator's do.

            **The rules:**

            1. A coroutine returns IEnumerator, with `using System.Collections;` at the top of the file, and has at least one yield return.
            2. A script starts it with `StartCoroutine(Name())`. Calling `Name()` on its own does nothing.
            3. It runs up to its first yield return at once, inside StartCoroutine.
            4. `yield return null;` pauses it until the next frame, where it carries on from the same line.
            5. Reaching the end of the method, or `yield break;`, ends it.
            6. On your phone, a game whose scripts have no Update ends by itself once its coroutines are over.

            **Common mistakes:**

            - Writing `Creak();` instead of `StartCoroutine(Creak());`. There's no error and no warning, and nothing happens.
            - Leaving out `using System.Collections;`. On your phone that's **CS0305**, Using the generic type 'IEnumerator<T>' requires 1 type arguments, because the implicit usings only bring in the IEnumerator with a <T>. In Unity the message can differ, such as **CS0246**, The type or namespace name 'IEnumerator' could not be found, but the fix is the same.
            - Giving a coroutine the return type void: **CS1624**, which says the body can't be an iterator block because 'void' is not an iterator interface type.
            - A loop with no yield return inside it. A coroutine doesn't run beside your other code: while its code runs, nothing else does. A loop that never yields never lets the frame end, and the whole game freezes.
            """,
        UnderTheHood = """
            **A list of running coroutines.** Unity keeps every enumerator handed to StartCoroutine in a list, along with the script that started it. Unity's manual says normal coroutine updates are run after the Update function returns: each frame, once every script's Update has run, Unity calls MoveNext on each coroutine whose wait is over.

            **What Current is for.** MoveNext runs your code to the next yield return and puts what you yielded in Current (lesson 3.4.1). Unity reads Current to learn what to wait for. Null means the next frame; lesson 5.8.2 yields other things, which wait for seconds or for something to happen.

            **Where the bookmark lives.** The compiler turns your coroutine into a hidden class (lesson 3.4.4). Its local variables become fields of that class, and a number remembers which yield return it stopped at. That's why a loop's counter in a coroutine still has its value a frame later.

            **Frames aren't seconds.** A coroutine that yields null 30 times takes 30 frames: a second on your phone, but much less on a PC running 144 frames a second. Lesson 5.8.2 waits in seconds instead.

            **On your phone.** Sharpen Engine does the same as Unity: StartCoroutine runs the coroutine to its first yield return, and after that Sharpen carries it on once a frame, after every script's Update. StartCoroutine gives back a Coroutine object, which lesson 5.8.3 uses to stop one.
            """,
        Examples =
        [
            new WorkedExample(
                "A trapdoor that creaks",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Trapdoor").AddComponent<Trapdoor>();
                Application.Run();

                public class Trapdoor : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Creak());
                    }

                    private IEnumerator Creak()
                    {
                        Debug.Log($"Frame {Time.frameCount}: the trapdoor creaks.");
                        yield return null;
                        Debug.Log($"Frame {Time.frameCount}: it creaks again.");
                        yield return null;
                        Debug.Log($"Frame {Time.frameCount}: it falls open!");
                    }
                }
                """,
                """
                This prints:

                ```text
                Frame 1: the trapdoor creaks.
                Frame 2: it creaks again.
                Frame 3: it falls open!
                ```

                Start runs on frame 1 and starts the coroutine, which logs its first line straight away and pauses. On frame 2 it carries on from the first yield return, logs, and pauses again. On frame 3 it logs the last line and reaches its end. The Trapdoor has no Update, so with the coroutine over, nothing is left to run, and the game ends by itself.

                **Try this:** change `StartCoroutine(Creak());` to `Creak();`. Nothing is logged at all: calling an iterator only makes its enumerator, and nobody walks it.
                """),
            new WorkedExample(
                "A fuse that keeps its count",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Fuse").AddComponent<Fuse>();
                Application.Run();

                public class Fuse : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Burn(3));
                        Debug.Log("The fuse is lit.");
                    }

                    private IEnumerator Burn(int sparks)
                    {
                        for (int left = sparks; left > 0; left--)
                        {
                            Debug.Log($"Frame {Time.frameCount}: hiss... {left}");
                            yield return null;
                        }

                        Debug.Log($"Frame {Time.frameCount}: BOOM!");
                    }
                }
                """,
                """
                This prints:

                ```text
                Frame 1: hiss... 3
                The fuse is lit.
                Frame 2: hiss... 2
                Frame 3: hiss... 1
                Frame 4: BOOM!
                ```

                Look at the first two lines. StartCoroutine runs Burn up to its first yield return before it returns, so `hiss... 3` comes before Start's own line. After that, each frame runs one turn of the loop. The parameter `sparks` and the counter `left` keep their values from frame to frame, like an iterator's. On frame 4 the loop ends and the fuse goes BOOM.

                **Try this:** start it with `Burn(5)`. Two more hisses, and BOOM on frame 6.
                """),
            new WorkedExample(
                "Update and a coroutine, side by side",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Brazier").AddComponent<Brazier>();
                Application.Run();

                public class Brazier : MonoBehaviour
                {
                    private int _updates;

                    void Start()
                    {
                        StartCoroutine(Kindle());
                    }

                    void Update()
                    {
                        _updates++;
                        Debug.Log($"Update {_updates}");
                        if (_updates == 3)
                        {
                            Application.Quit();
                        }
                    }

                    private IEnumerator Kindle()
                    {
                        Debug.Log("Kindle: a spark");
                        yield return null;
                        Debug.Log("Kindle: a flame");
                        yield return null;
                        Debug.Log("Kindle: a blaze");
                    }
                }
                """,
                """
                This prints:

                ```text
                Kindle: a spark
                Update 1
                Update 2
                Kindle: a flame
                Update 3
                Kindle: a blaze
                ```

                On frame 1, Start runs first, and the coroutine logs its spark inside it. Then Update runs. From frame 2 on, each frame runs Update first and the coroutine after it, as Unity's manual says. On frame 3, Update asks to quit, but the game ends only when the frame is over, so the coroutine still logs its blaze.

                **Try this:** add a `yield return null;` above the spark's line. Now every Kindle line comes after an Update, and the blaze never comes: the game quits at the end of frame 3, while the coroutine is still waiting.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Gate").AddComponent<Gate>();
                Application.Run();

                public class Gate : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("The gate shudders.");
                        Open();
                    }

                    private IEnumerator Open()
                    {
                        Debug.Log("The gate swings open.");
                        yield return null;
                        Debug.Log("Cold air blows in.");
                    }
                }
                """,
                "What does this print?",
                ["The gate shudders. only", "The gate shudders., then The gate swings open.", "All three lines, a frame apart", "Nothing: it doesn't compile"],
                0,
                "Open() only makes an enumerator. Nothing walks it, because nothing called StartCoroutine, so none of Open's code runs. It compiles, with no warning."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Archer").AddComponent<Archer>();
                Application.Run();

                public class Archer : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log("A");
                        StartCoroutine(Shoot());
                        Debug.Log("C");
                    }

                    private IEnumerator Shoot()
                    {
                        Debug.Log("B");
                        yield return null;
                        Debug.Log("D");
                    }
                }
                """,
                "In what order are the letters logged?",
                ["A, B, C, D", "A, C, B, D", "A, B, D, C", "A, C, then B and D on the next frame"],
                0,
                "StartCoroutine runs Shoot up to its first yield return before it returns, so B comes before C. D waits for the next frame."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Well").AddComponent<Well>();
                Application.Run();

                public class Well : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Haul());
                    }

                    private IEnumerator Haul()
                    {
                        for (int pull = 0; pull < 3; pull++)
                        {
                            yield return null;
                        }

                        Debug.Log($"Frame {Time.frameCount}: the bucket comes up.");
                    }
                }
                """,
                "What does this print?",
                ["Frame 4: the bucket comes up.", "Frame 3: the bucket comes up.", "Frame 1: the bucket comes up.", "Frame 1, Frame 2 and Frame 3, one line each"],
                0,
                "It yields on frames 1, 2 and 3, once for each turn of the loop. On frame 4 the loop's test fails, and the line is logged."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.8.1.e1",
                Tier = ExerciseTier.Core,
                Title = "One frame at a time",
                Prompt = """
                    This trapdoor does everything on frame 1. Move its three lines into a coroutine called `Creak`, with a `yield return null;` between each line and the next, and start it from Start with StartCoroutine. Remember `using System.Collections;`. It should log:

                    ```text
                    Frame 1: the trapdoor creaks.
                    Frame 2: it creaks again.
                    Frame 3: it falls open!
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Trapdoor").AddComponent<Trapdoor>();
                    Application.Run();

                    public class Trapdoor : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the trapdoor creaks.");
                            Debug.Log($"Frame {Time.frameCount}: it creaks again.");
                            Debug.Log($"Frame {Time.frameCount}: it falls open!");
                        }
                    }
                    """,
                ExpectedOutput = "Frame 1: the trapdoor creaks.\nFrame 2: it creaks again.\nFrame 3: it falls open!",
                MustContain = ["using System.Collections;", "IEnumerator Creak()", "yield return null;", "StartCoroutine(Creak())"],
                MustNotContain = ["Frame 2", "Frame 3"],
                Hint = "Start keeps one line, `StartCoroutine(Creak());`. Creak returns IEnumerator and holds the three logs, with a pause between each pair.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Trapdoor").AddComponent<Trapdoor>();
                    Application.Run();

                    public class Trapdoor : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Creak());
                        }

                        private IEnumerator Creak()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the trapdoor creaks.");
                            yield return null;
                            Debug.Log($"Frame {Time.frameCount}: it creaks again.");
                            yield return null;
                            Debug.Log($"Frame {Time.frameCount}: it falls open!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The portcullis",
                Prompt = """
                    Write a program with a game object called `Portcullis` holding a script `Portcullis`. Its Start starts a coroutine `Rise`, which logs that the chains rattle, pauses until the next frame, and logs that the portcullis rises. Take the frame numbers from `Time.frameCount`:

                    ```text
                    Frame 1: the chains rattle.
                    Frame 2: the portcullis rises.
                    ```
                    """,
                ExpectedOutput = "Frame 1: the chains rattle.\nFrame 2: the portcullis rises.",
                MustContain = ["using System.Collections;", "IEnumerator Rise()", "yield return null;", "StartCoroutine(Rise())", "{Time.frameCount}"],
                MustNotContain = ["Frame 1", "Frame 2"],
                Hint = "The trapdoor's shape, with two lines instead of three: one yield return null between them.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Portcullis").AddComponent<Portcullis>();
                    Application.Run();

                    public class Portcullis : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Rise());
                        }

                        private IEnumerator Rise()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the chains rattle.");
                            yield return null;
                            Debug.Log($"Frame {Time.frameCount}: the portcullis rises.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Up the tower stairs",
                Prompt = """
                    Write a program with a game object called `Tower` holding a script `Staircase`. Its Start starts a coroutine `Climb(4)`. Climb takes the number of steps as a parameter `int steps`, and climbs one a frame with a for loop: it logs the step, then pauses until the next frame. When the loop is done, it logs that Ayla reaches the top:

                    ```text
                    Frame 1: step 1 of 4
                    Frame 2: step 2 of 4
                    Frame 3: step 3 of 4
                    Frame 4: step 4 of 4
                    Frame 5: Ayla reaches the top.
                    ```
                    """,
                ExpectedOutput = "Frame 1: step 1 of 4\nFrame 2: step 2 of 4\nFrame 3: step 3 of 4\nFrame 4: step 4 of 4\nFrame 5: Ayla reaches the top.",
                MustContain = ["IEnumerator Climb(int steps)", "StartCoroutine(Climb(4))", "yield return null;", "for (", "{steps}", "{Time.frameCount}"],
                MustNotContain = ["of 4", "Frame 5"],
                Hint = "`for (int step = 1; step <= steps; step++)`, with the log and the yield return null inside. The last line goes after the loop, so it comes a frame after step 4.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Tower").AddComponent<Staircase>();
                    Application.Run();

                    public class Staircase : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Climb(4));
                        }

                        private IEnumerator Climb(int steps)
                        {
                            for (int step = 1; step <= steps; step++)
                            {
                                Debug.Log($"Frame {Time.frameCount}: step {step} of {steps}");
                                yield return null;
                            }

                            Debug.Log($"Frame {Time.frameCount}: Ayla reaches the top.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.1.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the bell",
                Prompt = """
                    Without looking back, write a program with a game object called `Bell Tower` holding a script `BellTower`. Its Start logs `The bell rope is pulled.` and then starts a coroutine `Toll`. Toll uses a loop to log three dongs, one a frame, with the frame number from `Time.frameCount`:

                    ```text
                    The bell rope is pulled.
                    Frame 1: dong 1
                    Frame 2: dong 2
                    Frame 3: dong 3
                    ```
                    """,
                ExpectedOutput = "The bell rope is pulled.\nFrame 1: dong 1\nFrame 2: dong 2\nFrame 3: dong 3",
                MustContain = ["using System.Collections;", "IEnumerator Toll()", "StartCoroutine(Toll())", "yield return null;", "{Time.frameCount}"],
                MustNotContain = ["dong 1", "dong 2", "dong 3", "Frame 1"],
                Hint = "The using for IEnumerator, a coroutine with a for loop that logs and yields null, and StartCoroutine after Start's own line.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Bell Tower").AddComponent<BellTower>();
                    Application.Run();

                    public class BellTower : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("The bell rope is pulled.");
                            StartCoroutine(Toll());
                        }

                        private IEnumerator Toll()
                        {
                            for (int dong = 1; dong <= 3; dong++)
                            {
                                Debug.Log($"Frame {Time.frameCount}: dong {dong}");
                                yield return null;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Hot enough to forge",
                Prompt = """
                    Write a program with a game object called `Forge` holding a script `Forge`, with a private int field `_heat`, starting at 0. Its Update adds 100 to `_heat` each frame and logs it. Its Start starts a coroutine `Watch`, which waits a frame at a time, with a while loop, for as long as `_heat` is under 300. Then it logs that the iron is ready and calls `Application.Quit()`, since Update would otherwise run for ever:

                    ```text
                    Update: heat 100
                    Update: heat 200
                    Update: heat 300
                    The iron is ready at 300 degrees.
                    ```
                    """,
                ExpectedOutput = "Update: heat 100\nUpdate: heat 200\nUpdate: heat 300\nThe iron is ready at 300 degrees.",
                MustContain = ["IEnumerator Watch()", "StartCoroutine(Watch())", "while (_heat < 300)", "yield return null;", "void Update()", "Application.Quit();", "{_heat}"],
                MustNotContain = ["at 300 degrees"],
                Hint = "Inside the while loop, the only statement is yield return null: the coroutine checks `_heat` once a frame. Coroutines carry on after Update, so on frame 3 Update has already raised the heat to 300 when Watch checks it.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Forge").AddComponent<Forge>();
                    Application.Run();

                    public class Forge : MonoBehaviour
                    {
                        private int _heat;

                        void Start()
                        {
                            StartCoroutine(Watch());
                        }

                        void Update()
                        {
                            _heat += 100;
                            Debug.Log($"Update: heat {_heat}");
                        }

                        private IEnumerator Watch()
                        {
                            while (_heat < 300)
                            {
                                yield return null;
                            }

                            Debug.Log($"The iron is ready at {_heat} degrees.");
                            Application.Quit();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Lighting the hall",
                Prompt = """
                    This hall lights all its torches on frame 1. Light them one a frame instead: move the loop into a coroutine `LightAll`, with a `yield return null;` after each torch, and start it from Start. After the loop, it logs that the hall is bright:

                    ```text
                    Frame 1: the north torch is lit.
                    Frame 2: the east torch is lit.
                    Frame 3: the south torch is lit.
                    Frame 4: the hall is bright.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    Hall hall = new GameObject("Great Hall").AddComponent<Hall>();
                    hall.Torches = ["north", "east", "south"];
                    Application.Run();

                    public class Hall : MonoBehaviour
                    {
                        public string[] Torches = [];

                        void Start()
                        {
                            foreach (string torch in Torches)
                            {
                                Debug.Log($"Frame {Time.frameCount}: the {torch} torch is lit.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Frame 1: the north torch is lit.\nFrame 2: the east torch is lit.\nFrame 3: the south torch is lit.\nFrame 4: the hall is bright.",
                MustContain = ["IEnumerator LightAll()", "StartCoroutine(LightAll())", "foreach (string torch in Torches)", "yield return null;"],
                MustNotContain = ["Frame 4", "south torch"],
                Hint = "A yield return can go inside a foreach, as in any iterator. The bright line goes after the loop, a frame after the last torch.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Hall hall = new GameObject("Great Hall").AddComponent<Hall>();
                    hall.Torches = ["north", "east", "south"];
                    Application.Run();

                    public class Hall : MonoBehaviour
                    {
                        public string[] Torches = [];

                        void Start()
                        {
                            StartCoroutine(LightAll());
                        }

                        private IEnumerator LightAll()
                        {
                            foreach (string torch in Torches)
                            {
                                Debug.Log($"Frame {Time.frameCount}: the {torch} torch is lit.");
                                yield return null;
                            }

                            Debug.Log($"Frame {Time.frameCount}: the hall is bright.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A twig snaps",
                Prompt = """
                    Write a program with a game object called `Guard` holding a script `Guard`, with two private fields: an int `_frames` and a bool `_heardNoise`. Its Update counts its own frames in `_frames`, and on its third frame logs that a twig snaps and sets `_heardNoise` to true. Every line starts with the frame number from `Time.frameCount`.

                    Its Start starts a coroutine `Count`, which counts from 1 to 5, a number a frame. Before each number it checks `_heardNoise`: if it's true, it logs that the guard stops counting, calls `Application.Quit()`, and ends with `yield break;`:

                    ```text
                    Frame 1: the guard counts 1.
                    Frame 2: the guard counts 2.
                    Frame 3: a twig snaps.
                    Frame 3: the guard stops counting.
                    ```
                    """,
                ExpectedOutput = "Frame 1: the guard counts 1.\nFrame 2: the guard counts 2.\nFrame 3: a twig snaps.\nFrame 3: the guard stops counting.",
                MustContain = ["IEnumerator Count()", "StartCoroutine(Count())", "yield break;", "yield return null;", "_heardNoise = true;", "Application.Quit();"],
                MustNotContain = ["counts 1", "counts 2", "Frame 3"],
                Hint = "In the loop: first `if (_heardNoise)` with the stop line, the quit and the yield break; then the counting line and yield return null. On frame 3, Update runs before the coroutine carries on, so the noise is already heard.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Guard").AddComponent<Guard>();
                    Application.Run();

                    public class Guard : MonoBehaviour
                    {
                        private int _frames;
                        private bool _heardNoise;

                        void Start()
                        {
                            StartCoroutine(Count());
                        }

                        void Update()
                        {
                            _frames++;
                            if (_frames == 3)
                            {
                                Debug.Log($"Frame {Time.frameCount}: a twig snaps.");
                                _heardNoise = true;
                            }
                        }

                        private IEnumerator Count()
                        {
                            for (int number = 1; number <= 5; number++)
                            {
                                if (_heardNoise)
                                {
                                    Debug.Log($"Frame {Time.frameCount}: the guard stops counting.");
                                    Application.Quit();
                                    yield break;
                                }

                                Debug.Log($"Frame {Time.frameCount}: the guard counts {number}.");
                                yield return null;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Picking the lock",
                Prompt = """
                    Write a program with a game object called `Ayla` holding a script `LockPick`, with a public int array `Pins`, starting empty, which the set-up lines fill with `[2, 1, 3]`. Each number is how many frames of jiggling that pin takes.

                    Its Start logs `Ayla kneels at the lock.` and starts a coroutine `Pick`. For each pin in turn, Pick yields null as many times as the pin's number, then logs that the pin clicks. Once every pin has clicked, it logs that the lock springs open:

                    ```text
                    Ayla kneels at the lock.
                    Frame 3: pin 1 clicks.
                    Frame 4: pin 2 clicks.
                    Frame 7: pin 3 clicks.
                    Frame 7: the lock springs open.
                    ```

                    Work out the frames by hand before you run it.
                    """,
                ExpectedOutput = "Ayla kneels at the lock.\nFrame 3: pin 1 clicks.\nFrame 4: pin 2 clicks.\nFrame 7: pin 3 clicks.\nFrame 7: the lock springs open.",
                MustContain = ["public int[] Pins", ".Pins = [2, 1, 3];", "IEnumerator Pick()", "StartCoroutine(Pick())", "yield return null;", "{Time.frameCount}"],
                MustNotContain = ["Frame 3", "Frame 4", "Frame 7", "pin 1 clicks"],
                Hint = "Two loops: an outer for over the pins, by index, so you can log the pin's number, and an inner for that yields null `Pins[i]` times. The click line goes after the inner loop, inside the outer one.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    LockPick ayla = new GameObject("Ayla").AddComponent<LockPick>();
                    ayla.Pins = [2, 1, 3];
                    Application.Run();

                    public class LockPick : MonoBehaviour
                    {
                        public int[] Pins = [];

                        void Start()
                        {
                            Debug.Log("Ayla kneels at the lock.");
                            StartCoroutine(Pick());
                        }

                        private IEnumerator Pick()
                        {
                            for (int pin = 0; pin < Pins.Length; pin++)
                            {
                                for (int jiggle = 0; jiggle < Pins[pin]; jiggle++)
                                {
                                    yield return null;
                                }

                                Debug.Log($"Frame {Time.frameCount}: pin {pin + 1} clicks.");
                            }

                            Debug.Log($"Frame {Time.frameCount}: the lock springs open.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.8.1.pc1",
                Title = "A trapdoor in Unity",
                Steps = """
                    1. Open Practice from Unity Hub. In the Project window, click Assets, choose Assets > Create > Scripting > MonoBehaviour Script, and name it Trapdoor.
                    2. Open it in your IDE, replace everything Unity wrote with the code below, and save. Unity's script has no set-up lines and no Application.Run: you put it on a game object yourself, and Play runs it.
                    3. Switch to Unity and check the Console window has no red errors. Choose GameObject > Create Empty, name it Trapdoor, and add the Trapdoor script to it.
                    4. Save the scene, press Play, read the Console window, and press Play again to stop.

                    ```
                    using System.Collections;
                    using UnityEngine;

                    public class Trapdoor : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Creak());
                        }

                        private IEnumerator Creak()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the trapdoor creaks.");
                            yield return null;
                            Debug.Log($"Frame {Time.frameCount}: it creaks again.");
                            yield return null;
                            Debug.Log($"Frame {Time.frameCount}: it falls open!");
                        }
                    }
                    """,
                Expected = """
                    Three lines, `the trapdoor creaks.`, `it creaks again.` and `it falls open!`, among the lines from your earlier Practice scripts. Their frame numbers follow on one from another, such as 2, 3 and 4: the number of Unity's first frame isn't always 1, but each yield return null waits exactly one frame.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'IEnumerator' could not be found`: the first line, `using System.Collections;`, is missing.
                    - Each line appears twice: the Trapdoor script is on two game objects, or twice on one. Remove the extra one.
                    - Nothing at all: Start calls `Creak();` without StartCoroutine, or the Trapdoor game object doesn't have the script. Check both.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.8.1.d1",
                Prompt = """
                    This should log three lines, but it only logs `Ayla steps on the trapdoor.`, and there's no error at all. Fix it so it logs:

                    ```text
                    Ayla steps on the trapdoor.
                    Frame 1: the trapdoor creaks.
                    Frame 2: it falls open!
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Trapdoor").AddComponent<Trapdoor>();
                    Application.Run();

                    public class Trapdoor : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Ayla steps on the trapdoor.");
                            Creak();
                        }

                        private IEnumerator Creak()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the trapdoor creaks.");
                            yield return null;
                            Debug.Log($"Frame {Time.frameCount}: it falls open!");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla steps on the trapdoor.\nFrame 1: the trapdoor creaks.\nFrame 2: it falls open!",
                Hint = "Calling an iterator only makes its enumerator. What hands a coroutine to Unity, so it gets walked?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Trapdoor").AddComponent<Trapdoor>();
                    Application.Run();

                    public class Trapdoor : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Ayla steps on the trapdoor.");
                            StartCoroutine(Creak());
                        }

                        private IEnumerator Creak()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the trapdoor creaks.");
                            yield return null;
                            Debug.Log($"Frame {Time.frameCount}: it falls open!");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.8.1.d2",
                Prompt = """
                    This won't build: **CS0305**, Using the generic type 'IEnumerator<T>' requires 1 type arguments. Fix it so it logs:

                    ```text
                    Frame 1: the drawbridge creaks.
                    Frame 2: the drawbridge thuds down.
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Drawbridge").AddComponent<Drawbridge>();
                    Application.Run();

                    public class Drawbridge : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Lower());
                        }

                        private IEnumerator Lower()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the drawbridge creaks.");
                            yield return null;
                            Debug.Log($"Frame {Time.frameCount}: the drawbridge thuds down.");
                        }
                    }
                    """,
                ExpectedOutput = "Frame 1: the drawbridge creaks.\nFrame 2: the drawbridge thuds down.",
                Hint = "A coroutine's IEnumerator is the old one, without a <T>. Which namespace holds it?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Drawbridge").AddComponent<Drawbridge>();
                    Application.Run();

                    public class Drawbridge : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Lower());
                        }

                        private IEnumerator Lower()
                        {
                            Debug.Log($"Frame {Time.frameCount}: the drawbridge creaks.");
                            yield return null;
                            Debug.Log($"Frame {Time.frameCount}: the drawbridge thuds down.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a coroutine?",
                null,
                ["A method that can pause at a yield return and carry on in a later frame, started with StartCoroutine", "A script that runs on its own thread, beside the game", "A method Unity calls once every frame, like Update", "Two methods that always run at the same time"],
                0,
                "It's an iterator returning IEnumerator, which Unity walks a step at a time: up to a yield return, then on in a later frame."),
            new QuizQuestion(
                "What does `yield return null;` do in a coroutine?",
                null,
                ["Pauses it until the next frame, where it carries on from that line", "Ends the coroutine", "Gives back null to the code that started it", "Pauses it for one second"],
                0,
                "What a coroutine yields tells Unity how long to wait. Null means one frame."),
            new QuizQuestion(
                "Start calls `Creak();`, where Creak is a coroutine. What happens?",
                null,
                ["Nothing: Creak's code never runs, and there's no error", "Creak runs to its end straight away", "Creak runs to its first yield return, then stops for good", "It doesn't compile"],
                0,
                "Calling an iterator only makes its enumerator. StartCoroutine is what hands it to Unity to walk."),
            new QuizQuestion(
                "When does the code before a coroutine's first yield return run?",
                null,
                ["At once, inside StartCoroutine, before StartCoroutine returns", "On the next frame", "After the script's Update", "When the game ends"],
                0,
                "StartCoroutine calls MoveNext straight away, which runs the coroutine up to its first yield return."),
            new QuizQuestion(
                "Why does a script with a coroutine need `using System.Collections;`?",
                null,
                ["A coroutine returns the old IEnumerator, without a <T>, which lives in System.Collections", "StartCoroutine lives there", "yield return needs it", "Every Unity script needs it"],
                0,
                "The implicit usings bring in System.Collections.Generic, with IEnumerator<T>, but not the old IEnumerator."),
        ],
        RecapCards =
        [
            new RecapCard("5.8.1.c1", "What is a coroutine?", "A method that can pause at a yield return and carry on in a later frame, started with StartCoroutine. It returns IEnumerator, from System.Collections."),
            new RecapCard("5.8.1.c2", "How do you start a coroutine called Creak?", "StartCoroutine(Creak()); from a script. Calling Creak() on its own runs nothing."),
            new RecapCard("5.8.1.c3", "What does yield return null do in a coroutine?", "Pauses it until the next frame, where Unity carries it on from that line, after every script's Update."),
            new RecapCard("5.8.1.c4", "When does a coroutine's first piece of code run?", "Straight away, inside StartCoroutine, up to the first yield return."),
        ],
    };

    private static LessonContent WaitForSecondsAndOtherWaits() => new()
    {
        LessonId = "5.8.2",
        Concept = """
            `yield return null;` waits one frame, and frames aren't seconds (lesson 5.4.4). A dart trap that should fire a second and a half after its click must wait a second and a half on every PC, fast or slow. So a coroutine can yield other things, each saying how long to wait. Each is a **yield instruction**: what a coroutine yields to say how long to wait, such as new WaitForSeconds(2), or null for the next frame.

            **Why you'd want it.** A trap fires 1.5 seconds after its click. A gate waits until someone pulls its lever. A thief waits for as long as the guard is looking. Each is one line in a coroutine.

            Think of the ways you wait in a day: until tomorrow, ten minutes for the bread, until the kettle boils, for as long as the rain lasts. Different instructions, but each one is a way of waiting.

            **The smallest program:**

            ```
            using System.Collections;
            using Sharpen.Engine;

            new GameObject("Dart Trap").AddComponent<DartTrap>();
            Application.Run();

            public class DartTrap : MonoBehaviour
            {
                void Start()
                {
                    StartCoroutine(Fire());
                }

                private IEnumerator Fire()
                {
                    Debug.Log($"{Time.time:F1}s: click!");
                    yield return new WaitForSeconds(1.5f);
                    Debug.Log($"{Time.time:F1}s: a dart flies from the wall.");
                }
            }
            ```

            ```text
            0.0s: click!
            1.5s: a dart flies from the wall.
            ```

            **Piece by piece:**

            - `new WaitForSeconds(1.5f)` makes a WaitForSeconds, a Unity class, holding 1.5: an instruction to wait a second and a half. It takes a float, so the number has its f.
            - `yield return` hands the instruction to Unity, which carries on with the coroutine on the first frame after 1.5 seconds have passed, after Update.
            - `{Time.time:F1}` is the time in seconds since the game started (lesson 5.4.4), to one decimal place, so you can see when each line was logged.

            **The waits:**

            - `yield return null;` waits until the next frame.
            - `yield return new WaitForSeconds(2f);` waits 2 seconds of game time.
            - `yield return new WaitUntil(() => _leverPulled);` waits until the lambda (lesson 3.6.1) gives back true. WaitUntil takes a Func<bool> (lesson 3.5.4), and Unity calls it once a frame, after Update.
            - `yield return new WaitWhile(() => _guardLooking);` waits for as long as the lambda gives back true: the other way round.
            - `yield return new WaitForSecondsRealtime(2f);` waits 2 seconds of real time.
            - `yield return StartCoroutine(Chant());` starts another coroutine and waits until it's over. StartCoroutine gives back a Coroutine, and a Coroutine is a yield instruction too.

            **Start can wait too.** Give Start the return type IEnumerator, and Unity starts it as a coroutine for you, as Unity's own examples do: `IEnumerator Start()`, with yield returns inside. Then there's no need for a second method.

            **Game time and real time.** Game time can run slow, or stop. `Time.timeScale` is the game's **time scale**: how fast game time passes compared with real time. At 1, the usual, they keep pace; at 0.5, game time runs at half speed; at 0 it stops, as a pause menu might do (lesson 6.1.4 is about pausing). Time.time and Time.deltaTime follow the time scale. `Time.unscaledTime` doesn't: it's the real seconds since the game started. So WaitForSeconds, which waits game time, takes twice as long at a time scale of 0.5 and never ends at 0. WaitForSecondsRealtime ends on time whatever the time scale.

            **The rules:**

            1. A coroutine yields a yield instruction to say how long to wait.
            2. WaitForSeconds waits seconds of game time, and ends on the first frame after they've passed.
            3. WaitUntil waits until its condition is true; WaitWhile waits while it's true. Both check once a frame, after Update.
            4. WaitForSecondsRealtime waits real time, which the time scale doesn't change.
            5. Yielding a Coroutine waits until that coroutine is over.
            6. Start can be a coroutine: give it the return type IEnumerator.

            **Common mistakes:**

            - `new WaitForSeconds(2f);` on a line of its own, without yield return. It makes the instruction and throws it away, and nothing waits.
            - `new WaitForSeconds(1.5)` without the f: **CS1503**, Argument 1: cannot convert from 'double' to 'float'.
            - Mixing up WaitUntil and WaitWhile: one waits for true, the other for false.
            - A condition that never comes true, or WaitForSeconds while the time scale is 0. The coroutine waits for ever; on your phone, a check whose game has nothing else to do runs out of time.
            - A yield return inside `void Start()`: **CS1624**. To wait, Start must return IEnumerator.
            """,
        UnderTheHood = """
            **An instruction is an object.** WaitForSeconds holds a number, and that's all. After MoveNext, Unity finds the instruction in Current, works out when the wait ends, and skips the coroutine until then. Unity's documentation says it carries on on the first frame after the time has passed, so a little after the exact time, and a frame that takes a long time can make it later still.

            **Conditions are lambdas.** WaitUntil and WaitWhile keep your lambda and call it once a frame, after Update and before LateUpdate (lesson 5.4.7). When the answer changes, the coroutine carries on in that same frame. Keep the lambda quick, since it runs every frame.

            **One object per wait.** Each `new WaitForSeconds` makes a new object. Unity's manual suggests that a loop which waits the same time again and again keep one WaitForSeconds in a field and yield it each time.

            **On your phone.** Every frame is exactly a thirtieth of a second, so a 1.5 second wait started on frame 1 ends on frame 46, at 1.5 seconds, and checks print round times. Real time is as steady as game time in checks: each frame adds exactly a thirtieth of a second to Time.unscaledTime, so a check prints the same every run. In Unity, real time is the clock on the wall. Unity has a few more yield instructions, such as WaitForEndOfFrame, which waits for the end of the frame; this course doesn't need them yet.
            """,
        Words =
        [
            new GlossaryWord("time scale", "How fast game time passes compared with real time, Time.timeScale: 1 is normal speed, 0.5 half speed and 0 stopped."),
        ],
        Examples =
        [
            new WorkedExample(
                "A dart trap",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Dart Trap").AddComponent<DartTrap>();
                Application.Run();

                public class DartTrap : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Fire());
                    }

                    private IEnumerator Fire()
                    {
                        Debug.Log($"{Time.time:F1}s: click!");
                        yield return new WaitForSeconds(1.5f);
                        Debug.Log($"{Time.time:F1}s: a dart flies from the wall.");
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: click!
                1.5s: a dart flies from the wall.
                ```

                The coroutine logs the click on frame 1, at 0 seconds, and hands Unity a WaitForSeconds. Unity skips it, frame after frame, until 1.5 seconds have passed: on your phone, that's frame 46. Then it carries on and logs the dart.

                **Try this:** add `Application.targetFrameRate = 10;` above the first line. The dart still flies at 1.5s, now on frame 16: seconds don't depend on the frame rate.
                """),
            new WorkedExample(
                "A gate that waits for its lever",
                """
                using System.Collections;
                using Sharpen.Engine;

                Gate gate = new GameObject("Gate").AddComponent<Gate>();
                Hero ayla = new GameObject("Ayla").AddComponent<Hero>();
                ayla.Gate = gate;
                Application.Run();

                public class Gate : MonoBehaviour
                {
                    private bool _leverPulled;

                    void Start()
                    {
                        StartCoroutine(Open());
                    }

                    public void PullLever()
                    {
                        _leverPulled = true;
                    }

                    private IEnumerator Open()
                    {
                        Debug.Log($"{Time.time:F1}s: the gate waits for its lever.");
                        yield return new WaitUntil(() => _leverPulled);
                        Debug.Log($"{Time.time:F1}s: the gate grinds open.");
                    }
                }

                public class Hero : MonoBehaviour
                {
                    public Gate? Gate;

                    void Update()
                    {
                        if (Time.time >= 1f && Gate != null)
                        {
                            Debug.Log($"{Time.time:F1}s: {name} pulls the lever.");
                            Gate.PullLever();
                            enabled = false;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: the gate waits for its lever.
                1.0s: Ayla pulls the lever.
                1.0s: the gate grinds open.
                ```

                The gate's coroutine waits until `_leverPulled` is true, checking once a frame. A second in, Ayla's Update pulls the lever and switches her script off. Later in that same frame, after every Update, Unity checks the gate's condition, finds it true, and the gate opens.

                **Try this:** change `1f` to `2f` in Ayla's Update. The gate waits a second longer: it doesn't care when the lever is pulled, only that it is.
                """),
            new WorkedExample(
                "Game time and real time",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Hourglasses").AddComponent<Hourglasses>();
                Application.Run();

                public class Hourglasses : MonoBehaviour
                {
                    void Start()
                    {
                        Time.timeScale = 0.5f;
                        Debug.Log("A slowing mist fills the room: time runs at half speed.");
                        StartCoroutine(GameGlass());
                        StartCoroutine(RealGlass());
                    }

                    private IEnumerator GameGlass()
                    {
                        yield return new WaitForSeconds(1f);
                        Debug.Log($"Game-time glass empties: {Time.time:F1}s of game time, {Time.unscaledTime:F1}s of real time.");
                        Time.timeScale = 1f;
                    }

                    private IEnumerator RealGlass()
                    {
                        yield return new WaitForSecondsRealtime(1f);
                        Debug.Log($"Real-time glass empties: {Time.time:F1}s of game time, {Time.unscaledTime:F1}s of real time.");
                    }
                }
                """,
                """
                This prints:

                ```text
                A slowing mist fills the room: time runs at half speed.
                Real-time glass empties: 0.5s of game time, 1.0s of real time.
                Game-time glass empties: 1.0s of game time, 2.0s of real time.
                ```

                With the time scale at 0.5, game time passes at half speed. The real-time glass waits one real second, and empties first, when only half a second of game time has passed. The game-time glass waits one second of game time, which takes two real seconds. Then it puts the time scale back to 1.

                **Try this:** set the time scale to 2 instead. Now the game-time glass empties first, after half a real second.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Bell").AddComponent<Bell>();
                Application.Run();

                public class Bell : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Ring());
                    }

                    private IEnumerator Ring()
                    {
                        yield return new WaitForSeconds(0.5f);
                        Debug.Log($"{Time.time:F1}s: ding");
                        yield return new WaitForSeconds(1f);
                        Debug.Log($"{Time.time:F1}s: dong");
                    }
                }
                """,
                "What does this print?",
                ["0.5s: ding, then 1.5s: dong", "0.5s: ding, then 1.0s: dong", "0.0s: ding, then 0.5s: dong", "1.5s: ding, then 1.5s: dong"],
                0,
                "Each wait starts when the one before it ends. Half a second, then a second more: 0.5 and 1.5."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Shelter").AddComponent<Shelter>();
                Application.Run();

                public class Shelter : MonoBehaviour
                {
                    private bool _raining = true;

                    void Start()
                    {
                        StartCoroutine(WaitOutTheRain());
                    }

                    void Update()
                    {
                        if (Time.time >= 2f)
                        {
                            _raining = false;
                            enabled = false;
                        }
                    }

                    private IEnumerator WaitOutTheRain()
                    {
                        yield return new WaitWhile(() => _raining);
                        Debug.Log($"{Time.time:F1}s: Ayla steps out.");
                    }
                }
                """,
                "What does this print?",
                ["2.0s: Ayla steps out.", "0.0s: Ayla steps out.", "Nothing: the coroutine waits for ever", "0.0s: Ayla steps out., then again at 2.0s"],
                0,
                "WaitWhile waits for as long as its condition is true. The rain stops at 2 seconds, and the coroutine carries on in that frame, after Update."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Stew").AddComponent<Stew>();
                Application.Run();

                public class Stew : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        Time.timeScale = 0.5f;
                        yield return new WaitForSeconds(1f);
                        Debug.Log($"The stew is done after {Time.unscaledTime:F1} real seconds.");
                        Time.timeScale = 1f;
                    }
                }
                """,
                "What does this print?",
                ["The stew is done after 2.0 real seconds.", "The stew is done after 1.0 real seconds.", "The stew is done after 0.5 real seconds.", "Nothing: WaitForSeconds never ends at a time scale of 0.5"],
                0,
                "WaitForSeconds waits game time. At half speed, one second of game time takes two real seconds. Start is a coroutine here, so it can wait."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.8.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Two seconds, not one frame",
                Prompt = """
                    This dart trap only waits one frame, so the dart flies at once. Make it wait 2 seconds instead, with WaitForSeconds:

                    ```text
                    0.0s: click!
                    2.0s: a dart flies from the wall.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Dart Trap").AddComponent<DartTrap>();
                    Application.Run();

                    public class DartTrap : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Fire());
                        }

                        private IEnumerator Fire()
                        {
                            Debug.Log($"{Time.time:F1}s: click!");
                            yield return null;
                            Debug.Log($"{Time.time:F1}s: a dart flies from the wall.");
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: click!\n2.0s: a dart flies from the wall.",
                MustContain = ["yield return new WaitForSeconds(2f);"],
                MustNotContain = ["yield return null;", "2.0s"],
                Hint = "Swap the null for a new WaitForSeconds holding 2f.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Dart Trap").AddComponent<DartTrap>();
                    Application.Run();

                    public class DartTrap : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Fire());
                        }

                        private IEnumerator Fire()
                        {
                            Debug.Log($"{Time.time:F1}s: click!");
                            yield return new WaitForSeconds(2f);
                            Debug.Log($"{Time.time:F1}s: a dart flies from the wall.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A volley of bolts",
                Prompt = """
                    Write a program with a game object called `Crossbow` holding a script `Crossbow`. Its Start logs that the crossbow is wound and starts a coroutine `Volley`, which fires three bolts with a for loop: each turn waits half a second, then logs the bolt. Log the time from `Time.time`, to one decimal place:

                    ```text
                    0.0s: the crossbow is wound.
                    0.5s: bolt 1 flies.
                    1.0s: bolt 2 flies.
                    1.5s: bolt 3 flies.
                    ```
                    """,
                ExpectedOutput = "0.0s: the crossbow is wound.\n0.5s: bolt 1 flies.\n1.0s: bolt 2 flies.\n1.5s: bolt 3 flies.",
                MustContain = ["IEnumerator Volley()", "StartCoroutine(Volley())", "new WaitForSeconds(0.5f)", "for (", "{Time.time:F1}"],
                MustNotContain = ["bolt 1", "0.5s", "1.5s"],
                Hint = "In the loop, the wait comes first, then the log, so the first bolt flies half a second after the winding.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Crossbow").AddComponent<Crossbow>();
                    Application.Run();

                    public class Crossbow : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: the crossbow is wound.");
                            StartCoroutine(Volley());
                        }

                        private IEnumerator Volley()
                        {
                            for (int bolt = 1; bolt <= 3; bolt++)
                            {
                                yield return new WaitForSeconds(0.5f);
                                Debug.Log($"{Time.time:F1}s: bolt {bolt} flies.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Three stirs",
                Prompt = """
                    Write a program with a game object called `Cauldron` holding a script `Cauldron`, with a private int field `_stirs`. Its Update adds a stir each frame and logs it. Its Start starts a coroutine `Brew`, which logs that the potion needs 3 stirs, waits with WaitUntil until `_stirs` is at least 3, then logs that the potion turns gold and calls `Application.Quit()`:

                    ```text
                    The potion needs 3 stirs.
                    Stir 1
                    Stir 2
                    Stir 3
                    The potion turns gold.
                    ```
                    """,
                ExpectedOutput = "The potion needs 3 stirs.\nStir 1\nStir 2\nStir 3\nThe potion turns gold.",
                MustContain = ["IEnumerator Brew()", "StartCoroutine(Brew())", "yield return new WaitUntil(() => _stirs >= 3);", "void Update()", "Application.Quit();", "{_stirs}"],
                MustNotContain = ["Stir 1", "Stir 2", "Stir 3"],
                Hint = "Update: `_stirs++;` and log `Stir {_stirs}`. The coroutine's condition is a lambda with no parameters that gives back a bool.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Cauldron").AddComponent<Cauldron>();
                    Application.Run();

                    public class Cauldron : MonoBehaviour
                    {
                        private int _stirs;

                        void Start()
                        {
                            StartCoroutine(Brew());
                        }

                        void Update()
                        {
                            _stirs++;
                            Debug.Log($"Stir {_stirs}");
                        }

                        private IEnumerator Brew()
                        {
                            Debug.Log("The potion needs 3 stirs.");
                            yield return new WaitUntil(() => _stirs >= 3);
                            Debug.Log("The potion turns gold.");
                            Application.Quit();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.2.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the rope bridge",
                Prompt = """
                    Without looking back, write a program with a game object called `Rope Bridge` holding a script `RopeBridge`. Its Start starts a coroutine `Collapse`, which logs that the bridge creaks, waits 1 second, logs that a plank snaps, waits 1.5 seconds, and logs that the bridge falls, each line with the time from `Time.time` to one decimal place:

                    ```text
                    0.0s: the bridge creaks.
                    1.0s: a plank snaps.
                    2.5s: the bridge falls into the gorge.
                    ```
                    """,
                ExpectedOutput = "0.0s: the bridge creaks.\n1.0s: a plank snaps.\n2.5s: the bridge falls into the gorge.",
                MustContain = ["IEnumerator Collapse()", "StartCoroutine(Collapse())", "new WaitForSeconds(1f)", "new WaitForSeconds(1.5f)", "{Time.time:F1}"],
                MustNotContain = ["1.0s", "2.5s"],
                Hint = "A using for IEnumerator, a coroutine with two yield returns of WaitForSeconds, and Start starting it.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Rope Bridge").AddComponent<RopeBridge>();
                    Application.Run();

                    public class RopeBridge : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Collapse());
                        }

                        private IEnumerator Collapse()
                        {
                            Debug.Log($"{Time.time:F1}s: the bridge creaks.");
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: a plank snaps.");
                            yield return new WaitForSeconds(1.5f);
                            Debug.Log($"{Time.time:F1}s: the bridge falls into the gorge.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "While the guard is looking",
                Prompt = """
                    Write a program with two game objects. `Guard` holds a script `Guard` with a public bool `Looking`, starting at true. Its Update waits until `Time.time` is at least 2: then it sets `Looking` to false, logs that the guard turns away, and switches itself off with `enabled = false;`.

                    `Thief` holds a script `Thief` with a public reference field `Guard` for a Guard, which the set-up lines link. Its Start is a coroutine itself, `IEnumerator Start()`. It logs an error and ends with yield break if no guard is linked. Otherwise it logs that the thief waits, waits with WaitWhile for as long as the guard is looking, and logs that the thief slips past:

                    ```text
                    0.0s: the thief waits in the shadows.
                    2.0s: the guard turns away.
                    2.0s: the thief slips past.
                    ```
                    """,
                ExpectedOutput = "0.0s: the thief waits in the shadows.\n2.0s: the guard turns away.\n2.0s: the thief slips past.",
                MustContain = ["IEnumerator Start()", "public Guard? Guard;", "new WaitWhile(() => Guard.Looking)", "yield break;", "enabled = false;", "{Time.time:F1}"],
                MustNotContain = ["StartCoroutine", "2.0s"],
                Hint = "The thief's condition is `() => Guard.Looking`: WaitWhile keeps waiting while it's true. The guard's Update runs before the coroutine is checked, so both lines come in the same frame.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Guard guard = new GameObject("Guard").AddComponent<Guard>();
                    Thief thief = new GameObject("Thief").AddComponent<Thief>();
                    thief.Guard = guard;
                    Application.Run();

                    public class Guard : MonoBehaviour
                    {
                        public bool Looking = true;

                        void Update()
                        {
                            if (Time.time >= 2f)
                            {
                                Looking = false;
                                Debug.Log($"{Time.time:F1}s: the guard turns away.");
                                enabled = false;
                            }
                        }
                    }

                    public class Thief : MonoBehaviour
                    {
                        public Guard? Guard;

                        IEnumerator Start()
                        {
                            if (Guard == null)
                            {
                                Debug.LogError($"{name} has no guard to watch. Link one in the Inspector.");
                                yield break;
                            }

                            Debug.Log($"{Time.time:F1}s: the thief waits in the shadows.");
                            yield return new WaitWhile(() => Guard.Looking);
                            Debug.Log($"{Time.time:F1}s: the thief slips past.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A haste potion",
                Prompt = """
                    Write a program with a game object called `Ayla` holding a script `HastePotion`. Its Start sets the time scale to 2, logs that Ayla drinks the potion, and starts two coroutines. `Stew` waits 2 seconds of game time with WaitForSeconds; `Candle` waits 2 seconds of real time with WaitForSecondsRealtime. Each then logs the game time and the real time, from `Time.time` and `Time.unscaledTime`. Candle, which ends last, puts the time scale back to 1:

                    ```text
                    Ayla drinks a haste potion: time runs twice as fast.
                    The stew is cooked: 2.0s of game time, 1.0s of real time.
                    The candle burns down: 4.0s of game time, 2.0s of real time.
                    ```
                    """,
                ExpectedOutput = "Ayla drinks a haste potion: time runs twice as fast.\nThe stew is cooked: 2.0s of game time, 1.0s of real time.\nThe candle burns down: 4.0s of game time, 2.0s of real time.",
                MustContain = ["Time.timeScale = 2f;", "Time.timeScale = 1f;", "new WaitForSeconds(2f)", "new WaitForSecondsRealtime(2f)", "{Time.unscaledTime:F1}", "{Time.time:F1}"],
                MustNotContain = ["4.0s", "1.0s of real"],
                Hint = "At a time scale of 2, game time runs twice as fast as real time: 2 seconds of game time pass in 1 real second.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HastePotion>();
                    Application.Run();

                    public class HastePotion : MonoBehaviour
                    {
                        void Start()
                        {
                            Time.timeScale = 2f;
                            Debug.Log("Ayla drinks a haste potion: time runs twice as fast.");
                            StartCoroutine(Stew());
                            StartCoroutine(Candle());
                        }

                        private IEnumerator Stew()
                        {
                            yield return new WaitForSeconds(2f);
                            Debug.Log($"The stew is cooked: {Time.time:F1}s of game time, {Time.unscaledTime:F1}s of real time.");
                        }

                        private IEnumerator Candle()
                        {
                            yield return new WaitForSecondsRealtime(2f);
                            Debug.Log($"The candle burns down: {Time.time:F1}s of game time, {Time.unscaledTime:F1}s of real time.");
                            Time.timeScale = 1f;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "After the chant",
                Prompt = """
                    The altar should blaze when the chant is over, but this ritual starts the chant and carries straight on. Make the ritual wait for the chant: yield the Coroutine that StartCoroutine gives back. It should log:

                    ```text
                    0.0s: the priest begins.
                    0.0s: verse 1
                    0.5s: verse 2
                    1.0s: verse 3
                    1.5s: the altar blazes.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Shrine").AddComponent<Shrine>();
                    Application.Run();

                    public class Shrine : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Ritual());
                        }

                        private IEnumerator Ritual()
                        {
                            Debug.Log($"{Time.time:F1}s: the priest begins.");
                            StartCoroutine(Chant(3));
                            Debug.Log($"{Time.time:F1}s: the altar blazes.");
                            yield return null;
                        }

                        private IEnumerator Chant(int verses)
                        {
                            for (int verse = 1; verse <= verses; verse++)
                            {
                                Debug.Log($"{Time.time:F1}s: verse {verse}");
                                yield return new WaitForSeconds(0.5f);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: the priest begins.\n0.0s: verse 1\n0.5s: verse 2\n1.0s: verse 3\n1.5s: the altar blazes.",
                MustContain = ["yield return StartCoroutine(Chant(3));"],
                MustNotContain = ["yield return null;", "1.5s"],
                Hint = "Put `yield return` in front of `StartCoroutine(Chant(3))`, and the ritual no longer needs its own yield return null. The chant waits half a second after its last verse, so it ends at 1.5 seconds.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Shrine").AddComponent<Shrine>();
                    Application.Run();

                    public class Shrine : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Ritual());
                        }

                        private IEnumerator Ritual()
                        {
                            Debug.Log($"{Time.time:F1}s: the priest begins.");
                            yield return StartCoroutine(Chant(3));
                            Debug.Log($"{Time.time:F1}s: the altar blazes.");
                        }

                        private IEnumerator Chant(int verses)
                        {
                            for (int verse = 1; verse <= verses; verse++)
                            {
                                Debug.Log($"{Time.time:F1}s: verse {verse}");
                                yield return new WaitForSeconds(0.5f);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bell ringer",
                Prompt = """
                    Write a program with two game objects. `Chapel Door` holds a script `Door` with a public bool `IsOpen`. Its Update waits until `Time.time` is at least 1: then it opens the door, logs it, and switches itself off.

                    `Ringer` holds a script `Ringer` with a public reference field `Door` for a Door, and a public float array `Gaps`, starting empty. The set-up lines link the door and fill Gaps with `[1f, 0.5f, 1.5f]`. Its Start is a coroutine: it logs an error and stops if no door is linked; otherwise it logs that the ringer waits, waits until the door is open, then for each gap waits that many seconds and rings, counting the rings. Last, it logs how many it rang:

                    ```text
                    0.0s: the ringer waits at the door.
                    1.0s: the chapel door opens.
                    2.0s: dong 1
                    2.5s: dong 2
                    4.0s: dong 3
                    The ringer rests after 3 rings.
                    ```
                    """,
                ExpectedOutput = "0.0s: the ringer waits at the door.\n1.0s: the chapel door opens.\n2.0s: dong 1\n2.5s: dong 2\n4.0s: dong 3\nThe ringer rests after 3 rings.",
                MustContain = ["IEnumerator Start()", "public float[] Gaps", ".Gaps = [1f, 0.5f, 1.5f];", "new WaitUntil(() => Door.IsOpen)", "new WaitForSeconds(gap)", "foreach (float gap in Gaps)"],
                MustNotContain = ["dong 1", "3 rings", "4.0s"],
                Hint = "After the WaitUntil, a foreach over Gaps: wait `gap` seconds, add one to a count, and log `dong {rings}`. The last line comes after the loop.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Door door = new GameObject("Chapel Door").AddComponent<Door>();
                    Ringer ringer = new GameObject("Ringer").AddComponent<Ringer>();
                    ringer.Door = door;
                    ringer.Gaps = [1f, 0.5f, 1.5f];
                    Application.Run();

                    public class Door : MonoBehaviour
                    {
                        public bool IsOpen;

                        void Update()
                        {
                            if (Time.time >= 1f)
                            {
                                IsOpen = true;
                                Debug.Log($"{Time.time:F1}s: the chapel door opens.");
                                enabled = false;
                            }
                        }
                    }

                    public class Ringer : MonoBehaviour
                    {
                        public Door? Door;
                        public float[] Gaps = [];

                        IEnumerator Start()
                        {
                            if (Door == null)
                            {
                                Debug.LogError($"{name} has no door to wait at. Link one in the Inspector.");
                                yield break;
                            }

                            Debug.Log($"{Time.time:F1}s: the ringer waits at the door.");
                            yield return new WaitUntil(() => Door.IsOpen);
                            int rings = 0;
                            foreach (float gap in Gaps)
                            {
                                yield return new WaitForSeconds(gap);
                                rings++;
                                Debug.Log($"{Time.time:F1}s: dong {rings}");
                            }

                            Debug.Log($"The ringer rests after {rings} rings.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.8.2.pc1",
                Title = "Waiting in seconds",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called DartTrap with the code below, and save it. Its Start is a coroutine, and it logs the time since the click, because Unity's first frame doesn't always start at exactly 0.
                    2. Put it on a new empty game object called Dart Trap, save the scene, and press Play. Read the Console window, then stop.

                    ```
                    using System.Collections;
                    using UnityEngine;

                    public class DartTrap : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            float clicked = Time.time;
                            Debug.Log("Click!");
                            yield return new WaitForSeconds(1.5f);
                            Debug.Log($"A dart flies from the wall, {Time.time - clicked:F2}s after the click.");
                        }
                    }
                    """,
                Expected = """
                    `Click!` as soon as you press Play, then, about a second and a half later, `A dart flies from the wall, 1.51s after the click.` or close to it: 1.50 or a little more. The wait ends on the first frame after 1.5 seconds have passed, so it's a hair late, never early.
                    """,
                Troubleshooting = """
                    - Error CS1624 about Start: Start still says void. A Start that waits returns IEnumerator.
                    - Error CS1503 about double and float: the 1.5 is missing its f.
                    - The dart line comes at once, saying 0.00s: the `yield return` is missing in front of `new WaitForSeconds(1.5f)`.
                    """,
            },
            new PcTask
            {
                Id = "5.8.2.pc2",
                Title = "Game time against real time",
                Steps = """
                    1. Make a MonoBehaviour Script called Hourglasses with the code below, put it on a new empty game object called Hourglasses, and save the scene.
                    2. Press Play, watch the Console window until both glasses have emptied, and stop.

                    ```
                    using System.Collections;
                    using UnityEngine;

                    public class Hourglasses : MonoBehaviour
                    {
                        private float _realStart;

                        void Start()
                        {
                            _realStart = Time.unscaledTime;
                            Time.timeScale = 0.5f;
                            Debug.Log("Time runs at half speed.");
                            StartCoroutine(GameGlass());
                            StartCoroutine(RealGlass());
                        }

                        private IEnumerator GameGlass()
                        {
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"The game-time glass empties after {Time.unscaledTime - _realStart:F1} real seconds.");
                            Time.timeScale = 1f;
                        }

                        private IEnumerator RealGlass()
                        {
                            yield return new WaitForSecondsRealtime(1f);
                            Debug.Log($"The real-time glass empties after {Time.unscaledTime - _realStart:F1} real seconds.");
                        }
                    }
                    """,
                Expected = """
                    `Time runs at half speed.`, then about a second later `The real-time glass empties after 1.0 real seconds.`, and about a second after that `The game-time glass empties after 2.0 real seconds.` A busy first frame can make either number a tenth more.
                    """,
                Troubleshooting = """
                    - The game-time glass empties first, after 1.0 seconds: the time scale isn't 0.5. Check `Time.timeScale = 0.5f;` is in Start, above the StartCoroutine lines.
                    - The numbers are 1.1 and 2.1: the first frame was busy. That's fine: what matters is that the real-time glass empties about a second before the game-time one.
                    - Lines from other Practice scripts get in the way: switch their game objects off in the Inspector while you try this.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.8.2.d1",
                Prompt = """
                    The gate grinds open before anyone touches the lever: this logs `0.0s: the gate grinds open.` as its second line. Fix it so it logs:

                    ```text
                    0.0s: the gate waits for its lever.
                    1.0s: Ayla pulls the lever.
                    1.0s: the gate grinds open.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    Hero ayla = new GameObject("Ayla").AddComponent<Hero>();
                    ayla.Gate = gate;
                    Application.Run();

                    public class Gate : MonoBehaviour
                    {
                        private bool _leverPulled;

                        void Start()
                        {
                            StartCoroutine(Open());
                        }

                        public void PullLever()
                        {
                            _leverPulled = true;
                        }

                        private IEnumerator Open()
                        {
                            Debug.Log($"{Time.time:F1}s: the gate waits for its lever.");
                            yield return new WaitWhile(() => _leverPulled);
                            Debug.Log($"{Time.time:F1}s: the gate grinds open.");
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Gate? Gate;

                        void Update()
                        {
                            if (Time.time >= 1f && Gate != null)
                            {
                                Debug.Log($"{Time.time:F1}s: {name} pulls the lever.");
                                Gate.PullLever();
                                enabled = false;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: the gate waits for its lever.\n1.0s: Ayla pulls the lever.\n1.0s: the gate grinds open.",
                Hint = "Read the wait aloud: wait while the lever is pulled. It isn't pulled at the start, so there's nothing to wait for. Which instruction waits until something becomes true?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    Hero ayla = new GameObject("Ayla").AddComponent<Hero>();
                    ayla.Gate = gate;
                    Application.Run();

                    public class Gate : MonoBehaviour
                    {
                        private bool _leverPulled;

                        void Start()
                        {
                            StartCoroutine(Open());
                        }

                        public void PullLever()
                        {
                            _leverPulled = true;
                        }

                        private IEnumerator Open()
                        {
                            Debug.Log($"{Time.time:F1}s: the gate waits for its lever.");
                            yield return new WaitUntil(() => _leverPulled);
                            Debug.Log($"{Time.time:F1}s: the gate grinds open.");
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Gate? Gate;

                        void Update()
                        {
                            if (Time.time >= 1f && Gate != null)
                            {
                                Debug.Log($"{Time.time:F1}s: {name} pulls the lever.");
                                Gate.PullLever();
                                enabled = false;
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.8.2.d2",
                Prompt = """
                    This won't build: **CS1624**, The body of 'DartTrap.Start()' cannot be an iterator block because 'void' is not an iterator interface type. Fix it so it logs:

                    ```text
                    0.0s: click!
                    1.5s: a dart flies from the wall.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Dart Trap").AddComponent<DartTrap>();
                    Application.Run();

                    public class DartTrap : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: click!");
                            yield return new WaitForSeconds(1.5f);
                            Debug.Log($"{Time.time:F1}s: a dart flies from the wall.");
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: click!\n1.5s: a dart flies from the wall.",
                Hint = "A method with a yield return is an iterator, and Unity runs a Start that is one as a coroutine. What return type does a coroutine have?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Dart Trap").AddComponent<DartTrap>();
                    Application.Run();

                    public class DartTrap : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            Debug.Log($"{Time.time:F1}s: click!");
                            yield return new WaitForSeconds(1.5f);
                            Debug.Log($"{Time.time:F1}s: a dart flies from the wall.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a yield instruction?",
                null,
                ["What a coroutine yields to say how long to wait, such as new WaitForSeconds(2), or null for the next frame", "A method that starts a coroutine", "The last line of a coroutine", "A warning Unity logs when a coroutine waits too long"],
                0,
                "Unity reads what was yielded and waits that long before carrying the coroutine on."),
            new QuizQuestion(
                "What's the difference between WaitUntil and WaitWhile?",
                null,
                ["WaitUntil waits until its condition is true; WaitWhile waits for as long as it's true", "WaitUntil waits seconds; WaitWhile waits frames", "WaitWhile checks every second; WaitUntil every frame", "There's none: they're two names for the same thing"],
                0,
                "Both check a lambda once a frame, after Update. They just want opposite answers before they let the coroutine carry on."),
            new QuizQuestion(
                "The time scale is 0. A coroutine yields new WaitForSeconds(1f). What happens?",
                null,
                ["It waits for ever, because game time has stopped", "It carries on after one real second", "It carries on at once", "Unity throws an exception"],
                0,
                "WaitForSeconds waits game time, and at a time scale of 0 game time doesn't pass. WaitForSecondsRealtime would end after a real second."),
            new QuizQuestion(
                "What does `yield return StartCoroutine(Chant());` do?",
                null,
                ["Starts Chant and waits until it's over before carrying on", "Starts Chant and carries straight on", "Waits one frame, then starts Chant", "Stops Chant"],
                0,
                "StartCoroutine gives back a Coroutine, and yielding a Coroutine waits for it to finish."),
            new QuizQuestion(
                "How do you make Start itself wait?",
                null,
                ["Give it the return type IEnumerator, so Unity runs it as a coroutine", "Call StartCoroutine(Start())", "Put a while loop in it", "You can't: only other methods can wait"],
                0,
                "`IEnumerator Start()` with yield returns inside is a coroutine that Unity starts for you."),
        ],
        RecapCards =
        [
            new RecapCard("5.8.2.c1", "What is a yield instruction?", "What a coroutine yields to say how long to wait, such as new WaitForSeconds(2), or null for the next frame."),
            new RecapCard("5.8.2.c2", "How do you wait until a condition is true, and while one is true?", "yield return new WaitUntil(() => condition); and yield return new WaitWhile(() => condition);. Unity checks them once a frame, after Update."),
            new RecapCard("5.8.2.c3", "WaitForSeconds or WaitForSecondsRealtime?", "WaitForSeconds waits game time, which the time scale speeds up, slows or stops. WaitForSecondsRealtime waits real time, whatever the time scale."),
            new RecapCard("5.8.2.c4", "How does a coroutine wait for another to finish?", "yield return StartCoroutine(Other()); because a Coroutine is a yield instruction too."),
        ],
    };

    private static LessonContent StoppingCoroutines() => new()
    {
        LessonId = "5.8.3",
        Concept = """
            A fuse is hissing its way towards a barrel of black powder. Ayla stamps on it. The coroutine counting down to the BOOM has to stop, there and then, before it reaches its end. Plans change in games all the time: a spell is broken, a door is jammed, a guard hears a noise. So you need a way to stop a coroutine from outside it.

            **Keep what StartCoroutine gives back.** StartCoroutine returns a Coroutine: Unity's object for one running coroutine. It has nothing for you to read. It's a ticket, which you keep in a field and hand back to `StopCoroutine` when you want that coroutine stopped.

            **Why you'd want it.** The fuse's coroutine knows how to burn; something else, the hero, decides when it stops. Keeping the ticket lets any method of the script stop exactly that coroutine, and no other.

            Think of a cloakroom ticket. You hand in your coat and get a ticket back. Later, the ticket, not a description of the coat, is how you get that one coat back.

            **The smallest program:**

            ```
            using System.Collections;
            using Sharpen.Engine;

            new GameObject("Fuse").AddComponent<Fuse>();
            Application.Run();

            public class Fuse : MonoBehaviour
            {
                private Coroutine? _burning;

                void Start()
                {
                    _burning = StartCoroutine(Burn());
                    StartCoroutine(StampOut());
                }

                private IEnumerator Burn()
                {
                    for (int left = 3; left > 0; left--)
                    {
                        Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                        yield return new WaitForSeconds(0.5f);
                    }

                    Debug.Log($"{Time.time:F1}s: BOOM!");
                    _burning = null;
                }

                private IEnumerator StampOut()
                {
                    yield return new WaitForSeconds(1.2f);
                    if (_burning != null)
                    {
                        StopCoroutine(_burning);
                        _burning = null;
                        Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                    }
                }
            }
            ```

            ```text
            0.0s: the fuse hisses. 3 left.
            0.5s: the fuse hisses. 2 left.
            1.0s: the fuse hisses. 1 left.
            1.2s: Ayla stamps out the fuse.
            ```

            **Piece by piece:**

            - `private Coroutine? _burning;` holds the ticket. It's null while no fuse is burning, so the type has a ?.
            - `_burning = StartCoroutine(Burn());` starts the coroutine and keeps its ticket.
            - `StopCoroutine(_burning);` stops it. It never carries on from its yield return: no more hisses, and no BOOM.
            - `_burning = null;`, both after stopping it and when Burn ends by itself, so the field always says whether the fuse is burning. Check it before stopping: in Unity, StopCoroutine(null) throws a NullReferenceException.

            **Stopping them all.** `StopAllCoroutines();` stops every coroutine this script started, and none of other scripts'.

            **Other ways a coroutine stops.** Unity's manual lists two more. A coroutine stops when its game object is switched off, so that its activeSelf becomes false, and switching it on again doesn't bring the coroutine back: start it again if you want it. It also stops when its script is destroyed with Destroy, as it is when its game object is. But switching the script off with `enabled = false;` does not stop its coroutines: they carry on.

            **The rules:**

            1. Keep the Coroutine that StartCoroutine gives back, in a field, to stop it later.
            2. `StopCoroutine(ticket)` stops that coroutine; `StopAllCoroutines()` stops all of this script's.
            3. Check the field isn't null before stopping, and set it to null once the coroutine is stopped or over.
            4. Switching the game object off, or destroying the script, stops its coroutines for good.
            5. `enabled = false;` doesn't stop coroutines.

            **Common mistakes:**

            - `StopCoroutine(Burn());` This makes a brand new enumerator, which was never started, and asks Unity to stop that. The running Burn carries on.
            - Expecting `enabled = false;` to stop a coroutine. It stops Update, not coroutines.
            - Starting a coroutine on a script whose game object is switched off. It doesn't start: Unity logs a red error saying the game object is inactive.
            - A coroutine with `while (true)` and nothing to stop it. It never ends, and on your phone the game never ends either.
            """,
        UnderTheHood = """
            **What stopping does.** Unity keeps each running coroutine in a list, with its script. StopCoroutine takes it out of that list. Its enumerator is never asked for MoveNext again, so the code after its yield return never runs. If something must be tidied up when it stops, such as a field, the code that stops it does that.

            **Other ways to stop.** StopCoroutine has two more forms. One takes the IEnumerator you started, if you kept it in a variable; the other takes a method's name as a string, for coroutines started by name. Unity's documentation says you must stop a coroutine the same way you started it. Keeping the Coroutine is the simplest, and it's what this course does.

            **Switched off.** When a game object is switched off, Unity calls its scripts' OnDisable (lesson 5.4.5) and stops their coroutines. Switched on again, the scripts get OnEnable, but Start never runs twice, so a coroutine started in Start stays stopped. A script whose coroutine should run whenever it's switched on starts it in OnEnable instead, from the beginning each time.

            **On your phone.** Sharpen Engine does the same as Unity: StopCoroutine, StopAllCoroutines, switching off and destroying all stop a coroutine, and enabled = false doesn't. Destroy happens at the end of the frame (lesson 5.3.8), so a coroutine still runs in that frame if it's due.
            """,
        Examples =
        [
            new WorkedExample(
                "Stamping out a fuse",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Fuse").AddComponent<Fuse>();
                Application.Run();

                public class Fuse : MonoBehaviour
                {
                    private Coroutine? _burning;

                    void Start()
                    {
                        _burning = StartCoroutine(Burn());
                        StartCoroutine(StampOut());
                    }

                    private IEnumerator Burn()
                    {
                        for (int left = 3; left > 0; left--)
                        {
                            Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                            yield return new WaitForSeconds(0.5f);
                        }

                        Debug.Log($"{Time.time:F1}s: BOOM!");
                        _burning = null;
                    }

                    private IEnumerator StampOut()
                    {
                        yield return new WaitForSeconds(1.2f);
                        if (_burning != null)
                        {
                            StopCoroutine(_burning);
                            _burning = null;
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: the fuse hisses. 3 left.
                0.5s: the fuse hisses. 2 left.
                1.0s: the fuse hisses. 1 left.
                1.2s: Ayla stamps out the fuse.
                ```

                Burn hisses every half second, and would go BOOM at 1.5 seconds. StampOut waits 1.2 seconds, finds the fuse still burning, and stops Burn with its ticket. With both coroutines over, the game ends.

                **Try this:** change StampOut's wait to 1.8f. Now the fuse goes BOOM at 1.5s, Burn sets `_burning` back to null, and at 1.8 seconds StampOut finds nothing to stamp out, so it logs nothing.
                """),
            new WorkedExample(
                "Switched off, and on again",
                """
                using System.Collections;
                using Sharpen.Engine;

                GameObject brazier = new GameObject("Brazier");
                brazier.AddComponent<Flame>();
                Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                keeper.Brazier = brazier;
                Application.Run();

                public class Flame : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Flicker());
                    }

                    private IEnumerator Flicker()
                    {
                        while (true)
                        {
                            Debug.Log($"{Time.time:F1}s: the flame flickers.");
                            yield return new WaitForSeconds(0.5f);
                        }
                    }
                }

                public class Keeper : MonoBehaviour
                {
                    public GameObject? Brazier;

                    IEnumerator Start()
                    {
                        if (Brazier == null)
                        {
                            Debug.LogError($"{name} has no brazier to tend. Link one in the Inspector.");
                            yield break;
                        }

                        yield return new WaitForSeconds(1.2f);
                        Brazier.SetActive(false);
                        Debug.Log($"{Time.time:F1}s: the keeper covers the brazier.");
                        yield return new WaitForSeconds(1f);
                        Brazier.SetActive(true);
                        Debug.Log($"{Time.time:F1}s: the keeper uncovers it. No flame comes back.");
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: the flame flickers.
                0.5s: the flame flickers.
                1.0s: the flame flickers.
                1.2s: the keeper covers the brazier.
                2.2s: the keeper uncovers it. No flame comes back.
                ```

                Flicker never ends by itself. Switching the brazier off stops it, and switching it on again doesn't restart it: Start ran once, long ago, and won't run again. With no coroutine left, the game ends after the keeper's last line.

                **Try this:** in the keeper, replace `Brazier.SetActive(false);` with `Brazier.GetComponent<Flame>()!.enabled = false;`, and the SetActive(true) line with `Application.Quit();`. The flame keeps flickering at 1.5s and 2.0s after it's switched off: enabled = false doesn't stop coroutines.
                """),
            new WorkedExample(
                "Stopping them all",
                """
                using System.Collections;
                using Sharpen.Engine;

                Band band = new GameObject("Band").AddComponent<Band>();
                Chief chief = new GameObject("Chief").AddComponent<Chief>();
                chief.Band = band;
                Application.Run();

                public class Band : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Drum());
                        StartCoroutine(Horn());
                    }

                    public void Silence()
                    {
                        Debug.Log($"{Time.time:F1}s: the chief raises a hand. The band falls silent.");
                        StopAllCoroutines();
                    }

                    private IEnumerator Drum()
                    {
                        while (true)
                        {
                            Debug.Log($"{Time.time:F1}s: boom goes the drum.");
                            yield return new WaitForSeconds(0.5f);
                        }
                    }

                    private IEnumerator Horn()
                    {
                        while (true)
                        {
                            yield return new WaitForSeconds(0.6f);
                            Debug.Log($"{Time.time:F1}s: the horn blares.");
                        }
                    }
                }

                public class Chief : MonoBehaviour
                {
                    public Band? Band;

                    IEnumerator Start()
                    {
                        yield return new WaitForSeconds(1.3f);
                        if (Band != null)
                        {
                            Band.Silence();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: boom goes the drum.
                0.5s: boom goes the drum.
                0.6s: the horn blares.
                1.0s: boom goes the drum.
                1.2s: the horn blares.
                1.3s: the chief raises a hand. The band falls silent.
                ```

                The band has two endless coroutines and keeps no tickets: StopAllCoroutines stops both at once. The chief's own coroutine is on the chief's script, so it isn't stopped, and it ends normally. Silence is a public method, so the chief asks the band to go quiet, and the band does the stopping.

                **Try this:** put `StopAllCoroutines();` above the log line in Silence. Nothing changes: stopping happens straight away, but the rest of the method still runs.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Fuse").AddComponent<Fuse>();
                Application.Run();

                public class Fuse : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Burn());
                        StartCoroutine(StampOut());
                    }

                    private IEnumerator Burn()
                    {
                        yield return new WaitForSeconds(1f);
                        Debug.Log("BOOM!");
                    }

                    private IEnumerator StampOut()
                    {
                        yield return new WaitForSeconds(0.5f);
                        StopCoroutine(Burn());
                        Debug.Log("Stamped out.");
                    }
                }
                """,
                "What does this print?",
                ["Stamped out., then BOOM!", "Stamped out. only", "BOOM! only", "BOOM!, then Stamped out."],
                0,
                "`Burn()` makes a new enumerator that was never started, so StopCoroutine stops nothing that's running. The real Burn carries on and goes BOOM at 1 second. Keep the Coroutine from StartCoroutine to stop the right one."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Lantern").AddComponent<Lantern>();
                Application.Run();

                public class Lantern : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        enabled = false;
                        for (int glow = 1; glow <= 3; glow++)
                        {
                            yield return new WaitForSeconds(0.5f);
                            Debug.Log($"Glow {glow}");
                        }
                    }
                }
                """,
                "What does this print?",
                ["Glow 1, Glow 2 and Glow 3", "Nothing: the script is switched off", "Glow 1 only", "It throws an exception"],
                0,
                "enabled = false stops a script's Update, not its coroutines. The coroutine carries on and glows three times."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Camp").AddComponent<Camp>();
                Application.Run();

                public class Camp : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Sing());
                        StartCoroutine(Crackle());
                        StopAllCoroutines();
                        Debug.Log("Quiet.");
                    }

                    private IEnumerator Sing()
                    {
                        Debug.Log("A song begins.");
                        yield return new WaitForSeconds(1f);
                        Debug.Log("The song ends.");
                    }

                    private IEnumerator Crackle()
                    {
                        Debug.Log("The fire crackles.");
                        yield return new WaitForSeconds(1f);
                        Debug.Log("The fire dies down.");
                    }
                }
                """,
                "What does this print?",
                ["A song begins., The fire crackles., Quiet.", "Quiet. only", "All five lines", "A song begins., The fire crackles., The song ends., The fire dies down., Quiet."],
                0,
                "Each coroutine runs to its first yield return inside StartCoroutine, so both first lines are logged. Then StopAllCoroutines stops both, so neither carries on after its wait."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.8.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Keep the ticket",
                Prompt = """
                    Ayla's foot comes down at 1.7 seconds, but the fuse still goes BOOM at 2.0. Keep the Coroutine that StartCoroutine gives back for Burn in a field `private Coroutine? _burning;`, and have StampOut stop it, if it isn't null, and set it back to null. Burn sets it to null too when it ends by itself. It should log:

                    ```text
                    0.0s: the fuse hisses. 4 left.
                    0.5s: the fuse hisses. 3 left.
                    1.0s: the fuse hisses. 2 left.
                    1.5s: the fuse hisses. 1 left.
                    1.7s: Ayla stamps out the fuse.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Fuse").AddComponent<Fuse>();
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Burn());
                            StartCoroutine(StampOut());
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = 4; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(0.5f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                        }

                        private IEnumerator StampOut()
                        {
                            yield return new WaitForSeconds(1.7f);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: the fuse hisses. 4 left.\n0.5s: the fuse hisses. 3 left.\n1.0s: the fuse hisses. 2 left.\n1.5s: the fuse hisses. 1 left.\n1.7s: Ayla stamps out the fuse.",
                MustContain = ["private Coroutine? _burning;", "_burning = StartCoroutine(Burn());", "StopCoroutine(_burning);", "_burning != null", "_burning = null;"],
                MustNotContain = ["StopCoroutine(Burn())", "1.7s"],
                Hint = "Three changes: the field, `_burning = ` in front of the first StartCoroutine, and in StampOut an if that stops the coroutine and clears the field before logging.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Fuse").AddComponent<Fuse>();
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        private Coroutine? _burning;

                        void Start()
                        {
                            _burning = StartCoroutine(Burn());
                            StartCoroutine(StampOut());
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = 4; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(0.5f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }

                        private IEnumerator StampOut()
                        {
                            yield return new WaitForSeconds(1.7f);
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                                Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.3.e2",
                Tier = ExerciseTier.Core,
                Title = "The gong",
                Prompt = """
                    Write a program with a game object called `Shrine` holding a script `Shrine`. Its Start starts two coroutines, keeping the first one's Coroutine in a field `_chanting`. `Chant` never ends by itself: in a `while (true)` loop it logs that the monks chant, then waits 0.4 seconds. `Gong` waits 1.4 seconds, stops the chant if it's running, sets the field to null, and logs that the gong sounds:

                    ```text
                    0.0s: the monks chant.
                    0.4s: the monks chant.
                    0.8s: the monks chant.
                    1.2s: the monks chant.
                    1.4s: a gong sounds, and the chanting stops.
                    ```
                    """,
                ExpectedOutput = "0.0s: the monks chant.\n0.4s: the monks chant.\n0.8s: the monks chant.\n1.2s: the monks chant.\n1.4s: a gong sounds, and the chanting stops.",
                MustContain = ["private Coroutine? _chanting;", "_chanting = StartCoroutine(Chant());", "while (true)", "StopCoroutine(_chanting);", "new WaitForSeconds(1.4f)"],
                MustNotContain = ["1.4s", "0.4s"],
                Hint = "Without the gong, Chant would run for ever, and so would the game. The gong's if is the same shape as StampOut's in the lesson.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Shrine").AddComponent<Shrine>();
                    Application.Run();

                    public class Shrine : MonoBehaviour
                    {
                        private Coroutine? _chanting;

                        void Start()
                        {
                            _chanting = StartCoroutine(Chant());
                            StartCoroutine(Gong());
                        }

                        private IEnumerator Chant()
                        {
                            while (true)
                            {
                                Debug.Log($"{Time.time:F1}s: the monks chant.");
                                yield return new WaitForSeconds(0.4f);
                            }
                        }

                        private IEnumerator Gong()
                        {
                            yield return new WaitForSeconds(1.4f);
                            if (_chanting != null)
                            {
                                StopCoroutine(_chanting);
                                _chanting = null;
                                Debug.Log($"{Time.time:F1}s: a gong sounds, and the chanting stops.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A cloak over the wisp",
                Prompt = """
                    Write a program with two game objects. `Wisp` holds a script `Wisp`, whose Start starts an endless coroutine `Glow` that logs that the wisp glows every half second. `Ayla` holds a script `Hunter` with a public reference field `Wisp` for a GameObject, linked by the set-up lines. Hunter's Start is a coroutine: it logs an error and stops if nothing's linked; otherwise it waits 1.2 seconds, switches the wisp's game object off with SetActive, and logs:

                    ```text
                    0.0s: the wisp glows.
                    0.5s: the wisp glows.
                    1.0s: the wisp glows.
                    1.2s: Ayla throws her cloak over the wisp.
                    ```

                    Switching the wisp off stops its coroutine, so the game ends there.
                    """,
                ExpectedOutput = "0.0s: the wisp glows.\n0.5s: the wisp glows.\n1.0s: the wisp glows.\n1.2s: Ayla throws her cloak over the wisp.",
                MustContain = ["IEnumerator Glow()", "while (true)", "public GameObject? Wisp;", "Wisp.SetActive(false);", "IEnumerator Start()", "{name}"],
                MustNotContain = ["StopCoroutine", "StopAllCoroutines", "1.2s"],
                Hint = "No ticket this time: switching a game object off stops the coroutines of its scripts. The hunter's name comes from `{name}`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    GameObject wisp = new GameObject("Wisp");
                    wisp.AddComponent<Wisp>();
                    Hunter ayla = new GameObject("Ayla").AddComponent<Hunter>();
                    ayla.Wisp = wisp;
                    Application.Run();

                    public class Wisp : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Glow());
                        }

                        private IEnumerator Glow()
                        {
                            while (true)
                            {
                                Debug.Log($"{Time.time:F1}s: the wisp glows.");
                                yield return new WaitForSeconds(0.5f);
                            }
                        }
                    }

                    public class Hunter : MonoBehaviour
                    {
                        public GameObject? Wisp;

                        IEnumerator Start()
                        {
                            if (Wisp == null)
                            {
                                Debug.LogError($"{name} has no wisp to catch. Link one in the Inspector.");
                                yield break;
                            }

                            yield return new WaitForSeconds(1.2f);
                            Wisp.SetActive(false);
                            Debug.Log($"{Time.time:F1}s: {name} throws her cloak over the wisp.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.3.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: jamming the winch",
                Prompt = """
                    Without looking back, write a program with two game objects. `Portcullis` holds a script `Portcullis`. Its Start starts a coroutine `Lower`, keeping its Coroutine in a field. Lower counts the portcullis down from 4 feet to 1, logging each drop and waiting 0.4 seconds after it, then logs that it slams shut. A public method `Jam()` stops Lower if it's running and clears the field.

                    `Ayla` holds a script `Hero` with a public reference field `Portcullis`. Its Start is a coroutine that waits 1 second, logs, and calls `Jam()` (log an error and stop if nothing's linked):

                    ```text
                    0.0s: the portcullis drops to 4 feet.
                    0.4s: the portcullis drops to 3 feet.
                    0.8s: the portcullis drops to 2 feet.
                    1.0s: Ayla jams the winch with her sword.
                    ```
                    """,
                ExpectedOutput = "0.0s: the portcullis drops to 4 feet.\n0.4s: the portcullis drops to 3 feet.\n0.8s: the portcullis drops to 2 feet.\n1.0s: Ayla jams the winch with her sword.",
                MustContain = ["private Coroutine? _lowering;", "StartCoroutine(Lower())", "public void Jam()", "StopCoroutine(_lowering);", "_lowering = null;", "Portcullis.Jam();"],
                MustNotContain = ["4 feet", "1.0s"],
                Hint = "The portcullis keeps the ticket and stops its own coroutine; the hero only calls Jam. Lower's loop counts feet down: `for (int feet = 4; feet >= 1; feet--)`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Portcullis portcullis = new GameObject("Portcullis").AddComponent<Portcullis>();
                    Hero ayla = new GameObject("Ayla").AddComponent<Hero>();
                    ayla.Portcullis = portcullis;
                    Application.Run();

                    public class Portcullis : MonoBehaviour
                    {
                        private Coroutine? _lowering;

                        void Start()
                        {
                            _lowering = StartCoroutine(Lower());
                        }

                        public void Jam()
                        {
                            if (_lowering != null)
                            {
                                StopCoroutine(_lowering);
                                _lowering = null;
                            }
                        }

                        private IEnumerator Lower()
                        {
                            for (int feet = 4; feet >= 1; feet--)
                            {
                                Debug.Log($"{Time.time:F1}s: the portcullis drops to {feet} feet.");
                                yield return new WaitForSeconds(0.4f);
                            }

                            Debug.Log($"{Time.time:F1}s: the portcullis slams shut.");
                            _lowering = null;
                        }
                    }

                    public class Hero : MonoBehaviour
                    {
                        public Portcullis? Portcullis;

                        IEnumerator Start()
                        {
                            if (Portcullis == null)
                            {
                                Debug.LogError($"{name} has no portcullis to jam. Link one in the Inspector.");
                                yield break;
                            }

                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: {name} jams the winch with her sword.");
                            Portcullis.Jam();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Dispelled for real",
                Prompt = """
                    The mage dispels the ward at 1.2 seconds, but Dispel only switches the script off, so the ward keeps humming. Make Dispel stop the ward's coroutines with StopAllCoroutines instead:

                    ```text
                    0.0s: the ward hums.
                    0.5s: the ward hums.
                    1.0s: the ward hums.
                    1.2s: the ward is dispelled.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Ward ward = new GameObject("Ward").AddComponent<Ward>();
                    Mage mage = new GameObject("Mage").AddComponent<Mage>();
                    mage.Ward = ward;
                    Application.Run();

                    public class Ward : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Hum());
                        }

                        public void Dispel()
                        {
                            enabled = false;
                            Debug.Log($"{Time.time:F1}s: the ward is dispelled.");
                        }

                        private IEnumerator Hum()
                        {
                            for (int hum = 1; hum <= 5; hum++)
                            {
                                Debug.Log($"{Time.time:F1}s: the ward hums.");
                                yield return new WaitForSeconds(0.5f);
                            }
                        }
                    }

                    public class Mage : MonoBehaviour
                    {
                        public Ward? Ward;

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(1.2f);
                            if (Ward != null)
                            {
                                Ward.Dispel();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: the ward hums.\n0.5s: the ward hums.\n1.0s: the ward hums.\n1.2s: the ward is dispelled.",
                MustContain = ["StopAllCoroutines();"],
                MustNotContain = ["enabled = false;"],
                Hint = "Switching a script off stops its Update, not its coroutines. One line in Dispel changes.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Ward ward = new GameObject("Ward").AddComponent<Ward>();
                    Mage mage = new GameObject("Mage").AddComponent<Mage>();
                    mage.Ward = ward;
                    Application.Run();

                    public class Ward : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Hum());
                        }

                        public void Dispel()
                        {
                            StopAllCoroutines();
                            Debug.Log($"{Time.time:F1}s: the ward is dispelled.");
                        }

                        private IEnumerator Hum()
                        {
                            for (int hum = 1; hum <= 5; hum++)
                            {
                                Debug.Log($"{Time.time:F1}s: the ward hums.");
                                yield return new WaitForSeconds(0.5f);
                            }
                        }
                    }

                    public class Mage : MonoBehaviour
                    {
                        public Ward? Ward;

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(1.2f);
                            if (Ward != null)
                            {
                                Ward.Dispel();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The guard starts again",
                Prompt = """
                    Write a program with a game object called `Guard` holding a script `Guard`, with a field `private Coroutine? _patrol;`. Its Start starts `Patrol`, keeping the ticket, and `Listen`.

                    Patrol walks to posts 1 to 3, logging each and waiting half a second after it, and clears the field when it's done. Listen waits 0.7 seconds, stops the patrol if it's running, clears the field and logs a noise; then waits half a second, logs that all is quiet, and starts the patrol again from post 1, keeping the new ticket:

                    ```text
                    0.0s: the guard walks to post 1.
                    0.5s: the guard walks to post 2.
                    0.7s: a noise! The guard stops to listen.
                    1.2s: all quiet. The guard starts his round again.
                    1.2s: the guard walks to post 1.
                    1.7s: the guard walks to post 2.
                    2.2s: the guard walks to post 3.
                    ```
                    """,
                ExpectedOutput = "0.0s: the guard walks to post 1.\n0.5s: the guard walks to post 2.\n0.7s: a noise! The guard stops to listen.\n1.2s: all quiet. The guard starts his round again.\n1.2s: the guard walks to post 1.\n1.7s: the guard walks to post 2.\n2.2s: the guard walks to post 3.",
                MustContain = ["private Coroutine? _patrol;", "_patrol = StartCoroutine(Patrol());", "StopCoroutine(_patrol);", "IEnumerator Listen()"],
                MustNotContain = ["post 1.", "0.7s", "2.2s"],
                Hint = "A stopped coroutine can't be carried on, but you can start a new one. The second `_patrol = StartCoroutine(Patrol());` goes at the end of Listen, and runs Patrol to its first wait at once.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Guard").AddComponent<Guard>();
                    Application.Run();

                    public class Guard : MonoBehaviour
                    {
                        private Coroutine? _patrol;

                        void Start()
                        {
                            _patrol = StartCoroutine(Patrol());
                            StartCoroutine(Listen());
                        }

                        private IEnumerator Patrol()
                        {
                            for (int post = 1; post <= 3; post++)
                            {
                                Debug.Log($"{Time.time:F1}s: the guard walks to post {post}.");
                                yield return new WaitForSeconds(0.5f);
                            }

                            _patrol = null;
                        }

                        private IEnumerator Listen()
                        {
                            yield return new WaitForSeconds(0.7f);
                            if (_patrol != null)
                            {
                                StopCoroutine(_patrol);
                                _patrol = null;
                            }

                            Debug.Log($"{Time.time:F1}s: a noise! The guard stops to listen.");
                            yield return new WaitForSeconds(0.5f);
                            Debug.Log($"{Time.time:F1}s: all quiet. The guard starts his round again.");
                            _patrol = StartCoroutine(Patrol());
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Burning the web",
                Prompt = """
                    Write a program with two game objects. `Web` holds a script `Web`: its Start starts an endless coroutine that logs that the web trembles every half second, and its OnDestroy logs `The web burns away.` `Ayla` holds a script `Torchbearer` with a public reference field `Web` for a GameObject. Her Start is a coroutine: it logs an error and stops if nothing's linked; otherwise it waits 1.2 seconds, logs, and destroys the web's game object with Destroy:

                    ```text
                    0.0s: the web trembles.
                    0.5s: the web trembles.
                    1.0s: the web trembles.
                    1.2s: Ayla puts her torch to the web.
                    The web burns away.
                    ```
                    """,
                ExpectedOutput = "0.0s: the web trembles.\n0.5s: the web trembles.\n1.0s: the web trembles.\n1.2s: Ayla puts her torch to the web.\nThe web burns away.",
                MustContain = ["void OnDestroy()", "Destroy(Web);", "while (true)", "public GameObject? Web;"],
                MustNotContain = ["StopCoroutine", "StopAllCoroutines", "SetActive", "1.2s"],
                Hint = "Destroying the game object destroys its scripts, and that stops their coroutines. Destroy happens at the end of the frame, so OnDestroy's line comes after Ayla's.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    GameObject web = new GameObject("Web");
                    web.AddComponent<Web>();
                    Torchbearer ayla = new GameObject("Ayla").AddComponent<Torchbearer>();
                    ayla.Web = web;
                    Application.Run();

                    public class Web : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Tremble());
                        }

                        void OnDestroy()
                        {
                            Debug.Log("The web burns away.");
                        }

                        private IEnumerator Tremble()
                        {
                            while (true)
                            {
                                Debug.Log($"{Time.time:F1}s: the web trembles.");
                                yield return new WaitForSeconds(0.5f);
                            }
                        }
                    }

                    public class Torchbearer : MonoBehaviour
                    {
                        public GameObject? Web;

                        IEnumerator Start()
                        {
                            if (Web == null)
                            {
                                Debug.LogError($"{name} has no web to burn. Link one in the Inspector.");
                                yield break;
                            }

                            yield return new WaitForSeconds(1.2f);
                            Debug.Log($"{Time.time:F1}s: {name} puts her torch to the web.");
                            Destroy(Web);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A shield that refreshes",
                Prompt = """
                    In many games, casting a shield again while it's up doesn't add a second shield: it starts the old one's time again. Write a program with two game objects. `Ward Stone` holds a script `WardStone` with a public method `Raise()`. Raise stops the shield's fading coroutine if one is running, logs that the shield flares up, and starts `Fade` again, keeping its ticket. Fade waits 1 second, logs that the shield fades, and clears the ticket.

                    `Ayla` holds a script `Mage` with a public reference field `Stone`. Her Start is a coroutine (log an error and stop if nothing's linked) that calls Raise at once, again 0.6 seconds later, and again 1.4 seconds after that:

                    ```text
                    0.0s: the shield flares up.
                    0.6s: the shield flares up.
                    1.6s: the shield fades.
                    2.0s: the shield flares up.
                    3.0s: the shield fades.
                    ```

                    The second Raise comes while the first shield is still up, so that shield never fades: the new one lasts until 1.6.
                    """,
                ExpectedOutput = "0.0s: the shield flares up.\n0.6s: the shield flares up.\n1.6s: the shield fades.\n2.0s: the shield flares up.\n3.0s: the shield fades.",
                MustContain = ["public void Raise()", "private Coroutine? _fading;", "StopCoroutine(_fading);", "_fading = StartCoroutine(Fade());", "_fading = null;", "Stone.Raise();"],
                MustNotContain = ["1.6s", "3.0s", "StopAllCoroutines"],
                Hint = "Raise: if `_fading` isn't null, stop it; then log, then start Fade and keep the ticket. Fade's last line sets `_fading` to null, so the next Raise knows nothing is running.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    WardStone stone = new GameObject("Ward Stone").AddComponent<WardStone>();
                    Mage ayla = new GameObject("Ayla").AddComponent<Mage>();
                    ayla.Stone = stone;
                    Application.Run();

                    public class WardStone : MonoBehaviour
                    {
                        private Coroutine? _fading;

                        public void Raise()
                        {
                            if (_fading != null)
                            {
                                StopCoroutine(_fading);
                            }

                            Debug.Log($"{Time.time:F1}s: the shield flares up.");
                            _fading = StartCoroutine(Fade());
                        }

                        private IEnumerator Fade()
                        {
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: the shield fades.");
                            _fading = null;
                        }
                    }

                    public class Mage : MonoBehaviour
                    {
                        public WardStone? Stone;

                        IEnumerator Start()
                        {
                            if (Stone == null)
                            {
                                Debug.LogError($"{name} has no ward stone. Link one in the Inspector.");
                                yield break;
                            }

                            Stone.Raise();
                            yield return new WaitForSeconds(0.6f);
                            Stone.Raise();
                            yield return new WaitForSeconds(1.4f);
                            Stone.Raise();
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.8.3.pc1",
                Title = "A fuse you can stamp out",
                Steps = """
                    1. Open Practice. Make a MonoBehaviour Script called Fuse with the code below. In Unity the field has no ?, and the times are counted from when the fuse is lit.
                    2. Put it on a new empty game object called Fuse, save the scene, and press Play. Wait two seconds, read the Console window, and stop.

                    ```
                    using System.Collections;
                    using UnityEngine;

                    public class Fuse : MonoBehaviour
                    {
                        private Coroutine _burning;
                        private float _litAt;

                        void Start()
                        {
                            _litAt = Time.time;
                            _burning = StartCoroutine(Burn());
                            StartCoroutine(StampOut());
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = 3; left > 0; left--)
                            {
                                Debug.Log($"{Time.time - _litAt:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(0.5f);
                            }

                            Debug.Log($"{Time.time - _litAt:F1}s: BOOM!");
                            _burning = null;
                        }

                        private IEnumerator StampOut()
                        {
                            yield return new WaitForSeconds(1.2f);
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                                Debug.Log($"{Time.time - _litAt:F1}s: Ayla stamps out the fuse.");
                            }
                        }
                    }
                    """,
                Expected = """
                    Four lines and no BOOM: `0.0s: the fuse hisses. 3 left.`, `0.5s: the fuse hisses. 2 left.`, `1.0s: the fuse hisses. 1 left.` and `1.2s: Ayla stamps out the fuse.`. On a busy PC a time can be a tenth more, such as 0.6s, as each wait ends on the first frame after its time.
                    """,
                Troubleshooting = """
                    - BOOM appears at 1.5s: StampOut stops something other than the running Burn, such as `StopCoroutine(Burn())`, or `_burning` was never given the ticket. Check the first line of Start.
                    - An error about `Coroutine?`: you copied the phone's version. In Unity the field is `private Coroutine _burning;`.
                    - Nothing appears: the Fuse game object doesn't have the script, or it's switched off in the Inspector.
                    """,
            },
            new PcTask
            {
                Id = "5.8.3.pc2",
                Title = "Switch it off in the Inspector",
                Steps = """
                    1. Make a MonoBehaviour Script called Lantern with the code below, put it on a new empty game object called Lantern, save the scene, and press Play.
                    2. While it plays, click Lantern in the Hierarchy. In the Inspector, untick the checkbox beside the Lantern script's name, to switch the script off. Watch the Console window for three seconds.
                    3. Now untick the checkbox at the top of the Inspector, beside the game object's name, to switch the whole game object off. Watch for three seconds.
                    4. Tick the game object's checkbox again, and the script's too. Watch for three seconds more, then stop.

                    ```
                    using System.Collections;
                    using UnityEngine;

                    public class Lantern : MonoBehaviour
                    {
                        private int _glows;

                        void Start()
                        {
                            StartCoroutine(Glow());
                        }

                        private IEnumerator Glow()
                        {
                            while (true)
                            {
                                _glows++;
                                Debug.Log($"The lantern glows ({_glows}).");
                                yield return new WaitForSeconds(1f);
                            }
                        }
                    }
                    """,
                Expected = """
                    A `The lantern glows` line every second, counting up. Unticking the script's checkbox changes nothing: the lines keep coming, because a disabled script's coroutines carry on. Unticking the game object's checkbox stops them for good: ticking it again brings no more lines, because the coroutine was stopped and Start doesn't run twice.
                    """,
                Troubleshooting = """
                    - There's no checkbox beside the script's name: you're looking at a different component. The Lantern script's header, under Transform, has one.
                    - Every glow shows as one line with a number beside it: Collapse is on in the Console window. Turn it off to see each line.
                    - No lines at all after pressing Play: a checkbox was unticked in Edit mode, before you pressed Play. Stop, tick both, and press Play first.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.8.3.d1",
                Prompt = """
                    Ayla stamps on the fuse at 1.2 seconds, but the barrel still goes BOOM at 1.5. Fix it so it logs:

                    ```text
                    0.0s: the fuse hisses. 3 left.
                    0.5s: the fuse hisses. 2 left.
                    1.0s: the fuse hisses. 1 left.
                    1.2s: Ayla stamps out the fuse.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Fuse").AddComponent<Fuse>();
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Burn());
                            StartCoroutine(StampOut());
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = 3; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(0.5f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                        }

                        private IEnumerator StampOut()
                        {
                            yield return new WaitForSeconds(1.2f);
                            StopCoroutine(Burn());
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: the fuse hisses. 3 left.\n0.5s: the fuse hisses. 2 left.\n1.0s: the fuse hisses. 1 left.\n1.2s: Ayla stamps out the fuse.",
                Hint = "`Burn()` makes a new enumerator every time it's called. Which object stands for the Burn that's actually running?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Fuse").AddComponent<Fuse>();
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        private Coroutine? _burning;

                        void Start()
                        {
                            _burning = StartCoroutine(Burn());
                            StartCoroutine(StampOut());
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = 3; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(0.5f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }

                        private IEnumerator StampOut()
                        {
                            yield return new WaitForSeconds(1.2f);
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                                Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.8.3.d2",
                Prompt = """
                    The keeper switches the flame off at 1.2 seconds, but it goes on flickering at 1.5. Fix the keeper so it switches off the brazier's whole game object, and it logs:

                    ```text
                    0.0s: the flame flickers.
                    0.5s: the flame flickers.
                    1.0s: the flame flickers.
                    1.2s: the keeper covers the brazier.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Flame flame = new GameObject("Brazier").AddComponent<Flame>();
                    Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                    keeper.Flame = flame;
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Flicker());
                        }

                        private IEnumerator Flicker()
                        {
                            for (int flicker = 1; flicker <= 4; flicker++)
                            {
                                Debug.Log($"{Time.time:F1}s: the flame flickers.");
                                yield return new WaitForSeconds(0.5f);
                            }
                        }
                    }

                    public class Keeper : MonoBehaviour
                    {
                        public Flame? Flame;

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(1.2f);
                            if (Flame != null)
                            {
                                Flame.enabled = false;
                                Debug.Log($"{Time.time:F1}s: the keeper covers the brazier.");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: the flame flickers.\n0.5s: the flame flickers.\n1.0s: the flame flickers.\n1.2s: the keeper covers the brazier.",
                Hint = "Switching a script off stops its Update, but not its coroutines. Switching its game object off does stop them: every component has a gameObject.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Flame flame = new GameObject("Brazier").AddComponent<Flame>();
                    Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                    keeper.Flame = flame;
                    Application.Run();

                    public class Flame : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Flicker());
                        }

                        private IEnumerator Flicker()
                        {
                            for (int flicker = 1; flicker <= 4; flicker++)
                            {
                                Debug.Log($"{Time.time:F1}s: the flame flickers.");
                                yield return new WaitForSeconds(0.5f);
                            }
                        }
                    }

                    public class Keeper : MonoBehaviour
                    {
                        public Flame? Flame;

                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(1.2f);
                            if (Flame != null)
                            {
                                Flame.gameObject.SetActive(false);
                                Debug.Log($"{Time.time:F1}s: the keeper covers the brazier.");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How do you stop one particular coroutine later?",
                null,
                ["Keep the Coroutine StartCoroutine gives back, and pass it to StopCoroutine", "Call StopCoroutine(Burn()) with the coroutine's method", "Set the script's enabled to false", "Call yield break from outside it"],
                0,
                "The Coroutine is the ticket for that one running coroutine. Calling Burn() again only makes a new enumerator, which was never started."),
            new QuizQuestion(
                "A script sets `enabled = false;` while its coroutine is waiting. What happens to the coroutine?",
                null,
                ["It carries on: disabling a script doesn't stop its coroutines", "It stops for good", "It pauses until the script is enabled again", "Unity throws an exception"],
                0,
                "Unity's manual says so plainly. Disabling stops Update; to stop a coroutine, stop it, switch the game object off, or destroy the script."),
            new QuizQuestion(
                "A game object is switched off with SetActive(false), then on again. What about the coroutine its script started in Start?",
                null,
                ["It stopped when the object was switched off, and doesn't come back", "It paused, and carries on from where it was", "It starts again from the beginning", "It was never affected"],
                0,
                "Switching the object off stops its coroutines. Start runs only once, so nothing starts the coroutine again unless your code does."),
            new QuizQuestion(
                "What does StopAllCoroutines stop?",
                null,
                ["Every coroutine this script started", "Every coroutine in the game", "Every coroutine on this game object, whichever script started it", "Only the coroutine that's running right now"],
                0,
                "It belongs to one script, and stops that script's coroutines only."),
            new QuizQuestion(
                "Why set the Coroutine field back to null when the coroutine ends or is stopped?",
                null,
                ["So the field always says whether it's running, and nothing calls StopCoroutine with a finished one or null", "Because Unity can't start a coroutine while the field holds one", "To free the script's memory at once", "Because StopCoroutine only works on null"],
                0,
                "A null check before StopCoroutine then means exactly 'if it's running'. In Unity, StopCoroutine(null) throws a NullReferenceException."),
        ],
        RecapCards =
        [
            new RecapCard("5.8.3.c1", "How do you stop a coroutine you started?", "Keep the Coroutine StartCoroutine gives back in a field, then call StopCoroutine with it, if it isn't null, and set the field to null."),
            new RecapCard("5.8.3.c2", "What does StopAllCoroutines do?", "Stops every coroutine this script started, and none of other scripts'."),
            new RecapCard("5.8.3.c3", "Which of these stop a coroutine: enabled = false, SetActive(false), Destroy?", "SetActive(false) on its game object and destroying its script do. enabled = false doesn't."),
            new RecapCard("5.8.3.c4", "Why doesn't StopCoroutine(Burn()) stop the running Burn?", "Burn() makes a new enumerator that was never started. Only the Coroutine you kept stands for the one that's running."),
        ],
    };

    private static LessonContent CoroutinesOrUpdate() => new()
    {
        LessonId = "5.8.4",
        Concept = """
            You now have two ways to make things happen over time. Update runs every frame, and fields remember where you're up to (lesson 5.4.4). A coroutine tells a story from top to bottom, pausing at its waits. Most timed things can be written either way, so the question is which reads better and does the job best.

            **The same watchman, twice:**

            ```
            using System.Collections;
            using Sharpen.Engine;

            new GameObject("North Tower").AddComponent<UpdateWatchman>();
            new GameObject("South Tower").AddComponent<CoroutineWatchman>();
            Application.Run();

            public class UpdateWatchman : MonoBehaviour
            {
                private float _nextCall = 1f;
                private int _calls;

                void Update()
                {
                    if (Time.time >= _nextCall)
                    {
                        _calls++;
                        Debug.Log($"{Time.time:F1}s: {name} calls {_calls}: all's well.");
                        _nextCall += 1f;
                        if (_calls == 3)
                        {
                            enabled = false;
                        }
                    }
                }
            }

            public class CoroutineWatchman : MonoBehaviour
            {
                void Start()
                {
                    StartCoroutine(Rounds());
                }

                private IEnumerator Rounds()
                {
                    for (int call = 1; call <= 3; call++)
                    {
                        yield return new WaitForSeconds(1f);
                        Debug.Log($"{Time.time:F1}s: {name} calls {call}: all's well.");
                    }
                }
            }
            ```

            ```text
            1.0s: North Tower calls 1: all's well.
            1.0s: South Tower calls 1: all's well.
            2.0s: North Tower calls 2: all's well.
            2.0s: South Tower calls 2: all's well.
            3.0s: North Tower calls 3: all's well.
            3.0s: South Tower calls 3: all's well.
            ```

            Both call at the same times. The Update watchman needs two fields and an if to remember when and how often; the coroutine says it in a loop. In each frame, North comes first because every Update runs before the coroutines carry on.

            **When a coroutine fits.** A story of steps, each after a wait: a trap that clicks, then fires; a speech, line by line; a door that opens, waits, and closes. Written in Update, a story needs a step number, a switch, and a field for when the next step is due. A coroutine says it the way you'd tell it.

            **When Update fits.** Something that happens every frame for as long as the script is on: health that regenerates by the second, a timer the screen shows, a check that could come true at any moment. Update is already called every frame; a coroutine that loops with yield return null does the same job, less plainly.

            **Both at once.** Often the best answer uses each for its part: Update watches, every frame, for the moment something should happen, and then starts a coroutine, once, for the story that follows. Switch Update off, or keep a bool, so it doesn't start a new coroutine every frame.

            Think of a lighthouse keeper. Watching the sea is all day, every minute: that's Update. The rescue, when a ship is in trouble, is a list of steps, one after another: that's a coroutine.

            **What they cost.** Unity's manual says each coroutine is an object, and starting coroutines frequently, such as every frame, makes work for the garbage collector (lesson 2.11.2). It suggests coroutines that live long and loop, rather than many short ones started again and again. A field in Update costs nothing extra.

            **The rules:**

            1. A sequence of steps with waits between them: a coroutine.
            2. Something done every frame, or watched every frame: Update.
            3. Mixing them, start the coroutine once, never every frame.
            4. Switching a game object off and on brings Update back but not a coroutine started in Start (lesson 5.8.3).
            5. Either way, measure time in seconds, never in frames.

            **Common mistakes:**

            - Calling StartCoroutine in Update with nothing to stop it happening again. A new coroutine starts every frame, and they all do the same thing.
            - A coroutine with `while (true)` and `yield return null` doing what Update does. It works, but it's harder to read, and harder to switch off.
            - A step number, a switch and three timing fields in Update for what's really a short story. A coroutine says it in a few lines.
            """,
        UnderTheHood = """
            **The same frame either way.** Unity calls every Update, then carries on the coroutines whose waits are over. A coroutine waiting one second and an Update checking `Time.time >= _nextCall` both act on the first frame at or after that second, which is why the two watchmen call together.

            **What switching off does.** Update depends on the script being enabled and its game object active, and comes back when they are. A coroutine depends on the game object staying active: switching it off stops the coroutine for good. That difference matters for things that come and go, such as a menu or a monster brought back from a pool. A script that must start its coroutine each time it's switched on does it in OnEnable.

            **Waiting that costs nothing.** A coroutine waiting for 10 seconds isn't run at all until the time is up: Unity only checks its clock. An Update that checks a timer runs every frame, but it's one comparison, which costs very little. With thousands of objects, both add up, and only measuring tells you which is slower: lesson 14.4.3 does that with Unity's Profiler.

            **On your phone.** Sharpen does the same: every Update first, then the coroutines whose waits are over, so a check always prints Update's line before a coroutine's in the same frame.
            """,
        Examples =
        [
            new WorkedExample(
                "The same watchman, twice",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("North Tower").AddComponent<UpdateWatchman>();
                new GameObject("South Tower").AddComponent<CoroutineWatchman>();
                Application.Run();

                public class UpdateWatchman : MonoBehaviour
                {
                    private float _nextCall = 1f;
                    private int _calls;

                    void Update()
                    {
                        if (Time.time >= _nextCall)
                        {
                            _calls++;
                            Debug.Log($"{Time.time:F1}s: {name} calls {_calls}: all's well.");
                            _nextCall += 1f;
                            if (_calls == 3)
                            {
                                enabled = false;
                            }
                        }
                    }
                }

                public class CoroutineWatchman : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Rounds());
                    }

                    private IEnumerator Rounds()
                    {
                        for (int call = 1; call <= 3; call++)
                        {
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: {name} calls {call}: all's well.");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                1.0s: North Tower calls 1: all's well.
                1.0s: South Tower calls 1: all's well.
                2.0s: North Tower calls 2: all's well.
                2.0s: South Tower calls 2: all's well.
                3.0s: North Tower calls 3: all's well.
                3.0s: South Tower calls 3: all's well.
                ```

                The Update watchman keeps the time of its next call and a count in fields, and checks the clock every frame. The coroutine watchman waits a second, three times, in a loop. They call on the same frames, and in each, Update's line comes first.

                **Try this:** make each watchman call five times. In the Update watchman that's the 3 in the if; in the coroutine, the 3 in the loop. Both still agree.
                """),
            new WorkedExample(
                "An ambush, told as a story",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Goblin Camp").AddComponent<Ambush>();
                Application.Run();

                public class Ambush : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        Debug.Log($"{Time.time:F1}s: goblins shout from the trees.");
                        yield return new WaitForSeconds(1f);
                        Debug.Log($"{Time.time:F1}s: arrows whistle past.");
                        yield return new WaitForSeconds(0.5f);
                        Debug.Log($"{Time.time:F1}s: the goblins charge!");
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: goblins shout from the trees.
                1.0s: arrows whistle past.
                1.5s: the goblins charge!
                ```

                Three steps, two waits, read from top to bottom. Here's the same ambush in Update, which prints the same three lines:

                ```
                private int _step;
                private float _nextAt;

                void Update()
                {
                    if (Time.time < _nextAt)
                    {
                        return;
                    }

                    switch (_step)
                    {
                        case 0:
                            Debug.Log($"{Time.time:F1}s: goblins shout from the trees.");
                            _nextAt = Time.time + 1f;
                            break;
                        case 1:
                            Debug.Log($"{Time.time:F1}s: arrows whistle past.");
                            _nextAt = Time.time + 0.5f;
                            break;
                        default:
                            Debug.Log($"{Time.time:F1}s: the goblins charge!");
                            enabled = false;
                            break;
                    }

                    _step++;
                }
                ```

                It works, but the story is cut into cases, and the waits hide in sums. For a story, the coroutine wins.

                **Try this:** add a fourth step to the coroutine: wait 2 seconds, then `the goblins flee.` It's two lines. In the Update version it would be a new case and a new sum.
                """),
            new WorkedExample(
                "Healing by the second, a job for Update",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Regeneration>();
                Application.Run();

                public class Regeneration : MonoBehaviour
                {
                    private const float MaxHealth = 10f;
                    private const float PerSecond = 2f;

                    private float _health = 7f;

                    void Update()
                    {
                        _health += PerSecond * Time.deltaTime;
                        if (_health >= MaxHealth)
                        {
                            _health = MaxHealth;
                            Debug.Log($"{Time.time:F1}s: {name} is fully healed, {_health} of {MaxHealth}.");
                            enabled = false;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                1.5s: Ayla is fully healed, 10 of 10.
                ```

                Health grows a little every frame, by 2 a second, which is what Update and delta time are for (lesson 5.4.4). There's no story here, only a change that goes on while it's needed. A coroutine could do it with `while (_health < MaxHealth)` and `yield return null`, but it would only be Update in disguise.

                **Try this:** start `_health` at 4. It takes 3 seconds now, and the line says 3.0s.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Bell").AddComponent<Bell>();
                Application.Run();

                public class Bell : MonoBehaviour
                {
                    private int _frames;

                    void Update()
                    {
                        _frames++;
                        StartCoroutine(Ring());
                        if (_frames == 3)
                        {
                            enabled = false;
                        }
                    }

                    private IEnumerator Ring()
                    {
                        yield return new WaitForSeconds(1f);
                        Debug.Log("Dong!");
                    }
                }
                """,
                "What does this print?",
                ["Dong! three times", "Dong! once", "Dong! for ever", "Nothing"],
                0,
                "Update runs on three frames before switching itself off, and starts a new Ring each time. Three coroutines, three Dongs, a second later."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Mill").AddComponent<Mill>();
                Application.Run();

                public class Mill : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Turn());
                    }

                    void Update()
                    {
                        Debug.Log("Update");
                        Application.Quit();
                    }

                    private IEnumerator Turn()
                    {
                        yield return null;
                        Debug.Log("The wheel turns.");
                    }
                }
                """,
                "What does this print?",
                ["Update only", "Update, then The wheel turns.", "The wheel turns., then Update", "Nothing"],
                0,
                "On frame 1, Update logs and asks to quit, and the game ends with that frame. The coroutine waits for the next frame, which never comes."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Camp").AddComponent<Camp>();
                Application.Run();

                public class Camp : MonoBehaviour
                {
                    void Start()
                    {
                        StartCoroutine(Owl());
                    }

                    void Update()
                    {
                        if (Time.time >= 1f)
                        {
                            Debug.Log("Update: the fire crackles.");
                            enabled = false;
                        }
                    }

                    private IEnumerator Owl()
                    {
                        yield return new WaitForSeconds(1f);
                        Debug.Log("Coroutine: an owl hoots.");
                    }
                }
                """,
                "Both happen at 1 second. In what order?",
                ["The fire crackles, then the owl hoots", "The owl hoots, then the fire crackles", "It changes from run to run", "Only the fire crackles"],
                0,
                "In a frame, every Update runs first, and coroutines whose waits are over carry on after."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.8.4.e1",
                Tier = ExerciseTier.Core,
                Title = "From Update to a coroutine",
                Prompt = """
                    This watchman calls three times, with two fields and an if in Update. Rewrite the script as a coroutine `Rounds`, started from Start, with a for loop and WaitForSeconds, and no Update. It still logs:

                    ```text
                    1.0s: the watchman calls 1: all's well.
                    2.0s: the watchman calls 2: all's well.
                    3.0s: the watchman calls 3: all's well.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Watchtower").AddComponent<Watchman>();
                    Application.Run();

                    public class Watchman : MonoBehaviour
                    {
                        private float _nextCall = 1f;
                        private int _calls;

                        void Update()
                        {
                            if (Time.time >= _nextCall)
                            {
                                _calls++;
                                Debug.Log($"{Time.time:F1}s: the watchman calls {_calls}: all's well.");
                                _nextCall += 1f;
                                if (_calls == 3)
                                {
                                    enabled = false;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "1.0s: the watchman calls 1: all's well.\n2.0s: the watchman calls 2: all's well.\n3.0s: the watchman calls 3: all's well.",
                MustContain = ["IEnumerator Rounds()", "StartCoroutine(Rounds())", "new WaitForSeconds(1f)", "for ("],
                MustNotContain = ["void Update()", "_nextCall"],
                Hint = "The loop counts the calls, so the `_calls` field goes too. Wait first, then call, so the first call comes at 1 second.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Watchtower").AddComponent<Watchman>();
                    Application.Run();

                    public class Watchman : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Rounds());
                        }

                        private IEnumerator Rounds()
                        {
                            for (int call = 1; call <= 3; call++)
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"{Time.time:F1}s: the watchman calls {call}: all's well.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A rockfall, as a story",
                Prompt = """
                    Write a program with a game object called `Cave Mouth` holding a script `Rockfall`, whose Start is a coroutine. It logs a rumble, waits half a second, logs pebbles falling, waits a second, and logs boulders crashing down:

                    ```text
                    0.0s: the cave rumbles.
                    0.5s: pebbles rattle down.
                    1.5s: boulders crash down!
                    ```
                    """,
                ExpectedOutput = "0.0s: the cave rumbles.\n0.5s: pebbles rattle down.\n1.5s: boulders crash down!",
                MustContain = ["IEnumerator Start()", "new WaitForSeconds(0.5f)", "new WaitForSeconds(1f)", "{Time.time:F1}"],
                MustNotContain = ["void Update()", "1.5s"],
                Hint = "Three logs and two waits, top to bottom, in an IEnumerator Start.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Cave Mouth").AddComponent<Rockfall>();
                    Application.Run();

                    public class Rockfall : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            Debug.Log($"{Time.time:F1}s: the cave rumbles.");
                            yield return new WaitForSeconds(0.5f);
                            Debug.Log($"{Time.time:F1}s: pebbles rattle down.");
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: boulders crash down!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Update in disguise",
                Prompt = """
                    This regeneration is a coroutine that loops once a frame: Update in disguise. Rewrite it with Update instead: each frame, add 2 a second, and once `_health` reaches 10, log and switch the script off. No coroutine at all:

                    ```text
                    1.5s: Ayla is fully healed.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Regeneration>();
                    Application.Run();

                    public class Regeneration : MonoBehaviour
                    {
                        private float _health = 7f;

                        void Start()
                        {
                            StartCoroutine(Regenerate());
                        }

                        private IEnumerator Regenerate()
                        {
                            while (_health < 10f)
                            {
                                _health += 2f * Time.deltaTime;
                                yield return null;
                            }

                            Debug.Log($"{Time.time:F1}s: {name} is fully healed.");
                        }
                    }
                    """,
                ExpectedOutput = "1.5s: Ayla is fully healed.",
                MustContain = ["void Update()", "_health += 2f * Time.deltaTime;", "if (_health >= 10f)", "enabled = false;"],
                MustNotContain = ["IEnumerator", "StartCoroutine", "yield"],
                Hint = "Update adds, then checks with `>=`. Switching the script off is what stops it, and with nothing left to run, the game ends.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<Regeneration>();
                    Application.Run();

                    public class Regeneration : MonoBehaviour
                    {
                        private float _health = 7f;

                        void Update()
                        {
                            _health += 2f * Time.deltaTime;
                            if (_health >= 10f)
                            {
                                Debug.Log($"{Time.time:F1}s: {name} is fully healed.");
                                enabled = false;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.4.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: two lighthouses",
                Prompt = """
                    Without looking back, write a program with two game objects, `Old Light` and `New Light`. Old Light's script `UpdateBeacon` flashes in Update, keeping the time of its next flash and a count in fields; New Light's script `CoroutineBeacon` flashes in a coroutine with a loop. Each flashes every 2 seconds, twice, and then stops:

                    ```text
                    2.0s: Old Light flashes (1).
                    2.0s: New Light flashes (1).
                    4.0s: Old Light flashes (2).
                    4.0s: New Light flashes (2).
                    ```
                    """,
                ExpectedOutput = "2.0s: Old Light flashes (1).\n2.0s: New Light flashes (1).\n4.0s: Old Light flashes (2).\n4.0s: New Light flashes (2).",
                MustContain = ["class UpdateBeacon", "class CoroutineBeacon", "void Update()", "Time.time >=", "new WaitForSeconds(2f)", "{name}"],
                MustNotContain = ["Old Light flashes", "New Light flashes", "4.0s"],
                Hint = "The watchmen from the lesson, with 2 seconds between calls. Old Light's next flash starts at 2f and goes up by 2f; it switches itself off after the second.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Old Light").AddComponent<UpdateBeacon>();
                    new GameObject("New Light").AddComponent<CoroutineBeacon>();
                    Application.Run();

                    public class UpdateBeacon : MonoBehaviour
                    {
                        private float _nextFlash = 2f;
                        private int _flashes;

                        void Update()
                        {
                            if (Time.time >= _nextFlash)
                            {
                                _flashes++;
                                Debug.Log($"{Time.time:F1}s: {name} flashes ({_flashes}).");
                                _nextFlash += 2f;
                                if (_flashes == 2)
                                {
                                    enabled = false;
                                }
                            }
                        }
                    }

                    public class CoroutineBeacon : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Flash());
                        }

                        private IEnumerator Flash()
                        {
                            for (int flash = 1; flash <= 2; flash++)
                            {
                                yield return new WaitForSeconds(2f);
                                Debug.Log($"{Time.time:F1}s: {name} flashes ({flash}).");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Update watches, a coroutine tells",
                Prompt = """
                    Write a program with a game object called `Torch` holding a script `Torch`, with a private float `_fuel` starting at `0.95f`. Update burns it down by delta time. When it reaches 0, Update switches itself off and starts a coroutine `GoOut`, once. GoOut logs that the torch sputters out, waits a second, and logs that darkness falls:

                    ```text
                    0.9s: the torch sputters out.
                    1.9s: darkness falls.
                    ```

                    The first line says 0.9s because Time.time is when the frame started, a moment before the fuel ran out.
                    """,
                ExpectedOutput = "0.9s: the torch sputters out.\n1.9s: darkness falls.",
                MustContain = ["private float _fuel = 0.95f;", "_fuel -= Time.deltaTime;", "if (_fuel <= 0f)", "enabled = false;", "StartCoroutine(GoOut())", "new WaitForSeconds(1f)"],
                MustNotContain = ["0.9s", "1.9s"],
                Hint = "Inside the if: `enabled = false;` first, then StartCoroutine. A disabled script's coroutines carry on, and its Update won't start another one.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 0.95f;

                        void Update()
                        {
                            _fuel -= Time.deltaTime;
                            if (_fuel <= 0f)
                            {
                                enabled = false;
                                StartCoroutine(GoOut());
                            }
                        }

                        private IEnumerator GoOut()
                        {
                            Debug.Log($"{Time.time:F1}s: the torch sputters out.");
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: darkness falls.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A story cut into pieces",
                Prompt = """
                    This secret door opens at 1 second and closes at 2.5, with two times and two bools in Update. It's a story, so tell it as one: rewrite the script with `IEnumerator Start()`, two waits, and no fields and no Update. It still logs:

                    ```text
                    1.0s: the secret door slides open.
                    2.5s: the secret door slides shut.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Bookcase").AddComponent<SecretDoor>();
                    Application.Run();

                    public class SecretDoor : MonoBehaviour
                    {
                        private float _openAt = 1f;
                        private float _closeAt = 2.5f;
                        private bool _opened;
                        private bool _closed;

                        void Update()
                        {
                            if (!_opened && Time.time >= _openAt)
                            {
                                _opened = true;
                                Debug.Log($"{Time.time:F1}s: the secret door slides open.");
                            }

                            if (!_closed && Time.time >= _closeAt)
                            {
                                _closed = true;
                                Debug.Log($"{Time.time:F1}s: the secret door slides shut.");
                                enabled = false;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "1.0s: the secret door slides open.\n2.5s: the secret door slides shut.",
                MustContain = ["IEnumerator Start()", "new WaitForSeconds(1f)", "new WaitForSeconds(1.5f)"],
                MustNotContain = ["void Update()", "_opened", "_closed", "_openAt"],
                Hint = "Wait 1 second, open; wait the time between opening and closing, 1.5 seconds, close.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Bookcase").AddComponent<SecretDoor>();
                    Application.Run();

                    public class SecretDoor : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: the secret door slides open.");
                            yield return new WaitForSeconds(1.5f);
                            Debug.Log($"{Time.time:F1}s: the secret door slides shut.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A beacon that relights",
                Prompt = """
                    A coroutine started in Start stays stopped when its game object is switched off and on. Write a program with a game object `Beacon` holding a script `Beacon`, whose OnEnable (not Start) starts an endless coroutine `Flash`: wait half a second, log a flash, again and again. So each time the beacon is switched on, it starts flashing again.

                    A second game object, `Keeper`, holds a script `Keeper` with a public reference field `Beacon` for a GameObject. Its Start is a coroutine (log an error and stop if nothing's linked) that waits 1.2 seconds and switches the beacon off, waits 0.8 and switches it on, then waits 1.2 and switches it off again, logging before each:

                    ```text
                    0.5s: the beacon flashes.
                    1.0s: the beacon flashes.
                    1.2s: the keeper covers the beacon.
                    2.0s: the keeper uncovers the beacon.
                    2.5s: the beacon flashes.
                    3.0s: the beacon flashes.
                    3.2s: the keeper covers the beacon.
                    ```
                    """,
                ExpectedOutput = "0.5s: the beacon flashes.\n1.0s: the beacon flashes.\n1.2s: the keeper covers the beacon.\n2.0s: the keeper uncovers the beacon.\n2.5s: the beacon flashes.\n3.0s: the beacon flashes.\n3.2s: the keeper covers the beacon.",
                MustContain = ["void OnEnable()", "StartCoroutine(Flash())", "while (true)", "Beacon.SetActive(false);", "Beacon.SetActive(true);"],
                MustNotContain = ["void Start()"],
                Hint = "OnEnable runs when the script first comes on, and again every time its game object is switched back on. Switching it off stops the old Flash; switching it on starts a new one.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    GameObject beacon = new GameObject("Beacon");
                    beacon.AddComponent<Beacon>();
                    Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                    keeper.Beacon = beacon;
                    Application.Run();

                    public class Beacon : MonoBehaviour
                    {
                        void OnEnable()
                        {
                            StartCoroutine(Flash());
                        }

                        private IEnumerator Flash()
                        {
                            while (true)
                            {
                                yield return new WaitForSeconds(0.5f);
                                Debug.Log($"{Time.time:F1}s: the beacon flashes.");
                            }
                        }
                    }

                    public class Keeper : MonoBehaviour
                    {
                        public GameObject? Beacon;

                        IEnumerator Start()
                        {
                            if (Beacon == null)
                            {
                                Debug.LogError($"{name} has no beacon to tend. Link one in the Inspector.");
                                yield break;
                            }

                            yield return new WaitForSeconds(1.2f);
                            Debug.Log($"{Time.time:F1}s: the keeper covers the beacon.");
                            Beacon.SetActive(false);
                            yield return new WaitForSeconds(0.8f);
                            Debug.Log($"{Time.time:F1}s: the keeper uncovers the beacon.");
                            Beacon.SetActive(true);
                            yield return new WaitForSeconds(1.2f);
                            Debug.Log($"{Time.time:F1}s: the keeper covers the beacon.");
                            Beacon.SetActive(false);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The suspicious guard",
                Prompt = """
                    Write a program with a game object called `Gate Guard` holding a script `Guard`, with a public bool `ThiefInSight`, which the set-up lines set to true, and a private float `_suspicion`. Every frame the thief is in sight, Update raises the suspicion by 1.6 a second. When it reaches 1, Update switches itself off and starts a coroutine `RaiseAlarm`, once.

                    RaiseAlarm is the story: the guard calls out, half a second later shouts for help, and a second after that the gate is barred:

                    ```text
                    0.6s: "Who goes there?"
                    1.1s: "Guards! Guards!"
                    2.1s: the gate is barred.
                    ```
                    """,
                ExpectedOutput = "0.6s: \"Who goes there?\"\n1.1s: \"Guards! Guards!\"\n2.1s: the gate is barred.",
                MustContain = ["public bool ThiefInSight;", ".ThiefInSight = true;", "_suspicion += 1.6f * Time.deltaTime;", "if (_suspicion >= 1f)", "enabled = false;", "StartCoroutine(RaiseAlarm())", "new WaitForSeconds(0.5f)", "new WaitForSeconds(1f)"],
                MustNotContain = ["0.6s", "2.1s"],
                Hint = "Update: if the thief isn't in sight, return; otherwise add to the suspicion, and once it's 1 or more, switch off and start the alarm. Quotes inside a string are written `\\\"`. At 1.6 a second, the suspicion reaches 1 on the frame that starts at 0.6 seconds.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Guard guard = new GameObject("Gate Guard").AddComponent<Guard>();
                    guard.ThiefInSight = true;
                    Application.Run();

                    public class Guard : MonoBehaviour
                    {
                        public bool ThiefInSight;

                        private float _suspicion;

                        void Update()
                        {
                            if (!ThiefInSight)
                            {
                                return;
                            }

                            _suspicion += 1.6f * Time.deltaTime;
                            if (_suspicion >= 1f)
                            {
                                enabled = false;
                                StartCoroutine(RaiseAlarm());
                            }
                        }

                        private IEnumerator RaiseAlarm()
                        {
                            Debug.Log($"{Time.time:F1}s: \"Who goes there?\"");
                            yield return new WaitForSeconds(0.5f);
                            Debug.Log($"{Time.time:F1}s: \"Guards! Guards!\"");
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: the gate is barred.");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.8.4.pc1",
                Title = "Two watchmen in Unity",
                Steps = """
                    1. Open Practice. Make two MonoBehaviour Scripts, UpdateWatchman and CoroutineWatchman, with the code below. These watchmen call for ever, once a second, counting from when they started.
                    2. Make two empty game objects, North Tower with UpdateWatchman and South Tower with CoroutineWatchman, and save the scene.
                    3. Press Play, watch the Console window for five seconds, and stop.

                    ```
                    using UnityEngine;

                    public class UpdateWatchman : MonoBehaviour
                    {
                        private float _nextCall;
                        private int _calls;

                        void Start()
                        {
                            _nextCall = Time.time + 1f;
                        }

                        void Update()
                        {
                            if (Time.time >= _nextCall)
                            {
                                _calls++;
                                Debug.Log($"{name} calls {_calls}: all's well.");
                                _nextCall = Time.time + 1f;
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections;
                    using UnityEngine;

                    public class CoroutineWatchman : MonoBehaviour
                    {
                        private int _calls;

                        void Start()
                        {
                            StartCoroutine(Rounds());
                        }

                        private IEnumerator Rounds()
                        {
                            while (true)
                            {
                                yield return new WaitForSeconds(1f);
                                _calls++;
                                Debug.Log($"{name} calls {_calls}: all's well.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    Lines in pairs, one a second: `North Tower calls 1: all's well.` and `South Tower calls 1: all's well.`, then 2, then 3, and so on. In a pair, North Tower's line usually comes first, as Update runs before coroutines carry on, but on a real PC the two can land a frame apart, so don't rely on it.
                    """,
                Troubleshooting = """
                    - Only North Tower calls: CoroutineWatchman's file is missing `using System.Collections;`, which shows a red error in the Console window, or South Tower doesn't have the script.
                    - A watchman calls many times a second: its Update compares with `>=` but never moves `_nextCall` on. Check the last line of the if.
                    - The pairs drift apart over a minute: that's real frames for you. Each waits at least a second, and each wait ends on a frame.
                    """,
            },
            new PcTask
            {
                Id = "5.8.4.pc2",
                Title = "Off and on again",
                Steps = """
                    1. Press Play with both towers from the last task, and let them call twice.
                    2. Click North Tower and untick its game object's checkbox at the top of the Inspector. Do the same for South Tower. Wait three seconds.
                    3. Tick both checkboxes again, watch for three seconds, and stop.
                    """,
                Expected = """
                    While both are off, no lines come. Ticked again, North Tower carries on calling, from where its count left off: its Update runs again. South Tower stays silent for good: switching it off stopped its coroutine, and Start doesn't run twice.
                    """,
                Troubleshooting = """
                    - South Tower carries on too: you unticked the script's checkbox, not the game object's. The game object's is at the very top of the Inspector, beside its name.
                    - North Tower doesn't come back: you unticked its script's checkbox as well, and only ticked the game object's. Tick both.
                    - You can't find the towers in the Hierarchy while playing: they're in the open scene, near the bottom of its list.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.8.4.d1",
                Prompt = """
                    This torch should sputter out once and fall dark once, but it logs `the torch sputters out.` 31 times, then `darkness falls.` 31 times. Fix it so it logs:

                    ```text
                    0.9s: the torch sputters out.
                    1.9s: darkness falls.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 0.95f;

                        void Update()
                        {
                            _fuel -= Time.deltaTime;
                            if (_fuel <= 0f)
                            {
                                StartCoroutine(GoOut());
                            }
                        }

                        private IEnumerator GoOut()
                        {
                            Debug.Log($"{Time.time:F1}s: the torch sputters out.");
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: darkness falls.");
                            enabled = false;
                        }
                    }
                    """,
                ExpectedOutput = "0.9s: the torch sputters out.\n1.9s: darkness falls.",
                Hint = "Once the fuel is gone, it stays gone, so the if is true on every frame after, and each frame starts another GoOut. Switch Update off at the moment you start the coroutine, not a second later.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Torch").AddComponent<Torch>();
                    Application.Run();

                    public class Torch : MonoBehaviour
                    {
                        private float _fuel = 0.95f;

                        void Update()
                        {
                            _fuel -= Time.deltaTime;
                            if (_fuel <= 0f)
                            {
                                enabled = false;
                                StartCoroutine(GoOut());
                            }
                        }

                        private IEnumerator GoOut()
                        {
                            Debug.Log($"{Time.time:F1}s: the torch sputters out.");
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: darkness falls.");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A trap clicks, waits a second, fires, waits two seconds, and resets. Coroutine or Update?",
                null,
                ["A coroutine: it's a story of steps with waits between them", "Update: anything with time in it belongs there", "Neither: use a loop in Start", "Both, each doing every step"],
                0,
                "A coroutine tells the steps top to bottom. In Update, it would need a step number, a switch and a field for when each step is due."),
            new QuizQuestion(
                "A hero regains 2 health a second while resting. Coroutine or Update?",
                null,
                ["Update, with delta time: it's a change that goes on every frame", "A coroutine with WaitForSeconds(1f), adding 2 each time", "A coroutine started every frame", "Start, with a for loop"],
                0,
                "Something done every frame while it's needed is Update's job. A coroutine looping on yield return null would only be Update in disguise."),
            new QuizQuestion(
                "In one frame, an Update and a coroutine both log. Which line comes first?",
                null,
                ["The Update's: coroutines carry on after every Update has run", "The coroutine's", "Whichever script was made first", "It changes from run to run"],
                0,
                "Unity's manual says normal coroutine updates run after Update returns."),
            new QuizQuestion(
                "Update calls StartCoroutine(GoOut()) whenever the fuel is 0 or less. What goes wrong?",
                null,
                ["A new GoOut starts every frame once the fuel is gone", "GoOut never starts", "GoOut starts once, which is right", "It doesn't compile"],
                0,
                "The condition stays true, frame after frame. Start the coroutine once: switch Update off, or keep a bool saying it has started."),
            new QuizQuestion(
                "A monster is switched off and back on. Which keeps going: its Update, or a coroutine its Start began?",
                null,
                ["Its Update; the coroutine was stopped for good", "The coroutine; Update stops for good", "Both carry on", "Neither carries on"],
                0,
                "Switching the object off stops its coroutines, and Start doesn't run again. Update simply runs again once the object is on."),
        ],
        RecapCards =
        [
            new RecapCard("5.8.4.c1", "When does a coroutine fit better than Update?", "For a story of steps with waits between them, such as a trap that clicks, fires and resets."),
            new RecapCard("5.8.4.c2", "When does Update fit better than a coroutine?", "For something done or watched every frame, such as health that regenerates or a timer on screen."),
            new RecapCard("5.8.4.c3", "How do you start a coroutine from Update without starting one every frame?", "Switch Update off with enabled = false, or keep a bool, at the moment you start it."),
            new RecapCard("5.8.4.c4", "In one frame, which runs first: Update or coroutines?", "Every Update first, then the coroutines whose waits are over."),
        ],
    };

    private static LessonContent TimersWithoutCoroutines() => new()
    {
        LessonId = "5.8.5",
        Concept = """
            A coroutine's wait is hidden inside Unity. You can't ask it how long is left, add five seconds to it, or pause it while the hero hides. Plenty of games need exactly that: a bomb that shows its countdown, a blessing you can make last longer, a trap whose clock stops while you stand still. For those, you keep the time yourself, in a field.

            A **timer** is a number that counts time down or up, usually in Update with delta time, so something happens when it runs out.

            **Why you'd want it.** A timer is just a float, so you can read it, show it, change it, pause it and save it. A script can keep several, one for each thing it's waiting for, side by side.

            Think of an egg timer on the kitchen counter. You can see how much sand is left, tip in more, or lay it on its side to stop it. A coroutine's wait is more like asking a friend to tell you when ten minutes are up: it works, but you can't see the clock.

            **The smallest program:**

            ```
            using Sharpen.Engine;

            new GameObject("Hourglass").AddComponent<Hourglass>();
            Application.Run();

            public class Hourglass : MonoBehaviour
            {
                private float _timeLeft = 1.5f;

                void Update()
                {
                    _timeLeft -= Time.deltaTime;
                    if (_timeLeft <= 0f)
                    {
                        Debug.Log($"{Time.time:F1}s: the sand runs out.");
                        enabled = false;
                    }
                }
            }
            ```

            ```text
            1.5s: the sand runs out.
            ```

            **Piece by piece:**

            - `_timeLeft` is the timer: the seconds left, as a float.
            - `_timeLeft -= Time.deltaTime;` takes away the time this frame stood for (lesson 5.4.4), so it counts down in seconds at any frame rate.
            - `if (_timeLeft <= 0f)` fires the first frame it gets to 0 or below. Never `== 0f`: adding up floats almost never lands on exactly 0.
            - `enabled = false;` stops it. Otherwise it stays below 0, and the if is true on every frame after.

            **Counting up, and again and again.** A timer can count up instead: `_held += Time.deltaTime;`, then `if (_held >= 2f)`, for how long the hero has held a lever. One that fires again and again adds its gap back when it fires: `_timeLeft += TickEvery;`. Adding, rather than setting it to TickEvery, keeps the bit of time that was left over, so it doesn't fall behind.

            **Invoke: call me later.** Sometimes all you want is "run this method once, a little while from now". Every script has `Invoke` for that:

            ```
            void Start()
            {
                Invoke(nameof(Collapse), 2f);
            }

            private void Collapse()
            {
                Debug.Log("The ceiling comes down!");
            }
            ```

            - `Invoke(nameof(Collapse), 2f)` calls this script's Collapse method once, after 2 seconds of game time. Invoke takes the method's name as text.
            - `nameof(Collapse)` is the text "Collapse", worked out by the compiler (lesson 4.2.2). Typed by hand as "Colapse", the mistake shows up only when the game plays, as a red error; with nameof, it's **CS0103** at once.
            - `CancelInvoke(nameof(Collapse))` cancels it, and `IsInvoking(nameof(Collapse))` says whether one is waiting.
            - `InvokeRepeating(nameof(Drip), 1f, 0.5f)` calls Drip after 1 second, then every half second, until CancelInvoke.

            The method can't take parameters: Unity's documentation suggests a coroutine when you need to pass values. Invoke's delays are game time, like WaitForSeconds: the documentation for InvokeRepeating says the time scale changes them, and at a time scale of 0 the method is never called.

            **The rules:**

            1. A countdown timer is a float field: take away Time.deltaTime in Update, and act when it's `<= 0f`.
            2. Once it fires, stop it, or add its gap back to start it again.
            3. Use a timer when you need to read, change or pause the time.
            4. Use `Invoke(nameof(Method), seconds)` to call a method of this script once, later, and CancelInvoke to call it off.
            5. Write the name with nameof, never in quotes.

            **Common mistakes:**

            - `if (_timeLeft == 0f)`: it skips past 0, so it never fires.
            - Forgetting to stop or restart it: it fires on every frame after.
            - `Invoke("Colapse", 2f)`: it compiles, and at play time logs a red error, `Trying to Invoke method: Ceiling.Colapse couldn't be called.`, and nothing happens.
            - Invoking a method with parameters: Unity can't call it, and logs the same error.
            """,
        UnderTheHood = """
            **A timer is only arithmetic.** Unity knows nothing about it: it's a field of your script, like health. That's why you can show it on the screen, once unit 5.9 has taught screens, and save it with the game, as unit 10.1 teaches.

            **It fires on a frame.** Delta time comes a frame at a time, so a timer fires on the first frame at or after it runs out, like WaitForSeconds. Each subtraction rounds a little (lesson 1.10.6), so a 1.5 second timer might reach 0 a frame early or late on a real PC. Neither matters in a game; checking with `<=` is what matters.

            **How Invoke finds the method.** Unity keeps a list of the calls it has been asked for, with their times, and when one is due it finds the method by its name, the way it finds Start and Update (lesson 5.4.1). That's why the name is text, why a method with parameters can't be called, and why nameof is worth it. Unity's documentation for Invoke adds that coroutines perform better.

            **On your phone.** Sharpen's Invoke, CancelInvoke, IsInvoking and InvokeRepeating work as Unity's do, calling due methods after Update. A misspelt name gets the same red line as in Unity.
            """,
        Examples =
        [
            new WorkedExample(
                "An hourglass",
                """
                using Sharpen.Engine;

                new GameObject("Hourglass").AddComponent<Hourglass>();
                Application.Run();

                public class Hourglass : MonoBehaviour
                {
                    private float _timeLeft = 1.5f;

                    void Update()
                    {
                        _timeLeft -= Time.deltaTime;
                        if (_timeLeft <= 0f)
                        {
                            Debug.Log($"{Time.time:F1}s: the sand runs out.");
                            enabled = false;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                1.5s: the sand runs out.
                ```

                Every frame takes its delta time off `_timeLeft`. A second and a half later, it reaches 0, the hourglass logs, and the script switches itself off. With no Update left to run, the game ends.

                **Try this:** take out `enabled = false;`. The line repeats on every frame after, because the timer stays below 0. Stop the program, and put the line back.
                """),
            new WorkedExample(
                "A poison that ticks",
                """
                using Sharpen.Engine;

                new GameObject("Ayla").AddComponent<Poison>();
                Application.Run();

                public class Poison : MonoBehaviour
                {
                    private const float TickEvery = 0.5f;
                    private const int Damage = 3;

                    private float _untilTick = TickEvery;
                    private int _ticksLeft = 4;
                    private int _health = 30;

                    void Update()
                    {
                        _untilTick -= Time.deltaTime;
                        if (_untilTick <= 0f)
                        {
                            _untilTick += TickEvery;
                            _health -= Damage;
                            _ticksLeft--;
                            Debug.Log($"{name} takes {Damage} poison damage: {_health} health left.");
                            if (_ticksLeft == 0)
                            {
                                Debug.Log("The poison wears off.");
                                enabled = false;
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla takes 3 poison damage: 27 health left.
                Ayla takes 3 poison damage: 24 health left.
                Ayla takes 3 poison damage: 21 health left.
                Ayla takes 3 poison damage: 18 health left.
                The poison wears off.
                ```

                The timer fires every half second. Each time it does, `+= TickEvery` starts the next half second, keeping whatever bit of time was left over, and a counter says how many ticks remain. Once they're all gone, the script stops.

                **Try this:** change TickEvery to 1f. The same four ticks now come a second apart. And since the timer is only a field, a healer's spell could add time to `_untilTick` while it runs, which no coroutine's wait allows.
                """),
            new WorkedExample(
                "A ceiling, and a beam to hold it",
                """
                using Sharpen.Engine;

                Ceiling ceiling = new GameObject("Ceiling").AddComponent<Ceiling>();
                Hero ayla = new GameObject("Ayla").AddComponent<Hero>();
                ayla.Ceiling = ceiling;
                Application.Run();

                public class Ceiling : MonoBehaviour
                {
                    void Start()
                    {
                        Debug.Log($"{Time.time:F1}s: dust trickles from the ceiling.");
                        Invoke(nameof(Collapse), 2f);
                    }

                    public void Hold()
                    {
                        if (IsInvoking(nameof(Collapse)))
                        {
                            CancelInvoke(nameof(Collapse));
                            Debug.Log($"{Time.time:F1}s: the ceiling holds.");
                        }
                    }

                    private void Collapse()
                    {
                        Debug.Log($"{Time.time:F1}s: the ceiling comes down!");
                    }
                }

                public class Hero : MonoBehaviour
                {
                    public Ceiling? Ceiling;

                    void Start()
                    {
                        Invoke(nameof(PropUp), 1.5f);
                    }

                    private void PropUp()
                    {
                        if (Ceiling != null)
                        {
                            Debug.Log($"{Time.time:F1}s: {name} wedges a beam under the ceiling.");
                            Ceiling.Hold();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: dust trickles from the ceiling.
                1.5s: Ayla wedges a beam under the ceiling.
                1.5s: the ceiling holds.
                ```

                The ceiling asks for Collapse in 2 seconds; Ayla asks for PropUp in 1.5. PropUp comes first, and Hold cancels the collapse, after checking with IsInvoking that one is still waiting. Collapse is private: Invoke finds it by name all the same.

                **Try this:** change Ayla's 1.5f to 2.5f. The ceiling comes down at 2.0s; at 2.5s she wedges her beam, but nothing is waiting any more, so Hold says nothing.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Bomb").AddComponent<Bomb>();
                Application.Run();

                public class Bomb : MonoBehaviour
                {
                    private float _timeLeft = 1.25f;

                    void Update()
                    {
                        _timeLeft -= Time.deltaTime;
                        if (_timeLeft == 0f)
                        {
                            Debug.Log("BOOM!");
                            enabled = false;
                        }
                    }
                }
                """,
                "What happens?",
                ["Nothing is logged, and the game never ends", "BOOM! after 1.25 seconds", "BOOM! on every frame", "BOOM! on the first frame"],
                0,
                "The timer goes from a little above 0 to a little below it, and is never exactly 0. So the if is never true, the script is never switched off, and its Update runs for ever."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Ceiling").AddComponent<Ceiling>();
                Application.Run();

                public class Ceiling : MonoBehaviour
                {
                    void Start()
                    {
                        Invoke("Colapse", 2f);
                    }

                    private void Collapse()
                    {
                        Debug.Log("The ceiling comes down!");
                    }
                }
                """,
                "What happens?",
                ["A red error saying Ceiling.Colapse couldn't be called, and the ceiling never falls", "The ceiling comes down! after 2 seconds", "It doesn't compile: CS0103", "The ceiling comes down! at once"],
                0,
                "The name is only text, so the compiler can't check it. Unity finds no method called Colapse and logs an error. nameof(Collapse) would have caught the typo."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Bell").AddComponent<Bell>();
                Application.Run();

                public class Bell : MonoBehaviour
                {
                    void Start()
                    {
                        Invoke(nameof(Ring), 1f);
                        Debug.Log(IsInvoking(nameof(Ring)));
                        CancelInvoke(nameof(Ring));
                        Debug.Log(IsInvoking(nameof(Ring)));
                    }

                    private void Ring()
                    {
                        Debug.Log("Dong!");
                    }
                }
                """,
                "What does this print?",
                ["True, then False", "True, then False, then Dong! a second later", "False, then False", "Dong!, then True, then False"],
                0,
                "After Invoke, one call is waiting, so IsInvoking is true. CancelInvoke calls it off, so it's false, and Ring never runs."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.8.5.e1",
                Tier = ExerciseTier.Core,
                Title = "From a coroutine to Invoke",
                Prompt = """
                    This ceiling waits in a coroutine. It only needs one method called once, later, so rewrite it with Invoke: Start logs the dust and calls `Invoke(nameof(Collapse), 2f);`, with no coroutine at all. It still logs:

                    ```text
                    0.0s: dust trickles from the ceiling.
                    2.0s: the ceiling comes down!
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Ceiling").AddComponent<Ceiling>();
                    Application.Run();

                    public class Ceiling : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            Debug.Log($"{Time.time:F1}s: dust trickles from the ceiling.");
                            yield return new WaitForSeconds(2f);
                            Collapse();
                        }

                        private void Collapse()
                        {
                            Debug.Log($"{Time.time:F1}s: the ceiling comes down!");
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: dust trickles from the ceiling.\n2.0s: the ceiling comes down!",
                MustContain = ["void Start()", "Invoke(nameof(Collapse), 2f);"],
                MustNotContain = ["IEnumerator", "WaitForSeconds", "\"Collapse\""],
                Hint = "Start goes back to void, and its last two lines become one. The using for IEnumerator isn't needed any more.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ceiling").AddComponent<Ceiling>();
                    Application.Run();

                    public class Ceiling : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: dust trickles from the ceiling.");
                            Invoke(nameof(Collapse), 2f);
                        }

                        private void Collapse()
                        {
                            Debug.Log($"{Time.time:F1}s: the ceiling comes down!");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The sand trap",
                Prompt = """
                    Write a program with a game object called `Sand Trap` holding a script `SandTrap`, with a private float timer `_timeLeft` starting at `2.5f`. Its Start logs that the floor begins to tilt. Its Update counts the timer down with delta time; when it runs out, it logs that the floor drops away and switches itself off:

                    ```text
                    0.0s: the floor begins to tilt.
                    2.5s: the floor drops away!
                    ```
                    """,
                ExpectedOutput = "0.0s: the floor begins to tilt.\n2.5s: the floor drops away!",
                MustContain = ["private float _timeLeft = 2.5f;", "_timeLeft -= Time.deltaTime;", "if (_timeLeft <= 0f)", "enabled = false;"],
                MustNotContain = ["2.5s", "StartCoroutine", "Invoke("],
                Hint = "The hourglass from the lesson, with a line in Start as well.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Sand Trap").AddComponent<SandTrap>();
                    Application.Run();

                    public class SandTrap : MonoBehaviour
                    {
                        private float _timeLeft = 2.5f;

                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: the floor begins to tilt.");
                        }

                        void Update()
                        {
                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: the floor drops away!");
                                enabled = false;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Holding the altar",
                Prompt = """
                    Write a program with a game object called `Ayla` holding a script `AltarHold`, with a public bool `OnAltar`, which the set-up lines set to true, and a private float `_held`, counting up. Each frame she's on the altar, Update adds the delta time to `_held`. Once she has held it for 2 seconds, it logs and switches itself off:

                    ```text
                    2.0s: the altar glows. Ayla held it for 2.0 seconds.
                    ```
                    """,
                ExpectedOutput = "2.0s: the altar glows. Ayla held it for 2.0 seconds.",
                MustContain = ["public bool OnAltar;", ".OnAltar = true;", "_held += Time.deltaTime;", "if (_held >= 2f)", "{_held:F1}", "enabled = false;"],
                MustNotContain = ["2.0s", "2.0 seconds"],
                Hint = "Update: if she isn't on the altar, return. Otherwise count up, and check with `>=`.",
                Solution = """
                    using Sharpen.Engine;

                    AltarHold ayla = new GameObject("Ayla").AddComponent<AltarHold>();
                    ayla.OnAltar = true;
                    Application.Run();

                    public class AltarHold : MonoBehaviour
                    {
                        public bool OnAltar;

                        private float _held;

                        void Update()
                        {
                            if (!OnAltar)
                            {
                                return;
                            }

                            _held += Time.deltaTime;
                            if (_held >= 2f)
                            {
                                Debug.Log($"{Time.time:F1}s: the altar glows. {name} held it for {_held:F1} seconds.");
                                enabled = false;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.5.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the bell",
                Prompt = """
                    Without looking back, write a program with a game object called `Bell Tower` holding a script `BellTower`. Its Start logs that the hour is struck, and uses Invoke with nameof to call a private method `Toll` 1.5 seconds later, which logs the toll:

                    ```text
                    0.0s: the hour is struck.
                    1.5s: the great bell tolls.
                    ```
                    """,
                ExpectedOutput = "0.0s: the hour is struck.\n1.5s: the great bell tolls.",
                MustContain = ["Invoke(nameof(Toll), 1.5f);", "private void Toll()"],
                MustNotContain = ["\"Toll\"", "1.5s", "StartCoroutine"],
                Hint = "Invoke takes the method's name, from nameof, and the seconds to wait.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Bell Tower").AddComponent<BellTower>();
                    Application.Run();

                    public class BellTower : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: the hour is struck.");
                            Invoke(nameof(Toll), 1.5f);
                        }

                        private void Toll()
                        {
                            Debug.Log($"{Time.time:F1}s: the great bell tolls.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The healing spring",
                Prompt = """
                    Write a program with a game object called `Ayla` holding a script `HealingSpring`. She starts with 14 health of 20. A repeating timer, `_untilSip`, fires every 0.4 seconds: each time, she heals 2 and logs her health, and the timer adds its gap back with `+=`. When she reaches 20, she logs that she's full and the script switches itself off:

                    ```text
                    Ayla drinks from the spring: 16 health.
                    Ayla drinks from the spring: 18 health.
                    Ayla drinks from the spring: 20 health.
                    Ayla is full.
                    ```
                    """,
                ExpectedOutput = "Ayla drinks from the spring: 16 health.\nAyla drinks from the spring: 18 health.\nAyla drinks from the spring: 20 health.\nAyla is full.",
                MustContain = ["_untilSip -= Time.deltaTime;", "_untilSip += ", "if (_untilSip <= 0f)", "enabled = false;"],
                MustNotContain = ["16 health", "Invoke", "StartCoroutine"],
                Hint = "Constants for the gap (0.4f), the heal (2) and the most health (20) keep the numbers out of the sums. The full check goes inside the timer's if, after the heal.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ayla").AddComponent<HealingSpring>();
                    Application.Run();

                    public class HealingSpring : MonoBehaviour
                    {
                        private const float SipEvery = 0.4f;
                        private const int Heal = 2;
                        private const int MaxHealth = 20;

                        private float _untilSip = SipEvery;
                        private int _health = 14;

                        void Update()
                        {
                            _untilSip -= Time.deltaTime;
                            if (_untilSip <= 0f)
                            {
                                _untilSip += SipEvery;
                                _health += Heal;
                                Debug.Log($"{name} drinks from the spring: {_health} health.");
                                if (_health >= MaxHealth)
                                {
                                    Debug.Log($"{name} is full.");
                                    enabled = false;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A trap that runs out of darts",
                Prompt = """
                    Write a program with a game object called `Dart Trap` holding a script `DartTrap`. Its Start uses InvokeRepeating with nameof to call a private method `Fire` after half a second, then every half second. Fire counts the darts and logs each; after the third, it cancels the repeating call with CancelInvoke and logs that the trap is empty:

                    ```text
                    0.5s: dart 1 flies.
                    1.0s: dart 2 flies.
                    1.5s: dart 3 flies.
                    The trap is empty.
                    ```
                    """,
                ExpectedOutput = "0.5s: dart 1 flies.\n1.0s: dart 2 flies.\n1.5s: dart 3 flies.\nThe trap is empty.",
                MustContain = ["InvokeRepeating(nameof(Fire), 0.5f, 0.5f);", "CancelInvoke(nameof(Fire));", "private void Fire()"],
                MustNotContain = ["dart 1", "\"Fire\"", "StartCoroutine"],
                Hint = "Keep the count in a field. Without the CancelInvoke, Fire would be called every half second for ever.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Dart Trap").AddComponent<DartTrap>();
                    Application.Run();

                    public class DartTrap : MonoBehaviour
                    {
                        private const int Darts = 3;

                        private int _fired;

                        void Start()
                        {
                            InvokeRepeating(nameof(Fire), 0.5f, 0.5f);
                        }

                        private void Fire()
                        {
                            _fired++;
                            Debug.Log($"{Time.time:F1}s: dart {_fired} flies.");
                            if (_fired == Darts)
                            {
                                CancelInvoke(nameof(Fire));
                                Debug.Log("The trap is empty.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A fuse in the rain",
                Prompt = """
                    A fuse with 1.25 seconds to burn is soaked by rain from 0.5 seconds to 1.5. While it's wet it shouldn't burn, but this one does, and goes BOOM at 1.2s. Give Fuse's Update an early return while `Paused` is true, so the timer stops while it rains:

                    ```text
                    0.5s: rain soaks the fuse.
                    1.5s: the rain stops.
                    2.2s: BOOM!
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Storm storm = new GameObject("Storm").AddComponent<Storm>();
                    storm.Fuse = fuse;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public bool Paused;

                        private float _timeLeft = 1.25f;

                        void Update()
                        {
                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: BOOM!");
                                enabled = false;
                            }
                        }
                    }

                    public class Storm : MonoBehaviour
                    {
                        public Fuse? Fuse;

                        IEnumerator Start()
                        {
                            if (Fuse == null)
                            {
                                Debug.LogError($"{name} has no fuse to soak. Link one in the Inspector.");
                                yield break;
                            }

                            yield return new WaitForSeconds(0.5f);
                            Fuse.Paused = true;
                            Debug.Log($"{Time.time:F1}s: rain soaks the fuse.");
                            yield return new WaitForSeconds(1f);
                            Fuse.Paused = false;
                            Debug.Log($"{Time.time:F1}s: the rain stops.");
                        }
                    }
                    """,
                ExpectedOutput = "0.5s: rain soaks the fuse.\n1.5s: the rain stops.\n2.2s: BOOM!",
                MustContain = ["if (Paused)"],
                MustNotContain = ["2.2s"],
                Hint = "At the top of Update: `if (Paused) { return; }`. The timer only counts the frames it isn't paused, so the second of rain pushes the BOOM a second later.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Storm storm = new GameObject("Storm").AddComponent<Storm>();
                    storm.Fuse = fuse;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public bool Paused;

                        private float _timeLeft = 1.25f;

                        void Update()
                        {
                            if (Paused)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                Debug.Log($"{Time.time:F1}s: BOOM!");
                                enabled = false;
                            }
                        }
                    }

                    public class Storm : MonoBehaviour
                    {
                        public Fuse? Fuse;

                        IEnumerator Start()
                        {
                            if (Fuse == null)
                            {
                                Debug.LogError($"{name} has no fuse to soak. Link one in the Inspector.");
                                yield break;
                            }

                            yield return new WaitForSeconds(0.5f);
                            Fuse.Paused = true;
                            Debug.Log($"{Time.time:F1}s: rain soaks the fuse.");
                            yield return new WaitForSeconds(1f);
                            Fuse.Paused = false;
                            Debug.Log($"{Time.time:F1}s: the rain stops.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The burning rope bridge",
                Prompt = """
                    Write a program with a game object called `Rope Bridge` holding a script `BridgeRace`, with three timers in one Update. The rope burns through in 2.2 seconds, counting down. Ayla needs 1.9 seconds to cross, counting up, and stops counting once she's across. The bridge creaks every half second, a repeating timer that adds its gap back. When the rope burns through, the script logs whether Ayla was already across and switches itself off:

                    ```text
                    0.5s: the bridge creaks.
                    1.0s: the bridge creaks.
                    1.5s: the bridge creaks.
                    1.9s: Ayla reaches the far side.
                    2.0s: the bridge creaks.
                    2.2s: the rope snaps behind her.
                    ```

                    If she weren't across, the last line would be `the rope snaps with Ayla on the bridge.` instead.
                    """,
                ExpectedOutput = "0.5s: the bridge creaks.\n1.0s: the bridge creaks.\n1.5s: the bridge creaks.\n1.9s: Ayla reaches the far side.\n2.0s: the bridge creaks.\n2.2s: the rope snaps behind her.",
                MustContain = ["-= Time.deltaTime;", "+= Time.deltaTime;", "enabled = false;", "with Ayla on the bridge."],
                MustNotContain = ["Invoke", "StartCoroutine", "1.9s", "2.2s"],
                Hint = "Fields: the rope's time left (2.2f), how long she's crossed (counting up to 1.9f), a bool for whether she's across, and the time until the next creak (0.5f). Update handles each in turn: the creak, the crossing, then the rope.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Rope Bridge").AddComponent<BridgeRace>();
                    Application.Run();

                    public class BridgeRace : MonoBehaviour
                    {
                        private const float CrossTime = 1.9f;
                        private const float CreakEvery = 0.5f;

                        private float _ropeLeft = 2.2f;
                        private float _crossed;
                        private bool _across;
                        private float _untilCreak = CreakEvery;

                        void Update()
                        {
                            _untilCreak -= Time.deltaTime;
                            if (_untilCreak <= 0f)
                            {
                                _untilCreak += CreakEvery;
                                Debug.Log($"{Time.time:F1}s: the bridge creaks.");
                            }

                            if (!_across)
                            {
                                _crossed += Time.deltaTime;
                                if (_crossed >= CrossTime)
                                {
                                    _across = true;
                                    Debug.Log($"{Time.time:F1}s: Ayla reaches the far side.");
                                }
                            }

                            _ropeLeft -= Time.deltaTime;
                            if (_ropeLeft <= 0f)
                            {
                                string ending = _across ? "behind her." : "with Ayla on the bridge.";
                                Debug.Log($"{Time.time:F1}s: the rope snaps {ending}");
                                enabled = false;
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
                Id = "5.8.5.pc1",
                Title = "Invoke, and calling it off",
                Steps = """
                    1. Open Practice. Make two MonoBehaviour Scripts, Ceiling and Hero, with the code below, and save them. In Unity the hero's link is a private serialized field.
                    2. Make two empty game objects, Ceiling with the Ceiling script and Ayla with the Hero script. Click Ayla and drag Ceiling from the Hierarchy onto her Ceiling box. Save the scene.
                    3. Press Play, wait three seconds, read the Console window, and stop.
                    4. In Hero, change `1.5f` to `2.5f`, save, play again for three seconds, and stop. Then change it back.

                    ```
                    using UnityEngine;

                    public class Ceiling : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log("Dust trickles from the ceiling.");
                            Invoke(nameof(Collapse), 2f);
                        }

                        public void Hold()
                        {
                            if (IsInvoking(nameof(Collapse)))
                            {
                                CancelInvoke(nameof(Collapse));
                                Debug.Log("The ceiling holds.");
                            }
                        }

                        private void Collapse()
                        {
                            Debug.Log("The ceiling comes down!");
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Hero : MonoBehaviour
                    {
                        [SerializeField] private Ceiling _ceiling;

                        void Start()
                        {
                            Invoke(nameof(PropUp), 1.5f);
                        }

                        private void PropUp()
                        {
                            if (_ceiling == null)
                            {
                                Debug.LogError($"{name} has no ceiling to hold. Link one in the Inspector.");
                                return;
                            }

                            Debug.Log($"{name} wedges a beam under the ceiling.");
                            _ceiling.Hold();
                        }
                    }
                    ```
                    """,
                Expected = """
                    First play: `Dust trickles from the ceiling.`, then about a second and a half later `Ayla wedges a beam under the ceiling.` and `The ceiling holds.`, and nothing more. Second play: the dust, then `The ceiling comes down!` at about 2 seconds, then Ayla's beam line at about 2.5, with no line after it, because nothing was waiting to be called off.
                    """,
                Troubleshooting = """
                    - A red error, `Ayla has no ceiling to hold`: her Ceiling box is empty. Drag the Ceiling game object onto it in Edit mode, and save the scene.
                    - A red error saying a method couldn't be called: a name was typed in quotes and misspelt. Use nameof, so the compiler checks it.
                    - The ceiling comes down even at 1.5f: Hold's if checks a different name than the Invoke, or Hold is never called. Check both use `nameof(Collapse)`.
                    """,
            },
            new PcTask
            {
                Id = "5.8.5.pc2",
                Title = "A timer counts your PC's frames",
                Steps = """
                    1. Make a MonoBehaviour Script called Hourglass with the code below, put it on a new empty game object called Hourglass, save the scene, and press Play.
                    2. Wait for its line, read it, and stop.

                    ```
                    using UnityEngine;

                    public class Hourglass : MonoBehaviour
                    {
                        private float _timeLeft = 1.5f;
                        private int _frames;

                        void Update()
                        {
                            _frames++;
                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                Debug.Log($"The sand runs out after {_frames} frames.");
                                enabled = false;
                            }
                        }
                    }
                    """,
                Expected = """
                    About a second and a half after you press Play, `The sand runs out after 90 frames.` or a number near it: 90 at 60 frames a second, 216 at 144. Your PC's number is its own, and it changes a little from play to play, but the time is always about 1.5 seconds. On your phone the same timer always takes 46 frames.
                    """,
                Troubleshooting = """
                    - The number is far below 90 and the line comes almost at once: `_timeLeft -= Time.deltaTime;` takes away a fixed number instead. Delta time is what makes it seconds.
                    - The line repeats on every frame: `enabled = false;` is missing.
                    - Nothing appears: the Hourglass game object doesn't have the script, or is switched off.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.8.5.d1",
                Prompt = """
                    The ceiling never comes down. Instead, this logs a red line, `Trying to Invoke method: Ceiling.Colapse couldn't be called.` Fix it so a typo like this can't happen again, and it logs:

                    ```text
                    0.0s: dust trickles from the ceiling.
                    2.0s: the ceiling comes down!
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Ceiling").AddComponent<Ceiling>();
                    Application.Run();

                    public class Ceiling : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: dust trickles from the ceiling.");
                            Invoke("Colapse", 2f);
                        }

                        private void Collapse()
                        {
                            Debug.Log($"{Time.time:F1}s: the ceiling comes down!");
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: dust trickles from the ceiling.\n2.0s: the ceiling comes down!",
                Hint = "A name typed in quotes is only text, and nothing checks it until the game plays. What gives you the method's name and makes the compiler check it?",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Ceiling").AddComponent<Ceiling>();
                    Application.Run();

                    public class Ceiling : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: dust trickles from the ceiling.");
                            Invoke(nameof(Collapse), 2f);
                        }

                        private void Collapse()
                        {
                            Debug.Log($"{Time.time:F1}s: the ceiling comes down!");
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.8.5.d2",
                Prompt = """
                    The spikes never shoot. This logs `0.0s: the plate clicks.` and then a red line, `Trying to Invoke method: SpikeTrap.Shoot couldn't be called.` Invoke can't pass arguments, so give Shoot no parameters, and keep its damage in a private serialized field `_damage`, set to 8. It should log:

                    ```text
                    0.0s: the plate clicks.
                    1.0s: spikes shoot up for 8 damage!
                    ```
                    """,
                BrokenCode = """
                    using Sharpen.Engine;

                    new GameObject("Spike Trap").AddComponent<SpikeTrap>();
                    Application.Run();

                    public class SpikeTrap : MonoBehaviour
                    {
                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: the plate clicks.");
                            Invoke(nameof(Shoot), 1f);
                        }

                        private void Shoot(int damage)
                        {
                            Debug.Log($"{Time.time:F1}s: spikes shoot up for {damage} damage!");
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: the plate clicks.\n1.0s: spikes shoot up for 8 damage!",
                Hint = "Unity finds the method by name and calls it with nothing. A method that needs an argument can't be called that way, so it reads the value from a field instead.",
                Solution = """
                    using Sharpen.Engine;

                    new GameObject("Spike Trap").AddComponent<SpikeTrap>();
                    Application.Run();

                    public class SpikeTrap : MonoBehaviour
                    {
                        [SerializeField] private int _damage = 8;

                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: the plate clicks.");
                            Invoke(nameof(Shoot), 1f);
                        }

                        private void Shoot()
                        {
                            Debug.Log($"{Time.time:F1}s: spikes shoot up for {_damage} damage!");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a timer, in a Unity script?",
                null,
                ["A number that counts time down or up, usually in Update with delta time, so something happens when it runs out", "A Unity component that calls a method after a delay", "A coroutine that waits", "The game's frame rate"],
                0,
                "It's a float field you keep yourself, so you can read it, change it and pause it."),
            new QuizQuestion(
                "Why check a countdown with `_timeLeft <= 0f` rather than `== 0f`?",
                null,
                ["Adding up floats almost never lands on exactly 0, so == would skip past it", "== doesn't work on floats", "<= is faster", "Unity's documentation forbids =="],
                0,
                "Each frame takes away a delta time, so the timer jumps from a little above 0 to a little below. <= catches it either way."),
            new QuizQuestion(
                "What does `Invoke(nameof(Collapse), 2f);` do?",
                null,
                ["Calls this script's Collapse method once, 2 seconds of game time from now", "Calls Collapse twice", "Calls Collapse every 2 seconds", "Starts Collapse as a coroutine"],
                0,
                "Invoke calls a method by name once, after a delay. InvokeRepeating calls it again and again."),
            new QuizQuestion(
                "Why write nameof(Collapse) rather than \"Collapse\"?",
                null,
                ["The compiler checks nameof, so a typo is an error at once rather than a red line at play time", "Invoke only accepts nameof", "nameof makes the call faster", "Quotes don't work in Unity"],
                0,
                "\"Colapse\" compiles, then fails when the game plays. nameof(Colapse) is CS0103 straight away."),
            new QuizQuestion(
                "A bomb shows its seconds left on screen, and a spell can add five seconds to it. Timer or coroutine?",
                null,
                ["A timer: you can read its time and change it", "A coroutine with WaitForSeconds", "Invoke", "InvokeRepeating"],
                0,
                "A coroutine's wait and an Invoke both hide the time left. A timer is a field you can show and change."),
        ],
        RecapCards =
        [
            new RecapCard("5.8.5.c1", "What is a timer?", "A number that counts time down or up, usually in Update with delta time, so something happens when it runs out."),
            new RecapCard("5.8.5.c2", "How do you make a timer that fires again and again?", "When it reaches 0 or below, add its gap back with +=, which keeps the leftover time so it doesn't fall behind."),
            new RecapCard("5.8.5.c3", "How do you call a method once, a few seconds from now, without a coroutine?", "Invoke(nameof(Method), seconds); and CancelInvoke(nameof(Method)); calls it off."),
            new RecapCard("5.8.5.c4", "Why can't Invoke call a method with parameters?", "Unity finds it by name and calls it with nothing to pass. Use a field, or a coroutine, to give it a value."),
        ],
    };

    private static LessonContent ATypewriterEffect() => new()
    {
        LessonId = "5.8.6",
        Concept = """
            Emberfall is a text game, so its words are the show. A line that appears all at once is skimmed. A line that appears a letter at a time is read as it comes, and the story gets a voice: quick for a shout, slow for a whisper, with a pause before the dreadful part. That's a **typewriter effect**: showing text a letter at a time, as if it were being typed, so a line of story is read as it appears.

            **Why you'd want it.** Narration, dialogue and the names of places all read better with a pace. And it's a coroutine at heart: show a little more, wait, show a little more.

            Think of a scribe writing a tale out in front of you. You read each word as the ink lands, and you can't skip ahead of the pen.

            **The smallest program:**

            ```
            using System.Collections;
            using Sharpen.Engine;

            new GameObject("Narrator").AddComponent<Typewriter>();
            Application.Run();

            public class Typewriter : MonoBehaviour
            {
                public string Line = "Run!";
                public float SecondsPerLetter = 0.1f;

                void Start()
                {
                    StartCoroutine(Reveal());
                }

                private IEnumerator Reveal()
                {
                    for (int count = 1; count <= Line.Length; count++)
                    {
                        Debug.Log(Line.Substring(0, count));
                        yield return new WaitForSeconds(SecondsPerLetter);
                    }
                }
            }
            ```

            ```text
            R
            Ru
            Run
            Run!
            ```

            **Piece by piece:**

            - `count` is how many letters are shown, from 1 up to the whole line, `Line.Length`.
            - `Line.Substring(0, count)` is the first `count` letters (lesson 1.9.4): the text as it should look at this step.
            - `new WaitForSeconds(SecondsPerLetter)` sets the pace. SecondsPerLetter is a public field, so in Unity you'd tune it in the Inspector.
            - On your phone, each step is logged on a line of its own. In unit 5.9 it goes on a TextMeshPro text on the screen, which shows the latest step only, so the line seems to grow.

            **Handing each step on.** A typewriter shouldn't care where its text goes: a log, a screen, a speech bubble. So instead of logging, it raises an event (lesson 3.7.1) with the text so far, and whatever shows text subscribes:

            ```
            public event Action<string>? Typed;

            public Coroutine Type(string line)
            {
                return StartCoroutine(Reveal(line));
            }

            private IEnumerator Reveal(string line)
            {
                for (int count = 1; count <= line.Length; count++)
                {
                    Typed?.Invoke(line.Substring(0, count));
                    yield return new WaitForSeconds(SecondsPerLetter);
                }
            }
            ```

            Type is public, so any script can hand the typewriter a line, and it gives back the Coroutine. The caller can wait for the line with `yield return typewriter.Type("...")` (lesson 5.8.2), or stop it (lesson 5.8.3).

            **Or a callback.** For a line that only one script wants, hand the method to Type instead (lesson 3.5.8): `Type(string line, Action<string> show)`, and call `show(...)` at each step. The caller passes a lambda, such as `shown => Debug.Log($"Guard: {shown}")`. An event suits a typewriter that many scripts listen to; a callback suits one line, one listener.

            **The rules:**

            1. A typewriter is a coroutine: show one letter more, wait, and again, until the whole line shows.
            2. Use `Substring(0, count)` with count from 1 to the line's Length.
            3. Keep the speed in a field, so it can be tuned.
            4. Hand each step on with an event or a callback, rather than showing it in the typewriter.
            5. Give back the Coroutine, so callers can wait for the line or stop it.

            **Common mistakes:**

            - `count < line.Length` in the loop. The last step, the whole line, never shows.
            - Starting the count at 0. The first step is an empty string.
            - Subscribing after calling Type. The coroutine runs to its first yield return inside StartCoroutine, so the first letter is raised before anyone listens.
            - Long lines on your phone. Every step is a line of the log, so a 40-letter line makes 40 lines. Keep practice lines short.
            """,
        UnderTheHood = """
            **A new string each step.** Strings never change once made (lesson 1.9.6), so each Substring builds a new one. For a line of story, that's nothing to worry about. TextMeshPro can also hold the whole line and be told to show only its first so many letters, which skips building strings; the idea is the same.

            **No faster than the frames.** A wait ends on a frame, so letters can't come faster than one a frame. At 0.05 seconds a letter, a 60 frames a second PC shows about 20 a second; on your phone, at 30 frames a second, a 0.05 second wait takes two frames, so it shows 15. For a steadier pace on slow PCs, a typewriter can work out how many letters should be showing from the time since it started, rather than adding one per wait.

            **Events and coroutines together.** The event is raised from inside the coroutine, so a subscriber runs wherever the coroutine is: for the first step, inside StartCoroutine; for the rest, after Update. Whatever it does, such as logging or setting a screen's text, happens before the frame is drawn.

            **On your phone.** Sharpen Engine runs the typewriter as Unity would, and logs each step as a line, so a check can see every step.
            """,
        Examples =
        [
            new WorkedExample(
                "A line, a letter at a time",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Narrator").AddComponent<Typewriter>();
                Application.Run();

                public class Typewriter : MonoBehaviour
                {
                    public string Line = "Run!";
                    public float SecondsPerLetter = 0.1f;

                    void Start()
                    {
                        StartCoroutine(Reveal());
                    }

                    private IEnumerator Reveal()
                    {
                        for (int count = 1; count <= Line.Length; count++)
                        {
                            Debug.Log(Line.Substring(0, count));
                            yield return new WaitForSeconds(SecondsPerLetter);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                R
                Ru
                Run
                Run!
                ```

                Each turn of the loop shows one more letter, then waits a tenth of a second. Four letters, four steps. On a screen, each step would replace the last, and the word would seem to be typed.

                **Try this:** change the Line to `Stop.` Five steps now; the full stop gets one of its own.
                """),
            new WorkedExample(
                "A typewriter with an event",
                """
                using System.Collections;
                using Sharpen.Engine;

                Narrator narrator = new GameObject("Narrator").AddComponent<Narrator>();
                narrator.Line = "Hush.";
                Application.Run();

                public class Typewriter : MonoBehaviour
                {
                    public float SecondsPerLetter = 0.1f;

                    public event Action<string>? Typed;

                    public Coroutine Type(string line)
                    {
                        return StartCoroutine(Reveal(line));
                    }

                    private IEnumerator Reveal(string line)
                    {
                        for (int count = 1; count <= line.Length; count++)
                        {
                            Typed?.Invoke(line.Substring(0, count));
                            yield return new WaitForSeconds(SecondsPerLetter);
                        }
                    }
                }

                [RequireComponent(typeof(Typewriter))]
                public class Narrator : MonoBehaviour
                {
                    public string Line = "";

                    private Typewriter? _typewriter;

                    void Awake()
                    {
                        _typewriter = GetComponent<Typewriter>();
                    }

                    void OnEnable()
                    {
                        if (_typewriter != null)
                        {
                            _typewriter.Typed += Show;
                        }
                    }

                    void OnDisable()
                    {
                        if (_typewriter != null)
                        {
                            _typewriter.Typed -= Show;
                        }
                    }

                    void Start()
                    {
                        if (_typewriter != null)
                        {
                            _typewriter.Type(Line);
                        }
                    }

                    private void Show(string shown)
                    {
                        Debug.Log($"{Time.time:F1}s: {shown}");
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: H
                0.1s: Hu
                0.2s: Hus
                0.3s: Hush
                0.4s: Hush.
                ```

                The typewriter only types: it raises Typed with each step and knows nothing about logs. The Narrator needs a Typewriter beside it, which [RequireComponent] (lesson 5.3.6) adds; it finds it in Awake, subscribes in OnEnable and unsubscribes in OnDisable (lesson 5.4.5), and hands it the line in Start. Show is where the text goes: a log today, a screen in unit 5.9.

                **Try this:** in the set-up lines, add `narrator.GetComponent<Typewriter>()!.SecondsPerLetter = 0.2f;` after the Line. The same steps come twice as far apart.
                """),
            new WorkedExample(
                "A callback for each speaker",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Gatehouse").AddComponent<Gatehouse>();
                Application.Run();

                public class Gatehouse : MonoBehaviour
                {
                    private const float SecondsPerLetter = 0.1f;

                    IEnumerator Start()
                    {
                        yield return StartCoroutine(Reveal("Halt!", shown => Debug.Log($"Guard: {shown}")));
                        yield return StartCoroutine(Reveal("Hi.", shown => Debug.Log($"Ayla: {shown}")));
                        Debug.Log("The gate creaks open.");
                    }

                    private IEnumerator Reveal(string line, Action<string> show)
                    {
                        for (int count = 1; count <= line.Length; count++)
                        {
                            show(line.Substring(0, count));
                            yield return new WaitForSeconds(SecondsPerLetter);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Guard: H
                Guard: Ha
                Guard: Hal
                Guard: Halt
                Guard: Halt!
                Ayla: H
                Ayla: Hi
                Ayla: Hi.
                The gate creaks open.
                ```

                Each line comes with its own callback, a lambda that says how to show it, so the guard's steps and Ayla's look different. Start waits for each line to be typed before the next, by yielding the Coroutine, and the gate opens once both are done.

                **Try this:** swap the order of the two yield return lines. Ayla speaks first now, and the guard answers.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Scribe").AddComponent<Scribe>();
                Application.Run();

                public class Scribe : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        string line = "Ink";
                        for (int count = 1; count < line.Length; count++)
                        {
                            Debug.Log(line.Substring(0, count));
                            yield return new WaitForSeconds(0.1f);
                        }
                    }
                }
                """,
                "What does this print?",
                ["I, then In", "I, then In, then Ink", "In, then Ink", "Ink"],
                0,
                "The loop stops while count is still less than 3, so the whole word never shows. It needs `<=`."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Herald").AddComponent<Herald>();
                Application.Run();

                public class Herald : MonoBehaviour
                {
                    public event Action<string>? Typed;

                    void Start()
                    {
                        StartCoroutine(Reveal("Hail"));
                        Typed += shown => Debug.Log(shown);
                    }

                    private IEnumerator Reveal(string line)
                    {
                        for (int count = 1; count <= line.Length; count++)
                        {
                            Typed?.Invoke(line.Substring(0, count));
                            yield return new WaitForSeconds(0.1f);
                        }
                    }
                }
                """,
                "What does this print?",
                ["Ha, Hai and Hail", "H, Ha, Hai and Hail", "Hail only", "Nothing"],
                0,
                "StartCoroutine runs Reveal up to its first yield return at once, so H is raised before the lambda subscribes, and nobody hears it. Subscribe first."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Bard").AddComponent<Bard>();
                Application.Run();

                public class Bard : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        yield return StartCoroutine(Sing("La"));
                        Debug.Log($"{Time.time:F1}s: applause");
                    }

                    private IEnumerator Sing(string line)
                    {
                        for (int count = 1; count <= line.Length; count++)
                        {
                            Debug.Log($"{Time.time:F1}s: {line.Substring(0, count)}");
                            yield return new WaitForSeconds(0.5f);
                        }
                    }
                }
                """,
                "What does this print?",
                ["0.0s: L, 0.5s: La, 1.0s: applause", "0.0s: L, 0.5s: La, 0.5s: applause", "0.0s: L, 0.0s: applause, 0.5s: La", "0.0s: applause, 0.0s: L, 0.5s: La"],
                0,
                "Start waits for Sing to finish, and Sing waits half a second after its last step too. So the applause comes at 1.0s."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.8.6.e1",
                Tier = ExerciseTier.Core,
                Title = "From all at once to a letter at a time",
                Prompt = """
                    This narrator logs its whole line at once. Make it a typewriter: a coroutine `Reveal`, started from Start, with a for loop that logs `Line.Substring(0, count)` for count from 1 to the line's length, waiting `SecondsPerLetter` after each step:

                    ```text
                    H
                    Hu
                    Hus
                    Hush
                    Hush.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Narrator").AddComponent<Typewriter>();
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public string Line = "Hush.";
                        public float SecondsPerLetter = 0.1f;

                        void Start()
                        {
                            Debug.Log(Line);
                        }
                    }
                    """,
                ExpectedOutput = "H\nHu\nHus\nHush\nHush.",
                MustContain = ["IEnumerator Reveal()", "StartCoroutine(Reveal())", "Line.Substring(0, count)", "count <= Line.Length", "new WaitForSeconds(SecondsPerLetter)"],
                MustNotContain = ["\"Hu\"", "Debug.Log(Line);"],
                Hint = "The loop is `for (int count = 1; count <= Line.Length; count++)`. Don't forget `using System.Collections;`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Narrator").AddComponent<Typewriter>();
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public string Line = "Hush.";
                        public float SecondsPerLetter = 0.1f;

                        void Start()
                        {
                            StartCoroutine(Reveal());
                        }

                        private IEnumerator Reveal()
                        {
                            for (int count = 1; count <= Line.Length; count++)
                            {
                                Debug.Log(Line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A slow shout",
                Prompt = """
                    Write a program with a game object called `Guard` holding a script `Typewriter`, with public fields `Line` (starting at `""`) and `SecondsPerLetter` (starting at `0.1f`). The set-up lines set the line to `Halt!` and the speed to `0.2f`. Its Start starts a typewriter coroutine that logs each step with the time from `Time.time`:

                    ```text
                    0.0s: H
                    0.2s: Ha
                    0.4s: Hal
                    0.6s: Halt
                    0.8s: Halt!
                    ```
                    """,
                ExpectedOutput = "0.0s: H\n0.2s: Ha\n0.4s: Hal\n0.6s: Halt\n0.8s: Halt!",
                MustContain = ["public string Line = \"\";", "public float SecondsPerLetter = 0.1f;", ".Line = \"Halt!\";", ".SecondsPerLetter = 0.2f;", ".Substring(0, count)", "new WaitForSeconds(SecondsPerLetter)", "{Time.time:F1}"],
                MustNotContain = ["0.2s", "\"Ha\""],
                Hint = "The lesson's typewriter, with the time added to each log. The set-up lines keep the Typewriter AddComponent gives back, so they can set its fields.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter guard = new GameObject("Guard").AddComponent<Typewriter>();
                    guard.Line = "Halt!";
                    guard.SecondsPerLetter = 0.2f;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public string Line = "";
                        public float SecondsPerLetter = 0.1f;

                        void Start()
                        {
                            StartCoroutine(Reveal());
                        }

                        private IEnumerator Reveal()
                        {
                            for (int count = 1; count <= Line.Length; count++)
                            {
                                Debug.Log($"{Time.time:F1}s: {Line.Substring(0, count)}");
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Typed, and heard",
                Prompt = """
                    Write a program with two game objects. `Typewriter` holds a script `Typewriter` with a public field `SecondsPerLetter` (`0.1f`), an event `public event Action<string>? Typed;`, and a public method `Type(string line)` that starts the reveal and gives back its Coroutine. The reveal raises Typed with each step instead of logging.

                    `Storyteller` holds a script `Storyteller` with a public reference field `Typewriter`, linked by the set-up lines. Its Start logs an error and returns if nothing's linked; otherwise it subscribes a private method `Show` to Typed, then types `Look!`. Show logs `> ` and the text. Its OnDestroy unsubscribes, if the typewriter is still there:

                    ```text
                    > L
                    > Lo
                    > Loo
                    > Look
                    > Look!
                    ```
                    """,
                ExpectedOutput = "> L\n> Lo\n> Loo\n> Look\n> Look!",
                MustContain = ["public event Action<string>? Typed;", "public Coroutine Type(string line)", "Typed?.Invoke(", "Typewriter.Typed += Show;", "Typewriter.Typed -= Show;", "Typewriter.Type(\"Look!\");"],
                MustNotContain = ["> L\"", "\"> Lo"],
                Hint = "In Storyteller's Start, the += comes before Type, or the first step is raised before Show is listening. Show takes a string: `private void Show(string shown)`.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter typewriter = new GameObject("Typewriter").AddComponent<Typewriter>();
                    Storyteller storyteller = new GameObject("Storyteller").AddComponent<Storyteller>();
                    storyteller.Typewriter = typewriter;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.1f;

                        public event Action<string>? Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }

                    public class Storyteller : MonoBehaviour
                    {
                        public Typewriter? Typewriter;

                        void Start()
                        {
                            if (Typewriter == null)
                            {
                                Debug.LogError($"{name} has no typewriter. Link one in the Inspector.");
                                return;
                            }

                            Typewriter.Typed += Show;
                            Typewriter.Type("Look!");
                        }

                        void OnDestroy()
                        {
                            if (Typewriter != null)
                            {
                                Typewriter.Typed -= Show;
                            }
                        }

                        private void Show(string shown)
                        {
                            Debug.Log($"> {shown}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.6.e4",
                Tier = ExerciseTier.Core,
                Title = "From memory: the scribe",
                Prompt = """
                    Without looking back, write a program with a game object called `Scribe` holding a script `Scribe`, whose Start is a coroutine. It types the line `Ink.` a letter every 0.1 seconds, logging each step, then logs that the scribe sets down the quill:

                    ```text
                    I
                    In
                    Ink
                    Ink.
                    The scribe sets down the quill.
                    ```
                    """,
                ExpectedOutput = "I\nIn\nInk\nInk.\nThe scribe sets down the quill.",
                MustContain = ["IEnumerator Start()", ".Substring(0, count)", "new WaitForSeconds(0.1f)", "for ("],
                MustNotContain = ["\"In\"", "\"Ink\""],
                Hint = "Keep the line in a local variable, loop count from 1 to its Length, and put the last log after the loop.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Scribe").AddComponent<Scribe>();
                    Application.Run();

                    public class Scribe : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            string line = "Ink.";
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Debug.Log(line.Substring(0, count));
                                yield return new WaitForSeconds(0.1f);
                            }

                            Debug.Log("The scribe sets down the quill.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A pause for effect",
                Prompt = """
                    A full stop deserves a pause. Write a program with a game object called `Narrator` holding a script `Typewriter`, with public fields `Line` (`"Wait..."`), `SecondsPerLetter` (`0.1f`) and `SecondsAfterStop` (`0.5f`). Its typewriter waits SecondsAfterStop after a step whose last letter is a full stop, and SecondsPerLetter after any other. Log each step with the time:

                    ```text
                    0.0s: W
                    0.1s: Wa
                    0.2s: Wai
                    0.3s: Wait
                    0.4s: Wait.
                    0.9s: Wait..
                    1.4s: Wait...
                    ```
                    """,
                ExpectedOutput = "0.0s: W\n0.1s: Wa\n0.2s: Wai\n0.3s: Wait\n0.4s: Wait.\n0.9s: Wait..\n1.4s: Wait...",
                MustContain = ["public float SecondsAfterStop = 0.5f;", "Line[count - 1] == '.'", "new WaitForSeconds("],
                MustNotContain = ["0.9s", "1.4s"],
                Hint = "The letter just shown is `Line[count - 1]`, a char (lesson 1.9.1). Work out the wait with ?: before the yield return: `float wait = Line[count - 1] == '.' ? SecondsAfterStop : SecondsPerLetter;`",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Narrator").AddComponent<Typewriter>();
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public string Line = "Wait...";
                        public float SecondsPerLetter = 0.1f;
                        public float SecondsAfterStop = 0.5f;

                        void Start()
                        {
                            StartCoroutine(Reveal());
                        }

                        private IEnumerator Reveal()
                        {
                            for (int count = 1; count <= Line.Length; count++)
                            {
                                Debug.Log($"{Time.time:F1}s: {Line.Substring(0, count)}");
                                float wait = Line[count - 1] == '.' ? SecondsAfterStop : SecondsPerLetter;
                                yield return new WaitForSeconds(wait);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Skip to the end",
                Prompt = """
                    Fast readers want to skip. This typewriter has a Skip method that does nothing, and the reader calls it at 0.5 seconds. Make it work: keep the typing coroutine's ticket and the line in fields when Type starts it. Skip stops the coroutine, if one is running, clears the ticket, and logs the whole line at once. It should log:

                    ```text
                    0.0s: B
                    0.2s: Be
                    0.4s: Beg
                    0.5s: Begone!
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter typewriter = new GameObject("Typewriter").AddComponent<Typewriter>();
                    Reader reader = new GameObject("Reader").AddComponent<Reader>();
                    reader.Typewriter = typewriter;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.2f;

                        public void Type(string line)
                        {
                            StartCoroutine(Reveal(line));
                        }

                        public void Skip()
                        {
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Debug.Log($"{Time.time:F1}s: {line.Substring(0, count)}");
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }

                    public class Reader : MonoBehaviour
                    {
                        public Typewriter? Typewriter;

                        IEnumerator Start()
                        {
                            if (Typewriter == null)
                            {
                                Debug.LogError($"{name} has no typewriter. Link one in the Inspector.");
                                yield break;
                            }

                            Typewriter.Type("Begone!");
                            yield return new WaitForSeconds(0.5f);
                            Typewriter.Skip();
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: B\n0.2s: Be\n0.4s: Beg\n0.5s: Begone!",
                MustContain = ["private Coroutine? _typing;", "_typing = StartCoroutine(Reveal(line));", "StopCoroutine(_typing);", "_typing = null;"],
                MustNotContain = ["0.5s: Begone"],
                Hint = "Two fields: `private Coroutine? _typing;` and `private string _line = \"\";`. Type sets both; Skip checks `_typing != null`, stops it, clears it, and logs `_line`. Reveal clears `_typing` when it finishes by itself.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter typewriter = new GameObject("Typewriter").AddComponent<Typewriter>();
                    Reader reader = new GameObject("Reader").AddComponent<Reader>();
                    reader.Typewriter = typewriter;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.2f;

                        private Coroutine? _typing;
                        private string _line = "";

                        public void Type(string line)
                        {
                            _line = line;
                            _typing = StartCoroutine(Reveal(line));
                        }

                        public void Skip()
                        {
                            if (_typing != null)
                            {
                                StopCoroutine(_typing);
                                _typing = null;
                                Debug.Log($"{Time.time:F1}s: {_line}");
                            }
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Debug.Log($"{Time.time:F1}s: {line.Substring(0, count)}");
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }

                            _typing = null;
                        }
                    }

                    public class Reader : MonoBehaviour
                    {
                        public Typewriter? Typewriter;

                        IEnumerator Start()
                        {
                            if (Typewriter == null)
                            {
                                Debug.LogError($"{name} has no typewriter. Link one in the Inspector.");
                                yield break;
                            }

                            Typewriter.Type("Begone!");
                            yield return new WaitForSeconds(0.5f);
                            Typewriter.Skip();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A callback for Brom",
                Prompt = """
                    Write a program with a game object called `Smithy` holding a script `Smithy`, with a private coroutine `Reveal(string line, Action<string> show)` that calls `show` with each step of the line, a tenth of a second apart. Its Start starts Reveal for the line `Aye.`, passing a lambda that logs the step after `Brom: `:

                    ```text
                    Brom: A
                    Brom: Ay
                    Brom: Aye
                    Brom: Aye.
                    ```
                    """,
                ExpectedOutput = "Brom: A\nBrom: Ay\nBrom: Aye\nBrom: Aye.",
                MustContain = ["IEnumerator Reveal(string line, Action<string> show)", "show(line.Substring(0, count));", "shown => Debug.Log("],
                MustNotContain = ["Brom: A\"", "event"],
                Hint = "Start: `StartCoroutine(Reveal(\"Aye.\", shown => Debug.Log($\"Brom: {shown}\")));`. Inside Reveal, `show` is called like a method.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Smithy").AddComponent<Smithy>();
                    Application.Run();

                    public class Smithy : MonoBehaviour
                    {
                        void Start()
                        {
                            StartCoroutine(Reveal("Aye.", shown => Debug.Log($"Brom: {shown}")));
                        }

                        private IEnumerator Reveal(string line, Action<string> show)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                show(line.Substring(0, count));
                                yield return new WaitForSeconds(0.1f);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A conversation",
                Prompt = """
                    Write a program with a game object called `Gatehouse` holding a script `Conversation`, with a public array of tuples (lesson 1.16.5) `Lines`, of type `(string Speaker, string Text)[]`, starting empty. The set-up lines fill it with `("Guard", "Who?")` and `("Ayla", "Me.")`.

                    Its Start is a coroutine. For each line in turn, it types the text a letter every 0.1 seconds, with a `Reveal(string line, Action<string> show)` coroutine, and waits for it to finish by yielding the Coroutine before the next line. Each step is logged after the speaker's name. When every line is done, it logs that the gate opens:

                    ```text
                    Guard: W
                    Guard: Wh
                    Guard: Who
                    Guard: Who?
                    Ayla: M
                    Ayla: Me
                    Ayla: Me.
                    The gate opens.
                    ```
                    """,
                ExpectedOutput = "Guard: W\nGuard: Wh\nGuard: Who\nGuard: Who?\nAyla: M\nAyla: Me\nAyla: Me.\nThe gate opens.",
                MustContain = ["(string Speaker, string Text)[] Lines", ".Lines = [(\"Guard\", \"Who?\"), (\"Ayla\", \"Me.\")];", "IEnumerator Reveal(string line, Action<string> show)", "yield return StartCoroutine(Reveal(", "foreach ("],
                MustNotContain = ["Guard: W", "Ayla: M"],
                Hint = "In the foreach, the lambda can use the line's Speaker: `shown => Debug.Log($\"{line.Speaker}: {shown}\")`. Each `yield return StartCoroutine(...)` waits for that line before the loop moves on.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Conversation conversation = new GameObject("Gatehouse").AddComponent<Conversation>();
                    conversation.Lines = [("Guard", "Who?"), ("Ayla", "Me.")];
                    Application.Run();

                    public class Conversation : MonoBehaviour
                    {
                        private const float SecondsPerLetter = 0.1f;

                        public (string Speaker, string Text)[] Lines = [];

                        IEnumerator Start()
                        {
                            foreach ((string Speaker, string Text) line in Lines)
                            {
                                yield return StartCoroutine(Reveal(line.Text, shown => Debug.Log($"{line.Speaker}: {shown}")));
                            }

                            Debug.Log("The gate opens.");
                        }

                        private IEnumerator Reveal(string line, Action<string> show)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                show(line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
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
                Id = "5.8.6.pc1",
                Title = "A narrator in Unity",
                Steps = """
                    1. Open Practice. Make two MonoBehaviour Scripts, Typewriter and Narrator, with the code below, and save them. Typewriter needs `using System;` for Action; in Unity the event has no ?, and the fields are private serialized ones.
                    2. Make an empty game object called Narrator and add the Narrator script. [RequireComponent] adds a Typewriter beside it: check the Inspector shows both.
                    3. Save the scene, make sure Collapse is off in the Console window, press Play, and watch the Console window. Then stop.

                    ```
                    using System;
                    using System.Collections;
                    using UnityEngine;

                    public class Typewriter : MonoBehaviour
                    {
                        [SerializeField] private float _secondsPerLetter = 0.1f;

                        public event Action<string> Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(_secondsPerLetter);
                            }
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    [RequireComponent(typeof(Typewriter))]
                    public class Narrator : MonoBehaviour
                    {
                        [SerializeField] private string _line = "Who goes there?";

                        private Typewriter _typewriter;

                        void Awake()
                        {
                            _typewriter = GetComponent<Typewriter>();
                        }

                        void OnEnable()
                        {
                            _typewriter.Typed += Show;
                        }

                        void OnDisable()
                        {
                            _typewriter.Typed -= Show;
                        }

                        void Start()
                        {
                            _typewriter.Type(_line);
                        }

                        private void Show(string shown)
                        {
                            Debug.Log(shown);
                        }
                    }
                    ```
                    """,
                Expected = """
                    Fifteen lines, a tenth of a second apart, from `W`, `Wh` and `Who` to `Who goes there?`. A step that ends in a space, such as `Who `, looks just like the one before it. Change Seconds Per Letter on the Typewriter in the Inspector to 0.3 before you press Play again, and the same lines come three times as slowly.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Action<>' could not be found`: Typewriter is missing `using System;`.
                    - The first line is `Wh`, not `W`: Narrator calls Type before it subscribes. In this code, OnEnable subscribes long before Start types, so check you haven't moved the += into Start after the Type line.
                    - Only one line, with a number beside it: Collapse is on, and is folding the lines together. Turn it off.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.8.6.d1",
                Prompt = """
                    The last step never shows: this logs `R`, `Ru` and `Run`, but never `Run!`. Fix it so it logs:

                    ```text
                    R
                    Ru
                    Run
                    Run!
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Narrator").AddComponent<Typewriter>();
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public string Line = "Run!";
                        public float SecondsPerLetter = 0.1f;

                        void Start()
                        {
                            StartCoroutine(Reveal());
                        }

                        private IEnumerator Reveal()
                        {
                            for (int count = 1; count < Line.Length; count++)
                            {
                                Debug.Log(Line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }
                    """,
                ExpectedOutput = "R\nRu\nRun\nRun!",
                Hint = "The last step shows all 4 letters, so count must reach Line.Length. Which comparison lets it?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Narrator").AddComponent<Typewriter>();
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public string Line = "Run!";
                        public float SecondsPerLetter = 0.1f;

                        void Start()
                        {
                            StartCoroutine(Reveal());
                        }

                        private IEnumerator Reveal()
                        {
                            for (int count = 1; count <= Line.Length; count++)
                            {
                                Debug.Log(Line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "5.8.6.d2",
                Prompt = """
                    The first letter goes missing: this logs `> Lo`, `> Loo`, `> Look` and `> Look!`, without `> L`. Fix it so it logs:

                    ```text
                    > L
                    > Lo
                    > Loo
                    > Look
                    > Look!
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter typewriter = new GameObject("Typewriter").AddComponent<Typewriter>();
                    Storyteller storyteller = new GameObject("Storyteller").AddComponent<Storyteller>();
                    storyteller.Typewriter = typewriter;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.1f;

                        public event Action<string>? Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }

                    public class Storyteller : MonoBehaviour
                    {
                        public Typewriter? Typewriter;

                        void Start()
                        {
                            if (Typewriter == null)
                            {
                                Debug.LogError($"{name} has no typewriter. Link one in the Inspector.");
                                return;
                            }

                            Typewriter.Type("Look!");
                            Typewriter.Typed += Show;
                        }

                        void OnDestroy()
                        {
                            if (Typewriter != null)
                            {
                                Typewriter.Typed -= Show;
                            }
                        }

                        private void Show(string shown)
                        {
                            Debug.Log($"> {shown}");
                        }
                    }
                    """,
                ExpectedOutput = "> L\n> Lo\n> Loo\n> Look\n> Look!",
                Hint = "Type starts a coroutine, and StartCoroutine runs it to its first yield return straight away. Who is listening when the first step is raised?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter typewriter = new GameObject("Typewriter").AddComponent<Typewriter>();
                    Storyteller storyteller = new GameObject("Storyteller").AddComponent<Storyteller>();
                    storyteller.Typewriter = typewriter;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.1f;

                        public event Action<string>? Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }

                    public class Storyteller : MonoBehaviour
                    {
                        public Typewriter? Typewriter;

                        void Start()
                        {
                            if (Typewriter == null)
                            {
                                Debug.LogError($"{name} has no typewriter. Link one in the Inspector.");
                                return;
                            }

                            Typewriter.Typed += Show;
                            Typewriter.Type("Look!");
                        }

                        void OnDestroy()
                        {
                            if (Typewriter != null)
                            {
                                Typewriter.Typed -= Show;
                            }
                        }

                        private void Show(string shown)
                        {
                            Debug.Log($"> {shown}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a typewriter effect?",
                null,
                ["Showing text a letter at a time, as if it were being typed, so a line of story is read as it appears", "A font that looks like an old typewriter's", "Logging every key the player presses", "Writing a line to a file a letter at a time"],
                0,
                "It's a coroutine: show one letter more, wait, and again, until the line is whole."),
            new QuizQuestion(
                "In the loop `for (int count = 1; count <= line.Length; count++)`, what does `line.Substring(0, count)` give?",
                null,
                ["The first count letters of the line", "The letter at position count", "The line without its first count letters", "The last count letters"],
                0,
                "Substring(0, count) starts at the first letter and takes count of them. As count grows, so does the text shown."),
            new QuizQuestion(
                "Why does the typewriter raise an event rather than log or show the text itself?",
                null,
                ["So it doesn't care where the text goes: a log, a screen or anything else can subscribe", "Because a coroutine can't call Debug.Log", "Because events are faster", "So the text is typed twice"],
                0,
                "The typewriter only types. Whatever shows text listens, so the same typewriter serves the log today and a screen in unit 5.9."),
            new QuizQuestion(
                "A script calls `typewriter.Type(\"Hi\")` and then subscribes to Typed. What does it hear?",
                null,
                ["Only Hi: the first step, H, was raised inside StartCoroutine, before it subscribed", "H and Hi", "Nothing", "Hi twice"],
                0,
                "StartCoroutine runs the coroutine to its first yield return straight away. Subscribe first, then type."),
            new QuizQuestion(
                "Why does Type give back the Coroutine it starts?",
                null,
                ["So the caller can wait for the line with yield return, or stop it", "Because every public method must return something", "So the line can be typed twice", "To make the typing faster"],
                0,
                "Yielding it waits until the line is typed; StopCoroutine with it skips the rest."),
        ],
        RecapCards =
        [
            new RecapCard("5.8.6.c1", "What is a typewriter effect?", "Showing text a letter at a time, as if it were being typed, so a line of story is read as it appears."),
            new RecapCard("5.8.6.c2", "What's the heart of a typewriter coroutine?", "for count from 1 to line.Length: hand on line.Substring(0, count), then wait the time per letter."),
            new RecapCard("5.8.6.c3", "How does a typewriter hand each step on?", "It raises an event, such as Typed, with the text so far, or calls a callback it was given. It doesn't show the text itself."),
            new RecapCard("5.8.6.c4", "Why subscribe to the typewriter's event before calling Type?", "StartCoroutine runs the coroutine to its first yield return at once, so the first letter is raised before a late subscriber listens."),
        ],
    };

    private static LessonContent ProjectTheTrapRoom() => new()
    {
        LessonId = "5.8.7",
        Concept = """
            **What you'll build:** a trap room in the Old Cellar's depths, run by timed events. When Ayla steps in, a narrator says `Click.`, a letter at a time. Then a fuse catches, hissing its way towards a barrel of powder, and the gate behind her begins to fall. She stamps the fuse out before it reaches the powder, but the gate slams shut, and the narrator has the last word. It uses the whole unit: coroutines and their waits, a Coroutine kept to stop one, a timer in Update, and a typewriter with an event, all told by one script that runs the scene.

            **A sample run:**

            ```text
            Ayla steps into the trap room.
            > C
            > Cl
            > Cli
            > Clic
            > Click
            > Click.
            0.6s: the fuse hisses. 3 left.
            0.6s: the gate begins to fall.
            1.4s: Ayla stamps out the fuse.
            3.0s: the gate slams shut.
            > S
            > Sa
            > Saf
            > Safe
            > Safe.
            Ayla is shut in, but the powder never caught.
            ```

            The fuse has 3 seconds to burn, so without Ayla it would go BOOM at 3.6 seconds. The gate takes 2.4 seconds to fall. Ayla stamps 0.8 seconds after the fuse catches.

            **The plan:**

            1. The fuse: a Fuse script whose Light starts a coroutine that hisses each second and goes BOOM; the trap room lights it.
            2. Stamped out: the fuse keeps its Coroutine and can be stamped out; the trap room's Start becomes a coroutine that waits, then stamps.
            3. The gate: a Gate script with a timer in Update that falls for 2.4 seconds once it's told to close.
            4. Waiting for the gate: the trap room waits until the gate is shut, then says how things stand.
            5. The narrator: a Typewriter with an event; the trap room listens, and waits for `Click.` before the fuse catches.
            6. The last word: after the gate, the narrator says `Safe.`, or, if the fuse had gone off, `Smoke.`, with an ending to match.

            Each step is an exercise, and each starts from your code for the step before, with the comment `// Emberfall: the trap room` at the top. Then the PC tasks build the same scripts in Emberfall's Unity project, in a scene of its own, play it, and commit it to Git.
            """,
        UnderTheHood = """
            **Write the timeline first.** A program run by timed events is easiest to plan as a timeline, written down before any code: 0.0, Ayla enters and the narration starts; 0.6, it ends, the fuse catches and the gate starts to fall; 1.4, she stamps; 3.0, the gate is shut; then the last line. Work each time out by hand: six letters at 0.1 seconds is 0.6; 0.6 and 0.8 is 1.4; 0.6 and 2.4 is 3.0. Then check the program against it.

            **One conductor.** The trap room is the only script that knows the story. The fuse only burns, the gate only falls and the narrator only types; each has a public method or two, and the trap room calls them in order, waiting between. A new trap is a new conductor, using the same parts.

            **Wait on things, not on times.** The trap room waits until the gate says it's shut, rather than for 2.4 seconds of its own. If someone slows the gate down in the Inspector, the story still holds together. The same goes for yielding the narrator's Coroutine: the next step waits for the line, however long it takes.

            **Build and test a step at a time.** Run each step and compare it with what you worked out. A timing that's a frame off shows up as a tenth of a second at once, while there's only one new piece to blame.
            """,
        Examples =
        [
            new WorkedExample(
                "The sleeping guardian",
                """
                using System.Collections;
                using Sharpen.Engine;

                Guardian guardian = new GameObject("Guardian").AddComponent<Guardian>();
                Shrine shrine = new GameObject("Shrine").AddComponent<Shrine>();
                shrine.Guardian = guardian;
                Application.Run();

                public class Guardian : MonoBehaviour
                {
                    public float WakeTime = 1.5f;

                    private float _timeLeft;
                    private bool _waking;

                    public bool IsAwake { get; private set; }

                    public void Wake()
                    {
                        _timeLeft = WakeTime;
                        _waking = true;
                        Debug.Log($"{Time.time:F1}s: the guardian stirs.");
                    }

                    void Update()
                    {
                        if (!_waking)
                        {
                            return;
                        }

                        _timeLeft -= Time.deltaTime;
                        if (_timeLeft <= 0f)
                        {
                            _waking = false;
                            IsAwake = true;
                            Debug.Log($"{Time.time:F1}s: the guardian opens its eyes.");
                            enabled = false;
                        }
                    }
                }

                public class Shrine : MonoBehaviour
                {
                    public Guardian? Guardian;

                    IEnumerator Start()
                    {
                        if (Guardian == null)
                        {
                            Debug.LogError($"{name} has no guardian. Link one in the Inspector.");
                            yield break;
                        }

                        Debug.Log("Ayla lights the shrine's candles.");
                        Guardian.Wake();
                        yield return new WaitUntil(() => Guardian.IsAwake);
                        yield return StartCoroutine(Say("Who?", shown => Debug.Log($"Guardian: {shown}")));
                        Debug.Log("The shrine falls silent.");
                    }

                    private IEnumerator Say(string line, Action<string> show)
                    {
                        for (int count = 1; count <= line.Length; count++)
                        {
                            show(line.Substring(0, count));
                            yield return new WaitForSeconds(0.1f);
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla lights the shrine's candles.
                0.0s: the guardian stirs.
                1.5s: the guardian opens its eyes.
                Guardian: W
                Guardian: Wh
                Guardian: Who
                Guardian: Who?
                The shrine falls silent.
                ```

                The same shape as the trap room, smaller: a part with a timer and a property saying when it's done, and a conductor whose Start is a coroutine. The shrine wakes the guardian, waits until it's awake, and has it speak through a typewriter with a callback.

                **Try this:** set WakeTime to 3f. The guardian takes twice as long to open its eyes, and the shrine waits for it, with no change to the shrine at all.
                """),
            new WorkedExample(
                "Ringing for the ferry",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Jetty").AddComponent<Jetty>();
                Application.Run();

                public class Jetty : MonoBehaviour
                {
                    private bool _ferryHere;
                    private Coroutine? _ringing;

                    IEnumerator Start()
                    {
                        Debug.Log($"{Time.time:F1}s: Ayla rings for the ferry.");
                        _ringing = StartCoroutine(Ring());
                        Invoke(nameof(Arrive), 1.2f);
                        yield return new WaitUntil(() => _ferryHere);
                        if (_ringing != null)
                        {
                            StopCoroutine(_ringing);
                            _ringing = null;
                        }

                        Debug.Log($"{Time.time:F1}s: Ayla stops ringing and steps aboard.");
                    }

                    private IEnumerator Ring()
                    {
                        while (true)
                        {
                            Debug.Log($"{Time.time:F1}s: ding");
                            yield return new WaitForSeconds(0.5f);
                        }
                    }

                    private void Arrive()
                    {
                        _ferryHere = true;
                        Debug.Log($"{Time.time:F1}s: the ferry bumps against the jetty.");
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: Ayla rings for the ferry.
                0.0s: ding
                0.5s: ding
                1.0s: ding
                1.2s: the ferry bumps against the jetty.
                1.2s: Ayla stops ringing and steps aboard.
                ```

                Three of the unit's tools in one small scene: an endless coroutine kept by its ticket, an Invoke that brings the ferry, and a WaitUntil that notices it. When the ferry is in, the bell is stopped for good.

                **Try this:** change the Invoke's 1.2f to 2.2f. Ayla rings twice more before the ferry comes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Vault").AddComponent<Vault>();
                Application.Run();

                public class Vault : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        Debug.Log($"{Time.time:F1}s: the vault door groans.");
                        yield return StartCoroutine(Turn(3));
                        Debug.Log($"{Time.time:F1}s: the vault swings open.");
                    }

                    private IEnumerator Turn(int wheels)
                    {
                        for (int wheel = 1; wheel <= wheels; wheel++)
                        {
                            yield return new WaitForSeconds(0.5f);
                            Debug.Log($"{Time.time:F1}s: wheel {wheel} turns.");
                        }
                    }
                }
                """,
                "When does the vault swing open?",
                ["1.5s, straight after wheel 3", "0.0s, before any wheel turns", "2.0s, half a second after wheel 3", "0.5s, after wheel 1"],
                0,
                "Start waits for Turn to finish. Turn's last step is logging wheel 3 at 1.5 seconds, and then it ends, so the vault opens in that same frame."),
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                Lamp lamp = new GameObject("Lamp").AddComponent<Lamp>();
                Keeper keeper = new GameObject("Keeper").AddComponent<Keeper>();
                keeper.Lamp = lamp;
                Application.Run();

                public class Lamp : MonoBehaviour
                {
                    public bool IsLit { get; private set; }

                    public void Light()
                    {
                        Invoke(nameof(Catch), 1f);
                    }

                    private void Catch()
                    {
                        IsLit = true;
                        Debug.Log($"{Time.time:F1}s: the lamp catches.");
                    }
                }

                public class Keeper : MonoBehaviour
                {
                    public Lamp? Lamp;

                    IEnumerator Start()
                    {
                        if (Lamp == null)
                        {
                            yield break;
                        }

                        Lamp.Light();
                        yield return new WaitUntil(() => Lamp.IsLit);
                        Debug.Log($"{Time.time:F1}s: the keeper climbs down.");
                    }
                }
                """,
                "What does this print?",
                ["1.0s: the lamp catches., then 1.0s: the keeper climbs down.", "0.0s: the keeper climbs down., then 1.0s: the lamp catches.", "1.0s: the lamp catches. only", "1.0s: the keeper climbs down. only"],
                0,
                "The keeper waits on the lamp, not on a time: once the lamp says it's lit, the keeper's condition is true, and he climbs down."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "5.8.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the fuse",
                Prompt = """
                    Start the trap room. Write a program with two game objects. `Fuse` holds a script `Fuse` with a public int `Seconds`, starting at 3, and a public method `Light()` that starts a coroutine `Burn`. Burn counts down from Seconds, logging a hiss each second, then logs BOOM.

                    `Trap Room` holds a script `TrapRoom` with a public reference field `Fuse`, linked by the set-up lines. Its Start logs an error and returns if nothing's linked; otherwise it logs that Ayla steps in, and lights the fuse:

                    ```text
                    Ayla steps into the trap room.
                    0.0s: the fuse hisses. 3 left.
                    1.0s: the fuse hisses. 2 left.
                    2.0s: the fuse hisses. 1 left.
                    3.0s: BOOM!
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the trap room
                    """,
                ExpectedOutput = "Ayla steps into the trap room.\n0.0s: the fuse hisses. 3 left.\n1.0s: the fuse hisses. 2 left.\n2.0s: the fuse hisses. 1 left.\n3.0s: BOOM!",
                MustContain = ["public int Seconds = 3;", "public void Light()", "StartCoroutine(Burn())", "new WaitForSeconds(1f)", "public Fuse? Fuse;", "Fuse.Light();"],
                MustNotContain = ["3 left", "3.0s"],
                Hint = "Burn's loop is `for (int left = Seconds; left > 0; left--)`, with the hiss and a one-second wait inside, and BOOM after it.",
                Solution = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Fuse = fuse;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        public void Light()
                        {
                            StartCoroutine(Burn());
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Fuse? Fuse;

                        void Start()
                        {
                            if (Fuse == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its fuse in the Inspector.");
                                return;
                            }

                            Debug.Log("Ayla steps into the trap room.");
                            Fuse.Light();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: stamped out",
                Prompt = """
                    Give Fuse a field `private Coroutine? _burning;`, set by Light and cleared when Burn ends, and a public method `StampOut()` that stops the burning coroutine if there is one, and clears the field.

                    Give TrapRoom a public float `StampAfter`, starting at `0.8f`, and make its Start a coroutine, `IEnumerator Start()`: after lighting the fuse, it waits StampAfter seconds, logs that Ayla stamps out the fuse, and stamps it out:

                    ```text
                    Ayla steps into the trap room.
                    0.0s: the fuse hisses. 3 left.
                    0.8s: Ayla stamps out the fuse.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Fuse = fuse;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        public void Light()
                        {
                            StartCoroutine(Burn());
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Fuse? Fuse;

                        void Start()
                        {
                            if (Fuse == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its fuse in the Inspector.");
                                return;
                            }

                            Debug.Log("Ayla steps into the trap room.");
                            Fuse.Light();
                        }
                    }
                    """,
                ExpectedOutput = "Ayla steps into the trap room.\n0.0s: the fuse hisses. 3 left.\n0.8s: Ayla stamps out the fuse.",
                MustContain = ["private Coroutine? _burning;", "_burning = StartCoroutine(Burn());", "public void StampOut()", "StopCoroutine(_burning);", "IEnumerator Start()", "public float StampAfter = 0.8f;", "new WaitForSeconds(StampAfter)", "Fuse.StampOut();"],
                MustNotContain = ["0.8s"],
                Hint = "In an IEnumerator Start, the early return for a missing link becomes `yield break;`.",
                Solution = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Fuse = fuse;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Fuse? Fuse;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Fuse == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its fuse in the Inspector.");
                                yield break;
                            }

                            Debug.Log("Ayla steps into the trap room.");
                            Fuse.Light();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: the gate",
                Prompt = """
                    Add a third game object, `Gate`, holding a script `Gate`, made after the fuse and before the trap room. It has a public float `CloseTime`, starting at `2.4f`; a timer `_timeLeft` and a bool `_closing`; and a property `public bool IsShut { get; private set; }`.

                    Its public `Close()` sets the timer to CloseTime, starts it closing and logs that the gate begins to fall. Its Update does nothing unless it's closing; otherwise it counts the timer down, and when it runs out, stops closing, sets IsShut, logs that the gate slams shut, and switches itself off.

                    TrapRoom gets a public reference field `Gate`, linked by the set-up lines and checked with the fuse, and closes the gate straight after lighting the fuse:

                    ```text
                    Ayla steps into the trap room.
                    0.0s: the fuse hisses. 3 left.
                    0.0s: the gate begins to fall.
                    0.8s: Ayla stamps out the fuse.
                    2.4s: the gate slams shut.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Fuse = fuse;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Fuse? Fuse;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Fuse == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its fuse in the Inspector.");
                                yield break;
                            }

                            Debug.Log("Ayla steps into the trap room.");
                            Fuse.Light();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                        }
                    }
                    """,
                ExpectedOutput = "Ayla steps into the trap room.\n0.0s: the fuse hisses. 3 left.\n0.0s: the gate begins to fall.\n0.8s: Ayla stamps out the fuse.\n2.4s: the gate slams shut.",
                MustContain = ["public float CloseTime = 2.4f;", "public bool IsShut { get; private set; }", "public void Close()", "_timeLeft -= Time.deltaTime;", "if (_timeLeft <= 0f)", "public Gate? Gate;", "Gate.Close();"],
                MustNotContain = ["2.4s", "Invoke("],
                Hint = "The gate's Update starts with `if (!_closing) { return; }`. Without `enabled = false;` once it's shut, its Update would run for ever, and the game would never end.",
                Solution = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Fuse = fuse;
                    room.Gate = gate;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        public float CloseTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = CloseTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Fuse? Fuse;
                        public Gate? Gate;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Fuse == null || Gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its fuse and gate in the Inspector.");
                                yield break;
                            }

                            Debug.Log("Ayla steps into the trap room.");
                            Fuse.Light();
                            Gate.Close();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: waiting for the gate",
                Prompt = """
                    After stamping out the fuse, the trap room waits until the gate is shut, with WaitUntil and the gate's IsShut, then logs how things stand:

                    ```text
                    Ayla steps into the trap room.
                    0.0s: the fuse hisses. 3 left.
                    0.0s: the gate begins to fall.
                    0.8s: Ayla stamps out the fuse.
                    2.4s: the gate slams shut.
                    Ayla is shut in, but the powder never caught.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Fuse = fuse;
                    room.Gate = gate;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        public float CloseTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = CloseTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Fuse? Fuse;
                        public Gate? Gate;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Fuse == null || Gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its fuse and gate in the Inspector.");
                                yield break;
                            }

                            Debug.Log("Ayla steps into the trap room.");
                            Fuse.Light();
                            Gate.Close();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                        }
                    }
                    """,
                ExpectedOutput = "Ayla steps into the trap room.\n0.0s: the fuse hisses. 3 left.\n0.0s: the gate begins to fall.\n0.8s: Ayla stamps out the fuse.\n2.4s: the gate slams shut.\nAyla is shut in, but the powder never caught.",
                MustContain = ["yield return new WaitUntil(() => Gate.IsShut);"],
                MustNotContain = ["WaitForSeconds(2.4f)", "WaitForSeconds(1.6f)"],
                Hint = "Wait on the gate itself, not on a number of seconds, so the trap room still works if the gate's CloseTime changes.",
                Solution = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Fuse = fuse;
                    room.Gate = gate;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        public float CloseTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = CloseTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Fuse? Fuse;
                        public Gate? Gate;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Fuse == null || Gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its fuse and gate in the Inspector.");
                                yield break;
                            }

                            Debug.Log("Ayla steps into the trap room.");
                            Fuse.Light();
                            Gate.Close();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                            yield return new WaitUntil(() => Gate.IsShut);
                            Debug.Log("Ayla is shut in, but the powder never caught.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the narrator",
                Prompt = """
                    Add the lesson 5.8.6 typewriter: a `Typewriter` script with a public float `SecondsPerLetter` (`0.1f`), an event `Typed`, and a public `Type(string line)` that gives back the Coroutine of its reveal. Its game object, `Narrator`, is made first in the set-up lines.

                    TrapRoom gets a public reference field `Narrator` for a Typewriter, checked with the others. At the start, it subscribes a private method `Show` to Typed, which logs `> ` and the text; it unsubscribes in OnDestroy, if the narrator is still there. After logging that Ayla steps in, it waits for the narrator to type `Click.` before the fuse catches:

                    ```text
                    Ayla steps into the trap room.
                    > C
                    > Cl
                    > Cli
                    > Clic
                    > Click
                    > Click.
                    0.6s: the fuse hisses. 3 left.
                    0.6s: the gate begins to fall.
                    1.4s: Ayla stamps out the fuse.
                    3.0s: the gate slams shut.
                    Ayla is shut in, but the powder never caught.
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Fuse = fuse;
                    room.Gate = gate;
                    Application.Run();

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        public float CloseTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = CloseTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Fuse? Fuse;
                        public Gate? Gate;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Fuse == null || Gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its fuse and gate in the Inspector.");
                                yield break;
                            }

                            Debug.Log("Ayla steps into the trap room.");
                            Fuse.Light();
                            Gate.Close();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                            yield return new WaitUntil(() => Gate.IsShut);
                            Debug.Log("Ayla is shut in, but the powder never caught.");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla steps into the trap room.\n> C\n> Cl\n> Cli\n> Clic\n> Click\n> Click.\n0.6s: the fuse hisses. 3 left.\n0.6s: the gate begins to fall.\n1.4s: Ayla stamps out the fuse.\n3.0s: the gate slams shut.\nAyla is shut in, but the powder never caught.",
                MustContain = ["public event Action<string>? Typed;", "public Coroutine Type(string line)", "public Typewriter? Narrator;", "Narrator.Typed += Show;", "Narrator.Typed -= Show;", "yield return Narrator.Type(\"Click.\");"],
                MustNotContain = ["> Cl", "0.6s"],
                Hint = "Subscribe before the first Type, or `> C` is lost. Yielding the Coroutine from Type makes everything after it wait for the line: every time after it moves 0.6 seconds later.",
                Solution = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter narrator = new GameObject("Narrator").AddComponent<Typewriter>();
                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Narrator = narrator;
                    room.Fuse = fuse;
                    room.Gate = gate;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.1f;

                        public event Action<string>? Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        public float CloseTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = CloseTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Typewriter? Narrator;
                        public Fuse? Fuse;
                        public Gate? Gate;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Narrator == null || Fuse == null || Gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its narrator, fuse and gate in the Inspector.");
                                yield break;
                            }

                            Narrator.Typed += Show;
                            Debug.Log("Ayla steps into the trap room.");
                            yield return Narrator.Type("Click.");
                            Fuse.Light();
                            Gate.Close();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                            yield return new WaitUntil(() => Gate.IsShut);
                            Debug.Log("Ayla is shut in, but the powder never caught.");
                        }

                        void OnDestroy()
                        {
                            if (Narrator != null)
                            {
                                Narrator.Typed -= Show;
                            }
                        }

                        private void Show(string shown)
                        {
                            Debug.Log($"> {shown}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "5.8.7.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: the last word",
                Prompt = """
                    Finish the room with two endings. Give Fuse a property `public bool IsBurning => _burning != null;` and a property `public bool HasExploded { get; private set; }`, set just before BOOM.

                    TrapRoom only stamps, and only logs the stamp, if the fuse is still burning. Once the gate is shut, if the fuse has exploded, the narrator types `Smoke.` and the room logs `The trap room fills with smoke.`; otherwise the narrator types `Safe.` and the room logs that Ayla is shut in, but the powder never caught. Wait for each line to be typed before the last log. The sample run is the safe ending:

                    ```text
                    Ayla steps into the trap room.
                    > C
                    > Cl
                    > Cli
                    > Clic
                    > Click
                    > Click.
                    0.6s: the fuse hisses. 3 left.
                    0.6s: the gate begins to fall.
                    1.4s: Ayla stamps out the fuse.
                    3.0s: the gate slams shut.
                    > S
                    > Sa
                    > Saf
                    > Safe
                    > Safe.
                    Ayla is shut in, but the powder never caught.
                    ```

                    Then, to see the other ending, set `room.StampAfter = 3.5f;` in the set-up lines and run it again. Ayla is too late: the fuse goes BOOM, there's no stamp, and the narrator says `Smoke.` Put it back to finish.
                    """,
                StarterCode = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter narrator = new GameObject("Narrator").AddComponent<Typewriter>();
                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Narrator = narrator;
                    room.Fuse = fuse;
                    room.Gate = gate;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.1f;

                        public event Action<string>? Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        public float CloseTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = CloseTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Typewriter? Narrator;
                        public Fuse? Fuse;
                        public Gate? Gate;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Narrator == null || Fuse == null || Gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its narrator, fuse and gate in the Inspector.");
                                yield break;
                            }

                            Narrator.Typed += Show;
                            Debug.Log("Ayla steps into the trap room.");
                            yield return Narrator.Type("Click.");
                            Fuse.Light();
                            Gate.Close();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                            yield return new WaitUntil(() => Gate.IsShut);
                            Debug.Log("Ayla is shut in, but the powder never caught.");
                        }

                        void OnDestroy()
                        {
                            if (Narrator != null)
                            {
                                Narrator.Typed -= Show;
                            }
                        }

                        private void Show(string shown)
                        {
                            Debug.Log($"> {shown}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla steps into the trap room.\n> C\n> Cl\n> Cli\n> Clic\n> Click\n> Click.\n0.6s: the fuse hisses. 3 left.\n0.6s: the gate begins to fall.\n1.4s: Ayla stamps out the fuse.\n3.0s: the gate slams shut.\n> S\n> Sa\n> Saf\n> Safe\n> Safe.\nAyla is shut in, but the powder never caught.",
                MustContain = ["public bool IsBurning => _burning != null;", "public bool HasExploded { get; private set; }", "HasExploded = true;", "if (Fuse.IsBurning)", "if (Fuse.HasExploded)", "yield return Narrator.Type(\"Smoke.\");", "yield return Narrator.Type(\"Safe.\");", "The trap room fills with smoke."],
                MustNotContain = ["> Sa", "3.0s"],
                Hint = "Two ifs in the room: one around the stamp, one choosing the ending after the WaitUntil. In the ending, the yield return comes before the log, so the line is typed first.",
                Solution = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter narrator = new GameObject("Narrator").AddComponent<Typewriter>();
                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Narrator = narrator;
                    room.Fuse = fuse;
                    room.Gate = gate;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.1f;

                        public event Action<string>? Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public bool IsBurning => _burning != null;

                        public bool HasExploded { get; private set; }

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            HasExploded = true;
                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        public float CloseTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = CloseTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Typewriter? Narrator;
                        public Fuse? Fuse;
                        public Gate? Gate;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Narrator == null || Fuse == null || Gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its narrator, fuse and gate in the Inspector.");
                                yield break;
                            }

                            Narrator.Typed += Show;
                            Debug.Log("Ayla steps into the trap room.");
                            yield return Narrator.Type("Click.");
                            Fuse.Light();
                            Gate.Close();
                            yield return new WaitForSeconds(StampAfter);
                            if (Fuse.IsBurning)
                            {
                                Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                                Fuse.StampOut();
                            }

                            yield return new WaitUntil(() => Gate.IsShut);
                            if (Fuse.HasExploded)
                            {
                                yield return Narrator.Type("Smoke.");
                                Debug.Log("The trap room fills with smoke.");
                            }
                            else
                            {
                                yield return Narrator.Type("Safe.");
                                Debug.Log("Ayla is shut in, but the powder never caught.");
                            }
                        }

                        void OnDestroy()
                        {
                            if (Narrator != null)
                            {
                                Narrator.Typed -= Show;
                            }
                        }

                        private void Show(string shown)
                        {
                            Debug.Log($"> {shown}");
                        }
                    }
                    """,
            },
        ],
        PcTasks =
        [
            new PcTask
            {
                Id = "5.8.7.pc1",
                Title = "The trap room's scripts",
                Steps = """
                    1. Open Emberfall from Unity Hub. In the Project window, click Assets.
                    2. Make four MonoBehaviour Scripts, Typewriter, Fuse, Gate and TrapRoom, give each the code below, and save them. As Unity has them, the links and settings are private serialized fields, there's no ?, and Typewriter needs `using System;` for Action.
                    3. Switch to Unity and check the Console window has no red errors.

                    ```
                    using System;
                    using System.Collections;
                    using UnityEngine;

                    public class Typewriter : MonoBehaviour
                    {
                        [SerializeField] private float _secondsPerLetter = 0.1f;

                        public event Action<string> Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(_secondsPerLetter);
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections;
                    using UnityEngine;

                    public class Fuse : MonoBehaviour
                    {
                        [SerializeField] private int _seconds = 3;

                        private Coroutine _burning;

                        public bool IsBurning => _burning != null;

                        public bool HasExploded { get; private set; }

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = _seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            HasExploded = true;
                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }
                    ```

                    ```
                    using UnityEngine;

                    public class Gate : MonoBehaviour
                    {
                        [SerializeField] private float _closeTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = _closeTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections;
                    using UnityEngine;

                    public class TrapRoom : MonoBehaviour
                    {
                        [SerializeField] private Typewriter _narrator;
                        [SerializeField] private Fuse _fuse;
                        [SerializeField] private Gate _gate;
                        [SerializeField] private float _stampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (_narrator == null || _fuse == null || _gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its narrator, fuse and gate in the Inspector.");
                                yield break;
                            }

                            _narrator.Typed += Show;
                            Debug.Log("Ayla steps into the trap room.");
                            yield return _narrator.Type("Click.");
                            _fuse.Light();
                            _gate.Close();
                            yield return new WaitForSeconds(_stampAfter);
                            if (_fuse.IsBurning)
                            {
                                Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                                _fuse.StampOut();
                            }

                            yield return new WaitUntil(() => _gate.IsShut);
                            if (_fuse.HasExploded)
                            {
                                yield return _narrator.Type("Smoke.");
                                Debug.Log("The trap room fills with smoke.");
                            }
                            else
                            {
                                yield return _narrator.Type("Safe.");
                                Debug.Log("Ayla is shut in, but the powder never caught.");
                            }
                        }

                        void OnDestroy()
                        {
                            if (_narrator != null)
                            {
                                _narrator.Typed -= Show;
                            }
                        }

                        private void Show(string shown)
                        {
                            Debug.Log($"> {shown}");
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets holds Typewriter, Fuse, Gate and TrapRoom beside your earlier scripts, each with its meta file, and the Console window has no red errors.
                    """,
                Troubleshooting = """
                    - `The type or namespace name 'Action<>' could not be found`: Typewriter is missing `using System;` at the top.
                    - `The type or namespace name 'IEnumerator' could not be found`: a script with a coroutine is missing `using System.Collections;`.
                    - You made them in Practice: close it, open Emberfall, and make them there. Practice's Typewriter, from lesson 5.8.6, stays where it is.
                    """,
            },
            new PcTask
            {
                Id = "5.8.7.pc2",
                Title = "A scene for the trap",
                Steps = """
                    1. In the Project window, open Assets, then Scenes. Right-click an empty part of it, choose Create > Scene, and name it Trap Room, as in lesson 5.6.4. Double-click it to open it, saving the open scene if Unity asks.
                    2. Choose GameObject > Create Empty four times, naming the game objects Narrator, Fuse, Gate and Trap Room. Add the script of the same name to each: Typewriter to Narrator, and Fuse, Gate and TrapRoom to the others.
                    3. Click Trap Room. Drag Narrator from the Hierarchy onto its Narrator box, Fuse onto Fuse and Gate onto Gate.
                    4. Save the scene with Ctrl+S.
                    """,
                Expected = """
                    Assets/Scenes holds Trap Room beside Emberfall's other scenes. With it open, the Hierarchy's top line says Trap Room, and it lists Narrator, Fuse, Gate and Trap Room, with anything Unity's template put in a new scene. Trap Room's Inspector shows Narrator, Fuse and Gate filled in, and Stamp After 0.8.
                    """,
                Troubleshooting = """
                    - A box won't take the game object you drag: it wants that script, so check the game object has it. Gate's box takes only a game object with the Gate script.
                    - The scene is called New Scene: you pressed Enter before typing. Right-click it, choose Rename, and type Trap Room.
                    - The game objects ended up in the Cellar scene: Trap Room wasn't open. Delete them from the Cellar, save it, open Trap Room and make them again.
                    """,
            },
            new PcTask
            {
                Id = "5.8.7.pc3",
                Title = "Spring the trap",
                Steps = """
                    1. With the Trap Room scene open, make sure Clear on Play is on and Collapse is off in the Console window, and press Play. The trap room doesn't need Boot's game session, so it plays on its own; it isn't on the scene list yet.
                    2. Wait until the last line appears, read the Console window, and stop.
                    3. Click Trap Room and set Stamp After to 3.5. Play again, read the Console window, and stop. Then set it back to 0.8, and save the scene.
                    """,
                Expected = """
                    The first play logs the sample run's seventeen lines, from `Ayla steps into the trap room.` to `Ayla is shut in, but the powder never caught.`, with times close to 0.6, 1.4 and 3.0: on a real PC, each can be a hundredth or so later. With Stamp After 3.5, the fuse hisses at about 0.6, 1.6 and 2.6, the gate slams at about 3.0, the fuse goes BOOM at about 3.6, there's no stamp, and the narrator types `Smoke.` before `The trap room fills with smoke.`
                    """,
                Troubleshooting = """
                    - A red error, `Trap Room is missing a link`: a box on Trap Room is empty. Link it in Edit mode, and save the scene.
                    - No `>` lines: the narration isn't heard. Check TrapRoom's Start subscribes Show before it types, and that Narrator has the Typewriter script.
                    - Nothing comes after the stamp line: the gate never shuts, so the trap room waits for ever. Check TrapRoom calls `_gate.Close();` after lighting the fuse.
                    """,
            },
            new PcTask
            {
                Id = "5.8.7.pc4",
                Title = "Commit and push",
                Steps = """
                    1. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    2. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add the trap room, run by timed events"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    The first git status lists as untracked Typewriter.cs, Fuse.cs, Gate.cs and TrapRoom.cs, and the Trap Room scene, each with its .meta file. The second lists them all under Changes to be committed. git push ends with `main -> main`, and git log --oneline shows the new commit at the top.
                    """,
                Troubleshooting = """
                    - A .cs or .unity file is listed without its .meta file: Unity hasn't finished saving. Switch to Unity, choose File > Save Project, and add again.
                    - Nothing is listed: you made the scripts in Practice, or didn't save the Trap Room scene. Check, save, and run git status again.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "5.8.7.d1",
                Prompt = """
                    The fuse catches while the narrator is still typing: this logs `0.0s: the fuse hisses. 3 left.` straight after `> C`. Fix it so the trap room waits for the line, and it logs:

                    ```text
                    Ayla steps into the trap room.
                    > C
                    > Cl
                    > Cli
                    > Clic
                    > Click
                    > Click.
                    0.6s: the fuse hisses. 3 left.
                    0.6s: the gate begins to fall.
                    1.4s: Ayla stamps out the fuse.
                    3.0s: the gate slams shut.
                    Ayla is shut in, but the powder never caught.
                    ```
                    """,
                BrokenCode = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter narrator = new GameObject("Narrator").AddComponent<Typewriter>();
                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Narrator = narrator;
                    room.Fuse = fuse;
                    room.Gate = gate;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.1f;

                        public event Action<string>? Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        public float CloseTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = CloseTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Typewriter? Narrator;
                        public Fuse? Fuse;
                        public Gate? Gate;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Narrator == null || Fuse == null || Gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its narrator, fuse and gate in the Inspector.");
                                yield break;
                            }

                            Narrator.Typed += Show;
                            Debug.Log("Ayla steps into the trap room.");
                            Narrator.Type("Click.");
                            Fuse.Light();
                            Gate.Close();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                            yield return new WaitUntil(() => Gate.IsShut);
                            Debug.Log("Ayla is shut in, but the powder never caught.");
                        }

                        void OnDestroy()
                        {
                            if (Narrator != null)
                            {
                                Narrator.Typed -= Show;
                            }
                        }

                        private void Show(string shown)
                        {
                            Debug.Log($"> {shown}");
                        }
                    }
                    """,
                ExpectedOutput = "Ayla steps into the trap room.\n> C\n> Cl\n> Cli\n> Clic\n> Click\n> Click.\n0.6s: the fuse hisses. 3 left.\n0.6s: the gate begins to fall.\n1.4s: Ayla stamps out the fuse.\n3.0s: the gate slams shut.\nAyla is shut in, but the powder never caught.",
                Hint = "Type starts the narration and gives back its Coroutine at once. What makes the trap room wait for that Coroutine to finish?",
                Solution = """
                    // Emberfall: the trap room
                    using System.Collections;
                    using Sharpen.Engine;

                    Typewriter narrator = new GameObject("Narrator").AddComponent<Typewriter>();
                    Fuse fuse = new GameObject("Fuse").AddComponent<Fuse>();
                    Gate gate = new GameObject("Gate").AddComponent<Gate>();
                    TrapRoom room = new GameObject("Trap Room").AddComponent<TrapRoom>();
                    room.Narrator = narrator;
                    room.Fuse = fuse;
                    room.Gate = gate;
                    Application.Run();

                    public class Typewriter : MonoBehaviour
                    {
                        public float SecondsPerLetter = 0.1f;

                        public event Action<string>? Typed;

                        public Coroutine Type(string line)
                        {
                            return StartCoroutine(Reveal(line));
                        }

                        private IEnumerator Reveal(string line)
                        {
                            for (int count = 1; count <= line.Length; count++)
                            {
                                Typed?.Invoke(line.Substring(0, count));
                                yield return new WaitForSeconds(SecondsPerLetter);
                            }
                        }
                    }

                    public class Fuse : MonoBehaviour
                    {
                        public int Seconds = 3;

                        private Coroutine? _burning;

                        public void Light()
                        {
                            _burning = StartCoroutine(Burn());
                        }

                        public void StampOut()
                        {
                            if (_burning != null)
                            {
                                StopCoroutine(_burning);
                                _burning = null;
                            }
                        }

                        private IEnumerator Burn()
                        {
                            for (int left = Seconds; left > 0; left--)
                            {
                                Debug.Log($"{Time.time:F1}s: the fuse hisses. {left} left.");
                                yield return new WaitForSeconds(1f);
                            }

                            Debug.Log($"{Time.time:F1}s: BOOM!");
                            _burning = null;
                        }
                    }

                    public class Gate : MonoBehaviour
                    {
                        public float CloseTime = 2.4f;

                        private float _timeLeft;
                        private bool _closing;

                        public bool IsShut { get; private set; }

                        public void Close()
                        {
                            _timeLeft = CloseTime;
                            _closing = true;
                            Debug.Log($"{Time.time:F1}s: the gate begins to fall.");
                        }

                        void Update()
                        {
                            if (!_closing)
                            {
                                return;
                            }

                            _timeLeft -= Time.deltaTime;
                            if (_timeLeft <= 0f)
                            {
                                _closing = false;
                                IsShut = true;
                                Debug.Log($"{Time.time:F1}s: the gate slams shut.");
                                enabled = false;
                            }
                        }
                    }

                    public class TrapRoom : MonoBehaviour
                    {
                        public Typewriter? Narrator;
                        public Fuse? Fuse;
                        public Gate? Gate;
                        public float StampAfter = 0.8f;

                        IEnumerator Start()
                        {
                            if (Narrator == null || Fuse == null || Gate == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link its narrator, fuse and gate in the Inspector.");
                                yield break;
                            }

                            Narrator.Typed += Show;
                            Debug.Log("Ayla steps into the trap room.");
                            yield return Narrator.Type("Click.");
                            Fuse.Light();
                            Gate.Close();
                            yield return new WaitForSeconds(StampAfter);
                            Debug.Log($"{Time.time:F1}s: Ayla stamps out the fuse.");
                            Fuse.StampOut();
                            yield return new WaitUntil(() => Gate.IsShut);
                            Debug.Log("Ayla is shut in, but the powder never caught.");
                        }

                        void OnDestroy()
                        {
                            if (Narrator != null)
                            {
                                Narrator.Typed -= Show;
                            }
                        }

                        private void Show(string shown)
                        {
                            Debug.Log($"> {shown}");
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does the trap room wait with `WaitUntil(() => Gate.IsShut)` rather than `WaitForSeconds(2.4f)`?",
                null,
                ["It waits on the gate itself, so it still works if the gate's CloseTime changes", "WaitForSeconds can't wait that long", "WaitUntil is faster", "Because the gate uses a timer, not a coroutine"],
                0,
                "Waiting on a thing rather than a time keeps the story together when one part's timing changes."),
            new QuizQuestion(
                "What does `yield return Narrator.Type(\"Click.\");` do in the trap room?",
                null,
                ["Starts the narration and waits until the line is fully typed", "Types the line all at once", "Starts the narration and carries straight on", "Waits one frame, then types"],
                0,
                "Type gives back the Coroutine of the reveal, and yielding a Coroutine waits until it's over."),
            new QuizQuestion(
                "Ayla stamps out the fuse with Fuse.StampOut(). How does the fuse know which coroutine to stop?",
                null,
                ["It kept the Coroutine that StartCoroutine gave back when it was lit", "It calls StopCoroutine(Burn())", "It switches itself off with enabled = false", "It stops every coroutine in the game"],
                0,
                "The ticket stands for that one running Burn. Burn() would only make a new enumerator, and enabled = false doesn't stop coroutines."),
            new QuizQuestion(
                "Why does the gate switch itself off once it has slammed?",
                null,
                ["Otherwise its Update would run every frame for ever, and on your phone the game would never end", "Unity requires it after a timer", "To stop the fuse", "So IsShut can be read"],
                0,
                "A script with an Update always has something left to do. Switching it off when its job is done lets the game end."),
            new QuizQuestion(
                "Which script in the trap room knows the whole story?",
                null,
                ["TrapRoom, the conductor: the fuse, gate and narrator each do one job when asked", "Every script knows a part of it", "The Typewriter, since it says the lines", "The Gate, since it decides when the story ends"],
                0,
                "One script calls the parts in order and waits between them. A new trap is a new conductor using the same parts."),
        ],
        RecapCards =
        [
            new RecapCard("5.8.7.c1", "How do you plan a program run by timed events?", "Write its timeline first, with each time worked out by hand, then build a step at a time and check each run against it."),
            new RecapCard("5.8.7.c2", "What does a conductor script do?", "It tells the story: it calls each part's public methods in order and waits between them, while each part does one job."),
            new RecapCard("5.8.7.c3", "Why wait on a thing, such as Gate.IsShut or a line's Coroutine, rather than for a number of seconds?", "The story then holds together when a part's timing changes, such as a slower gate or a longer line."),
        ],
    };
}
