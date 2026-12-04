"""Sharpen C# curriculum, from your first line of code to a big single-player RPG: single source of truth.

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
        "n": 2, "title": "Object-oriented programming and the type system", "band": "Intermediate",
        "units": [
            ("Classes and objects", "What OOP solves · Classes as blueprints · Creating objects with new · Fields · Methods on objects · The this keyword · References and null · Target-typed new · Objects in memory: stack and heap"),
            ("Properties", "Why properties · get and set · Auto-properties · Read-only and init-only · The field keyword · Computed properties · Required members · Validation in setters · Partial properties"),
            ("Constructors", "Constructors · Overloaded constructors · Chaining with this · Primary constructors · Object initializers · Static constructors · Deconstruct methods · Choosing how objects get created"),
            ("Encapsulation and access", "Access modifiers · private and public · internal and file-local types · protected and private protected · Information hiding · Immutability · Designing a class's public surface"),
            ("Static members", "Static fields and methods · Static classes · const vs static readonly · Static vs instance · Singletons and their problems · using static"),
            ("Inheritance", "Base and derived classes · The base keyword · Constructors in inheritance · virtual and override · Hiding with new · abstract classes and members · sealed · Covariant return types · The object base class · Inheritance pitfalls"),
            ("Polymorphism", "What polymorphism means · Runtime dispatch · Polymorphic collections · is and as · Downcasting safely · Replacing switch with polymorphism"),
            ("Interfaces", "What interfaces are · Implementing interfaces · Multiple interfaces · Explicit implementation · Default interface methods · Static abstract members · Interfaces vs abstract classes · Common .NET interfaces · Programming to an interface · Interface segregation"),
            ("Records, structs and value semantics", "Value types vs reference types · Structs · readonly structs · Records · Positional records · with expressions · Record structs · Value equality · ref struct basics · Boxing and unboxing · Choosing class, struct or record"),
            ("Equality and comparison", "Reference vs value equality · Overriding Equals and GetHashCode · IEquatable<T> · == and != · IComparable<T> · Overriding ToString · Why hash codes matter"),
            ("Operators and indexers", "Operator overloading · Conversion operators · Indexers · Extension indexers · User-defined checked operators · When not to overload"),
            ("Extension members and partial types", "Extension methods · Extension blocks and members · Partial classes and methods · Nested types · Static local functions · Organising code across files"),
            ("Nullability", "What null is · Nullable value types · Nullable reference types · ?. and ?[] · ?? and ??= · Null-conditional assignment · The ! operator and when not to use it · Nullable attributes · Designing null-safe APIs"),
            ("Generics", "Why generics · Generic classes · Generic methods · Constraints · Multiple type parameters · Generic interfaces · Covariance and contravariance · default values · Generic math · Generic attributes · Generic pitfalls"),
            ("Pattern matching mastery", "Type patterns · Constant and relational patterns · and, or, not · Property patterns · Extended property patterns · Positional patterns · List patterns · var and discard patterns · Exhaustiveness · Patterns in real code"),
            ("Union types and closed hierarchies", "The problem unions solve · Declaring union types · Exhaustive switches over unions · Closed hierarchies · Modelling results and errors · Unions vs inheritance vs enums"),
            ("SOLID and object design", "Single responsibility · Open/closed · Liskov substitution · Interface segregation · Dependency inversion · Composition over inheritance · Tell, don't ask · Refactoring a messy class"),
        ],
        "project": ("Character creator and arena duel: three classes, each with its own resource", 30),
        "rpg": "Model races, classes, stats, abilities and items as classes, records and unions: every class with a fantasy, a resource and a weakness.",
    },
    {
        "n": 3, "title": "Collections, LINQ and functional C#", "band": "Intermediate",
        "units": [
            ("Lists", "List<T> basics · Adding, inserting, removing · Contains, Find, IndexOf · Sorting with comparisons · Capacity and performance · Changing a list while looping · Read-only views · List vs array"),
            ("Dictionaries and sets", "Dictionary<TKey, TValue> · TryGetValue and safe lookups · Counting and grouping with dictionaries · HashSet<T> · Set operations · SortedDictionary and SortedSet · Custom keys and comparers · Lookup tables in practice · How hashing performs"),
            ("Other collections", "Queue<T> · Stack<T> · PriorityQueue · LinkedList<T> · Immutable collections · Frozen collections · ObservableCollection · Choosing a collection"),
            ("Collection interfaces and iterators", "IEnumerable<T> · ICollection<T> and IList<T> · Read-only interfaces · yield return · Lazy sequences · Custom iterators · Collection expression arguments · Spread elements"),
            ("Delegates", "What a delegate is · Declaring delegates · Func and Action · Predicate · Multicast delegates · Delegates as parameters · Callbacks"),
            ("Lambdas and closures", "Lambda expressions · Parameter modifiers and defaults · Closures and captured variables · Static lambdas · Method groups · Natural lambda types · Closure gotchas"),
            ("Events", "Events and the observer pattern · Declaring events · EventHandler and EventArgs · Subscribing and unsubscribing · Event memory leaks · Custom event accessors · Events in UI apps"),
            ("LINQ fundamentals", "What LINQ is · Method syntax vs query syntax · Where · Select · OrderBy and ThenBy · First, Single, Last and OrDefault · Any, All, Contains · Count, Sum, Min, Max, Average · Take, Skip and their While forms · Deferred vs immediate execution"),
            ("LINQ in depth", "SelectMany · GroupBy · Join and GroupJoin · Left joins · Distinct, DistinctBy and set operators · Zip and Chunk · Aggregate · ToDictionary and ToLookup · Index, CountBy and AggregateBy · Writing your own operators · LINQ performance traps"),
            ("Functional programming in C#", "Pure functions · Immutability in practice · Higher-order functions · Function composition · Pipelines · Option and Result types · Expression trees · When functional style helps"),
        ],
        "project": ("The master tables: zones, people, quests, items, foes, lore and promises, searchable with LINQ", 25),
        "rpg": "Keep Emberfall's content in master tables with IDs that tell the truth, and search, filter, sort and group them with LINQ.",
    },
    {
        "n": 4, "title": "Errors, testing, files and serialization", "band": "Intermediate",
        "units": [
            ("Exceptions", "What exceptions are · try and catch · finally · The exception hierarchy · Throwing exceptions · Custom exceptions · Exception filters with when · Rethrowing correctly · Reading stack traces · Exceptions vs return codes"),
            ("Error handling design", "Fail fast · Argument validation helpers · Guard clauses at scale · The Result pattern · Errors as union types · Global exception handling · User-friendly error messages"),
            ("Debugging like a pro", "The debugging mindset · Conditional breakpoints · Call stack and locals · Watch expressions · Breaking on exceptions · Logging to debug · Debug and Trace · Bisecting a bug"),
            ("Unit testing", "Why tests · xUnit basics · Arrange, act, assert · Naming tests · Facts and theories · Testing exceptions · Setup and teardown · Assertion libraries · Code coverage · What to test · Testing through public APIs"),
            ("Test doubles and TDD", "Dependencies and testability · Fakes, stubs and mocks · Mocking libraries · Testing time and randomness · Test-driven development · Red, green, refactor · Integration tests · Snapshot tests"),
            ("IDisposable and resources", "Managed vs unmanaged resources · IDisposable · using statements and declarations · The dispose pattern · IAsyncDisposable · Finalizers"),
            ("Files and folders", "The File class · Directory and DirectoryInfo · Path · Reading text files · Writing text files · Streams · StreamReader and StreamWriter · Binary files · Watching for file changes"),
            ("Serialization", "What serialization is · JSON basics · System.Text.Json · Naming and options · Custom converters · Source-generated JSON · JsonNode and JsonDocument · XML · CSV files · Saving app settings"),
            ("Configuration and logging", "appsettings.json · Environment variables · The options pattern · Keeping secrets out of code · ILogger · Log levels and structured logging · Logging providers"),
        ],
        "project": ("Saves you can trust: named saves, rotating autosaves and backups, fully tested", 25),
        "rpg": "Save games as JSON with versions and backups, load game content from files, and cover the combat formulas with tests.",
    },
    {
        "n": 5, "title": "Game programming fundamentals", "band": "Intermediate",
        "units": [
            ("The game loop", "Turns, ticks and frames · The classic game loop · Fixed time steps · Delta time · Pausing and time scale · Turn-based loops · Separating simulation from display · Measuring game time"),
            ("Game state and state machines", "Why games need states · Finite state machines · States as classes · Transitions and guards · Hierarchical state machines · State stacks for menus · Saving a state machine · Debugging state"),
            ("Commands and text parsing", "Reading commands · Tokenising input · Verbs and nouns · Synonyms and abbreviations · Ambiguity and disambiguation · The command pattern · Undo and replays · Help and error messages · Suggesting commands · Menus and commands together · A parser you can extend"),
            ("Text on the screen", "Text wrapping · Padding and columns · Tables and boxes · ASCII maps · Health bars and gauges · The state line · Menus and choices · Colour with meaning · Pacing text for drama"),
            ("Pages with Sharpen UI", "Your first page · Text, titles and colour · Buttons and actions · Moving between pages · A status strip on every page · Bars, tables and panels · Columns and tabs · Drawing maps and pictures · Text boxes and settings · A page is a function of state · Testing pages · Organising a game's pages"),
            ("Randomness and probability", "Random and seeds · Generators per system · Dice notation · Probability basics · Expected value · Weighted random choice · Shuffling · Distributions and bell curves · Bad-luck protection · Testing random code"),
            ("Game maths", "Integers and floats in games · Grids and coordinates · Manhattan, Chebyshev and Euclidean distance · Vectors · Direction and normalising · Angles and facing · Interpolation and easing · Growth curves · Clamping and remapping"),
            ("Events and messaging", "Why systems need to talk · C# events in games · An event bus · Queued and deferred events · Event ordering · Avoiding event spaghetti · Observers for achievements and stats"),
            ("Data-driven design", "Hard-coded vs data-driven · Content as JSON · A template for every kind of content · IDs that tell the truth · References between content · Loading and validating content · One source of truth · A status on every row · Hot reload · Modding basics"),
            ("Entity component systems", "The limits of inheritance trees · Composition with components · Entities as IDs · Systems that process components · Queries · Storage and performance · Events in an ECS · When an ECS is worth it"),
        ],
        "project": ("A roguelike with pages: procedural floors, monsters, a character page and an iron mode", 30),
        "rpg": "Build Emberfall's engine core: a turn loop, an event bus, content loaded from JSON with IDs that tell the truth, menus and commands together, and its first pages.",
    },
    {
        "n": 6, "title": "RPG systems: characters and combat", "band": "Intermediate",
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
        "n": 7, "title": "RPG systems: items, worlds and stories", "band": "Intermediate",
        "units": [
            ("Items and inventory", "Item definitions vs item instances · Stacking · Slots and bags · Weight and capacity · Equipment slots · Durability · Bind rules · Salvage: nothing is worthless · Sorting and searching inventories"),
            ("Item design", "Rarity tiers · The item budget formula · Spending a budget on stats · Slot weights · Upgrades that feel right · The coverage grid · Generated names that sound written · Flavour text · Set bonuses"),
            ("Loot", "Loot tables · Loot that makes sense · Rarity rolls · Weighted and nested tables · Random affixes · Quest drops with a pity timer · Bad-luck protection · The first-kill bonus · Duplicates as refunds · Simulating drop rates"),
            ("Economy", "Currencies · Secondary currencies · Vendors and prices · Price anchors · Faucets and sinks · The gold ledger per level band · Vendor purses · Training, repairs and mounts as sinks · Simulating three play styles"),
            ("Crafting and professions", "Gathering nodes · Rare nodes and events · Recipes · Recipes as loot and rewards · Experimenting to learn recipes · Skill-ups · Quality tiers · Crafting chains · Profession quests"),
            ("Worlds and maps", "Rooms and exits · Compass words you can trust · First visits and return visits · Zones and level bands · Continents and regions · Maps as graphs · Tile maps · Maps from the map maker · Doors, keys and locks · A map revealed by exploring · Persistent world state"),
            ("Travel and mounts", "Travel layers · Roads and road events · Caravans, ferries and flight paths · Waystones and unlocking travel · Going home · Mounts with temperaments · Terrain and travel time"),
            ("Time, weather and the calendar", "A world clock · Day and night · Weather tables with teeth · Seasons · A calendar of festivals · World events announced by rumour"),
            ("Pathfinding", "Graphs and grids · Breadth-first search · Dijkstra's algorithm · A* · Heuristics · Smoothing paths · Navigation meshes · Pathfinding for many units"),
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
        "n": 8, "title": "Async, concurrency and parallelism", "band": "Advanced",
        "units": [
            ("Why async", "Blocking vs non-blocking · Threads and the thread pool · CPU-bound vs I/O-bound · The limits of synchronous code · The UI thread · A mental model for async"),
            ("Tasks and async/await", "Task and Task<T> · async and await · Async all the way · Returning values · Why to avoid async void · Exceptions in async code · Task.WhenAll · Task.WhenAny · Delays and timeouts · ValueTask · ConfigureAwait"),
            ("Cancellation and progress", "CancellationToken · Cancelling tasks · Timeouts with CancellationTokenSource · Linked tokens · IProgress<T> · Graceful shutdown"),
            ("Async streams and channels", "IAsyncEnumerable · await foreach · Channels · Producer/consumer · Backpressure · Pipelines"),
            ("Parallel programming", "Parallel.For and ForEach · Parallel.ForEachAsync · PLINQ · Partitioning work · Measuring speed-up · When parallel is slower · Data vs task parallelism"),
            ("Thread safety", "Race conditions · lock and the Lock type · Interlocked · Monitor · SemaphoreSlim · ReaderWriterLockSlim · Concurrent collections · Immutable data for safety · Deadlocks · Thread-local storage"),
            ("Timers and background work", "Timers · PeriodicTimer · Background services · Scheduling jobs · A world tick on a background thread"),
        ],
        "project": ("A living world: hundreds of NPCs acting on their own, safely and in parallel", 25),
        "rpg": "Run Emberfall's world clock on a steady background tick, with NPC schedules, respawns and world events acting concurrently.",
    },
    {
        "n": 9, "title": "Data and databases", "band": "Advanced",
        "units": [
            ("Relational databases", "Tables, rows and columns · Primary and foreign keys · One-to-many and many-to-many · Normalization · Indexes · Transactions and ACID"),
            ("SQL", "SELECT and WHERE · ORDER BY and LIMIT · INSERT, UPDATE, DELETE · Aggregates and GROUP BY · HAVING · INNER JOIN · LEFT JOIN · Subqueries · Views · Constraints · Reading query plans · SQL injection and parameters"),
            ("SQLite in C#", "SQLite on Android and desktop · Microsoft.Data.Sqlite · Connections and commands · Parameters · Data readers · Transactions · Migrations by hand"),
            ("Dapper", "What a micro-ORM is · Querying with Dapper · Mapping results · Multi-mapping · Dapper vs EF Core"),
            ("Entity Framework Core basics", "What an ORM is · DbContext and DbSet · Entities and conventions · Attributes and the Fluent API · Migrations · Querying with LINQ · Add, update, delete · Change tracking and SaveChanges · Loading related data · No-tracking queries"),
            ("EF Core in depth", "One-to-many relationships · Many-to-many · Owned types and value objects · Complex types · Inheritance mapping · Concurrency tokens · Global query filters · Raw SQL · Performance and N+1 queries · Interceptors"),
            ("Game data design", "Schemas for characters and save games · Item instances and ownership · Quest and world state · The master tables in a database · Seeding game content · Saving often without slowing the game"),
            ("Save systems", "Save slots and named saves · Autosaves at the right moments · Rotating autosaves · Chapter bookmarks · Iron mode as a separate save · Save versions and migrations · Backups you can restore · A chronicle the player can read"),
        ],
        "project": ("A save-game database: characters, inventories, world state, quest progress and a readable chronicle", 30),
        "rpg": "Store Emberfall's saves and content in SQLite, with versioned saves that upgrade themselves.",
    },
    {
        "n": 10, "title": "Architecture, patterns and tooling", "band": "Advanced",
        "units": [
            ("Clean code", "Meaningful names · Small functions · Comments that help · Formatting · Code smells · Refactoring safely · DRY, KISS, YAGNI · Reviewing code"),
            ("Creational patterns", "What design patterns are · Factory method · Abstract factory · Builder · Prototype · Singleton, and DI instead"),
            ("Structural patterns", "Adapter · Decorator · Facade · Composite · Proxy · Bridge"),
            ("Behavioural patterns", "Strategy · Observer · Command · State · Template method · Chain of responsibility · Mediator · Iterator · Visitor"),
            ("Game programming patterns", "Update method · Component · Type object · Flyweight · Object pool · Spatial partition · Dirty flag · Double buffer · Service locator"),
            ("Dependency injection", "Coupling and why DI helps · Constructor injection · Lifetimes: transient, scoped, singleton · Microsoft.Extensions.DependencyInjection · Registering services · Keyed services · The generic host · Captive dependencies · Testing with DI"),
            ("Engine and game architecture", "Engines, frameworks and games · Layers in a game · Simulation vs presentation · Modules and plugins · Scripting layers · Architecture for testability · Choosing an architecture"),
            ("Projects, packages and tooling", "Solutions and projects · Class libraries · Project references · NuGet packages · Versioning · The dotnet CLI · Analyzers and .editorconfig · Directory.Build.props"),
            ("Git and version control", "Why version control · Commits · Branches · Merging and conflicts · Remotes and GitHub · Pull requests · Good commit messages · Git from your phone"),
        ],
        "project": ("Turn your RPG into a reusable engine with content as data", 30),
        "rpg": "Split Emberfall into Engine, Content, Game and Tools projects with dependency injection.",
    },
    {
        "n": 11, "title": "Big worlds and living simulations", "band": "Professional",
        "units": [
            ("World simulation at scale", "Simulating thousands of entities · Spatial grids · Quadtrees · Update rates and level of detail · Simulating what the player can't see · Tick budgets · Time skips and fast-forwarding"),
            ("Streaming a large world", "Chunks and regions · Loading and unloading zones · Seamless travel · Memory budgets and caching · Saving a world in pieces"),
            ("Living worlds", "NPC needs and goals · Daily schedules at scale · Ecosystems and spawning · Factions at war · Dynamic world events · Rumours that spread · Consequences that last"),
            ("Companions and the company", "Recruiting companions · Doctrine: stances and priorities · Orders in a fight · Downed and rescued · Loyalty earned by witnessed choices · Companions who disagree · Camp conversations and banter · Personal questlines · Leaving, returning and goodbyes"),
            ("Dungeons and solo raids", "Dungeon structure: spine and wings · Trash that teaches · Bosses as company problems · Failure as a scene · Places that change after victory · Raids saved between wings · Attunement through the story · Hard modes and affixes · Marks: a visible end to farming"),
            ("Scripting and modding", "Why games embed scripts · Tokenising a script language · Parsing into a syntax tree · Writing an interpreter · Exposing game objects to scripts · Sandboxing scripts · Loading mods · Load order and conflicts"),
            ("The long game", "Endgame pillars · Collections and curators · Achievements at scale · Oaths and burdens · New Game+ · Alts and a shared legacy · Retirement and an epilogue from deeds"),
            ("Housing and pets", "A home that grows · Storage and workshops · Trophies with stories · Visitors · Pets with behaviours · A stable of mounts"),
            ("Tools and content pipelines", "Tools for designers · A text-based quest editor · Validating content automatically · Checking templates and IDs · Content in version control · Localising a large game"),
        ],
        "project": ("A living region: a town that runs itself, a companion company, a solo dungeon and your first mod", 50),
        "rpg": "Grow Emberfall into a large living world: streamed regions, simulated towns, a companion company, dungeons and solo raids, the long game and scriptable content.",
    },
    {
        "n": 12, "title": "Interfaces, polish and release", "band": "Professional",
        "units": [
            ("The cockpit", "The permanent cockpit · The status strip · The scene panel and exits · Actions: context first · The journal and what changed · The character sheet · The codex and unread markers · The map · The log and the recap on loading"),
            ("Pages in depth", "Designing a game's pages · Layouts for phone and PC · Reusable page parts · Dialogs and confirmations · Long lists · Keyboard and touch · Themes and colours with meaning"),
            ("Accessibility and settings", "Text size and contrast · Screen readers and reading order · Reading speed and auto-scroll · Content warnings and gentler prose · Remembering player settings · Help that lives in the game"),
            ("Balancing and playtesting", "Balance passes with names · Time to kill from fight logs · The income pass · Death maps · The receipt pass · The prose pass · The five playtests · Play statistics on the device · Feedback triage and the balance diary"),
            ("Sharing your game", "Exporting a game from Sharpen · Release builds and trimming · Updates that keep old saves working · Publishing on itch.io · Versions and changelogs"),
        ],
        "project": ("Ship a finished, polished text RPG with pages, settings and saves you can trust", 40),
        "rpg": "Give Emberfall its cockpit and pages, accessibility settings, named balance passes and playtests, and package it to share.",
    },
    {
        "n": 13, "title": "Advanced C# and performance", "band": "Professional",
        "units": [
            ("How .NET runs your code", "The CLR · IL and the JIT · Tiered compilation · Native AOT · Assemblies and metadata · Type loading · Trimming · CoreCLR and Mono on Android"),
            ("Memory and the garbage collector", "Stack vs heap revisited · Generations · The large object heap · Allocations and GC pressure · Weak references · Managed memory leaks · Diagnosing memory · GC settings and pauses"),
            ("High-performance C#", "Span<T> · ReadOnlySpan<T> · Memory<T> · stackalloc · ref returns and ref locals · ref fields and scoped · ref struct interfaces · ArrayPool and object pooling · Inline arrays · SearchValues · UTF-8 and string performance"),
            ("Benchmarking and profiling", "BenchmarkDotNet · Measuring allocations · Profilers · dotnet-counters and dotnet-trace · An optimisation workflow"),
            ("Reflection and attributes", "Reflection basics · Reading types and members · Invoking members dynamically · Attributes · Custom attributes · Caller info attributes · dynamic and the DLR · Reflection costs and AOT"),
            ("Metaprogramming", "Source generators · Incremental generators · Roslyn analyzers · Code fixes · Interceptors · Generating content loaders"),
            ("Unsafe code and interop", "Pointers and unsafe code · The new memory-safety model · fixed and pinning · Function pointers · P/Invoke · Marshalling · Native libraries on Android"),
        ],
        "project": ("Make your world simulation ten times faster and generate its content loaders", 30),
        "rpg": "Profile Emberfall's world tick, cut its allocations, and generate its content loaders.",
    },
    {
        "n": 14, "title": "Algorithms, design and the craft", "band": "Professional",
        "units": [
            ("Algorithmic thinking", "Big-O notation · Time vs space · Analysing loops · Best, average and worst case · Amortised cost · Choosing data structures · Problem-solving patterns"),
            ("Data structures from scratch", "Dynamic arrays · Linked lists · Stacks and queues · Hash tables · Binary trees · Binary search trees · Heaps · Tries · Graphs · Disjoint sets"),
            ("Algorithms", "Linear and binary search · Simple sorts · Merge sort · Quicksort · Two pointers and sliding window · Backtracking · Breadth-first search · Depth-first search · Dijkstra's shortest path · Greedy algorithms · Dynamic programming · Dynamic programming practice"),
            ("Game design for programmers", "What makes games fun · Pillars as tie-breakers · The three core loops · Player motivation · Scope and horizons · Cut lines and risks · Difficulty and fairness · Writing a game design document"),
            ("Robust saves and safe data", "Validating loaded data · Checksums and hashing · Recovering corrupted saves · Encrypting save files · Loading mods safely"),
            ("Working in game development", "Reading documentation · Asking good questions · Estimating work · Writing specs · Code review · How game teams work · Keeping up with C# and .NET"),
        ],
        "project": ("An algorithm set and a balanced class roster, proven by simulation", 40),
        "rpg": "Balance Emberfall's classes and economy with simulations, and make its saves impossible to lose.",
    },
]

CAPSTONE = [
    ("Design bible", "pillars, the promise, the world bible, the master tables and the promise ledger", 15),
    ("Prototype", "one fight and one conversation, playable in ten minutes", 15),
    ("Engine core", "turn loop, entities and components, events, content from JSON, menus and commands", 30),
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
    ("Interface", "the cockpit and every page, with accessibility settings", 30),
    ("Saves and difficulty", "autosaves, named saves, chapters, iron mode and difficulty settings", 20),
    ("The long game", "collections, achievements, housing, New Game+ and alts", 30),
    ("Scripting and mods", "a quest scripting language and mod support", 30),
    ("Starter game", "levels 1 to 20, four or five zones and a raid finale, balanced by the named passes", 40),
    ("Polish and release", "a big world that runs smoothly on a phone, exporting, and updates that keep saves", 20),
]

ELECTIVES = [
    ("Android apps with .NET MAUI", "XAML, data binding and MVVM; Emberfall as its own Android app (needs a PC)", 40),
    ("Godot with C#", "scenes, nodes and signals; a 2D front end for Emberfall", 60),
    ("Unity scripting", "MonoBehaviours, coroutines, prefabs, ScriptableObjects and scenes, practised with Sharpen Engine; how big studios structure RPGs", 60),
    ("MonoGame", "sprites, tile maps and cameras, written from the ground up", 40),
    ("3D maths for games", "vectors, matrices, quaternions and transforms", 40),
    ("Graphics and shaders", "the rendering pipeline, lighting and shader basics", 40),
    ("Advanced game AI", "Monte Carlo tree search, influence maps and opponents that adapt", 30),
    ("Game audio", "sound effects, music and audio events", 20),
    ("Publishing games", "Steam, itch.io and Google Play, store pages and updates", 20),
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
        "# C# Mastery Curriculum: From Zero to Your Own RPG",
        "",
        f"{t['lessons']:,} lessons in {t['units']} units across {len(PARTS)} Parts, then a {len(CAPSTONE)}-stage capstone that builds "
        f"Emberfall, a big single-player text RPG, and {len(ELECTIVES)} electives: about "
        f"{t['grand_total_hours']:,.0f} hours with every exercise and project.",
        "",
        "**The goal.** Learn C# properly, then every major system behind a big RPG, with the depth of a world like "
        "World of Warcraft's but made for one player: stats, classes and a combat round you can read, abilities, "
        "effects and bosses, items, loot and an economy, professions, quests with receipts, dialogue and story, "
        "towns, inns and travel, companions, solo dungeons and raids, the long game, saves and difficulty, pages "
        "for every screen, scripting and mods. The systems follow the owner's design bible, summarised in "
        "`docs/EMBERFALL_DESIGN.md`. Everything is built as text and pages, so it all runs on your phone, and it all "
        "runs offline. Graphics engines need a computer, so they're electives.",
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
    out.append("A big single-player text RPG, built from an empty project to a finished starter game, through the "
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
    out.append("- Targets C# 15 / .NET 11 (released 10 Nov 2026). The app currently runs programs on .NET 10.")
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
