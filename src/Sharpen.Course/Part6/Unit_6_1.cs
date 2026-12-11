namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 6.1, Turn-based play: Emberfall's fights in turns inside Unity's frames, for someone who has finished Parts 1
/// to 5. A turn-based game in an engine that runs frames, where Unity's frames are the game loop unit 1.5 promised and a
/// turn is a method called when the player chooses, never something Update does by itself; a turn loop in plain C#
/// (fighters in order, whose turn it is, Next, and the round), tested with NUnit in Edit mode; humble screens whose
/// buttons pass clicks to the rules, whose one Show redraws everything after every turn, and whose buttons are made not
/// interactable while it isn't the player's turn, the wolf answering a second later through Invoke; the enemy's turn
/// worked out at once by the rules and told a step at a time by a coroutine, with the bites from a fixed list of rolls
/// because randomness is unit 6.2, and the player's buttons kept greyed out because Show only runs once the story's told;
/// a pause menu that remembers the time scale, sets it to 0 and puts it back, with what stops (Time.time, Time.deltaTime,
/// WaitForSeconds, FixedUpdate) and what doesn't (Update, buttons, yield return null, WaitForSecondsRealtime and
/// Time.unscaledTime); and unscaled time for menus that move while paused, such as a resume countdown. It ends with
/// Emberfall's duel: a tested turn loop and rules, Attack and Defend, the wolf's turn told, and a pause menu with a
/// countdown, built in Emberfall's Unity project and committed to Git.
///
/// In a check nothing can be clicked, so programs press their own buttons from a Playtest script that clicks as a player
/// would: only if the button is interactable, logging the click otherwise, since onClick.Invoke() doesn't check. Its
/// waits are chosen so no click falls in the same frame as the game's own timers; from lesson 6.1.5 it waits in real
/// time, so it can click Resume while game time is stopped. Canvases print at the end of every frame they changed, so
/// a log line written in a frame comes before that frame's print. Sharpen counts real time a thirtieth of a second a
/// frame, like game time, so real-time waits end on known frames; times are printed to one decimal place, and sums of
/// float delta times are only printed where no rounding could change them. No checked output depends on the order two
/// coroutines resume in within one frame. Rules live in namespace Emberfall.Rules, written in C# 9 without nullable
/// annotations or collection expressions, so the same code works in Unity and on the phone, and rules-only programs
/// print with Console.WriteLine. Lessons practise at the PC in Practice, which gets TurnLoop, Duel, DuelScreen,
/// PauseMenu and a Duel scene, growing lesson by lesson; the project does the real work in Emberfall. Unity code in PC
/// tasks keeps to C# 9, without nullable annotations, collection expressions or records, uses private serialized fields
/// where the phone's set-up lines set public ones, and never relies on Application.Quit, which the Editor ignores.
/// </summary>
internal static class Unit_6_1
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        TurnsInAGameThatRunsInFrames(),
        ATurnLoopInPlainCSharp(),
        TurnsDrivenByButtons(),
        TheEnemysTurnOneStepAtATime(),
        PausingAndTimeScale(),
        MenusThatWorkWhilePaused(),
        ProjectTheDuelTurnByTurn(),
    ];

    private static LessonContent TurnsInAGameThatRunsInFrames() => new()
    {
        LessonId = "6.1.1",
        Concept = """
            A **turn-based** game is played in turns, each side acting in its own turn, so the game waits for the player instead of running on in real time. A **turn** is one side's chance to act, such as the hero's attack or the wolf's bite.

            **Why you'd want it.** Emberfall's fights are turn-based. You read what the wolf is doing, think, and choose: Attack, Defend, a potion. Then the wolf answers. However long you take over your choice, nothing bites you while you think.

            Think of a board game on a kitchen table. The clock on the wall ticks all evening, the kettle boils, people come and go, but the pieces only move when somebody takes their turn.

            **The game loop.** Unit 1.5 promised a **game loop**: the loop that runs a game frame after frame until the player quits. In Unity, Unity runs it, and you never write it: each frame, it calls every script's Update and draws the screen (lesson 5.4.3). That's the clock on the wall. It doesn't stop for a turn-based game: the frames keep coming, perhaps sixty a second. A turn-based game waits inside it.

            **The smallest program:**

            ```
            using System.Collections;
            using Sharpen.Engine;

            Standoff standoff = new GameObject("Standoff").AddComponent<Standoff>();
            new GameObject("Playtest").AddComponent<Playtest>().Fight = standoff;
            Application.Run();

            public class Standoff : MonoBehaviour
            {
                private int _wolfHealth = 20;

                void Start()
                {
                    Debug.Log($"{Time.time:F1}s: a grey wolf blocks the path. Ayla waits for your choice.");
                }

                public void Attack()
                {
                    _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                    Debug.Log($"{Time.time:F1}s: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                }
            }

            public class Playtest : MonoBehaviour
            {
                public Standoff? Fight;

                IEnumerator Start()
                {
                    if (Fight == null)
                    {
                        Debug.LogError($"{name} has no fight to play. Link one.");
                        yield break;
                    }

                    for (int choice = 1; choice <= 3; choice++)
                    {
                        yield return new WaitForSeconds(1f);
                        Fight.Attack();
                    }
                }
            }
            ```

            ```text
            0.0s: a grey wolf blocks the path. Ayla waits for your choice.
            1.0s: Ayla strikes for 8. The wolf has 12 health.
            2.0s: Ayla strikes for 8. The wolf has 4 health.
            3.0s: Ayla strikes for 8. The wolf has 0 health.
            ```

            **Piece by piece:**

            - Standoff has no Update. Between turns there's nothing for it to do, so it does nothing: frames 2 to 30 go by without it.
            - `public void Attack()` is one whole turn: the sum, and the line that tells it. It runs from top to bottom, in one frame, whenever it's called.
            - `Mathf.Max(_wolfHealth - 8, 0)` keeps the wolf's health from going below 0.
            - Playtest stands in for the player, as lesson 5.9.3's did. In a check, nobody can choose, so it waits a second, as if thinking, then calls Attack. Three choices, three turns, and nothing at all in between.

            **Waiting for a key.** A real player chooses with a key or a button. Keys are read in Update (lesson 5.9.8), so Update runs every frame, asks whether A was pressed, and nearly always does nothing:

            ```
            void Update()
            {
                Keyboard? keyboard = Keyboard.current;
                if (keyboard != null && keyboard.aKey.wasPressedThisFrame)
                {
                    Attack();
                }
            }
            ```

            Update only watches. The turn is still Attack's. Buttons, which need no Update at all, come in lesson 6.1.3.

            **The rules:**

            1. A turn is a method, such as Attack, that does the whole turn when it's called.
            2. Call it when the player chooses: from a key seen in Update, or from a button's onClick.
            3. Update may watch for keys, but it never takes a turn by itself.
            4. Never wait inside a method with a loop. Return, and let the next frame come.

            **Common mistakes:**

            - Taking the turn in Update itself. Update runs every frame, so the whole fight is over in a tenth of a second, before the player has read a word.
            - A loop that waits for the choice, such as `while (!chosen) { }` in Update or Start. The frame can't end until the loop does, and the loop can't end until a key is read, which only happens between frames: an **infinite loop**. The game freezes, and in Unity the Editor stops answering.
            - Multiplying a turn's damage by Time.deltaTime (lesson 5.4.4). A turn happens once, whenever it happens, so it needs no delta time: a bite does 5, not 5 a second.
            """,
        UnderTheHood = """
            **What a frame is busy with.** Each frame, Unity reads the keyboard and mouse, calls every script's Update, carries on its coroutines, calls LateUpdate and draws the screen (lesson 5.4.7 has the order). A script with no Update is skipped, so a fight waiting for the player costs almost nothing.

            **Why a waiting loop freezes.** Unity runs your scripts one after another, on one thread, and a frame only ends when every script's method has returned. Keys are read at the start of the next frame. So a loop inside Update that waits for a key is waiting for something that can only happen once it gives up. It never does.

            **Turns in an engine built for motion.** Unity was made for games in which things move every frame. A turn-based game uses the same engine, but its rules only move when the player acts. The frames still earn their keep: they draw the screen, play sounds and run small animations between turns. Lesson 6.1.4 uses them to tell the wolf's turn a step at a time.

            **On your phone.** A check has nobody to press keys, so a Playtest script chooses for the player, and the frames run as fast as they can, each standing for a thirtieth of a second. A game with no Update, no coroutine and no Invoke left ends by itself, which is how the smallest program ends after its third turn. In Unity, you stop the game with the Play button.
            """,
        Words =
        [
            new GlossaryWord("game loop", "The loop that runs a game frame after frame until the player quits. In Unity, Unity runs it: every script's Update, then the screen is drawn."),
        ],
        Examples =
        [
            new WorkedExample(
                "The wolf waits for Ayla",
                """
                using System.Collections;
                using Sharpen.Engine;

                Standoff standoff = new GameObject("Standoff").AddComponent<Standoff>();
                new GameObject("Playtest").AddComponent<Playtest>().Fight = standoff;
                Application.Run();

                public class Standoff : MonoBehaviour
                {
                    private int _wolfHealth = 20;

                    void Start()
                    {
                        Debug.Log($"{Time.time:F1}s: a grey wolf blocks the path. Ayla waits for your choice.");
                    }

                    public void Attack()
                    {
                        _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                        Debug.Log($"{Time.time:F1}s: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Standoff? Fight;

                    IEnumerator Start()
                    {
                        if (Fight == null)
                        {
                            Debug.LogError($"{name} has no fight to play. Link one.");
                            yield break;
                        }

                        for (int choice = 1; choice <= 3; choice++)
                        {
                            yield return new WaitForSeconds(1f);
                            Fight.Attack();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: a grey wolf blocks the path. Ayla waits for your choice.
                1.0s: Ayla strikes for 8. The wolf has 12 health.
                2.0s: Ayla strikes for 8. The wolf has 4 health.
                3.0s: Ayla strikes for 8. The wolf has 0 health.
                ```

                On frame 1, Standoff's Start sets the scene, and the playtest starts thinking. For the next 29 frames, Unity's game loop runs and nothing in the fight moves. On frame 31, a second in, the playtest chooses, and Attack takes a whole turn in that one frame. Then the waiting starts again.

                After the third turn the playtest is done, and with no Update anywhere, nothing is left to run, so the game ends.

                **Try this:** make the playtest wait `0.5f` instead. The turns come twice as fast, but each is the same turn: the fight follows the player, not the clock.
                """),
            new WorkedExample(
                "A fight in Update",
                """
                using Sharpen.Engine;

                new GameObject("Brawl").AddComponent<Brawl>();
                Application.Run();

                public class Brawl : MonoBehaviour
                {
                    private int _wolfHealth = 20;

                    void Update()
                    {
                        _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                        Debug.Log($"Frame {Time.frameCount}: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                        if (_wolfHealth == 0)
                        {
                            enabled = false;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Frame 1: Ayla strikes for 8. The wolf has 12 health.
                Frame 2: Ayla strikes for 8. The wolf has 4 health.
                Frame 3: Ayla strikes for 8. The wolf has 0 health.
                ```

                This is the mistake to avoid. Update runs every frame, so Ayla strikes every frame, whether anyone chose to or not. Three frames are a tenth of a second: the fight is over before its first line could be read. `enabled = false` switches the script off once the wolf is down, so Update stops and the game ends.

                **Try this:** give the wolf 200 health. It still falls in a moment: 25 frames, under a second.
                """),
            new WorkedExample(
                "Waiting for a key",
                """
                using Sharpen.Engine;
                using Sharpen.Engine.InputSystem;

                new GameObject("Standoff").AddComponent<Standoff>();
                Application.Run();

                public class Standoff : MonoBehaviour
                {
                    private int _wolfHealth = 20;

                    void Start()
                    {
                        Debug.Log("A grey wolf blocks the path. Press A to strike.");
                    }

                    void Update()
                    {
                        Keyboard? keyboard = Keyboard.current;
                        if (keyboard != null && keyboard.aKey.wasPressedThisFrame)
                        {
                            Attack();
                        }
                        else if (Time.time >= 20f)
                        {
                            Debug.Log("The wolf loses interest and slinks away.");
                            Application.Quit();
                        }
                    }

                    private void Attack()
                    {
                        _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                        Debug.Log($"Frame {Time.frameCount}: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                        if (_wolfHealth == 0)
                        {
                            Debug.Log("The wolf limps away into the trees.");
                            Application.Quit();
                        }
                    }
                }
                """,
                """
                Run with no keys, as a check runs it, it prints:

                ```text
                A grey wolf blocks the path. Press A to strike.
                The wolf loses interest and slinks away.
                ```

                Update runs every frame and asks one question: was A pressed this frame? For 600 frames the answer is no, and nothing happens. The `Time.time >= 20f` branch ends the game after 20 seconds of nobody choosing, so a run with no keys still ends, as lesson 5.9.8's did.

                Press A three times, and each press is one turn: three strike lines, each on the frame its key arrived, then `The wolf limps away into the trees.` and the game quits.

                **Try this:** in this lesson's task at your PC, press A quickly, then slowly. The turns come when you choose, never by themselves.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Collections;
                using Sharpen.Engine;

                Standoff standoff = new GameObject("Standoff").AddComponent<Standoff>();
                new GameObject("Playtest").AddComponent<Playtest>().Fight = standoff;
                Application.Run();

                public class Standoff : MonoBehaviour
                {
                    private int _wolfHealth = 20;

                    public void Attack()
                    {
                        _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                        Debug.Log($"{Time.time:F1}s: the wolf has {_wolfHealth} health.");
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Standoff? Fight;

                    IEnumerator Start()
                    {
                        for (int choice = 1; choice <= 2; choice++)
                        {
                            yield return new WaitForSeconds(0.5f);
                            if (Fight != null)
                            {
                                Fight.Attack();
                            }
                        }
                    }
                }
                """,
                "What does it print?",
                ["0.5s: the wolf has 12 health, then 1.0s: the wolf has 4 health", "0.0s: the wolf has 12 health, then 0.5s: the wolf has 4 health", "0.5s: the wolf has 12 health, then 0.5s: the wolf has 4 health", "Lines every frame until the wolf has 0 health"],
                0,
                "Each turn waits half a second for the choice, then happens all at once. Two choices, two turns, half a second apart."),
            new PredictQuestion(
                """
                using Sharpen.Engine;

                new GameObject("Brawl").AddComponent<Brawl>();
                Application.Run();

                public class Brawl : MonoBehaviour
                {
                    private int _wolfHealth = 20;

                    void Update()
                    {
                        _wolfHealth = Mathf.Max(_wolfHealth - 5, 0);
                        if (_wolfHealth == 0)
                        {
                            Debug.Log($"Frame {Time.frameCount}: the wolf falls.");
                            enabled = false;
                        }
                    }
                }
                """,
                "On which frame does the wolf fall?",
                ["Frame 4", "Frame 5", "Frame 1", "It never falls: Update waits for the player"],
                0,
                "Update takes a turn every frame by itself: 15, 10, 5, then 0 on frame 4. Nobody chose any of them."),
            new PredictQuestion(
                """
                void Update()
                {
                    Keyboard? keyboard = Keyboard.current;
                    while (keyboard != null && !keyboard.aKey.wasPressedThisFrame)
                    {
                    }

                    Attack();
                }
                """,
                "In Unity, what happens on the first frame?",
                ["The game freezes: the loop waits for a key that can only be read once the frame ends", "It waits politely until A is pressed, then attacks", "It attacks once, then waits", "Unity skips the loop and attacks every frame"],
                0,
                "Keys are read between frames, and this frame never ends while the loop runs. Watch for keys in Update with an if, and return."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.1.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Two seconds to think",
                Prompt = """
                    This is the smallest program from the lesson. Make the playtest take 2 seconds over each choice instead of 1, so it prints:

                    ```text
                    0.0s: a grey wolf blocks the path. Ayla waits for your choice.
                    2.0s: Ayla strikes for 8. The wolf has 12 health.
                    4.0s: Ayla strikes for 8. The wolf has 4 health.
                    6.0s: Ayla strikes for 8. The wolf has 0 health.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Standoff standoff = new GameObject("Standoff").AddComponent<Standoff>();
                    new GameObject("Playtest").AddComponent<Playtest>().Fight = standoff;
                    Application.Run();

                    public class Standoff : MonoBehaviour
                    {
                        private int _wolfHealth = 20;

                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: a grey wolf blocks the path. Ayla waits for your choice.");
                        }

                        public void Attack()
                        {
                            _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                            Debug.Log($"{Time.time:F1}s: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Standoff? Fight;

                        IEnumerator Start()
                        {
                            if (Fight == null)
                            {
                                Debug.LogError($"{name} has no fight to play. Link one.");
                                yield break;
                            }

                            for (int choice = 1; choice <= 3; choice++)
                            {
                                yield return new WaitForSeconds(1f);
                                Fight.Attack();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: a grey wolf blocks the path. Ayla waits for your choice.\n2.0s: Ayla strikes for 8. The wolf has 12 health.\n4.0s: Ayla strikes for 8. The wolf has 4 health.\n6.0s: Ayla strikes for 8. The wolf has 0 health.",
                MustContain = ["new WaitForSeconds(2f)"],
                MustNotContain = ["2.0s", "4.0s", "6.0s", "void Update"],
                Hint = "Only the playtest's wait changes. The fight itself doesn't know or care how long the player takes.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Standoff standoff = new GameObject("Standoff").AddComponent<Standoff>();
                    new GameObject("Playtest").AddComponent<Playtest>().Fight = standoff;
                    Application.Run();

                    public class Standoff : MonoBehaviour
                    {
                        private int _wolfHealth = 20;

                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: a grey wolf blocks the path. Ayla waits for your choice.");
                        }

                        public void Attack()
                        {
                            _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                            Debug.Log($"{Time.time:F1}s: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Standoff? Fight;

                        IEnumerator Start()
                        {
                            if (Fight == null)
                            {
                                Debug.LogError($"{name} has no fight to play. Link one.");
                                yield break;
                            }

                            for (int choice = 1; choice <= 3; choice++)
                            {
                                yield return new WaitForSeconds(2f);
                                Fight.Attack();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.1.e2",
                Tier = ExerciseTier.Core,
                Title = "The rat on the stairs",
                Prompt = """
                    Write a program with a game object called `Cellar Stairs` holding a script `CellarStairs`, with a private int `_ratHealth` of 9. Its Start logs that a rat sits on the stairs. A public method `Kick()` is one turn: it takes 3 off the rat's health, never below 0, and logs it. It has no Update.

                    A second game object, `Playtest`, holds a script `Playtest` with a public field `Stairs` for a CellarStairs, which the set-up lines link. Its `IEnumerator Start()` logs an error and stops with yield break if no stairs are linked; otherwise it kicks three times, waiting a second before each. Log the time from `Time.time`, to one decimal place:

                    ```text
                    0.0s: a cellar rat sits on the stairs.
                    1.0s: Ayla kicks the rat. It has 6 health.
                    2.0s: Ayla kicks the rat. It has 3 health.
                    3.0s: Ayla kicks the rat. It has 0 health.
                    ```
                    """,
                ExpectedOutput = "0.0s: a cellar rat sits on the stairs.\n1.0s: Ayla kicks the rat. It has 6 health.\n2.0s: Ayla kicks the rat. It has 3 health.\n3.0s: Ayla kicks the rat. It has 0 health.",
                MustContain = ["public void Kick()", "IEnumerator Start()", "new WaitForSeconds(1f)", "{Time.time:F1}"],
                MustNotContain = ["void Update", "1.0s", "6 health"],
                Hint = "Copy the shape of the smallest program: the turn is a public method, and the playtest's loop waits, then calls it.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    CellarStairs stairs = new GameObject("Cellar Stairs").AddComponent<CellarStairs>();
                    new GameObject("Playtest").AddComponent<Playtest>().Stairs = stairs;
                    Application.Run();

                    public class CellarStairs : MonoBehaviour
                    {
                        private int _ratHealth = 9;

                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: a cellar rat sits on the stairs.");
                        }

                        public void Kick()
                        {
                            _ratHealth = Mathf.Max(_ratHealth - 3, 0);
                            Debug.Log($"{Time.time:F1}s: Ayla kicks the rat. It has {_ratHealth} health.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public CellarStairs? Stairs;

                        IEnumerator Start()
                        {
                            if (Stairs == null)
                            {
                                Debug.LogError($"{name} has no stairs to play. Link them.");
                                yield break;
                            }

                            for (int choice = 1; choice <= 3; choice++)
                            {
                                yield return new WaitForSeconds(1f);
                                Stairs.Kick();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Counting turns",
                Prompt = """
                    Write a program with a game object called `Training Dummy` holding a script `TrainingDummy`. It has a private int `_turn`, and a public method `Strike()` that adds 1 to it and logs the turn's number and the time. There's no Start and no Update.

                    A `Playtest` script, on a game object of its own, has a public field `Dummy` for a TrainingDummy, which the set-up lines link. Its `IEnumerator Start()` stops with an error if no dummy is linked; otherwise it strikes four times, waiting half a second before each:

                    ```text
                    Turn 1, 0.5s: Ayla strikes the dummy.
                    Turn 2, 1.0s: Ayla strikes the dummy.
                    Turn 3, 1.5s: Ayla strikes the dummy.
                    Turn 4, 2.0s: Ayla strikes the dummy.
                    ```
                    """,
                ExpectedOutput = "Turn 1, 0.5s: Ayla strikes the dummy.\nTurn 2, 1.0s: Ayla strikes the dummy.\nTurn 3, 1.5s: Ayla strikes the dummy.\nTurn 4, 2.0s: Ayla strikes the dummy.",
                MustContain = ["public void Strike()", "_turn++", "new WaitForSeconds(0.5f)"],
                MustNotContain = ["void Update", "Turn 1", "0.5s"],
                Hint = "The turn counter belongs to the dummy's script, which counts each call to Strike. The playtest only decides when to call it.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    TrainingDummy dummy = new GameObject("Training Dummy").AddComponent<TrainingDummy>();
                    new GameObject("Playtest").AddComponent<Playtest>().Dummy = dummy;
                    Application.Run();

                    public class TrainingDummy : MonoBehaviour
                    {
                        private int _turn;

                        public void Strike()
                        {
                            _turn++;
                            Debug.Log($"Turn {_turn}, {Time.time:F1}s: Ayla strikes the dummy.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public TrainingDummy? Dummy;

                        IEnumerator Start()
                        {
                            if (Dummy == null)
                            {
                                Debug.LogError($"{name} has no dummy to play. Link one.");
                                yield break;
                            }

                            for (int choice = 1; choice <= 4; choice++)
                            {
                                yield return new WaitForSeconds(0.5f);
                                Dummy.Strike();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Out of Update",
                Prompt = """
                    This brawl takes a turn every frame, so it's over in three frames. Make it turn-based: take Update out, put the strike in a public method `Attack()` that logs the time to one decimal place, and add a `Playtest` script, on a game object of its own, that calls Attack three times, waiting a second before each:

                    ```text
                    1.0s: Ayla strikes for 8. The wolf has 12 health.
                    2.0s: Ayla strikes for 8. The wolf has 4 health.
                    3.0s: Ayla strikes for 8. The wolf has 0 health.
                    ```
                    """,
                StarterCode = """
                    using Sharpen.Engine;

                    new GameObject("Brawl").AddComponent<Brawl>();
                    Application.Run();

                    public class Brawl : MonoBehaviour
                    {
                        private int _wolfHealth = 20;

                        void Update()
                        {
                            _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                            Debug.Log($"Frame {Time.frameCount}: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                            if (_wolfHealth == 0)
                            {
                                enabled = false;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "1.0s: Ayla strikes for 8. The wolf has 12 health.\n2.0s: Ayla strikes for 8. The wolf has 4 health.\n3.0s: Ayla strikes for 8. The wolf has 0 health.",
                MustContain = ["public void Attack()", "new WaitForSeconds(1f)", "{Time.time:F1}"],
                MustNotContain = ["void Update", "enabled = false", "1.0s"],
                Hint = "The playtest needs `using System.Collections;` for IEnumerator, a public field for the Brawl, and a line in the set-up that links them.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Brawl brawl = new GameObject("Brawl").AddComponent<Brawl>();
                    new GameObject("Playtest").AddComponent<Playtest>().Fight = brawl;
                    Application.Run();

                    public class Brawl : MonoBehaviour
                    {
                        private int _wolfHealth = 20;

                        public void Attack()
                        {
                            _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                            Debug.Log($"{Time.time:F1}s: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Brawl? Fight;

                        IEnumerator Start()
                        {
                            if (Fight == null)
                            {
                                Debug.LogError($"{name} has no fight to play. Link one.");
                                yield break;
                            }

                            for (int choice = 1; choice <= 3; choice++)
                            {
                                yield return new WaitForSeconds(1f);
                                Fight.Attack();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Whatever the player chooses",
                Prompt = """
                    Write a program with a game object called `Standoff` holding a script `Standoff`, with private ints `_wolfHealth` (20) and `_turn`. Its public method `Choose(string choice)` is one turn: it adds 1 to `_turn`, then uses a switch statement on the choice. `"attack"` takes 8 off the wolf, never below 0; `"defend"` raises Ayla's shield; anything else makes her hesitate. Each logs one line, starting with the turn's number.

                    A `Playtest` script, on a game object of its own, has a public field `Fight` for the Standoff and a public `string[] Choices`, both set by the set-up lines, with the choices attack, defend, wait and attack. Its `IEnumerator Start()` stops with an error if no fight is linked; otherwise it makes each choice with foreach, waiting a second before each:

                    ```text
                    Turn 1: Ayla strikes for 8. The wolf has 12 health.
                    Turn 2: Ayla raises her shield.
                    Turn 3: Ayla hesitates.
                    Turn 4: Ayla strikes for 8. The wolf has 4 health.
                    ```
                    """,
                ExpectedOutput = "Turn 1: Ayla strikes for 8. The wolf has 12 health.\nTurn 2: Ayla raises her shield.\nTurn 3: Ayla hesitates.\nTurn 4: Ayla strikes for 8. The wolf has 4 health.",
                MustContain = ["public void Choose(string choice)", "switch (choice)", "public string[] Choices", "foreach (", "new WaitForSeconds(1f)"],
                MustNotContain = ["void Update", "Turn 1", "Turn 4"],
                Hint = "Choose takes one turn, whatever the choice: count it first, then let the switch decide what happens. The playtest's foreach hands over the choices one at a time.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Standoff standoff = new GameObject("Standoff").AddComponent<Standoff>();
                    Playtest playtest = new GameObject("Playtest").AddComponent<Playtest>();
                    playtest.Fight = standoff;
                    playtest.Choices = ["attack", "defend", "wait", "attack"];
                    Application.Run();

                    public class Standoff : MonoBehaviour
                    {
                        private int _wolfHealth = 20;
                        private int _turn;

                        public void Choose(string choice)
                        {
                            _turn++;
                            switch (choice)
                            {
                                case "attack":
                                    _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                                    Debug.Log($"Turn {_turn}: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                                    break;
                                case "defend":
                                    Debug.Log($"Turn {_turn}: Ayla raises her shield.");
                                    break;
                                default:
                                    Debug.Log($"Turn {_turn}: Ayla hesitates.");
                                    break;
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Standoff? Fight;
                        public string[] Choices = [];

                        IEnumerator Start()
                        {
                            if (Fight == null)
                            {
                                Debug.LogError($"{name} has no fight to play. Link one.");
                                yield break;
                            }

                            foreach (string choice in Choices)
                            {
                                yield return new WaitForSeconds(1f);
                                Fight.Choose(choice);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the ambush",
                Prompt = """
                    Without looking back, write a program with a game object called `Ambush` holding a script `Ambush`. A goblin with 10 health leaps out in its Start. A public method `Shoot()` is one turn: Ayla's arrow does 5, never taking the goblin below 0. A `Playtest` script on its own game object, linked by the set-up lines, shoots twice, waiting a second and a half before each. Log the time from `Time.time`, to one decimal place:

                    ```text
                    0.0s: a goblin leaps from the bushes.
                    1.5s: Ayla looses an arrow for 5. The goblin has 5 health.
                    3.0s: Ayla looses an arrow for 5. The goblin has 0 health.
                    ```
                    """,
                ExpectedOutput = "0.0s: a goblin leaps from the bushes.\n1.5s: Ayla looses an arrow for 5. The goblin has 5 health.\n3.0s: Ayla looses an arrow for 5. The goblin has 0 health.",
                MustContain = ["public void Shoot()", "new WaitForSeconds(1.5f)", "{Time.time:F1}"],
                MustNotContain = ["void Update", "1.5s", "3.0s"],
                Hint = "Two scripts: one holds the goblin's health and the turn; the other waits and chooses. The set-up lines make both game objects and link them.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Ambush ambush = new GameObject("Ambush").AddComponent<Ambush>();
                    new GameObject("Playtest").AddComponent<Playtest>().Fight = ambush;
                    Application.Run();

                    public class Ambush : MonoBehaviour
                    {
                        private int _goblinHealth = 10;

                        void Start()
                        {
                            Debug.Log($"{Time.time:F1}s: a goblin leaps from the bushes.");
                        }

                        public void Shoot()
                        {
                            _goblinHealth = Mathf.Max(_goblinHealth - 5, 0);
                            Debug.Log($"{Time.time:F1}s: Ayla looses an arrow for 5. The goblin has {_goblinHealth} health.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Ambush? Fight;

                        IEnumerator Start()
                        {
                            if (Fight == null)
                            {
                                Debug.LogError($"{name} has no fight to play. Link one.");
                                yield break;
                            }

                            for (int choice = 1; choice <= 2; choice++)
                            {
                                yield return new WaitForSeconds(1.5f);
                                Fight.Shoot();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One key, one turn",
                Prompt = """
                    Write a program with a game object called `Standoff` holding a script `Standoff`, with a private int `_wolfHealth` of 20. Its Start logs that the wolf blocks the path. Its Update reads `Keyboard.current` and, if A was pressed this frame, calls a private method `Attack()`; otherwise, once `Time.time` reaches 20, it logs that the wolf slinks away and quits, so a run with no keys still ends. Attack takes 8 off, never below 0, and logs the frame from `Time.frameCount`; when the wolf reaches 0, it logs that the wolf limps away and calls `Application.Quit()`.

                    With the keys A, X, A and A, one a frame, it prints:

                    ```text
                    A grey wolf blocks the path. Press A to strike.
                    Frame 1: Ayla strikes for 8. The wolf has 12 health.
                    Frame 3: Ayla strikes for 8. The wolf has 4 health.
                    Frame 4: Ayla strikes for 8. The wolf has 0 health.
                    The wolf limps away into the trees.
                    ```

                    The X on frame 2 isn't a choice, so that frame takes no turn.
                    """,
                ExpectedOutput = "A grey wolf blocks the path. Press A to strike.\nFrame 1: Ayla strikes for 8. The wolf has 12 health.\nFrame 3: Ayla strikes for 8. The wolf has 4 health.\nFrame 4: Ayla strikes for 8. The wolf has 0 health.\nThe wolf limps away into the trees.",
                Input = ["a", "x", "a", "a"],
                MustContain = ["using Sharpen.Engine.InputSystem;", "aKey.wasPressedThisFrame", "Time.frameCount", "Application.Quit();", "private void Attack()"],
                MustNotContain = ["Frame 1", "Frame 3", "Input.GetKeyDown"],
                Hint = "Update watches: an if for the A key, an else if for the 20 seconds. The turn itself, and the check for 0, live in Attack.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    new GameObject("Standoff").AddComponent<Standoff>();
                    Application.Run();

                    public class Standoff : MonoBehaviour
                    {
                        private int _wolfHealth = 20;

                        void Start()
                        {
                            Debug.Log("A grey wolf blocks the path. Press A to strike.");
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard != null && keyboard.aKey.wasPressedThisFrame)
                            {
                                Attack();
                            }
                            else if (Time.time >= 20f)
                            {
                                Debug.Log("The wolf loses interest and slinks away.");
                                Application.Quit();
                            }
                        }

                        private void Attack()
                        {
                            _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                            Debug.Log($"Frame {Time.frameCount}: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                            if (_wolfHealth == 0)
                            {
                                Debug.Log("The wolf limps away into the trees.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The wolf answers",
                Prompt = """
                    Write a program with a game object called `Standoff` holding a script `Standoff`. Ayla and the wolf start with 20 health each, and a private int `_turn` counts Ayla's turns. Start logs that A strikes and D defends.

                    Update reads the keyboard: A calls a private method `TakeTurn(bool defend)` with false, D calls it with true, and otherwise, once `Time.time` reaches 20, the wolf slinks away and the game quits. TakeTurn counts the turn, then:

                    1. If Ayla defends, it logs that she raises her shield. Otherwise she strikes for 8, never taking the wolf below 0; if that brings the wolf to 0, it logs that the wolf falls, quits, and returns.
                    2. Then the wolf answers in the same turn: its bite does 1 if Ayla defended and 5 if not, never taking her below 0. If she reaches 0, it logs that she falls, and quits.

                    With the keys A, D, A and A, it prints:

                    ```text
                    A grey wolf blocks the path. A to strike, D to defend.
                    Turn 1: Ayla strikes for 8. The wolf has 12 health.
                    The wolf bites for 5. Ayla has 15 health.
                    Turn 2: Ayla raises her shield.
                    The wolf bites for 1. Ayla has 14 health.
                    Turn 3: Ayla strikes for 8. The wolf has 4 health.
                    The wolf bites for 5. Ayla has 9 health.
                    Turn 4: Ayla strikes for 8. The wolf has 0 health.
                    The wolf falls.
                    ```
                    """,
                ExpectedOutput = "A grey wolf blocks the path. A to strike, D to defend.\nTurn 1: Ayla strikes for 8. The wolf has 12 health.\nThe wolf bites for 5. Ayla has 15 health.\nTurn 2: Ayla raises her shield.\nThe wolf bites for 1. Ayla has 14 health.\nTurn 3: Ayla strikes for 8. The wolf has 4 health.\nThe wolf bites for 5. Ayla has 9 health.\nTurn 4: Ayla strikes for 8. The wolf has 0 health.\nThe wolf falls.",
                Input = ["a", "d", "a", "a"],
                MustContain = ["private void TakeTurn(bool defend)", "aKey.wasPressedThisFrame", "dKey.wasPressedThisFrame", "Application.Quit();", "defend ? 1 : 5"],
                MustNotContain = ["Turn 1", "Turn 4", "bites for 5", "Input.GetKeyDown"],
                Hint = "Update only decides which choice was made, if any. TakeTurn does all of it: Ayla's half, the check for the wolf falling, then the wolf's half, with the bite worked out by ?:.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    new GameObject("Standoff").AddComponent<Standoff>();
                    Application.Run();

                    public class Standoff : MonoBehaviour
                    {
                        private int _aylaHealth = 20;
                        private int _wolfHealth = 20;
                        private int _turn;

                        void Start()
                        {
                            Debug.Log("A grey wolf blocks the path. A to strike, D to defend.");
                        }

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard == null)
                            {
                                return;
                            }

                            if (keyboard.aKey.wasPressedThisFrame)
                            {
                                TakeTurn(false);
                            }
                            else if (keyboard.dKey.wasPressedThisFrame)
                            {
                                TakeTurn(true);
                            }
                            else if (Time.time >= 20f)
                            {
                                Debug.Log("The wolf loses interest and slinks away.");
                                Application.Quit();
                            }
                        }

                        private void TakeTurn(bool defend)
                        {
                            _turn++;
                            if (defend)
                            {
                                Debug.Log($"Turn {_turn}: Ayla raises her shield.");
                            }
                            else
                            {
                                _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                                Debug.Log($"Turn {_turn}: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                                if (_wolfHealth == 0)
                                {
                                    Debug.Log("The wolf falls.");
                                    Application.Quit();
                                    return;
                                }
                            }

                            int bite = defend ? 1 : 5;
                            _aylaHealth = Mathf.Max(_aylaHealth - bite, 0);
                            Debug.Log($"The wolf bites for {bite}. Ayla has {_aylaHealth} health.");
                            if (_aylaHealth == 0)
                            {
                                Debug.Log("Ayla falls.");
                                Application.Quit();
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
                Id = "6.1.1.pc1",
                Title = "A standoff that waits for you",
                Steps = """
                    1. Open Practice from Unity Hub. Click Assets/Scripts/Game, choose Assets > Create > Scripting > MonoBehaviour Script, and name it Standoff.
                    2. Open it, replace everything in it with the code below, and save. As Unity has it, it needs no time limit and no Application.Quit, which the Editor ignores: you stop the game with the Play button. It stops reading keys once the wolf is down.
                    3. Switch to Unity and read the Console window. If it says `The type or namespace name 'InputSystem' does not exist in the namespace 'UnityEngine'`, Practice's Game assembly doesn't list the Input System yet: click Emberfall.Game in Assets/Scripts/Game, add Unity.InputSystem under Assembly Definition References with + and the small circle, and click Apply.
                    4. In Assets/Scenes, make a new scene called Standoff, and open it. In the Hierarchy, click the + at the top left, choose Create Empty, rename it Standoff, and add the Standoff script to it. Save the scene.
                    5. Make sure Clear on Play is on in the Console window. Press Play and wait a few seconds. Click in the Game view, so it has the keyboard, and press A three times, a few seconds apart. Then stop.

                    ```
                    using UnityEngine;
                    using UnityEngine.InputSystem;

                    public class Standoff : MonoBehaviour
                    {
                        private int _wolfHealth = 20;

                        void Start()
                        {
                            Debug.Log("A grey wolf blocks the path. Press A to strike.");
                        }

                        void Update()
                        {
                            Keyboard keyboard = Keyboard.current;
                            if (keyboard == null || _wolfHealth == 0)
                            {
                                return;
                            }

                            if (keyboard.aKey.wasPressedThisFrame)
                            {
                                Attack();
                            }
                        }

                        private void Attack()
                        {
                            _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                            Debug.Log($"Frame {Time.frameCount}: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                            if (_wolfHealth == 0)
                            {
                                Debug.Log("The wolf limps away into the trees.");
                            }
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Console window shows `A grey wolf blocks the path. Press A to strike.` and then nothing, however long you wait. Each press of A adds one line, such as `Frame 412: Ayla strikes for 8. The wolf has 12 health.`, with your own frame numbers, then 4 health, then 0 health and `The wolf limps away into the trees.`. The frame numbers are far apart: hundreds of frames ran between your choices, and nothing happened in any of them. Pressing A again after that adds nothing.
                    """,
                Troubleshooting = """
                    - Pressing A does nothing: the Game view doesn't have the keyboard. Click inside it, then press A.
                    - `The type or namespace name 'InputSystem' does not exist in the namespace 'UnityEngine'` stays after step 3: check you added Unity.InputSystem itself, not an assembly whose name ends in Editor, and clicked Apply.
                    - The strikes all come at once, or by themselves: Attack is being called from Update without the if. Copy the code from the box again.
                    - An InvalidOperationException about the UnityEngine.Input class: some other script reads keys the old way. This one only uses Keyboard.current, so check the script on the game object is Standoff.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.1.1.d1",
                Prompt = """
                    Ayla should take a second over each choice, but all three strikes land at 1.0s, in the same frame:

                    ```text
                    1.0s: Ayla strikes for 8. The wolf has 12 health.
                    1.0s: Ayla strikes for 8. The wolf has 4 health.
                    1.0s: Ayla strikes for 8. The wolf has 0 health.
                    ```

                    Fix the playtest so each strike waits its own second:

                    ```text
                    1.0s: Ayla strikes for 8. The wolf has 12 health.
                    2.0s: Ayla strikes for 8. The wolf has 4 health.
                    3.0s: Ayla strikes for 8. The wolf has 0 health.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Standoff standoff = new GameObject("Standoff").AddComponent<Standoff>();
                    new GameObject("Playtest").AddComponent<Playtest>().Fight = standoff;
                    Application.Run();

                    public class Standoff : MonoBehaviour
                    {
                        private int _wolfHealth = 20;

                        public void Attack()
                        {
                            _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                            Debug.Log($"{Time.time:F1}s: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Standoff? Fight;

                        IEnumerator Start()
                        {
                            if (Fight == null)
                            {
                                Debug.LogError($"{name} has no fight to play. Link one.");
                                yield break;
                            }

                            yield return new WaitForSeconds(1f);
                            for (int choice = 1; choice <= 3; choice++)
                            {
                                Fight.Attack();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "1.0s: Ayla strikes for 8. The wolf has 12 health.\n2.0s: Ayla strikes for 8. The wolf has 4 health.\n3.0s: Ayla strikes for 8. The wolf has 0 health.",
                Hint = "A loop with no yield inside runs all its turns in one frame. Which line should happen before every choice, not just once?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    Standoff standoff = new GameObject("Standoff").AddComponent<Standoff>();
                    new GameObject("Playtest").AddComponent<Playtest>().Fight = standoff;
                    Application.Run();

                    public class Standoff : MonoBehaviour
                    {
                        private int _wolfHealth = 20;

                        public void Attack()
                        {
                            _wolfHealth = Mathf.Max(_wolfHealth - 8, 0);
                            Debug.Log($"{Time.time:F1}s: Ayla strikes for 8. The wolf has {_wolfHealth} health.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Standoff? Fight;

                        IEnumerator Start()
                        {
                            if (Fight == null)
                            {
                                Debug.LogError($"{name} has no fight to play. Link one.");
                                yield break;
                            }

                            for (int choice = 1; choice <= 3; choice++)
                            {
                                yield return new WaitForSeconds(1f);
                                Fight.Attack();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What makes a game turn-based?",
                null,
                ["Each side acts in its own turn, and the game waits for the player to choose", "It runs at a low frame rate", "It has no Update anywhere", "Every frame is one turn"],
                0,
                "A turn-based game waits for the player. The frames keep coming, but the fight only moves when someone takes a turn."),
            new QuizQuestion(
                "Where does a turn's code belong?",
                null,
                ["In a method that does the whole turn, called when the player chooses", "In Update, so it runs every frame", "In Start, inside a loop that waits for the choice", "In a coroutine that runs it once a second"],
                0,
                "A turn is a method, such as Attack. A key read in Update, or a button's onClick, calls it when the player chooses."),
            new QuizQuestion(
                "While a turn-based game waits for the player, what is Unity doing?",
                null,
                ["Running frames as usual: Update for every script that has one, then drawing the screen", "Nothing: Unity stops until a key is pressed", "Running the last turn again and again", "Waiting inside the player's script"],
                0,
                "The game loop never stops. A turn-based game simply has nothing to do in most of its frames."),
            new QuizQuestion(
                "Why does this freeze the game in Unity?",
                "void Update()\n{\n    while (!_chosen)\n    {\n    }\n}",
                ["The frame can't end while the loop runs, and the choice can only arrive once a frame ends", "Update can't contain a while loop", "_chosen must be a property", "Unity only runs Update when a key is held"],
                0,
                "Unity runs one method at a time and reads input between frames. A loop waiting for input inside a frame waits for ever."),
            new QuizQuestion(
                "In a check on your phone, who chooses for the player?",
                null,
                ["A Playtest script, which waits and then calls the turn's method", "Sharpen picks at random", "Update chooses every frame", "Nobody: checks can't run turn-based games"],
                0,
                "Nobody can press keys in a check, so a Playtest stands in for the player, as lesson 5.9.3's pressed buttons."),
        ],
        RecapCards =
        [
            new RecapCard("6.1.1.c1", "What is a turn-based game?", "One played in turns, each side acting in its own, so the game waits for the player instead of running on in real time."),
            new RecapCard("6.1.1.c2", "What is the game loop, in Unity?", "The loop Unity runs frame after frame until the player quits: every script's Update, then drawing the screen."),
            new RecapCard("6.1.1.c3", "Where does a turn's code go in a turn-based Unity game?", "In a method that does the whole turn, called when the player chooses. Update may watch for keys, but never takes a turn itself."),
            new RecapCard("6.1.1.c4", "Why must you never wait for the player with a loop inside Update?", "The frame can't end while the loop runs, and input is only read between frames, so the game freezes."),
        ],
    };

    private static LessonContent ATurnLoopInPlainCSharp() => new()
    {
        LessonId = "6.1.2",
        Concept = """
            A **turn loop** is the rules that decide whose turn it is, let them act, then move on to the next, kept in plain C# so they can be tested. A **round** is one pass of a turn-based fight in which every fighter has had a turn.

            **Why you'd want it.** With one hero and one wolf, a bool could say whose turn it is. But Emberfall's fights grow: Ayla, her companion Brom, a wolf, then its packmate. Something has to know the order, whose turn it is now, who's next, and when everyone has gone, so a new round starts. Put that in one small class, test it once, and every fight uses it.

            Think of a circle of storytellers round a campfire, passing a talking stick to the left. Whoever holds it speaks. When the stick comes back to the first teller, a new round of stories begins.

            **The smallest program:**

            ```
            using Emberfall.Rules;

            TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
            for (int turn = 1; turn <= 5; turn++)
            {
                Console.WriteLine($"Round {turns.Round}: {turns.Current}'s turn.");
                turns.Next();
            }

            namespace Emberfall.Rules
            {
                public class TurnLoop
                {
                    private readonly List<string> _fighters;
                    private int _index;

                    public TurnLoop(List<string> fighters)
                    {
                        if (fighters.Count == 0)
                        {
                            throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                        }

                        _fighters = new List<string>(fighters);
                        Round = 1;
                    }

                    public int Round { get; private set; }

                    public string Current => _fighters[_index];

                    public void Next()
                    {
                        _index++;
                        if (_index == _fighters.Count)
                        {
                            _index = 0;
                            Round++;
                        }
                    }
                }
            }
            ```

            ```text
            Round 1: Ayla's turn.
            Round 1: Grey Wolf's turn.
            Round 2: Ayla's turn.
            Round 2: Grey Wolf's turn.
            Round 3: Ayla's turn.
            ```

            **Piece by piece:**

            - It's in `namespace Emberfall.Rules` and mentions no Unity, like unit 5.10's rules, so in Unity it goes in the Emberfall.Rules assembly, with No Engine References. It's written in C# 9, with no `?` and no collection expressions, so the same file works in Unity and on your phone. With no engine, the program prints with Console.WriteLine.
            - The fighters are names, in the order they act. The constructor refuses an empty list, and keeps a copy of the list it's given, so nobody can reorder the fight behind its back.
            - `_index` says whose turn it is: 0 for the first fighter. `Current` gives that fighter's name.
            - `Next()` passes the turn on. When the index runs off the end of the list, it goes back to 0, and that's a new round: `Round++`.
            - Round starts at 1, because the first round is under way as soon as the fight begins.

            **Tests.** Nothing in the turn loop needs frames, so it gets Edit mode tests, written with NUnit as in unit 5.11:

            ```
            using NUnit.Framework;
            using Emberfall.Rules;

            public class TurnLoopTests
            {
                private TurnLoop _turns = null!;

                [SetUp]
                public void LineUpTheFighters()
                {
                    _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                }

                [Test]
                public void After_the_last_fighter_a_new_round_begins()
                {
                    _turns.Next();
                    _turns.Next();

                    Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                    Assert.That(_turns.Round, Is.EqualTo(2));
                }
            }
            ```

            **The rules:**

            1. Keep the turn loop in plain C#, in Emberfall.Rules.
            2. It holds the fighters in order, whose turn it is, and the round.
            3. Next passes the turn on; after the last fighter, back to the first, and a new round.
            4. Test it in Edit mode: who goes first, what Next does, when a round ends.

            **Common mistakes:**

            - Counting a round on every Next. With two fighters, Round climbs twice as fast as it should.
            - `if (_index > _fighters.Count)` instead of `==`. The index runs one past the end, and Current throws an ArgumentOutOfRangeException.
            - Keeping whose turn it is in a script as well. The screen and the rules can then disagree; the turn loop owns it.
            - A collection expression, such as `["Ayla", "Grey Wolf"]`, in a rule. Unity 6's C# 9 doesn't know it (lesson 5.1.2).
            """,
        UnderTheHood = """
            **An index, not a shuffle.** The loop could move the first name to the end of the list after every turn. An index is simpler: nothing moves, and Current is a single lookup.

            **Why the copy.** A List is a reference type (lesson 2.5.1), so keeping the caller's list would mean sharing it, the aliasing of lesson 2.5.2: anyone holding it could add a fighter, or take one out, in the middle of a round. Copying it makes the turn loop the only owner of the order.

            **% would wrap it too.** `_index = (_index + 1) % _fighters.Count;` (lesson 1.10.1) wraps in one line, but then the new round needs a check of its own. The if says both things at once.

            **Order now, initiative later.** Here, fighters act in the order they're listed. Lesson 7.5.3 works the order out from each fighter's stats, and the turn loop still does the passing on.

            **On your phone.** A file with tests runs them, and prints a line for each. A file that never mentions Sharpen.Engine has no engine, which stands for Emberfall.Rules' No Engine References: a rule that reached for Debug.Log wouldn't compile here, as it wouldn't in Unity.
            """,
        Words =
        [
            new GlossaryWord("round", "One pass of a turn-based fight in which every fighter has had a turn, such as Ayla's attack and then the wolf's bite."),
        ],
        Examples =
        [
            new WorkedExample(
                "Whose turn is it?",
                """
                using Emberfall.Rules;

                TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                for (int turn = 1; turn <= 5; turn++)
                {
                    Console.WriteLine($"Round {turns.Round}: {turns.Current}'s turn.");
                    turns.Next();
                }

                namespace Emberfall.Rules
                {
                    public class TurnLoop
                    {
                        private readonly List<string> _fighters;
                        private int _index;

                        public TurnLoop(List<string> fighters)
                        {
                            if (fighters.Count == 0)
                            {
                                throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                            }

                            _fighters = new List<string>(fighters);
                            Round = 1;
                        }

                        public int Round { get; private set; }

                        public string Current => _fighters[_index];

                        public void Next()
                        {
                            _index++;
                            if (_index == _fighters.Count)
                            {
                                _index = 0;
                                Round++;
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Round 1: Ayla's turn.
                Round 1: Grey Wolf's turn.
                Round 2: Ayla's turn.
                Round 2: Grey Wolf's turn.
                Round 3: Ayla's turn.
                ```

                Each time round the for loop, the program asks the turn loop whose turn it is and which round, then passes the turn on. After the Grey Wolf, the index runs off the end of the list, so it goes back to Ayla, and Round goes up.

                Nothing here knows about frames, buttons or the Console window. That's the point: a screen in Unity, a test, and this program all use the same rules.

                **Try this:** make the loop run 8 times. Round 4 ends with the Grey Wolf, and the program stops before round 5.
                """),
            new WorkedExample(
                "Tests for the turn loop",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class TurnLoopTests
                {
                    private TurnLoop _turns = null!;

                    [SetUp]
                    public void LineUpTheFighters()
                    {
                        _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                    }

                    [Test]
                    public void The_first_fighter_goes_first()
                    {
                        Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                        Assert.That(_turns.Round, Is.EqualTo(1));
                    }

                    [Test]
                    public void Next_passes_the_turn_on()
                    {
                        _turns.Next();

                        Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                        Assert.That(_turns.Round, Is.EqualTo(1));
                    }

                    [Test]
                    public void After_the_last_fighter_a_new_round_begins()
                    {
                        _turns.Next();
                        _turns.Next();

                        Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                        Assert.That(_turns.Round, Is.EqualTo(2));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class TurnLoop
                    {
                        private readonly List<string> _fighters;
                        private int _index;

                        public TurnLoop(List<string> fighters)
                        {
                            if (fighters.Count == 0)
                            {
                                throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                            }

                            _fighters = new List<string>(fighters);
                            Round = 1;
                        }

                        public int Round { get; private set; }

                        public string Current => _fighters[_index];

                        public void Next()
                        {
                            _index++;
                            if (_index == _fighters.Count)
                            {
                                _index = 0;
                                Round++;
                            }
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: TurnLoopTests.The_first_fighter_goes_first
                Passed: TurnLoopTests.Next_passes_the_turn_on
                Passed: TurnLoopTests.After_the_last_fighter_a_new_round_begins
                ```

                Three promises, three tests. [SetUp] lines up a fresh pair of fighters before each one (lesson 5.11.4), so no test sees another's turns. Each test passes the turn on as often as it needs, then checks both whose turn it is and the round: a turn loop that got one right and the other wrong would still fail.

                These are Edit mode tests: no frames, no scene, no Unity. In Unity, they go in Emberfall.Tests.

                **Try this:** change `Round++` to `Round += 2` in Next. Only the last test fails, and its message says `Expected: 2` and `But was:  3`.
                """),
            new WorkedExample(
                "Three fighters, round by round",
                """
                using Emberfall.Rules;

                TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Brom", "Grey Wolf" });
                int shownRound = 0;
                for (int turn = 1; turn <= 7; turn++)
                {
                    if (turns.Round != shownRound)
                    {
                        shownRound = turns.Round;
                        Console.WriteLine($"-- Round {shownRound} --");
                    }

                    Console.WriteLine($"{turns.Current} acts.");
                    turns.Next();
                }

                namespace Emberfall.Rules
                {
                    public class TurnLoop
                    {
                        private readonly List<string> _fighters;
                        private int _index;

                        public TurnLoop(List<string> fighters)
                        {
                            if (fighters.Count == 0)
                            {
                                throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                            }

                            _fighters = new List<string>(fighters);
                            Round = 1;
                        }

                        public int Round { get; private set; }

                        public string Current => _fighters[_index];

                        public void Next()
                        {
                            _index++;
                            if (_index == _fighters.Count)
                            {
                                _index = 0;
                                Round++;
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                -- Round 1 --
                Ayla acts.
                Brom acts.
                Grey Wolf acts.
                -- Round 2 --
                Ayla acts.
                Brom acts.
                Grey Wolf acts.
                -- Round 3 --
                Ayla acts.
                ```

                The turn loop didn't change at all for a third fighter: only the list did. The program prints a heading whenever the round it last showed isn't the turn loop's round any more, so each round's heading appears once, just before its first turn.

                **Try this:** put Brom first in the list. He opens every round, and nothing else changes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using Emberfall.Rules;

                TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                turns.Next();
                turns.Next();
                turns.Next();
                Console.WriteLine($"{turns.Current}, round {turns.Round}");

                // TurnLoop as in the lesson.
                """,
                "What does it print?",
                ["Grey Wolf, round 2", "Ayla, round 2", "Grey Wolf, round 3", "Ayla, round 4"],
                0,
                "Ayla, then the Grey Wolf, then a new round with Ayla, then the Grey Wolf again: round 2, the wolf's turn."),
            new PredictQuestion(
                """
                public void Next()
                {
                    _index++;
                    Round++;
                    if (_index == _fighters.Count)
                    {
                        _index = 0;
                    }
                }

                // With Ayla and the Grey Wolf, after Next() twice:
                Console.WriteLine($"{turns.Current}, round {turns.Round}");
                """,
                "This Next has Round++ in the wrong place. What does it print?",
                ["Ayla, round 3", "Ayla, round 2", "Grey Wolf, round 3", "Ayla, round 1"],
                0,
                "Every Next adds a round, so two turns make round 3, though only one round has really ended."),
            new PredictQuestion(
                """
                using Emberfall.Rules;

                TurnLoop turns = new TurnLoop(new List<string> { "Ayla" });
                turns.Next();
                turns.Next();
                Console.WriteLine($"{turns.Current}, round {turns.Round}");

                // TurnLoop as in the lesson.
                """,
                "A fight with only one fighter. What does it print?",
                ["Ayla, round 3", "Ayla, round 1", "It throws: there's no one to pass the turn to", "Ayla, round 2"],
                0,
                "With one fighter, every Next runs off the end of the list, so every turn is a round of its own."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.1.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Brom joins the fight",
                Prompt = """
                    This is the smallest program from the lesson. Put Brom between Ayla and the Grey Wolf, and show 6 turns:

                    ```text
                    Round 1: Ayla's turn.
                    Round 1: Brom's turn.
                    Round 1: Grey Wolf's turn.
                    Round 2: Ayla's turn.
                    Round 2: Brom's turn.
                    Round 2: Grey Wolf's turn.
                    ```
                    """,
                StarterCode = """
                    using Emberfall.Rules;

                    TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                    for (int turn = 1; turn <= 5; turn++)
                    {
                        Console.WriteLine($"Round {turns.Round}: {turns.Current}'s turn.");
                        turns.Next();
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla's turn.\nRound 1: Brom's turn.\nRound 1: Grey Wolf's turn.\nRound 2: Ayla's turn.\nRound 2: Brom's turn.\nRound 2: Grey Wolf's turn.",
                MustContain = ["new List<string> { \"Ayla\", \"Brom\", \"Grey Wolf\" }"],
                MustNotContain = ["Round 2:", "Brom's turn"],
                Hint = "Two changes outside the class: the list, and how many times the for loop runs. TurnLoop itself doesn't change.",
                Solution = """
                    using Emberfall.Rules;

                    TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Brom", "Grey Wolf" });
                    for (int turn = 1; turn <= 6; turn++)
                    {
                        Console.WriteLine($"Round {turns.Round}: {turns.Current}'s turn.");
                        turns.Next();
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A turn loop of your own",
                Prompt = """
                    Write the class `TurnLoop` in `namespace Emberfall.Rules`: a constructor taking a `List<string>` of fighters, which throws an ArgumentException if it's empty and keeps a copy; a `Round` property starting at 1, with a private set; a `Current` property giving the fighter whose turn it is; and a `Next()` method that passes the turn on, starting a new round after the last fighter.

                    Above it, with `using Emberfall.Rules;`, make a turn loop of Ayla and a Cellar Rat, and print 4 turns:

                    ```text
                    Round 1: Ayla's turn.
                    Round 1: Cellar Rat's turn.
                    Round 2: Ayla's turn.
                    Round 2: Cellar Rat's turn.
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's turn.\nRound 1: Cellar Rat's turn.\nRound 2: Ayla's turn.\nRound 2: Cellar Rat's turn.",
                MustContain = ["namespace Emberfall.Rules", "public void Next()", "public string Current", "Round++", "new List<string>(fighters)"],
                MustNotContain = ["Sharpen.Engine", "Round 1:", "Round 2:"],
                Hint = "A private list of names and a private index. Current reads the list at the index; Next moves the index on, and wraps it to 0 with a new round when it reaches the list's Count.",
                Solution = """
                    using Emberfall.Rules;

                    TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Cellar Rat" });
                    for (int turn = 1; turn <= 4; turn++)
                    {
                        Console.WriteLine($"Round {turns.Round}: {turns.Current}'s turn.");
                        turns.Next();
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The first two tests",
                Prompt = """
                    Write the test fixture `TurnLoopTests`, with `using NUnit.Framework;` and `using Emberfall.Rules;`, and the lesson's TurnLoop under it in namespace Emberfall.Rules. A [SetUp] method called `LineUpTheFighters` makes a fresh turn loop of Ayla and the Grey Wolf for each test. Two tests:

                    - `The_first_fighter_goes_first`: it's Ayla's turn, in round 1.
                    - `Next_passes_the_turn_on`: after one Next, it's the Grey Wolf's turn, still in round 1.

                    The report:

                    ```text
                    Passed: TurnLoopTests.The_first_fighter_goes_first
                    Passed: TurnLoopTests.Next_passes_the_turn_on
                    ```
                    """,
                ExpectedOutput = "Passed: TurnLoopTests.The_first_fighter_goes_first\nPassed: TurnLoopTests.Next_passes_the_turn_on",
                MustContain = ["using NUnit.Framework;", "[SetUp]", "public void LineUpTheFighters()", "[Test]", "Assert.That(_turns.Current, Is.EqualTo(\"Grey Wolf\"));", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine", "[Fact]"],
                Hint = "The field for the turn loop is `private TurnLoop _turns = null!;`, filled in by SetUp. Each test acts, if it needs to, then checks Current and Round with Assert.That and Is.EqualTo.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Rounds by the count",
                Prompt = """
                    Write `TurnLoopTests` with one test, `After_some_turns_the_round_is(int turnsTaken, int expectedRound)`, and the lesson's TurnLoop. The test makes a turn loop of Ayla and the Grey Wolf, calls Next `turnsTaken` times with a for loop, and checks the round. Give it four cases with [TestCase]: 0 turns make round 1, 1 turn round 1, 2 turns round 2, and 5 turns round 3.

                    ```text
                    Passed: TurnLoopTests.After_some_turns_the_round_is(0, 1)
                    Passed: TurnLoopTests.After_some_turns_the_round_is(1, 1)
                    Passed: TurnLoopTests.After_some_turns_the_round_is(2, 2)
                    Passed: TurnLoopTests.After_some_turns_the_round_is(5, 3)
                    ```
                    """,
                ExpectedOutput = "Passed: TurnLoopTests.After_some_turns_the_round_is(0, 1)\nPassed: TurnLoopTests.After_some_turns_the_round_is(1, 1)\nPassed: TurnLoopTests.After_some_turns_the_round_is(2, 2)\nPassed: TurnLoopTests.After_some_turns_the_round_is(5, 3)",
                MustContain = ["[TestCase(0, 1)]", "[TestCase(5, 3)]", "public void After_some_turns_the_round_is(int turnsTaken, int expectedRound)", "Is.EqualTo(expectedRound)"],
                MustNotContain = ["Sharpen.Engine", "[InlineData"],
                Hint = "One [TestCase] line per case, each holding the two values in the parameters' order. The for loop counts up to turnsTaken, calling Next each time.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        [TestCase(0, 1)]
                        [TestCase(1, 1)]
                        [TestCase(2, 2)]
                        [TestCase(5, 3)]
                        public void After_some_turns_the_round_is(int turnsTaken, int expectedRound)
                        {
                            TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            for (int turn = 0; turn < turnsTaken; turn++)
                            {
                                turns.Next();
                            }

                            Assert.That(turns.Round, Is.EqualTo(expectedRound));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Who's next?",
                Prompt = """
                    A fight screen often shows who acts after the current fighter. Give the lesson's TurnLoop a property `NextUp`, the name of the fighter whose turn comes after Current's, wrapping round to the first after the last. Use % (lesson 1.10.1).

                    Test it in `TurnLoopTests`, with a [SetUp] method `LineUpTheFighters` that makes a turn loop of Ayla, Brom and the Grey Wolf:

                    - `Next_up_is_the_fighter_after_the_current_one`: at the start, Brom.
                    - `After_the_last_fighter_the_first_is_next_up`: after two Nexts, when it's the Grey Wolf's turn, Ayla.

                    ```text
                    Passed: TurnLoopTests.Next_up_is_the_fighter_after_the_current_one
                    Passed: TurnLoopTests.After_the_last_fighter_the_first_is_next_up
                    ```
                    """,
                ExpectedOutput = "Passed: TurnLoopTests.Next_up_is_the_fighter_after_the_current_one\nPassed: TurnLoopTests.After_the_last_fighter_the_first_is_next_up",
                MustContain = ["public string NextUp", "% _fighters.Count", "Assert.That(_turns.NextUp, Is.EqualTo(\"Ayla\"));"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "NextUp reads the list at `(_index + 1) % _fighters.Count`. It only looks: it never moves the index.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Brom", "Grey Wolf" });
                        }

                        [Test]
                        public void Next_up_is_the_fighter_after_the_current_one()
                        {
                            Assert.That(_turns.NextUp, Is.EqualTo("Brom"));
                        }

                        [Test]
                        public void After_the_last_fighter_the_first_is_next_up()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.NextUp, Is.EqualTo("Ayla"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public string NextUp => _fighters[(_index + 1) % _fighters.Count];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the turn loop",
                Prompt = """
                    Without looking back, write the turn loop, `TurnLoop` in `namespace Emberfall.Rules`, with its empty-list check, its copy of the list, `Round`, `Current` and `Next()`. Above it, make a turn loop of Ayla, Brom and a Cellar Rat, and print 4 turns:

                    ```text
                    Round 1: Ayla acts.
                    Round 1: Brom acts.
                    Round 1: Cellar Rat acts.
                    Round 2: Ayla acts.
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla acts.\nRound 1: Brom acts.\nRound 1: Cellar Rat acts.\nRound 2: Ayla acts.",
                MustContain = ["namespace Emberfall.Rules", "class TurnLoop", "public void Next()", "throw new ArgumentException("],
                MustNotContain = ["Sharpen.Engine", "Round 1:", "Ayla acts"],
                Hint = "A list and an index; Current reads the list at the index; Next moves on, and wraps round with a new round. Check the list isn't empty before anything else.",
                Solution = """
                    using Emberfall.Rules;

                    TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Brom", "Cellar Rat" });
                    for (int turn = 1; turn <= 4; turn++)
                    {
                        Console.WriteLine($"Round {turns.Round}: {turns.Current} acts.");
                        turns.Next();
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "No fighters, no fight",
                Prompt = """
                    This turn loop accepts an empty list, and only goes wrong later, when something reads Current. Make it fail fast: the constructor throws `new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters))` when the list is empty. Then add a test, `An_empty_list_is_refused`, under the one that's there: it catches the exception with `Assert.Throws<ArgumentException>` and checks its ParamName is `"fighters"`.

                    ```text
                    Passed: TurnLoopTests.The_first_fighter_goes_first
                    Passed: TurnLoopTests.An_empty_list_is_refused
                    ```
                    """,
                StarterCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            Assert.That(turns.Current, Is.EqualTo("Ayla"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: TurnLoopTests.The_first_fighter_goes_first\nPassed: TurnLoopTests.An_empty_list_is_refused",
                MustContain = ["Assert.Throws<ArgumentException>(", "Is.EqualTo(\"fighters\")", "throw new ArgumentException(\"A turn loop needs at least one fighter.\", nameof(fighters));"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Assert.Throws takes a lambda that makes the turn loop, `() => new TurnLoop(new List<string>())`, and gives back the exception it caught.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            TurnLoop turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            Assert.That(turns.Current, Is.EqualTo("Ayla"));
                        }

                        [Test]
                        public void An_empty_list_is_refused()
                        {
                            ArgumentException ex = Assert.Throws<ArgumentException>(() => new TurnLoop(new List<string>()));

                            Assert.That(ex.ParamName, Is.EqualTo("fighters"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The turn order bar",
                Prompt = """
                    Many fight screens show a bar of who acts in what order, starting with whoever acts now. Give the lesson's TurnLoop a method `public List<string> Order()` that gives back a new list of every fighter, starting from Current and wrapping round, without moving the turn on.

                    Test it in `TurnLoopTests`, with a [SetUp] method `LineUpTheFighters` making a turn loop of Ayla, Brom and the Grey Wolf. Each test compares `string.Join(", ", _turns.Order())` with the order it expects:

                    - `The_order_starts_with_whoever_acts_now`: `Ayla, Brom, Grey Wolf`.
                    - `After_a_turn_the_order_moves_round`: after one Next, `Brom, Grey Wolf, Ayla`.
                    - `After_a_whole_round_the_order_is_back_to_the_start`: after three Nexts, `Ayla, Brom, Grey Wolf`, in round 2.

                    ```text
                    Passed: TurnLoopTests.The_order_starts_with_whoever_acts_now
                    Passed: TurnLoopTests.After_a_turn_the_order_moves_round
                    Passed: TurnLoopTests.After_a_whole_round_the_order_is_back_to_the_start
                    ```
                    """,
                ExpectedOutput = "Passed: TurnLoopTests.The_order_starts_with_whoever_acts_now\nPassed: TurnLoopTests.After_a_turn_the_order_moves_round\nPassed: TurnLoopTests.After_a_whole_round_the_order_is_back_to_the_start",
                MustContain = ["public List<string> Order()", "string.Join(\", \", _turns.Order())", "[SetUp]", "% _fighters.Count"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "Order counts i from 0 to the number of fighters, adding the fighter at `(_index + i) % _fighters.Count` each time. Only Next ever changes the index.",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Brom", "Grey Wolf" });
                        }

                        [Test]
                        public void The_order_starts_with_whoever_acts_now()
                        {
                            Assert.That(string.Join(", ", _turns.Order()), Is.EqualTo("Ayla, Brom, Grey Wolf"));
                        }

                        [Test]
                        public void After_a_turn_the_order_moves_round()
                        {
                            _turns.Next();

                            Assert.That(string.Join(", ", _turns.Order()), Is.EqualTo("Brom, Grey Wolf, Ayla"));
                        }

                        [Test]
                        public void After_a_whole_round_the_order_is_back_to_the_start()
                        {
                            _turns.Next();
                            _turns.Next();
                            _turns.Next();

                            Assert.That(string.Join(", ", _turns.Order()), Is.EqualTo("Ayla, Brom, Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }

                            public List<string> Order()
                            {
                                List<string> order = new List<string>();
                                for (int i = 0; i < _fighters.Count; i++)
                                {
                                    order.Add(_fighters[(_index + i) % _fighters.Count]);
                                }

                                return order;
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
                Id = "6.1.2.pc1",
                Title = "The turn loop and its tests in Unity",
                Steps = """
                    1. Open Practice and the Test Runner (Window > General > Test Runner).
                    2. Click Assets/Scripts/Rules, make a MonoBehaviour Script called TurnLoop, and replace everything in it with the first file below: a rule, not a script. Unity adds no usings for you, so it starts with the two it needs.
                    3. Click Assets/Scripts/Tests, choose Assets > Create > Testing > C# Test Script, name it TurnLoopTests, and replace everything in it with the second file. As Unity has no nullable checks, the field is a plain field.
                    4. Save both, switch to Unity, and in the Test Runner's EditMode tab, click Run All.

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_empty_list_is_refused()
                        {
                            ArgumentException ex = Assert.Throws<ArgumentException>(() => new TurnLoop(new List<string>()));

                            Assert.That(ex.ParamName, Is.EqualTo("fighters"));
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets/Scripts/Rules holds TurnLoop beside Practice's other rules, and the Console window has no red errors. The EditMode tab lists TurnLoopTests under Emberfall.Tests, with its four tests, and Run All gives every test a green tick: TurnLoopTests' four, and the tests from unit 5.11.
                    """,
                Troubleshooting = """
                    - Red errors from TurnLoop.cs about MonoBehaviour: Unity's template is still in the file. Replace everything in it with the first box.
                    - `The type or namespace name 'List<>' could not be found`: a file is missing `using System.Collections.Generic;`. Unity has no implicit usings.
                    - TurnLoopTests can't find TurnLoop: TurnLoop.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - TurnLoopTests doesn't appear in the EditMode tab: it's not in Assets/Scripts/Tests, the folder with Emberfall.Tests.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.1.2.d1",
                Prompt = """
                    The third test fails. Its message says an ArgumentOutOfRangeException was thrown: after the Grey Wolf's turn, the index ran past the end of the list instead of going back to Ayla. Find the mistake in Next, and fix it so the report says:

                    ```text
                    Passed: TurnLoopTests.The_first_fighter_goes_first
                    Passed: TurnLoopTests.Next_passes_the_turn_on
                    Passed: TurnLoopTests.After_the_last_fighter_a_new_round_begins
                    ```
                    """,
                BrokenCode = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index > _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: TurnLoopTests.The_first_fighter_goes_first\nPassed: TurnLoopTests.Next_passes_the_turn_on\nPassed: TurnLoopTests.After_the_last_fighter_a_new_round_begins",
                Hint = "With two fighters, the indexes are 0 and 1. Which number should send the index back to 0: 2, or 3?",
                Solution = """
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a turn loop do?",
                null,
                ["Decides whose turn it is, lets them act, then moves on to the next", "Runs every frame, like Update", "Draws whose turn it is on the screen", "Waits for the player to press a key"],
                0,
                "It's the rules of taking turns: the order, whose turn it is now, and passing the turn on. Showing it and waiting for the player are the script's jobs."),
            new QuizQuestion(
                "Why is the turn loop plain C#, in Emberfall.Rules?",
                null,
                ["So Edit mode tests can check it without frames or a scene, and any screen can use it", "Because Unity can't run classes that aren't scripts", "So it runs faster than a MonoBehaviour", "Because MonoBehaviours can't hold lists"],
                0,
                "Nothing about taking turns needs Unity, so it lives where quick tests can reach it (units 5.10 and 5.11)."),
            new QuizQuestion(
                "With Ayla, Brom and the Grey Wolf, what happens when Next is called on the Grey Wolf's turn?",
                null,
                ["It's Ayla's turn, and Round goes up by 1", "It's Ayla's turn, in the same round", "It throws: there's nobody after the Grey Wolf", "It's still the Grey Wolf's turn"],
                0,
                "The index runs off the end of the list, so it goes back to 0, and a new round begins."),
            new QuizQuestion(
                "Why does the constructor copy the list it's given?",
                "_fighters = new List<string>(fighters);",
                ["So whoever made the list can't change the fight's order behind the turn loop's back", "Because a List can't be kept in a field", "To sort the fighters", "So the list can be empty"],
                0,
                "A List is a reference type. The copy makes the turn loop the only owner of its order."),
            new QuizQuestion(
                "What is a round?",
                null,
                ["One pass of the fight in which every fighter has had a turn", "One frame of the game", "One fighter's turn", "The time between two clicks"],
                0,
                "Ayla's turn and the wolf's turn make one round of a two-fighter fight. The turn loop counts them in Round."),
        ],
        RecapCards =
        [
            new RecapCard("6.1.2.c1", "What is a turn loop?", "The rules that decide whose turn it is, let them act, then move on to the next, in plain C# so they can be tested."),
            new RecapCard("6.1.2.c2", "What does TurnLoop.Next do after the last fighter?", "It sends the index back to 0, so the first fighter acts again, and adds 1 to Round."),
            new RecapCard("6.1.2.c3", "What is a round?", "One pass of a turn-based fight in which every fighter has had a turn."),
            new RecapCard("6.1.2.c4", "What kind of tests does a turn loop get in Unity, and why?", "Edit mode tests, in Emberfall.Tests: it needs no frames or scene, so it can be tested quickly and thoroughly."),
        ],
    };

    private static LessonContent TurnsDrivenByButtons() => new()
    {
        LessonId = "6.1.3",
        Concept = """
            Lesson 6.1.2 gave the fight its rules: whose turn it is, and the round. Now the player needs a way in. In Unity UI that's buttons, and a screen script with three jobs: pass each click to the rules, show what the rules say after every turn, and grey out the buttons the player mustn't use yet.

            **Why you'd want it.** Attack must only work on Ayla's turn. If the wolf is still taking its turn when the player clicks Attack, Ayla mustn't get two blows in a row. A greyed-out button tells the player at a glance that it isn't their turn, and Unity ignores clicks on it. That's `interactable`, from lesson 5.9.3: while it's false, the button is shown but can't be used.

            Think of a crossing with a button for walkers. The button is always there, and you can always see it, but the green walker only lights up when it's your turn to cross.

            **The smallest program:** a duel's rules, Duel, with the turn loop inside, and a humble screen script (lesson 5.11.7), DuelScreen.

            ```
            public class DuelScreen : MonoBehaviour
            {
                public TextMeshProUGUI? StatusText;
                public TextMeshProUGUI? MessageText;
                public Button? AttackButton;

                private readonly Duel _duel = new Duel();

                void Start()
                {
                    if (StatusText == null || MessageText == null || AttackButton == null)
                    {
                        Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                        return;
                    }

                    AttackButton.onClick.AddListener(Attack);
                    Show();
                }

                private void Attack()
                {
                    _duel.Attack();
                    Show();
                    if (!_duel.IsOver)
                    {
                        Invoke(nameof(WolfTurn), 1f);
                    }
                }

                private void WolfTurn()
                {
                    _duel.WolfBites();
                    Show();
                }

                private void Show()
                {
                    if (StatusText == null || MessageText == null || AttackButton == null)
                    {
                        return;
                    }

                    StatusText.text = _duel.Status;
                    MessageText.text = _duel.Message;
                    AttackButton.interactable = _duel.IsHerosTurn;
                }
            }

            namespace Emberfall.Rules
            {
                public class Duel
                {
                    private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                    public int HeroHealth { get; private set; } = 30;

                    public int WolfHealth { get; private set; } = 20;

                    public string Message { get; private set; } = "A grey wolf blocks the path.";

                    public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                    public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                    public string Status => IsOver
                        ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                        : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                    public void Attack()
                    {
                        if (!IsHerosTurn)
                        {
                            return;
                        }

                        WolfHealth = Math.Max(0, WolfHealth - 8);
                        Message = "Ayla strikes for 8.";
                        _turns.Next();
                    }

                    public void WolfBites()
                    {
                        if (IsOver || IsHerosTurn)
                        {
                            return;
                        }

                        HeroHealth = Math.Max(0, HeroHealth - 5);
                        Message = "The wolf bites for 5.";
                        _turns.Next();
                    }
                }
            }
            ```

            TurnLoop is lesson 6.1.2's, in Emberfall.Rules beside Duel. The set-up lines make a canvas with two texts and an Attack button, as in unit 5.9, and a playtest clicks Attack three times, a second and a half apart. It prints the screen after every change:

            ```text
            Round 1: Ayla's turn. Ayla 30, wolf 20.
            A grey wolf blocks the path.
            [1] Attack

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            Ayla strikes for 8.
            [-] Attack

            Round 2: Ayla's turn. Ayla 25, wolf 12.
            The wolf bites for 5.
            [1] Attack

            Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
            Ayla strikes for 8.
            [-] Attack

            Round 3: Ayla's turn. Ayla 20, wolf 4.
            The wolf bites for 5.
            [1] Attack

            The wolf falls. Ayla wins.
            Ayla strikes for 8.
            [-] Attack
            ```

            **Piece by piece:**

            - Duel is the rules, in Emberfall.Rules: the health, the message, the turn loop, and what each turn does. Attack and WolfBites each check it's that fighter's turn, take it, and pass the turn on with Next. Status puts the round, whose turn it is and the health into words.
            - DuelScreen's Start wires the button to Attack, once, and shows the first screen.
            - Attack passes the click to the rules, then shows. If the fight goes on, `Invoke(nameof(WolfTurn), 1f)` (lesson 5.8.5) asks Unity to run the wolf's turn a second later: the wolf answers by itself. Lesson 6.1.4 tells its turn a step at a time.
            - Show draws everything from the rules, every time: both texts, and `AttackButton.interactable = _duel.IsHerosTurn;`. It's called after every turn, the player's and the wolf's.
            - Printed, a greyed-out button is `[-]`, with no number, so you can see when it's locked.

            **Clicking like a player.** onClick.Invoke() doesn't check interactable (lesson 5.9.3): only a real click does. So this lesson's playtest checks for itself, as a real click would: if the button is greyed out, it logs that the click did nothing, and moves on.

            ```
            public class Playtest : MonoBehaviour
            {
                public Button[] Clicks = [];

                IEnumerator Start()
                {
                    foreach (Button button in Clicks)
                    {
                        yield return new WaitForSeconds(1.5f);
                        if (button.interactable)
                        {
                            button.onClick.Invoke();
                        }
                        else
                        {
                            Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                        }
                    }
                }
            }
            ```

            **The rules:**

            1. Each button's listener passes the click to the rules, then calls Show.
            2. Show redraws the whole screen from the rules: every text, and every button's interactable.
            3. Call Show after every turn, the player's and the enemy's.
            4. A button is interactable only when the rules say the player may do that now.
            5. The rules check as well, so an action out of turn does nothing, whoever asks for it.

            **Common mistakes:**

            - Greying a button out in the listener and forgetting to switch it back on after the enemy's turn: it stays grey for good. One Show, called after every turn, can't forget.
            - Hiding the button with SetActive(false) instead. The screen jumps about, and the player can't see what they'll be able to do next.
            - Trusting the button alone. A shortcut key, another script or onClick.Invoke() can still call Attack; the rules' own check is what keeps the turns in order.
            - Calling Show after the player's turn only. After the wolf's turn, the screen shows the old health, and Attack stays grey.
            """,
        UnderTheHood = """
            **What interactable does in Unity.** Button, like Toggle and the other controls, is a Selectable, and a Selectable has interactable. While it's false, the button is drawn in its Disabled Color, set in the Inspector, and a click on it never reaches onClick.

            **Redraw everything.** Show sets every text and every button each time, even the ones that didn't change. It's simple, and it can't miss anything: whatever the rules say now is what the screen shows. For a screen of a few texts and buttons, it costs nothing.

            **The rules decide what, the script decides when.** Duel says what a turn does; the script decides when it happens: on a click, a second later with Invoke, or, in lesson 6.1.4, a step at a time. Timing is Unity's business, so it stays out of the rules and out of their tests.

            **On your phone.** A greyed-out button prints as `[-]` and takes no number. On the Run screen, it's shown greyed and can't be tapped, just as in Unity.
            """,
        Examples =
        [
            new WorkedExample(
                "Attack, then the wolf answers",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;
                using Emberfall.Rules;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                Button attack = AddButton(canvas.transform, "Attack");
                screen.AttackButton = attack;
                new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack, attack];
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

                public class DuelScreen : MonoBehaviour
                {
                    public TextMeshProUGUI? StatusText;
                    public TextMeshProUGUI? MessageText;
                    public Button? AttackButton;

                    private readonly Duel _duel = new Duel();

                    void Start()
                    {
                        if (StatusText == null || MessageText == null || AttackButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                            return;
                        }

                        AttackButton.onClick.AddListener(Attack);
                        Show();
                    }

                    private void Attack()
                    {
                        _duel.Attack();
                        Show();
                        if (!_duel.IsOver)
                        {
                            Invoke(nameof(WolfTurn), 1f);
                        }
                    }

                    private void WolfTurn()
                    {
                        _duel.WolfBites();
                        Show();
                    }

                    private void Show()
                    {
                        if (StatusText == null || MessageText == null || AttackButton == null)
                        {
                            return;
                        }

                        StatusText.text = _duel.Status;
                        MessageText.text = _duel.Message;
                        AttackButton.interactable = _duel.IsHerosTurn;
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Clicks = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Clicks)
                        {
                            yield return new WaitForSeconds(1.5f);
                            if (button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                            else
                            {
                                Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                            }
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public class TurnLoop
                    {
                        private readonly List<string> _fighters;
                        private int _index;

                        public TurnLoop(List<string> fighters)
                        {
                            if (fighters.Count == 0)
                            {
                                throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                            }

                            _fighters = new List<string>(fighters);
                            Round = 1;
                        }

                        public int Round { get; private set; }

                        public string Current => _fighters[_index];

                        public void Next()
                        {
                            _index++;
                            if (_index == _fighters.Count)
                            {
                                _index = 0;
                                Round++;
                            }
                        }
                    }

                    public class Duel
                    {
                        private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                        public int HeroHealth { get; private set; } = 30;

                        public int WolfHealth { get; private set; } = 20;

                        public string Message { get; private set; } = "A grey wolf blocks the path.";

                        public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                        public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                        public string Status => IsOver
                            ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                            : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                        public void Attack()
                        {
                            if (!IsHerosTurn)
                            {
                                return;
                            }

                            WolfHealth = Math.Max(0, WolfHealth - 8);
                            Message = "Ayla strikes for 8.";
                            _turns.Next();
                        }

                        public void WolfBites()
                        {
                            if (IsOver || IsHerosTurn)
                            {
                                return;
                            }

                            HeroHealth = Math.Max(0, HeroHealth - 5);
                            Message = "The wolf bites for 5.";
                            _turns.Next();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Round 1: Ayla's turn. Ayla 30, wolf 20.
                A grey wolf blocks the path.
                [1] Attack

                Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                Ayla strikes for 8.
                [-] Attack

                Round 2: Ayla's turn. Ayla 25, wolf 12.
                The wolf bites for 5.
                [1] Attack

                Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                Ayla strikes for 8.
                [-] Attack

                Round 3: Ayla's turn. Ayla 20, wolf 4.
                The wolf bites for 5.
                [1] Attack

                The wolf falls. Ayla wins.
                Ayla strikes for 8.
                [-] Attack
                ```

                Every print is one moment of the fight. After each of Ayla's turns, Attack is `[-]`: the rules say it's the Grey Wolf's turn, and Show greys the button out to match. A second later, Invoke runs WolfTurn, the wolf bites, and Show switches Attack back on. The third strike brings the wolf to 0, so Status says the fight's over, no wolf's turn is invoked, and Attack stays grey for good.

                The playtest clicks every second and a half, and the wolf takes a second, so every click lands on Ayla's turn. In a real game, the player clicks whenever they like, and a click on a greyed-out button simply does nothing.

                **Try this:** make the playtest click four times. The fourth click logs `A click on Attack does nothing: it's greyed out.`: the fight is over.
                """),
            new WorkedExample(
                "Attack or defend",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;
                using Emberfall.Rules;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                Button attack = AddButton(choices, "Attack");
                Button defend = AddButton(choices, "Defend");
                screen.AttackButton = attack;
                screen.DefendButton = defend;
                new GameObject("Playtest").AddComponent<Playtest>().Clicks = [defend, attack];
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

                public class DuelScreen : MonoBehaviour
                {
                    public TextMeshProUGUI? StatusText;
                    public TextMeshProUGUI? MessageText;
                    public Button? AttackButton;
                    public Button? DefendButton;

                    private readonly Duel _duel = new Duel();

                    void Start()
                    {
                        if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                            return;
                        }

                        AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                        DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                        Show();
                    }

                    private void Act(Action choice)
                    {
                        choice();
                        Show();
                        if (!_duel.IsOver)
                        {
                            Invoke(nameof(WolfTurn), 1f);
                        }
                    }

                    private void WolfTurn()
                    {
                        _duel.WolfBites();
                        Show();
                    }

                    private void Show()
                    {
                        if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                        {
                            return;
                        }

                        StatusText.text = _duel.Status;
                        MessageText.text = _duel.Message;
                        AttackButton.interactable = _duel.IsHerosTurn;
                        DefendButton.interactable = _duel.IsHerosTurn;
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Clicks = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Clicks)
                        {
                            yield return new WaitForSeconds(1.5f);
                            if (button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                            else
                            {
                                Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                            }
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public class TurnLoop
                    {
                        private readonly List<string> _fighters;
                        private int _index;

                        public TurnLoop(List<string> fighters)
                        {
                            if (fighters.Count == 0)
                            {
                                throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                            }

                            _fighters = new List<string>(fighters);
                            Round = 1;
                        }

                        public int Round { get; private set; }

                        public string Current => _fighters[_index];

                        public void Next()
                        {
                            _index++;
                            if (_index == _fighters.Count)
                            {
                                _index = 0;
                                Round++;
                            }
                        }
                    }

                    public class Duel
                    {
                        private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        private bool _guarding;

                        public int HeroHealth { get; private set; } = 30;

                        public int WolfHealth { get; private set; } = 20;

                        public string Message { get; private set; } = "A grey wolf blocks the path.";

                        public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                        public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                        public string Status => IsOver
                            ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                            : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                        public void Attack()
                        {
                            if (!IsHerosTurn)
                            {
                                return;
                            }

                            WolfHealth = Math.Max(0, WolfHealth - 8);
                            Message = "Ayla strikes for 8.";
                            _turns.Next();
                        }

                        public void Defend()
                        {
                            if (!IsHerosTurn)
                            {
                                return;
                            }

                            _guarding = true;
                            Message = "Ayla raises her shield.";
                            _turns.Next();
                        }

                        public void WolfBites()
                        {
                            if (IsOver || IsHerosTurn)
                            {
                                return;
                            }

                            int bite = _guarding ? 1 : 5;
                            _guarding = false;
                            HeroHealth = Math.Max(0, HeroHealth - bite);
                            Message = $"The wolf bites for {bite}.";
                            _turns.Next();
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Round 1: Ayla's turn. Ayla 30, wolf 20.
                A grey wolf blocks the path.
                [1] Attack  [2] Defend

                Round 1: Grey Wolf's turn. Ayla 30, wolf 20.
                Ayla raises her shield.
                [-] Attack  [-] Defend

                Round 2: Ayla's turn. Ayla 29, wolf 20.
                The wolf bites for 1.
                [1] Attack  [2] Defend

                Round 2: Grey Wolf's turn. Ayla 29, wolf 12.
                Ayla strikes for 8.
                [-] Attack  [-] Defend

                Round 3: Ayla's turn. Ayla 24, wolf 12.
                The wolf bites for 5.
                [1] Attack  [2] Defend
                ```

                Defend is a second choice, and a turn like Attack: it raises a guard in the rules, and the wolf's next bite does 1 instead of 5. Both buttons go through one method, Act, which takes the choice as an Action (lesson 3.5.4): `() => Act(_duel.Attack)` hands it the rules' Attack method, without calling it. Act calls it, shows, and starts the wolf's turn, so the two buttons can't drift apart.

                The buttons sit in a row, under a game object with a HorizontalLayoutGroup (lesson 5.9.4), and Show greys both out together.

                **Try this:** make Defend only work on the first turn, with a rule, `CanDefend`, that's false once the shield's been raised, and `DefendButton.interactable = _duel.CanDefend;`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                private void Show()
                {
                    if (StatusText == null || MessageText == null || AttackButton == null)
                    {
                        return;
                    }

                    StatusText.text = _duel.Status;
                    MessageText.text = _duel.Message;
                }

                // The lesson's DuelScreen, without the interactable line.
                """,
                "In Unity, the player clicks Attack while the wolf is taking its turn. What happens?",
                ["Nothing: the rules' Attack sees it isn't Ayla's turn and returns, though the button looked clickable", "Ayla strikes a second time in a row", "Unity greys the button out by itself", "The game throws an exception"],
                0,
                "Without the line, the button never greys out, so the click reaches onClick. The rules' own check saves the turn order, but the player was misled."),
            new PredictQuestion(
                """
                // The lesson's smallest program, with the wolf's turn invoked 2 seconds later:
                Invoke(nameof(WolfTurn), 2f);

                // The playtest still clicks every 1.5 seconds.
                """,
                "What happens to the playtest's second click, 3 seconds in?",
                ["It lands on a greyed-out button, so it logs that the click does nothing", "Ayla strikes a second time before the wolf answers", "It waits until the wolf has finished", "The wolf's turn is cancelled"],
                0,
                "Ayla struck at 1.5 seconds, and the wolf answers at 3.5. At 3 seconds it's still the wolf's turn, so Attack is greyed out."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.1.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The wolf takes its time",
                Prompt = """
                    This is the lesson's duel. Make the wolf take 2 seconds to answer instead of 1. The playtest still clicks every second and a half, so its second click now comes while it's the wolf's turn, and does nothing:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack
                    A click on Attack does nothing: it's greyed out.

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    The wolf bites for 5.
                    [1] Attack

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                    Ayla strikes for 8.
                    [-] Attack

                    Round 3: Ayla's turn. Ayla 20, wolf 4.
                    The wolf bites for 5.
                    [1] Attack
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly Duel _duel = new Duel();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfBites();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                HeroHealth = Math.Max(0, HeroHealth - 5);
                                Message = "The wolf bites for 5.";
                                _turns.Next();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack\nA click on Attack does nothing: it's greyed out.\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nThe wolf bites for 5.\n[1] Attack\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 4.\nAyla strikes for 8.\n[-] Attack\n\nRound 3: Ayla's turn. Ayla 20, wolf 4.\nThe wolf bites for 5.\n[1] Attack",
                MustContain = ["Invoke(nameof(WolfTurn), 2f);"],
                MustNotContain = ["Invoke(nameof(WolfTurn), 1f);"],
                Hint = "Only the delay given to Invoke changes. The greyed-out click, and the turn it doesn't take, follow from that.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly Duel _duel = new Duel();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 2f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfBites();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                HeroHealth = Math.Max(0, HeroHealth - 5);
                                Message = "The wolf bites for 5.";
                                _turns.Next();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Pass the turn",
                Prompt = """
                    Write a program with a canvas holding a script `TurnScreen`, a text `Status` and a button `End turn`. TurnScreen has public fields `StatusText` and `EndTurnButton`, which the set-up lines link, and a private TurnLoop of Ayla and Brom. Its Start logs an error and returns if a link is missing; otherwise it adds a listener, `EndTurn`, and shows. EndTurn asks the turn loop to pass the turn on, then shows. Show puts `Round 1: Ayla's turn.` and the like into the status text.

                    Use the helpers AddChild and AddButton from unit 5.9, and this lesson's Playtest, which clicks every second and a half and logs a click on a greyed-out button. Put TurnLoop, as lesson 6.1.2 wrote it, in namespace Emberfall.Rules at the bottom. The playtest clicks End turn three times:

                    ```text
                    Round 1: Ayla's turn.
                    [1] End turn

                    Round 1: Brom's turn.
                    [1] End turn

                    Round 2: Ayla's turn.
                    [1] End turn

                    Round 2: Brom's turn.
                    [1] End turn
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's turn.\n[1] End turn\n\nRound 1: Brom's turn.\n[1] End turn\n\nRound 2: Ayla's turn.\n[1] End turn\n\nRound 2: Brom's turn.\n[1] End turn",
                MustContain = ["EndTurnButton.onClick.AddListener(EndTurn);", "_turns.Next();", "private void Show()", "namespace Emberfall.Rules"],
                MustNotContain = ["Round 1:", "Brom's turn"],
                Hint = "The button's listener does two things: _turns.Next(), then Show(). Show reads the round and whose turn it is from the turn loop.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    TurnScreen screen = canvas.gameObject.AddComponent<TurnScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    Button endTurn = AddButton(canvas.transform, "End turn");
                    screen.EndTurnButton = endTurn;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [endTurn, endTurn, endTurn];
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

                    public class TurnScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public Button? EndTurnButton;

                        private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Brom" });

                        void Start()
                        {
                            if (StatusText == null || EndTurnButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the status text and the button.");
                                return;
                            }

                            EndTurnButton.onClick.AddListener(EndTurn);
                            Show();
                        }

                        private void EndTurn()
                        {
                            _turns.Next();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText != null)
                            {
                                StatusText.text = $"Round {_turns.Round}: {_turns.Current}'s turn.";
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Locked on the wolf's turn",
                Prompt = """
                    Write a program with a canvas holding a script `StrikeScreen`, texts `Status` and `Message`, and a button `Strike`. StrikeScreen has public fields `StatusText`, `MessageText` and `StrikeButton`, linked by the set-up lines; a private TurnLoop of Ayla and the Grey Wolf; and a private string `_message`, starting `Ayla faces the wolf.`.

                    - Strike sets the message to `Ayla strikes.`, passes the turn on, shows, and invokes `WolfTurn` a second later.
                    - WolfTurn sets the message to `The wolf snaps at her.`, passes the turn on, and shows.
                    - Show writes `Round 1: Ayla's turn.` and the like, and the message, and makes the button interactable only when it's Ayla's turn.

                    Use the helpers AddChild and AddButton from unit 5.9, and this lesson's Playtest, which clicks every second and a half and logs a click on a greyed-out button. Put TurnLoop, as lesson 6.1.2 wrote it, in namespace Emberfall.Rules at the bottom. The playtest clicks Strike twice:

                    ```text
                    Round 1: Ayla's turn.
                    Ayla faces the wolf.
                    [1] Strike

                    Round 1: Grey Wolf's turn.
                    Ayla strikes.
                    [-] Strike

                    Round 2: Ayla's turn.
                    The wolf snaps at her.
                    [1] Strike

                    Round 2: Grey Wolf's turn.
                    Ayla strikes.
                    [-] Strike

                    Round 3: Ayla's turn.
                    The wolf snaps at her.
                    [1] Strike
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's turn.\nAyla faces the wolf.\n[1] Strike\n\nRound 1: Grey Wolf's turn.\nAyla strikes.\n[-] Strike\n\nRound 2: Ayla's turn.\nThe wolf snaps at her.\n[1] Strike\n\nRound 2: Grey Wolf's turn.\nAyla strikes.\n[-] Strike\n\nRound 3: Ayla's turn.\nThe wolf snaps at her.\n[1] Strike",
                MustContain = ["StrikeButton.interactable = _turns.Current == \"Ayla\";", "Invoke(nameof(WolfTurn), 1f);", "private void Show()"],
                MustNotContain = ["Round 1:", "[-]"],
                Hint = "Show decides the button from the turn loop: `StrikeButton.interactable = _turns.Current == \"Ayla\";`. Both Strike and WolfTurn end by calling Show.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    StrikeScreen screen = canvas.gameObject.AddComponent<StrikeScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button strike = AddButton(canvas.transform, "Strike");
                    screen.StrikeButton = strike;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [strike, strike];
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

                    public class StrikeScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? StrikeButton;

                        private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        private string _message = "Ayla faces the wolf.";

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || StrikeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the button.");
                                return;
                            }

                            StrikeButton.onClick.AddListener(Strike);
                            Show();
                        }

                        private void Strike()
                        {
                            _message = "Ayla strikes.";
                            _turns.Next();
                            Show();
                            Invoke(nameof(WolfTurn), 1f);
                        }

                        private void WolfTurn()
                        {
                            _message = "The wolf snaps at her.";
                            _turns.Next();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || StrikeButton == null)
                            {
                                return;
                            }

                            StatusText.text = $"Round {_turns.Round}: {_turns.Current}'s turn.";
                            MessageText.text = _message;
                            StrikeButton.interactable = _turns.Current == "Ayla";
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Grey it out",
                Prompt = """
                    In this duel, Attack never greys out: during the wolf's turn it still shows `[1] Attack`. Add one line to Show, so the button is interactable only on Ayla's turn, as the rules say:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    The wolf bites for 5.
                    [1] Attack

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                    Ayla strikes for 8.
                    [-] Attack

                    Round 3: Ayla's turn. Ayla 20, wolf 4.
                    The wolf bites for 5.
                    [1] Attack

                    The wolf falls. Ayla wins.
                    Ayla strikes for 8.
                    [-] Attack
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly Duel _duel = new Duel();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfBites();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                HeroHealth = Math.Max(0, HeroHealth - 5);
                                Message = "The wolf bites for 5.";
                                _turns.Next();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nThe wolf bites for 5.\n[1] Attack\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 4.\nAyla strikes for 8.\n[-] Attack\n\nRound 3: Ayla's turn. Ayla 20, wolf 4.\nThe wolf bites for 5.\n[1] Attack\n\nThe wolf falls. Ayla wins.\nAyla strikes for 8.\n[-] Attack",
                MustContain = ["AttackButton.interactable = _duel.IsHerosTurn;"],
                Hint = "The rules already know whose turn it is: IsHerosTurn. Show sets the button's interactable from it, after the texts.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly Duel _duel = new Duel();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfBites();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                HeroHealth = Math.Max(0, HeroHealth - 5);
                                Message = "The wolf bites for 5.";
                                _turns.Next();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Attack or defend",
                Prompt = """
                    Write the duel with two choices. In namespace Emberfall.Rules, below TurnLoop, `Duel` has the lesson's health, Message, IsOver, IsHerosTurn, Status and Attack, plus a private bool `_guarding` and a method `Defend()`: on Ayla's turn, it sets the guard, says `Ayla raises her shield.` and passes the turn on. WolfBites does 1 while guarding and 5 otherwise, clears the guard, and says `The wolf bites for 5.` or `for 1.`.

                    `DuelScreen` has public fields `StatusText`, `MessageText`, `AttackButton` and `DefendButton`. Both listeners go through one method, `Act(Action choice)`, which calls the choice, shows, and, if the fight isn't over, invokes WolfTurn a second later. Show greys out both buttons when it isn't Ayla's turn. The buttons sit in a row: a game object `Choices` under the canvas, with a HorizontalLayoutGroup, holds them.

                    Use the helpers AddChild and AddButton from unit 5.9, and this lesson's Playtest, which clicks every second and a half and logs a click on a greyed-out button. Put TurnLoop, as lesson 6.1.2 wrote it, in namespace Emberfall.Rules at the bottom. The playtest clicks Attack, Defend, then Attack:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack  [2] Defend

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack  [-] Defend

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    The wolf bites for 5.
                    [1] Attack  [2] Defend

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    Ayla raises her shield.
                    [-] Attack  [-] Defend

                    Round 3: Ayla's turn. Ayla 24, wolf 12.
                    The wolf bites for 1.
                    [1] Attack  [2] Defend

                    Round 3: Grey Wolf's turn. Ayla 24, wolf 4.
                    Ayla strikes for 8.
                    [-] Attack  [-] Defend

                    Round 4: Ayla's turn. Ayla 19, wolf 4.
                    The wolf bites for 5.
                    [1] Attack  [2] Defend
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack  [2] Defend\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack  [-] Defend\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nThe wolf bites for 5.\n[1] Attack  [2] Defend\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nAyla raises her shield.\n[-] Attack  [-] Defend\n\nRound 3: Ayla's turn. Ayla 24, wolf 12.\nThe wolf bites for 1.\n[1] Attack  [2] Defend\n\nRound 3: Grey Wolf's turn. Ayla 24, wolf 4.\nAyla strikes for 8.\n[-] Attack  [-] Defend\n\nRound 4: Ayla's turn. Ayla 19, wolf 4.\nThe wolf bites for 5.\n[1] Attack  [2] Defend",
                MustContain = ["public void Defend()", "private void Act(Action choice)", "() => Act(_duel.Defend)", "DefendButton.interactable = _duel.IsHerosTurn;", "AddChild<HorizontalLayoutGroup>("],
                MustNotContain = ["Round 1:", "bites for 1."],
                Hint = "The listeners are lambdas, `() => Act(_duel.Attack)` and `() => Act(_duel.Defend)`, so one method does the showing and the wolf's turn for both. Act needs no using: Action is in System.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button defend = AddButton(choices, "Defend");
                    screen.AttackButton = attack;
                    screen.DefendButton = defend;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, defend, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? DefendButton;

                        private readonly Duel _duel = new Duel();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfBites();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            DefendButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private bool _guarding;

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                int bite = _guarding ? 1 : 5;
                                _guarding = false;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                Message = $"The wolf bites for {bite}.";
                                _turns.Next();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: two seats",
                Prompt = """
                    Without looking back, write a game for two players on one screen. A canvas holds a script `SeatsScreen`, a text `Status`, and two buttons, `Ayla's move` and `Brom's move`. SeatsScreen has public fields `StatusText`, `AylaButton` and `BromButton`, and a private TurnLoop of Ayla and Brom. Both buttons' listener is one method, `Move`, which passes the turn on and shows. Show writes `Round 1: Ayla's turn.` and the like, and makes each player's button interactable only on that player's turn.

                    Use the helpers AddChild and AddButton from unit 5.9, and this lesson's Playtest, which clicks every second and a half and logs a click on a greyed-out button. Put TurnLoop, as lesson 6.1.2 wrote it, in namespace Emberfall.Rules at the bottom. The playtest clicks Ayla's move, Ayla's move again, Brom's move, then Ayla's move:

                    ```text
                    Round 1: Ayla's turn.
                    [1] Ayla's move
                    [-] Brom's move

                    Round 1: Brom's turn.
                    [-] Ayla's move
                    [1] Brom's move
                    A click on Ayla's move does nothing: it's greyed out.

                    Round 2: Ayla's turn.
                    [1] Ayla's move
                    [-] Brom's move

                    Round 2: Brom's turn.
                    [-] Ayla's move
                    [1] Brom's move
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's turn.\n[1] Ayla's move\n[-] Brom's move\n\nRound 1: Brom's turn.\n[-] Ayla's move\n[1] Brom's move\nA click on Ayla's move does nothing: it's greyed out.\n\nRound 2: Ayla's turn.\n[1] Ayla's move\n[-] Brom's move\n\nRound 2: Brom's turn.\n[-] Ayla's move\n[1] Brom's move",
                MustContain = ["AylaButton.interactable = _turns.Current == \"Ayla\";", "BromButton.interactable = _turns.Current == \"Brom\";", "_turns.Next();"],
                MustNotContain = ["Round 1:", "[-]"],
                Hint = "Each button gets its own interactable line in Show, comparing the turn loop's Current with its player's name.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    SeatsScreen screen = canvas.gameObject.AddComponent<SeatsScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    Button ayla = AddButton(canvas.transform, "Ayla's move");
                    Button brom = AddButton(canvas.transform, "Brom's move");
                    screen.AylaButton = ayla;
                    screen.BromButton = brom;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [ayla, ayla, brom, ayla];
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

                    public class SeatsScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public Button? AylaButton;
                        public Button? BromButton;

                        private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Brom" });

                        void Start()
                        {
                            if (StatusText == null || AylaButton == null || BromButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the status text and both buttons.");
                                return;
                            }

                            AylaButton.onClick.AddListener(Move);
                            BromButton.onClick.AddListener(Move);
                            Show();
                        }

                        private void Move()
                        {
                            _turns.Next();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || AylaButton == null || BromButton == null)
                            {
                                return;
                            }

                            StatusText.text = $"Round {_turns.Round}: {_turns.Current}'s turn.";
                            AylaButton.interactable = _turns.Current == "Ayla";
                            BromButton.interactable = _turns.Current == "Brom";
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One potion",
                Prompt = """
                    Write the duel with a potion. In namespace Emberfall.Rules, below TurnLoop, `Duel` has the lesson's health, Message, IsOver, IsHerosTurn, Status, Attack and WolfBites, plus:

                    - `Potions`, a property starting at 1, with a private set;
                    - `CanDrink`, true only on Ayla's turn while she has a potion;
                    - `Drink()`, which does nothing unless she can drink; otherwise it uses up the potion, heals 10, never above 30, says `Ayla drinks her potion.`, and passes the turn on.

                    `DuelScreen` has public fields `StatusText`, `MessageText`, `AttackButton` and `PotionButton`, and an `Act(Action choice)` method as in the lesson's second example. Show makes Attack interactable on Ayla's turn, and Potion only when the rules say she can drink. The buttons sit in a row under a game object `Choices` with a HorizontalLayoutGroup.

                    Use the helpers AddChild and AddButton from unit 5.9, and this lesson's Playtest, which clicks every second and a half and logs a click on a greyed-out button. Put TurnLoop, as lesson 6.1.2 wrote it, in namespace Emberfall.Rules at the bottom. The playtest clicks Attack, Potion, Attack, Potion:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack  [2] Potion

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack  [-] Potion

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    The wolf bites for 5.
                    [1] Attack  [2] Potion

                    Round 2: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla drinks her potion.
                    [-] Attack  [-] Potion

                    Round 3: Ayla's turn. Ayla 25, wolf 12.
                    The wolf bites for 5.
                    [1] Attack  [-] Potion

                    Round 3: Grey Wolf's turn. Ayla 25, wolf 4.
                    Ayla strikes for 8.
                    [-] Attack  [-] Potion

                    Round 4: Ayla's turn. Ayla 20, wolf 4.
                    The wolf bites for 5.
                    [1] Attack  [-] Potion
                    A click on Potion does nothing: it's greyed out.
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack  [2] Potion\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack  [-] Potion\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nThe wolf bites for 5.\n[1] Attack  [2] Potion\n\nRound 2: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla drinks her potion.\n[-] Attack  [-] Potion\n\nRound 3: Ayla's turn. Ayla 25, wolf 12.\nThe wolf bites for 5.\n[1] Attack  [-] Potion\n\nRound 3: Grey Wolf's turn. Ayla 25, wolf 4.\nAyla strikes for 8.\n[-] Attack  [-] Potion\n\nRound 4: Ayla's turn. Ayla 20, wolf 4.\nThe wolf bites for 5.\n[1] Attack  [-] Potion\nA click on Potion does nothing: it's greyed out.",
                MustContain = ["public bool CanDrink => IsHerosTurn && Potions > 0;", "PotionButton.interactable = _duel.CanDrink;", "Math.Min(30, HeroHealth + 10)", "() => Act(_duel.Drink)"],
                MustNotContain = ["Round 1:", "[-] Potion"],
                Hint = "The potion button asks a question only the rules can answer: is it her turn, and is there a potion left? That's CanDrink, and Show copies it onto the button.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button potion = AddButton(choices, "Potion");
                    screen.AttackButton = attack;
                    screen.PotionButton = potion;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, potion, attack, potion];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? PotionButton;

                        private readonly Duel _duel = new Duel();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || PotionButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            PotionButton.onClick.AddListener(() => Act(_duel.Drink));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfBites();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || PotionButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            PotionButton.interactable = _duel.CanDrink;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public int Potions { get; private set; } = 1;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public bool CanDrink => IsHerosTurn && Potions > 0;

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Drink()
                            {
                                if (!CanDrink)
                                {
                                    return;
                                }

                                Potions--;
                                HeroHealth = Math.Min(30, HeroHealth + 10);
                                Message = "Ayla drinks her potion.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                HeroHealth = Math.Max(0, HeroHealth - 5);
                                Message = "The wolf bites for 5.";
                                _turns.Next();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The pack",
                Prompt = """
                    Write a fight against a pack: Ayla, a Grey Wolf and a Black Wolf, in that order, in one TurnLoop.

                    In namespace Emberfall.Rules, below TurnLoop, `PackFight` has HeroHealth (30), GreyWolfHealth (20), and a Message, starting `Two wolves circle Ayla.`. The fight is over when Ayla or the grey wolf is at 0. IsHerosTurn is true on Ayla's turn while the fight goes on. Status says `Round 1: Ayla's turn. Ayla 30, grey wolf 20.` and the like, or, once it's over, `The grey wolf falls, and the pack runs.` or `Ayla falls.`.

                    - `Attack()`, on Ayla's turn only, takes 8 off the grey wolf, never below 0, says `Ayla strikes the grey wolf for 8.` and passes the turn on.
                    - `WolfBites()`, on a wolf's turn only, bites for 5 if it's the Grey Wolf's turn and 3 if it's the Black Wolf's, never taking Ayla below 0, says `The grey wolf bites for 5.` or `The black wolf bites for 3.`, using ToLower on the wolf's name, and passes the turn on.

                    `PackScreen` has public fields `StatusText`, `MessageText` and `AttackButton`. Attack passes the click on, shows and, if the fight isn't over, invokes `PackTurn` a second later. PackTurn lets one wolf bite and shows; then, if the fight goes on and it still isn't Ayla's turn, it invokes itself a second later for the next wolf. Show greys out Attack whenever it isn't Ayla's turn.

                    Use the helpers AddChild and AddButton from unit 5.9, and this lesson's Playtest, which clicks every second and a half and logs a click on a greyed-out button. Put TurnLoop, as lesson 6.1.2 wrote it, in namespace Emberfall.Rules at the bottom. The playtest clicks Attack three times. The second click comes while the black wolf is still to bite:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, grey wolf 20.
                    Two wolves circle Ayla.
                    [1] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, grey wolf 12.
                    Ayla strikes the grey wolf for 8.
                    [-] Attack

                    Round 1: Black Wolf's turn. Ayla 25, grey wolf 12.
                    The grey wolf bites for 5.
                    [-] Attack
                    A click on Attack does nothing: it's greyed out.

                    Round 2: Ayla's turn. Ayla 22, grey wolf 12.
                    The black wolf bites for 3.
                    [1] Attack

                    Round 2: Grey Wolf's turn. Ayla 22, grey wolf 4.
                    Ayla strikes the grey wolf for 8.
                    [-] Attack

                    Round 2: Black Wolf's turn. Ayla 17, grey wolf 4.
                    The grey wolf bites for 5.
                    [-] Attack

                    Round 3: Ayla's turn. Ayla 14, grey wolf 4.
                    The black wolf bites for 3.
                    [1] Attack
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, grey wolf 20.\nTwo wolves circle Ayla.\n[1] Attack\n\nRound 1: Grey Wolf's turn. Ayla 30, grey wolf 12.\nAyla strikes the grey wolf for 8.\n[-] Attack\n\nRound 1: Black Wolf's turn. Ayla 25, grey wolf 12.\nThe grey wolf bites for 5.\n[-] Attack\nA click on Attack does nothing: it's greyed out.\n\nRound 2: Ayla's turn. Ayla 22, grey wolf 12.\nThe black wolf bites for 3.\n[1] Attack\n\nRound 2: Grey Wolf's turn. Ayla 22, grey wolf 4.\nAyla strikes the grey wolf for 8.\n[-] Attack\n\nRound 2: Black Wolf's turn. Ayla 17, grey wolf 4.\nThe grey wolf bites for 5.\n[-] Attack\n\nRound 3: Ayla's turn. Ayla 14, grey wolf 4.\nThe black wolf bites for 3.\n[1] Attack",
                MustContain = ["Invoke(nameof(PackTurn), 1f);", "_turns.Current.ToLower()", "AttackButton.interactable = _fight.IsHerosTurn;", "new List<string> { \"Ayla\", \"Grey Wolf\", \"Black Wolf\" }"],
                MustNotContain = ["Round 1:", "bites for 5."],
                Hint = "Each wolf's bite is one invoke. After each, PackTurn asks the rules whether it's still a wolf's turn: if it is, it invokes itself again; if not, Ayla's buttons are already back on.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    PackScreen screen = canvas.gameObject.AddComponent<PackScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack, attack];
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

                    public class PackScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly PackFight _fight = new PackFight();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _fight.Attack();
                            Show();
                            if (!_fight.IsOver)
                            {
                                Invoke(nameof(PackTurn), 1f);
                            }
                        }

                        private void PackTurn()
                        {
                            _fight.WolfBites();
                            Show();
                            if (!_fight.IsOver && !_fight.IsHerosTurn)
                            {
                                Invoke(nameof(PackTurn), 1f);
                            }
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _fight.Status;
                            MessageText.text = _fight.Message;
                            AttackButton.interactable = _fight.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class PackFight
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf", "Black Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int GreyWolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "Two wolves circle Ayla.";

                            public bool IsOver => HeroHealth == 0 || GreyWolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (GreyWolfHealth == 0 ? "The grey wolf falls, and the pack runs." : "Ayla falls.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, grey wolf {GreyWolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                GreyWolfHealth = Math.Max(0, GreyWolfHealth - 8);
                                Message = "Ayla strikes the grey wolf for 8.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                int bite = _turns.Current == "Grey Wolf" ? 5 : 3;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                Message = $"The {_turns.Current.ToLower()} bites for {bite}.";
                                _turns.Next();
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
                Id = "6.1.3.pc1",
                Title = "A duel driven by a button",
                Steps = """
                    1. Open Practice. Click Assets/Scripts/Rules, make a MonoBehaviour Script called Duel, and replace everything in it with the first file below. It uses lesson 6.1.2's TurnLoop, which is already in the same folder.
                    2. Click Assets/Scripts/Game, make a MonoBehaviour Script called DuelScreen, and replace everything in it with the second file: the lesson's screen as Unity has it, with private serialized fields. Save both, switch to Unity, and check the Console window has no red errors.
                    3. In Assets/Scenes, make a new scene called Duel, and open it. Choose GameObject > UI (Canvas) > Text - TextMeshPro twice, and rename the texts Status and Message. Give each a Width of 800, and Status a Pos Y of 80, so they don't sit on top of each other.
                    4. Choose GameObject > UI (Canvas) > Button - TextMeshPro, rename it Attack, change its Text (TMP) child to say Attack, and set its Pos Y to -80.
                    5. Click Canvas, add the DuelScreen script to it, and drag Status, Message and Attack onto its three boxes. Save the scene.
                    6. Press Play. Click Attack, and watch the button. While it's faded, click it again. Keep playing until the fight is over, then stop.

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                HeroHealth = Math.Max(0, HeroHealth - 5);
                                Message = "The wolf bites for 5.";
                                _turns.Next();
                            }
                        }
                    }
                    ```

                    ```
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class DuelScreen : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _statusText;
                        [SerializeField] private TextMeshProUGUI _messageText;
                        [SerializeField] private Button _attackButton;

                        private readonly Duel _duel = new Duel();

                        void Start()
                        {
                            if (_statusText == null || _messageText == null || _attackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            _attackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfBites();
                            Show();
                        }

                        private void Show()
                        {
                            if (_statusText == null || _messageText == null || _attackButton == null)
                            {
                                return;
                            }

                            _statusText.text = _duel.Status;
                            _messageText.text = _duel.Message;
                            _attackButton.interactable = _duel.IsHerosTurn;
                        }
                    }
                    ```
                    """,
                Expected = """
                    The Game view first shows `Round 1: Ayla's turn. Ayla 30, wolf 20.`, `A grey wolf blocks the path.` and the Attack button. After a click, the status says it's the Grey Wolf's turn and the button fades for a second; clicking it then does nothing. Then the wolf bites, the status moves on to the next round, and the button comes back. After the third strike, the status says `The wolf falls. Ayla wins.`, and Attack stays faded. The Console window has no errors.
                    """,
                Troubleshooting = """
                    - `Duel is missing a link`: one of DuelScreen's boxes is empty in the Inspector. Drag the right object onto it.
                    - The button never fades: Show is missing its interactable line. Copy the second file again.
                    - The fight never moves on after the first click: WolfTurn isn't being called. Check the name in `nameof(WolfTurn)` matches the method's, and that the line is inside Attack.
                    - `The type or namespace name 'TurnLoop' could not be found`: Practice's Rules folder needs lesson 6.1.2's TurnLoop.cs.
                    - `The type or namespace name 'TMPro' could not be found`, from DuelScreen.cs: Practice's Emberfall.Game needs Unity.TextMeshPro and UnityEngine.UI in its Assembly Definition References, as lesson 5.11.7 added them.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.1.3.d1",
                Prompt = """
                    After the wolf's first bite, the screen still says it's the Grey Wolf's turn, and Attack stays greyed out for good, so the next two clicks do nothing:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack
                    A click on Attack does nothing: it's greyed out.
                    A click on Attack does nothing: it's greyed out.
                    ```

                    The rules are fine: the wolf did bite, and it is Ayla's turn. Fix the screen so it prints the whole fight:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    The wolf bites for 5.
                    [1] Attack

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                    Ayla strikes for 8.
                    [-] Attack

                    Round 3: Ayla's turn. Ayla 20, wolf 4.
                    The wolf bites for 5.
                    [1] Attack

                    The wolf falls. Ayla wins.
                    Ayla strikes for 8.
                    [-] Attack
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly Duel _duel = new Duel();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfBites();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                HeroHealth = Math.Max(0, HeroHealth - 5);
                                Message = "The wolf bites for 5.";
                                _turns.Next();
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nThe wolf bites for 5.\n[1] Attack\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 4.\nAyla strikes for 8.\n[-] Attack\n\nRound 3: Ayla's turn. Ayla 20, wolf 4.\nThe wolf bites for 5.\n[1] Attack\n\nThe wolf falls. Ayla wins.\nAyla strikes for 8.\n[-] Attack",
                Hint = "The rules changed, but nothing redrew the screen. Which method runs after the wolf's turn, and what does every turn end with?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly Duel _duel = new Duel();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfBites();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void WolfBites()
                            {
                                if (IsOver || IsHerosTurn)
                                {
                                    return;
                                }

                                HeroHealth = Math.Max(0, HeroHealth - 5);
                                Message = "The wolf bites for 5.";
                                _turns.Next();
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does setting a button's interactable to false do?",
                null,
                ["It shows the button greyed out, and a real click on it does nothing", "It hides the button", "It removes the button's listeners", "It stops onClick.Invoke() from working in code"],
                0,
                "The button stays where it is, so the player can see it, but Unity ignores clicks. onClick.Invoke() in code isn't stopped: only real clicks are."),
            new QuizQuestion(
                "When should a turn-based screen call its Show method?",
                null,
                ["After every turn: the player's and the enemy's", "Only in Start", "Every frame, in Update", "Only after the player's turn"],
                0,
                "Every turn changes what the rules say. Show redraws the screen from them, so it follows each one."),
            new QuizQuestion(
                "Where does the decision 'may Ayla attack now?' belong?",
                "AttackButton.interactable = _duel.IsHerosTurn;",
                ["In the rules, as IsHerosTurn; the screen only copies it onto the button", "In the button's Inspector", "In the playtest", "In Update, checked every frame"],
                0,
                "The rules know whose turn it is. The humble screen asks them, and shows the answer."),
            new QuizQuestion(
                "Why does the rules' Attack check whose turn it is, when the button is already greyed out?",
                null,
                ["Other things can call Attack, such as a shortcut key or another script, and the turn order must hold anyway", "Because interactable doesn't work in Unity", "To make the button grey", "It doesn't need to: the check can go"],
                0,
                "The button guards one way in. The rules guard them all, so the order of turns can't be broken."),
            new QuizQuestion(
                "Why is the wolf's turn started with Invoke in the screen script, not in the rules?",
                null,
                ["When things happen is Unity's job; the rules only say what a turn does", "Because the rules can't call methods", "Invoke only works in Emberfall.Rules", "So the wolf attacks every frame"],
                0,
                "Timing needs frames and game time, so it lives in the script. The rules stay plain C#, quick to test."),
        ],
        RecapCards =
        [
            new RecapCard("6.1.3.c1", "What three jobs does a turn-based screen script have?", "Pass each click to the rules, show what the rules say after every turn, and grey out the buttons the player can't use now."),
            new RecapCard("6.1.3.c2", "How does a screen grey out Attack on the enemy's turn?", "In Show, called after every turn: AttackButton.interactable = _duel.IsHerosTurn;"),
            new RecapCard("6.1.3.c3", "Does onClick.Invoke() check interactable?", "No. Only a real click does. That's why the rules check whose turn it is too, and why this lesson's playtest checks before it clicks."),
            new RecapCard("6.1.3.c4", "Why must Show run after the enemy's turn as well?", "Otherwise the screen keeps the old health and message, and the player's buttons stay greyed out."),
        ],
    };

    private static LessonContent TheEnemysTurnOneStepAtATime() => new()
    {
        LessonId = "6.1.4",
        Concept = """
            In lesson 6.1.3 the wolf's whole turn happened in one frame: one line, and it was over. A good enemy turn is told, a step at a time: the wolf circles, then lunges, then bites. A coroutine (unit 5.8) is made for that. It shows a step, waits so the player can read it, shows the next, and only when the story's told does the player get their buttons back.

            **Why you'd want it.** Emberfall's combat round ends with the enemy's turn revealing its pattern: what it did, and how. Three short lines, half a second apart, read like a fight. One line that appears at once reads like a sum. And while the wolf is still lunging, the player mustn't be able to attack: the buttons stay locked until the story's over.

            Think of a storyteller who pauses between sentences. The words are already decided; the pauses are what make the listeners lean in.

            **Who does what.** The rules decide everything that happens, all at once: the bite, its damage, and the words that tell it. The screen decides how fast to tell it. In Emberfall.Rules, Duel's `WolfTurn()` takes the whole turn and gives back its steps:

            ```
            public List<string> WolfTurn()
            {
                List<string> steps = new List<string>();
                if (IsOver || IsHerosTurn)
                {
                    return steps;
                }

                int bite = _bites[_bitesTaken % _bites.Count];
                _bitesTaken++;
                HeroHealth = Math.Max(0, HeroHealth - bite);
                steps.Add("The wolf circles, growling.");
                steps.Add("It lunges for Ayla's arm!");
                steps.Add($"Its teeth find her: {bite} damage.");
                Message = steps[steps.Count - 1];
                _turns.Next();
                return steps;
            }
            ```

            The bite comes from a list of rolls, `_bites`, used in order and round again with % (lesson 1.10.1). Real dice come in unit 6.2; a fixed list makes every run, and every test, the same.

            **The coroutine.** DuelScreen's Attack starts it, with `StartCoroutine(TellWolfTurn())`, once Ayla's turn is shown:

            ```
            private IEnumerator TellWolfTurn()
            {
                foreach (string step in _duel.WolfTurn())
                {
                    yield return new WaitForSeconds(0.5f);
                    if (MessageText != null)
                    {
                        MessageText.text = step;
                    }
                }

                Show();
            }
            ```

            Example 1 has the whole program. Its first round prints:

            ```text
            Round 1: Ayla's turn. Ayla 30, wolf 20.
            A grey wolf blocks the path.
            [1] Attack

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            Ayla strikes for 8.
            [-] Attack

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            The wolf circles, growling.
            [-] Attack

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            It lunges for Ayla's arm!
            [-] Attack

            Round 2: Ayla's turn. Ayla 25, wolf 12.
            Its teeth find her: 5 damage.
            [1] Attack
            ```

            **Piece by piece:**

            - `_duel.WolfTurn()` runs once, as the foreach starts. By then the rules have done the whole turn: Ayla has lost 5 health, and it's her turn again.
            - The screen doesn't redraw from the rules yet. For each step, it waits half a second, then shows that step in the message text, and nothing else. The status line still says it's the Grey Wolf's turn, and Attack stays greyed out, as the last Show left it.
            - When the story's told, Show redraws everything from the rules: the new round, the health, and Attack back on. That's the lock: the screen catches up with the rules only at the end.

            **The rules:**

            1. The rules take the enemy's whole turn at once, and give back its steps, in words.
            2. A coroutine tells the steps, waiting between them so the player can read each one.
            3. Only change the message while telling. Redraw from the rules with Show once the story's told.
            4. The player's buttons stay greyed out until then.

            **Common mistakes:**

            - Calling Show before the story's told. The rules have already moved on, so the screen jumps to Ayla's turn, with the bite already taken, and Attack lights up while the wolf is still circling.
            - Forgetting the yield return in the loop. All three steps are set in one frame, and the screen is drawn once, at its end: the player only ever sees the last one.
            - Applying the damage in the screen, step by step. Then the rules and the screen disagree about Ayla's health, and no test sees the screen's sum.
            - Random numbers in the rules before unit 6.2. A fixed list of rolls makes the fight the same every run, so it can be checked.
            """,
        UnderTheHood = """
            **Resolve, then tell.** Most turn-based games work out a turn first and show it afterwards. The rules stay simple, since a turn is a single call; tests check a turn with one line; and the telling can be as slow, as fast or as skippable as the player likes, without changing what happened.

            **Why the buttons stay locked.** Show is the only thing that sets the buttons, and it runs after Ayla's turn, when the rules say it's the wolf's, and again after the story, when the rules say it's Ayla's. In between, nothing redraws the screen, so the buttons keep the state Ayla's turn left them in: greyed out.

            **One coroutine at a time.** Attack can only start a telling on Ayla's turn, and Attack is greyed out until the telling ends, so two tellings never run at once. A shortcut key that pressed Attack without checking interactable could break that, which is why lesson 5.9.8's shortcuts check it.

            **On your phone.** Each step waits half a second of game time, so a step that starts on the frame of a click at 2 seconds shows at 2.5, 3.0 and 3.5. The canvas is printed at the end of each frame it changed, so every step is a print of its own.
            """,
        Examples =
        [
            new WorkedExample(
                "The wolf's turn, told",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;
                using Emberfall.Rules;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                Button attack = AddButton(canvas.transform, "Attack");
                screen.AttackButton = attack;
                new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack];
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

                public class DuelScreen : MonoBehaviour
                {
                    public TextMeshProUGUI? StatusText;
                    public TextMeshProUGUI? MessageText;
                    public Button? AttackButton;

                    private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                    void Start()
                    {
                        if (StatusText == null || MessageText == null || AttackButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                            return;
                        }

                        AttackButton.onClick.AddListener(Attack);
                        Show();
                    }

                    private void Attack()
                    {
                        _duel.Attack();
                        Show();
                        if (!_duel.IsOver)
                        {
                            StartCoroutine(TellWolfTurn());
                        }
                    }

                    private IEnumerator TellWolfTurn()
                    {
                        foreach (string step in _duel.WolfTurn())
                        {
                            yield return new WaitForSeconds(0.5f);
                            if (MessageText != null)
                            {
                                MessageText.text = step;
                            }
                        }

                        Show();
                    }

                    private void Show()
                    {
                        if (StatusText == null || MessageText == null || AttackButton == null)
                        {
                            return;
                        }

                        StatusText.text = _duel.Status;
                        MessageText.text = _duel.Message;
                        AttackButton.interactable = _duel.IsHerosTurn;
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Clicks = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Clicks)
                        {
                            yield return new WaitForSeconds(2f);
                            if (button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                            else
                            {
                                Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                            }
                        }
                    }
                }

                namespace Emberfall.Rules
                {
                    public class TurnLoop
                    {
                        private readonly List<string> _fighters;
                        private int _index;

                        public TurnLoop(List<string> fighters)
                        {
                            if (fighters.Count == 0)
                            {
                                throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                            }

                            _fighters = new List<string>(fighters);
                            Round = 1;
                        }

                        public int Round { get; private set; }

                        public string Current => _fighters[_index];

                        public void Next()
                        {
                            _index++;
                            if (_index == _fighters.Count)
                            {
                                _index = 0;
                                Round++;
                            }
                        }
                    }

                    public class Duel
                    {
                        private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        private readonly List<int> _bites;
                        private int _bitesTaken;

                        public Duel(List<int> bites)
                        {
                            if (bites.Count == 0)
                            {
                                throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                            }

                            _bites = new List<int>(bites);
                        }

                        public int HeroHealth { get; private set; } = 30;

                        public int WolfHealth { get; private set; } = 20;

                        public string Message { get; private set; } = "A grey wolf blocks the path.";

                        public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                        public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                        public string Status => IsOver
                            ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                            : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                        public void Attack()
                        {
                            if (!IsHerosTurn)
                            {
                                return;
                            }

                            WolfHealth = Math.Max(0, WolfHealth - 8);
                            Message = "Ayla strikes for 8.";
                            _turns.Next();
                        }

                        public List<string> WolfTurn()
                        {
                            List<string> steps = new List<string>();
                            if (IsOver || IsHerosTurn)
                            {
                                return steps;
                            }

                            int bite = _bites[_bitesTaken % _bites.Count];
                            _bitesTaken++;
                            HeroHealth = Math.Max(0, HeroHealth - bite);
                            steps.Add("The wolf circles, growling.");
                            steps.Add("It lunges for Ayla's arm!");
                            steps.Add($"Its teeth find her: {bite} damage.");
                            Message = steps[steps.Count - 1];
                            _turns.Next();
                            return steps;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Round 1: Ayla's turn. Ayla 30, wolf 20.
                A grey wolf blocks the path.
                [1] Attack

                Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                Ayla strikes for 8.
                [-] Attack

                Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                The wolf circles, growling.
                [-] Attack

                Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                It lunges for Ayla's arm!
                [-] Attack

                Round 2: Ayla's turn. Ayla 25, wolf 12.
                Its teeth find her: 5 damage.
                [1] Attack

                Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                Ayla strikes for 8.
                [-] Attack

                Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                The wolf circles, growling.
                [-] Attack

                Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                It lunges for Ayla's arm!
                [-] Attack

                Round 3: Ayla's turn. Ayla 22, wolf 4.
                Its teeth find her: 3 damage.
                [1] Attack
                ```

                The playtest clicks every 2 seconds, which leaves the wolf time to finish. Each click is Ayla's turn and one print; then the wolf's three steps come half a second apart, each a print of its own. Throughout the story, the status line and the greyed-out Attack stay as Ayla's turn left them. With the last step, Show catches up: the new round, Ayla's health, and Attack back on.

                The second bite is 3, the next roll in the list. A third would be 6, and a fourth 5 again.

                **Try this:** make the playtest click every second instead. Its second click lands during the wolf's story, and logs that Attack is greyed out.
                """),
            new WorkedExample(
                "The wolf's turn on a clock",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Emberfall.Rules;

                new GameObject("Grey Wolf").AddComponent<WolfTurnTeller>();
                Application.Run();

                public class WolfTurnTeller : MonoBehaviour
                {
                    private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                    IEnumerator Start()
                    {
                        _duel.Attack();
                        Debug.Log($"{Time.time:F1}s: {_duel.Message}");
                        foreach (string step in _duel.WolfTurn())
                        {
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"{Time.time:F1}s: {step}");
                        }

                        Debug.Log($"{Time.time:F1}s: {_duel.Status}");
                    }
                }

                namespace Emberfall.Rules
                {
                    public class TurnLoop
                    {
                        private readonly List<string> _fighters;
                        private int _index;

                        public TurnLoop(List<string> fighters)
                        {
                            if (fighters.Count == 0)
                            {
                                throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                            }

                            _fighters = new List<string>(fighters);
                            Round = 1;
                        }

                        public int Round { get; private set; }

                        public string Current => _fighters[_index];

                        public void Next()
                        {
                            _index++;
                            if (_index == _fighters.Count)
                            {
                                _index = 0;
                                Round++;
                            }
                        }
                    }

                    public class Duel
                    {
                        private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        private readonly List<int> _bites;
                        private int _bitesTaken;

                        public Duel(List<int> bites)
                        {
                            if (bites.Count == 0)
                            {
                                throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                            }

                            _bites = new List<int>(bites);
                        }

                        public int HeroHealth { get; private set; } = 30;

                        public int WolfHealth { get; private set; } = 20;

                        public string Message { get; private set; } = "A grey wolf blocks the path.";

                        public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                        public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                        public string Status => IsOver
                            ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                            : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                        public void Attack()
                        {
                            if (!IsHerosTurn)
                            {
                                return;
                            }

                            WolfHealth = Math.Max(0, WolfHealth - 8);
                            Message = "Ayla strikes for 8.";
                            _turns.Next();
                        }

                        public List<string> WolfTurn()
                        {
                            List<string> steps = new List<string>();
                            if (IsOver || IsHerosTurn)
                            {
                                return steps;
                            }

                            int bite = _bites[_bitesTaken % _bites.Count];
                            _bitesTaken++;
                            HeroHealth = Math.Max(0, HeroHealth - bite);
                            steps.Add("The wolf circles, growling.");
                            steps.Add("It lunges for Ayla's arm!");
                            steps.Add($"Its teeth find her: {bite} damage.");
                            Message = steps[steps.Count - 1];
                            _turns.Next();
                            return steps;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                0.0s: Ayla strikes for 8.
                1.0s: The wolf circles, growling.
                2.0s: It lunges for Ayla's arm!
                3.0s: Its teeth find her: 5 damage.
                3.0s: Round 2: Ayla's turn. Ayla 25, wolf 12.
                ```

                The same rules, told in the Console window, with the time on every line. Ayla's strike is instant. Then the coroutine waits a second before each of the wolf's steps, and once they're told, logs the status, which the rules changed at 0.0s but the story only reaches at 3.0s.

                **Try this:** log `_duel.Status` straight after `_duel.Attack();` too. It says it's the Grey Wolf's turn; logged after the WolfTurn call, it would already say Ayla's.
                """),
            new WorkedExample(
                "The wolf's turn, tested",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class DuelTests
                {
                    private Duel _duel = null!;

                    [SetUp]
                    public void MeetTheWolf()
                    {
                        _duel = new Duel(new List<int> { 5, 3, 6 });
                    }

                    [Test]
                    public void The_wolfs_turn_is_told_in_three_steps()
                    {
                        _duel.Attack();

                        List<string> steps = _duel.WolfTurn();

                        Assert.That(steps.Count, Is.EqualTo(3));
                        Assert.That(steps[2], Is.EqualTo("Its teeth find her: 5 damage."));
                    }

                    [Test]
                    public void Bites_come_from_the_list_in_order()
                    {
                        _duel.Attack();
                        _duel.WolfTurn();
                        _duel.Attack();
                        _duel.WolfTurn();

                        Assert.That(_duel.HeroHealth, Is.EqualTo(22));
                    }

                    [Test]
                    public void After_the_wolfs_turn_it_is_Aylas_again()
                    {
                        _duel.Attack();
                        _duel.WolfTurn();

                        Assert.That(_duel.IsHerosTurn, Is.True);
                    }

                    [Test]
                    public void The_wolf_cannot_act_on_Aylas_turn()
                    {
                        List<string> steps = _duel.WolfTurn();

                        Assert.That(steps.Count, Is.EqualTo(0));
                        Assert.That(_duel.HeroHealth, Is.EqualTo(30));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class TurnLoop
                    {
                        private readonly List<string> _fighters;
                        private int _index;

                        public TurnLoop(List<string> fighters)
                        {
                            if (fighters.Count == 0)
                            {
                                throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                            }

                            _fighters = new List<string>(fighters);
                            Round = 1;
                        }

                        public int Round { get; private set; }

                        public string Current => _fighters[_index];

                        public void Next()
                        {
                            _index++;
                            if (_index == _fighters.Count)
                            {
                                _index = 0;
                                Round++;
                            }
                        }
                    }

                    public class Duel
                    {
                        private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        private readonly List<int> _bites;
                        private int _bitesTaken;

                        public Duel(List<int> bites)
                        {
                            if (bites.Count == 0)
                            {
                                throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                            }

                            _bites = new List<int>(bites);
                        }

                        public int HeroHealth { get; private set; } = 30;

                        public int WolfHealth { get; private set; } = 20;

                        public string Message { get; private set; } = "A grey wolf blocks the path.";

                        public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                        public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                        public string Status => IsOver
                            ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                            : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                        public void Attack()
                        {
                            if (!IsHerosTurn)
                            {
                                return;
                            }

                            WolfHealth = Math.Max(0, WolfHealth - 8);
                            Message = "Ayla strikes for 8.";
                            _turns.Next();
                        }

                        public List<string> WolfTurn()
                        {
                            List<string> steps = new List<string>();
                            if (IsOver || IsHerosTurn)
                            {
                                return steps;
                            }

                            int bite = _bites[_bitesTaken % _bites.Count];
                            _bitesTaken++;
                            HeroHealth = Math.Max(0, HeroHealth - bite);
                            steps.Add("The wolf circles, growling.");
                            steps.Add("It lunges for Ayla's arm!");
                            steps.Add($"Its teeth find her: {bite} damage.");
                            Message = steps[steps.Count - 1];
                            _turns.Next();
                            return steps;
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: DuelTests.The_wolfs_turn_is_told_in_three_steps
                Passed: DuelTests.Bites_come_from_the_list_in_order
                Passed: DuelTests.After_the_wolfs_turn_it_is_Aylas_again
                Passed: DuelTests.The_wolf_cannot_act_on_Aylas_turn
                ```

                Because the rules take the whole turn in one call, testing it needs no frames, no waiting and no screen: these are Edit mode tests. They check the story's length and its last line, that the rolls are used in order (5, then 3: 30 minus 8), that the turn passes back to Ayla, and that the wolf can't act on her turn.

                **Try this:** change the list in SetUp to `{ 6 }`. Only the tests that know the bites fail: the first, which expects a bite of 5, and the second, which expects 22 health.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                private IEnumerator TellWolfTurn()
                {
                    foreach (string step in _duel.WolfTurn())
                    {
                        yield return new WaitForSeconds(0.5f);
                        if (MessageText != null)
                        {
                            MessageText.text = step;
                        }
                    }

                    Show();
                }

                // Ayla's click starts it at 2.0 seconds.
                """,
                "At what time does the bite's line, the third step, appear?",
                ["2.5 + 0.5 + 0.5: at 3.5 seconds", "At 2.0 seconds, with the click", "At 2.5 seconds", "At 3.0 seconds"],
                0,
                "Each step waits half a second before it's shown: 2.5, 3.0, then 3.5."),
            new PredictQuestion(
                """
                private IEnumerator TellWolfTurn()
                {
                    foreach (string step in _duel.WolfTurn())
                    {
                        if (MessageText != null)
                        {
                            MessageText.text = step;
                        }
                    }

                    Show();
                    yield break;
                }
                """,
                "There's no wait in the loop. What does the player see?",
                ["Only the last step: all three are set in one frame, and the screen is drawn once at its end", "All three steps, half a second apart", "The first step only", "Nothing: a coroutine needs a yield return null"],
                0,
                "Without a yield return inside the loop, the steps all happen in the same frame. The screen only shows what the text says when the frame is drawn."),
            new PredictQuestion(
                """
                private void Attack()
                {
                    _duel.Attack();
                    Show();
                    if (!_duel.IsOver)
                    {
                        StartCoroutine(TellWolfTurn());
                    }
                }

                // During the wolf's three steps, the rules' IsHerosTurn is already true.
                """,
                "So why is Attack greyed out while the steps are told?",
                ["Show last ran after Ayla's strike, on the wolf's turn, and nothing redraws the buttons until the story ends", "Unity locks every button while a coroutine runs", "The rules' Attack is greyed out", "Because StartCoroutine sets interactable to false"],
                0,
                "The buttons only change when Show runs. The screen redraws from the rules once, at the end of the story."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.1.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Half a second a step",
                Prompt = """
                    This is the lesson's wolf's turn on a clock. Make the coroutine wait half a second before each step instead of a second:

                    ```text
                    0.0s: Ayla strikes for 8.
                    0.5s: The wolf circles, growling.
                    1.0s: It lunges for Ayla's arm!
                    1.5s: Its teeth find her: 5 damage.
                    1.5s: Round 2: Ayla's turn. Ayla 25, wolf 12.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Grey Wolf").AddComponent<WolfTurnTeller>();
                    Application.Run();

                    public class WolfTurnTeller : MonoBehaviour
                    {
                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        IEnumerator Start()
                        {
                            _duel.Attack();
                            Debug.Log($"{Time.time:F1}s: {_duel.Message}");
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"{Time.time:F1}s: {step}");
                            }

                            Debug.Log($"{Time.time:F1}s: {_duel.Status}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: Ayla strikes for 8.\n0.5s: The wolf circles, growling.\n1.0s: It lunges for Ayla's arm!\n1.5s: Its teeth find her: 5 damage.\n1.5s: Round 2: Ayla's turn. Ayla 25, wolf 12.",
                MustContain = ["new WaitForSeconds(0.5f)"],
                MustNotContain = ["0.5s", "1.5s"],
                Hint = "The rules don't change: the words and the damage are the same. Only the pause, which is the script's to decide.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Grey Wolf").AddComponent<WolfTurnTeller>();
                    Application.Run();

                    public class WolfTurnTeller : MonoBehaviour
                    {
                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        IEnumerator Start()
                        {
                            _duel.Attack();
                            Debug.Log($"{Time.time:F1}s: {_duel.Message}");
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(0.5f);
                                Debug.Log($"{Time.time:F1}s: {step}");
                            }

                            Debug.Log($"{Time.time:F1}s: {_duel.Status}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The rat's turn",
                Prompt = """
                    Write the rules, in `namespace Emberfall.Rules`: a class `Rat` with a `HeroHealth` property starting at 20, with a private set, and a method `List<string> TakeTurn()` that takes 2 off Ayla's health, never below 0, and gives back the turn's three steps: `The rat sniffs the air.`, `It darts at Ayla's ankle.` and `Its teeth nip her: 2 damage.`.

                    Then a game object called `Cellar Rat` holding a script `RatTurn`, with a private Rat. Its `IEnumerator Start()` logs that it's the rat's turn, tells the steps with foreach, waiting a second before each, and then logs Ayla's health. Every line has the time from `Time.time`, to one decimal place:

                    ```text
                    0.0s: the rat's turn.
                    1.0s: The rat sniffs the air.
                    2.0s: It darts at Ayla's ankle.
                    3.0s: Its teeth nip her: 2 damage.
                    3.0s: Ayla has 18 health.
                    ```
                    """,
                ExpectedOutput = "0.0s: the rat's turn.\n1.0s: The rat sniffs the air.\n2.0s: It darts at Ayla's ankle.\n3.0s: Its teeth nip her: 2 damage.\n3.0s: Ayla has 18 health.",
                MustContain = ["public List<string> TakeTurn()", "foreach (string step in _rat.TakeTurn())", "new WaitForSeconds(1f)", "namespace Emberfall.Rules"],
                MustNotContain = ["18", "1.0s"],
                Hint = "The rules give back the whole story at once, and Start pulls it a step at a time: wait, then log, inside the foreach.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Cellar Rat").AddComponent<RatTurn>();
                    Application.Run();

                    public class RatTurn : MonoBehaviour
                    {
                        private readonly Rat _rat = new Rat();

                        IEnumerator Start()
                        {
                            Debug.Log($"{Time.time:F1}s: the rat's turn.");
                            foreach (string step in _rat.TakeTurn())
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"{Time.time:F1}s: {step}");
                            }

                            Debug.Log($"{Time.time:F1}s: Ayla has {_rat.HeroHealth} health.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Rat
                        {
                            public int HeroHealth { get; private set; } = 20;

                            public List<string> TakeTurn()
                            {
                                HeroHealth = Math.Max(0, HeroHealth - 2);
                                return new List<string> { "The rat sniffs the air.", "It darts at Ayla's ankle.", "Its teeth nip her: 2 damage." };
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.4.e3",
                Tier = ExerciseTier.Core,
                Title = "A list of rolls",
                Prompt = """
                    Write a `Rat` in `namespace Emberfall.Rules` whose bites come from a list of rolls. Its constructor takes a `List<int>` of bites, throws an ArgumentException if it's empty, and keeps a copy. HeroHealth starts at 20. `TakeTurn()` uses the next roll, going round the list again with %, takes it off Ayla's health, never below 0, and gives back two steps: `The rat darts at Ayla's ankle.` and `Its teeth nip her: 2 damage.`, with the roll's number.

                    Above it, with `using Emberfall.Rules;` and no engine, make a rat with the rolls 2, 1 and 3, and print the last step of four turns, with Ayla's health:

                    ```text
                    Turn 1: Its teeth nip her: 2 damage. Ayla has 18 health.
                    Turn 2: Its teeth nip her: 1 damage. Ayla has 17 health.
                    Turn 3: Its teeth nip her: 3 damage. Ayla has 14 health.
                    Turn 4: Its teeth nip her: 2 damage. Ayla has 12 health.
                    ```
                    """,
                ExpectedOutput = "Turn 1: Its teeth nip her: 2 damage. Ayla has 18 health.\nTurn 2: Its teeth nip her: 1 damage. Ayla has 17 health.\nTurn 3: Its teeth nip her: 3 damage. Ayla has 14 health.\nTurn 4: Its teeth nip her: 2 damage. Ayla has 12 health.",
                MustContain = ["% _bites.Count", "new List<int> { 2, 1, 3 }", "new List<int>(bites)"],
                MustNotContain = ["Sharpen.Engine", "18 health"],
                Hint = "Keep a count of the bites taken. The roll is `_bites[_bitesTaken % _bites.Count]`, so the fourth bite is the first roll again.",
                Solution = """
                    using Emberfall.Rules;

                    Rat rat = new Rat(new List<int> { 2, 1, 3 });
                    for (int turn = 1; turn <= 4; turn++)
                    {
                        List<string> steps = rat.TakeTurn();
                        Console.WriteLine($"Turn {turn}: {steps[steps.Count - 1]} Ayla has {rat.HeroHealth} health.");
                    }

                    namespace Emberfall.Rules
                    {
                        public class Rat
                        {
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Rat(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The rat needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 20;

                            public List<string> TakeTurn()
                            {
                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                return new List<string> { "The rat darts at Ayla's ankle.", $"Its teeth nip her: {bite} damage." };
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Two rounds on the clock",
                Prompt = """
                    This is the lesson's wolf's turn on a clock, which tells one round. Put Start's lines in a for loop, so it tells two rounds, one after the other. The second bite is the next roll in the list:

                    ```text
                    0.0s: Ayla strikes for 8.
                    1.0s: The wolf circles, growling.
                    2.0s: It lunges for Ayla's arm!
                    3.0s: Its teeth find her: 5 damage.
                    3.0s: Round 2: Ayla's turn. Ayla 25, wolf 12.
                    3.0s: Ayla strikes for 8.
                    4.0s: The wolf circles, growling.
                    5.0s: It lunges for Ayla's arm!
                    6.0s: Its teeth find her: 3 damage.
                    6.0s: Round 3: Ayla's turn. Ayla 22, wolf 4.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Grey Wolf").AddComponent<WolfTurnTeller>();
                    Application.Run();

                    public class WolfTurnTeller : MonoBehaviour
                    {
                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        IEnumerator Start()
                        {
                            _duel.Attack();
                            Debug.Log($"{Time.time:F1}s: {_duel.Message}");
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"{Time.time:F1}s: {step}");
                            }

                            Debug.Log($"{Time.time:F1}s: {_duel.Status}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: Ayla strikes for 8.\n1.0s: The wolf circles, growling.\n2.0s: It lunges for Ayla's arm!\n3.0s: Its teeth find her: 5 damage.\n3.0s: Round 2: Ayla's turn. Ayla 25, wolf 12.\n3.0s: Ayla strikes for 8.\n4.0s: The wolf circles, growling.\n5.0s: It lunges for Ayla's arm!\n6.0s: Its teeth find her: 3 damage.\n6.0s: Round 3: Ayla's turn. Ayla 22, wolf 4.",
                MustContain = ["for (int round = 1; round <= 2; round++)"],
                MustNotContain = ["3.0s", "Round 3:"],
                Hint = "Everything in Start, from the Attack to the status line, goes inside the loop. A coroutine can wait inside a loop inside a loop.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Grey Wolf").AddComponent<WolfTurnTeller>();
                    Application.Run();

                    public class WolfTurnTeller : MonoBehaviour
                    {
                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        IEnumerator Start()
                        {
                            for (int round = 1; round <= 2; round++)
                            {
                                _duel.Attack();
                                Debug.Log($"{Time.time:F1}s: {_duel.Message}");
                                foreach (string step in _duel.WolfTurn())
                                {
                                    yield return new WaitForSeconds(1f);
                                    Debug.Log($"{Time.time:F1}s: {step}");
                                }

                                Debug.Log($"{Time.time:F1}s: {_duel.Status}");
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Defend, then strike",
                Prompt = """
                    Write the duel with Defend, told a step at a time. In namespace Emberfall.Rules, `Duel` is the lesson's, with a private bool `_guarding` and a `Defend()` as in lesson 6.1.3. WolfTurn takes the next roll as always, but the bite is 1 while Ayla's guarding, and its last step says so: `Her shield takes the bite: 1 damage.` instead of `Its teeth find her: ...`. Then it clears the guard.

                    `DuelScreen` has public fields `StatusText`, `MessageText`, `AttackButton` and `DefendButton`, with rolls 5, 3 and 6. Both listeners go through `Act(Action choice)`, which calls the choice, shows, and, if the fight goes on, starts the coroutine `TellWolfTurn`. It tells each step after half a second, then shows. Show greys out both buttons when it isn't Ayla's turn. The buttons sit in a row under a game object `Choices` with a HorizontalLayoutGroup.

                    Use the helpers AddChild and AddButton from unit 5.9, TurnLoop from lesson 6.1.2 in namespace Emberfall.Rules, and lesson 6.1.3's Playtest, with its wait changed to 2 seconds, so the wolf has time to finish. The playtest clicks Defend, then Attack:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack  [2] Defend

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 20.
                    Ayla raises her shield.
                    [-] Attack  [-] Defend

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 20.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 20.
                    It lunges for Ayla's arm!
                    [-] Attack  [-] Defend

                    Round 2: Ayla's turn. Ayla 29, wolf 20.
                    Her shield takes the bite: 1 damage.
                    [1] Attack  [2] Defend

                    Round 2: Grey Wolf's turn. Ayla 29, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack  [-] Defend

                    Round 2: Grey Wolf's turn. Ayla 29, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend

                    Round 2: Grey Wolf's turn. Ayla 29, wolf 12.
                    It lunges for Ayla's arm!
                    [-] Attack  [-] Defend

                    Round 3: Ayla's turn. Ayla 26, wolf 12.
                    Its teeth find her: 3 damage.
                    [1] Attack  [2] Defend
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack  [2] Defend\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 20.\nAyla raises her shield.\n[-] Attack  [-] Defend\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 20.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 20.\nIt lunges for Ayla's arm!\n[-] Attack  [-] Defend\n\nRound 2: Ayla's turn. Ayla 29, wolf 20.\nHer shield takes the bite: 1 damage.\n[1] Attack  [2] Defend\n\nRound 2: Grey Wolf's turn. Ayla 29, wolf 12.\nAyla strikes for 8.\n[-] Attack  [-] Defend\n\nRound 2: Grey Wolf's turn. Ayla 29, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n\nRound 2: Grey Wolf's turn. Ayla 29, wolf 12.\nIt lunges for Ayla's arm!\n[-] Attack  [-] Defend\n\nRound 3: Ayla's turn. Ayla 26, wolf 12.\nIts teeth find her: 3 damage.\n[1] Attack  [2] Defend",
                MustContain = ["public void Defend()", "Her shield takes the bite: {bite} damage.", "StartCoroutine(TellWolfTurn());", "private void Act(Action choice)", "new WaitForSeconds(0.5f)"],
                MustNotContain = ["Round 1:", "1 damage."],
                Hint = "Work out the bite before the steps, and use `_guarding` to choose the last step's words before you clear it.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button defend = AddButton(choices, "Defend");
                    screen.AttackButton = attack;
                    screen.DefendButton = defend;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [defend, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? DefendButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(0.5f);
                                if (MessageText != null)
                                {
                                    MessageText.text = step;
                                }
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            DefendButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(2f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the bat",
                Prompt = """
                    Without looking back, write a `Bat` in `namespace Emberfall.Rules`, with HeroHealth starting at 20, whose `TakeTurn()` takes 1 off and gives back three steps: `A bat drops from the rafters.`, `It swoops at Ayla's face.` and `Its claws catch her cheek: 1 damage.`. Then a game object called `Bat` holding a script `BatTurn`, whose `IEnumerator Start()` tells the steps half a second apart, then logs Ayla's health, each line with the time to one decimal place:

                    ```text
                    0.5s: A bat drops from the rafters.
                    1.0s: It swoops at Ayla's face.
                    1.5s: Its claws catch her cheek: 1 damage.
                    1.5s: Ayla has 19 health.
                    ```
                    """,
                ExpectedOutput = "0.5s: A bat drops from the rafters.\n1.0s: It swoops at Ayla's face.\n1.5s: Its claws catch her cheek: 1 damage.\n1.5s: Ayla has 19 health.",
                MustContain = ["public List<string> TakeTurn()", "new WaitForSeconds(0.5f)", "{Time.time:F1}"],
                MustNotContain = ["0.5s", "19"],
                Hint = "Rules first: one method that changes the health and gives back the words. Then the coroutine: foreach, wait, log.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Bat").AddComponent<BatTurn>();
                    Application.Run();

                    public class BatTurn : MonoBehaviour
                    {
                        private readonly Bat _bat = new Bat();

                        IEnumerator Start()
                        {
                            foreach (string step in _bat.TakeTurn())
                            {
                                yield return new WaitForSeconds(0.5f);
                                Debug.Log($"{Time.time:F1}s: {step}");
                            }

                            Debug.Log($"{Time.time:F1}s: Ayla has {_bat.HeroHealth} health.");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class Bat
                        {
                            public int HeroHealth { get; private set; } = 20;

                            public List<string> TakeTurn()
                            {
                                HeroHealth = Math.Max(0, HeroHealth - 1);
                                return new List<string> { "A bat drops from the rafters.", "It swoops at Ayla's face.", "Its claws catch her cheek: 1 damage." };
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A pause before the bite",
                Prompt = """
                    Pacing is the script's to decide. Change the wolf's turn on a clock so the coroutine waits half a second before each step, except the last, the bite, which it waits a second and a half for. Keep the steps in a `List<string> steps`, and use a for loop over their indexes, working out each `float pause` with ?:.

                    ```text
                    0.0s: Ayla strikes for 8.
                    0.5s: The wolf circles, growling.
                    1.0s: It lunges for Ayla's arm!
                    2.5s: Its teeth find her: 5 damage.
                    2.5s: Round 2: Ayla's turn. Ayla 25, wolf 12.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Grey Wolf").AddComponent<WolfTurnTeller>();
                    Application.Run();

                    public class WolfTurnTeller : MonoBehaviour
                    {
                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        IEnumerator Start()
                        {
                            _duel.Attack();
                            Debug.Log($"{Time.time:F1}s: {_duel.Message}");
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"{Time.time:F1}s: {step}");
                            }

                            Debug.Log($"{Time.time:F1}s: {_duel.Status}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "0.0s: Ayla strikes for 8.\n0.5s: The wolf circles, growling.\n1.0s: It lunges for Ayla's arm!\n2.5s: Its teeth find her: 5 damage.\n2.5s: Round 2: Ayla's turn. Ayla 25, wolf 12.",
                MustContain = ["for (int i = 0; i < steps.Count; i++)", "float pause = ", "yield return new WaitForSeconds(pause);"],
                MustNotContain = ["2.5s"],
                Hint = "The last step's index is `steps.Count - 1`. The pause is chosen before the wait, inside the loop.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Grey Wolf").AddComponent<WolfTurnTeller>();
                    Application.Run();

                    public class WolfTurnTeller : MonoBehaviour
                    {
                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        IEnumerator Start()
                        {
                            _duel.Attack();
                            Debug.Log($"{Time.time:F1}s: {_duel.Message}");
                            List<string> steps = _duel.WolfTurn();
                            for (int i = 0; i < steps.Count; i++)
                            {
                                float pause = i == steps.Count - 1 ? 1.5f : 0.5f;
                                yield return new WaitForSeconds(pause);
                                Debug.Log($"{Time.time:F1}s: {steps[i]}");
                            }

                            Debug.Log($"{Time.time:F1}s: {_duel.Status}");
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The pack, told",
                Prompt = """
                    Write a fight against a pack, told a step at a time: Ayla, a Grey Wolf and a Black Wolf, in one TurnLoop.

                    `PackFight`, in namespace Emberfall.Rules, is lesson 6.1.3's challenge, except that `WolfTurn()` gives back the turn's steps: on a wolf's turn, it bites for 5 if it's the grey wolf and 3 if it's the black, never taking Ayla below 0, and gives back `The grey wolf snarls and leaps.` (or black) and `Its teeth find Ayla: 5 damage.`. The last step is the Message; then it passes the turn on. On Ayla's turn, or once the fight's over, it gives back no steps.

                    `PackScreen` has public fields `StatusText`, `MessageText` and `AttackButton`. Attack passes the click on, shows and, if the fight goes on, starts the coroutine `TellPackTurn`. While the fight goes on and it isn't Ayla's turn, TellPackTurn tells one wolf's steps, half a second apart, then shows. Show greys out Attack whenever it isn't Ayla's turn.

                    Use the helpers AddChild and AddButton from unit 5.9, TurnLoop from lesson 6.1.2 in namespace Emberfall.Rules, and lesson 6.1.3's Playtest, with its wait changed to 3 seconds, so the wolf has time to finish. It clicks Attack twice:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, grey wolf 20.
                    Two wolves circle Ayla.
                    [1] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, grey wolf 12.
                    Ayla strikes the grey wolf for 8.
                    [-] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, grey wolf 12.
                    The grey wolf snarls and leaps.
                    [-] Attack

                    Round 1: Black Wolf's turn. Ayla 25, grey wolf 12.
                    Its teeth find Ayla: 5 damage.
                    [-] Attack

                    Round 1: Black Wolf's turn. Ayla 25, grey wolf 12.
                    The black wolf snarls and leaps.
                    [-] Attack

                    Round 2: Ayla's turn. Ayla 22, grey wolf 12.
                    Its teeth find Ayla: 3 damage.
                    [1] Attack

                    Round 2: Grey Wolf's turn. Ayla 22, grey wolf 4.
                    Ayla strikes the grey wolf for 8.
                    [-] Attack

                    Round 2: Grey Wolf's turn. Ayla 22, grey wolf 4.
                    The grey wolf snarls and leaps.
                    [-] Attack

                    Round 2: Black Wolf's turn. Ayla 17, grey wolf 4.
                    Its teeth find Ayla: 5 damage.
                    [-] Attack

                    Round 2: Black Wolf's turn. Ayla 17, grey wolf 4.
                    The black wolf snarls and leaps.
                    [-] Attack

                    Round 3: Ayla's turn. Ayla 14, grey wolf 4.
                    Its teeth find Ayla: 3 damage.
                    [1] Attack
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, grey wolf 20.\nTwo wolves circle Ayla.\n[1] Attack\n\nRound 1: Grey Wolf's turn. Ayla 30, grey wolf 12.\nAyla strikes the grey wolf for 8.\n[-] Attack\n\nRound 1: Grey Wolf's turn. Ayla 30, grey wolf 12.\nThe grey wolf snarls and leaps.\n[-] Attack\n\nRound 1: Black Wolf's turn. Ayla 25, grey wolf 12.\nIts teeth find Ayla: 5 damage.\n[-] Attack\n\nRound 1: Black Wolf's turn. Ayla 25, grey wolf 12.\nThe black wolf snarls and leaps.\n[-] Attack\n\nRound 2: Ayla's turn. Ayla 22, grey wolf 12.\nIts teeth find Ayla: 3 damage.\n[1] Attack\n\nRound 2: Grey Wolf's turn. Ayla 22, grey wolf 4.\nAyla strikes the grey wolf for 8.\n[-] Attack\n\nRound 2: Grey Wolf's turn. Ayla 22, grey wolf 4.\nThe grey wolf snarls and leaps.\n[-] Attack\n\nRound 2: Black Wolf's turn. Ayla 17, grey wolf 4.\nIts teeth find Ayla: 5 damage.\n[-] Attack\n\nRound 2: Black Wolf's turn. Ayla 17, grey wolf 4.\nThe black wolf snarls and leaps.\n[-] Attack\n\nRound 3: Ayla's turn. Ayla 14, grey wolf 4.\nIts teeth find Ayla: 3 damage.\n[1] Attack",
                MustContain = ["while (!_fight.IsOver && !_fight.IsHerosTurn)", "StartCoroutine(TellPackTurn());", "_turns.Current.ToLower()", "new WaitForSeconds(0.5f)"],
                MustNotContain = ["Round 1:", "5 damage."],
                Hint = "A while loop around a foreach: the while keeps going wolf after wolf; the foreach tells one wolf's steps. Show after each wolf updates whose turn it is, and keeps Attack grey until it's Ayla's.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    PackScreen screen = canvas.gameObject.AddComponent<PackScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack];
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

                    public class PackScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly PackFight _fight = new PackFight();

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _fight.Attack();
                            Show();
                            if (!_fight.IsOver)
                            {
                                StartCoroutine(TellPackTurn());
                            }
                        }

                        private IEnumerator TellPackTurn()
                        {
                            while (!_fight.IsOver && !_fight.IsHerosTurn)
                            {
                                foreach (string step in _fight.WolfTurn())
                                {
                                    yield return new WaitForSeconds(0.5f);
                                    if (MessageText != null)
                                    {
                                        MessageText.text = step;
                                    }
                                }

                                Show();
                            }
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _fight.Status;
                            MessageText.text = _fight.Message;
                            AttackButton.interactable = _fight.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(3f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class PackFight
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf", "Black Wolf" });

                            public int HeroHealth { get; private set; } = 30;

                            public int GreyWolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "Two wolves circle Ayla.";

                            public bool IsOver => HeroHealth == 0 || GreyWolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (GreyWolfHealth == 0 ? "The grey wolf falls, and the pack runs." : "Ayla falls.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, grey wolf {GreyWolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                GreyWolfHealth = Math.Max(0, GreyWolfHealth - 8);
                                Message = "Ayla strikes the grey wolf for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                string wolf = _turns.Current.ToLower();
                                int bite = _turns.Current == "Grey Wolf" ? 5 : 3;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add($"The {wolf} snarls and leaps.");
                                steps.Add($"Its teeth find Ayla: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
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
                Id = "6.1.4.pc1",
                Title = "The wolf's turn, told in Unity",
                Steps = """
                    1. Open Practice, and open Assets/Scripts/Rules/Duel in your code editor. Replace everything in it with the first file below: lesson 6.1.3's Duel, whose wolf now takes its turn with WolfTurn, from a list of rolls.
                    2. Open Assets/Scripts/Game/DuelScreen, and replace everything in it with the second file. Its pause between steps is a serialized field, so you can change it in the Inspector.
                    3. Click Assets/Scripts/Tests, choose Assets > Create > Testing > C# Test Script, name it DuelTests, and replace everything in it with the third file. Save all three, switch to Unity, and click Run All in the Test Runner's EditMode tab.
                    4. Open Assets/Scenes/Duel. Press Play, click Attack, and read the wolf's turn as it's told. Click Attack while it's faded: nothing happens. Play on until the fight's over, then stop.
                    5. Click Canvas, set Step Time to 1.5 in its Duel Screen component, and play again. Then set it back to 0.5, and save the scene.

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    ```

                    ```
                    using System.Collections;
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class DuelScreen : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _statusText;
                        [SerializeField] private TextMeshProUGUI _messageText;
                        [SerializeField] private Button _attackButton;
                        [SerializeField] private float _stepTime = 0.5f;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (_statusText == null || _messageText == null || _attackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            _attackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(_stepTime);
                                if (_messageText != null)
                                {
                                    _messageText.text = step;
                                }
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (_statusText == null || _messageText == null || _attackButton == null)
                            {
                                return;
                            }

                            _statusText.text = _duel.Status;
                            _messageText.text = _duel.Message;
                            _attackButton.interactable = _duel.IsHerosTurn;
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class DuelTests
                    {
                        private Duel _duel;

                        [SetUp]
                        public void MeetTheWolf()
                        {
                            _duel = new Duel(new List<int> { 5, 3, 6 });
                        }

                        [Test]
                        public void The_wolfs_turn_is_told_in_three_steps()
                        {
                            _duel.Attack();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps.Count, Is.EqualTo(3));
                            Assert.That(steps[2], Is.EqualTo("Its teeth find her: 5 damage."));
                        }

                        [Test]
                        public void Bites_come_from_the_list_in_order()
                        {
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();
                            _duel.WolfTurn();

                            Assert.That(_duel.HeroHealth, Is.EqualTo(22));
                        }

                        [Test]
                        public void After_the_wolfs_turn_it_is_Aylas_again()
                        {
                            _duel.Attack();
                            _duel.WolfTurn();

                            Assert.That(_duel.IsHerosTurn, Is.True);
                        }

                        [Test]
                        public void The_wolf_cannot_act_on_Aylas_turn()
                        {
                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps.Count, Is.EqualTo(0));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(30));
                        }
                    }
                    ```
                    """,
                Expected = """
                    DuelTests' four tests pass, beside the rest. In Play mode, each click of Attack shows Ayla's strike and greys out the button; then the message changes three times, half a second apart, `The wolf circles, growling.`, `It lunges for Ayla's arm!` and `Its teeth find her: 5 damage.`, and only with the last does the status line move on and Attack come back. The second bite is 3, the third 6. With a Step Time of 1.5, the same story is told three times as slowly, and the fight itself is the same.
                    """,
                Troubleshooting = """
                    - `'Duel' does not contain a constructor that takes 1 arguments`: Duel.cs is still lesson 6.1.3's. Replace everything in it with the first box.
                    - The steps flash past and only the last shows: the `yield return` line is missing from TellWolfTurn's loop.
                    - The status jumps to Ayla's turn as soon as you strike: Show is being called before the loop. It belongs after it.
                    - `The type or namespace name 'IEnumerator' could not be found`: DuelScreen is missing `using System.Collections;`.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.1.4.d1",
                Prompt = """
                    As soon as Ayla strikes, the screen says it's her turn again, the bite already taken, and Attack lights up while the wolf is still circling. The playtest clicks twice; the first round prints:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    Its teeth find her: 5 damage.
                    [1] Attack

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    The wolf circles, growling.
                    [1] Attack

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    It lunges for Ayla's arm!
                    [1] Attack

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    Its teeth find her: 5 damage.
                    [1] Attack
                    ```

                    The rules are right. Fix TellWolfTurn so Attack stays greyed out, and the status waits, until the story's told:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    It lunges for Ayla's arm!
                    [-] Attack

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    Its teeth find her: 5 damage.
                    [1] Attack

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                    Ayla strikes for 8.
                    [-] Attack

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                    The wolf circles, growling.
                    [-] Attack

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 4.
                    It lunges for Ayla's arm!
                    [-] Attack

                    Round 3: Ayla's turn. Ayla 22, wolf 4.
                    Its teeth find her: 3 damage.
                    [1] Attack
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            List<string> steps = _duel.WolfTurn();
                            Show();
                            foreach (string step in steps)
                            {
                                yield return new WaitForSeconds(0.5f);
                                if (MessageText != null)
                                {
                                    MessageText.text = step;
                                }
                            }
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(2f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nIt lunges for Ayla's arm!\n[-] Attack\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nIts teeth find her: 5 damage.\n[1] Attack\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 4.\nAyla strikes for 8.\n[-] Attack\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 4.\nThe wolf circles, growling.\n[-] Attack\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 4.\nIt lunges for Ayla's arm!\n[-] Attack\n\nRound 3: Ayla's turn. Ayla 22, wolf 4.\nIts teeth find her: 3 damage.\n[1] Attack",
                Hint = "When does Show redraw the status and the buttons from the rules? The rules move on as soon as WolfTurn is called; the screen should wait for the last step.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Button attack = AddButton(canvas.transform, "Attack");
                    screen.AttackButton = attack;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [attack, attack];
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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and the attack button.");
                                return;
                            }

                            AttackButton.onClick.AddListener(Attack);
                            Show();
                        }

                        private void Attack()
                        {
                            _duel.Attack();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            List<string> steps = _duel.WolfTurn();
                            foreach (string step in steps)
                            {
                                yield return new WaitForSeconds(0.5f);
                                if (MessageText != null)
                                {
                                    MessageText.text = step;
                                }
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSeconds(2f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why tell the enemy's turn a step at a time?",
                null,
                ["So the player can read what happened and follow the fight", "So the damage is spread over several frames", "Because the rules can't take a whole turn at once", "To make the game run faster"],
                0,
                "Short lines, a moment apart, read like a story. The turn itself was decided all at once."),
            new QuizQuestion(
                "Who decides what, when the wolf's turn is told?",
                null,
                ["The rules decide the bite, its damage and the words; the screen's coroutine decides the pauses", "The coroutine decides the damage as it tells each step", "The rules decide the pauses", "Unity decides the words"],
                0,
                "What happens is a rule, and is tested. How fast it's told is Unity's job, in the script."),
            new QuizQuestion(
                "While the wolf's steps are being told, why is Attack still greyed out?",
                null,
                ["Show last ran on the wolf's turn, and the screen only redraws from the rules when the story's over", "The rules say it's still the wolf's turn", "Coroutines lock every button", "The playtest greys it out"],
                0,
                "The rules have already moved on to Ayla's turn. The screen catches up only at the end, and until then keeps the buttons as they were."),
            new QuizQuestion(
                "What does a fixed list of rolls stand in for, and why use one?",
                "_bites[_bitesTaken % _bites.Count]",
                ["Dice, which unit 6.2 brings; a fixed list gives the same fight every run, so it can be checked and tested", "The wolf's health", "The pauses between steps", "The steps' words"],
                0,
                "Randomness comes later. Until then, a list of rolls used in order makes the bites varied but predictable."),
            new QuizQuestion(
                "What goes wrong if TellWolfTurn's loop has no yield return?",
                null,
                ["All the steps are set in one frame, so the player only sees the last", "The coroutine never ends", "The steps appear in reverse order", "It doesn't compile: the loop needs a wait"],
                0,
                "Without a wait, the loop finishes within one frame, and only the final text is drawn."),
        ],
        RecapCards =
        [
            new RecapCard("6.1.4.c1", "How is an enemy's turn told a step at a time?", "The rules take the whole turn and give back its steps; a coroutine shows each step, waiting between them, then redraws from the rules."),
            new RecapCard("6.1.4.c2", "How are the player's buttons kept locked while the enemy's turn is told?", "The screen only redraws from the rules, with Show, once the story's told, so the buttons stay as the player's turn left them: greyed out."),
            new RecapCard("6.1.4.c3", "What's wrong with calling Show before telling the steps?", "The rules have already moved on, so the screen jumps ahead: the damage shows early and the buttons light up mid-story."),
            new RecapCard("6.1.4.c4", "Before unit 6.2, where do an enemy's varied hits come from?", "A fixed list of rolls, used in order and round again with %, so every run and test is the same."),
        ],
    };

    private static LessonContent PausingAndTimeScale() => new()
    {
        LessonId = "6.1.5",
        Concept = """
            To **pause** a game is to stop its time, usually by setting Time.timeScale to 0, while the screen and its buttons keep working. Lesson 5.8.2 met the **time scale**: how fast game time passes compared with real time. At 0, game time stands still.

            **Why you'd want it.** The kettle boils in the middle of a fight. The player opens the pause menu, and everything that runs on game time has to stop where it is: the wolf's turn, half told; a torch burning down; a trap's fuse. When they come back and click Resume, it all carries on from exactly where it was.

            Think of a referee who stops the match clock. The players can still walk about and talk, and the scoreboard still lights up, but no time comes off the clock until the referee starts it again.

            **The smallest program:** a Pause button, and a pause menu: a panel (lesson 5.9.7) with a heading and a Resume button.

            ```
            public class PauseMenu : MonoBehaviour
            {
                public GameObject? Panel;
                public Button? PauseButton;
                public Button? ResumeButton;

                private float _timeScaleBefore = 1f;

                void Start()
                {
                    if (Panel == null || PauseButton == null || ResumeButton == null)
                    {
                        Debug.LogError($"{name} is missing a link. Link the panel and both buttons.");
                        return;
                    }

                    PauseButton.onClick.AddListener(Pause);
                    ResumeButton.onClick.AddListener(Resume);
                    Show(false);
                }

                private void Pause()
                {
                    _timeScaleBefore = Time.timeScale;
                    Time.timeScale = 0f;
                    Show(true);
                }

                private void Resume()
                {
                    Time.timeScale = _timeScaleBefore;
                    Show(false);
                }

                private void Show(bool paused)
                {
                    if (Panel == null || PauseButton == null)
                    {
                        return;
                    }

                    Panel.SetActive(paused);
                    PauseButton.interactable = !paused;
                }
            }
            ```

            A wolf howls every second of game time, with WaitForSeconds, and a playtest clicks Pause, then Resume, a second and a half of real time apart:

            ```text
            [1] Pause
            Game time 1.0s, real time 1.0s: the wolf howls.

            [-] Pause
            -- Paused --
            [1] Resume

            [1] Pause
            Game time 2.0s, real time 3.5s: the wolf howls.
            Game time 3.0s, real time 4.5s: the wolf howls.
            ```

            **Piece by piece:**

            - Pause remembers the time scale, sets it to 0 and shows the panel. Resume puts the time scale back and hides the panel. The Pause button is greyed out while the game's paused, so it can't be pressed twice.
            - The wolf howled at 1.0s. Then the game was paused at 1.5s, and its next howl, due at 2.0s of game time, waited: game time stood still for the two seconds the menu was open. It came at 3.5s of real time, half a second after Resume.
            - The Resume button worked, though game time had stopped: Unity's UI doesn't run on game time.

            **What stops at a time scale of 0:**

            - `Time.time` stands still, and `Time.deltaTime` is 0.
            - `WaitForSeconds` waits game time, so it doesn't end until the game's resumed.
            - FixedUpdate isn't called.

            **What doesn't stop:**

            - Update is still called every frame. Anything it adds up with Time.deltaTime adds nothing, but keys read there still work.
            - Buttons still work.
            - A coroutine waiting with `yield return null` still carries on each frame.
            - `WaitForSecondsRealtime` and `Time.unscaledTime` follow real time, as lesson 5.8.2 showed. Lesson 6.1.6 is about using them.

            **Putting it back.** Resume restores the time scale from before the pause, rather than setting 1: if a spell had slowed time to 0.5, the game should come back slowed.

            **The rules:**

            1. Pause: remember the time scale, set it to 0, show the menu.
            2. Resume: put the time scale back as it was, hide the menu.
            3. Anything that should stop with the game uses game time: Time.deltaTime, Time.time and WaitForSeconds.
            4. Never leave the game paused by accident: every way out of the menu puts the time scale back.

            **Common mistakes:**

            - Showing the menu but forgetting the time scale. The menu's open, but the wolf goes on howling behind it.
            - Resuming with `Time.timeScale = 1f` when the game was slowed: the spell wears off by itself.
            - Leaving the menu another way, such as loading the title screen (lesson 5.6.5), without putting the time scale back. Time scale belongs to the whole game, not to a scene, so the title screen starts frozen.
            - Waiting inside the pause menu with WaitForSeconds. It never ends while the game's paused; lesson 6.1.6 shows what to use.
            """,
        UnderTheHood = """
            **What time scale really changes.** Unity's manual says Time.timeScale doesn't slow your code down: it changes the time step reported to Update and FixedUpdate, through Time.deltaTime and Time.fixedDeltaTime. Update may be called just as often; each frame simply counts for less game time, or none. Unity's scripting reference adds that a change of time scale takes effect on the following frames.

            **Why the UI keeps working.** Clicks are read and handed to buttons every frame, whatever the time scale, so a pause menu works when nothing else moves. Unity's manual uses exactly that example: a menu with normal interaction while the game's paused.

            **The Editor's pause is different.** The pause button beside Play stops the frames altogether, so you can look round a scene in the middle of a moment. Your game's pause is a time scale of 0: frames go on, and only game time stops.

            **Turn-based games still need it.** A turn-based fight waits for the player anyway, but its told turns, animations and timers all run on game time, and the pause menu is where saves, settings and quitting live.

            **On your phone.** Frames go on while paused, each adding a thirtieth of a second to real time and nothing to game time, so a check can count exactly how far each has moved. Real time in a check is counted, frame by frame, as steadily as game time.
            """,
        Examples =
        [
            new WorkedExample(
                "A pause menu",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Button pause = AddButton(canvas.transform, "Pause");
                GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                heading.text = "Paused";
                heading.fontSize = 48;
                Button resume = AddButton(panel.transform, "Resume");

                PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                menu.Panel = panel;
                menu.PauseButton = pause;
                menu.ResumeButton = resume;
                new GameObject("Grey Wolf").AddComponent<Howler>();
                new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                public class PauseMenu : MonoBehaviour
                {
                    public GameObject? Panel;
                    public Button? PauseButton;
                    public Button? ResumeButton;

                    private float _timeScaleBefore = 1f;

                    void Start()
                    {
                        if (Panel == null || PauseButton == null || ResumeButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link the panel and both buttons.");
                            return;
                        }

                        PauseButton.onClick.AddListener(Pause);
                        ResumeButton.onClick.AddListener(Resume);
                        Show(false);
                    }

                    private void Pause()
                    {
                        _timeScaleBefore = Time.timeScale;
                        Time.timeScale = 0f;
                        Show(true);
                    }

                    private void Resume()
                    {
                        Time.timeScale = _timeScaleBefore;
                        Show(false);
                    }

                    private void Show(bool paused)
                    {
                        if (Panel == null || PauseButton == null)
                        {
                            return;
                        }

                        Panel.SetActive(paused);
                        PauseButton.interactable = !paused;
                    }
                }

                public class Howler : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        for (int howl = 1; howl <= 3; howl++)
                        {
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the wolf howls.");
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Clicks = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Clicks)
                        {
                            yield return new WaitForSecondsRealtime(1.5f);
                            if (button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                            else
                            {
                                Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                [1] Pause
                Game time 1.0s, real time 1.0s: the wolf howls.

                [-] Pause
                -- Paused --
                [1] Resume

                [1] Pause
                Game time 2.0s, real time 3.5s: the wolf howls.
                Game time 3.0s, real time 4.5s: the wolf howls.
                ```

                The playtest waits with WaitForSecondsRealtime, a second and a half of real time before each click, because it's standing in for a player, whose time doesn't stop. Had it used WaitForSeconds, its second wait would have started while the game was paused, and never ended: nobody would have clicked Resume.

                The menu prints the Pause button greyed out over the panel's heading and Resume. When it closes, the howls carry on from where they stopped: the second howl's wait had half a second left, and it gets it.

                **Try this:** make the playtest wait 2.5 seconds instead. The second howl moves to 4.5s of real time: still exactly 2.0s of game time.
                """),
            new WorkedExample(
                "What stops, and what doesn't",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Sandglass").AddComponent<Sandglass>();
                Application.Run();

                public class Sandglass : MonoBehaviour
                {
                    private int _frames;
                    private float _sand;

                    IEnumerator Start()
                    {
                        yield return new WaitForSecondsRealtime(1f);
                        Time.timeScale = 0f;
                        Debug.Log("Paused.");
                        yield return new WaitForSecondsRealtime(2f);
                        Report();
                        Time.timeScale = 1f;
                        Debug.Log("Resumed.");
                        yield return new WaitForSeconds(1f);
                        Report();
                        Application.Quit();
                    }

                    void Update()
                    {
                        _frames++;
                        _sand += Time.deltaTime;
                    }

                    private void Report()
                    {
                        Debug.Log($"Real time {Time.unscaledTime:F1}s, game time {Time.time:F1}s. Update has run {_frames} times; its sand has counted {_sand:F1}s.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Paused.
                Real time 3.0s, game time 1.0s. Update has run 91 times; its sand has counted 1.0s.
                Resumed.
                Real time 4.0s, game time 2.0s. Update has run 121 times; its sand has counted 2.0s.
                ```

                Update counts frames and adds up Time.deltaTime, its sand. The coroutine pauses after a real second, waits two real seconds, reports, resumes, waits one second of game time and reports again.

                While paused, Update kept running, 60 more frames, but Time.deltaTime was 0 in every one of them, so the sand didn't move, and neither did Time.time. Real time went on regardless. After resuming, all three move together again.

                **Try this:** count frames in which `Time.deltaTime == 0`. It's the 60 frames of the pause.
                """),
            new WorkedExample(
                "Putting the time scale back",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Mist").AddComponent<Mist>();
                Application.Run();

                public class Mist : MonoBehaviour
                {
                    private float _timeScaleBefore = 1f;

                    IEnumerator Start()
                    {
                        Time.timeScale = 0.5f;
                        Debug.Log($"A slowing mist rolls in: time scale {Time.timeScale}.");
                        yield return new WaitForSecondsRealtime(1f);
                        Pause();
                        Debug.Log($"Paused: time scale {Time.timeScale}.");
                        yield return new WaitForSecondsRealtime(1f);
                        Resume();
                        Debug.Log($"Resumed: time scale {Time.timeScale}.");
                    }

                    private void Pause()
                    {
                        _timeScaleBefore = Time.timeScale;
                        Time.timeScale = 0f;
                    }

                    private void Resume()
                    {
                        Time.timeScale = _timeScaleBefore;
                    }
                }
                """,
                """
                This prints:

                ```text
                A slowing mist rolls in: time scale 0.5.
                Paused: time scale 0.
                Resumed: time scale 0.5.
                ```

                A slowing mist has put the game at half speed. Pause remembers 0.5 before setting 0, so Resume brings back the mist, not normal speed. A float is printed in its shortest form, so 0.5 and 0.

                **Try this:** make Resume set `Time.timeScale = 1f;` instead. The last line says 1: the pause menu has quietly lifted the spell.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                void Update()
                {
                    _seconds += Time.deltaTime;
                }

                // The game is paused, with Time.timeScale at 0, for 2 seconds of real time.
                """,
                "How much does _seconds go up during the pause?",
                ["Nothing: Update runs, but Time.deltaTime is 0", "2 seconds", "It can't tell: Update isn't called while paused", "One frame's worth"],
                0,
                "At a time scale of 0, delta time is 0, so a sum of it stands still. Update itself carries on."),
            new PredictQuestion(
                """
                IEnumerator Start()
                {
                    yield return new WaitForSeconds(1f);
                    Debug.Log("The fuse burns out.");
                }

                // Half a second in, the game is paused for 10 real seconds, then resumed.
                """,
                "When does the fuse burn out?",
                ["Half a second after the resume: 10.5 seconds after the start", "At 1 second, during the pause", "Straight away when the game resumes", "Never: the wait was cancelled by the pause"],
                0,
                "WaitForSeconds counts game time. Half a second had passed before the pause, and the other half passes after it."),
            new PredictQuestion(
                """
                private void Pause()
                {
                    _timeScaleBefore = Time.timeScale;
                    Time.timeScale = 0f;
                }

                private void Resume()
                {
                    Time.timeScale = 1f;
                }

                // A haste spell has set Time.timeScale to 2 before the pause.
                """,
                "What's the time scale after Resume?",
                ["1: the haste spell has been lost", "2", "0", "It depends on how long the game was paused"],
                0,
                "Resume ignores what Pause remembered. It should set `Time.timeScale = _timeScaleBefore;`."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.1.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A longer pause",
                Prompt = """
                    This is the lesson's sandglass. Keep the game paused for 3 seconds of real time instead of 2:

                    ```text
                    Paused.
                    Real time 4.0s, game time 1.0s. Update has run 121 times; its sand has counted 1.0s.
                    Resumed.
                    Real time 5.0s, game time 2.0s. Update has run 151 times; its sand has counted 2.0s.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Sandglass").AddComponent<Sandglass>();
                    Application.Run();

                    public class Sandglass : MonoBehaviour
                    {
                        private int _frames;
                        private float _sand;

                        IEnumerator Start()
                        {
                            yield return new WaitForSecondsRealtime(1f);
                            Time.timeScale = 0f;
                            Debug.Log("Paused.");
                            yield return new WaitForSecondsRealtime(2f);
                            Report();
                            Time.timeScale = 1f;
                            Debug.Log("Resumed.");
                            yield return new WaitForSeconds(1f);
                            Report();
                            Application.Quit();
                        }

                        void Update()
                        {
                            _frames++;
                            _sand += Time.deltaTime;
                        }

                        private void Report()
                        {
                            Debug.Log($"Real time {Time.unscaledTime:F1}s, game time {Time.time:F1}s. Update has run {_frames} times; its sand has counted {_sand:F1}s.");
                        }
                    }
                    """,
                ExpectedOutput = "Paused.\nReal time 4.0s, game time 1.0s. Update has run 121 times; its sand has counted 1.0s.\nResumed.\nReal time 5.0s, game time 2.0s. Update has run 151 times; its sand has counted 2.0s.",
                MustContain = ["new WaitForSecondsRealtime(3f)"],
                MustNotContain = ["4.0s", "121"],
                Hint = "Only the wait while paused changes, and it must be real time: game time isn't moving.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Sandglass").AddComponent<Sandglass>();
                    Application.Run();

                    public class Sandglass : MonoBehaviour
                    {
                        private int _frames;
                        private float _sand;

                        IEnumerator Start()
                        {
                            yield return new WaitForSecondsRealtime(1f);
                            Time.timeScale = 0f;
                            Debug.Log("Paused.");
                            yield return new WaitForSecondsRealtime(3f);
                            Report();
                            Time.timeScale = 1f;
                            Debug.Log("Resumed.");
                            yield return new WaitForSeconds(1f);
                            Report();
                            Application.Quit();
                        }

                        void Update()
                        {
                            _frames++;
                            _sand += Time.deltaTime;
                        }

                        private void Report()
                        {
                            Debug.Log($"Real time {Time.unscaledTime:F1}s, game time {Time.time:F1}s. Update has run {_frames} times; its sand has counted {_sand:F1}s.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.5.e2",
                Tier = ExerciseTier.Core,
                Title = "The column waits",
                Prompt = """
                    Write a program with a game object called `March` holding a script `March`. Its `IEnumerator Start()` logs that the march begins, pauses the game by setting the time scale to 0, waits 1 second of real time, logs that the column waits, sets the time scale back to 1, waits 1 second of game time, and logs that the march goes on. Every line shows `Time.time` and `Time.unscaledTime`, each to one decimal place:

                    ```text
                    Game 0.0s, real 0.0s: the march begins.
                    Game 0.0s, real 1.0s: the column waits.
                    Game 1.0s, real 2.0s: the march goes on.
                    ```
                    """,
                ExpectedOutput = "Game 0.0s, real 0.0s: the march begins.\nGame 0.0s, real 1.0s: the column waits.\nGame 1.0s, real 2.0s: the march goes on.",
                MustContain = ["Time.timeScale = 0f;", "Time.timeScale = 1f;", "new WaitForSecondsRealtime(1f)", "new WaitForSeconds(1f)", "{Time.unscaledTime:F1}"],
                MustNotContain = ["1.0s", "2.0s"],
                Hint = "While paused, only a real-time wait can end. Once the time scale is back to 1, WaitForSeconds works again.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("March").AddComponent<March>();
                    Application.Run();

                    public class March : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            Debug.Log($"Game {Time.time:F1}s, real {Time.unscaledTime:F1}s: the march begins.");
                            Time.timeScale = 0f;
                            yield return new WaitForSecondsRealtime(1f);
                            Debug.Log($"Game {Time.time:F1}s, real {Time.unscaledTime:F1}s: the column waits.");
                            Time.timeScale = 1f;
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"Game {Time.time:F1}s, real {Time.unscaledTime:F1}s: the march goes on.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A game that starts paused",
                Prompt = """
                    Some games open with a menu, frozen until the player is ready. Write a program with a canvas holding a script `ReadyMenu`, and a panel, `Ready Panel`, an Image under the canvas, holding a heading `Ready?` (font size 48) and a button `Begin`. ReadyMenu has public fields `Panel` and `BeginButton`, linked by the set-up lines. Its Start logs an error and returns if a link is missing; otherwise it wires Begin, sets the time scale to 0 and shows the panel. Begin sets the time scale to 1 and hides the panel.

                    A game object `Torch` holds a script `Torch`, whose `IEnumerator Start()` waits 1 second of game time, then logs that the torch flickers, with both times. Use the helpers AddChild and AddButton from unit 5.9, and this lesson's Playtest, which waits a second and a half of real time before each click. It clicks Begin once:

                    ```text
                    -- Ready? --
                    [1] Begin
                    Game time 1.0s, real time 2.5s: the torch flickers.
                    ```

                    Once the panel's hidden, the canvas has nothing on it, so nothing more is printed for it.
                    """,
                ExpectedOutput = "-- Ready? --\n[1] Begin\nGame time 1.0s, real time 2.5s: the torch flickers.",
                MustContain = ["Time.timeScale = 0f;", "Time.timeScale = 1f;", "BeginButton.onClick.AddListener(Begin);", "new WaitForSeconds(1f)"],
                MustNotContain = ["2.5s", "1.0s"],
                Hint = "The torch's wait starts at 0 seconds of game time, but game time doesn't move until Begin, a second and a half of real time in.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    GameObject panel = AddChild<Image>(canvas.transform, "Ready Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Ready?";
                    heading.fontSize = 48;
                    Button begin = AddButton(panel.transform, "Begin");

                    ReadyMenu menu = canvas.gameObject.AddComponent<ReadyMenu>();
                    menu.Panel = panel;
                    menu.BeginButton = begin;
                    new GameObject("Torch").AddComponent<Torch>();
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [begin];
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

                    public class ReadyMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public Button? BeginButton;

                        void Start()
                        {
                            if (Panel == null || BeginButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel and the button.");
                                return;
                            }

                            BeginButton.onClick.AddListener(Begin);
                            Time.timeScale = 0f;
                            Panel.SetActive(true);
                        }

                        private void Begin()
                        {
                            Time.timeScale = 1f;
                            if (Panel != null)
                            {
                                Panel.SetActive(false);
                            }
                        }
                    }

                    public class Torch : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the torch flickers.");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Bring the mist back",
                Prompt = """
                    This pause menu loses the slowing mist: Resume sets the time scale to 1, whatever it was before the pause. Make it put back what Pause remembered:

                    ```text
                    A slowing mist rolls in: time scale 0.5.
                    Paused: time scale 0.
                    Resumed: time scale 0.5.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Mist").AddComponent<Mist>();
                    Application.Run();

                    public class Mist : MonoBehaviour
                    {
                        private float _timeScaleBefore = 1f;

                        IEnumerator Start()
                        {
                            Time.timeScale = 0.5f;
                            Debug.Log($"A slowing mist rolls in: time scale {Time.timeScale}.");
                            yield return new WaitForSecondsRealtime(1f);
                            Pause();
                            Debug.Log($"Paused: time scale {Time.timeScale}.");
                            yield return new WaitForSecondsRealtime(1f);
                            Resume();
                            Debug.Log($"Resumed: time scale {Time.timeScale}.");
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                        }

                        private void Resume()
                        {
                            Time.timeScale = 1f;
                        }
                    }
                    """,
                ExpectedOutput = "A slowing mist rolls in: time scale 0.5.\nPaused: time scale 0.\nResumed: time scale 0.5.",
                MustContain = ["Time.timeScale = _timeScaleBefore;"],
                MustNotContain = ["0.5."],
                Hint = "Pause already keeps the time scale it found in a field. Resume should use it.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Mist").AddComponent<Mist>();
                    Application.Run();

                    public class Mist : MonoBehaviour
                    {
                        private float _timeScaleBefore = 1f;

                        IEnumerator Start()
                        {
                            Time.timeScale = 0.5f;
                            Debug.Log($"A slowing mist rolls in: time scale {Time.timeScale}.");
                            yield return new WaitForSecondsRealtime(1f);
                            Pause();
                            Debug.Log($"Paused: time scale {Time.timeScale}.");
                            yield return new WaitForSecondsRealtime(1f);
                            Resume();
                            Debug.Log($"Resumed: time scale {Time.timeScale}.");
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                        }

                        private void Resume()
                        {
                            Time.timeScale = _timeScaleBefore;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Update keeps watch",
                Prompt = """
                    Write a program with a game object called `Watchman` holding a script `Watchman`, with a private int `_pausedFrames` and a private float `_pausedSeconds`. Its Update, whenever the time scale is 0, adds 1 to the frames and Time.deltaTime to the seconds.

                    Its `IEnumerator Start()` pauses the game, logs `Paused.`, waits 1 second of real time, puts the time scale back to 1, logs what Update counted, the seconds to one decimal place, and quits:

                    ```text
                    Paused.
                    While paused, Update ran 31 times, and its delta times added up to 0.0s.
                    ```

                    Start runs before the first Update, so the first frame counts too.
                    """,
                ExpectedOutput = "Paused.\nWhile paused, Update ran 31 times, and its delta times added up to 0.0s.",
                MustContain = ["void Update()", "Time.timeScale == 0f", "_pausedSeconds += Time.deltaTime;", "new WaitForSecondsRealtime(1f)", "Application.Quit();"],
                MustNotContain = ["31 times", "0.0s"],
                Hint = "Update checks `Time.timeScale == 0f` before counting. A script with Update never runs out of things to do, so Start ends the game with Application.Quit().",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Watchman").AddComponent<Watchman>();
                    Application.Run();

                    public class Watchman : MonoBehaviour
                    {
                        private int _pausedFrames;
                        private float _pausedSeconds;

                        IEnumerator Start()
                        {
                            Time.timeScale = 0f;
                            Debug.Log("Paused.");
                            yield return new WaitForSecondsRealtime(1f);
                            Time.timeScale = 1f;
                            Debug.Log($"While paused, Update ran {_pausedFrames} times, and its delta times added up to {_pausedSeconds:F1}s.");
                            Application.Quit();
                        }

                        void Update()
                        {
                            if (Time.timeScale == 0f)
                            {
                                _pausedFrames++;
                                _pausedSeconds += Time.deltaTime;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the pause menu",
                Prompt = """
                    Without looking back, write the lesson's pause menu over a campfire. A canvas holds a `Pause` button, a panel `Pause Panel` (an Image) with a heading `Paused` (font size 48) and a `Resume` button, and the script `PauseMenu`, with public fields `Panel`, `PauseButton` and `ResumeButton`. Pause remembers the time scale, sets 0, shows the panel and greys out Pause; Resume puts the time scale back and hides the panel.

                    A game object `Campfire` holds a script `Campfire`, whose coroutine crackles three times, a second of game time apart, logging both times. Use the helpers AddChild and AddButton from unit 5.9, and this lesson's Playtest, which waits a second and a half of real time before each click. It clicks Pause, then Resume:

                    ```text
                    [1] Pause
                    Game time 1.0s, real time 1.0s: the fire crackles.

                    [-] Pause
                    -- Paused --
                    [1] Resume

                    [1] Pause
                    Game time 2.0s, real time 3.5s: the fire crackles.
                    Game time 3.0s, real time 4.5s: the fire crackles.
                    ```
                    """,
                ExpectedOutput = "[1] Pause\nGame time 1.0s, real time 1.0s: the fire crackles.\n\n[-] Pause\n-- Paused --\n[1] Resume\n\n[1] Pause\nGame time 2.0s, real time 3.5s: the fire crackles.\nGame time 3.0s, real time 4.5s: the fire crackles.",
                MustContain = ["_timeScaleBefore = Time.timeScale;", "Time.timeScale = 0f;", "Time.timeScale = _timeScaleBefore;", "Panel.SetActive(paused);", "PauseButton.interactable = !paused;"],
                MustNotContain = ["3.5s", "Paused --"],
                Hint = "One Show(bool paused) method sets the panel and the Pause button together, so the two can never disagree.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    Button resume = AddButton(panel.transform, "Resume");

                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;
                    new GameObject("Campfire").AddComponent<Campfire>();
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(Resume);
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private void Resume()
                        {
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                        }
                    }

                    public class Campfire : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int crackle = 1; crackle <= 3; crackle++)
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the fire crackles.");
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Escape pauses",
                Prompt = """
                    Write a program with a game object called `Pause Key` holding a script `PauseKey`, with a private float `_timeScaleBefore` starting at 1. Its Update reads the keyboard. When Escape is pressed: if the time scale is 0, it puts back the one it remembered and logs that Ayla resumes the game; otherwise it remembers the time scale, sets 0, and logs that she pauses it. Each line gives the frame from `Time.frameCount`. Otherwise, once `Time.unscaledTime` reaches 1, it logs the game time, to one decimal place, and quits.

                    With the keys Escape, X, X and Escape, one a frame, it prints:

                    ```text
                    Frame 1: Ayla pauses the game.
                    Frame 4: Ayla resumes the game.
                    After a second of real time, game time is 0.9s.
                    ```

                    Update runs while the game's paused, so the second Escape still arrives. Game time stood still for three frames, so a second of real time is only 0.9s of game time.
                    """,
                ExpectedOutput = "Frame 1: Ayla pauses the game.\nFrame 4: Ayla resumes the game.\nAfter a second of real time, game time is 0.9s.",
                Input = ["Escape", "x", "x", "Escape"],
                MustContain = ["escapeKey.wasPressedThisFrame", "Time.unscaledTime >= 1f", "_timeScaleBefore = Time.timeScale;", "Application.Quit();"],
                MustNotContain = ["Frame 1", "0.9s", "Input.GetKeyDown"],
                Hint = "Update decides with an if on the Escape key, then an else if on real time. Inside the Escape branch, the time scale says whether the game's paused now.",
                Solution = """
                    using Sharpen.Engine;
                    using Sharpen.Engine.InputSystem;

                    new GameObject("Pause Key").AddComponent<PauseKey>();
                    Application.Run();

                    public class PauseKey : MonoBehaviour
                    {
                        private float _timeScaleBefore = 1f;

                        void Update()
                        {
                            Keyboard? keyboard = Keyboard.current;
                            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                            {
                                if (Time.timeScale == 0f)
                                {
                                    Time.timeScale = _timeScaleBefore;
                                    Debug.Log($"Frame {Time.frameCount}: Ayla resumes the game.");
                                }
                                else
                                {
                                    _timeScaleBefore = Time.timeScale;
                                    Time.timeScale = 0f;
                                    Debug.Log($"Frame {Time.frameCount}: Ayla pauses the game.");
                                }
                            }
                            else if (Time.unscaledTime >= 1f)
                            {
                                Debug.Log($"After a second of real time, game time is {Time.time:F1}s.");
                                Application.Quit();
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The wolf waits for you",
                Prompt = """
                    Pause the game in the middle of the wolf's turn, and watch the story wait. Put lesson 6.1.4's TurnLoop and Duel, with its rolls and WolfTurn, in namespace Emberfall.Rules at the bottom.

                    A game object `Grey Wolf` holds a script `WolfTurnTeller`, with a private Duel rolling 5, 3 and 6. Its `IEnumerator Start()` makes Ayla attack and logs the message, then tells the wolf's steps a second of game time apart, then logs the status. Every line goes through a `private static void Log(string line)` that adds both times.

                    A game object `Pauser` holds a script `Pauser`, whose `IEnumerator Start()` waits a second and a half of real time, logs that the game is paused and sets the time scale to 0, waits 2 seconds of real time, then logs that the game goes on and sets it back to 1:

                    ```text
                    Game 0.0s, real 0.0s: Ayla strikes for 8.
                    Game 1.0s, real 1.0s: The wolf circles, growling.
                    Game 1.5s, real 1.5s: the game is paused.
                    Game 1.5s, real 3.5s: the game goes on.
                    Game 2.0s, real 4.0s: It lunges for Ayla's arm!
                    Game 3.0s, real 5.0s: Its teeth find her: 5 damage.
                    Game 3.0s, real 5.0s: Round 2: Ayla's turn. Ayla 25, wolf 12.
                    ```
                    """,
                ExpectedOutput = "Game 0.0s, real 0.0s: Ayla strikes for 8.\nGame 1.0s, real 1.0s: The wolf circles, growling.\nGame 1.5s, real 1.5s: the game is paused.\nGame 1.5s, real 3.5s: the game goes on.\nGame 2.0s, real 4.0s: It lunges for Ayla's arm!\nGame 3.0s, real 5.0s: Its teeth find her: 5 damage.\nGame 3.0s, real 5.0s: Round 2: Ayla's turn. Ayla 25, wolf 12.",
                MustContain = ["new WaitForSecondsRealtime(1.5f)", "new WaitForSecondsRealtime(2f)", "private static void Log(string line)", "foreach (string step in _duel.WolfTurn())", "namespace Emberfall.Rules"],
                MustNotContain = ["real 3.5s", "5.0s"],
                Hint = "The wolf's waits are game time, so they stand still through the pause; the pauser's are real time, or Resume would never come.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Emberfall.Rules;

                    new GameObject("Grey Wolf").AddComponent<WolfTurnTeller>();
                    new GameObject("Pauser").AddComponent<Pauser>();
                    Application.Run();

                    public class WolfTurnTeller : MonoBehaviour
                    {
                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        IEnumerator Start()
                        {
                            _duel.Attack();
                            Log(_duel.Message);
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(1f);
                                Log(step);
                            }

                            Log(_duel.Status);
                        }

                        private static void Log(string line)
                        {
                            Debug.Log($"Game {Time.time:F1}s, real {Time.unscaledTime:F1}s: {line}");
                        }
                    }

                    public class Pauser : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            yield return new WaitForSecondsRealtime(1.5f);
                            Debug.Log($"Game {Time.time:F1}s, real {Time.unscaledTime:F1}s: the game is paused.");
                            Time.timeScale = 0f;
                            yield return new WaitForSecondsRealtime(2f);
                            Debug.Log($"Game {Time.time:F1}s, real {Time.unscaledTime:F1}s: the game goes on.");
                            Time.timeScale = 1f;
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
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
                Id = "6.1.5.pc1",
                Title = "Pause the duel",
                Steps = """
                    1. Open Practice. Click Assets/Scripts/Game, make a MonoBehaviour Script called PauseMenu, replace everything in it with the code below, and save.
                    2. Open Assets/Scenes/Duel. Choose GameObject > UI (Canvas) > Button - TextMeshPro, rename it Pause, change its Text (TMP) child to say Pause, and set its Pos Y to -160, below Attack.
                    3. Click Canvas, then choose GameObject > UI (Canvas) > Panel, and rename it Pause Panel. Right-click Pause Panel and choose UI (Canvas) > Text - TextMeshPro; rename it Heading, type Paused into its text box, and set Font Size to 48 and Pos Y to 60. Right-click Pause Panel again and choose UI (Canvas) > Button - TextMeshPro; rename it Resume, change its label to Resume, and set its Pos Y to -40.
                    4. Click Canvas, add the PauseMenu script to it, and drag Pause Panel, Pause and Resume onto its three boxes. Save the scene.
                    5. Press Play. Click Attack, and while the wolf's turn is being told, click Pause. Wait five seconds, watching the duel behind the panel. Click Resume, let the wolf finish, and stop.

                    ```
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class PauseMenu : MonoBehaviour
                    {
                        [SerializeField] private GameObject _panel;
                        [SerializeField] private Button _pauseButton;
                        [SerializeField] private Button _resumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (_panel == null || _pauseButton == null || _resumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel and both buttons.");
                                return;
                            }

                            _pauseButton.onClick.AddListener(Pause);
                            _resumeButton.onClick.AddListener(Resume);
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private void Resume()
                        {
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (_panel == null || _pauseButton == null)
                            {
                                return;
                            }

                            _panel.SetActive(paused);
                            _pauseButton.interactable = !paused;
                        }
                    }
                    ```
                    """,
                Expected = """
                    At the start, the panel is hidden and Pause sits below Attack. Clicking Pause in the middle of the wolf's turn shows the Paused panel over the duel and greys out Pause. Behind it, the story stops mid-step: however long you wait, the message doesn't change. Resume hides the panel, and the wolf's turn carries on from the step it had reached, with the same pause before the next line as if nothing had happened.
                    """,
                Troubleshooting = """
                    - The story carries on behind the panel: Pause isn't setting `Time.timeScale = 0f;`. Copy the code again.
                    - Everything stays frozen after Resume: Resume isn't putting the time scale back. Check it sets `Time.timeScale = _timeScaleBefore;`.
                    - The panel shows from the start: PauseMenu's boxes aren't linked, so Start stopped with an error. Read the Console window, and drag the three objects onto its boxes.
                    - Pause Panel appeared under the wrong parent: it must be a child of Canvas. Drag it onto Canvas in the Hierarchy, at the bottom, so it's drawn over everything else.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.1.5.d1",
                Prompt = """
                    The pause menu opens and closes, but the game doesn't stop: the wolf's second howl comes at 2.0s of real time, while the menu is still showing. Fix Pause, so the howls wait while the menu's open:

                    ```text
                    [1] Pause
                    Game time 1.0s, real time 1.0s: the wolf howls.

                    [-] Pause
                    -- Paused --
                    [1] Resume

                    [1] Pause
                    Game time 2.0s, real time 3.5s: the wolf howls.
                    Game time 3.0s, real time 4.5s: the wolf howls.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    Button resume = AddButton(panel.transform, "Resume");

                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;
                    new GameObject("Grey Wolf").AddComponent<Howler>();
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(Resume);
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Show(true);
                        }

                        private void Resume()
                        {
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                        }
                    }

                    public class Howler : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int howl = 1; howl <= 3; howl++)
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the wolf howls.");
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[1] Pause\nGame time 1.0s, real time 1.0s: the wolf howls.\n\n[-] Pause\n-- Paused --\n[1] Resume\n\n[1] Pause\nGame time 2.0s, real time 3.5s: the wolf howls.\nGame time 3.0s, real time 4.5s: the wolf howls.",
                Hint = "Showing a menu doesn't stop anything by itself. What does Pause remember, but never change?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    Button resume = AddButton(panel.transform, "Resume");

                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;
                    new GameObject("Grey Wolf").AddComponent<Howler>();
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(Resume);
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private void Resume()
                        {
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                        }
                    }

                    public class Howler : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int howl = 1; howl <= 3; howl++)
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the wolf howls.");
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does setting Time.timeScale to 0 do?",
                null,
                ["It stops game time: Time.time stands still and Time.deltaTime is 0, while frames, Update and the UI go on", "It stops every script until it's set back", "It closes the game", "It stops the frames, like the Editor's pause button"],
                0,
                "Only game time stops. Unity keeps running frames, so a pause menu can still be drawn and clicked."),
            new QuizQuestion(
                "Which of these waits ends while the game is paused?",
                null,
                ["new WaitForSecondsRealtime(1f)", "new WaitForSeconds(1f)", "Both", "Neither"],
                0,
                "WaitForSeconds counts game time, which has stopped. WaitForSecondsRealtime counts real time."),
            new QuizQuestion(
                "Why does Resume put back the time scale Pause remembered, rather than setting 1?",
                null,
                ["The game may have been slowed or sped up before the pause, and should come back the same", "Because 1 isn't allowed", "To make the pause last longer", "Because Pause sets it to 1"],
                0,
                "A slowing spell at 0.5 should still be there after the menu closes."),
            new QuizQuestion(
                "Is Update called while Time.timeScale is 0?",
                null,
                ["Yes, every frame, but Time.deltaTime is 0", "No, never", "Only every other frame", "Only if the script asks for it"],
                0,
                "Unity's manual says Update may be called just as often: each frame counts for no game time."),
            new QuizQuestion(
                "The pause menu's Quit to title button loads the title scene. What else must it do?",
                null,
                ["Set the time scale back, or the title screen starts frozen", "Nothing: a new scene resets the time scale", "Destroy the canvas first", "Call Application.Quit"],
                0,
                "Time scale belongs to the whole game and survives a scene load."),
        ],
        RecapCards =
        [
            new RecapCard("6.1.5.c1", "How do you pause a Unity game?", "Remember Time.timeScale, set it to 0, and show the pause menu. Game time stops; frames, Update and the UI go on."),
            new RecapCard("6.1.5.c2", "What stops at a time scale of 0?", "Time.time, Time.deltaTime (which is 0), WaitForSeconds and FixedUpdate."),
            new RecapCard("6.1.5.c3", "What keeps going at a time scale of 0?", "Update, buttons, yield return null, WaitForSecondsRealtime and Time.unscaledTime."),
            new RecapCard("6.1.5.c4", "How does Resume put things back?", "It sets Time.timeScale to the value Pause remembered, and hides the menu."),
        ],
    };

    private static LessonContent MenusThatWorkWhilePaused() => new()
    {
        LessonId = "6.1.6",
        Concept = """
            **Unscaled time** is time that keeps passing while the game is paused or slowed, such as Time.unscaledTime, for menus that should never stop. Lesson 6.1.5 stopped game time with a time scale of 0. Anything that has to move while the game's paused, the pause menu itself above all, runs on unscaled time instead.

            **Why you'd want it.** Clicking Resume in the middle of a fight shouldn't drop the player straight back under the wolf's teeth. A countdown, `Back in 3...`, `2...`, `1...`, gives them a moment to find their place. But the countdown runs while the game is still paused, so it can't wait with WaitForSeconds, which counts game time: it would wait for ever. The same goes for a menu that types itself in, a blinking cursor, or a clock of how long the player has been away.

            Think of a referee who has stopped the match clock. The players are still, but the referee's own stopwatch, in his pocket, keeps running, so he knows when the break is over.

            **Unity's unscaled time:**

            - `Time.unscaledTime`: the seconds of real time since the game started.
            - `Time.unscaledDeltaTime`: the real time since the last frame. Use it in Update for anything that should move while paused.
            - `new WaitForSecondsRealtime(1f)`: a wait in real time, for a coroutine.

            **The smallest program:** lesson 6.1.5's pause menu, with a text, `Count`, on its panel. Resume now starts a countdown, a coroutine on the pause menu:

            ```
            private IEnumerator CountDown()
            {
                if (CountText == null || ResumeButton == null)
                {
                    yield break;
                }

                ResumeButton.interactable = false;
                for (int count = 3; count >= 1; count--)
                {
                    CountText.text = $"Back in {count}...";
                    yield return new WaitForSecondsRealtime(1f);
                }

                CountText.text = "";
                Time.timeScale = _timeScaleBefore;
                Show(false);
            }
            ```

            Resume's listener is a lambda, `() => StartCoroutine(CountDown())`. Show greys out Resume whenever the game isn't paused, and the countdown greys it out too, so it can't be started twice. The wolf howls every second of game time, and the playtest clicks Pause, then Resume:

            ```text
            [1] Pause
            Game time 1.0s, real time 1.0s: the wolf howls.

            [-] Pause
            -- Paused --
            [1] Resume

            [-] Pause
            -- Paused --
            Back in 3...
            [-] Resume

            [-] Pause
            -- Paused --
            Back in 2...
            [-] Resume

            [-] Pause
            -- Paused --
            Back in 1...
            [-] Resume

            [1] Pause
            Game time 2.0s, real time 6.5s: the wolf howls.
            Game time 3.0s, real time 7.5s: the wolf howls.
            ```

            **Piece by piece:**

            - The game was paused at 1.5s. Resume, at 3.0s of real time, starts the countdown, but the game stays paused while it runs: the time scale isn't touched until the end.
            - `WaitForSecondsRealtime(1f)` ends a second of real time later, though game time stands still. Each count is a print of its own, a second apart.
            - After the last count, the time scale is put back and the panel hidden. Game time starts again from 1.5s, so the wolf's next howl, at 2.0s of game time, comes at 6.5s of real time.
            - CountDown runs on the pause menu, on the canvas, which is always active. Had it run on the panel, hiding the panel would have stopped it (lesson 5.8.3).

            **The rules:**

            1. Whatever should move while the game's paused uses unscaled time: Time.unscaledDeltaTime in Update, WaitForSecondsRealtime in coroutines.
            2. Whatever should stop with the game uses game time: Time.deltaTime and WaitForSeconds.
            3. Run a menu's coroutines on something that stays active while they run.
            4. Only put the time scale back once the menu has finished.

            **Common mistakes:**

            - A countdown that waits with WaitForSeconds while paused. It shows `Back in 3...`, and stays there.
            - A menu timer that adds up Time.deltaTime. It adds 0 every frame while paused.
            - Putting the time scale back as the countdown starts. The wolf moves while the player is still reading `Back in 3...`.
            - The other way round: game things on unscaled time. A torch that burns on Time.unscaledDeltaTime goes on burning while the game's paused.
            """,
        UnderTheHood = """
            **Two clocks, side by side.** Unity keeps game time and real time together, frame by frame. At a time scale of 1 they move as one; at 0.5, game time moves at half the speed of real time; at 0, only real time moves. Unity's own name for real time, in Time, is unscaled: not multiplied by the time scale.

            **What WaitForSecondsRealtime is.** Unity's scripting reference lists it as a CustomYieldInstruction: an object with a keepWaiting property, which Unity asks once a frame whether the coroutine should go on waiting. It counts real time, so the time scale doesn't affect it. WaitForSeconds is counted in game time instead.

            **Which to choose.** Ask of everything that moves: should it stop when the game's paused? The wolf, a torch, a trap's fuse: yes, so game time. The pause menu, a countdown back into the game, a cursor blinking in a menu: no, so unscaled time.

            **On your phone.** Sharpen counts real time a frame at a time, exactly a thirtieth of a second per frame whatever the time scale, so a check's real-time waits end on frames you can name, every run. Time.unscaledDeltaTime is always a thirtieth of a second; Time.deltaTime is that, times the time scale.
            """,
        Examples =
        [
            new WorkedExample(
                "Back in 3",
                """
                using System.Collections;
                using Sharpen.Engine;
                using Sharpen.Engine.UI;
                using TMPro;

                Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                Button pause = AddButton(canvas.transform, "Pause");
                GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                heading.text = "Paused";
                heading.fontSize = 48;
                TextMeshProUGUI count = AddChild<TextMeshProUGUI>(panel.transform, "Count");
                Button resume = AddButton(panel.transform, "Resume");

                PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                menu.Panel = panel;
                menu.CountText = count;
                menu.PauseButton = pause;
                menu.ResumeButton = resume;
                new GameObject("Grey Wolf").AddComponent<Howler>();
                new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                public class PauseMenu : MonoBehaviour
                {
                    public GameObject? Panel;
                    public TextMeshProUGUI? CountText;
                    public Button? PauseButton;
                    public Button? ResumeButton;

                    private float _timeScaleBefore = 1f;

                    void Start()
                    {
                        if (Panel == null || CountText == null || PauseButton == null || ResumeButton == null)
                        {
                            Debug.LogError($"{name} is missing a link. Link the panel, the count text and both buttons.");
                            return;
                        }

                        PauseButton.onClick.AddListener(Pause);
                        ResumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));
                        Show(false);
                    }

                    private void Pause()
                    {
                        _timeScaleBefore = Time.timeScale;
                        Time.timeScale = 0f;
                        Show(true);
                    }

                    private IEnumerator CountDown()
                    {
                        if (CountText == null || ResumeButton == null)
                        {
                            yield break;
                        }

                        ResumeButton.interactable = false;
                        for (int count = 3; count >= 1; count--)
                        {
                            CountText.text = $"Back in {count}...";
                            yield return new WaitForSecondsRealtime(1f);
                        }

                        CountText.text = "";
                        Time.timeScale = _timeScaleBefore;
                        Show(false);
                    }

                    private void Show(bool paused)
                    {
                        if (Panel == null || PauseButton == null || ResumeButton == null)
                        {
                            return;
                        }

                        Panel.SetActive(paused);
                        PauseButton.interactable = !paused;
                        ResumeButton.interactable = paused;
                    }
                }

                public class Howler : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        for (int howl = 1; howl <= 3; howl++)
                        {
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the wolf howls.");
                        }
                    }
                }

                public class Playtest : MonoBehaviour
                {
                    public Button[] Clicks = [];

                    IEnumerator Start()
                    {
                        foreach (Button button in Clicks)
                        {
                            yield return new WaitForSecondsRealtime(1.5f);
                            if (button.interactable)
                            {
                                button.onClick.Invoke();
                            }
                            else
                            {
                                Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                            }
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                [1] Pause
                Game time 1.0s, real time 1.0s: the wolf howls.

                [-] Pause
                -- Paused --
                [1] Resume

                [-] Pause
                -- Paused --
                Back in 3...
                [-] Resume

                [-] Pause
                -- Paused --
                Back in 2...
                [-] Resume

                [-] Pause
                -- Paused --
                Back in 1...
                [-] Resume

                [1] Pause
                Game time 2.0s, real time 6.5s: the wolf howls.
                Game time 3.0s, real time 7.5s: the wolf howls.
                ```

                The countdown text is empty until the countdown starts, and an empty text isn't printed, so the paused menu first shows just its heading and Resume. Then the count appears and changes every real second, with both buttons greyed out. Only when it reaches the end does the game come back.

                The wolf's second howl was due at 2.0s of game time, and game time stopped at 1.5s. Paused for four and a half seconds in all, the menu and its countdown included, the howl comes at 6.5s of real time.

                **Try this:** change `WaitForSecondsRealtime(1f)` to `WaitForSeconds(1f)` in CountDown. The menu shows `Back in 3...` and never moves on, and the check runs out of time: game time can't pass while the game waits for game time to pass.
                """),
            new WorkedExample(
                "How long the player was away",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Away Clock").AddComponent<AwayClock>();
                Application.Run();

                public class AwayClock : MonoBehaviour
                {
                    private float _awayReal;
                    private float _awayGame;

                    IEnumerator Start()
                    {
                        yield return new WaitForSecondsRealtime(1f);
                        Time.timeScale = 0f;
                        Debug.Log($"Paused at {Time.unscaledTime:F1}s of real time.");
                        yield return new WaitForSecondsRealtime(2.5f);
                        Time.timeScale = 1f;
                        Debug.Log($"Resumed at {Time.unscaledTime:F1}s. Away for {_awayReal:F1}s of real time, {_awayGame:F1}s of game time.");
                        Application.Quit();
                    }

                    void Update()
                    {
                        if (Time.timeScale == 0f)
                        {
                            _awayReal += Time.unscaledDeltaTime;
                            _awayGame += Time.deltaTime;
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Paused at 1.0s of real time.
                Resumed at 3.5s. Away for 2.5s of real time, 0.0s of game time.
                ```

                Update adds up two clocks while the game's paused: Time.unscaledDeltaTime, real time, and Time.deltaTime, game time. Over the two and a half seconds of the pause, real time added up to 2.5s and game time to nothing.

                A menu can show the first, such as `Away for 2.5s`. A timer meant to stop with the game uses the second.

                **Try this:** take the if out of Update, so both clocks count all the time. Real time comes to 3.5s; game time to 1.0s, the second before the pause.
                """),
            new WorkedExample(
                "A countdown stuck at 3",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Countdown").AddComponent<StuckCountdown>();
                Application.Run();

                public class StuckCountdown : MonoBehaviour
                {
                    private int _count;

                    IEnumerator Start()
                    {
                        Time.timeScale = 0f;
                        StartCoroutine(CountDown());
                        yield return new WaitForSecondsRealtime(5f);
                        Debug.Log($"{Time.unscaledTime:F1}s of real time later, the countdown still says {_count}.");
                        Application.Quit();
                    }

                    private IEnumerator CountDown()
                    {
                        for (_count = 3; _count >= 1; _count--)
                        {
                            Debug.Log($"Back in {_count}...");
                            yield return new WaitForSeconds(1f);
                        }

                        Time.timeScale = 1f;
                        Debug.Log("The game goes on.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Back in 3...
                5.0s of real time later, the countdown still says 3.
                ```

                The mistake, on purpose. The countdown waits with WaitForSeconds while the time scale is 0, so its first wait never ends, and the game never comes back. Start's own wait is real time, so it does end, five real seconds in, and reports that the countdown hasn't moved. Then it quits, so the check ends.

                **Try this:** change the countdown's wait to `new WaitForSecondsRealtime(1f)`. It counts 3, 2, 1 and says `The game goes on.` before Start's report, which now says the count reached 0.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                private IEnumerator CountDown()
                {
                    for (int count = 3; count >= 1; count--)
                    {
                        CountText.text = $"Back in {count}...";
                        yield return new WaitForSeconds(1f);
                    }

                    Time.timeScale = _timeScaleBefore;
                }

                // Started by Resume while Time.timeScale is 0.
                """,
                "What does the player see?",
                ["Back in 3..., for ever: the wait counts game time, which is stopped", "Back in 3, 2, 1, a second apart", "The game comes back at once", "Back in 1... straight away"],
                0,
                "WaitForSeconds needs game time to pass, and game time only passes once the countdown has finished. Use WaitForSecondsRealtime."),
            new PredictQuestion(
                """
                void Update()
                {
                    _awayFor += Time.unscaledDeltaTime;
                }

                // The game is paused for 2 seconds of real time.
                """,
                "How much does _awayFor go up during the pause?",
                ["About 2 seconds", "Nothing", "It depends on the time scale before the pause", "One frame's worth"],
                0,
                "Unscaled delta time is real time between frames, which the time scale doesn't change."),
            new PredictQuestion(
                """
                // The countdown runs on a script on Pause Panel itself,
                // and its first line hides the panel:
                private IEnumerator CountDown()
                {
                    gameObject.SetActive(false);
                    yield return new WaitForSecondsRealtime(3f);
                    Time.timeScale = 1f;
                }
                """,
                "What happens when Resume starts it?",
                ["The panel hides and the game stays paused for good: switching off a game object stops its coroutines", "The game resumes after 3 seconds", "The game resumes at once", "It doesn't compile"],
                0,
                "A coroutine stops when its game object becomes inactive (lesson 5.8.3). Keep a menu's coroutines on something that stays active, such as the canvas."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.1.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Back in 2",
                Prompt = """
                    This is the lesson's pause menu. Make the countdown start from 2 instead of 3, so the game comes back a second sooner:

                    ```text
                    [1] Pause
                    Game time 1.0s, real time 1.0s: the wolf howls.

                    [-] Pause
                    -- Paused --
                    [1] Resume

                    [-] Pause
                    -- Paused --
                    Back in 2...
                    [-] Resume

                    [-] Pause
                    -- Paused --
                    Back in 1...
                    [-] Resume

                    [1] Pause
                    Game time 2.0s, real time 5.5s: the wolf howls.
                    Game time 3.0s, real time 6.5s: the wolf howls.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    TextMeshProUGUI count = AddChild<TextMeshProUGUI>(panel.transform, "Count");
                    Button resume = AddButton(panel.transform, "Resume");

                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.CountText = count;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;
                    new GameObject("Grey Wolf").AddComponent<Howler>();
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public TextMeshProUGUI? CountText;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || CountText == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel, the count text and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private IEnumerator CountDown()
                        {
                            if (CountText == null || ResumeButton == null)
                            {
                                yield break;
                            }

                            ResumeButton.interactable = false;
                            for (int count = 3; count >= 1; count--)
                            {
                                CountText.text = $"Back in {count}...";
                                yield return new WaitForSecondsRealtime(1f);
                            }

                            CountText.text = "";
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                            ResumeButton.interactable = paused;
                        }
                    }

                    public class Howler : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int howl = 1; howl <= 3; howl++)
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the wolf howls.");
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[1] Pause\nGame time 1.0s, real time 1.0s: the wolf howls.\n\n[-] Pause\n-- Paused --\n[1] Resume\n\n[-] Pause\n-- Paused --\nBack in 2...\n[-] Resume\n\n[-] Pause\n-- Paused --\nBack in 1...\n[-] Resume\n\n[1] Pause\nGame time 2.0s, real time 5.5s: the wolf howls.\nGame time 3.0s, real time 6.5s: the wolf howls.",
                MustContain = ["for (int count = 2; count >= 1; count--)"],
                MustNotContain = ["5.5s"],
                Hint = "Only the for loop's starting count changes. The waits are still a second of real time each.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    TextMeshProUGUI count = AddChild<TextMeshProUGUI>(panel.transform, "Count");
                    Button resume = AddButton(panel.transform, "Resume");

                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.CountText = count;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;
                    new GameObject("Grey Wolf").AddComponent<Howler>();
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public TextMeshProUGUI? CountText;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || CountText == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel, the count text and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private IEnumerator CountDown()
                        {
                            if (CountText == null || ResumeButton == null)
                            {
                                yield break;
                            }

                            ResumeButton.interactable = false;
                            for (int count = 2; count >= 1; count--)
                            {
                                CountText.text = $"Back in {count}...";
                                yield return new WaitForSecondsRealtime(1f);
                            }

                            CountText.text = "";
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                            ResumeButton.interactable = paused;
                        }
                    }

                    public class Howler : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int howl = 1; howl <= 3; howl++)
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the wolf howls.");
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Counting while paused",
                Prompt = """
                    Write a program with a game object called `Menu Clock` holding a script `MenuClock`. Its `IEnumerator Start()` pauses the game, then counts three seconds of real time with a for loop, waiting a real second before logging each, along with the game time to one decimal place. Then it sets the time scale back to 1 and logs that it's back to the game:

                    ```text
                    Paused for 1s. Game time is still 0.0s.
                    Paused for 2s. Game time is still 0.0s.
                    Paused for 3s. Game time is still 0.0s.
                    Back to the game.
                    ```
                    """,
                ExpectedOutput = "Paused for 1s. Game time is still 0.0s.\nPaused for 2s. Game time is still 0.0s.\nPaused for 3s. Game time is still 0.0s.\nBack to the game.",
                MustContain = ["Time.timeScale = 0f;", "new WaitForSecondsRealtime(1f)", "{Time.time:F1}"],
                MustNotContain = ["Paused for 1s", "0.0s"],
                Hint = "While the game's paused, only a real-time wait can end. Game time doesn't move, so every line shows the same game time.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Menu Clock").AddComponent<MenuClock>();
                    Application.Run();

                    public class MenuClock : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            Time.timeScale = 0f;
                            for (int seconds = 1; seconds <= 3; seconds++)
                            {
                                yield return new WaitForSecondsRealtime(1f);
                                Debug.Log($"Paused for {seconds}s. Game time is still {Time.time:F1}s.");
                            }

                            Time.timeScale = 1f;
                            Debug.Log("Back to the game.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Two clocks",
                Prompt = """
                    Write a program with a game object called `Two Clocks` holding a script `TwoClocks`, with private floats `_real` and `_game`. Its Update adds Time.unscaledDeltaTime to `_real` and Time.deltaTime to `_game`, every frame.

                    Its `IEnumerator Start()` waits a real second, pauses the game, waits another real second, sets the time scale back to 1, waits a second of game time, then logs both clocks, each to one decimal place, and quits:

                    ```text
                    Real time counted 3.0s; game time counted 2.0s.
                    ```

                    Three seconds passed; the game was paused for one of them.
                    """,
                ExpectedOutput = "Real time counted 3.0s; game time counted 2.0s.",
                MustContain = ["_real += Time.unscaledDeltaTime;", "_game += Time.deltaTime;", "new WaitForSecondsRealtime(1f)", "Application.Quit();"],
                MustNotContain = ["3.0s", "2.0s"],
                Hint = "Update adds to both clocks every frame, paused or not. The time scale decides how much the game clock gets.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Two Clocks").AddComponent<TwoClocks>();
                    Application.Run();

                    public class TwoClocks : MonoBehaviour
                    {
                        private float _real;
                        private float _game;

                        IEnumerator Start()
                        {
                            yield return new WaitForSecondsRealtime(1f);
                            Time.timeScale = 0f;
                            yield return new WaitForSecondsRealtime(1f);
                            Time.timeScale = 1f;
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"Real time counted {_real:F1}s; game time counted {_game:F1}s.");
                            Application.Quit();
                        }

                        void Update()
                        {
                            _real += Time.unscaledDeltaTime;
                            _game += Time.deltaTime;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.6.e4",
                Tier = ExerciseTier.Core,
                Title = "The timer that stood still",
                Prompt = """
                    This pause menu's timer should count how long the player was away, but it says `Away for 0.0s.`: it adds up the wrong time. Fix it so it counts real time:

                    ```text
                    Away for 2.0s.
                    ```
                    """,
                StarterCode = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Away Timer").AddComponent<AwayTimer>();
                    Application.Run();

                    public class AwayTimer : MonoBehaviour
                    {
                        private float _away;

                        IEnumerator Start()
                        {
                            Time.timeScale = 0f;
                            yield return new WaitForSecondsRealtime(2f);
                            Time.timeScale = 1f;
                            Debug.Log($"Away for {_away:F1}s.");
                            Application.Quit();
                        }

                        void Update()
                        {
                            if (Time.timeScale == 0f)
                            {
                                _away += Time.deltaTime;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Away for 2.0s.",
                MustContain = ["_away += Time.unscaledDeltaTime;"],
                MustNotContain = ["2.0s"],
                Hint = "While the game's paused, Time.deltaTime is 0 every frame. Which delta time doesn't care about the time scale?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Away Timer").AddComponent<AwayTimer>();
                    Application.Run();

                    public class AwayTimer : MonoBehaviour
                    {
                        private float _away;

                        IEnumerator Start()
                        {
                            Time.timeScale = 0f;
                            yield return new WaitForSecondsRealtime(2f);
                            Time.timeScale = 1f;
                            Debug.Log($"Away for {_away:F1}s.");
                            Application.Quit();
                        }

                        void Update()
                        {
                            if (Time.timeScale == 0f)
                            {
                                _away += Time.unscaledDeltaTime;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A title that types itself",
                Prompt = """
                    Write a program with a game object called `Paused Title` holding a script `PausedTitle`, with `private const string Title = "Paused";`. Its `IEnumerator Start()` pauses the game, then types the title like lesson 5.8.6's typewriter: for each length from 1 to the title's Length, it logs the real time and that many letters, with Substring, then waits a tenth of a second of real time. Last, it logs the game time, and sets the time scale back to 1:

                    ```text
                    0.0s: P
                    0.1s: Pa
                    0.2s: Pau
                    0.3s: Paus
                    0.4s: Pause
                    0.5s: Paused
                    Game time is still 0.0s.
                    ```
                    """,
                ExpectedOutput = "0.0s: P\n0.1s: Pa\n0.2s: Pau\n0.3s: Paus\n0.4s: Pause\n0.5s: Paused\nGame time is still 0.0s.",
                MustContain = ["new WaitForSecondsRealtime(0.1f)", "Title.Substring(0, letters)", "Time.timeScale = 0f;"],
                MustNotContain = ["\"Pa\"", "0.5s"],
                Hint = "Substring(0, letters) gives the first letters of the title. The wait is real time, or the second letter would never come.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Paused Title").AddComponent<PausedTitle>();
                    Application.Run();

                    public class PausedTitle : MonoBehaviour
                    {
                        private const string Title = "Paused";

                        IEnumerator Start()
                        {
                            Time.timeScale = 0f;
                            for (int letters = 1; letters <= Title.Length; letters++)
                            {
                                Debug.Log($"{Time.unscaledTime:F1}s: {Title.Substring(0, letters)}");
                                yield return new WaitForSecondsRealtime(0.1f);
                            }

                            Debug.Log($"Game time is still {Time.time:F1}s.");
                            Time.timeScale = 1f;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the countdown",
                Prompt = """
                    Without looking back, write a program with a game object called `Countdown` holding a script `Countdown`. Its `IEnumerator Start()` pauses the game, counts down from 3 to 1, logging each count with the real time and waiting a real second after it, then sets the time scale back to 1 and logs that the game goes on, with the game time:

                    ```text
                    Real 0.0s: back in 3...
                    Real 1.0s: back in 2...
                    Real 2.0s: back in 1...
                    Real 3.0s: the game goes on, at game time 0.0s.
                    ```
                    """,
                ExpectedOutput = "Real 0.0s: back in 3...\nReal 1.0s: back in 2...\nReal 2.0s: back in 1...\nReal 3.0s: the game goes on, at game time 0.0s.",
                MustContain = ["Time.timeScale = 0f;", "new WaitForSecondsRealtime(1f)", "{Time.unscaledTime:F1}", "Time.timeScale = 1f;"],
                MustNotContain = ["back in 3", "3.0s"],
                Hint = "Pause first, count in a for loop with a real-time wait, and only then put the time scale back.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;

                    new GameObject("Countdown").AddComponent<Countdown>();
                    Application.Run();

                    public class Countdown : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            Time.timeScale = 0f;
                            for (int count = 3; count >= 1; count--)
                            {
                                Debug.Log($"Real {Time.unscaledTime:F1}s: back in {count}...");
                                yield return new WaitForSecondsRealtime(1f);
                            }

                            Time.timeScale = 1f;
                            Debug.Log($"Real {Time.unscaledTime:F1}s: the game goes on, at game time {Time.time:F1}s.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Paused for how long?",
                Prompt = """
                    Give lesson 6.1.5's pause menu a text, `Away`, between its heading and Resume, that counts how long the game's been paused. The menu's public fields are `Panel`, `AwayText`, `PauseButton` and `ResumeButton`. Pause, after showing the panel, starts a coroutine `CountAway`: while the time scale is 0, it shows `Paused for 0s`, `Paused for 1s` and so on, waiting a real second between them. Resume puts the time scale back and hides the panel, as before, and CountAway ends by itself, since the time scale isn't 0 any more.

                    Use the helpers AddChild and AddButton from unit 5.9, and lesson 6.1.5's Playtest with its wait changed to two and a half seconds of real time. It clicks Pause, then Resume:

                    ```text
                    [1] Pause

                    [-] Pause
                    -- Paused --
                    Paused for 0s
                    [1] Resume

                    [-] Pause
                    -- Paused --
                    Paused for 1s
                    [1] Resume

                    [-] Pause
                    -- Paused --
                    Paused for 2s
                    [1] Resume

                    [1] Pause
                    ```
                    """,
                ExpectedOutput = "[1] Pause\n\n[-] Pause\n-- Paused --\nPaused for 0s\n[1] Resume\n\n[-] Pause\n-- Paused --\nPaused for 1s\n[1] Resume\n\n[-] Pause\n-- Paused --\nPaused for 2s\n[1] Resume\n\n[1] Pause",
                MustContain = ["StartCoroutine(CountAway());", "while (Time.timeScale == 0f", "new WaitForSecondsRealtime(1f)", "AwayText.text = $\"Paused for {seconds}s\";"],
                MustNotContain = ["Paused for 1s", "Paused for 2s"],
                Hint = "CountAway's while loop checks the time scale each time round, so Resume stops it without needing StopCoroutine.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    TextMeshProUGUI away = AddChild<TextMeshProUGUI>(panel.transform, "Away");
                    Button resume = AddButton(panel.transform, "Resume");

                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.AwayText = away;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public TextMeshProUGUI? AwayText;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || AwayText == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel, the away text and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(Resume);
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                            StartCoroutine(CountAway());
                        }

                        private void Resume()
                        {
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private IEnumerator CountAway()
                        {
                            int seconds = 0;
                            while (Time.timeScale == 0f && AwayText != null)
                            {
                                AwayText.text = $"Paused for {seconds}s";
                                yield return new WaitForSecondsRealtime(1f);
                                seconds++;
                            }
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(2.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The wolf waits for the count",
                Prompt = """
                    Put the lesson's pause menu, with its countdown, over the wolf's turn told on the clock. Put lesson 6.1.4's TurnLoop and Duel in namespace Emberfall.Rules at the bottom.

                    A game object `Grey Wolf` holds lesson 6.1.5's `WolfTurnTeller`, with a private Duel rolling 5, 3 and 6: its Start makes Ayla attack, then tells the wolf's steps a second of game time apart, then the status, every line through a `private static void Log(string line)` that adds both times. The set-up lines are the lesson's, with the wolf's teller in place of the howler. Use the helpers AddChild and AddButton from unit 5.9, and lesson 6.1.5's Playtest, which waits a second and a half of real time before each click. It clicks Pause, then Resume:

                    ```text
                    Game 0.0s, real 0.0s: Ayla strikes for 8.
                    [1] Pause
                    Game 1.0s, real 1.0s: The wolf circles, growling.

                    [-] Pause
                    -- Paused --
                    [1] Resume

                    [-] Pause
                    -- Paused --
                    Back in 3...
                    [-] Resume

                    [-] Pause
                    -- Paused --
                    Back in 2...
                    [-] Resume

                    [-] Pause
                    -- Paused --
                    Back in 1...
                    [-] Resume

                    [1] Pause
                    Game 2.0s, real 6.5s: It lunges for Ayla's arm!
                    Game 3.0s, real 7.5s: Its teeth find her: 5 damage.
                    Game 3.0s, real 7.5s: Round 2: Ayla's turn. Ayla 25, wolf 12.
                    ```

                    The story stops mid-turn, and only carries on once the countdown is over.
                    """,
                ExpectedOutput = "Game 0.0s, real 0.0s: Ayla strikes for 8.\n[1] Pause\nGame 1.0s, real 1.0s: The wolf circles, growling.\n\n[-] Pause\n-- Paused --\n[1] Resume\n\n[-] Pause\n-- Paused --\nBack in 3...\n[-] Resume\n\n[-] Pause\n-- Paused --\nBack in 2...\n[-] Resume\n\n[-] Pause\n-- Paused --\nBack in 1...\n[-] Resume\n\n[1] Pause\nGame 2.0s, real 6.5s: It lunges for Ayla's arm!\nGame 3.0s, real 7.5s: Its teeth find her: 5 damage.\nGame 3.0s, real 7.5s: Round 2: Ayla's turn. Ayla 25, wolf 12.",
                MustContain = ["StartCoroutine(CountDown())", "new WaitForSecondsRealtime(1f)", "new WaitForSeconds(1f)", "foreach (string step in _duel.WolfTurn())", "namespace Emberfall.Rules"],
                MustNotContain = ["real 6.5s", "7.5s"],
                Hint = "Nothing in the teller changes for the menu: it waits game time, so it stops when the game does. The countdown waits real time, so it can end while the game's stopped.",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    TextMeshProUGUI count = AddChild<TextMeshProUGUI>(panel.transform, "Count");
                    Button resume = AddButton(panel.transform, "Resume");

                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.CountText = count;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;
                    new GameObject("Grey Wolf").AddComponent<WolfTurnTeller>();
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public TextMeshProUGUI? CountText;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || CountText == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel, the count text and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private IEnumerator CountDown()
                        {
                            if (CountText == null || ResumeButton == null)
                            {
                                yield break;
                            }

                            ResumeButton.interactable = false;
                            for (int count = 3; count >= 1; count--)
                            {
                                CountText.text = $"Back in {count}...";
                                yield return new WaitForSecondsRealtime(1f);
                            }

                            CountText.text = "";
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                            ResumeButton.interactable = paused;
                        }
                    }

                    public class WolfTurnTeller : MonoBehaviour
                    {
                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        IEnumerator Start()
                        {
                            _duel.Attack();
                            Log(_duel.Message);
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(1f);
                                Log(step);
                            }

                            Log(_duel.Status);
                        }

                        private static void Log(string line)
                        {
                            Debug.Log($"Game {Time.time:F1}s, real {Time.unscaledTime:F1}s: {line}");
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int bite = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add($"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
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
                Id = "6.1.6.pc1",
                Title = "A countdown back to the duel",
                Steps = """
                    1. Open Practice, and open Assets/Scripts/Game/PauseMenu in your code editor. Replace everything in it with the code below: lesson 6.1.5's menu, whose Resume now counts down in real time. Save it.
                    2. Open Assets/Scenes/Duel. Right-click Pause Panel and choose UI (Canvas) > Text - TextMeshPro. Rename it Count, delete the words in its text box so it starts empty, and set its Pos Y to 10, between Heading and Resume.
                    3. Click Canvas, and drag Count onto the Count Text box of its Pause Menu component. Save the scene.
                    4. Press Play. Click Attack, and while the wolf's turn is told, click Pause. Then click Resume, and watch both the countdown and the duel behind it. Let the fight go on a little, then stop.

                    ```
                    using System.Collections;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class PauseMenu : MonoBehaviour
                    {
                        [SerializeField] private GameObject _panel;
                        [SerializeField] private TextMeshProUGUI _countText;
                        [SerializeField] private Button _pauseButton;
                        [SerializeField] private Button _resumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (_panel == null || _countText == null || _pauseButton == null || _resumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel, the count text and both buttons.");
                                return;
                            }

                            _pauseButton.onClick.AddListener(Pause);
                            _resumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private IEnumerator CountDown()
                        {
                            _resumeButton.interactable = false;
                            for (int count = 3; count >= 1; count--)
                            {
                                _countText.text = $"Back in {count}...";
                                yield return new WaitForSecondsRealtime(1f);
                            }

                            _countText.text = "";
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (_panel == null || _pauseButton == null || _resumeButton == null)
                            {
                                return;
                            }

                            _panel.SetActive(paused);
                            _pauseButton.interactable = !paused;
                            _resumeButton.interactable = paused;
                        }
                    }
                    ```
                    """,
                Expected = """
                    Pause stops the wolf's story mid-step, as in lesson 6.1.5. Resume greys itself out and shows `Back in 3...`, `Back in 2...` and `Back in 1...`, a second apart, while the duel behind the panel stays frozen. Only after the last count does the panel close and the wolf's turn carry on, from the step it had reached.
                    """,
                Troubleshooting = """
                    - The countdown sticks at 3: its wait is WaitForSeconds. It must be `new WaitForSecondsRealtime(1f)`.
                    - The duel moves during the countdown: `Time.timeScale = _timeScaleBefore;` is before the loop. It belongs after it.
                    - `Pause Menu is missing a link`: the Count Text box is empty. Drag Count onto it.
                    - Nothing happens when Resume is clicked, and the Console window says the coroutine couldn't be started because the game object is inactive: PauseMenu is on Pause Panel. Remove it there, and add it to Canvas, which is always active.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.1.6.d1",
                Prompt = """
                    The countdown is meant to give the player a moment before the game comes back, but the wolf howls while it's still counting: its second howl comes at 3.5s of real time, under `Back in 3...`. Fix CountDown so the game stays paused until the count is over:

                    ```text
                    [1] Pause
                    Game time 1.0s, real time 1.0s: the wolf howls.

                    [-] Pause
                    -- Paused --
                    [1] Resume

                    [-] Pause
                    -- Paused --
                    Back in 3...
                    [-] Resume

                    [-] Pause
                    -- Paused --
                    Back in 2...
                    [-] Resume

                    [-] Pause
                    -- Paused --
                    Back in 1...
                    [-] Resume

                    [1] Pause
                    Game time 2.0s, real time 6.5s: the wolf howls.
                    Game time 3.0s, real time 7.5s: the wolf howls.
                    ```
                    """,
                BrokenCode = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    TextMeshProUGUI count = AddChild<TextMeshProUGUI>(panel.transform, "Count");
                    Button resume = AddButton(panel.transform, "Resume");

                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.CountText = count;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;
                    new GameObject("Grey Wolf").AddComponent<Howler>();
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public TextMeshProUGUI? CountText;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || CountText == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel, the count text and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private IEnumerator CountDown()
                        {
                            if (CountText == null || ResumeButton == null)
                            {
                                yield break;
                            }

                            Time.timeScale = _timeScaleBefore;
                            ResumeButton.interactable = false;
                            for (int count = 3; count >= 1; count--)
                            {
                                CountText.text = $"Back in {count}...";
                                yield return new WaitForSecondsRealtime(1f);
                            }

                            CountText.text = "";
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                            ResumeButton.interactable = paused;
                        }
                    }

                    public class Howler : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int howl = 1; howl <= 3; howl++)
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the wolf howls.");
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "[1] Pause\nGame time 1.0s, real time 1.0s: the wolf howls.\n\n[-] Pause\n-- Paused --\n[1] Resume\n\n[-] Pause\n-- Paused --\nBack in 3...\n[-] Resume\n\n[-] Pause\n-- Paused --\nBack in 2...\n[-] Resume\n\n[-] Pause\n-- Paused --\nBack in 1...\n[-] Resume\n\n[1] Pause\nGame time 2.0s, real time 6.5s: the wolf howls.\nGame time 3.0s, real time 7.5s: the wolf howls.",
                Hint = "When should the time scale be put back: when the countdown starts, or when it ends?",
                Solution = """
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    TextMeshProUGUI count = AddChild<TextMeshProUGUI>(panel.transform, "Count");
                    Button resume = AddButton(panel.transform, "Resume");

                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.CountText = count;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;
                    new GameObject("Grey Wolf").AddComponent<Howler>();
                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [pause, resume];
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

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public TextMeshProUGUI? CountText;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || CountText == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel, the count text and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private IEnumerator CountDown()
                        {
                            if (CountText == null || ResumeButton == null)
                            {
                                yield break;
                            }

                            ResumeButton.interactable = false;
                            for (int count = 3; count >= 1; count--)
                            {
                                CountText.text = $"Back in {count}...";
                                yield return new WaitForSecondsRealtime(1f);
                            }

                            CountText.text = "";
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                            ResumeButton.interactable = paused;
                        }
                    }

                    public class Howler : MonoBehaviour
                    {
                        IEnumerator Start()
                        {
                            for (int howl = 1; howl <= 3; howl++)
                            {
                                yield return new WaitForSeconds(1f);
                                Debug.Log($"Game time {Time.time:F1}s, real time {Time.unscaledTime:F1}s: the wolf howls.");
                            }
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public Button[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach (Button button in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(1.5f);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is unscaled time?",
                null,
                ["Time that keeps passing while the game is paused or slowed, such as Time.unscaledTime", "Game time multiplied by the time scale", "Time that's only counted in FixedUpdate", "The time since the last scene loaded"],
                0,
                "Unscaled time is real time. The time scale doesn't change how fast it passes."),
            new QuizQuestion(
                "A pause menu's countdown runs while Time.timeScale is 0. Which wait should it use?",
                null,
                ["new WaitForSecondsRealtime(1f)", "new WaitForSeconds(1f)", "yield return null, thirty times", "Invoke with a delay of 1"],
                0,
                "WaitForSecondsRealtime counts real time, so it ends while the game's paused. WaitForSeconds would never end."),
            new QuizQuestion(
                "In Update, which delta time should a burning torch take off its fuel, so it stops burning while the game's paused?",
                null,
                ["Time.deltaTime", "Time.unscaledDeltaTime", "Either: they're the same", "Time.unscaledTime"],
                0,
                "The torch is part of the game, so it runs on game time, and stops with it."),
            new QuizQuestion(
                "Why does the countdown put the time scale back after its loop, not before?",
                null,
                ["So the game stays paused while the player reads the count", "Because WaitForSecondsRealtime needs the time scale at 0", "Because Show resets the time scale", "It makes no difference"],
                0,
                "Set before the loop, the game would come back as soon as Resume was clicked, under the countdown."),
            new QuizQuestion(
                "Why does the pause menu's countdown run on the canvas, not on the panel it hides?",
                null,
                ["Switching off a game object stops its coroutines, so hiding the panel would stop the countdown", "Panels can't run coroutines", "The canvas runs on unscaled time", "So the countdown can be clicked"],
                0,
                "Lesson 5.8.3: a coroutine stops when its game object becomes inactive."),
        ],
        RecapCards =
        [
            new RecapCard("6.1.6.c1", "What is unscaled time, and what's it for?", "Real time, which keeps passing while the game is paused or slowed: for menus and anything else that must keep moving."),
            new RecapCard("6.1.6.c2", "What are Unity's three unscaled-time tools?", "Time.unscaledTime, Time.unscaledDeltaTime, and WaitForSecondsRealtime for coroutines."),
            new RecapCard("6.1.6.c3", "What happens to a WaitForSeconds started while the game's paused?", "It doesn't end until game time moves again, so a countdown using it sticks at its first number."),
            new RecapCard("6.1.6.c4", "How does a resume countdown keep the game paused while it counts?", "It waits with WaitForSecondsRealtime, and only puts the time scale back after the last count."),
        ],
    };

    private static LessonContent ProjectTheDuelTurnByTurn() => new()
    {
        LessonId = "6.1.7",
        Concept = """
            **What you'll build:** a duel with a grey wolf, turn by turn, in Emberfall. A tested turn loop and tested rules decide everything; a humble screen script passes Attack and Defend to them and greys the buttons out on the wolf's turn; the wolf's turn is told a step at a time; and a pause menu stops it all, and counts the player back in. On your phone you build it a step at a time. At your PC you put the rules and their tests in Emberfall.Rules and Emberfall.Tests, the scripts in Emberfall.Game, build the Duel scene, and commit.

            **A sample run:** the finished duel's first moments, as your phone prints them. Ayla strikes, the wolf starts its turn, and the player pauses, then clicks Resume:

            ```text
            Round 1: Ayla's turn. Ayla 30, wolf 20.
            A grey wolf blocks the path.
            [1] Attack  [2] Defend
            [3] Pause

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            Ayla strikes for 8.
            [-] Attack  [-] Defend
            [1] Pause

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            The wolf circles, growling.
            [-] Attack  [-] Defend
            [1] Pause

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            The wolf circles, growling.
            [-] Attack  [-] Defend
            [-] Pause
            -- Paused --
            [1] Resume

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            The wolf circles, growling.
            [-] Attack  [-] Defend
            [-] Pause
            -- Paused --
            Back in 3...
            [-] Resume

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            The wolf circles, growling.
            [-] Attack  [-] Defend
            [-] Pause
            -- Paused --
            Back in 2...
            [-] Resume

            Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
            The wolf circles, growling.
            [-] Attack  [-] Defend
            [-] Pause
            -- Paused --
            Back in 1...
            [-] Resume
            ```

            **The plan:**

            1. The turn loop, with its tests.
            2. The duel's rules, Duel, with its tests: Attack, Defend, and the wolf's turn as steps, from a list of rolls.
            3. The screen: Attack and Defend buttons that pass the click on, a Show that redraws everything, and the wolf answering a second later.
            4. The wolf's turn told a step at a time, with Ayla's buttons locked until it's over.
            5. A pause menu that stops game time.
            6. A countdown back into the duel, in real time.

            Each step starts from your code for the step before, with the comment `// Emberfall: the duel, turn by turn` at the top. Steps 1 and 2 are tests of rules with no Unity in them. From step 3 the file is a program, and on your phone a file runs either its tests or its program, so step 3 takes the tests out: keep a copy, because at the PC they go into Emberfall.Tests.
            """,
        UnderTheHood = """
            **Rules first, with their tests.** Everything the duel decides, whose turn it is, what a strike does, what the wolf does and how it's told, is settled in steps 1 and 2, in plain C#, and tested before there's a screen at all. When the screen goes wrong later, the tests say it isn't the rules.

            **Then the humble screen.** Step 3's script only passes clicks on, shows what the rules say, and asks Unity to run the wolf's turn. There's nothing in it to test in Edit mode: you check it by watching it play, which is what the playtest's printout is.

            **Timing last.** Steps 4 to 6 change only when things happen, never what happens: the story's pace, the pause, the countdown. The rules don't change once step 2 is done, so their tests still pass.

            **Run it every step.** Each step's run shows the whole fight so far. If a step changes something it shouldn't, the printout changes too, and you see it at once. At the PC, run the tests before you commit, as lesson 5.11.8 said.
            """,
        Examples =
        [
            new WorkedExample(
                "A smaller pair: rules and their tests",
                """
                using NUnit.Framework;
                using Emberfall.Rules;

                public class SparringTests
                {
                    [Test]
                    public void Ayla_swings_first()
                    {
                        Sparring sparring = new Sparring();

                        Assert.That(sparring.Status, Is.EqualTo("Round 1: Ayla swings at the straw post. Hits so far: 0."));
                    }

                    [Test]
                    public void After_both_have_swung_it_is_round_2()
                    {
                        Sparring sparring = new Sparring();

                        sparring.Swing();
                        sparring.Swing();

                        Assert.That(sparring.Status, Is.EqualTo("Round 2: Ayla swings at the straw post. Hits so far: 2."));
                    }
                }

                namespace Emberfall.Rules
                {
                    public class TurnLoop
                    {
                        private readonly List<string> _fighters;
                        private int _index;

                        public TurnLoop(List<string> fighters)
                        {
                            if (fighters.Count == 0)
                            {
                                throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                            }

                            _fighters = new List<string>(fighters);
                            Round = 1;
                        }

                        public int Round { get; private set; }

                        public string Current => _fighters[_index];

                        public void Next()
                        {
                            _index++;
                            if (_index == _fighters.Count)
                            {
                                _index = 0;
                                Round++;
                            }
                        }
                    }

                    public class Sparring
                    {
                        private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Brom" });

                        public int Hits { get; private set; }

                        public string Status => $"Round {_turns.Round}: {_turns.Current} swings at the straw post. Hits so far: {Hits}.";

                        public void Swing()
                        {
                            Hits++;
                            _turns.Next();
                        }
                    }
                }
                """,
                """
                The report:

                ```text
                Passed: SparringTests.Ayla_swings_first
                Passed: SparringTests.After_both_have_swung_it_is_round_2
                ```

                The project's first two steps in miniature: a turn loop, a small rule that uses it, Sparring, and tests that pin down what it says. The tests check the whole status line, so a mistake in the round, the name or the count shows up in one place.

                **Try this:** make Swing count a hit only on Ayla's turn. The second test fails, and its message shows the line it got.
                """),
            new WorkedExample(
                "A smaller story you can pause",
                """
                using System.Collections;
                using Sharpen.Engine;

                new GameObject("Forge").AddComponent<Forge>();
                new GameObject("Break Time").AddComponent<BreakTime>();
                Application.Run();

                public class Forge : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        string[] steps = ["Brom heats the blade.", "He hammers it flat.", "He plunges it into the water."];
                        foreach (string step in steps)
                        {
                            yield return new WaitForSeconds(1f);
                            Debug.Log($"Game {Time.time:F1}s, real {Time.unscaledTime:F1}s: {step}");
                        }
                    }
                }

                public class BreakTime : MonoBehaviour
                {
                    IEnumerator Start()
                    {
                        yield return new WaitForSecondsRealtime(1.5f);
                        Time.timeScale = 0f;
                        Debug.Log("Paused.");
                        for (int count = 2; count >= 1; count--)
                        {
                            yield return new WaitForSecondsRealtime(1f);
                            Debug.Log($"Back in {count}...");
                        }

                        yield return new WaitForSecondsRealtime(1f);
                        Time.timeScale = 1f;
                        Debug.Log("Resumed.");
                    }
                }
                """,
                """
                This prints:

                ```text
                Game 1.0s, real 1.0s: Brom heats the blade.
                Paused.
                Back in 2...
                Back in 1...
                Resumed.
                Game 2.0s, real 5.0s: He hammers it flat.
                Game 3.0s, real 6.0s: He plunges it into the water.
                ```

                The project's last steps in miniature, without a screen. The forge's story waits in game time, so it stops while the game's paused. The break waits in real time, so it can count down and resume while game time stands still. The second step was due at 2.0s of game time, half a second after the pause, so it comes half a second after the resume.

                **Try this:** change the break's waits to WaitForSeconds. Its first wait still ends, before the pause, but none after it does: the check runs out of time.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                // Step 5's playtest:
                new GameObject("Playtest").AddComponent<Playtest>().Clicks = [(attack, 1f), (pause, 0.8f), (resume, 2f), (defend, 2.2f)];
                """,
                "Why does the playtest wait with WaitForSecondsRealtime?",
                ["It clicks Resume while game time is stopped, and a game-time wait would never end", "Because real time is faster", "So the wolf's turn is told in real time", "Because tuples need real time"],
                0,
                "The playtest stands in for the player, whose time never stops. After the Pause click, only a real-time wait can reach the Resume click."),
            new PredictQuestion(
                """
                // Step 6. The player clicks Pause between the wolf's first and second steps,
                // then Resume. The countdown takes 3 seconds of real time.
                """,
                "When is the wolf's second step shown?",
                ["Half a second of game time after the pause, which comes once the countdown has finished", "As soon as Resume is clicked", "During the countdown", "Never: the story was cancelled"],
                0,
                "Game time stops at the pause and only starts again after the countdown. The step still has the rest of its half second to wait."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "6.1.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the turn loop, tested",
                Prompt = """
                    Start the project from an empty file, with `// Emberfall: the duel, turn by turn` at the top, then `using NUnit.Framework;` and `using Emberfall.Rules;`. Write lesson 6.1.2's TurnLoop in namespace Emberfall.Rules, and the test fixture `TurnLoopTests`, with a [SetUp] method `LineUpTheFighters` making a turn loop of Ayla and the Grey Wolf, and four tests:

                    - `The_first_fighter_goes_first`: Ayla, in round 1.
                    - `Next_passes_the_turn_on`: after one Next, the Grey Wolf, still in round 1.
                    - `After_the_last_fighter_a_new_round_begins`: after two, Ayla in round 2.
                    - `An_empty_list_is_refused`: an ArgumentException whose ParamName is `"fighters"`.

                    ```text
                    Passed: TurnLoopTests.The_first_fighter_goes_first
                    Passed: TurnLoopTests.Next_passes_the_turn_on
                    Passed: TurnLoopTests.After_the_last_fighter_a_new_round_begins
                    Passed: TurnLoopTests.An_empty_list_is_refused
                    ```
                    """,
                ExpectedOutput = "Passed: TurnLoopTests.The_first_fighter_goes_first\nPassed: TurnLoopTests.Next_passes_the_turn_on\nPassed: TurnLoopTests.After_the_last_fighter_a_new_round_begins\nPassed: TurnLoopTests.An_empty_list_is_refused",
                MustContain = ["// Emberfall: the duel, turn by turn", "[SetUp]", "public void LineUpTheFighters()", "Assert.Throws<ArgumentException>(", "namespace Emberfall.Rules"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "These are lesson 6.1.2's tests and turn loop. Each test acts, then checks Current and Round, or the exception.",
                Solution = """
                    // Emberfall: the duel, turn by turn
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_empty_list_is_refused()
                        {
                            ArgumentException ex = Assert.Throws<ArgumentException>(() => new TurnLoop(new List<string>()));

                            Assert.That(ex.ParamName, Is.EqualTo("fighters"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the duel's rules, tested",
                Prompt = """
                    Add the duel's rules below TurnLoop: `Duel`, as lesson 6.1.4's second version, with Defend. Its constructor takes a `List<int>` of rolls, refuses an empty one and keeps a copy; HeroHealth starts at 30 and WolfHealth at 20; Message starts `A grey wolf blocks the path.`; it has IsOver, IsHerosTurn, Status, Attack, Defend, and WolfTurn, which gives back the wolf's three steps, ending `Its teeth find her: 5 damage.` or, if Ayla raised her shield, `Her shield takes the bite: 1 damage.`.

                    Then `DuelTests`, under TurnLoopTests, with a [SetUp] method `MeetTheWolf` making a Duel with the rolls 5, 3 and 6, and six tests:

                    - `Ayla_goes_first`: it's her turn, and Status says `Round 1: Ayla's turn. Ayla 30, wolf 20.`.
                    - `A_strike_does_8_and_passes_the_turn`: the wolf has 12, and it isn't Ayla's turn.
                    - `The_wolfs_turn_is_told_in_three_steps`: after a strike, three steps, the last `Its teeth find her: 5 damage.`, and Ayla has 25.
                    - `A_raised_shield_turns_the_bite_to_1`: after Defend, the last step is the shield's, and Ayla has 29.
                    - `Nobody_acts_out_of_turn`: WolfTurn on Ayla's turn gives no steps, and a second strike in a row does nothing, so the wolf has 12.
                    - `Three_strikes_win_the_duel`: strike, wolf, strike, wolf, strike: the duel is over, and Status says `The wolf falls. Ayla wins.`.

                    ```text
                    Passed: TurnLoopTests.The_first_fighter_goes_first
                    Passed: TurnLoopTests.Next_passes_the_turn_on
                    Passed: TurnLoopTests.After_the_last_fighter_a_new_round_begins
                    Passed: TurnLoopTests.An_empty_list_is_refused
                    Passed: DuelTests.Ayla_goes_first
                    Passed: DuelTests.A_strike_does_8_and_passes_the_turn
                    Passed: DuelTests.The_wolfs_turn_is_told_in_three_steps
                    Passed: DuelTests.A_raised_shield_turns_the_bite_to_1
                    Passed: DuelTests.Nobody_acts_out_of_turn
                    Passed: DuelTests.Three_strikes_win_the_duel
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the duel, turn by turn
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_empty_list_is_refused()
                        {
                            ArgumentException ex = Assert.Throws<ArgumentException>(() => new TurnLoop(new List<string>()));

                            Assert.That(ex.ParamName, Is.EqualTo("fighters"));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: TurnLoopTests.The_first_fighter_goes_first\nPassed: TurnLoopTests.Next_passes_the_turn_on\nPassed: TurnLoopTests.After_the_last_fighter_a_new_round_begins\nPassed: TurnLoopTests.An_empty_list_is_refused\nPassed: DuelTests.Ayla_goes_first\nPassed: DuelTests.A_strike_does_8_and_passes_the_turn\nPassed: DuelTests.The_wolfs_turn_is_told_in_three_steps\nPassed: DuelTests.A_raised_shield_turns_the_bite_to_1\nPassed: DuelTests.Nobody_acts_out_of_turn\nPassed: DuelTests.Three_strikes_win_the_duel",
                MustContain = ["public void MeetTheWolf()", "public List<string> WolfTurn()", "public void Defend()", "Is.EqualTo(\"The wolf falls. Ayla wins.\")", "% _bites.Count"],
                MustNotContain = ["Sharpen.Engine"],
                Hint = "The rules are lesson 6.1.4's exercise with Defend. In each test, act first, then check; Nobody_acts_out_of_turn keeps the steps WolfTurn gave back, to check there were none.",
                Solution = """
                    // Emberfall: the duel, turn by turn
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_empty_list_is_refused()
                        {
                            ArgumentException ex = Assert.Throws<ArgumentException>(() => new TurnLoop(new List<string>()));

                            Assert.That(ex.ParamName, Is.EqualTo("fighters"));
                        }
                    }

                    public class DuelTests
                    {
                        private Duel _duel = null!;

                        [SetUp]
                        public void MeetTheWolf()
                        {
                            _duel = new Duel(new List<int> { 5, 3, 6 });
                        }

                        [Test]
                        public void Ayla_goes_first()
                        {
                            Assert.That(_duel.IsHerosTurn, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("Round 1: Ayla's turn. Ayla 30, wolf 20."));
                        }

                        [Test]
                        public void A_strike_does_8_and_passes_the_turn()
                        {
                            _duel.Attack();

                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                            Assert.That(_duel.IsHerosTurn, Is.False);
                        }

                        [Test]
                        public void The_wolfs_turn_is_told_in_three_steps()
                        {
                            _duel.Attack();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps.Count, Is.EqualTo(3));
                            Assert.That(steps[2], Is.EqualTo("Its teeth find her: 5 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(25));
                        }

                        [Test]
                        public void A_raised_shield_turns_the_bite_to_1()
                        {
                            _duel.Defend();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps[2], Is.EqualTo("Her shield takes the bite: 1 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(29));
                        }

                        [Test]
                        public void Nobody_acts_out_of_turn()
                        {
                            List<string> steps = _duel.WolfTurn();
                            _duel.Attack();
                            _duel.Attack();

                            Assert.That(steps.Count, Is.EqualTo(0));
                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                        }

                        [Test]
                        public void Three_strikes_win_the_duel()
                        {
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();

                            Assert.That(_duel.IsOver, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("The wolf falls. Ayla wins."));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: buttons and a screen",
                Prompt = """
                    Now the engine comes in. On your phone a file runs either its tests or its program, so take both test fixtures out, and `using NUnit.Framework;` with them; keep a copy for the PC. Add `using System.Collections;`, `using Sharpen.Engine;`, `using Sharpen.Engine.UI;` and `using TMPro;` above `using Emberfall.Rules;`.

                    The set-up lines make a canvas holding `DuelScreen`, texts `Status` and `Message`, and a game object `Choices` with a HorizontalLayoutGroup holding the buttons `Attack` and `Defend`. Use the helpers AddChild and AddButton from unit 5.9. DuelScreen has public fields `StatusText`, `MessageText`, `AttackButton` and `DefendButton`, and a private Duel rolling 5, 3 and 6. Both listeners go through `Act(Action choice)`, which calls the choice, shows, and, if the duel goes on, invokes `WolfTurn` a second later. WolfTurn lets the rules take the wolf's turn, and shows. Show copies Status and Message, and greys out both buttons when it isn't Ayla's turn.

                    The playtest clicks like a player, and waits in real time, so in step 5 it can still click while the game's paused. Its clicks are a list of tuples: which button, and how long to wait before it.

                    ```
                    public class Playtest : MonoBehaviour
                    {
                        public (Button Button, float Wait)[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach ((Button button, float wait) in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(wait);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }
                    ```

                    Its clicks: `[(attack, 1f), (defend, 2f), (attack, 2f)]`.

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack  [2] Defend

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack  [-] Defend

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    Its teeth find her: 5 damage.
                    [1] Attack  [2] Defend

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    Ayla raises her shield.
                    [-] Attack  [-] Defend

                    Round 3: Ayla's turn. Ayla 24, wolf 12.
                    Her shield takes the bite: 1 damage.
                    [1] Attack  [2] Defend

                    Round 3: Grey Wolf's turn. Ayla 24, wolf 4.
                    Ayla strikes for 8.
                    [-] Attack  [-] Defend

                    Round 4: Ayla's turn. Ayla 18, wolf 4.
                    Its teeth find her: 6 damage.
                    [1] Attack  [2] Defend
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the duel, turn by turn
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_empty_list_is_refused()
                        {
                            ArgumentException ex = Assert.Throws<ArgumentException>(() => new TurnLoop(new List<string>()));

                            Assert.That(ex.ParamName, Is.EqualTo("fighters"));
                        }
                    }

                    public class DuelTests
                    {
                        private Duel _duel = null!;

                        [SetUp]
                        public void MeetTheWolf()
                        {
                            _duel = new Duel(new List<int> { 5, 3, 6 });
                        }

                        [Test]
                        public void Ayla_goes_first()
                        {
                            Assert.That(_duel.IsHerosTurn, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("Round 1: Ayla's turn. Ayla 30, wolf 20."));
                        }

                        [Test]
                        public void A_strike_does_8_and_passes_the_turn()
                        {
                            _duel.Attack();

                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                            Assert.That(_duel.IsHerosTurn, Is.False);
                        }

                        [Test]
                        public void The_wolfs_turn_is_told_in_three_steps()
                        {
                            _duel.Attack();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps.Count, Is.EqualTo(3));
                            Assert.That(steps[2], Is.EqualTo("Its teeth find her: 5 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(25));
                        }

                        [Test]
                        public void A_raised_shield_turns_the_bite_to_1()
                        {
                            _duel.Defend();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps[2], Is.EqualTo("Her shield takes the bite: 1 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(29));
                        }

                        [Test]
                        public void Nobody_acts_out_of_turn()
                        {
                            List<string> steps = _duel.WolfTurn();
                            _duel.Attack();
                            _duel.Attack();

                            Assert.That(steps.Count, Is.EqualTo(0));
                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                        }

                        [Test]
                        public void Three_strikes_win_the_duel()
                        {
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();

                            Assert.That(_duel.IsOver, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("The wolf falls. Ayla wins."));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack  [2] Defend\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack  [-] Defend\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nIts teeth find her: 5 damage.\n[1] Attack  [2] Defend\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nAyla raises her shield.\n[-] Attack  [-] Defend\n\nRound 3: Ayla's turn. Ayla 24, wolf 12.\nHer shield takes the bite: 1 damage.\n[1] Attack  [2] Defend\n\nRound 3: Grey Wolf's turn. Ayla 24, wolf 4.\nAyla strikes for 8.\n[-] Attack  [-] Defend\n\nRound 4: Ayla's turn. Ayla 18, wolf 4.\nIts teeth find her: 6 damage.\n[1] Attack  [2] Defend",
                MustContain = ["// Emberfall: the duel, turn by turn", "private void Act(Action choice)", "Invoke(nameof(WolfTurn), 1f);", "public (Button Button, float Wait)[] Clicks", "new WaitForSecondsRealtime(wait)"],
                MustNotContain = ["[Test]", "Round 1:"],
                Hint = "The wolf's whole turn happens in WolfTurn, a second after Ayla's; its message is the last step, which the rules have already made the Message.",
                Solution = """
                    // Emberfall: the duel, turn by turn
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button defend = AddButton(choices, "Defend");
                    screen.AttackButton = attack;
                    screen.DefendButton = defend;

                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [(attack, 1f), (defend, 2f), (attack, 2f)];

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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? DefendButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfTurn();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            DefendButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public (Button Button, float Wait)[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach ((Button button, float wait) in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(wait);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the wolf's turn, told",
                Prompt = """
                    Tell the wolf's turn a step at a time. In DuelScreen, Act starts a coroutine, `TellWolfTurn`, instead of the Invoke, and the old WolfTurn method goes. TellWolfTurn waits half a second of game time before each of the rules' steps, shows it in the message text, and only once they're all told calls Show, so Ayla's buttons stay greyed out until then. The playtest's clicks don't change:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack  [2] Defend

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack  [-] Defend

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    It lunges for Ayla's arm!
                    [-] Attack  [-] Defend

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    Its teeth find her: 5 damage.
                    [1] Attack  [2] Defend

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    Ayla raises her shield.
                    [-] Attack  [-] Defend

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    It lunges for Ayla's arm!
                    [-] Attack  [-] Defend

                    Round 3: Ayla's turn. Ayla 24, wolf 12.
                    Her shield takes the bite: 1 damage.
                    [1] Attack  [2] Defend

                    Round 3: Grey Wolf's turn. Ayla 24, wolf 4.
                    Ayla strikes for 8.
                    [-] Attack  [-] Defend

                    Round 3: Grey Wolf's turn. Ayla 24, wolf 4.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend

                    Round 3: Grey Wolf's turn. Ayla 24, wolf 4.
                    It lunges for Ayla's arm!
                    [-] Attack  [-] Defend

                    Round 4: Ayla's turn. Ayla 18, wolf 4.
                    Its teeth find her: 6 damage.
                    [1] Attack  [2] Defend
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the duel, turn by turn
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button defend = AddButton(choices, "Defend");
                    screen.AttackButton = attack;
                    screen.DefendButton = defend;

                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [(attack, 1f), (defend, 2f), (attack, 2f)];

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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? DefendButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                Invoke(nameof(WolfTurn), 1f);
                            }
                        }

                        private void WolfTurn()
                        {
                            _duel.WolfTurn();
                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            DefendButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public (Button Button, float Wait)[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach ((Button button, float wait) in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(wait);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack  [2] Defend\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack  [-] Defend\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nIt lunges for Ayla's arm!\n[-] Attack  [-] Defend\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nIts teeth find her: 5 damage.\n[1] Attack  [2] Defend\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nAyla raises her shield.\n[-] Attack  [-] Defend\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nIt lunges for Ayla's arm!\n[-] Attack  [-] Defend\n\nRound 3: Ayla's turn. Ayla 24, wolf 12.\nHer shield takes the bite: 1 damage.\n[1] Attack  [2] Defend\n\nRound 3: Grey Wolf's turn. Ayla 24, wolf 4.\nAyla strikes for 8.\n[-] Attack  [-] Defend\n\nRound 3: Grey Wolf's turn. Ayla 24, wolf 4.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n\nRound 3: Grey Wolf's turn. Ayla 24, wolf 4.\nIt lunges for Ayla's arm!\n[-] Attack  [-] Defend\n\nRound 4: Ayla's turn. Ayla 18, wolf 4.\nIts teeth find her: 6 damage.\n[1] Attack  [2] Defend",
                MustContain = ["private IEnumerator TellWolfTurn()", "StartCoroutine(TellWolfTurn());", "new WaitForSeconds(0.5f)", "foreach (string step in _duel.WolfTurn())"],
                MustNotContain = ["Invoke(nameof", "Round 1:"],
                Hint = "The foreach runs over `_duel.WolfTurn()`, with the wait and the message inside it, and Show after it.",
                Solution = """
                    // Emberfall: the duel, turn by turn
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button defend = AddButton(choices, "Defend");
                    screen.AttackButton = attack;
                    screen.DefendButton = defend;

                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [(attack, 1f), (defend, 2f), (attack, 2f)];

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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? DefendButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(0.5f);
                                if (MessageText != null)
                                {
                                    MessageText.text = step;
                                }
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            DefendButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public (Button Button, float Wait)[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach ((Button button, float wait) in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(wait);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the pause menu",
                Prompt = """
                    Add lesson 6.1.5's pause menu. The set-up lines add, after Choices, a `Pause` button, and a panel `Pause Panel`, an Image, holding a heading `Paused` (font size 48) and a `Resume` button; then they add `PauseMenu` to the canvas and link its `Panel`, `PauseButton` and `ResumeButton`. Pause remembers the time scale, sets 0, shows the panel and greys out Pause; Resume puts the time scale back and hides the panel.

                    The playtest strikes, pauses in the middle of the wolf's turn, resumes two seconds later, then defends: `[(attack, 1f), (pause, 0.8f), (resume, 2f), (defend, 2.2f)]`. While the game's paused, the wolf's story stands still:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack  [2] Defend
                    [3] Pause

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [-] Pause
                    -- Paused --
                    [1] Resume

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    It lunges for Ayla's arm!
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    Its teeth find her: 5 damage.
                    [1] Attack  [2] Defend
                    [3] Pause

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    Ayla raises her shield.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    It lunges for Ayla's arm!
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 3: Ayla's turn. Ayla 24, wolf 12.
                    Her shield takes the bite: 1 damage.
                    [1] Attack  [2] Defend
                    [3] Pause
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the duel, turn by turn
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button defend = AddButton(choices, "Defend");
                    screen.AttackButton = attack;
                    screen.DefendButton = defend;

                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [(attack, 1f), (defend, 2f), (attack, 2f)];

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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? DefendButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(0.5f);
                                if (MessageText != null)
                                {
                                    MessageText.text = step;
                                }
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            DefendButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public (Button Button, float Wait)[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach ((Button button, float wait) in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(wait);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack  [2] Defend\n[3] Pause\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[-] Pause\n-- Paused --\n[1] Resume\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nIt lunges for Ayla's arm!\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nIts teeth find her: 5 damage.\n[1] Attack  [2] Defend\n[3] Pause\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nAyla raises her shield.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nIt lunges for Ayla's arm!\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 3: Ayla's turn. Ayla 24, wolf 12.\nHer shield takes the bite: 1 damage.\n[1] Attack  [2] Defend\n[3] Pause",
                MustContain = ["public class PauseMenu : MonoBehaviour", "_timeScaleBefore = Time.timeScale;", "Time.timeScale = 0f;", "Time.timeScale = _timeScaleBefore;", "(resume, 2f)"],
                MustNotContain = ["Round 1:", "-- Paused --"],
                Hint = "Nothing in DuelScreen changes: its story waits in game time, so it stops with the game. The pause menu is a script of its own, on the canvas beside it.",
                Solution = """
                    // Emberfall: the duel, turn by turn
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button defend = AddButton(choices, "Defend");
                    screen.AttackButton = attack;
                    screen.DefendButton = defend;

                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    Button resume = AddButton(panel.transform, "Resume");
                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;

                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [(attack, 1f), (pause, 0.8f), (resume, 2f), (defend, 2.2f)];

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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? DefendButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(0.5f);
                                if (MessageText != null)
                                {
                                    MessageText.text = step;
                                }
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            DefendButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(Resume);
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private void Resume()
                        {
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public (Button Button, float Wait)[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach ((Button button, float wait) in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(wait);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "6.1.7.e6",
                Tier = ExerciseTier.Challenge,
                Title = "Step 6: back in 3",
                Prompt = """
                    Finish the duel with lesson 6.1.6's countdown. The pause panel gets a text, `Count`, between its heading and Resume, linked to the menu's new public field `CountText`. Resume's listener starts a coroutine, `CountDown`, which greys out Resume, shows `Back in 3...`, `Back in 2...` and `Back in 1...`, waiting a second of real time after each, then empties the count, puts the time scale back and hides the panel. Show now greys out Resume whenever the game isn't paused.

                    The playtest waits longer before defending, so the countdown has time to finish: `[(attack, 1f), (pause, 0.8f), (resume, 2f), (defend, 4.2f)]`. The finished duel prints:

                    ```text
                    Round 1: Ayla's turn. Ayla 30, wolf 20.
                    A grey wolf blocks the path.
                    [1] Attack  [2] Defend
                    [3] Pause

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    Ayla strikes for 8.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [-] Pause
                    -- Paused --
                    [1] Resume

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [-] Pause
                    -- Paused --
                    Back in 3...
                    [-] Resume

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [-] Pause
                    -- Paused --
                    Back in 2...
                    [-] Resume

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [-] Pause
                    -- Paused --
                    Back in 1...
                    [-] Resume

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 1: Grey Wolf's turn. Ayla 30, wolf 12.
                    It lunges for Ayla's arm!
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 2: Ayla's turn. Ayla 25, wolf 12.
                    Its teeth find her: 5 damage.
                    [1] Attack  [2] Defend
                    [3] Pause

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    Ayla raises her shield.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    The wolf circles, growling.
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 2: Grey Wolf's turn. Ayla 25, wolf 12.
                    It lunges for Ayla's arm!
                    [-] Attack  [-] Defend
                    [1] Pause

                    Round 3: Ayla's turn. Ayla 24, wolf 12.
                    Her shield takes the bite: 1 damage.
                    [1] Attack  [2] Defend
                    [3] Pause
                    ```
                    """,
                StarterCode = """
                    // Emberfall: the duel, turn by turn
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button defend = AddButton(choices, "Defend");
                    screen.AttackButton = attack;
                    screen.DefendButton = defend;

                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    Button resume = AddButton(panel.transform, "Resume");
                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;

                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [(attack, 1f), (pause, 0.8f), (resume, 2f), (defend, 2.2f)];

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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? DefendButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(0.5f);
                                if (MessageText != null)
                                {
                                    MessageText.text = step;
                                }
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            DefendButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(Resume);
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private void Resume()
                        {
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public (Button Button, float Wait)[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach ((Button button, float wait) in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(wait);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla's turn. Ayla 30, wolf 20.\nA grey wolf blocks the path.\n[1] Attack  [2] Defend\n[3] Pause\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nAyla strikes for 8.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[-] Pause\n-- Paused --\n[1] Resume\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[-] Pause\n-- Paused --\nBack in 3...\n[-] Resume\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[-] Pause\n-- Paused --\nBack in 2...\n[-] Resume\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[-] Pause\n-- Paused --\nBack in 1...\n[-] Resume\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 1: Grey Wolf's turn. Ayla 30, wolf 12.\nIt lunges for Ayla's arm!\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 2: Ayla's turn. Ayla 25, wolf 12.\nIts teeth find her: 5 damage.\n[1] Attack  [2] Defend\n[3] Pause\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nAyla raises her shield.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nThe wolf circles, growling.\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 2: Grey Wolf's turn. Ayla 25, wolf 12.\nIt lunges for Ayla's arm!\n[-] Attack  [-] Defend\n[1] Pause\n\nRound 3: Ayla's turn. Ayla 24, wolf 12.\nHer shield takes the bite: 1 damage.\n[1] Attack  [2] Defend\n[3] Pause",
                MustContain = ["private IEnumerator CountDown()", "ResumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));", "new WaitForSecondsRealtime(1f)", "(defend, 4.2f)"],
                MustNotContain = ["Round 1:", "Back in 3"],
                Hint = "The countdown waits with WaitForSecondsRealtime, since game time is stopped, and the time scale goes back only after its loop.",
                Solution = """
                    // Emberfall: the duel, turn by turn
                    using System.Collections;
                    using Sharpen.Engine;
                    using Sharpen.Engine.UI;
                    using TMPro;
                    using Emberfall.Rules;

                    Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
                    DuelScreen screen = canvas.gameObject.AddComponent<DuelScreen>();
                    screen.StatusText = AddChild<TextMeshProUGUI>(canvas.transform, "Status");
                    screen.MessageText = AddChild<TextMeshProUGUI>(canvas.transform, "Message");
                    Transform choices = AddChild<HorizontalLayoutGroup>(canvas.transform, "Choices").transform;
                    Button attack = AddButton(choices, "Attack");
                    Button defend = AddButton(choices, "Defend");
                    screen.AttackButton = attack;
                    screen.DefendButton = defend;

                    Button pause = AddButton(canvas.transform, "Pause");
                    GameObject panel = AddChild<Image>(canvas.transform, "Pause Panel").gameObject;
                    TextMeshProUGUI heading = AddChild<TextMeshProUGUI>(panel.transform, "Heading");
                    heading.text = "Paused";
                    heading.fontSize = 48;
                    TextMeshProUGUI count = AddChild<TextMeshProUGUI>(panel.transform, "Count");
                    Button resume = AddButton(panel.transform, "Resume");
                    PauseMenu menu = canvas.gameObject.AddComponent<PauseMenu>();
                    menu.Panel = panel;
                    menu.CountText = count;
                    menu.PauseButton = pause;
                    menu.ResumeButton = resume;

                    new GameObject("Playtest").AddComponent<Playtest>().Clicks = [(attack, 1f), (pause, 0.8f), (resume, 2f), (defend, 4.2f)];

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

                    public class DuelScreen : MonoBehaviour
                    {
                        public TextMeshProUGUI? StatusText;
                        public TextMeshProUGUI? MessageText;
                        public Button? AttackButton;
                        public Button? DefendButton;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            AttackButton.onClick.AddListener(() => Act(_duel.Attack));
                            DefendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(0.5f);
                                if (MessageText != null)
                                {
                                    MessageText.text = step;
                                }
                            }

                            Show();
                        }

                        private void Show()
                        {
                            if (StatusText == null || MessageText == null || AttackButton == null || DefendButton == null)
                            {
                                return;
                            }

                            StatusText.text = _duel.Status;
                            MessageText.text = _duel.Message;
                            AttackButton.interactable = _duel.IsHerosTurn;
                            DefendButton.interactable = _duel.IsHerosTurn;
                        }
                    }

                    public class PauseMenu : MonoBehaviour
                    {
                        public GameObject? Panel;
                        public TextMeshProUGUI? CountText;
                        public Button? PauseButton;
                        public Button? ResumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (Panel == null || CountText == null || PauseButton == null || ResumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel, the count text and both buttons.");
                                return;
                            }

                            PauseButton.onClick.AddListener(Pause);
                            ResumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private IEnumerator CountDown()
                        {
                            if (CountText == null || ResumeButton == null)
                            {
                                yield break;
                            }

                            ResumeButton.interactable = false;
                            for (int count = 3; count >= 1; count--)
                            {
                                CountText.text = $"Back in {count}...";
                                yield return new WaitForSecondsRealtime(1f);
                            }

                            CountText.text = "";
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (Panel == null || PauseButton == null || ResumeButton == null)
                            {
                                return;
                            }

                            Panel.SetActive(paused);
                            PauseButton.interactable = !paused;
                            ResumeButton.interactable = paused;
                        }
                    }

                    public class Playtest : MonoBehaviour
                    {
                        public (Button Button, float Wait)[] Clicks = [];

                        IEnumerator Start()
                        {
                            foreach ((Button button, float wait) in Clicks)
                            {
                                yield return new WaitForSecondsRealtime(wait);
                                if (button.interactable)
                                {
                                    button.onClick.Invoke();
                                }
                                else
                                {
                                    Debug.Log($"A click on {button.name} does nothing: it's greyed out.");
                                }
                            }
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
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
                Id = "6.1.7.pc1",
                Title = "The duel's rules and tests",
                Steps = """
                    1. Open Emberfall from Unity Hub, and the Test Runner with Window > General > Test Runner.
                    2. Click Assets/Scripts/Rules. Make a MonoBehaviour Script called TurnLoop and replace everything in it with the first file below; then one called Duel, with the second.
                    3. Click Assets/Scripts/Tests. Choose Assets > Create > Testing > C# Test Script, name it TurnLoopTests, and replace everything in it with the third file; then make DuelTests, with the fourth. They're your steps 1 and 2, as Unity has them: the usings Unity needs, and plain fields.
                    4. Save all four, switch to Unity, and click Run All in the EditMode tab.

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;

                    namespace Emberfall.Rules
                    {
                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    ```

                    ```
                    using System;
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_empty_list_is_refused()
                        {
                            ArgumentException ex = Assert.Throws<ArgumentException>(() => new TurnLoop(new List<string>()));

                            Assert.That(ex.ParamName, Is.EqualTo("fighters"));
                        }
                    }
                    ```

                    ```
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using NUnit.Framework;

                    public class DuelTests
                    {
                        private Duel _duel;

                        [SetUp]
                        public void MeetTheWolf()
                        {
                            _duel = new Duel(new List<int> { 5, 3, 6 });
                        }

                        [Test]
                        public void Ayla_goes_first()
                        {
                            Assert.That(_duel.IsHerosTurn, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("Round 1: Ayla's turn. Ayla 30, wolf 20."));
                        }

                        [Test]
                        public void A_strike_does_8_and_passes_the_turn()
                        {
                            _duel.Attack();

                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                            Assert.That(_duel.IsHerosTurn, Is.False);
                        }

                        [Test]
                        public void The_wolfs_turn_is_told_in_three_steps()
                        {
                            _duel.Attack();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps.Count, Is.EqualTo(3));
                            Assert.That(steps[2], Is.EqualTo("Its teeth find her: 5 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(25));
                        }

                        [Test]
                        public void A_raised_shield_turns_the_bite_to_1()
                        {
                            _duel.Defend();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps[2], Is.EqualTo("Her shield takes the bite: 1 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(29));
                        }

                        [Test]
                        public void Nobody_acts_out_of_turn()
                        {
                            List<string> steps = _duel.WolfTurn();
                            _duel.Attack();
                            _duel.Attack();

                            Assert.That(steps.Count, Is.EqualTo(0));
                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                        }

                        [Test]
                        public void Three_strikes_win_the_duel()
                        {
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();

                            Assert.That(_duel.IsOver, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("The wolf falls. Ayla wins."));
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets/Scripts/Rules holds TurnLoop and Duel beside Emberfall's other rules, and the Console window has no red errors. The EditMode tab lists TurnLoopTests and DuelTests under Emberfall.Tests, and Run All gives every test a green tick: their ten, and the nineteen from unit 5.11.
                    """,
                Troubleshooting = """
                    - Red errors from TurnLoop.cs or Duel.cs about MonoBehaviour: Unity's template is still in the file. Replace everything in it with its box.
                    - `The type or namespace name 'List<>' could not be found`: a file is missing `using System.Collections.Generic;`.
                    - DuelTests can't find Duel: Duel.cs isn't in Assets/Scripts/Rules, or its namespace isn't Emberfall.Rules.
                    - A test fails: compare the rule with its box, character by character, full stops and apostrophes included. The tests check every word of the status and the steps.
                    """,
            },
            new PcTask
            {
                Id = "6.1.7.pc2",
                Title = "The duel's scripts",
                Steps = """
                    1. Click Assets/Scripts/Game. Make a MonoBehaviour Script called DuelScreen and replace everything in it with the first file below: your step 4's screen, as Unity has it, with private serialized fields and its step time in the Inspector. Its links are checked once, in Start, and Act is only wired once they're all there.
                    2. Make another, PauseMenu, and replace everything in it with the second file: your step 6's menu, with its countdown.
                    3. Save both, switch to Unity, and check the Console window has no red errors.

                    ```
                    using System;
                    using System.Collections;
                    using System.Collections.Generic;
                    using Emberfall.Rules;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class DuelScreen : MonoBehaviour
                    {
                        [SerializeField] private TextMeshProUGUI _statusText;
                        [SerializeField] private TextMeshProUGUI _messageText;
                        [SerializeField] private Button _attackButton;
                        [SerializeField] private Button _defendButton;
                        [SerializeField] private float _stepTime = 0.5f;

                        private readonly Duel _duel = new Duel(new List<int> { 5, 3, 6 });

                        void Start()
                        {
                            if (_statusText == null || _messageText == null || _attackButton == null || _defendButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link both texts and both buttons.");
                                return;
                            }

                            _attackButton.onClick.AddListener(() => Act(_duel.Attack));
                            _defendButton.onClick.AddListener(() => Act(_duel.Defend));
                            Show();
                        }

                        private void Act(Action choice)
                        {
                            choice();
                            Show();
                            if (!_duel.IsOver)
                            {
                                StartCoroutine(TellWolfTurn());
                            }
                        }

                        private IEnumerator TellWolfTurn()
                        {
                            foreach (string step in _duel.WolfTurn())
                            {
                                yield return new WaitForSeconds(_stepTime);
                                _messageText.text = step;
                            }

                            Show();
                        }

                        private void Show()
                        {
                            _statusText.text = _duel.Status;
                            _messageText.text = _duel.Message;
                            _attackButton.interactable = _duel.IsHerosTurn;
                            _defendButton.interactable = _duel.IsHerosTurn;
                        }
                    }
                    ```

                    ```
                    using System.Collections;
                    using TMPro;
                    using UnityEngine;
                    using UnityEngine.UI;

                    public class PauseMenu : MonoBehaviour
                    {
                        [SerializeField] private GameObject _panel;
                        [SerializeField] private TextMeshProUGUI _countText;
                        [SerializeField] private Button _pauseButton;
                        [SerializeField] private Button _resumeButton;

                        private float _timeScaleBefore = 1f;

                        void Start()
                        {
                            if (_panel == null || _countText == null || _pauseButton == null || _resumeButton == null)
                            {
                                Debug.LogError($"{name} is missing a link. Link the panel, the count text and both buttons.");
                                return;
                            }

                            _pauseButton.onClick.AddListener(Pause);
                            _resumeButton.onClick.AddListener(() => StartCoroutine(CountDown()));
                            Show(false);
                        }

                        private void Pause()
                        {
                            _timeScaleBefore = Time.timeScale;
                            Time.timeScale = 0f;
                            Show(true);
                        }

                        private IEnumerator CountDown()
                        {
                            _resumeButton.interactable = false;
                            for (int count = 3; count >= 1; count--)
                            {
                                _countText.text = $"Back in {count}...";
                                yield return new WaitForSecondsRealtime(1f);
                            }

                            _countText.text = "";
                            Time.timeScale = _timeScaleBefore;
                            Show(false);
                        }

                        private void Show(bool paused)
                        {
                            if (_panel == null || _pauseButton == null || _resumeButton == null)
                            {
                                return;
                            }

                            _panel.SetActive(paused);
                            _pauseButton.interactable = !paused;
                            _resumeButton.interactable = paused;
                        }
                    }
                    ```
                    """,
                Expected = """
                    Assets/Scripts/Game holds DuelScreen and PauseMenu beside Emberfall's other scripts, such as MainMenu and SparringMatch, and the Console window has no red errors: Emberfall.Game already lists Emberfall.Rules, Unity.TextMeshPro and UnityEngine.UI, everything the two scripts use.
                    """,
                Troubleshooting = """
                    - `'Action' could not be found`: DuelScreen is missing `using System;`.
                    - `The type or namespace name 'Duel' could not be found`: the first task's Duel.cs is missing from Assets/Scripts/Rules.
                    - `The type or namespace name 'IEnumerator' could not be found`: a script is missing `using System.Collections;`.
                    """,
            },
            new PcTask
            {
                Id = "6.1.7.pc3",
                Title = "The Duel scene",
                Steps = """
                    1. In Assets/Scenes, make a new scene called Duel, and open it.
                    2. Choose GameObject > UI (Canvas) > Text - TextMeshPro twice. Rename the texts Status and Message, give each a Width of 800, and set Status's Pos Y to 160 and Message's to 100.
                    3. Right-click Canvas and choose Create Empty. Rename it Choices, set its Width to 400, Height to 60 and Pos Y to 20, then Add Component > Layout > Horizontal Layout Group, with Spacing 20. Right-click Choices and add two buttons with UI (Canvas) > Button - TextMeshPro, renamed and labelled Attack and Defend.
                    4. Click Canvas, and add one more button, Pause, labelled Pause, with Pos Y -60.
                    5. Click Canvas, choose GameObject > UI (Canvas) > Panel, and rename it Pause Panel. Right-click Pause Panel and add, with UI (Canvas) > Text - TextMeshPro, a text Heading saying Paused, with Font Size 48 and Pos Y 80, and an empty text Count, with Pos Y 10; then, with UI (Canvas) > Button - TextMeshPro, a button Resume, labelled Resume, with Pos Y -60.
                    6. Click Canvas. Add DuelScreen, and drag Status, Message, Attack and Defend onto its boxes. Add PauseMenu, and drag Pause Panel, Count, Pause and Resume onto its boxes. Save the scene.
                    7. Make sure Clear on Play is on. Press Play. Strike, defend and strike again, pausing once in the middle of the wolf's turn and resuming, until the duel is over. Then stop.
                    """,
                Expected = """
                    The duel opens with `Round 1: Ayla's turn. Ayla 30, wolf 20.` and `A grey wolf blocks the path.` above Attack, Defend and Pause; the pause panel is hidden. Each choice greys out Attack and Defend while the wolf's turn is told, half a second a step. Pause, mid-story, shows the panel over the duel and freezes the story; Resume counts `Back in 3...`, `2...` and `1...` in real time, then the story carries on from its step. The bites follow the rolls, 5, then 3, then 6, and a raised shield turns one into 1. After the third strike, the status says `The wolf falls. Ayla wins.`, and both buttons stay greyed out.
                    """,
                Troubleshooting = """
                    - `Duel Screen is missing a link` or `Pause Menu is missing a link`: a box in the Inspector is empty. Drag the right object onto it.
                    - The buttons stack instead of sitting side by side: the Horizontal Layout Group is on the wrong object. It belongs on Choices, with Attack and Defend as its children.
                    - The pause panel covers everything from the start: PauseMenu's Start stopped with an error before it could hide it. Read the Console window.
                    - Clicks do nothing at all: the scene has no EventSystem. Choose GameObject > UI (Canvas) > Event System, and replace the input module if offered, as in lesson 5.9.3.
                    """,
            },
            new PcTask
            {
                Id = "6.1.7.pc4",
                Title = "Every test, then commit and push",
                Steps = """
                    1. In the Test Runner, click Run All in the EditMode tab, then in the PlayMode tab. Every tick must be green.
                    2. Close Unity. In File Explorer, open Emberfall's folder, right-click an empty space and choose Open Git Bash here.
                    3. Type the commands below, one at a time. Read the second git status before you commit.

                    ```text
                    git status
                    git add Assets
                    git status
                    git commit -m "Add the duel: a tested turn loop, buttons, the wolf's turn told and a pause menu"
                    git push
                    git log --oneline
                    ```
                    """,
                Expected = """
                    Both tabs are all green. The first git status lists, among anything else Unity changed, TurnLoop.cs and Duel.cs in Assets/Scripts/Rules, TurnLoopTests.cs and DuelTests.cs in Assets/Scripts/Tests, DuelScreen.cs and PauseMenu.cs in Assets/Scripts/Game, and Assets/Scenes/Duel.unity, each with its .meta file, as untracked. The second lists them under Changes to be committed. git push ends with `main -> main`, and git log --oneline shows the new commit at the top. Emberfall has a duel, turn by turn, with its rules tested.
                    """,
                Troubleshooting = """
                    - A test fails in step 1: don't commit. Read the failure, fix the rule or the test, whichever is wrong, and run everything again.
                    - A .cs or .unity file is listed without its .meta file: Unity hadn't finished saving. Open Emberfall, choose File > Save Project, close it, and add again.
                    - git push asks for a password: the Credential Manager isn't in use (lesson 5.2.6). Never type a password or token into Git Bash.
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "6.1.7.d1",
                Prompt = """
                    Step 2's report has one failure, though the bite was right: Ayla lost only 1 health. The failure's message shows the last step said `Its teeth find her: 1 damage.`:

                    ```text
                    Passed: TurnLoopTests.The_first_fighter_goes_first
                    Passed: TurnLoopTests.Next_passes_the_turn_on
                    Passed: TurnLoopTests.After_the_last_fighter_a_new_round_begins
                    Passed: TurnLoopTests.An_empty_list_is_refused
                    Passed: DuelTests.Ayla_goes_first
                    Passed: DuelTests.A_strike_does_8_and_passes_the_turn
                    Passed: DuelTests.The_wolfs_turn_is_told_in_three_steps
                    Failed: DuelTests.A_raised_shield_turns_the_bite_to_1
                    Passed: DuelTests.Nobody_acts_out_of_turn
                    Passed: DuelTests.Three_strikes_win_the_duel
                    ```

                    Find the mistake in WolfTurn, and fix it so every test passes:

                    ```text
                    Passed: TurnLoopTests.The_first_fighter_goes_first
                    Passed: TurnLoopTests.Next_passes_the_turn_on
                    Passed: TurnLoopTests.After_the_last_fighter_a_new_round_begins
                    Passed: TurnLoopTests.An_empty_list_is_refused
                    Passed: DuelTests.Ayla_goes_first
                    Passed: DuelTests.A_strike_does_8_and_passes_the_turn
                    Passed: DuelTests.The_wolfs_turn_is_told_in_three_steps
                    Passed: DuelTests.A_raised_shield_turns_the_bite_to_1
                    Passed: DuelTests.Nobody_acts_out_of_turn
                    Passed: DuelTests.Three_strikes_win_the_duel
                    ```
                    """,
                BrokenCode = """
                    // Emberfall: the duel, turn by turn
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_empty_list_is_refused()
                        {
                            ArgumentException ex = Assert.Throws<ArgumentException>(() => new TurnLoop(new List<string>()));

                            Assert.That(ex.ParamName, Is.EqualTo("fighters"));
                        }
                    }

                    public class DuelTests
                    {
                        private Duel _duel = null!;

                        [SetUp]
                        public void MeetTheWolf()
                        {
                            _duel = new Duel(new List<int> { 5, 3, 6 });
                        }

                        [Test]
                        public void Ayla_goes_first()
                        {
                            Assert.That(_duel.IsHerosTurn, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("Round 1: Ayla's turn. Ayla 30, wolf 20."));
                        }

                        [Test]
                        public void A_strike_does_8_and_passes_the_turn()
                        {
                            _duel.Attack();

                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                            Assert.That(_duel.IsHerosTurn, Is.False);
                        }

                        [Test]
                        public void The_wolfs_turn_is_told_in_three_steps()
                        {
                            _duel.Attack();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps.Count, Is.EqualTo(3));
                            Assert.That(steps[2], Is.EqualTo("Its teeth find her: 5 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(25));
                        }

                        [Test]
                        public void A_raised_shield_turns_the_bite_to_1()
                        {
                            _duel.Defend();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps[2], Is.EqualTo("Her shield takes the bite: 1 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(29));
                        }

                        [Test]
                        public void Nobody_acts_out_of_turn()
                        {
                            List<string> steps = _duel.WolfTurn();
                            _duel.Attack();
                            _duel.Attack();

                            Assert.That(steps.Count, Is.EqualTo(0));
                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                        }

                        [Test]
                        public void Three_strikes_win_the_duel()
                        {
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();

                            Assert.That(_duel.IsOver, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("The wolf falls. Ayla wins."));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                _guarding = false;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Passed: TurnLoopTests.The_first_fighter_goes_first\nPassed: TurnLoopTests.Next_passes_the_turn_on\nPassed: TurnLoopTests.After_the_last_fighter_a_new_round_begins\nPassed: TurnLoopTests.An_empty_list_is_refused\nPassed: DuelTests.Ayla_goes_first\nPassed: DuelTests.A_strike_does_8_and_passes_the_turn\nPassed: DuelTests.The_wolfs_turn_is_told_in_three_steps\nPassed: DuelTests.A_raised_shield_turns_the_bite_to_1\nPassed: DuelTests.Nobody_acts_out_of_turn\nPassed: DuelTests.Three_strikes_win_the_duel",
                Hint = "The bite and the words both depend on _guarding. Which of them is worked out after the guard has already been cleared?",
                Solution = """
                    // Emberfall: the duel, turn by turn
                    using NUnit.Framework;
                    using Emberfall.Rules;

                    public class TurnLoopTests
                    {
                        private TurnLoop _turns = null!;

                        [SetUp]
                        public void LineUpTheFighters()
                        {
                            _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                        }

                        [Test]
                        public void The_first_fighter_goes_first()
                        {
                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void Next_passes_the_turn_on()
                        {
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Grey Wolf"));
                            Assert.That(_turns.Round, Is.EqualTo(1));
                        }

                        [Test]
                        public void After_the_last_fighter_a_new_round_begins()
                        {
                            _turns.Next();
                            _turns.Next();

                            Assert.That(_turns.Current, Is.EqualTo("Ayla"));
                            Assert.That(_turns.Round, Is.EqualTo(2));
                        }

                        [Test]
                        public void An_empty_list_is_refused()
                        {
                            ArgumentException ex = Assert.Throws<ArgumentException>(() => new TurnLoop(new List<string>()));

                            Assert.That(ex.ParamName, Is.EqualTo("fighters"));
                        }
                    }

                    public class DuelTests
                    {
                        private Duel _duel = null!;

                        [SetUp]
                        public void MeetTheWolf()
                        {
                            _duel = new Duel(new List<int> { 5, 3, 6 });
                        }

                        [Test]
                        public void Ayla_goes_first()
                        {
                            Assert.That(_duel.IsHerosTurn, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("Round 1: Ayla's turn. Ayla 30, wolf 20."));
                        }

                        [Test]
                        public void A_strike_does_8_and_passes_the_turn()
                        {
                            _duel.Attack();

                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                            Assert.That(_duel.IsHerosTurn, Is.False);
                        }

                        [Test]
                        public void The_wolfs_turn_is_told_in_three_steps()
                        {
                            _duel.Attack();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps.Count, Is.EqualTo(3));
                            Assert.That(steps[2], Is.EqualTo("Its teeth find her: 5 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(25));
                        }

                        [Test]
                        public void A_raised_shield_turns_the_bite_to_1()
                        {
                            _duel.Defend();

                            List<string> steps = _duel.WolfTurn();

                            Assert.That(steps[2], Is.EqualTo("Her shield takes the bite: 1 damage."));
                            Assert.That(_duel.HeroHealth, Is.EqualTo(29));
                        }

                        [Test]
                        public void Nobody_acts_out_of_turn()
                        {
                            List<string> steps = _duel.WolfTurn();
                            _duel.Attack();
                            _duel.Attack();

                            Assert.That(steps.Count, Is.EqualTo(0));
                            Assert.That(_duel.WolfHealth, Is.EqualTo(12));
                        }

                        [Test]
                        public void Three_strikes_win_the_duel()
                        {
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();
                            _duel.WolfTurn();
                            _duel.Attack();

                            Assert.That(_duel.IsOver, Is.True);
                            Assert.That(_duel.Status, Is.EqualTo("The wolf falls. Ayla wins."));
                        }
                    }

                    namespace Emberfall.Rules
                    {
                        public class TurnLoop
                        {
                            private readonly List<string> _fighters;
                            private int _index;

                            public TurnLoop(List<string> fighters)
                            {
                                if (fighters.Count == 0)
                                {
                                    throw new ArgumentException("A turn loop needs at least one fighter.", nameof(fighters));
                                }

                                _fighters = new List<string>(fighters);
                                Round = 1;
                            }

                            public int Round { get; private set; }

                            public string Current => _fighters[_index];

                            public void Next()
                            {
                                _index++;
                                if (_index == _fighters.Count)
                                {
                                    _index = 0;
                                    Round++;
                                }
                            }
                        }

                        public class Duel
                        {
                            private readonly TurnLoop _turns = new TurnLoop(new List<string> { "Ayla", "Grey Wolf" });
                            private readonly List<int> _bites;
                            private int _bitesTaken;
                            private bool _guarding;

                            public Duel(List<int> bites)
                            {
                                if (bites.Count == 0)
                                {
                                    throw new ArgumentException("The wolf needs at least one bite.", nameof(bites));
                                }

                                _bites = new List<int>(bites);
                            }

                            public int HeroHealth { get; private set; } = 30;

                            public int WolfHealth { get; private set; } = 20;

                            public string Message { get; private set; } = "A grey wolf blocks the path.";

                            public bool IsOver => HeroHealth == 0 || WolfHealth == 0;

                            public bool IsHerosTurn => !IsOver && _turns.Current == "Ayla";

                            public string Status => IsOver
                                ? (WolfHealth == 0 ? "The wolf falls. Ayla wins." : "Ayla falls. The wolf wins.")
                                : $"Round {_turns.Round}: {_turns.Current}'s turn. Ayla {HeroHealth}, wolf {WolfHealth}.";

                            public void Attack()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                WolfHealth = Math.Max(0, WolfHealth - 8);
                                Message = "Ayla strikes for 8.";
                                _turns.Next();
                            }

                            public void Defend()
                            {
                                if (!IsHerosTurn)
                                {
                                    return;
                                }

                                _guarding = true;
                                Message = "Ayla raises her shield.";
                                _turns.Next();
                            }

                            public List<string> WolfTurn()
                            {
                                List<string> steps = new List<string>();
                                if (IsOver || IsHerosTurn)
                                {
                                    return steps;
                                }

                                int roll = _bites[_bitesTaken % _bites.Count];
                                _bitesTaken++;
                                int bite = _guarding ? 1 : roll;
                                HeroHealth = Math.Max(0, HeroHealth - bite);
                                steps.Add("The wolf circles, growling.");
                                steps.Add("It lunges for Ayla's arm!");
                                steps.Add(_guarding ? $"Her shield takes the bite: {bite} damage." : $"Its teeth find her: {bite} damage.");
                                _guarding = false;
                                Message = steps[steps.Count - 1];
                                _turns.Next();
                                return steps;
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In the finished duel, which parts decide what happens, and which decide when?",
                null,
                ["TurnLoop and Duel decide what happens; DuelScreen and PauseMenu decide when it's shown and how fast", "DuelScreen decides everything", "PauseMenu decides the damage", "The playtest decides the wolf's bites"],
                0,
                "The rules are plain C#, tested in Edit mode. The scripts pass clicks on, pace the story and pause it."),
            new QuizQuestion(
                "Why did step 3 take the tests out of the file?",
                null,
                ["On the phone, a file with tests runs its tests instead of its program; in Unity they live in Emberfall.Tests", "The tests had stopped passing", "Unity can't run tests", "Tests can't use Sharpen.Engine"],
                0,
                "One file, one job on the phone. At the PC, rules, tests and scripts each go in their own assembly."),
            new QuizQuestion(
                "The player pauses during the wolf's turn. What keeps the story from going on behind the menu?",
                null,
                ["Its waits are WaitForSeconds, in game time, which stops at a time scale of 0", "The pause menu stops the coroutine", "The rules refuse to tell the story", "The Pause button is greyed out"],
                0,
                "Game-time waits stand still while the game's paused, and carry on from where they were."),
            new QuizQuestion(
                "Why do Attack and Defend stay greyed out while the wolf's steps are told?",
                null,
                ["DuelScreen only calls Show, which sets the buttons, once the last step has been told", "The rules say it's still the wolf's turn", "The pause menu greys them out", "Coroutines lock buttons"],
                0,
                "The rules move on at once; the screen catches up only at the end of the story."),
        ],
        RecapCards =
        [
            new RecapCard("6.1.7.c1", "How is Emberfall's duel split up?", "TurnLoop and Duel, tested rules in Emberfall.Rules; DuelScreen and PauseMenu, humble scripts in Emberfall.Game; the tests in Emberfall.Tests."),
            new RecapCard("6.1.7.c2", "What does the duel use game time for, and what real time?", "Game time for the wolf's told turn, so it stops when paused; real time for the pause menu's countdown, so it can run while paused."),
            new RecapCard("6.1.7.c3", "In what order was the duel built, and why?", "Rules and tests first, then the humble screen, then timing and pausing, so every later step was checked against rules already tested."),
        ],
    };
}
