using System.Diagnostics;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Sharpen.Core.Compilation;
using Sharpen.Core.Execution;

namespace Sharpen.Core.Tests;

/// <summary>Sharpen Engine: Unity's game objects, scripts, coroutines, prefabs and scenes, for text games.</summary>
public class EngineTests
{
    [Fact]
    public async Task Scripts_get_Unitys_messages_in_Unitys_order()
    {
        var output = await OutputAsync("""
            using Sharpen.Engine;

            var hero = new GameObject("Hero");
            hero.AddComponent<Logger>();
            Console.WriteLine("Built");
            Application.Run();
            Console.WriteLine($"After: {hero == null}");

            class Logger : MonoBehaviour
            {
                void Awake() => Debug.Log($"Awake {name}");
                void OnEnable() => Debug.Log("OnEnable");
                void Start() => Debug.Log($"Start at frame {Time.frameCount}");
                void LateUpdate() => Debug.Log("LateUpdate");
                void OnApplicationQuit() => Debug.Log("OnApplicationQuit");
                void OnDisable() => Debug.Log("OnDisable");
                void OnDestroy() => Debug.Log("OnDestroy");

                void Update()
                {
                    Debug.Log($"Update {Time.frameCount}");
                    if (Time.frameCount == 3) Application.Quit();
                }
            }
            """);

        Assert.Equal(
            """
            Awake Hero
            OnEnable
            Built
            Start at frame 1
            Update 1
            LateUpdate
            Update 2
            LateUpdate
            Update 3
            LateUpdate
            OnApplicationQuit
            OnDisable
            OnDestroy
            After: True

            """,
            output);
    }

    [Fact]
    public async Task Coroutines_wait_for_seconds_frames_other_coroutines_and_conditions()
    {
        var output = await OutputAsync("""
            using System.Collections;
            using Sharpen.Engine;

            new GameObject("Torch").AddComponent<Torch>();
            Application.Run();

            class Torch : MonoBehaviour
            {
                IEnumerator Start()
                {
                    Debug.Log($"Lit at frame {Time.frameCount}");
                    yield return new WaitForSeconds(1f);
                    Debug.Log($"Flicker at frame {Time.frameCount}");
                    yield return StartCoroutine(Fade());
                    Debug.Log($"Out at frame {Time.frameCount}");
                    var embers = 0;
                    yield return new WaitUntil(() => ++embers == 3);
                    Debug.Log($"Embers cold at frame {Time.frameCount}");
                }

                IEnumerator Fade()
                {
                    for (var step = 1; step <= 2; step++)
                    {
                        yield return null;
                        Debug.Log($"Fade {step} at frame {Time.frameCount}");
                    }
                }
            }
            """);

        // At 30 frames a second, frame 31 is one second in. With nothing left to run, the game ends by itself.
        Assert.Equal(
            """
            Lit at frame 1
            Flicker at frame 31
            Fade 1 at frame 32
            Fade 2 at frame 33
            Out at frame 33
            Embers cold at frame 35

            """,
            output);
    }

    [Fact]
    public async Task Destroyed_objects_go_at_the_end_of_the_frame_and_then_equal_null()
    {
        var output = await OutputAsync("""
            using Sharpen.Engine;

            var goblin = new GameObject("Goblin") { tag = "Enemy" };
            var health = goblin.AddComponent<Health>();
            Console.WriteLine(GameObject.Find("Goblin") == goblin);
            Console.WriteLine(GameObject.FindWithTag("Enemy")?.name);
            Console.WriteLine(goblin.GetComponent<Loot>() == null);
            Console.WriteLine(goblin.TryGetComponent(out IDamageable target));
            Console.WriteLine(target is Health);
            Application.Run();
            Console.WriteLine($"{goblin == null} {goblin is null} {(bool)health}");
            Console.WriteLine(GameObject.Find("Goblin") == null);

            interface IDamageable
            {
                void TakeDamage(int amount);
            }

            class Loot : MonoBehaviour
            {
            }

            class Health : MonoBehaviour, IDamageable
            {
                public int hp = 12;

                public void TakeDamage(int amount)
                {
                    hp -= amount;
                    Debug.Log($"{name} has {hp} HP");
                    if (hp <= 0)
                    {
                        Destroy(gameObject);
                        Debug.Log($"Still here this frame: {gameObject != null}");
                    }
                }

                void Update() => TakeDamage(5);

                void OnDestroy() => Debug.Log($"{name} is gone at frame {Time.frameCount}");
            }
            """);

        Assert.Equal(
            """
            True
            Goblin
            True
            True
            True
            Goblin has 7 HP
            Goblin has 2 HP
            Goblin has -3 HP
            Still here this frame: True
            Goblin is gone at frame 3
            True False False
            True

            """,
            output);
    }

    [Fact]
    public async Task Prefabs_are_copied_with_the_fields_Unity_copies()
    {
        var output = await OutputAsync("""
            using Sharpen.Engine;

            var prefab = GameObject.CreatePrefab("Wolf");
            var stats = prefab.AddComponent<Stats>();
            stats.hp = 20;
            stats.SetSecret(7);
            stats.SetHidden(9);
            stats.drops.Add("Pelt");
            var fangs = new GameObject("Fangs");
            fangs.transform.SetParent(prefab.transform);
            stats.fangs = fangs.transform;

            Console.WriteLine(GameObject.Find("Wolf") == null);
            var first = Object.Instantiate(prefab, new Vector3(2, 3, 0));
            var second = Object.Instantiate(prefab);
            var copy = first.GetComponent<Stats>()!;
            copy.drops.Add("Fang");
            Console.WriteLine($"{first.name} at {first.transform.position}");
            Console.WriteLine($"{copy.hp} {copy.Secret} {copy.Hidden}");
            Console.WriteLine($"{string.Join(",", stats.drops)} | {string.Join(",", copy.drops)} | {string.Join(",", second.GetComponent<Stats>()!.drops)}");
            Console.WriteLine(copy.fangs == first.transform.Find("Fangs"));
            Console.WriteLine(copy.fangs == fangs.transform);
            Console.WriteLine(GameObject.Find("Wolf(Clone)/Fangs") != null);

            class Stats : MonoBehaviour
            {
                public int hp;
                [SerializeField] private int secret;
                private int hidden;
                public List<string> drops = new();
                public Transform? fangs;

                public int Secret => secret;
                public int Hidden => hidden;
                public void SetSecret(int value) => secret = value;
                public void SetHidden(int value) => hidden = value;

                void Awake() => Debug.Log($"{name} wakes with {hp} HP");
            }
            """);

        Assert.Equal(
            """
            True
            Wolf(Clone) wakes with 20 HP
            Wolf(Clone) wakes with 20 HP
            Wolf(Clone) at (2.00, 3.00, 0.00)
            20 7 0
            Pelt | Pelt,Fang | Pelt
            True
            False
            True

            """,
            output);
    }

    [Fact]
    public async Task Loading_a_scene_replaces_the_last_one_but_keeps_what_should_stay()
    {
        var output = await OutputAsync("""
            using Sharpen.Engine;
            using Sharpen.Engine.SceneManagement;

            SceneManager.sceneLoaded += (scene, mode) => Debug.Log($"Loaded {scene.name} ({mode})");
            SceneManager.AddScene("Town", () =>
            {
                new GameObject("Smith");
                new GameObject("Game").AddComponent<Travel>();
            });
            SceneManager.AddScene("Cave", () => new GameObject("Bat"));

            var music = new GameObject("Music");
            music.AddComponent<Jukebox>();
            Object.DontDestroyOnLoad(music);
            SceneManager.LoadScene("Town");
            Console.WriteLine($"{SceneManager.GetActiveScene().name}: {GameObject.Find("Smith") != null} {music.scene.name}");
            Application.Run();

            class Travel : MonoBehaviour
            {
                void Start() => SceneManager.LoadScene("Cave");

                void OnDestroy() => Debug.Log("Left town");
            }

            class Jukebox : MonoBehaviour
            {
                void OnApplicationQuit() => Debug.Log(
                    $"Quit in {SceneManager.GetActiveScene().name}: smith {GameObject.Find("Smith") == null}, bat {GameObject.Find("Bat") != null}, music {GameObject.Find("Music") != null}");
            }
            """);

        Assert.Equal(
            """
            Loaded Town (Single)
            Town: True DontDestroyOnLoad
            Left town
            Loaded Cave (Single)
            Quit in Cave: smith True, bat True, music True

            """,
            output);
    }

    [Fact]
    public async Task Invoke_and_SendMessage_call_methods_by_name_and_errors_are_logged_not_fatal()
    {
        var output = await OutputAsync("""
            using Sharpen.Engine;

            Application.targetFrameRate = 10;
            new GameObject("Trap").AddComponent<Trap>();
            Application.Run();
            Console.WriteLine("The game carried on.");

            class Trap : MonoBehaviour
            {
                int clicks;

                void Start()
                {
                    InvokeRepeating(nameof(Click), 0.5f, 0.2f);
                    Invoke(nameof(Spring), 1f);
                    Invoke("Missing", 0f);
                }

                void Click() => Debug.Log($"Click {++clicks} at frame {Time.frameCount}");

                void Spring()
                {
                    CancelInvoke(nameof(Click));
                    Debug.Log($"Spring at frame {Time.frameCount}: still clicking {IsInvoking(nameof(Click))}");
                    SendMessage("Hurt", 3);
                    SendMessage("Nobody");
                    throw new InvalidOperationException("The trap jammed.");
                }

                void Hurt(int damage) => Debug.Log($"Hurt for {damage}");
            }
            """);

        Assert.Equal(
            """
            Trying to Invoke method: Trap.Missing couldn't be called.
            Click 1 at frame 6
            Click 2 at frame 8
            Click 3 at frame 10
            Spring at frame 11: still clicking False
            Hurt for 3
            SendMessage Nobody has no receiver!
            InvalidOperationException: The trap jammed.
            The game carried on.

            """,
            output);
    }

    [Fact]
    public async Task JsonUtility_writes_and_reads_what_Unity_saves()
    {
        var output = await OutputAsync(
            """
            using Sharpen.Engine;

            var wolf = new Monster { Name = "Grey wolf", Kind = Kind.Beast, Speed = 2f, Weight = 31.5f, Drops = ["pelt", "fang"] };
            wolf.Stats.Health = 30;
            string json = JsonUtility.ToJson(wolf);
            Debug.Log(json);
            Debug.Log(JsonUtility.ToJson(new Stats { Health = 8 }, true));

            var copy = JsonUtility.FromJson<Monster>(json.Replace("30", "45"));
            Debug.Log($"{copy.Name}, {copy.Kind}, {copy.Stats.Health}, {copy.Drops.Count} drops, {copy.Speed}");

            var torch = new GameObject("Torch").AddComponent<Torch>();
            JsonUtility.FromJsonOverwrite("{\"fuel\": 12}", torch);
            Debug.Log($"Fuel {torch.Fuel}, {JsonUtility.ToJson(torch)}");

            try
            {
                JsonUtility.FromJson<Torch>("{}");
            }
            catch (ArgumentException exception)
            {
                Debug.Log(exception.Message.StartsWith("Cannot deserialize JSON to new instances of type 'Torch'"));
            }

            enum Kind { Humanoid, Beast }

            [Serializable]
            class Stats
            {
                public int Health;
            }

            class Monster
            {
                public string Name = "";
                public Kind Kind;
                public float Speed;
                public float Weight;
                public Stats Stats = new();
                public List<string> Drops = [];
                public Dictionary<string, int> Resistances = [];
                private int _secret = 7;
                public int Level { get; set; } = 3;

                public int Secret => _secret;
            }

            class Torch : MonoBehaviour
            {
                [SerializeField] private int fuel = 5;

                public int Fuel => fuel;
            }
            """);

        Assert.Equal(
            """
            {"Name":"Grey wolf","Kind":1,"Speed":2.0,"Weight":31.5,"Stats":{"Health":30},"Drops":["pelt","fang"]}
            {
                "Health": 8
            }
            Grey wolf, Beast, 45, 2 drops, 2
            Fuel 12, {"fuel":12}
            True

            """,
            output);
    }

    [Fact]
    public async Task The_Input_System_reads_the_same_keys()
    {
        var output = await OutputAsync(
            """
            using Sharpen.Engine;
            using Sharpen.Engine.InputSystem;

            new GameObject("Hero").AddComponent<Shortcuts>();
            Application.Run();

            class Shortcuts : MonoBehaviour
            {
                void Update()
                {
                    var keyboard = Keyboard.current;
                    if (keyboard.iKey.wasPressedThisFrame) Debug.Log("Inventory");
                    if (keyboard[Key.Digit2].wasPressedThisFrame) Debug.Log("Exit 2");
                    if (keyboard.enterKey.wasPressedThisFrame) Debug.Log($"{keyboard.enterKey.keyCode} on frame {Time.frameCount}");
                    if (keyboard.escapeKey.wasPressedThisFrame)
                    {
                        Application.Quit();
                    }
                    else if (keyboard.anyKey.wasPressedThisFrame)
                    {
                        Debug.Log("A key");
                    }
                }
            }
            """,
            ["i", "2", "x", "Enter", "Escape"]);

        Assert.Equal(
            """
            Inventory
            A key
            Exit 2
            A key
            A key
            Enter on frame 4
            A key

            """,
            output);
    }

    [Fact]
    public async Task Keys_arrive_one_a_frame()
    {
        var output = await OutputAsync(
            """
            using Sharpen.Engine;

            new GameObject("Hero").AddComponent<Mover>();
            Application.Run();

            class Mover : MonoBehaviour
            {
                Vector2Int cell = Vector2Int.zero;

                void Update()
                {
                    if (Input.GetKeyDown(KeyCode.D)) cell += Vector2Int.right;
                    if (Input.GetKeyDown(KeyCode.W)) cell += Vector2Int.up;
                    if (Input.GetKeyDown(KeyCode.Escape))
                    {
                        Debug.Log($"Stopped at {cell} on frame {Time.frameCount}");
                        Application.Quit();
                    }
                    else if (Input.anyKeyDown)
                    {
                        Debug.Log($"{Input.inputString} -> {cell}");
                    }
                }
            }
            """,
            ["d", "w", "d", "Escape"]);

        Assert.Equal(
            """
            d -> (1, 0)
            w -> (1, 1)
            d -> (2, 1)
            Stopped at (2, 1) on frame 4

            """,
            output);
    }

    [Fact]
    public async Task Time_moves_by_whole_frames_with_fixed_steps_and_a_time_scale()
    {
        var output = await OutputAsync("""
            using Sharpen.Engine;

            Application.targetFrameRate = 20;
            new GameObject("Clock").AddComponent<Ticker>();
            Application.Run();

            class Ticker : MonoBehaviour
            {
                int fixedSteps;

                void FixedUpdate() => fixedSteps++;

                void Update()
                {
                    if (Time.frameCount == 3) Time.timeScale = 0.5f;
                    if (Time.frameCount == 6)
                    {
                        Debug.Log($"{Mathf.RoundToInt(Time.time * 1000)} ms, {fixedSteps} fixed steps, delta {Mathf.RoundToInt(Time.deltaTime * 1000)} ms");
                        Application.Quit();
                    }
                }
            }
            """);

        Assert.Equal("175 ms, 9 fixed steps, delta 25 ms\n", output);
    }

    [Fact]
    public async Task Random_Object_vectors_Mathf_and_Debug_work_as_in_Unity()
    {
        var session = await RunAsync("""
            using Sharpen.Engine;

            Random.InitState(42);
            Console.WriteLine(Random.Range(1, 7) == new System.Random(42).Next(1, 7));
            var a = new Vector3(1, 2, 2);
            Console.WriteLine($"{a} {a.magnitude} {a.normalized * 3} {Vector3.Distance(a, Vector3.zero)}");
            Console.WriteLine($"{Mathf.Clamp(15, 0, 10)} {Mathf.RoundToInt(Mathf.Lerp(0f, 10f, 0.25f) * 10)} {Mathf.Round(2.5f)} {Mathf.Sign(0f)} {new Vector2Int(3, 4).magnitude} {new Vector2Int(3, 4) + Vector2Int.up}");
            Debug.Log(null);
            Debug.Log(new Vector2(1.5f, 0));
            Debug.Log(new GameObject("Crate"));
            Debug.LogWarning("Low health");
            Debug.LogError("Out of arrows");
            """);

        Assert.Equal(
            """
            True
            (1.00, 2.00, 2.00) 3 (1.00, 2.00, 2.00) 3
            10 25 2 1 5 (3, 5)
            Null
            (1.50, 0.00)
            Crate (Sharpen.Engine.GameObject)
            Low health
            Out of arrows

            """,
            session.StandardOutput.ReplaceLineEndings("\n"));
        Assert.Contains(session.Screen, run => run.Text.Contains("Low health", StringComparison.Ordinal) && run.Style.Foreground == ConsoleColor.Yellow);
        Assert.Contains(session.Screen, run => run.Text.Contains("Out of arrows", StringComparison.Ordinal) && run.Style.Foreground == ConsoleColor.Red);
    }

    [Fact]
    public async Task Checks_run_frames_without_waiting_and_interactive_runs_play_in_real_time()
    {
        const string Game = """
            using Sharpen.Engine;

            new GameObject("Counter").AddComponent<Counter>();
            Application.Run();

            class Counter : MonoBehaviour
            {
                public static int Frames = 6;

                void Update()
                {
                    if (Time.frameCount == Frames) Application.Quit();
                }
            }
            """;

        // 600 frames would take 20 seconds in real time, twice the check's time limit.
        Assert.Equal(string.Empty, await OutputAsync(Game.Replace("Frames = 6", "Frames = 600", StringComparison.Ordinal)));

        var clock = Stopwatch.StartNew();
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail(Game), RunOptions.InteractiveRun);
        Assert.Equal(RunState.Completed, await TestSupport.WaitAsync(session));
        Assert.True(clock.Elapsed >= TimeSpan.FromMilliseconds(150), $"Six frames at 30 a second took only {clock.ElapsedMilliseconds} ms.");
    }

    [Fact]
    public async Task A_game_that_never_quits_can_still_be_stopped()
    {
        var session = new ProgramRunner().Start(
            TestSupport.CompileOrFail("""
                using Sharpen.Engine;

                new GameObject("Spinner").AddComponent<Spinner>();
                Application.Run();

                class Spinner : MonoBehaviour
                {
                    void Update()
                    {
                    }
                }
                """),
            new RunOptions { Interactive = false, Timeout = TimeSpan.FromSeconds(1) });

        Assert.Equal(RunState.TimedOut, await TestSupport.WaitAsync(session));
    }

    [Fact]
    public async Task A_running_game_shows_its_hierarchy_and_inspector_fields_when_asked()
    {
        var session = new ProgramRunner().Start(
            TestSupport.CompileOrFail("""
                using Sharpen.Engine;

                var hero = new GameObject("Hero");
                hero.AddComponent<Health>();
                var sword = new GameObject("Sword");
                sword.transform.SetParent(hero.transform);
                sword.SetActive(false);
                Application.Run();

                class Health : MonoBehaviour
                {
                    public int hp = 10;
                    public string[] bag = ["rope", "torch"];
                    [SerializeField] private int armour = 2;
                    [HideInInspector] public int hidden = 1;
                    private int secret = 3;

                    void Update() => hp = 10 + secret + armour + hidden - 6;
                }
                """),
            RunOptions.InteractiveRun);

        for (var i = 0; i < 100 && session.Engine.Latest is null; i++)
        {
            session.Engine.Refresh();
            await Task.Delay(50);
        }

        session.Stop();
        await TestSupport.WaitAsync(session);
        var scene = session.Engine.Latest;

        Assert.True(session.Engine.IsAvailable);
        Assert.NotNull(scene);
        Assert.Equal([("Hero", 0, true), ("Sword", 1, false)], scene.Objects.Select(o => (o.Name, o.Depth, o.Active)));
        var health = scene.Objects[0].Components.Single(c => c.Type == "Health");
        Assert.Equal(
            [new EngineField("hp", "10"), new EngineField("bag", "[rope, torch]"), new EngineField("armour", "2")],
            health.Fields);
        Assert.Equal("Transform", scene.Objects[0].Components[0].Type);
    }

    // Sharpen hides problems in its own support code from learners, so this is where they'd show.
    [Fact]
    public void The_engine_compiles_without_errors()
    {
        var compilation = TestSupport.Factory.Create(
            [new SourceFile("Program.cs", "using Sharpen.Engine;\nDebug.Log(\"ready\");")], packages: null, CancellationToken.None, out _);

        Assert.Empty(compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.ToString()));
    }

    [Fact]
    public void Programs_that_dont_use_the_engine_are_compiled_without_it()
    {
        var program = Assembly.Load(TestSupport.CompileOrFail("Console.WriteLine(new Random(1).Next(1, 2));"));
        var game = Assembly.Load(TestSupport.CompileOrFail("using Sharpen.Engine;\nConsole.WriteLine(Random.Range(1, 2));"));

        Assert.Null(program.GetType("Sharpen.Engine.GameObject"));
        Assert.NotNull(game.GetType("Sharpen.Engine.GameObject"));
    }

    private static async Task<string> OutputAsync(string code, IReadOnlyList<string>? input = null) =>
        (await RunAsync(code, input)).StandardOutput.ReplaceLineEndings("\n");

    private static async Task<RunSession> RunAsync(string code, IReadOnlyList<string>? input = null)
    {
        var session = new ProgramRunner().Start(TestSupport.CompileOrFail(code), RunOptions.Check(input ?? []));
        await TestSupport.WaitAsync(session);
        Assert.True(session.State == RunState.Completed, session.FailureMessage);
        return session;
    }
}
