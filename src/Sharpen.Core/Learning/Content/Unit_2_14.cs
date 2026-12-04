namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.14, Generics: code written once for many types, with type parameters, constraints and the rules that keep it type-safe.</summary>
internal static class Unit_2_14
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyGenerics(),
        GenericClasses(),
        GenericMethods(),
        Constraints(),
    ];

    private static LessonContent WhyGenerics() => new()
    {
        LessonId = "2.14.1",
        Concept = """
            You've already used generics, perhaps without the name: `IComparable<Hero>` (lesson 2.10.5), `Enum.GetValues<Rarity>()` (lesson 1.14.2) and `Describe<Wolf>()` (lesson 2.8.6). The best-known one of all, `List<T>`, arrives in unit 3.1. This unit is about writing your own, and this lesson is about why they exist.

            **The problem.** Say you want a slot that holds one thing: a socket for a gem, a hook for a trophy, a purse for gold. Without generics there are two bad choices:

            1. **Copy the class for each type**: `GemSocket` holding a `Gem`, `TrophyHook` holding a `Trophy`, and so on. Every copy is the same code with a different type in it, so every fix has to be made in every copy.
            2. **Use `object`** (lesson 2.6.9): one `Slot` that holds anything. But the type is lost. Every read needs a cast, `(Gem)slot.Item`, and a wrong cast is an **InvalidCastException** while the game runs, not an error while you type. Value types such as `int` get boxed on the way in, too (lesson 2.9.10).

            **Generics** are the third way. You write the class once, with a **type parameter**, a blank for a type, in angle brackets:

            ```
            class Slot<T>(T item)
            {
                public T Item { get; } = item;
            }
            ```

            Each use fills the blank with a **type argument**: `Slot<Gem>`, `Slot<Trophy>`, `Slot<int>`. In a `Slot<Gem>`, `Item` really is a `Gem`, so `socket.Item.Name` works with no cast, and putting a trophy into it is a compile error.

            Think of a mould at the smithy. It's carved once, in the shape of a flask, and each casting chooses its metal: tin, silver or gold. Every flask comes out the right shape, and each one is its own metal all the way through.

            **The words.**

            - `Slot<T>` is a **generic type**, and `T` is its **type parameter**.
            - `Slot<Gem>` is a **constructed type**, and `Gem` is its **type argument**.
            - A **generic method** has a type parameter of its own: `static void Swap<T>(ref T a, ref T b)`. Lesson 2.14.3 covers them.
            - Type parameters are called `T`, or `T` plus a word when that helps, such as `TItem` or `TKey` (lesson 2.14.5).

            **What you gain.**

            - **Type safety**: mistakes are caught by the compiler, before the game runs.
            - **No casts**: the type is known, so its members just work.
            - **No boxing**: a `Slot<int>` stores a real `int`.
            - **One copy of the code**: fix it once and every use is fixed.

            **What code can do with a `T`.** Inside `Slot<T>`, nobody knows yet what `T` will be, so the code can only do what works for every type: store it, pass it on, return it, and use the members every object has, such as `ToString()` and `Equals`. `Item.Name` or `a + b` won't compile, because plenty of types have no `Name` and no `+`. Lesson 2.14.4 shows how a **constraint** promises more.

            **Errors to know:**

            - **CS0305**: Using the generic type 'Slot<T>' requires 1 type arguments. You wrote `Slot` without saying what goes in it.
            - **CS1503**: Argument 1: cannot convert from 'Trophy' to 'Gem'. You handed a `Slot<Gem>` something that isn't a gem.
            - **CS1061**: 'T' does not contain a definition for 'Name'. You used a member that not every type has.
            - **InvalidCastException**: the run-time crash generics save you from, when an `object` holds something other than what you cast it to.
            """,
        UnderTheHood = """
            **Generics are real at run time.** Some languages throw the type arguments away after compiling. .NET keeps them: `Slot<Gem>` and `Slot<int>` are different types while the program runs, each with its own `GetType()`. In the compiled program the class itself is named `Slot`, then a backtick, then `1`: the number counts its type parameters, which is how `Slot` and `Slot<T>` could both exist side by side.

            **One definition, many types.** The compiled program holds `Slot<T>` once, as IL with `T` left open. The first time the program uses `Slot<int>`, the JIT compiler (lesson 1.1.2) makes machine code for it with `int` filled in. Each value type gets its own machine code, built for its size, which is why a `Slot<int>` holds a plain `int` with no box. All reference types share one copy, because every reference is the same size, so `Slot<Gem>` and `Slot<Trophy>` run the same machine code.

            **Why `object` boxes and generics don't.** A field of type `object` can only hold a reference. To store an `int` there, the runtime copies it into a new object on the heap, a box (lesson 2.9.10), and unboxes it again with a cast. In `Slot<int>`, the field really is an `int`.

            **Where the checks happen.** With `object`, the cast `(Gem)slot.Item` is checked while the program runs, every time. With generics the compiler checks it once, while compiling, and the running program needs no check at all.

            **History.** Generics arrived in C# 2 and .NET 2.0, in 2005. Before that, collections such as `ArrayList` stored `object`, and every read needed a cast. You'll still meet `ArrayList` in very old code; `List<T>` (unit 3.1) replaced it.
            """,
        Examples =
        [
            new WorkedExample(
                "The object way, and what it costs",
                """
                var socket = new ObjectSlot(new Gem("Ember opal", 12));
                var hook = new ObjectSlot(new Trophy("Wolf-king's jaw"));

                Gem gem = (Gem)socket.Item;
                Console.WriteLine($"{gem.Name} adds {gem.Power} power.");

                object hanging = hook.Item;
                Console.WriteLine(hanging is Gem ? "A gem on the hook?" : "The hook holds a trophy, not a gem.");

                class ObjectSlot(object item)
                {
                    public object Item { get; } = item;
                }

                record Gem(string Name, int Power);

                record Trophy(string Name);
                """,
                """
                It prints:

                ```
                Ember opal adds 12 power.
                The hook holds a trophy, not a gem.
                ```

                - `ObjectSlot` holds anything, because everything is an `object`. That's its strength and its weakness.
                - Reading the gem back needs a cast, `(Gem)socket.Item`. The compiler can't check it, because as far as it knows `Item` could be anything.
                - The code has to ask `is Gem` to find out what's really there.

                Add `Gem wrong = (Gem)hook.Item;` at the end. The compiler says nothing, and the program crashes with an InvalidCastException: Unable to cast object of type 'Trophy' to type 'Gem'.
                """),
            new WorkedExample(
                "One generic class instead",
                """
                var socket = new Slot<Gem>(new Gem("Ember opal", 12));
                var hook = new Slot<Trophy>(new Trophy("Wolf-king's jaw"));
                var purse = new Slot<int>(250);

                Console.WriteLine($"{socket.Item.Name} adds {socket.Item.Power} power.");
                Console.WriteLine($"On the hook: {hook.Item.Name}");
                Console.WriteLine($"In the purse: {purse.Item + 50} gold after the reward");

                class Slot<T>(T item)
                {
                    public T Item { get; } = item;
                }

                record Gem(string Name, int Power);

                record Trophy(string Name);
                """,
                """
                It prints:

                ```
                Ember opal adds 12 power.
                On the hook: Wolf-king's jaw
                In the purse: 300 gold after the reward
                ```

                - One class, `Slot<T>`, does the job of three. `T` is filled in differently at each `new`.
                - In `Slot<Gem>`, `Item` is a `Gem`, so `.Name` and `.Power` work with no cast.
                - In `Slot<int>`, `Item` is an `int`, so `+ 50` is ordinary arithmetic, and no box is made.

                Add `var bad = new Slot<Gem>(new Trophy("Antler"));`. This time the compiler catches it: CS1503: Argument 1: cannot convert from 'Trophy' to 'Gem'.
                """),
            new WorkedExample(
                "Generics you've already met",
                """
                Console.WriteLine(string.Join(" ", Enum.GetValues<Rarity>()));

                string left = "Ayla";
                string right = "Bram";
                Swap(ref left, ref right);
                Console.WriteLine($"{left}, {right}");

                int front = 1;
                int back = 4;
                Swap(ref front, ref back);
                Console.WriteLine($"{front}, {back}");

                static void Swap<T>(ref T a, ref T b)
                {
                    T held = a;
                    a = b;
                    b = held;
                }

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }
                """,
                """
                It prints:

                ```
                Common Uncommon Rare Epic Legendary
                Bram, Ayla
                4, 1
                ```

                - `Enum.GetValues<Rarity>()` is a generic method from .NET. `Rarity` is the type argument, and it hands back a `Rarity[]`.
                - `string.Join` is generic too: it accepts an array of any type and calls `ToString` on each element.
                - `Swap<T>` is written once and swaps two strings, then two ints. The compiler works out `T` from the arguments (lesson 2.14.3), and `T held` is a `string` in one call and an `int` in the other.

                Try `Swap(ref left, ref front);`. It doesn't compile: `T` can't be a string and an int at once.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var purse = new Slot<int>(40);
                var label = new Slot<string>("40");
                Console.WriteLine(purse.Item + 2);
                Console.WriteLine(label.Item + 2);

                class Slot<T>(T item)
                {
                    public T Item { get; } = item;
                }
                """,
                "What does this print?",
                ["42, then 402", "42, then 42", "402, then 402", "Error: you can't use + on a T"],
                0,
                "Outside the class, the constructed type is known. purse.Item is an int, so + adds. label.Item is a string, so + joins text."),
            new PredictQuestion(
                """
                object stored = 75;
                string text = (string)stored;
                Console.WriteLine(text);
                """,
                "What happens?",
                ["It compiles, then crashes with an InvalidCastException", "It prints 75", "Error CS0029: it won't compile", "It prints an empty line"],
                0,
                "The compiler can't see what an object holds, so it allows the cast. When it runs, the box holds an int, not a string."),
            new PredictQuestion(
                """
                class Slot<T>(T item)
                {
                    public T Item { get; } = item;

                    public string Describe() => $"Holds {Item.Name}";
                }
                """,
                "What does the compiler say about `Describe`?",
                ["Error CS1061: 'T' does not contain a definition for 'Name'", "Nothing: it works for any T that has a Name", "Nothing, but it prints Holds  for types without a Name", "Warning CS8602"],
                0,
                "T could be int or string, which have no Name. The compiler only allows what works for every possible T."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.1.e1",
                Tier = ExerciseTier.Core,
                Title = "One slot for everything",
                Prompt = """
                    `GemSocket` and `TrophyHook` are the same class twice, and the purse line won't compile because there's no `Slot<T>` yet. Replace both classes with one generic class, `class Slot<T>(T item)`, holding `public T Item { get; } = item;`, and use it for all three. It should print:

                    ```
                    Socket: Ember opal
                    Hook: Wolf-king's jaw
                    Purse: 250 gold
                    ```
                    """,
                StarterCode = """
                    var socket = new GemSocket(new Gem("Ember opal", 12));
                    var hook = new TrophyHook(new Trophy("Wolf-king's jaw"));
                    var purse = new Slot<int>(250);

                    Console.WriteLine($"Socket: {socket.Item.Name}");
                    Console.WriteLine($"Hook: {hook.Item.Name}");
                    Console.WriteLine($"Purse: {purse.Item} gold");

                    class GemSocket(Gem item)
                    {
                        public Gem Item { get; } = item;
                    }

                    class TrophyHook(Trophy item)
                    {
                        public Trophy Item { get; } = item;
                    }

                    record Gem(string Name, int Power);

                    record Trophy(string Name);
                    """,
                ExpectedOutput = "Socket: Ember opal\nHook: Wolf-king's jaw\nPurse: 250 gold",
                MustContain = ["class Slot<T>"],
                MustNotContain = ["GemSocket", "TrophyHook"],
                Hint = "Write the class once with T wherever Gem or Trophy was. Then new Slot<Gem>(...) and new Slot<Trophy>(...) replace the old classes.",
                Solution = """
                    var socket = new Slot<Gem>(new Gem("Ember opal", 12));
                    var hook = new Slot<Trophy>(new Trophy("Wolf-king's jaw"));
                    var purse = new Slot<int>(250);

                    Console.WriteLine($"Socket: {socket.Item.Name}");
                    Console.WriteLine($"Hook: {hook.Item.Name}");
                    Console.WriteLine($"Purse: {purse.Item} gold");

                    class Slot<T>(T item)
                    {
                        public T Item { get; } = item;
                    }

                    record Gem(string Name, int Power);

                    record Trophy(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e2",
                Tier = ExerciseTier.Core,
                Title = "No more casts",
                Prompt = """
                    `ObjectSlot` needs a cast for every read, and the last one is wrong: the program crashes with an **InvalidCastException**, because the hook holds a trophy. Replace `ObjectSlot` with a generic `Slot<T>`, so no casts are needed, and read the hook as the `Trophy` it is. It should print:

                    ```
                    Ember opal adds 12 power.
                    The purse holds 300 gold after the reward.
                    On the hook: Wolf-king's jaw
                    ```
                    """,
                StarterCode = """
                    var socket = new ObjectSlot(new Gem("Ember opal", 12));
                    var purse = new ObjectSlot(250);
                    var hook = new ObjectSlot(new Trophy("Wolf-king's jaw"));

                    Gem gem = (Gem)socket.Item;
                    int gold = (int)purse.Item;
                    Console.WriteLine($"{gem.Name} adds {gem.Power} power.");
                    Console.WriteLine($"The purse holds {gold + 50} gold after the reward.");

                    Gem prize = (Gem)hook.Item;
                    Console.WriteLine($"On the hook: {prize.Name}");

                    class ObjectSlot(object item)
                    {
                        public object Item { get; } = item;
                    }

                    record Gem(string Name, int Power);

                    record Trophy(string Name);
                    """,
                ExpectedOutput = "Ember opal adds 12 power.\nThe purse holds 300 gold after the reward.\nOn the hook: Wolf-king's jaw",
                MustContain = ["class Slot<T>"],
                MustNotContain = ["object", "(Gem)", "(int)"],
                Hint = "new Slot<Gem>(...), new Slot<int>(250) and new Slot<Trophy>(...). Then each Item already has the right type, and Trophy prize = hook.Item; needs no cast.",
                Solution = """
                    var socket = new Slot<Gem>(new Gem("Ember opal", 12));
                    var purse = new Slot<int>(250);
                    var hook = new Slot<Trophy>(new Trophy("Wolf-king's jaw"));

                    Gem gem = socket.Item;
                    int gold = purse.Item;
                    Console.WriteLine($"{gem.Name} adds {gem.Power} power.");
                    Console.WriteLine($"The purse holds {gold + 50} gold after the reward.");

                    Trophy prize = hook.Item;
                    Console.WriteLine($"On the hook: {prize.Name}");

                    class Slot<T>(T item)
                    {
                        public T Item { get; } = item;
                    }

                    record Gem(string Name, int Power);

                    record Trophy(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Fill in the blank",
                Prompt = "Both `new Slot(...)` lines are error **CS0305**: Using the generic type 'Slot<T>' requires 1 type arguments. A constructor call never works the type out for you. Add the type argument to each, so it prints `24 Ember arrows`.",
                StarterCode = """
                    var quiver = new Slot("Ember arrows");
                    var count = new Slot(24);
                    Console.WriteLine($"{count.Item} {quiver.Item}");

                    class Slot<T>(T item)
                    {
                        public T Item { get; } = item;
                    }
                    """,
                ExpectedOutput = "24 Ember arrows",
                MustContain = ["new Slot<string>(\"Ember arrows\")", "new Slot<int>(24)"],
                Hint = "The type argument goes in angle brackets straight after the class name: new Slot<string>(...).",
                Solution = """
                    var quiver = new Slot<string>("Ember arrows");
                    var count = new Slot<int>(24);
                    Console.WriteLine($"{count.Item} {quiver.Item}");

                    class Slot<T>(T item)
                    {
                        public T Item { get; } = item;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e4",
                Tier = ExerciseTier.Core,
                Title = "One swap for every type",
                Prompt = """
                    `SwapNames` and `SwapLevels` are the same method twice, and the third swap won't compile because there's no `Swap` at all. Replace both with one generic method, `static void Swap<T>(ref T a, ref T b)`, and call it for all three. It should print:

                    ```
                    Marching order: Bram, then Ayla
                    Levels: 8, then 3
                    Leader: Tam
                    ```
                    """,
                StarterCode = """
                    string first = "Ayla";
                    string second = "Bram";
                    SwapNames(ref first, ref second);
                    Console.WriteLine($"Marching order: {first}, then {second}");

                    int front = 3;
                    int back = 8;
                    SwapLevels(ref front, ref back);
                    Console.WriteLine($"Levels: {front}, then {back}");

                    Hero leader = new("Isolde");
                    Hero rear = new("Tam");
                    Swap(ref leader, ref rear);
                    Console.WriteLine($"Leader: {leader.Name}");

                    static void SwapNames(ref string a, ref string b)
                    {
                        string held = a;
                        a = b;
                        b = held;
                    }

                    static void SwapLevels(ref int a, ref int b)
                    {
                        int held = a;
                        a = b;
                        b = held;
                    }

                    record Hero(string Name);
                    """,
                ExpectedOutput = "Marching order: Bram, then Ayla\nLevels: 8, then 3\nLeader: Tam",
                MustContain = ["static void Swap<T>(ref T a, ref T b)"],
                MustNotContain = ["SwapNames", "SwapLevels"],
                Hint = "The body is the same as before, with T held in place of string held or int held.",
                Solution = """
                    string first = "Ayla";
                    string second = "Bram";
                    Swap(ref first, ref second);
                    Console.WriteLine($"Marching order: {first}, then {second}");

                    int front = 3;
                    int back = 8;
                    Swap(ref front, ref back);
                    Console.WriteLine($"Levels: {front}, then {back}");

                    Hero leader = new("Isolde");
                    Hero rear = new("Tam");
                    Swap(ref leader, ref rear);
                    Console.WriteLine($"Leader: {leader.Name}");

                    static void Swap<T>(ref T a, ref T b)
                    {
                        T held = a;
                        a = b;
                        b = held;
                    }

                    record Hero(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Describe anything",
                Prompt = """
                    `Describe` is error **CS1061**: 'T' does not contain a definition for 'Name'. A `Slot<int>` holds a number, which has no name. Describe the item with something every type has: put `{Item}` itself in the text, which calls its `ToString()`. A record's `ToString()` lists its properties. It should print:

                    ```
                    Holds Gem { Name = Ember opal, Power = 12 }
                    Holds 250
                    Holds Ember arrows
                    ```
                    """,
                StarterCode = """
                    var socket = new Slot<Gem>(new Gem("Ember opal", 12));
                    var purse = new Slot<int>(250);
                    var quiver = new Slot<string>("Ember arrows");
                    Console.WriteLine(socket.Describe());
                    Console.WriteLine(purse.Describe());
                    Console.WriteLine(quiver.Describe());

                    class Slot<T>(T item)
                    {
                        public T Item { get; } = item;

                        public string Describe() => $"Holds {Item.Name}";
                    }

                    record Gem(string Name, int Power);
                    """,
                ExpectedOutput = "Holds Gem { Name = Ember opal, Power = 12 }\nHolds 250\nHolds Ember arrows",
                MustNotContain = ["Item.Name"],
                Hint = "Inside the class, only what works for every T is allowed. Interpolation turns any value into text with ToString.",
                Solution = """
                    var socket = new Slot<Gem>(new Gem("Ember opal", 12));
                    var purse = new Slot<int>(250);
                    var quiver = new Slot<string>("Ember arrows");
                    Console.WriteLine(socket.Describe());
                    Console.WriteLine(purse.Describe());
                    Console.WriteLine(quiver.Describe());

                    class Slot<T>(T item)
                    {
                        public T Item { get; } = item;

                        public string Describe() => $"Holds {Item}";
                    }

                    record Gem(string Name, int Power);
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A pair of anything",
                Prompt = """
                    Write `class Pair<T>(T first, T second)` with:

                    - `First` and `Second` properties, both of type `T`.
                    - `public Pair<T> Swapped()`, returning a new pair with the two the other way round.
                    - `public override string ToString()`, returning `(First, Second)` with the values filled in.

                    It should print:

                    ```
                    (Ayla, Bram)
                    (Bram, Ayla)
                    (3, 9)
                    (9, 3)
                    ```
                    """,
                StarterCode = """
                    var duel = new Pair<string>("Ayla", "Bram");
                    var dice = new Pair<int>(3, 9);
                    Console.WriteLine(duel);
                    Console.WriteLine(duel.Swapped());
                    Console.WriteLine(dice);
                    Console.WriteLine(dice.Swapped());

                    class Pair<T>(T first, T second)
                    {
                    }
                    """,
                ExpectedOutput = "(Ayla, Bram)\n(Bram, Ayla)\n(3, 9)\n(9, 3)",
                MustContain = ["public Pair<T> Swapped()"],
                Hint = "Inside the class, Pair<T> means \"a pair of the same T as this one\", so Swapped can return new Pair<T>(Second, First).",
                Solution = """
                    var duel = new Pair<string>("Ayla", "Bram");
                    var dice = new Pair<int>(3, 9);
                    Console.WriteLine(duel);
                    Console.WriteLine(duel.Swapped());
                    Console.WriteLine(dice);
                    Console.WriteLine(dice.Swapped());

                    class Pair<T>(T first, T second)
                    {
                        public T First { get; } = first;

                        public T Second { get; } = second;

                        public Pair<T> Swapped() => new(Second, First);

                        public override string ToString() => $"({First}, {Second})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A loot bag that knows its loot",
                Prompt = """
                    `LootBag` stores `object`s, so someone slipped 25 gold into the pelt bag, and the program crashes with an **InvalidCastException** when it reads it back. Make it `LootBag<T>`, holding a `T[]`, with `Put(int slot, T item)` and `T Get(int slot)`. Use a `LootBag<string>` for pelts and a `LootBag<int>` for coins. The compiler will now refuse the 25 in the pelt bag: put `Sinew` in that slot instead, and remove every cast. It should print:

                    ```
                    Pelt bag 1: Wolf pelt
                    Pelt bag 2: Fang
                    Pelt bag 3: Sinew
                    Coins: 65
                    ```
                    """,
                StarterCode = """
                    var pelts = new LootBag(3);
                    pelts.Put(0, "Wolf pelt");
                    pelts.Put(1, "Fang");
                    pelts.Put(2, 25);

                    var coins = new LootBag(2);
                    coins.Put(0, 25);
                    coins.Put(1, 40);

                    for (int i = 0; i < 3; i++)
                    {
                        string loot = (string)pelts.Get(i);
                        Console.WriteLine($"Pelt bag {i + 1}: {loot}");
                    }

                    int total = (int)coins.Get(0) + (int)coins.Get(1);
                    Console.WriteLine($"Coins: {total}");

                    class LootBag(int size)
                    {
                        private readonly object[] _items = new object[size];

                        public void Put(int slot, object item) => _items[slot] = item;

                        public object Get(int slot) => _items[slot];
                    }
                    """,
                ExpectedOutput = "Pelt bag 1: Wolf pelt\nPelt bag 2: Fang\nPelt bag 3: Sinew\nCoins: 65",
                MustContain = ["class LootBag<T>", "new LootBag<string>(3)", "new LootBag<int>(2)"],
                MustNotContain = ["object", "(string)", "(int)"],
                Hint = "Every object in the class becomes T, including new T[size]. Outside, the two bags get their type arguments, and Get already returns the right type.",
                Solution = """
                    var pelts = new LootBag<string>(3);
                    pelts.Put(0, "Wolf pelt");
                    pelts.Put(1, "Fang");
                    pelts.Put(2, "Sinew");

                    var coins = new LootBag<int>(2);
                    coins.Put(0, 25);
                    coins.Put(1, 40);

                    for (int i = 0; i < 3; i++)
                    {
                        string loot = pelts.Get(i);
                        Console.WriteLine($"Pelt bag {i + 1}: {loot}");
                    }

                    int total = coins.Get(0) + coins.Get(1);
                    Console.WriteLine($"Coins: {total}");

                    class LootBag<T>(int size)
                    {
                        private readonly T[] _items = new T[size];

                        public void Put(int slot, T item) => _items[slot] = item;

                        public T Get(int slot) => _items[slot];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The trophy wall",
                Prompt = """
                    Write `class Shelf<T>(int capacity)` with:

                    - a private `T[]` of that capacity, and a `Count` of how many items are on it;
                    - `bool Add(T item)`, which puts the item in the next free place and returns `true`, or returns `false` when the shelf is full;
                    - `string Describe()`, which returns the count, the capacity and the items, as in `2/3: 12, 30`.

                    It should print:

                    ```
                    True
                    True
                    False
                    2/2: Wolf-king's jaw, Bog witch's lantern
                    2/3: 12, 30
                    ```
                    """,
                StarterCode = """
                    var wall = new Shelf<Trophy>(2);
                    Console.WriteLine(wall.Add(new Trophy("Wolf-king's jaw")));
                    Console.WriteLine(wall.Add(new Trophy("Bog witch's lantern")));
                    Console.WriteLine(wall.Add(new Trophy("Cracked crown")));
                    Console.WriteLine(wall.Describe());

                    var tally = new Shelf<int>(3);
                    tally.Add(12);
                    tally.Add(30);
                    Console.WriteLine(tally.Describe());

                    record Trophy(string Name)
                    {
                        public override string ToString() => Name;
                    }
                    """,
                ExpectedOutput = "True\nTrue\nFalse\n2/2: Wolf-king's jaw, Bog witch's lantern\n2/3: 12, 30",
                MustContain = ["class Shelf<T>(int capacity)"],
                Hint = "Keep the items in private readonly T[] _items = new T[capacity];. Count is the index of the next free place. For Describe, _items[..Count] is just the filled part, and string.Join(\", \", ...) joins any array.",
                Solution = """
                    var wall = new Shelf<Trophy>(2);
                    Console.WriteLine(wall.Add(new Trophy("Wolf-king's jaw")));
                    Console.WriteLine(wall.Add(new Trophy("Bog witch's lantern")));
                    Console.WriteLine(wall.Add(new Trophy("Cracked crown")));
                    Console.WriteLine(wall.Describe());

                    var tally = new Shelf<int>(3);
                    tally.Add(12);
                    tally.Add(30);
                    Console.WriteLine(tally.Describe());

                    record Trophy(string Name)
                    {
                        public override string ToString() => Name;
                    }

                    class Shelf<T>(int capacity)
                    {
                        private readonly T[] _items = new T[capacity];

                        public int Count { get; private set; }

                        public bool Add(T item)
                        {
                            if (Count == _items.Length)
                            {
                                return false;
                            }

                            _items[Count] = item;
                            Count++;
                            return true;
                        }

                        public string Describe() => $"{Count}/{_items.Length}: {string.Join(", ", _items[..Count])}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.1.d1",
                Prompt = "This should print `Total power: 30`. The compiler says **CS1061**: 'T' does not contain a definition for 'Power' and no accessible extension method 'Power' accepting a first argument of type 'T' could be found (are you missing a using directive or an assembly reference?).",
                BrokenCode = """
                    Gem[] gems = [new Gem("Ember opal", 12), new Gem("Frost jade", 18)];
                    Console.WriteLine($"Total power: {TotalPower(gems)}");

                    static int TotalPower<T>(T[] items)
                    {
                        int total = 0;
                        foreach (T item in items)
                        {
                            total += item.Power;
                        }

                        return total;
                    }

                    record Gem(string Name, int Power);
                    """,
                ExpectedOutput = "Total power: 30",
                Hint = "Adding up Power only makes sense for gems. Generics are for code that works the same for every type. Does this method need to be generic at all?",
                Solution = """
                    Gem[] gems = [new Gem("Ember opal", 12), new Gem("Frost jade", 18)];
                    Console.WriteLine($"Total power: {TotalPower(gems)}");

                    static int TotalPower(Gem[] gems)
                    {
                        int total = 0;
                        foreach (Gem gem in gems)
                        {
                            total += gem.Power;
                        }

                        return total;
                    }

                    record Gem(string Name, int Power);
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.1.d2",
                Prompt = "The purse should hold 250 gold, so this should print `Gold after the reward: 300`. The compiler says **CS0029**: Cannot implicitly convert type 'string' to 'int'.",
                BrokenCode = """
                    var purse = new Slot<string>("250");
                    int gold = purse.Item + 50;
                    Console.WriteLine($"Gold after the reward: {gold}");

                    class Slot<T>(T item)
                    {
                        public T Item { get; } = item;
                    }
                    """,
                ExpectedOutput = "Gold after the reward: 300",
                Hint = "The type argument decides what Item is. Here it's a string, so + 50 joins text. What should a purse of gold hold?",
                Solution = """
                    var purse = new Slot<int>(250);
                    int gold = purse.Item + 50;
                    Console.WriteLine($"Gold after the reward: {gold}");

                    class Slot<T>(T item)
                    {
                        public T Item { get; } = item;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In `class Slot<T>`, what is `T`?",
                null,
                ["A type parameter: a blank for a type, filled in by whoever uses the class", "A variable that holds the item", "Short for Trophy", "A keyword meaning \"any object\""],
                0,
                "T stands for a type that isn't chosen yet. Slot<Gem> fills it with Gem."),
            new QuizQuestion(
                "Why is `Slot<int>` better than a slot that stores `object`?",
                null,
                ["No casts, mistakes caught while compiling, and the int isn't boxed", "It uses less code at the call site, but is otherwise the same", "object can't hold an int", "Slot<int> can hold any type, not just ints"],
                0,
                "With object you cast on every read, the compiler can't check the casts, and value types are boxed."),
            new QuizQuestion(
                "What happens with `new Slot<Gem>(new Trophy(\"Antler\"))`?",
                null,
                ["Error CS1503: a Trophy can't be converted to a Gem", "It works: the slot becomes a Slot<Trophy>", "It compiles, then crashes with an InvalidCastException", "The slot holds null"],
                0,
                "Slot<Gem>'s constructor takes a Gem, so the compiler refuses anything else."),
            new QuizQuestion(
                "Inside `Slot<T>`, which of these compiles for any `T`?",
                null,
                ["Item.ToString()", "Item.Name", "Item + Item", "Item.Length"],
                0,
                "Every type has ToString. Name, + and Length only exist on some types, so they need a constraint (lesson 2.14.4)."),
            new QuizQuestion(
                "In `Slot<Gem>`, what is `Gem`?",
                null,
                ["The type argument", "The type parameter", "The generic type", "A constraint"],
                0,
                "Slot<T> is the generic type with type parameter T. Slot<Gem> is a constructed type, and Gem is the argument that fills T."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.1.c1", "What problem do generics solve?", "Writing code for many types without copying it for each one, and without object, which needs casts, boxes value types and fails at run time."),
            new RecapCard("2.14.1.c2", "Type parameter or type argument?", "In class Slot<T>, T is the type parameter. In Slot<Gem>, Gem is the type argument that fills it."),
            new RecapCard("2.14.1.c3", "What can code do with a T it knows nothing about?", "Store it, pass it on, return it, and use what every type has, such as ToString and Equals. Anything more needs a constraint."),
        ],
    };

    private static LessonContent GenericClasses() => new()
    {
        LessonId = "2.14.2",
        Concept = """
            Lesson 2.14.1's `Slot<T>` held one item. A real **generic class** has fields, properties, constructors and methods, and every one of them can use `T`:

            ```
            class Stash<T>(int capacity)
            {
                private readonly T[] _items = new T[capacity];

                public int Count { get; private set; }

                public bool Add(T item) { ... }

                public T Take() { ... }
            }
            ```

            Think of a supply cart. Whether it carries arrows, potions or bread, it's the same cart: the same axles, the same load limit, the same rules for loading and unloading. The cargo changes; the cart doesn't.

            **Where `T` can go.** Anywhere a type can: fields, properties, parameters, return types, local variables, arrays (`T[]`, made with `new T[capacity]`) and other generic types (`Slot<T>`).

            **The constructor doesn't repeat it.** Inside the class, a constructor is written `public Stash(int capacity)`, with no `<T>`: the `<T>` belongs to the class's name. Callers supply it: `new Stash<Arrow>(20)`, or `Stash<Arrow> quiver = new(20);` with target-typed `new` (lesson 2.1.8). A constructor call never works out the type argument for you, so `new Stash(20)` is **CS0305**.

            **Inside the class, `Stash<T>` means "this kind".** A method can take or return another `Stash<T>`, meaning a stash of the same type as this one. `Stash<Arrow>`'s methods take `Stash<Arrow>`s; `Stash<Potion>`'s take `Stash<Potion>`s.

            **Each constructed type is its own type.** `Stash<Arrow>` and `Stash<Potion>` are different types, and you can't assign one to the other (**CS0029**). That goes for static members too: **each constructed type has its own copy of every static field and property**. A `static int Made` counter in `Crate<T>` keeps one count for `Crate<Potion>` and a separate one for `Crate<Gem>`.

            **Records and structs can be generic.** `record Labelled<T>(string Label, T Value);` and `struct Pair<T>` work the same way, with the usual record and struct behaviour on top.

            **Inheritance.** A class can derive from a constructed type and fix `T` for good: `class Quiver : Stash<Arrow>`. Inside `Quiver`, every item is an `Arrow`, so arrow members work. Or a generic class can pass its own parameter on: `class Pack<T> : Stash<T>`.

            **What `T` starts as.** A new `T[]` is filled with `T`'s default value: null for reference types, `0` for `int`, `false` for `bool`. Lesson 2.14.8 covers `default`. And you can't write `new T()` to make one yourself, because not every type has a constructor with no parameters (**CS0304**). Ask the caller for an item instead, or see lesson 2.14.4's `new()` constraint.

            **Nesting.** `Stash<Slot<Gem>>` is a stash of gem slots. Read it from the inside out.

            **Errors to know:**

            - **CS0305**: Using the generic type 'Stash<T>' requires 1 type arguments.
            - **CS0029**: Cannot implicitly convert type 'Stash<Arrow>' to 'Stash<Potion>'.
            - **CS0304**: Cannot create an instance of the variable type 'T' because it does not have the new() constraint.
            - **CS1061**: 'T' does not contain a definition for 'Damage'. The generic class can't use an arrow's members; a class that derives from `Stash<Arrow>` can.
            """,
        UnderTheHood = """
            **A type object per constructed type.** At run time, `Stash<Arrow>` and `Stash<Potion>` each get their own type object, the thing `GetType()` returns (lesson 2.6.9). That's where static fields live, which is why each constructed type has its own. A static constructor (lesson 2.3.6) runs once per constructed type, too, the first time that type is used.

            **`typeof(T)` works.** Because .NET keeps type arguments at run time, code inside the class can ask what `T` is: `typeof(T).Name` is `"Arrow"` in a `Stash<Arrow>`. Even the machine code that reference types share (lesson 2.14.1) can find out which `T` it's working for, from the object's own type or from a hidden extra argument, so it always knows.

            **Arity is part of the name.** `Stash<T>` is compiled as `Stash` with a backtick and `1` after it, and a `Pair<TFirst, TSecond>` would end in `2`. So a non-generic `Stash` and a generic `Stash<T>` can live side by side, and .NET does exactly this: `Nullable` is a static class of helpers, and `Nullable<T>` is the struct behind `int?` (lesson 2.13.2).

            **Generic structs avoid boxing.** A `Pair<int>` struct stores two real `int`s, inline, with no box and no reference to follow. Generic value types are how .NET builds fast containers such as `Nullable<T>`.

            **No `new T()`, and why.** `new T[capacity]` is fine: making an array only needs to know how big each element is, and the runtime knows that for every `T`. Making a single `T` needs a constructor, and the compiler can't promise one exists until a constraint says so.
            """,
        Examples =
        [
            new WorkedExample(
                "A stash for anything",
                """
                var quiver = new Stash<Arrow>(3);
                quiver.Add(new Arrow("Ember", 6));
                quiver.Add(new Arrow("Barbed", 4));
                Console.WriteLine($"Arrows: {quiver.Count}");

                Arrow next = quiver.Take();
                Console.WriteLine($"You nock a {next.Kind} arrow ({next.Damage} damage).");

                var coins = new Stash<int>(2);
                coins.Add(40);
                coins.Add(15);
                Console.WriteLine($"Last coin pile: {coins.Take()}");

                class Stash<T>(int capacity)
                {
                    private readonly T[] _items = new T[capacity];

                    public int Count { get; private set; }

                    public bool Add(T item)
                    {
                        if (Count == _items.Length)
                        {
                            return false;
                        }

                        _items[Count] = item;
                        Count++;
                        return true;
                    }

                    public T Take()
                    {
                        Count--;
                        return _items[Count];
                    }
                }

                record Arrow(string Kind, int Damage);
                """,
                """
                It prints:

                ```
                Arrows: 2
                You nock a Barbed arrow (4 damage).
                Last coin pile: 15
                ```

                - `T` appears four times: in the array field, in `new T[capacity]`, as `Add`'s parameter and as `Take`'s return type.
                - `Count` is an ordinary `int`. Not everything in a generic class has to involve `T`.
                - `Take` gives back the last item added, so the Barbed arrow comes out first, like taking the top plate from a pile.
                - The same class holds arrows and coins, and each `Take` returns the right type: an `Arrow`, then an `int`.

                Call `coins.Take()` three times. The third call tries to read index -1 and throws an IndexOutOfRangeException. A real stash would check `Count` first; exercise 4 adds that.
                """),
            new WorkedExample(
                "Every constructed type is its own type",
                """
                var healing = new Crate<Potion>(new Potion("Healing", 25));
                var antidote = new Crate<Potion>(new Potion("Antidote", 0));
                var opal = new Crate<Gem>(new Gem("Ember opal"));

                Console.WriteLine($"Potion crates: {Crate<Potion>.Made}");
                Console.WriteLine($"Gem crates: {Crate<Gem>.Made}");
                Console.WriteLine(healing.Describe());
                Console.WriteLine(opal.Describe());

                class Crate<T>
                {
                    public Crate(T contents)
                    {
                        Contents = contents;
                        Made++;
                    }

                    public static int Made { get; private set; }

                    public T Contents { get; }

                    public string Describe() => $"A crate of {typeof(T).Name}: {Contents}";
                }

                record Potion(string Name, int Heal);

                record Gem(string Name);
                """,
                """
                It prints:

                ```
                Potion crates: 2
                Gem crates: 1
                A crate of Potion: Potion { Name = Healing, Heal = 25 }
                A crate of Gem: Gem { Name = Ember opal }
                ```

                - The constructor is `public Crate(T contents)`, with no `<T>` after `Crate`.
                - `Made` is static, but `Crate<Potion>` and `Crate<Gem>` each have their own. Two potion crates were made and one gem crate, and the counts stay apart.
                - `typeof(T).Name` reads the type argument while the program runs. Generic types remember what they were made with.

                Add `Crate<Gem> wrong = healing;`. It's CS0029: a crate of potions isn't a crate of gems, even though both come from the same class.
                """),
            new WorkedExample(
                "A class that fixes T for good",
                """
                var quiver = new Quiver(3);
                quiver.Add(new Arrow("Ember", 6));
                quiver.Add(new Arrow("Barbed", 4));
                Console.WriteLine($"Arrows: {quiver.Count}, total damage: {quiver.TotalDamage()}");

                class Stash<T>(int capacity)
                {
                    private readonly T[] _items = new T[capacity];

                    public int Count { get; private set; }

                    public bool Add(T item)
                    {
                        if (Count == _items.Length)
                        {
                            return false;
                        }

                        _items[Count] = item;
                        Count++;
                        return true;
                    }

                    protected T ItemAt(int index) => _items[index];
                }

                class Quiver(int capacity) : Stash<Arrow>(capacity)
                {
                    public int TotalDamage()
                    {
                        int total = 0;
                        for (int i = 0; i < Count; i++)
                        {
                            total += ItemAt(i).Damage;
                        }

                        return total;
                    }
                }

                record Arrow(string Kind, int Damage);
                """,
                """
                It prints:

                ```
                Arrows: 2, total damage: 10
                ```

                - `Quiver : Stash<Arrow>` inherits everything from the stash, with `T` fixed as `Arrow`. Its `Add` takes an `Arrow`, and its `ItemAt` returns one.
                - That's why `ItemAt(i).Damage` compiles in `Quiver`. Inside `Stash<T>` it wouldn't: a `T` has no `Damage`.
                - `ItemAt` is `protected` (lesson 2.4.4), so the quiver can read the items without exposing the array to everyone.

                Move `TotalDamage` into `Stash<T>` itself, and the compiler says CS1061: 'T' does not contain a definition for 'Damage'.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                new Crate<int>(1);
                new Crate<int>(2);
                new Crate<string>("lid");
                Console.WriteLine(Crate<int>.Made);
                Console.WriteLine(Crate<string>.Made);

                class Crate<T>
                {
                    public Crate(T contents)
                    {
                        Contents = contents;
                        Made++;
                    }

                    public static int Made { get; private set; }

                    public T Contents { get; }
                }
                """,
                "What does this print?",
                ["2, then 1", "3, then 3", "2, then 2", "Error: generic classes can't have static members"],
                0,
                "Each constructed type has its own static members. Crate<int>.Made counts only the int crates."),
            new PredictQuestion(
                """
                var shelf = new Shelf<string>(3);
                Console.WriteLine(shelf.First is null);
                var tally = new Shelf<int>(3);
                Console.WriteLine(tally.First);

                class Shelf<T>(int size)
                {
                    private readonly T[] _items = new T[size];

                    public T First => _items[0];
                }
                """,
                "What does this print?",
                ["True, then 0", "True, then an empty line", "False, then 0", "It crashes: the arrays are empty"],
                0,
                "A new T[] holds T's default value in every slot: null for string, 0 for int."),
            new PredictQuestion(
                """
                var quiver = new Stash<Arrow>(4);
                Stash<Potion> belt = quiver;

                class Stash<T>(int capacity)
                {
                    private readonly T[] _items = new T[capacity];
                }

                record Arrow(string Kind);

                record Potion(string Name);
                """,
                "What happens?",
                ["Error CS0029: a Stash<Arrow> isn't a Stash<Potion>", "It works: they're both stashes", "It compiles, then crashes with an InvalidCastException", "belt becomes an empty stash of potions"],
                0,
                "Stash<Arrow> and Stash<Potion> are different types made from the same generic class, and neither converts to the other."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it generic",
                Prompt = """
                    `ArrowStash` only holds arrows, so the potion belt won't compile. Turn it into `class Stash<T>(int capacity)`, holding `private readonly T[] _items`, so it carries anything. It should print:

                    ```
                    Arrows: 2, potions: 1
                    Top arrow: Barbed
                    Top potion: Healing
                    ```
                    """,
                StarterCode = """
                    var quiver = new Stash<Arrow>(3);
                    quiver.Add(new Arrow("Ember", 6));
                    quiver.Add(new Arrow("Barbed", 4));

                    var belt = new Stash<Potion>(2);
                    belt.Add(new Potion("Healing", 25));

                    Console.WriteLine($"Arrows: {quiver.Count}, potions: {belt.Count}");
                    Console.WriteLine($"Top arrow: {quiver.Peek().Kind}");
                    Console.WriteLine($"Top potion: {belt.Peek().Name}");

                    class ArrowStash(int capacity)
                    {
                        private readonly Arrow[] _items = new Arrow[capacity];

                        public int Count { get; private set; }

                        public void Add(Arrow item)
                        {
                            _items[Count] = item;
                            Count++;
                        }

                        public Arrow Peek() => _items[Count - 1];
                    }

                    record Arrow(string Kind, int Damage);

                    record Potion(string Name, int Heal);
                    """,
                ExpectedOutput = "Arrows: 2, potions: 1\nTop arrow: Barbed\nTop potion: Healing",
                MustContain = ["class Stash<T>(int capacity)", "private readonly T[] _items"],
                MustNotContain = ["ArrowStash"],
                Hint = "Every Arrow inside the class becomes T, including new T[capacity]. Count has nothing to do with arrows, so it stays an int.",
                Solution = """
                    var quiver = new Stash<Arrow>(3);
                    quiver.Add(new Arrow("Ember", 6));
                    quiver.Add(new Arrow("Barbed", 4));

                    var belt = new Stash<Potion>(2);
                    belt.Add(new Potion("Healing", 25));

                    Console.WriteLine($"Arrows: {quiver.Count}, potions: {belt.Count}");
                    Console.WriteLine($"Top arrow: {quiver.Peek().Kind}");
                    Console.WriteLine($"Top potion: {belt.Peek().Name}");

                    class Stash<T>(int capacity)
                    {
                        private readonly T[] _items = new T[capacity];

                        public int Count { get; private set; }

                        public void Add(T item)
                        {
                            _items[Count] = item;
                            Count++;
                        }

                        public T Peek() => _items[Count - 1];
                    }

                    record Arrow(string Kind, int Damage);

                    record Potion(string Name, int Heal);
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Room for one more?",
                Prompt = """
                    The belt has room for two potions, and the third `Add` crashes with an **IndexOutOfRangeException**. Make `Add` return `false`, and store nothing, when the stash is full. It should print:

                    ```
                    True
                    True
                    False
                    Potions: 2
                    ```
                    """,
                StarterCode = """
                    var belt = new Stash<Potion>(2);
                    Console.WriteLine(belt.Add(new Potion("Healing", 25)));
                    Console.WriteLine(belt.Add(new Potion("Antidote", 0)));
                    Console.WriteLine(belt.Add(new Potion("Fire ward", 0)));
                    Console.WriteLine($"Potions: {belt.Count}");

                    class Stash<T>(int capacity)
                    {
                        private readonly T[] _items = new T[capacity];

                        public int Count { get; private set; }

                        public bool Add(T item)
                        {
                            _items[Count] = item;
                            Count++;
                            return true;
                        }
                    }

                    record Potion(string Name, int Heal);
                    """,
                ExpectedOutput = "True\nTrue\nFalse\nPotions: 2",
                Hint = "The stash is full when Count equals _items.Length. Check that first, with a guard clause.",
                Solution = """
                    var belt = new Stash<Potion>(2);
                    Console.WriteLine(belt.Add(new Potion("Healing", 25)));
                    Console.WriteLine(belt.Add(new Potion("Antidote", 0)));
                    Console.WriteLine(belt.Add(new Potion("Fire ward", 0)));
                    Console.WriteLine($"Potions: {belt.Count}");

                    class Stash<T>(int capacity)
                    {
                        private readonly T[] _items = new T[capacity];

                        public int Count { get; private set; }

                        public bool Add(T item)
                        {
                            if (Count == _items.Length)
                            {
                                return false;
                            }

                            _items[Count] = item;
                            Count++;
                            return true;
                        }
                    }

                    record Potion(string Name, int Heal);
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e3",
                Tier = ExerciseTier.Core,
                Title = "One count per kind",
                Prompt = """
                    The crates should count themselves, but `Crate<T>` has no `Made` yet, so the program won't compile. Add `public static int Made { get; private set; }` and add 1 to it in the constructor. Each constructed type keeps its own count. It should print:

                    ```
                    Potion crates: 2
                    Gem crates: 1
                    ```
                    """,
                StarterCode = """
                    new Crate<Potion>(new Potion("Healing", 25));
                    new Crate<Potion>(new Potion("Antidote", 0));
                    new Crate<Gem>(new Gem("Ember opal"));

                    Console.WriteLine($"Potion crates: {Crate<Potion>.Made}");
                    Console.WriteLine($"Gem crates: {Crate<Gem>.Made}");

                    class Crate<T>
                    {
                        public Crate(T contents)
                        {
                            Contents = contents;
                        }

                        public T Contents { get; }
                    }

                    record Potion(string Name, int Heal);

                    record Gem(string Name);
                    """,
                ExpectedOutput = "Potion crates: 2\nGem crates: 1",
                MustContain = ["public static int Made"],
                Hint = "Made++; in the constructor. Crate<Potion>.Made and Crate<Gem>.Made are two separate properties at run time.",
                Solution = """
                    new Crate<Potion>(new Potion("Healing", 25));
                    new Crate<Potion>(new Potion("Antidote", 0));
                    new Crate<Gem>(new Gem("Ember opal"));

                    Console.WriteLine($"Potion crates: {Crate<Potion>.Made}");
                    Console.WriteLine($"Gem crates: {Crate<Gem>.Made}");

                    class Crate<T>
                    {
                        public Crate(T contents)
                        {
                            Contents = contents;
                            Made++;
                        }

                        public static int Made { get; private set; }

                        public T Contents { get; }
                    }

                    record Potion(string Name, int Heal);

                    record Gem(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Look before you take",
                Prompt = """
                    Add two members to `Stash<T>`:

                    - `public bool IsEmpty`, true when there's nothing in it;
                    - `public T Peek()`, returning the top item without removing it.

                    It should print:

                    ```
                    Empty: True
                    Empty: False
                    On top: Barbed
                    Still there: 2
                    ```
                    """,
                StarterCode = """
                    var quiver = new Stash<Arrow>(3);
                    Console.WriteLine($"Empty: {quiver.IsEmpty}");
                    quiver.Add(new Arrow("Ember", 6));
                    quiver.Add(new Arrow("Barbed", 4));
                    Console.WriteLine($"Empty: {quiver.IsEmpty}");
                    Console.WriteLine($"On top: {quiver.Peek().Kind}");
                    Console.WriteLine($"Still there: {quiver.Count}");

                    class Stash<T>(int capacity)
                    {
                        private readonly T[] _items = new T[capacity];

                        public int Count { get; private set; }

                        public void Add(T item)
                        {
                            _items[Count] = item;
                            Count++;
                        }
                    }

                    record Arrow(string Kind, int Damage);
                    """,
                ExpectedOutput = "Empty: True\nEmpty: False\nOn top: Barbed\nStill there: 2",
                MustContain = ["public bool IsEmpty", "public T Peek()"],
                Hint = "IsEmpty is a computed property, Count == 0. The top item is at index Count - 1, and Peek doesn't change Count.",
                Solution = """
                    var quiver = new Stash<Arrow>(3);
                    Console.WriteLine($"Empty: {quiver.IsEmpty}");
                    quiver.Add(new Arrow("Ember", 6));
                    quiver.Add(new Arrow("Barbed", 4));
                    Console.WriteLine($"Empty: {quiver.IsEmpty}");
                    Console.WriteLine($"On top: {quiver.Peek().Kind}");
                    Console.WriteLine($"Still there: {quiver.Count}");

                    class Stash<T>(int capacity)
                    {
                        private readonly T[] _items = new T[capacity];

                        public int Count { get; private set; }

                        public bool IsEmpty => Count == 0;

                        public void Add(T item)
                        {
                            _items[Count] = item;
                            Count++;
                        }

                        public T Peek() => _items[Count - 1];
                    }

                    record Arrow(string Kind, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A quiver is a stash of arrows",
                Prompt = """
                    Write `class Quiver(int capacity) : Stash<Arrow>(capacity)` with a method `int TotalDamage()` that adds up the damage of every arrow in it, using the protected `ItemAt`. It should print:

                    ```
                    Arrows: 3
                    Total damage: 15
                    ```
                    """,
                StarterCode = """
                    var quiver = new Quiver(4);
                    quiver.Add(new Arrow("Ember", 6));
                    quiver.Add(new Arrow("Barbed", 4));
                    quiver.Add(new Arrow("Bodkin", 5));
                    Console.WriteLine($"Arrows: {quiver.Count}");
                    Console.WriteLine($"Total damage: {quiver.TotalDamage()}");

                    class Stash<T>(int capacity)
                    {
                        private readonly T[] _items = new T[capacity];

                        public int Count { get; private set; }

                        public void Add(T item)
                        {
                            _items[Count] = item;
                            Count++;
                        }

                        protected T ItemAt(int index) => _items[index];
                    }

                    record Arrow(string Kind, int Damage);
                    """,
                ExpectedOutput = "Arrows: 3\nTotal damage: 15",
                MustContain = [": Stash<Arrow>(capacity)", "int TotalDamage()"],
                Hint = "Inside Quiver, T is Arrow, so ItemAt(i) returns an Arrow and .Damage works. Loop from 0 to Count.",
                Solution = """
                    var quiver = new Quiver(4);
                    quiver.Add(new Arrow("Ember", 6));
                    quiver.Add(new Arrow("Barbed", 4));
                    quiver.Add(new Arrow("Bodkin", 5));
                    Console.WriteLine($"Arrows: {quiver.Count}");
                    Console.WriteLine($"Total damage: {quiver.TotalDamage()}");

                    class Stash<T>(int capacity)
                    {
                        private readonly T[] _items = new T[capacity];

                        public int Count { get; private set; }

                        public void Add(T item)
                        {
                            _items[Count] = item;
                            Count++;
                        }

                        protected T ItemAt(int index) => _items[index];
                    }

                    class Quiver(int capacity) : Stash<Arrow>(capacity)
                    {
                        public int TotalDamage()
                        {
                            int total = 0;
                            for (int i = 0; i < Count; i++)
                            {
                                total += ItemAt(i).Damage;
                            }

                            return total;
                        }
                    }

                    record Arrow(string Kind, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Labelled values",
                Prompt = """
                    Write a generic positional record, `record Labelled<T>(string Label, T Value)`, and override its `ToString` to return `Label: Value`. Records compare by value, and that works with any `T`. It should print:

                    ```
                    Gold: 250
                    Socket: Gem { Name = Ember opal }
                    Title: the Bold
                    True
                    ```
                    """,
                StarterCode = """
                    var gold = new Labelled<int>("Gold", 250);
                    var socket = new Labelled<Gem>("Socket", new Gem("Ember opal"));
                    var title = new Labelled<string>("Title", "the Bold");
                    Console.WriteLine(gold);
                    Console.WriteLine(socket);
                    Console.WriteLine(title);
                    Console.WriteLine(gold == new Labelled<int>("Gold", 250));

                    record Gem(string Name);
                    """,
                ExpectedOutput = "Gold: 250\nSocket: Gem { Name = Ember opal }\nTitle: the Bold\nTrue",
                MustContain = ["record Labelled<T>(string Label, T Value)"],
                Hint = "The record needs a body to hold the override: { public override string ToString() => $\"{Label}: {Value}\"; }.",
                Solution = """
                    var gold = new Labelled<int>("Gold", 250);
                    var socket = new Labelled<Gem>("Socket", new Gem("Ember opal"));
                    var title = new Labelled<string>("Title", "the Bold");
                    Console.WriteLine(gold);
                    Console.WriteLine(socket);
                    Console.WriteLine(title);
                    Console.WriteLine(gold == new Labelled<int>("Gold", 250));

                    record Gem(string Name);

                    record Labelled<T>(string Label, T Value)
                    {
                        public override string ToString() => $"{Label}: {Value}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Swap with a matching slot",
                Prompt = """
                    Add `public void SwapWith(Slot<T> other)` to `Slot<T>`: it trades items with another slot of the same type. Inside the class, `Slot<T>` means a slot of the same `T`, so a `Slot<string>` can only swap with another `Slot<string>`. It should print:

                    ```
                    Left: Frost jade, right: Ember opal
                    Dice: 9 and 3
                    ```
                    """,
                StarterCode = """
                    var left = new Slot<string>("Ember opal");
                    var right = new Slot<string>("Frost jade");
                    left.SwapWith(right);
                    Console.WriteLine($"Left: {left.Item}, right: {right.Item}");

                    var first = new Slot<int>(3);
                    var second = new Slot<int>(9);
                    first.SwapWith(second);
                    Console.WriteLine($"Dice: {first.Item} and {second.Item}");

                    class Slot<T>(T item)
                    {
                        public T Item { get; private set; } = item;
                    }
                    """,
                ExpectedOutput = "Left: Frost jade, right: Ember opal\nDice: 9 and 3",
                MustContain = ["public void SwapWith(Slot<T> other)"],
                Hint = "Keep this slot's item in a T held, copy other.Item into Item, then put held into other.Item. The private setter is fine: other is the same class.",
                Solution = """
                    var left = new Slot<string>("Ember opal");
                    var right = new Slot<string>("Frost jade");
                    left.SwapWith(right);
                    Console.WriteLine($"Left: {left.Item}, right: {right.Item}");

                    var first = new Slot<int>(3);
                    var second = new Slot<int>(9);
                    first.SwapWith(second);
                    Console.WriteLine($"Dice: {first.Item} and {second.Item}");

                    class Slot<T>(T item)
                    {
                        public T Item { get; private set; } = item;

                        public void SwapWith(Slot<T> other)
                        {
                            T held = Item;
                            Item = other.Item;
                            other.Item = held;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The combat log",
                Prompt = """
                    A combat log only shows the last few lines. Write `class RecentLog<T>(int size)`:

                    - `Add(T entry)` stores the entry. Once the log is full, each new entry replaces the oldest one.
                    - `T[] Recent()` returns the entries it holds, oldest first.

                    Keep the entries in a `T[]` of that size, with the index of the next place to write, wrapping round to 0 with `%`. It should print:

                    ```
                    The wolf bites - 9 damage.
                    Bram raises his shield.
                    Ayla strikes - 16 damage.
                    4
                    17, 9
                    ```
                    """,
                StarterCode = """
                    var log = new RecentLog<string>(3);
                    log.Add("Ayla strikes - 14 damage.");
                    log.Add("The wolf bites - 9 damage.");
                    log.Add("Bram raises his shield.");
                    log.Add("Ayla strikes - 16 damage.");
                    foreach (string line in log.Recent())
                    {
                        Console.WriteLine(line);
                    }

                    var rolls = new RecentLog<int>(2);
                    rolls.Add(4);
                    Console.WriteLine(string.Join(", ", rolls.Recent()));
                    rolls.Add(17);
                    rolls.Add(9);
                    Console.WriteLine(string.Join(", ", rolls.Recent()));
                    """,
                ExpectedOutput = "The wolf bites - 9 damage.\nBram raises his shield.\nAyla strikes - 16 damage.\n4\n17, 9",
                MustContain = ["class RecentLog<T>(int size)"],
                Hint = "Keep a Count that stops growing at the array's length. The oldest entry is at (_next - Count + length) % length, and the i-th oldest is i places after it, also wrapped with %.",
                Solution = """
                    var log = new RecentLog<string>(3);
                    log.Add("Ayla strikes - 14 damage.");
                    log.Add("The wolf bites - 9 damage.");
                    log.Add("Bram raises his shield.");
                    log.Add("Ayla strikes - 16 damage.");
                    foreach (string line in log.Recent())
                    {
                        Console.WriteLine(line);
                    }

                    var rolls = new RecentLog<int>(2);
                    rolls.Add(4);
                    Console.WriteLine(string.Join(", ", rolls.Recent()));
                    rolls.Add(17);
                    rolls.Add(9);
                    Console.WriteLine(string.Join(", ", rolls.Recent()));

                    class RecentLog<T>(int size)
                    {
                        private readonly T[] _entries = new T[size];
                        private int _next;

                        public int Count { get; private set; }

                        public void Add(T entry)
                        {
                            _entries[_next] = entry;
                            _next = (_next + 1) % _entries.Length;
                            if (Count < _entries.Length)
                            {
                                Count++;
                            }
                        }

                        public T[] Recent()
                        {
                            var recent = new T[Count];
                            int oldest = (_next - Count + _entries.Length) % _entries.Length;
                            for (int i = 0; i < Count; i++)
                            {
                                recent[i] = _entries[(oldest + i) % _entries.Length];
                            }

                            return recent;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.2.d1",
                Prompt = "Every rack slot should get a 30-minute torch, so this should print `Torches: 3, 30 minutes each`. The compiler says **CS0304**: Cannot create an instance of the variable type 'T' because it does not have the new() constraint.",
                BrokenCode = """
                    var rack = new Rack<Torch>(3);
                    rack.FillAll();
                    Console.WriteLine($"Torches: {rack.Count}, {rack.First.Minutes} minutes each");

                    class Rack<T>(int size)
                    {
                        private readonly T[] _items = new T[size];

                        public int Count { get; private set; }

                        public T First => _items[0];

                        public void FillAll()
                        {
                            for (int i = 0; i < _items.Length; i++)
                            {
                                _items[i] = new T();
                                Count++;
                            }
                        }
                    }

                    record Torch(int Minutes);
                    """,
                ExpectedOutput = "Torches: 3, 30 minutes each",
                Hint = "The rack can't make a T, because it knows nothing about T's constructors. The caller knows what a torch is, so let the caller hand one over: FillAll(T item).",
                Solution = """
                    var rack = new Rack<Torch>(3);
                    rack.FillAll(new Torch(30));
                    Console.WriteLine($"Torches: {rack.Count}, {rack.First.Minutes} minutes each");

                    class Rack<T>(int size)
                    {
                        private readonly T[] _items = new T[size];

                        public int Count { get; private set; }

                        public T First => _items[0];

                        public void FillAll(T item)
                        {
                            for (int i = 0; i < _items.Length; i++)
                            {
                                _items[i] = item;
                                Count++;
                            }
                        }
                    }

                    record Torch(int Minutes);
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.2.d2",
                Prompt = "The quartermaster wants one count of every crate made, of any kind, so this should print `Crates made: 3`. It prints `Crates made: 2`.",
                BrokenCode = """
                    new Crate<Potion>(new Potion("Healing"));
                    new Crate<Potion>(new Potion("Antidote"));
                    new Crate<Gem>(new Gem("Ember opal"));
                    Console.WriteLine($"Crates made: {Crate<Potion>.Made}");

                    class Crate<T>
                    {
                        public Crate(T contents)
                        {
                            Contents = contents;
                            Made++;
                        }

                        public static int Made { get; private set; }

                        public T Contents { get; }
                    }

                    record Potion(string Name);

                    record Gem(string Name);
                    """,
                ExpectedOutput = "Crates made: 3",
                Hint = "Every constructed type has its own static members, so Crate<Potion>.Made never sees the gem crate. Keep the count somewhere that isn't generic, such as a static class CrateLedger.",
                Solution = """
                    new Crate<Potion>(new Potion("Healing"));
                    new Crate<Potion>(new Potion("Antidote"));
                    new Crate<Gem>(new Gem("Ember opal"));
                    Console.WriteLine($"Crates made: {CrateLedger.Made}");

                    static class CrateLedger
                    {
                        public static int Made { get; private set; }

                        public static void Record() => Made++;
                    }

                    class Crate<T>
                    {
                        public Crate(T contents)
                        {
                            Contents = contents;
                            CrateLedger.Record();
                        }

                        public T Contents { get; }
                    }

                    record Potion(string Name);

                    record Gem(string Name);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How do you call the constructor of `Stash<T>` for arrows?",
                null,
                ["new Stash<Arrow>(20)", "new Stash(20)", "new Stash<T>(20)", "Stash<Arrow>.new(20)"],
                0,
                "The caller supplies the type argument. A constructor call never infers it, so new Stash(20) is CS0305."),
            new QuizQuestion(
                "`Crate<T>` has `static int Made`. After you use `Crate<Potion>` and `Crate<Gem>`, how many `Made` counters are there?",
                null,
                ["Two: one per constructed type", "One, shared by every crate", "None: generic classes can't have static members", "One for each crate object"],
                0,
                "Each constructed type gets its own type object at run time, with its own static members."),
            new QuizQuestion(
                "What does `new T[3]` hold in a `Shelf<string>`?",
                null,
                ["Three nulls", "Three empty strings", "Nothing: it has length 0", "It doesn't compile without a constraint"],
                0,
                "A new array is filled with the element type's default value, and a string's default is null."),
            new QuizQuestion(
                "In `class Quiver : Stash<Arrow>`, what type does an inherited `T Take()` return?",
                null,
                ["Arrow", "T", "object", "Stash<Arrow>"],
                0,
                "Deriving from a constructed type fixes T, so everything Quiver inherits uses Arrow."),
            new QuizQuestion(
                "Why is `new T()` an error inside an ordinary `Stash<T>`?",
                null,
                ["T might not have a constructor with no parameters (CS0304)", "Generic classes can never create objects", "T is always null", "Only structs can be created with new"],
                0,
                "The compiler only allows what works for every T. A constraint (lesson 2.14.4) can promise the constructor exists."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.2.c1", "Where can T appear in a generic class?", "Anywhere a type can: fields, properties, parameters, return types, locals, arrays like T[] and other generic types like Slot<T>."),
            new RecapCard("2.14.2.c2", "Do Stash<Arrow> and Stash<Potion> share static members?", "No. Each constructed type has its own copy of every static member, and its own run of the static constructor."),
            new RecapCard("2.14.2.c3", "How is the constructor of Stash<T> written, and called?", "Written public Stash(int capacity), with no <T>. Called new Stash<Arrow>(20): the caller supplies the type argument."),
            new RecapCard("2.14.2.c4", "Can a class derive from a generic class?", "Yes. class Quiver : Stash<Arrow> fixes T as Arrow; class Pack<T> : Stash<T> passes its own T on."),
        ],
    };

    private static LessonContent GenericMethods() => new()
    {
        LessonId = "2.14.3",
        Concept = """
            A **generic method** has its own type parameter, written straight after its name:

            ```
            static T Last<T>(T[] items) => items[^1];
            ```

            One method now works for an array of any type, and each call can use a different one. The method doesn't need a generic class around it: it can live in an ordinary class, a static class, or among top-level statements as a local function. You met one in lesson 2.8.6, `Describe<T>()`, and another in lesson 2.14.1, `Swap<T>`.

            Think of a courier at the guild hall. You don't hire one courier for letters and another for parcels. You hand over whatever you've got, and the label on it says what it is.

            **Calling one.** You can name the type argument yourself, `Last<string>(names)`, but usually you don't need to. The compiler looks at the arguments and works out `T` for you. This is **type inference**: `Last(names)` with a `string[]` makes `T` a `string`, and `Last(rolls)` with an `int[]` makes it an `int`.

            **When there's nothing to infer from.** Inference only looks at the arguments, never at where the result goes. So if `T` isn't in any parameter, you must name it:

            - `Enum.GetValues<Rarity>()` takes no arguments, so `Rarity` has to be written.
            - `Quest[] none = Empty();` fails even though the result goes into a `Quest[]`: write `Empty<Quest>()`.
            - Arguments that disagree fail too. `Pair("Ayla", 3)` for a `Pair<T>(T first, T second)` gives `T` two candidates, `string` and `int`, and neither converts to the other.

            In each case the error is **CS0411**: The type arguments for method ... cannot be inferred from the usage. Try specifying the type arguments explicitly.

            **What a method can do with `T`** is the same as in a class (lesson 2.14.1): store it, pass it, return it, make a `T[]`, and use what every type has. `==` isn't on that list: two `T`s can't be compared with `==` (**CS0019**), because not every type has one. `EqualityComparer<T>.Default.Equals(a, b)` (lesson 2.10.3) works for any `T`.

            **Generic methods you can use now.** .NET is full of them, and most infer their type: `Array.Fill(belt, "Empty")`, `Array.IndexOf(party, "Bram")`, `Array.Reverse(rolls)`, `Array.Resize(ref hp, 5)` and `string.Join(", ", items)`. A few must be told: `Array.Empty<Quest>()`, `Enum.Parse<Rarity>("Rare")`.

            **Overloads.** A generic method and an ordinary one can share a name, in a class (local functions can't be overloaded). When both fit a call equally well, the compiler prefers the non-generic one, as the more specific. So you can write one general version and a special one for a single type. Name the type argument, `Announce<string>("Ayla")`, to call the generic one on purpose.

            **Methods in generic classes.** Inside `Stash<T>`, ordinary methods use the class's `T` and aren't generic themselves. A method can add a type parameter of its own as well, but give it a different name: reusing `T` is warning **CS0693**.

            **Errors to know:**

            - **CS0411**: The type arguments for method ... cannot be inferred from the usage. Name them in angle brackets.
            - **CS1503**: Argument 1: cannot convert from 'int[]' to 'string[]'. You named a type argument, and the argument doesn't match it.
            - **CS0019**: Operator '==' cannot be applied to operands of type 'T' and 'T'.
            - **CS0246**: The type or namespace name 'T' could not be found. You used `T` but forgot `<T>` after the method's name.
            """,
        UnderTheHood = """
            **Inference happens while compiling.** The compiler works out `T` from the argument types, then compiles the call exactly as if you'd written the type argument yourself. The compiled IL always names it: `Last(names)` and `Last<string>(names)` produce the same instructions. Nothing is guessed while the program runs.

            **How candidates are chosen.** Each argument whose parameter mentions `T` offers a candidate type. If they all agree, that's `T`. If they differ, the compiler looks for one candidate that all the others convert to implicitly: in `Larger(3, 2.5)`, `T` becomes `double`, because an `int` converts to a `double`. It never invents a type that wasn't a candidate, so `string` and `int` have no answer, even though both are `object`s.

            **Then overload resolution.** For a generic method, inference runs first, to see whether it fits the call at all. Then it's compared with the other overloads in the usual way. Only when two candidates fit equally well does the rule "non-generic wins" break the tie.

            **The same machine code rules.** As with generic classes, the JIT makes a separate copy of a generic method for each value type it's used with, and one shared copy for all reference types. `Last<int>` and `Last<double>` are separate machine code; `Last<string>` and `Last<Hero>` share.

            **Generic local functions** compile into ordinary generic methods with hidden names, inside the class the compiler makes for top-level statements (lesson 1.2.4). That's why they behave exactly like generic methods in a class, apart from overloading.
            """,
        Examples =
        [
            new WorkedExample(
                "One method, any array",
                """
                string[] names = ["Ayla", "Bram", "Isolde"];
                int[] rolls = [4, 17, 9];
                Gem[] gems = [new Gem("Ember opal"), new Gem("Frost jade")];

                Console.WriteLine(Last(names));
                Console.WriteLine(Last(rolls));
                Console.WriteLine(Last(gems));
                Console.WriteLine(Last<int>([1, 2, 3]));

                static T Last<T>(T[] items) => items[^1];

                record Gem(string Name);
                """,
                """
                It prints:

                ```
                Isolde
                9
                Gem { Name = Frost jade }
                3
                ```

                - `Last<T>` is written once. `<T>` after the name makes it generic, and `T[]` and the return type `T` use it.
                - In the first three calls the compiler infers `T` from the array: `string`, then `int`, then `Gem`. Each call returns the right type, so `Last(rolls)` is a real `int`.
                - The last call names `int` itself. A bare `[1, 2, 3]` has no type of its own until it has a target, so here the type argument tells the compiler what to make.

                Change the last call to `Last<string>([1, 2, 3])`. The numbers can't become strings, and the compiler refuses the collection expression.
                """),
            new WorkedExample(
                "Inferred, or named",
                """
                string[] belt = Repeat("Healing potion", 3);
                int[] pips = Repeat(6, 2);
                Console.WriteLine(string.Join(", ", belt));
                Console.WriteLine(string.Join(", ", pips));

                Console.WriteLine(KindOf<Gem>());
                Console.WriteLine(Enum.Parse<Rarity>("Rare"));

                static T[] Repeat<T>(T item, int times)
                {
                    var result = new T[times];
                    Array.Fill(result, item);
                    return result;
                }

                static string KindOf<T>() => typeof(T).Name;

                record Gem(string Name);

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                }
                """,
                """
                It prints:

                ```
                Healing potion, Healing potion, Healing potion
                6, 6
                Gem
                Rare
                ```

                - `Repeat` has `T` in a parameter, so both calls infer it: `string`, then `int`. Inside, `Array.Fill` is generic too, and infers its own `T` from `result`.
                - `KindOf<T>()` has no parameters at all, so there's nothing to infer from. The call must say `<Gem>`.
                - `Enum.Parse<Rarity>` is the same: the text `"Rare"` can't tell the compiler which enum you mean.

                Remove `<Gem>` from `KindOf<Gem>()`. The compiler says CS0411: the type arguments cannot be inferred from the usage.
                """),
            new WorkedExample(
                "A general version and a special one",
                """
                Console.WriteLine(Herald.Announce("Ayla"));
                Console.WriteLine(Herald.Announce(42));
                Console.WriteLine(Herald.Announce(new Gem("Ember opal")));
                Console.WriteLine(Herald.Announce<string>("Bram"));

                static class Herald
                {
                    public static string Announce(string name) => $"Hear ye: {name} approaches!";

                    public static string Announce<T>(T thing) => $"Hear ye: {thing} ({typeof(T).Name}).";
                }

                record Gem(string Name);
                """,
                """
                It prints:

                ```
                Hear ye: Ayla approaches!
                Hear ye: 42 (Int32).
                Hear ye: Gem { Name = Ember opal } (Gem).
                Hear ye: Bram (String).
                ```

                - For `"Ayla"`, both `Announce(string)` and `Announce<string>` fit perfectly. The non-generic one wins the tie.
                - For `42` and the gem, only the generic one fits. `int`'s .NET name is `Int32`.
                - `Announce<string>("Bram")` names the type argument, so only the generic method is a candidate.
                - The overloads live in a static class, because local functions can't be overloaded (CS0128).

                Delete the non-generic `Announce`. Every line now goes through the generic one, and Ayla's line becomes `Hear ye: Ayla (String).`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = Echo(7);
                var b = Echo("7");
                Console.WriteLine(a + 1);
                Console.WriteLine(b + 1);

                static T Echo<T>(T value) => value;
                """,
                "What does this print?",
                ["8, then 71", "8, then 8", "71, then 71", "Error CS0411: T can't be inferred"],
                0,
                "Each call infers its own T. a is an int, so + adds. b is a string, so + joins text."),
            new PredictQuestion(
                """
                Quest[] board = None();
                Console.WriteLine(board.Length);

                static T[] None<T>() => [];

                record Quest(string Id);
                """,
                "What happens?",
                ["Error CS0411: there's nothing to infer T from", "It prints 0", "It prints nothing", "Error CS0029: [] isn't a Quest[]"],
                0,
                "Inference only looks at arguments, and None has none. Where the result goes doesn't count. None<Quest>() would print 0."),
            new PredictQuestion(
                """
                Console.WriteLine(Show.It("Ayla"));
                Console.WriteLine(Show.It(5));

                static class Show
                {
                    public static string It(string text) => "text";

                    public static string It<T>(T value) => "generic";
                }
                """,
                "What does this print?",
                ["text, then generic", "generic, then generic", "text, then text", "Error: the call to It is ambiguous"],
                0,
                "For a string, both fit equally well, and the non-generic method wins the tie. For 5, only the generic one fits."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.3.e1",
                Tier = ExerciseTier.Core,
                Title = "One method for every array",
                Prompt = """
                    `FirstName` and `FirstRoll` are the same method twice, and the gem line won't compile. Replace both with one generic method, `static T First<T>(T[] items)`, and use it for all three. It should print:

                    ```
                    Ayla
                    4
                    Ember opal
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Isolde"];
                    int[] rolls = [4, 17, 9];
                    Gem[] gems = [new Gem("Ember opal"), new Gem("Frost jade")];

                    Console.WriteLine(FirstName(names));
                    Console.WriteLine(FirstRoll(rolls));
                    Console.WriteLine(First(gems).Name);

                    static string FirstName(string[] items) => items[0];

                    static int FirstRoll(int[] items) => items[0];

                    record Gem(string Name);
                    """,
                ExpectedOutput = "Ayla\n4\nEmber opal",
                MustContain = ["static T First<T>(T[] items)"],
                MustNotContain = ["FirstName", "FirstRoll"],
                Hint = "Same body, items[0], with T in place of string or int. The calls don't need <string> or <int>: the compiler infers them.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Isolde"];
                    int[] rolls = [4, 17, 9];
                    Gem[] gems = [new Gem("Ember opal"), new Gem("Frost jade")];

                    Console.WriteLine(First(names));
                    Console.WriteLine(First(rolls));
                    Console.WriteLine(First(gems).Name);

                    static T First<T>(T[] items) => items[0];

                    record Gem(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Name the type",
                Prompt = "Both calls to `Empty` are error **CS0411**: the type arguments cannot be inferred from the usage. `Empty` has no parameters, and where the result goes doesn't count. Name the type argument in each call, so it prints `Quests on the board: 0` and then `Rumours: 0`.",
                StarterCode = """
                    Quest[] board = Empty();
                    Console.WriteLine($"Quests on the board: {board.Length}");

                    string[] rumours = Empty();
                    Console.WriteLine($"Rumours: {rumours.Length}");

                    static T[] Empty<T>() => [];

                    record Quest(string Id);
                    """,
                ExpectedOutput = "Quests on the board: 0\nRumours: 0",
                MustContain = ["Empty<Quest>()", "Empty<string>()"],
                Hint = "The type argument goes in angle brackets between the method's name and its brackets.",
                Solution = """
                    Quest[] board = Empty<Quest>();
                    Console.WriteLine($"Quests on the board: {board.Length}");

                    string[] rumours = Empty<string>();
                    Console.WriteLine($"Rumours: {rumours.Length}");

                    static T[] Empty<T>() => [];

                    record Quest(string Id);
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Fill the belt",
                Prompt = """
                    Write the body of `Repeat<T>`: make a new `T[]` of length `times`, fill it with `item` using `Array.Fill`, and return it. It should print:

                    ```
                    Healing potion, Healing potion, Healing potion
                    6, 6
                    ```
                    """,
                StarterCode = """
                    string[] belt = Repeat("Healing potion", 3);
                    int[] dice = Repeat(6, 2);
                    Console.WriteLine(string.Join(", ", belt));
                    Console.WriteLine(string.Join(", ", dice));

                    static T[] Repeat<T>(T item, int times)
                    {
                        return [];
                    }
                    """,
                ExpectedOutput = "Healing potion, Healing potion, Healing potion\n6, 6",
                MustContain = ["new T[times]", "Array.Fill("],
                Hint = "var result = new T[times]; then Array.Fill(result, item);. Array.Fill is generic too, and infers its T from result.",
                Solution = """
                    string[] belt = Repeat("Healing potion", 3);
                    int[] dice = Repeat(6, 2);
                    Console.WriteLine(string.Join(", ", belt));
                    Console.WriteLine(string.Join(", ", dice));

                    static T[] Repeat<T>(T item, int times)
                    {
                        var result = new T[times];
                        Array.Fill(result, item);
                        return result;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Reverse the marching order",
                Prompt = """
                    `Reversed` should return a new, reversed array and leave the original alone. It uses `Array.Reverse`, which reverses the array it's given, so the march is turned round for good and the last line comes out backwards. Build a new `T[]` with a loop instead, without `Array.Reverse`. It should print:

                    ```
                    Tam, Isolde, Bram, Ayla
                    3, 2, 1
                    Ayla, Bram, Isolde, Tam
                    ```
                    """,
                StarterCode = """
                    string[] march = ["Ayla", "Bram", "Isolde", "Tam"];
                    int[] rounds = [1, 2, 3];
                    Console.WriteLine(string.Join(", ", Reversed(march)));
                    Console.WriteLine(string.Join(", ", Reversed(rounds)));
                    Console.WriteLine(string.Join(", ", march));

                    static T[] Reversed<T>(T[] items)
                    {
                        Array.Reverse(items);
                        return items;
                    }
                    """,
                ExpectedOutput = "Tam, Isolde, Bram, Ayla\n3, 2, 1\nAyla, Bram, Isolde, Tam",
                MustNotContain = ["Array.Reverse"],
                Hint = "var reversed = new T[items.Length];. Element i of the new array is element items.Length - 1 - i of the old one.",
                Solution = """
                    string[] march = ["Ayla", "Bram", "Isolde", "Tam"];
                    int[] rounds = [1, 2, 3];
                    Console.WriteLine(string.Join(", ", Reversed(march)));
                    Console.WriteLine(string.Join(", ", Reversed(rounds)));
                    Console.WriteLine(string.Join(", ", march));

                    static T[] Reversed<T>(T[] items)
                    {
                        var reversed = new T[items.Length];
                        for (int i = 0; i < items.Length; i++)
                        {
                            reversed[i] = items[items.Length - 1 - i];
                        }

                        return reversed;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "How many of each?",
                Prompt = """
                    `CountOf` is error **CS0019**: Operator '==' cannot be applied to operands of type 'T' and 'T'. Not every type has `==`. Compare with `EqualityComparer<T>.Default.Equals(item, target)` instead (lesson 2.10.3), which works for every `T`. It should print:

                    ```
                    Wolf pelts: 3
                    Sixes: 3
                    Bear claws: 0
                    ```
                    """,
                StarterCode = """
                    string[] drops = ["Wolf pelt", "Fang", "Wolf pelt", "Sinew", "Wolf pelt"];
                    int[] rolls = [6, 2, 6, 6, 1];
                    Console.WriteLine($"Wolf pelts: {CountOf(drops, "Wolf pelt")}");
                    Console.WriteLine($"Sixes: {CountOf(rolls, 6)}");
                    Console.WriteLine($"Bear claws: {CountOf(drops, "Bear claw")}");

                    static int CountOf<T>(T[] items, T target)
                    {
                        int count = 0;
                        foreach (T item in items)
                        {
                            if (item == target)
                            {
                                count++;
                            }
                        }

                        return count;
                    }
                    """,
                ExpectedOutput = "Wolf pelts: 3\nSixes: 3\nBear claws: 0",
                MustContain = ["EqualityComparer<T>.Default.Equals(item, target)"],
                Hint = "Only the if condition changes. EqualityComparer<T>.Default picks the right way to compare whatever T turns out to be.",
                Solution = """
                    string[] drops = ["Wolf pelt", "Fang", "Wolf pelt", "Sinew", "Wolf pelt"];
                    int[] rolls = [6, 2, 6, 6, 1];
                    Console.WriteLine($"Wolf pelts: {CountOf(drops, "Wolf pelt")}");
                    Console.WriteLine($"Sixes: {CountOf(rolls, 6)}");
                    Console.WriteLine($"Bear claws: {CountOf(drops, "Bear claw")}");

                    static int CountOf<T>(T[] items, T target)
                    {
                        int count = 0;
                        foreach (T item in items)
                        {
                            if (EqualityComparer<T>.Default.Equals(item, target))
                            {
                                count++;
                            }
                        }

                        return count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Whose turn is it?",
                Prompt = """
                    Write `Turns.Rotate<T>`: it returns a new array where the first element has moved to the end, so each round a different fighter goes first. A collection expression with a spread and a range does it in one line. It should print:

                    ```
                    Round 1: Ayla, Grey wolf, Bram
                    Round 2: Grey wolf, Bram, Ayla
                    Round 3: Bram, Ayla, Grey wolf
                    12, 4, 17
                    ```
                    """,
                StarterCode = """
                    string[] turns = ["Ayla", "Grey wolf", "Bram"];
                    for (int round = 1; round <= 3; round++)
                    {
                        Console.WriteLine($"Round {round}: {string.Join(", ", turns)}");
                        turns = Turns.Rotate(turns);
                    }

                    int[] initiative = [17, 12, 4];
                    Console.WriteLine(string.Join(", ", Turns.Rotate(initiative)));

                    static class Turns
                    {
                        public static T[] Rotate<T>(T[] order) => order;
                    }
                    """,
                ExpectedOutput = "Round 1: Ayla, Grey wolf, Bram\nRound 2: Grey wolf, Bram, Ayla\nRound 3: Bram, Ayla, Grey wolf\n12, 4, 17",
                MustContain = ["public static T[] Rotate<T>(T[] order)"],
                Hint = "order[1..] is everything after the first element (lesson 1.11.5). Spread it, then add order[0]: [.. order[1..], order[0]].",
                Solution = """
                    string[] turns = ["Ayla", "Grey wolf", "Bram"];
                    for (int round = 1; round <= 3; round++)
                    {
                        Console.WriteLine($"Round {round}: {string.Join(", ", turns)}");
                        turns = Turns.Rotate(turns);
                    }

                    int[] initiative = [17, 12, 4];
                    Console.WriteLine(string.Join(", ", Turns.Rotate(initiative)));

                    static class Turns
                    {
                        public static T[] Rotate<T>(T[] order) => [.. order[1..], order[0]];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A special message for gems",
                Prompt = """
                    The herald announces anything with one generic method, but gems deserve better. Add a non-generic overload, `public static string Announce(Gem gem)`, beside it. For a gem, both fit equally well, and the non-generic one wins. It should print:

                    ```
                    Hear ye: Ayla!
                    Hear ye: 250!
                    Hear ye: the Ember opal, worth 12 power!
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Herald.Announce("Ayla"));
                    Console.WriteLine(Herald.Announce(250));
                    Console.WriteLine(Herald.Announce(new Gem("Ember opal", 12)));

                    static class Herald
                    {
                        public static string Announce<T>(T thing) => $"Hear ye: {thing}!";
                    }

                    record Gem(string Name, int Power);
                    """,
                ExpectedOutput = "Hear ye: Ayla!\nHear ye: 250!\nHear ye: the Ember opal, worth 12 power!",
                MustContain = ["public static string Announce(Gem gem)"],
                Hint = "The new overload goes in the same static class, and uses gem.Name and gem.Power. The generic one stays as it is.",
                Solution = """
                    Console.WriteLine(Herald.Announce("Ayla"));
                    Console.WriteLine(Herald.Announce(250));
                    Console.WriteLine(Herald.Announce(new Gem("Ember opal", 12)));

                    static class Herald
                    {
                        public static string Announce<T>(T thing) => $"Hear ye: {thing}!";

                        public static string Announce(Gem gem) => $"Hear ye: the {gem.Name}, worth {gem.Power} power!";
                    }

                    record Gem(string Name, int Power);
                    """,
            },
            new Exercise
            {
                Id = "2.14.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Initiative order",
                Prompt = """
                    Write `static T[] Interleave<T>(T[] first, T[] second)`. It takes turns: first[0], second[0], first[1], second[1], and so on. When one array runs out, the rest of the other follows in order. It should print:

                    ```
                    Ayla, Grey wolf, Bram, Ash wolf, Isolde
                    1, 2, 3, 4, 5, 7
                    Grey wolf, Ash wolf
                    ```
                    """,
                StarterCode = """
                    string[] heroes = ["Ayla", "Bram", "Isolde"];
                    string[] foes = ["Grey wolf", "Ash wolf"];
                    Console.WriteLine(string.Join(", ", Interleave(heroes, foes)));

                    int[] odds = [1, 3, 5, 7];
                    int[] evens = [2, 4];
                    Console.WriteLine(string.Join(", ", Interleave(odds, evens)));

                    string[] nobody = [];
                    Console.WriteLine(string.Join(", ", Interleave(nobody, foes)));

                    static T[] Interleave<T>(T[] first, T[] second)
                    {
                        return first;
                    }
                    """,
                ExpectedOutput = "Ayla, Grey wolf, Bram, Ash wolf, Isolde\n1, 2, 3, 4, 5, 7\nGrey wolf, Ash wolf",
                MustContain = ["static T[] Interleave<T>(T[] first, T[] second)"],
                Hint = "Make a T[] as long as both together, and keep a next index into it. Loop i up to Math.Max of the two lengths, and on each pass copy first[i] if it exists, then second[i] if it exists.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram", "Isolde"];
                    string[] foes = ["Grey wolf", "Ash wolf"];
                    Console.WriteLine(string.Join(", ", Interleave(heroes, foes)));

                    int[] odds = [1, 3, 5, 7];
                    int[] evens = [2, 4];
                    Console.WriteLine(string.Join(", ", Interleave(odds, evens)));

                    string[] nobody = [];
                    Console.WriteLine(string.Join(", ", Interleave(nobody, foes)));

                    static T[] Interleave<T>(T[] first, T[] second)
                    {
                        var merged = new T[first.Length + second.Length];
                        int next = 0;
                        for (int i = 0; i < Math.Max(first.Length, second.Length); i++)
                        {
                            if (i < first.Length)
                            {
                                merged[next] = first[i];
                                next++;
                            }

                            if (i < second.Length)
                            {
                                merged[next] = second[i];
                                next++;
                            }
                        }

                        return merged;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.3.d1",
                Prompt = "This should print `Last roll: 9`. The compiler says **CS1503**: Argument 1: cannot convert from 'int[]' to 'string[]'.",
                BrokenCode = """
                    int[] rolls = [4, 17, 9];
                    Console.WriteLine($"Last roll: {Last<string>(rolls)}");

                    static T Last<T>(T[] items) => items[^1];
                    """,
                ExpectedOutput = "Last roll: 9",
                Hint = "Naming the type argument fixes T, and then the argument has to match it. What type are the rolls? Or let the compiler infer it.",
                Solution = """
                    int[] rolls = [4, 17, 9];
                    Console.WriteLine($"Last roll: {Last(rolls)}");

                    static T Last<T>(T[] items) => items[^1];
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.3.d2",
                Prompt = "This should print `Bram`. The compiler says **CS0246**: The type or namespace name 'T' could not be found (are you missing a using directive or an assembly reference?).",
                BrokenCode = """
                    string[] names = ["Ayla", "Bram"];
                    Console.WriteLine(Last(names));

                    static T Last(T[] items) => items[^1];
                    """,
                ExpectedOutput = "Bram",
                Hint = "The compiler thinks T is the name of a real type. What tells it that T is a type parameter of this method?",
                Solution = """
                    string[] names = ["Ayla", "Bram"];
                    Console.WriteLine(Last(names));

                    static T Last<T>(T[] items) => items[^1];
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "`names` is a `string[]`. How does the compiler decide `T` in `Last(names)`?",
                null,
                ["It infers T = string from the argument's type", "It uses object, since T could be anything", "It waits until the program runs", "It can't: you must write Last<string>(names)"],
                0,
                "Type inference reads the arguments while compiling. The compiled call is the same as Last<string>(names)."),
            new QuizQuestion(
                "Why is `Quest[] none = Empty();` error CS0411 when `Empty<T>()` returns `T[]`?",
                null,
                ["Inference only looks at the arguments, and Empty has none", "Empty<T>() can't return an array", "Quest is a record, and records can't be type arguments", "Empty is a reserved word"],
                0,
                "Where the result goes plays no part in inference. Write Empty<Quest>()."),
            new QuizQuestion(
                "A static class has both `Show(string text)` and `Show<T>(T value)`. Which runs for `Show(\"hi\")`?",
                null,
                ["Show(string): when both fit equally well, the non-generic one wins", "Show<T>: generic methods always win", "Neither: the call is ambiguous", "Both, one after the other"],
                0,
                "The tie goes to the non-generic method. Show<string>(\"hi\") would call the generic one."),
            new QuizQuestion(
                "Does a generic method need to be inside a generic class?",
                null,
                ["No: any class, a static class, or a local function can have one", "Yes, always", "Only if it's static", "Only if it returns T"],
                0,
                "A generic method declares its own type parameter after its name, whatever it lives in."),
            new QuizQuestion(
                "For `static T Larger<T>(T a, T b)`, what is `T` in `Larger(3, 2.5)`?",
                null,
                ["double", "int", "object", "It's error CS0411"],
                0,
                "The candidates are int and double. An int converts to a double implicitly, so double is the one both fit."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.3.c1", "How do you declare a generic method?", "Put the type parameter after the name: static T Last<T>(T[] items). It works in any class, a static class or as a local function."),
            new RecapCard("2.14.3.c2", "When must you write the type argument yourself?", "When the arguments can't tell the compiler: T isn't in any parameter, as with Enum.GetValues<Rarity>(), or the arguments disagree. Otherwise you get CS0411."),
            new RecapCard("2.14.3.c3", "A non-generic overload and a generic one both fit. Which wins?", "The non-generic one. Name the type argument, Show<string>(\"hi\"), to call the generic one on purpose."),
            new RecapCard("2.14.3.c4", "How do you compare two T values for equality?", "Not with ==, which T may not have (CS0019). Use EqualityComparer<T>.Default.Equals(a, b), which works for every type."),
        ],
    };

    private static LessonContent Constraints() => new()
    {
        LessonId = "2.14.4",
        Concept = """
            An unconstrained `T` could be anything, so generic code can only do what works for everything. A **constraint** narrows what `T` may be, and in return the code may use more. You write it in a `where` clause, after the parameter list:

            ```
            static T Highest<T>(T[] items) where T : IComparable<T>
            ```

            Now only types that implement `IComparable<T>` (lesson 2.10.5) are allowed, and inside the method, `item.CompareTo(best)` compiles. You first met this in lesson 2.8.6, with `where T : IMonsterKind`.

            Think of a notice at the guild hall: "Wanted: anyone who can swim." Anyone at all may apply, as long as they can swim, and once hired, the guild can send them across the river without asking again.

            **The constraints you'll use most.**

            - `where T : IComparable<T>`: an **interface constraint**. `T` must implement the interface, and its members can be used.
            - `where T : Creature`: a **base class constraint**. `T` must be `Creature` or derive from it, and `Creature`'s members can be used.
            - `where T : class`: `T` must be a reference type. (`class?` allows nullable reference types too.)
            - `where T : struct`: `T` must be a non-nullable value type, such as `int`, an enum or a struct.
            - `where T : notnull`: `T` must not be a nullable type. Breaking it gives a warning rather than an error.
            - `where T : new()`: `T` must have a public constructor with no parameters, so the code can write `new T()`.
            - `where T : Enum`: `T` must be an enum. It's usually written `where T : struct, Enum`, which is exactly what `Enum.GetValues<TEnum>()` asks for.

            There are a few more for low-level code, such as `unmanaged`, which you'll meet when you need them.

            **Combining them.** List several after one colon, in this order: first one of `class`, `struct`, `notnull`, `unmanaged` or a base class; then any interfaces; and `new()` last. For example, `where T : Creature, IComparable<T>, new()`. Each type parameter gets its own `where` clause (lesson 2.14.5).

            **On classes too.** `class Arena<T> where T : Creature` constrains every use of the class, and every member inside can rely on it.

            **Why a base class constraint beats a base class parameter.** `static Creature Toughest(Creature[] creatures)` works, but hands back a `Creature`: give it wolves and you get a `Creature`, and have to cast to call `Howl()`. `static T Toughest<T>(T[] creatures) where T : Creature` gives back the exact type you passed in, so a `Wolf[]` gives back a `Wolf`.

            **Ask for as little as you can.** A constraint is a promise every caller must keep. Ask only for what the code really uses: a method that only needs `CompareTo` should ask for `IComparable<T>`, not for `Creature`, so it works for numbers, strings and anything else that can be compared.

            **Errors to know:**

            - **CS1061**: 'T' does not contain a definition for 'Health'. No constraint promises that member.
            - **CS0311**: The type 'Rock' cannot be used as type parameter 'T'. The type argument breaks the constraint, and the message ends by naming the conversion that's missing, such as from 'Rock' to 'Creature'.
            - **CS0452** and **CS0453**: the type argument must be a reference type (for `class`), or a non-nullable value type (for `struct`).
            - **CS0310**: the type argument must be a non-abstract type with a public parameterless constructor (for `new()`).
            - **CS0304**: Cannot create an instance of the variable type 'T' because it does not have the new() constraint.
            - **CS0401**: `new()` isn't the last constraint in the list.
            """,
        UnderTheHood = """
            **Checked twice.** Constraints are stored in the compiled program's metadata. The compiler checks every use of a generic type or method against them, and the runtime checks again whenever a constructed type is made, so even code that builds types while it runs (unit 13.5) can't break them.

            **Calls without boxing.** With `where T : IComparable<T>`, the call `item.CompareTo(best)` compiles to IL with a `constrained.` prefix that names `T`. When `T` is a struct such as `int`, the JIT's own copy of the method for `int` calls `int.CompareTo(int)` directly, with no box. A method that took `IComparable` parameters instead would box every `int` it was given (lesson 2.9.10).

            **What `new T()` becomes.** In IL, `new T()` is a call to `Activator.CreateInstance<T>()`, a .NET method that finds and runs the parameterless constructor for whatever `T` turns out to be.

            **Constraints aren't part of a method's identity.** Two methods with the same name and parameters, differing only in their constraints, count as the same method, so that's error CS0111. You can't overload on constraints.

            **What `T?` means depends on the constraint.** With `where T : struct`, `T?` is `Nullable<T>` (lesson 2.13.2). With `where T : class`, or a base class constraint, `T?` is a nullable reference (lesson 2.13.3). With no constraint, `T?` means "a `T`, or the default", which lesson 2.14.8 explains.

            **Constraints flow downwards.** A generic method that calls another generic method has to meet the callee's constraints too. To call `Enum.GetValues<T>()` from inside your own method, your `T` needs `where T : struct, Enum` as well, or the compiler can't promise the call is safe.
            """,
        Examples =
        [
            new WorkedExample(
                "Ask for what you use",
                """
                int[] rolls = [4, 17, 9];
                string[] names = ["Bram", "Ayla", "Isolde"];
                Hero[] party = [new Hero("Ayla", 12), new Hero("Bram", 15), new Hero("Isolde", 9)];

                Console.WriteLine(Highest(rolls));
                Console.WriteLine(Highest(names));
                Console.WriteLine(Highest(party).Name);

                static T Highest<T>(T[] items) where T : IComparable<T>
                {
                    T best = items[0];
                    foreach (T item in items)
                    {
                        if (item.CompareTo(best) > 0)
                        {
                            best = item;
                        }
                    }

                    return best;
                }

                record Hero(string Name, int Level) : IComparable<Hero>
                {
                    public int CompareTo(Hero? other) => other is null ? 1 : Level.CompareTo(other.Level);
                }
                """,
                """
                It prints:

                ```
                17
                Isolde
                Bram
                ```

                - `where T : IComparable<T>` promises that every `T` has a `CompareTo`, so `item.CompareTo(best)` compiles.
                - `int` and `string` already implement `IComparable<int>` and `IComparable<string>`, so they're allowed. Strings compare alphabetically, so Isolde comes last and wins.
                - `Hero` implements `IComparable<Hero>` by level, so `Highest(party)` finds Bram, at level 15, and returns a `Hero`, so `.Name` works.

                Delete the `where` clause. The compiler says CS1061: 'T' does not contain a definition for 'CompareTo'.
                """),
            new WorkedExample(
                "Keep the exact type",
                """
                Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 42), new Wolf("Cub", 12)];
                Wolf leader = Toughest(pack);
                leader.Howl();

                Wight[] barrow = [new Wight("Barrow wight", 65), new Wight("Wight lord", 140)];
                Console.WriteLine($"Deep in the barrow waits the {Toughest(barrow).Name}.");

                static T Toughest<T>(T[] creatures) where T : Creature
                {
                    T toughest = creatures[0];
                    foreach (T creature in creatures)
                    {
                        if (creature.Health > toughest.Health)
                        {
                            toughest = creature;
                        }
                    }

                    return toughest;
                }

                class Creature(string name, int health)
                {
                    public string Name { get; } = name;

                    public int Health { get; } = health;
                }

                class Wolf(string name, int health) : Creature(name, health)
                {
                    public void Howl() => Console.WriteLine($"The {Name} howls, and the pack falls in behind it.");
                }

                class Wight(string name, int health) : Creature(name, health);
                """,
                """
                It prints:

                ```
                The Ash wolf howls, and the pack falls in behind it.
                Deep in the barrow waits the Wight lord.
                ```

                - `where T : Creature` lets the method read `Health`, because every `T` is some kind of creature.
                - Given a `Wolf[]`, `T` is `Wolf`, so the method returns a `Wolf`, and `leader.Howl()` works with no cast.
                - Given a `Wight[]`, the same method returns a `Wight`.

                Change the method to `static Creature Toughest(Creature[] creatures)`, and fix its insides to match. Now `Wolf leader = Toughest(pack);` is CS0266: the method only promises a `Creature`.
                """),
            new WorkedExample(
                "new() and struct, Enum",
                """
                Militia[] squad = Recruit<Militia>(3);
                Console.WriteLine($"Recruited {squad.Length} militia with {squad[0].Health} health each.");

                Rarity? found = ParseOrNull<Rarity>("Epic");
                Rarity? missing = ParseOrNull<Rarity>("Mythic");
                Console.WriteLine($"Epic: {found}, Mythic: {missing?.ToString() ?? "no such rarity"}");

                static T[] Recruit<T>(int count) where T : new()
                {
                    var squad = new T[count];
                    for (int i = 0; i < count; i++)
                    {
                        squad[i] = new T();
                    }

                    return squad;
                }

                static T? ParseOrNull<T>(string text) where T : struct, Enum
                {
                    if (Enum.TryParse(text, out T value))
                    {
                        return value;
                    }

                    return null;
                }

                class Militia
                {
                    public int Health { get; } = 40;
                }

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                    Legendary,
                }
                """,
                """
                It prints:

                ```
                Recruited 3 militia with 40 health each.
                Epic: Epic, Mythic: no such rarity
                ```

                - `where T : new()` makes `new T()` legal, so `Recruit` can build as many as it's asked for. Each slot gets its own new militia.
                - `where T : struct, Enum` says `T` is an enum. That lets the method call `Enum.TryParse`, which needs a value type, and because of `struct`, `T?` here means `Nullable<T>`, so it can return null for a name that doesn't exist.
                - Both methods need the type named, `<Militia>` and `<Rarity>`, because no argument mentions `T` (lesson 2.14.3).

                Try `Recruit<Wolf>(2)` with a `Wolf` whose only constructor takes a name. The compiler says CS0310: Wolf has no public parameterless constructor.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Rock[] rocks = [new Rock(3), new Rock(5)];
                Console.WriteLine(Highest(rocks));

                static T Highest<T>(T[] items) where T : IComparable<T>
                {
                    T best = items[0];
                    foreach (T item in items)
                    {
                        if (item.CompareTo(best) > 0)
                        {
                            best = item;
                        }
                    }

                    return best;
                }

                record Rock(int Weight);
                """,
                "What happens?",
                ["Error CS0311: Rock doesn't implement IComparable<Rock>", "It prints Rock { Weight = 5 }", "It prints Rock { Weight = 3 }", "It compiles, then crashes with an InvalidCastException"],
                0,
                "T is inferred as Rock, and then the constraint is checked. Rock can't be compared, so the call is refused while compiling."),
            new PredictQuestion(
                """
                Console.WriteLine(IsMissing("Ayla"));
                Console.WriteLine(IsMissing(7));

                static bool IsMissing<T>(T? item) where T : class => item is null;
                """,
                "What happens?",
                ["Error CS0452 on the second call: int isn't a reference type", "It prints False, then False", "It prints False, then True", "Error on both calls"],
                0,
                "where T : class only allows reference types. string is one; int is a value type."),
            new PredictQuestion(
                """
                Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 42)];
                Wolf leader = Toughest(pack);

                static Creature Toughest(Creature[] creatures)
                {
                    Creature toughest = creatures[0];
                    foreach (Creature creature in creatures)
                    {
                        if (creature.Health > toughest.Health)
                        {
                            toughest = creature;
                        }
                    }

                    return toughest;
                }

                class Creature(string name, int health)
                {
                    public string Name { get; } = name;

                    public int Health { get; } = health;
                }

                class Wolf(string name, int health) : Creature(name, health);
                """,
                "What happens?",
                ["Error CS0266: Toughest returns a Creature, not a Wolf", "It works: the object really is a wolf", "Error CS1503: a Wolf[] isn't a Creature[]", "It compiles, then crashes with an InvalidCastException"],
                0,
                "Passing a Wolf[] as a Creature[] is allowed, but the return type only promises a Creature. A generic version with where T : Creature would return a Wolf."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Promise a CompareTo",
                Prompt = "`Highest` is error **CS1061**: 'T' does not contain a definition for 'CompareTo'. Add a constraint that promises every `T` can be compared with another `T`. It should print `17` and then `Isolde`.",
                StarterCode = """
                    int[] rolls = [4, 17, 9];
                    string[] names = ["Bram", "Ayla", "Isolde"];
                    Console.WriteLine(Highest(rolls));
                    Console.WriteLine(Highest(names));

                    static T Highest<T>(T[] items)
                    {
                        T best = items[0];
                        foreach (T item in items)
                        {
                            if (item.CompareTo(best) > 0)
                            {
                                best = item;
                            }
                        }

                        return best;
                    }
                    """,
                ExpectedOutput = "17\nIsolde",
                MustContain = ["where T : IComparable<T>"],
                Hint = "The where clause goes after the parameter list, before the opening brace. int and string both implement IComparable of themselves.",
                Solution = """
                    int[] rolls = [4, 17, 9];
                    string[] names = ["Bram", "Ayla", "Isolde"];
                    Console.WriteLine(Highest(rolls));
                    Console.WriteLine(Highest(names));

                    static T Highest<T>(T[] items) where T : IComparable<T>
                    {
                        T best = items[0];
                        foreach (T item in items)
                        {
                            if (item.CompareTo(best) > 0)
                            {
                                best = item;
                            }
                        }

                        return best;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Creatures only",
                Prompt = "`Weakest` is error **CS1061**: 'T' does not contain a definition for 'Health'. Constrain `T` to `Creature`, so the method can read `Health` and still hands back a `Wolf` when given wolves. It should print `The Ash wolf whimpers and backs away.`",
                StarterCode = """
                    Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 18), new Wolf("Old Tusk", 55)];
                    Wolf weakest = Weakest(pack);
                    weakest.Whimper();

                    static T Weakest<T>(T[] creatures)
                    {
                        T lowest = creatures[0];
                        foreach (T creature in creatures)
                        {
                            if (creature.Health < lowest.Health)
                            {
                                lowest = creature;
                            }
                        }

                        return lowest;
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Creature(name, health)
                    {
                        public void Whimper() => Console.WriteLine($"The {Name} whimpers and backs away.");
                    }
                    """,
                ExpectedOutput = "The Ash wolf whimpers and backs away.",
                MustContain = ["where T : Creature"],
                Hint = "A base class constraint: every T is a Creature or derives from one, so Creature's members are available.",
                Solution = """
                    Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 18), new Wolf("Old Tusk", 55)];
                    Wolf weakest = Weakest(pack);
                    weakest.Whimper();

                    static T Weakest<T>(T[] creatures) where T : Creature
                    {
                        T lowest = creatures[0];
                        foreach (T creature in creatures)
                        {
                            if (creature.Health < lowest.Health)
                            {
                                lowest = creature;
                            }
                        }

                        return lowest;
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Creature(name, health)
                    {
                        public void Whimper() => Console.WriteLine($"The {Name} whimpers and backs away.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Make fresh ones",
                Prompt = "`MakeSet` is error **CS0304**: Cannot create an instance of the variable type 'T' because it does not have the new() constraint. Add the constraint, so it prints `3 torches, 30 minutes of light each`.",
                StarterCode = """
                    Torch[] torches = MakeSet<Torch>(3);
                    Console.WriteLine($"{torches.Length} torches, {torches[0].Minutes} minutes of light each");

                    static T[] MakeSet<T>(int count)
                    {
                        var set = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            set[i] = new T();
                        }

                        return set;
                    }

                    class Torch
                    {
                        public int Minutes { get; } = 30;
                    }
                    """,
                ExpectedOutput = "3 torches, 30 minutes of light each",
                MustContain = ["where T : new()"],
                Hint = "new() promises a public constructor with no parameters. Torch has one, because it declares no constructor at all.",
                Solution = """
                    Torch[] torches = MakeSet<Torch>(3);
                    Console.WriteLine($"{torches.Length} torches, {torches[0].Minutes} minutes of light each");

                    static T[] MakeSet<T>(int count) where T : new()
                    {
                        var set = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            set[i] = new T();
                        }

                        return set;
                    }

                    class Torch
                    {
                        public int Minutes { get; } = 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Make the gems comparable",
                Prompt = "`Highest(gems)` is error **CS0311**: Gem can't be used as type parameter 'T', because there's no conversion from 'Gem' to 'System.IComparable<Gem>'. Don't change `Highest`: change `Gem`. Make it implement `IComparable<Gem>`, comparing by `Power`, so it prints `Frost jade`.",
                StarterCode = """
                    Gem[] gems = [new Gem("Ember opal", 12), new Gem("Frost jade", 18), new Gem("Ash pearl", 7)];
                    Console.WriteLine(Highest(gems).Name);

                    static T Highest<T>(T[] items) where T : IComparable<T>
                    {
                        T best = items[0];
                        foreach (T item in items)
                        {
                            if (item.CompareTo(best) > 0)
                            {
                                best = item;
                            }
                        }

                        return best;
                    }

                    record Gem(string Name, int Power);
                    """,
                ExpectedOutput = "Frost jade",
                MustContain = ["IComparable<Gem>", "Power.CompareTo("],
                Hint = "record Gem(string Name, int Power) : IComparable<Gem>, with a body holding public int CompareTo(Gem? other). An object always comes after null, so return 1 when other is null.",
                Solution = """
                    Gem[] gems = [new Gem("Ember opal", 12), new Gem("Frost jade", 18), new Gem("Ash pearl", 7)];
                    Console.WriteLine(Highest(gems).Name);

                    static T Highest<T>(T[] items) where T : IComparable<T>
                    {
                        T best = items[0];
                        foreach (T item in items)
                        {
                            if (item.CompareTo(best) > 0)
                            {
                                best = item;
                            }
                        }

                        return best;
                    }

                    record Gem(string Name, int Power) : IComparable<Gem>
                    {
                        public int CompareTo(Gem? other) => other is null ? 1 : Power.CompareTo(other.Power);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Cycle the stance",
                Prompt = """
                    `Next` should return the enum member after `value`, wrapping from the last back to the first. Its body is right, but it won't compile: `Enum.GetValues<T>()` needs `T` to be an enum, and nothing promises that yet. Add the constraint `Enum.GetValues` itself uses. It should print:

                    ```
                    Follow
                    Guard
                    Hold
                    Follow
                    Epic, then Legendary
                    ```
                    """,
                StarterCode = """
                    Stance stance = Stance.Follow;
                    for (int i = 0; i < 4; i++)
                    {
                        Console.WriteLine(stance);
                        stance = Next(stance);
                    }

                    Rarity rarity = Rarity.Epic;
                    Console.WriteLine($"{rarity}, then {Next(rarity)}");

                    static T Next<T>(T value)
                    {
                        T[] all = Enum.GetValues<T>();
                        int index = Array.IndexOf(all, value);
                        return all[(index + 1) % all.Length];
                    }

                    enum Stance
                    {
                        Follow,
                        Guard,
                        Hold,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
                ExpectedOutput = "Follow\nGuard\nHold\nFollow\nEpic, then Legendary",
                MustContain = ["where T : struct, Enum"],
                Hint = "Constraints flow downwards: to call a method that needs where TEnum : struct, Enum, your own T must promise the same.",
                Solution = """
                    Stance stance = Stance.Follow;
                    for (int i = 0; i < 4; i++)
                    {
                        Console.WriteLine(stance);
                        stance = Next(stance);
                    }

                    Rarity rarity = Rarity.Epic;
                    Console.WriteLine($"{rarity}, then {Next(rarity)}");

                    static T Next<T>(T value) where T : struct, Enum
                    {
                        T[] all = Enum.GetValues<T>();
                        int index = Array.IndexOf(all, value);
                        return all[(index + 1) % all.Length];
                    }

                    enum Stance
                    {
                        Follow,
                        Guard,
                        Hold,
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                        Legendary,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two promises at once",
                Prompt = """
                    `Spawn` makes new creatures and announces each by name, so it needs two promises: `T` is a `Creature`, and `T` can be made with `new T()`. It has only the first, so it's error **CS0304**. Add the second, in the right place in the list. It should print:

                    ```
                    A Grey wolf appears.
                    A Grey wolf appears.
                    A Grey wolf appears.
                    3 wolves, 90 health in all
                    ```
                    """,
                StarterCode = """
                    Wolf[] pack = Spawn<Wolf>(3);
                    Console.WriteLine($"{pack.Length} wolves, {TotalHealth(pack)} health in all");

                    static T[] Spawn<T>(int count) where T : Creature
                    {
                        var spawned = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            spawned[i] = new T();
                            Console.WriteLine($"A {spawned[i].Name} appears.");
                        }

                        return spawned;
                    }

                    static int TotalHealth<T>(T[] creatures) where T : Creature
                    {
                        int total = 0;
                        foreach (T creature in creatures)
                        {
                            total += creature.Health;
                        }

                        return total;
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf() : Creature("Grey wolf", 30);
                    """,
                ExpectedOutput = "A Grey wolf appears.\nA Grey wolf appears.\nA Grey wolf appears.\n3 wolves, 90 health in all",
                MustContain = ["where T : Creature, new()"],
                Hint = "The base class comes first in the list, and new() always goes last. Wolf() has a constructor with no parameters, so it fits.",
                Solution = """
                    Wolf[] pack = Spawn<Wolf>(3);
                    Console.WriteLine($"{pack.Length} wolves, {TotalHealth(pack)} health in all");

                    static T[] Spawn<T>(int count) where T : Creature, new()
                    {
                        var spawned = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            spawned[i] = new T();
                            Console.WriteLine($"A {spawned[i].Name} appears.");
                        }

                        return spawned;
                    }

                    static int TotalHealth<T>(T[] creatures) where T : Creature
                    {
                        int total = 0;
                        foreach (T creature in creatures)
                        {
                            total += creature.Health;
                        }

                        return total;
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf() : Creature("Grey wolf", 30);
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "An arena for creatures",
                Prompt = """
                    `Arena<T>` keeps the fighter with the most health as its `Champion`, but it doesn't compile: **CS1061**: 'T' does not contain a definition for 'Health'. Constrain the class itself, `class Arena<T> where T : Creature`. Because a base class means `T` is a reference type, `T?` is now a nullable reference, so an empty arena's champion is null. It should print:

                    ```
                    Champion: nobody
                    Champion: Old Tusk
                    The Old Tusk howls.
                    ```
                    """,
                StarterCode = """
                    var pit = new Arena<Wolf>();
                    Console.WriteLine($"Champion: {pit.Champion?.Name ?? "nobody"}");
                    pit.Enter(new Wolf("Grey wolf", 30));
                    pit.Enter(new Wolf("Old Tusk", 55));
                    pit.Enter(new Wolf("Cub", 12));
                    Console.WriteLine($"Champion: {pit.Champion?.Name ?? "nobody"}");
                    pit.Champion?.Howl();

                    class Arena<T>
                    {
                        public T? Champion { get; private set; }

                        public void Enter(T fighter)
                        {
                            if (Champion is null || fighter.Health > Champion.Health)
                            {
                                Champion = fighter;
                            }
                        }
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Creature(name, health)
                    {
                        public void Howl() => Console.WriteLine($"The {Name} howls.");
                    }
                    """,
                ExpectedOutput = "Champion: nobody\nChampion: Old Tusk\nThe Old Tusk howls.",
                MustContain = ["class Arena<T> where T : Creature"],
                Hint = "A class's where clause goes after its name and type parameters, before the opening brace.",
                Solution = """
                    var pit = new Arena<Wolf>();
                    Console.WriteLine($"Champion: {pit.Champion?.Name ?? "nobody"}");
                    pit.Enter(new Wolf("Grey wolf", 30));
                    pit.Enter(new Wolf("Old Tusk", 55));
                    pit.Enter(new Wolf("Cub", 12));
                    Console.WriteLine($"Champion: {pit.Champion?.Name ?? "nobody"}");
                    pit.Champion?.Howl();

                    class Arena<T> where T : Creature
                    {
                        public T? Champion { get; private set; }

                        public void Enter(T fighter)
                        {
                            if (Champion is null || fighter.Health > Champion.Health)
                            {
                                Champion = fighter;
                            }
                        }
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Creature(name, health)
                    {
                        public void Howl() => Console.WriteLine($"The {Name} howls.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The leaderboard",
                Prompt = """
                    Write `class Leaderboard<T>(int size) where T : IComparable<T>`. It keeps the best `size` entries, best first:

                    - `Submit(T entry)` puts the entry in its place. An entry that ties with one already there goes after it. When the board is full, the lowest entry drops off, and an entry lower than all of them isn't added.
                    - `T[] Top()` returns the entries it holds, best first.

                    It should print:

                    ```
                    95, 88, 70
                    Bram: 300 gold
                    Isolde: 210 gold
                    ```
                    """,
                StarterCode = """
                    var board = new Leaderboard<int>(3);
                    int[] scores = [40, 95, 12, 70, 88];
                    foreach (int score in scores)
                    {
                        board.Submit(score);
                    }

                    Console.WriteLine(string.Join(", ", board.Top()));

                    var runs = new Leaderboard<Run>(2);
                    runs.Submit(new Run("Ayla", 120));
                    runs.Submit(new Run("Bram", 300));
                    runs.Submit(new Run("Isolde", 210));
                    foreach (Run run in runs.Top())
                    {
                        Console.WriteLine($"{run.Hero}: {run.Gold} gold");
                    }

                    record Run(string Hero, int Gold) : IComparable<Run>
                    {
                        public int CompareTo(Run? other) => other is null ? 1 : Gold.CompareTo(other.Gold);
                    }
                    """,
                ExpectedOutput = "95, 88, 70\nBram: 300 gold\nIsolde: 210 gold",
                MustContain = ["class Leaderboard<T>(int size) where T : IComparable<T>"],
                Hint = "Keep a T[] of the board's size and a count. To submit, start at position count and move up while the entry beats the one above it. If that position is past the end, stop. Otherwise shift everything from there down one place (losing the last when full), drop the entry in, and grow the count if there's room. Top is the filled part, _entries[.._count].",
                Solution = """
                    var board = new Leaderboard<int>(3);
                    int[] scores = [40, 95, 12, 70, 88];
                    foreach (int score in scores)
                    {
                        board.Submit(score);
                    }

                    Console.WriteLine(string.Join(", ", board.Top()));

                    var runs = new Leaderboard<Run>(2);
                    runs.Submit(new Run("Ayla", 120));
                    runs.Submit(new Run("Bram", 300));
                    runs.Submit(new Run("Isolde", 210));
                    foreach (Run run in runs.Top())
                    {
                        Console.WriteLine($"{run.Hero}: {run.Gold} gold");
                    }

                    record Run(string Hero, int Gold) : IComparable<Run>
                    {
                        public int CompareTo(Run? other) => other is null ? 1 : Gold.CompareTo(other.Gold);
                    }

                    class Leaderboard<T>(int size) where T : IComparable<T>
                    {
                        private readonly T[] _entries = new T[size];
                        private int _count;

                        public void Submit(T entry)
                        {
                            int position = _count;
                            while (position > 0 && entry.CompareTo(_entries[position - 1]) > 0)
                            {
                                position--;
                            }

                            if (position == _entries.Length)
                            {
                                return;
                            }

                            int last = Math.Min(_count, _entries.Length - 1);
                            for (int i = last; i > position; i--)
                            {
                                _entries[i] = _entries[i - 1];
                            }

                            _entries[position] = entry;
                            if (_count < _entries.Length)
                            {
                                _count++;
                            }
                        }

                        public T[] Top() => _entries[.._count];
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.4.d1",
                Prompt = "The herald should announce a wolf and a merchant, so this should print `Make way for Grey wolf!` and `Make way for Hobb!`. The compiler says **CS0311**: The type 'Merchant' cannot be used as type parameter 'T' in the generic type or method 'Herald.Announce<T>(T)'. There is no implicit reference conversion from 'Merchant' to 'Creature'.",
                BrokenCode = """
                    var wolf = new Wolf("Grey wolf");
                    var merchant = new Merchant("Hobb");
                    Console.WriteLine(Herald.Announce(wolf));
                    Console.WriteLine(Herald.Announce(merchant));

                    static class Herald
                    {
                        public static string Announce<T>(T someone) where T : Creature => $"Make way for {someone.Name}!";
                    }

                    interface INamed
                    {
                        string Name { get; }
                    }

                    class Creature(string name) : INamed
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);

                    class Merchant(string name) : INamed
                    {
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "Make way for Grey wolf!\nMake way for Hobb!",
                Hint = "Announce only uses Name. Which type promises a Name and fits both the wolf and the merchant? Ask for no more than that.",
                Solution = """
                    var wolf = new Wolf("Grey wolf");
                    var merchant = new Merchant("Hobb");
                    Console.WriteLine(Herald.Announce(wolf));
                    Console.WriteLine(Herald.Announce(merchant));

                    static class Herald
                    {
                        public static string Announce<T>(T someone) where T : INamed => $"Make way for {someone.Name}!";
                    }

                    interface INamed
                    {
                        string Name { get; }
                    }

                    class Creature(string name) : INamed
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);

                    class Merchant(string name) : INamed
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.4.d2",
                Prompt = "A wight's usual health is 65, so this should print `2 wights rise from the barrow, 65 health each.`. The compiler says **CS0310**: `Wight` must be a non-abstract type with a public parameterless constructor to be used as `T` in `Spawn<T>`.",
                BrokenCode = """
                    Wight[] barrow = Spawn<Wight>(2);
                    Console.WriteLine($"{barrow.Length} wights rise from the barrow, {barrow[0].Health} health each.");

                    static T[] Spawn<T>(int count) where T : new()
                    {
                        var spawned = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            spawned[i] = new T();
                        }

                        return spawned;
                    }

                    class Wight(int health)
                    {
                        public int Health { get; } = health;
                    }
                    """,
                ExpectedOutput = "2 wights rise from the barrow, 65 health each.",
                Hint = "The constraint is fine; Wight doesn't keep it. Give Wight a public constructor with no parameters that passes 65 on to its primary constructor: public Wight() : this(65) { }.",
                Solution = """
                    Wight[] barrow = Spawn<Wight>(2);
                    Console.WriteLine($"{barrow.Length} wights rise from the barrow, {barrow[0].Health} health each.");

                    static T[] Spawn<T>(int count) where T : new()
                    {
                        var spawned = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            spawned[i] = new T();
                        }

                        return spawned;
                    }

                    class Wight(int health)
                    {
                        public Wight()
                            : this(65)
                        {
                        }

                        public int Health { get; } = health;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `where T : IComparable<T>` let a generic method do?",
                null,
                ["Call CompareTo on T values", "Compare T values with < and >", "Create new T objects", "Use T's Name property"],
                0,
                "The interface promises CompareTo, and nothing else. Operators like < aren't part of IComparable<T>."),
            new QuizQuestion(
                "Which constraint lets you write `new T()`?",
                null,
                ["new()", "class", "struct", "notnull"],
                0,
                "new() promises a public constructor with no parameters. Without it, new T() is CS0304."),
            new QuizQuestion(
                "Why return `T` from `Toughest<T>(T[] creatures) where T : Creature`, rather than writing `Creature Toughest(Creature[] creatures)`?",
                null,
                ["Callers get back the exact type they passed in, such as a Wolf", "The generic one runs faster", "Creature can't be a parameter type", "The non-generic one can't read Health"],
                0,
                "With the base class constraint, T stays Wolf all the way through, so the caller can use Wolf's own members with no cast."),
            new QuizQuestion(
                "`static void Store<T>(T item) where T : class`. Which call fails?",
                null,
                ["Store(42)", "Store(\"Ayla\")", "Store(new Gem(\"Ember opal\"))", "Store<string>(\"Bram\")"],
                0,
                "42 is an int, a value type, and where T : class only allows reference types (CS0452)."),
            new QuizQuestion(
                "Where does `new()` go in a list of constraints?",
                null,
                ["Last", "First", "Anywhere", "Only on its own, never with others"],
                0,
                "First comes class, struct, notnull, unmanaged or a base class, then interfaces, and new() always last (CS0401 otherwise)."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.4.c1", "What is a constraint?", "A where clause that limits what T can be. In return, the code can use what it promises, such as CompareTo or a base class's members."),
            new RecapCard("2.14.4.c2", "Name four kinds of constraint.", "An interface (where T : IComparable<T>), a base class (where T : Creature), class or struct, and new() for a parameterless constructor."),
            new RecapCard("2.14.4.c3", "In what order are constraints written?", "First one of class, struct, notnull, unmanaged or a base class; then interfaces; new() last."),
            new RecapCard("2.14.4.c4", "How strict should a constraint be?", "As loose as the code allows: ask only for what it really uses, so more types can use it."),
        ],
    };
}
