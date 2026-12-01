"""PocketCRM / Sharpen C# curriculum: single source of truth.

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
        "project": ("Budget tracker console app", 25),
        "crm": "Sketch PocketCRM on paper: who uses it, what it stores, the first screens.",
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
        "project": ("Library management system", 30),
        "crm": "Model Customer, Company, Contact, Deal and pipeline stages as classes, records and unions.",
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
        "project": ("Movie database explorer over a large dataset", 25),
        "crm": "Search, filter, sort and group customers and deals with LINQ.",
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
        "project": ("Notes app with saved files and a full test suite", 25),
        "crm": "Save and load PocketCRM data as JSON, import CSV, and cover the domain with tests.",
    },
    {
        "n": 5, "title": "Async, concurrency and parallelism", "band": "Advanced",
        "units": [
            ("Why async", "Blocking vs non-blocking · Threads and the thread pool · CPU-bound vs I/O-bound · The limits of synchronous code · The UI thread · A mental model for async"),
            ("Tasks and async/await", "Task and Task<T> · async and await · Async all the way · Returning values · Why to avoid async void · Exceptions in async code · Task.WhenAll · Task.WhenAny · Delays and timeouts · ValueTask · ConfigureAwait"),
            ("Cancellation and progress", "CancellationToken · Cancelling tasks · Timeouts with CancellationTokenSource · Linked tokens · IProgress<T> · Graceful shutdown"),
            ("Async streams and channels", "IAsyncEnumerable · await foreach · Channels · Producer/consumer · Backpressure · Pipelines"),
            ("Parallel programming", "Parallel.For and ForEach · Parallel.ForEachAsync · PLINQ · Partitioning work · Measuring speed-up · When parallel is slower · Data vs task parallelism"),
            ("Thread safety", "Race conditions · lock and the Lock type · Interlocked · Monitor · SemaphoreSlim · ReaderWriterLockSlim · Concurrent collections · Immutable data for safety · Deadlocks · Thread-local storage"),
            ("Timers and background work", "Timers · PeriodicTimer · Background services · Scheduling jobs · Async in UI apps"),
        ],
        "project": ("Parallel file downloader with progress and cancellation", 25),
        "crm": "Background reminders, async database calls and a responsive UI.",
    },
    {
        "n": 6, "title": "Data and databases", "band": "Advanced",
        "units": [
            ("Relational databases", "Tables, rows and columns · Primary and foreign keys · One-to-many and many-to-many · Normalization · Indexes · Transactions and ACID"),
            ("SQL", "SELECT and WHERE · ORDER BY and LIMIT · INSERT, UPDATE, DELETE · Aggregates and GROUP BY · HAVING · INNER JOIN · LEFT JOIN · Subqueries · Views · Constraints · Reading query plans · SQL injection and parameters"),
            ("SQLite in C#", "SQLite on Android and desktop · Microsoft.Data.Sqlite · Connections and commands · Parameters · Data readers · Transactions · Migrations by hand"),
            ("Dapper", "What a micro-ORM is · Querying with Dapper · Mapping results · Multi-mapping · Dapper vs EF Core"),
            ("Entity Framework Core basics", "What an ORM is · DbContext and DbSet · Entities and conventions · Attributes and the Fluent API · Migrations · Querying with LINQ · Add, update, delete · Change tracking and SaveChanges · Loading related data · No-tracking queries"),
            ("EF Core in depth", "One-to-many relationships · Many-to-many · Owned types and value objects · Complex types · Inheritance mapping · Concurrency tokens · Global query filters · Raw SQL · Performance and N+1 queries · Interceptors"),
            ("Data design for apps", "Designing a schema from requirements · Soft deletes and auditing · Data validation · Seeding data · Backups · Repository and unit of work · Offline-first and sync"),
        ],
        "project": ("Inventory system on SQLite and EF Core", 30),
        "crm": "Move PocketCRM onto a real SQLite database with migrations.",
    },
    {
        "n": 7, "title": "Architecture, patterns and tooling", "band": "Advanced",
        "units": [
            ("Clean code", "Meaningful names · Small functions · Comments that help · Formatting · Code smells · Refactoring safely · DRY, KISS, YAGNI · Reviewing code"),
            ("Creational patterns", "What design patterns are · Factory method · Abstract factory · Builder · Prototype · Singleton, and DI instead"),
            ("Structural patterns", "Adapter · Decorator · Facade · Composite · Proxy · Bridge"),
            ("Behavioural patterns", "Strategy · Observer · Command · State · Template method · Chain of responsibility · Mediator · Iterator · Visitor"),
            ("Dependency injection", "Coupling and why DI helps · Constructor injection · Lifetimes: transient, scoped, singleton · Microsoft.Extensions.DependencyInjection · Registering services · Keyed services · The generic host · Captive dependencies · Testing with DI"),
            ("Application architecture", "Layered architecture · Clean architecture · Vertical slices · CQRS · Domain-driven design basics · Entities, value objects and aggregates · Domain events · MVVM · Choosing an architecture"),
            ("Projects, packages and tooling", "Solutions and projects · Class libraries · Project references · NuGet packages · Versioning · The dotnet CLI · Analyzers and .editorconfig · Directory.Build.props"),
            ("Git and version control", "Why version control · Commits · Branches · Merging and conflicts · Remotes and GitHub · Pull requests · Good commit messages · Git from your phone"),
        ],
        "project": ("Refactor a messy app into clean architecture", 30),
        "crm": "Split PocketCRM into Domain, Application, Infrastructure and UI projects with DI.",
    },
    {
        "n": 8, "title": "Building real apps", "band": "Professional",
        "units": [
            ("Great console apps", "Command-line arguments · System.CommandLine · Spectre.Console tables and prompts · Colours and progress bars · Packaging a .NET tool · Single-file and file-based apps"),
            ("How the web works", "HTTP requests and responses · Methods and status codes · Headers and cookies · JSON APIs · REST principles · Calling APIs with HttpClient"),
            ("ASP.NET Core minimal APIs", "Creating a web API · Routing · Route and query parameters · Request bodies · Results and status codes · Validation · The middleware pipeline · DI in APIs · OpenAPI documentation · ProblemDetails errors"),
            ("ASP.NET Core in depth", "Controllers · Filters · Per-environment configuration · Authentication basics · JWT bearer tokens · Authorization and policies · ASP.NET Core Identity · Rate limiting · Caching and output caching"),
            ("Real-time and services", "SignalR · WebSockets · gRPC · Background workers · Health checks"),
            ("Blazor", "What Blazor is · Components · Parameters and events · Data binding · Forms and validation · Routing · Render modes · Calling APIs · State management"),
            (".NET MAUI for Android", "MAUI project structure · XAML basics · Layouts · Controls · Data binding · MVVM with the Community Toolkit · Shell navigation · Lists and CollectionView · Camera, location and notifications · Local storage · Themes and dark mode · Publishing to Google Play"),
            ("Integrations", "HttpClient best practices · Resilience and retries · OAuth sign-in · Sending email · Webhooks · Working with third-party APIs"),
        ],
        "project": ("Full-stack task app: API, Blazor dashboard and Android app", 50),
        "crm": "Give PocketCRM a web API, a Blazor admin dashboard and an Android front end.",
    },
    {
        "n": 9, "title": "Advanced C# and performance", "band": "Professional",
        "units": [
            ("How .NET runs your code", "The CLR · IL and the JIT · Tiered compilation · Native AOT · Assemblies and metadata · Type loading · Trimming · CoreCLR and Mono on Android"),
            ("Memory and the garbage collector", "Stack vs heap revisited · Generations · The large object heap · Allocations and GC pressure · Weak references · Managed memory leaks · Diagnosing memory · GC modes"),
            ("High-performance C#", "Span<T> · ReadOnlySpan<T> · Memory<T> · stackalloc · ref returns and ref locals · ref fields and scoped · ref struct interfaces · ArrayPool and object pooling · Inline arrays · SearchValues · UTF-8 and string performance"),
            ("Benchmarking and profiling", "BenchmarkDotNet · Measuring allocations · Profilers · dotnet-counters and dotnet-trace · An optimisation workflow"),
            ("Reflection and attributes", "Reflection basics · Reading types and members · Invoking members dynamically · Attributes · Custom attributes · Caller info attributes · dynamic and the DLR · Reflection costs and AOT"),
            ("Metaprogramming", "Source generators · Incremental generators · Roslyn analyzers · Code fixes · Interceptors · Writing your own generator"),
            ("Unsafe code and interop", "Pointers and unsafe code · The new memory-safety model · fixed and pinning · Function pointers · P/Invoke · Marshalling · Native libraries on Android"),
        ],
        "project": ("Make a slow app 10x faster and ship a source generator", 30),
        "crm": "Profile PocketCRM, cut allocations and startup time, generate mapping code.",
    },
    {
        "n": 10, "title": "Professional skills", "band": "Professional",
        "units": [
            ("Algorithmic thinking", "Big-O notation · Time vs space · Analysing loops · Best, average and worst case · Amortised cost · Choosing data structures · Problem-solving patterns"),
            ("Data structures from scratch", "Dynamic arrays · Linked lists · Stacks and queues · Hash tables · Binary trees · Binary search trees · Heaps · Tries · Graphs · Disjoint sets"),
            ("Algorithms", "Linear and binary search · Simple sorts · Merge sort · Quicksort · Two pointers and sliding window · Backtracking · Breadth-first search · Depth-first search · Dijkstra's shortest path · Greedy algorithms · Dynamic programming · Dynamic programming practice"),
            ("Security", "Thinking like an attacker · OWASP Top 10 · Input validation · SQL injection · Cross-site scripting · Password hashing · Encryption and Data Protection · Secrets management · Securing APIs and HTTPS"),
            ("DevOps and deployment", "Build and publish · Environments · Docker containers · CI with GitHub Actions · Tests in CI · Deploying to the cloud · Monitoring and logs · OpenTelemetry · Releasing mobile apps"),
            ("Working as a developer", "Reading documentation · Asking good questions · Estimating work · Writing specs · Code review etiquette · Contributing to open source · Keeping up with new C# releases"),
        ],
        "project": ("Algorithm set plus a deployed, monitored API", 40),
        "crm": "Security review, CI/CD pipeline and monitoring for PocketCRM.",
    },
]

CAPSTONE = [
    ("Requirements and design", "users, stories, data model, screen flows", 15),
    ("Domain model", "contacts, companies, deals, pipeline stages, activities", 25),
    ("Database", "SQLite and EF Core, migrations, seed data", 25),
    ("Core features", "create, edit, delete, search, filters, tags, notes", 35),
    ("Pipeline and deals", "kanban board, stage history, forecasting", 30),
    ("Tasks and reminders", "follow-ups, due dates, background notifications", 25),
    ("Activity timeline", "every call, email and change in one feed, plus an audit log", 20),
    ("Import and export", "CSV, vCard and JSON backups", 20),
    ("Reports and dashboards", "LINQ aggregates, charts, sales metrics", 30),
    ("Test suite", "unit, integration and UI tests", 30),
    ("Web API", "ASP.NET Core with sign-in, roles and multiple users", 40),
    ("Android app", ".NET MAUI front end with offline-first sync", 50),
    ("Email and integrations", "send and log email, calendar, webhooks", 25),
    ("Security, performance and polish", "threat review, profiling, accessibility", 25),
    ("Ship it", "cloud hosting, CI/CD, Google Play internal release", 25),
]

ELECTIVES = [
    ("Games", "Godot with C#, MonoGame and Unity scripting", 60),
    ("AI-powered apps", "calling language models, retrieval, agents with Microsoft.Extensions.AI", 50),
    ("Desktop apps", "Avalonia, WinUI and WPF", 40),
    ("Cloud-native and microservices", ".NET Aspire, messaging, containers", 40),
    ("Data science and ML.NET", "data wrangling, models, predictions", 30),
    ("IoT and hardware", ".NET IoT on Raspberry Pi, sensors, displays", 30),
    ("WebAssembly", "C# in the browser beyond Blazor", 30),
    ("Developer tools and automation", "CLI tools, file-based scripts, Roslyn tooling", 30),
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
    out.append(f"**PocketCRM thread:** {p['crm']}")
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
            "crmThread": p["crm"],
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
    elif cmd == "json":
        with open(sys.argv[2], "w") as f:
            json.dump(to_json(), f, indent=2, ensure_ascii=False)
