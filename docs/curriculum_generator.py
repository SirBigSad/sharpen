"""Sharpen C# curriculum, from your first line of code to a big single-player RPG in Unity: single source of truth.

Generates curriculum.json (seed data for the app's Learn section) and the
markdown for each Part of the curriculum doc, and checks the totals.
"""
import json
import sys

LESSON_HOURS = 2.0      # concept, under the hood, examples, predict, 8-15 exercises, debug drill, quiz, recap
UNIT_BUILD_HOURS = 5.0  # unit build (about 4 h) plus a mastery test (about 1 h)

PARTS = [
    {
        "n": 1, "title": "Foundations", "band": "Beginner",
        "units": [
            # Part 1 is in learning order: one new idea per lesson, built only on what came before, with every new
            # word explained. Simple ideas first, then the same ground again in depth. Each unit ends with a project
            # that uses only what's been taught, written from scratch.
            ("First steps", "Your first program · Printing more than one line · Write and WriteLine · When something goes wrong: errors · Notes for humans: comments · Project: a title screen"),
            ("Values and variables", "Text and numbers · Doing maths · Variables: boxes with names · Whole numbers: int · Changing a variable · Naming things well · Joining text with + · Putting values in text: $\"...\" · Shortcuts: +=, -=, ++ and -- · Project: a character sheet"),
            ("Talking to the player", "Asking a question: ReadLine · Turning text into a number: int.Parse · Numbers with a decimal point: double · Tidy numbers: rounding for display · When the player types something unexpected · Project: the potion shop"),
            ("Making decisions", "true and false: bool · Comparing values · if: only sometimes · Blocks and braces · else: otherwise · else if: more than two ways · and, or, not · Checking what the player typed: TryParse · Comparing text · switch: picking from a list · Project: the gatekeeper"),
            ("Repeating with loops", "while: again and again · Counting with a loop · for loops · Asking until the answer is right · Adding up and keeping the best · break and continue · do-while: at least once · Loops inside loops · Infinite loops and how to escape them · Project: the training dummy"),
            ("Watching your code run", "Tracing code by hand · Breakpoints: pausing your program · Stepping through line by line · Watching variables change · Rubber-duck debugging · Project: fix the broken dungeon"),
            ("Methods: your own commands", "Why methods · Writing and calling a method · Giving a method information: parameters · More than one parameter · Getting an answer back: return · Methods that answer yes or no · Variables inside methods · Methods that call methods · Short methods with => · Optional and named arguments · Project: the training dummy, in methods"),
            ("Arrays: many values, one name", "Why arrays · Reading and changing items · Length and staying in bounds · Looping through an array with for · foreach: every item in turn · Search, count, total and best · Arrays and methods · Sort, Reverse and IndexOf · Project: the party roster"),
            ("Working with text", "Text is made of characters: char · Upper case, lower case and trimming · Finding text: Contains, StartsWith and IndexOf · Taking part of a string: Substring · Splitting and joining · Replacing, and why strings never change · Comparing text properly · Checking characters: char methods · Special characters: escape sequences · Verbatim and raw strings · Lining text up: padding and alignment · Building long text: StringBuilder · Project: a command reader"),
            ("Numbers in depth", "Integer division and remainder · Order of operations · The Math class · More whole-number types: long, short and byte · float, double and decimal · Floating-point surprises · Overflow, checked and unchecked · Rounding properly: Math.Round and MidpointRounding · Constants and number literals · Bitwise and shift operators · Project: the damage calculator"),
            ("Types and conversions", "Every value has a type · var: letting C# work out the type · Implicit conversions · Casts and losing data · Parse and TryParse for every type · The Convert class · char and Unicode · Text encoding and UTF-8 · Format strings for numbers · Culture: how numbers look around the world · Project: the stat importer"),
            ("More ways to decide", "The conditional operator ?: · switch expressions · Patterns: <, >, and, or, not · Decisions inside decisions · Guard clauses and early returns · Boolean logic and truth tables · Choosing the clearest decision · Project: the spell resolver"),
            ("Methods in depth", "Keeping methods in a class · Overloading · ref: changing the caller's variable · out: more than one answer · in and params · Local functions · Scope and lifetime · Project: the adventurer's toolkit"),
            ("Recursion", "Thinking recursively · Base case and recursive case · The call stack · Stack overflow · Recursion vs loops · Classic problems: factorial, Fibonacci, folder trees · Project: the cave explorer"),
            ("Arrays in depth", "Collection expressions and spreads · Indices and ranges: ^ and .. · Grids: multidimensional arrays · Jagged arrays · Copying arrays and references · Project: a dungeon map"),
            ("Enums and tuples", "Enums: named choices · Switching on enums · Converting and parsing enums · Flags enums · Tuples: several values together · Named elements and deconstruction · Tuples vs your own types · Project: the quest board"),
            ("Dates and times", "DateTime · DateOnly and TimeOnly · TimeSpan · DateTimeOffset · Time zones and TimeZoneInfo · Parsing and formatting dates · TimeProvider for testable time · Common date bugs · Project: the in-game calendar"),
            ("How C# programs are built", "How C# becomes a running app: compiler, IL and runtime · Statements and expressions · Top-level statements and Main · Namespaces · using directives · Global and implicit usings · XML doc comments · Naming conventions and code style · Project: tidy a messy program"),
            ("Problem solving", "Breaking problems down · Pseudocode · From plan to code · Writing readable code · Common beginner mistakes · Project: plan and build a mini adventure"),
        ],
        "project": ("The prototype: one fight and one conversation, playable in ten minutes", 25),
        "rpg": "Sketch Emberfall on paper: its pillars, the player's fantasy, the three core loops and how big it will be.",
    },
    {
        "n": 2, "title": "Objects and the type system", "band": "Intermediate",
        "units": [
            # Rebuilt in learning order, like Part 1: every unit ends with a project. C# 15 features live in unit 14.8.
            ("Classes and objects", "Why classes · Your first class · Making objects with new · Fields: what an object remembers · Methods: what an object can do · Many objects from one class · Instance or static · this: the object itself · Project: the hero sheet"),
            ("Keeping objects safe", "public and private · Hiding fields, showing methods · Rules an object keeps · readonly fields · Deciding what others can see · Project: the locked chest"),
            ("Properties", "Why properties · get and set · Auto-properties · Read-only properties · init: set once, at the start · Computed properties · Checking values in a setter · The field keyword · Project: the stat block"),
            ("Constructors", "Constructors: objects ready to use · Constructor parameters · More than one constructor · Chaining constructors with this · Object initializers · required: values you must set · Primary constructors · Project: the character creator"),
            ("References and null", "Variables that point at objects · Two names, one object · Passing objects to methods · null: no object at all · int? and other nullable values · Nullable references: Hero? · ?. and ?[]: only if it's there · ??= and assigning with ?. · The ! operator, and when not to use it · Project: the party with empty slots"),
            ("Static members", "Static fields: shared by every object · Counting objects with a static field · const and static readonly · Static constructors · Singletons, and why to be careful · Project: the game's rule book"),
            ("Objects working together", "Objects that hold objects · Has-a: building from parts · Arrays of objects · Objects that call each other · Who owns what · Copying an object, or sharing it · Project: the hero and their gear"),
            ("Inheritance", "Is-a: a family of classes · Base and derived classes · protected: for the family only · Constructors in a family: base(...) · virtual and override · Calling the base version · abstract: a class that is only a plan · sealed: the end of the line · object: every class's base · When not to inherit · Project: the bestiary"),
            ("Polymorphism", "One call, many behaviours · Arrays of the base type · How C# picks the method · is with a type · as, and casting objects safely · Replacing a switch with polymorphism · Project: the battle round"),
            ("Interfaces", "Interfaces: a promise of what you can do · Implementing an interface · Several interfaces at once · Interfaces as types · Interface or abstract class · Default methods in interfaces · Explicit implementation · Small, focused interfaces · Project: things you can use, equip and loot"),
            ("Structs and value types", "Values and references, side by side · The stack and the heap · Structs · Copying a struct · readonly structs · Boxing and unboxing · Struct or class · Project: coordinates on the map"),
            ("Records", "Records: data with less code · Positional records · with: a changed copy · Value equality · Deconstructing objects · record struct · Class, struct or record · Project: the item catalogue"),
            ("Generics", "Why generics · Generic methods · Generic classes · Naming type parameters · Constraints: where T : ... · More than one type parameter · Generic interfaces · .NET's generic interfaces · default(T) · Generic pitfalls · Project: a bag that holds anything"),
            ("Operators and indexers", "Operators for your own types · + and - for your own types · Conversion operators · Indexers: [ ] on your own types · When not to overload · Project: gold, silver and copper"),
            ("Equality and comparison", "Same object or same value · Equals and GetHashCode · IEquatable<T> · == and != · IComparable<T>: sorting your own objects · A ToString that helps · Project: the leaderboard"),
            ("Extension methods and partial types", "Extension methods · Extension blocks: properties and more · Partial classes · Partial methods · Nested types · internal and file: code across files · Project: helpers for text and dice"),
            ("Pattern matching in depth", "Patterns so far · Type patterns · Property patterns · Extended property patterns · Positional patterns · List patterns · var and discard patterns · Covering every case · Project: the command reader, with patterns"),
            ("Modelling choices with types", "A value that is one of several kinds · Records as cases · Switching over cases · Modelling results and errors · Enums, inheritance or record cases · Project: the loot result"),
            ("Designing objects", "Single responsibility · Open for extension, closed for change · Substituting a derived class · Interface segregation · Depending on abstractions · Composition over inheritance · Tell, don't ask · Refactoring a messy class · Project: tidy the tavern"),
        ],
        "project": ("Character creator and arena duel: three classes, each with its own resource", 30),
        "rpg": "Model races, classes, stats, abilities and items as classes, records and interfaces: every class with a fantasy, a resource and a weakness.",
    },
    {
        "n": 3, "title": "Collections, LINQ and functional C#", "band": "Intermediate",
        "units": [
            # Rebuilt in learning order, like Parts 1 and 2: every unit ends with a project. Unit numbers are kept, as
            # earlier Parts point at them. Expression trees moved to unit 14.6, and ObservableCollection was dropped.
            ("Lists", "Lists: arrays that grow · Making and reading a list · Adding and inserting · Removing items · Finding items: Contains and IndexOf · Sorting a list · Changing a list while looping · How a list grows · List or array · Project: the inventory"),
            ("Dictionaries and sets", "Dictionaries: finding by key · Adding, changing and removing entries · TryGetValue and safe lookups · Looping over a dictionary · Counting with a dictionary · HashSet<T>: no repeats · Set operations · SortedDictionary and SortedSet · Your own keys and comparers · How hashing performs · Project: the trader's ledger"),
            ("Other collections", "Queue<T>: first in, first out · Stack<T>: last in, first out · PriorityQueue: most urgent first · LinkedList<T> · Immutable collections · Frozen collections · Choosing a collection · Project: the turn order"),
            ("Collection interfaces and iterators", "IEnumerable<T>: anything foreach can walk · ICollection<T> and IList<T> · Read-only interfaces · yield return: making a sequence · Lazy sequences · Your own collection, with an iterator · Spreads with any sequence · Covariance and contravariance · Project: the dungeon, room by room"),
            ("Delegates", "Delegates: methods in variables · Swapping and emptying a delegate · Method groups · Func and Action · Predicate, Find and RemoveAll · Delegates as parameters · Multicast delegates · Callbacks · Project: abilities as delegates"),
            ("Lambdas and closures", "Lambdas: methods without names · Lambdas with Sort, Find and RemoveAll · Longer lambdas: blocks and return · Lambda parameters: modifiers and defaults · Natural types: var with a lambda · Closures: lambdas that capture · Closure gotchas · Static lambdas · Project: the spellbook"),
            ("Events", "Events: telling others something happened · Declaring and raising an event · Subscribing and unsubscribing · EventHandler and EventArgs · Sending details with EventHandler<T> · Event memory leaks · Custom event accessors · Project: achievements that listen"),
            ("LINQ fundamentals", "What LINQ is · Where: keeping what passes · Select: turning each item into another · OrderBy, ThenBy and descending · First, Single, Last and OrDefault · Any, All and Contains · Count, Sum, Average, Min and Max · Take and Skip · Deferred execution: when the work happens · Query syntax: from, where, select · Reading a LINQ pipeline · Project: the bestiary search"),
            ("LINQ in depth", "SelectMany: flattening · GroupBy · Join · GroupJoin and left joins · Distinct and set operators · Zip and Chunk · Aggregate · ToDictionary and ToLookup · Index, CountBy and AggregateBy · Writing your own LINQ methods · LINQ performance traps · Project: the loot report"),
            ("Functional programming in C#", "Pure functions · Immutable data in practice · Higher-order functions · Function composition · Pipelines · Option: a value or none · Chaining with Map and Bind · When functional style helps · Project: the damage pipeline"),
        ],
        "project": ("The master tables: zones, people, quests, items, foes, lore and promises, searchable with LINQ", 25),
        "rpg": "Keep Emberfall's content in master tables with IDs that tell the truth, and search, filter, sort and group them with LINQ.",
    },
    {
        "n": 4, "title": "Errors, testing, files and serialization", "band": "Intermediate",
        "units": [
            # Rebuilt in learning order, like Parts 1 to 3: every unit ends with a project. Unit numbers are kept, as
            # earlier Parts point at them. Mocking and assertion libraries are left out, as tests here are written with
            # Sharpen's own xUnit; IAsyncDisposable waits for async in unit 9.2, source-generated JSON for source
            # generators in unit 14.6, and union types for C# 15 in unit 14.8. File watching was dropped.
            ("Exceptions", "Exceptions: when a program can't go on · try and catch · Catching the exception you expect · finally: code that always runs · The exception family tree · throw: stopping on purpose · Your own exception types · Filters: catch when · Rethrowing and inner exceptions · Reading a stack trace · Project: the sturdy command reader"),
            ("Error handling design", "Fail fast · Checking arguments · Objects that refuse bad values · Code that should never run · Exceptions or results · A Result type that chains · One handler for the whole program · Messages for the player, details for you · Project: the blacksmith's order desk"),
            ("Debugging like a pro", "The debugging mindset · Making the bug happen every time · Conditional breakpoints: stop only when · The call stack: how you got here · Watches: keeping an eye on values · Print lines that show the path · Shrinking the problem · Bisecting: halving the search · Checks that catch bugs early · Fixing the cause, not the symptom · Project: fix the haunted quest log"),
            ("Unit testing", "Tests: checks that run themselves · Your first test: [Fact] and Assert · Arrange, act, assert · More ways to assert · Names that explain a failure · Many cases: [Theory] and [InlineData] · Testing that code throws · A fresh object for every test · What to test · Project: tests for the damage rules"),
            ("Test doubles and TDD", "Code that's hard to test · Passing dependencies in · Fakes: stand-ins that work · Mocks: stand-ins that remember · Testing time and randomness · Test-driven development · Red, green, refactor · Testing pieces together · Snapshot tests · Project: the inn's booking desk, test first"),
            ("IDisposable and resources", "Resources: things you must give back · IDisposable and Dispose · using: disposing for you · Disposing safely · The dispose pattern · Finalizers, and why you rarely need one · Tests that clean up after themselves · Project: the torch that always goes out"),
            ("Files and folders", "Files, folders and paths · Reading and writing a whole file · A file as lines · Folders: Directory and DirectoryInfo · Paths in depth · When files go wrong · Streams: a piece at a time · StreamReader and StreamWriter · Binary files · Saving safely: write, then swap · Project: the adventurer's journal"),
            ("Serialization", "Serialization: objects to text and back · JSON: the format · JsonSerializer: saving and loading · Options: indenting, names and enums · Attributes that shape JSON · Records and collections in JSON · One type, many kinds: polymorphic JSON · Custom converters · JSON without a class: JsonNode and JsonDocument · XML with XDocument · CSV: rows of values · Project: saving the game"),
            ("Logging", "Why log · A logger of your own · Log levels · Messages you can search · Writing a log file · Reading a log to find a bug · Project: the dungeon's flight recorder"),
        ],
        "project": ("Saves you can trust: named saves, rotating autosaves and backups, fully tested", 25),
        "rpg": "Save games as JSON with versions and backups, load game content from files, and cover the combat formulas with tests.",
    },
    {
        "n": 5, "title": "Unity fundamentals", "band": "Intermediate",
        "units": [
            # From here Emberfall is built in Unity on a PC. Unity's way of working is practised on the phone with
            # Sharpen Engine, then done for real in the Unity Editor. Git comes second, so the project is safe from day one.
            ("Meet Unity", "What Unity is · Installing Unity · Your first project · The Editor's windows · Play mode · Your first script · The Console: logs, warnings and errors · Your code editor and Unity · Debugging Unity from your code editor · Project: Emberfall's first scene"),
            ("Git and version control", "Why version control · Commits · Looking back: log and diff · Branches · Merging and conflicts · Remotes and GitHub · Git for Unity: meta files and .gitignore · Large files and Git LFS · Good commit messages · Project: Emberfall in Git"),
            ("GameObjects and components", "Everything is a GameObject · Components: what a thing can do · Transform: parents and children · Adding components · GetComponent and TryGetComponent · RequireComponent: parts that come together · Active and enabled · Destroy: removing objects · Finding objects, and why to avoid it · Project: the room and everything in it"),
            ("MonoBehaviour scripts", "How Unity runs your scripts · Awake and Start · Update: once a frame · Time and Time.deltaTime · OnEnable and OnDisable · OnDestroy · The order Unity calls things · Why scripts have no constructors · Unity's null: destroyed objects · Scripts that talk to each other · Project: the torch that burns down"),
            ("The Inspector and serialization", "Fields the Inspector shows · [SerializeField] on private fields · What Unity can save · Properties and [field: SerializeField] · Header, Tooltip, Range and Space · Linking objects in the Inspector · OnValidate: checking values in the Editor · Inspector pitfalls · Project: the hero, set up in the Inspector"),
            ("Prefabs and scenes", "Prefabs: reusable objects · Instantiate: making copies · Prefab variants and overrides · Scenes · Loading scenes · Objects that outlive a scene · A bootstrap scene · Project: from the title to the first room"),
            ("ScriptableObjects", "Data that lives in an asset · CreateAssetMenu · One asset per item or monster · Using assets from scripts · Changing assets while playing: the trap · ScriptableObjects or JSON · Event channels as assets · Project: the bestiary as assets"),
            ("Coroutines and timing", "Coroutines: methods that wait · WaitForSeconds and other waits · Stopping coroutines · Coroutines or Update · Timers without coroutines · A typewriter effect · Project: the trap room"),
            ("Unity UI basics", "A canvas with text · Text that changes as you play · Buttons and onClick · Rows and columns: layout groups · A scrolling text log · Typing a name: input fields · Menus that open and close · Keyboard shortcuts with the Input System · Screens that fit any window · Project: the title screen and main menu"),
            ("Organising a Unity project", "Folders that stay tidy · Assembly definitions · An assembly for the rules, with no Unity in it · Packages and the Package Manager · Moving Emberfall into Unity · Project: Emberfall's project, tidy and split"),
            ("Testing in Unity", "The Unity Test Framework · NUnit: [Test] and Assert · Many cases: [TestCase] · A fresh start: [SetUp] and [TearDown] · Edit mode tests · Play mode tests: [UnityTest] · Thin scripts, tested rules · Running the tests often · Project: tests for Emberfall's rules"),
        ],
        "project": ("Emberfall comes to Unity: a bootstrap scene, a title screen and menu, a room with exits and a scrolling log, items and monsters as assets, and tested rules, all kept in Git", 30),
        "rpg": "Start Emberfall's Unity project, in Git from day one: a bootstrap scene, a screen with a scrolling log and buttons, items and monsters as ScriptableObjects, and the game's rules in their own plain C# assembly with tests.",
    },
    {
        "n": 6, "title": "Game programming in Unity", "band": "Intermediate",
        "units": [
            # The game core for a text RPG in Unity: turns, randomness, maths, states, events, commands, text, content as
            # data and composition. Randomness and maths come first, because everything after them rolls dice and counts.
            ("Turn-based play", "Turns in a game that runs in frames · A turn loop in plain C# · Turns driven by buttons · The enemy's turn, one step at a time · Pausing and time scale · Menus that work while paused · Project: the duel, turn by turn"),
            ("Randomness and probability", "Unity's Random and .NET's Random · Seeds: the same run again · A generator for each system · Dice notation · Probability basics · Expected value · Weighted random choice · Shuffling · Bell curves from adding dice · Testing random code · Project: the dice tower"),
            ("Game maths", "Whole numbers or decimals · Grids and coordinates · Distances on a grid · Lerp and InverseLerp · Easing: smooth starts and stops · Growth curves · Clamping, wrapping and remapping · Project: the level-up table"),
            ("Game states and state machines", "Why games need states · A state machine with an enum · States as classes · Transitions and guards · A stack of states for menus · States inside states · Saving the current state · Seeing what the state machine did · Project: Emberfall's game flow"),
            ("Events and messaging", "Systems that need to talk · UnityEvent in code and in the Inspector · An event bus · Events that wait their turn: queues · Events raised while handling events · Unsubscribing, and listeners that are gone · Keeping events from tangling · Achievements and statistics that listen · Project: the chronicle"),
            ("Commands and menus", "Actions as commands · The command pattern · Menus built from commands · Context first: what you can do here · Undo · Replays: commands and a seed · Typed commands as an extra · Verbs, nouns and synonyms · Help and suggestions · Project: the room's actions"),
            ("Text on the screen", "Rich text tags · Colour with meaning · Wrapping and pages of text · Columns and tables in text · Bars and gauges · Pacing text for drama · A log with filters · Project: the battle report"),
            ("Data-driven design", "Hard-coded or data-driven · A template for every kind of content · IDs that tell the truth · References between content · Loading content from JSON files · Validating content · One source of truth · A status on every row · Mods: content from a folder · Project: the content pipeline"),
            ("Composition and components", "The limits of inheritance trees · Building things from parts · Components in Unity and in plain C# · Systems that process components · When Unity's ECS is worth it · Project: a monster built from parts"),
        ],
        "project": ("The Ashen Cellar: a short dungeon crawl in Unity with a turn loop, game states, menus built from commands, dice, a coloured log, events, and its content loaded from JSON", 30),
        "rpg": "Build Emberfall's game core in Unity: a turn loop, game states, commands and menus, an event bus, and content from ScriptableObjects and JSON with IDs that tell the truth.",
    },
    {
        "n": 7, "title": "RPG systems: characters and combat", "band": "Intermediate",
        "units": [
            ("Attributes and stats", "Primary and secondary stats · Derived stats · Stat blocks as types · Base, bonus and final values · Recalculating efficiently · Caps and floors · Stats in plain words · Showing stats to players"),
            ("Modifiers and buffs", "Flat and percentage modifiers · Order of operations · Stacking rules · Durations and ticks · Sources and removal · Auras · Diminishing returns · A modifier pipeline"),
            ("Levels and progression", "Experience points · XP curves · Checking a curve for walls · Where XP comes from · Rested XP · Level-up rewards and no dead levels · Level bands · Power curves and pacing"),
            ("Classes, specs and talents", "Class fantasies as data · Resources that differ: rage, energy, mana and debt · Specs as playstyles · Talent rows of three · Skill points and respecs · Racial traits · Designed weaknesses · Horizontal vs vertical progression"),
            ("Combat foundations", "The combat round · The state line · Turn order and initiative · Hit chance and the accuracy floor · Damage formulas · Armour you can see in the log · Critical hits · Dodge, parry and block · Damage types and resistances · Combat logs with prose and numbers · Time-to-kill budgets · Simulating thousands of fights"),
            ("Abilities and resources", "Abilities as data · Ranks and scaling · Costs and cooldowns · Wind-ups and interrupts · Targeting rules · Area effects · Healing budgets and overhealing · Prose for hit, miss and crit · Scripted abilities"),
            ("Status effects", "Damage and healing over time · Stuns, roots and silences · Prose states · Stacking and refreshing effects · Immunities · Cures and cleanses · Effect timelines"),
            ("Tactics in text", "Range bands: engaged, near and far · Repositioning · Telegraphs and tells · Defending and using items · Fleeing and what it costs · Parley · Auto-resolving easy fights"),
            ("Enemies and the bestiary", "Enemy sheets as data · Families and shared rules · Variants: elite, aged and named · Patterns and exploitable habits · Spawning and respawning · Threat and aggro · Level as a lens · Rares and rumoured foes · Non-combat solutions · Balancing encounters"),
            ("Bosses", "Boss sheets · Entrances and death scenes · Phases announced in prose · Mechanics taught safely · Enrage as a story · Bosses that remember you · Bosses that adapt after a defeat"),
            ("Defeat and difficulty", "Death that costs time, not progress · Defeat as a story · Durability and repairs · Difficulty as maths · Story, Classic, Heroic and Custom · Changing difficulty mid-game"),
        ],
        "project": ("A party dungeon battler: four classes, two companions, trash that teaches and a boss with phases", 35),
        "rpg": "Give Emberfall its races, classes, specs, talents and abilities, and a turn-based combat round with a state line, tells, range, fleeing and auto-resolve.",
    },
    {
        "n": 8, "title": "RPG systems: items, worlds and stories", "band": "Intermediate",
        "units": [
            ("Items and inventory", "Item definitions vs item instances · Stacking · Slots and bags · Weight and capacity · Equipment slots · Durability · Bind rules · Salvage: nothing is worthless · Sorting and searching inventories"),
            ("Item design", "Rarity tiers · The item budget formula · Spending a budget on stats · Slot weights · Upgrades that feel right · The coverage grid · Generated names that sound written · Flavour text · Set bonuses"),
            ("Loot", "Loot tables · Loot that makes sense · Rarity rolls · Weighted and nested tables · Random affixes · Quest drops with a pity timer · Bad-luck protection · The first-kill bonus · Duplicates as refunds · Simulating drop rates"),
            ("Economy", "Currencies · Secondary currencies · Vendors and prices · Price anchors · Faucets and sinks · The gold ledger per level band · Vendor purses · Training, repairs and mounts as sinks · Simulating three play styles"),
            ("Crafting and professions", "Gathering nodes · Rare nodes and events · Recipes · Recipes as loot and rewards · Experimenting to learn recipes · Skill-ups · Quality tiers · Crafting chains · Profession quests"),
            ("Worlds and maps", "Rooms and exits · Compass words you can trust · First visits and return visits · Zones and level bands · Continents and regions · Maps as graphs · Maps from the map maker · Doors, keys and locks · A map revealed by exploring · Persistent world state"),
            ("Travel and mounts", "Travel layers · Roads and road events · Caravans, ferries and flight paths · Waystones and unlocking travel · Going home · Mounts with temperaments · Terrain and travel time"),
            ("Time, weather and the calendar", "A world clock · Day and night · Weather tables with teeth · Seasons · A calendar of festivals · World events announced by rumour"),
            ("Pathfinding", "Graphs and grids · Breadth-first search · Dijkstra's algorithm · A* · Heuristics · Routes for travel and companions"),
            ("NPCs and AI", "What game AI is · State machine AI · Behaviour trees · Utility AI · Goal-oriented action planning · Perception and memory · Group behaviour · Schedules in two states · Fun over perfect"),
            ("Towns, inns and gossip", "Settlements by tier · NPCs with a want, a wound and a tie · Vendors, trainers and notice boards · Gossip pools: true, dangerous and false · Rumours that lead somewhere · The inn: rest, letters and tomorrow · NPCs that change with the story"),
            ("Quests", "How quests are built · The quest template · Nine quest types · Objectives and tracking · Chains and prerequisites · Flags and world state · Turn-ins that react to how · Rewards shown honestly · The journal and next steps · Failing and walking away · Dynamic quests"),
            ("Dialogue", "Dialogue trees · Conditions and consequences · Variables in dialogue · Skill lines: class, profession and reputation · Player lines that keep their promise · Voice sheets · Barks and ambient text · Localisation"),
            ("Story systems", "Saga, campaign, zone arc and chain · Receipts: choices remembered · The promise ledger · The villain's calendar · Consequences that last · The codex · Lore read in any order"),
            ("Factions, reputation and achievements", "Factions · Reputation ranks · Spending reputation · Losing a faction and the road back · Achievements in families · Statistics and tracking · Titles and collections"),
            ("Prose systems", "Text templates · Rotating the five senses · Verb banks that never repeat in a fight · Length budgets · Name generators per culture · Never the same paragraph twice · Settings that rewrite text"),
            ("Procedural generation", "Seeds and reproducibility · Rooms-and-corridors dungeons · Binary space partitioning · Cellular automata caves · Noise for terrain · Name generators · Procedural quests · Keeping generated content fun"),
        ],
        "project": ("A vertical slice: one zone for levels 1 to 10, with a town, the wilds, a dungeon finale and one companion", 60),
        "rpg": "Fill Emberfall's first zone: items with budgets, fair loot, a gold ledger, professions, a town with an inn and gossip, quests with receipts, dialogue, travel and weather.",
    },
    {
        "n": 9, "title": "Async, concurrency and parallelism", "band": "Advanced",
        "units": [
            ("Why async", "Blocking vs non-blocking · Threads and the thread pool · CPU-bound vs I/O-bound · The limits of synchronous code · Unity's main thread · A mental model for async"),
            ("Tasks and async/await", "Task and Task<T> · async and await · Async all the way · Returning values · Why to avoid async void · Exceptions in async code · Task.WhenAll · Task.WhenAny · Delays and timeouts · ValueTask · await using and IAsyncDisposable · Awaitable: async in Unity"),
            ("Cancellation and progress", "CancellationToken · Cancelling tasks · Timeouts with CancellationTokenSource · Linked tokens · Cancelling when an object is destroyed · IProgress<T> · Graceful shutdown"),
            ("Async streams and channels", "IAsyncEnumerable · await foreach · Channels · Producer/consumer · Backpressure · Pipelines"),
            ("Parallel programming", "Parallel.For and ForEach · Parallel.ForEachAsync · PLINQ · Partitioning work · Measuring speed-up · When parallel is slower · Data vs task parallelism"),
            ("Thread safety", "Race conditions · lock and the Lock type · Interlocked · Monitor · SemaphoreSlim · ReaderWriterLockSlim · Concurrent collections · Immutable data for safety · Deadlocks · Thread-local storage"),
            ("Background work in a Unity game", "Work off the main thread · Handing results back to the main thread · Timers and PeriodicTimer · A world tick on a background thread · Stopping cleanly when the game quits"),
        ],
        "project": ("A living world: hundreds of NPCs acting on their own, safely and in parallel", 25),
        "rpg": "Run Emberfall's world clock on a steady background tick, with NPC schedules, respawns and world events acting concurrently, while Unity's main thread only draws.",
    },
    {
        "n": 10, "title": "Saves and game data", "band": "Advanced",
        "units": [
            ("Save systems", "Save slots and named saves · Autosaves at the right moments · Rotating autosaves · Chapter bookmarks · Iron mode as a separate save · Where Unity keeps files · A chronicle the player can read"),
            ("Save data design", "Schemas for characters and save games · Item instances and ownership · Quest and world state · What not to save · Saving often without slowing the game · Saving in the background"),
            ("Saves that never break", "Save versions · Migrations step by step · Testing old saves · Backups you can restore · Checksums and hashing · Recovering corrupted saves · Validating loaded data"),
            ("SQLite for game data", "Tables, rows and keys · SELECT and WHERE · INSERT, UPDATE and DELETE · Joins · SQLite in C# · Parameters and SQL injection · Transactions · A database or JSON?"),
        ],
        "project": ("Saves that never break: slots, autosaves, versions, backups and a readable chronicle, in your Unity game", 25),
        "rpg": "Give Emberfall saves that upgrade themselves, recover from damage and never slow the game, and try its master tables in SQLite.",
    },
    {
        "n": 11, "title": "Architecture, patterns and tooling", "band": "Advanced",
        "units": [
            ("Clean code", "Meaningful names · Small functions · Comments that help · Formatting · Code smells · Refactoring safely · DRY, KISS, YAGNI · Reviewing code"),
            ("Creational patterns", "What design patterns are · Factory method · Abstract factory · Builder · Prototype · Singleton, and better choices"),
            ("Structural patterns", "Adapter · Decorator · Facade · Composite · Proxy · Bridge"),
            ("Behavioural patterns", "Strategy · Observer · Command · State · Template method · Chain of responsibility · Mediator · Iterator · Visitor"),
            ("Game programming patterns", "Update method · Component · Type object · Flyweight · Object pool · Spatial partition · Dirty flag · Double buffer · Service locator"),
            ("Wiring a game together", "Coupling and why it hurts · Constructor injection in plain C# · A composition root in Unity · Service locators and their cost · ScriptableObjects as services · DI containers for Unity · Testing with fakes"),
            ("Engine and game architecture", "Unity as the engine, your code as the game · Layers in a game · Simulation and presentation · Modules and plugins · Scripting layers · Architecture for testability · Choosing an architecture"),
            ("Projects, packages and tooling", "Assemblies and assembly definitions · Class libraries Unity can use · NuGet packages in Unity · Versioning · The dotnet CLI · Analyzers and .editorconfig · Shared build settings"),
        ],
        "project": ("Turn Emberfall's rules into a library that Unity uses, with content as data", 30),
        "rpg": "Split Emberfall into a Core library, Content, the Unity game and Editor tools, wired together through a composition root.",
    },
    {
        "n": 12, "title": "Big worlds and living simulations", "band": "Professional",
        "units": [
            ("World simulation at scale", "Simulating thousands of entities · Spatial grids · Quadtrees · Update rates and level of detail · Simulating what the player can't see · Tick budgets · Time skips and fast-forwarding"),
            ("Loading a large world", "Regions and chunks · Loading and unloading zones · Loading content on demand · Memory budgets and caching · Saving a world in pieces"),
            ("Living worlds", "NPC needs and goals · Daily schedules at scale · Ecosystems and spawning · Factions at war · Dynamic world events · Rumours that spread · Consequences that last"),
            ("Companions and the company", "Recruiting companions · Doctrine: stances and priorities · Orders in a fight · Downed and rescued · Loyalty earned by witnessed choices · Companions who disagree · Camp conversations and banter · Personal questlines · Leaving, returning and goodbyes"),
            ("Dungeons and solo raids", "Dungeon structure: spine and wings · Trash that teaches · Bosses as company problems · Failure as a scene · Places that change after victory · Raids saved between wings · Attunement through the story · Hard modes and affixes · Marks: a visible end to farming"),
            ("Scripting and modding", "Why games embed scripts · Tokenising a script language · Parsing into a syntax tree · Writing an interpreter · Exposing game objects to scripts · Sandboxing scripts · Loading mods · Load order and conflicts"),
            ("The long game", "Endgame pillars · Collections and curators · Achievements at scale · Oaths and burdens · New Game+ · Alts and a shared legacy · Retirement and an epilogue from deeds"),
            ("Housing and pets", "A home that grows · Storage and workshops · Trophies with stories · Visitors · Pets with behaviours · A stable of mounts"),
            ("Editor tools", "Why build tools · Custom Inspectors · Editor windows · A quest editor in Unity · Validating content automatically · Menu items and shortcuts · Localising a large game"),
        ],
        "project": ("A living region: a town that runs itself, a companion company, a solo dungeon and your first mod", 50),
        "rpg": "Grow Emberfall into a large living world: regions loaded as you travel, simulated towns, a companion company, dungeons and solo raids, the long game, scriptable content and Editor tools for building it.",
    },
    {
        "n": 13, "title": "Unity UI, polish and release", "band": "Professional",
        "units": [
            ("The cockpit", "The permanent cockpit · The status strip · The scene panel and exits · Actions: context first · The journal and what changed · The character sheet · The codex and unread markers · The map · The log and the recap on loading"),
            ("Unity UI in depth", "Designing a game's screens · Layouts that fit any window · Reusable UI prefabs · Dialogs and confirmations · Long lists that stay fast · Mouse, keyboard and controller · Themes and colours with meaning · UI Toolkit: the other way"),
            ("Accessibility and settings", "Text size and contrast · Readable fonts and spacing · Reading speed and auto-scroll · Content warnings and gentler prose · Rebinding keys · Remembering player settings · Help that lives in the game"),
            ("Balancing and playtesting", "Balance passes with names · Time to kill from fight logs · The income pass · Death maps · The receipt pass · The prose pass · The five playtests · Play statistics you can read · Feedback triage and the balance diary"),
            ("Shipping a PC game", "Build profiles and a Windows build · Testing the build, not the Editor · Release builds · Updates that keep old saves working · Publishing on itch.io · A Steam page for a single-player game · Versions and changelogs"),
        ],
        "project": ("Ship a finished, polished text RPG for PC, with clear screens, settings and saves you can trust", 40),
        "rpg": "Give Emberfall its cockpit and screens in Unity UI, accessibility settings, named balance passes and playtests, and a Windows build to share.",
    },
    {
        "n": 14, "title": "Advanced C# and performance", "band": "Professional",
        "units": [
            ("How .NET runs your code", "The CLR · IL and the JIT · Tiered compilation · Assemblies and metadata · Type loading · Unity's runtimes: CoreCLR and IL2CPP · Native AOT and trimming"),
            ("Memory and the garbage collector", "Stack vs heap revisited · Generations · The large object heap · Allocations and GC pressure · Weak references · Managed memory leaks · Diagnosing memory · Garbage collection in Unity"),
            ("High-performance C#", "Span<T> · ReadOnlySpan<T> · Memory<T> · stackalloc · ref returns and ref locals · ref structs · ref fields and scoped · ref struct interfaces · ArrayPool and object pooling · Inline arrays · SearchValues · UTF-8 and string performance · Static abstract members and generic math"),
            ("Benchmarking and profiling", "BenchmarkDotNet · Measuring allocations · The Unity Profiler · Profiling a build · dotnet-counters and dotnet-trace · An optimisation workflow"),
            ("Reflection and attributes", "Reflection basics · Reading types and members · Invoking members dynamically · Attributes · Custom attributes · Generic attributes · Attributes the compiler reads: caller info and nullability · dynamic and the DLR · Reflection costs and AOT"),
            ("Metaprogramming", "Expression trees: code as data · Source generators · Incremental generators · Source-generated JSON · Roslyn analyzers · Code fixes · Interceptors · Partial members for generators · Generators and analyzers in Unity · Generating content loaders"),
            ("Unsafe code and interop", "Pointers and unsafe code · fixed and pinning · Function pointers · P/Invoke · Marshalling · Native plugins in Unity"),
            # C# 15 ships with .NET 11. Unity 7 moves to .NET 10, so these come last and say so.
            ("What's new in C# 15", "C# 15 and .NET 11 · Union types · Closed hierarchies · Collection expression arguments · Extension indexers · Labeled break and continue · The new unsafe model · New C# in Unity: checking what works"),
        ],
        "project": ("Make your world simulation ten times faster and generate its content loaders", 30),
        "rpg": "Profile Emberfall with the Unity Profiler, cut its allocations, and generate its content loaders.",
    },
    {
        "n": 15, "title": "Algorithms, design and the craft", "band": "Professional",
        "units": [
            ("Algorithmic thinking", "Big-O notation · Time vs space · Analysing loops · Best, average and worst case · Amortised cost · Choosing data structures · Problem-solving patterns"),
            ("Data structures from scratch", "Dynamic arrays · Linked lists · Stacks and queues · Hash tables · Binary trees · Binary search trees · Heaps · Tries · Graphs · Disjoint sets"),
            ("Algorithms", "Linear and binary search · Simple sorts · Merge sort · Quicksort · Two pointers and sliding window · Backtracking · Breadth-first search · Depth-first search · Dijkstra's shortest path · Greedy algorithms · Dynamic programming · Dynamic programming practice"),
            ("Game design for programmers", "What makes games fun · Pillars as tie-breakers · The three core loops · Player motivation · Scope and horizons · Cut lines and risks · Difficulty and fairness · Writing a game design document"),
            ("Working in game development", "Reading documentation · Asking good questions · Estimating work · Writing specs · Code review · How game teams work · Keeping up with C#, .NET and Unity"),
        ],
        "project": ("An algorithm set and a balanced class roster, proven by simulation", 40),
        "rpg": "Balance Emberfall's classes and economy with simulations, and write the design document for what comes next.",
    },
]

CAPSTONE = [
    ("Design bible", "pillars, the promise, the world bible, the master tables and the promise ledger", 15),
    ("Prototype", "one fight and one conversation in Unity, playable in ten minutes", 15),
    ("Game core", "turn loop, game states, events, content from ScriptableObjects and JSON, menus and commands", 30),
    ("World", "continents, zones, rooms and maps, travel, the world clock and weather", 30),
    ("Characters", "races, classes, specs, talents and levelling", 30),
    ("Combat", "the combat round, abilities, effects, tells, range, fleeing and auto-resolve", 40),
    ("Bestiary and bosses", "enemy families, variants, rares and bosses with phases", 30),
    ("Items and loot", "item budgets, rarity, loot tables and the fairness rules", 30),
    ("Economy and professions", "the gold ledger, vendors, gathering and crafting", 25),
    ("Towns and people", "settlements, NPC schedules, inns, gossip and dialogue", 30),
    ("Quests and story", "quest chains, receipts, the promise ledger and the villain's calendar", 35),
    ("Companions", "recruiting, doctrine, orders, loyalty and personal quests", 25),
    ("Dungeons and solo raids", "dungeons with wings, raids with a company, and hard modes", 30),
    ("Vertical slice", "one zone for levels 1 to 10, finished and playtested", 20),
    ("Living world", "factions, world events, festivals and rumours", 30),
    ("Interface", "the cockpit and every screen in Unity UI, with accessibility settings", 30),
    ("Saves and difficulty", "autosaves, named saves, chapters, iron mode and difficulty settings", 20),
    ("The long game", "collections, achievements, housing, New Game+ and alts", 30),
    ("Scripting and mods", "a quest scripting language and mod support", 30),
    ("Starter game", "levels 1 to 20, four or five zones and a raid finale, balanced by the named passes", 40),
    ("Polish and release", "a big world that runs smoothly on a PC, a Windows build, and updates that keep saves", 20),
]

ELECTIVES = [
    ("Art for a text game", "portraits, icons and a simple map in Unity, kept small", 20),
    ("UI Toolkit in depth", "UXML, USS, data binding and the UI Builder", 20),
    ("Game audio in Unity", "sound effects, music and audio events", 20),
    ("Advanced game AI", "Monte Carlo tree search, influence maps and opponents that adapt", 30),
    ("3D maths for games", "vectors, matrices, quaternions and transforms, for when Emberfall grows beyond text", 40),
    ("Databases in depth", "SQL, Dapper and Entity Framework Core, for apps beyond games", 40),
]

def part_stats(p):
    units = p["units"]
    lessons = sum(len(topics.split(" · ")) for _, topics in units)
    hours = lessons * LESSON_HOURS + len(units) * UNIT_BUILD_HOURS + p["project"][1]
    return len(units), lessons, hours


def part_markdown(p):
    nu, nl, hrs = part_stats(p)
    out = [f"## Part {p['n']}: {p['title']}", ""]
    out.append(f"{p['band']} level. {nu} units, {nl} lessons, about {hrs:,.0f} hours with practice, unit builds and the Part project.")
    out.append("")
    for i, (name, topics) in enumerate(p["units"], 1):
        items = topics.split(" · ")
        out.append(f"- **{p['n']}.{i} {name}** ({len(items)}): {topics}")
    out.append("")
    out.append(f"**Part project:** {p['project'][0]} (about {p['project'][1]} h).")
    out.append("")
    out.append(f"**Emberfall thread:** {p['rpg']}")
    return "\n".join(out)


def full_markdown():
    t = totals()
    out = [
        "# C# Mastery Curriculum: From Zero to Your Own RPG in Unity",
        "",
        f"{t['lessons']:,} lessons in {t['units']} units across {len(PARTS)} Parts, then a {len(CAPSTONE)}-stage capstone that builds "
        f"Emberfall, a big single-player text RPG made in Unity for PC, and {len(ELECTIVES)} electives: about "
        f"{t['grand_total_hours']:,.0f} hours with every exercise and project.",
        "",
        "**The goal.** Learn C# properly, then every major system behind a big RPG, with the depth of a world like "
        "World of Warcraft's but made for one player: stats, classes and a combat round you can read, abilities, "
        "effects and bosses, items, loot and an economy, professions, quests with receipts, dialogue and story, "
        "towns, inns and travel, companions, solo dungeons and raids, the long game, saves and difficulty, a clear "
        "screen for everything, scripting and mods. The systems follow the owner's design bible, summarised in "
        "`docs/EMBERFALL_DESIGN.md`. Parts 1 to 4 teach C# on your phone. From Part 5, Emberfall is a Unity "
        "project on your PC: you practise Unity's way of working on your phone with Sharpen Engine, then build it "
        "for real in the Unity Editor. It's a text game with simple Unity menus and buttons, made for PC, and it "
        "runs offline. The game's rules stay in plain C#, so they're written and tested the same way everywhere.",
        "",
        "Every lesson has eight steps: Concept, Under the hood, Worked examples, Predict, Practice (8-15 auto-checked "
        "exercises in Core, Stretch and Challenge tiers), Debug drill, Quick check, Recap card. About 2 hours each. "
        "Every unit ends with a build (about 4 h) and a mastery test (about 1 h). Every Part ends with a project and "
        "adds to Emberfall, the game you grow through the whole course. Daily spaced-repetition review: 10-15 min.",
        "",
        "This file is generated by `docs/curriculum_generator.py`, which also writes "
        "`src/Sharpen.Core/Learning/Resources/curriculum.json`, the map the app reads.",
        "",
    ]
    for p in PARTS:
        out.append(part_markdown(p))
        out.append("")
    out.append("## The capstone: Emberfall")
    out.append("")
    out.append("A big single-player text RPG for PC, built in Unity from an empty project to a finished starter game, through the "
               "design bible's horizons: a prototype, a vertical slice and a starter game you could release.")
    out.append("")
    for i, (title, scope, hours) in enumerate(CAPSTONE, 1):
        out.append(f"{i}. **{title}** ({hours} h): {scope}")
    out.append("")
    out.append("## Electives")
    out.append("")
    for title, scope, hours in ELECTIVES:
        out.append(f"- **{title}** ({hours} h): {scope}")
    out.append("")
    out.append("## Totals")
    out.append("")
    out.append(
        f"- Lessons: {t['lessons']:,} ({t['lesson_hours']:,.0f} h) · Unit builds and mastery tests: {t['units']} units "
        f"({t['unit_build_hours']:,.0f} h) · Part projects: {t['part_project_hours']:,} h · Capstone: {t['capstone_hours']:,} h "
        f"· Electives: {t['elective_hours']:,} h")
    out.append(f"- Total: {t['grand_total_hours']:,.0f} h; without electives: {t['grand_total_hours'] - t['elective_hours']:,.0f} h")
    out.append("- Targets C# 14 and .NET 10: what Sharpen runs programs on, and the runtime Unity moves to in Unity 7 (in preview "
               "from December 2026; Unity 6 is still on Mono and C# 9). C# 15 and .NET 11 (released 10 Nov 2026) come in unit "
               "14.8, marked where Unity doesn't support them yet.")
    out.append("")
    return "\n".join(out)


def totals():
    nu = sum(part_stats(p)[0] for p in PARTS)
    nl = sum(part_stats(p)[1] for p in PARTS)
    part_hours = sum(part_stats(p)[2] for p in PARTS)
    cap = sum(h for *_, h in CAPSTONE)
    ele = sum(h for *_, h in ELECTIVES)
    return {
        "units": nu, "lessons": nl,
        "lesson_hours": nl * LESSON_HOURS,
        "unit_build_hours": nu * UNIT_BUILD_HOURS,
        "part_project_hours": sum(p["project"][1] for p in PARTS),
        "parts_hours": part_hours, "capstone_hours": cap, "elective_hours": ele,
        "grand_total_hours": part_hours + cap + ele,
    }


def to_json():
    data = {"parts": []}
    for p in PARTS:
        data["parts"].append({
            "number": p["n"], "title": p["title"], "band": p["band"],
            "project": {"title": p["project"][0], "hours": p["project"][1]},
            "rpgThread": p["rpg"],
            "units": [
                {"id": f"{p['n']}.{i}", "title": name,
                 "lessons": [{"id": f"{p['n']}.{i}.{j}", "title": t}
                             for j, t in enumerate(topics.split(" · "), 1)]}
                for i, (name, topics) in enumerate(p["units"], 1)
            ],
        })
    data["capstone"] = [{"stage": i, "title": t, "scope": s, "hours": h}
                        for i, (t, s, h) in enumerate(CAPSTONE, 1)]
    data["electives"] = [{"title": t, "scope": s, "hours": h} for t, s, h in ELECTIVES]
    t = totals()
    data["totals"] = {
        "units": t["units"], "lessons": t["lessons"],
        "lessonHours": t["lesson_hours"], "unitBuildHours": t["unit_build_hours"],
        "partProjectHours": t["part_project_hours"], "partsHours": t["parts_hours"],
        "capstoneHours": t["capstone_hours"], "electiveHours": t["elective_hours"],
        "grandTotalHours": t["grand_total_hours"],
    }
    return data


if __name__ == "__main__":
    cmd = sys.argv[1] if len(sys.argv) > 1 else "stats"
    if cmd == "stats":
        for p in PARTS:
            print(p["n"], p["title"], part_stats(p))
        print(json.dumps(totals(), indent=1))
    elif cmd == "part":
        print(part_markdown(PARTS[int(sys.argv[2]) - 1]))
    elif cmd == "doc":
        with open(sys.argv[2], "w") as f:
            f.write(full_markdown())
    elif cmd == "json":
        with open(sys.argv[2], "w") as f:
            json.dump(to_json(), f, indent=2, ensure_ascii=False)
