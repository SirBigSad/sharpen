namespace Sharpen.Core.Compilation;

/// <summary>
/// Sharpen Engine: Unity's way of making games, for text games. <c>using Sharpen.Engine;</c> gives a program game
/// objects with components, MonoBehaviour scripts with Awake, Start, Update and the rest, coroutines, prefabs,
/// scriptable objects, scenes, Time, Input, Debug, Mathf, vectors and Random, with Unity's names, so the habits carry
/// over to Unity; its UI is in <see cref="EngineUiSource"/>. It's compiled into a program only when the program
/// mentions Sharpen.Engine (see <see cref="IsUsedBy"/>), and in those programs Random and Object mean the engine's, as
/// they do in Unity scripts.
/// </summary>
internal static class EngineSource
{
    public const string FileName = "Sharpen.Engine.g.cs";

    /// <summary>The class whose fields Sharpen sets when a program starts (see ProgramHooks).</summary>
    public const string HostTypeName = "__SharpenEngine";

    /// <summary>True inside Sharpen, so the engine colours and reads Sharpen's console rather than a real one.</summary>
    public const string HostedField = "Hosted";

    /// <summary>
    /// True when frames wait for real time to pass, so a game runs at its frame rate. Checks and tests run frames as
    /// fast as they can instead: the frames and their times are the same either way.
    /// </summary>
    public const string PacedField = "Paced";

    /// <summary>Where the game sends the scene, as JSON, for Sharpen's live hierarchy.</summary>
    public const string SnapshotField = "Snapshot";

    /// <summary>Asked at the end of each frame: whether Sharpen wants the scene sent.</summary>
    public const string WantsSnapshotField = "WantsSnapshot";

    /// <summary>
    /// Where the game sends its canvases as a page, as JSON (see Execution.UiPage), when they change. Left null, as in a
    /// check, the page is printed instead (see <see cref="EngineUiSource"/>).
    /// </summary>
    public const string CanvasShowerField = "ShowCanvas";

    /// <summary>Asked at the start of each frame for the player's next click or typing on the page, or null if there's none.</summary>
    public const string CanvasEventReaderField = "ReadCanvasEvent";

    /// <summary>Marks a Play mode test, which TestHarness plays through <see cref="UnityTestRunnerTypeName"/>.</summary>
    public const string UnityTestTypeName = "Sharpen.Engine.TestTools.UnityTestAttribute";

    /// <summary>The class whose static Run plays a [UnityTest]'s coroutine until it ends, throwing what it threw.</summary>
    public const string UnityTestRunnerTypeName = "Sharpen.Engine.Internals.UnityTests";

    private const string Namespace = "Sharpen.Engine";

    public static bool IsUsedBy(IReadOnlyList<SourceFile> sources) =>
        sources.Any(source => source.Text.Contains(Namespace, StringComparison.Ordinal));

    public const string Text = """
        global using Random = global::Sharpen.Engine.Random;
        global using Object = global::Sharpen.Engine.Object;

        internal static class __SharpenEngine
        {
            internal static bool Hosted;
            internal static bool Paced = true;
            internal static global::System.Action<string>? Snapshot;
            internal static global::System.Func<bool>? WantsSnapshot;
            internal static global::System.Action<string>? ShowCanvas;
            internal static global::System.Func<string?>? ReadCanvasEvent;
        }

        namespace Sharpen.Engine
        {
            // Inside the namespace, so a learner's own class called Console or Action can't get in the way.
            using System;
            using System.Collections;
            using System.Collections.Generic;
            using System.Diagnostics.CodeAnalysis;
            using System.Globalization;
            using System.IO;
            using System.Linq;
            using System.Reflection;
            using System.Runtime.ExceptionServices;
            using System.Text;
            using System.Text.Json;
            using Sharpen.Engine.InputSystem;
            using Sharpen.Engine.Internals;
            using Sharpen.Engine.SceneManagement;

            /// <summary>
            /// The base of everything the engine looks after: game objects, components and scriptable objects. As in
            /// Unity, a destroyed object compares equal to null, so "if (enemy != null)" is false once it's destroyed.
            /// </summary>
            public class Object
            {
                private static int s_lastId;
                private string _name = string.Empty;

                internal readonly int Id = ++s_lastId;
                internal bool IsDestroyed;

                public virtual string name
                {
                    get => _name;
                    set => _name = value ?? string.Empty;
                }

                public int GetInstanceID() => Id;

                public override string ToString() => $"{name} ({GetType().FullName})";

                public override bool Equals(object? other) => other is Object engineObject ? this == engineObject : other is null && IsDestroyed;

                public override int GetHashCode() => Id;

                public static implicit operator bool(Object? target) => target is not null && !target.IsDestroyed;

                public static bool operator ==(Object? left, Object? right)
                {
                    var leftGone = left is null || left.IsDestroyed;
                    var rightGone = right is null || right.IsDestroyed;
                    return leftGone || rightGone ? leftGone && rightGone : ReferenceEquals(left, right);
                }

                public static bool operator !=(Object? left, Object? right) => !(left == right);

                /// <summary>Makes a copy of a game object (with its components and children), a component's game object, or a scriptable object.</summary>
                public static T Instantiate<T>(T original) where T : Object => Cloner.Clone(original, parent: null, position: null);

                public static T Instantiate<T>(T original, Transform? parent) where T : Object => Cloner.Clone(original, parent, position: null);

                public static T Instantiate<T>(T original, Vector3 position) where T : Object => Cloner.Clone(original, parent: null, position);

                public static T Instantiate<T>(T original, Vector3 position, Transform? parent) where T : Object => Cloner.Clone(original, parent, position);

                /// <summary>Destroys the object at the end of this frame, or after a delay in seconds.</summary>
                public static void Destroy(Object? target) => World.Destroy(target, 0f);

                public static void Destroy(Object? target, float delay) => World.Destroy(target, delay);

                public static void DestroyImmediate(Object? target)
                {
                    if (target is not null && !target.IsDestroyed)
                    {
                        World.DestroyNow(target);
                    }
                }

                /// <summary>Keeps a root game object when a new scene is loaded.</summary>
                public static void DontDestroyOnLoad(Object target) => World.KeepBetweenScenes(target);

                public static T? FindFirstObjectByType<T>() where T : Object => World.FindAll<T>(includeInactive: false).FirstOrDefault();

                public static T? FindAnyObjectByType<T>() where T : Object => FindFirstObjectByType<T>();

                public static T[] FindObjectsByType<T>(FindObjectsSortMode sortMode) where T : Object =>
                    FindObjectsByType<T>(FindObjectsInactive.Exclude, sortMode);

                public static T[] FindObjectsByType<T>(FindObjectsInactive findObjectsInactive, FindObjectsSortMode sortMode) where T : Object
                {
                    var found = World.FindAll<T>(findObjectsInactive == FindObjectsInactive.Include);
                    return (sortMode == FindObjectsSortMode.InstanceID ? found.OrderBy(o => o.Id) : found).ToArray();
                }
            }

            public enum FindObjectsSortMode
            {
                None,
                InstanceID,
            }

            public enum FindObjectsInactive
            {
                Exclude,
                Include,
            }

            /// <summary>A thing in the game. On its own it's only a name and a Transform; its components make it do things.</summary>
            public sealed class GameObject : Object
            {
                private bool _activeSelf = true;
                private string _tag = "Untagged";

                public GameObject()
                    : this("New Game Object")
                {
                }

                public GameObject(string name)
                    : this(name, inScene: true)
                {
                }

                public GameObject(string name, params Type[] components)
                    : this(name)
                {
                    foreach (var component in components)
                    {
                        AddComponent(component);
                    }
                }

                internal GameObject(string name, bool inScene)
                {
                    this.name = name;
                    transform = new Transform();
                    transform.Attach(this);
                    Components.Add(transform);
                    if (inScene)
                    {
                        World.Add(this);
                    }
                }

                internal List<Component> Components { get; } = new();

                internal bool IsInScene { get; set; }

                internal Scene SceneValue { get; set; }

                public Transform transform { get; }

                /// <summary>The scene the object is in. A prefab isn't in one.</summary>
                public Scene scene => SceneValue;

                public string tag
                {
                    get => _tag;
                    set => _tag = value ?? "Untagged";
                }

                public bool activeSelf => _activeSelf;

                public bool activeInHierarchy => _activeSelf && (transform.parent?.gameObject.activeInHierarchy ?? true);

                /// <summary>
                /// Makes a prefab: a game object that isn't in the game, only copied into it with Instantiate. Its scripts
                /// never run; each copy's do.
                /// </summary>
                public static GameObject CreatePrefab(string name) => new(name, inScene: false);

                public void SetActive(bool value)
                {
                    if (_activeSelf == value)
                    {
                        return;
                    }

                    _activeSelf = value;
                    World.Sync(this);
                }

                public T AddComponent<T>() where T : Component => (T)AddComponent(typeof(T));

                public Component AddComponent(Type componentType)
                {
                    ArgumentNullException.ThrowIfNull(componentType);
                    if (!typeof(Component).IsAssignableFrom(componentType) || componentType.IsAbstract)
                    {
                        throw new ArgumentException($"{componentType.Name} isn't a component. Scripts you add derive from MonoBehaviour.", nameof(componentType));
                    }

                    if (componentType == typeof(Transform))
                    {
                        throw new ArgumentException("Every game object already has exactly one Transform.", nameof(componentType));
                    }

                    if (componentType.IsDefined(typeof(DisallowMultipleComponent), inherit: true) && GetComponent(componentType) is { } existing)
                    {
                        Debug.LogWarning($"{name} already has a {componentType.Name}, which doesn't allow more than one.");
                        return existing;
                    }

                    foreach (RequireComponent requirement in componentType.GetCustomAttributes(typeof(RequireComponent), inherit: true))
                    {
                        foreach (var required in requirement.Types.Where(type => GetComponent(type) is null))
                        {
                            AddComponent(required);
                        }
                    }

                    var component = (Component)Create.Instance(componentType);
                    component.Attach(this);
                    Components.Add(component);
                    if (component is MonoBehaviour behaviour)
                    {
                        World.SyncBehaviour(behaviour);
                    }

                    return component;
                }

                /// <summary>The first component of type T (a class or an interface), or null if there isn't one.</summary>
                public T? GetComponent<T>()
                {
                    foreach (var component in Components)
                    {
                        if (!component.IsDestroyed && component is T match)
                        {
                            return match;
                        }
                    }

                    return default;
                }

                public Component? GetComponent(Type type) => Components.FirstOrDefault(c => !c.IsDestroyed && type.IsInstanceOfType(c));

                public bool TryGetComponent<T>([MaybeNullWhen(false)] out T component)
                {
                    if (GetComponent<T>() is { } found)
                    {
                        component = found;
                        return true;
                    }

                    component = default;
                    return false;
                }

                public T[] GetComponents<T>() => Components.Where(c => !c.IsDestroyed).OfType<T>().ToArray();

                public T? GetComponentInChildren<T>(bool includeInactive = false) => GetComponentsInChildren<T>(includeInactive).FirstOrDefault();

                public T[] GetComponentsInChildren<T>(bool includeInactive = false) =>
                    SelfAndDescendants().Where(o => includeInactive || o.activeInHierarchy).SelectMany(o => o.GetComponents<T>()).ToArray();

                public T? GetComponentInParent<T>()
                {
                    for (Transform? current = transform; current is not null; current = current.parent)
                    {
                        if (current.gameObject.GetComponent<T>() is { } found)
                        {
                            return found;
                        }
                    }

                    return default;
                }

                public bool CompareTag(string tag) => _tag == tag;

                /// <summary>Calls the method with this name on every script on this object.</summary>
                public void SendMessage(string methodName, object? value = null) => Messenger.Send([this], methodName, value);

                /// <summary>Calls the method with this name on every script on this object and its children.</summary>
                public void BroadcastMessage(string methodName, object? value = null) => Messenger.Send(SelfAndDescendants(), methodName, value);

                /// <summary>The first active game object with this name. A path like "Camp/Fire" looks inside a parent.</summary>
                public static GameObject? Find(string name) => World.Find(name);

                public static GameObject? FindWithTag(string tag) => World.Objects.FirstOrDefault(o => o.activeInHierarchy && o.CompareTag(tag));

                public static GameObject? FindGameObjectWithTag(string tag) => FindWithTag(tag);

                public static GameObject[] FindGameObjectsWithTag(string tag) => World.Objects.Where(o => o.activeInHierarchy && o.CompareTag(tag)).ToArray();

                internal IEnumerable<GameObject> SelfAndDescendants()
                {
                    yield return this;
                    foreach (var child in transform.Children.ToArray())
                    {
                        foreach (var descendant in child.gameObject.SelfAndDescendants())
                        {
                            yield return descendant;
                        }
                    }
                }
            }

            /// <summary>Something attached to a game object. Every component knows its game object and its Transform.</summary>
            public class Component : Object
            {
                private GameObject? _gameObject;

                public GameObject gameObject => _gameObject ?? throw new InvalidOperationException(
                    $"This {GetType().Name} was made with new, so it isn't on a game object. Add it with AddComponent<{GetType().Name}>() instead.");

                public Transform transform => gameObject.transform;

                public override string name
                {
                    get => gameObject.name;
                    set => gameObject.name = value;
                }

                public string tag
                {
                    get => gameObject.tag;
                    set => gameObject.tag = value;
                }

                internal void Attach(GameObject owner) => _gameObject = owner;

                public override string ToString() => $"{_gameObject?.name} ({GetType().FullName})";

                public T? GetComponent<T>() => gameObject.GetComponent<T>();

                public Component? GetComponent(Type type) => gameObject.GetComponent(type);

                public bool TryGetComponent<T>([MaybeNullWhen(false)] out T component) => gameObject.TryGetComponent(out component);

                public T[] GetComponents<T>() => gameObject.GetComponents<T>();

                public T? GetComponentInChildren<T>(bool includeInactive = false) => gameObject.GetComponentInChildren<T>(includeInactive);

                public T[] GetComponentsInChildren<T>(bool includeInactive = false) => gameObject.GetComponentsInChildren<T>(includeInactive);

                public T? GetComponentInParent<T>() => gameObject.GetComponentInParent<T>();

                public bool CompareTag(string tag) => gameObject.CompareTag(tag);

                public void SendMessage(string methodName, object? value = null) => gameObject.SendMessage(methodName, value);

                public void BroadcastMessage(string methodName, object? value = null) => gameObject.BroadcastMessage(methodName, value);
            }

            /// <summary>Where a game object is, and which objects it holds. Positions are in world space, a child's relative to its parent.</summary>
            public sealed class Transform : Component, IEnumerable<Transform>
            {
                private readonly List<Transform> _children = new();
                private Transform? _parent;

                internal Transform()
                {
                }

                internal IReadOnlyList<Transform> Children => _children;

                public Vector3 localPosition { get; set; }

                public Vector3 position
                {
                    get => _parent is null ? localPosition : _parent.position + localPosition;
                    set => localPosition = _parent is null ? value : value - _parent.position;
                }

                public Transform? parent
                {
                    get => _parent;
                    set => SetParent(value);
                }

                public Transform root => _parent is null ? this : _parent.root;

                public int childCount => _children.Count;

                public Transform GetChild(int index) => _children[index];

                public int GetSiblingIndex() => _parent?._children.IndexOf(this) ?? 0;

                public void SetParent(Transform? parent) => SetParent(parent, worldPositionStays: true);

                public void SetParent(Transform? parent, bool worldPositionStays)
                {
                    if (ReferenceEquals(parent, _parent))
                    {
                        return;
                    }

                    for (var ancestor = parent; ancestor is not null; ancestor = ancestor._parent)
                    {
                        if (ReferenceEquals(ancestor, this))
                        {
                            throw new InvalidOperationException($"{name} can't go inside {parent!.name}, because {parent.name} is already inside {name}.");
                        }
                    }

                    var worldPosition = position;
                    _parent?._children.Remove(this);
                    _parent = parent;
                    parent?._children.Add(this);
                    if (worldPositionStays)
                    {
                        position = worldPosition;
                    }

                    World.Reparented(gameObject);
                }

                /// <summary>The child with this name, or null. A path like "Pack/Potion" looks deeper.</summary>
                public Transform? Find(string path)
                {
                    Transform? current = this;
                    foreach (var part in path.Split('/'))
                    {
                        current = current?._children.FirstOrDefault(child => child.name == part);
                    }

                    return current;
                }

                public void Translate(Vector3 translation) => position += translation;

                public void Translate(float x, float y, float z) => Translate(new Vector3(x, y, z));

                public bool IsChildOf(Transform parent)
                {
                    for (Transform? current = this; current is not null; current = current._parent)
                    {
                        if (ReferenceEquals(current, parent))
                        {
                            return true;
                        }
                    }

                    return false;
                }

                public void DetachChildren()
                {
                    foreach (var child in _children.ToArray())
                    {
                        child.SetParent(null);
                    }
                }

                internal void Detach()
                {
                    _parent?._children.Remove(this);
                    _parent = null;
                }

                public IEnumerator<Transform> GetEnumerator() => _children.ToList().GetEnumerator();

                IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
            }

            /// <summary>A component that can be switched on and off with enabled.</summary>
            public class Behaviour : Component
            {
                private bool _enabled = true;

                public bool enabled
                {
                    get => _enabled;
                    set
                    {
                        if (_enabled == value)
                        {
                            return;
                        }

                        _enabled = value;
                        EnabledChanged();
                    }
                }

                public bool isActiveAndEnabled => _enabled && gameObject.activeInHierarchy;

                internal virtual void EnabledChanged()
                {
                }
            }

            /// <summary>
            /// The base of every script. The engine calls the methods it finds by name, whether public or private:
            /// Awake, OnEnable, Start, FixedUpdate, Update, LateUpdate, OnDisable, OnDestroy and OnApplicationQuit.
            /// </summary>
            public class MonoBehaviour : Behaviour
            {
                internal bool Awoken { get; set; }

                internal bool Started { get; set; }

                internal bool Live { get; set; }

                internal override void EnabledChanged() => World.SyncBehaviour(this);

                /// <summary>Runs the method up to its first yield now, and the rest over the coming frames.</summary>
                public Coroutine StartCoroutine(IEnumerator routine) => Scheduler.Start(this, routine);

                public void StopCoroutine(Coroutine? routine) => Scheduler.Stop(this, routine);

                public void StopCoroutine(IEnumerator routine) => Scheduler.Stop(this, routine);

                public void StopAllCoroutines() => Scheduler.StopAll(this);

                /// <summary>Calls the method with this name once, after a delay in seconds.</summary>
                public void Invoke(string methodName, float time) => Invoker.Add(this, methodName, time, repeatRate: null);

                /// <summary>Calls the method with this name after a delay, then again every repeatRate seconds.</summary>
                public void InvokeRepeating(string methodName, float time, float repeatRate) => Invoker.Add(this, methodName, time, repeatRate);

                public void CancelInvoke() => Invoker.Cancel(this, methodName: null);

                public void CancelInvoke(string methodName) => Invoker.Cancel(this, methodName);

                public bool IsInvoking() => Invoker.IsInvoking(this, methodName: null);

                public bool IsInvoking(string methodName) => Invoker.IsInvoking(this, methodName);

                public static void print(object? message) => Debug.Log(message);
            }

            /// <summary>Data that lives outside any game object, such as an item's stats or a monster's template.</summary>
            public class ScriptableObject : Object
            {
                public static T CreateInstance<T>() where T : ScriptableObject => (T)CreateInstance(typeof(T));

                public static ScriptableObject CreateInstance(Type type)
                {
                    ArgumentNullException.ThrowIfNull(type);
                    if (!typeof(ScriptableObject).IsAssignableFrom(type) || type.IsAbstract)
                    {
                        throw new ArgumentException($"{type.Name} isn't a ScriptableObject you can create.", nameof(type));
                    }

                    var asset = (ScriptableObject)Create.Instance(type);
                    World.Wake(asset);
                    return asset;
                }
            }

            /// <summary>What a coroutine can wait for with yield return.</summary>
            public class YieldInstruction
            {
            }

            /// <summary>A running coroutine. Yield it from another coroutine to wait until it finishes.</summary>
            public sealed class Coroutine : YieldInstruction
            {
                internal Coroutine(MonoBehaviour owner, IEnumerator routine)
                {
                    Owner = owner;
                    Routine = routine;
                    Stack.Push(routine);
                }

                internal MonoBehaviour Owner { get; }

                internal IEnumerator Routine { get; }

                internal Stack<IEnumerator> Stack { get; } = new();

                internal List<Coroutine> Waiters { get; } = new();

                internal Moment WaitsFor { get; set; }

                internal int NotBefore { get; set; }

                internal double ResumeAt { get; set; }

                internal bool Done { get; set; }
            }

            /// <summary>Waits this many seconds of game time, which Time.timeScale speeds up or slows down.</summary>
            public sealed class WaitForSeconds : YieldInstruction
            {
                public WaitForSeconds(float seconds) => Seconds = seconds;

                internal float Seconds { get; }
            }

            /// <summary>Waits until the end of this frame, after every LateUpdate.</summary>
            public sealed class WaitForEndOfFrame : YieldInstruction
            {
            }

            /// <summary>Waits until after the next round of FixedUpdate.</summary>
            public sealed class WaitForFixedUpdate : YieldInstruction
            {
            }

            /// <summary>Something a coroutine waits for while keepWaiting is true. It's checked once a frame.</summary>
            public abstract class CustomYieldInstruction : IEnumerator
            {
                public abstract bool keepWaiting { get; }

                public object? Current => null;

                public bool MoveNext() => keepWaiting;

                public virtual void Reset()
                {
                }
            }

            public sealed class WaitUntil : CustomYieldInstruction
            {
                private readonly Func<bool> _predicate;

                public WaitUntil(Func<bool> predicate) => _predicate = predicate;

                public override bool keepWaiting => !_predicate();
            }

            public sealed class WaitWhile : CustomYieldInstruction
            {
                private readonly Func<bool> _predicate;

                public WaitWhile(Func<bool> predicate) => _predicate = predicate;

                public override bool keepWaiting => _predicate();
            }

            /// <summary>Waits this many seconds whatever Time.timeScale is.</summary>
            public sealed class WaitForSecondsRealtime : CustomYieldInstruction
            {
                private double? _until;

                public WaitForSecondsRealtime(float time) => waitTime = time;

                public float waitTime { get; set; }

                public override bool keepWaiting
                {
                    get
                    {
                        _until ??= Clock.UnscaledTime + waitTime;
                        if (Clock.UnscaledTime + Clock.Tolerance < _until)
                        {
                            return true;
                        }

                        _until = null;
                        return false;
                    }
                }

                public override void Reset() => _until = null;
            }

            /// <summary>Starts and stops the game loop.</summary>
            public static class Application
            {
                /// <summary>Frames per second. Text games are smooth at 30, the default.</summary>
                public static int targetFrameRate { get; set; } = 30;

                public static bool isPlaying => World.IsRunning;

                public static event Action? quitting;

                /// <summary>
                /// Runs the game, frame after frame, until Application.Quit is called. It also ends by itself once
                /// nothing is left that could ever run: no Update, coroutine or Invoke.
                /// </summary>
                public static void Run() => World.Run();

                /// <summary>Ends the game at the end of this frame.</summary>
                public static void Quit() => World.QuitRequested = true;

                /// <summary>
                /// The folder for files a game writes and keeps, such as saves and settings. On the phone it's the program's
                /// own folder, which in checks is a new, empty one.
                /// </summary>
                public static string persistentDataPath => Environment.CurrentDirectory;

                /// <summary>
                /// The folder of files that come with the game, StreamingAssets in Unity. On the phone it's the program's own
                /// folder too, so a program writes the files it means to read there first.
                /// </summary>
                public static string streamingAssetsPath => Environment.CurrentDirectory;

                internal static void RaiseQuitting() => quitting?.Invoke();
            }

            /// <summary>
            /// Unity's JSON tool. It follows the Inspector's rules: it writes and reads an object's public and
            /// [SerializeField] fields of the types Unity can save, never properties, dictionaries or a list on its own.
            /// An enum is written as its number, and a reference to a Unity object as its instance ID.
            /// </summary>
            public static class JsonUtility
            {
                public static string ToJson(object? obj) => ToJson(obj, prettyPrint: false);

                public static string ToJson(object? obj, bool prettyPrint) => obj is null ? string.Empty : UnityJson.Write(obj, prettyPrint);

                public static T FromJson<T>(string json) => (T)FromJson(json, typeof(T));

                /// <summary>A new object of the type, its fields filled from the JSON. Unity objects need FromJsonOverwrite.</summary>
                public static object FromJson(string json, Type type)
                {
                    if (typeof(Object).IsAssignableFrom(type))
                    {
                        throw new ArgumentException($"Cannot deserialize JSON to new instances of type '{type.Name}'. Use FromJsonOverwrite on one that exists.");
                    }

                    var target = Create.Instance(type);
                    UnityJson.Read(json, target);
                    return target;
                }

                /// <summary>Fills an existing object's fields from the JSON, leaving the fields it doesn't mention alone.</summary>
                public static void FromJsonOverwrite(string json, object objectToOverwrite) => UnityJson.Read(json, objectToOverwrite);
            }

            /// <summary>Game time. Every frame is the same length, 1 / Application.targetFrameRate seconds.</summary>
            public static class Time
            {
                private static float s_fixedDeltaTime = 0.02f;
                private static float s_timeScale = 1f;

                /// <summary>Seconds since the game started, at the start of this frame. In FixedUpdate, the fixed time.</summary>
                public static float time => (float)(Clock.InFixedStep ? Clock.FixedTime : Clock.Time);

                public static float unscaledTime => (float)Clock.UnscaledTime;

                /// <summary>Seconds this frame stands for. Multiply speeds by it to move per second rather than per frame.</summary>
                public static float deltaTime => Clock.InFixedStep ? s_fixedDeltaTime : (float)(Clock.FrameLength * s_timeScale);

                public static float unscaledDeltaTime => (float)Clock.FrameLength;

                public static float fixedTime => (float)Clock.FixedTime;

                public static float fixedDeltaTime
                {
                    get => s_fixedDeltaTime;
                    set => s_fixedDeltaTime = Math.Max(value, 0.0001f);
                }

                /// <summary>How fast game time passes: 1 is normal, 0.5 half speed, 0 paused.</summary>
                public static float timeScale
                {
                    get => s_timeScale;
                    set => s_timeScale = Math.Max(value, 0f);
                }

                public static int frameCount => Clock.Frame;

                /// <summary>Real seconds since the program started. Unlike time, it isn't the same from run to run.</summary>
                public static float realtimeSinceStartup => (float)Clock.Real.Elapsed.TotalSeconds;
            }

            /// <summary>
            /// Key presses, read once a frame. A text console reports keys as they're pressed, not held or let go,
            /// so there's GetKeyDown but no GetKey or GetKeyUp.
            /// </summary>
            public static class Input
            {
                private static readonly HashSet<KeyCode> s_down = new();
                private static string s_typed = string.Empty;
                private static int s_readFrame = -1;

                public static bool anyKeyDown
                {
                    get
                    {
                        Read();
                        return s_down.Count > 0;
                    }
                }

                /// <summary>The text typed this frame.</summary>
                public static string inputString
                {
                    get
                    {
                        Read();
                        return s_typed;
                    }
                }

                public static bool GetKeyDown(KeyCode key)
                {
                    Read();
                    return s_down.Contains(key);
                }

                // One key a frame, so keys typed quickly arrive in order, a frame apart.
                private static void Read()
                {
                    if (s_readFrame == Clock.Frame)
                    {
                        return;
                    }

                    s_readFrame = Clock.Frame;
                    s_down.Clear();
                    s_typed = string.Empty;
                    if (!EngineConsole.KeyAvailable())
                    {
                        return;
                    }

                    var key = EngineConsole.ReadKey();
                    s_down.Add(KeyMap.From(key));
                    s_typed = key.KeyChar switch
                    {
                        '\0' => string.Empty,
                        '\r' => "\n",
                        _ => key.KeyChar.ToString(),
                    };
                }
            }

            public enum KeyCode
            {
                None,
                Backspace,
                Tab,
                Return,
                Escape,
                Space,
                Delete,
                Insert,
                Home,
                End,
                PageUp,
                PageDown,
                UpArrow,
                DownArrow,
                RightArrow,
                LeftArrow,
                Minus,
                Equals,
                Comma,
                Period,
                Slash,
                Alpha0,
                Alpha1,
                Alpha2,
                Alpha3,
                Alpha4,
                Alpha5,
                Alpha6,
                Alpha7,
                Alpha8,
                Alpha9,
                Keypad0,
                Keypad1,
                Keypad2,
                Keypad3,
                Keypad4,
                Keypad5,
                Keypad6,
                Keypad7,
                Keypad8,
                Keypad9,
                A,
                B,
                C,
                D,
                E,
                F,
                G,
                H,
                I,
                J,
                K,
                L,
                M,
                N,
                O,
                P,
                Q,
                R,
                S,
                T,
                U,
                V,
                W,
                X,
                Y,
                Z,
                F1,
                F2,
                F3,
                F4,
                F5,
                F6,
                F7,
                F8,
                F9,
                F10,
                F11,
                F12,
            }

            /// <summary>Messages for the console: Log in the normal colour, LogWarning in yellow, LogError in red.</summary>
            public static class Debug
            {
                public static void Log(object? message) => EngineConsole.WriteLine(Text(message), color: null);

                public static void LogFormat(string format, params object?[] args) => Log(string.Format(CultureInfo.InvariantCulture, format, args));

                public static void LogWarning(object? message) => EngineConsole.WriteLine(Text(message), ConsoleColor.Yellow);

                public static void LogError(object? message) => EngineConsole.WriteLine(Text(message), ConsoleColor.Red);

                public static void LogException(Exception exception) => LogError($"{exception.GetType().Name}: {exception.Message}");

                public static void Assert(bool condition)
                {
                    if (!condition)
                    {
                        LogError("Assertion failed");
                    }
                }

                public static void Assert(bool condition, object? message)
                {
                    if (!condition)
                    {
                        LogError(message);
                    }
                }

                private static string Text(object? message) =>
                    message is null ? "Null" : Convert.ToString(message, CultureInfo.InvariantCulture) ?? string.Empty;
            }

            /// <summary>Random numbers. Call InitState with a seed to get the same numbers every run.</summary>
            public static class Random
            {
                private static global::System.Random s_random = new();

                public static void InitState(int seed) => s_random = new global::System.Random(seed);

                /// <summary>A number from 0 to 1.</summary>
                public static float value => (float)s_random.NextDouble();

                /// <summary>A whole number from min up to, but not including, max.</summary>
                public static int Range(int minInclusive, int maxExclusive) =>
                    maxExclusive <= minInclusive ? minInclusive : s_random.Next(minInclusive, maxExclusive);

                /// <summary>A number from min to max.</summary>
                public static float Range(float minInclusive, float maxInclusive) =>
                    minInclusive + (float)s_random.NextDouble() * (maxInclusive - minInclusive);
            }

            /// <summary>Maths for floats, the way games use it.</summary>
            public static class Mathf
            {
                public const float PI = MathF.PI;
                public const float Infinity = float.PositiveInfinity;
                public const float NegativeInfinity = float.NegativeInfinity;
                public const float Epsilon = float.Epsilon;
                public const float Deg2Rad = PI / 180f;
                public const float Rad2Deg = 180f / PI;

                public static float Abs(float f) => MathF.Abs(f);

                public static int Abs(int value) => Math.Abs(value);

                public static float Min(float a, float b) => a < b ? a : b;

                public static float Min(params float[] values) => values.Length == 0 ? 0f : values.Min();

                public static int Min(int a, int b) => a < b ? a : b;

                public static int Min(params int[] values) => values.Length == 0 ? 0 : values.Min();

                public static float Max(float a, float b) => a > b ? a : b;

                public static float Max(params float[] values) => values.Length == 0 ? 0f : values.Max();

                public static int Max(int a, int b) => a > b ? a : b;

                public static int Max(params int[] values) => values.Length == 0 ? 0 : values.Max();

                public static float Clamp(float value, float min, float max) => value < min ? min : value > max ? max : value;

                public static int Clamp(int value, int min, int max) => value < min ? min : value > max ? max : value;

                public static float Clamp01(float value) => Clamp(value, 0f, 1f);

                public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t);

                public static float LerpUnclamped(float a, float b, float t) => a + (b - a) * t;

                public static float InverseLerp(float a, float b, float value) => a != b ? Clamp01((value - a) / (b - a)) : 0f;

                public static float MoveTowards(float current, float target, float maxDelta) =>
                    MathF.Abs(target - current) <= maxDelta ? target : current + MathF.Sign(target - current) * maxDelta;

                public static float SmoothStep(float from, float to, float t)
                {
                    t = Clamp01(t);
                    t = -2f * t * t * t + 3f * t * t;
                    return to * t + from * (1f - t);
                }

                public static bool Approximately(float a, float b) =>
                    MathF.Abs(b - a) < MathF.Max(1E-06f * MathF.Max(MathF.Abs(a), MathF.Abs(b)), Epsilon * 8f);

                /// <summary>1 for zero and positive numbers, -1 for negative ones.</summary>
                public static float Sign(float f) => f >= 0f ? 1f : -1f;

                public static float Sqrt(float f) => MathF.Sqrt(f);

                public static float Pow(float f, float p) => MathF.Pow(f, p);

                public static float Exp(float power) => MathF.Exp(power);

                public static float Log(float f) => MathF.Log(f);

                public static float Log(float f, float p) => MathF.Log(f, p);

                public static float Log10(float f) => MathF.Log10(f);

                public static float Floor(float f) => MathF.Floor(f);

                public static float Ceil(float f) => MathF.Ceiling(f);

                /// <summary>Rounds to the nearest whole number; a half rounds to the even one, so 2.5 gives 2.</summary>
                public static float Round(float f) => MathF.Round(f);

                public static int FloorToInt(float f) => (int)MathF.Floor(f);

                public static int CeilToInt(float f) => (int)MathF.Ceiling(f);

                public static int RoundToInt(float f) => (int)MathF.Round(f);

                public static float Repeat(float t, float length) => Clamp(t - MathF.Floor(t / length) * length, 0f, length);

                public static float PingPong(float t, float length)
                {
                    t = Repeat(t, length * 2f);
                    return length - MathF.Abs(t - length);
                }

                public static float DeltaAngle(float current, float target)
                {
                    var delta = Repeat(target - current, 360f);
                    return delta > 180f ? delta - 360f : delta;
                }

                public static float Sin(float f) => MathF.Sin(f);

                public static float Cos(float f) => MathF.Cos(f);

                public static float Tan(float f) => MathF.Tan(f);

                public static float Asin(float f) => MathF.Asin(f);

                public static float Acos(float f) => MathF.Acos(f);

                public static float Atan(float f) => MathF.Atan(f);

                public static float Atan2(float y, float x) => MathF.Atan2(y, x);

                public static bool IsPowerOfTwo(int value) => value > 0 && (value & (value - 1)) == 0;
            }

            /// <summary>A point or direction in 2D: x and y.</summary>
            public struct Vector2 : IEquatable<Vector2>, IFormattable
            {
                public float x;
                public float y;

                public Vector2(float x, float y)
                {
                    this.x = x;
                    this.y = y;
                }

                public static Vector2 zero => new(0f, 0f);

                public static Vector2 one => new(1f, 1f);

                public static Vector2 up => new(0f, 1f);

                public static Vector2 down => new(0f, -1f);

                public static Vector2 left => new(-1f, 0f);

                public static Vector2 right => new(1f, 0f);

                public float magnitude => MathF.Sqrt(x * x + y * y);

                public float sqrMagnitude => x * x + y * y;

                public Vector2 normalized
                {
                    get
                    {
                        var length = magnitude;
                        return length > 1E-05f ? this / length : zero;
                    }
                }

                public float this[int index]
                {
                    get => index switch
                    {
                        0 => x,
                        1 => y,
                        _ => throw new IndexOutOfRangeException("A Vector2 has only x (0) and y (1)."),
                    };
                    set
                    {
                        switch (index)
                        {
                            case 0: x = value; break;
                            case 1: y = value; break;
                            default: throw new IndexOutOfRangeException("A Vector2 has only x (0) and y (1).");
                        }
                    }
                }

                public void Set(float newX, float newY)
                {
                    x = newX;
                    y = newY;
                }

                public void Normalize() => this = normalized;

                public static float Distance(Vector2 a, Vector2 b) => (a - b).magnitude;

                public static float Dot(Vector2 a, Vector2 b) => a.x * b.x + a.y * b.y;

                public static Vector2 Lerp(Vector2 a, Vector2 b, float t) => LerpUnclamped(a, b, Mathf.Clamp01(t));

                public static Vector2 LerpUnclamped(Vector2 a, Vector2 b, float t) => a + (b - a) * t;

                public static Vector2 MoveTowards(Vector2 current, Vector2 target, float maxDistanceDelta)
                {
                    var toTarget = target - current;
                    var distance = toTarget.magnitude;
                    return distance <= maxDistanceDelta || distance == 0f ? target : current + toTarget / distance * maxDistanceDelta;
                }

                public static Vector2 ClampMagnitude(Vector2 vector, float maxLength) =>
                    vector.sqrMagnitude > maxLength * maxLength ? vector.normalized * maxLength : vector;

                public static Vector2 Min(Vector2 a, Vector2 b) => new(MathF.Min(a.x, b.x), MathF.Min(a.y, b.y));

                public static Vector2 Max(Vector2 a, Vector2 b) => new(MathF.Max(a.x, b.x), MathF.Max(a.y, b.y));

                public static Vector2 operator +(Vector2 a, Vector2 b) => new(a.x + b.x, a.y + b.y);

                public static Vector2 operator -(Vector2 a, Vector2 b) => new(a.x - b.x, a.y - b.y);

                public static Vector2 operator -(Vector2 a) => new(-a.x, -a.y);

                public static Vector2 operator *(Vector2 a, float d) => new(a.x * d, a.y * d);

                public static Vector2 operator *(float d, Vector2 a) => new(a.x * d, a.y * d);

                public static Vector2 operator /(Vector2 a, float d) => new(a.x / d, a.y / d);

                /// <summary>True when the two are so close that the difference is only rounding.</summary>
                public static bool operator ==(Vector2 a, Vector2 b) => (a - b).sqrMagnitude < 1E-10f;

                public static bool operator !=(Vector2 a, Vector2 b) => !(a == b);

                public static implicit operator Vector3(Vector2 v) => new(v.x, v.y, 0f);

                public static implicit operator Vector2(Vector3 v) => new(v.x, v.y);

                public bool Equals(Vector2 other) => x == other.x && y == other.y;

                public override bool Equals(object? other) => other is Vector2 vector && Equals(vector);

                public override int GetHashCode() => HashCode.Combine(x, y);

                public override string ToString() => ToString(null, null);

                public string ToString(string? format) => ToString(format, null);

                public string ToString(string? format, IFormatProvider? formatProvider) =>
                    $"({Number.Format(x, format, formatProvider)}, {Number.Format(y, format, formatProvider)})";
            }

            /// <summary>A point or direction in 3D: x, y and z.</summary>
            public struct Vector3 : IEquatable<Vector3>, IFormattable
            {
                public float x;
                public float y;
                public float z;

                public Vector3(float x, float y, float z)
                {
                    this.x = x;
                    this.y = y;
                    this.z = z;
                }

                public Vector3(float x, float y)
                    : this(x, y, 0f)
                {
                }

                public static Vector3 zero => new(0f, 0f, 0f);

                public static Vector3 one => new(1f, 1f, 1f);

                public static Vector3 up => new(0f, 1f, 0f);

                public static Vector3 down => new(0f, -1f, 0f);

                public static Vector3 left => new(-1f, 0f, 0f);

                public static Vector3 right => new(1f, 0f, 0f);

                public static Vector3 forward => new(0f, 0f, 1f);

                public static Vector3 back => new(0f, 0f, -1f);

                public float magnitude => MathF.Sqrt(x * x + y * y + z * z);

                public float sqrMagnitude => x * x + y * y + z * z;

                public Vector3 normalized
                {
                    get
                    {
                        var length = magnitude;
                        return length > 1E-05f ? this / length : zero;
                    }
                }

                public float this[int index]
                {
                    get => index switch
                    {
                        0 => x,
                        1 => y,
                        2 => z,
                        _ => throw new IndexOutOfRangeException("A Vector3 has only x (0), y (1) and z (2)."),
                    };
                    set
                    {
                        switch (index)
                        {
                            case 0: x = value; break;
                            case 1: y = value; break;
                            case 2: z = value; break;
                            default: throw new IndexOutOfRangeException("A Vector3 has only x (0), y (1) and z (2).");
                        }
                    }
                }

                public void Set(float newX, float newY, float newZ)
                {
                    x = newX;
                    y = newY;
                    z = newZ;
                }

                public void Normalize() => this = normalized;

                public static float Distance(Vector3 a, Vector3 b) => (a - b).magnitude;

                public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z;

                public static Vector3 Cross(Vector3 a, Vector3 b) => new(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);

                public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => LerpUnclamped(a, b, Mathf.Clamp01(t));

                public static Vector3 LerpUnclamped(Vector3 a, Vector3 b, float t) => a + (b - a) * t;

                public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta)
                {
                    var toTarget = target - current;
                    var distance = toTarget.magnitude;
                    return distance <= maxDistanceDelta || distance == 0f ? target : current + toTarget / distance * maxDistanceDelta;
                }

                public static Vector3 ClampMagnitude(Vector3 vector, float maxLength) =>
                    vector.sqrMagnitude > maxLength * maxLength ? vector.normalized * maxLength : vector;

                public static Vector3 Scale(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);

                public static Vector3 Min(Vector3 a, Vector3 b) => new(MathF.Min(a.x, b.x), MathF.Min(a.y, b.y), MathF.Min(a.z, b.z));

                public static Vector3 Max(Vector3 a, Vector3 b) => new(MathF.Max(a.x, b.x), MathF.Max(a.y, b.y), MathF.Max(a.z, b.z));

                public static Vector3 operator +(Vector3 a, Vector3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);

                public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);

                public static Vector3 operator -(Vector3 a) => new(-a.x, -a.y, -a.z);

                public static Vector3 operator *(Vector3 a, float d) => new(a.x * d, a.y * d, a.z * d);

                public static Vector3 operator *(float d, Vector3 a) => new(a.x * d, a.y * d, a.z * d);

                public static Vector3 operator /(Vector3 a, float d) => new(a.x / d, a.y / d, a.z / d);

                /// <summary>True when the two are so close that the difference is only rounding.</summary>
                public static bool operator ==(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < 1E-10f;

                public static bool operator !=(Vector3 a, Vector3 b) => !(a == b);

                public bool Equals(Vector3 other) => x == other.x && y == other.y && z == other.z;

                public override bool Equals(object? other) => other is Vector3 vector && Equals(vector);

                public override int GetHashCode() => HashCode.Combine(x, y, z);

                public override string ToString() => ToString(null, null);

                public string ToString(string? format) => ToString(format, null);

                public string ToString(string? format, IFormatProvider? formatProvider) =>
                    $"({Number.Format(x, format, formatProvider)}, {Number.Format(y, format, formatProvider)}, {Number.Format(z, format, formatProvider)})";
            }

            /// <summary>A whole-number point in 2D, such as a square on a map.</summary>
            public struct Vector2Int : IEquatable<Vector2Int>
            {
                public int x;
                public int y;

                public Vector2Int(int x, int y)
                {
                    this.x = x;
                    this.y = y;
                }

                public static Vector2Int zero => new(0, 0);

                public static Vector2Int one => new(1, 1);

                public static Vector2Int up => new(0, 1);

                public static Vector2Int down => new(0, -1);

                public static Vector2Int left => new(-1, 0);

                public static Vector2Int right => new(1, 0);

                public float magnitude => MathF.Sqrt(x * x + y * y);

                public int sqrMagnitude => x * x + y * y;

                public static float Distance(Vector2Int a, Vector2Int b) => (a - b).magnitude;

                public static Vector2Int RoundToInt(Vector2 v) => new(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));

                public static Vector2Int FloorToInt(Vector2 v) => new(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y));

                public static Vector2Int CeilToInt(Vector2 v) => new(Mathf.CeilToInt(v.x), Mathf.CeilToInt(v.y));

                public static Vector2Int operator +(Vector2Int a, Vector2Int b) => new(a.x + b.x, a.y + b.y);

                public static Vector2Int operator -(Vector2Int a, Vector2Int b) => new(a.x - b.x, a.y - b.y);

                public static Vector2Int operator -(Vector2Int a) => new(-a.x, -a.y);

                public static Vector2Int operator *(Vector2Int a, int d) => new(a.x * d, a.y * d);

                public static Vector2Int operator *(int d, Vector2Int a) => new(a.x * d, a.y * d);

                public static bool operator ==(Vector2Int a, Vector2Int b) => a.x == b.x && a.y == b.y;

                public static bool operator !=(Vector2Int a, Vector2Int b) => !(a == b);

                public static implicit operator Vector2(Vector2Int v) => new(v.x, v.y);

                public bool Equals(Vector2Int other) => this == other;

                public override bool Equals(object? other) => other is Vector2Int vector && Equals(vector);

                public override int GetHashCode() => HashCode.Combine(x, y);

                public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"({x}, {y})");
            }

            /// <summary>A field the engine copies when the object is copied with Instantiate, even though it's private.</summary>
            [AttributeUsage(AttributeTargets.Field)]
            public sealed class SerializeField : Attribute
            {
            }

            /// <summary>Makes AddComponent add these components first, if the object doesn't have them yet.</summary>
            [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
            public sealed class RequireComponent : Attribute
            {
                public RequireComponent(Type requiredComponent) => Types = [requiredComponent];

                public RequireComponent(Type requiredComponent, Type requiredComponent2) => Types = [requiredComponent, requiredComponent2];

                public RequireComponent(Type requiredComponent, Type requiredComponent2, Type requiredComponent3) =>
                    Types = [requiredComponent, requiredComponent2, requiredComponent3];

                internal Type[] Types { get; }
            }

            /// <summary>Stops a game object having more than one of this component.</summary>
            [AttributeUsage(AttributeTargets.Class)]
            public sealed class DisallowMultipleComponent : Attribute
            {
            }

            // Unity's editor reads these to lay out its Inspector. Sharpen has no Inspector; they're here so Unity code compiles.

            [AttributeUsage(AttributeTargets.Field)]
            public sealed class HideInInspector : Attribute
            {
            }

            [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
            public sealed class HeaderAttribute : Attribute
            {
                public HeaderAttribute(string header) => this.header = header;

                public string header { get; }
            }

            [AttributeUsage(AttributeTargets.Field)]
            public sealed class TooltipAttribute : Attribute
            {
                public TooltipAttribute(string tooltip) => this.tooltip = tooltip;

                public string tooltip { get; }
            }

            [AttributeUsage(AttributeTargets.Field)]
            public sealed class RangeAttribute : Attribute
            {
                public RangeAttribute(float min, float max)
                {
                    this.min = min;
                    this.max = max;
                }

                public float min { get; }

                public float max { get; }
            }

            [AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
            public sealed class SpaceAttribute : Attribute
            {
                public SpaceAttribute()
                    : this(8f)
                {
                }

                public SpaceAttribute(float height) => this.height = height;

                public float height { get; }
            }

            [AttributeUsage(AttributeTargets.Field)]
            public sealed class TextAreaAttribute : Attribute
            {
            }

            [AttributeUsage(AttributeTargets.Class)]
            public sealed class CreateAssetMenuAttribute : Attribute
            {
                public string fileName { get; set; } = string.Empty;

                public string menuName { get; set; } = string.Empty;

                public int order { get; set; }
            }

            namespace SceneManagement
            {
                /// <summary>A scene: a set of game objects that are loaded together, like a town or a dungeon.</summary>
                public readonly struct Scene : IEquatable<Scene>
                {
                    internal static readonly Scene Untitled = new("Untitled");
                    internal static readonly Scene DontDestroyOnLoad = new("DontDestroyOnLoad");

                    internal Scene(string name) => this.name = name;

                    public string name { get; }

                    public bool isLoaded => SceneManager.IsLoaded(this);

                    public int rootCount => GetRootGameObjects().Length;

                    public bool IsValid() => name is not null;

                    public GameObject[] GetRootGameObjects()
                    {
                        var scene = this;
                        return World.Objects.Where(o => o.transform.parent is null && o.SceneValue == scene).ToArray();
                    }

                    public bool Equals(Scene other) => name == other.name;

                    public override bool Equals(object? other) => other is Scene scene && Equals(scene);

                    public override int GetHashCode() => name?.GetHashCode(StringComparison.Ordinal) ?? 0;

                    public static bool operator ==(Scene a, Scene b) => a.Equals(b);

                    public static bool operator !=(Scene a, Scene b) => !a.Equals(b);

                    public override string ToString() => name ?? string.Empty;
                }

                public enum LoadSceneMode
                {
                    Single,
                    Additive,
                }

                /// <summary>
                /// Loads scenes. In Unity scenes are made in the editor; here each one is a method that builds it, added
                /// with AddScene.
                /// </summary>
                public static class SceneManager
                {
                    private static readonly Dictionary<string, Action> s_builders = new(StringComparer.Ordinal);
                    private static readonly List<Scene> s_loaded = [Scene.Untitled];
                    private static (string Name, LoadSceneMode Mode)? s_pending;

                    public static event Action<Scene, LoadSceneMode>? sceneLoaded;

                    public static event Action<Scene>? sceneUnloaded;

                    public static int sceneCount => s_loaded.Count;

                    internal static bool HasPending => s_pending is not null;

                    /// <summary>Adds a scene that LoadScene can load: build makes its game objects.</summary>
                    public static void AddScene(string sceneName, Action build)
                    {
                        ArgumentNullException.ThrowIfNull(build);
                        s_builders[sceneName] = build;
                    }

                    /// <summary>Loads the scene at the end of this frame. Single unloads every other scene first; Additive adds to them.</summary>
                    public static void LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
                    {
                        if (!s_builders.ContainsKey(sceneName))
                        {
                            Debug.LogError($"Scene '{sceneName}' couldn't be loaded because it hasn't been added. Add it with SceneManager.AddScene first.");
                            return;
                        }

                        if (World.IsRunning)
                        {
                            s_pending = (sceneName, mode);
                        }
                        else
                        {
                            Load(sceneName, mode);
                        }
                    }

                    public static Scene GetActiveScene() => World.ActiveScene;

                    public static Scene GetSceneByName(string name) => s_loaded.FirstOrDefault(scene => scene.name == name);

                    internal static bool IsLoaded(Scene scene) => s_loaded.Contains(scene);

                    internal static void LoadPending()
                    {
                        if (s_pending is { } pending)
                        {
                            s_pending = null;
                            Load(pending.Name, pending.Mode);
                        }
                    }

                    private static void Load(string sceneName, LoadSceneMode mode)
                    {
                        if (mode == LoadSceneMode.Single)
                        {
                            foreach (var scene in s_loaded.ToArray())
                            {
                                foreach (var root in scene.GetRootGameObjects())
                                {
                                    World.DestroyNow(root);
                                }

                                s_loaded.Remove(scene);
                                sceneUnloaded?.Invoke(scene);
                            }
                        }

                        var loaded = new Scene(sceneName);
                        s_loaded.Remove(loaded);
                        s_loaded.Add(loaded);
                        var active = World.ActiveScene;
                        World.ActiveScene = loaded;
                        try
                        {
                            s_builders[sceneName]();
                        }
                        finally
                        {
                            if (mode == LoadSceneMode.Additive)
                            {
                                World.ActiveScene = active;
                            }
                        }

                        sceneLoaded?.Invoke(loaded, mode);
                    }
                }
            }

            namespace InputSystem
            {
                /// <summary>
                /// The keyboard, as Unity's Input System package reads it (UnityEngine.InputSystem). A text console reports
                /// keys as they're pressed, not held or let go, so a key has wasPressedThisFrame but no isPressed or
                /// wasReleasedThisFrame. Keys arrive one a frame, as they do for Input.
                /// </summary>
                public sealed class Keyboard
                {
                    private readonly Dictionary<Key, KeyControl> _keys = new();

                    private Keyboard()
                    {
                    }

                    /// <summary>The keyboard. In Unity it's null when no keyboard is plugged in; Sharpen always has one.</summary>
                    public static Keyboard current { get; } = new();

                    /// <summary>Whether any key was pressed this frame.</summary>
                    public AnyKeyControl anyKey { get; } = new();

                    public KeyControl this[Key key]
                    {
                        get
                        {
                            if (key == Key.None)
                            {
                                throw new ArgumentOutOfRangeException(nameof(key), "Key.None isn't a key on the keyboard.");
                            }

                            if (!_keys.TryGetValue(key, out var control))
                            {
                                control = new KeyControl(key);
                                _keys[key] = control;
                            }

                            return control;
                        }
                    }

                    public KeyControl aKey => this[Key.A];

                    public KeyControl bKey => this[Key.B];

                    public KeyControl cKey => this[Key.C];

                    public KeyControl dKey => this[Key.D];

                    public KeyControl eKey => this[Key.E];

                    public KeyControl fKey => this[Key.F];

                    public KeyControl gKey => this[Key.G];

                    public KeyControl hKey => this[Key.H];

                    public KeyControl iKey => this[Key.I];

                    public KeyControl jKey => this[Key.J];

                    public KeyControl kKey => this[Key.K];

                    public KeyControl lKey => this[Key.L];

                    public KeyControl mKey => this[Key.M];

                    public KeyControl nKey => this[Key.N];

                    public KeyControl oKey => this[Key.O];

                    public KeyControl pKey => this[Key.P];

                    public KeyControl qKey => this[Key.Q];

                    public KeyControl rKey => this[Key.R];

                    public KeyControl sKey => this[Key.S];

                    public KeyControl tKey => this[Key.T];

                    public KeyControl uKey => this[Key.U];

                    public KeyControl vKey => this[Key.V];

                    public KeyControl wKey => this[Key.W];

                    public KeyControl xKey => this[Key.X];

                    public KeyControl yKey => this[Key.Y];

                    public KeyControl zKey => this[Key.Z];

                    public KeyControl digit0Key => this[Key.Digit0];

                    public KeyControl digit1Key => this[Key.Digit1];

                    public KeyControl digit2Key => this[Key.Digit2];

                    public KeyControl digit3Key => this[Key.Digit3];

                    public KeyControl digit4Key => this[Key.Digit4];

                    public KeyControl digit5Key => this[Key.Digit5];

                    public KeyControl digit6Key => this[Key.Digit6];

                    public KeyControl digit7Key => this[Key.Digit7];

                    public KeyControl digit8Key => this[Key.Digit8];

                    public KeyControl digit9Key => this[Key.Digit9];

                    public KeyControl numpad0Key => this[Key.Numpad0];

                    public KeyControl numpad1Key => this[Key.Numpad1];

                    public KeyControl numpad2Key => this[Key.Numpad2];

                    public KeyControl numpad3Key => this[Key.Numpad3];

                    public KeyControl numpad4Key => this[Key.Numpad4];

                    public KeyControl numpad5Key => this[Key.Numpad5];

                    public KeyControl numpad6Key => this[Key.Numpad6];

                    public KeyControl numpad7Key => this[Key.Numpad7];

                    public KeyControl numpad8Key => this[Key.Numpad8];

                    public KeyControl numpad9Key => this[Key.Numpad9];

                    public KeyControl f1Key => this[Key.F1];

                    public KeyControl f2Key => this[Key.F2];

                    public KeyControl f3Key => this[Key.F3];

                    public KeyControl f4Key => this[Key.F4];

                    public KeyControl f5Key => this[Key.F5];

                    public KeyControl f6Key => this[Key.F6];

                    public KeyControl f7Key => this[Key.F7];

                    public KeyControl f8Key => this[Key.F8];

                    public KeyControl f9Key => this[Key.F9];

                    public KeyControl f10Key => this[Key.F10];

                    public KeyControl f11Key => this[Key.F11];

                    public KeyControl f12Key => this[Key.F12];

                    public KeyControl spaceKey => this[Key.Space];

                    public KeyControl enterKey => this[Key.Enter];

                    public KeyControl tabKey => this[Key.Tab];

                    public KeyControl escapeKey => this[Key.Escape];

                    public KeyControl backspaceKey => this[Key.Backspace];

                    public KeyControl deleteKey => this[Key.Delete];

                    public KeyControl insertKey => this[Key.Insert];

                    public KeyControl homeKey => this[Key.Home];

                    public KeyControl endKey => this[Key.End];

                    public KeyControl pageUpKey => this[Key.PageUp];

                    public KeyControl pageDownKey => this[Key.PageDown];

                    public KeyControl upArrowKey => this[Key.UpArrow];

                    public KeyControl downArrowKey => this[Key.DownArrow];

                    public KeyControl leftArrowKey => this[Key.LeftArrow];

                    public KeyControl rightArrowKey => this[Key.RightArrow];

                    public KeyControl minusKey => this[Key.Minus];

                    public KeyControl equalsKey => this[Key.Equals];

                    public KeyControl commaKey => this[Key.Comma];

                    public KeyControl periodKey => this[Key.Period];

                    public KeyControl slashKey => this[Key.Slash];
                }

                /// <summary>A button-like control, such as a key: whether it was pressed this frame.</summary>
                public abstract class ButtonControl
                {
                    private protected ButtonControl()
                    {
                    }

                    public abstract bool wasPressedThisFrame { get; }
                }

                /// <summary>One key on the keyboard.</summary>
                public sealed class KeyControl : ButtonControl
                {
                    private readonly KeyCode _code;

                    internal KeyControl(Key key)
                    {
                        keyCode = key;
                        _code = KeyMap.From(key);
                    }

                    public Key keyCode { get; }

                    public override bool wasPressedThisFrame => Input.GetKeyDown(_code);
                }

                /// <summary>Every key at once: pressed this frame if any key was.</summary>
                public sealed class AnyKeyControl : ButtonControl
                {
                    internal AnyKeyControl()
                    {
                    }

                    public override bool wasPressedThisFrame => Input.anyKeyDown;
                }

                /// <summary>The keys on a keyboard, by where they are rather than what they type.</summary>
                public enum Key
                {
                    None,
                    Space,
                    Enter,
                    Tab,
                    Comma,
                    Period,
                    Slash,
                    Minus,
                    Equals,
                    A,
                    B,
                    C,
                    D,
                    E,
                    F,
                    G,
                    H,
                    I,
                    J,
                    K,
                    L,
                    M,
                    N,
                    O,
                    P,
                    Q,
                    R,
                    S,
                    T,
                    U,
                    V,
                    W,
                    X,
                    Y,
                    Z,
                    Digit1,
                    Digit2,
                    Digit3,
                    Digit4,
                    Digit5,
                    Digit6,
                    Digit7,
                    Digit8,
                    Digit9,
                    Digit0,
                    Escape,
                    LeftArrow,
                    RightArrow,
                    UpArrow,
                    DownArrow,
                    Backspace,
                    PageDown,
                    PageUp,
                    Home,
                    End,
                    Insert,
                    Delete,
                    Numpad0,
                    Numpad1,
                    Numpad2,
                    Numpad3,
                    Numpad4,
                    Numpad5,
                    Numpad6,
                    Numpad7,
                    Numpad8,
                    Numpad9,
                    F1,
                    F2,
                    F3,
                    F4,
                    F5,
                    F6,
                    F7,
                    F8,
                    F9,
                    F10,
                    F11,
                    F12,
                }
            }

            namespace TestTools
            {
                /// <summary>
                /// Marks a Play mode test: a method that returns IEnumerator and yields as a coroutine does, so frames go by
                /// while it runs (UnityEngine.TestTools in Unity).
                /// </summary>
                [AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
                public sealed class UnityTestAttribute : Attribute
                {
                }
            }

            namespace Internals
            {
                /// <summary>
                /// Plays a [UnityTest]: the test runs as a coroutine from the first frame, and the game ends when it does,
                /// clearing the scene for the next test. Sharpen's test runner calls Run, which throws what the test threw,
                /// so a failed assertion fails the test rather than being logged.
                /// </summary>
                internal static class UnityTests
                {
                    public static void Run(IEnumerator test)
                    {
                        var routine = new GuardedRoutine(test);
                        new GameObject("Tests runner").AddComponent<TestsRunner>().Test = routine;
                        Application.Run();
                        routine.Failure?.Throw();
                    }

                    private sealed class TestsRunner : MonoBehaviour
                    {
                        internal GuardedRoutine? Test { get; set; }

                        private void Start()
                        {
                            if (Test is not null)
                            {
                                StartCoroutine(Test);
                            }
                        }
                    }

                    /// <summary>The test's steps: the game stops when they end or throw, and what was thrown is kept.</summary>
                    private sealed class GuardedRoutine : IEnumerator
                    {
                        private readonly IEnumerator _test;

                        public GuardedRoutine(IEnumerator test) => _test = test;

                        public ExceptionDispatchInfo? Failure { get; private set; }

                        public object? Current => _test.Current;

                        public bool MoveNext()
                        {
                            try
                            {
                                if (_test.MoveNext())
                                {
                                    return true;
                                }
                            }
                            catch (Exception exception) when (exception is not OperationCanceledException)
                            {
                                Failure = ExceptionDispatchInfo.Capture(exception);
                            }

                            Application.Quit();
                            return false;
                        }

                        public void Reset() => throw new NotSupportedException();
                    }
                }
            }

            namespace Internals
            {
                internal enum Moment
                {
                    Update,
                    FixedUpdate,
                    EndOfFrame,
                    Never,
                }

                /// <summary>Game time, which moves on by the same amount every frame so runs repeat exactly.</summary>
                internal static class Clock
                {
                    /// <summary>
                    /// Allows for rounding in times added up frame by frame, and in float seconds like 0.2f, so a 1 second
                    /// wait at 30 frames a second ends on frame 31, not 32. It's far shorter than any frame.
                    /// </summary>
                    public const double Tolerance = 1e-6;

                    public static readonly global::System.Diagnostics.Stopwatch Real = global::System.Diagnostics.Stopwatch.StartNew();

                    public static double Time { get; private set; }

                    public static double UnscaledTime { get; private set; }

                    public static double FixedTime { get; set; }

                    public static int FixedSteps { get; set; }

                    public static int Frame { get; private set; }

                    public static bool InFixedStep { get; set; }

                    public static double FrameLength => 1.0 / (Application.targetFrameRate > 0 ? Application.targetFrameRate : 30);

                    public static void Reset()
                    {
                        Time = 0;
                        UnscaledTime = 0;
                        FixedTime = 0;
                        FixedSteps = 0;
                        Frame = 0;
                    }

                    public static void NextFrame()
                    {
                        if (Frame > 0)
                        {
                            Time += FrameLength * Engine.Time.timeScale;
                            UnscaledTime += FrameLength;
                        }

                        Frame++;
                    }
                }

                /// <summary>Every game object in the loaded scenes, the frame loop and what happens to objects as they come and go.</summary>
                internal static class World
                {
                    private static readonly List<(Object Target, double At)> s_timed = new();
                    private static readonly List<Object> s_doomed = new();

                    public static List<GameObject> Objects { get; } = new();

                    public static Scene ActiveScene { get; set; } = Scene.Untitled;

                    public static bool IsRunning { get; private set; }

                    public static bool QuitRequested { get; set; }

                    public static void Add(GameObject gameObject)
                    {
                        gameObject.IsInScene = true;
                        gameObject.SceneValue = ActiveScene;
                        Objects.Add(gameObject);
                    }

                    public static void Run()
                    {
                        if (IsRunning)
                        {
                            throw new InvalidOperationException("The game is already running.");
                        }

                        IsRunning = true;
                        QuitRequested = false;
                        Clock.Reset();
                        try
                        {
                            while (true)
                            {
                                var frameStarted = Clock.Real.Elapsed;
                                global::__SharpenGuard.Tick();
                                Clock.NextFrame();
                                StartNewScripts();
                                FixedSteps();
                                Canvases.TakeInput();
                                Each(messages => messages.Update);
                                Invoker.RunDue();
                                Scheduler.Resume(Moment.Update);
                                Each(messages => messages.LateUpdate);
                                Scheduler.Resume(Moment.EndOfFrame);
                                DestroyDue();
                                SceneManager.LoadPending();
                                Canvases.Draw();
                                Inspector.Publish();
                                if (QuitRequested || !AnythingLeft())
                                {
                                    break;
                                }

                                Pace(frameStarted);
                            }

                            EndGame();
                        }
                        finally
                        {
                            IsRunning = false;
                        }
                    }

                    /// <summary>Calls a script's method, as Unity does: an exception is logged and the game goes on.</summary>
                    public static void Call(Object target, MethodInfo? method, object?[]? arguments = null)
                    {
                        if (method is null)
                        {
                            return;
                        }

                        try
                        {
                            if (method.Invoke(target, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null) is IEnumerator routine
                                && target is MonoBehaviour behaviour)
                            {
                                behaviour.StartCoroutine(routine);
                            }
                        }
                        catch (Exception exception)
                        {
                            Report(exception);
                        }
                    }

                    /// <summary>Logs a script's exception. Stopping the program isn't an error, so that carries on out.</summary>
                    public static void Report(Exception exception)
                    {
                        var cause = exception is TargetInvocationException { InnerException: { } inner } ? inner : exception;
                        if (cause is OperationCanceledException)
                        {
                            ExceptionDispatchInfo.Capture(cause).Throw();
                        }

                        Debug.LogException(cause);
                    }

                    public static void Wake(ScriptableObject asset)
                    {
                        var messages = Messages.For(asset.GetType());
                        Call(asset, messages.Awake);
                        Call(asset, messages.OnEnable);
                    }

                    /// <summary>Brings every script under this object up to date after it was added, moved, switched on or off.</summary>
                    public static void Sync(GameObject root)
                    {
                        foreach (var behaviour in root.SelfAndDescendants().ToArray().SelectMany(o => o.Components.OfType<MonoBehaviour>().ToArray()))
                        {
                            SyncBehaviour(behaviour);
                        }
                    }

                    /// <summary>Awake once the object is first active; OnEnable and OnDisable as it starts and stops running.</summary>
                    public static void SyncBehaviour(MonoBehaviour behaviour)
                    {
                        if (behaviour.IsDestroyed)
                        {
                            return;
                        }

                        var gameObject = behaviour.gameObject;
                        var messages = Messages.For(behaviour.GetType());
                        if (!behaviour.Awoken && IsActive(gameObject))
                        {
                            behaviour.Awoken = true;
                            Call(behaviour, messages.Awake);
                            if (behaviour.IsDestroyed)
                            {
                                return;
                            }
                        }

                        var live = IsActive(gameObject) && behaviour.enabled;
                        if (live && !behaviour.Live)
                        {
                            behaviour.Live = true;
                            Call(behaviour, messages.OnEnable);
                        }
                        else if (!live && behaviour.Live)
                        {
                            behaviour.Live = false;
                            Call(behaviour, messages.OnDisable);
                        }

                        if (!IsActive(gameObject))
                        {
                            Scheduler.StopAll(behaviour);
                        }
                    }

                    /// <summary>A child takes its parent's scene; a child of a prefab is part of the prefab.</summary>
                    public static void Reparented(GameObject gameObject)
                    {
                        if (gameObject.transform.parent?.gameObject is { } parent)
                        {
                            foreach (var member in gameObject.SelfAndDescendants().ToArray())
                            {
                                member.SceneValue = parent.SceneValue;
                                if (parent.IsInScene && !member.IsInScene)
                                {
                                    member.IsInScene = true;
                                    Objects.Add(member);
                                }
                                else if (!parent.IsInScene && member.IsInScene)
                                {
                                    member.IsInScene = false;
                                    Objects.Remove(member);
                                }
                            }
                        }

                        Sync(gameObject);
                    }

                    public static void AddTree(GameObject root)
                    {
                        foreach (var member in root.SelfAndDescendants().ToArray())
                        {
                            Add(member);
                        }

                        Sync(root);
                    }

                    public static void Destroy(Object? target, float delay)
                    {
                        if (target is null || target.IsDestroyed)
                        {
                            return;
                        }

                        if (target is Transform transform)
                        {
                            Debug.LogError($"Can't destroy the Transform of '{transform.name}'. To destroy the game object, call Destroy on the game object instead.");
                        }
                        else if (delay > 0f)
                        {
                            s_timed.Add((target, Clock.Time + delay));
                        }
                        else if (!IsRunning)
                        {
                            DestroyNow(target);
                        }
                        else if (!s_doomed.Contains(target))
                        {
                            s_doomed.Add(target);
                        }
                    }

                    public static void DestroyNow(Object target)
                    {
                        if (target.IsDestroyed)
                        {
                            return;
                        }

                        switch (target)
                        {
                            case GameObject gameObject:
                                foreach (var child in gameObject.transform.Children.ToArray())
                                {
                                    DestroyNow(child.gameObject);
                                }

                                foreach (var component in gameObject.Components.ToArray())
                                {
                                    TearDown(component);
                                }

                                gameObject.transform.Detach();
                                Objects.Remove(gameObject);
                                gameObject.IsInScene = false;
                                gameObject.IsDestroyed = true;
                                break;
                            case Transform:
                                Destroy(target, 0f);
                                break;
                            case Component component:
                                TearDown(component);
                                component.gameObject.Components.Remove(component);
                                break;
                            case ScriptableObject asset:
                                var messages = Messages.For(asset.GetType());
                                Call(asset, messages.OnDisable);
                                Call(asset, messages.OnDestroy);
                                asset.IsDestroyed = true;
                                break;
                        }
                    }

                    public static void KeepBetweenScenes(Object target)
                    {
                        var gameObject = target switch
                        {
                            GameObject found => found,
                            Component component => component.gameObject,
                            _ => null,
                        };

                        if (gameObject is null || !gameObject.IsInScene)
                        {
                            return;
                        }

                        if (gameObject.transform.parent is not null)
                        {
                            Debug.LogWarning("DontDestroyOnLoad only works for root game objects, and components on them.");
                            return;
                        }

                        foreach (var member in gameObject.SelfAndDescendants())
                        {
                            member.SceneValue = Scene.DontDestroyOnLoad;
                        }
                    }

                    public static GameObject? Find(string name)
                    {
                        var path = name.TrimStart('/');
                        var slash = path.IndexOf('/', StringComparison.Ordinal);
                        if (slash < 0)
                        {
                            return Objects.FirstOrDefault(o => o.activeInHierarchy && o.name == path);
                        }

                        var rootName = path[..slash];
                        return Objects
                            .Where(o => o.transform.parent is null && o.activeInHierarchy && o.name == rootName)
                            .Select(o => o.transform.Find(path[(slash + 1)..])?.gameObject)
                            .FirstOrDefault(found => found is not null && found.activeInHierarchy);
                    }

                    public static IEnumerable<T> FindAll<T>(bool includeInactive) where T : Object
                    {
                        var objects = Objects.Where(o => includeInactive || o.activeInHierarchy);
                        return typeof(T) == typeof(GameObject)
                            ? objects.OfType<T>()
                            : objects.SelectMany(o => o.Components).Where(c => !c.IsDestroyed).OfType<T>();
                    }

                    private static bool IsActive(GameObject gameObject) => gameObject.IsInScene && !gameObject.IsDestroyed && gameObject.activeInHierarchy;

                    private static MonoBehaviour[] LiveScripts() =>
                        Objects.SelectMany(o => o.Components).OfType<MonoBehaviour>().Where(b => b.Live).ToArray();

                    // Start runs before a script's first Update, including scripts that another Start just added.
                    private static void StartNewScripts()
                    {
                        while (LiveScripts().Where(b => !b.Started).ToArray() is { Length: > 0 } waiting)
                        {
                            foreach (var behaviour in waiting.Where(b => b.Live && !b.Started))
                            {
                                behaviour.Started = true;
                                Call(behaviour, Messages.For(behaviour.GetType()).Start);
                            }
                        }
                    }

                    // FixedUpdate runs every Time.fixedDeltaTime of game time, so it may run more or less than once a frame.
                    private static void FixedSteps()
                    {
                        while (Clock.FixedTime <= Clock.Time + Clock.Tolerance)
                        {
                            Clock.InFixedStep = true;
                            try
                            {
                                Each(messages => messages.FixedUpdate);
                            }
                            finally
                            {
                                Clock.InFixedStep = false;
                            }

                            Clock.FixedSteps++;
                            Scheduler.Resume(Moment.FixedUpdate);
                            Clock.FixedTime += Engine.Time.fixedDeltaTime;
                        }
                    }

                    private static void Each(Func<Messages, MethodInfo?> message)
                    {
                        foreach (var behaviour in LiveScripts())
                        {
                            if (behaviour.Live && behaviour.Started)
                            {
                                Call(behaviour, message(Messages.For(behaviour.GetType())));
                            }
                        }
                    }

                    private static void DestroyDue()
                    {
                        foreach (var due in s_timed.Where(entry => Clock.Time + Clock.Tolerance >= entry.At).ToArray())
                        {
                            s_timed.Remove(due);
                            s_doomed.Add(due.Target);
                        }

                        while (s_doomed.Count > 0)
                        {
                            var batch = s_doomed.ToArray();
                            s_doomed.Clear();
                            foreach (var target in batch)
                            {
                                DestroyNow(target);
                            }
                        }
                    }

                    // A button or input field on the screen counts: the player could still use it.
                    private static bool AnythingLeft() =>
                        Scheduler.HasWork || Invoker.HasWork || s_timed.Count > 0 || SceneManager.HasPending || Canvases.CanBePressed
                        || LiveScripts().Any(b => !b.Started || Messages.For(b.GetType()).RunsEveryFrame);

                    private static void Pace(TimeSpan frameStarted)
                    {
                        if (!global::__SharpenEngine.Paced)
                        {
                            return;
                        }

                        var remaining = TimeSpan.FromSeconds(Clock.FrameLength) - (Clock.Real.Elapsed - frameStarted);
                        if (remaining > TimeSpan.Zero)
                        {
                            global::System.Threading.Thread.Sleep(remaining);
                        }
                    }

                    private static void EndGame()
                    {
                        foreach (var behaviour in LiveScripts())
                        {
                            Call(behaviour, Messages.For(behaviour.GetType()).OnApplicationQuit);
                        }

                        Application.RaiseQuitting();
                        foreach (var root in Objects.Where(o => o.transform.parent is null).ToArray())
                        {
                            DestroyNow(root);
                        }

                        s_timed.Clear();
                        s_doomed.Clear();
                        Scheduler.Clear();
                        Invoker.Clear();
                    }

                    private static void TearDown(Component component)
                    {
                        if (component is MonoBehaviour behaviour)
                        {
                            var messages = Messages.For(behaviour.GetType());
                            if (behaviour.Live)
                            {
                                behaviour.Live = false;
                                Call(behaviour, messages.OnDisable);
                            }

                            if (behaviour.Awoken)
                            {
                                Call(behaviour, messages.OnDestroy);
                            }

                            Scheduler.StopAll(behaviour);
                            Invoker.Cancel(behaviour, methodName: null);
                        }

                        component.IsDestroyed = true;
                    }
                }

                /// <summary>The methods the engine calls on a type of script, found once by name.</summary>
                internal sealed class Messages
                {
                    private static readonly Dictionary<Type, Messages> s_known = new();

                    private Messages(Type type)
                    {
                        Awake = Find(type, "Awake");
                        OnEnable = Find(type, "OnEnable");
                        Start = Find(type, "Start");
                        FixedUpdate = Find(type, "FixedUpdate");
                        Update = Find(type, "Update");
                        LateUpdate = Find(type, "LateUpdate");
                        OnDisable = Find(type, "OnDisable");
                        OnDestroy = Find(type, "OnDestroy");
                        OnApplicationQuit = Find(type, "OnApplicationQuit");
                    }

                    public MethodInfo? Awake { get; }

                    public MethodInfo? OnEnable { get; }

                    public MethodInfo? Start { get; }

                    public MethodInfo? FixedUpdate { get; }

                    public MethodInfo? Update { get; }

                    public MethodInfo? LateUpdate { get; }

                    public MethodInfo? OnDisable { get; }

                    public MethodInfo? OnDestroy { get; }

                    public MethodInfo? OnApplicationQuit { get; }

                    public bool RunsEveryFrame => FixedUpdate is not null || Update is not null || LateUpdate is not null;

                    public static Messages For(Type type)
                    {
                        if (!s_known.TryGetValue(type, out var messages))
                        {
                            s_known[type] = messages = new Messages(type);
                        }

                        return messages;
                    }

                    /// <summary>The script's method with this name and these parameters, whether public or private.</summary>
                    public static MethodInfo? Find(Type type, string name, params Type[] parameters)
                    {
                        for (var current = type; current is not null && !IsEngineType(current); current = current.BaseType)
                        {
                            const BindingFlags Declared = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                            if (current.GetMethod(name, Declared, binder: null, parameters, modifiers: null) is { } method)
                            {
                                return method;
                            }
                        }

                        return null;
                    }

                    public static bool IsEngineType(Type type) =>
                        type == typeof(object) || type == typeof(Object) || type == typeof(Component) || type == typeof(Behaviour)
                        || type == typeof(MonoBehaviour) || type == typeof(ScriptableObject);
                }

                /// <summary>Runs coroutines: each runs until it yields, then waits for what it yielded.</summary>
                internal static class Scheduler
                {
                    private static readonly List<Coroutine> s_running = new();

                    public static bool HasWork => s_running.Any(c => !c.Done);

                    public static Coroutine Start(MonoBehaviour owner, IEnumerator routine)
                    {
                        ArgumentNullException.ThrowIfNull(routine);
                        var coroutine = new Coroutine(owner, routine);
                        if (owner.IsDestroyed || !owner.gameObject.IsInScene || !owner.gameObject.activeInHierarchy)
                        {
                            Debug.LogError($"Coroutine couldn't be started because the game object '{owner.name}' is inactive!");
                            coroutine.Done = true;
                            return coroutine;
                        }

                        s_running.Add(coroutine);
                        Step(coroutine);
                        return coroutine;
                    }

                    public static void Resume(Moment moment)
                    {
                        foreach (var coroutine in s_running.ToArray())
                        {
                            if (!coroutine.Done && coroutine.WaitsFor == moment && IsDue(coroutine))
                            {
                                Step(coroutine);
                            }
                        }

                        s_running.RemoveAll(c => c.Done);
                    }

                    public static void Stop(MonoBehaviour owner, Coroutine? coroutine)
                    {
                        if (coroutine is not null && ReferenceEquals(coroutine.Owner, owner))
                        {
                            coroutine.Done = true;
                        }
                    }

                    public static void Stop(MonoBehaviour owner, IEnumerator routine)
                    {
                        foreach (var coroutine in s_running.Where(c => ReferenceEquals(c.Owner, owner) && ReferenceEquals(c.Routine, routine)))
                        {
                            coroutine.Done = true;
                        }
                    }

                    public static void StopAll(MonoBehaviour owner)
                    {
                        foreach (var coroutine in s_running.Where(c => ReferenceEquals(c.Owner, owner)))
                        {
                            coroutine.Done = true;
                        }
                    }

                    public static void Clear()
                    {
                        foreach (var coroutine in s_running)
                        {
                            coroutine.Done = true;
                        }

                        s_running.Clear();
                    }

                    private static bool IsDue(Coroutine coroutine) => coroutine.WaitsFor == Moment.FixedUpdate
                        ? Clock.FixedSteps >= coroutine.NotBefore
                        : Clock.Frame >= coroutine.NotBefore && Clock.Time + Clock.Tolerance >= coroutine.ResumeAt;

                    private static void Step(Coroutine coroutine)
                    {
                        while (!coroutine.Done)
                        {
                            var routine = coroutine.Stack.Peek();
                            bool moved;
                            try
                            {
                                moved = routine.MoveNext();
                            }
                            catch (Exception exception)
                            {
                                coroutine.Done = true;
                                World.Report(exception);
                                return;
                            }

                            if (coroutine.Done)
                            {
                                return;
                            }

                            if (!moved)
                            {
                                coroutine.Stack.Pop();
                                if (coroutine.Stack.Count == 0)
                                {
                                    Finish(coroutine);
                                    return;
                                }
                            }
                            else if (Waits(coroutine, routine.Current))
                            {
                                return;
                            }
                        }
                    }

                    /// <summary>Sets up what the coroutine waits for. False when it carries straight on.</summary>
                    private static bool Waits(Coroutine coroutine, object? instruction)
                    {
                        coroutine.WaitsFor = Moment.Update;
                        coroutine.NotBefore = Clock.Frame + 1;
                        coroutine.ResumeAt = double.NegativeInfinity;
                        switch (instruction)
                        {
                            case Coroutine other when other.Done:
                                return false;
                            case Coroutine other:
                                coroutine.WaitsFor = Moment.Never;
                                other.Waiters.Add(coroutine);
                                return true;
                            case IEnumerator nested:
                                coroutine.Stack.Push(nested);
                                return false;
                            case WaitForSeconds wait:
                                coroutine.ResumeAt = Clock.Time + wait.Seconds;
                                return true;
                            case WaitForFixedUpdate:
                                coroutine.WaitsFor = Moment.FixedUpdate;
                                coroutine.NotBefore = Clock.FixedSteps + 1;
                                return true;
                            case WaitForEndOfFrame:
                                coroutine.WaitsFor = Moment.EndOfFrame;
                                coroutine.NotBefore = Clock.Frame;
                                return true;
                            default:
                                return true;
                        }
                    }

                    // A coroutine waiting on this one carries on at once, as it does in Unity.
                    private static void Finish(Coroutine coroutine)
                    {
                        coroutine.Done = true;
                        foreach (var waiter in coroutine.Waiters.Where(w => !w.Done).ToArray())
                        {
                            waiter.WaitsFor = Moment.Update;
                            Step(waiter);
                        }

                        coroutine.Waiters.Clear();
                    }
                }

                /// <summary>Invoke and InvokeRepeating: methods called by name after a delay.</summary>
                internal static class Invoker
                {
                    private static readonly List<Call> s_calls = new();

                    public static bool HasWork => s_calls.Any(c => !c.Cancelled);

                    public static void Add(MonoBehaviour owner, string methodName, float time, float? repeatRate)
                    {
                        if (Messages.Find(owner.GetType(), methodName) is not { } method)
                        {
                            Debug.LogError($"Trying to Invoke method: {owner.GetType().Name}.{methodName} couldn't be called.");
                            return;
                        }

                        s_calls.Add(new Call(owner, methodName, method, repeatRate is > 0f ? repeatRate : null)
                        {
                            At = Clock.Time + time,
                            NotBefore = Clock.Frame + 1,
                        });
                    }

                    public static void RunDue()
                    {
                        foreach (var call in s_calls.ToArray())
                        {
                            if (call.Cancelled || Clock.Frame < call.NotBefore || Clock.Time + Clock.Tolerance < call.At)
                            {
                                continue;
                            }

                            if (call.Repeat is { } repeat)
                            {
                                call.At += repeat;
                            }
                            else
                            {
                                call.Cancelled = true;
                            }

                            World.Call(call.Owner, call.Method);
                        }

                        s_calls.RemoveAll(c => c.Cancelled);
                    }

                    public static void Cancel(MonoBehaviour owner, string? methodName)
                    {
                        foreach (var call in s_calls.Where(c => c.IsFor(owner, methodName)))
                        {
                            call.Cancelled = true;
                        }
                    }

                    public static bool IsInvoking(MonoBehaviour owner, string? methodName) =>
                        s_calls.Any(c => !c.Cancelled && c.IsFor(owner, methodName));

                    public static void Clear() => s_calls.Clear();

                    private sealed class Call(MonoBehaviour owner, string name, MethodInfo method, float? repeat)
                    {
                        public MonoBehaviour Owner { get; } = owner;

                        public MethodInfo Method { get; } = method;

                        public float? Repeat { get; } = repeat;

                        public double At { get; set; }

                        public int NotBefore { get; init; }

                        public bool Cancelled { get; set; }

                        public bool IsFor(MonoBehaviour behaviour, string? methodName) =>
                            ReferenceEquals(Owner, behaviour) && (methodName is null || methodName == name);
                    }
                }

                /// <summary>SendMessage and BroadcastMessage: a method called by name on every script that has it.</summary>
                internal static class Messenger
                {
                    public static void Send(IEnumerable<GameObject> targets, string methodName, object? value)
                    {
                        var received = false;
                        foreach (var behaviour in targets.ToArray().SelectMany(o => o.Components.OfType<MonoBehaviour>().ToArray()))
                        {
                            var type = behaviour.GetType();
                            var withValue = value is null ? null : Messages.Find(type, methodName, value.GetType());
                            if (withValue is not null)
                            {
                                received = true;
                                World.Call(behaviour, withValue, [value]);
                            }
                            else if (Messages.Find(type, methodName) is { } withoutValue)
                            {
                                received = true;
                                World.Call(behaviour, withoutValue);
                            }
                        }

                        if (!received)
                        {
                            Debug.LogError($"SendMessage {methodName} has no receiver!");
                        }
                    }
                }

                /// <summary>Instantiate: copies of game objects and scriptable objects, with the fields Unity would copy.</summary>
                internal static class Cloner
                {
                    private const int MaxDepth = 10;

                    public static T Clone<T>(T original, Transform? parent, Vector3? position) where T : Object
                    {
                        if (original is null || original.IsDestroyed)
                        {
                            throw new ArgumentException("The object you want to copy is null, or has been destroyed.", nameof(original));
                        }

                        switch (original)
                        {
                            case GameObject gameObject:
                                return (T)(Object)CloneGameObject(gameObject, parent, position);
                            case Component component:
                                var index = component.gameObject.Components.IndexOf(component);
                                return (T)(Object)CloneGameObject(component.gameObject, parent, position).Components[index];
                            case ScriptableObject asset:
                                var copy = (ScriptableObject)Create.Instance(asset.GetType());
                                CopyFields(asset, copy, new Dictionary<Object, Object>(ReferenceEqualityComparer.Instance) { [asset] = copy }, depth: 0);
                                copy.name = asset.name + "(Clone)";
                                World.Wake(copy);
                                return (T)(Object)copy;
                            default:
                                throw new ArgumentException($"A {original.GetType().Name} can't be copied.", nameof(original));
                        }
                    }

                    // The copy is made outside the game, its fields filled in, and only then put in place, so its Awake sees it whole.
                    private static GameObject CloneGameObject(GameObject original, Transform? parent, Vector3? position)
                    {
                        var map = new Dictionary<Object, Object>(ReferenceEqualityComparer.Instance);
                        var copy = CopyTree(original, map);
                        copy.name = original.name + "(Clone)";
                        foreach (var (source, target) in map)
                        {
                            if (source is Component component and not Transform)
                            {
                                CopyFields(component, target, map, depth: 0);
                            }
                        }

                        if (position is { } at)
                        {
                            copy.transform.localPosition = parent is null ? at : at - parent.position;
                        }

                        if (parent is null)
                        {
                            World.AddTree(copy);
                        }
                        else
                        {
                            copy.transform.SetParent(parent, worldPositionStays: false);
                        }

                        return copy;
                    }

                    private static GameObject CopyTree(GameObject original, Dictionary<Object, Object> map)
                    {
                        var copy = new GameObject(original.name, inScene: false) { tag = original.tag };
                        copy.SetActive(original.activeSelf);
                        copy.transform.localPosition = original.transform.localPosition;
                        map[original] = copy;
                        map[original.transform] = copy.transform;
                        foreach (var component in original.Components.Where(c => c is not Transform && !c.IsDestroyed))
                        {
                            var clone = (Component)Create.Instance(component.GetType());
                            clone.Attach(copy);
                            copy.Components.Add(clone);
                            if (component is Behaviour behaviour)
                            {
                                ((Behaviour)clone).enabled = behaviour.enabled;
                            }

                            map[component] = clone;
                        }

                        foreach (var child in original.transform.Children)
                        {
                            CopyTree(child.gameObject, map).transform.SetParent(copy.transform, worldPositionStays: false);
                        }

                        return copy;
                    }

                    private static void CopyFields(object source, object target, Dictionary<Object, Object> map, int depth)
                    {
                        foreach (var field in Serialized.Fields(source.GetType()))
                        {
                            if (TryCopy(field.GetValue(source), map, depth, out var copy))
                            {
                                field.SetValue(target, copy);
                            }
                        }
                    }

                    // What Unity copies: numbers, text, structs and enums as they are; engine objects inside the copy as their
                    // copies; lists, arrays and your own [Serializable] classes as new copies. Anything else, such as a
                    // Dictionary, isn't copied, so the copy keeps the value its own field starts with.
                    private static bool TryCopy(object? value, Dictionary<Object, Object> map, int depth, out object? copy)
                    {
                        copy = value;
                        switch (value)
                        {
                            case null or string or ValueType:
                                return true;
                            case Object engineObject:
                                copy = map.TryGetValue(engineObject, out var mapped) ? mapped : engineObject;
                                return true;
                            case Array { Rank: 1 } array:
                                var arrayCopy = Array.CreateInstance(array.GetType().GetElementType()!, array.Length);
                                for (var i = 0; i < array.Length; i++)
                                {
                                    arrayCopy.SetValue(Element(array.GetValue(i), map, depth), i);
                                }

                                copy = arrayCopy;
                                return true;
                            case IList list when value.GetType().IsGenericType && value.GetType().GetGenericTypeDefinition() == typeof(List<>):
                                var listCopy = (IList)Create.Instance(value.GetType());
                                foreach (var item in list)
                                {
                                    listCopy.Add(Element(item, map, depth));
                                }

                                copy = listCopy;
                                return true;
                            case var _ when depth < MaxDepth && IsSerializableClass(value.GetType()):
                                var nested = Create.Instance(value.GetType());
                                CopyFields(value, nested, map, depth + 1);
                                copy = nested;
                                return true;
                            default:
                                return false;
                        }
                    }

                    private static object? Element(object? item, Dictionary<Object, Object> map, int depth) =>
                        TryCopy(item, map, depth + 1, out var copy) ? copy : item;

                    private static bool IsSerializableClass(Type type) =>
                        type.IsClass && type.Assembly == typeof(Object).Assembly && type.IsDefined(typeof(SerializableAttribute), inherit: false)
                        && type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes) is not null;
                }

                /// <summary>
                /// The fields Unity saves, copies and shows in its Inspector: public fields and [SerializeField] ones, but not
                /// readonly, [NonSerialized] or delegate ones. A base class's come before its subclass's.
                /// </summary>
                internal static class Serialized
                {
                    public static IEnumerable<FieldInfo> Fields(Type type)
                    {
                        const BindingFlags Declared = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                        var types = new Stack<Type>();
                        for (var current = type; current is not null && !Messages.IsEngineType(current); current = current.BaseType)
                        {
                            types.Push(current);
                        }

                        return types.SelectMany(t => t.GetFields(Declared)).Where(IsSerialized);
                    }

                    private static bool IsSerialized(FieldInfo field) =>
                        !field.IsInitOnly && !field.IsLiteral && !field.IsNotSerialized && !typeof(Delegate).IsAssignableFrom(field.FieldType)
                        && (field.IsPublic || field.IsDefined(typeof(SerializeField), inherit: false));
                }

                /// <summary>
                /// The live hierarchy Sharpen shows beside a running game, like Unity's Hierarchy and Inspector: when Sharpen
                /// asks, the end of a frame sends the scene as JSON, every game object in order with its components and the
                /// fields the Inspector would show. Nothing is written while no one is looking.
                /// </summary>
                internal static class Inspector
                {
                    private const int MaxValueLength = 80;
                    private const int MaxItems = 5;
                    private const int MaxDepth = 2;

                    public static void Publish()
                    {
                        if (global::__SharpenEngine.Snapshot is { } send && global::__SharpenEngine.WantsSnapshot?.Invoke() == true)
                        {
                            send(Write());
                        }
                    }

                    private static string Write()
                    {
                        using var stream = new MemoryStream();
                        using (var writer = new Utf8JsonWriter(stream))
                        {
                            writer.WriteStartObject();
                            writer.WriteString("scene", World.ActiveScene.name);
                            writer.WriteNumber("frame", Time.frameCount);
                            writer.WriteNumber("time", Math.Round(Time.time, 2));
                            writer.WriteStartArray("objects");
                            foreach (var root in World.Objects.Where(o => o.transform.parent is null))
                            {
                                WriteTree(writer, root, depth: 0);
                            }

                            writer.WriteEndArray();
                            writer.WriteEndObject();
                        }

                        return Encoding.UTF8.GetString(stream.ToArray());
                    }

                    // An object, then its children under it, each one deeper.
                    private static void WriteTree(Utf8JsonWriter writer, GameObject gameObject, int depth)
                    {
                        writer.WriteStartObject();
                        writer.WriteNumber("id", gameObject.GetInstanceID());
                        writer.WriteString("name", gameObject.name);
                        writer.WriteNumber("depth", depth);
                        writer.WriteBoolean("active", gameObject.activeInHierarchy);
                        writer.WriteStartArray("components");
                        foreach (var component in gameObject.Components.Where(c => !c.IsDestroyed))
                        {
                            writer.WriteStartObject();
                            writer.WriteString("type", component.GetType().Name);
                            writer.WriteBoolean("enabled", component is not Behaviour behaviour || behaviour.enabled);
                            writer.WriteStartArray("fields");
                            foreach (var (name, value) in FieldsOf(component))
                            {
                                writer.WriteStartObject();
                                writer.WriteString("name", name);
                                writer.WriteString("value", value);
                                writer.WriteEndObject();
                            }

                            writer.WriteEndArray();
                            writer.WriteEndObject();
                        }

                        writer.WriteEndArray();
                        writer.WriteEndObject();
                        foreach (var child in gameObject.transform.Children)
                        {
                            WriteTree(writer, child.gameObject, depth + 1);
                        }
                    }

                    private static IEnumerable<(string Name, string Value)> FieldsOf(Component component) =>
                        component is Transform transform
                            ? [("position", transform.position.ToString())]
                            : Serialized.Fields(component.GetType())
                                .Where(field => !field.IsDefined(typeof(HideInInspector), inherit: false))
                                .Select(field => (field.Name, Describe(field.GetValue(component), depth: 0)));

                    // A value as the Inspector shows it: an engine object by its name, a list by its first few items, the rest as text.
                    private static string Describe(object? value, int depth)
                    {
                        try
                        {
                            var text = value switch
                            {
                                null => "None",
                                Object engineObject => engineObject.IsDestroyed ? "Missing" : $"{engineObject.name} ({engineObject.GetType().Name})",
                                string words => words,
                                bool flag => flag ? "true" : "false",
                                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                                IEnumerable items => depth < MaxDepth ? Items(items, depth) : "[…]",
                                _ => value.ToString() ?? string.Empty,
                            };
                            return text.Length <= MaxValueLength ? text : text[..(MaxValueLength - 1)] + "…";
                        }
                        catch (Exception exception) when (exception is not OperationCanceledException)
                        {
                            return $"({exception.GetType().Name} when read)";
                        }
                    }

                    private static string Items(IEnumerable items, int depth)
                    {
                        var all = items.Cast<object?>().ToList();
                        var shown = string.Join(", ", all.Take(MaxItems).Select(item => Describe(item, depth + 1)));
                        return all.Count > MaxItems ? $"[{shown}, … {all.Count} in all]" : $"[{shown}]";
                    }
                }

                /// <summary>
                /// JsonUtility's format: the fields Serialized finds, of the types Unity can save. Numbers and text are written as
                /// they are (a float always with a decimal point, as Unity does), lists and arrays as JSON arrays, your own
                /// [Serializable] classes and structs as objects, and Unity objects as {"instanceID": n}, which can't be read
                /// back into a new object, so reading leaves those fields alone.
                /// </summary>
                internal static class UnityJson
                {
                    private const int MaxDepth = 10;

                    public static string Write(object obj, bool pretty)
                    {
                        using var stream = new MemoryStream();
                        using (var writer = new Utf8JsonWriter(stream, new JsonWriterOptions
                        {
                            Indented = pretty,
                            IndentSize = 4,
                            NewLine = "\n",
                            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                        }))
                        {
                            writer.WriteStartObject();
                            if (HasFields(obj.GetType()))
                            {
                                WriteFields(writer, obj, depth: 0);
                            }

                            writer.WriteEndObject();
                        }

                        return Encoding.UTF8.GetString(stream.ToArray());
                    }

                    public static void Read(string json, object target)
                    {
                        JsonDocument document;
                        try
                        {
                            document = JsonDocument.Parse(json);
                        }
                        catch (JsonException exception)
                        {
                            throw new ArgumentException($"JSON parse error: {exception.Message}", exception);
                        }

                        using (document)
                        {
                            if (document.RootElement.ValueKind != JsonValueKind.Object)
                            {
                                throw new ArgumentException("JSON must represent an object type.");
                            }

                            ReadFields(document.RootElement, target, depth: 0);
                        }
                    }

                    private static bool HasFields(Type type) =>
                        !(type.IsPrimitive || type.IsEnum || type == typeof(string) || type.IsArray || typeof(IEnumerable).IsAssignableFrom(type));

                    private static void WriteFields(Utf8JsonWriter writer, object obj, int depth)
                    {
                        foreach (var field in Serialized.Fields(obj.GetType()).Where(f => CanSave(f.FieldType, inList: false)))
                        {
                            writer.WritePropertyName(field.Name);
                            WriteValue(writer, field.FieldType, field.GetValue(obj), depth);
                        }
                    }

                    private static void WriteValue(Utf8JsonWriter writer, Type type, object? value, int depth)
                    {
                        switch (value)
                        {
                            case Enum:
                                writer.WriteNumberValue(Convert.ToInt64(value, CultureInfo.InvariantCulture));
                                break;
                            case float single:
                                WriteDecimal(writer, single.ToString("R", CultureInfo.InvariantCulture), float.IsFinite(single));
                                break;
                            case double number:
                                WriteDecimal(writer, number.ToString("R", CultureInfo.InvariantCulture), double.IsFinite(number));
                                break;
                            case bool flag:
                                writer.WriteBooleanValue(flag);
                                break;
                            case ulong large:
                                writer.WriteNumberValue(large);
                                break;
                            case sbyte or byte or short or ushort or int or uint or long:
                                writer.WriteNumberValue(Convert.ToInt64(value, CultureInfo.InvariantCulture));
                                break;
                            default:
                                WriteNonNumber(writer, type, value, depth);
                                break;
                        }
                    }

                    private static void WriteNonNumber(Utf8JsonWriter writer, Type type, object? value, int depth)
                    {
                        if (type == typeof(string))
                        {
                            writer.WriteStringValue((string?)value ?? string.Empty);
                        }
                        else if (typeof(Object).IsAssignableFrom(type))
                        {
                            writer.WriteStartObject();
                            writer.WriteNumber("instanceID", value is Object unityObject && unityObject != null ? unityObject.GetInstanceID() : 0);
                            writer.WriteEndObject();
                        }
                        else if (ElementType(type) is { } elementType)
                        {
                            writer.WriteStartArray();
                            foreach (var item in (IEnumerable?)value ?? Array.Empty<object>())
                            {
                                WriteValue(writer, elementType, item, depth + 1);
                            }

                            writer.WriteEndArray();
                        }
                        else
                        {
                            writer.WriteStartObject();
                            if (depth < MaxDepth)
                            {
                                WriteFields(writer, value ?? Create.Instance(type), depth + 1);
                            }

                            writer.WriteEndObject();
                        }
                    }

                    // Unity always writes a float with a decimal point: 2 as 2.0. A number that isn't finite can't be JSON, so
                    // it's written as text.
                    private static void WriteDecimal(Utf8JsonWriter writer, string text, bool finite)
                    {
                        if (!finite)
                        {
                            writer.WriteStringValue(text);
                        }
                        else
                        {
                            writer.WriteRawValue(text.Contains('.') || text.Contains('E') ? text : text + ".0");
                        }
                    }

                    private static void ReadFields(JsonElement json, object target, int depth)
                    {
                        foreach (var field in Serialized.Fields(target.GetType()).Where(f => CanSave(f.FieldType, inList: false)))
                        {
                            if (json.TryGetProperty(field.Name, out var element) && TryRead(element, field.FieldType, field.GetValue(target), depth, out var value))
                            {
                                field.SetValue(target, value);
                            }
                        }
                    }

                    private static bool TryRead(JsonElement element, Type type, object? current, int depth, out object? value)
                    {
                        value = null;
                        if (type.IsEnum)
                        {
                            if (element.ValueKind != JsonValueKind.Number || !element.TryGetInt64(out var number))
                            {
                                return false;
                            }

                            value = Enum.ToObject(type, number);
                            return true;
                        }

                        if (type == typeof(string) || type == typeof(bool) || type.IsPrimitive)
                        {
                            return TryReadSimple(element, type, out value);
                        }

                        if (typeof(Object).IsAssignableFrom(type) || depth >= MaxDepth)
                        {
                            return false;
                        }

                        if (ElementType(type) is { } elementType)
                        {
                            return TryReadList(element, type, elementType, depth, out value);
                        }

                        if (element.ValueKind != JsonValueKind.Object)
                        {
                            return false;
                        }

                        value = current ?? Create.Instance(type);
                        ReadFields(element, value, depth + 1);
                        return true;
                    }

                    private static bool TryReadSimple(JsonElement element, Type type, out object? value)
                    {
                        value = null;
                        switch (element.ValueKind)
                        {
                            case JsonValueKind.String when type == typeof(string):
                                value = element.GetString();
                                return true;
                            case JsonValueKind.True or JsonValueKind.False when type == typeof(bool):
                                value = element.GetBoolean();
                                return true;
                            case JsonValueKind.Number when type == typeof(float) && element.TryGetSingle(out var single):
                                value = single;
                                return true;
                            case JsonValueKind.Number when type == typeof(double) && element.TryGetDouble(out var number):
                                value = number;
                                return true;
                            case JsonValueKind.Number when type == typeof(ulong) && element.TryGetUInt64(out var large):
                                value = large;
                                return true;
                            case JsonValueKind.Number when type != typeof(string) && type != typeof(bool) && element.TryGetInt64(out var whole):
                                try
                                {
                                    value = Convert.ChangeType(whole, type, CultureInfo.InvariantCulture);
                                    return true;
                                }
                                catch (OverflowException)
                                {
                                    return false;
                                }

                            default:
                                return false;
                        }
                    }

                    private static bool TryReadList(JsonElement element, Type listType, Type elementType, int depth, out object? value)
                    {
                        value = null;
                        if (element.ValueKind != JsonValueKind.Array)
                        {
                            return false;
                        }

                        var items = new List<object?>();
                        foreach (var item in element.EnumerateArray())
                        {
                            items.Add(TryRead(item, elementType, null, depth + 1, out var read) ? read : Default(elementType));
                        }

                        if (listType.IsArray)
                        {
                            var array = Array.CreateInstance(elementType, items.Count);
                            for (var i = 0; i < items.Count; i++)
                            {
                                array.SetValue(items[i], i);
                            }

                            value = array;
                        }
                        else
                        {
                            var list = (IList)Create.Instance(listType);
                            items.ForEach(item => list.Add(item));
                            value = list;
                        }

                        return true;
                    }

                    private static object? Default(Type type) => type.IsValueType ? Activator.CreateInstance(type) : null;

                    /// <summary>
                    /// Whether Unity saves a field of this type: numbers, text, bools, enums, Unity objects, your own [Serializable]
                    /// classes and structs, Unity's own structs such as Vector2Int, and a one-dimensional array or List of any of
                    /// those, but not a list of lists, and nothing from .NET's own library, such as a Dictionary.
                    /// </summary>
                    private static bool CanSave(Type type, bool inList) =>
                        type.IsEnum || type == typeof(string) || type == typeof(bool) || IsNumber(type) || typeof(Object).IsAssignableFrom(type)
                        || (!inList && ElementType(type) is { } element && CanSave(element, inList: true))
                        || IsSavedStructure(type);

                    private static bool IsNumber(Type type) =>
                        type == typeof(float) || type == typeof(double) || type == typeof(int) || type == typeof(uint) || type == typeof(long)
                        || type == typeof(ulong) || type == typeof(short) || type == typeof(ushort) || type == typeof(byte) || type == typeof(sbyte);

                    private static bool IsSavedStructure(Type type) =>
                        type.Assembly == typeof(Object).Assembly && !type.IsAbstract && !type.IsGenericTypeDefinition && !type.IsArray && !typeof(Delegate).IsAssignableFrom(type)
                        && (type.IsDefined(typeof(SerializableAttribute), inherit: false) || (type.IsValueType && type.Namespace == typeof(Object).Namespace))
                        && (type.IsValueType || type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, Type.EmptyTypes) is not null);

                    /// <summary>The item type of a one-dimensional array or a List, or null for anything else.</summary>
                    private static Type? ElementType(Type type) =>
                        type.IsArray && type.GetArrayRank() == 1 ? type.GetElementType()
                        : type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>) ? type.GetGenericArguments()[0]
                        : null;
                }

                internal static class Create
                {
                    /// <summary>A new object made with its parameterless constructor, public or not. Its exceptions come out as they are.</summary>
                    public static object Instance(Type type)
                    {
                        try
                        {
                            return Activator.CreateInstance(type, nonPublic: true)!;
                        }
                        catch (TargetInvocationException exception) when (exception.InnerException is { } inner)
                        {
                            ExceptionDispatchInfo.Capture(inner).Throw();
                            throw;
                        }
                    }
                }

                internal static class Number
                {
                    /// <summary>Unity's way of writing a vector's numbers: two decimal places unless a format says otherwise.</summary>
                    public static string Format(float value, string? format, IFormatProvider? provider) =>
                        value.ToString(string.IsNullOrEmpty(format) ? "F2" : format, provider ?? CultureInfo.InvariantCulture);
                }

                internal static class KeyMap
                {
                    public static KeyCode From(ConsoleKeyInfo key)
                    {
                        if (Between(key.Key, ConsoleKey.A, ConsoleKey.Z))
                        {
                            return KeyCode.A + (key.Key - ConsoleKey.A);
                        }

                        if (Between(key.Key, ConsoleKey.D0, ConsoleKey.D9))
                        {
                            return KeyCode.Alpha0 + (key.Key - ConsoleKey.D0);
                        }

                        if (Between(key.Key, ConsoleKey.NumPad0, ConsoleKey.NumPad9))
                        {
                            return KeyCode.Keypad0 + (key.Key - ConsoleKey.NumPad0);
                        }

                        if (Between(key.Key, ConsoleKey.F1, ConsoleKey.F12))
                        {
                            return KeyCode.F1 + (key.Key - ConsoleKey.F1);
                        }

                        return key.Key switch
                        {
                            ConsoleKey.Backspace => KeyCode.Backspace,
                            ConsoleKey.Tab => KeyCode.Tab,
                            ConsoleKey.Enter => KeyCode.Return,
                            ConsoleKey.Escape => KeyCode.Escape,
                            ConsoleKey.Spacebar => KeyCode.Space,
                            ConsoleKey.Delete => KeyCode.Delete,
                            ConsoleKey.Insert => KeyCode.Insert,
                            ConsoleKey.Home => KeyCode.Home,
                            ConsoleKey.End => KeyCode.End,
                            ConsoleKey.PageUp => KeyCode.PageUp,
                            ConsoleKey.PageDown => KeyCode.PageDown,
                            ConsoleKey.UpArrow => KeyCode.UpArrow,
                            ConsoleKey.DownArrow => KeyCode.DownArrow,
                            ConsoleKey.RightArrow => KeyCode.RightArrow,
                            ConsoleKey.LeftArrow => KeyCode.LeftArrow,
                            ConsoleKey.OemMinus => KeyCode.Minus,
                            ConsoleKey.OemPlus => KeyCode.Equals,
                            ConsoleKey.OemComma => KeyCode.Comma,
                            ConsoleKey.OemPeriod => KeyCode.Period,
                            ConsoleKey.Oem2 => KeyCode.Slash,
                            _ => FromCharacter(key.KeyChar),
                        };
                    }

                    /// <summary>The key an Input System key is, as Input names it.</summary>
                    public static KeyCode From(Key key) => key switch
                    {
                        >= Key.A and <= Key.Z => KeyCode.A + (key - Key.A),
                        >= Key.Digit1 and <= Key.Digit9 => KeyCode.Alpha1 + (key - Key.Digit1),
                        Key.Digit0 => KeyCode.Alpha0,
                        >= Key.Numpad0 and <= Key.Numpad9 => KeyCode.Keypad0 + (key - Key.Numpad0),
                        >= Key.F1 and <= Key.F12 => KeyCode.F1 + (key - Key.F1),
                        Key.Space => KeyCode.Space,
                        Key.Enter => KeyCode.Return,
                        Key.Tab => KeyCode.Tab,
                        Key.Escape => KeyCode.Escape,
                        Key.Backspace => KeyCode.Backspace,
                        Key.Delete => KeyCode.Delete,
                        Key.Insert => KeyCode.Insert,
                        Key.Home => KeyCode.Home,
                        Key.End => KeyCode.End,
                        Key.PageUp => KeyCode.PageUp,
                        Key.PageDown => KeyCode.PageDown,
                        Key.UpArrow => KeyCode.UpArrow,
                        Key.DownArrow => KeyCode.DownArrow,
                        Key.LeftArrow => KeyCode.LeftArrow,
                        Key.RightArrow => KeyCode.RightArrow,
                        Key.Minus => KeyCode.Minus,
                        Key.Equals => KeyCode.Equals,
                        Key.Comma => KeyCode.Comma,
                        Key.Period => KeyCode.Period,
                        Key.Slash => KeyCode.Slash,
                        _ => KeyCode.None,
                    };

                    private static bool Between(ConsoleKey key, ConsoleKey first, ConsoleKey last) => key >= first && key <= last;

                    private static KeyCode FromCharacter(char character) => char.ToUpperInvariant(character) switch
                    {
                        >= 'A' and <= 'Z' and var letter => KeyCode.A + (letter - 'A'),
                        >= '0' and <= '9' and var digit => KeyCode.Alpha0 + (digit - '0'),
                        ' ' => KeyCode.Space,
                        '-' => KeyCode.Minus,
                        '=' => KeyCode.Equals,
                        ',' => KeyCode.Comma,
                        '.' => KeyCode.Period,
                        '/' => KeyCode.Slash,
                        _ => KeyCode.None,
                    };
                }

                /// <summary>Sharpen's console inside Sharpen, and the real one anywhere else.</summary>
                internal static class EngineConsole
                {
                    private static ConsoleColor Foreground
                    {
                        get => global::__SharpenEngine.Hosted ? global::__SharpenConsole.ForegroundColor : Console.ForegroundColor;
                        set
                        {
                            if (global::__SharpenEngine.Hosted)
                            {
                                global::__SharpenConsole.ForegroundColor = value;
                            }
                            else
                            {
                                Console.ForegroundColor = value;
                            }
                        }
                    }

                    public static void WriteLine(string text, ConsoleColor? color)
                    {
                        if (color is not { } shade)
                        {
                            Console.WriteLine(text);
                            return;
                        }

                        var previous = Foreground;
                        Foreground = shade;
                        Console.WriteLine(text);
                        Foreground = previous;
                    }

                    public static bool KeyAvailable()
                    {
                        try
                        {
                            return global::__SharpenEngine.Hosted ? global::__SharpenConsole.KeyAvailable : !Console.IsInputRedirected && Console.KeyAvailable;
                        }
                        catch (InvalidOperationException)
                        {
                            return false;
                        }
                    }

                    public static ConsoleKeyInfo ReadKey() =>
                        global::__SharpenEngine.Hosted ? global::__SharpenConsole.ReadKey(true) : Console.ReadKey(true);
                }
            }
        }
        """;
}
