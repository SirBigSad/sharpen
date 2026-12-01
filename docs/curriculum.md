# C# Mastery Curriculum: Zero to CRM and Beyond

765 lessons in 94 units across 10 Parts, then a 15-stage PocketCRM capstone and 8 electives: about 3,040 hours with every exercise and project.

Every lesson has eight steps: Concept, Under the hood, Worked examples, Predict, Practice (8-15 auto-checked exercises in Core, Stretch and Challenge tiers), Debug drill, Quick check, Recap card. About 2 hours each. Every unit ends with a build (about 4 h) and a mastery test (about 1 h). Every Part ends with a project, and from Part 2 on each Part adds features to PocketCRM. Daily spaced-repetition review: 10-15 min.

This file mirrors `src/Sharpen.Core/Learning/Resources/curriculum.json`, which the app reads.

## Part 1: Foundations

Beginner level. 15 units, 126 lessons, about 352 hours with practice, unit builds and the Part project.

- **1.1 Welcome to programming** (6): What a program is · How C# becomes a running app: compiler, IL, runtime · Tour of the editor · Your first program · Reading error messages without panic · How to practise and use the review deck
- **1.2 Syntax basics** (8): Statements and semicolons · Blocks and braces · Comments and XML doc comments · Top-level statements vs Main · Namespaces and using directives · Global and implicit usings · Naming rules and conventions · Code style and formatting
- **1.3 Variables and types** (10): What a variable is · Declaring and assigning · int, long, short, byte · double, float and decimal · Choosing a number type · bool · char and Unicode · string basics · var and type inference · const and literals: digit separators, hex, binary
- **1.4 Operators and expressions** (9): Arithmetic operators · Integer division and remainder · Operator precedence · Compound assignment · Increment and decrement · Comparison operators · Logical operators and short-circuiting · Bitwise and shift operators · The Math class
- **1.5 Conversions** (7): Implicit conversions · Explicit casts and data loss · Parse and TryParse · The Convert class · Overflow, checked and unchecked · Floating-point precision traps · Rounding and MidpointRounding
- **1.6 Console input and output** (7): Write and WriteLine · Reading input with ReadLine · String interpolation · Format strings for numbers and dates · Alignment and composite formatting · Escape sequences and verbatim strings · Raw string literals
- **1.7 Making decisions** (9): if and else · else if chains · Nested conditions · The conditional operator ?: · switch statements · switch expressions · First look at pattern matching · Guard clauses and early returns · Boolean logic and truth tables
- **1.8 Loops** (9): while · do-while · for · foreach · break and continue · Nested loops · Labeled break and continue · Avoiding infinite loops · Loop patterns: count, sum, search
- **1.9 Methods** (12): Why methods exist · Declaring and calling methods · Parameters and arguments · Return values · void methods · Overloading · Optional and named arguments · Expression-bodied methods · Local functions · Scope and lifetime · ref, out and in · params and params collections
- **1.10 Recursion** (6): Thinking recursively · Base case and recursive case · The call stack · Stack overflow · Recursion vs loops · Classic problems: factorial, Fibonacci, folder trees
- **1.11 Arrays** (9): Creating arrays · Indexing and bounds · Looping through arrays · Sort, Reverse and IndexOf · Indices and ranges: ^ and .. · Multidimensional arrays · Jagged arrays · Collection expressions · Copying arrays and reference behaviour
- **1.12 Strings in depth** (11): Strings are immutable · Common string methods · Searching and replacing · Splitting and joining · Trimming and padding · Comparing strings and StringComparison · Culture and case · StringBuilder · char methods · String performance basics · Text encoding and UTF-8
- **1.13 Dates and times** (8): DateTime · DateOnly and TimeOnly · TimeSpan · DateTimeOffset · Time zones and TimeZoneInfo · Parsing and formatting dates · TimeProvider for testable time · Common date bugs
- **1.14 Enums and tuples** (7): Enums · Converting and parsing enums · Flags enums · Tuples · Named tuple elements · Deconstruction · Tuples vs your own types
- **1.15 Problem solving** (8): Breaking problems down · Pseudocode · Tracing code by hand · Rubber-duck debugging · Breakpoints · Stepping and watching variables · Writing readable code · Common beginner mistakes

**Part project:** Budget tracker console app (about 25 h).

**PocketCRM thread:** Sketch PocketCRM on paper: who uses it, what it stores, the first screens.

## Part 2: Object-oriented programming and the type system

Intermediate level. 17 units, 139 lessons, about 393 hours with practice, unit builds and the Part project.

- **2.1 Classes and objects** (9): What OOP solves · Classes as blueprints · Creating objects with new · Fields · Methods on objects · The this keyword · References and null · Target-typed new · Objects in memory: stack and heap
- **2.2 Properties** (9): Why properties · get and set · Auto-properties · Read-only and init-only · The field keyword · Computed properties · Required members · Validation in setters · Partial properties
- **2.3 Constructors** (8): Constructors · Overloaded constructors · Chaining with this · Primary constructors · Object initializers · Static constructors · Deconstruct methods · Choosing how objects get created
- **2.4 Encapsulation and access** (7): Access modifiers · private and public · internal and file-local types · protected and private protected · Information hiding · Immutability · Designing a class's public surface
- **2.5 Static members** (6): Static fields and methods · Static classes · const vs static readonly · Static vs instance · Singletons and their problems · using static
- **2.6 Inheritance** (10): Base and derived classes · The base keyword · Constructors in inheritance · virtual and override · Hiding with new · abstract classes and members · sealed · Covariant return types · The object base class · Inheritance pitfalls
- **2.7 Polymorphism** (6): What polymorphism means · Runtime dispatch · Polymorphic collections · is and as · Downcasting safely · Replacing switch with polymorphism
- **2.8 Interfaces** (10): What interfaces are · Implementing interfaces · Multiple interfaces · Explicit implementation · Default interface methods · Static abstract members · Interfaces vs abstract classes · Common .NET interfaces · Programming to an interface · Interface segregation
- **2.9 Records, structs and value semantics** (11): Value types vs reference types · Structs · readonly structs · Records · Positional records · with expressions · Record structs · Value equality · ref struct basics · Boxing and unboxing · Choosing class, struct or record
- **2.10 Equality and comparison** (7): Reference vs value equality · Overriding Equals and GetHashCode · IEquatable<T> · == and != · IComparable<T> · Overriding ToString · Why hash codes matter
- **2.11 Operators and indexers** (6): Operator overloading · Conversion operators · Indexers · Extension indexers · User-defined checked operators · When not to overload
- **2.12 Extension members and partial types** (6): Extension methods · Extension blocks and members · Partial classes and methods · Nested types · Static local functions · Organising code across files
- **2.13 Nullability** (9): What null is · Nullable value types · Nullable reference types · ?. and ?[] · ?? and ??= · Null-conditional assignment · The ! operator and when not to use it · Nullable attributes · Designing null-safe APIs
- **2.14 Generics** (11): Why generics · Generic classes · Generic methods · Constraints · Multiple type parameters · Generic interfaces · Covariance and contravariance · default values · Generic math · Generic attributes · Generic pitfalls
- **2.15 Pattern matching mastery** (10): Type patterns · Constant and relational patterns · and, or, not · Property patterns · Extended property patterns · Positional patterns · List patterns · var and discard patterns · Exhaustiveness · Patterns in real code
- **2.16 Union types and closed hierarchies** (6): The problem unions solve · Declaring union types · Exhaustive switches over unions · Closed hierarchies · Modelling results and errors · Unions vs inheritance vs enums
- **2.17 SOLID and object design** (8): Single responsibility · Open/closed · Liskov substitution · Interface segregation · Dependency inversion · Composition over inheritance · Tell, don't ask · Refactoring a messy class

**Part project:** Library management system (about 30 h).

**PocketCRM thread:** Model Customer, Company, Contact, Deal and pipeline stages as classes, records and unions.

## Part 3: Collections, LINQ and functional C#

Intermediate level. 10 units, 83 lessons, about 241 hours with practice, unit builds and the Part project.

- **3.1 Lists** (8): List<T> basics · Adding, inserting, removing · Contains, Find, IndexOf · Sorting with comparisons · Capacity and performance · Changing a list while looping · Read-only views · List vs array
- **3.2 Dictionaries and sets** (9): Dictionary<TKey, TValue> · TryGetValue and safe lookups · Counting and grouping with dictionaries · HashSet<T> · Set operations · SortedDictionary and SortedSet · Custom keys and comparers · Lookup tables in practice · How hashing performs
- **3.3 Other collections** (8): Queue<T> · Stack<T> · PriorityQueue · LinkedList<T> · Immutable collections · Frozen collections · ObservableCollection · Choosing a collection
- **3.4 Collection interfaces and iterators** (8): IEnumerable<T> · ICollection<T> and IList<T> · Read-only interfaces · yield return · Lazy sequences · Custom iterators · Collection expression arguments · Spread elements
- **3.5 Delegates** (7): What a delegate is · Declaring delegates · Func and Action · Predicate · Multicast delegates · Delegates as parameters · Callbacks
- **3.6 Lambdas and closures** (7): Lambda expressions · Parameter modifiers and defaults · Closures and captured variables · Static lambdas · Method groups · Natural lambda types · Closure gotchas
- **3.7 Events** (7): Events and the observer pattern · Declaring events · EventHandler and EventArgs · Subscribing and unsubscribing · Event memory leaks · Custom event accessors · Events in UI apps
- **3.8 LINQ fundamentals** (10): What LINQ is · Method syntax vs query syntax · Where · Select · OrderBy and ThenBy · First, Single, Last and OrDefault · Any, All, Contains · Count, Sum, Min, Max, Average · Take, Skip and their While forms · Deferred vs immediate execution
- **3.9 LINQ in depth** (11): SelectMany · GroupBy · Join and GroupJoin · Left joins · Distinct, DistinctBy and set operators · Zip and Chunk · Aggregate · ToDictionary and ToLookup · Index, CountBy and AggregateBy · Writing your own operators · LINQ performance traps
- **3.10 Functional programming in C#** (8): Pure functions · Immutability in practice · Higher-order functions · Function composition · Pipelines · Option and Result types · Expression trees · When functional style helps

**Part project:** Movie database explorer over a large dataset (about 25 h).

**PocketCRM thread:** Search, filter, sort and group customers and deals with LINQ.

## Part 4: Errors, testing, files and serialization

Intermediate level. 9 units, 76 lessons, about 222 hours with practice, unit builds and the Part project.

- **4.1 Exceptions** (10): What exceptions are · try and catch · finally · The exception hierarchy · Throwing exceptions · Custom exceptions · Exception filters with when · Rethrowing correctly · Reading stack traces · Exceptions vs return codes
- **4.2 Error handling design** (7): Fail fast · Argument validation helpers · Guard clauses at scale · The Result pattern · Errors as union types · Global exception handling · User-friendly error messages
- **4.3 Debugging like a pro** (8): The debugging mindset · Conditional breakpoints · Call stack and locals · Watch expressions · Breaking on exceptions · Logging to debug · Debug and Trace · Bisecting a bug
- **4.4 Unit testing** (11): Why tests · xUnit basics · Arrange, act, assert · Naming tests · Facts and theories · Testing exceptions · Setup and teardown · Assertion libraries · Code coverage · What to test · Testing through public APIs
- **4.5 Test doubles and TDD** (8): Dependencies and testability · Fakes, stubs and mocks · Mocking libraries · Testing time and randomness · Test-driven development · Red, green, refactor · Integration tests · Snapshot tests
- **4.6 IDisposable and resources** (6): Managed vs unmanaged resources · IDisposable · using statements and declarations · The dispose pattern · IAsyncDisposable · Finalizers
- **4.7 Files and folders** (9): The File class · Directory and DirectoryInfo · Path · Reading text files · Writing text files · Streams · StreamReader and StreamWriter · Binary files · Watching for file changes
- **4.8 Serialization** (10): What serialization is · JSON basics · System.Text.Json · Naming and options · Custom converters · Source-generated JSON · JsonNode and JsonDocument · XML · CSV files · Saving app settings
- **4.9 Configuration and logging** (7): appsettings.json · Environment variables · The options pattern · Keeping secrets out of code · ILogger · Log levels and structured logging · Logging providers

**Part project:** Notes app with saved files and a full test suite (about 25 h).

**PocketCRM thread:** Save and load PocketCRM data as JSON, import CSV, and cover the domain with tests.

## Part 5: Async, concurrency and parallelism

Advanced level. 7 units, 51 lessons, about 162 hours with practice, unit builds and the Part project.

- **5.1 Why async** (6): Blocking vs non-blocking · Threads and the thread pool · CPU-bound vs I/O-bound · The limits of synchronous code · The UI thread · A mental model for async
- **5.2 Tasks and async/await** (11): Task and Task<T> · async and await · Async all the way · Returning values · Why to avoid async void · Exceptions in async code · Task.WhenAll · Task.WhenAny · Delays and timeouts · ValueTask · ConfigureAwait
- **5.3 Cancellation and progress** (6): CancellationToken · Cancelling tasks · Timeouts with CancellationTokenSource · Linked tokens · IProgress<T> · Graceful shutdown
- **5.4 Async streams and channels** (6): IAsyncEnumerable · await foreach · Channels · Producer/consumer · Backpressure · Pipelines
- **5.5 Parallel programming** (7): Parallel.For and ForEach · Parallel.ForEachAsync · PLINQ · Partitioning work · Measuring speed-up · When parallel is slower · Data vs task parallelism
- **5.6 Thread safety** (10): Race conditions · lock and the Lock type · Interlocked · Monitor · SemaphoreSlim · ReaderWriterLockSlim · Concurrent collections · Immutable data for safety · Deadlocks · Thread-local storage
- **5.7 Timers and background work** (5): Timers · PeriodicTimer · Background services · Scheduling jobs · Async in UI apps

**Part project:** Parallel file downloader with progress and cancellation (about 25 h).

**PocketCRM thread:** Background reminders, async database calls and a responsive UI.

## Part 6: Data and databases

Advanced level. 7 units, 57 lessons, about 179 hours with practice, unit builds and the Part project.

- **6.1 Relational databases** (6): Tables, rows and columns · Primary and foreign keys · One-to-many and many-to-many · Normalization · Indexes · Transactions and ACID
- **6.2 SQL** (12): SELECT and WHERE · ORDER BY and LIMIT · INSERT, UPDATE, DELETE · Aggregates and GROUP BY · HAVING · INNER JOIN · LEFT JOIN · Subqueries · Views · Constraints · Reading query plans · SQL injection and parameters
- **6.3 SQLite in C#** (7): SQLite on Android and desktop · Microsoft.Data.Sqlite · Connections and commands · Parameters · Data readers · Transactions · Migrations by hand
- **6.4 Dapper** (5): What a micro-ORM is · Querying with Dapper · Mapping results · Multi-mapping · Dapper vs EF Core
- **6.5 Entity Framework Core basics** (10): What an ORM is · DbContext and DbSet · Entities and conventions · Attributes and the Fluent API · Migrations · Querying with LINQ · Add, update, delete · Change tracking and SaveChanges · Loading related data · No-tracking queries
- **6.6 EF Core in depth** (10): One-to-many relationships · Many-to-many · Owned types and value objects · Complex types · Inheritance mapping · Concurrency tokens · Global query filters · Raw SQL · Performance and N+1 queries · Interceptors
- **6.7 Data design for apps** (7): Designing a schema from requirements · Soft deletes and auditing · Data validation · Seeding data · Backups · Repository and unit of work · Offline-first and sync

**Part project:** Inventory system on SQLite and EF Core (about 30 h).

**PocketCRM thread:** Move PocketCRM onto a real SQLite database with migrations.

## Part 7: Architecture, patterns and tooling

Advanced level. 8 units, 63 lessons, about 196 hours with practice, unit builds and the Part project.

- **7.1 Clean code** (8): Meaningful names · Small functions · Comments that help · Formatting · Code smells · Refactoring safely · DRY, KISS, YAGNI · Reviewing code
- **7.2 Creational patterns** (6): What design patterns are · Factory method · Abstract factory · Builder · Prototype · Singleton, and DI instead
- **7.3 Structural patterns** (6): Adapter · Decorator · Facade · Composite · Proxy · Bridge
- **7.4 Behavioural patterns** (9): Strategy · Observer · Command · State · Template method · Chain of responsibility · Mediator · Iterator · Visitor
- **7.5 Dependency injection** (9): Coupling and why DI helps · Constructor injection · Lifetimes: transient, scoped, singleton · Microsoft.Extensions.DependencyInjection · Registering services · Keyed services · The generic host · Captive dependencies · Testing with DI
- **7.6 Application architecture** (9): Layered architecture · Clean architecture · Vertical slices · CQRS · Domain-driven design basics · Entities, value objects and aggregates · Domain events · MVVM · Choosing an architecture
- **7.7 Projects, packages and tooling** (8): Solutions and projects · Class libraries · Project references · NuGet packages · Versioning · The dotnet CLI · Analyzers and .editorconfig · Directory.Build.props
- **7.8 Git and version control** (8): Why version control · Commits · Branches · Merging and conflicts · Remotes and GitHub · Pull requests · Good commit messages · Git from your phone

**Part project:** Refactor a messy app into clean architecture (about 30 h).

**PocketCRM thread:** Split PocketCRM into Domain, Application, Infrastructure and UI projects with DI.

## Part 8: Building real apps

Professional level. 8 units, 63 lessons, about 216 hours with practice, unit builds and the Part project.

- **8.1 Great console apps** (6): Command-line arguments · System.CommandLine · Spectre.Console tables and prompts · Colours and progress bars · Packaging a .NET tool · Single-file and file-based apps
- **8.2 How the web works** (6): HTTP requests and responses · Methods and status codes · Headers and cookies · JSON APIs · REST principles · Calling APIs with HttpClient
- **8.3 ASP.NET Core minimal APIs** (10): Creating a web API · Routing · Route and query parameters · Request bodies · Results and status codes · Validation · The middleware pipeline · DI in APIs · OpenAPI documentation · ProblemDetails errors
- **8.4 ASP.NET Core in depth** (9): Controllers · Filters · Per-environment configuration · Authentication basics · JWT bearer tokens · Authorization and policies · ASP.NET Core Identity · Rate limiting · Caching and output caching
- **8.5 Real-time and services** (5): SignalR · WebSockets · gRPC · Background workers · Health checks
- **8.6 Blazor** (9): What Blazor is · Components · Parameters and events · Data binding · Forms and validation · Routing · Render modes · Calling APIs · State management
- **8.7 .NET MAUI for Android** (12): MAUI project structure · XAML basics · Layouts · Controls · Data binding · MVVM with the Community Toolkit · Shell navigation · Lists and CollectionView · Camera, location and notifications · Local storage · Themes and dark mode · Publishing to Google Play
- **8.8 Integrations** (6): HttpClient best practices · Resilience and retries · OAuth sign-in · Sending email · Webhooks · Working with third-party APIs

**Part project:** Full-stack task app: API, Blazor dashboard and Android app (about 50 h).

**PocketCRM thread:** Give PocketCRM a web API, a Blazor admin dashboard and an Android front end.

## Part 9: Advanced C# and performance

Professional level. 7 units, 53 lessons, about 171 hours with practice, unit builds and the Part project.

- **9.1 How .NET runs your code** (8): The CLR · IL and the JIT · Tiered compilation · Native AOT · Assemblies and metadata · Type loading · Trimming · CoreCLR and Mono on Android
- **9.2 Memory and the garbage collector** (8): Stack vs heap revisited · Generations · The large object heap · Allocations and GC pressure · Weak references · Managed memory leaks · Diagnosing memory · GC modes
- **9.3 High-performance C#** (11): Span<T> · ReadOnlySpan<T> · Memory<T> · stackalloc · ref returns and ref locals · ref fields and scoped · ref struct interfaces · ArrayPool and object pooling · Inline arrays · SearchValues · UTF-8 and string performance
- **9.4 Benchmarking and profiling** (5): BenchmarkDotNet · Measuring allocations · Profilers · dotnet-counters and dotnet-trace · An optimisation workflow
- **9.5 Reflection and attributes** (8): Reflection basics · Reading types and members · Invoking members dynamically · Attributes · Custom attributes · Caller info attributes · dynamic and the DLR · Reflection costs and AOT
- **9.6 Metaprogramming** (6): Source generators · Incremental generators · Roslyn analyzers · Code fixes · Interceptors · Writing your own generator
- **9.7 Unsafe code and interop** (7): Pointers and unsafe code · The new memory-safety model · fixed and pinning · Function pointers · P/Invoke · Marshalling · Native libraries on Android

**Part project:** Make a slow app 10x faster and ship a source generator (about 30 h).

**PocketCRM thread:** Profile PocketCRM, cut allocations and startup time, generate mapping code.

## Part 10: Professional skills

Professional level. 6 units, 54 lessons, about 178 hours with practice, unit builds and the Part project.

- **10.1 Algorithmic thinking** (7): Big-O notation · Time vs space · Analysing loops · Best, average and worst case · Amortised cost · Choosing data structures · Problem-solving patterns
- **10.2 Data structures from scratch** (10): Dynamic arrays · Linked lists · Stacks and queues · Hash tables · Binary trees · Binary search trees · Heaps · Tries · Graphs · Disjoint sets
- **10.3 Algorithms** (12): Linear and binary search · Simple sorts · Merge sort · Quicksort · Two pointers and sliding window · Backtracking · Breadth-first search · Depth-first search · Dijkstra's shortest path · Greedy algorithms · Dynamic programming · Dynamic programming practice
- **10.4 Security** (9): Thinking like an attacker · OWASP Top 10 · Input validation · SQL injection · Cross-site scripting · Password hashing · Encryption and Data Protection · Secrets management · Securing APIs and HTTPS
- **10.5 DevOps and deployment** (9): Build and publish · Environments · Docker containers · CI with GitHub Actions · Tests in CI · Deploying to the cloud · Monitoring and logs · OpenTelemetry · Releasing mobile apps
- **10.6 Working as a developer** (7): Reading documentation · Asking good questions · Estimating work · Writing specs · Code review etiquette · Contributing to open source · Keeping up with new C# releases

**Part project:** Algorithm set plus a deployed, monitored API (about 40 h).

**PocketCRM thread:** Security review, CI/CD pipeline and monitoring for PocketCRM.

## The CRM capstone: PocketCRM

1. **Requirements and design** (15 h): users, stories, data model, screen flows
2. **Domain model** (25 h): contacts, companies, deals, pipeline stages, activities
3. **Database** (25 h): SQLite and EF Core, migrations, seed data
4. **Core features** (35 h): create, edit, delete, search, filters, tags, notes
5. **Pipeline and deals** (30 h): kanban board, stage history, forecasting
6. **Tasks and reminders** (25 h): follow-ups, due dates, background notifications
7. **Activity timeline** (20 h): every call, email and change in one feed, plus an audit log
8. **Import and export** (20 h): CSV, vCard and JSON backups
9. **Reports and dashboards** (30 h): LINQ aggregates, charts, sales metrics
10. **Test suite** (30 h): unit, integration and UI tests
11. **Web API** (40 h): ASP.NET Core with sign-in, roles and multiple users
12. **Android app** (50 h): .NET MAUI front end with offline-first sync
13. **Email and integrations** (25 h): send and log email, calendar, webhooks
14. **Security, performance and polish** (25 h): threat review, profiling, accessibility
15. **Ship it** (25 h): cloud hosting, CI/CD, Google Play internal release

## Electives

- **Games** (60 h): Godot with C#, MonoGame and Unity scripting
- **AI-powered apps** (50 h): calling language models, retrieval, agents with Microsoft.Extensions.AI
- **Desktop apps** (40 h): Avalonia, WinUI and WPF
- **Cloud-native and microservices** (40 h): .NET Aspire, messaging, containers
- **Data science and ML.NET** (30 h): data wrangling, models, predictions
- **IoT and hardware** (30 h): .NET IoT on Raspberry Pi, sensors, displays
- **WebAssembly** (30 h): C# in the browser beyond Blazor
- **Developer tools and automation** (30 h): CLI tools, file-based scripts, Roslyn tooling

## Totals

- Lessons: 765 (1530 h) · Unit builds and mastery tests: 94 units (470 h) · Part projects: 310 h · Capstone: 420 h · Electives: 310 h
- Total: 3,040 h; without electives: 2,730 h
- Targets C# 15 / .NET 11 (released 10 Nov 2026). The app currently runs programs on .NET 10.
