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
        MultipleTypeParameters(),
        GenericInterfaces(),
        CovarianceAndContravariance(),
        DefaultValues(),
        GenericMath(),
        GenericAttributes(),
        GenericPitfalls(),
    ];

    private static LessonContent WhyGenerics() => new()
    {
        LessonId = "2.14.1",
        Concept = """
            You've already used generics, perhaps without the name: `IComparable<Hero>` (lesson 2.10.5), `Enum.GetValues<Rarity>()` (lesson 1.16.3) and `Describe<Wolf>()` (lesson 2.8.6). The best-known one of all, `List<T>`, arrives in unit 3.1. This unit is about writing your own, and this lesson is about why they exist.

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

            **One definition, many types.** The compiled program holds `Slot<T>` once, as IL with `T` left open. The first time the program uses `Slot<int>`, the JIT compiler (lesson 1.18.1) makes machine code for it with `int` filled in. Each value type gets its own machine code, built for its size, which is why a `Slot<int>` holds a plain `int` with no box. All reference types share one copy, because every reference is the same size, so `Slot<Gem>` and `Slot<Trophy>` run the same machine code.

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

            **Generic local functions** compile into ordinary generic methods with hidden names, inside the class the compiler makes for top-level statements (lesson 1.18.3). That's why they behave exactly like generic methods in a class, apart from overloading.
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
                Hint = "order[1..] is everything after the first element (lesson 1.15.2). Spread it, then add order[0]: [.. order[1..], order[0]].",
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

    private static LessonContent MultipleTypeParameters() => new()
    {
        LessonId = "2.14.5",
        Concept = """
            A generic type or method can have more than one type parameter. List them inside the angle brackets, separated by commas:

            ```
            record Bounty<TTarget, TReward>(TTarget Target, TReward Reward);
            ```

            Each use fills every blank, in order. `Bounty<string, int>` is a bounty on something named by a string, paid in gold. `Bounty<Foe, Item>` is a bounty on a foe, paid with an item. One blank wasn't enough here: lesson 2.14.1's `Pair<T>` holds two things of the *same* type, and a bounty's target and reward are rarely the same kind of thing.

            Think of a trade at the market. Every trade has two sides, what you hand over and what you get back, and they needn't be the same kind of thing: a pelt for coins, coins for a sword, a favour for a map. The trade form has two blanks, and every trade fills both.

            **Naming them.** With one type parameter, `T` is fine. With two or more, give each a name that says what it's for, starting with `T`: `TKey` and `TValue`, `TTarget` and `TReward`, `TItem` and `TScore`. That's the .NET convention, and you'll see it everywhere. `Dictionary<TKey, TValue>` (unit 3.2) is a lookup table from keys of one type to values of another. Two type parameters with the same name is **CS0692**: Duplicate type parameter 'T'.

            **Order matters.** `Bounty<string, int>` and `Bounty<int, string>` are different types. The first type argument fills the first type parameter, and the second fills the second, just like a method's arguments.

            **You've used one already.** A tuple type such as `(string, int)` (lesson 1.16.5) is short for `ValueTuple<string, int>`, a generic struct with two type parameters. .NET has `ValueTuple`s with from one to eight type parameters, side by side, because the number of type parameters is part of each type's identity.

            **Constraints: one clause each.** Every type parameter that needs a promise gets its own `where` clause, and the others get none:

            ```
            static TItem Best<TItem, TScore>(TItem[] items, TScore[] scores) where TScore : IComparable<TScore>
            ```

            `TItem` can be anything; `TScore` must be comparable. A constraint can even name the other type parameter: `where TItem : TBase` says one must be, or derive from, the other.

            **Inference: all or nothing.** For a generic method, the compiler works out each type argument it can from the arguments (lesson 2.14.3). If it can work them all out, you write none. If it can't, you must name **all** of them: there's no way to name just the one it couldn't guess. Naming the wrong number is **CS0305**, the same error as a type written with too few.

            **Errors to know:**

            - **CS0305**: Using the generic type 'Bounty<TTarget, TReward>' requires 2 type arguments. It's also what you get for a method when you name some of its type arguments but not all.
            - **CS0411**: The type arguments for method ... cannot be inferred from the usage. Name them all.
            - **CS0692**: Duplicate type parameter. Two type parameters share a name.
            - **CS1503**: Argument 1: cannot convert from 'string' to 'int'. Often the type arguments are in the wrong order.
            """,
        UnderTheHood = """
            **The count is in the name.** A generic type's compiled name ends with a backtick and its number of type parameters (lesson 2.14.2), so `Bounty<TTarget, TReward>` is compiled as `Bounty` with a backtick and `2` after it. That's how `ValueTuple<T1>`, `ValueTuple<T1, T2>` and the rest can all exist side by side, and how you could have a `Pair<T>` and a `Pair<TFirst, TSecond>` in one program.

            **Machine code, parameter by parameter.** The JIT shares machine code between reference types (lesson 2.14.1), and with several type parameters it does that for each one. `Bounty<string, int>` and `Bounty<Foe, int>` share code, because in both the first argument is a reference and the second an `int`. `Bounty<string, double>` gets its own, because every value type used as a type argument gets its own machine code.

            **Inference, one parameter at a time.** The compiler works out each type parameter separately, from the arguments whose types mention it. In `Best(party, kills)`, `TItem` comes from `party` and `TScore` from `kills`. If any one of them can't be found, the whole call is CS0411. C# has no way to write "this one is `int`, guess the other", so the compiler never mixes the two.

            **Tuple names don't exist at run time.** A `(string Name, int Level)` is a `ValueTuple<string, int>` with fields `Item1` and `Item2` (lesson 1.16.6). The names are a note for the compiler, which is why a tuple's type arguments are just its two types, in order.
            """,
        Examples =
        [
            new WorkedExample(
                "A bounty with two blanks",
                """
                var wolfHunt = new Bounty<string, int>("Grey wolf", 40);
                var charm = new Bounty<string, Item>("Barrow wight", new Item("Wight-bone charm", 3));
                var tusk = new Bounty<Foe, int>(new Foe("Old Tusk", 7), 120);

                Console.WriteLine(wolfHunt.Describe());
                Console.WriteLine(charm.Describe());
                Console.WriteLine(tusk.Describe());
                Console.WriteLine($"Gold on offer: {wolfHunt.Reward + tusk.Reward}");

                record Bounty<TTarget, TReward>(TTarget Target, TReward Reward)
                {
                    public string Describe() => $"Wanted: {Target}. Reward: {Reward}.";
                }

                record Item(string Name, int Level)
                {
                    public override string ToString() => $"{Name} (level {Level})";
                }

                record Foe(string Name, int Level)
                {
                    public override string ToString() => $"{Name}, level {Level}";
                }
                """,
                """
                It prints:

                ```
                Wanted: Grey wolf. Reward: 40.
                Wanted: Barrow wight. Reward: Wight-bone charm (level 3).
                Wanted: Old Tusk, level 7. Reward: 120.
                Gold on offer: 160
                ```

                - `Bounty<TTarget, TReward>` has two type parameters, each named for its job.
                - Every `new` fills both, in order: `<string, int>`, `<string, Item>`, `<Foe, int>`. Three different types from one record.
                - `Describe` puts `Target` and `Reward` into text, which works for any type.
                - Outside the record the types are known, so `wolfHunt.Reward + tusk.Reward` adds two `int`s.

                Swap the type arguments in the first line, `new Bounty<int, string>("Grey wolf", 40)`. Both arguments are now the wrong type: CS1503, twice.
                """),
            new WorkedExample(
                "Two arrays, one lookup",
                """
                string[] names = ["Ayla", "Bram", "Isolde"];
                int[] levels = [12, 7, 15];

                Rarity[] rarities = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic];
                double[] multipliers = [1.0, 1.35, 1.8, 2.4];

                Console.WriteLine($"Bram is level {Lookup(names, levels, "Bram")}.");
                Console.WriteLine($"A rare item's budget is {Lookup(rarities, multipliers, Rarity.Rare)} times a common one's.");

                static TValue Lookup<TKey, TValue>(TKey[] keys, TValue[] values, TKey key)
                {
                    int index = Array.IndexOf(keys, key);
                    return values[index];
                }

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                    Epic,
                }
                """,
                """
                It prints:

                ```
                Bram is level 7.
                A rare item's budget is 1.8 times a common one's.
                ```

                - `Lookup` finds a key in one array and returns the value at the same place in another. The keys and the values can be different types.
                - In the first call the compiler infers `TKey` as `string` (from `names` and `"Bram"`) and `TValue` as `int` (from `levels`). In the second, `Rarity` and `double`.
                - `Array.IndexOf` is generic too, and works for any `TKey`.

                Change the first call to `Lookup<string>(names, levels, "Bram")`. Naming one type argument out of two is CS0305: name both, or neither.
                """),
            new WorkedExample(
                "A constraint on one of them",
                """
                Hero[] party = [new Hero("Ayla"), new Hero("Bram"), new Hero("Isolde")];
                int[] kills = [14, 22, 9];
                double[] accuracy = [0.82, 0.64, 0.91];

                Console.WriteLine($"Most kills: {Best(party, kills).Name}");
                Console.WriteLine($"Best aim: {Best(party, accuracy).Name}");

                static TItem Best<TItem, TScore>(TItem[] items, TScore[] scores) where TScore : IComparable<TScore>
                {
                    int best = 0;
                    for (int i = 1; i < scores.Length; i++)
                    {
                        if (scores[i].CompareTo(scores[best]) > 0)
                        {
                            best = i;
                        }
                    }

                    return items[best];
                }

                record Hero(string Name);
                """,
                """
                It prints:

                ```
                Most kills: Bram
                Best aim: Isolde
                ```

                - Only `TScore` has a constraint, because only the scores are compared. `TItem` is just handed back, so it needs no promise.
                - The first call compares `int`s, the second `double`s. Both implement `IComparable` of themselves.
                - `Best` returns a `TItem`, here a `Hero`, so `.Name` works with no cast.

                Delete the `where` clause. The compiler says CS1061: 'TScore' does not contain a definition for 'CompareTo'.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var deal = new Trade<string, int>("Wolf pelt", 8);
                Console.WriteLine(deal.Give + deal.Get);
                Console.WriteLine(deal.Get + deal.Get);

                record Trade<TGive, TGet>(TGive Give, TGet Get);
                """,
                "What does this print?",
                ["Wolf pelt8, then 16", "Wolf pelt8, then 88", "Error: you can't use + on generic values", "Error CS0305: Trade needs 1 type argument"],
                0,
                "Outside the record the types are known. Give is a string and Get an int, so the first + joins text and the second adds numbers."),
            new PredictQuestion(
                """
                Trade<string, int> deal = new Trade<int, string>(8, "Wolf pelt");

                record Trade<TGive, TGet>(TGive Give, TGet Get);
                """,
                "What happens?",
                ["Error CS0029: Trade<int, string> and Trade<string, int> are different types", "It works: both hold an int and a string", "It compiles, then crashes with an InvalidCastException", "Error CS0305"],
                0,
                "The order of type arguments is part of the type. A trade of an int for a string isn't a trade of a string for an int."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Bram"];
                int[] levels = [12, 7];
                Console.WriteLine(Lookup<string>(names, levels, "Ayla"));

                static TValue Lookup<TKey, TValue>(TKey[] keys, TValue[] values, TKey key) => values[Array.IndexOf(keys, key)];
                """,
                "What happens?",
                ["Error CS0305: name both type arguments, or neither", "It prints 12: the compiler fills in TValue", "It prints Ayla", "Error CS0411"],
                0,
                "Once you name type arguments, you must name them all. Lookup(names, levels, \"Ayla\") would infer both and print 12."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Two different blanks",
                Prompt = """
                    `Pair<T>` holds two things of the same type, so it can't pair a name with a number: `new Pair<string>("Ayla", 12)` is error **CS1503**. Give the record two type parameters, `record Pair<TFirst, TSecond>(TFirst First, TSecond Second);`, and fill in both in each `new`: `<string, int>` for Ayla, `<string, double>` for the pelt. It should print:

                    ```
                    Ayla is level 12
                    A wolf pelt weighs 1.5 kg
                    ```
                    """,
                StarterCode = """
                    var hero = new Pair<string>("Ayla", 12);
                    var pelt = new Pair<string>("wolf pelt", 1.5);

                    Console.WriteLine($"{hero.First} is level {hero.Second}");
                    Console.WriteLine($"A {pelt.First} weighs {pelt.Second} kg");

                    record Pair<T>(T First, T Second);
                    """,
                ExpectedOutput = "Ayla is level 12\nA wolf pelt weighs 1.5 kg",
                MustContain = ["record Pair<TFirst, TSecond>", "new Pair<string, int>(", "new Pair<string, double>("],
                Hint = "Two type parameters, separated by a comma, each used for one property. Then each new names two type arguments.",
                Solution = """
                    var hero = new Pair<string, int>("Ayla", 12);
                    var pelt = new Pair<string, double>("wolf pelt", 1.5);

                    Console.WriteLine($"{hero.First} is level {hero.Second}");
                    Console.WriteLine($"A {pelt.First} weighs {pelt.Second} kg");

                    record Pair<TFirst, TSecond>(TFirst First, TSecond Second);
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Fill in both",
                Prompt = """
                    Both `new Bounty(...)` lines are error **CS0305**: Using the generic type 'Bounty<TTarget, TReward>' requires 2 type arguments. Add the type arguments, target first and reward second, so it prints:

                    ```
                    Wanted: Grey wolf. Reward: 40 gold.
                    Wanted: Old Tusk. Reward: Tusk-bone charm.
                    ```
                    """,
                StarterCode = """
                    var hunt = new Bounty("Grey wolf", 40);
                    var trophy = new Bounty(new Foe("Old Tusk", 7), new Item("Tusk-bone charm"));

                    Console.WriteLine($"Wanted: {hunt.Target}. Reward: {hunt.Reward} gold.");
                    Console.WriteLine($"Wanted: {trophy.Target.Name}. Reward: {trophy.Reward.Name}.");

                    record Bounty<TTarget, TReward>(TTarget Target, TReward Reward);

                    record Foe(string Name, int Level);

                    record Item(string Name);
                    """,
                ExpectedOutput = "Wanted: Grey wolf. Reward: 40 gold.\nWanted: Old Tusk. Reward: Tusk-bone charm.",
                MustContain = ["new Bounty<string, int>(", "new Bounty<Foe, Item>("],
                Hint = "A constructor call never infers type arguments. Look at what each argument is: the first hunt's target is text and its reward a whole number.",
                Solution = """
                    var hunt = new Bounty<string, int>("Grey wolf", 40);
                    var trophy = new Bounty<Foe, Item>(new Foe("Old Tusk", 7), new Item("Tusk-bone charm"));

                    Console.WriteLine($"Wanted: {hunt.Target}. Reward: {hunt.Reward} gold.");
                    Console.WriteLine($"Wanted: {trophy.Target.Name}. Reward: {trophy.Reward.Name}.");

                    record Bounty<TTarget, TReward>(TTarget Target, TReward Reward);

                    record Foe(string Name, int Level);

                    record Item(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e3",
                Tier = ExerciseTier.Core,
                Title = "One lookup for both tables",
                Prompt = """
                    `LevelOf` and `MultiplierOf` are the same method with different types. Replace both with one generic method, `static TValue Lookup<TKey, TValue>(TKey[] keys, TValue[] values, TKey key)`, and let the compiler infer both type arguments in each call. It should print:

                    ```
                    Isolde is level 15
                    Epic items get 2.4 times the budget
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Isolde"];
                    int[] levels = [12, 7, 15];
                    Rarity[] rarities = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic];
                    double[] multipliers = [1.0, 1.35, 1.8, 2.4];

                    Console.WriteLine($"Isolde is level {LevelOf(names, levels, "Isolde")}");
                    Console.WriteLine($"Epic items get {MultiplierOf(rarities, multipliers, Rarity.Epic)} times the budget");

                    static int LevelOf(string[] keys, int[] values, string key) => values[Array.IndexOf(keys, key)];

                    static double MultiplierOf(Rarity[] keys, double[] values, Rarity key) => values[Array.IndexOf(keys, key)];

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Isolde is level 15\nEpic items get 2.4 times the budget",
                MustContain = ["static TValue Lookup<TKey, TValue>(TKey[] keys, TValue[] values, TKey key)"],
                MustNotContain = ["LevelOf", "MultiplierOf"],
                Hint = "Keep one body, with TKey wherever the key type was and TValue wherever the value type was. The calls become Lookup(names, levels, \"Isolde\") and Lookup(rarities, multipliers, Rarity.Epic).",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Isolde"];
                    int[] levels = [12, 7, 15];
                    Rarity[] rarities = [Rarity.Common, Rarity.Uncommon, Rarity.Rare, Rarity.Epic];
                    double[] multipliers = [1.0, 1.35, 1.8, 2.4];

                    Console.WriteLine($"Isolde is level {Lookup(names, levels, "Isolde")}");
                    Console.WriteLine($"Epic items get {Lookup(rarities, multipliers, Rarity.Epic)} times the budget");

                    static TValue Lookup<TKey, TValue>(TKey[] keys, TValue[] values, TKey key) => values[Array.IndexOf(keys, key)];

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Promise only what you use",
                Prompt = "`Best` is error **CS1061**: 'TScore' does not contain a definition for 'CompareTo'. Add a constraint to `TScore`, and only to `TScore`: the items are never compared, so `TItem` stays unconstrained. It should print `Most kills: Bram` and then `Best aim: Isolde`.",
                StarterCode = """
                    Hero[] party = [new Hero("Ayla"), new Hero("Bram"), new Hero("Isolde")];
                    int[] kills = [14, 22, 9];
                    double[] accuracy = [0.82, 0.64, 0.91];

                    Console.WriteLine($"Most kills: {Best(party, kills).Name}");
                    Console.WriteLine($"Best aim: {Best(party, accuracy).Name}");

                    static TItem Best<TItem, TScore>(TItem[] items, TScore[] scores)
                    {
                        int best = 0;
                        for (int i = 1; i < scores.Length; i++)
                        {
                            if (scores[i].CompareTo(scores[best]) > 0)
                            {
                                best = i;
                            }
                        }

                        return items[best];
                    }

                    record Hero(string Name);
                    """,
                ExpectedOutput = "Most kills: Bram\nBest aim: Isolde",
                MustContain = ["where TScore : IComparable<TScore>"],
                MustNotContain = ["where TItem"],
                Hint = "The where clause goes after the parameter list and names the type parameter it constrains.",
                Solution = """
                    Hero[] party = [new Hero("Ayla"), new Hero("Bram"), new Hero("Isolde")];
                    int[] kills = [14, 22, 9];
                    double[] accuracy = [0.82, 0.64, 0.91];

                    Console.WriteLine($"Most kills: {Best(party, kills).Name}");
                    Console.WriteLine($"Best aim: {Best(party, accuracy).Name}");

                    static TItem Best<TItem, TScore>(TItem[] items, TScore[] scores) where TScore : IComparable<TScore>
                    {
                        int best = 0;
                        for (int i = 1; i < scores.Length; i++)
                        {
                            if (scores[i].CompareTo(scores[best]) > 0)
                            {
                                best = i;
                            }
                        }

                        return items[best];
                    }

                    record Hero(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Swap the sides",
                Prompt = """
                    Give `Pair<TFirst, TSecond>` a body with two members:

                    - `public Pair<TSecond, TFirst> Swapped()`, returning a new pair the other way round. Look at its return type: the type arguments are swapped too.
                    - `public override string ToString()`, returning `(First, Second)` with the values filled in.

                    It should print:

                    ```
                    (Ayla, 12)
                    (12, Ayla)
                    (Wolf pelt, True)
                    (True, Wolf pelt)
                    ```
                    """,
                StarterCode = """
                    var hero = new Pair<string, int>("Ayla", 12);
                    var pelt = new Pair<string, bool>("Wolf pelt", true);
                    Console.WriteLine(hero);
                    Console.WriteLine(hero.Swapped());
                    Console.WriteLine(pelt);
                    Console.WriteLine(pelt.Swapped());

                    record Pair<TFirst, TSecond>(TFirst First, TSecond Second);
                    """,
                ExpectedOutput = "(Ayla, 12)\n(12, Ayla)\n(Wolf pelt, True)\n(True, Wolf pelt)",
                MustContain = ["public Pair<TSecond, TFirst> Swapped()"],
                Hint = "Swapped can return new(Second, First): target-typed new builds a Pair<TSecond, TFirst>, whose first value is a TSecond.",
                Solution = """
                    var hero = new Pair<string, int>("Ayla", 12);
                    var pelt = new Pair<string, bool>("Wolf pelt", true);
                    Console.WriteLine(hero);
                    Console.WriteLine(hero.Swapped());
                    Console.WriteLine(pelt);
                    Console.WriteLine(pelt.Swapped());

                    record Pair<TFirst, TSecond>(TFirst First, TSecond Second)
                    {
                        public Pair<TSecond, TFirst> Swapped() => new(Second, First);

                        public override string ToString() => $"({First}, {Second})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Pair them up",
                Prompt = """
                    Write `static Pair<TFirst, TSecond>[] PairUp<TFirst, TSecond>(TFirst[] firsts, TSecond[] seconds)`. It pairs the first item of each array, then the second, and so on, stopping at the end of the shorter array. The program has one more level than it has heroes, so the last level is left out. It should print:

                    ```
                    Ayla: level 12
                    Bram: level 7
                    Isolde: level 15
                    ```
                    """,
                StarterCode = """
                    string[] names = ["Ayla", "Bram", "Isolde"];
                    int[] levels = [12, 7, 15, 3];

                    foreach (var pair in PairUp(names, levels))
                    {
                        Console.WriteLine($"{pair.First}: level {pair.Second}");
                    }

                    record Pair<TFirst, TSecond>(TFirst First, TSecond Second);
                    """,
                ExpectedOutput = "Ayla: level 12\nBram: level 7\nIsolde: level 15",
                MustContain = ["PairUp<TFirst, TSecond>("],
                Hint = "Make a new Pair<TFirst, TSecond>[] whose length is Math.Min of the two lengths, then fill it in a for loop with new Pair<TFirst, TSecond>(firsts[i], seconds[i]).",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Isolde"];
                    int[] levels = [12, 7, 15, 3];

                    foreach (var pair in PairUp(names, levels))
                    {
                        Console.WriteLine($"{pair.First}: level {pair.Second}");
                    }

                    static Pair<TFirst, TSecond>[] PairUp<TFirst, TSecond>(TFirst[] firsts, TSecond[] seconds)
                    {
                        int count = Math.Min(firsts.Length, seconds.Length);
                        var pairs = new Pair<TFirst, TSecond>[count];
                        for (int i = 0; i < count; i++)
                        {
                            pairs[i] = new Pair<TFirst, TSecond>(firsts[i], seconds[i]);
                        }

                        return pairs;
                    }

                    record Pair<TFirst, TSecond>(TFirst First, TSecond Second);
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Name them all",
                Prompt = """
                    `Equip` gives every hero a new `TValue`, but nothing in its arguments says what `TValue` is, so the call has to name it. Naming just `<Satchel>` is error **CS0305**: Using the generic method ... requires 2 type arguments. Name both type arguments in the call, and leave `Equip` as it is. It should print:

                    ```
                    Ayla gets a satchel with 6 slots
                    Bram gets a satchel with 6 slots
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram"];
                    Pair<string, Satchel>[] kit = Equip<Satchel>(party);
                    foreach (var entry in kit)
                    {
                        Console.WriteLine($"{entry.First} gets a satchel with {entry.Second.Slots} slots");
                    }

                    static Pair<TKey, TValue>[] Equip<TKey, TValue>(TKey[] keys) where TValue : new()
                    {
                        var pairs = new Pair<TKey, TValue>[keys.Length];
                        for (int i = 0; i < keys.Length; i++)
                        {
                            pairs[i] = new Pair<TKey, TValue>(keys[i], new TValue());
                        }

                        return pairs;
                    }

                    record Pair<TFirst, TSecond>(TFirst First, TSecond Second);

                    class Satchel
                    {
                        public int Slots { get; } = 6;
                    }
                    """,
                ExpectedOutput = "Ayla gets a satchel with 6 slots\nBram gets a satchel with 6 slots",
                MustContain = ["Equip<string, Satchel>(party)"],
                Hint = "Once you name any type argument you must name them all, in the order the method declares them: TKey first, then TValue.",
                Solution = """
                    string[] party = ["Ayla", "Bram"];
                    Pair<string, Satchel>[] kit = Equip<string, Satchel>(party);
                    foreach (var entry in kit)
                    {
                        Console.WriteLine($"{entry.First} gets a satchel with {entry.Second.Slots} slots");
                    }

                    static Pair<TKey, TValue>[] Equip<TKey, TValue>(TKey[] keys) where TValue : new()
                    {
                        var pairs = new Pair<TKey, TValue>[keys.Length];
                        for (int i = 0; i < keys.Length; i++)
                        {
                            pairs[i] = new Pair<TKey, TValue>(keys[i], new TValue());
                        }

                        return pairs;
                    }

                    record Pair<TFirst, TSecond>(TFirst First, TSecond Second);

                    class Satchel
                    {
                        public int Slots { get; } = 6;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The item budget table",
                Prompt = """
                    An item's stat budget is its level × its rarity's multiplier × its slot's weight. Write `class Table<TKey, TValue>(int capacity)` to hold the multipliers and weights:

                    - `void Set(TKey key, TValue value)`: if the key is already in the table, replace its value; otherwise add the key and value.
                    - `TValue Get(TKey key)`: the value stored for that key.
                    - `int Count`: how many keys the table holds.

                    Rare is set twice, so the table should keep its second value and count it once. It should print:

                    ```
                    Rarities: 4, slots: 4
                    A level 15 rare weapon has 43.2 to spend.
                    Level 20 uncommon gloves have 21.6 to spend.
                    ```
                    """,
                StarterCode = """
                    var rarity = new Table<Rarity, double>(5);
                    rarity.Set(Rarity.Common, 1.0);
                    rarity.Set(Rarity.Uncommon, 1.35);
                    rarity.Set(Rarity.Rare, 1.5);
                    rarity.Set(Rarity.Rare, 1.8);
                    rarity.Set(Rarity.Epic, 2.4);

                    var slots = new Table<string, double>(4);
                    slots.Set("weapon", 1.6);
                    slots.Set("chest", 1.2);
                    slots.Set("head", 1.0);
                    slots.Set("hands", 0.8);

                    Console.WriteLine($"Rarities: {rarity.Count}, slots: {slots.Count}");
                    double weapon = 15 * rarity.Get(Rarity.Rare) * slots.Get("weapon");
                    Console.WriteLine($"A level 15 rare weapon has {weapon:F1} to spend.");
                    double gloves = 20 * rarity.Get(Rarity.Uncommon) * slots.Get("hands");
                    Console.WriteLine($"Level 20 uncommon gloves have {gloves:F1} to spend.");

                    class Table<TKey, TValue>(int capacity)
                    {
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Rarities: 4, slots: 4\nA level 15 rare weapon has 43.2 to spend.\nLevel 20 uncommon gloves have 21.6 to spend.",
                MustContain = ["class Table<TKey, TValue>(int capacity)"],
                Hint = "Keep two arrays of the same capacity, a TKey[] and a TValue[], with the value for _keys[i] at _values[i]. Only search the filled part: Array.IndexOf(_keys, key, 0, Count) looks at Count items starting from 0, and gives -1 when the key isn't there. (Searching the whole array would find the empty slots, which hold default values: Common is 0, so an empty Rarity slot looks like Common.)",
                Solution = """
                    var rarity = new Table<Rarity, double>(5);
                    rarity.Set(Rarity.Common, 1.0);
                    rarity.Set(Rarity.Uncommon, 1.35);
                    rarity.Set(Rarity.Rare, 1.5);
                    rarity.Set(Rarity.Rare, 1.8);
                    rarity.Set(Rarity.Epic, 2.4);

                    var slots = new Table<string, double>(4);
                    slots.Set("weapon", 1.6);
                    slots.Set("chest", 1.2);
                    slots.Set("head", 1.0);
                    slots.Set("hands", 0.8);

                    Console.WriteLine($"Rarities: {rarity.Count}, slots: {slots.Count}");
                    double weapon = 15 * rarity.Get(Rarity.Rare) * slots.Get("weapon");
                    Console.WriteLine($"A level 15 rare weapon has {weapon:F1} to spend.");
                    double gloves = 20 * rarity.Get(Rarity.Uncommon) * slots.Get("hands");
                    Console.WriteLine($"Level 20 uncommon gloves have {gloves:F1} to spend.");

                    class Table<TKey, TValue>(int capacity)
                    {
                        private readonly TKey[] _keys = new TKey[capacity];
                        private readonly TValue[] _values = new TValue[capacity];

                        public int Count { get; private set; }

                        public void Set(TKey key, TValue value)
                        {
                            int index = Array.IndexOf(_keys, key, 0, Count);
                            if (index < 0)
                            {
                                index = Count;
                                _keys[index] = key;
                                Count++;
                            }

                            _values[index] = value;
                        }

                        public TValue Get(TKey key) => _values[Array.IndexOf(_keys, key, 0, Count)];
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.5.d1",
                Prompt = "This should print `Wanted: Grey wolf. Reward: 40 gold.`. The compiler says **CS1503**: Argument 1: cannot convert from 'string' to 'int', and the same for argument 2.",
                BrokenCode = """
                    var hunt = new Bounty<int, string>("Grey wolf", 40);
                    Console.WriteLine($"Wanted: {hunt.Target}. Reward: {hunt.Reward} gold.");

                    record Bounty<TTarget, TReward>(TTarget Target, TReward Reward);
                    """,
                ExpectedOutput = "Wanted: Grey wolf. Reward: 40 gold.",
                Hint = "Type arguments fill type parameters in order. Which comes first in Bounty<TTarget, TReward>, and what type is the target here?",
                Solution = """
                    var hunt = new Bounty<string, int>("Grey wolf", 40);
                    Console.WriteLine($"Wanted: {hunt.Target}. Reward: {hunt.Reward} gold.");

                    record Bounty<TTarget, TReward>(TTarget Target, TReward Reward);
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.5.d2",
                Prompt = "This should print `8 wolf pelts for the Ember opal`. The compiler says **CS0692**: Duplicate type parameter 'T', and then more errors that follow from it.",
                BrokenCode = """
                    var deal = new Trade<int, string>(8, "Ember opal");
                    Console.WriteLine($"{deal.Give} wolf pelts for the {deal.Get}");

                    record Trade<T, T>(T Give, T Get);
                    """,
                ExpectedOutput = "8 wolf pelts for the Ember opal",
                Hint = "Each type parameter needs its own name, and each property should use the one that matches it. TGive and TGet say what they're for.",
                Solution = """
                    var deal = new Trade<int, string>(8, "Ember opal");
                    Console.WriteLine($"{deal.Give} wolf pelts for the {deal.Get}");

                    record Trade<TGive, TGet>(TGive Give, TGet Get);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How do you declare a record with one type parameter for a key and another for a value?",
                null,
                ["record Entry<TKey, TValue>(TKey Key, TValue Value);", "record Entry<T, T>(T Key, T Value);", "record Entry<T><T>(T Key, T Value);", "record Entry<TKey; TValue>(TKey Key, TValue Value);"],
                0,
                "Type parameters are separated by commas, and each needs its own name. Two called T is CS0692."),
            new QuizQuestion(
                "Are `Bounty<string, int>` and `Bounty<int, string>` the same type?",
                null,
                ["No: the order of the type arguments matters", "Yes: they're made of the same two types", "Yes, but only for records", "Only when their values are equal"],
                0,
                "The first type argument fills the first type parameter. Swapping them makes a different type."),
            new QuizQuestion(
                "For `static TValue Lookup<TKey, TValue>(TKey[] keys, TValue[] values, TKey key)`, what does `Lookup<string>(names, levels, \"Bram\")` do?",
                null,
                ["Error CS0305: name both type arguments, or neither", "Returns Bram's level: the compiler fills in TValue", "Error CS0411", "Returns null"],
                0,
                "C# can't mix named and inferred type arguments. Lookup(names, levels, \"Bram\") infers both."),
            new QuizQuestion(
                "In `static TItem Best<TItem, TScore>(TItem[] items, TScore[] scores) where TScore : IComparable<TScore>`, what can the method do with a `TItem`?",
                null,
                ["Only what works for every type, such as storing and returning it", "Call CompareTo on it", "Everything it can do with a TScore", "Nothing at all"],
                0,
                "The where clause only constrains TScore. TItem is unconstrained, so only what every type has is available."),
            new QuizQuestion(
                "What is the tuple type `(string, int)` short for?",
                null,
                ["ValueTuple<string, int>", "Pair<string, int>", "object[]", "KeyValuePair<string, int>"],
                0,
                "Tuples are .NET's generic ValueTuple structs, here with two type parameters."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.5.c1", "How do you name several type parameters?", "T plus a word saying what each is for, such as TKey and TValue, separated by commas."),
            new RecapCard("2.14.5.c2", "How are constraints written with several type parameters?", "One where clause for each type parameter that needs a promise, such as where TScore : IComparable<TScore>. The others stay unconstrained."),
            new RecapCard("2.14.5.c3", "Can you name just one of two type arguments in a call?", "No. Let the compiler infer them all, or name them all. Naming some is CS0305."),
        ],
    };

    private static LessonContent GenericInterfaces() => new()
    {
        LessonId = "2.14.6",
        Concept = """
            You've implemented generic interfaces since unit 2.8: `IComparable<Hero>`, `IEquatable<Item>`, `IComparer<Hero>`. Now you can declare your own. A **generic interface** has a type parameter, just like a generic class:

            ```
            interface IStore<T>
            {
                int Count { get; }

                void Put(T item);

                T Take();
            }
            ```

            It describes anything that stores items of one type: a quiver of arrows, a chest of gems, a pantry of rations. Each has the same three members, with the right type in each.

            Think of the couriers' guild contract. It says "carries one parcel, signs for it, hands it over", and a blank at the top says what the parcel is. A letter courier and a crate courier sign the same contract with different words in the blank, and the guild can hire either without learning new rules.

            **Three ways to implement one.**

            1. **Fill in the type.** `class Quiver : IStore<Arrow>`. The class's `Put` takes an `Arrow`, and its `Take` returns one.
            2. **Pass your own type parameter on.** `class Chest<T> : IStore<T>`. A `Chest<Gem>` is an `IStore<Gem>`, and a `Chest<Arrow>` is an `IStore<Arrow>`.
            3. **Implement it more than once.** `class Fence : IAppraiser<Pelt>, IAppraiser<Gem>`. Each is a separate interface, so the class needs both sets of members. When they differ by parameter type, as `int Appraise(Pelt pelt)` and `int Appraise(Gem gem)` do, ordinary overloads cover both. When two members would be identical, such as an `int Count` in each, implement one or both explicitly (lesson 2.8.4), so each interface gets its own answer.

            **Code against the interface.** A method with an `IStore<Arrow>` parameter takes a `Quiver`, a `Chest<Arrow>` or anything else that stores arrows. A generic method can take any store at all: `static void Empty<T>(IStore<T> store)`.

            **The type argument is part of the interface.** `IStore<Arrow>` and `IStore<Gem>` are different interfaces. A class that implements one doesn't implement the other. And a method that wants an `IStore<Creature>` won't take an `IStore<Wolf>` (**CS1503**), even though every wolf is a creature. Lesson 2.14.7 shows when that rule can be relaxed, and why it can't be for a store you can put things into.

            **The self type.** Sometimes an interface needs to talk about the type that implements it. A sword's `Upgraded()` should return a sword, not some general "upgradable thing". So the interface takes that type as its parameter:

            ```
            interface IUpgradable<TSelf> where TSelf : IUpgradable<TSelf>
            {
                TSelf Upgraded();
            }
            ```

            `record Sword(int Damage) : IUpgradable<Sword>` fills the blank with itself, so its `Upgraded()` returns a `Sword`. The constraint says that whatever fills the blank must be upgradable too. You've written this shape before: `Hero : IComparable<Hero>` passes itself in the same way. It works with static abstract members (lesson 2.8.6) as well: with `static abstract TSelf Spawn(int level);` in the interface, `T.Spawn(3)` gives back a real `T`, not just an `IMonster`. .NET's number types are built on this pattern: `int` implements `INumber<int>` (lesson 2.14.9).

            **Errors to know:**

            - **CS0535**: 'Quiver' does not implement interface member 'IStore<Arrow>.Take()'.
            - **CS0738**: the member is there, but it returns the wrong type, so it doesn't count.
            - **CS1503**: an `IStore<Wolf>` was given where an `IStore<Creature>` was wanted.
            - **CS0305**: `IStore` was written without its type argument.
            """,
        UnderTheHood = """
            **One definition, one interface per type argument.** `IStore<T>` is compiled once, but at run time `IStore<Arrow>` and `IStore<Gem>` are separate interface types, each with its own slots. A class that implements both has two entries in its table of interfaces, and a call through `IStore<Gem>` goes to the gem members. `fence is IAppraiser<Gem>` checks for that exact interface.

            **Overloads are picked while compiling.** `fence.Appraise(pelt)` calls the `Pelt` version because the compiler sees a `Pelt` argument. Through an `IAppraiser<Pelt>` variable, only the pelt member is visible at all, so passing it a gem is an error.

            **Explicit members are hidden.** An explicit member such as `int ICounter<Pelt>.Count` has no public name on the class. It's only reachable through that interface, which is exactly why it can sit beside an `int ICounter<Hide>.Count` without a clash.

            **The self type is a convention.** C# has no keyword meaning "the type implementing me". `where TSelf : IUpgradable<TSelf>` only demands that `TSelf` is upgradable, so `record Axe : IUpgradable<Sword>` would compile. In practice every type passes itself, and the constraint makes mistakes rarer. The pattern is old: it came from C++, where it's called the curiously recurring template pattern.

            **Structs and interfaces.** Passing a struct as an interface type, such as `IStore<Arrow>`, boxes it (lesson 2.9.10). A generic method that takes `T` with `where T : IStore<Arrow>` doesn't, because each struct gets its own machine code (lesson 2.14.4).
            """,
        Examples =
        [
            new WorkedExample(
                "One interface, two kinds of store",
                """
                var quiver = new Quiver();
                quiver.Put(new Arrow("Ember"));
                quiver.Put(new Arrow("Barbed"));

                var chest = new Chest<Arrow>(5);
                chest.Put(new Arrow("Frost"));
                chest.Put(new Arrow("Ash"));
                chest.Put(new Arrow("Bone"));

                Report("Quiver", quiver);
                Report("Chest", chest);
                Console.WriteLine($"You draw a {chest.Take().Kind} arrow from the chest.");

                static void Report(string name, IStore<Arrow> store) => Console.WriteLine($"{name}: {store.Count} arrows");

                interface IStore<T>
                {
                    int Count { get; }

                    void Put(T item);

                    T Take();
                }

                class Quiver : IStore<Arrow>
                {
                    private readonly Arrow[] _arrows = new Arrow[20];

                    public int Count { get; private set; }

                    public void Put(Arrow item) => _arrows[Count++] = item;

                    public Arrow Take() => _arrows[--Count];
                }

                class Chest<T>(int size) : IStore<T>
                {
                    private readonly T[] _items = new T[size];

                    public int Count { get; private set; }

                    public void Put(T item) => _items[Count++] = item;

                    public T Take() => _items[--Count];
                }

                record Arrow(string Kind);
                """,
                """
                It prints:

                ```
                Quiver: 2 arrows
                Chest: 3 arrows
                You draw a Bone arrow from the chest.
                ```

                - `Quiver` fills in the type: it's an `IStore<Arrow>` and nothing else, so its members take and return `Arrow`s.
                - `Chest<T>` passes its own `T` on. `Chest<Arrow>` is an `IStore<Arrow>`; a `Chest<Gem>` would be an `IStore<Gem>`.
                - `Report` takes any `IStore<Arrow>`, so it accepts both without knowing which class it has.
                - `_items[Count++] = item` stores at the current count, then adds one. `_items[--Count]` takes one off first, then reads, so the last item in is the first out.

                Add `Report("Chest", new Chest<string>(2));`. It's CS1503: a store of strings isn't a store of arrows.
                """),
            new WorkedExample(
                "Implemented twice",
                """
                var fence = new Fence();
                Console.WriteLine(fence.Appraise(new Pelt("Wolf pelt", Prime: true)));
                Console.WriteLine(fence.Appraise(new Gem("Ember opal", 12)));

                Gem[] gems = [new Gem("Ember opal", 12), new Gem("Frost jade", 18)];
                Console.WriteLine($"The gems fetch {Total(fence, gems)} gold.");

                static int Total(IAppraiser<Gem> appraiser, Gem[] gems)
                {
                    int total = 0;
                    foreach (Gem gem in gems)
                    {
                        total += appraiser.Appraise(gem);
                    }

                    return total;
                }

                interface IAppraiser<T>
                {
                    int Appraise(T item);
                }

                class Fence : IAppraiser<Pelt>, IAppraiser<Gem>
                {
                    public int Appraise(Pelt pelt) => pelt.Prime ? 12 : 5;

                    public int Appraise(Gem gem) => gem.Power * 3;
                }

                record Pelt(string Name, bool Prime);

                record Gem(string Name, int Power);
                """,
                """
                It prints:

                ```
                12
                36
                The gems fetch 90 gold.
                ```

                - `Fence` implements `IAppraiser<Pelt>` and `IAppraiser<Gem>`: two separate interfaces from one generic one.
                - Each needs an `Appraise` with its own parameter type, and two overloads cover them.
                - `Total` wants an `IAppraiser<Gem>`. A `Fence` is one, so it fits, and inside `Total` only the gem version can be called.

                Remove `, IAppraiser<Gem>` from `Fence`'s list. The methods are still there, but `Total(fence, gems)` is now CS1503: the class never promised to appraise gems.
                """),
            new WorkedExample(
                "The self type",
                """
                var sword = new Sword(10);
                Sword honed = Upgrade(sword, 3);
                Console.WriteLine($"Sword: {sword.Damage} damage, after 3 upgrades {honed.Damage}");

                var satchel = new Satchel(6);
                Console.WriteLine($"Satchel: {Upgrade(satchel, 2).Slots} slots after 2 upgrades");

                static T Upgrade<T>(T item, int times) where T : IUpgradable<T>
                {
                    T current = item;
                    for (int i = 0; i < times; i++)
                    {
                        current = current.Upgraded();
                    }

                    return current;
                }

                interface IUpgradable<TSelf> where TSelf : IUpgradable<TSelf>
                {
                    TSelf Upgraded();
                }

                record Sword(int Damage) : IUpgradable<Sword>
                {
                    public Sword Upgraded() => this with { Damage = Damage + 4 };
                }

                record Satchel(int Slots) : IUpgradable<Satchel>
                {
                    public Satchel Upgraded() => this with { Slots = Slots + 2 };
                }
                """,
                """
                It prints:

                ```
                Sword: 10 damage, after 3 upgrades 22
                Satchel: 10 slots after 2 upgrades
                ```

                - `Sword` implements `IUpgradable<Sword>`, so its `Upgraded()` must return a `Sword`.
                - `Upgrade<T>` asks for `where T : IUpgradable<T>`: "a type that upgrades into itself". So `current.Upgraded()` gives back a `T`, and the loop can keep going.
                - Given a sword, `Upgrade` returns a `Sword`, so `honed.Damage` works with no cast. The original `sword` is unchanged, because `with` makes a copy (lesson 2.9.6).

                Change `IUpgradable<TSelf>` to a plain `interface IUpgradable` whose `Upgraded()` returns `IUpgradable`. Now `Upgrade` can only promise an `IUpgradable`, and `honed.Damage` needs a cast.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                IStore<Gem> vault = new Chest<Gem>(3);
                vault.Put(new Gem("Ember opal"));
                vault.Put(new Gem("Frost jade"));
                Console.WriteLine($"{vault.Count}: {vault.Take().Name}");

                interface IStore<T>
                {
                    int Count { get; }

                    void Put(T item);

                    T Take();
                }

                class Chest<T>(int size) : IStore<T>
                {
                    private readonly T[] _items = new T[size];

                    public int Count { get; private set; }

                    public void Put(T item) => _items[Count++] = item;

                    public T Take() => _items[--Count];
                }

                record Gem(string Name);
                """,
                "What does this print?",
                ["2: Frost jade", "1: Frost jade", "2: Ember opal", "Error: a variable can't have an interface type"],
                0,
                "The parts of an interpolated string are worked out left to right, so Count is read as 2 before Take removes the last gem put in, the Frost jade."),
            new PredictQuestion(
                """
                IStore<Gem> vault = new Quiver();

                class Quiver : IStore<Arrow>
                {
                    // Count, Put and Take for arrows
                }
                """,
                "What happens?",
                ["Error CS0266: a Quiver is an IStore<Arrow>, not an IStore<Gem>", "It works: Quiver implements IStore", "It compiles, then crashes when a gem is put in", "Error CS0305"],
                0,
                "IStore<Arrow> and IStore<Gem> are different interfaces. Quiver only implements the first."),
            new PredictQuestion(
                """
                var fence = new Fence();
                IAppraiser<Pelt> furrier = fence;
                Console.WriteLine(furrier.Appraise(new Gem("Ember opal", 12)));

                interface IAppraiser<T>
                {
                    int Appraise(T item);
                }

                class Fence : IAppraiser<Pelt>, IAppraiser<Gem>
                {
                    public int Appraise(Pelt pelt) => pelt.Prime ? 12 : 5;

                    public int Appraise(Gem gem) => gem.Power * 3;
                }

                record Pelt(string Name, bool Prime);

                record Gem(string Name, int Power);
                """,
                "What happens?",
                ["Error CS1503: through an IAppraiser<Pelt>, Appraise only takes a Pelt", "It prints 36", "It prints 12", "It compiles, then crashes"],
                0,
                "The variable's type decides what you can call. IAppraiser<Pelt> has one member, Appraise(Pelt), even though the object could do more."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Finish the quiver",
                Prompt = """
                    `Quiver` is error **CS0535**: 'Quiver' does not implement interface member 'IStore<Arrow>.Take()'. Add `public Arrow Take()`, which takes away the last arrow put in and returns it. It should print:

                    ```
                    Arrows: 2
                    You nock a Barbed arrow.
                    Arrows: 1
                    ```
                    """,
                StarterCode = """
                    var quiver = new Quiver();
                    quiver.Put(new Arrow("Ember"));
                    quiver.Put(new Arrow("Barbed"));
                    Console.WriteLine($"Arrows: {quiver.Count}");
                    Console.WriteLine($"You nock a {quiver.Take().Kind} arrow.");
                    Console.WriteLine($"Arrows: {quiver.Count}");

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }

                    class Quiver : IStore<Arrow>
                    {
                        private readonly Arrow[] _arrows = new Arrow[20];

                        public int Count { get; private set; }

                        public void Put(Arrow item)
                        {
                            _arrows[Count] = item;
                            Count++;
                        }
                    }

                    record Arrow(string Kind);
                    """,
                ExpectedOutput = "Arrows: 2\nYou nock a Barbed arrow.\nArrows: 1",
                MustContain = ["public Arrow Take()"],
                Hint = "In IStore<Arrow>, T is Arrow, so Take returns an Arrow. Count is the next free place, so the last arrow is at Count - 1: take one off Count, then return _arrows[Count].",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Put(new Arrow("Ember"));
                    quiver.Put(new Arrow("Barbed"));
                    Console.WriteLine($"Arrows: {quiver.Count}");
                    Console.WriteLine($"You nock a {quiver.Take().Kind} arrow.");
                    Console.WriteLine($"Arrows: {quiver.Count}");

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }

                    class Quiver : IStore<Arrow>
                    {
                        private readonly Arrow[] _arrows = new Arrow[20];

                        public int Count { get; private set; }

                        public void Put(Arrow item)
                        {
                            _arrows[Count] = item;
                            Count++;
                        }

                        public Arrow Take()
                        {
                            Count--;
                            return _arrows[Count];
                        }
                    }

                    record Arrow(string Kind);
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e2",
                Tier = ExerciseTier.Core,
                Title = "One interface instead of two",
                Prompt = """
                    `IGemScorer` and `IHeroScorer` are the same interface with different types. Replace both with one generic interface, `interface IScorer<T>`, with one member, `int Score(T item);`. Make `PowerScorer` an `IScorer<Gem>` and `LevelScorer` an `IScorer<Hero>`, and change the two variables to match. It should print:

                    ```
                    Ember opal scores 120
                    Bram scores 700
                    ```
                    """,
                StarterCode = """
                    IGemScorer gems = new PowerScorer();
                    IHeroScorer heroes = new LevelScorer();
                    Console.WriteLine($"Ember opal scores {gems.Score(new Gem("Ember opal", 12))}");
                    Console.WriteLine($"Bram scores {heroes.Score(new Hero("Bram", 7))}");

                    interface IGemScorer
                    {
                        int Score(Gem gem);
                    }

                    interface IHeroScorer
                    {
                        int Score(Hero hero);
                    }

                    class PowerScorer : IGemScorer
                    {
                        public int Score(Gem gem) => gem.Power * 10;
                    }

                    class LevelScorer : IHeroScorer
                    {
                        public int Score(Hero hero) => hero.Level * 100;
                    }

                    record Gem(string Name, int Power);

                    record Hero(string Name, int Level);
                    """,
                ExpectedOutput = "Ember opal scores 120\nBram scores 700",
                MustContain = ["interface IScorer<T>", "IScorer<Gem> gems", "IScorer<Hero> heroes"],
                MustNotContain = ["IGemScorer", "IHeroScorer"],
                Hint = "The classes' methods stay exactly as they are: in IScorer<Gem>, Score takes a Gem, which is what PowerScorer already has.",
                Solution = """
                    IScorer<Gem> gems = new PowerScorer();
                    IScorer<Hero> heroes = new LevelScorer();
                    Console.WriteLine($"Ember opal scores {gems.Score(new Gem("Ember opal", 12))}");
                    Console.WriteLine($"Bram scores {heroes.Score(new Hero("Bram", 7))}");

                    interface IScorer<T>
                    {
                        int Score(T item);
                    }

                    class PowerScorer : IScorer<Gem>
                    {
                        public int Score(Gem gem) => gem.Power * 10;
                    }

                    class LevelScorer : IScorer<Hero>
                    {
                        public int Score(Hero hero) => hero.Level * 100;
                    }

                    record Gem(string Name, int Power);

                    record Hero(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Any store of arrows",
                Prompt = """
                    `ReportQuiver` and `ReportChest` do the same job for two classes that both implement `IStore<Arrow>`. Replace them with one method, `static string Report(string name, IStore<Arrow> store)`, and use it for both. It should print:

                    ```
                    Quiver: 2 arrows
                    Chest: 3 arrows
                    ```
                    """,
                StarterCode = """
                    var quiver = new Quiver();
                    quiver.Put(new Arrow("Ember"));
                    quiver.Put(new Arrow("Barbed"));

                    var chest = new Chest<Arrow>(5);
                    chest.Put(new Arrow("Frost"));
                    chest.Put(new Arrow("Ash"));
                    chest.Put(new Arrow("Bone"));

                    Console.WriteLine(ReportQuiver(quiver));
                    Console.WriteLine(ReportChest(chest));

                    static string ReportQuiver(Quiver quiver) => $"Quiver: {quiver.Count} arrows";

                    static string ReportChest(Chest<Arrow> chest) => $"Chest: {chest.Count} arrows";

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }

                    class Quiver : IStore<Arrow>
                    {
                        private readonly Arrow[] _arrows = new Arrow[20];

                        public int Count { get; private set; }

                        public void Put(Arrow item) => _arrows[Count++] = item;

                        public Arrow Take() => _arrows[--Count];
                    }

                    class Chest<T>(int size) : IStore<T>
                    {
                        private readonly T[] _items = new T[size];

                        public int Count { get; private set; }

                        public void Put(T item) => _items[Count++] = item;

                        public T Take() => _items[--Count];
                    }

                    record Arrow(string Kind);
                    """,
                ExpectedOutput = "Quiver: 2 arrows\nChest: 3 arrows",
                MustContain = ["static string Report(string name, IStore<Arrow> store)"],
                MustNotContain = ["ReportQuiver", "ReportChest"],
                Hint = "Count is part of IStore<Arrow>, so the method can read it whichever class it's given. Call Report(\"Quiver\", quiver) and Report(\"Chest\", chest).",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Put(new Arrow("Ember"));
                    quiver.Put(new Arrow("Barbed"));

                    var chest = new Chest<Arrow>(5);
                    chest.Put(new Arrow("Frost"));
                    chest.Put(new Arrow("Ash"));
                    chest.Put(new Arrow("Bone"));

                    Console.WriteLine(Report("Quiver", quiver));
                    Console.WriteLine(Report("Chest", chest));

                    static string Report(string name, IStore<Arrow> store) => $"{name}: {store.Count} arrows";

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }

                    class Quiver : IStore<Arrow>
                    {
                        private readonly Arrow[] _arrows = new Arrow[20];

                        public int Count { get; private set; }

                        public void Put(Arrow item) => _arrows[Count++] = item;

                        public Arrow Take() => _arrows[--Count];
                    }

                    class Chest<T>(int size) : IStore<T>
                    {
                        private readonly T[] _items = new T[size];

                        public int Count { get; private set; }

                        public void Put(T item) => _items[Count++] = item;

                        public T Take() => _items[--Count];
                    }

                    record Arrow(string Kind);
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Gems as well as pelts",
                Prompt = "`Total(fence, gems)` is error **CS1503**: the fence only implements `IAppraiser<Pelt>`. Make `Fence` implement `IAppraiser<Gem>` as well, with `public int Appraise(Gem gem)` paying 3 gold for each point of `Power`. It should print `A prime pelt: 12 gold` and then `The gems fetch 90 gold.`",
                StarterCode = """
                    var fence = new Fence();
                    Console.WriteLine($"A prime pelt: {fence.Appraise(new Pelt("Wolf pelt", Prime: true))} gold");

                    Gem[] gems = [new Gem("Ember opal", 12), new Gem("Frost jade", 18)];
                    Console.WriteLine($"The gems fetch {Total(fence, gems)} gold.");

                    static int Total(IAppraiser<Gem> appraiser, Gem[] gems)
                    {
                        int total = 0;
                        foreach (Gem gem in gems)
                        {
                            total += appraiser.Appraise(gem);
                        }

                        return total;
                    }

                    interface IAppraiser<T>
                    {
                        int Appraise(T item);
                    }

                    class Fence : IAppraiser<Pelt>
                    {
                        public int Appraise(Pelt pelt) => pelt.Prime ? 12 : 5;
                    }

                    record Pelt(string Name, bool Prime);

                    record Gem(string Name, int Power);
                    """,
                ExpectedOutput = "A prime pelt: 12 gold\nThe gems fetch 90 gold.",
                MustContain = ["public int Appraise(Gem gem)"],
                Hint = "Add IAppraiser<Gem> to the class's list after a comma, then an overload of Appraise that takes a Gem.",
                Solution = """
                    var fence = new Fence();
                    Console.WriteLine($"A prime pelt: {fence.Appraise(new Pelt("Wolf pelt", Prime: true))} gold");

                    Gem[] gems = [new Gem("Ember opal", 12), new Gem("Frost jade", 18)];
                    Console.WriteLine($"The gems fetch {Total(fence, gems)} gold.");

                    static int Total(IAppraiser<Gem> appraiser, Gem[] gems)
                    {
                        int total = 0;
                        foreach (Gem gem in gems)
                        {
                            total += appraiser.Appraise(gem);
                        }

                        return total;
                    }

                    interface IAppraiser<T>
                    {
                        int Appraise(T item);
                    }

                    class Fence : IAppraiser<Pelt>, IAppraiser<Gem>
                    {
                        public int Appraise(Pelt pelt) => pelt.Prime ? 12 : 5;

                        public int Appraise(Gem gem) => gem.Power * 3;
                    }

                    record Pelt(string Name, bool Prime);

                    record Gem(string Name, int Power);
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A crate for anything",
                Prompt = """
                    Write `class Crate<T>(int size) : IStore<T>`, holding up to `size` items in a `T[]`. `Put` adds an item, and `Take` takes away the last one put in and returns it. The generic method `Unload` already works with any `IStore<T>`. It should print:

                    ```
                    Unloading: Antidote
                    Unloading: Healing potion
                    Unloading: 40
                    Unloading: 25
                    ```
                    """,
                StarterCode = """
                    IStore<string> potions = new Crate<string>(3);
                    potions.Put("Healing potion");
                    potions.Put("Antidote");
                    Unload(potions);

                    IStore<int> purses = new Crate<int>(2);
                    purses.Put(25);
                    purses.Put(40);
                    Unload(purses);

                    static void Unload<T>(IStore<T> store)
                    {
                        while (store.Count > 0)
                        {
                            Console.WriteLine($"Unloading: {store.Take()}");
                        }
                    }

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }
                    """,
                ExpectedOutput = "Unloading: Antidote\nUnloading: Healing potion\nUnloading: 40\nUnloading: 25",
                MustContain = ["class Crate<T>(int size) : IStore<T>"],
                Hint = "A private readonly T[] _items = new T[size];, a Count with a private setter, and Put and Take that use Count as the next free place.",
                Solution = """
                    IStore<string> potions = new Crate<string>(3);
                    potions.Put("Healing potion");
                    potions.Put("Antidote");
                    Unload(potions);

                    IStore<int> purses = new Crate<int>(2);
                    purses.Put(25);
                    purses.Put(40);
                    Unload(purses);

                    static void Unload<T>(IStore<T> store)
                    {
                        while (store.Count > 0)
                        {
                            Console.WriteLine($"Unloading: {store.Take()}");
                        }
                    }

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }

                    class Crate<T>(int size) : IStore<T>
                    {
                        private readonly T[] _items = new T[size];

                        public int Count { get; private set; }

                        public void Put(T item)
                        {
                            _items[Count] = item;
                            Count++;
                        }

                        public T Take()
                        {
                            Count--;
                            return _items[Count];
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two counts, one tanner",
                Prompt = """
                    The tanner counts pelts and hides separately, but the program prints `Pelts: 3, hides: 3`. One public `Count` matches both `ICounter<Pelt>.Count` and `ICounter<Hide>.Count`, so both interfaces give the same answer. Replace it with two explicit implementations, `int ICounter<Pelt>.Count` returning the pelts and `int ICounter<Hide>.Count` returning the hides. It should print `Pelts: 2, hides: 1`.
                    """,
                StarterCode = """
                    var tanner = new Tanner();
                    tanner.Add(new Pelt("Wolf pelt"));
                    tanner.Add(new Pelt("Bear pelt"));
                    tanner.Add(new Hide("Boar hide"));

                    ICounter<Pelt> pelts = tanner;
                    ICounter<Hide> hides = tanner;
                    Console.WriteLine($"Pelts: {pelts.Count}, hides: {hides.Count}");

                    interface ICounter<T>
                    {
                        int Count { get; }

                        void Add(T item);
                    }

                    class Tanner : ICounter<Pelt>, ICounter<Hide>
                    {
                        private int _pelts;
                        private int _hides;

                        public int Count => _pelts + _hides;

                        public void Add(Pelt pelt) => _pelts++;

                        public void Add(Hide hide) => _hides++;
                    }

                    record Pelt(string Name);

                    record Hide(string Name);
                    """,
                ExpectedOutput = "Pelts: 2, hides: 1",
                MustContain = ["int ICounter<Pelt>.Count", "int ICounter<Hide>.Count"],
                Hint = "An explicit member has no access modifier and names its interface before the member: int ICounter<Pelt>.Count => _pelts;",
                Solution = """
                    var tanner = new Tanner();
                    tanner.Add(new Pelt("Wolf pelt"));
                    tanner.Add(new Pelt("Bear pelt"));
                    tanner.Add(new Hide("Boar hide"));

                    ICounter<Pelt> pelts = tanner;
                    ICounter<Hide> hides = tanner;
                    Console.WriteLine($"Pelts: {pelts.Count}, hides: {hides.Count}");

                    interface ICounter<T>
                    {
                        int Count { get; }

                        void Add(T item);
                    }

                    class Tanner : ICounter<Pelt>, ICounter<Hide>
                    {
                        private int _pelts;
                        private int _hides;

                        int ICounter<Pelt>.Count => _pelts;

                        int ICounter<Hide>.Count => _hides;

                        public void Add(Pelt pelt) => _pelts++;

                        public void Add(Hide hide) => _hides++;
                    }

                    record Pelt(string Name);

                    record Hide(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Spawn the exact type",
                Prompt = """
                    `Spawn<T>` should build creatures of whatever type it's given, using each type's own static `Spawn`. It doesn't compile, because `ISpawnable<TSelf>` doesn't promise a `Spawn` method yet. Add the static abstract member `static abstract TSelf Spawn(int level);` to the interface (lesson 2.8.6). Because it returns `TSelf`, `T.Spawn(level)` gives back a real `T`. It should print:

                    ```
                    A wolf with 50 health howls.
                    A wolf with 50 health howls.
                    A wight with 65 health moans.
                    ```
                    """,
                StarterCode = """
                    Wolf[] pack = Spawn<Wolf>(2, level: 3);
                    Wight[] crypt = Spawn<Wight>(1, level: 5);
                    foreach (Wolf wolf in pack)
                    {
                        Console.WriteLine(wolf.Howl());
                    }

                    Console.WriteLine(crypt[0].Moan());

                    static T[] Spawn<T>(int count, int level) where T : ISpawnable<T>
                    {
                        var spawned = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            spawned[i] = T.Spawn(level);
                        }

                        return spawned;
                    }

                    interface ISpawnable<TSelf> where TSelf : ISpawnable<TSelf>
                    {
                    }

                    record Wolf(int Health) : ISpawnable<Wolf>
                    {
                        public static Wolf Spawn(int level) => new(20 + level * 10);

                        public string Howl() => $"A wolf with {Health} health howls.";
                    }

                    record Wight(int Health) : ISpawnable<Wight>
                    {
                        public static Wight Spawn(int level) => new(40 + level * 5);

                        public string Moan() => $"A wight with {Health} health moans.";
                    }
                    """,
                ExpectedOutput = "A wolf with 50 health howls.\nA wolf with 50 health howls.\nA wight with 65 health moans.",
                MustContain = ["static abstract TSelf Spawn(int level);"],
                Hint = "Inside the interface's braces, declare the member exactly as the prompt shows. Wolf and Wight already have public static Spawn methods that return their own type, so they keep the promise.",
                Solution = """
                    Wolf[] pack = Spawn<Wolf>(2, level: 3);
                    Wight[] crypt = Spawn<Wight>(1, level: 5);
                    foreach (Wolf wolf in pack)
                    {
                        Console.WriteLine(wolf.Howl());
                    }

                    Console.WriteLine(crypt[0].Moan());

                    static T[] Spawn<T>(int count, int level) where T : ISpawnable<T>
                    {
                        var spawned = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            spawned[i] = T.Spawn(level);
                        }

                        return spawned;
                    }

                    interface ISpawnable<TSelf> where TSelf : ISpawnable<TSelf>
                    {
                        static abstract TSelf Spawn(int level);
                    }

                    record Wolf(int Health) : ISpawnable<Wolf>
                    {
                        public static Wolf Spawn(int level) => new(20 + level * 10);

                        public string Howl() => $"A wolf with {Health} health howls.";
                    }

                    record Wight(int Health) : ISpawnable<Wight>
                    {
                        public static Wight Spawn(int level) => new(40 + level * 5);

                        public string Moan() => $"A wight with {Health} health moans.";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Upgrade to the limit",
                Prompt = """
                    `IUpgradable<TSelf>` has two members: `bool IsMaxed { get; }` and `TSelf Upgraded()`. Make both records implement it:

                    - `Sword` is maxed at 30 damage or more. `Upgraded()` adds 4 damage, but never goes past 30.
                    - `Satchel` is maxed at 15 slots or more. `Upgraded()` adds 3 slots, but never goes past 15.

                    Then write `static T MaxOut<T>(T item, out int steps) where T : IUpgradable<T>`, which upgrades the item until it's maxed and reports how many upgrades that took. It should print:

                    ```
                    Sword: 30 damage after 5 upgrades
                    Satchel: 15 slots after 3 upgrades
                    A finished sword takes 0 upgrades
                    ```
                    """,
                StarterCode = """
                    Sword best = MaxOut(new Sword(10), out int swordSteps);
                    Console.WriteLine($"Sword: {best.Damage} damage after {swordSteps} upgrades");

                    Satchel roomiest = MaxOut(new Satchel(6), out int satchelSteps);
                    Console.WriteLine($"Satchel: {roomiest.Slots} slots after {satchelSteps} upgrades");

                    MaxOut(new Sword(30), out int none);
                    Console.WriteLine($"A finished sword takes {none} upgrades");

                    interface IUpgradable<TSelf> where TSelf : IUpgradable<TSelf>
                    {
                        bool IsMaxed { get; }

                        TSelf Upgraded();
                    }

                    record Sword(int Damage);

                    record Satchel(int Slots);
                    """,
                ExpectedOutput = "Sword: 30 damage after 5 upgrades\nSatchel: 15 slots after 3 upgrades\nA finished sword takes 0 upgrades",
                MustContain = ["where T : IUpgradable<T>", ": IUpgradable<Sword>", ": IUpgradable<Satchel>"],
                Hint = "Sword : IUpgradable<Sword> needs public bool IsMaxed => Damage >= 30; and public Sword Upgraded() => this with { Damage = Math.Min(Damage + 4, 30) };. In MaxOut, start steps at 0 and loop while the item isn't maxed, upgrading and counting.",
                Solution = """
                    Sword best = MaxOut(new Sword(10), out int swordSteps);
                    Console.WriteLine($"Sword: {best.Damage} damage after {swordSteps} upgrades");

                    Satchel roomiest = MaxOut(new Satchel(6), out int satchelSteps);
                    Console.WriteLine($"Satchel: {roomiest.Slots} slots after {satchelSteps} upgrades");

                    MaxOut(new Sword(30), out int none);
                    Console.WriteLine($"A finished sword takes {none} upgrades");

                    static T MaxOut<T>(T item, out int steps) where T : IUpgradable<T>
                    {
                        steps = 0;
                        T current = item;
                        while (!current.IsMaxed)
                        {
                            current = current.Upgraded();
                            steps++;
                        }

                        return current;
                    }

                    interface IUpgradable<TSelf> where TSelf : IUpgradable<TSelf>
                    {
                        bool IsMaxed { get; }

                        TSelf Upgraded();
                    }

                    record Sword(int Damage) : IUpgradable<Sword>
                    {
                        public bool IsMaxed => Damage >= 30;

                        public Sword Upgraded() => this with { Damage = Math.Min(Damage + 4, 30) };
                    }

                    record Satchel(int Slots) : IUpgradable<Satchel>
                    {
                        public bool IsMaxed => Slots >= 15;

                        public Satchel Upgraded() => this with { Slots = Math.Min(Slots + 3, 15) };
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.6.d1",
                Prompt = "This should print `You nock a Barbed arrow.`. The compiler says **CS0738**: 'Quiver' does not implement interface member 'IStore<Arrow>.Take()'. 'Quiver.Take()' cannot implement 'IStore<Arrow>.Take()' because it does not have the matching return type of 'Arrow'.",
                BrokenCode = """
                    var quiver = new Quiver();
                    quiver.Put(new Arrow("Ember"));
                    quiver.Put(new Arrow("Barbed"));
                    Arrow next = quiver.Take();
                    Console.WriteLine($"You nock a {next.Kind} arrow.");

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }

                    class Quiver : IStore<Arrow>
                    {
                        private readonly Arrow[] _arrows = new Arrow[20];

                        public int Count { get; private set; }

                        public void Put(Arrow item) => _arrows[Count++] = item;

                        public object Take() => _arrows[--Count];
                    }

                    record Arrow(string Kind);
                    """,
                ExpectedOutput = "You nock a Barbed arrow.",
                Hint = "In IStore<Arrow>, every T is Arrow, including Take's return type. An object is too vague to keep the promise.",
                Solution = """
                    var quiver = new Quiver();
                    quiver.Put(new Arrow("Ember"));
                    quiver.Put(new Arrow("Barbed"));
                    Arrow next = quiver.Take();
                    Console.WriteLine($"You nock a {next.Kind} arrow.");

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }

                    class Quiver : IStore<Arrow>
                    {
                        private readonly Arrow[] _arrows = new Arrow[20];

                        public int Count { get; private set; }

                        public void Put(Arrow item) => _arrows[Count++] = item;

                        public Arrow Take() => _arrows[--Count];
                    }

                    record Arrow(string Kind);
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.6.d2",
                Prompt = "The cart should unload both wolves, so this should print `Unloaded: Ash wolf`, `Unloaded: Grey wolf` and `2 creatures delivered.`. The compiler says **CS1503**: Argument 1: cannot convert from 'Chest<Wolf>' to 'IStore<Creature>'.",
                BrokenCode = """
                    var cart = new Chest<Wolf>(4);
                    cart.Put(new Wolf("Grey wolf"));
                    cart.Put(new Wolf("Ash wolf"));
                    Console.WriteLine($"{Deliver(cart)} creatures delivered.");

                    static int Deliver(IStore<Creature> cart)
                    {
                        int delivered = 0;
                        while (cart.Count > 0)
                        {
                            Console.WriteLine($"Unloaded: {cart.Take().Name}");
                            delivered++;
                        }

                        return delivered;
                    }

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }

                    class Chest<T>(int size) : IStore<T>
                    {
                        private readonly T[] _items = new T[size];

                        public int Count { get; private set; }

                        public void Put(T item) => _items[Count++] = item;

                        public T Take() => _items[--Count];
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
                ExpectedOutput = "Unloaded: Ash wolf\nUnloaded: Grey wolf\n2 creatures delivered.",
                Hint = "An IStore<Wolf> isn't an IStore<Creature>. Make Deliver generic instead: Deliver<T>(IStore<T> cart) where T : Creature, so it can read Name from any kind of creature.",
                Solution = """
                    var cart = new Chest<Wolf>(4);
                    cart.Put(new Wolf("Grey wolf"));
                    cart.Put(new Wolf("Ash wolf"));
                    Console.WriteLine($"{Deliver(cart)} creatures delivered.");

                    static int Deliver<T>(IStore<T> cart) where T : Creature
                    {
                        int delivered = 0;
                        while (cart.Count > 0)
                        {
                            Console.WriteLine($"Unloaded: {cart.Take().Name}");
                            delivered++;
                        }

                        return delivered;
                    }

                    interface IStore<T>
                    {
                        int Count { get; }

                        void Put(T item);

                        T Take();
                    }

                    class Chest<T>(int size) : IStore<T>
                    {
                        private readonly T[] _items = new T[size];

                        public int Count { get; private set; }

                        public void Put(T item) => _items[Count++] = item;

                        public T Take() => _items[--Count];
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "`class Chest<T> : IStore<T>`. Which interface does a `Chest<Gem>` implement?",
                null,
                ["IStore<Gem>", "IStore<T>", "Every IStore", "IStore<object>"],
                0,
                "The class passes its own T on, so filling it with Gem fills the interface's T with Gem too."),
            new QuizQuestion(
                "A class implements `IAppraiser<Pelt>` and `IAppraiser<Gem>`. How many `Appraise` methods does it need?",
                null,
                ["Two: one taking a Pelt and one taking a Gem", "One, taking an object", "One generic Appraise<T>", "None: the interface provides them"],
                0,
                "They're two separate interfaces, and each one's member takes its own type. Two overloads cover both."),
            new QuizQuestion(
                "Why does `IUpgradable<TSelf>` take the implementing type as its type parameter?",
                null,
                ["So members such as Upgraded() can return the exact type, such as a Sword", "Because every interface needs a type parameter", "So upgrades run faster", "So a sword can be upgraded into an axe"],
                0,
                "Sword : IUpgradable<Sword> makes Upgraded() return a Sword, so callers keep the exact type without a cast."),
            new QuizQuestion(
                "A method takes an `IStore<Creature>`. Can you pass it an `IStore<Wolf>`?",
                null,
                ["No: they're different interfaces, so it's CS1503", "Yes: every wolf is a creature", "Yes, with a cast that always succeeds", "Only if Wolf is a record"],
                0,
                "The type argument is part of the interface. Lesson 2.14.7 shows why a store you can put things into can't be treated that way."),
            new QuizQuestion(
                "Two interfaces in a class's list both declare `int Count { get; }`. How can each get its own answer?",
                null,
                ["Implement one or both explicitly, such as int ICounter<Pelt>.Count => _pelts;", "Write two public Count properties", "You can't: a class can only implement one of them", "Make Count generic"],
                0,
                "One public Count would answer for both. An explicit member belongs to one interface only."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.6.c1", "How do you declare a generic interface?", "With a type parameter after its name, such as interface IStore<T>, and T in its members."),
            new RecapCard("2.14.6.c2", "What are the three ways to implement a generic interface?", "Fill in the type (Quiver : IStore<Arrow>), pass a type parameter on (Chest<T> : IStore<T>), or implement it for several types (IAppraiser<Pelt>, IAppraiser<Gem>)."),
            new RecapCard("2.14.6.c3", "What is the self type pattern?", "An interface whose type parameter is the type implementing it, such as Sword : IUpgradable<Sword>, so its members can return that exact type."),
        ],
    };

    private static LessonContent CovarianceAndContravariance() => new()
    {
        LessonId = "2.14.7",
        Concept = """
            A `Wolf` is a `Creature`, so a wolf can go wherever a creature is wanted. But lesson 2.14.6 ended with a surprise: an `IStore<Wolf>` can't go where an `IStore<Creature>` is wanted. Here's why, and when it can.

            Picture the store as a cage. Someone asks for "a cage of creatures". If you hand over your cage of wolves, they might put a wight in it, and now your wolf cage holds a wight. So the compiler says no. Generic types are **invariant** by default: as far as the compiler is concerned, `IStore<Wolf>` and `IStore<Creature>` aren't related at all.

            But what if the cage only lets creatures *out*? Then nothing can be put in, and everything that comes out of a wolf cage is a wolf, which is a creature. That's safe, and C# allows it when the interface says so.

            **Covariance: `out T`.** Mark a type parameter `out`, and the interface promises that `T` only ever comes out of it, as a return type or a property with only a getter:

            ```
            interface ISpawner<out T>
            {
                T Spawn();
            }
            ```

            Now an `ISpawner<Wolf>` can be used as an `ISpawner<Creature>`. The conversion goes the same way as `Wolf` to `Creature`, which is why it's called **covariance**: the types vary together. You've used one already: `IEnumerable<T>` (lesson 2.8.8) is declared `IEnumerable<out T>`, because a sequence only hands items out. So a method that takes an `IEnumerable<Creature>` will take a `Wolf[]`.

            **Contravariance: `in T`.** Mark a type parameter `in`, and the interface promises that `T` only ever goes in, as a parameter type:

            ```
            interface ITrap<in T>
            {
                string Catch(T prey);
            }
            ```

            A trap that can catch any creature can certainly catch a wolf, so an `ITrap<Creature>` can be used as an `ITrap<Wolf>`. This conversion goes the *opposite* way to `Wolf` to `Creature`, which is why it's called **contravariance**. .NET's `IComparer<T>` (lesson 2.10.5) is `IComparer<in T>`, so a comparer that orders any creatures by health can sort an array of wolves.

            An everyday way to remember it: a basket you take apples out of is a basket you can take fruit out of. A judge who can judge any fruit can judge apples. Things that come out follow the arrow from apple to fruit; things that go in run against it.

            **The rules.**

            - Only interfaces and delegates (unit 3.5) can mark type parameters `in` or `out`. On a class or struct it's **CS1960**. A class can still *implement* a variant interface: a `Chest<Wolf>` is never a `Chest<Creature>`, but if `Chest<T>` implements `ISource<T>`, a `Chest<Wolf>` can be used as an `ISource<Creature>`.
            - The compiler checks every member. An `out T` used as a parameter type, or an `in T` used as a return type, is **CS1961**. A type parameter used both ways can't be variant, which is why `IStore<T>`, with both `Put` and `Take`, stays invariant.
            - Variance only works for reference types. An `IEnumerable<int>` isn't an `IEnumerable<object>`, because turning an `int` into an `object` means boxing it (lesson 2.9.10), and a variant conversion never changes the object.

            **The old exception: arrays.** Arrays have been covariant since .NET 1.0: `Creature[] den = pack;` compiles when `pack` is a `Wolf[]`, even though you can write into an array. So the runtime checks every write into an array of a reference type, and putting a wight into what is really a `Wolf[]` throws an **ArrayTypeMismatchException** while the game runs. Generic interfaces were designed so that mistake is caught while compiling instead.

            **Errors to know:**

            - **CS1503** (or **CS0266** in an assignment): an `IStore<Wolf>` given where an `IStore<Creature>` is wanted, when the interface isn't variant.
            - **CS1961**: Invalid variance: The type parameter 'T' must be contravariantly valid on 'ITrap<T>.Catch(T)'. 'T' is covariant.
            - **CS1960**: Invalid variance modifier. Only interface and delegate type parameters can be specified as variant.
            - **ArrayTypeMismatchException**: something was written into an array whose real element type is narrower.
            """,
        UnderTheHood = """
            **No conversion happens.** Using an `ISpawner<Wolf>` as an `ISpawner<Creature>` doesn't copy or wrap anything: it's the same object and the same reference. That only works because a reference to a wolf is already a perfectly good reference to a creature. An `int` isn't a reference at all, so `IEnumerable<int>` to `IEnumerable<object>` would need every item boxed on the way out, and variance refuses.

            **Where it's recorded.** `out` and `in` are stored with the type parameter in the compiled program's metadata, and the runtime uses them for type checks too. `pack is IEnumerable<Creature>` is `true` for a `Wolf[]`, and `net is ITrap<Wolf>` is `true` for a trap of creatures.

            **Why the compiler checks every member.** Imagine `ISpawner<out T>` also had `void Release(T creature)`. Use an `ISpawner<Wolf>` as an `ISpawner<Creature>`, call `Release` with a wight, and the wolf spawner is handed a wight. The check behind CS1961 is what stops that: with `out`, `T` may only appear where values come out.

            **The cost of array covariance.** Because a `Creature[]` might really be a `Wolf[]`, every write into an array of a reference type needs a type check while the program runs. The JIT skips it when it can prove a write is safe, but often it can't. Generic classes such as `List<T>` (unit 3.1) are invariant, so they never need it.

            **History.** Variance on generic interfaces and delegates arrived in C# 4 and .NET 4.0, in 2010, which is when `IEnumerable<T>` gained its `out` and `IComparer<T>` its `in`. The runtime had understood variance since .NET 2.0, but C# had no way to say it.
            """,
        Examples =
        [
            new WorkedExample(
                "Out only: covariance",
                """
                Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 42)];
                Console.WriteLine($"Health in the pack: {TotalHealth(pack)}");

                var den = new Den();
                Console.WriteLine(Ambush(den, 2));

                static int TotalHealth(IEnumerable<Creature> creatures)
                {
                    int total = 0;
                    foreach (Creature creature in creatures)
                    {
                        total += creature.Health;
                    }

                    return total;
                }

                static string Ambush(ISpawner<Creature> spawner, int count)
                {
                    string names = spawner.Spawn().Name;
                    for (int i = 1; i < count; i++)
                    {
                        names += $" and {spawner.Spawn().Name}";
                    }

                    return $"Out of the dark: {names}!";
                }

                interface ISpawner<out T>
                {
                    T Spawn();
                }

                class Den : ISpawner<Wolf>
                {
                    private int _born;

                    public Wolf Spawn()
                    {
                        _born++;
                        return new Wolf($"Wolf cub {_born}", 12);
                    }
                }

                class Creature(string name, int health)
                {
                    public string Name { get; } = name;

                    public int Health { get; } = health;
                }

                class Wolf(string name, int health) : Creature(name, health);
                """,
                """
                It prints:

                ```
                Health in the pack: 72
                Out of the dark: Wolf cub 1 and Wolf cub 2!
                ```

                - `TotalHealth` asks for an `IEnumerable<Creature>`. A `Wolf[]` is an `IEnumerable<Wolf>`, and because `IEnumerable<out T>` is covariant, that's an `IEnumerable<Creature>` too.
                - `ISpawner<out T>` only ever gives a `T` back, so `out` is allowed.
                - `Den` is an `ISpawner<Wolf>`, and `Ambush` wants an `ISpawner<Creature>`. Covariance lets the den in: every wolf it spawns is a creature.

                Remove `out` from `ISpawner`. Now `Ambush(den, 2)` is CS1503: Argument 1: cannot convert from 'Den' to 'ISpawner<Creature>'.
                """),
            new WorkedExample(
                "In only: contravariance",
                """
                Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Old Tusk", 55), new Wolf("Cub", 12)];
                IComparer<Wolf> weakestFirst = new ByHealth();
                Array.Sort(pack, weakestFirst);
                foreach (Wolf wolf in pack)
                {
                    Console.WriteLine($"{wolf.Name}: {wolf.Health}");
                }

                ITrap<Wolf> pit = new Net();
                Console.WriteLine(pit.Catch(pack[0]));

                interface ITrap<in T>
                {
                    string Catch(T prey);
                }

                class Net : ITrap<Creature>
                {
                    public string Catch(Creature prey) => $"The net drops over the {prey.Name}.";
                }

                class ByHealth : IComparer<Creature>
                {
                    public int Compare(Creature? x, Creature? y)
                    {
                        if (x is null || y is null)
                        {
                            return x is null ? (y is null ? 0 : -1) : 1;
                        }

                        return x.Health.CompareTo(y.Health);
                    }
                }

                class Creature(string name, int health)
                {
                    public string Name { get; } = name;

                    public int Health { get; } = health;
                }

                class Wolf(string name, int health) : Creature(name, health);
                """,
                """
                It prints:

                ```
                Cub: 12
                Grey wolf: 30
                Old Tusk: 55
                The net drops over the Cub.
                ```

                - `ByHealth` compares any two creatures. `IComparer<in T>` is contravariant, so it can be stored in an `IComparer<Wolf>` variable and handed to `Array.Sort` for a `Wolf[]`.
                - `Net` catches any creature. `ITrap<in T>` only takes `T` in, so an `ITrap<Creature>` works as an `ITrap<Wolf>`.
                - The arrows point the other way from covariance: something that *accepts* creatures can be used where something that accepts wolves is wanted.

                Try the reverse: a class `WolfTrap : ITrap<Wolf>`, stored in an `ITrap<Creature>` variable. It's CS0266: a wolf trap can't promise to catch a wight.
                """),
            new WorkedExample(
                "Classes stay invariant, interfaces carry the variance",
                """
                var wolves = new Crate<Wolf>([new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 42)]);
                ISource<Creature> cart = wolves;
                Console.WriteLine($"Out comes the {cart.Take().Name}.");

                object rolls = new int[] { 4, 17 };
                object names = new string[] { "Ayla", "Bram" };
                Console.WriteLine($"int[] is an IEnumerable<object>: {rolls is IEnumerable<object>}");
                Console.WriteLine($"string[] is an IEnumerable<object>: {names is IEnumerable<object>}");

                interface ISource<out T>
                {
                    T Take();
                }

                class Crate<T>(T[] items) : ISource<T>
                {
                    private int _taken;

                    public T Take()
                    {
                        T item = items[_taken];
                        _taken++;
                        return item;
                    }
                }

                class Creature(string name, int health)
                {
                    public string Name { get; } = name;

                    public int Health { get; } = health;
                }

                class Wolf(string name, int health) : Creature(name, health);
                """,
                """
                It prints:

                ```
                Out comes the Grey wolf.
                int[] is an IEnumerable<object>: False
                string[] is an IEnumerable<object>: True
                ```

                - `Crate<T>` is a class, so it can't be variant itself. But it implements `ISource<T>`, which is, so a `Crate<Wolf>` can be used as an `ISource<Creature>`.
                - The `is` tests run while the program runs, and use the same variance rules. A `string[]` is an `IEnumerable<string>`, and strings are references, so it's an `IEnumerable<object>` as well.
                - An `int[]` is an `IEnumerable<int>`, but `int` is a value type, so variance doesn't apply and the answer is `False`.

                Change `ISource<Creature> cart = wolves;` to `Crate<Creature> cart = wolves;`. It's CS0029: a crate of wolves is never a crate of creatures.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Wolf[] pack = [new Wolf("Grey wolf"), new Wolf("Ash wolf")];
                Creature[] den = pack;
                den[1] = new Wight("Barrow wight");
                Console.WriteLine(den[1].Name);

                class Creature(string name)
                {
                    public string Name { get; } = name;
                }

                class Wolf(string name) : Creature(name);

                class Wight(string name) : Creature(name);
                """,
                "What happens?",
                ["It compiles, then crashes with an ArrayTypeMismatchException", "It prints Barrow wight", "Error CS0029: a Wolf[] isn't a Creature[]", "It prints Ash wolf"],
                0,
                "Arrays are covariant, so den = pack compiles. But den is still the wolves' own array, and the runtime refuses to put a wight in it."),
            new PredictQuestion(
                """
                IEnumerable<object> things = new int[] { 1, 2, 3 };
                """,
                "Does this compile?",
                ["No: variance only works for reference types, and int is a value type", "Yes: every int is an object", "Yes, but it crashes when you loop over it", "Yes, with warning CS0184"],
                0,
                "int[] is an IEnumerable<int>. Making it an IEnumerable<object> would need every int boxed, and variance never changes the objects."),
            new PredictQuestion(
                """
                IComparer<Wolf> order = new ByHealth();

                class ByHealth : IComparer<Creature>
                {
                    public int Compare(Creature? x, Creature? y) => 0;
                }
                """,
                "Does the first line compile?",
                ["Yes: IComparer<in T> lets a comparer of creatures compare wolves", "No: ByHealth compares creatures, not wolves", "Only with a cast", "Only if Wolf is sealed"],
                0,
                "IComparer<T> is contravariant. Something that can compare any two creatures can compare any two wolves."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Let wolves out as creatures",
                Prompt = "`Ambush(den, 2)` is error **CS1503**: Argument 1: cannot convert from 'Den' to 'ISpawner<Creature>'. `ISpawner` only ever hands a `T` out, so make it covariant. It should print `Out of the dark: Wolf cub 1 and Wolf cub 2!`.",
                StarterCode = """
                    var den = new Den();
                    Console.WriteLine(Ambush(den, 2));

                    static string Ambush(ISpawner<Creature> spawner, int count)
                    {
                        string names = spawner.Spawn().Name;
                        for (int i = 1; i < count; i++)
                        {
                            names += $" and {spawner.Spawn().Name}";
                        }

                        return $"Out of the dark: {names}!";
                    }

                    interface ISpawner<T>
                    {
                        T Spawn();
                    }

                    class Den : ISpawner<Wolf>
                    {
                        private int _born;

                        public Wolf Spawn()
                        {
                            _born++;
                            return new Wolf($"Wolf cub {_born}");
                        }
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
                ExpectedOutput = "Out of the dark: Wolf cub 1 and Wolf cub 2!",
                MustContain = ["interface ISpawner<out T>"],
                Hint = "One word, in front of the type parameter in the interface's declaration.",
                Solution = """
                    var den = new Den();
                    Console.WriteLine(Ambush(den, 2));

                    static string Ambush(ISpawner<Creature> spawner, int count)
                    {
                        string names = spawner.Spawn().Name;
                        for (int i = 1; i < count; i++)
                        {
                            names += $" and {spawner.Spawn().Name}";
                        }

                        return $"Out of the dark: {names}!";
                    }

                    interface ISpawner<out T>
                    {
                        T Spawn();
                    }

                    class Den : ISpawner<Wolf>
                    {
                        private int _born;

                        public Wolf Spawn()
                        {
                            _born++;
                            return new Wolf($"Wolf cub {_born}");
                        }
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.7.e2",
                Tier = ExerciseTier.Core,
                Title = "A trap for anything",
                Prompt = """
                    `ITrap<Wolf> pit = new Net();` is error **CS0266**: Cannot implicitly convert type 'Net' to 'ITrap<Wolf>'. A net catches any creature, and `ITrap` only ever takes a `T` in, so make it contravariant. It should print:

                    ```
                    The net drops over the Grey wolf.
                    The net drops over the Barrow wight.
                    ```
                    """,
                StarterCode = """
                    ITrap<Wolf> pit = new Net();
                    ITrap<Wight> grave = new Net();
                    Console.WriteLine(pit.Catch(new Wolf("Grey wolf")));
                    Console.WriteLine(grave.Catch(new Wight("Barrow wight")));

                    interface ITrap<T>
                    {
                        string Catch(T prey);
                    }

                    class Net : ITrap<Creature>
                    {
                        public string Catch(Creature prey) => $"The net drops over the {prey.Name}.";
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);

                    class Wight(string name) : Creature(name);
                    """,
                ExpectedOutput = "The net drops over the Grey wolf.\nThe net drops over the Barrow wight.",
                MustContain = ["interface ITrap<in T>"],
                Hint = "T only appears as a parameter type, so it only goes in.",
                Solution = """
                    ITrap<Wolf> pit = new Net();
                    ITrap<Wight> grave = new Net();
                    Console.WriteLine(pit.Catch(new Wolf("Grey wolf")));
                    Console.WriteLine(grave.Catch(new Wight("Barrow wight")));

                    interface ITrap<in T>
                    {
                        string Catch(T prey);
                    }

                    class Net : ITrap<Creature>
                    {
                        public string Catch(Creature prey) => $"The net drops over the {prey.Name}.";
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);

                    class Wight(string name) : Creature(name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Any sequence of creatures",
                Prompt = """
                    `PackHealth` and `BarrowHealth` are the same method for two kinds of creature. Replace them with one method, `static int TotalHealth(IEnumerable<Creature> creatures)`. Covariance lets it take the `Wolf[]` and the `Wight[]` as they are. It should print:

                    ```
                    Pack: 72
                    Barrow: 205
                    ```
                    """,
                StarterCode = """
                    Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 42)];
                    Wight[] barrow = [new Wight("Barrow wight", 65), new Wight("Wight lord", 140)];
                    Console.WriteLine($"Pack: {PackHealth(pack)}");
                    Console.WriteLine($"Barrow: {BarrowHealth(barrow)}");

                    static int PackHealth(Wolf[] wolves)
                    {
                        int total = 0;
                        foreach (Wolf wolf in wolves)
                        {
                            total += wolf.Health;
                        }

                        return total;
                    }

                    static int BarrowHealth(Wight[] wights)
                    {
                        int total = 0;
                        foreach (Wight wight in wights)
                        {
                            total += wight.Health;
                        }

                        return total;
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Creature(name, health);

                    class Wight(string name, int health) : Creature(name, health);
                    """,
                ExpectedOutput = "Pack: 72\nBarrow: 205",
                MustContain = ["static int TotalHealth(IEnumerable<Creature> creatures)"],
                MustNotContain = ["PackHealth", "BarrowHealth"],
                Hint = "Keep one loop, over Creature creature in creatures. foreach works on any IEnumerable<T>.",
                Solution = """
                    Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 42)];
                    Wight[] barrow = [new Wight("Barrow wight", 65), new Wight("Wight lord", 140)];
                    Console.WriteLine($"Pack: {TotalHealth(pack)}");
                    Console.WriteLine($"Barrow: {TotalHealth(barrow)}");

                    static int TotalHealth(IEnumerable<Creature> creatures)
                    {
                        int total = 0;
                        foreach (Creature creature in creatures)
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

                    class Wolf(string name, int health) : Creature(name, health);

                    class Wight(string name, int health) : Creature(name, health);
                    """,
            },
            new Exercise
            {
                Id = "2.14.7.e4",
                Tier = ExerciseTier.Core,
                Title = "One comparer for every creature",
                Prompt = """
                    `WolfByHealth` and `WightByHealth` are the same comparer twice. Replace them with one class, `ByHealth : IComparer<Creature>`, and use it to sort both arrays. `IComparer<in T>` is contravariant, so a comparer of creatures can sort wolves and wights. It should print:

                    ```
                    Cub, Grey wolf, Old Tusk
                    Barrow wight, Wight lord
                    ```
                    """,
                StarterCode = """
                    Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Old Tusk", 55), new Wolf("Cub", 12)];
                    Wight[] barrow = [new Wight("Wight lord", 140), new Wight("Barrow wight", 65)];
                    Array.Sort(pack, new WolfByHealth());
                    Array.Sort(barrow, new WightByHealth());
                    Console.WriteLine(string.Join(", ", Names(pack)));
                    Console.WriteLine(string.Join(", ", Names(barrow)));

                    static string[] Names(Creature[] creatures)
                    {
                        var names = new string[creatures.Length];
                        for (int i = 0; i < creatures.Length; i++)
                        {
                            names[i] = creatures[i].Name;
                        }

                        return names;
                    }

                    class WolfByHealth : IComparer<Wolf>
                    {
                        public int Compare(Wolf? x, Wolf? y)
                        {
                            if (x is null || y is null)
                            {
                                return x is null ? (y is null ? 0 : -1) : 1;
                            }

                            return x.Health.CompareTo(y.Health);
                        }
                    }

                    class WightByHealth : IComparer<Wight>
                    {
                        public int Compare(Wight? x, Wight? y)
                        {
                            if (x is null || y is null)
                            {
                                return x is null ? (y is null ? 0 : -1) : 1;
                            }

                            return x.Health.CompareTo(y.Health);
                        }
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Creature(name, health);

                    class Wight(string name, int health) : Creature(name, health);
                    """,
                ExpectedOutput = "Cub, Grey wolf, Old Tusk\nBarrow wight, Wight lord",
                MustContain = ["class ByHealth : IComparer<Creature>"],
                MustNotContain = ["WolfByHealth", "WightByHealth"],
                Hint = "Keep one copy of the class, with Creature? in place of Wolf? or Wight?. Then Array.Sort(pack, new ByHealth()) and the same for the barrow.",
                Solution = """
                    Wolf[] pack = [new Wolf("Grey wolf", 30), new Wolf("Old Tusk", 55), new Wolf("Cub", 12)];
                    Wight[] barrow = [new Wight("Wight lord", 140), new Wight("Barrow wight", 65)];
                    Array.Sort(pack, new ByHealth());
                    Array.Sort(barrow, new ByHealth());
                    Console.WriteLine(string.Join(", ", Names(pack)));
                    Console.WriteLine(string.Join(", ", Names(barrow)));

                    static string[] Names(Creature[] creatures)
                    {
                        var names = new string[creatures.Length];
                        for (int i = 0; i < creatures.Length; i++)
                        {
                            names[i] = creatures[i].Name;
                        }

                        return names;
                    }

                    class ByHealth : IComparer<Creature>
                    {
                        public int Compare(Creature? x, Creature? y)
                        {
                            if (x is null || y is null)
                            {
                                return x is null ? (y is null ? 0 : -1) : 1;
                            }

                            return x.Health.CompareTo(y.Health);
                        }
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Creature(name, health);

                    class Wight(string name, int health) : Creature(name, health);
                    """,
            },
            new Exercise
            {
                Id = "2.14.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Split the cage",
                Prompt = """
                    `ICage<T>` has `Put` and `Take`, so `T` goes in and comes out, and it can't be variant. That's why `Parade(wolves)` and `Catch(menagerie)` are both **CS1503**. Split it in two:

                    - `interface ISource<out T>` with `T Take();`
                    - `interface ISink<in T>` with `void Put(T item);`

                    Make `Cage<T>` implement both, `Parade` take an `ISource<Creature>`, and `Catch` take an `ISink<Wolf>`. It should print:

                    ```
                    Out walks the Grey wolf.
                    A wolf goes in.
                    Out walks the Ash wolf.
                    ```
                    """,
                StarterCode = """
                    var wolves = new Cage<Wolf>(3);
                    wolves.Put(new Wolf("Grey wolf"));
                    Parade(wolves);

                    var menagerie = new Cage<Creature>(3);
                    Catch(menagerie);
                    Parade(menagerie);

                    static void Parade(ICage<Creature> cage) => Console.WriteLine($"Out walks the {cage.Take().Name}.");

                    static void Catch(ICage<Wolf> cage)
                    {
                        cage.Put(new Wolf("Ash wolf"));
                        Console.WriteLine("A wolf goes in.");
                    }

                    interface ICage<T>
                    {
                        void Put(T item);

                        T Take();
                    }

                    class Cage<T>(int size) : ICage<T>
                    {
                        private readonly T[] _inside = new T[size];
                        private int _count;

                        public void Put(T item) => _inside[_count++] = item;

                        public T Take() => _inside[--_count];
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
                ExpectedOutput = "Out walks the Grey wolf.\nA wolf goes in.\nOut walks the Ash wolf.",
                MustContain = ["interface ISource<out T>", "interface ISink<in T>", "ISource<Creature> cage", "ISink<Wolf> cage"],
                MustNotContain = ["ICage"],
                Hint = "A class can implement both: class Cage<T>(int size) : ISource<T>, ISink<T>. Its members don't change at all. A cage of creatures can take a wolf in, and a cage of wolves can let a creature out.",
                Solution = """
                    var wolves = new Cage<Wolf>(3);
                    wolves.Put(new Wolf("Grey wolf"));
                    Parade(wolves);

                    var menagerie = new Cage<Creature>(3);
                    Catch(menagerie);
                    Parade(menagerie);

                    static void Parade(ISource<Creature> cage) => Console.WriteLine($"Out walks the {cage.Take().Name}.");

                    static void Catch(ISink<Wolf> cage)
                    {
                        cage.Put(new Wolf("Ash wolf"));
                        Console.WriteLine("A wolf goes in.");
                    }

                    interface ISource<out T>
                    {
                        T Take();
                    }

                    interface ISink<in T>
                    {
                        void Put(T item);
                    }

                    class Cage<T>(int size) : ISource<T>, ISink<T>
                    {
                        private readonly T[] _inside = new T[size];
                        private int _count;

                        public void Put(T item) => _inside[_count++] = item;

                        public T Take() => _inside[--_count];
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A covariant getter",
                Prompt = """
                    `Describe(new Slot<Weapon>(...))` is error **CS1503**: a `Slot<Weapon>` isn't a `Slot<Item>`, and a class can't be variant. Add `interface IHolder<out T>` with one member, `T Item { get; }`, make `Slot<T>` implement it, and change `Describe` to take an `IHolder<Item>`. A property with only a getter hands `T` out, so `out` is allowed. It should print:

                    ```
                    Ember blade: 120 gold
                    Healing potion: 15 gold
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Describe(new Slot<Weapon>(new Weapon("Ember blade", 120, 14))));
                    Console.WriteLine(Describe(new Slot<Potion>(new Potion("Healing potion", 15, 30))));

                    static string Describe(Slot<Item> slot) => $"{slot.Item.Name}: {slot.Item.Price} gold";

                    class Slot<T>(T item)
                    {
                        public T Item { get; } = item;
                    }

                    record Item(string Name, int Price);

                    record Weapon(string Name, int Price, int Damage) : Item(Name, Price);

                    record Potion(string Name, int Price, int Heal) : Item(Name, Price);
                    """,
                ExpectedOutput = "Ember blade: 120 gold\nHealing potion: 15 gold",
                MustContain = ["interface IHolder<out T>", "IHolder<Item> slot"],
                Hint = "class Slot<T>(T item) : IHolder<T>. Its Item property already matches the interface's, so the class's body doesn't change.",
                Solution = """
                    Console.WriteLine(Describe(new Slot<Weapon>(new Weapon("Ember blade", 120, 14))));
                    Console.WriteLine(Describe(new Slot<Potion>(new Potion("Healing potion", 15, 30))));

                    static string Describe(IHolder<Item> slot) => $"{slot.Item.Name}: {slot.Item.Price} gold";

                    interface IHolder<out T>
                    {
                        T Item { get; }
                    }

                    class Slot<T>(T item) : IHolder<T>
                    {
                        public T Item { get; } = item;
                    }

                    record Item(string Name, int Price);

                    record Weapon(string Name, int Price, int Damage) : Item(Name, Price);

                    record Potion(string Name, int Price, int Heal) : Item(Name, Price);
                    """,
            },
            new Exercise
            {
                Id = "2.14.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A den of its own",
                Prompt = """
                    The den should hold the Grey wolf and the Barrow wight, but the program crashes with an **ArrayTypeMismatchException**. `den` isn't a new array: it's the wolves' own `Wolf[]`, seen as a `Creature[]`, and a wight can't go in it. Make `den` a real `Creature[]` of its own, holding the pack's first wolf and then the wight. It should print:

                    ```
                    Grey wolf
                    Barrow wight
                    ```
                    """,
                StarterCode = """
                    Wolf[] pack = [new Wolf("Grey wolf"), new Wolf("Ash wolf")];
                    Creature[] den = pack;
                    den[1] = new Wight("Barrow wight");

                    foreach (Creature creature in den)
                    {
                        Console.WriteLine(creature.Name);
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);

                    class Wight(string name) : Creature(name);
                    """,
                ExpectedOutput = "Grey wolf\nBarrow wight",
                MustNotContain = ["Creature[] den = pack"],
                Hint = "A collection expression with a Creature[] target makes a brand new Creature[]: Creature[] den = [pack[0], new Wight(\"Barrow wight\")];",
                Solution = """
                    Wolf[] pack = [new Wolf("Grey wolf"), new Wolf("Ash wolf")];
                    Creature[] den = [pack[0], new Wight("Barrow wight")];

                    foreach (Creature creature in den)
                    {
                        Console.WriteLine(creature.Name);
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);

                    class Wight(string name) : Creature(name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The menagerie",
                Prompt = """
                    Write the pieces the program needs:

                    - `interface ISource<out T>` with `bool IsEmpty { get; }` and `T Take();`
                    - `interface ISink<in T>` with `void Put(T item);`
                    - `class Cage<T>(int size)`, implementing both, with an `int Count`, and `string Roster()` returning the names of what's inside, in the order they were put in, joined with `, `. Taking removes the last one put in.
                    - `static int Transfer<T>(ISource<T> source, ISink<T> sink)`, which moves everything from one to the other and returns how many it moved.

                    Look at the two calls. `Transfer<Creature>` is given a cage of wolves as its source: that needs covariance. `Transfer<Wight>` is given a cage of creatures as its sink: that needs contravariance. It should print:

                    ```
                    Moved 2 wolves.
                    Moved 1 wight.
                    The menagerie holds 3: Ash wolf, Grey wolf, Barrow wight
                    ```
                    """,
                StarterCode = """
                    var wolves = new Cage<Wolf>(4);
                    wolves.Put(new Wolf("Grey wolf"));
                    wolves.Put(new Wolf("Ash wolf"));

                    var wights = new Cage<Wight>(4);
                    wights.Put(new Wight("Barrow wight"));

                    var menagerie = new Cage<Creature>(8);
                    Console.WriteLine($"Moved {Transfer<Creature>(wolves, menagerie)} wolves.");
                    Console.WriteLine($"Moved {Transfer<Wight>(wights, menagerie)} wight.");
                    Console.WriteLine($"The menagerie holds {menagerie.Count}: {menagerie.Roster()}");

                    class Creature(string name)
                    {
                        public string Name { get; } = name;

                        public override string ToString() => Name;
                    }

                    class Wolf(string name) : Creature(name);

                    class Wight(string name) : Creature(name);
                    """,
                ExpectedOutput = "Moved 2 wolves.\nMoved 1 wight.\nThe menagerie holds 3: Ash wolf, Grey wolf, Barrow wight",
                MustContain = ["interface ISource<out T>", "interface ISink<in T>", "static int Transfer<T>(ISource<T> source, ISink<T> sink)"],
                Hint = "Cage<T> keeps a T[] and a Count. IsEmpty is Count == 0. Roster can join the filled part, _inside[..Count], because Creature's ToString returns its name. Transfer loops while the source isn't empty: sink.Put(source.Take()), counting as it goes.",
                Solution = """
                    var wolves = new Cage<Wolf>(4);
                    wolves.Put(new Wolf("Grey wolf"));
                    wolves.Put(new Wolf("Ash wolf"));

                    var wights = new Cage<Wight>(4);
                    wights.Put(new Wight("Barrow wight"));

                    var menagerie = new Cage<Creature>(8);
                    Console.WriteLine($"Moved {Transfer<Creature>(wolves, menagerie)} wolves.");
                    Console.WriteLine($"Moved {Transfer<Wight>(wights, menagerie)} wight.");
                    Console.WriteLine($"The menagerie holds {menagerie.Count}: {menagerie.Roster()}");

                    static int Transfer<T>(ISource<T> source, ISink<T> sink)
                    {
                        int moved = 0;
                        while (!source.IsEmpty)
                        {
                            sink.Put(source.Take());
                            moved++;
                        }

                        return moved;
                    }

                    interface ISource<out T>
                    {
                        bool IsEmpty { get; }

                        T Take();
                    }

                    interface ISink<in T>
                    {
                        void Put(T item);
                    }

                    class Cage<T>(int size) : ISource<T>, ISink<T>
                    {
                        private readonly T[] _inside = new T[size];

                        public int Count { get; private set; }

                        public bool IsEmpty => Count == 0;

                        public void Put(T item)
                        {
                            _inside[Count] = item;
                            Count++;
                        }

                        public T Take()
                        {
                            Count--;
                            return _inside[Count];
                        }

                        public string Roster() => string.Join(", ", _inside[..Count]);
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;

                        public override string ToString() => Name;
                    }

                    class Wolf(string name) : Creature(name);

                    class Wight(string name) : Creature(name);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.7.d1",
                Prompt = "This should print `The net drops over the Grey wolf.`. The compiler says **CS1961**: Invalid variance: The type parameter 'T' must be contravariantly valid on 'ITrap<T>.Catch(T)'. 'T' is covariant.",
                BrokenCode = """
                    ITrap<Wolf> pit = new Net();
                    Console.WriteLine(pit.Catch(new Wolf("Grey wolf")));

                    interface ITrap<out T>
                    {
                        string Catch(T prey);
                    }

                    class Net : ITrap<Creature>
                    {
                        public string Catch(Creature prey) => $"The net drops over the {prey.Name}.";
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
                ExpectedOutput = "The net drops over the Grey wolf.",
                Hint = "Does T come out of a trap, or go into it? out is for things that come out; the other keyword is for things that go in.",
                Solution = """
                    ITrap<Wolf> pit = new Net();
                    Console.WriteLine(pit.Catch(new Wolf("Grey wolf")));

                    interface ITrap<in T>
                    {
                        string Catch(T prey);
                    }

                    class Net : ITrap<Creature>
                    {
                        public string Catch(Creature prey) => $"The net drops over the {prey.Name}.";
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.7.d2",
                Prompt = "This should print `Something stirs: the Grey wolf.`. The compiler says **CS1960**: Invalid variance modifier. Only interface and delegate type parameters can be specified as variant, and then CS0029 on the first line.",
                BrokenCode = """
                    Den<Creature> den = new Den<Wolf>(new Wolf("Grey wolf"));
                    Console.WriteLine($"Something stirs: the {den.Take().Name}.");

                    class Den<out T>(T beast)
                    {
                        public T Take() => beast;
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
                ExpectedOutput = "Something stirs: the Grey wolf.",
                Hint = "A class can't be variant, but it can implement a variant interface. Add interface ISource<out T> with T Take();, make Den<T> (with no out) implement it, and declare den as an ISource<Creature>.",
                Solution = """
                    ISource<Creature> den = new Den<Wolf>(new Wolf("Grey wolf"));
                    Console.WriteLine($"Something stirs: the {den.Take().Name}.");

                    interface ISource<out T>
                    {
                        T Take();
                    }

                    class Den<T>(T beast) : ISource<T>
                    {
                        public T Take() => beast;
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Wolf(string name) : Creature(name);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `out` mean in `interface ISource<out T>`?",
                null,
                ["T only comes out of the interface, so an ISource<Wolf> can be used as an ISource<Creature>", "T is passed as an out parameter", "T can't be used at all", "Only value types can fill T"],
                0,
                "out makes the type parameter covariant. The compiler checks that T is only used where values come out."),
            new QuizQuestion(
                "`IComparer<T>` is declared `IComparer<in T>`. Which line compiles?",
                null,
                ["IComparer<Wolf> c = new ByHealth(); where ByHealth : IComparer<Creature>", "IComparer<Creature> c = new WolfOrder(); where WolfOrder : IComparer<Wolf>", "Both", "Neither"],
                0,
                "Contravariance goes against the arrow: a comparer of any creatures can compare wolves, but a wolf comparer can't compare a wight."),
            new QuizQuestion(
                "Why can't `IStore<T>`, with `Put(T)` and `T Take()`, be variant?",
                null,
                ["T goes in and comes out, so either direction would let a wrong item through", "Interfaces with properties can't be variant", "Only .NET's own interfaces can be variant", "It is: every generic interface is covariant"],
                0,
                "Covariance would let a wight be Put into a store of wolves. Contravariance would let a wight be Taken out as a wolf."),
            new QuizQuestion(
                "Is an `IEnumerable<int>` an `IEnumerable<object>`?",
                null,
                ["No: variance only works when the type arguments are reference types", "Yes: every int is an object", "Only after a cast", "Only for arrays"],
                0,
                "Each int would have to be boxed to become an object, and a variant conversion never changes the objects."),
            new QuizQuestion(
                "What can go wrong after `Creature[] den = wolves;`, where `wolves` is a `Wolf[]`?",
                null,
                ["Writing anything but a wolf into den throws an ArrayTypeMismatchException", "The line doesn't compile", "Reading from den throws", "Nothing: arrays are always safe"],
                0,
                "Arrays are covariant even though they can be written to, so a bad write is only caught while the program runs."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.7.c1", "What is covariance?", "out T: T only comes out, so an ISource<Wolf> can be used as an ISource<Creature>. IEnumerable<out T> is covariant."),
            new RecapCard("2.14.7.c2", "What is contravariance?", "in T: T only goes in, so an ITrap<Creature> can be used as an ITrap<Wolf>. IComparer<in T> is contravariant."),
            new RecapCard("2.14.7.c3", "Where can in and out be used?", "Only on interface and delegate type parameters, and only for reference type arguments. Classes and structs are always invariant."),
            new RecapCard("2.14.7.c4", "Why are arrays a trap?", "Arrays are covariant even though they can be written to, so a bad write is only caught while the program runs, with an ArrayTypeMismatchException."),
        ],
    };

    private static LessonContent DefaultValues() => new()
    {
        LessonId = "2.14.8",
        Concept = """
            Every type has a **default value**: what a variable of that type holds before anything is put in it. You've seen them in new arrays (lesson 1.8.1) and in fields you never set:

            - numbers: `0` (`0.0` for a `double`, `0m` for a `decimal`)
            - `bool`: `false`
            - `char`: `'\0'`, the character with code 0
            - reference types, such as `string`, `Hero` or an array: `null`
            - nullable value types, such as `int?`: `null`
            - enums: the value `0`, whether or not a member has that value
            - structs: a struct with every field at its own default

            **`default(T)`** gives the default of any type you name: `default(int)` is `0`, and `default(string)` is `null`. Outside generic code you'd rarely write it, because you know which `0` or `null` you want. Inside generic code it's the only way to say "nothing" for a `T` you know nothing about. `return null;` doesn't work when `T` might be an `int` (**CS0403**), and `return 0;` doesn't work when `T` might be a string (**CS0029**). `return default(T);` works for both.

            Think of an empty hook on the trophy wall. It isn't a trophy, and it isn't a board saying "no trophy". It's just how a hook looks before anything hangs on it, and every kind of hook has its own empty look.

            **The default literal.** When the compiler already knows the type, plain `default` will do: `T found = default;`, `return default;`, `int bonus = default;`. With no type to go on, as in `var bonus = default;`, it's **CS8716**: There is no target type for the default literal.

            **`T?` on a plain `T`.** Lesson 2.14.4 promised to explain this. With no constraint, `T?` doesn't mean `Nullable<T>`. It means "a `T`, or the default". For a `string` that's a nullable `string?`, but for an `int` it's just `int`, and the "nothing" it hands back is `0`. So `static T? LastOrDefault<T>(T[] items)` gives `null` for an empty array of strings, and `0` for an empty array of ints.

            **The trap.** For value types, the default is a real value. `0` could mean "nothing found", or it could be a roll of zero. When the difference matters, use the **Try pattern** (lesson 1.11.5): return a `bool` saying whether something was found, and hand the value out through an `out` parameter. In generic code, mark it `[MaybeNullWhen(false)] out T value`, from `System.Diagnostics.CodeAnalysis`: "when this returns false, the value may be null". It's the generic cousin of lesson 2.13.8's `[NotNullWhen(true)]`, and it's how `TryGetValue` on dictionaries (unit 3.2) is declared.

            **Make zero mean something.** An enum's default is the value `0`, so make `0` your safe choice. Put it first, as in `enum Orders { Follow, Guard, Hold }`, or add `None = 0`. Otherwise a fresh field holds a number that isn't any member at all, and prints as `0`.

            **Errors to know:**

            - **CS0403**: Cannot convert null to type parameter 'T' because it could be a non-nullable value type. Consider using 'default(T)' instead.
            - **CS8716**: There is no target type for the default literal.
            - **CS0029**: Cannot implicitly convert type 'int' to 'T'.
            """,
        UnderTheHood = """
            **A default is all zeros.** Every default value is what you get when a variable's memory is set to all zero bits: an `int` of 0, a `bool` of false, a reference that points nowhere. The runtime zeroes memory before handing it out, which is why new arrays and unset fields start at their defaults without any of your code running. A struct's default is the same: every byte zero, so every field at its own default.

            **Constructors don't run.** Since C# 10, a struct can declare a constructor with no parameters. `new Stats()` runs it, but `default(Stats)` and the elements of `new Stats[3]` don't, because they're only zeroed memory. Classes don't have this problem: their default is null, and there's no object until `new` makes one.

            **`default(T)` in compiled code.** The compiler turns it into an IL instruction, `initobj`, that zeroes a `T`-sized piece of memory. Each JIT copy of a generic method knows its `T` (lesson 2.14.1), so in the copy for `int` it's a plain 0, and in the copy shared by reference types it's null.

            **Why plain `T?` can't be `Nullable<T>`.** `Nullable<T>` only works for value types, and it's a different type with a different size: an `int?` is an `int` plus a "has a value" flag. One generic method has to work for strings and ints alike, and a string can't be wrapped in `Nullable`. So on an unconstrained `T`, the `?` is only a note for the nullable checker (lesson 2.13.3), and the type is really just `T`. Add `where T : struct`, and `T?` becomes a real `Nullable<T>`, which can be null.

            **What the attribute does.** `[MaybeNullWhen(false)]` changes nothing while the program runs. It tells the nullable checker that after a `false` the value may be null, so a caller that uses it there gets warning CS8602, and inside the method `value = default;` gets no warning.
            """,
        Examples =
        [
            new WorkedExample(
                "What everything starts as",
                """
                Console.WriteLine(default(int));
                Console.WriteLine(default(bool));
                Console.WriteLine(default(string) is null);
                Console.WriteLine(default(Rarity));
                Console.WriteLine(default(Orders));
                Console.WriteLine(default(Spot));

                int[] rolls = new int[2];
                Hero[] party = new Hero[2];
                Console.WriteLine($"{rolls[0]}, {party[0] is null}");

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                }

                enum Orders
                {
                    Follow = 1,
                    Guard,
                    Hold,
                }

                record struct Spot(int X, int Y);

                record Hero(string Name);
                """,
                """
                It prints:

                ```
                0
                False
                True
                Common
                0
                Spot { X = 0, Y = 0 }
                0, True
                ```

                - `default(int)` is 0 and `default(bool)` is false. `default(string)` is null, a reference that points at nothing.
                - `Rarity` starts at `Common`, because `Common` is the member with value 0.
                - `Orders` starts at 0 too, but no member has that value, so it prints as a plain `0`.
                - A struct's default has every field at its default, so a `Spot` starts at 0, 0.
                - New arrays are filled with defaults: 0 for the ints, null for the heroes.

                Change `Follow = 1` to plain `Follow`. Now `default(Orders)` prints `Follow`.
                """),
            new WorkedExample(
                "default in generic code",
                """
                string[] party = ["Ayla", "Bram"];
                string[] nobody = [];
                int[] rolls = [4, 17];
                int[] noRolls = [];

                Console.WriteLine(LastOrDefault(party) ?? "(nobody)");
                Console.WriteLine(LastOrDefault(nobody) ?? "(nobody)");
                Console.WriteLine(LastOrDefault(rolls));
                Console.WriteLine(LastOrDefault(noRolls));

                static T? LastOrDefault<T>(T[] items) => items.Length == 0 ? default : items[^1];
                """,
                """
                It prints:

                ```
                Bram
                (nobody)
                17
                0
                ```

                - `default` takes its type from the method's return type, `T?`. For strings that's null, so `?? "(nobody)"` steps in.
                - For ints, `T?` is just `int`, and the default is 0. An empty array of rolls gives `0`, which looks exactly like a real roll of 0.
                - LINQ (unit 3.8) has a `LastOrDefault` that works the same way, with the same trap.

                Change `default` to `null`. It no longer compiles: `T` might be a value type such as `int`, which can't hold null.
                """),
            new WorkedExample(
                "Found, or just zero?",
                """
                using System.Diagnostics.CodeAnalysis;

                int[] today = [0, 0, 3];
                int[] tomorrow = [];
                Report(today);
                Report(tomorrow);

                string[] party = ["Ayla", "Bram"];
                if (TryFirst(party, out var leader))
                {
                    Console.WriteLine($"Leading the party: {leader}");
                }

                static void Report(int[] rolls)
                {
                    if (TryFirst(rolls, out int first))
                    {
                        Console.WriteLine($"First roll: {first}");
                    }
                    else
                    {
                        Console.WriteLine("No rolls yet.");
                    }
                }

                static bool TryFirst<T>(T[] items, [MaybeNullWhen(false)] out T value)
                {
                    if (items.Length == 0)
                    {
                        value = default;
                        return false;
                    }

                    value = items[0];
                    return true;
                }
                """,
                """
                It prints:

                ```
                First roll: 0
                No rolls yet.
                Leading the party: Ayla
                ```

                - `TryFirst` returns `true` or `false` to say whether there was anything, so a real 0 and "nothing" are no longer the same answer.
                - When there's nothing, `value` still has to be set before returning, and `default` does that for any `T`.
                - `[MaybeNullWhen(false)]` tells the nullable checker that `value` may be null after a `false`. Inside the `if`, `leader` is known to be a real string.

                Remove `[MaybeNullWhen(false)]`. The program runs the same, but `value = default;` now gets a warning: a `T` such as `string` isn't supposed to hold null.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Empty<int>());
                Console.WriteLine(Empty<string>() is null);
                Console.WriteLine(Empty<bool>());

                static T? Empty<T>() => default;
                """,
                "What does this print?",
                ["0, then True, then False", "An empty line, then True, then an empty line", "Error CS0403", "0, then False, then False"],
                0,
                "Each call's default depends on its T: 0 for int, null for string, false for bool."),
            new PredictQuestion(
                """
                int? found = FirstOrDefault(new int[0]);
                Console.WriteLine(found is null ? "Nothing" : $"Found {found}");

                static T? FirstOrDefault<T>(T[] items) => items.Length == 0 ? default : items[0];
                """,
                "What does this print?",
                ["Found 0", "Nothing", "Error CS0403", "Found null"],
                0,
                "With no constraint, T? for an int is just int, so the default is 0. Storing 0 in an int? gives 0, not null."),
            new PredictQuestion(
                """
                var bonus = default;
                Console.WriteLine(bonus);
                """,
                "What happens?",
                ["Error CS8716: there's no type for default to take", "It prints 0", "It prints an empty line", "It prints null"],
                0,
                "The default literal takes its type from where it's going. var takes its type from the value. With both waiting on each other, there's nothing to go on."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.8.e1",
                Tier = ExerciseTier.Core,
                Title = "No null for T",
                Prompt = """
                    `return null;` is error **CS0403**: Cannot convert null to type parameter 'T' because it could be a non-nullable value type. Return the default for `T` instead. It should print:

                    ```
                    Isolde
                    (nobody)
                    0
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Isolde"];
                    string[] nobody = [];
                    int[] rolls = [];

                    Console.WriteLine(LastOrDefault(party) ?? "(nobody)");
                    Console.WriteLine(LastOrDefault(nobody) ?? "(nobody)");
                    Console.WriteLine(LastOrDefault(rolls));

                    static T? LastOrDefault<T>(T[] items)
                    {
                        if (items.Length == 0)
                        {
                            return null;
                        }

                        return items[^1];
                    }
                    """,
                ExpectedOutput = "Isolde\n(nobody)\n0",
                MustContain = ["return default"],
                MustNotContain = ["return null"],
                Hint = "The return type is known, so the default literal on its own is enough.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Isolde"];
                    string[] nobody = [];
                    int[] rolls = [];

                    Console.WriteLine(LastOrDefault(party) ?? "(nobody)");
                    Console.WriteLine(LastOrDefault(nobody) ?? "(nobody)");
                    Console.WriteLine(LastOrDefault(rolls));

                    static T? LastOrDefault<T>(T[] items)
                    {
                        if (items.Length == 0)
                        {
                            return default;
                        }

                        return items[^1];
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Give default a type",
                Prompt = """
                    Each `var ... = default;` line is error **CS8716**: There is no target type for the default literal. Replace `var` with the real types: `int` for the gold, `bool` for ready, and `string?` for the name, since its default is null. It should print:

                    ```
                    Gold: 0
                    Ready: False
                    Name: unnamed
                    ```
                    """,
                StarterCode = """
                    var gold = default;
                    var ready = default;
                    var name = default;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Ready: {ready}");
                    Console.WriteLine($"Name: {name ?? "unnamed"}");
                    """,
                ExpectedOutput = "Gold: 0\nReady: False\nName: unnamed",
                MustContain = ["int gold = default;", "bool ready = default;", "string? name = default;"],
                MustNotContain = ["var "],
                Hint = "default copies its type from the variable it's going into, so the variable has to say what it is.",
                Solution = """
                    int gold = default;
                    bool ready = default;
                    string? name = default;

                    Console.WriteLine($"Gold: {gold}");
                    Console.WriteLine($"Ready: {ready}");
                    Console.WriteLine($"Name: {name ?? "unnamed"}");
                    """,
            },
            new Exercise
            {
                Id = "2.14.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Make zero mean follow",
                Prompt = """
                    A companion who hasn't been given orders should follow you, but a new companion's orders print as `0`. The enum starts at 1, so its default isn't any member. Change the enum so that `Follow` has the value 0, and don't set the property in any other way. It should print:

                    ```
                    Wren's orders: Follow
                    Wren's orders: Guard
                    ```
                    """,
                StarterCode = """
                    var scout = new Companion("Wren");
                    Console.WriteLine($"{scout.Name}'s orders: {scout.Orders}");
                    scout.Orders = Stance.Guard;
                    Console.WriteLine($"{scout.Name}'s orders: {scout.Orders}");

                    class Companion(string name)
                    {
                        public string Name { get; } = name;

                        public Stance Orders { get; set; }
                    }

                    enum Stance
                    {
                        Follow = 1,
                        Guard,
                        Hold,
                    }
                    """,
                ExpectedOutput = "Wren's orders: Follow\nWren's orders: Guard",
                MustNotContain = ["= 1", "Stance.Follow"],
                Hint = "Without any = in an enum, the first member is 0, the next 1, and so on.",
                Solution = """
                    var scout = new Companion("Wren");
                    Console.WriteLine($"{scout.Name}'s orders: {scout.Orders}");
                    scout.Orders = Stance.Guard;
                    Console.WriteLine($"{scout.Name}'s orders: {scout.Orders}");

                    class Companion(string name)
                    {
                        public string Name { get; } = name;

                        public Stance Orders { get; set; }
                    }

                    enum Stance
                    {
                        Follow,
                        Guard,
                        Hold,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.8.e4",
                Tier = ExerciseTier.Core,
                Title = "What does a new one hold?",
                Prompt = """
                    Finish `StartsAs<T>()` so it returns `A new` and the type's name, then `starts as` and its default value. `typeof(T).Name` gives the name; you need the default. It should print:

                    ```
                    A new Int32 starts as 0
                    A new Boolean starts as False
                    A new Rarity starts as Common
                    A new Spot starts as Spot { X = 0, Y = 0 }
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(StartsAs<int>());
                    Console.WriteLine(StartsAs<bool>());
                    Console.WriteLine(StartsAs<Rarity>());
                    Console.WriteLine(StartsAs<Spot>());

                    static string StartsAs<T>() => $"A new {typeof(T).Name} starts as ...";

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }

                    record struct Spot(int X, int Y);
                    """,
                ExpectedOutput = "A new Int32 starts as 0\nA new Boolean starts as False\nA new Rarity starts as Common\nA new Spot starts as Spot { X = 0, Y = 0 }",
                MustContain = ["default(T)"],
                Hint = "Here there's no variable for a plain default to take its type from, so name the type: default(T) can go straight into the interpolation.",
                Solution = """
                    Console.WriteLine(StartsAs<int>());
                    Console.WriteLine(StartsAs<bool>());
                    Console.WriteLine(StartsAs<Rarity>());
                    Console.WriteLine(StartsAs<Spot>());

                    static string StartsAs<T>() => $"A new {typeof(T).Name} starts as {default(T)}";

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }

                    record struct Spot(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.14.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Found, or just zero?",
                Prompt = """
                    Write `static bool TryHighest<T>(T[] items, [MaybeNullWhen(false)] out T best) where T : IComparable<T>`. For an empty array it sets `best` to the default and returns `false`. Otherwise it sets `best` to the highest item and returns `true`. Today's scores are real zeros, so they must not look like "no scores". It should print:

                    ```
                    Best score: 0
                    No scores yet.
                    Last in the book: Bram
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    int[] today = [0, 0];
                    int[] tomorrow = [];
                    Show(today);
                    Show(tomorrow);

                    string[] names = ["Bram", "Ayla"];
                    if (TryHighest(names, out var last))
                    {
                        Console.WriteLine($"Last in the book: {last}");
                    }

                    static void Show(int[] scores)
                    {
                        if (TryHighest(scores, out int best))
                        {
                            Console.WriteLine($"Best score: {best}");
                        }
                        else
                        {
                            Console.WriteLine("No scores yet.");
                        }
                    }
                    """,
                ExpectedOutput = "Best score: 0\nNo scores yet.\nLast in the book: Bram",
                MustContain = ["[MaybeNullWhen(false)] out T best"],
                Hint = "Every path must set best before returning. For an empty array, best = default; return false;. Otherwise start best at items[0] and keep any item whose CompareTo(best) is above 0.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    int[] today = [0, 0];
                    int[] tomorrow = [];
                    Show(today);
                    Show(tomorrow);

                    string[] names = ["Bram", "Ayla"];
                    if (TryHighest(names, out var last))
                    {
                        Console.WriteLine($"Last in the book: {last}");
                    }

                    static void Show(int[] scores)
                    {
                        if (TryHighest(scores, out int best))
                        {
                            Console.WriteLine($"Best score: {best}");
                        }
                        else
                        {
                            Console.WriteLine("No scores yet.");
                        }
                    }

                    static bool TryHighest<T>(T[] items, [MaybeNullWhen(false)] out T best) where T : IComparable<T>
                    {
                        if (items.Length == 0)
                        {
                            best = default;
                            return false;
                        }

                        best = items[0];
                        foreach (T item in items)
                        {
                            if (item.CompareTo(best) > 0)
                            {
                                best = item;
                            }
                        }

                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "default skips the constructor",
                Prompt = """
                    `Stats` has a constructor that sets `Health` to 100, but the party prints `0 health` three times. `new Stats[3]` only zeroes memory: it never runs a constructor. After making the array, fill every element with `new Stats()`. Leave the `Blank` line as it is, to see that `default` still skips the constructor. It should print:

                    ```
                    100 health, 100 health, 100 health
                    Blank: 0 health
                    ```
                    """,
                StarterCode = """
                    Stats[] party = new Stats[3];
                    Console.WriteLine(string.Join(", ", party));
                    Console.WriteLine($"Blank: {default(Stats)}");

                    struct Stats
                    {
                        public Stats()
                        {
                            Health = 100;
                        }

                        public int Health { get; set; }

                        public override string ToString() => $"{Health} health";
                    }
                    """,
                ExpectedOutput = "100 health, 100 health, 100 health\nBlank: 0 health",
                MustContain = ["new Stats()"],
                Hint = "A for loop over the array, setting party[i] = new Stats();, or Array.Fill(party, new Stats());. Both run the constructor.",
                Solution = """
                    Stats[] party = new Stats[3];
                    Array.Fill(party, new Stats());
                    Console.WriteLine(string.Join(", ", party));
                    Console.WriteLine($"Blank: {default(Stats)}");

                    struct Stats
                    {
                        public Stats()
                        {
                            Health = 100;
                        }

                        public int Health { get; set; }

                        public override string ToString() => $"{Health} health";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Take it off the hook",
                Prompt = """
                    `Take` should hand the item over and leave the hook empty, but it leaves the item where it was, so everything is taken twice. Make `Take` keep the item in a local variable, set the field back to its default, and return the item. It should print:

                    ```
                    Wolf-king's jaw
                    (empty)
                    12
                    0
                    ```

                    Notice the last line: for an `int`, an empty hook gives back 0, which you can't tell apart from a real 0.
                    """,
                StarterCode = """
                    var hook = new Hook<string>();
                    hook.Hang("Wolf-king's jaw");
                    Console.WriteLine(hook.Take());
                    Console.WriteLine(hook.Take() ?? "(empty)");

                    var tally = new Hook<int>();
                    tally.Hang(12);
                    Console.WriteLine(tally.Take());
                    Console.WriteLine(tally.Take());

                    class Hook<T>
                    {
                        private T? _item;

                        public void Hang(T item) => _item = item;

                        public T? Take() => _item;
                    }
                    """,
                ExpectedOutput = "Wolf-king's jaw\n(empty)\n12\n0",
                MustContain = ["_item = default;"],
                Hint = "Give Take a block: T? item = _item;, then _item = default;, then return item;.",
                Solution = """
                    var hook = new Hook<string>();
                    hook.Hang("Wolf-king's jaw");
                    Console.WriteLine(hook.Take());
                    Console.WriteLine(hook.Take() ?? "(empty)");

                    var tally = new Hook<int>();
                    tally.Hang(12);
                    Console.WriteLine(tally.Take());
                    Console.WriteLine(tally.Take());

                    class Hook<T>
                    {
                        private T? _item;

                        public void Hang(T item) => _item = item;

                        public T? Take()
                        {
                            T? item = _item;
                            _item = default;
                            return item;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The stock ledger",
                Prompt = """
                    Write `class Ledger<TKey, TValue>(int capacity)` with:

                    - `void Set(TKey key, TValue value)`: replace the key's value if the key is there, or add the key and value if not.
                    - `bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)`: `true` and the value if the key is there; `false` and the default if not.
                    - `TValue? GetValueOrDefault(TKey key)`: the value, or the default if the key isn't there.
                    - `TValue GetValueOr(TKey key, TValue fallback)`: the value, or `fallback` if the key isn't there.

                    The shop has no antidotes left, which is different from never stocking elixirs. It should print:

                    ```
                    Healing potion: 3 in stock
                    Antidote: 0 in stock
                    Elixir: never stocked
                    Elixirs, or the default: 0
                    Elixirs, or -1: -1
                    Nothing on Ayla.
                    ```
                    """,
                StarterCode = """
                    using System.Diagnostics.CodeAnalysis;

                    var stock = new Ledger<string, int>(4);
                    stock.Set("Healing potion", 2);
                    stock.Set("Antidote", 0);
                    stock.Set("Healing potion", 3);

                    Report(stock, "Healing potion");
                    Report(stock, "Antidote");
                    Report(stock, "Elixir");
                    Console.WriteLine($"Elixirs, or the default: {stock.GetValueOrDefault("Elixir")}");
                    Console.WriteLine($"Elixirs, or -1: {stock.GetValueOr("Elixir", -1)}");

                    var notes = new Ledger<string, string>(2);
                    notes.Set("Bram", "owes 5 gold");
                    Console.WriteLine(notes.GetValueOrDefault("Ayla") ?? "Nothing on Ayla.");

                    static void Report(Ledger<string, int> stock, string item)
                    {
                        if (stock.TryGetValue(item, out int count))
                        {
                            Console.WriteLine($"{item}: {count} in stock");
                        }
                        else
                        {
                            Console.WriteLine($"{item}: never stocked");
                        }
                    }

                    class Ledger<TKey, TValue>(int capacity)
                    {
                    }
                    """,
                ExpectedOutput = "Healing potion: 3 in stock\nAntidote: 0 in stock\nElixir: never stocked\nElixirs, or the default: 0\nElixirs, or -1: -1\nNothing on Ayla.",
                MustContain = ["[MaybeNullWhen(false)] out TValue value"],
                Hint = "Two arrays and a count, as in lesson 2.14.5's table, searched with Array.IndexOf(_keys, key, 0, _count). Write TryGetValue first; then the other two can call it: TryGetValue(key, out TValue? value) ? value : default.",
                Solution = """
                    using System.Diagnostics.CodeAnalysis;

                    var stock = new Ledger<string, int>(4);
                    stock.Set("Healing potion", 2);
                    stock.Set("Antidote", 0);
                    stock.Set("Healing potion", 3);

                    Report(stock, "Healing potion");
                    Report(stock, "Antidote");
                    Report(stock, "Elixir");
                    Console.WriteLine($"Elixirs, or the default: {stock.GetValueOrDefault("Elixir")}");
                    Console.WriteLine($"Elixirs, or -1: {stock.GetValueOr("Elixir", -1)}");

                    var notes = new Ledger<string, string>(2);
                    notes.Set("Bram", "owes 5 gold");
                    Console.WriteLine(notes.GetValueOrDefault("Ayla") ?? "Nothing on Ayla.");

                    static void Report(Ledger<string, int> stock, string item)
                    {
                        if (stock.TryGetValue(item, out int count))
                        {
                            Console.WriteLine($"{item}: {count} in stock");
                        }
                        else
                        {
                            Console.WriteLine($"{item}: never stocked");
                        }
                    }

                    class Ledger<TKey, TValue>(int capacity)
                    {
                        private readonly TKey[] _keys = new TKey[capacity];
                        private readonly TValue[] _values = new TValue[capacity];
                        private int _count;

                        public void Set(TKey key, TValue value)
                        {
                            int index = Array.IndexOf(_keys, key, 0, _count);
                            if (index < 0)
                            {
                                index = _count;
                                _keys[index] = key;
                                _count++;
                            }

                            _values[index] = value;
                        }

                        public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
                        {
                            int index = Array.IndexOf(_keys, key, 0, _count);
                            if (index < 0)
                            {
                                value = default;
                                return false;
                            }

                            value = _values[index];
                            return true;
                        }

                        public TValue? GetValueOrDefault(TKey key) => TryGetValue(key, out TValue? value) ? value : default;

                        public TValue GetValueOr(TKey key, TValue fallback) => TryGetValue(key, out TValue? value) ? value : fallback;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.8.d1",
                Prompt = "There are no rolls yet, so this should print `No rolls yet.`. It compiles, but prints `Best roll: 0`.",
                BrokenCode = """
                    int[] rolls = [];
                    int? best = HighestOrNull(rolls);
                    Console.WriteLine(best is null ? "No rolls yet." : $"Best roll: {best}");

                    static T? HighestOrNull<T>(T[] items) where T : IComparable<T>
                    {
                        if (items.Length == 0)
                        {
                            return default;
                        }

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
                ExpectedOutput = "No rolls yet.",
                Hint = "With no constraint saying T is a value type, T? for an int is just int, and its default is 0. Which constraint turns T? into Nullable<T>, whose default is null?",
                Solution = """
                    int[] rolls = [];
                    int? best = HighestOrNull(rolls);
                    Console.WriteLine(best is null ? "No rolls yet." : $"Best roll: {best}");

                    static T? HighestOrNull<T>(T[] items) where T : struct, IComparable<T>
                    {
                        if (items.Length == 0)
                        {
                            return default;
                        }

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
            new DebugDrill
            {
                Id = "2.14.8.d2",
                Prompt = "This should print `Holding: 12` and then `Holding: 0`. The compiler says **CS0403**: Cannot convert null to type parameter 'T' because it could be a non-nullable value type. Consider using 'default(T)' instead.",
                BrokenCode = """
                    var hook = new Hook<int>();
                    hook.Hang(12);
                    Console.WriteLine($"Holding: {hook.Item}");
                    hook.Clear();
                    Console.WriteLine($"Holding: {hook.Item}");

                    class Hook<T>
                    {
                        public T? Item { get; private set; }

                        public void Hang(T item) => Item = item;

                        public void Clear() => Item = null;
                    }
                    """,
                ExpectedOutput = "Holding: 12\nHolding: 0",
                Hint = "The compiler's message says exactly what to use instead, and the plain default literal works too.",
                Solution = """
                    var hook = new Hook<int>();
                    hook.Hang(12);
                    Console.WriteLine($"Holding: {hook.Item}");
                    hook.Clear();
                    Console.WriteLine($"Holding: {hook.Item}");

                    class Hook<T>
                    {
                        public T? Item { get; private set; }

                        public void Hang(T item) => Item = item;

                        public void Clear() => Item = default;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `default(string)`?",
                null,
                ["null", "\"\", an empty string", "\"default\"", "It doesn't compile"],
                0,
                "string is a reference type, and every reference type's default is null."),
            new QuizQuestion(
                "Inside `static T Pick<T>()`, why is `return null;` an error?",
                null,
                ["T might be a value type such as int, which can't be null (CS0403)", "Generic methods can't return null", "null needs a cast to object first", "It isn't: it compiles"],
                0,
                "The method must work for every T. return default; gives null for reference types and the right zero for value types."),
            new QuizQuestion(
                "With no constraint, what does `T?` mean when `T` is `int`?",
                null,
                ["Just int, so its default is 0", "Nullable<int>, so it can be null", "object", "It doesn't compile"],
                0,
                "On an unconstrained T, ? is only a note for the nullable checker. Add where T : struct to get Nullable<T>."),
            new QuizQuestion(
                "`enum Orders { Follow = 1, Guard, Hold }`. What does a new, unset `Orders` field print?",
                null,
                ["0", "Follow", "Guard", "Nothing: it's null"],
                0,
                "Every enum's default is the value 0. No member has it here, so it prints as a number."),
            new QuizQuestion(
                "Why write `bool TryFind(..., out T value)` instead of returning the default when nothing is found?",
                null,
                ["For value types the default is a real value, so it can't also mean \"not found\"", "out parameters run faster", "Generic methods can't return default", "It avoids boxing"],
                0,
                "A roll of 0 and \"no roll\" both look like 0. The bool keeps them apart."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.8.c1", "What is a type's default value?", "What its memory holds when set to all zeros: 0 for numbers, false for bool, null for references and nullable types, and every field at its default for a struct."),
            new RecapCard("2.14.8.c2", "How do you say \"nothing\" for a T?", "default(T), or plain default when the type is already known. null only works when T must be a reference or nullable type."),
            new RecapCard("2.14.8.c3", "What does T? mean on an unconstrained T?", "A T or its default: null for reference types, but just the plain value, such as 0, for value types. With where T : struct it's Nullable<T>."),
            new RecapCard("2.14.8.c4", "How does a generic Try method mark its out value?", "[MaybeNullWhen(false)] out T value: when it returns false, the value may be null, and callers know it."),
        ],
    };

    private static LessonContent GenericMath() => new()
    {
        LessonId = "2.14.9",
        Concept = """
            Lesson 2.14.1 said a `T` can't be added to another `T`, because not every type has a `+`. Numbers do, though, and you'd like one `Sum` for `int`s, `double`s and `decimal`s rather than three copies. **Generic math** makes that possible. It arrived with C# 11 and .NET 7, and it's built from lesson 2.8.6's static abstract interface members.

            Every number type in .NET implements a family of interfaces from the `System.Numerics` namespace. The one you'll use most is **`INumber<TSelf>`**: `int` implements `INumber<int>`, `double` implements `INumber<double>`, and so on, using the self type from lesson 2.14.6. Constrain a `T` to it, and the operators and static members that numbers share become available on `T`:

            ```
            using System.Numerics;

            static T Sum<T>(T[] values) where T : INumber<T>
            {
                T total = T.Zero;
                foreach (T value in values)
                {
                    total += value;
                }

                return total;
            }
            ```

            `Sum(hits)` adds `int`s, `Sum(weights)` adds `double`s, and each call uses its own type's `+`.

            Think of the smithy's balance scales. They don't care whether you weigh iron, silver or salt; they only need things that can go on a pan and be added up. `INumber<T>` is the promise "this can go on the scales".

            **What `INumber<T>` gives you.**

            - The arithmetic operators `+`, `-`, `*`, `/` and `%`, and `++`, `--` and a minus sign in front.
            - The comparisons `<`, `>`, `<=`, `>=`, `==` and `!=`.
            - `T.Zero` and `T.One`. You need them because a literal such as `0` is an `int`, not a `T`.
            - `T.Min(a, b)`, `T.Max(a, b)`, `T.Clamp(value, min, max)` and `T.Abs(value)`.
            - Conversions from other numbers. `T.CreateChecked(count)` turns an `int` into a `T`, and throws an **OverflowException** if it doesn't fit. `T.CreateSaturating` clamps to the nearest value that fits instead, and `T.CreateTruncating` keeps the part that fits and drops the rest.

            Division follows the type. An `Average` of `int`s divides like `int`s (lesson 1.10.1) and drops the fraction; an `Average` of `double`s keeps it.

            **Ask for as little as you need.** `INumber<T>` is built from smaller interfaces, one per ability. `IAdditionOperators<TSelf, TOther, TResult>` is just `+`. `IAdditiveIdentity<TSelf, TResult>` is just the value adding starts from, `T.AdditiveIdentity`, which is zero for numbers. A `Sum` that asks only for those two works for every number, and also for your own types that can be added, such as `Gold`, without them having to be full numbers. Two narrower families are worth knowing by name: `IBinaryInteger<T>` for whole numbers, and `IFloatingPoint<T>` for numbers with fractions.

            **Your own types can join in.** Implement the interfaces and their static members, and generic math treats your type like any number. For `Gold`, that's an `operator +` (lesson 2.11.1) and a static `AdditiveIdentity` property.

            **Errors to know:**

            - **CS0019**: Operator '+' cannot be applied to operands of type 'T' and 'T'. No constraint promises `+`. You also get it for `level + 1`, because `1` is an `int`: use `T.One`.
            - **CS0029**: Cannot implicitly convert type 'int' to 'T'. Write `T.Zero`, or `T.CreateChecked(...)`.
            - **CS0246**: The type or namespace name 'INumber<>' could not be found. Add `using System.Numerics;`.
            - **CS0311**, or **CS0315** for a struct: the type argument doesn't implement the interface the constraint asks for.
            - **OverflowException**: `T.CreateChecked` was given a value too big for `T`.
            """,
        UnderTheHood = """
            **Operators are static members.** `a + b` on two `int`s is built into the language. On a `T`, the compiler looks for an `operator +` among `T`'s constraints, and `IAdditionOperators<TSelf, TOther, TResult>` declares one as `static abstract`. So `total + value` compiles to a call to that interface's operator, with the `constrained.` prefix from lesson 2.8.6, and when `Sum<int>` runs, the runtime calls `int`'s `+`.

            **About as fast as writing it by hand.** Each value type gets its own machine code (lesson 2.14.1). In the copy for `int`, the JIT knows exactly which `+` it's calling, and it's small enough to put straight inline, so `Sum<int>` usually runs as fast as a loop written for `int`s. That's why much of .NET's own maths code, such as LINQ's `Sum` (unit 3.8), is now written this way.

            **Many small interfaces.** `INumber<T>` combines more than a dozen interfaces, one per ability: `IAdditionOperators`, `IMultiplyOperators`, `IComparisonOperators`, `IIncrementOperators` and so on. Their three type parameters let operators mix types, `TSelf + TOther` giving a `TResult`. For numbers, all three are the same type.

            **Checked operators.** The interfaces also declare the `checked` operators from lesson 2.11.5, with a default that just calls the normal operator. Inside a `checked` block, `total + value` calls `int`'s checked `+`, which throws on overflow; outside, it wraps around. Your own type only needs its own checked operator when its checked behaviour should be different.

            **The self type, again.** `INumber<TSelf>` is declared with `where TSelf : INumber<TSelf>`, the pattern from lesson 2.14.6. That's why `T.Zero` and `a + b` give back a `T`, not some general "number".
            """,
        Examples =
        [
            new WorkedExample(
                "One Sum for every number",
                """
                using System.Numerics;

                int[] hits = [12, 30, 8];
                double[] weights = [2.5, 0.75, 4.0];
                decimal[] prices = [1.20m, 0.35m, 4.00m];

                Console.WriteLine($"Damage dealt: {Sum(hits)}");
                Console.WriteLine($"Pack weight: {Sum(weights)} kg");
                Console.WriteLine($"Bill: {Sum(prices)} gold");

                static T Sum<T>(T[] values) where T : INumber<T>
                {
                    T total = T.Zero;
                    foreach (T value in values)
                    {
                        total += value;
                    }

                    return total;
                }
                """,
                """
                It prints:

                ```
                Damage dealt: 50
                Pack weight: 7.25 kg
                Bill: 5.55 gold
                ```

                - `using System.Numerics;` brings in `INumber<T>`.
                - `where T : INumber<T>` promises that `T` is a number, so `+=` and `T.Zero` compile.
                - One method adds `int`s, `double`s and `decimal`s, each with its own `+`. The `decimal` bill keeps its two decimal places, as `decimal` always does.

                Change `T.Zero` to `0`. It's CS0029: an `int` doesn't convert to a `T`.
                """),
            new WorkedExample(
                "Averages, limits and conversions",
                """
                using System.Numerics;

                int[] hits = [12, 30, 8];
                double[] exact = [12, 30, 8];
                Console.WriteLine($"Average hit, in whole points: {Average(hits)}");
                Console.WriteLine($"Average hit, exactly: {Average(exact):F2}");

                Console.WriteLine($"Healed to {Heal(80, 50, 110)} of 110");
                Console.WriteLine($"Mana at {Heal(0.25, 0.5, 1.0)} of 1");
                Console.WriteLine($"300 arrows in a byte-sized stack: {StackOf<byte>(300)}");

                static T Sum<T>(T[] values) where T : INumber<T>
                {
                    T total = T.Zero;
                    foreach (T value in values)
                    {
                        total += value;
                    }

                    return total;
                }

                static T Average<T>(T[] values) where T : INumber<T> => Sum(values) / T.CreateChecked(values.Length);

                static T Heal<T>(T current, T amount, T max) where T : INumber<T> => T.Min(current + amount, max);

                static T StackOf<T>(int count) where T : INumber<T> => T.CreateSaturating(count);
                """,
                """
                It prints:

                ```
                Average hit, in whole points: 16
                Average hit, exactly: 16.67
                Healed to 110 of 110
                Mana at 0.75 of 1
                300 arrows in a byte-sized stack: 255
                ```

                - `T.CreateChecked(values.Length)` turns the `int` count into a `T`, so it can divide a `T`.
                - Division follows the type: 50 / 3 is 16 for `int`s and 16.666... for `double`s.
                - `T.Min` keeps healing from going past the maximum, for whole-number health and fractional mana alike.
                - A `byte` holds 0 to 255. `CreateSaturating` clamps 300 to 255 instead of failing.

                Change `CreateSaturating` to `CreateChecked`. The program now stops with an OverflowException: 300 doesn't fit in a `byte`.
                """),
            new WorkedExample(
                "Gold joins in",
                """
                using System.Numerics;

                Gold[] rewards = [new(25), new(40), new(15)];
                int[] kills = [3, 5, 2];
                Console.WriteLine($"Quest rewards: {Total(rewards)}");
                Console.WriteLine($"Kills: {Total(kills)}");

                static T Total<T>(T[] values) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
                {
                    T total = T.AdditiveIdentity;
                    foreach (T value in values)
                    {
                        total += value;
                    }

                    return total;
                }

                readonly record struct Gold(int Coins) : IAdditionOperators<Gold, Gold, Gold>, IAdditiveIdentity<Gold, Gold>
                {
                    public static Gold AdditiveIdentity => new(0);

                    public static Gold operator +(Gold left, Gold right) => new(left.Coins + right.Coins);

                    public override string ToString() => $"{Coins} gold";
                }
                """,
                """
                It prints:

                ```
                Quest rewards: 80 gold
                Kills: 10
                ```

                - `Total` asks only for what it uses: a `+` that adds two `T`s into a `T`, and a starting value. It doesn't need `*`, `<` or anything else.
                - `int` implements both interfaces already, so it still works.
                - `Gold` implements them with an `operator +` and a static `AdditiveIdentity`, so it works too, without pretending to be a full number.

                Change `Total`'s constraint to `where T : INumber<T>`. `Total(rewards)` becomes CS0315: `Gold` doesn't implement `INumber<Gold>`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                using System.Numerics;

                int[] gold = [7, 8];
                Console.WriteLine(Average(gold));

                static T Average<T>(T[] values) where T : INumber<T>
                {
                    T total = T.Zero;
                    foreach (T value in values)
                    {
                        total += value;
                    }

                    return total / T.CreateChecked(values.Length);
                }
                """,
                "What does this print?",
                ["7", "7.5", "8", "Error CS0019"],
                0,
                "T is int here, so / is int division: 15 / 2 is 7, and the fraction is dropped."),
            new PredictQuestion(
                """
                static T Next<T>(T level) where T : INumber<T> => level + 1;
                """,
                "What does the compiler say?",
                ["Error CS0019: 1 is an int, not a T, so use T.One", "Nothing: 1 converts to any number type", "Warning only", "Error CS0246"],
                0,
                "Inside the method, T could be any number type, and there's no + between a T and an int. T.One is the T for 1."),
            new PredictQuestion(
                """
                using System.Numerics;

                Console.WriteLine(Fit<byte>(300));
                Console.WriteLine(Fit<int>(300));

                static T Fit<T>(int value) where T : INumber<T> => T.CreateSaturating(value);
                """,
                "What does this print?",
                ["255, then 300", "44, then 300", "It crashes with an OverflowException", "300, then 300"],
                0,
                "Saturating clamps to the nearest value that fits: a byte's largest is 255. An int holds 300 easily. Truncating would give 44, and CreateChecked would throw."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Any number will do",
                Prompt = """
                    `Sum` doesn't compile: `T total = 0;` is **CS0029**, and `total += value` is **CS0019**. Constrain `T` to `INumber<T>`, and start the total at `T.Zero`. It should print:

                    ```
                    Damage dealt: 50
                    Pack weight: 7.25 kg
                    ```
                    """,
                StarterCode = """
                    using System.Numerics;

                    int[] hits = [12, 30, 8];
                    double[] weights = [2.5, 0.75, 4.0];
                    Console.WriteLine($"Damage dealt: {Sum(hits)}");
                    Console.WriteLine($"Pack weight: {Sum(weights)} kg");

                    static T Sum<T>(T[] values)
                    {
                        T total = 0;
                        foreach (T value in values)
                        {
                            total += value;
                        }

                        return total;
                    }
                    """,
                ExpectedOutput = "Damage dealt: 50\nPack weight: 7.25 kg",
                MustContain = ["where T : INumber<T>", "T.Zero"],
                Hint = "The where clause goes after the parameter list. T.Zero is a static member that every number type has.",
                Solution = """
                    using System.Numerics;

                    int[] hits = [12, 30, 8];
                    double[] weights = [2.5, 0.75, 4.0];
                    Console.WriteLine($"Damage dealt: {Sum(hits)}");
                    Console.WriteLine($"Pack weight: {Sum(weights)} kg");

                    static T Sum<T>(T[] values) where T : INumber<T>
                    {
                        T total = T.Zero;
                        foreach (T value in values)
                        {
                            total += value;
                        }

                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.9.e2",
                Tier = ExerciseTier.Core,
                Title = "The biggest of any kind",
                Prompt = """
                    `LargestInt` and `LargestDecimal` are the same method twice. Replace them with one, `static T Largest<T>(T[] values) where T : INumber<T>`, that keeps the larger of its best so far and each value with `T.Max`. It should print:

                    ```
                    Highest roll: 17
                    Highest bid: 14.25 gold
                    ```
                    """,
                StarterCode = """
                    using System.Numerics;

                    int[] rolls = [4, 17, 9];
                    decimal[] bids = [12.50m, 14.25m, 9.99m];
                    Console.WriteLine($"Highest roll: {LargestInt(rolls)}");
                    Console.WriteLine($"Highest bid: {LargestDecimal(bids)} gold");

                    static int LargestInt(int[] values)
                    {
                        int best = values[0];
                        foreach (int value in values)
                        {
                            best = Math.Max(best, value);
                        }

                        return best;
                    }

                    static decimal LargestDecimal(decimal[] values)
                    {
                        decimal best = values[0];
                        foreach (decimal value in values)
                        {
                            best = Math.Max(best, value);
                        }

                        return best;
                    }
                    """,
                ExpectedOutput = "Highest roll: 17\nHighest bid: 14.25 gold",
                MustContain = ["static T Largest<T>(T[] values) where T : INumber<T>", "T.Max("],
                MustNotContain = ["LargestInt", "LargestDecimal"],
                Hint = "Keep one body with T in place of int or decimal, and T.Max(best, value) in place of Math.Max.",
                Solution = """
                    using System.Numerics;

                    int[] rolls = [4, 17, 9];
                    decimal[] bids = [12.50m, 14.25m, 9.99m];
                    Console.WriteLine($"Highest roll: {Largest(rolls)}");
                    Console.WriteLine($"Highest bid: {Largest(bids)} gold");

                    static T Largest<T>(T[] values) where T : INumber<T>
                    {
                        T best = values[0];
                        foreach (T value in values)
                        {
                            best = T.Max(best, value);
                        }

                        return best;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.9.e3",
                Tier = ExerciseTier.Core,
                Title = "The average of anything",
                Prompt = """
                    `Average` is error **CS0019**: Operator '/' cannot be applied to operands of type 'T' and 'int'. `values.Length` is an `int`. Turn it into a `T` with `T.CreateChecked` before dividing. It should print:

                    ```
                    Average hit: 21
                    Exact average: 21.7
                    ```
                    """,
                StarterCode = """
                    using System.Numerics;

                    int[] hits = [10, 25, 30];
                    double[] exact = [10, 25, 30];
                    Console.WriteLine($"Average hit: {Average(hits)}");
                    Console.WriteLine($"Exact average: {Average(exact):F1}");

                    static T Sum<T>(T[] values) where T : INumber<T>
                    {
                        T total = T.Zero;
                        foreach (T value in values)
                        {
                            total += value;
                        }

                        return total;
                    }

                    static T Average<T>(T[] values) where T : INumber<T> => Sum(values) / values.Length;
                    """,
                ExpectedOutput = "Average hit: 21\nExact average: 21.7",
                MustContain = ["T.CreateChecked(values.Length)"],
                Hint = "Sum(values) / T.CreateChecked(values.Length). For ints the division drops the fraction, so 65 / 3 is 21.",
                Solution = """
                    using System.Numerics;

                    int[] hits = [10, 25, 30];
                    double[] exact = [10, 25, 30];
                    Console.WriteLine($"Average hit: {Average(hits)}");
                    Console.WriteLine($"Exact average: {Average(exact):F1}");

                    static T Sum<T>(T[] values) where T : INumber<T>
                    {
                        T total = T.Zero;
                        foreach (T value in values)
                        {
                            total += value;
                        }

                        return total;
                    }

                    static T Average<T>(T[] values) where T : INumber<T> => Sum(values) / T.CreateChecked(values.Length);
                    """,
            },
            new Exercise
            {
                Id = "2.14.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Never below zero",
                Prompt = """
                    `TakeHit` should subtract the damage but never go below zero, for any kind of number. It doesn't compile: there's no constraint, and `0` is an `int`, not a `T`. Constrain `T` to `INumber<T>`, and use `T.Zero` (`T.Max` is a neat way to write it). It should print:

                    ```
                    Wolf: 0 health
                    Bear: 18 health
                    Ward: 0.5
                    Ward: 0
                    ```
                    """,
                StarterCode = """
                    using System.Numerics;

                    Console.WriteLine($"Wolf: {TakeHit(30, 45)} health");
                    Console.WriteLine($"Bear: {TakeHit(30, 12)} health");
                    Console.WriteLine($"Ward: {TakeHit(0.75, 0.25)}");
                    Console.WriteLine($"Ward: {TakeHit(0.25, 0.75)}");

                    static T TakeHit<T>(T health, T damage) => health - damage < 0 ? 0 : health - damage;
                    """,
                ExpectedOutput = "Wolf: 0 health\nBear: 18 health\nWard: 0.5\nWard: 0",
                MustContain = ["where T : INumber<T>", "T.Zero"],
                Hint = "T.Max(health - damage, T.Zero) is the larger of what's left and zero.",
                Solution = """
                    using System.Numerics;

                    Console.WriteLine($"Wolf: {TakeHit(30, 45)} health");
                    Console.WriteLine($"Bear: {TakeHit(30, 12)} health");
                    Console.WriteLine($"Ward: {TakeHit(0.75, 0.25)}");
                    Console.WriteLine($"Ward: {TakeHit(0.25, 0.75)}");

                    static T TakeHit<T>(T health, T damage) where T : INumber<T> => T.Max(health - damage, T.Zero);
                    """,
            },
            new Exercise
            {
                Id = "2.14.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Gold joins in",
                Prompt = """
                    `Total(rewards)` is error **CS0315**: `Gold` doesn't implement the interfaces `Total` asks for. Make `Gold` implement `IAdditionOperators<Gold, Gold, Gold>` and `IAdditiveIdentity<Gold, Gold>`, with `public static Gold AdditiveIdentity => new(0);` and an `operator +` that adds the coins. It should print:

                    ```
                    Quest rewards: 80 gold
                    Kills: 10
                    ```
                    """,
                StarterCode = """
                    using System.Numerics;

                    Gold[] rewards = [new(25), new(40), new(15)];
                    int[] kills = [3, 5, 2];
                    Console.WriteLine($"Quest rewards: {Total(rewards)}");
                    Console.WriteLine($"Kills: {Total(kills)}");

                    static T Total<T>(T[] values) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
                    {
                        T total = T.AdditiveIdentity;
                        foreach (T value in values)
                        {
                            total += value;
                        }

                        return total;
                    }

                    readonly record struct Gold(int Coins)
                    {
                        public override string ToString() => $"{Coins} gold";
                    }
                    """,
                ExpectedOutput = "Quest rewards: 80 gold\nKills: 10",
                MustContain = ["IAdditionOperators<Gold, Gold, Gold>", "IAdditiveIdentity<Gold, Gold>"],
                Hint = "List both interfaces after a colon on the record. The operator is public static Gold operator +(Gold left, Gold right) => new(left.Coins + right.Coins);.",
                Solution = """
                    using System.Numerics;

                    Gold[] rewards = [new(25), new(40), new(15)];
                    int[] kills = [3, 5, 2];
                    Console.WriteLine($"Quest rewards: {Total(rewards)}");
                    Console.WriteLine($"Kills: {Total(kills)}");

                    static T Total<T>(T[] values) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
                    {
                        T total = T.AdditiveIdentity;
                        foreach (T value in values)
                        {
                            total += value;
                        }

                        return total;
                    }

                    readonly record struct Gold(int Coins) : IAdditionOperators<Gold, Gold, Gold>, IAdditiveIdentity<Gold, Gold>
                    {
                        public static Gold AdditiveIdentity => new(0);

                        public static Gold operator +(Gold left, Gold right) => new(left.Coins + right.Coins);

                        public override string ToString() => $"{Coins} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Ask for less",
                Prompt = """
                    `Gold` can be added, but it isn't a full number, so `Sum(bounties)` is error **CS0315**: `Sum` asks for `INumber<T>`. `Sum` only ever adds. Change its constraint to `IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>`, and start the total at `T.AdditiveIdentity`. It should print:

                    ```
                    Bounties paid: 145 gold
                    Wolves slain: 9
                    ```
                    """,
                StarterCode = """
                    using System.Numerics;

                    Gold[] bounties = [new(50), new(60), new(35)];
                    int[] wolves = [4, 3, 2];
                    Console.WriteLine($"Bounties paid: {Sum(bounties)}");
                    Console.WriteLine($"Wolves slain: {Sum(wolves)}");

                    static T Sum<T>(T[] values) where T : INumber<T>
                    {
                        T total = T.Zero;
                        foreach (T value in values)
                        {
                            total += value;
                        }

                        return total;
                    }

                    readonly record struct Gold(int Coins) : IAdditionOperators<Gold, Gold, Gold>, IAdditiveIdentity<Gold, Gold>
                    {
                        public static Gold AdditiveIdentity => new(0);

                        public static Gold operator +(Gold left, Gold right) => new(left.Coins + right.Coins);

                        public override string ToString() => $"{Coins} gold";
                    }
                    """,
                ExpectedOutput = "Bounties paid: 145 gold\nWolves slain: 9",
                MustContain = ["IAdditiveIdentity<T, T>", "T.AdditiveIdentity"],
                MustNotContain = ["INumber<T>"],
                Hint = "T.Zero belongs to INumberBase, which Gold doesn't have. T.AdditiveIdentity is the starting value IAdditiveIdentity promises.",
                Solution = """
                    using System.Numerics;

                    Gold[] bounties = [new(50), new(60), new(35)];
                    int[] wolves = [4, 3, 2];
                    Console.WriteLine($"Bounties paid: {Sum(bounties)}");
                    Console.WriteLine($"Wolves slain: {Sum(wolves)}");

                    static T Sum<T>(T[] values) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
                    {
                        T total = T.AdditiveIdentity;
                        foreach (T value in values)
                        {
                            total += value;
                        }

                        return total;
                    }

                    readonly record struct Gold(int Coins) : IAdditionOperators<Gold, Gold, Gold>, IAdditiveIdentity<Gold, Gold>
                    {
                        public static Gold AdditiveIdentity => new(0);

                        public static Gold operator +(Gold left, Gold right) => new(left.Coins + right.Coins);

                        public override string ToString() => $"{Coins} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Exact item budgets",
                Prompt = """
                    An item's stat budget is level × rarity multiplier × slot weight. `Budget` only takes `double`s, but the budget table is kept in `decimal`s, so every call is **CS1503**. Make it generic, `static T Budget<T>(T level, T rarity, T slot) where T : INumber<T>`, so it works for `decimal`s and keeps their exact digits. It should print:

                    ```
                    Level 15 rare staff: 43.20
                    Level 10 common ring: 6.00
                    Level 20 epic chest: 57.60
                    ```
                    """,
                StarterCode = """
                    using System.Numerics;

                    Console.WriteLine($"Level 15 rare staff: {Budget(15m, 1.8m, 1.6m)}");
                    Console.WriteLine($"Level 10 common ring: {Budget(10m, 1.0m, 0.6m)}");
                    Console.WriteLine($"Level 20 epic chest: {Budget(20m, 2.4m, 1.2m)}");

                    static double Budget(double level, double rarity, double slot) => level * rarity * slot;
                    """,
                ExpectedOutput = "Level 15 rare staff: 43.20\nLevel 10 common ring: 6.00\nLevel 20 epic chest: 57.60",
                MustContain = ["static T Budget<T>(T level, T rarity, T slot) where T : INumber<T>"],
                Hint = "Replace each double with T, and add the constraint. A decimal times a decimal keeps all the decimal places of both, which is why 15 × 1.8 × 1.6 prints as 43.20.",
                Solution = """
                    using System.Numerics;

                    Console.WriteLine($"Level 15 rare staff: {Budget(15m, 1.8m, 1.6m)}");
                    Console.WriteLine($"Level 10 common ring: {Budget(10m, 1.0m, 0.6m)}");
                    Console.WriteLine($"Level 20 epic chest: {Budget(20m, 2.4m, 1.2m)}");

                    static T Budget<T>(T level, T rarity, T slot) where T : INumber<T> => level * rarity * slot;
                    """,
            },
            new Exercise
            {
                Id = "2.14.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A tally for any number",
                Prompt = """
                    Write `class Tally<T> where T : INumber<T>` that keeps running figures as numbers are added:

                    - `void Add(T value)`
                    - `int Count`: how many values have been added.
                    - `T Total`: their sum, or zero when there are none.
                    - `T Highest`: the largest value, or zero when there are none.
                    - `T Average`: the total divided by the count, or zero when there are none.

                    It should print:

                    ```
                    Hits: 3, total 73, best 34, average 24
                    Sales: 2, total 19.75, best 12.50, average 9.875
                    Nothing yet: total 0, best 0, average 0
                    ```
                    """,
                StarterCode = """
                    using System.Numerics;

                    var hits = new Tally<int>();
                    hits.Add(34);
                    hits.Add(12);
                    hits.Add(27);
                    Console.WriteLine($"Hits: {hits.Count}, total {hits.Total}, best {hits.Highest}, average {hits.Average}");

                    var sales = new Tally<decimal>();
                    sales.Add(12.50m);
                    sales.Add(7.25m);
                    Console.WriteLine($"Sales: {sales.Count}, total {sales.Total}, best {sales.Highest}, average {sales.Average}");

                    var empty = new Tally<double>();
                    Console.WriteLine($"Nothing yet: total {empty.Total}, best {empty.Highest}, average {empty.Average}");
                    """,
                ExpectedOutput = "Hits: 3, total 73, best 34, average 24\nSales: 2, total 19.75, best 12.50, average 9.875\nNothing yet: total 0, best 0, average 0",
                MustContain = ["class Tally<T> where T : INumber<T>"],
                Hint = "Start Total and Highest at T.Zero. In Add, the first value is the highest so far whatever it is; after that, use T.Max. Average checks Count == 0, and otherwise divides by T.CreateChecked(Count).",
                Solution = """
                    using System.Numerics;

                    var hits = new Tally<int>();
                    hits.Add(34);
                    hits.Add(12);
                    hits.Add(27);
                    Console.WriteLine($"Hits: {hits.Count}, total {hits.Total}, best {hits.Highest}, average {hits.Average}");

                    var sales = new Tally<decimal>();
                    sales.Add(12.50m);
                    sales.Add(7.25m);
                    Console.WriteLine($"Sales: {sales.Count}, total {sales.Total}, best {sales.Highest}, average {sales.Average}");

                    var empty = new Tally<double>();
                    Console.WriteLine($"Nothing yet: total {empty.Total}, best {empty.Highest}, average {empty.Average}");

                    class Tally<T> where T : INumber<T>
                    {
                        public int Count { get; private set; }

                        public T Total { get; private set; } = T.Zero;

                        public T Highest { get; private set; } = T.Zero;

                        public T Average => Count == 0 ? T.Zero : Total / T.CreateChecked(Count);

                        public void Add(T value)
                        {
                            Highest = Count == 0 ? value : T.Max(Highest, value);
                            Total += value;
                            Count++;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.9.d1",
                Prompt = "This should print `Level 5` and then `Rank 3.5`. The compiler says **CS0019**: Operator '+' cannot be applied to operands of type 'T' and 'int'.",
                BrokenCode = """
                    using System.Numerics;

                    Console.WriteLine($"Level {Next(4)}");
                    Console.WriteLine($"Rank {Next(2.5)}");

                    static T Next<T>(T level) where T : INumber<T> => level + 1;
                    """,
                ExpectedOutput = "Level 5\nRank 3.5",
                Hint = "1 is always an int. Every number type has its own one as a static member.",
                Solution = """
                    using System.Numerics;

                    Console.WriteLine($"Level {Next(4)}");
                    Console.WriteLine($"Rank {Next(2.5)}");

                    static T Next<T>(T level) where T : INumber<T> => level + T.One;
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.9.d2",
                Prompt = "A quiver's stack is a `byte`, so it holds at most 255 arrows. This should print `Arrows in the quiver: 255` and `Arrows in the cart: 300`, but it stops with an **OverflowException**: 300 doesn't fit in a byte.",
                BrokenCode = """
                    using System.Numerics;

                    Console.WriteLine($"Arrows in the quiver: {StackOf<byte>(300)}");
                    Console.WriteLine($"Arrows in the cart: {StackOf<int>(300)}");

                    static T StackOf<T>(int count) where T : INumber<T> => T.CreateChecked(count);
                    """,
                ExpectedOutput = "Arrows in the quiver: 255\nArrows in the cart: 300",
                Hint = "CreateChecked throws when the value doesn't fit. One of its siblings clamps to the nearest value that does.",
                Solution = """
                    using System.Numerics;

                    Console.WriteLine($"Arrows in the quiver: {StackOf<byte>(300)}");
                    Console.WriteLine($"Arrows in the cart: {StackOf<int>(300)}");

                    static T StackOf<T>(int count) where T : INumber<T> => T.CreateSaturating(count);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `where T : INumber<T>` let a generic method do?",
                null,
                ["Use +, -, *, /, comparisons and members such as T.Zero on T", "Only call ToString on T", "Accept any type at all", "Turn T into a string"],
                0,
                "INumber<T> declares the operators and static members every number type shares, as static abstract members."),
            new QuizQuestion(
                "Why write `T.Zero` instead of `0` in generic math?",
                null,
                ["0 is an int, and an int doesn't convert to a T", "0 is slower", "T.Zero is null for some types", "There's no difference"],
                0,
                "Literals have fixed types. T.Zero is zero in whatever type T turns out to be."),
            new QuizQuestion(
                "With generic math, what is the `Average` of the `int`s 7 and 8?",
                null,
                ["7: int division drops the fraction", "7.5", "8", "It doesn't compile"],
                0,
                "Each type keeps its own rules. For ints, 15 / 2 is 7."),
            new QuizQuestion(
                "Which namespace holds `INumber<T>`?",
                null,
                ["System.Numerics", "System", "System.Math", "System.Collections.Generic"],
                0,
                "It isn't one of the implicit usings, so add using System.Numerics; (CS0246 otherwise)."),
            new QuizQuestion(
                "How can your own `Gold` type work with a `Sum` that asks for `IAdditionOperators<T, T, T>` and `IAdditiveIdentity<T, T>`?",
                null,
                ["Implement both: an operator + and a static AdditiveIdentity", "Derive Gold from int", "Add an implicit conversion to int", "It can't: only .NET's number types can"],
                0,
                "The interfaces are open to any type. Implement their static members, and generic code treats Gold like a number for adding."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.9.c1", "What is generic math?", "One method for any number type, by constraining T to interfaces such as INumber<T> from System.Numerics, so T gets operators and members like T.Zero."),
            new RecapCard("2.14.9.c2", "How do you get 0, 1 or a converted count as a T?", "T.Zero, T.One and T.CreateChecked(count), or T.CreateSaturating to clamp instead of throwing."),
            new RecapCard("2.14.9.c3", "How should you choose a generic math constraint?", "Ask for only what the code uses: IAdditionOperators<T, T, T> and IAdditiveIdentity<T, T> for a sum, INumber<T> when you need the full set."),
        ],
    };

    private static LessonContent GenericAttributes() => new()
    {
        LessonId = "2.14.10",
        Concept = """
            You've met attributes already: `[Flags]` on an enum (lesson 1.16.4), `[SetsRequiredMembers]` on a constructor (lesson 2.3.8) and `[NotNullWhen(true)]` on a parameter (lesson 2.13.8). An **attribute** is a label in square brackets, stored in the compiled program with whatever it's on. It doesn't change what the code does by itself: the compiler, .NET or your own code reads it and acts on it.

            **Your own attributes.** An attribute is a class that derives from `System.Attribute`, with `Attribute` at the end of its name:

            ```
            class BestiaryAttribute(string family) : Attribute
            {
                public string Family { get; } = family;

                public int Danger { get; set; } = 1;
            }
            ```

            When you use it, you can leave `Attribute` off: `[Bestiary("Undead", Danger = 4)]` means `BestiaryAttribute`. Arguments in brackets go to its constructor, and `Name = value` sets a public property. They must be constants, `typeof(...)` or arrays of them (**CS0182**), because they're stored in the compiled program.

            **Reading one back.** Code reads attributes while the program runs, through **reflection**: the part of .NET that lets a program look at its own types. Unit 13.5 covers it properly. For now, one call does it:

            ```
            using System.Reflection;

            var entry = wolf.GetType().GetCustomAttribute<BestiaryAttribute>();
            ```

            `entry` is the attribute, built from what was stored, or `null` if the class doesn't have one.

            **Naming a type, the old way.** An attribute often needs to name a type: a monster's loot table, its battle brain, its codex page. Before C# 11, the only way was a `Type` argument: `[Drops(typeof(BeastLoot))]`. Nothing checks it. `[Drops(typeof(string))]` compiles happily, and the mistake only shows when the game rolls the loot.

            **Generic attributes.** Since C# 11, an attribute class can be generic, and the type goes in angle brackets:

            ```
            class DropsAttribute<T> : Attribute where T : ILootTable, new()
            {
                public ILootTable Table { get; } = new T();
            }

            [Drops<BeastLoot>]
            class Wolf() : Creature("Grey wolf");
            ```

            Now the compiler checks the type like any type argument. `[Drops<string>]` is **CS0311**, because a string isn't a loot table. And thanks to `new()`, the attribute can build the table itself.

            Think of a monster's page in the bestiary. The old way is a pencil note in the margin, "loot: see the beast table". Anyone can scribble the wrong name, and nobody notices until the loot is rolled. A generic attribute is a printed form with a box that only takes real loot tables, checked by the clerk when the page is filed.

            **Reading a generic attribute.** To find one by its exact type you'd need its type argument, `GetCustomAttribute<DropsAttribute<BeastLoot>>()`, which is no help when you don't know which table a monster uses. The usual answer is a non-generic base class holding what every version shares, with the generic class deriving from it:

            ```
            abstract class DropsAttribute : Attribute
            {
                public abstract ILootTable Table { get; }
            }

            class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
            {
                public override ILootTable Table { get; } = new T();
            }
            ```

            `GetCustomAttribute<DropsAttribute>()` finds any `DropsAttribute<T>`, because it also matches classes derived from the one you ask for. The two classes can share a name because they have different numbers of type parameters (lesson 2.14.5).

            **The rules.**

            - The type argument must be a real type, known while compiling. A type parameter isn't allowed: `[Drops<T>]` inside a generic class is **CS8968**.
            - A few types can't be used: nullable reference types such as `string?`, tuples written with brackets such as `(int, int)`, and `dynamic`. The next section explains why.
            - Arguments in brackets still have to be constants: `[Drops<BeastLoot>(Chance = 70)]`.

            **Errors to know:**

            - **CS0311** (or **CS0315** for a struct): the type argument breaks the attribute's constraint.
            - **CS0616**: 'Wolf' is not an attribute class. The class in square brackets doesn't derive from `Attribute`.
            - **CS0653**: Cannot apply attribute class 'DropsAttribute' because it is abstract. The type argument is missing, so the base class was used.
            - **CS8968**: an attribute type argument cannot use type parameters.
            - **CS0182**: An attribute argument must be a constant expression, typeof expression or array creation expression of an attribute parameter type.
            """,
        UnderTheHood = """
            **What's stored.** For each attribute, the compiled program stores which constructor to call and the argument values, packed into bytes. Nothing runs when the class it's on is used. The attribute object is only made when code asks for it, and every `GetCustomAttribute` call makes a new one, running its constructor and property initialisers there and then. So `new T()` in `DropsAttribute<T>` runs each time the drops are read, not when the game starts.

            **Why only constants.** Those stored bytes can hold numbers, `true` and `false`, characters and text, enum values, types, and one-dimensional arrays of them, and nothing else. A `new Gem(...)` would have to run code while compiling, so it can't be stored: that's CS0182.

            **What a generic attribute stores.** For `[Drops<BeastLoot>]`, the stored constructor belongs to the constructed type `DropsAttribute<BeastLoot>`, so the type argument is part of the label itself, checked against the constraints like any other. In `[Drops(typeof(BeastLoot))]`, `BeastLoot` is only an argument value: a type's name written into the bytes, with nothing to check it against.

            **Why type parameters aren't allowed.** An attribute is attached to one declaration and stored once. On a generic class, `[Drops<T>]` would have to be stored as "whatever `T` turns out to be", and the format has no way to say that.

            **Why `string?` isn't allowed.** While the program runs, `string?` and `string` are the same type: the `?` is stored in a separate, hidden attribute that the nullable checker reads (lesson 2.13.3). Tuple element names and `dynamic` are recorded the same way. An attribute's type argument has nowhere to keep that extra note, so C# refuses them rather than quietly dropping them.

            **History.** Generic attributes were available as a preview in C# 10 and became a full feature in C# 11, in 2022.
            """,
        Examples =
        [
            new WorkedExample(
                "An attribute of your own",
                """
                using System.Reflection;

                Creature[] foes = [new Wolf(), new Wight(), new Rat()];
                foreach (Creature foe in foes)
                {
                    var entry = foe.GetType().GetCustomAttribute<BestiaryAttribute>();
                    Console.WriteLine(entry is null
                        ? $"{foe.Name}: no bestiary page yet"
                        : $"{foe.Name}: {entry.Family}, danger {entry.Danger}");
                }

                class BestiaryAttribute(string family) : Attribute
                {
                    public string Family { get; } = family;

                    public int Danger { get; set; } = 1;
                }

                class Creature(string name)
                {
                    public string Name { get; } = name;
                }

                [Bestiary("Beast", Danger = 2)]
                class Wolf() : Creature("Grey wolf");

                [Bestiary("Undead", Danger = 4)]
                class Wight() : Creature("Barrow wight");

                class Rat() : Creature("Cellar rat");
                """,
                """
                It prints:

                ```
                Grey wolf: Beast, danger 2
                Barrow wight: Undead, danger 4
                Cellar rat: no bestiary page yet
                ```

                - `BestiaryAttribute` derives from `Attribute`, so it can go in square brackets. `[Bestiary(...)]` leaves off the `Attribute` ending.
                - `"Beast"` goes to the constructor, and `Danger = 2` sets the property.
                - `foe.GetType()` gives the object's real class, and `GetCustomAttribute` reads that class's label, or gives null if it has none, like the rat.

                Add `[Bestiary("Vermin")]` above `Rat`. It now prints `Cellar rat: Vermin, danger 1`, using the property's starting value.
                """),
            new WorkedExample(
                "A generic attribute names the loot table",
                """
                using System.Reflection;

                Creature[] foes = [new Wolf(), new Wight(), new Rat()];
                foreach (Creature foe in foes)
                {
                    var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                    string loot = drops is null ? "nothing" : string.Join(" and ", drops.Table.Items);
                    Console.WriteLine($"The {foe.Name} drops {loot}.");
                }

                interface ILootTable
                {
                    string[] Items { get; }
                }

                class BeastLoot : ILootTable
                {
                    public string[] Items { get; } = ["a pelt", "a fang"];
                }

                class GraveLoot : ILootTable
                {
                    public string[] Items { get; } = ["bone dust"];
                }

                abstract class DropsAttribute : Attribute
                {
                    public abstract ILootTable Table { get; }
                }

                class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                {
                    public override ILootTable Table { get; } = new T();
                }

                class Creature(string name)
                {
                    public string Name { get; } = name;
                }

                [Drops<BeastLoot>]
                class Wolf() : Creature("Grey wolf");

                [Drops<GraveLoot>]
                class Wight() : Creature("Barrow wight");

                class Rat() : Creature("Cellar rat");
                """,
                """
                It prints:

                ```
                The Grey wolf drops a pelt and a fang.
                The Barrow wight drops bone dust.
                The Cellar rat drops nothing.
                ```

                - `[Drops<BeastLoot>]` names the wolf's loot table as a type argument, so the compiler checks it: it must be an `ILootTable` with a parameterless constructor.
                - `DropsAttribute<T>` builds its table with `new T()` when the attribute is read.
                - The loop asks for the non-generic `DropsAttribute`, which finds the wolf's `DropsAttribute<BeastLoot>` and the wight's `DropsAttribute<GraveLoot>` alike.

                Change `[Drops<GraveLoot>]` to `[Drops<Rat>]`. It's CS0311: a rat isn't a loot table, and the compiler says so before the game ever runs.
                """),
            new WorkedExample(
                "A brain for every monster",
                """
                using System.Reflection;

                Creature[] foes = [new Goblin(), new Ogre(), new Rat()];
                foreach (Creature foe in foes)
                {
                    IBrain brain = foe.GetType().GetCustomAttribute<BrainAttribute>()?.Create() ?? new Dull();
                    Console.WriteLine($"Badly hurt, the {foe.Name} {brain.Choose(healthPercent: 30)}.");
                }

                interface IBrain
                {
                    string Choose(int healthPercent);
                }

                class Coward : IBrain
                {
                    public string Choose(int healthPercent) => healthPercent < 50 ? "flees into the dark" : "snaps at your heels";
                }

                class Berserker : IBrain
                {
                    public string Choose(int healthPercent) => healthPercent < 50 ? "roars and swings wildly" : "charges";
                }

                class Dull : IBrain
                {
                    public string Choose(int healthPercent) => "stands there, twitching";
                }

                abstract class BrainAttribute : Attribute
                {
                    public abstract IBrain Create();
                }

                class BrainAttribute<T> : BrainAttribute where T : IBrain, new()
                {
                    public override IBrain Create() => new T();
                }

                class Creature(string name)
                {
                    public string Name { get; } = name;
                }

                [Brain<Coward>]
                class Goblin() : Creature("goblin");

                [Brain<Berserker>]
                class Ogre() : Creature("ogre");

                class Rat() : Creature("cellar rat");
                """,
                """
                It prints:

                ```
                Badly hurt, the goblin flees into the dark.
                Badly hurt, the ogre roars and swings wildly.
                Badly hurt, the cellar rat stands there, twitching.
                ```

                - Each monster's class names the brain it fights with. The battle code doesn't know any monster by name: it reads the label and asks the brain.
                - `?.Create()` only runs when there's a label, and `?? new Dull()` gives unlabelled monsters a plain brain.
                - Adding a new monster with a new brain needs no change to the battle code at all.

                Change `[Brain<Coward>]` to `[Brain<Goblin>]`. It's CS0311: a goblin isn't a brain.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                [Drops<string>]
                class Wolf() : Creature("Grey wolf");

                class DropsAttribute<T> : Attribute where T : ILootTable, new()
                {
                    public ILootTable Table { get; } = new T();
                }
                """,
                "What does the compiler say about `[Drops<string>]`?",
                ["Error CS0311: string isn't an ILootTable", "Nothing: the check happens when the loot is rolled", "Only a warning", "Error CS0616: string isn't an attribute"],
                0,
                "A generic attribute's type argument is checked against its constraints while compiling, like any other type argument."),
            new PredictQuestion(
                """
                [Drops(typeof(string))]
                class Wolf() : Creature("Grey wolf");

                class DropsAttribute(Type table) : Attribute
                {
                    public Type Table { get; } = table;
                }
                """,
                "Does this compile?",
                ["Yes: a Type argument can name any type, so nothing checks it", "No: CS0311", "No: CS0182, because typeof isn't a constant", "No: CS0616"],
                0,
                "typeof is allowed in attribute arguments, and a Type parameter accepts every type. That's the weakness generic attributes fix."),
            new PredictQuestion(
                """
                using System.Reflection;

                var drops = typeof(Rat).GetCustomAttribute<DropsAttribute>();
                Console.WriteLine(drops is null ? "Nothing" : "Loot!");

                class Rat() : Creature("Cellar rat");
                """,
                "Rat has no attributes. What does this print?",
                ["Nothing", "Loot!", "It crashes with a NullReferenceException", "Error: Rat has no DropsAttribute"],
                0,
                "GetCustomAttribute gives null when the class has no matching attribute."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Label the ghoul",
                Prompt = """
                    The ghoul should drop from the grave loot table, but it has no label, so it drops nothing. Put `[Drops<GraveLoot>]` above the `Ghoul` class. It should print:

                    ```
                    The Brown bear drops a pelt and a claw.
                    The Ghoul drops a grave ring and bone dust.
                    The Green slime drops nothing.
                    ```
                    """,
                StarterCode = """
                    using System.Reflection;

                    Creature[] foes = [new Bear(), new Ghoul(), new Slime()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                        string loot = drops is null ? "nothing" : string.Join(" and ", drops.Table.Items);
                        Console.WriteLine($"The {foe.Name} drops {loot}.");
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a claw"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a grave ring", "bone dust"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops<BeastLoot>]
                    class Bear() : Creature("Brown bear");

                    class Ghoul() : Creature("Ghoul");

                    class Slime() : Creature("Green slime");
                    """,
                ExpectedOutput = "The Brown bear drops a pelt and a claw.\nThe Ghoul drops a grave ring and bone dust.\nThe Green slime drops nothing.",
                MustContain = ["[Drops<GraveLoot>]"],
                Hint = "It goes on the line straight above class Ghoul, just like the bear's label.",
                Solution = """
                    using System.Reflection;

                    Creature[] foes = [new Bear(), new Ghoul(), new Slime()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                        string loot = drops is null ? "nothing" : string.Join(" and ", drops.Table.Items);
                        Console.WriteLine($"The {foe.Name} drops {loot}.");
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a claw"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a grave ring", "bone dust"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops<BeastLoot>]
                    class Bear() : Creature("Brown bear");

                    [Drops<GraveLoot>]
                    class Ghoul() : Creature("Ghoul");

                    class Slime() : Creature("Green slime");
                    """,
            },
            new Exercise
            {
                Id = "2.14.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Only loot tables",
                Prompt = "`[Drops<Pelt>]` is error **CS0311**: a `Pelt` is an item, not a loot table, so it breaks the attribute's constraint. The wolf's table is `BeastLoot`. Fix the label so it prints `The Grey wolf drops a pelt and a fang.`",
                StarterCode = """
                    using System.Reflection;

                    var drops = typeof(Wolf).GetCustomAttribute<DropsAttribute>();
                    Console.WriteLine($"The Grey wolf drops {string.Join(" and ", drops!.Table.Items)}.");

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    [Drops<Pelt>]
                    class Wolf
                    {
                    }

                    record Pelt(string Name);
                    """,
                ExpectedOutput = "The Grey wolf drops a pelt and a fang.",
                MustContain = ["[Drops<BeastLoot>]"],
                Hint = "The type argument must keep the promise in where T : ILootTable, new(). Which class here implements ILootTable?",
                Solution = """
                    using System.Reflection;

                    var drops = typeof(Wolf).GetCustomAttribute<DropsAttribute>();
                    Console.WriteLine($"The Grey wolf drops {string.Join(" and ", drops!.Table.Items)}.");

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    [Drops<BeastLoot>]
                    class Wolf
                    {
                    }

                    record Pelt(string Name);
                    """,
            },
            new Exercise
            {
                Id = "2.14.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Write the generic attribute",
                Prompt = """
                    The monsters are labelled `[Brain<Coward>]` and `[Brain<Berserker>]`, but the generic attribute class doesn't exist yet. Write `class BrainAttribute<T> : BrainAttribute where T : IBrain, new()`, overriding `Create()` to return a new `T`. It should print:

                    ```
                    Badly hurt, the goblin flees into the dark.
                    Badly hurt, the ogre roars and swings wildly.
                    Badly hurt, the cellar rat stands there, twitching.
                    ```
                    """,
                StarterCode = """
                    using System.Reflection;

                    Creature[] foes = [new Goblin(), new Ogre(), new Rat()];
                    foreach (Creature foe in foes)
                    {
                        IBrain brain = foe.GetType().GetCustomAttribute<BrainAttribute>()?.Create() ?? new Dull();
                        Console.WriteLine($"Badly hurt, the {foe.Name} {brain.Choose(healthPercent: 30)}.");
                    }

                    interface IBrain
                    {
                        string Choose(int healthPercent);
                    }

                    class Coward : IBrain
                    {
                        public string Choose(int healthPercent) => healthPercent < 50 ? "flees into the dark" : "snaps at your heels";
                    }

                    class Berserker : IBrain
                    {
                        public string Choose(int healthPercent) => healthPercent < 50 ? "roars and swings wildly" : "charges";
                    }

                    class Dull : IBrain
                    {
                        public string Choose(int healthPercent) => "stands there, twitching";
                    }

                    abstract class BrainAttribute : Attribute
                    {
                        public abstract IBrain Create();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Brain<Coward>]
                    class Goblin() : Creature("goblin");

                    [Brain<Berserker>]
                    class Ogre() : Creature("ogre");

                    class Rat() : Creature("cellar rat");
                    """,
                ExpectedOutput = "Badly hurt, the goblin flees into the dark.\nBadly hurt, the ogre roars and swings wildly.\nBadly hurt, the cellar rat stands there, twitching.",
                MustContain = ["class BrainAttribute<T> : BrainAttribute where T : IBrain, new()"],
                Hint = "The body is one line: public override IBrain Create() => new T();. new() in the constraint is what makes new T() legal.",
                Solution = """
                    using System.Reflection;

                    Creature[] foes = [new Goblin(), new Ogre(), new Rat()];
                    foreach (Creature foe in foes)
                    {
                        IBrain brain = foe.GetType().GetCustomAttribute<BrainAttribute>()?.Create() ?? new Dull();
                        Console.WriteLine($"Badly hurt, the {foe.Name} {brain.Choose(healthPercent: 30)}.");
                    }

                    interface IBrain
                    {
                        string Choose(int healthPercent);
                    }

                    class Coward : IBrain
                    {
                        public string Choose(int healthPercent) => healthPercent < 50 ? "flees into the dark" : "snaps at your heels";
                    }

                    class Berserker : IBrain
                    {
                        public string Choose(int healthPercent) => healthPercent < 50 ? "roars and swings wildly" : "charges";
                    }

                    class Dull : IBrain
                    {
                        public string Choose(int healthPercent) => "stands there, twitching";
                    }

                    abstract class BrainAttribute : Attribute
                    {
                        public abstract IBrain Create();
                    }

                    class BrainAttribute<T> : BrainAttribute where T : IBrain, new()
                    {
                        public override IBrain Create() => new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Brain<Coward>]
                    class Goblin() : Creature("goblin");

                    [Brain<Berserker>]
                    class Ogre() : Creature("ogre");

                    class Rat() : Creature("cellar rat");
                    """,
            },
            new Exercise
            {
                Id = "2.14.10.e4",
                Tier = ExerciseTier.Core,
                Title = "A chance as well as a table",
                Prompt = """
                    The wolf's label says `[Drops<BeastLoot>(Chance = 70)]`, but no attribute has a `Chance` property yet, so it doesn't compile. Add `public int Chance { get; set; } = 100;` to the base class, `DropsAttribute`, so every drops label has one and the reading code can see it. It should print:

                    ```
                    The Grey wolf drops a pelt and a fang, 70% of the time.
                    The Barrow wight drops bone dust, 100% of the time.
                    ```
                    """,
                StarterCode = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                        if (drops is not null)
                        {
                            Console.WriteLine($"The {foe.Name} drops {string.Join(" and ", drops.Table.Items)}, {drops.Chance}% of the time.");
                        }
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops<BeastLoot>(Chance = 70)]
                    class Wolf() : Creature("Grey wolf");

                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");
                    """,
                ExpectedOutput = "The Grey wolf drops a pelt and a fang, 70% of the time.\nThe Barrow wight drops bone dust, 100% of the time.",
                MustContain = ["public int Chance { get; set; } = 100;"],
                Hint = "A named argument in an attribute sets a public property with a setter. Declared on the base class, it's inherited by every DropsAttribute<T>, and the wight's label, which doesn't set it, keeps the 100.",
                Solution = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                        if (drops is not null)
                        {
                            Console.WriteLine($"The {foe.Name} drops {string.Join(" and ", drops.Table.Items)}, {drops.Chance}% of the time.");
                        }
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }

                        public int Chance { get; set; } = 100;
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops<BeastLoot>(Chance = 70)]
                    class Wolf() : Creature("Grey wolf");

                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");
                    """,
            },
            new Exercise
            {
                Id = "2.14.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From typeof to a type argument",
                Prompt = """
                    This is the old way: `DropsAttribute` takes a `Type`, and the reading code builds the table with `Activator.CreateInstance`. Someone labelled the wight with `typeof(Pelt)`, nothing caught it, and the program crashes when it tries to build a loot table from a pelt. Rewrite it the generic way:

                    - an abstract `DropsAttribute` with `public abstract ILootTable Table { get; }`;
                    - `class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()`, building its table with `new T()`;
                    - `[Drops<BeastLoot>]` on the wolf and `[Drops<GraveLoot>]` on the wight;
                    - reading code that uses `drops.Table` straight away, with no `typeof` and no `Activator`.

                    It should print:

                    ```
                    The Grey wolf drops a pelt and a fang.
                    The Barrow wight drops bone dust.
                    ```
                    """,
                StarterCode = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                        ILootTable table = (ILootTable)Activator.CreateInstance(drops!.Table)!;
                        Console.WriteLine($"The {foe.Name} drops {string.Join(" and ", table.Items)}.");
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    class DropsAttribute(Type table) : Attribute
                    {
                        public Type Table { get; } = table;
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops(typeof(BeastLoot))]
                    class Wolf() : Creature("Grey wolf");

                    [Drops(typeof(Pelt))]
                    class Wight() : Creature("Barrow wight");

                    record Pelt(string Name);
                    """,
                ExpectedOutput = "The Grey wolf drops a pelt and a fang.\nThe Barrow wight drops bone dust.",
                MustContain = ["class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()", "[Drops<BeastLoot>]", "[Drops<GraveLoot>]"],
                MustNotContain = ["typeof(", "Activator"],
                Hint = "Once the attribute is generic, try [Drops<Pelt>] on the wight first: the compiler now refuses it. The reading line becomes string.Join(\" and \", drops!.Table.Items), and Pelt can go.",
                Solution = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                        Console.WriteLine($"The {foe.Name} drops {string.Join(" and ", drops!.Table.Items)}.");
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops<BeastLoot>]
                    class Wolf() : Creature("Grey wolf");

                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");
                    """,
            },
            new Exercise
            {
                Id = "2.14.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Ask for the base class",
                Prompt = """
                    The reading code asks for `DropsAttribute<BeastLoot>`, so it only finds monsters that drop beast loot, and the wight's grave loot is missed. Ask for the non-generic base class, `DropsAttribute`, instead, which finds any `DropsAttribute<T>`. It should print:

                    ```
                    The Grey wolf drops a pelt and a fang.
                    The Barrow wight drops bone dust.
                    The Cellar rat drops nothing.
                    ```
                    """,
                StarterCode = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight(), new Rat()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute<BeastLoot>>();
                        string loot = drops is null ? "nothing" : string.Join(" and ", drops.Table.Items);
                        Console.WriteLine($"The {foe.Name} drops {loot}.");
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops<BeastLoot>]
                    class Wolf() : Creature("Grey wolf");

                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");

                    class Rat() : Creature("Cellar rat");
                    """,
                ExpectedOutput = "The Grey wolf drops a pelt and a fang.\nThe Barrow wight drops bone dust.\nThe Cellar rat drops nothing.",
                MustContain = ["GetCustomAttribute<DropsAttribute>()"],
                MustNotContain = ["GetCustomAttribute<DropsAttribute<"],
                Hint = "Table is declared on the base class, so the rest of the loop works unchanged with a DropsAttribute.",
                Solution = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight(), new Rat()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                        string loot = drops is null ? "nothing" : string.Join(" and ", drops.Table.Items);
                        Console.WriteLine($"The {foe.Name} drops {loot}.");
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops<BeastLoot>]
                    class Wolf() : Creature("Grey wolf");

                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");

                    class Rat() : Creature("Cellar rat");
                    """,
            },
            new Exercise
            {
                Id = "2.14.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "One reader for every label",
                Prompt = """
                    `FamilyOf` and `DropsOf` are the same line for two attribute types. Replace them with one generic method, `static T? LabelOf<T>(Creature creature) where T : Attribute`, and call it as `LabelOf<FamilyAttribute>(foe)` and `LabelOf<DropsAttribute>(foe)`. `GetCustomAttribute<T>` is generic too, and needs the same constraint. It should print:

                    ```
                    Grey wolf (Beast): a pelt and a fang
                    Barrow wight (Undead): bone dust
                    Cellar rat (unknown): nothing
                    ```
                    """,
                StarterCode = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight(), new Rat()];
                    foreach (Creature foe in foes)
                    {
                        string family = FamilyOf(foe)?.Name ?? "unknown";
                        DropsAttribute? drops = DropsOf(foe);
                        string loot = drops is null ? "nothing" : string.Join(" and ", drops.Table.Items);
                        Console.WriteLine($"{foe.Name} ({family}): {loot}");
                    }

                    static FamilyAttribute? FamilyOf(Creature creature) => creature.GetType().GetCustomAttribute<FamilyAttribute>();

                    static DropsAttribute? DropsOf(Creature creature) => creature.GetType().GetCustomAttribute<DropsAttribute>();

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    class FamilyAttribute(string name) : Attribute
                    {
                        public string Name { get; } = name;
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Family("Beast")]
                    [Drops<BeastLoot>]
                    class Wolf() : Creature("Grey wolf");

                    [Family("Undead")]
                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");

                    class Rat() : Creature("Cellar rat");
                    """,
                ExpectedOutput = "Grey wolf (Beast): a pelt and a fang\nBarrow wight (Undead): bone dust\nCellar rat (unknown): nothing",
                MustContain = ["static T? LabelOf<T>(Creature creature) where T : Attribute"],
                MustNotContain = ["FamilyOf", "DropsOf"],
                Hint = "The body is the same as before with T in place of the attribute's name: creature.GetType().GetCustomAttribute<T>(). Because T is constrained to a class, T? is a nullable reference.",
                Solution = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight(), new Rat()];
                    foreach (Creature foe in foes)
                    {
                        string family = LabelOf<FamilyAttribute>(foe)?.Name ?? "unknown";
                        DropsAttribute? drops = LabelOf<DropsAttribute>(foe);
                        string loot = drops is null ? "nothing" : string.Join(" and ", drops.Table.Items);
                        Console.WriteLine($"{foe.Name} ({family}): {loot}");
                    }

                    static T? LabelOf<T>(Creature creature) where T : Attribute => creature.GetType().GetCustomAttribute<T>();

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    class FamilyAttribute(string name) : Attribute
                    {
                        public string Name { get; } = name;
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Family("Beast")]
                    [Drops<BeastLoot>]
                    class Wolf() : Creature("Grey wolf");

                    [Family("Undead")]
                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");

                    class Rat() : Creature("Cellar rat");
                    """,
            },
            new Exercise
            {
                Id = "2.14.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bestiary page",
                Prompt = """
                    The monsters are labelled with `[Brain<...>]` and `[Drops<...>]`, but neither attribute exists yet. Write both pairs:

                    - an abstract `BrainAttribute` with `public abstract IBrain Create();`, and `BrainAttribute<T>` for any `IBrain` with a parameterless constructor;
                    - an abstract `DropsAttribute` with `public abstract ILootTable Table { get; }`, and `DropsAttribute<T>` for any `ILootTable` with a parameterless constructor.

                    Then write `static void PrintPage(Creature creature)`. It prints the name between `==` marks, then `Fights:` and the brain's `Describe()`, or `stands there, twitching` without a brain, then `Drops:` and the items joined with `, `, or `nothing` without a drops label. It should print:

                    ```
                    == Grey wolf ==
                    Fights: snaps at your heels
                    Drops: a pelt, a fang
                    == Barrow wight ==
                    Fights: claws without mercy
                    Drops: bone dust
                    == Cellar rat ==
                    Fights: stands there, twitching
                    Drops: nothing
                    ```
                    """,
                StarterCode = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight(), new Rat()];
                    foreach (Creature foe in foes)
                    {
                        PrintPage(foe);
                    }

                    interface IBrain
                    {
                        string Describe();
                    }

                    class Skulker : IBrain
                    {
                        public string Describe() => "snaps at your heels";
                    }

                    class Relentless : IBrain
                    {
                        public string Describe() => "claws without mercy";
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Brain<Skulker>]
                    [Drops<BeastLoot>]
                    class Wolf() : Creature("Grey wolf");

                    [Brain<Relentless>]
                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");

                    class Rat() : Creature("Cellar rat");
                    """,
                ExpectedOutput = "== Grey wolf ==\nFights: snaps at your heels\nDrops: a pelt, a fang\n== Barrow wight ==\nFights: claws without mercy\nDrops: bone dust\n== Cellar rat ==\nFights: stands there, twitching\nDrops: nothing",
                MustContain = ["class BrainAttribute<T> : BrainAttribute", "class DropsAttribute<T> : DropsAttribute"],
                Hint = "In PrintPage, read both labels from creature.GetType(): GetCustomAttribute<BrainAttribute>()?.Create() gives an IBrain? and GetCustomAttribute<DropsAttribute>() a DropsAttribute?. Then ?. and ?? fill in the defaults.",
                Solution = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight(), new Rat()];
                    foreach (Creature foe in foes)
                    {
                        PrintPage(foe);
                    }

                    static void PrintPage(Creature creature)
                    {
                        Type type = creature.GetType();
                        IBrain? brain = type.GetCustomAttribute<BrainAttribute>()?.Create();
                        DropsAttribute? drops = type.GetCustomAttribute<DropsAttribute>();

                        Console.WriteLine($"== {creature.Name} ==");
                        Console.WriteLine($"Fights: {brain?.Describe() ?? "stands there, twitching"}");
                        Console.WriteLine($"Drops: {(drops is null ? "nothing" : string.Join(", ", drops.Table.Items))}");
                    }

                    interface IBrain
                    {
                        string Describe();
                    }

                    class Skulker : IBrain
                    {
                        public string Describe() => "snaps at your heels";
                    }

                    class Relentless : IBrain
                    {
                        public string Describe() => "claws without mercy";
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    abstract class BrainAttribute : Attribute
                    {
                        public abstract IBrain Create();
                    }

                    class BrainAttribute<T> : BrainAttribute where T : IBrain, new()
                    {
                        public override IBrain Create() => new T();
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Brain<Skulker>]
                    [Drops<BeastLoot>]
                    class Wolf() : Creature("Grey wolf");

                    [Brain<Relentless>]
                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");

                    class Rat() : Creature("Cellar rat");
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.10.d1",
                Prompt = "The wight should drop from the grave loot table, so this should print `The Grey wolf drops a pelt and a fang.` and `The Barrow wight drops bone dust.`. The compiler says **CS0653**: Cannot apply attribute class 'DropsAttribute' because it is abstract.",
                BrokenCode = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                        Console.WriteLine($"The {foe.Name} drops {string.Join(" and ", drops!.Table.Items)}.");
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops<BeastLoot>]
                    class Wolf() : Creature("Grey wolf");

                    [Drops]
                    class Wight() : Creature("Barrow wight");
                    """,
                ExpectedOutput = "The Grey wolf drops a pelt and a fang.\nThe Barrow wight drops bone dust.",
                Hint = "Without angle brackets, [Drops] means the non-generic DropsAttribute, which is abstract. The wight's label needs its type argument.",
                Solution = """
                    using System.Reflection;

                    Creature[] foes = [new Wolf(), new Wight()];
                    foreach (Creature foe in foes)
                    {
                        var drops = foe.GetType().GetCustomAttribute<DropsAttribute>();
                        Console.WriteLine($"The {foe.Name} drops {string.Join(" and ", drops!.Table.Items)}.");
                    }

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    class GraveLoot : ILootTable
                    {
                        public string[] Items { get; } = ["bone dust"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    class Creature(string name)
                    {
                        public string Name { get; } = name;
                    }

                    [Drops<BeastLoot>]
                    class Wolf() : Creature("Grey wolf");

                    [Drops<GraveLoot>]
                    class Wight() : Creature("Barrow wight");
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.10.d2",
                Prompt = "This should print `The Grey wolf drops a pelt and a fang.`. The compiler says **CS0616**: 'DropsAttribute<BeastLoot>' is not an attribute class.",
                BrokenCode = """
                    using System.Reflection;

                    var drops = typeof(Wolf).GetCustomAttribute<DropsAttribute>();
                    Console.WriteLine($"The Grey wolf drops {string.Join(" and ", drops!.Table.Items)}.");

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> where T : ILootTable, new()
                    {
                        public ILootTable Table { get; } = new T();
                    }

                    [Drops<BeastLoot>]
                    class Wolf
                    {
                    }
                    """,
                ExpectedOutput = "The Grey wolf drops a pelt and a fang.",
                Hint = "Only classes that derive from Attribute can go in square brackets. DropsAttribute<T> should derive from the base class, and then its Table must be an override.",
                Solution = """
                    using System.Reflection;

                    var drops = typeof(Wolf).GetCustomAttribute<DropsAttribute>();
                    Console.WriteLine($"The Grey wolf drops {string.Join(" and ", drops!.Table.Items)}.");

                    interface ILootTable
                    {
                        string[] Items { get; }
                    }

                    class BeastLoot : ILootTable
                    {
                        public string[] Items { get; } = ["a pelt", "a fang"];
                    }

                    abstract class DropsAttribute : Attribute
                    {
                        public abstract ILootTable Table { get; }
                    }

                    class DropsAttribute<T> : DropsAttribute where T : ILootTable, new()
                    {
                        public override ILootTable Table { get; } = new T();
                    }

                    [Drops<BeastLoot>]
                    class Wolf
                    {
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `[Drops<BeastLoot>]` give you that `[Drops(typeof(BeastLoot))]` doesn't?",
                null,
                ["The compiler checks BeastLoot against the attribute's constraints", "It runs faster in battle", "It can be read without reflection", "Nothing: they're the same"],
                0,
                "A Type argument accepts any type at all. A type argument has to keep the attribute class's where clause."),
            new QuizQuestion(
                "Why give a generic attribute a non-generic base class?",
                null,
                ["So code can find any DropsAttribute<T> without knowing T", "Because a generic class can't derive from Attribute directly", "So the attribute can take arguments", "So it can be applied twice"],
                0,
                "GetCustomAttribute<DropsAttribute>() matches derived classes too, so it finds whichever DropsAttribute<T> is there."),
            new QuizQuestion(
                "Which of these can't be a generic attribute's type argument?",
                null,
                ["string?", "string", "BeastLoot", "int"],
                0,
                "Nullable reference types can't be used, because the ? is a note stored in a separate attribute, and a type argument here has nowhere to keep it."),
            new QuizQuestion(
                "When does the code in an attribute's constructor and property initialisers run?",
                null,
                ["When code reads the attribute, every time it's read", "When the program starts", "When an object of the labelled class is created", "Never"],
                0,
                "Only the constructor and argument values are stored. GetCustomAttribute builds a new attribute object each time it's called."),
            new QuizQuestion(
                "`[Bestiary(Lore.Beast)]`, where `Lore.Beast` is a `static readonly string`. What happens?",
                null,
                ["Error CS0182: only constants, typeof and arrays of them can be stored", "It works like a const", "Error CS0616", "It compiles, but Family is null when read"],
                0,
                "A static readonly field gets its value while the program runs. A const would work, because its value is known while compiling."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.10.c1", "What is a generic attribute?", "An attribute class with a type parameter, used as [Drops<BeastLoot>], so the compiler checks the type against its constraints. It arrived in C# 11."),
            new RecapCard("2.14.10.c2", "How do you read a generic attribute without knowing its T?", "Derive it from a non-generic base attribute and ask for that: GetCustomAttribute<DropsAttribute>() finds any DropsAttribute<T>."),
            new RecapCard("2.14.10.c3", "What can't be a generic attribute's type argument?", "A type parameter (CS8968), nullable reference types such as string?, tuples written with brackets, and dynamic."),
        ],
    };

    private static LessonContent GenericPitfalls() => new()
    {
        LessonId = "2.14.11",
        Concept = """
            Generics save a lot of copied code, but they have a few traps that catch nearly everyone once. Here are the ones that matter most, each with its symptom and its fix. You've met several in this unit; this lesson puts them side by side, so you recognise them when they bite.

            Think of a master key cut to open every door in the keep. It saves you a ring of keys, but you'd better learn which doors it doesn't quite fit before you're locked out in the rain.

            **1. `==` on a `T : class` compares references.** With `where T : class`, `a == b` compiles, but it always means "the very same object", even when `T` turns out to be a string or a record with its own `==`. Operators are chosen while compiling, and all the compiler knows about `T` is "some class". So two equal gems compare as different. **Fix:** `EqualityComparer<T>.Default.Equals(a, b)` (lesson 2.10.3), which uses the type's own idea of equal.

            **2. Each constructed type has its own statics.** A `static int _next` in `Tag<T>` keeps one count for wolves and another for wights (lesson 2.14.2), so both can hand out ID 1. **Fix:** when one value must be shared by every `T`, keep it in a non-generic class, such as `static class Ids`.

            **3. A generic overload beats a base-class one.** With `Announce(Creature creature)` and `Announce<T>(T thing)` side by side, `Announce(wolf)` calls the generic one. With `T` as `Wolf` it's an exact match, which beats converting a wolf to a creature. The rule that the non-generic one wins (lesson 2.14.3) only breaks ties. **Fix:** give them different names, or constrain the generic one so a creature can't fit it.

            **4. Checking the type inside generic code.** `if (item is Sword) ... else if (item is Shield) ...` inside a method on `T` works for the types you thought of, and silently does the wrong thing for the next one. It's a sign the method isn't really generic. **Fix:** put what the method needs into an interface, constrain `T` to it (lesson 2.14.4), and let each type answer for itself.

            **5. A `Stash<Wolf>` isn't a `Stash<Creature>`.** Classes are invariant (lesson 2.14.7), so a method with a `Stash<Creature>` parameter won't take wolves: **CS1503**. **Fix:** make the method generic, `TotalHealth<T>(Stash<T> stash) where T : Creature`, or have it take a covariant interface such as `IEnumerable<Creature>`.

            **6. Constraints don't overload.** `Describe<T>(T x) where T : Creature` and `Describe<T>(T x) where T : Item` have the same signature, because constraints aren't part of it: **CS0111**. **Fix:** different names, or plain overloads, `Describe(Creature creature)` and `Describe(Item item)`, when nothing needs the exact type back.

            **7. A struct `T` is a copy.** Passing a struct to a generic method copies it (lesson 2.9.1), so a method that changes it changes the copy, and the caller's stays as it was. **Fix:** pass it as `ref T`, or keep structs immutable and hand back a new one.

            **8. Generic when it needn't be.** A type parameter that's always filled with the same type is just noise, and so is one the method can't really work with. **Fix:** use the real type. Make code generic when a second type actually needs it.

            And from earlier lessons: `default` can't tell "nothing" from a real 0 (lesson 2.14.8), and arrays let you write a wight into a wolf array, until the program crashes (lesson 2.14.7).

            **Errors to know:**

            - **CS0111**: Type 'Herald' already defines a member called 'Describe' with the same parameter types.
            - **CS1503**: Argument 1: cannot convert from 'Stash<Wolf>' to 'Stash<Creature>'.
            - **CS0019**: Operator '==' cannot be applied to operands of type 'T' and 'T'. Without `class`, `==` isn't allowed at all; with it, it compiles but compares references.
            """,
        UnderTheHood = """
            **Why `==` can't follow the type.** Operators are static methods, chosen while compiling (lesson 2.11.1). In a generic method, the compiler only knows `T`'s constraints. With `class`, it knows `T` is a reference, so it can offer reference equality, and that's what it compiles into the method, once. The machine code shared by every reference type (lesson 2.14.1) can't swap in `string`'s or a record's `==` later. `EqualityComparer<T>.Default` works because it's an object chosen for `T` while the program runs, whose `Equals` calls the type's own.

            **Why statics split.** Static fields live with the type object (lesson 2.14.2), and `Tag<Wolf>` and `Tag<Wight>` are two type objects. Even when two reference types share machine code, that code looks up the right type's statics every time.

            **Overloads are picked before the program runs.** The compiler chooses an overload from the types it can see. For `Announce(wolf)`, inference turns the generic one into `Announce<Wolf>(Wolf)`, and then it's simply the better match. Nothing looks at the real object when the program runs. A constraint that `Wolf` can't meet takes the generic one out of the running altogether.

            **Interfaces beat type checks.** An `is Sword` test runs on every call, and the method has to be edited for every new kind of item. An interface call goes straight to the right type's code, and a new item brings its own answer.

            **Where the copy happens.** A struct argument is copied into the method's parameter, and calls through a constrained `T` act on that copy. `ref T` passes the caller's variable itself, so the call changes the original.
            """,
        Examples =
        [
            new WorkedExample(
                "Equal, but not ==",
                """
                var first = new Gem("Ember opal", 12);
                var second = new Gem("Ember opal", 12);

                Console.WriteLine($"first == second: {first == second}");
                Console.WriteLine($"Same, by ==: {SameByOperator(first, second)}");
                Console.WriteLine($"Same, by Equals: {SameByValue(first, second)}");

                static bool SameByOperator<T>(T a, T b) where T : class => a == b;

                static bool SameByValue<T>(T a, T b) => EqualityComparer<T>.Default.Equals(a, b);

                record Gem(string Name, int Power);
                """,
                """
                It prints:

                ```
                first == second: True
                Same, by ==: False
                Same, by Equals: True
                ```

                - Outside generic code, `first == second` uses the record's own `==`, which compares values.
                - Inside `SameByOperator`, the compiler only knows `T` is some class, so `==` means "the same object". They're two objects, so it's `False`.
                - `EqualityComparer<T>.Default.Equals` finds `Gem`'s own equality while the program runs, and needs no constraint at all.

                Call `SameByOperator(first, first)`. Now it's `True`: the same object twice.
                """),
            new WorkedExample(
                "One counter per type, or one for all",
                """
                var wolf = new Tag<Wolf>(new Wolf("Grey wolf"));
                var wight = new Tag<Wight>(new Wight("Barrow wight"));
                var cub = new Tag<Wolf>(new Wolf("Wolf cub"));
                Console.WriteLine($"Counted per type: {wolf.Id}, {wight.Id}, {cub.Id}");

                var wolf2 = new SharedTag<Wolf>(new Wolf("Grey wolf"));
                var wight2 = new SharedTag<Wight>(new Wight("Barrow wight"));
                var cub2 = new SharedTag<Wolf>(new Wolf("Wolf cub"));
                Console.WriteLine($"Counted for all: {wolf2.Id}, {wight2.Id}, {cub2.Id}");

                class Tag<T>(T creature)
                {
                    private static int _next;

                    public T Creature { get; } = creature;

                    public int Id { get; } = ++_next;
                }

                class SharedTag<T>(T creature)
                {
                    public T Creature { get; } = creature;

                    public int Id { get; } = Ids.Next();
                }

                static class Ids
                {
                    private static int _next;

                    public static int Next() => ++_next;
                }

                record Wolf(string Name);

                record Wight(string Name);
                """,
                """
                It prints:

                ```
                Counted per type: 1, 1, 2
                Counted for all: 1, 2, 3
                ```

                - `Tag<Wolf>` and `Tag<Wight>` each have their own `_next`, so the first wolf and the first wight are both number 1.
                - `SharedTag<T>` asks the non-generic `Ids` class instead, which has exactly one `_next` for the whole program.

                Read `Tag<Wolf>` IDs as "the wolf numbers" and they're right. The trap is only when you expected one sequence across every kind.
                """),
            new WorkedExample(
                "The generic overload wins",
                """
                var wolf = new Wolf("Grey wolf");
                var opal = new Gem("Ember opal", 40);

                Console.WriteLine(Herald.Announce(wolf));
                Console.WriteLine(Herald.Announce((Creature)wolf));
                Console.WriteLine(Crier.Announce(wolf));
                Console.WriteLine(Crier.Announce(opal));

                static class Herald
                {
                    public static string Announce(Creature creature) => $"Beware the {creature.Name}!";

                    public static string Announce<T>(T thing) => $"Behold: {thing}";
                }

                static class Crier
                {
                    public static string Announce(Creature creature) => $"Beware the {creature.Name}!";

                    public static string Announce<T>(T thing) where T : IValuable => $"Behold: {thing}";
                }

                interface IValuable
                {
                    int Price { get; }
                }

                record Creature(string Name);

                record Wolf(string Name) : Creature(Name);

                record Gem(string Name, int Price) : IValuable;
                """,
                """
                It prints:

                ```
                Behold: Wolf { Name = Grey wolf }
                Beware the Grey wolf!
                Beware the Grey wolf!
                Behold: Gem { Name = Ember opal, Price = 40 }
                ```

                - `Herald.Announce(wolf)`: the generic one becomes `Announce<Wolf>(Wolf)`, an exact match, so it beats `Announce(Creature)`.
                - With the cast, both fit exactly, and in a tie the non-generic one wins.
                - `Crier`'s generic method only takes `IValuable` things. A wolf can't meet that constraint, so the generic method drops out, and the creature version is used. A gem is valuable, so it goes to the generic one.

                Make `Wolf` implement `IValuable` too, with a `Price`. The crier now says `Behold:` for the wolf: the generic method is back in the running, and it's the exact match again.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string a = "Ayla";
                string b = new string("Ayla".ToCharArray());
                Console.WriteLine(a == b);
                Console.WriteLine(Same(a, b));

                static bool Same<T>(T x, T y) where T : class => x == y;
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "Error CS0019"],
                0,
                "string's own == compares the letters. Inside Same, == on a T : class compares references, and b is a separate string object."),
            new PredictQuestion(
                """
                Counter<int>.Add();
                Counter<int>.Add();
                Counter<string>.Add();
                Console.WriteLine($"{Counter<int>.Count} {Counter<string>.Count}");

                static class Counter<T>
                {
                    public static int Count { get; private set; }

                    public static void Add() => Count++;
                }
                """,
                "What does this print?",
                ["2 1", "3 3", "2 0", "Error: a static class can't be generic"],
                0,
                "Counter<int> and Counter<string> are separate types, each with its own Count."),
            new PredictQuestion(
                """
                var wolf = new Wolf("Grey wolf");
                Console.WriteLine(Herald.Announce(wolf));

                static class Herald
                {
                    public static string Announce(Creature creature) => "a creature";

                    public static string Announce<T>(T thing) => "a thing";
                }

                record Creature(string Name);

                record Wolf(string Name) : Creature(Name);
                """,
                "What does this print?",
                ["a thing", "a creature", "Error: the call is ambiguous", "Error CS0111"],
                0,
                "With T as Wolf, the generic method is an exact match. Converting to Creature is a worse match, so the tie-break never comes into it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.14.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Equal gems",
                Prompt = """
                    The bag holds an Ember opal, but `Has` says it doesn't: `item == target` on a `T : class` only finds the very same object. Compare with `EqualityComparer<T>.Default.Equals(item, target)` instead, and remove `where T : class`, which nothing needs any more. It should print:

                    ```
                    Bag has an Ember opal: True
                    Bag has a Frost jade: False
                    ```
                    """,
                StarterCode = """
                    Gem[] bag = [new Gem("Ash pearl", 7), new Gem("Ember opal", 12)];
                    Console.WriteLine($"Bag has an Ember opal: {Has(bag, new Gem("Ember opal", 12))}");
                    Console.WriteLine($"Bag has a Frost jade: {Has(bag, new Gem("Frost jade", 18))}");

                    static bool Has<T>(T[] items, T target) where T : class
                    {
                        foreach (T item in items)
                        {
                            if (item == target)
                            {
                                return true;
                            }
                        }

                        return false;
                    }

                    record Gem(string Name, int Power);
                    """,
                ExpectedOutput = "Bag has an Ember opal: True\nBag has a Frost jade: False",
                MustContain = ["EqualityComparer<T>.Default.Equals("],
                MustNotContain = ["item == target", "where T : class"],
                Hint = "Only the if's condition and the method's first line change. Records compare by value through Equals.",
                Solution = """
                    Gem[] bag = [new Gem("Ash pearl", 7), new Gem("Ember opal", 12)];
                    Console.WriteLine($"Bag has an Ember opal: {Has(bag, new Gem("Ember opal", 12))}");
                    Console.WriteLine($"Bag has a Frost jade: {Has(bag, new Gem("Frost jade", 18))}");

                    static bool Has<T>(T[] items, T target)
                    {
                        foreach (T item in items)
                        {
                            if (EqualityComparer<T>.Default.Equals(item, target))
                            {
                                return true;
                            }
                        }

                        return false;
                    }

                    record Gem(string Name, int Power);
                    """,
            },
            new Exercise
            {
                Id = "2.14.11.e2",
                Tier = ExerciseTier.Core,
                Title = "One counter for every kind",
                Prompt = """
                    Every tag should get the next number in one sequence, whatever kind of creature it's on. But `Tag<Wolf>` and `Tag<Wight>` each have their own `_next`, so the wight is number 1 too. Move the counter into a non-generic `static class Ids` with a `public static int Next()` method, and have `Tag<T>` take its `Id` from `Ids.Next()`. It should print:

                    ```
                    Grey wolf #1
                    Barrow wight #2
                    Ash wolf #3
                    ```
                    """,
                StarterCode = """
                    var first = new Tag<Wolf>(new Wolf("Grey wolf"));
                    var second = new Tag<Wight>(new Wight("Barrow wight"));
                    var third = new Tag<Wolf>(new Wolf("Ash wolf"));
                    Console.WriteLine(first);
                    Console.WriteLine(second);
                    Console.WriteLine(third);

                    class Tag<T>(T creature)
                    {
                        private static int _next;

                        public T Creature { get; } = creature;

                        public int Id { get; } = ++_next;

                        public override string ToString() => $"{Creature} #{Id}";
                    }

                    record Wolf(string Name)
                    {
                        public override string ToString() => Name;
                    }

                    record Wight(string Name)
                    {
                        public override string ToString() => Name;
                    }
                    """,
                ExpectedOutput = "Grey wolf #1\nBarrow wight #2\nAsh wolf #3",
                MustContain = ["static class Ids", "Ids.Next()"],
                Hint = "Ids holds the one private static int _next, and Next() returns ++_next. Tag<T> then has no static field of its own.",
                Solution = """
                    var first = new Tag<Wolf>(new Wolf("Grey wolf"));
                    var second = new Tag<Wight>(new Wight("Barrow wight"));
                    var third = new Tag<Wolf>(new Wolf("Ash wolf"));
                    Console.WriteLine(first);
                    Console.WriteLine(second);
                    Console.WriteLine(third);

                    class Tag<T>(T creature)
                    {
                        public T Creature { get; } = creature;

                        public int Id { get; } = Ids.Next();

                        public override string ToString() => $"{Creature} #{Id}";
                    }

                    static class Ids
                    {
                        private static int _next;

                        public static int Next() => ++_next;
                    }

                    record Wolf(string Name)
                    {
                        public override string ToString() => Name;
                    }

                    record Wight(string Name)
                    {
                        public override string ToString() => Name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.11.e3",
                Tier = ExerciseTier.Core,
                Title = "It's always gold",
                Prompt = "`Pouch<T>` doesn't compile: `Coins += amount` is **CS0019**, because a `T` has no `+`. Generic math (lesson 2.14.9) could fix that, but every pouch in the game holds whole gold coins, so the type parameter is just noise. Make `Pouch` an ordinary class holding an `int`. It should print `Purse: 65 gold`.",
                StarterCode = """
                    var purse = new Pouch<int>();
                    purse.Add(25);
                    purse.Add(40);
                    Console.WriteLine($"Purse: {purse.Coins} gold");

                    class Pouch<T>
                    {
                        public T Coins { get; private set; }

                        public void Add(T amount) => Coins += amount;
                    }
                    """,
                ExpectedOutput = "Purse: 65 gold",
                MustNotContain = ["<T>", "<int>"],
                Hint = "Remove <T> from the class and <int> from the new, and write int wherever T was.",
                Solution = """
                    var purse = new Pouch();
                    purse.Add(25);
                    purse.Add(40);
                    Console.WriteLine($"Purse: {purse.Coins} gold");

                    class Pouch
                    {
                        public int Coins { get; private set; }

                        public void Add(int amount) => Coins += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.11.e4",
                Tier = ExerciseTier.Core,
                Title = "Wolves are creatures, stashes aren't",
                Prompt = "`TotalHealth(den)` is error **CS1503**: Argument 1: cannot convert from 'Stash<Wolf>' to 'Stash<Creature>'. Classes are invariant. Make `TotalHealth` generic, `TotalHealth<T>(Stash<T> stash) where T : Creature`, so it takes a stash of any kind of creature. It should print `Health in the den: 72`.",
                StarterCode = """
                    var den = new Stash<Wolf>([new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 42)]);
                    Console.WriteLine($"Health in the den: {TotalHealth(den)}");

                    static int TotalHealth(Stash<Creature> stash)
                    {
                        int total = 0;
                        foreach (Creature creature in stash.Items)
                        {
                            total += creature.Health;
                        }

                        return total;
                    }

                    class Stash<T>(T[] items)
                    {
                        public T[] Items { get; } = items;
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Creature(name, health);
                    """,
                ExpectedOutput = "Health in the den: 72",
                MustContain = ["static int TotalHealth<T>(Stash<T> stash) where T : Creature"],
                Hint = "Inside, loop over T creature in stash.Items. The constraint lets you read Health from any T.",
                Solution = """
                    var den = new Stash<Wolf>([new Wolf("Grey wolf", 30), new Wolf("Ash wolf", 42)]);
                    Console.WriteLine($"Health in the den: {TotalHealth(den)}");

                    static int TotalHealth<T>(Stash<T> stash) where T : Creature
                    {
                        int total = 0;
                        foreach (T creature in stash.Items)
                        {
                            total += creature.Health;
                        }

                        return total;
                    }

                    class Stash<T>(T[] items)
                    {
                        public T[] Items { get; } = items;
                    }

                    class Creature(string name, int health)
                    {
                        public string Name { get; } = name;

                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Creature(name, health);
                    """,
            },
            new Exercise
            {
                Id = "2.14.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Let each item answer",
                Prompt = """
                    `WeightOf` checks which type it was given, and the new lantern isn't on its list, so it weighs 0. Add `interface IWeighted` with `int Weight { get; }`, make each record implement it (sword 3, shield 5, lantern 2), and make `WeightOf` read the weight through a constraint, `where T : IWeighted`, with no type checks. It should print:

                    ```
                    Ember blade: 3 kg
                    Oak buckler: 5 kg
                    Storm lantern: 2 kg
                    ```
                    """,
                StarterCode = """
                    Sword sword = new("Ember blade");
                    Shield shield = new("Oak buckler");
                    Lantern lantern = new("Storm lantern");
                    Console.WriteLine($"{sword.Name}: {WeightOf(sword)} kg");
                    Console.WriteLine($"{shield.Name}: {WeightOf(shield)} kg");
                    Console.WriteLine($"{lantern.Name}: {WeightOf(lantern)} kg");

                    static int WeightOf<T>(T item)
                    {
                        if (item is Sword)
                        {
                            return 3;
                        }

                        if (item is Shield)
                        {
                            return 5;
                        }

                        return 0;
                    }

                    record Sword(string Name);

                    record Shield(string Name);

                    record Lantern(string Name);
                    """,
                ExpectedOutput = "Ember blade: 3 kg\nOak buckler: 5 kg\nStorm lantern: 2 kg",
                MustContain = ["interface IWeighted", "where T : IWeighted"],
                MustNotContain = ["is Sword", "is Shield"],
                Hint = "record Sword(string Name) : IWeighted gets a body with public int Weight => 3;. Then WeightOf is one line: item.Weight.",
                Solution = """
                    Sword sword = new("Ember blade");
                    Shield shield = new("Oak buckler");
                    Lantern lantern = new("Storm lantern");
                    Console.WriteLine($"{sword.Name}: {WeightOf(sword)} kg");
                    Console.WriteLine($"{shield.Name}: {WeightOf(shield)} kg");
                    Console.WriteLine($"{lantern.Name}: {WeightOf(lantern)} kg");

                    static int WeightOf<T>(T item) where T : IWeighted => item.Weight;

                    interface IWeighted
                    {
                        int Weight { get; }
                    }

                    record Sword(string Name) : IWeighted
                    {
                        public int Weight => 3;
                    }

                    record Shield(string Name) : IWeighted
                    {
                        public int Weight => 5;
                    }

                    record Lantern(string Name) : IWeighted
                    {
                        public int Weight => 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Constraints don't overload",
                Prompt = """
                    The two `Describe` methods are error **CS0111**: Type 'Herald' already defines a member called 'Describe' with the same parameter types. Constraints aren't part of a method's signature. Neither method gives back a `T`, so neither needs to be generic: make them ordinary overloads, `Describe(Creature creature)` and `Describe(Item item)`. It should print:

                    ```
                    Grey wolf, 30 health
                    Ember opal, worth 40 gold
                    ```
                    """,
                StarterCode = """
                    Console.WriteLine(Herald.Describe(new Wolf("Grey wolf", 30)));
                    Console.WriteLine(Herald.Describe(new Gem("Ember opal", 40)));

                    static class Herald
                    {
                        public static string Describe<T>(T creature) where T : Creature => $"{creature.Name}, {creature.Health} health";

                        public static string Describe<T>(T item) where T : Item => $"{item.Name}, worth {item.Price} gold";
                    }

                    record Creature(string Name, int Health);

                    record Wolf(string Name, int Health) : Creature(Name, Health);

                    record Item(string Name, int Price);

                    record Gem(string Name, int Price) : Item(Name, Price);
                    """,
                ExpectedOutput = "Grey wolf, 30 health\nEmber opal, worth 40 gold",
                MustContain = ["Describe(Creature creature)", "Describe(Item item)"],
                Hint = "Remove <T> and the where clause from each, and use the base type as the parameter type. Overloads that differ by parameter type are fine.",
                Solution = """
                    Console.WriteLine(Herald.Describe(new Wolf("Grey wolf", 30)));
                    Console.WriteLine(Herald.Describe(new Gem("Ember opal", 40)));

                    static class Herald
                    {
                        public static string Describe(Creature creature) => $"{creature.Name}, {creature.Health} health";

                        public static string Describe(Item item) => $"{item.Name}, worth {item.Price} gold";
                    }

                    record Creature(string Name, int Health);

                    record Wolf(string Name, int Health) : Creature(Name, Health);

                    record Item(string Name, int Price);

                    record Gem(string Name, int Price) : Item(Name, Price);
                    """,
            },
            new Exercise
            {
                Id = "2.14.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The generic one wins",
                Prompt = """
                    The herald should warn about creatures and praise treasure, but for the wolf it prints `Behold: Wolf { Name = Grey wolf }`: the generic `Announce<T>` is an exact match for a `Wolf`, so it beats `Announce(Creature)`. Constrain the generic method to `IValuable`, so a wolf can't fit it. It should print:

                    ```
                    Beware the Grey wolf!
                    Behold: Ember opal, 40 gold
                    ```
                    """,
                StarterCode = """
                    var wolf = new Wolf("Grey wolf");
                    var opal = new Gem("Ember opal", 40);
                    Console.WriteLine(Herald.Announce(wolf));
                    Console.WriteLine(Herald.Announce(opal));

                    static class Herald
                    {
                        public static string Announce(Creature creature) => $"Beware the {creature.Name}!";

                        public static string Announce<T>(T thing) => $"Behold: {thing}";
                    }

                    interface IValuable
                    {
                        int Price { get; }
                    }

                    record Creature(string Name);

                    record Wolf(string Name) : Creature(Name);

                    record Gem(string Name, int Price) : IValuable
                    {
                        public override string ToString() => $"{Name}, {Price} gold";
                    }
                    """,
                ExpectedOutput = "Beware the Grey wolf!\nBehold: Ember opal, 40 gold",
                MustContain = ["where T : IValuable"],
                Hint = "When a generic method's type arguments break its constraints, it's left out of the choice altogether, and the creature version is the only one that fits.",
                Solution = """
                    var wolf = new Wolf("Grey wolf");
                    var opal = new Gem("Ember opal", 40);
                    Console.WriteLine(Herald.Announce(wolf));
                    Console.WriteLine(Herald.Announce(opal));

                    static class Herald
                    {
                        public static string Announce(Creature creature) => $"Beware the {creature.Name}!";

                        public static string Announce<T>(T thing) where T : IValuable => $"Behold: {thing}";
                    }

                    interface IValuable
                    {
                        int Price { get; }
                    }

                    record Creature(string Name);

                    record Wolf(string Name) : Creature(Name);

                    record Gem(string Name, int Price) : IValuable
                    {
                        public override string ToString() => $"{Name}, {Price} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.14.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Pitfall hunt",
                Prompt = """
                    This satchel code has three of this lesson's pitfalls. Fix them all:

                    1. `Contains` says a healing draught isn't there, because `==` on a `T : class` only finds the very same object.
                    2. `WeightOf` won't take a satchel of potions or of tools (**CS1503**). Make it generic, for any `T` that is an `Item`.
                    3. Every `Put` should count towards one total for all satchels, but `Carried` is a static in `Satchel<T>`, so each kind keeps its own. Move it to `static class Satchels`, with `public static int Carried { get; private set; }` and `public static void CountOne() => Carried++;`, and call `Satchels.CountOne()` from `Put`.

                    It should print:

                    ```
                    Has a healing draught: True
                    Potion weight: 2
                    Tool weight: 3
                    Items in all satchels: 3
                    ```
                    """,
                StarterCode = """
                    var potions = new Satchel<Potion>();
                    potions.Put(new Potion("Healing draught", 1));
                    potions.Put(new Potion("Antidote", 1));

                    var tools = new Satchel<Tool>();
                    tools.Put(new Tool("Rope", 3));

                    Console.WriteLine($"Has a healing draught: {potions.Contains(new Potion("Healing draught", 1))}");
                    Console.WriteLine($"Potion weight: {WeightOf(potions)}");
                    Console.WriteLine($"Tool weight: {WeightOf(tools)}");
                    Console.WriteLine($"Items in all satchels: {Satchels.Carried}");

                    static int WeightOf(Satchel<Item> satchel)
                    {
                        int total = 0;
                        foreach (Item item in satchel.Items())
                        {
                            total += item.Weight;
                        }

                        return total;
                    }

                    class Satchel<T> where T : class
                    {
                        private readonly T[] _items = new T[8];
                        private int _count;

                        public static int Carried { get; private set; }

                        public void Put(T item)
                        {
                            _items[_count] = item;
                            _count++;
                            Carried++;
                        }

                        public bool Contains(T item)
                        {
                            for (int i = 0; i < _count; i++)
                            {
                                if (_items[i] == item)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public T[] Items() => _items[.._count];
                    }

                    record Item(string Name, int Weight);

                    record Potion(string Name, int Weight) : Item(Name, Weight);

                    record Tool(string Name, int Weight) : Item(Name, Weight);
                    """,
                ExpectedOutput = "Has a healing draught: True\nPotion weight: 2\nTool weight: 3\nItems in all satchels: 3",
                MustContain = ["EqualityComparer<T>.Default.Equals(", "static class Satchels", "where T : Item"],
                MustNotContain = ["_items[i] == item"],
                Hint = "Contains compares with EqualityComparer<T>.Default.Equals(_items[i], item). WeightOf<T>(Satchel<T> satchel) where T : Item loops over T item. Satchel<T> then needs no static and no where clause at all.",
                Solution = """
                    var potions = new Satchel<Potion>();
                    potions.Put(new Potion("Healing draught", 1));
                    potions.Put(new Potion("Antidote", 1));

                    var tools = new Satchel<Tool>();
                    tools.Put(new Tool("Rope", 3));

                    Console.WriteLine($"Has a healing draught: {potions.Contains(new Potion("Healing draught", 1))}");
                    Console.WriteLine($"Potion weight: {WeightOf(potions)}");
                    Console.WriteLine($"Tool weight: {WeightOf(tools)}");
                    Console.WriteLine($"Items in all satchels: {Satchels.Carried}");

                    static int WeightOf<T>(Satchel<T> satchel) where T : Item
                    {
                        int total = 0;
                        foreach (T item in satchel.Items())
                        {
                            total += item.Weight;
                        }

                        return total;
                    }

                    static class Satchels
                    {
                        public static int Carried { get; private set; }

                        public static void CountOne() => Carried++;
                    }

                    class Satchel<T>
                    {
                        private readonly T[] _items = new T[8];
                        private int _count;

                        public void Put(T item)
                        {
                            _items[_count] = item;
                            _count++;
                            Satchels.CountOne();
                        }

                        public bool Contains(T item)
                        {
                            for (int i = 0; i < _count; i++)
                            {
                                if (EqualityComparer<T>.Default.Equals(_items[i], item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public T[] Items() => _items[.._count];
                    }

                    record Item(string Name, int Weight);

                    record Potion(string Name, int Weight) : Item(Name, Weight);

                    record Tool(string Name, int Weight) : Item(Name, Weight);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.14.11.d1",
                Prompt = "The drowned bell quest is on the board, so this should print `Found at position 2.`. It compiles, but prints `Not on the board.`.",
                BrokenCode = """
                    Quest[] board = [new Quest("Z01-Q003", "Wolves at the mill"), new Quest("Z01-Q007", "The drowned bell")];
                    int index = Find(board, new Quest("Z01-Q007", "The drowned bell"));
                    Console.WriteLine(index < 0 ? "Not on the board." : $"Found at position {index + 1}.");

                    static int Find<T>(T[] items, T target) where T : class
                    {
                        for (int i = 0; i < items.Length; i++)
                        {
                            if (items[i] == target)
                            {
                                return i;
                            }
                        }

                        return -1;
                    }

                    record Quest(string Id, string Title);
                    """,
                ExpectedOutput = "Found at position 2.",
                Hint = "The quest you're looking for is a new object with the same values. Inside Find, == on a T : class only asks whether two references point at the same object.",
                Solution = """
                    Quest[] board = [new Quest("Z01-Q003", "Wolves at the mill"), new Quest("Z01-Q007", "The drowned bell")];
                    int index = Find(board, new Quest("Z01-Q007", "The drowned bell"));
                    Console.WriteLine(index < 0 ? "Not on the board." : $"Found at position {index + 1}.");

                    static int Find<T>(T[] items, T target)
                    {
                        for (int i = 0; i < items.Length; i++)
                        {
                            if (EqualityComparer<T>.Default.Equals(items[i], target))
                            {
                                return i;
                            }
                        }

                        return -1;
                    }

                    record Quest(string Id, string Title);
                    """,
            },
            new DebugDrill
            {
                Id = "2.14.11.d2",
                Prompt = "Wren should be healed by 15, so this should print `Wren: 35 health`. It compiles, but prints `Wren: 20 health`.",
                BrokenCode = """
                    var scout = new Unit("Wren", 20);
                    Heal(scout, 15);
                    Console.WriteLine($"{scout.Name}: {scout.Health} health");

                    static void Heal<T>(T unit, int amount) where T : IHealable => unit.Heal(amount);

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    struct Unit(string name, int health) : IHealable
                    {
                        public string Name { get; } = name;

                        public int Health { get; private set; } = health;

                        public void Heal(int amount) => Health += amount;
                    }
                    """,
                ExpectedOutput = "Wren: 35 health",
                Hint = "Unit is a struct, so Heal gets a copy, heals the copy, and throws it away. Pass the caller's variable itself with ref, in the method and in the call.",
                Solution = """
                    var scout = new Unit("Wren", 20);
                    Heal(ref scout, 15);
                    Console.WriteLine($"{scout.Name}: {scout.Health} health");

                    static void Heal<T>(ref T unit, int amount) where T : IHealable => unit.Heal(amount);

                    interface IHealable
                    {
                        void Heal(int amount);
                    }

                    struct Unit(string name, int health) : IHealable
                    {
                        public string Name { get; } = name;

                        public int Health { get; private set; } = health;

                        public void Heal(int amount) => Health += amount;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In `static bool Same<T>(T a, T b) where T : class => a == b;`, what does `==` compare?",
                null,
                ["Whether a and b are the very same object, whatever T is", "Their values, using T's own ==", "Their hash codes", "Their ToString text"],
                0,
                "The operator is chosen while compiling, when all the compiler knows is that T is a class. Use EqualityComparer<T>.Default.Equals for values."),
            new QuizQuestion(
                "A generic class has `private static int _count;`. How many counts are there?",
                null,
                ["One for each constructed type, such as Tag<Wolf> and Tag<Wight>", "One in total", "One per object", "None until the class is sealed"],
                0,
                "Statics belong to each constructed type. Keep a shared value in a non-generic class."),
            new QuizQuestion(
                "Why does `Announce(wolf)` pick `Announce<T>(T thing)` over `Announce(Creature creature)`?",
                null,
                ["With T as Wolf it's an exact match, which beats converting to Creature", "Generic methods always win", "Because it's declared second", "It doesn't: the non-generic one always wins"],
                0,
                "Non-generic only wins a tie. A conversion makes the Creature version a worse match."),
            new QuizQuestion(
                "In a generic method you catch yourself writing `if (item is Sword) ... else if (item is Shield) ...`. What's the better design?",
                null,
                ["An interface each type implements, with T constrained to it", "More else if branches for the new types", "Casting to object first", "Making the method return object"],
                0,
                "Let each type answer for itself, and the method works for types it has never heard of."),
            new QuizQuestion(
                "Two generic methods differ only in their constraints. What happens?",
                null,
                ["CS0111: constraints aren't part of the signature", "The compiler picks one by its constraint", "Only the first one is used", "It works like any overload"],
                0,
                "Give them different names, or use ordinary overloads on the base types."),
        ],
        RecapCards =
        [
            new RecapCard("2.14.11.c1", "Why is == risky in generic code?", "With where T : class it compiles but compares references, ignoring a type's own ==. Use EqualityComparer<T>.Default.Equals."),
            new RecapCard("2.14.11.c2", "Where should a counter shared by every T live?", "In a non-generic class. Statics in a generic class are separate for each constructed type."),
            new RecapCard("2.14.11.c3", "What are signs a method shouldn't be generic, or needs an interface?", "It checks which type T is, or every caller uses the same type."),
            new RecapCard("2.14.11.c4", "How do you change a struct passed to a generic method?", "Pass it as ref T. Otherwise the method changes its own copy."),
        ],
    };
}
