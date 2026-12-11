using static Sharpen.Core.Learning.GlossaryEntry;

namespace Sharpen.Core.Learning;

/// <summary>
/// The words Part 6 teaches, lesson by lesson, written the same way as <see cref="Glossary_1"/>: each word is bolded in
/// its lesson's Concept, where it's first explained, and a lesson may only bold words taught by then. Earlier Parts
/// already taught state (an object's values), seed (an accumulator's start), paging, mod, time scale, listener,
/// UnityEvent, observer pattern, composition and component, so Part 6 uses game state, random seed and the like where
/// it means something else.
/// </summary>
internal static class Glossary_6
{
    public static IReadOnlyList<GlossaryEntry> Entries { get; } =
    [
        // 6.1 Turn-based play
        .. Taught("6.1.1",
            ("turn-based", "Played in turns, each side acting in its own turn, so the game waits for the player instead of running on in real time."),
            ("turn", "One side's chance to act in a turn-based game, such as the hero's attack or the wolf's bite.")),
        .. Taught("6.1.2",
            ("turn loop", "The rules that decide whose turn it is, let them act, then move on to the next, kept in plain C# so they can be tested.")),
        .. Taught("6.1.5",
            ("pause", "To stop a game's time, usually by setting Time.timeScale to 0, while the screen and its buttons keep working.")),
        .. Taught("6.1.6",
            ("unscaled time", "Time that keeps passing while the game is paused or slowed, such as Time.unscaledTime, for menus that should never stop.")),

        // 6.2 Randomness and probability
        .. Taught("6.2.1",
            ("random number generator", "Something that makes numbers that look random, such as .NET's Random or Unity's Random, working each one out from the last."),
            ("pseudo-random", "Looking random, but worked out by a formula, so the same start gives the same numbers again.")),
        .. Taught("6.2.2",
            ("random seed", "The number a random number generator starts from. The same seed gives the same numbers in the same order, every time.")),
        .. Taught("6.2.4",
            ("dice notation", "A short way to write a roll, such as 2d6+3: two six-sided dice, added up, plus 3.")),
        .. Taught("6.2.5",
            ("probability", "How likely something is, from 0 (never) to 1 (always), such as 0.25 for a one-in-four chance."),
            ("independent events", "Chances that don't affect each other, such as two separate rolls. The chance of both is their probabilities multiplied.")),
        .. Taught("6.2.6",
            ("expected value", "What a roll gives on average over many tries: each result times its probability, all added up.")),
        .. Taught("6.2.7",
            ("weighted random choice", "Picking at random where some choices are likelier than others, such as a common sword with weight 10 and a rare one with 1.")),
        .. Taught("6.2.8",
            ("shuffle", "To put a list in a random order, with every order as likely as any other. The Fisher-Yates shuffle does it in one pass.")),
        .. Taught("6.2.9",
            ("distribution", "How often each result comes up over many tries, such as how often 2d6 makes 7 compared with 2."),
            ("bell curve", "A distribution with most results in the middle and few at the ends, as you get from adding several dice together.")),

        // 6.3 Game maths
        .. Taught("6.3.2",
            ("grid", "Squares in rows and columns, each found by its coordinates, such as a map of rooms."),
            ("coordinates", "The numbers that say where something is on a grid or map, such as (3, 2): 3 across and 2 up.")),
        .. Taught("6.3.3",
            ("Manhattan distance", "The distance on a grid moving only across and up or down: the steps across plus the steps up."),
            ("Chebyshev distance", "The distance on a grid when a diagonal step counts as one: the larger of the steps across and the steps up.")),
        .. Taught("6.3.4",
            ("interpolation", "Working out a value part of the way between two others, such as the halfway point between 10 and 20."),
            ("lerp", "Short for linear interpolation: Mathf.Lerp(a, b, t) gives the value t of the way from a to b, with t from 0 to 1.")),
        .. Taught("6.3.5",
            ("easing", "Changing how a value moves from start to end, such as starting slowly and speeding up, rather than at a steady rate.")),
        .. Taught("6.3.6",
            ("growth curve", "A formula for how a number grows with level, such as straight, squared or doubling, used for experience, costs and health.")),
        .. Taught("6.3.7",
            ("remap", "To turn a value in one range into the matching value in another, such as health from 0 to 200 into a bar 0 to 10 long.")),

        // 6.4 Game states and state machines
        .. Taught("6.4.1",
            ("game state", "Which part of the game the player is in, such as the title screen, exploring, a fight or a menu, which decides what can happen next.")),
        .. Taught("6.4.2",
            ("state machine", "Code that is always in exactly one of a set of states and moves between them by fixed rules.")),
        .. Taught("6.4.4",
            ("transition", "A move from one state to another in a state machine, such as from exploring to a fight."),
            ("guard condition", "A check a transition must pass before it happens, such as only leaving a fight once no enemy is standing.")),
        .. Taught("6.4.5",
            ("state stack", "States kept on a stack, so a menu can open on top of the game, and closing it goes back to exactly where the player was.")),
        .. Taught("6.4.6",
            ("hierarchical state machine", "A state machine whose states hold state machines of their own, such as a fight with the hero's turn and the enemy's turn inside it.")),

        // 6.5 Events and messaging
        .. Taught("6.5.2",
            ("persistent listener", "A listener added to a UnityEvent in the Inspector and saved with the scene, rather than added in code with AddListener.")),
        .. Taught("6.5.3",
            ("event bus", "One place that carries messages between systems: any code can publish a message, and whoever subscribed to its type gets it.")),
        .. Taught("6.5.4",
            ("event queue", "Events kept in a queue and handled later, in the order they happened, rather than the moment they're raised.")),
        .. Taught("6.5.5",
            ("re-entrancy", "Code being run again while it's still running, such as an event raised by a handler of that same event.")),
        .. Taught("6.5.7",
            ("event spaghetti", "Events so tangled that no one can tell what happens when one is raised, or in what order.")),

        // 6.6 Commands and menus
        .. Taught("6.6.1",
            ("command", "An action wrapped up as an object, such as attack the wolf, that can be listed, carried out, stored or undone.")),
        .. Taught("6.6.2",
            ("command pattern", "A design where each action is an object with a method that carries it out, so actions can be queued, logged, replayed or undone.")),
        .. Taught("6.6.5",
            ("undo", "Taking back the last action and putting everything back as it was before it.")),
        .. Taught("6.6.6",
            ("replay", "Playing a game back exactly, by running the same commands again from the same random seed.")),
        .. Taught("6.6.7",
            ("text parser", "Code that reads what the player types, such as take the lantern, and works out which command they mean.")),
        .. Taught("6.6.8",
            ("verb", "In a typed command, the word that says what to do, such as take or open."),
            ("noun", "In a typed command, the word that says what to do it to, such as lantern or door."),
            ("synonym", "Another word that means the same, such as get for take, so the parser understands either.")),

        // 6.7 Text on the screen
        .. Taught("6.7.1",
            ("rich text", "Text with tags that change how part of it looks, such as <b>bold</b> or <color=red>red</color>, which TextMeshPro reads.")),
        .. Taught("6.7.2",
            ("colour code", "A colour that always means the same thing in a game, such as red for damage and green for healing.")),
        .. Taught("6.7.3",
            ("word wrap", "Breaking text into lines at the spaces between words, so no line is longer than the space it has.")),
        .. Taught("6.7.4",
            ("monospaced", "With every character the same width, so text lines up in columns. TextMeshPro's <mspace> tag makes text monospaced.")),
        .. Taught("6.7.5",
            ("gauge", "A bar drawn with characters that shows how full something is, such as health or mana.")),
        .. Taught("6.7.6",
            ("pacing", "How quickly text appears and how long it pauses, to give a moment time to land.")),
        .. Taught("6.7.7",
            ("log filter", "A choice of which kinds of line a log shows, such as only combat or only loot.")),

        // 6.8 Data-driven design
        .. Taught("6.8.1",
            ("hard-coded", "Written into the code itself, such as a sword's damage typed into a script, so changing it means changing code."),
            ("data-driven", "Built so a game's content lives in data that code reads, such as files or assets, rather than in the code.")),
        .. Taught("6.8.2",
            ("content template", "The fields every piece of one kind of content must have, such as every monster's ID, name, level and family.")),
        .. Taught("6.8.3",
            ("content ID", "A short, fixed name for one piece of content, such as mon.wolf.grey, that never changes once used, so saves and links keep working.")),
        .. Taught("6.8.4",
            ("cross-reference", "One piece of content naming another by its ID, such as a loot table listing item IDs.")),
        .. Taught("6.8.5",
            ("StreamingAssets", "A Unity folder whose files are copied into the built game exactly as they are, for files it reads while running, such as JSON content.")),
        .. Taught("6.8.6",
            ("content validation", "Checking loaded content for mistakes, such as a missing ID or a reference to nothing, and reporting them all before the game uses it.")),
        .. Taught("6.8.7",
            ("single source of truth", "Keeping each fact in exactly one place, so it can't disagree with a copy of itself somewhere else.")),
        .. Taught("6.8.8",
            ("content status", "A mark on each row of content saying how finished it is, such as draft, ready or cut, so unfinished content stays out of the game.")),
        .. Taught("6.8.9",
            ("persistent data path", "The folder Unity gives a game for files it writes and keeps, such as saves, settings and mods: Application.persistentDataPath.")),

        // 6.9 Composition and components
        .. Taught("6.9.1",
            ("class explosion", "Needing a new class for every mix of features, such as a FlyingPoisonousWolf, which happens when features are added by inheritance.")),
        .. Taught("6.9.4",
            ("component system", "Code that runs over every component of one kind each turn or frame, such as a burning system that hurts everything with a Burning component.")),
        .. Taught("6.9.5",
            ("ECS", "Entity Component System: building a game from plain data components and systems that process them in bulk. Unity's is called Entities."),
            ("entity", "In ECS, just an ID that components are attached to, with no behaviour of its own.")),
    ];
}
