"""Sharpen C# curriculum, from your first line of code to an online RPG world: single source of truth.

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
            ("Welcome to programming", "What a program is · How C# becomes a running app: compiler, IL, runtime · Tour of the editor · Your first program · Reading error messages without panic · How to practise and use the review deck"),
            ("Syntax basics", "Statements and semicolons · Blocks and braces · Comments and XML doc comments · Top-level statements vs Main · Namespaces and using directives · Global and implicit usings · Naming rules and conventions · Code style and formatting"),
            ("Variables and types", "What a variable is · Declaring and assigning · int, long, short, byte · double, float and decimal · Choosing a number type · bool · char and Unicode · string basics · var and type inference · const and literals: digit separators, hex, binary"),
            ("Operators and expressions", "Arithmetic operators · Integer division and remainder · Operator precedence · Compound assignment · Increment and decrement · Comparison operators · Logical operators and short-circuiting · Bitwise and shift operators · The Math class"),
            ("Conversions", "Implicit conversions · Explicit casts and data loss · Parse and TryParse · The Convert class · Overflow, checked and unchecked · Floating-point precision traps · Rounding and MidpointRounding"),
            ("Console input and output", "Write and WriteLine · Reading input with ReadLine · String interpolation · Format strings for numbers and dates · Alignment and composite formatting · Escape sequences and verbatim strings · Raw string literals"),
            ("Making decisions", "if and else · else if chains · Nested conditions · The conditional operator ?: · switch statements · switch expressions · First look at pattern matching · Guard clauses and early returns · Boolean logic and truth tables"),
            ("Loops", "while · do-while · for · foreach · break and continue · Nested loops · Labeled break and continue · Avoiding infinite loops · Loop patterns: count, sum, search"),
            ("Methods", "Why methods exist · Declaring and calling methods · Parameters and arguments · Return values · void methods · Overloading · Optional and named arguments · Expression-bodied methods · Local functions · Scope and lifetime · ref, out and in · params and params collections"),
            ("Recursion", "Thinking recursively · Base case and recursive case · The call stack · Stack overflow · Recursion vs loops · Classic problems: factorial, Fibonacci, folder trees"),
            ("Arrays", "Creating arrays · Indexing and bounds · Looping through arrays · Sort, Reverse and IndexOf · Indices and ranges: ^ and .. · Multidimensional arrays · Jagged arrays · Collection expressions · Copying arrays and reference behaviour"),
            ("Strings in depth", "Strings are immutable · Common string methods · Searching and replacing · Splitting and joining · Trimming and padding · Comparing strings and StringComparison · Culture and case · StringBuilder · char methods · String performance basics · Text encoding and UTF-8"),
            ("Dates and times", "DateTime · DateOnly and TimeOnly · TimeSpan · DateTimeOffset · Time zones and TimeZoneInfo · Parsing and formatting dates · TimeProvider for testable time · Common date bugs"),
            ("Enums and tuples", "Enums · Converting and parsing enums · Flags enums · Tuples · Named tuple elements · Deconstruction · Tuples vs your own types"),
            ("Problem solving", "Breaking problems down · Pseudocode · Tracing code by hand · Rubber-duck debugging · Breakpoints · Stepping and watching variables · Writing readable code · Common beginner mistakes"),
        ],
        "project": ("The Lost Cave: a text adventure with rooms, items and a score", 25),
        "rpg": "Sketch Emberfall on paper: the world, the classes, the first zone and the core loop.",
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
        "project": ("Character creator and arena battle simulator", 30),
        "rpg": "Model characters, races, classes, stats, abilities and items as classes, records and unions.",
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
        "project": ("Item database with searchable loot tables", 25),
        "rpg": "Inventories, bestiaries and loot tables: search, filter, sort and group them with LINQ.",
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
        "project": ("Save, load and autosave for your adventure, fully tested", 25),
        "rpg": "Save games as JSON, load game content from files, and cover the combat rules with tests.",
    },
    {
        "n": 5, "title": "Game programming fundamentals", "band": "Intermediate",
        "units": [
            ("The game loop", "Turns, ticks and frames · The classic game loop · Fixed time steps · Delta time · Pausing and time scale · Turn-based loops · Separating simulation from display · Measuring game time"),
            ("Game state and state machines", "Why games need states · Finite state machines · States as classes · Transitions and guards · Hierarchical state machines · State stacks for menus · Saving a state machine · Debugging state"),
            ("Commands and text parsing", "Reading commands · Tokenising input · Verbs and nouns · Synonyms and abbreviations · Ambiguity and disambiguation · The command pattern · Undo and replays · Help and error messages · A parser you can extend"),
            ("Text presentation", "Text wrapping · Padding and columns · Tables and boxes · ASCII maps · Health bars and gauges · Menus and choices · Pacing text for drama"),
            ("Randomness and probability", "Random and seeds · Generators per system · Dice notation · Probability basics · Expected value · Weighted random choice · Shuffling · Distributions and bell curves · Bad-luck protection · Testing random code"),
            ("Game maths", "Integers and floats in games · Grids and coordinates · Manhattan, Chebyshev and Euclidean distance · Vectors · Direction and normalising · Angles and facing · Interpolation and easing · Growth curves · Clamping and remapping"),
            ("Events and messaging", "Why systems need to talk · C# events in games · An event bus · Queued and deferred events · Event ordering · Avoiding event spaghetti · Observers for achievements and stats"),
            ("Data-driven design", "Hard-coded vs data-driven · Content as JSON · Loading and validating content · IDs and references between content · Templates and instances · Hot reload · Modding basics · Content tools"),
            ("Entity component systems", "The limits of inheritance trees · Composition with components · Entities as IDs · Systems that process components · Queries · Storage and performance · Events in an ECS · When an ECS is worth it"),
        ],
        "project": ("A roguelike in the console: procedural floors, monsters and permadeath", 30),
        "rpg": "Build Emberfall's engine core: a tick loop, an event bus, content loaded from JSON and a command parser.",
    },
    {
        "n": 6, "title": "RPG systems: characters and combat", "band": "Intermediate",
        "units": [
            ("Attributes and stats", "Primary and secondary stats · Derived stats · Stat blocks as types · Base, bonus and final values · Recalculating efficiently · Caps and floors · Showing stats to players"),
            ("Modifiers and buffs", "Flat and percentage modifiers · Order of operations · Stacking rules · Durations and ticks · Sources and removal · Auras · Diminishing returns · A modifier pipeline"),
            ("Levels and progression", "Experience points · XP curves · Level-up rewards · Classes and roles · Talent trees · Skill points and respecs · Power curves and pacing · Horizontal vs vertical progression"),
            ("Combat foundations", "Turn order and initiative · Hit chance · Damage formulas · Armour and mitigation · Critical hits · Dodge, parry and block · Damage types and resistances · Combat logs · Simulating thousands of fights"),
            ("Abilities and resources", "Abilities as data · Mana, energy and rage · Cooldowns and the global cooldown · Cast times and interrupts · Targeting rules · Area effects · Healing and overhealing · Scripted abilities"),
            ("Status effects", "Damage and healing over time · Stuns, roots and silences · Stacking and refreshing effects · Immunities · Dispels and cleanses · Effect timelines"),
            ("Enemies and encounters", "Designing enemies · Spawning and respawning · Threat and aggro tables · Tanks, healers and damage dealers · Boss phases and mechanics · Enrage timers · Balancing encounters"),
            ("Real-time combat", "From turns to ticks · Swing timers · Range and positioning · Line of sight on grids · Resolving combat on a server · Combat inside an MMO tick"),
        ],
        "project": ("A party-based dungeon battler with four classes and a boss", 35),
        "rpg": "Give Emberfall its races, classes, talents, abilities and a combat system that runs on the tick.",
    },
    {
        "n": 7, "title": "RPG systems: items, worlds and stories", "band": "Intermediate",
        "units": [
            ("Items and inventory", "Item definitions vs item instances · Stacking · Slots and bags · Weight and capacity · Equipment slots · Item stats and affixes · Durability · Unique and bound items · Sorting and searching inventories"),
            ("Loot", "Loot tables · Rarity tiers · Weighted and nested tables · Random affixes · Guaranteed and pity drops · Group loot rules · Simulating drop rates"),
            ("Crafting and professions", "Recipes · Gathering nodes · Skill-ups · Crafting chains · Quality and random outcomes · Professions as progression"),
            ("Economy", "Currencies · Vendors and prices · Sources and sinks · Inflation · Player trading · Auction houses · Simulating an economy"),
            ("Worlds and maps", "Rooms and exits · Zones and regions · Maps as graphs · Tile maps · Doors, keys and locks · Spawn points · Persistent world state · Day, night and weather"),
            ("Pathfinding", "Graphs and grids · Breadth-first search · Dijkstra's algorithm · A* · Heuristics · Smoothing paths · Navigation meshes · Pathfinding for many units"),
            ("NPCs and AI", "What game AI is · State machine AI · Behaviour trees · Utility AI · Goal-oriented action planning · Perception and memory · Group behaviour · Schedules and routines · Fun over perfect"),
            ("Quests", "How quests are built · Objectives and tracking · Chains and prerequisites · Flags and world state · Rewards · The quest log · Kill, collect and escort quests · Dynamic quests"),
            ("Dialogue and narrative", "Dialogue trees · Conditions and consequences · Variables in dialogue · Branching stories · Writing formats and tools · Barks and ambient text · Localisation"),
            ("Factions, reputation and achievements", "Factions · Reputation levels · Achievements · Statistics and tracking · Titles and collections"),
            ("Procedural generation", "Seeds and reproducibility · Rooms-and-corridors dungeons · Binary space partitioning · Cellular automata caves · Noise for terrain · Name generators · Procedural quests · Keeping generated content fun"),
        ],
        "project": ("A complete single-player text RPG: a region, quests, loot, crafting and a final boss", 60),
        "rpg": "Fill Emberfall's first zone: items, loot, vendors, NPCs with AI, quests, dialogue and a dungeon.",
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
            ("Timers and background work", "Timers · PeriodicTimer · Background services · Scheduling jobs · A server tick on a background thread"),
        ],
        "project": ("A living world: hundreds of NPCs acting on their own, safely and in parallel", 25),
        "rpg": "Run Emberfall's world on a steady background tick, with NPCs, respawns and timers acting concurrently.",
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
            ("Game data design", "Schemas for accounts and characters · Item instances and ownership · Quest and world state · Audit logs and rollbacks · Seeding game content · Saving often without slowing the game · Backups and recovery"),
        ],
        "project": ("A character database: accounts, characters, inventories and quest progress", 30),
        "rpg": "Move Emberfall's accounts, characters and items into a real database, with every item traceable.",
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
        "rpg": "Split Emberfall into Engine, Content, Server and Client projects with dependency injection.",
    },
    {
        "n": 11, "title": "Networking and multiplayer", "band": "Professional",
        "units": [
            ("How networks work", "IP addresses and ports · TCP vs UDP · Latency, jitter and packet loss · Bandwidth · Client-server vs peer-to-peer · Firewalls and NAT"),
            ("Sockets in C#", "Sockets and TcpListener · TcpClient · Streams over a network · Framing messages · Async socket servers · Thousands of connections · UDP sockets · Disconnects and timeouts"),
            ("Protocols and serialization", "Designing a protocol · Text vs binary · Binary serialization · MessagePack and Protocol Buffers · Versioning messages · Compression · Validating everything"),
            ("Building a MUD server", "What a MUD is · Telnet basics · Sessions and logins · Rooms shared by players · Broadcasting and chat · Commands on a server · Saving players · A tick-based shared world"),
            ("Real-time multiplayer", "Server authority · Ticks and snapshots · Client-side prediction · Server reconciliation · Entity interpolation · Lag compensation · Bandwidth budgets · Testing with simulated lag"),
            ("Web services for games", "HTTP and JSON APIs · ASP.NET Core minimal APIs · Accounts and sign-in · JWT tokens · Rate limiting · Leaderboards and stats · OpenAPI documentation"),
            ("Real-time services", "WebSockets · SignalR hubs · Groups and channels · Scaling SignalR · gRPC between servers"),
            ("Social systems", "Chat channels · Friends and ignore lists · Parties · Guilds and ranks · In-game mail · Moderation and reports"),
            ("Game clients", "A console client · A Blazor web client · An Android client with .NET MAUI · Sharing code between client and server · Reconnecting gracefully"),
        ],
        "project": ("A multiplayer MUD: accounts, shared rooms, combat and chat", 50),
        "rpg": "Put Emberfall online: a server, a protocol, accounts, parties and chat, with clients for phone and web.",
    },
    {
        "n": 12, "title": "MMO architecture and live games", "band": "Professional",
        "units": [
            ("How MMOs are built", "The parts of an MMO · Login, world and zone servers · Gateways and proxies · Stateful and stateless services · What scale costs"),
            ("World simulation at scale", "Simulating thousands of entities · Spatial grids · Quadtrees · Interest management · Area-of-interest updates · Update rates and level of detail · Tick budgets"),
            ("Zones, shards and instances", "Splitting a world into zones · Seamless worlds vs loading zones · Dungeon instances · Realms and shards · Phasing · Moving players between servers · Load balancing"),
            ("Persistence at scale", "Saving without stopping the world · Write-behind and snapshots · Caching with Redis · Splitting databases · Item duplication and transactions · Recovering from crashes"),
            ("Matchmaking and groups", "Group finders · Matchmaking algorithms · Queues and fairness · Raid lockouts · PvP brackets and Elo ratings"),
            ("Security and anti-cheat", "Never trust the client · Validating every action · Speed and teleport hacks · Bots and automation · Economy exploits · Account security · Logging for investigations"),
            ("Running a live game", "Load testing with bots · Soak tests · Metrics, logs and traces · Health checks and alerts · Live configuration and feature flags · Patches and hotfixes · Handling incidents"),
            ("Deploying game servers", "Docker containers · Orchestrating servers · Cloud hosting · CI/CD for servers · Database migrations in production · Scaling up and down"),
            ("Content at scale", "Content pipelines · Tools for designers · Scripting languages for content · Checking content in CI · Localising a large game"),
        ],
        "project": ("Scale your MUD: zones, a dungeon instance, an auction house and a 1,000-bot load test", 50),
        "rpg": "Grow Emberfall into a realm: zones on separate servers, instanced dungeons, an economy and live operations.",
    },
    {
        "n": 13, "title": "Advanced C# and performance", "band": "Professional",
        "units": [
            ("How .NET runs your code", "The CLR · IL and the JIT · Tiered compilation · Native AOT · Assemblies and metadata · Type loading · Trimming · CoreCLR and Mono on Android"),
            ("Memory and the garbage collector", "Stack vs heap revisited · Generations · The large object heap · Allocations and GC pressure · Weak references · Managed memory leaks · Diagnosing memory · GC modes for servers"),
            ("High-performance C#", "Span<T> · ReadOnlySpan<T> · Memory<T> · stackalloc · ref returns and ref locals · ref fields and scoped · ref struct interfaces · ArrayPool and object pooling · Inline arrays · SearchValues · UTF-8 and string performance"),
            ("Benchmarking and profiling", "BenchmarkDotNet · Measuring allocations · Profilers · dotnet-counters and dotnet-trace · An optimisation workflow"),
            ("Reflection and attributes", "Reflection basics · Reading types and members · Invoking members dynamically · Attributes · Custom attributes · Caller info attributes · dynamic and the DLR · Reflection costs and AOT"),
            ("Metaprogramming", "Source generators · Incremental generators · Roslyn analyzers · Code fixes · Interceptors · Generating packet and content code"),
            ("Unsafe code and interop", "Pointers and unsafe code · The new memory-safety model · fixed and pinning · Function pointers · P/Invoke · Marshalling · Native libraries on Android"),
        ],
        "project": ("Make your server ten times faster and generate its network code", 30),
        "rpg": "Profile Emberfall's server, cut allocations from the tick, and generate packet serializers.",
    },
    {
        "n": 14, "title": "Algorithms, design and the craft", "band": "Professional",
        "units": [
            ("Algorithmic thinking", "Big-O notation · Time vs space · Analysing loops · Best, average and worst case · Amortised cost · Choosing data structures · Problem-solving patterns"),
            ("Data structures from scratch", "Dynamic arrays · Linked lists · Stacks and queues · Hash tables · Binary trees · Binary search trees · Heaps · Tries · Graphs · Disjoint sets"),
            ("Algorithms", "Linear and binary search · Simple sorts · Merge sort · Quicksort · Two pointers and sliding window · Backtracking · Breadth-first search · Depth-first search · Dijkstra's shortest path · Greedy algorithms · Dynamic programming · Dynamic programming practice"),
            ("Game design for programmers", "What makes games fun · Core loops · Player motivation · Balancing with spreadsheets and simulations · Playtesting · Difficulty and fairness · Scope and finishing games · Writing a game design document"),
            ("Security", "Thinking like an attacker · OWASP Top 10 · Input validation · SQL injection · Cross-site scripting · Password hashing · Encryption and Data Protection · Secrets management · Securing APIs and HTTPS"),
            ("Working in game development", "Reading documentation · Asking good questions · Estimating work · Writing specs · Code review · How game teams work · Keeping up with C# and .NET"),
        ],
        "project": ("An algorithm set and a balanced class roster, proven by simulation", 40),
        "rpg": "Balance Emberfall's classes and economy with simulations, and harden it with a security review.",
    },
]

CAPSTONE = [
    ("Design document", "the world, races, classes, core loop and what makes it fun", 15),
    ("Engine core", "tick loop, entities and components, events, content from JSON", 30),
    ("World", "zones, rooms and maps, travel, day and night, weather", 25),
    ("Characters", "races, classes, stats, talents and levelling", 30),
    ("Combat", "abilities, cooldowns, effects, threat, death and respawn", 40),
    ("Items", "inventory, equipment, loot tables, rarity and affixes", 30),
    ("NPCs and AI", "behaviour trees, patrols, vendors and boss mechanics", 30),
    ("Quests and story", "quest chains, dialogue trees, factions and reputation", 30),
    ("Persistence", "accounts, characters and items in a database, with audit logs", 25),
    ("Game server", "sessions, a binary protocol, server authority and many players", 40),
    ("Social", "chat channels, parties, guilds, friends and mail", 25),
    ("Dungeons and raids", "instances, lockouts, group loot and raid bosses", 30),
    ("Economy", "professions, crafting, vendors and an auction house", 25),
    ("Scale", "interest management, zone servers, shards and a load test with bots", 40),
    ("Security", "anti-cheat, exploit hunting and account protection", 20),
    ("Clients", "telnet and console, a Blazor web client and an Android app", 35),
    ("Live operations", "deploy to the cloud, monitor, patch and run a world event", 20),
]

ELECTIVES = [
    ("Godot with C#", "scenes, nodes and signals; a 2D RPG front end for your server", 60),
    ("Unity scripting", "MonoBehaviours, prefabs and ScriptableObjects; how big studios structure RPGs", 60),
    ("MonoGame", "sprites, tile maps and cameras, written from the ground up", 40),
    ("3D maths for games", "vectors, matrices, quaternions and transforms", 40),
    ("Graphics and shaders", "the rendering pipeline, lighting and shader basics", 40),
    ("AI-powered NPCs", "language models for dialogue and quests with Microsoft.Extensions.AI", 30),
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
        "# C# Mastery Curriculum: From Zero to Your Own Online RPG",
        "",
        f"{t['lessons']:,} lessons in {t['units']} units across {len(PARTS)} Parts, then a {len(CAPSTONE)}-stage capstone that builds "
        f"Emberfall, an online text RPG with the systems of an MMO, and {len(ELECTIVES)} electives: about "
        f"{t['grand_total_hours']:,.0f} hours with every exercise and project.",
        "",
        "**The goal.** Learn C# properly, then every major system behind an RPG like World of Warcraft: stats and "
        "combat, abilities and effects, items and loot, quests and dialogue, NPC AI, procedural worlds, economies, "
        "databases, networking, zone servers, instanced dungeons, anti-cheat and running a live game. Everything is "
        "built as text first, the way the MUDs that inspired WoW were, so it all runs on your phone. A world the size "
        "of WoW takes a large team many years; this course gives you the systems and architecture to build a "
        "smaller one yourself and to work on a big one. Graphics engines need a computer, so they're electives.",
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
    out.append("An online text RPG with the systems of an MMO, built from an empty project to a running world.")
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
