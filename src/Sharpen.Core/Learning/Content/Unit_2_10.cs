namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.10, Equality and comparison: deciding what equal means for your own types, putting them in order, and describing them as text.</summary>
internal static class Unit_2_10
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ReferenceVsValueEquality(),
        OverridingEqualsAndGetHashCode(),
        IEquatableOfT(),
        EqualityOperators(),
        IComparableOfT(),
        OverridingToString(),
        WhyHashCodesMatter(),
    ];

    private static LessonContent ReferenceVsValueEquality() => new()
    {
        LessonId = "2.10.1",
        Concept = """
            "Is this the same as that?" sounds like one question, but in C# it's two. **Identity** asks whether two variables lead to one object. **Equality** asks whether two things hold the same values. Unit 2.9 showed how records and structs answer. This unit teaches you to decide the answer for your own types, and to build it: equality in lessons 2.10.2 to 2.10.4, order in 2.10.5, text in 2.10.6, and the hash codes behind fast lookups in 2.10.7.

            Picture the party's map. If everyone shares one map, a mark the scout draws shows up for everyone: one object, reached through several references. If the cartographer copies it for you, the two maps are equal, line for line, but they're two maps. Draw on yours, and the other stays clean.

            **Four ways to ask.** Each tool answers a slightly different question:

            - `object.ReferenceEquals(a, b)` asks "one object?" Always, for every type. No type can change what it means.
            - `a.Equals(b)` asks "equal, as far as this type is concerned?" It's virtual (lesson 2.6.4), so the object's real type decides.
            - `object.Equals(a, b)` asks the same, but safely when either side might be **null**: two nulls are equal, a null and an object aren't, and otherwise it calls `a.Equals(b)`.
            - `a == b` is an operator. The compiler picks which `==` from the types of the variables, before the program runs.

            **What each kind of type does by default:**

            - **Classes**: `==` and `Equals` both mean identity. This is **reference equality**.
            - **Plain structs**: `Equals` compares the fields; there's no `==` (**CS0019**).
            - **Records and record structs**: `==` and `Equals` compare the values. This is **value equality**.
            - **Strings**: `==` and `Equals` compare the text, character by character, even though strings are objects.
            - **Numbers, `bool`, `char`, enums and tuples**: compare by value. Tuples compare element by element (lesson 1.16.5).
            - **Arrays**: compare by reference. Two arrays with the same elements are still two arrays.
            - **Boxed values** in `object` variables: `==` compares the boxes, `Equals` the values inside (lesson 2.9.10).

            **Equal is a decision.** For your own types, you decide what equal means, and lesson 2.9.11 gave the test: if two with the same values would be interchangeable, it's a value, and it should have value equality. A hero, a companion or a wolf in a fight has an identity, so leave it with reference equality. Some types sit in between. A quest loaded twice from a save file is two objects, but with one ID, `Z04-Q012`, they're the same quest. Lesson 2.10.2 shows how to let the ID decide.

            **One-off comparisons.** Sometimes one piece of code needs its own idea of equal, such as typed commands that should match whatever their case. Don't change the type for that. Compare what that code cares about: `string.Equals(typed, "rest", StringComparison.OrdinalIgnoreCase)` (lesson 1.9.7), or one property, such as `foe.Name == bounty.Name`.

            **Errors and traps:**

            - **NullReferenceException** from `a.Equals(b)` when `a` is null: there's no object to ask. Use `object.Equals(a, b)`.
            - **CS0019**: Operator '==' cannot be applied to operands of type 'Spot' and 'Spot', on a plain struct.
            - Two arrays, or two objects of a class, with the same contents are never `==`. There's no warning: you have to know.
            """,
        UnderTheHood = """
            **ReferenceEquals.** `object.ReferenceEquals(a, b)` is a static method, so no type can override it. It compares the two references: the same address on the heap means the same object. The JIT turns it into a single comparison of two numbers. With value types it's no use: each argument is boxed into a new object first, so two values never count as one object.

            **The static Equals.** `object.Equals(a, b)` is short. In C#, it does this:

            ```
            public static bool Equals(object? objA, object? objB)
            {
                if (objA == objB)
                {
                    return true;
                }

                if (objA == null || objB == null)
                {
                    return false;
                }

                return objA.Equals(objB);
            }
            ```

            Both parameters are `object`, so the `==` inside compares references. One object is always equal to itself, so that's a quick yes. Then null is dealt with, and only then is the virtual `Equals` called, on an object that's certainly there.

            **The virtual Equals.** `object`'s own `Equals(object?)` compares references, so a class that doesn't override it keeps identity. `ValueType` overrides it for structs, to compare fields (lesson 2.9.8). `string` overrides it to compare characters, and also declares its own `==` that does the same, which is why strings feel like values. A record's compiler-written `Equals` compares the type and every field.

            **Arrays.** `Array` doesn't override `Equals`, so arrays keep identity. That's deliberate: an array can change, and two arrays that are equal now might not be after the next assignment.

            **Tuples.** `==` on tuples isn't a method call at all. The compiler writes out one comparison per element and joins them with `&&`.
            """,
        Examples =
        [
            new WorkedExample(
                "Four ways to ask",
                """
                var ayla = new Companion("Ayla", 5);
                var twin = new Companion("Ayla", 5);
                var leader = ayla;

                Console.WriteLine($"ayla == twin: {ayla == twin}");
                Console.WriteLine($"ayla.Equals(twin): {ayla.Equals(twin)}");
                Console.WriteLine($"ReferenceEquals(ayla, leader): {object.ReferenceEquals(ayla, leader)}");

                var purse = new Coins(3, 20);
                var reward = new Coins(3, 20);
                Console.WriteLine($"purse == reward: {purse == reward}");
                Console.WriteLine($"ReferenceEquals(purse, reward): {object.ReferenceEquals(purse, reward)}");

                class Companion(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;
                }

                record Coins(int Gold, int Silver);
                """,
                """
                It prints:

                ```
                ayla == twin: False
                ayla.Equals(twin): False
                ReferenceEquals(ayla, leader): True
                purse == reward: True
                ReferenceEquals(purse, reward): False
                ```

                - `Companion` is a class, so `==` and `Equals` both ask "the same object?" The twin has the same name and level, but she's a different companion.
                - `var leader = ayla;` copies the reference, so `leader` and `ayla` lead to one object.
                - `Coins` is a record, so `==` compares the values: 3 gold 20 silver is 3 gold 20 silver.
                - The two purses are still two objects, and `ReferenceEquals` says so.

                Try changing `class Companion` to `record Companion` and keeping the body. The first two lines become `True`.
                """),
            new WorkedExample(
                "Safe when something's missing",
                """
                Item? equipped = null;
                var wanted = new Item("Ember blade", 12);
                Console.WriteLine($"Holding the blade? {object.Equals(equipped, wanted)}");

                equipped = new Item("Ember blade", 12);
                Console.WriteLine($"Holding the blade? {object.Equals(equipped, wanted)}");

                Item? leftHand = null;
                Item? rightHand = null;
                Console.WriteLine($"Both hands empty alike? {object.Equals(leftHand, rightHand)}");

                record Item(string Name, int Damage);
                """,
                """
                It prints `Holding the blade? False`, `Holding the blade? True` and `Both hands empty alike? True`.

                - At first `equipped` is null. `object.Equals` sees that one side is null and the other isn't, and says false without calling anything.
                - Once the hero holds a blade, `object.Equals` calls the record's `Equals`, which compares the values.
                - Two nulls count as equal: both hands hold the same nothing.

                Try replacing the first test with `equipped.Equals(wanted)`. The compiler warns **CS8602**: Dereference of a possibly null reference, and the program crashes with `NullReferenceException`, because there's no object to call `Equals` on.
                """),
            new WorkedExample(
                "Each kind has its own default",
                """
                string[] packA = ["rope", "torch"];
                string[] packB = ["rope", "torch"];
                Console.WriteLine($"Arrays: {packA == packB}");

                (int X, int Y) camp = (4, 2);
                (int X, int Y) shrine = (4, 2);
                Console.WriteLine($"Tuples: {camp == shrine}");

                string first = "Ash";
                string town = first + "ford";
                Console.WriteLine($"Strings: {town == "Ashford"}, one object: {object.ReferenceEquals(town, "Ashford")}");

                object boxA = 7;
                object boxB = 7;
                Console.WriteLine($"Boxes: == {boxA == boxB}, Equals {boxA.Equals(boxB)}");
                """,
                """
                It prints:

                ```
                Arrays: False
                Tuples: True
                Strings: True, one object: False
                Boxes: == False, Equals True
                ```

                - Two arrays with the same items are two arrays, and arrays compare by reference.
                - Tuples compare element by element: 4 with 4, 2 with 2.
                - `town` is built while the program runs, so it's a new string object, not the `"Ashford"` written in the code. `==` compares the text anyway, which is what you want from strings.
                - Each `object` line boxes its own 7. `==` on `object` compares the boxes; `Equals` is virtual, so it compares the numbers inside.

                Try making the packs equal by assigning `packB = packA;` before the first print. Now both variables lead to one array, and the line says `True`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Companion? missing = null;
                var bram = new Companion("Bram");
                Console.WriteLine(object.Equals(missing, bram));
                Console.WriteLine(object.Equals(missing, null));

                record Companion(string Name);
                """,
                "What does this print?",
                ["False, then True", "False, then False", "It crashes with NullReferenceException", "True, then True"],
                0,
                "object.Equals checks for null before calling anything. One null and one companion: false. Two nulls: true."),
            new PredictQuestion(
                """
                int[] keyA = [3, 1, 4];
                int[] keyB = [3, 1, 4];
                var codeA = (3, 1, 4);
                var codeB = (3, 1, 4);
                Console.WriteLine($"{keyA == keyB} {codeA == codeB}");
                """,
                "What does this print?",
                ["False True", "True True", "False False", "True False"],
                0,
                "Arrays compare by reference, and these are two arrays. Tuples compare element by element, and every element matches."),
            new PredictQuestion(
                """
                var wolf = new Foe("Grey wolf", 40);
                var other = new Foe("Grey wolf", 40);
                Console.WriteLine(wolf.Equals(other));
                Console.WriteLine(object.ReferenceEquals(wolf, wolf));

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                "What does this print?",
                ["False, then True", "True, then True", "True, then False", "False, then False"],
                0,
                "Foe is a class without its own Equals, so Equals asks whether they're one object. They aren't. Every object is itself, so ReferenceEquals(wolf, wolf) is true."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.1.e1",
                Tier = ExerciseTier.Core,
                Title = "The very same hero",
                Prompt = """
                    `leader` was picked from the party, and `lookalike` is a stranger with the same name and level. Use `object.ReferenceEquals` to print whether each one is the very hero in `party[1]`. It should print:

                    ```
                    Leader is party[1]: True
                    Lookalike is party[1]: False
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Ayla", 5), new Hero("Bram", 3)];
                    Hero leader = party[1];
                    Hero lookalike = new Hero("Bram", 3);

                    // Print whether leader and lookalike are the very hero in party[1].

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
                ExpectedOutput = "Leader is party[1]: True\nLookalike is party[1]: False",
                MustContain = ["object.ReferenceEquals(leader, party[1])", "object.ReferenceEquals(lookalike, party[1])"],
                MustNotContain = ["True\"", "False\""],
                Hint = "Put each test inside an interpolation: $\"Leader is party[1]: {object.ReferenceEquals(leader, party[1])}\". The statements go above the class.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 5), new Hero("Bram", 3)];
                    Hero leader = party[1];
                    Hero lookalike = new Hero("Bram", 3);

                    Console.WriteLine($"Leader is party[1]: {object.ReferenceEquals(leader, party[1])}");
                    Console.WriteLine($"Lookalike is party[1]: {object.ReferenceEquals(lookalike, party[1])}");

                    class Hero(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Empty-handed",
                Prompt = """
                    The hero's off hand is empty, so `offHand` is null, and this crashes with **NullReferenceException**: there's no object to call `Equals` on. Replace all three `.Equals` calls with `object.Equals(..., ...)`, which deals with null. It should print:

                    ```
                    Main hand holds the shield: False
                    Off hand holds the shield: False
                    Main hand holds the sword: True
                    ```
                    """,
                StarterCode = """
                    Item? mainHand = new Item("Iron sword", 10);
                    Item? offHand = null;
                    var shield = new Item("Oak shield", 6);
                    var sword = new Item("Iron sword", 10);

                    Console.WriteLine($"Main hand holds the shield: {mainHand.Equals(shield)}");
                    Console.WriteLine($"Off hand holds the shield: {offHand.Equals(shield)}");
                    Console.WriteLine($"Main hand holds the sword: {mainHand.Equals(sword)}");

                    record Item(string Name, int Price);
                    """,
                ExpectedOutput = "Main hand holds the shield: False\nOff hand holds the shield: False\nMain hand holds the sword: True",
                MustContain = ["object.Equals(offHand, shield)"],
                MustNotContain = ["Hand.Equals("],
                Hint = "object.Equals(offHand, shield) takes both sides as arguments. It returns false when only one of them is null, and calls Equals otherwise.",
                Solution = """
                    Item? mainHand = new Item("Iron sword", 10);
                    Item? offHand = null;
                    var shield = new Item("Oak shield", 6);
                    var sword = new Item("Iron sword", 10);

                    Console.WriteLine($"Main hand holds the shield: {object.Equals(mainHand, shield)}");
                    Console.WriteLine($"Off hand holds the shield: {object.Equals(offHand, shield)}");
                    Console.WriteLine($"Main hand holds the sword: {object.Equals(mainHand, sword)}");

                    record Item(string Name, int Price);
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Whatever the case",
                Prompt = "Players type commands in any case. For the input `REST`, this should print `What will you do?` and then `You rest by the fire.`, but `==` compares the text exactly, so it says `Unknown command.` Compare with `string.Equals(command, \"rest\", StringComparison.OrdinalIgnoreCase)` instead.",
                StarterCode = """
                    Console.WriteLine("What will you do?");
                    string command = Console.ReadLine() ?? "";

                    if (command == "rest")
                    {
                        Console.WriteLine("You rest by the fire.");
                    }
                    else
                    {
                        Console.WriteLine("Unknown command.");
                    }
                    """,
                ExpectedOutput = "What will you do?\nYou rest by the fire.",
                Input = ["REST"],
                MustContain = ["StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["command == \"rest\""],
                Hint = "This is a one-off idea of equal, for this one place in the code, so it belongs in the comparison, not in the string type.",
                Solution = """
                    Console.WriteLine("What will you do?");
                    string command = Console.ReadLine() ?? "";

                    if (string.Equals(command, "rest", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("You rest by the fire.");
                    }
                    else
                    {
                        Console.WriteLine("Unknown command.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Same gear, two packs",
                Prompt = """
                    Your pack and your companion's hold the same gear, but `SamePack` uses `==`, which asks whether two arrays are one array. Finish `SamePack` so it compares the arrays element by element: different lengths mean false, then any slot that differs means false, and otherwise true. It should print:

                    ```
                    Yours matches: True
                    Theirs matches: False
                    ```
                    """,
                StarterCode = """
                    string[] mine = ["rope", "torch", "bread"];
                    string[] yours = ["rope", "torch", "bread"];
                    string[] theirs = ["rope", "lamp", "bread"];

                    Console.WriteLine($"Yours matches: {SamePack(mine, yours)}");
                    Console.WriteLine($"Theirs matches: {SamePack(mine, theirs)}");

                    static bool SamePack(string[] first, string[] second)
                    {
                        return first == second;
                    }
                    """,
                ExpectedOutput = "Yours matches: True\nTheirs matches: False",
                MustNotContain = ["first == second"],
                Hint = "Check first.Length != second.Length, then loop over the indexes and return false at the first slot where first[i] != second[i]. Strings compare by their text, so != on two strings is what you want.",
                Solution = """
                    string[] mine = ["rope", "torch", "bread"];
                    string[] yours = ["rope", "torch", "bread"];
                    string[] theirs = ["rope", "lamp", "bread"];

                    Console.WriteLine($"Yours matches: {SamePack(mine, yours)}");
                    Console.WriteLine($"Theirs matches: {SamePack(mine, theirs)}");

                    static bool SamePack(string[] first, string[] second)
                    {
                        if (first.Length != second.Length)
                        {
                            return false;
                        }

                        for (int i = 0; i < first.Length; i++)
                        {
                            if (first[i] != second[i])
                            {
                                return false;
                            }
                        }

                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Read it like the compiler",
                Prompt = """
                    Without running it, work out what this prints, and print the same line.

                    ```
                    var a = new Rune("fire");
                    var b = new Rune("fire");
                    object boxA = 3;
                    object boxB = 3;
                    string[] runesA = ["fire"];
                    string[] runesB = ["fire"];

                    Console.WriteLine($"{a == b} {object.ReferenceEquals(a, b)} {boxA == boxB} {boxA.Equals(boxB)} {runesA == runesB}");

                    record Rune(string Element);
                    ```
                    """,
                StarterCode = "// Print what the program in the prompt prints.\n",
                ExpectedOutput = "True False False True False",
                MustNotContain = ["record", "=="],
                Hint = "Records compare values but are still separate objects. Boxes compare by reference with ==, and by value with Equals. Arrays compare by reference.",
                Solution = "Console.WriteLine(\"True False False True False\");",
            },
            new Exercise
            {
                Id = "2.10.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Who's really in the party?",
                Prompt = "The roster was stitched together from two lists, and Ayla's entry appears twice: both slots hold the very same companion. Bram and his lookalike are two different people who happen to share a name and a level. Count the different companions: a slot is new unless an earlier slot holds the very same object, tested with `object.ReferenceEquals`. It should print `Companions: 3`.",
                StarterCode = """
                    var ayla = new Companion("Ayla", 5);
                    var bram = new Companion("Bram", 3);
                    var otherBram = new Companion("Bram", 3);
                    Companion[] roster = [ayla, bram, ayla, otherBram];

                    int count = 0;
                    // Count each companion once.
                    Console.WriteLine($"Companions: {count}");

                    class Companion(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
                ExpectedOutput = "Companions: 3",
                MustContain = ["object.ReferenceEquals("],
                MustNotContain = ["count = 3", "Companions: 3"],
                Hint = "For each slot i, an inner loop over the slots before it (j < i) looks for object.ReferenceEquals(roster[j], roster[i]). If none matches, count it.",
                Solution = """
                    var ayla = new Companion("Ayla", 5);
                    var bram = new Companion("Bram", 3);
                    var otherBram = new Companion("Bram", 3);
                    Companion[] roster = [ayla, bram, ayla, otherBram];

                    int count = 0;
                    for (int i = 0; i < roster.Length; i++)
                    {
                        bool seenBefore = false;
                        for (int j = 0; j < i; j++)
                        {
                            if (object.ReferenceEquals(roster[j], roster[i]))
                            {
                                seenBefore = true;
                                break;
                            }
                        }

                        if (!seenBefore)
                        {
                            count++;
                        }
                    }
                    Console.WriteLine($"Companions: {count}");

                    class Companion(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Positions as tuples",
                Prompt = "The trap should spring when the hero steps on it, so this should print `Snap! The trap springs.` `Spot` is a class, so `==` asks whether the two are the same object. Delete the class and store both positions as tuples, which compare element by element: `(int X, int Y) hero = (2, 5);` and the same for the trap.",
                StarterCode = """
                    var hero = new Spot(2, 5);
                    var trap = new Spot(2, 5);

                    if (hero == trap)
                    {
                        Console.WriteLine("Snap! The trap springs.");
                    }
                    else
                    {
                        Console.WriteLine("You pass safely.");
                    }

                    class Spot(int x, int y)
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;
                    }
                    """,
                ExpectedOutput = "Snap! The trap springs.",
                MustContain = ["(int X, int Y) hero", "(int X, int Y) trap"],
                MustNotContain = ["class Spot"],
                Hint = "Only the two declarations and the class change. The if statement can stay exactly as it is, because == works on tuples.",
                Solution = """
                    (int X, int Y) hero = (2, 5);
                    (int X, int Y) trap = (2, 5);

                    if (hero == trap)
                    {
                        Console.WriteLine("Snap! The trap springs.");
                    }
                    else
                    {
                        Console.WriteLine("You pass safely.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Who came back from the crypt?",
                Prompt = """
                    Three companions went into the Hollow Crypt. On the way, a mimic took the place of one of them: it has the same name and level, but it's a different object. Check each companion in `wentIn`:

                    - If the very same object is in `cameOut`, print `<name> came back.`
                    - Otherwise, if a companion with the same name is in `cameOut`, print `<name> was replaced!`
                    - Otherwise, print `<name> is lost.`

                    It should print:

                    ```
                    Ayla came back.
                    Bram was replaced!
                    Corin is lost.
                    ```
                    """,
                StarterCode = """
                    var ayla = new Companion("Ayla", 5);
                    var bram = new Companion("Bram", 3);
                    var corin = new Companion("Corin", 4);
                    var mimic = new Companion("Bram", 3);

                    Companion[] wentIn = [ayla, bram, corin];
                    Companion[] cameOut = [mimic, ayla];

                    // Check each companion who went in.

                    class Companion(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
                ExpectedOutput = "Ayla came back.\nBram was replaced!\nCorin is lost.",
                MustContain = ["object.ReferenceEquals("],
                MustNotContain = ["Ayla came", "Bram was", "Corin is"],
                Hint = "For each companion, loop over cameOut and set two flags: sameObject when object.ReferenceEquals says so, and sameName when only the names match. Then an if, else if, else chain picks the line.",
                Solution = """
                    var ayla = new Companion("Ayla", 5);
                    var bram = new Companion("Bram", 3);
                    var corin = new Companion("Corin", 4);
                    var mimic = new Companion("Bram", 3);

                    Companion[] wentIn = [ayla, bram, corin];
                    Companion[] cameOut = [mimic, ayla];

                    foreach (var companion in wentIn)
                    {
                        bool sameObject = false;
                        bool sameName = false;
                        foreach (var survivor in cameOut)
                        {
                            if (object.ReferenceEquals(survivor, companion))
                            {
                                sameObject = true;
                            }
                            else if (survivor.Name == companion.Name)
                            {
                                sameName = true;
                            }
                        }

                        if (sameObject)
                        {
                            Console.WriteLine($"{companion.Name} came back.");
                        }
                        else if (sameName)
                        {
                            Console.WriteLine($"{companion.Name} was replaced!");
                        }
                        else
                        {
                            Console.WriteLine($"{companion.Name} is lost.");
                        }
                    }

                    class Companion(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.1.d1",
                Prompt = "The hero is standing on the shrine, so this should print `The shrine glows.` The compiler says **CS0019**: Operator '==' cannot be applied to operands of type 'Spot' and 'Spot'. `Spot` is a plain struct: it has `Equals`, which compares the fields, but no `==`.",
                BrokenCode = """
                    var hero = new Spot(4, 2);
                    var shrine = new Spot(4, 2);

                    if (hero == shrine)
                    {
                        Console.WriteLine("The shrine glows.");
                    }

                    struct Spot(int x, int y)
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;
                    }
                    """,
                ExpectedOutput = "The shrine glows.",
                Hint = "Every struct inherits Equals from ValueType, and it compares the fields one by one. Use it in the if.",
                Solution = """
                    var hero = new Spot(4, 2);
                    var shrine = new Spot(4, 2);

                    if (hero.Equals(shrine))
                    {
                        Console.WriteLine("The shrine glows.");
                    }

                    struct Spot(int x, int y)
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.1.d2",
                Prompt = "The bounty board checks each slot against the wanted foe, so this should print `The bounty is in slot 2`. It crashes with **NullReferenceException**, because slot 1 is empty, and `board[i].Equals(...)` asks a null for an answer.",
                BrokenCode = """
                    Bounty?[] board = [new Bounty("Bandit chief"), null, new Bounty("Grey wolf")];
                    var wanted = new Bounty("Grey wolf");

                    for (int i = 0; i < board.Length; i++)
                    {
                        if (board[i].Equals(wanted))
                        {
                            Console.WriteLine($"The bounty is in slot {i}");
                        }
                    }

                    record Bounty(string Target);
                    """,
                ExpectedOutput = "The bounty is in slot 2",
                Hint = "Which way of asking takes both sides as arguments, and deals with null before it calls anything?",
                Solution = """
                    Bounty?[] board = [new Bounty("Bandit chief"), null, new Bounty("Grey wolf")];
                    var wanted = new Bounty("Grey wolf");

                    for (int i = 0; i < board.Length; i++)
                    {
                        if (object.Equals(board[i], wanted))
                        {
                            Console.WriteLine($"The bounty is in slot {i}");
                        }
                    }

                    record Bounty(string Target);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which test always asks whether two variables lead to one object, whatever the type?",
                null,
                ["object.ReferenceEquals(a, b)", "a.Equals(b)", "a == b", "object.Equals(a, b)"],
                0,
                "ReferenceEquals is static, so no type can change it. Equals and == can both be given value meaning by a type."),
            new QuizQuestion(
                "What does `object.Equals(a, b)` return when `a` and `b` are both null?",
                null,
                ["True", "False", "It throws NullReferenceException", "It doesn't compile"],
                0,
                "Its first check is whether the two references are the same, and two nulls are. Only an object and a null are unequal."),
            new QuizQuestion(
                "Two `string[]` arrays hold the same three words in the same order. What is `first == second`?",
                null,
                ["False: arrays compare by reference", "True: the words match", "True, because strings compare by text", "A compile error"],
                0,
                "The strings inside would compare by text, but == here compares the two arrays, and arrays keep identity. Compare the elements yourself."),
            new QuizQuestion(
                "Which of these should usually keep reference equality?",
                null,
                ["A companion, whose level and story change over time", "An amount of gold and silver", "A position on the map", "A rarity and an item name in a loot table"],
                0,
                "Two companions with the same stats are still two people, so identity is the right answer. The others are values: two with the same contents are interchangeable."),
            new QuizQuestion(
                "Why does `a.Equals(b)` crash when `a` is null, while `object.Equals(a, b)` doesn't?",
                null,
                ["a.Equals(b) needs an object to call the method on; the static version checks for null first", "The static version catches the exception", "a.Equals(b) compares references", "The static version only works with strings"],
                0,
                "Calling any method through a null reference throws NullReferenceException. object.Equals looks at both arguments before calling anything."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.1.c1", "Identity or equality?", "Identity: two variables lead to one object (object.ReferenceEquals). Equality: two things hold the same values, by the type's own rules (Equals)."),
            new RecapCard("2.10.1.c2", "What does object.Equals(a, b) add to a.Equals(b)?", "Null safety: two nulls are equal, a null and an object aren't, and only then does it call a.Equals(b)."),
            new RecapCard("2.10.1.c3", "Which types compare by value by default?", "Numbers, bool, char, enums, tuples, strings, records and record structs. Plain structs too, through Equals, but they have no ==."),
            new RecapCard("2.10.1.c4", "Which types compare by reference by default?", "Classes and arrays, with both == and Equals. Boxed values in object variables, with ==."),
        ],
    };

    private static LessonContent OverridingEqualsAndGetHashCode() => new()
    {
        LessonId = "2.10.2",
        Concept = """
            A class starts with reference equality, inherited from `object`. When your class is really a value, like an amount of coins or a rune, you can give it value equality yourself by overriding two methods together: **`Equals`** and **`GetHashCode`**. Records do exactly this behind the scenes (lesson 2.9.8). Writing it by hand lets you give value equality to a class that can't be a record, and lets you choose what equal means, such as "the same ID".

            Think of the money-changer's counting trays. Two purses are equal when they hold the same gold and silver, whichever purse is which. The hash code is the number of the tray a purse is counted on. Equal purses must always go to the same tray, or the clerk looking for a match would search the wrong one.

            **Overriding Equals.** `object` declares `public virtual bool Equals(object? obj)`. Override it, check that the other object is the right kind of thing, then compare what matters:

            ```
            public override bool Equals(object? obj) =>
                obj is Coins other && Gold == other.Gold && Silver == other.Silver;
            ```

            The type pattern `obj is Coins other` (lesson 2.7.4) does two jobs. It's false for null and for any other type, and when it's true, `other` holds the coins to compare with.

            **Overriding GetHashCode.** Every override of `Equals` needs one of `GetHashCode` to go with it. The rule is strict: **objects that are equal must return the same hash code.** The easy, professional way to make one is `HashCode.Combine`, which mixes the values you give it into one `int`:

            ```
            public override int GetHashCode() => HashCode.Combine(Gold, Silver);
            ```

            Use the values `Equals` compares. Using a value that `Equals` ignores breaks the rule, because two equal objects could then hash differently. Using fewer is allowed, but more objects end up sharing a hash code, which slows lookups (lesson 2.10.7).

            **The rules every Equals must keep.** .NET's collections assume them, so breaking one causes strange bugs rather than errors:

            - **Reflexive**: `x.Equals(x)` is true.
            - **Symmetric**: if `x.Equals(y)`, then `y.Equals(x)`.
            - **Transitive**: if `x` equals `y` and `y` equals `z`, then `x` equals `z`.
            - **Consistent**: the answer doesn't change unless one of the objects does.
            - **Safe**: `x.Equals(null)` is false, comparing with another type is false, and it never throws.

            **Choosing what to compare.** Compare the values that make two things the same: every field of an amount of coins, or only the ID of a quest loaded twice from a save. Leave out things that don't define it, such as how many times a spell has been cast. And keep the compared values unchangeable: if one changes, the hash code changes, and a collection that filed the object under the old one loses it (lesson 2.10.7).

            **What it doesn't change: `==`.** Overriding `Equals` leaves `==` alone, so for a class it still compares references. Lesson 2.10.4 makes them agree.

            **Errors and warnings:**

            - **CS0659** (a warning): 'Coins' overrides Object.Equals(object o) but does not override Object.GetHashCode(). Always write both.
            - **CS0114** (a warning): you wrote `public bool Equals(object? obj)` without `override`. It hides `object`'s version instead of replacing it, so `Array.IndexOf`, and everything else that calls the virtual `Equals`, never sees yours.
            - **NullReferenceException** or **InvalidCastException** from an `Equals` that casts with `(Coins)obj`. Use `is`, so null or a different type is simply false.
            """,
        UnderTheHood = """
            **Where Equals is found.** `Equals(object?)` has a slot in the method table (lesson 2.6.4). `override` puts your method in that slot, so every caller that only knows it has an `object`, such as `object.Equals(a, b)` and `Array.IndexOf`, reaches your version. A method without `override` gets a new slot of its own, which those callers never look in.

            **What HashCode.Combine does.** It takes up to eight values, gets each one's hash code, and mixes them with arithmetic designed so that similar inputs, such as (3, 20) and (20, 3), almost always give different results. The mixing starts from a random seed chosen each time a program starts, so the same coins give a different hash code in the next run. Within one run, equal inputs always give the same result, and that's all the rule needs. For more than eight values, create a `HashCode`, call its `Add` method once per value, then call `ToHashCode()`.

            **Why a hash code at all.** A hash code is a quick summary of an object: one `int`. `HashSet<T>` and `Dictionary<TKey, TValue>` (unit 3.2) use it to choose which small group, or **bucket**, an object belongs in, and only call `Equals` on the objects in that bucket. Two equal objects with different hash codes land in different buckets, and the collection never finds the match.

            **The default GetHashCode.** `object`'s version gives each object a number of its own, made the first time it's asked for and kept with the object. That suits reference equality: the same object, the same number. It's why a class that overrides only `Equals` misbehaves: two equal objects keep two different numbers.

            **Why `is` can break symmetry.** `obj is Potion other` also says yes to any class derived from `Potion`. If `StrongPotion : Potion` adds a value and compares it, a `Potion` can equal a `StrongPotion` while the `StrongPotion` says it doesn't equal the `Potion`. There are two cures. Mark the class `sealed` (lesson 2.6.7), so nothing can derive from it. Or check that both objects have exactly the same type first, with `other.GetType() == GetType()`. Records use a third: the hidden `EqualityContract` (lesson 2.9.8).
            """,
        Examples =
        [
            new WorkedExample(
                "Coins that compare by value",
                """
                var purse = new Coins(3, 20);
                var price = new Coins(3, 20);
                var tip = new Coins(0, 5);

                Console.WriteLine($"purse.Equals(price): {purse.Equals(price)}");
                Console.WriteLine($"purse.Equals(tip): {purse.Equals(tip)}");
                Console.WriteLine($"Same hash code: {purse.GetHashCode() == price.GetHashCode()}");
                Console.WriteLine($"purse == price: {purse == price}");

                sealed class Coins(int gold, int silver)
                {
                    public int Gold { get; } = gold;
                    public int Silver { get; } = silver;

                    public override bool Equals(object? obj) =>
                        obj is Coins other && Gold == other.Gold && Silver == other.Silver;

                    public override int GetHashCode() => HashCode.Combine(Gold, Silver);
                }
                """,
                """
                It prints:

                ```
                purse.Equals(price): True
                purse.Equals(tip): False
                Same hash code: True
                purse == price: False
                ```

                - `Equals` now compares the gold and the silver, so two purses of 3 gold 20 silver are equal.
                - `GetHashCode` combines the same two values, so equal purses get equal hash codes. The number itself changes from run to run, so the program compares the two hash codes instead of printing them.
                - `==` is untouched: it still asks whether the two are one object. Lesson 2.10.4 fixes that.
                - The class is `sealed`, so no derived class can break the rules of equality.

                Try deleting the `GetHashCode` method. The program still runs, but the compiler warns CS0659, and the third line will almost certainly say `False`.
                """),
            new WorkedExample(
                "Same quest, loaded twice",
                """
                var fromJournal = new Quest("Z04-Q012", "The drowned bell", 2);
                var fromSave = new Quest("Z04-Q012", "The drowned bell", 3);
                var other = new Quest("Z04-Q013", "The drowned bell", 2);

                Console.WriteLine($"Journal and save: {fromJournal.Equals(fromSave)}");
                Console.WriteLine($"Different ID: {fromJournal.Equals(other)}");

                Quest[] journal = [new Quest("Z01-Q001", "Smoke on the ridge", 1), fromJournal];
                Console.WriteLine($"Found in slot {Array.IndexOf(journal, fromSave)}");

                sealed class Quest(string id, string title, int step)
                {
                    public string Id { get; } = id;
                    public string Title { get; } = title;
                    public int Step { get; set; } = step;

                    public override bool Equals(object? obj) => obj is Quest other && Id == other.Id;

                    public override int GetHashCode() => Id.GetHashCode();
                }
                """,
                """
                It prints `Journal and save: True`, `Different ID: False` and `Found in slot 1`.

                - A quest's ID says which quest it is, so `Equals` compares only `Id`. The journal's copy is at step 2 and the save's at step 3, but they're the same quest.
                - `other` has the same title, but a different ID, so it's a different quest.
                - `GetHashCode` uses only `Id` too, because that's all `Equals` looks at.
                - `Array.IndexOf` calls the virtual `Equals`, so it finds the journal's copy using the save's.

                `Step` can change, and that's fine, because neither `Equals` nor `GetHashCode` uses it. Try adding `&& Step == other.Step` to `Equals` and see the first line change.
                """),
            new WorkedExample(
                "Equals that never throws",
                """
                var rune = new Rune("frost");

                Console.WriteLine(rune.Equals(new Rune("frost")));
                Console.WriteLine(rune.Equals(null));
                Console.WriteLine(rune.Equals("frost"));

                sealed class Rune(string element)
                {
                    public string Element { get; } = element;

                    public override bool Equals(object? obj) => obj is Rune other && Element == other.Element;

                    public override int GetHashCode() => Element.GetHashCode();
                }
                """,
                """
                It prints `True`, `False` and `False`.

                - Two frost runes are equal.
                - `obj is Rune other` is false for null, so comparing with null is false, with no crash.
                - The string `"frost"` isn't a rune, even though its text matches the rune's element, so that's false too.

                Try writing `Equals` with a cast instead: `var other = (Rune)obj; return Element == other.Element;`. The compiler warns that `obj` might be null, and the second line crashes with `NullReferenceException`, because casting null gives null. Comparing with a string would fail at the cast itself, with `InvalidCastException`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Gem("Ruby", 250);
                var b = new Gem("Ruby", 250);
                Console.WriteLine(a.Equals(b));
                Console.WriteLine(a == b);

                sealed class Gem(string name, int value)
                {
                    public string Name { get; } = name;
                    public int Value { get; } = value;

                    public override bool Equals(object? obj) => obj is Gem other && Name == other.Name && Value == other.Value;
                    public override int GetHashCode() => HashCode.Combine(Name, Value);
                }
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "Error CS0019: Gem has no =="],
                0,
                "Equals now compares values. == on a class still compares references, until the class declares its own == (lesson 2.10.4)."),
            new PredictQuestion(
                """
                Rune[] pouch = [new Rune("fire"), new Rune("frost")];
                Console.WriteLine(Array.IndexOf(pouch, new Rune("frost")));

                class Rune(string element)
                {
                    public string Element { get; } = element;

                    public bool Equals(object? obj) => obj is Rune other && Element == other.Element;
                    public override int GetHashCode() => Element.GetHashCode();
                }
                """,
                "What does this print?",
                ["-1, with warning CS0114", "1", "1, with warning CS0114", "Nothing: error, because Equals already exists"],
                0,
                "Without override, this Equals hides object's instead of replacing it. Array.IndexOf calls the virtual Equals, which is still object's, so it looks for the very same object and finds none."),
            new PredictQuestion(
                """
                var plain = new Potion("Ember tonic");
                var strong = new StrongPotion("Ember tonic", 2);
                Console.WriteLine($"{plain.Equals(strong)} {strong.Equals(plain)}");

                class Potion(string name)
                {
                    public string Name { get; } = name;

                    public override bool Equals(object? obj) => obj is Potion other && Name == other.Name;
                    public override int GetHashCode() => Name.GetHashCode();
                }

                class StrongPotion(string name, int strength) : Potion(name)
                {
                    public int Strength { get; } = strength;

                    public override bool Equals(object? obj) =>
                        obj is StrongPotion other && Name == other.Name && Strength == other.Strength;
                    public override int GetHashCode() => HashCode.Combine(Name, Strength);
                }
                """,
                "What does this print?",
                ["True False", "True True", "False False", "False True"],
                0,
                "A StrongPotion is a Potion, so the plain potion's is test passes and the names match. A plain potion isn't a StrongPotion, so the other way round is false. Symmetry is broken."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Runes by value",
                Prompt = "`Array.IndexOf` can't find the frost rune, because `Rune` compares by reference. Override `Equals` so two runes are equal when their `Element`s match, and override `GetHashCode` to go with it, returning `Element.GetHashCode()`. It should print `Frost rune in slot 1`.",
                StarterCode = """
                    Rune[] pouch = [new Rune("fire"), new Rune("frost"), new Rune("storm")];
                    int slot = Array.IndexOf(pouch, new Rune("frost"));
                    Console.WriteLine($"Frost rune in slot {slot}");

                    sealed class Rune(string element)
                    {
                        public string Element { get; } = element;
                    }
                    """,
                ExpectedOutput = "Frost rune in slot 1",
                MustContain = ["public override bool Equals(object? obj)", "public override int GetHashCode()"],
                Hint = "obj is Rune other && Element == other.Element. The hash code only needs the element, because that's all Equals compares.",
                Solution = """
                    Rune[] pouch = [new Rune("fire"), new Rune("frost"), new Rune("storm")];
                    int slot = Array.IndexOf(pouch, new Rune("frost"));
                    Console.WriteLine($"Frost rune in slot {slot}");

                    sealed class Rune(string element)
                    {
                        public string Element { get; } = element;

                        public override bool Equals(object? obj) => obj is Rune other && Element == other.Element;

                        public override int GetHashCode() => Element.GetHashCode();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Both values count",
                Prompt = "Two loot drops are the same when both the item and the rarity match. `GetHashCode` is already written; write the `Equals` override to match it. It should print `True`, `False` and `False`.",
                StarterCode = """
                    var pelt = new Drop("Wolf pelt", "Common");
                    Console.WriteLine(pelt.Equals(new Drop("Wolf pelt", "Common")));
                    Console.WriteLine(pelt.Equals(new Drop("Wolf pelt", "Rare")));
                    Console.WriteLine(pelt.Equals(new Drop("Fang", "Common")));

                    sealed class Drop(string item, string rarity)
                    {
                        public string Item { get; } = item;
                        public string Rarity { get; } = rarity;

                        public override int GetHashCode() => HashCode.Combine(Item, Rarity);
                    }
                    """,
                ExpectedOutput = "True\nFalse\nFalse",
                MustContain = ["public override bool Equals(object? obj)"],
                Hint = "Use the type pattern, then join the two comparisons with &&: obj is Drop other && Item == other.Item && ...",
                Solution = """
                    var pelt = new Drop("Wolf pelt", "Common");
                    Console.WriteLine(pelt.Equals(new Drop("Wolf pelt", "Common")));
                    Console.WriteLine(pelt.Equals(new Drop("Wolf pelt", "Rare")));
                    Console.WriteLine(pelt.Equals(new Drop("Fang", "Common")));

                    sealed class Drop(string item, string rarity)
                    {
                        public string Item { get; } = item;
                        public string Rarity { get; } = rarity;

                        public override bool Equals(object? obj) =>
                            obj is Drop other && Item == other.Item && Rarity == other.Rarity;

                        public override int GetHashCode() => HashCode.Combine(Item, Rarity);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Same quest, different progress",
                Prompt = """
                    The journal and the save file each made their own `Quest` object for quest `Z02-Q007`. They're at different steps, but they're the same quest. Override `Equals` to compare only `Id`, and `GetHashCode` to return `Id.GetHashCode()`. It should print:

                    ```
                    Same quest: True
                    Different quest: False
                    ```
                    """,
                StarterCode = """
                    var inJournal = new Quest("Z02-Q007", "Lanterns for the ferry", 1);
                    var fromSave = new Quest("Z02-Q007", "Lanterns for the ferry", 3);
                    var nextQuest = new Quest("Z02-Q008", "Lanterns for the ferry", 1);

                    Console.WriteLine($"Same quest: {inJournal.Equals(fromSave)}");
                    Console.WriteLine($"Different quest: {inJournal.Equals(nextQuest)}");

                    sealed class Quest(string id, string title, int step)
                    {
                        public string Id { get; } = id;
                        public string Title { get; } = title;
                        public int Step { get; } = step;
                    }
                    """,
                ExpectedOutput = "Same quest: True\nDifferent quest: False",
                MustContain = ["Id == other.Id", "public override int GetHashCode()"],
                MustNotContain = ["Step == other.Step"],
                Hint = "The ID is what makes a quest that quest. The step and even the title don't decide it, so leave them out of both methods.",
                Solution = """
                    var inJournal = new Quest("Z02-Q007", "Lanterns for the ferry", 1);
                    var fromSave = new Quest("Z02-Q007", "Lanterns for the ferry", 3);
                    var nextQuest = new Quest("Z02-Q008", "Lanterns for the ferry", 1);

                    Console.WriteLine($"Same quest: {inJournal.Equals(fromSave)}");
                    Console.WriteLine($"Different quest: {inJournal.Equals(nextQuest)}");

                    sealed class Quest(string id, string title, int step)
                    {
                        public string Id { get; } = id;
                        public string Title { get; } = title;
                        public int Step { get; } = step;

                        public override bool Equals(object? obj) => obj is Quest other && Id == other.Id;

                        public override int GetHashCode() => Id.GetHashCode();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Coins at the counter",
                Prompt = """
                    The innkeeper only takes the exact price. Give `Coins` value equality: override `Equals` to compare `Gold` and `Silver`, and `GetHashCode` with `HashCode.Combine(Gold, Silver)`. It should print:

                    ```
                    2g 5s: no deal
                    2g 50s: deal
                    25g 0s: no deal
                    ```
                    """,
                StarterCode = """
                    var price = new Coins(2, 50);
                    Coins[] offers = [new Coins(2, 5), new Coins(2, 50), new Coins(25, 0)];

                    foreach (var offer in offers)
                    {
                        Console.WriteLine($"{offer.Gold}g {offer.Silver}s: {(offer.Equals(price) ? "deal" : "no deal")}");
                    }

                    sealed class Coins(int gold, int silver)
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;
                    }
                    """,
                ExpectedOutput = "2g 5s: no deal\n2g 50s: deal\n25g 0s: no deal",
                MustContain = ["public override bool Equals(object? obj)", "HashCode.Combine(Gold, Silver)"],
                Hint = "Two methods inside the class: Equals with the type pattern and both comparisons, and GetHashCode returning HashCode.Combine of the same two values.",
                Solution = """
                    var price = new Coins(2, 50);
                    Coins[] offers = [new Coins(2, 5), new Coins(2, 50), new Coins(25, 0)];

                    foreach (var offer in offers)
                    {
                        Console.WriteLine($"{offer.Gold}g {offer.Silver}s: {(offer.Equals(price) ? "deal" : "no deal")}");
                    }

                    sealed class Coins(int gold, int silver)
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;

                        public override bool Equals(object? obj) =>
                            obj is Coins other && Gold == other.Gold && Silver == other.Silver;

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Never throw",
                Prompt = "This `Equals` casts with `(Gem)obj`, so comparing a gem with null crashes with **NullReferenceException**, and comparing it with a string would crash with **InvalidCastException**. Rewrite it with the type pattern `obj is Gem other`, so both are simply false. It should print `True`, `False` and `False`.",
                StarterCode = """
                    var ruby = new Gem("Ruby", 250);
                    Console.WriteLine(ruby.Equals(new Gem("Ruby", 250)));
                    Console.WriteLine(ruby.Equals(null));
                    Console.WriteLine(ruby.Equals("Ruby"));

                    sealed class Gem(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public override bool Equals(object? obj)
                        {
                            var other = (Gem)obj;
                            return Name == other.Name && Value == other.Value;
                        }

                        public override int GetHashCode() => HashCode.Combine(Name, Value);
                    }
                    """,
                ExpectedOutput = "True\nFalse\nFalse",
                MustContain = ["obj is Gem other"],
                MustNotContain = ["(Gem)obj"],
                Hint = "The whole method can become one expression: the type pattern first, then the comparisons, joined with &&. When the pattern fails, && stops and the answer is false.",
                Solution = """
                    var ruby = new Gem("Ruby", 250);
                    Console.WriteLine(ruby.Equals(new Gem("Ruby", 250)));
                    Console.WriteLine(ruby.Equals(null));
                    Console.WriteLine(ruby.Equals("Ruby"));

                    sealed class Gem(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public override bool Equals(object? obj) =>
                            obj is Gem other && Name == other.Name && Value == other.Value;

                        public override int GetHashCode() => HashCode.Combine(Name, Value);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Keep it symmetric",
                Prompt = "A plain `Potion` says it equals a `StrongPotion` with the same name, but the `StrongPotion` says it doesn't equal the plain one, which breaks the rule of symmetry. In `Potion.Equals`, also require that both objects are exactly the same type: `obj is Potion other && other.GetType() == GetType() && Name == other.Name`. It should print `False False True`.",
                StarterCode = """
                    var plain = new Potion("Ember tonic");
                    var strong = new StrongPotion("Ember tonic", 2);
                    Console.WriteLine($"{plain.Equals(strong)} {strong.Equals(plain)} {plain.Equals(new Potion("Ember tonic"))}");

                    class Potion(string name)
                    {
                        public string Name { get; } = name;

                        public override bool Equals(object? obj) => obj is Potion other && Name == other.Name;

                        public override int GetHashCode() => Name.GetHashCode();
                    }

                    sealed class StrongPotion(string name, int strength) : Potion(name)
                    {
                        public int Strength { get; } = strength;

                        public override bool Equals(object? obj) =>
                            obj is StrongPotion other && Name == other.Name && Strength == other.Strength;

                        public override int GetHashCode() => HashCode.Combine(Name, Strength);
                    }
                    """,
                ExpectedOutput = "False False True",
                MustContain = ["GetType() == GetType()"],
                Hint = "GetType() isn't virtual and can't lie: it's the type the object was created as. A StrongPotion held in any variable still says StrongPotion.",
                Solution = """
                    var plain = new Potion("Ember tonic");
                    var strong = new StrongPotion("Ember tonic", 2);
                    Console.WriteLine($"{plain.Equals(strong)} {strong.Equals(plain)} {plain.Equals(new Potion("Ember tonic"))}");

                    class Potion(string name)
                    {
                        public string Name { get; } = name;

                        public override bool Equals(object? obj) =>
                            obj is Potion other && other.GetType() == GetType() && Name == other.Name;

                        public override int GetHashCode() => Name.GetHashCode();
                    }

                    sealed class StrongPotion(string name, int strength) : Potion(name)
                    {
                        public int Strength { get; } = strength;

                        public override bool Equals(object? obj) =>
                            obj is StrongPotion other && Name == other.Name && Strength == other.Strength;

                        public override int GetHashCode() => HashCode.Combine(Name, Strength);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Leave out what changes",
                Prompt = "A spell is defined by its name and rank, but this `Equals` also compares `TimesCast`, so the moment you cast the readied spell, it stops matching its page in the spellbook. Take `TimesCast` out of both `Equals` and `GetHashCode`. It should print `Frost ward is page 1 of the spellbook`.",
                StarterCode = """
                    Spell[] spellbook = [new Spell("Ember dart", 1), new Spell("Frost ward", 2)];
                    var readied = new Spell("Frost ward", 2);
                    readied.Cast();
                    readied.Cast();

                    Console.WriteLine($"{readied.Name} is page {Array.IndexOf(spellbook, readied)} of the spellbook");

                    sealed class Spell(string name, int rank)
                    {
                        public string Name { get; } = name;
                        public int Rank { get; } = rank;
                        public int TimesCast { get; private set; }

                        public void Cast() => TimesCast++;

                        public override bool Equals(object? obj) =>
                            obj is Spell other && Name == other.Name && Rank == other.Rank && TimesCast == other.TimesCast;

                        public override int GetHashCode() => HashCode.Combine(Name, Rank, TimesCast);
                    }
                    """,
                ExpectedOutput = "Frost ward is page 1 of the spellbook",
                MustNotContain = ["TimesCast == other.TimesCast", "Rank, TimesCast)"],
                Hint = "Casting a spell doesn't make it a different spell. Compare and hash only the name and rank.",
                Solution = """
                    Spell[] spellbook = [new Spell("Ember dart", 1), new Spell("Frost ward", 2)];
                    var readied = new Spell("Frost ward", 2);
                    readied.Cast();
                    readied.Cast();

                    Console.WriteLine($"{readied.Name} is page {Array.IndexOf(spellbook, readied)} of the spellbook");

                    sealed class Spell(string name, int rank)
                    {
                        public string Name { get; } = name;
                        public int Rank { get; } = rank;
                        public int TimesCast { get; private set; }

                        public void Cast() => TimesCast++;

                        public override bool Equals(object? obj) => obj is Spell other && Name == other.Name && Rank == other.Rank;

                        public override int GetHashCode() => HashCode.Combine(Name, Rank);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Repeated rolls",
                Prompt = """
                    The character creator rolled six stat blocks. Give `StatBlock` value equality: `Equals` compares all five stats, and `GetHashCode` uses `HashCode.Combine(Might, Finesse, Lore, Will, Vigour)`. Then, for each roll that equals an earlier one, print which roll it repeats (numbering rolls from 1), and finally how many different rolls there were. Use `Array.IndexOf(rolls, rolls[i])` to find the first roll equal to roll `i`. It should print:

                    ```
                    Roll 3 repeats roll 1
                    Roll 5 repeats roll 2
                    Unique rolls: 4
                    ```
                    """,
                StarterCode = """
                    StatBlock[] rolls =
                    [
                        new StatBlock(12, 8, 10, 9, 11),
                        new StatBlock(9, 14, 8, 10, 10),
                        new StatBlock(12, 8, 10, 9, 11),
                        new StatBlock(10, 10, 10, 10, 10),
                        new StatBlock(9, 14, 8, 10, 10),
                        new StatBlock(12, 8, 10, 11, 9),
                    ];

                    // Report repeated rolls, then count the different ones.

                    sealed class StatBlock(int might, int finesse, int lore, int will, int vigour)
                    {
                        public int Might { get; } = might;
                        public int Finesse { get; } = finesse;
                        public int Lore { get; } = lore;
                        public int Will { get; } = will;
                        public int Vigour { get; } = vigour;
                    }
                    """,
                ExpectedOutput = "Roll 3 repeats roll 1\nRoll 5 repeats roll 2\nUnique rolls: 4",
                MustContain = ["public override bool Equals(object? obj)", "HashCode.Combine(Might, Finesse, Lore, Will, Vigour)", "Array.IndexOf(rolls, rolls[i])"],
                MustNotContain = ["Unique rolls: 4"],
                Hint = "Loop with an index. If the first equal roll is before i, it's a repeat: print i + 1 and first + 1. Otherwise count it as unique. The last roll has the same numbers as the first, but in different stats, so it isn't a repeat.",
                Solution = """
                    StatBlock[] rolls =
                    [
                        new StatBlock(12, 8, 10, 9, 11),
                        new StatBlock(9, 14, 8, 10, 10),
                        new StatBlock(12, 8, 10, 9, 11),
                        new StatBlock(10, 10, 10, 10, 10),
                        new StatBlock(9, 14, 8, 10, 10),
                        new StatBlock(12, 8, 10, 11, 9),
                    ];

                    int unique = 0;
                    for (int i = 0; i < rolls.Length; i++)
                    {
                        int first = Array.IndexOf(rolls, rolls[i]);
                        if (first < i)
                        {
                            Console.WriteLine($"Roll {i + 1} repeats roll {first + 1}");
                        }
                        else
                        {
                            unique++;
                        }
                    }
                    Console.WriteLine($"Unique rolls: {unique}");

                    sealed class StatBlock(int might, int finesse, int lore, int will, int vigour)
                    {
                        public int Might { get; } = might;
                        public int Finesse { get; } = finesse;
                        public int Lore { get; } = lore;
                        public int Will { get; } = will;
                        public int Vigour { get; } = vigour;

                        public override bool Equals(object? obj) =>
                            obj is StatBlock other
                            && Might == other.Might
                            && Finesse == other.Finesse
                            && Lore == other.Lore
                            && Will == other.Will
                            && Vigour == other.Vigour;

                        public override int GetHashCode() => HashCode.Combine(Might, Finesse, Lore, Will, Vigour);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.2.d1",
                Prompt = "This should print `The key fits slot 2`. It prints `The key fits slot -1`, and the compiler warns **CS0114**: 'Key.Equals(object?)' hides inherited member 'object.Equals(object?)'.",
                BrokenCode = """
                    Key[] ring = [new Key("iron"), new Key("bronze"), new Key("bone")];
                    Console.WriteLine($"The key fits slot {Array.IndexOf(ring, new Key("bone"))}");

                    sealed class Key(string material)
                    {
                        public string Material { get; } = material;

                        public bool Equals(object? obj) => obj is Key other && Material == other.Material;

                        public override int GetHashCode() => Material.GetHashCode();
                    }
                    """,
                ExpectedOutput = "The key fits slot 2",
                Hint = "Array.IndexOf calls the virtual Equals that every object has. One word puts this method in that slot.",
                Solution = """
                    Key[] ring = [new Key("iron"), new Key("bronze"), new Key("bone")];
                    Console.WriteLine($"The key fits slot {Array.IndexOf(ring, new Key("bone"))}");

                    sealed class Key(string material)
                    {
                        public string Material { get; } = material;

                        public override bool Equals(object? obj) => obj is Key other && Material == other.Material;

                        public override int GetHashCode() => Material.GetHashCode();
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.2.d2",
                Prompt = "Both guards fly the same banner, so this should print `Same banner: True`. It prints `False`. `Equals` checks the type, then compares `this == other`, and for a class without its own `==` that asks whether they're the same object: reference equality in disguise.",
                BrokenCode = """
                    var ours = new Banner("Ember Guard", "red");
                    var theirs = new Banner("Ember Guard", "red");
                    Console.WriteLine($"Same banner: {ours.Equals(theirs)}");

                    sealed class Banner(string guild, string colour)
                    {
                        public string Guild { get; } = guild;
                        public string Colour { get; } = colour;

                        public override bool Equals(object? obj) => obj is Banner other && this == other;

                        public override int GetHashCode() => HashCode.Combine(Guild, Colour);
                    }
                    """,
                ExpectedOutput = "Same banner: True",
                Hint = "Value equality means comparing the values. GetHashCode shows which ones.",
                Solution = """
                    var ours = new Banner("Ember Guard", "red");
                    var theirs = new Banner("Ember Guard", "red");
                    Console.WriteLine($"Same banner: {ours.Equals(theirs)}");

                    sealed class Banner(string guild, string colour)
                    {
                        public string Guild { get; } = guild;
                        public string Colour { get; } = colour;

                        public override bool Equals(object? obj) =>
                            obj is Banner other && Guild == other.Guild && Colour == other.Colour;

                        public override int GetHashCode() => HashCode.Combine(Guild, Colour);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "You override `Equals` in a class. What else must you override?",
                null,
                ["GetHashCode", "ToString", "CompareTo", "GetType"],
                0,
                "Equal objects must have equal hash codes, and object's GetHashCode gives every object its own number. Without the override, the compiler warns CS0659."),
            new QuizQuestion(
                "What's the rule that links `Equals` and `GetHashCode`?",
                null,
                ["Equal objects must return the same hash code", "Objects with the same hash code must be equal", "Every object must have a unique hash code", "A hash code must stay the same from one run to the next"],
                0,
                "Different objects may share a hash code; that only slows lookups. But two equal objects with different hash codes break every hash-based collection."),
            new QuizQuestion(
                "Why write `obj is Coins other` instead of `var other = (Coins)obj;` in `Equals`?",
                null,
                ["Equals must return false, not throw, for null or another type", "The cast is too slow", "A cast doesn't compile inside Equals", "is also checks the hash code"],
                0,
                "A cast of null gives null, which then throws NullReferenceException; a cast of another type throws InvalidCastException. The type pattern is simply false."),
            new QuizQuestion(
                "A class overrides `Equals` to compare values. What does `==` do with two of its objects?",
                null,
                ["Still compares references, until the class declares its own ==", "Calls the new Equals", "Doesn't compile any more", "Compares their hash codes"],
                0,
                "Equals and == are separate. Overriding one doesn't touch the other. Lesson 2.10.4 makes them agree."),
            new QuizQuestion(
                "Which values should `GetHashCode` use?",
                null,
                ["The values Equals compares, ideally ones that never change", "Every field, including ones Equals ignores", "A new random number on each call", "Only the type's name"],
                0,
                "A value that Equals ignores could make two equal objects hash differently. A value that changes moves the object to a different bucket."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.2.c1", "How do you give a class value equality by hand?", "Override Equals(object? obj) with obj is T other && the comparisons, and override GetHashCode with HashCode.Combine of the same values."),
            new RecapCard("2.10.2.c2", "The rule linking Equals and GetHashCode", "Equal objects must have equal hash codes. Unequal objects may share one; that only makes lookups slower."),
            new RecapCard("2.10.2.c3", "What must Equals never do?", "Throw. Null, or an object of another type, is simply not equal: return false."),
            new RecapCard("2.10.2.c4", "What does warning CS0659 mean?", "You overrode Equals but not GetHashCode, so two equal objects would almost always have different hash codes."),
        ],
    };

    private static LessonContent IEquatableOfT() => new()
    {
        LessonId = "2.10.3",
        Concept = """
            Lesson 2.8.8 introduced **`IEquatable<T>`**, with its one method, `bool Equals(T? other)`, and lesson 2.10.2 showed how to override `Equals(object?)` and `GetHashCode`. This lesson puts them together into the full set that professionals write for any type with value equality, and shows why the typed version is worth having.

            Think of two clerks at the guild hall. One accepts any parcel, so he has to open each one to see whether it's even coins before he can count them. The other has a slot shaped for coins: whatever comes through it is coins, so he gets straight to counting. `Equals(object?)` is the first clerk; `Equals(Coins?)` is the second.

            **Why a typed Equals?** `Equals(object?)` accepts anything, so it has to check the type before it can compare, every time. `Equals(Coins? other)` knows what it was given, because the compiler has already checked. For a struct there's a bigger saving: passing a struct as an `object` boxes it, making a new object on the heap for every comparison (lesson 2.9.10). The typed version takes the struct as it is.

            **The full set for a class:**

            ```
            sealed class Coins(int gold, int silver) : IEquatable<Coins>
            {
                public int Gold { get; } = gold;
                public int Silver { get; } = silver;

                public bool Equals(Coins? other) =>
                    other is not null && Gold == other.Gold && Silver == other.Silver;

                public override bool Equals(object? obj) => Equals(obj as Coins);

                public override int GetHashCode() => HashCode.Combine(Gold, Silver);
            }
            ```

            - **`Equals(Coins? other)`** does the real comparing.
            - **`Equals(object? obj)`** hands over to it. `obj as Coins` (lesson 2.7.4) is null when `obj` is null or isn't coins, and the typed `Equals` says false to null. Only one method compares, so the two can never disagree.
            - **`GetHashCode`** uses the same values.

            **The full set for a struct.** A struct can't be null, so the typed method takes `GridPos other`, and the object version can't use `as`. Write `obj is GridPos other && Equals(other)` instead.

            **Who uses it.** .NET's standard equality comparer, `EqualityComparer<T>.Default`, checks whether `T` implements `IEquatable<T>`, and if it does, calls the typed `Equals`. `Array.IndexOf` uses it, and so do lists (unit 3.1) and dictionaries and sets (unit 3.2).

            **Which one the compiler calls.** Your type now has two `Equals` methods: an **overload** pair (lesson 1.13.2). `coins.Equals(otherCoins)` picks the typed one, because a `Coins` argument matches `Coins?` better than `object?`. Pass something whose type is `object`, and the object version runs.

            **Records already do this.** A record or record struct implements `IEquatable<T>` for you, with all three members. Write the set by hand for a class or struct that can't be a record, or that compares only some of its values, such as an ID.

            **Sealed, or a record.** If another class could derive from yours and add values, your typed `Equals` can't know about them, and the rules of equality break (lesson 2.10.2). Give hand-written value equality to `sealed` classes and to structs, and use records when you need a family of value types.

            **Errors and traps:**

            - **CS0535**: 'Coins' does not implement interface member 'IEquatable<Coins>.Equals(Coins?)'. The method is missing, or takes the wrong type.
            - **CS0077**: The as operator must be used with a reference type or nullable type, when you write `obj as GridPos` for a struct.
            - Two `Equals` methods that each compare their own way, and disagree. Make the object version call the typed one.
            """,
        UnderTheHood = """
            **How EqualityComparer<T>.Default chooses.** The first time it's asked for a type, it looks at `T` once and builds the right comparer: one that calls your typed `Equals` when `T` implements `IEquatable<T>`, or one that calls `Equals(object?)` when it doesn't. The choice is kept, so later comparisons skip the check.

            **No boxing for structs.** Calling `Equals(object?)` on a struct means converting the argument to `object`, which boxes it. The comparer for an `IEquatable<T>` type calls the typed method directly, and because the JIT compiles a separate copy of generic code for each struct type, that call needs no box at all. It's why every .NET struct that's meant to be compared, `int` and `DateTime` included, implements `IEquatable<T>`.

            **The null check.** `other is not null` in a class's typed `Equals` uses a pattern, which always tests the reference itself. Once you give a class its own `==` (lesson 2.10.4), `other != null` would call your operator instead. That's why equality code uses `is null` and `is not null`.

            **A fast path.** Comparing an object with itself happens more than you'd think. Some types begin their typed `Equals` with `if (ReferenceEquals(this, other)) return true;`, which skips comparing the values. It's worth it when comparing is expensive, such as long strings or many fields.

            **What a record writes.** For `record Coins(int Gold, int Silver)`, the compiler writes the same set: a typed `Equals(Coins? other)`, an override of `Equals(object?)` that calls it with `obj as Coins`, and `GetHashCode`, plus the `EqualityContract` check that keeps families of records symmetric (lesson 2.9.8).
            """,
        Examples =
        [
            new WorkedExample(
                "The full set for a class",
                """
                var purse = new Coins(3, 20);
                var price = new Coins(3, 20);
                object priceAsObject = price;
                Coins[] offers = [new Coins(0, 5), new Coins(3, 20)];

                Console.WriteLine($"Typed Equals: {purse.Equals(price)}");
                Console.WriteLine($"Object Equals: {purse.Equals(priceAsObject)}");
                Console.WriteLine($"Equal to null: {purse.Equals(null)}");
                Console.WriteLine($"Matching offer: {Array.IndexOf(offers, purse)}");

                sealed class Coins(int gold, int silver) : IEquatable<Coins>
                {
                    public int Gold { get; } = gold;
                    public int Silver { get; } = silver;

                    public bool Equals(Coins? other) =>
                        other is not null && Gold == other.Gold && Silver == other.Silver;

                    public override bool Equals(object? obj) => Equals(obj as Coins);

                    public override int GetHashCode() => HashCode.Combine(Gold, Silver);
                }
                """,
                """
                It prints `Typed Equals: True`, `Object Equals: True`, `Equal to null: False` and `Matching offer: 1`.

                - `purse.Equals(price)`: the argument is a `Coins`, so the compiler picks the typed method.
                - `purse.Equals(priceAsObject)`: the argument's type is `object`, so the object version runs, turns it back into `Coins` with `as`, and hands over.
                - `purse.Equals(null)`: both overloads could take null, and the compiler picks the more specific one, `Equals(Coins?)`, which returns false.
                - `Array.IndexOf` asks `EqualityComparer<Coins>.Default`, which sees `IEquatable<Coins>` and calls the typed method.

                Try changing the object version to `=> false;`. The second line turns `False` while the first stays `True`: two methods disagreeing, which is exactly what handing over prevents.
                """),
            new WorkedExample(
                "A struct, compared without boxing",
                """
                var camp = new GridPos(4, 2);
                GridPos[] path = [new GridPos(3, 2), new GridPos(4, 2), new GridPos(4, 3)];

                Console.WriteLine($"Same spot: {camp.Equals(new GridPos(4, 2))}");
                Console.WriteLine($"Camp is step {Array.IndexOf(path, camp)} of the path");

                readonly struct GridPos(int x, int y) : IEquatable<GridPos>
                {
                    public int X { get; } = x;
                    public int Y { get; } = y;

                    public bool Equals(GridPos other) => X == other.X && Y == other.Y;

                    public override bool Equals(object? obj) => obj is GridPos other && Equals(other);

                    public override int GetHashCode() => HashCode.Combine(X, Y);
                }
                """,
                """
                It prints `Same spot: True` and `Camp is step 1 of the path`.

                - The typed `Equals` takes `GridPos`, not `GridPos?`, because a struct can't be null.
                - The object version uses a type pattern, because `as` only works with types that can be null. When the pattern matches, it calls the typed version.
                - `Array.IndexOf` on a `GridPos[]` asks `EqualityComparer<GridPos>.Default`, which sees `IEquatable<GridPos>` and calls the typed `Equals` for each step, without boxing anything. Comparing through `Equals(object?)` would box a position every time.

                A `readonly record struct GridPos(int X, int Y);` would write all of this for you. Write it by hand when you need to control what's compared.
                """),
            new WorkedExample(
                "Which Equals runs?",
                """
                var ember = new Rune("ember");
                var alsoEmber = new Rune("ember");
                object asObject = alsoEmber;

                Console.WriteLine(ember.Equals(alsoEmber));
                Console.WriteLine(ember.Equals(asObject));

                sealed class Rune(string element) : IEquatable<Rune>
                {
                    public string Element { get; } = element;

                    public bool Equals(Rune? other)
                    {
                        Console.Write("typed: ");
                        return other is not null && Element == other.Element;
                    }

                    public override bool Equals(object? obj)
                    {
                        Console.Write("object, then ");
                        return Equals(obj as Rune);
                    }

                    public override int GetHashCode() => Element.GetHashCode();
                }
                """,
                """
                It prints `typed: True`, then `object, then typed: True`.

                Each `Equals` writes a word before it answers, so you can watch which one runs.

                - `ember.Equals(alsoEmber)` passes a `Rune`, so the compiler calls the typed version directly.
                - `ember.Equals(asObject)` passes an `object`, so the object version runs, and then hands over to the typed one. The comparing happens in one place only.

                Try calling `asObject.Equals(ember)`. The variable is an `object`, but `Equals(object?)` is virtual, so the rune's override still runs, and prints the same as the second line.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Key("bone");
                object b = new Key("bone");
                Console.WriteLine(a.Equals(b));

                sealed class Key(string material) : IEquatable<Key>
                {
                    public string Material { get; } = material;

                    public bool Equals(Key? other) => other is not null && Material == other.Material;
                }
                """,
                "What does this print?",
                ["False", "True", "Error CS0535", "It crashes"],
                0,
                "b's type is object, so the compiler picks Equals(object?). Key never overrode it, so object's version runs and compares references. This is why the object version should hand over to the typed one."),
            new PredictQuestion(
                """
                var a = new Coins(1, 0);
                var b = new Coins(0, 100);
                Console.WriteLine(a.Equals(b));

                sealed class Coins(int gold, int silver) : IEquatable<Coins>
                {
                    public int Gold { get; } = gold;
                    public int Silver { get; } = silver;
                    public int TotalSilver => Gold * 100 + Silver;

                    public bool Equals(Coins? other) => other is not null && TotalSilver == other.TotalSilver;
                    public override bool Equals(object? obj) => Equals(obj as Coins);
                    public override int GetHashCode() => TotalSilver.GetHashCode();
                }
                """,
                "What does this print?",
                ["True", "False", "Error: GetHashCode must use Gold and Silver", "It depends on the hash codes"],
                0,
                "Equality here means the same amount of money, and 1 gold is 100 silver. The hash code uses the same total, so equal amounts still get equal hash codes."),
            new PredictQuestion(
                """
                sealed class Torch(string name) : IEquatable<Torch>
                {
                    public string Name { get; } = name;

                    public bool Equals(object? other) => other is Torch torch && Name == torch.Name;
                }
                """,
                "What does the compiler say?",
                ["Error CS0535: there's no Equals(Torch?)", "Nothing: Equals(object?) counts as the interface's method", "Only warning CS0659", "Error CS0019"],
                0,
                "IEquatable<Torch> promises Equals(Torch?). A method taking object? is a different method, so the promise isn't kept. The compiler also warns CS0114, because this Equals hides object's."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Complete the set",
                Prompt = "`Torch` has its typed `Equals`, but `fromPack` is an `object`, so the program calls `Equals(object?)`, which is still `object`'s. Finish the set: override `Equals(object? obj)` to return `Equals(obj as Torch)`, and override `GetHashCode` with `HashCode.Combine(Name, Minutes)`. It should print `Same torch: True`.",
                StarterCode = """
                    var lit = new Torch("Pine torch", 30);
                    object fromPack = new Torch("Pine torch", 30);
                    Console.WriteLine($"Same torch: {lit.Equals(fromPack)}");

                    sealed class Torch(string name, int minutes) : IEquatable<Torch>
                    {
                        public string Name { get; } = name;
                        public int Minutes { get; } = minutes;

                        public bool Equals(Torch? other) =>
                            other is not null && Name == other.Name && Minutes == other.Minutes;
                    }
                    """,
                ExpectedOutput = "Same torch: True",
                MustContain = ["Equals(obj as Torch)", "public override int GetHashCode()"],
                Hint = "Two short methods. The object version hands over to the typed one, so the comparing stays in one place.",
                Solution = """
                    var lit = new Torch("Pine torch", 30);
                    object fromPack = new Torch("Pine torch", 30);
                    Console.WriteLine($"Same torch: {lit.Equals(fromPack)}");

                    sealed class Torch(string name, int minutes) : IEquatable<Torch>
                    {
                        public string Name { get; } = name;
                        public int Minutes { get; } = minutes;

                        public bool Equals(Torch? other) =>
                            other is not null && Name == other.Name && Minutes == other.Minutes;

                        public override bool Equals(object? obj) => Equals(obj as Torch);

                        public override int GetHashCode() => HashCode.Combine(Name, Minutes);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Herbs by name and zone",
                Prompt = "Moonleaf from Fenmarsh isn't the same herb as moonleaf from Ashford. Make `Herb` implement `IEquatable<Herb>` with the full set: `public bool Equals(Herb? other)` comparing `Name` and `Zone`, an `Equals(object?)` override that hands over to it, and `GetHashCode`. It should print `Fenmarsh moonleaf is in pocket 2`.",
                StarterCode = """
                    Herb[] satchel = [new Herb("Moonleaf", "Ashford"), new Herb("Bitterroot", "Fenmarsh"), new Herb("Moonleaf", "Fenmarsh")];
                    var wanted = new Herb("Moonleaf", "Fenmarsh");
                    Console.WriteLine($"Fenmarsh moonleaf is in pocket {Array.IndexOf(satchel, wanted)}");

                    sealed class Herb(string name, string zone)
                    {
                        public string Name { get; } = name;
                        public string Zone { get; } = zone;
                    }
                    """,
                ExpectedOutput = "Fenmarsh moonleaf is in pocket 2",
                MustContain = ["IEquatable<Herb>", "public bool Equals(Herb? other)", "public override bool Equals(object? obj)"],
                Hint = "Add : IEquatable<Herb> after the primary constructor. The typed Equals checks other is not null, then both values.",
                Solution = """
                    Herb[] satchel = [new Herb("Moonleaf", "Ashford"), new Herb("Bitterroot", "Fenmarsh"), new Herb("Moonleaf", "Fenmarsh")];
                    var wanted = new Herb("Moonleaf", "Fenmarsh");
                    Console.WriteLine($"Fenmarsh moonleaf is in pocket {Array.IndexOf(satchel, wanted)}");

                    sealed class Herb(string name, string zone) : IEquatable<Herb>
                    {
                        public string Name { get; } = name;
                        public string Zone { get; } = zone;

                        public bool Equals(Herb? other) => other is not null && Name == other.Name && Zone == other.Zone;

                        public override bool Equals(object? obj) => Equals(obj as Herb);

                        public override int GetHashCode() => HashCode.Combine(Name, Zone);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A struct that compares fast",
                Prompt = """
                    This already prints the right answers, through the `Equals` every struct inherits from `ValueType`, which boxes the other value to compare it. Make `DamageRange` implement `IEquatable<DamageRange>` with `public bool Equals(DamageRange other)`, an `Equals(object?)` override that uses `obj is DamageRange other && Equals(other)`, and `GetHashCode`. It should still print:

                    ```
                    Sword and axe hit alike: True
                    Sword and dagger hit alike: False
                    ```
                    """,
                StarterCode = """
                    var sword = new DamageRange(12, 18);
                    var axe = new DamageRange(12, 18);
                    var dagger = new DamageRange(6, 10);
                    Console.WriteLine($"Sword and axe hit alike: {sword.Equals(axe)}");
                    Console.WriteLine($"Sword and dagger hit alike: {sword.Equals(dagger)}");

                    readonly struct DamageRange(int min, int max)
                    {
                        public int Min { get; } = min;
                        public int Max { get; } = max;
                    }
                    """,
                ExpectedOutput = "Sword and axe hit alike: True\nSword and dagger hit alike: False",
                MustContain = ["IEquatable<DamageRange>", "public bool Equals(DamageRange other)", "obj is DamageRange other && Equals(other)"],
                Hint = "A struct can't be null, so the typed Equals takes DamageRange without a ?, and has no null check. as doesn't work with structs, which is why the object version uses a pattern.",
                Solution = """
                    var sword = new DamageRange(12, 18);
                    var axe = new DamageRange(12, 18);
                    var dagger = new DamageRange(6, 10);
                    Console.WriteLine($"Sword and axe hit alike: {sword.Equals(axe)}");
                    Console.WriteLine($"Sword and dagger hit alike: {sword.Equals(dagger)}");

                    readonly struct DamageRange(int min, int max) : IEquatable<DamageRange>
                    {
                        public int Min { get; } = min;
                        public int Max { get; } = max;

                        public bool Equals(DamageRange other) => Min == other.Min && Max == other.Max;

                        public override bool Equals(object? obj) => obj is DamageRange other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(Min, Max);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Let one decide",
                Prompt = """
                    The guild register knows each hireling by name, whatever level they've reached. The typed `Equals` compares names, but the object version compares names and levels, so the two disagree. Make the object version hand over to the typed one. It should print:

                    ```
                    Typed: True
                    Object: True
                    ```
                    """,
                StarterCode = """
                    var bram = new Hireling("Bram", 3);
                    var sameBram = new Hireling("Bram", 4);
                    object sameBramAsObject = sameBram;

                    Console.WriteLine($"Typed: {bram.Equals(sameBram)}");
                    Console.WriteLine($"Object: {bram.Equals(sameBramAsObject)}");

                    sealed class Hireling(string name, int level) : IEquatable<Hireling>
                    {
                        public string Name { get; } = name;
                        public int Level { get; set; } = level;

                        public bool Equals(Hireling? other) => other is not null && Name == other.Name;

                        public override bool Equals(object? obj) =>
                            obj is Hireling other && Name == other.Name && Level == other.Level;

                        public override int GetHashCode() => Name.GetHashCode();
                    }
                    """,
                ExpectedOutput = "Typed: True\nObject: True",
                MustContain = ["Equals(obj as Hireling)"],
                Hint = "When only one method compares, the two can never disagree. The object version needs one expression.",
                Solution = """
                    var bram = new Hireling("Bram", 3);
                    var sameBram = new Hireling("Bram", 4);
                    object sameBramAsObject = sameBram;

                    Console.WriteLine($"Typed: {bram.Equals(sameBram)}");
                    Console.WriteLine($"Object: {bram.Equals(sameBramAsObject)}");

                    sealed class Hireling(string name, int level) : IEquatable<Hireling>
                    {
                        public string Name { get; } = name;
                        public int Level { get; set; } = level;

                        public bool Equals(Hireling? other) => other is not null && Name == other.Name;

                        public override bool Equals(object? obj) => Equals(obj as Hireling);

                        public override int GetHashCode() => Name.GetHashCode();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Follow the calls",
                Prompt = """
                    Without running it, work out what this prints, and print the same three lines.

                    ```
                    var a = new Gem("Opal");
                    var b = new Gem("Opal");
                    object c = b;
                    Console.WriteLine(a.Equals(b));
                    Console.WriteLine(a.Equals(c));
                    Console.WriteLine(c.Equals(a));

                    sealed class Gem(string name) : IEquatable<Gem>
                    {
                        public string Name { get; } = name;

                        public bool Equals(Gem? other)
                        {
                            Console.Write("T ");
                            return other is not null && Name == other.Name;
                        }

                        public override bool Equals(object? obj)
                        {
                            Console.Write("O ");
                            return Equals(obj as Gem);
                        }

                        public override int GetHashCode() => Name.GetHashCode();
                    }
                    ```
                    """,
                StarterCode = "// Print what the program in the prompt prints.\n",
                ExpectedOutput = "T True\nO T True\nO T True",
                MustNotContain = ["Gem", "Equals"],
                Hint = "The argument's type picks the overload. For the last line, c's type is object, but Equals(object?) is virtual, so the gem's override runs. Each Equals writes its letter before the result is printed.",
                Solution = """
                    Console.WriteLine("T True");
                    Console.WriteLine("O T True");
                    Console.WriteLine("O T True");
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Equal by the amount",
                Prompt = """
                    In Emberfall, 1 gold is 100 silver, so 0 gold 150 silver is the same money as 1 gold 50 silver. Make `Coins` implement `IEquatable<Coins>` comparing `TotalSilver`, with an `Equals(object?)` override that hands over, and a `GetHashCode` built from `TotalSilver` too, so equal amounts get equal hash codes. It should print:

                    ```
                    0g 150s: accepted
                    1g 5s: refused
                    1g 50s: accepted
                    2g 0s: refused
                    ```
                    """,
                StarterCode = """
                    var price = new Coins(1, 50);
                    Coins[] offers = [new Coins(0, 150), new Coins(1, 5), new Coins(1, 50), new Coins(2, 0)];

                    foreach (var offer in offers)
                    {
                        Console.WriteLine($"{offer.Gold}g {offer.Silver}s: {(offer.Equals(price) ? "accepted" : "refused")}");
                    }

                    sealed class Coins(int gold, int silver)
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;
                        public int TotalSilver => Gold * 100 + Silver;
                    }
                    """,
                ExpectedOutput = "0g 150s: accepted\n1g 5s: refused\n1g 50s: accepted\n2g 0s: refused",
                MustContain = ["IEquatable<Coins>", "public override bool Equals(object? obj)", "public override int GetHashCode()"],
                MustNotContain = ["HashCode.Combine(Gold, Silver)"],
                Hint = "HashCode.Combine(Gold, Silver) would give 1g 50s and 0g 150s different hash codes, although they're equal. Hash the one value Equals compares: TotalSilver.GetHashCode().",
                Solution = """
                    var price = new Coins(1, 50);
                    Coins[] offers = [new Coins(0, 150), new Coins(1, 5), new Coins(1, 50), new Coins(2, 0)];

                    foreach (var offer in offers)
                    {
                        Console.WriteLine($"{offer.Gold}g {offer.Silver}s: {(offer.Equals(price) ? "accepted" : "refused")}");
                    }

                    sealed class Coins(int gold, int silver) : IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;
                        public int TotalSilver => Gold * 100 + Silver;

                        public bool Equals(Coins? other) => other is not null && TotalSilver == other.TotalSilver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => TotalSilver.GetHashCode();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A record does it for you",
                Prompt = """
                    This hand-written set compares every value `Waypoint` has, which is exactly what a record writes for you. Replace the whole class with one line, `sealed record Waypoint(string Zone, int X, int Y);`. The search still works, and the record's `ToString` improves the last line. It should print:

                    ```
                    Waystone 1 is unlocked
                    Waypoint { Zone = Fenmarsh, X = 4, Y = 9 }
                    ```
                    """,
                StarterCode = """
                    Waypoint[] unlocked = [new Waypoint("Ashford", 12, 30), new Waypoint("Fenmarsh", 4, 9)];
                    var target = new Waypoint("Fenmarsh", 4, 9);
                    Console.WriteLine($"Waystone {Array.IndexOf(unlocked, target)} is unlocked");
                    Console.WriteLine(target);

                    sealed class Waypoint(string zone, int x, int y) : IEquatable<Waypoint>
                    {
                        public string Zone { get; } = zone;
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(Waypoint? other) =>
                            other is not null && Zone == other.Zone && X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => Equals(obj as Waypoint);

                        public override int GetHashCode() => HashCode.Combine(Zone, X, Y);
                    }
                    """,
                ExpectedOutput = "Waystone 1 is unlocked\nWaypoint { Zone = Fenmarsh, X = 4, Y = 9 }",
                MustContain = ["record Waypoint("],
                MustNotContain = ["IEquatable"],
                Hint = "A positional record makes the properties, the constructor, the full equality set and ToString from that one line. The statements at the top don't change.",
                Solution = """
                    Waypoint[] unlocked = [new Waypoint("Ashford", 12, 30), new Waypoint("Fenmarsh", 4, 9)];
                    var target = new Waypoint("Fenmarsh", 4, 9);
                    Console.WriteLine($"Waystone {Array.IndexOf(unlocked, target)} is unlocked");
                    Console.WriteLine(target);

                    sealed record Waypoint(string Zone, int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.10.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "IDs in any case",
                Prompt = """
                    Quest data names each quest giver by NPC ID, but the writers typed some IDs in lower case. An `Npc` is known by its ID alone, ignoring case. Give `Npc` the full set: implement `IEquatable<Npc>` comparing `Id` with `string.Equals(..., StringComparison.OrdinalIgnoreCase)`, override `Equals(object?)` to hand over with `Equals(obj as Npc)`, and override `GetHashCode` with `Id.GetHashCode(StringComparison.OrdinalIgnoreCase)`, so IDs that differ only in case get the same hash code. It should print:

                    ```
                    z01-n003: Sister Ilsabet
                    Z01-N001: Marta the innkeeper
                    Z01-N009: not in Ashford
                    ```
                    """,
                StarterCode = """
                    Npc[] ashford =
                    [
                        new Npc("Z01-N001", "Marta the innkeeper"),
                        new Npc("Z01-N002", "Old Fenwick"),
                        new Npc("Z01-N003", "Sister Ilsabet"),
                    ];

                    Npc[] questGivers = [new Npc("z01-n003", "?"), new Npc("Z01-N001", "?"), new Npc("Z01-N009", "?")];

                    foreach (var giver in questGivers)
                    {
                        int index = Array.IndexOf(ashford, giver);
                        Console.WriteLine(index >= 0 ? $"{giver.Id}: {ashford[index].Name}" : $"{giver.Id}: not in Ashford");
                    }

                    sealed class Npc(string id, string name)
                    {
                        public string Id { get; } = id;
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "z01-n003: Sister Ilsabet\nZ01-N001: Marta the innkeeper\nZ01-N009: not in Ashford",
                MustContain = ["IEquatable<Npc>", "StringComparison.OrdinalIgnoreCase", "Equals(obj as Npc)", "Id.GetHashCode(StringComparison.OrdinalIgnoreCase)"],
                Hint = "Name isn't part of equality at all: the quest data doesn't even know it. Id.GetHashCode() would give z01-n003 and Z01-N003 different hash codes, although they're equal, so the hash must ignore case too.",
                Solution = """
                    Npc[] ashford =
                    [
                        new Npc("Z01-N001", "Marta the innkeeper"),
                        new Npc("Z01-N002", "Old Fenwick"),
                        new Npc("Z01-N003", "Sister Ilsabet"),
                    ];

                    Npc[] questGivers = [new Npc("z01-n003", "?"), new Npc("Z01-N001", "?"), new Npc("Z01-N009", "?")];

                    foreach (var giver in questGivers)
                    {
                        int index = Array.IndexOf(ashford, giver);
                        Console.WriteLine(index >= 0 ? $"{giver.Id}: {ashford[index].Name}" : $"{giver.Id}: not in Ashford");
                    }

                    sealed class Npc(string id, string name) : IEquatable<Npc>
                    {
                        public string Id { get; } = id;
                        public string Name { get; } = name;

                        public bool Equals(Npc? other) =>
                            other is not null && string.Equals(Id, other.Id, StringComparison.OrdinalIgnoreCase);

                        public override bool Equals(object? obj) => Equals(obj as Npc);

                        public override int GetHashCode() => Id.GetHashCode(StringComparison.OrdinalIgnoreCase);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.3.d1",
                Prompt = "This should print `Found the moonleaf in pocket 1`. The compiler says **CS0535**: 'Herb' does not implement interface member 'IEquatable<Herb>.Equals(Herb?)'. There is a typed `Equals`, but it takes the wrong type.",
                BrokenCode = """
                    Herb[] satchel = [new Herb("Bitterroot"), new Herb("Moonleaf")];
                    Console.WriteLine($"Found the moonleaf in pocket {Array.IndexOf(satchel, new Herb("Moonleaf"))}");

                    sealed class Herb(string name) : IEquatable<Herb>
                    {
                        public string Name { get; } = name;

                        public bool Equals(string? otherName) => Name == otherName;

                        public override bool Equals(object? obj) => obj is Herb other && Name == other.Name;

                        public override int GetHashCode() => Name.GetHashCode();
                    }
                    """,
                ExpectedOutput = "Found the moonleaf in pocket 1",
                Hint = "IEquatable<Herb> means equatable with a Herb, so the typed Equals must take a Herb?. Once it does, let the object version hand over to it.",
                Solution = """
                    Herb[] satchel = [new Herb("Bitterroot"), new Herb("Moonleaf")];
                    Console.WriteLine($"Found the moonleaf in pocket {Array.IndexOf(satchel, new Herb("Moonleaf"))}");

                    sealed class Herb(string name) : IEquatable<Herb>
                    {
                        public string Name { get; } = name;

                        public bool Equals(Herb? other) => other is not null && Name == other.Name;

                        public override bool Equals(object? obj) => Equals(obj as Herb);

                        public override int GetHashCode() => Name.GetHashCode();
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.3.d2",
                Prompt = "This should print `The well is step 1`. The compiler says **CS0077**: The as operator must be used with a reference type or nullable type ('GridPos' is a non-nullable value type).",
                BrokenCode = """
                    var well = new GridPos(5, 1);
                    GridPos[] path = [new GridPos(4, 1), new GridPos(5, 1)];
                    Console.WriteLine($"The well is step {Array.IndexOf(path, well)}");

                    readonly struct GridPos(int x, int y) : IEquatable<GridPos>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(GridPos other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => Equals(obj as GridPos);

                        public override int GetHashCode() => HashCode.Combine(X, Y);
                    }
                    """,
                ExpectedOutput = "The well is step 1",
                Hint = "as gives null when it fails, and a struct can't be null. A type pattern tests and converts in one step instead.",
                Solution = """
                    var well = new GridPos(5, 1);
                    GridPos[] path = [new GridPos(4, 1), new GridPos(5, 1)];
                    Console.WriteLine($"The well is step {Array.IndexOf(path, well)}");

                    readonly struct GridPos(int x, int y) : IEquatable<GridPos>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(GridPos other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => obj is GridPos other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(X, Y);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why implement `IEquatable<T>` when `Equals(object?)` already works?",
                null,
                ["The typed Equals needs no type check, and structs aren't boxed to be compared", "Equals(object?) doesn't work for classes", "It makes == compare values", "GetHashCode won't compile without it"],
                0,
                "The compiler has already checked the argument's type, and .NET's comparers call the typed method directly, with no boxing for structs."),
            new QuizQuestion(
                "In the full set for a class, what should `Equals(object? obj)` do?",
                null,
                ["Hand over to the typed Equals, with Equals(obj as T)", "Compare the values again, its own way", "Return false, because the typed one is used instead", "Call GetHashCode and compare the results"],
                0,
                "With one method doing the comparing, the two Equals methods can never disagree."),
            new QuizQuestion(
                "`object x = otherCoins;` Which overload does the compiler choose for `coins.Equals(x)`?",
                null,
                ["Equals(object?)", "Equals(Coins?)", "The one declared first in the class", "Neither: it compares references"],
                0,
                "Overloads are chosen from the argument's declared type, and an object can't be passed as Coins? without a cast."),
            new QuizQuestion(
                "Which of these implement `IEquatable<T>` for you?",
                null,
                ["Records and record structs", "Every class", "Plain structs", "Arrays"],
                0,
                "The compiler writes the typed Equals, the Equals(object?) override and GetHashCode for every record and record struct."),
            new QuizQuestion(
                "For a struct, how should `Equals(object? obj)` call the typed version?",
                null,
                ["obj is GridPos other && Equals(other)", "Equals(obj as GridPos)", "Equals((GridPos)obj)", "base.Equals(obj)"],
                0,
                "as doesn't work with a struct (CS0077), and a cast throws for null or another type. The type pattern is false in both cases."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.3.c1", "The full set for value equality", "Implement IEquatable<T> with a typed Equals that compares, override Equals(object?) to hand over to it, and override GetHashCode with the same values."),
            new RecapCard("2.10.3.c2", "Why does IEquatable<T> matter most for structs?", "Equals(object?) boxes the struct for every comparison. The typed Equals takes it as it is, and .NET's comparers call it directly."),
            new RecapCard("2.10.3.c3", "Who calls the typed Equals?", "EqualityComparer<T>.Default, which Array.IndexOf, lists, dictionaries and sets use; and the compiler, when the argument's type is T."),
            new RecapCard("2.10.3.c4", "How does a struct's Equals(object?) hand over?", "obj is GridPos other && Equals(other). as doesn't work with structs."),
        ],
    };

    private static LessonContent EqualityOperators() => new()
    {
        LessonId = "2.10.4",
        Concept = """
            You've given a class value equality with `Equals`, but `==` still asks "the same object?" Two answers to one question is a trap: sooner or later someone writes `if (paid == price)` and gets the wrong one. For a type with value equality, give `==` and `!=` the same meaning by **overloading** them: writing your own version of an operator for your type.

            Think of `==` as the question asked out loud at the counter, and `Equals` as the one written in the rulebook. If the rulebook says two purses of 3 gold are equal but the clerk at the counter says they aren't, someone will believe the wrong one. Teach the clerk to read the rulebook.

            **Declaring them.** An operator is a `public static` method whose name is the keyword `operator` followed by the symbol:

            ```
            public static bool operator ==(Coins? left, Coins? right) =>
                left is null ? right is null : left.Equals(right);

            public static bool operator !=(Coins? left, Coins? right) => !(left == right);
            ```

            - `==` deals with null first: two nulls are equal, a null and some coins aren't, and otherwise it asks `Equals`. So `==` can never disagree with `Equals`.
            - `!=` is defined as "not `==`", so it can never disagree either.
            - The parameters are `Coins?`, because either side might be null.

            **The rules:**

            - Operators must be `public` and `static`.
            - At least one parameter must be the type you're writing (**CS0563**). You can't change what `==` means for two `int`s.
            - `==` and `!=` come as a pair. Write one without the other and you get **CS0216**.
            - Overloading them without overriding `Equals` and `GetHashCode` gives warnings **CS0660** and **CS0661**: write the whole set.

            **Use `is null` inside.** Inside your `==`, never write `left == null`. That calls your own `==`, which calls itself again, forever, until the program dies of a stack overflow (lesson 1.14.4), which can close Sharpen too. `is null` always checks the reference directly. Outside, `x is null` is also the safest way to test for null, because no type's `==` can change what it means (as lesson 1.12.3 promised).

            **Structs.** A struct can't be null, so its operators take the struct itself and just ask `Equals`:

            ```
            public static bool operator ==(GridPos left, GridPos right) => left.Equals(right);
            public static bool operator !=(GridPos left, GridPos right) => !left.Equals(right);
            ```

            That gives a struct the `==` it was missing (**CS0019**). Records and record structs already have both, generated from their equality, and C# doesn't let you write your own there.

            **Chosen at compile time.** Operators are static, so the compiler picks one from the types it can see (lesson 2.9.8). Two `Coins` variables use your `==`. Two `object` variables holding coins use `object`'s, which compares references. `Equals` is virtual, so it doesn't have this trap.

            **When to overload.** Only for types that behave like values: small, unchangeable, with value equality, such as coins, a map position or a damage range. A hero or a companion has an identity, so leave its `==` comparing references, and `==` keeps meaning "this very one".

            **Errors to know:**

            - **CS0216**: The operator 'Coins.operator ==(Coins?, Coins?)' requires a matching operator '!=' to also be defined.
            - **CS0563**: One of the parameters of a binary operator must be the containing type.
            - **CS0660** and **CS0661** (warnings): the type defines operator == or operator != but doesn't override `Equals` or `GetHashCode`.
            """,
        UnderTheHood = """
            **Operators are methods.** `operator ==` compiles to a static method named `op_Equality`, and `!=` to `op_Inequality`. When the compiler meets `a == b`, it looks for `op_Equality` methods on the types of `a` and `b`, picks the best by overload resolution (lesson 1.13.2), and emits an ordinary method call. When there's none, `==` on two references compiles to a direct comparison of the two addresses.

            **Why `is null` is safe.** `x is null` compiles to a plain check of the reference, never to a call to `op_Equality`, and so does `is not null`. That makes it the standard way to test for null in code that might meet a type with its own `==`, and the only safe way inside that `==`.

            **Lifted operators.** Once a struct `GridPos` has `==`, the compiler also lets you use it on `GridPos?`, a nullable struct (lesson 2.13.2). It "lifts" your operator: two nulls are equal, one null is unequal, and otherwise it unwraps the values and calls yours.

            **The blind spot.** Static methods can't be virtual, so a variable typed as `object`, or as an interface your type implements, has no idea your `op_Equality` exists, and compares references. Generic code (unit 2.14) has the same blind spot, which is why it compares with `Equals` and `EqualityComparer<T>.Default`, never with `==`.

            **Strings work this way.** `string` declares an `operator ==` that compares the text, which is why `==` on two strings compares characters, and why a string and an `object` compared with `==` are compared by reference instead. The compiler even warns about a possible unintended reference comparison when one side is a string and the other an `object`.
            """,
        Examples =
        [
            new WorkedExample(
                "Coins with an == that agrees",
                """
                var purse = new Coins(3, 20);
                var price = new Coins(3, 20);
                Coins? nothing = null;

                Console.WriteLine($"purse == price: {purse == price}");
                Console.WriteLine($"purse != price: {purse != price}");
                Console.WriteLine($"purse == nothing: {purse == nothing}");
                Console.WriteLine($"nothing is null: {nothing is null}");

                sealed class Coins(int gold, int silver) : IEquatable<Coins>
                {
                    public int Gold { get; } = gold;
                    public int Silver { get; } = silver;

                    public bool Equals(Coins? other) =>
                        other is not null && Gold == other.Gold && Silver == other.Silver;

                    public override bool Equals(object? obj) => Equals(obj as Coins);

                    public override int GetHashCode() => HashCode.Combine(Gold, Silver);

                    public static bool operator ==(Coins? left, Coins? right) =>
                        left is null ? right is null : left.Equals(right);

                    public static bool operator !=(Coins? left, Coins? right) => !(left == right);
                }
                """,
                """
                It prints `purse == price: True`, `purse != price: False`, `purse == nothing: False` and `nothing is null: True`.

                - `purse == price`: both are `Coins`, so the compiler calls your `==`. `purse` isn't null, so it asks `Equals`, which compares the values.
                - `!=` is just the opposite of `==`.
                - `purse == nothing`: `left` isn't null, so `Equals(null)` runs, and the typed `Equals` says false to null.
                - `nothing is null` doesn't call your operator at all.

                This is the complete value-equality set for a class: `IEquatable<T>`, the two `Equals` methods, `GetHashCode`, `==` and `!=`. Try deleting the `!=` operator and read error CS0216.
                """),
            new WorkedExample(
                "A struct gets its ==",
                """
                var hero = new GridPos(3, 7);
                var shrine = new GridPos(3, 7);
                var well = new GridPos(5, 1);

                Console.WriteLine($"On the shrine: {hero == shrine}");
                Console.WriteLine($"Away from the well: {hero != well}");

                readonly struct GridPos(int x, int y) : IEquatable<GridPos>
                {
                    public int X { get; } = x;
                    public int Y { get; } = y;

                    public bool Equals(GridPos other) => X == other.X && Y == other.Y;

                    public override bool Equals(object? obj) => obj is GridPos other && Equals(other);

                    public override int GetHashCode() => HashCode.Combine(X, Y);

                    public static bool operator ==(GridPos left, GridPos right) => left.Equals(right);

                    public static bool operator !=(GridPos left, GridPos right) => !left.Equals(right);
                }
                """,
                """
                It prints `On the shrine: True` and `Away from the well: True`.

                A plain struct has no `==` at all. These two operators add it, and because a struct can't be null, they skip the null checks and ask `Equals` straight away.

                Try deleting both operators: `hero == shrine` becomes error CS0019. Then try replacing the whole struct with `readonly record struct GridPos(int X, int Y);`, which writes the full set, operators included.
                """),
            new WorkedExample(
                "The variable's type picks the operator",
                """
                var price = new Coins(3, 20);
                var paid = new Coins(3, 20);
                object priceAsObject = price;
                object paidAsObject = paid;

                Console.WriteLine($"As Coins: {paid == price}");
                Console.WriteLine($"As object: {paidAsObject == priceAsObject}");
                Console.WriteLine($"As object, with Equals: {paidAsObject.Equals(priceAsObject)}");

                sealed class Coins(int gold, int silver) : IEquatable<Coins>
                {
                    public int Gold { get; } = gold;
                    public int Silver { get; } = silver;

                    public bool Equals(Coins? other) =>
                        other is not null && Gold == other.Gold && Silver == other.Silver;

                    public override bool Equals(object? obj) => Equals(obj as Coins);

                    public override int GetHashCode() => HashCode.Combine(Gold, Silver);

                    public static bool operator ==(Coins? left, Coins? right) =>
                        left is null ? right is null : left.Equals(right);

                    public static bool operator !=(Coins? left, Coins? right) => !(left == right);
                }
                """,
                """
                It prints `As Coins: True`, `As object: False` and `As object, with Equals: True`.

                - With two `Coins` variables, the compiler sees your `==` and calls it.
                - With two `object` variables, the compiler only knows they're objects. Your operator is a static method on `Coins`, invisible from there, so it uses `object`'s `==`, which compares references.
                - `Equals` is virtual, so the call through `object` still reaches the coins' own `Equals`.

                The objects are the same in all three lines; only the variables' types differ. When code might hold your values as `object`, compare them with `Equals`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Rune("fire");
                var b = new Rune("fire");
                Console.WriteLine(a.Equals(b));
                Console.WriteLine(a == b);

                sealed class Rune(string element) : IEquatable<Rune>
                {
                    public string Element { get; } = element;

                    public bool Equals(Rune? other) => other is not null && Element == other.Element;
                    public override bool Equals(object? obj) => Equals(obj as Rune);
                    public override int GetHashCode() => Element.GetHashCode();
                }
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "Error CS0019: Rune has no =="],
                0,
                "Equals compares values, but this class never declared ==, so == still compares references. These are two objects."),
            new PredictQuestion(
                """
                sealed class Gem(int value)
                {
                    public int Value { get; } = value;

                    public static bool operator ==(Gem? left, Gem? right) =>
                        left is null ? right is null : right is not null && left.Value == right.Value;
                }
                """,
                "What does the compiler say?",
                ["Error CS0216: == needs a matching !=", "Nothing: != is made from == automatically", "Error CS0563", "Only warning CS0659"],
                0,
                "== and != must be declared together. The compiler also warns CS0660 and CS0661, because Equals and GetHashCode weren't overridden to match."),
            new PredictQuestion(
                """
                string first = "Ash";
                string town = first + "ford";
                object signpost = "Ashford";
                Console.WriteLine(town == signpost);
                Console.WriteLine(town.Equals(signpost));
                """,
                "What does this print?",
                ["False, then True", "True, then True", "True, then False", "An error: a string can't be compared with an object"],
                0,
                "string's == needs two strings, and signpost is an object, so the compiler uses object's ==, which compares references, and warns about it. Equals is virtual, so it compares the text."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Make == agree",
                Prompt = """
                    `Coins` has value equality through `Equals`, but `==` still compares references. Add `public static bool operator ==(Coins? left, Coins? right)` that returns `left is null ? right is null : left.Equals(right)`, and `public static bool operator !=(Coins? left, Coins? right)` that returns `!(left == right)`. It should print:

                    ```
                    Price paid: True
                    Tip is the price: False
                    Tip differs: True
                    ```
                    """,
                StarterCode = """
                    var price = new Coins(2, 40);
                    var paid = new Coins(2, 40);
                    var tip = new Coins(0, 10);

                    Console.WriteLine($"Price paid: {paid == price}");
                    Console.WriteLine($"Tip is the price: {tip == price}");
                    Console.WriteLine($"Tip differs: {tip != price}");

                    sealed class Coins(int gold, int silver) : IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;

                        public bool Equals(Coins? other) =>
                            other is not null && Gold == other.Gold && Silver == other.Silver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);
                    }
                    """,
                ExpectedOutput = "Price paid: True\nTip is the price: False\nTip differs: True",
                MustContain = ["public static bool operator ==(Coins? left, Coins? right)", "public static bool operator !=(Coins? left, Coins? right)"],
                Hint = "Both operators go inside the class, after GetHashCode. Use is null, never == null, inside your ==.",
                Solution = """
                    var price = new Coins(2, 40);
                    var paid = new Coins(2, 40);
                    var tip = new Coins(0, 10);

                    Console.WriteLine($"Price paid: {paid == price}");
                    Console.WriteLine($"Tip is the price: {tip == price}");
                    Console.WriteLine($"Tip differs: {tip != price}");

                    sealed class Coins(int gold, int silver) : IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;

                        public bool Equals(Coins? other) =>
                            other is not null && Gold == other.Gold && Silver == other.Silver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);

                        public static bool operator ==(Coins? left, Coins? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Coins? left, Coins? right) => !(left == right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The missing partner",
                Prompt = "The compiler says **CS0216**: The operator 'Banner.operator ==(Banner?, Banner?)' requires a matching operator '!=' to also be defined. Add the `!=` operator, defined as the opposite of `==`. It should print `Allies: True` and `Rivals: True`.",
                StarterCode = """
                    var mine = new Banner("Ember Guard");
                    var theirs = new Banner("Ember Guard");
                    var rivals = new Banner("Salt Wardens");
                    Console.WriteLine($"Allies: {mine == theirs}");
                    Console.WriteLine($"Rivals: {mine != rivals}");

                    sealed class Banner(string guild) : IEquatable<Banner>
                    {
                        public string Guild { get; } = guild;

                        public bool Equals(Banner? other) => other is not null && Guild == other.Guild;

                        public override bool Equals(object? obj) => Equals(obj as Banner);

                        public override int GetHashCode() => Guild.GetHashCode();

                        public static bool operator ==(Banner? left, Banner? right) =>
                            left is null ? right is null : left.Equals(right);
                    }
                    """,
                ExpectedOutput = "Allies: True\nRivals: True",
                MustContain = ["operator !=(Banner? left, Banner? right)"],
                Hint = "Copy the == declaration's first line, change the symbol, and make the body !(left == right).",
                Solution = """
                    var mine = new Banner("Ember Guard");
                    var theirs = new Banner("Ember Guard");
                    var rivals = new Banner("Salt Wardens");
                    Console.WriteLine($"Allies: {mine == theirs}");
                    Console.WriteLine($"Rivals: {mine != rivals}");

                    sealed class Banner(string guild) : IEquatable<Banner>
                    {
                        public string Guild { get; } = guild;

                        public bool Equals(Banner? other) => other is not null && Guild == other.Guild;

                        public override bool Equals(object? obj) => Equals(obj as Banner);

                        public override int GetHashCode() => Guild.GetHashCode();

                        public static bool operator ==(Banner? left, Banner? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Banner? left, Banner? right) => !(left == right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Null on either side",
                Prompt = """
                    No reward has been chosen yet, so `reward` is null, and this `==` crashes with **NullReferenceException** the moment null is on its left. Rewrite the `==` operator as `left is null ? right is null : left.Equals(right)`. It should print:

                    ```
                    price == reward: False
                    reward == price: False
                    reward == bonus: True
                    ```
                    """,
                StarterCode = """
                    Coins? reward = null;
                    Coins? bonus = null;
                    var price = new Coins(1, 0);

                    Console.WriteLine($"price == reward: {price == reward}");
                    Console.WriteLine($"reward == price: {reward == price}");
                    Console.WriteLine($"reward == bonus: {reward == bonus}");

                    sealed class Coins(int gold, int silver) : IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;

                        public bool Equals(Coins? other) =>
                            other is not null && Gold == other.Gold && Silver == other.Silver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);

                        public static bool operator ==(Coins? left, Coins? right) => left.Equals(right);

                        public static bool operator !=(Coins? left, Coins? right) => !(left == right);
                    }
                    """,
                ExpectedOutput = "price == reward: False\nreward == price: False\nreward == bonus: True",
                MustContain = ["left is null"],
                MustNotContain = ["left == null"],
                Hint = "When left is null, the answer depends only on whether right is null too. Testing left == null inside == would call the same operator again, forever.",
                Solution = """
                    Coins? reward = null;
                    Coins? bonus = null;
                    var price = new Coins(1, 0);

                    Console.WriteLine($"price == reward: {price == reward}");
                    Console.WriteLine($"reward == price: {reward == price}");
                    Console.WriteLine($"reward == bonus: {reward == bonus}");

                    sealed class Coins(int gold, int silver) : IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;

                        public bool Equals(Coins? other) =>
                            other is not null && Gold == other.Gold && Silver == other.Silver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);

                        public static bool operator ==(Coins? left, Coins? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Coins? left, Coins? right) => !(left == right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e4",
                Tier = ExerciseTier.Core,
                Title = "A struct's ==",
                Prompt = """
                    `DamageRange` has the full `IEquatable<DamageRange>` set, but `==` is error **CS0019**, because a plain struct has none. Add `public static bool operator ==(DamageRange left, DamageRange right)` and the matching `!=`, both asking `Equals`. It should print:

                    ```
                    Sword and axe hit alike: True
                    Sword and dagger differ: True
                    ```
                    """,
                StarterCode = """
                    var sword = new DamageRange(12, 18);
                    var axe = new DamageRange(12, 18);
                    var dagger = new DamageRange(6, 10);
                    Console.WriteLine($"Sword and axe hit alike: {sword == axe}");
                    Console.WriteLine($"Sword and dagger differ: {sword != dagger}");

                    readonly struct DamageRange(int min, int max) : IEquatable<DamageRange>
                    {
                        public int Min { get; } = min;
                        public int Max { get; } = max;

                        public bool Equals(DamageRange other) => Min == other.Min && Max == other.Max;

                        public override bool Equals(object? obj) => obj is DamageRange other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(Min, Max);
                    }
                    """,
                ExpectedOutput = "Sword and axe hit alike: True\nSword and dagger differ: True",
                MustContain = ["operator ==(DamageRange left, DamageRange right)", "operator !=(DamageRange left, DamageRange right)"],
                Hint = "A struct can't be null, so there's nothing to check: => left.Equals(right) for ==, and => !left.Equals(right) for !=.",
                Solution = """
                    var sword = new DamageRange(12, 18);
                    var axe = new DamageRange(12, 18);
                    var dagger = new DamageRange(6, 10);
                    Console.WriteLine($"Sword and axe hit alike: {sword == axe}");
                    Console.WriteLine($"Sword and dagger differ: {sword != dagger}");

                    readonly struct DamageRange(int min, int max) : IEquatable<DamageRange>
                    {
                        public int Min { get; } = min;
                        public int Max { get; } = max;

                        public bool Equals(DamageRange other) => Min == other.Min && Max == other.Max;

                        public override bool Equals(object? obj) => obj is DamageRange other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(Min, Max);

                        public static bool operator ==(DamageRange left, DamageRange right) => left.Equals(right);

                        public static bool operator !=(DamageRange left, DamageRange right) => !left.Equals(right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Read it like the compiler",
                Prompt = """
                    `Coins` is the class from this lesson's first example, with the full set: `IEquatable<Coins>`, both `Equals` methods, `GetHashCode`, `==` and `!=`. Without running it, work out what this prints, and print the same line.

                    ```
                    var a = new Coins(1, 5);
                    var b = new Coins(1, 5);
                    object c = a;
                    object d = b;
                    Console.WriteLine($"{a == b} {c == d} {c.Equals(d)} {a != b}");
                    ```
                    """,
                StarterCode = "// Print what the program in the prompt prints.\n",
                ExpectedOutput = "True False True False",
                MustNotContain = ["Coins", "=="],
                Hint = "Operators are chosen from the variables' types when the program is compiled. Equals is chosen from the object's real type while it runs.",
                Solution = "Console.WriteLine(\"True False True False\");",
            },
            new Exercise
            {
                Id = "2.10.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Companions keep their identity",
                Prompt = "Two hirelings are both called Bram, and you picked the first one. But someone gave `Companion` value equality, operators and all, so `==` can't tell the two Brams apart and the program says you picked the second. A companion has an identity, so `==` should mean \"this very one\". Delete `IEquatable<Companion>`, both `Equals` methods, `GetHashCode` and both operators, leaving `Name`. It should print `You picked the first Bram.`",
                StarterCode = """
                    var firstBram = new Companion("Bram");
                    var secondBram = new Companion("Bram");
                    Companion picked = firstBram;

                    Console.WriteLine(picked == secondBram ? "You picked the second Bram." : "You picked the first Bram.");

                    sealed class Companion(string name) : IEquatable<Companion>
                    {
                        public string Name { get; } = name;

                        public bool Equals(Companion? other) => other is not null && Name == other.Name;

                        public override bool Equals(object? obj) => Equals(obj as Companion);

                        public override int GetHashCode() => Name.GetHashCode();

                        public static bool operator ==(Companion? left, Companion? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Companion? left, Companion? right) => !(left == right);
                    }
                    """,
                ExpectedOutput = "You picked the first Bram.",
                MustNotContain = ["operator", "IEquatable"],
                Hint = "Without any of those members, a class's == compares references again, and picked is firstBram, not secondBram.",
                Solution = """
                    var firstBram = new Companion("Bram");
                    var secondBram = new Companion("Bram");
                    Companion picked = firstBram;

                    Console.WriteLine(picked == secondBram ? "You picked the second Bram." : "You picked the first Bram.");

                    sealed class Companion(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Not equal means not ==",
                Prompt = "The two houses are rivals, so this should print `Rivals: True` and `Allies: True`. It prints `Rivals: False`, because `!=` was copied from `==` and never changed: both operators say the same thing. Define `!=` as `!(left == right)`, so it can never disagree with `==`.",
                StarterCode = """
                    var mine = new Crest("House Varrow");
                    var rival = new Crest("House Teel");
                    Console.WriteLine($"Rivals: {mine != rival}");
                    Console.WriteLine($"Allies: {mine == new Crest("House Varrow")}");

                    sealed class Crest(string house) : IEquatable<Crest>
                    {
                        public string House { get; } = house;

                        public bool Equals(Crest? other) => other is not null && House == other.House;

                        public override bool Equals(object? obj) => Equals(obj as Crest);

                        public override int GetHashCode() => House.GetHashCode();

                        public static bool operator ==(Crest? left, Crest? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Crest? left, Crest? right) =>
                            left is null ? right is null : left.Equals(right);
                    }
                    """,
                ExpectedOutput = "Rivals: True\nAllies: True",
                MustContain = ["!(left == right)"],
                Hint = "!= should be written in terms of ==, not as a second copy of the logic. Then a fix to one fixes both.",
                Solution = """
                    var mine = new Crest("House Varrow");
                    var rival = new Crest("House Teel");
                    Console.WriteLine($"Rivals: {mine != rival}");
                    Console.WriteLine($"Allies: {mine == new Crest("House Varrow")}");

                    sealed class Crest(string house) : IEquatable<Crest>
                    {
                        public string House { get; } = house;

                        public bool Equals(Crest? other) => other is not null && House == other.House;

                        public override bool Equals(object? obj) => Equals(obj as Crest);

                        public override int GetHashCode() => House.GetHashCode();

                        public static bool operator ==(Crest? left, Crest? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Crest? left, Crest? right) => !(left == right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The rune lock",
                Prompt = """
                    The vault door has three rune sockets. `Rune` is a struct, so the `!=` in the loop is error **CS0019**. Give `Rune` the full set: implement `IEquatable<Rune>` with `public bool Equals(Rune other)`, override `Equals(object?)` and `GetHashCode`, and add `==` and `!=`. Two runes are equal when the element and the power both match. It should print:

                    ```
                    Socket 1: correct
                    Socket 2: wrong rune
                    Socket 3: correct
                    The door stays shut.
                    ```
                    """,
                StarterCode = """
                    Rune[] combination = [new Rune("fire", 3), new Rune("frost", 1), new Rune("storm", 2)];
                    Rune[] entered = [new Rune("fire", 3), new Rune("frost", 2), new Rune("storm", 2)];

                    bool open = true;
                    for (int i = 0; i < combination.Length; i++)
                    {
                        if (entered[i] != combination[i])
                        {
                            Console.WriteLine($"Socket {i + 1}: wrong rune");
                            open = false;
                        }
                        else
                        {
                            Console.WriteLine($"Socket {i + 1}: correct");
                        }
                    }
                    Console.WriteLine(open ? "The door grinds open." : "The door stays shut.");

                    readonly struct Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;
                    }
                    """,
                ExpectedOutput = "Socket 1: correct\nSocket 2: wrong rune\nSocket 3: correct\nThe door stays shut.",
                MustContain = ["IEquatable<Rune>", "public bool Equals(Rune other)", "operator ==(Rune left, Rune right)", "operator !=(Rune left, Rune right)"],
                MustNotContain = ["record"],
                Hint = "Follow the struct pattern: the typed Equals compares both values, the object version uses obj is Rune other && Equals(other), GetHashCode uses HashCode.Combine(Element, Power), and both operators ask Equals.",
                Solution = """
                    Rune[] combination = [new Rune("fire", 3), new Rune("frost", 1), new Rune("storm", 2)];
                    Rune[] entered = [new Rune("fire", 3), new Rune("frost", 2), new Rune("storm", 2)];

                    bool open = true;
                    for (int i = 0; i < combination.Length; i++)
                    {
                        if (entered[i] != combination[i])
                        {
                            Console.WriteLine($"Socket {i + 1}: wrong rune");
                            open = false;
                        }
                        else
                        {
                            Console.WriteLine($"Socket {i + 1}: correct");
                        }
                    }
                    Console.WriteLine(open ? "The door grinds open." : "The door stays shut.");

                    readonly struct Rune(string element, int power) : IEquatable<Rune>
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public bool Equals(Rune other) => Element == other.Element && Power == other.Power;

                        public override bool Equals(object? obj) => obj is Rune other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(Element, Power);

                        public static bool operator ==(Rune left, Rune right) => left.Equals(right);

                        public static bool operator !=(Rune left, Rune right) => !left.Equals(right);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.4.d1",
                Prompt = "This should print `Same rank.` The compiler says **CS0563**: One of the parameters of a binary operator must be the containing type. These operators take two `int`s, and C# won't let a struct change what `==` means for numbers.",
                BrokenCode = """
                    var bronze = new Rank(1);
                    var alsoBronze = new Rank(1);
                    Console.WriteLine(bronze == alsoBronze ? "Same rank." : "Different ranks.");

                    readonly struct Rank(int value) : IEquatable<Rank>
                    {
                        public int Value { get; } = value;

                        public bool Equals(Rank other) => Value == other.Value;

                        public override bool Equals(object? obj) => obj is Rank other && Equals(other);

                        public override int GetHashCode() => Value.GetHashCode();

                        public static bool operator ==(int left, int right) => left == right;

                        public static bool operator !=(int left, int right) => left != right;
                    }
                    """,
                ExpectedOutput = "Same rank.",
                Hint = "The operators should compare two Ranks. Change both parameters' types, and let Equals do the comparing.",
                Solution = """
                    var bronze = new Rank(1);
                    var alsoBronze = new Rank(1);
                    Console.WriteLine(bronze == alsoBronze ? "Same rank." : "Different ranks.");

                    readonly struct Rank(int value) : IEquatable<Rank>
                    {
                        public int Value { get; } = value;

                        public bool Equals(Rank other) => Value == other.Value;

                        public override bool Equals(object? obj) => obj is Rank other && Equals(other);

                        public override int GetHashCode() => Value.GetHashCode();

                        public static bool operator ==(Rank left, Rank right) => left.Equals(right);

                        public static bool operator !=(Rank left, Rank right) => !left.Equals(right);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.4.d2",
                Prompt = "The coins handed over match the price exactly, so this should print `Paid in full.` It prints `That's not the price.` `Coins` has its own `==`, but `Matches` takes two `object`s, so the `==` inside it is `object`'s, which compares references.",
                BrokenCode = """
                    var price = new Coins(3, 20);
                    var paid = new Coins(3, 20);
                    Console.WriteLine(Matches(paid, price) ? "Paid in full." : "That's not the price.");

                    static bool Matches(object offered, object asked) => offered == asked;

                    sealed class Coins(int gold, int silver) : IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;

                        public bool Equals(Coins? other) =>
                            other is not null && Gold == other.Gold && Silver == other.Silver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);

                        public static bool operator ==(Coins? left, Coins? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Coins? left, Coins? right) => !(left == right);
                    }
                    """,
                ExpectedOutput = "Paid in full.",
                Hint = "The compiler chooses == from the parameters' types. Give Matches parameters it can find your operator on.",
                Solution = """
                    var price = new Coins(3, 20);
                    var paid = new Coins(3, 20);
                    Console.WriteLine(Matches(paid, price) ? "Paid in full." : "That's not the price.");

                    static bool Matches(Coins offered, Coins asked) => offered == asked;

                    sealed class Coins(int gold, int silver) : IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;

                        public bool Equals(Coins? other) =>
                            other is not null && Gold == other.Gold && Silver == other.Silver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);

                        public static bool operator ==(Coins? left, Coins? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Coins? left, Coins? right) => !(left == right);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "You declare `operator ==` in a class. What else must you declare?",
                null,
                ["operator !=", "operator <", "Nothing else", "A constructor that takes two values"],
                0,
                "== and != are a pair (CS0216). You should also override Equals and GetHashCode to match, or the compiler warns CS0660 and CS0661."),
            new QuizQuestion(
                "Inside your own `operator ==`, why write `left is null` rather than `left == null`?",
                null,
                ["left == null would call your own == again, forever", "is null is shorter to type", "== null doesn't compile in a class", "is null also compares the hash codes"],
                0,
                "Your == is the one the compiler finds for two Coins?, so == null inside it calls itself until the stack overflows. is null always checks the reference directly."),
            new QuizQuestion(
                "Which types should get a value-comparing `==`?",
                null,
                ["Small, unchangeable values, such as coins or a map position", "Every class you write", "Classes with an identity, such as a companion", "Only classes that derive from another class"],
                0,
                "For a type with an identity, == should keep meaning \"this very one\". Value-comparing == belongs on types that behave like values."),
            new QuizQuestion(
                "Two equal `Coins`, whose class declares `==`, sit in two `object` variables. What does `a == b` compare?",
                null,
                ["References: the compiler chose object's == from the variables' types", "Values: your == always runs", "Hash codes", "Nothing: it doesn't compile"],
                0,
                "Operators are static methods, picked when the program is compiled. a.Equals(b) would compare the values, because Equals is virtual."),
            new QuizQuestion(
                "What does `operator ==` compile to?",
                null,
                ["A static method named op_Equality", "A virtual method inherited from object", "A call to GetHashCode", "An extra field on every object"],
                0,
                "a == b becomes a call to op_Equality(a, b) on the type the compiler chose, just like any other static method call."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.4.c1", "How do you give a class a value-comparing ==?", "public static bool operator ==(T? left, T? right) => left is null ? right is null : left.Equals(right); and != as !(left == right)."),
            new RecapCard("2.10.4.c2", "The rules for == and !=", "public and static, one parameter of your own type (CS0563), always in pairs (CS0216), with Equals and GetHashCode overridden to match (CS0660, CS0661)."),
            new RecapCard("2.10.4.c3", "Why is is null safer than == null?", "is null always tests the reference, so no type's == can change it, and inside your own == it can't call itself."),
            new RecapCard("2.10.4.c4", "Why does == on two object variables ignore your operator?", "Operators are static and chosen at compile time from the variables' types. Equals is virtual, so it still finds the real type's version."),
        ],
    };

    private static LessonContent IComparableOfT() => new()
    {
        LessonId = "2.10.5",
        Concept = """
            Equality answers "the same or not?" **Comparison** answers "which comes first?" Lesson 2.8.8 gave you **`IComparable<T>`**, whose one method, `int CompareTo(T? other)`, lets `Array.Sort` put your objects in order. This lesson covers writing a `CompareTo` that's right in every case, sorting by several things at once, and sorting the same objects in more than one order.

            Think of the arena's ladder. Fighters are ranked by wins; fighters with equal wins by fewer losses; and fighters still tied by name. Every fighter has exactly one place, and the ladder reads the same every time it's chalked up.

            **What CompareTo promises.** `a.CompareTo(b)` returns a negative number when `a` comes first, zero when they share a place, and a positive number when `b` comes first. Only the sign counts, so test `< 0`, `== 0` or `> 0`, never `== -1`. A correct `CompareTo` also keeps these rules, or sorting quietly goes wrong:

            - `a.CompareTo(a)` is zero.
            - If `a` comes before `b`, then `b` comes after `a`: the signs are opposite.
            - If `a` comes before `b` and `b` before `c`, then `a` comes before `c`.
            - Every object comes after null: `a.CompareTo(null)` is positive.

            **Sorting by several keys.** Compare the most important thing first. Only on a tie, compare the next:

            ```
            public int CompareTo(Item? other)
            {
                if (other is null)
                {
                    return 1;
                }

                int byRarity = other.Rarity.CompareTo(Rarity);
                if (byRarity != 0)
                {
                    return byRarity;
                }

                int byLevel = other.Level.CompareTo(Level);
                if (byLevel != 0)
                {
                    return byLevel;
                }

                return string.Compare(Name, other.Name, StringComparison.Ordinal);
            }
            ```

            That puts the rarest first, then the highest level, then names from A to Z. Comparing `other`'s value with this one's, instead of the other way round, reverses a key. Enums compare by their numbers, so `Rarity.Epic` counts as more than `Rarity.Common`.

            **End with a tie-breaker.** `Array.Sort` is **unstable**: items that compare as zero can come out in any order, not necessarily the order they went in. If two items can tie on everything you compare, finish with something unique, such as a name or an ID, so the order never depends on luck.

            **Never subtract.** `return Level - other.Level;` looks neat, and works for small numbers, but a subtraction can overflow (lesson 1.10.7): for a very large and a very negative value it wraps round and gives the wrong sign. `Level.CompareTo(other.Level)` is always right.

            **Agree with Equals, for values.** For a value such as an amount of coins, `CompareTo` should return zero exactly when `Equals` says true. Sorting doesn't need this (two heroes can share a level without being the same hero), but a sorted set (lesson 3.2.6) treats zero as "already here".

            **Other orders: IComparer<T>.** `CompareTo` is your type's natural order, and a type has only one. For any other order, write a small class that implements **`IComparer<T>`**, whose one method compares two objects from the outside: `int Compare(T? x, T? y)`. Then hand it to the sort: `Array.Sort(party, new RichestFirst());`. The shop can list its wares by price while the bag lists them by name.

            **No `<` for your type yet.** `hero1 < hero2` is **CS0019** until you overload `<` and `>` (lesson 2.11.1). Until then, write `hero1.CompareTo(hero2) < 0`, and read it as "hero1 < hero2".

            **Errors to know:**

            - **InvalidOperationException: Failed to compare two elements in the array.** `Array.Sort` met a type with no `CompareTo` and no comparer, or a comparer that threw.
            - **CS0535**: 'Hero' does not implement interface member 'IComparable<Hero>.CompareTo(Hero?)'.
            - A sort that comes out wrong, or changes when items are added: a `CompareTo` that breaks the rules, or a missing tie-breaker.
            """,
        UnderTheHood = """
            **How Array.Sort works.** `Array.Sort` uses **introsort**. It starts like quicksort, splitting the array around a chosen item; switches to heapsort if the splits keep going badly; and finishes small pieces with insertion sort. Every decision is one call to `CompareTo` or `Compare`, roughly n × log₂ n of them for n items. None of these steps keeps equal items in their original order, which is why the sort is unstable.

            **Comparer<T>.Default.** Like `EqualityComparer<T>.Default` (lesson 2.10.3), .NET has a standard comparer for every type. It uses `IComparable<T>` when the type implements it, falls back to the older, non-generic `IComparable`, and treats null as smaller than everything. `Array.Sort(items)` uses it. When you pass your own `IComparer<T>`, the sort calls yours instead.

            **Why subtraction overflows.** An `int` holds about −2.1 billion to +2.1 billion. `2,000,000,000 - (-2,000,000,000)` is 4 billion, which doesn't fit, so unchecked arithmetic wraps it round to −294,967,296. The bigger value would "come first". `int.CompareTo` uses `<` and `>`, which can't overflow.

            **Enums compare by their numbers.** An enum's `CompareTo` compares the underlying values. Members are numbered 0, 1, 2 in the order you declare them, unless you give them numbers yourself (lesson 1.16.1), so declare rarities from least to most rare.

            **Binary search needs the same order.** `Array.BinarySearch(sorted, item)` finds an item in a sorted array by halving the range at each step, using `CompareTo` to decide which half. It only works if the array was sorted in the same order it searches by.
            """,
        Examples =
        [
            new WorkedExample(
                "Rarest first, then level, then name",
                """
                Item[] stash =
                [
                    new Item("Wolf-tooth charm", Rarity.Uncommon, 4),
                    new Item("Ashwood staff", Rarity.Rare, 6),
                    new Item("Bone dagger", Rarity.Uncommon, 4),
                    new Item("Ember crown", Rarity.Epic, 5),
                    new Item("Iron helm", Rarity.Uncommon, 6),
                ];

                Array.Sort(stash);
                foreach (var item in stash)
                {
                    Console.WriteLine($"{item.Name} ({item.Rarity}, level {item.Level})");
                }

                sealed class Item(string name, Rarity rarity, int level) : IComparable<Item>
                {
                    public string Name { get; } = name;
                    public Rarity Rarity { get; } = rarity;
                    public int Level { get; } = level;

                    public int CompareTo(Item? other)
                    {
                        if (other is null)
                        {
                            return 1;
                        }

                        int byRarity = other.Rarity.CompareTo(Rarity);
                        if (byRarity != 0)
                        {
                            return byRarity;
                        }

                        int byLevel = other.Level.CompareTo(Level);
                        if (byLevel != 0)
                        {
                            return byLevel;
                        }

                        return string.Compare(Name, other.Name, StringComparison.Ordinal);
                    }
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
                Ember crown (Epic, level 5)
                Ashwood staff (Rare, level 6)
                Iron helm (Uncommon, level 6)
                Bone dagger (Uncommon, level 4)
                Wolf-tooth charm (Uncommon, level 4)
                ```

                - Rarity decides first, reversed by comparing `other`'s with this one's, so Epic leads.
                - Three items are Uncommon, so their levels decide, highest first: the helm.
                - The dagger and the charm tie on rarity and level, so their names decide, A to Z.

                Try deleting the name comparison and returning 0 instead. The dagger and the charm can then come out either way round, depending on how the sort happens to split the array.
                """),
            new WorkedExample(
                "Another order with IComparer<T>",
                """
                Hero[] party = [new Hero("Ayla", 12, 310), new Hero("Bram", 7, 40), new Hero("Corin", 9, 95)];

                Array.Sort(party);
                Console.WriteLine("By level:");
                foreach (var hero in party)
                {
                    Console.WriteLine($"  {hero.Name}, level {hero.Level}");
                }

                Array.Sort(party, new RichestFirst());
                Console.WriteLine("By gold:");
                foreach (var hero in party)
                {
                    Console.WriteLine($"  {hero.Name}, {hero.Gold} gold");
                }

                sealed class Hero(string name, int level, int gold) : IComparable<Hero>
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;
                    public int Gold { get; } = gold;

                    public int CompareTo(Hero? other) => other is null ? 1 : Level.CompareTo(other.Level);
                }

                sealed class RichestFirst : IComparer<Hero>
                {
                    public int Compare(Hero? x, Hero? y)
                    {
                        if (x is null)
                        {
                            return y is null ? 0 : -1;
                        }

                        if (y is null)
                        {
                            return 1;
                        }

                        return y.Gold.CompareTo(x.Gold);
                    }
                }
                """,
                """
                It prints:

                ```
                By level:
                  Bram, level 7
                  Corin, level 9
                  Ayla, level 12
                By gold:
                  Ayla, 310 gold
                  Corin, 95 gold
                  Bram, 40 gold
                ```

                - `Array.Sort(party)` uses the heroes' natural order, their `CompareTo`: lowest level first.
                - `Array.Sort(party, new RichestFirst())` uses the comparer instead. `Compare` gets both heroes from outside, so it reads `x.Gold` and `y.Gold`, and comparing `y`'s with `x`'s puts the richest first.
                - The comparer deals with null too, putting it first, the way .NET's own comparers do.

                Try writing a `ByName` comparer of your own, using `string.Compare(x.Name, y.Name, StringComparison.Ordinal)`, and sort with it.
                """),
            new WorkedExample(
                "Why not subtract?",
                """
                var starfall = new Relic("Starfall shard", 2_000_000_000);
                var debtStone = new Relic("Debt stone", -2_000_000_000);

                Console.WriteLine($"Subtracting says: {Math.Sign(starfall.Value - debtStone.Value)}");
                Console.WriteLine($"CompareTo says: {Math.Sign(starfall.Value.CompareTo(debtStone.Value))}");

                record Relic(string Name, int Value);
                """,
                """
                It prints `Subtracting says: -1` and `CompareTo says: 1`.

                The shard is worth two billion copper and the cursed debt stone costs two billion to keep, so the shard is clearly worth more: the answer should be positive. But 2 billion minus −2 billion is 4 billion, too big for an `int`, so the result wraps round to a negative number, and a `CompareTo` built on subtraction would sort the debt stone above the shard. `Math.Sign` turns each result into -1, 0 or 1, so you can see the signs.

                `CompareTo` compares with `<` and `>`, so there's nothing to overflow. Try values like 5 and 3: both lines agree, which is why the subtraction bug hides until the numbers get big.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Potion[] shelf = [new Potion("Minor", 20), new Potion("Greater", 90), new Potion("Lesser", 45)];
                Array.Sort(shelf);
                Console.WriteLine(shelf[0].Name);

                sealed class Potion(string name, int healing) : IComparable<Potion>
                {
                    public string Name { get; } = name;
                    public int Healing { get; } = healing;

                    public int CompareTo(Potion? other) => other is null ? 1 : other.Healing.CompareTo(Healing);
                }
                """,
                "What does this print?",
                ["Greater", "Minor", "Lesser", "Nothing: it crashes with InvalidOperationException"],
                0,
                "CompareTo compares the other potion's healing with this one's, which reverses the order: the most healing comes first."),
            new PredictQuestion(
                """
                var ayla = new Hero("Ayla", 12);
                var bram = new Hero("Bram", 7);
                Console.WriteLine(ayla > bram);

                sealed class Hero(string name, int level) : IComparable<Hero>
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public int CompareTo(Hero? other) => other is null ? 1 : Level.CompareTo(other.Level);
                }
                """,
                "What happens?",
                ["Error CS0019: Hero has no > operator", "It prints True", "It prints False", "It prints 1"],
                0,
                "IComparable<T> gives a CompareTo method, not operators. Write ayla.CompareTo(bram) > 0, or overload > and < (lesson 2.11.1)."),
            new PredictQuestion(
                """
                Hero[] party = [new Hero("Wren", 9), new Hero("Cade", 9), new Hero("Ayla", 12)];
                Array.Sort(party);
                Console.WriteLine($"{party[0].Name} {party[1].Name} {party[2].Name}");

                sealed class Hero(string name, int level) : IComparable<Hero>
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public int CompareTo(Hero? other)
                    {
                        if (other is null)
                        {
                            return 1;
                        }

                        int byLevel = other.Level.CompareTo(Level);
                        return byLevel != 0 ? byLevel : string.Compare(Name, other.Name, StringComparison.Ordinal);
                    }
                }
                """,
                "What does this print?",
                ["Ayla Cade Wren", "Ayla Wren Cade", "Cade Wren Ayla", "Wren Cade Ayla"],
                0,
                "Highest level first puts Ayla first. Cade and Wren tie on level, so their names decide: Cade before Wren."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The quest log in order",
                Prompt = """
                    `Array.Sort` crashes with **InvalidOperationException**, because quests can't be compared. Make `Quest` implement `IComparable<Quest>`, with `public int CompareTo(Quest? other)` ordering by `Zone` and then, within a zone, by `Number`. It should print:

                    ```
                    Z01-Q003 Smoke on the ridge
                    Z02-Q007 The miller's debt
                    Z04-Q002 Lanterns for the ferry
                    Z04-Q012 The drowned bell
                    ```
                    """,
                StarterCode = """
                    Quest[] log =
                    [
                        new Quest(4, 12, "The drowned bell"),
                        new Quest(1, 3, "Smoke on the ridge"),
                        new Quest(4, 2, "Lanterns for the ferry"),
                        new Quest(2, 7, "The miller's debt"),
                    ];

                    Array.Sort(log);
                    foreach (var quest in log)
                    {
                        Console.WriteLine($"Z{quest.Zone:D2}-Q{quest.Number:D3} {quest.Title}");
                    }

                    sealed class Quest(int zone, int number, string title)
                    {
                        public int Zone { get; } = zone;
                        public int Number { get; } = number;
                        public string Title { get; } = title;
                    }
                    """,
                ExpectedOutput = "Z01-Q003 Smoke on the ridge\nZ02-Q007 The miller's debt\nZ04-Q002 Lanterns for the ferry\nZ04-Q012 The drowned bell",
                MustContain = ["IComparable<Quest>", "public int CompareTo(Quest? other)"],
                Hint = "Return 1 for null. Store Zone.CompareTo(other.Zone); if it isn't 0, return it. Otherwise return Number.CompareTo(other.Number).",
                Solution = """
                    Quest[] log =
                    [
                        new Quest(4, 12, "The drowned bell"),
                        new Quest(1, 3, "Smoke on the ridge"),
                        new Quest(4, 2, "Lanterns for the ferry"),
                        new Quest(2, 7, "The miller's debt"),
                    ];

                    Array.Sort(log);
                    foreach (var quest in log)
                    {
                        Console.WriteLine($"Z{quest.Zone:D2}-Q{quest.Number:D3} {quest.Title}");
                    }

                    sealed class Quest(int zone, int number, string title) : IComparable<Quest>
                    {
                        public int Zone { get; } = zone;
                        public int Number { get; } = number;
                        public string Title { get; } = title;

                        public int CompareTo(Quest? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byZone = Zone.CompareTo(other.Zone);
                            if (byZone != 0)
                            {
                                return byZone;
                            }

                            return Number.CompareTo(other.Number);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Stop subtracting",
                Prompt = """
                    The royal treasury's ledger counts in copper, so its numbers get huge. Its `CompareTo` subtracts, and with a debt of 1.8 billion and a loan of 1.9 billion the subtraction overflows, so the sort comes out wrong. Compare with `Copper.CompareTo(other.Copper)` instead. It should print the biggest debt first:

                    ```
                    War debt: -1,800,000,000
                    Inn takings: 350
                    Crown loan: 1,900,000,000
                    ```
                    """,
                StarterCode = """
                    Entry[] ledger =
                    [
                        new Entry("Crown loan", 1_900_000_000),
                        new Entry("War debt", -1_800_000_000),
                        new Entry("Inn takings", 350),
                    ];

                    Array.Sort(ledger);
                    foreach (var entry in ledger)
                    {
                        Console.WriteLine($"{entry.Name}: {entry.Copper:N0}");
                    }

                    sealed class Entry(string name, int copper) : IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Copper { get; } = copper;

                        public int CompareTo(Entry? other) => other is null ? 1 : Copper - other.Copper;
                    }
                    """,
                ExpectedOutput = "War debt: -1,800,000,000\nInn takings: 350\nCrown loan: 1,900,000,000",
                MustContain = ["Copper.CompareTo(other.Copper)"],
                MustNotContain = ["Copper - other.Copper"],
                Hint = "1.9 billion minus −1.8 billion is 3.7 billion, more than an int can hold, so it wraps round to a negative number. CompareTo never subtracts.",
                Solution = """
                    Entry[] ledger =
                    [
                        new Entry("Crown loan", 1_900_000_000),
                        new Entry("War debt", -1_800_000_000),
                        new Entry("Inn takings", 350),
                    ];

                    Array.Sort(ledger);
                    foreach (var entry in ledger)
                    {
                        Console.WriteLine($"{entry.Name}: {entry.Copper:N0}");
                    }

                    sealed class Entry(string name, int copper) : IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Copper { get; } = copper;

                        public int CompareTo(Entry? other) => other is null ? 1 : Copper.CompareTo(other.Copper);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Cheapest first",
                Prompt = """
                    The bag sorts items by name, which is `Item`'s natural order. The shop wants the cheapest first. Leave `CompareTo` alone. Write a class `CheapestFirst : IComparer<Item>` whose `Compare(Item? x, Item? y)` puts null first and otherwise compares prices, and sort with `Array.Sort(wares, new CheapestFirst());`. It should print:

                    ```
                    Bread: 1 gold
                    Rope: 2 gold
                    Lantern: 12 gold
                    Iron helm: 40 gold
                    ```
                    """,
                StarterCode = """
                    Item[] wares = [new Item("Rope", 2), new Item("Lantern", 12), new Item("Bread", 1), new Item("Iron helm", 40)];

                    Array.Sort(wares);
                    foreach (var item in wares)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                    }

                    sealed class Item(string name, int price) : IComparable<Item>
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public int CompareTo(Item? other) => other is null ? 1 : string.Compare(Name, other.Name, StringComparison.Ordinal);
                    }
                    """,
                ExpectedOutput = "Bread: 1 gold\nRope: 2 gold\nLantern: 12 gold\nIron helm: 40 gold",
                MustContain = ["IComparer<Item>", "new CheapestFirst()"],
                Hint = "If x is null, return 0 when y is null too and -1 otherwise. If only y is null, return 1. Then return x.Price.CompareTo(y.Price).",
                Solution = """
                    Item[] wares = [new Item("Rope", 2), new Item("Lantern", 12), new Item("Bread", 1), new Item("Iron helm", 40)];

                    Array.Sort(wares, new CheapestFirst());
                    foreach (var item in wares)
                    {
                        Console.WriteLine($"{item.Name}: {item.Price} gold");
                    }

                    sealed class Item(string name, int price) : IComparable<Item>
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public int CompareTo(Item? other) => other is null ? 1 : string.Compare(Name, other.Name, StringComparison.Ordinal);
                    }

                    sealed class CheapestFirst : IComparer<Item>
                    {
                        public int Compare(Item? x, Item? y)
                        {
                            if (x is null)
                            {
                                return y is null ? 0 : -1;
                            }

                            if (y is null)
                            {
                                return 1;
                            }

                            return x.Price.CompareTo(y.Price);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e4",
                Tier = ExerciseTier.Core,
                Title = "The pack leader",
                Prompt = "Find the monster that would sort last, without sorting: start with `best = pack[0]`, loop over the pack, and replace `best` whenever `monster.CompareTo(best) > 0`. It should print `The pack is led by Old Grim (threat 9)`.",
                StarterCode = """
                    Monster[] pack = [new Monster("Grey wolf", 4), new Monster("Old Grim", 9), new Monster("Ash wolf", 9), new Monster("Cub", 1)];

                    Monster best = pack[0];
                    // Find the monster that sorts last.
                    Console.WriteLine($"The pack is led by {best.Name} (threat {best.Threat})");

                    sealed class Monster(string name, int threat) : IComparable<Monster>
                    {
                        public string Name { get; } = name;
                        public int Threat { get; } = threat;

                        public int CompareTo(Monster? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byThreat = Threat.CompareTo(other.Threat);
                            return byThreat != 0 ? byThreat : string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
                ExpectedOutput = "The pack is led by Old Grim (threat 9)",
                MustContain = ["CompareTo(best) > 0"],
                MustNotContain = ["Array.Sort"],
                Hint = "Old Grim and the ash wolf tie on threat, so their names decide, and \"Old Grim\" comes after \"Ash wolf\". Using CompareTo keeps the loop agreeing with how the sort would order them.",
                Solution = """
                    Monster[] pack = [new Monster("Grey wolf", 4), new Monster("Old Grim", 9), new Monster("Ash wolf", 9), new Monster("Cub", 1)];

                    Monster best = pack[0];
                    foreach (var monster in pack)
                    {
                        if (monster.CompareTo(best) > 0)
                        {
                            best = monster;
                        }
                    }
                    Console.WriteLine($"The pack is led by {best.Name} (threat {best.Threat})");

                    sealed class Monster(string name, int threat) : IComparable<Monster>
                    {
                        public string Name { get; } = name;
                        public int Threat { get; } = threat;

                        public int CompareTo(Monster? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byThreat = Threat.CompareTo(other.Threat);
                            return byThreat != 0 ? byThreat : string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Three keys, two directions",
                Prompt = """
                    Sort the loot so the rarest comes first; within a rarity, the highest level first; and when both tie, names from A to Z with `string.Compare(..., StringComparison.Ordinal)`. It should print:

                    ```
                    Rare: Ashen blade (level 7)
                    Rare: Moonlit charm (level 5)
                    Uncommon: Bone ring (level 5)
                    Uncommon: Fang necklace (level 5)
                    Common: Wolf fang (level 2)
                    Common: Wolf pelt (level 2)
                    ```
                    """,
                StarterCode = """
                    Item[] loot =
                    [
                        new Item("Moonlit charm", Rarity.Rare, 5),
                        new Item("Wolf pelt", Rarity.Common, 2),
                        new Item("Ashen blade", Rarity.Rare, 7),
                        new Item("Fang necklace", Rarity.Uncommon, 5),
                        new Item("Bone ring", Rarity.Uncommon, 5),
                        new Item("Wolf fang", Rarity.Common, 2),
                    ];

                    Array.Sort(loot);
                    foreach (var item in loot)
                    {
                        Console.WriteLine($"{item.Rarity}: {item.Name} (level {item.Level})");
                    }

                    sealed class Item(string name, Rarity rarity, int level) : IComparable<Item>
                    {
                        public string Name { get; } = name;
                        public Rarity Rarity { get; } = rarity;
                        public int Level { get; } = level;

                        public int CompareTo(Item? other) => other is null ? 1 : Rarity.CompareTo(other.Rarity);
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Rare: Ashen blade (level 7)\nRare: Moonlit charm (level 5)\nUncommon: Bone ring (level 5)\nUncommon: Fang necklace (level 5)\nCommon: Wolf fang (level 2)\nCommon: Wolf pelt (level 2)",
                MustContain = ["StringComparison.Ordinal"],
                Hint = "Highest first means comparing other's value with this one's, for both rarity and level. The name keeps the usual direction: Name compared with other.Name.",
                Solution = """
                    Item[] loot =
                    [
                        new Item("Moonlit charm", Rarity.Rare, 5),
                        new Item("Wolf pelt", Rarity.Common, 2),
                        new Item("Ashen blade", Rarity.Rare, 7),
                        new Item("Fang necklace", Rarity.Uncommon, 5),
                        new Item("Bone ring", Rarity.Uncommon, 5),
                        new Item("Wolf fang", Rarity.Common, 2),
                    ];

                    Array.Sort(loot);
                    foreach (var item in loot)
                    {
                        Console.WriteLine($"{item.Rarity}: {item.Name} (level {item.Level})");
                    }

                    sealed class Item(string name, Rarity rarity, int level) : IComparable<Item>
                    {
                        public string Name { get; } = name;
                        public Rarity Rarity { get; } = rarity;
                        public int Level { get; } = level;

                        public int CompareTo(Item? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byRarity = other.Rarity.CompareTo(Rarity);
                            if (byRarity != 0)
                            {
                                return byRarity;
                            }

                            int byLevel = other.Level.CompareTo(Level);
                            if (byLevel != 0)
                            {
                                return byLevel;
                            }

                            return string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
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
            new Exercise
            {
                Id = "2.10.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Read the signs",
                Prompt = """
                    `Hero.CompareTo` puts the highest level first: `other is null ? 1 : other.Level.CompareTo(Level)`. Without running it, work out what this prints, and print the same line.

                    ```
                    var a = new Hero("Ayla", 12);
                    var b = new Hero("Bram", 7);
                    var c = new Hero("Cade", 12);
                    Console.WriteLine($"{Math.Sign(a.CompareTo(b))} {Math.Sign(b.CompareTo(a))} {Math.Sign(a.CompareTo(c))} {Math.Sign(a.CompareTo(null))}");
                    ```
                    """,
                StarterCode = "// Print what the program in the prompt prints.\n",
                ExpectedOutput = "-1 1 0 1",
                MustNotContain = ["Hero", "CompareTo"],
                Hint = "Negative means this hero comes first. With the highest level first, Ayla comes before Bram. Ayla and Cade share a place, and every hero comes after null.",
                Solution = "Console.WriteLine(\"-1 1 0 1\");",
            },
            new Exercise
            {
                Id = "2.10.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Make them agree",
                Prompt = """
                    `CompareTo` compares amounts of money, so 1 gold 50 silver and 150 silver share a place in a sort. But `Equals` compares gold and silver separately, and says they're different. For a value like coins, the two should agree. Change `Equals` to compare `TotalSilver`, and `GetHashCode` to match, returning `TotalSilver.GetHashCode()`. It should print:

                    ```
                    Same place in a sort: True
                    Equal: True
                    ```
                    """,
                StarterCode = """
                    var a = new Coins(1, 50);
                    var b = new Coins(0, 150);
                    Console.WriteLine($"Same place in a sort: {a.CompareTo(b) == 0}");
                    Console.WriteLine($"Equal: {a.Equals(b)}");

                    sealed class Coins(int gold, int silver) : IComparable<Coins>, IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;
                        public int TotalSilver => Gold * 100 + Silver;

                        public int CompareTo(Coins? other) => other is null ? 1 : TotalSilver.CompareTo(other.TotalSilver);

                        public bool Equals(Coins? other) => other is not null && Gold == other.Gold && Silver == other.Silver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);
                    }
                    """,
                ExpectedOutput = "Same place in a sort: True\nEqual: True",
                MustContain = ["TotalSilver == other.TotalSilver", "TotalSilver.GetHashCode()"],
                MustNotContain = ["HashCode.Combine(Gold, Silver)"],
                Hint = "Two lines change: the typed Equals and GetHashCode. Equal amounts must also get equal hash codes, so the hash comes from the same total.",
                Solution = """
                    var a = new Coins(1, 50);
                    var b = new Coins(0, 150);
                    Console.WriteLine($"Same place in a sort: {a.CompareTo(b) == 0}");
                    Console.WriteLine($"Equal: {a.Equals(b)}");

                    sealed class Coins(int gold, int silver) : IComparable<Coins>, IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;
                        public int TotalSilver => Gold * 100 + Silver;

                        public int CompareTo(Coins? other) => other is null ? 1 : TotalSilver.CompareTo(other.TotalSilver);

                        public bool Equals(Coins? other) => other is not null && TotalSilver == other.TotalSilver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => TotalSilver.GetHashCode();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The arena ladder",
                Prompt = """
                    Rank the arena's fighters. Make `Fighter` implement `IComparable<Fighter>`: most wins first; on equal wins, fewest losses first; and when still tied, names from A to Z with `StringComparison.Ordinal`. Print the ladder, numbered from 1. Then sort again with a comparer class `ByName : IComparer<Fighter>`, and print a roll call in name order. It should print:

                    ```
                    Ladder:
                    1. Bram (7-1)
                    2. Vex (7-1)
                    3. Ayla (5-1)
                    4. Dorran (5-2)
                    5. Kestrel (5-2)
                    Roll call:
                    Ayla
                    Bram
                    Dorran
                    Kestrel
                    Vex
                    ```
                    """,
                StarterCode = """
                    Fighter[] arena =
                    [
                        new Fighter("Kestrel", 5, 2),
                        new Fighter("Bram", 7, 1),
                        new Fighter("Ayla", 5, 1),
                        new Fighter("Vex", 7, 1),
                        new Fighter("Dorran", 5, 2),
                    ];

                    // Sort into ladder order and print it, then sort by name for the roll call.

                    sealed class Fighter(string name, int wins, int losses)
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;
                    }
                    """,
                ExpectedOutput = "Ladder:\n1. Bram (7-1)\n2. Vex (7-1)\n3. Ayla (5-1)\n4. Dorran (5-2)\n5. Kestrel (5-2)\nRoll call:\nAyla\nBram\nDorran\nKestrel\nVex",
                MustContain = ["IComparable<Fighter>", "IComparer<Fighter>", "new ByName()"],
                MustNotContain = ["1. Bram"],
                Hint = "Most wins first: other.Wins.CompareTo(Wins). Fewest losses first: Losses.CompareTo(other.Losses). The ladder loop needs the index, for the place number; the roll call is a foreach after Array.Sort(arena, new ByName()).",
                Solution = """
                    Fighter[] arena =
                    [
                        new Fighter("Kestrel", 5, 2),
                        new Fighter("Bram", 7, 1),
                        new Fighter("Ayla", 5, 1),
                        new Fighter("Vex", 7, 1),
                        new Fighter("Dorran", 5, 2),
                    ];

                    Array.Sort(arena);
                    Console.WriteLine("Ladder:");
                    for (int i = 0; i < arena.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {arena[i].Name} ({arena[i].Wins}-{arena[i].Losses})");
                    }

                    Array.Sort(arena, new ByName());
                    Console.WriteLine("Roll call:");
                    foreach (var fighter in arena)
                    {
                        Console.WriteLine(fighter.Name);
                    }

                    sealed class Fighter(string name, int wins, int losses) : IComparable<Fighter>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public int CompareTo(Fighter? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byWins = other.Wins.CompareTo(Wins);
                            if (byWins != 0)
                            {
                                return byWins;
                            }

                            int byLosses = Losses.CompareTo(other.Losses);
                            if (byLosses != 0)
                            {
                                return byLosses;
                            }

                            return string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }

                    sealed class ByName : IComparer<Fighter>
                    {
                        public int Compare(Fighter? x, Fighter? y)
                        {
                            if (x is null)
                            {
                                return y is null ? 0 : -1;
                            }

                            if (y is null)
                            {
                                return 1;
                            }

                            return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.5.d1",
                Prompt = "This should sort the party by gold, using `ByGold`. The compiler says **CS1503**: it can't convert the `ByGold` argument. `ByGold` has a `Compare` method with the right shape, but `Array.Sort` only accepts an object that promises it, by implementing `IComparer<Hero>`. It should print `Bram: 40 gold`, `Corin: 95 gold` and `Ayla: 310 gold`.",
                BrokenCode = """
                    Hero[] party = [new Hero("Ayla", 310), new Hero("Bram", 40), new Hero("Corin", 95)];
                    Array.Sort(party, new ByGold());
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Gold} gold");
                    }

                    sealed class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; } = gold;
                    }

                    sealed class ByGold
                    {
                        public int Compare(Hero? x, Hero? y)
                        {
                            if (x is null)
                            {
                                return y is null ? 0 : -1;
                            }

                            if (y is null)
                            {
                                return 1;
                            }

                            return x.Gold.CompareTo(y.Gold);
                        }
                    }
                    """,
                ExpectedOutput = "Bram: 40 gold\nCorin: 95 gold\nAyla: 310 gold",
                Hint = "A class only counts as an IComparer<Hero> when its declaration says so, after a colon (lesson 2.8.2).",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 310), new Hero("Bram", 40), new Hero("Corin", 95)];
                    Array.Sort(party, new ByGold());
                    foreach (var hero in party)
                    {
                        Console.WriteLine($"{hero.Name}: {hero.Gold} gold");
                    }

                    sealed class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; } = gold;
                    }

                    sealed class ByGold : IComparer<Hero>
                    {
                        public int Compare(Hero? x, Hero? y)
                        {
                            if (x is null)
                            {
                                return y is null ? 0 : -1;
                            }

                            if (y is null)
                            {
                                return 1;
                            }

                            return x.Gold.CompareTo(y.Gold);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.5.d2",
                Prompt = "The camp has three sleeping spots, and one is empty. This should print `(empty spot)`, `Ayla: 310 gold` and `Bram: 40 gold`, empty spots first and then the richest. It crashes with **InvalidOperationException: Failed to compare two elements in the array.** The comparer reads `Gold` from both heroes, and one of them is null.",
                BrokenCode = """
                    Hero?[] spots = [new Hero("Ayla", 310), null, new Hero("Bram", 40)];
                    Array.Sort(spots, new RichestFirst());
                    foreach (var hero in spots)
                    {
                        Console.WriteLine(hero is null ? "(empty spot)" : $"{hero.Name}: {hero.Gold} gold");
                    }

                    sealed class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; } = gold;
                    }

                    sealed class RichestFirst : IComparer<Hero>
                    {
                        public int Compare(Hero? x, Hero? y) => y.Gold.CompareTo(x.Gold);
                    }
                    """,
                ExpectedOutput = "(empty spot)\nAyla: 310 gold\nBram: 40 gold",
                Hint = "Deal with null before reading Gold: if x is null, it comes first (0 if y is null too); if only y is null, x comes after it.",
                Solution = """
                    Hero?[] spots = [new Hero("Ayla", 310), null, new Hero("Bram", 40)];
                    Array.Sort(spots, new RichestFirst());
                    foreach (var hero in spots)
                    {
                        Console.WriteLine(hero is null ? "(empty spot)" : $"{hero.Name}: {hero.Gold} gold");
                    }

                    sealed class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; } = gold;
                    }

                    sealed class RichestFirst : IComparer<Hero>
                    {
                        public int Compare(Hero? x, Hero? y)
                        {
                            if (x is null)
                            {
                                return y is null ? 0 : -1;
                            }

                            if (y is null)
                            {
                                return 1;
                            }

                            return y.Gold.CompareTo(x.Gold);
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "`a.CompareTo(b)` returns 7. What does that mean?",
                null,
                ["a comes after b", "a comes before b", "a is 7 places from b", "a and b are equal"],
                0,
                "Only the sign counts: positive means a comes after b. Never test for exactly 1 or -1."),
            new QuizQuestion(
                "Why is `return Level - other.Level;` a risky `CompareTo`?",
                null,
                ["The subtraction can overflow and give the wrong sign", "It returns numbers other than -1, 0 and 1", "Subtraction is slower than CompareTo", "It doesn't compile"],
                0,
                "Any negative or positive number is a fine answer. The danger is very large and very negative values, whose difference doesn't fit in an int and wraps round."),
            new QuizQuestion(
                "A type's natural order is by name. How do you also sort it by price?",
                null,
                ["Write a class implementing IComparer<T> and pass it to Array.Sort", "Add a second CompareTo method", "Change CompareTo before each sort", "Sort by name, then call Array.Reverse"],
                0,
                "A type has one natural order, its CompareTo. Any other order lives in a comparer, outside the type."),
            new QuizQuestion(
                "Why end a `CompareTo` with a tie-breaker, such as the name?",
                null,
                ["Array.Sort is unstable, so tied items could come out in any order", "CompareTo must never return 0", "Strings sort faster than numbers", "CompareTo doesn't compile without one"],
                0,
                "Returning 0 is allowed, but then the sort is free to put tied items either way round. A unique last key makes the order certain."),
            new QuizQuestion(
                "What does `hero1 < hero2` need, for a `Hero` class?",
                null,
                ["An overloaded < (and >) operator; IComparable<Hero> alone isn't enough", "Only IComparable<Hero>", "IEquatable<Hero>", "Nothing: classes compare by reference"],
                0,
                "Without operators it's CS0019. Lesson 2.11.1 shows how to add < and >, built on CompareTo."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.5.c1", "How do you sort by several keys?", "Compare the most important key; if that isn't 0, return it. Only on a tie compare the next, and finish with something unique, such as a name."),
            new RecapCard("2.10.5.c2", "Why never compare by subtracting?", "a - b can overflow and wrap round to the wrong sign. a.CompareTo(b) never overflows."),
            new RecapCard("2.10.5.c3", "IComparable<T> or IComparer<T>?", "IComparable<T>: the type's one natural order, its CompareTo. IComparer<T>: any other order, as a separate class passed to Array.Sort."),
            new RecapCard("2.10.5.c4", "What does an unstable sort mean?", "Items that compare as 0 can end up in any order. Add a tie-breaker whenever the order matters."),
        ],
    };

    private static LessonContent OverridingToString() => new()
    {
        LessonId = "2.10.6",
        Concept = """
            `ToString()` turns an object into text. Lesson 2.6.9 showed the basics: every type inherits it from `object`, the default gives the type's name, and an override changes what `WriteLine` and interpolation show. This lesson is about writing a good one, and going further: the text records write for you, building on a base class's text, and format strings of your own.

            Think of a name badge at a feast. It tells anyone what they need at a glance, "Bram, ranger, level 7", not his life story, and certainly not a list of everyone he's ever met.

            **What ToString is for.** Debugging, logs and quick displays: the text you'd want to see when something goes wrong, or in a combat log. Make it:

            - **Short, on one line**: the values that identify the object, such as a name and a level.
            - **Safe**: no exceptions, no changes to the object, no slow work. Debuggers call it to show your variables.
            - **Never null**: return `string`, not `string?`.

            It isn't for saving data (JSON, unit 4.8) or for screen text that changes with the situation. Give those their own methods, such as `Describe()`.

            **Records write one.** `record Loot(string Name, int Price)` prints as `Loot { Name = Wolf pelt, Price = 3 }`: the type's name, then each public property. A record inside a record prints inside the braces. An array property prints as its type, `System.String[]`, because arrays don't override `ToString`. You can override a record's `ToString` like any other, and the compiler then doesn't write one.

            **Building on the base.** In a family of classes, a derived class can reuse its base class's text with `base.ToString()` (lesson 2.6.2):

            ```
            public override string ToString() => $"{base.ToString()}, +{FireBonus} fire";
            ```

            A `Weapon` prints `Ember blade (level 12)`, and an `EnchantedWeapon` adds its enchantment, without repeating the base's format.

            **Your own formats: IFormattable.** Numbers accept format strings, as in `{gold:N0}`. Your types can too, by implementing **`IFormattable`**, whose one method is `string ToString(string? format, IFormatProvider? formatProvider)`. Interpolation passes along whatever follows the colon: `$"{bram:short}"` calls `bram.ToString("short", ...)`. Switch on the format, return your usual text for `null` and `"G"`, and throw a **`FormatException`** for a format you don't know. Then make the plain `ToString()` return `ToString(null, null)`, so both always agree.

            **Null and text.** Interpolating a null gives empty text: `$"Target: {target}"` gives `Target: ` when `target` is null. Calling `target.ToString()` on null throws **NullReferenceException**.

            **Errors to know:**

            - **CS0114** (a warning): `ToString` without `override` hides `object`'s, so `WriteLine` doesn't use it.
            - **CS0508**: the return type doesn't match the overridden member, `object.ToString()`. You wrote something other than `string`, such as `void`.
            - **FormatException**: a `ToString(format, provider)` was given a format it doesn't support, yours or a built-in type's, such as `{level:Q}`.
            """,
        UnderTheHood = """
            **What a record generates.** For `record Loot(string Name, int Price)`, the compiler writes two methods. `PrintMembers(StringBuilder builder)` appends `Name = Wolf pelt, Price = 3`, one public property or field at a time, each turned into text with its own `ToString`. `ToString()` starts with `Loot { `, calls `PrintMembers`, and adds ` }`. A derived record's `PrintMembers` calls its base's first, so every property appears. That's also why records inside records print nested: each value's `ToString` is called in turn.

            **sealed ToString in records.** Each derived record normally writes its own `ToString`, so that it prints its own type's name. Declare `public sealed override string ToString()` in a base record, and derived records keep the base's version instead.

            **How interpolation finds your format.** The compiler turns `$"{bram:short}"` into calls on a string builder made for interpolation. For each value, it checks whether the value implements `IFormattable`. If it does, it calls `ToString(format, provider)`, passing the text after the colon, or null when there isn't any. If not, it calls the plain `ToString()`, and the format is ignored. So once your type implements `IFormattable`, even `{bram}` goes through `ToString(null, provider)`, which is why the plain `ToString()` must give the same answer.

            **The format provider.** `IFormatProvider` carries culture information, such as which character separates thousands. Pass it on when your `ToString` formats numbers, as in `Gold.ToString("N0", formatProvider)`, so a caller who asks for a culture gets it. A null provider means the current culture.

            **Debuggers call it.** Sharpen's debugger (lesson 1.6.4) shows an object through its own `ToString` when it has one, and so do the debuggers in other editors. A `ToString` that changed the object, or took seconds, would make debugging misleading or slow.
            """,
        Examples =
        [
            new WorkedExample(
                "A good ToString, and a record's",
                """
                var bram = new Hero("Bram", "ranger", 7);
                var pelt = new Loot("Wolf pelt", 3);
                Hero? target = null;

                Console.WriteLine(bram);
                Console.WriteLine(pelt);
                Console.WriteLine($"Target: [{target}]");

                sealed class Hero(string name, string heroClass, int level)
                {
                    public string Name { get; } = name;
                    public string HeroClass { get; } = heroClass;
                    public int Level { get; } = level;

                    public override string ToString() => $"{Name}, {HeroClass}, level {Level}";
                }

                record Loot(string Name, int Price);
                """,
                """
                It prints:

                ```
                Bram, ranger, level 7
                Loot { Name = Wolf pelt, Price = 3 }
                Target: []
                ```

                - The hero's override gives a short, one-line badge: name, class and level.
                - The record wrote its own `ToString`: its type, then each property and value.
                - `target` is null, so the interpolation puts nothing between the brackets, with no crash.

                Try `Console.WriteLine(target.ToString());`. The compiler warns that `target` may be null, and the program crashes with `NullReferenceException`.
                """),
            new WorkedExample(
                "Building on the base",
                """
                Weapon[] rack = [new Weapon("Iron sword", 4), new EnchantedWeapon("Ember blade", 12, 5)];
                foreach (var weapon in rack)
                {
                    Console.WriteLine(weapon);
                }

                class Weapon(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public override string ToString() => $"{Name} (level {Level})";
                }

                sealed class EnchantedWeapon(string name, int level, int fireBonus) : Weapon(name, level)
                {
                    public int FireBonus { get; } = fireBonus;

                    public override string ToString() => $"{base.ToString()}, +{FireBonus} fire";
                }
                """,
                """
                It prints `Iron sword (level 4)` and `Ember blade (level 12), +5 fire`.

                - `Console.WriteLine(weapon)` calls the virtual `ToString`, so each weapon describes itself, whatever the array's type.
                - The enchanted weapon's override starts with `base.ToString()`, the plain weapon's text, and adds its bonus.

                Change the base format to `{Name}, level {Level}` and run it again. Both lines change, because the enchanted weapon never repeated the format.
                """),
            new WorkedExample(
                "Formats of your own",
                """
                var ayla = new Hero("Ayla", "warden", 12, 1340);

                Console.WriteLine($"{ayla}");
                Console.WriteLine($"{ayla:short}");
                Console.WriteLine($"{ayla:sheet}");

                sealed class Hero(string name, string heroClass, int level, int gold) : IFormattable
                {
                    public string Name { get; } = name;
                    public string HeroClass { get; } = heroClass;
                    public int Level { get; } = level;
                    public int Gold { get; } = gold;

                    public override string ToString() => ToString(null, null);

                    public string ToString(string? format, IFormatProvider? formatProvider) => format switch
                    {
                        null or "G" => $"{Name}, {HeroClass}, level {Level}",
                        "short" => Name,
                        "sheet" => $"{Name} | {HeroClass} | L{Level} | {Gold.ToString("N0", formatProvider)} gold",
                        _ => throw new FormatException($"Unknown hero format: {format}"),
                    };
                }
                """,
                """
                It prints:

                ```
                Ayla, warden, level 12
                Ayla
                Ayla | warden | L12 | 1,340 gold
                ```

                - `{ayla}` has no format, so interpolation passes null, and the switch gives the usual text.
                - `{ayla:short}` passes `"short"`, and `{ayla:sheet}` passes `"sheet"`.
                - The plain `ToString()` asks for the null format, so `Console.WriteLine(ayla)` and every other caller agree.
                - The sheet formats the gold with `N0`, passing the provider along, so it gets the thousands separator.

                Try `{ayla:huge}`. The program crashes with the `FormatException` from the last arm, which is what .NET's own types do with a format they don't know.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(new Potion("Ember tonic", 25));

                record Potion(string Name, int Healing);
                """,
                "What does this print?",
                ["Potion { Name = Ember tonic, Healing = 25 }", "Potion", "Ember tonic, 25", "Potion(Ember tonic, 25)"],
                0,
                "A record writes a ToString that shows its type's name and each property with its value."),
            new PredictQuestion(
                """
                Console.WriteLine(new Recipe("Healing draught", ["moss", "water"]));

                record Recipe(string Name, string[] Ingredients);
                """,
                "What does this print?",
                ["Recipe { Name = Healing draught, Ingredients = System.String[] }", "Recipe { Name = Healing draught, Ingredients = moss, water }", "Recipe { Name = Healing draught, Ingredients = [moss, water] }", "Recipe"],
                0,
                "The record calls each property's own ToString, and arrays don't override it, so the array prints as its type's full name."),
            new PredictQuestion(
                """
                Console.WriteLine(new Elite("Grey wolf", 40));

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;

                    public override string ToString() => $"{Name} ({Health} health)";
                }

                class Elite(string name, int health) : Foe(name, health)
                {
                    public override string ToString() => $"Elite {base.ToString()}";
                }
                """,
                "What does this print?",
                ["Elite Grey wolf (40 health)", "Elite Elite", "Grey wolf (40 health)", "Elite Foe"],
                0,
                "base.ToString() runs Foe's version, and Elite puts its word in front."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A badge for a record",
                Prompt = """
                    The record's own `ToString` is fine for debugging, but the camp roster wants something friendlier. Override `Companion`'s `ToString` to return `<Name> the <Role> (level <Level>)`. It should print:

                    ```
                    Ayla the warden (level 12)
                    Bram the ranger (level 7)
                    ```
                    """,
                StarterCode = """
                    var ayla = new Companion("Ayla", "warden", 12);
                    var bram = new Companion("Bram", "ranger", 7);
                    Console.WriteLine(ayla);
                    Console.WriteLine(bram);

                    record Companion(string Name, string Role, int Level);
                    """,
                ExpectedOutput = "Ayla the warden (level 12)\nBram the ranger (level 7)",
                MustContain = ["public override string ToString()"],
                MustNotContain = ["Ayla the"],
                Hint = "Give the record a body: replace the ; with { } and put the override inside. A positional record's properties work in the interpolation like any others.",
                Solution = """
                    var ayla = new Companion("Ayla", "warden", 12);
                    var bram = new Companion("Bram", "ranger", 7);
                    Console.WriteLine(ayla);
                    Console.WriteLine(bram);

                    record Companion(string Name, string Role, int Level)
                    {
                        public override string ToString() => $"{Name} the {Role} (level {Level})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Build on the base",
                Prompt = "The elite wolf's `ToString` throws away the base class's text and prints only `Elite Grey wolf`. Use `base.ToString()` so it prints `Elite` followed by the plain foe's text. It should print `Grey wolf (40 health)` and `Elite Grey wolf (85 health)`.",
                StarterCode = """
                    Foe[] pack = [new Foe("Grey wolf", 40), new EliteFoe("Grey wolf", 85)];
                    foreach (var foe in pack)
                    {
                        Console.WriteLine(foe);
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    sealed class EliteFoe(string name, int health) : Foe(name, health)
                    {
                        public override string ToString() => $"Elite {Name}";
                    }
                    """,
                ExpectedOutput = "Grey wolf (40 health)\nElite Grey wolf (85 health)",
                MustContain = ["base.ToString()"],
                Hint = "Inside the interpolation, base.ToString() gives the text Foe's version would have returned for this object.",
                Solution = """
                    Foe[] pack = [new Foe("Grey wolf", 40), new EliteFoe("Grey wolf", 85)];
                    foreach (var foe in pack)
                    {
                        Console.WriteLine(foe);
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    sealed class EliteFoe(string name, int health) : Foe(name, health)
                    {
                        public override string ToString() => $"Elite {base.ToString()}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Arrays don't describe themselves",
                Prompt = "This prints `Recipe { Name = Healing draught, Ingredients = System.String[] }`, because arrays don't override `ToString`. Override the record's `ToString` to print the name, a colon, and the ingredients joined with `string.Join(\", \", Ingredients)`. It should print `Healing draught: moss, water, ember salt`.",
                StarterCode = """
                    var draught = new Recipe("Healing draught", ["moss", "water", "ember salt"]);
                    Console.WriteLine(draught);

                    record Recipe(string Name, string[] Ingredients);
                    """,
                ExpectedOutput = "Healing draught: moss, water, ember salt",
                MustContain = ["public override string ToString()", "string.Join("],
                Hint = "string.Join (lesson 1.9.5) puts the separator between the items. Put the whole call inside the interpolation.",
                Solution = """
                    var draught = new Recipe("Healing draught", ["moss", "water", "ember salt"]);
                    Console.WriteLine(draught);

                    record Recipe(string Name, string[] Ingredients)
                    {
                        public override string ToString() => $"{Name}: {string.Join(", ", Ingredients)}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Nothing in hand",
                Prompt = """
                    The off hand is empty, so `offHand.ToString()` crashes with **NullReferenceException**. Use interpolation for both lines instead, as in `$"Main hand: [{mainHand}]"`, which turns a null into empty text. It should print:

                    ```
                    Main hand: [Iron sword]
                    Off hand: []
                    ```
                    """,
                StarterCode = """
                    Item? mainHand = new Item("Iron sword");
                    Item? offHand = null;

                    Console.WriteLine("Main hand: [" + mainHand.ToString() + "]");
                    Console.WriteLine("Off hand: [" + offHand.ToString() + "]");

                    sealed class Item(string name)
                    {
                        public string Name { get; } = name;

                        public override string ToString() => Name;
                    }
                    """,
                ExpectedOutput = "Main hand: [Iron sword]\nOff hand: []",
                MustContain = ["{offHand}"],
                MustNotContain = [".ToString()"],
                Hint = "Interpolation calls ToString for you, and skips it when the value is null. You never need to write .ToString() inside { }.",
                Solution = """
                    Item? mainHand = new Item("Iron sword");
                    Item? offHand = null;

                    Console.WriteLine($"Main hand: [{mainHand}]");
                    Console.WriteLine($"Off hand: [{offHand}]");

                    sealed class Item(string name)
                    {
                        public string Name { get; } = name;

                        public override string ToString() => Name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Short and long",
                Prompt = """
                    The combat log wants just the hero's name, so it writes `{bram:short}`, but `Hero` ignores formats. Make `Hero` implement `IFormattable`: `public string ToString(string? format, IFormatProvider? formatProvider)` returns the usual text for `null` or `"G"`, just the name for `"short"`, and throws a `FormatException` for anything else. Make the plain `ToString()` return `ToString(null, null)`. It should print:

                    ```
                    Selected: Bram, ranger, level 7
                    Bram draws his bow.
                    ```
                    """,
                StarterCode = """
                    var bram = new Hero("Bram", "ranger", 7);
                    Console.WriteLine($"Selected: {bram}");
                    Console.WriteLine($"{bram:short} draws his bow.");

                    sealed class Hero(string name, string heroClass, int level)
                    {
                        public string Name { get; } = name;
                        public string HeroClass { get; } = heroClass;
                        public int Level { get; } = level;

                        public override string ToString() => $"{Name}, {HeroClass}, level {Level}";
                    }
                    """,
                ExpectedOutput = "Selected: Bram, ranger, level 7\nBram draws his bow.",
                MustContain = ["IFormattable", "public string ToString(string? format, IFormatProvider? formatProvider)", "FormatException"],
                Hint = "A switch expression on format: null or \"G\" => the usual text, \"short\" => Name, _ => throw new FormatException(...).",
                Solution = """
                    var bram = new Hero("Bram", "ranger", 7);
                    Console.WriteLine($"Selected: {bram}");
                    Console.WriteLine($"{bram:short} draws his bow.");

                    sealed class Hero(string name, string heroClass, int level) : IFormattable
                    {
                        public string Name { get; } = name;
                        public string HeroClass { get; } = heroClass;
                        public int Level { get; } = level;

                        public override string ToString() => ToString(null, null);

                        public string ToString(string? format, IFormatProvider? formatProvider) => format switch
                        {
                            null or "G" => $"{Name}, {HeroClass}, level {Level}",
                            "short" => Name,
                            _ => throw new FormatException($"Unknown hero format: {format}"),
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One look for the whole family",
                Prompt = "Every foe in the combat log should read the same way, but the elite record writes its own `ToString`, so it prints `EliteFoe { Name = Grey wolf, Health = 85, Title = Pack leader }`. Seal the base record's override, `public sealed override string ToString()`, so derived records keep it. It should print `Grey wolf (40 health)` and `Grey wolf (85 health)`.",
                StarterCode = """
                    Foe[] fight = [new Foe("Grey wolf", 40), new EliteFoe("Grey wolf", 85, "Pack leader")];
                    foreach (var foe in fight)
                    {
                        Console.WriteLine(foe);
                    }

                    record Foe(string Name, int Health)
                    {
                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    record EliteFoe(string Name, int Health, string Title) : Foe(Name, Health);
                    """,
                ExpectedOutput = "Grey wolf (40 health)\nGrey wolf (85 health)",
                MustContain = ["sealed override string ToString()"],
                Hint = "One word, in the base record. A sealed override can't be overridden again, so the compiler stops writing a new ToString for each derived record.",
                Solution = """
                    Foe[] fight = [new Foe("Grey wolf", 40), new EliteFoe("Grey wolf", 85, "Pack leader")];
                    foreach (var foe in fight)
                    {
                        Console.WriteLine(foe);
                    }

                    record Foe(string Name, int Health)
                    {
                        public sealed override string ToString() => $"{Name} ({Health} health)";
                    }

                    record EliteFoe(string Name, int Health, string Title) : Foe(Name, Health);
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Looking shouldn't burn oil",
                Prompt = """
                    Every time the lantern is printed, its `ToString` burns an hour of oil, so just looking at it uses it up, and `Burn` does nothing. A `ToString` must never change the object. Move `Hours--;` into `Burn()`, and make `ToString` only describe the lantern. It should print:

                    ```
                    Lantern: 3 hours of oil
                    You explore the cellar.
                    Lantern: 2 hours of oil
                    Lantern: 2 hours of oil
                    ```
                    """,
                StarterCode = """
                    var lantern = new Lantern(3);
                    Console.WriteLine(lantern);
                    Console.WriteLine("You explore the cellar.");
                    lantern.Burn();
                    Console.WriteLine(lantern);
                    Console.WriteLine(lantern);

                    sealed class Lantern(int hours)
                    {
                        public int Hours { get; private set; } = hours;

                        public void Burn()
                        {
                        }

                        public override string ToString()
                        {
                            Hours--;
                            return $"Lantern: {Hours} hours of oil";
                        }
                    }
                    """,
                ExpectedOutput = "Lantern: 3 hours of oil\nYou explore the cellar.\nLantern: 2 hours of oil\nLantern: 2 hours of oil",
                Hint = "Burning is something the game does once, when time passes. Describing the lantern can happen any number of times, in logs and debuggers, and must give the same answer each time.",
                Solution = """
                    var lantern = new Lantern(3);
                    Console.WriteLine(lantern);
                    Console.WriteLine("You explore the cellar.");
                    lantern.Burn();
                    Console.WriteLine(lantern);
                    Console.WriteLine(lantern);

                    sealed class Lantern(int hours)
                    {
                        public int Hours { get; private set; } = hours;

                        public void Burn() => Hours--;

                        public override string ToString() => $"Lantern: {Hours} hours of oil";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Formats for the combat screen",
                Prompt = """
                    Make `Combatant` implement `IFormattable` with these formats:

                    - `null` or `"G"`: `<Name> (<Health>/<MaxHealth>)`
                    - `"name"`: just the name
                    - `"bar"`: `<Name> [<bar>] <Health>/<MaxHealth>`, where the bar is 10 characters: `Health * 10 / MaxHealth` of them `#` (rounded down, as integer division does), and the rest `-`
                    - anything else: throw a `FormatException`

                    Make the plain `ToString()` return `ToString(null, null)`. It should print:

                    ```
                    Ayla [########--] 168/210
                    Grey wolf [###-------] 12/40
                    Ayla strikes Grey wolf.
                    Status: Ayla (168/210), Grey wolf (12/40)
                    ```
                    """,
                StarterCode = """
                    var ayla = new Combatant("Ayla", 168, 210);
                    var wolf = new Combatant("Grey wolf", 12, 40);

                    Console.WriteLine($"{ayla:bar}");
                    Console.WriteLine($"{wolf:bar}");
                    Console.WriteLine($"{ayla:name} strikes {wolf:name}.");
                    Console.WriteLine($"Status: {ayla}, {wolf}");

                    sealed class Combatant(string name, int health, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                        public int MaxHealth { get; } = maxHealth;
                    }
                    """,
                ExpectedOutput = "Ayla [########--] 168/210\nGrey wolf [###-------] 12/40\nAyla strikes Grey wolf.\nStatus: Ayla (168/210), Grey wolf (12/40)",
                MustContain = ["IFormattable", "FormatException"],
                MustNotContain = ["#####"],
                Hint = "Build the bar in a private method: work out how many are filled, then new string('#', filled) + new string('-', 10 - filled). Ayla has 168 of 210, and 1680 / 210 is 8.",
                Solution = """
                    var ayla = new Combatant("Ayla", 168, 210);
                    var wolf = new Combatant("Grey wolf", 12, 40);

                    Console.WriteLine($"{ayla:bar}");
                    Console.WriteLine($"{wolf:bar}");
                    Console.WriteLine($"{ayla:name} strikes {wolf:name}.");
                    Console.WriteLine($"Status: {ayla}, {wolf}");

                    sealed class Combatant(string name, int health, int maxHealth) : IFormattable
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                        public int MaxHealth { get; } = maxHealth;

                        public override string ToString() => ToString(null, null);

                        public string ToString(string? format, IFormatProvider? formatProvider) => format switch
                        {
                            null or "G" => $"{Name} ({Health}/{MaxHealth})",
                            "name" => Name,
                            "bar" => $"{Name} [{HealthBar()}] {Health}/{MaxHealth}",
                            _ => throw new FormatException($"Unknown combatant format: {format}"),
                        };

                        private string HealthBar()
                        {
                            int filled = Health * 10 / MaxHealth;
                            return new string('#', filled) + new string('-', 10 - filled);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.6.d1",
                Prompt = "This should print `Wren the shade (level 9)`. The compiler says **CS0508**: the return type doesn't match the overridden member, `object.ToString()`. This `ToString` prints instead of returning text.",
                BrokenCode = """
                    var wren = new Hero("Wren", "shade", 9);
                    Console.WriteLine(wren);

                    sealed class Hero(string name, string heroClass, int level)
                    {
                        public string Name { get; } = name;
                        public string HeroClass { get; } = heroClass;
                        public int Level { get; } = level;

                        public override void ToString() => Console.WriteLine($"{Name} the {HeroClass} (level {Level})");
                    }
                    """,
                ExpectedOutput = "Wren the shade (level 9)",
                Hint = "ToString's job is to hand back text; whoever called it decides what to do with it. The caller here is Console.WriteLine.",
                Solution = """
                    var wren = new Hero("Wren", "shade", 9);
                    Console.WriteLine(wren);

                    sealed class Hero(string name, string heroClass, int level)
                    {
                        public string Name { get; } = name;
                        public string HeroClass { get; } = heroClass;
                        public int Level { get; } = level;

                        public override string ToString() => $"{Name} the {HeroClass} (level {Level})";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.6.d2",
                Prompt = "This should print `Ayla joins the party.` and `Leader: Ayla, level 12`. It crashes with **FormatException: Unknown hero format**. `{hero:short}` works, but `{hero}` passes a null format, and so does the plain `ToString()`, and the switch has no arm for null.",
                BrokenCode = """
                    var hero = new Hero("Ayla", 12);
                    Console.WriteLine($"{hero:short} joins the party.");
                    Console.WriteLine($"Leader: {hero}");

                    sealed class Hero(string name, int level) : IFormattable
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public override string ToString() => ToString(null, null);

                        public string ToString(string? format, IFormatProvider? formatProvider) => format switch
                        {
                            "G" => $"{Name}, level {Level}",
                            "short" => Name,
                            _ => throw new FormatException($"Unknown hero format: {format}"),
                        };
                    }
                    """,
                ExpectedOutput = "Ayla joins the party.\nLeader: Ayla, level 12",
                Hint = "No format means null, and null should give the usual text, the same as \"G\". One pattern can match both.",
                Solution = """
                    var hero = new Hero("Ayla", 12);
                    Console.WriteLine($"{hero:short} joins the party.");
                    Console.WriteLine($"Leader: {hero}");

                    sealed class Hero(string name, int level) : IFormattable
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public override string ToString() => ToString(null, null);

                        public string ToString(string? format, IFormatProvider? formatProvider) => format switch
                        {
                            null or "G" => $"{Name}, level {Level}",
                            "short" => Name,
                            _ => throw new FormatException($"Unknown hero format: {format}"),
                        };
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What should a good `ToString` return?",
                null,
                ["A short, one-line summary, such as a name and a level", "Every field, each on its own line", "null when there's nothing useful to say", "Text that can be saved and loaded again"],
                0,
                "ToString is for debugging, logs and quick displays. Saving belongs to JSON (unit 4.8), and ToString should never return null."),
            new QuizQuestion(
                "`record Coins(int Gold, int Silver)`. What does `Console.WriteLine(new Coins(3, 20))` print?",
                null,
                ["Coins { Gold = 3, Silver = 20 }", "Coins", "3, 20", "Coins(3, 20)"],
                0,
                "A record's generated ToString shows its type's name, then each public property and its value in braces."),
            new QuizQuestion(
                "How does a derived class reuse its base class's text?",
                null,
                ["It calls base.ToString() inside its own override", "It calls this.ToString()", "It leaves out the word override", "It copies the base's interpolated string"],
                0,
                "this.ToString() would call the derived override itself, forever. base.ToString() runs the base class's version for this object."),
            new QuizQuestion(
                "`Hero` implements `IFormattable`. What does `$\"{hero:short}\"` call?",
                null,
                ["hero.ToString(\"short\", provider)", "hero.ToString(), then shortens the result", "string.Format(\"short\")", "Nothing: format strings only work on numbers"],
                0,
                "Interpolation passes the text after the colon as the format to IFormattable.ToString. Without IFormattable, the format is ignored."),
            new QuizQuestion(
                "`Hero? target = null;` What does `$\"Target: {target}\"` give?",
                null,
                ["Target: with nothing after it", "Target: null", "It throws NullReferenceException", "Target: Hero"],
                0,
                "Interpolation treats a null value as empty text. Calling target.ToString() yourself is what would throw."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.6.c1", "The rules for a good ToString", "Short, one line, never null, never throws, never changes the object. For debugging and logs, not for saving."),
            new RecapCard("2.10.6.c2", "What does a record's ToString print?", "Its type's name, then each public property in braces: Loot { Name = Wolf pelt, Price = 3 }. Arrays inside print as their type."),
            new RecapCard("2.10.6.c3", "How do you give a type its own format strings?", "Implement IFormattable: ToString(string? format, IFormatProvider? formatProvider), switch on the format, and make ToString() return ToString(null, null)."),
            new RecapCard("2.10.6.c4", "How do you extend a base class's ToString?", "Override it and start from base.ToString(), as in $\"{base.ToString()}, +5 fire\"."),
        ],
    };

    private static LessonContent WhyHashCodesMatter() => new()
    {
        LessonId = "2.10.7",
        Concept = """
            Since lesson 2.9.8 you've heard that equal objects must have equal hash codes. This lesson shows why, with a first look at the collection that depends on it most: **`HashSet<T>`**, a set of items with no duplicates. Unit 3.2 covers sets and dictionaries fully; here you only need three of its members.

            **Finding things fast.** `Array.IndexOf` checks every slot, one by one, so a bag of 10,000 items can mean 10,000 comparisons. A **hash table** does better. It keeps many small groups, called **buckets**, and files each item in the bucket its hash code points to. To find an item, it works out the item's hash code, goes straight to that one bucket, and compares with `Equals` only against the few items there.

            Picture the quartermaster's store with a hundred numbered bins. She doesn't search the whole store for a lantern: the lantern's tag says "bin 42", so she goes to bin 42 and looks through the three things in it. The tag is the hash code.

            **A first look at HashSet<T>.** `HashSet<GridPos>` is "a set of map positions", with the blank filled in just like `IComparable<Hero>` (lesson 2.8.8):

            ```
            var visited = new HashSet<GridPos>();
            visited.Add(new GridPos(4, 2));
            Console.WriteLine(visited.Contains(new GridPos(4, 2)));
            Console.WriteLine(visited.Count);
            ```

            That prints `True` and `1`, when `GridPos` has value equality. `Add` puts an item in, unless an equal one is already there, and returns `true` if it added it. `Contains` asks whether an equal item is in the set. `Count` is how many items it holds.

            **Why equal means equal hash codes.** Suppose two equal positions had different hash codes. `Contains` would work out the hash code of the one you're looking for, go to *its* bucket, and never look in the bucket where the other one was filed. The set says no, with an equal item inside it. That's exactly what happens when a class overrides `Equals` but not `GetHashCode`: `object`'s version gives every object its own number.

            **Why hash codes may repeat.** There are only about 4 billion `int` values, and far more possible positions, names or loot drops, so different items sometimes share a hash code. That's allowed: they share a bucket, and `Equals` tells them apart. But the more items share a hash code, the more comparisons each lookup needs. A `GetHashCode` that returns the same number for everything is correct, and turns the set into a slow list.

            **Never change a key.** The set files an item under the hash code it had when it went in. Change a value the hash code uses, and the item sits in the wrong bucket: `Contains` can't find it, even when you pass the very same object. Give value equality to unchangeable types; when something must change, remove it, change it, and add it back.

            **Hash codes aren't IDs.** They can repeat, and they change between runs: strings and `HashCode.Combine` mix in a random seed each time a program starts. Never save a hash code, show it as an ID, or use it to decide whether two things are equal.

            **The good news.** Records, record structs, tuples, strings, numbers and enums get all of this right already. You only need care when you write `Equals` yourself.

            **Traps:**

            - A set that keeps "duplicates", or can't find what's in it: `Equals` without `GetHashCode`, or the two disagree about what's equal.
            - An item lost after a change: a value `GetHashCode` uses changed while the item was in a set.
            - A slow set: a hash code that puts most items in the same bucket.
            """,
        UnderTheHood = """
            **Inside HashSet<T>.** The set keeps an array of buckets and an array of entries. Each entry holds an item, the item's hash code, and a link to the next entry in the same bucket. To add or find an item, the set:

            1. Calls `GetHashCode()` once.
            2. Picks a bucket: the hash code's remainder after dividing by the number of buckets.
            3. Walks that bucket's short chain. For each entry it compares the stored hash code first, a cheap `int` comparison, and only when it matches does it call `Equals`.

            So `Equals` only runs for items whose hash codes match exactly. With a good hash code, most lookups call `Equals` once, or not at all.

            **Growing.** When the entries fill up, the set makes bigger arrays, roughly double, with a prime number of buckets, and files every entry again using the hash code it stored. It doesn't call `GetHashCode` again for items already inside, which is one more reason a changed item can't be found: its stored hash code is the old one.

            **Why the random seed.** If hash codes were predictable, someone could feed a program a list of strings that all share one hash code, turning every lookup into a slow walk down one long chain. Randomising string hash codes each run, as .NET does, makes that attack impractical. It's also why a hash code means nothing outside the run that made it.

            **How Contains decides.** `Contains(item)` is true only if an entry in the item's bucket has the same stored hash code *and* `Equals` says true. Both halves come from your type. If they disagree, the set gives wrong answers, with no error.

            **Dictionaries work the same way.** `Dictionary<TKey, TValue>` (lesson 3.2.1) files each value under its key's hash code. Everything in this lesson applies to keys: equal keys need equal hash codes, and a key must never change while it's in the dictionary.
            """,
        Examples =
        [
            new WorkedExample(
                "Rooms explored, counted once",
                """
                GridPos[] path = [new GridPos(0, 0), new GridPos(1, 0), new GridPos(1, 1), new GridPos(1, 0), new GridPos(0, 0)];
                var visited = new HashSet<GridPos>();

                foreach (var step in path)
                {
                    if (visited.Add(step))
                    {
                        Console.WriteLine($"New room at ({step.X}, {step.Y})");
                    }
                    else
                    {
                        Console.WriteLine($"Back in ({step.X}, {step.Y})");
                    }
                }
                Console.WriteLine($"Rooms explored: {visited.Count}");

                readonly record struct GridPos(int X, int Y);
                """,
                """
                It prints:

                ```
                New room at (0, 0)
                New room at (1, 0)
                New room at (1, 1)
                Back in (1, 0)
                Back in (0, 0)
                Rooms explored: 3
                ```

                - `visited.Add(step)` returns `true` the first time a position goes in, and `false` when an equal one is already there.
                - `GridPos` is a record struct, so equal positions are equal and get equal hash codes. The set finds `(1, 0)` again even though the path made a brand new `GridPos` for it.
                - `Count` is the number of different rooms, however often the hero walked through them.

                Try changing `readonly record struct GridPos(int X, int Y);` into a class with `X` and `Y` properties and no `Equals`. Every step becomes a "new room", because every object is different from every other.
                """),
            new WorkedExample(
                "Equals without GetHashCode",
                """
                var visited = new HashSet<Room>();
                visited.Add(new Room("Ashford", "Inn cellar"));

                var sameRoom = new Room("Ashford", "Inn cellar");
                Console.WriteLine($"Equal: {sameRoom.Equals(new Room("Ashford", "Inn cellar"))}");
                Console.WriteLine($"Found in the set: {visited.Contains(sameRoom)}");

                sealed class Room(string zone, string name)
                {
                    public string Zone { get; } = zone;
                    public string Name { get; } = name;

                    public override bool Equals(object? obj) => obj is Room other && Zone == other.Zone && Name == other.Name;
                }
                """,
                """
                It prints `Equal: True` and then, almost certainly, `Found in the set: False`, with warning CS0659.

                - `Equals` says the two cellars are equal.
                - But `Room` didn't override `GetHashCode`, so each object has its own number from `object`. The set looks in the bucket for `sameRoom`'s number, and the cellar it holds was filed under a different one. (Two objects could share a number by chance, but it's very rare.)

                Add `public override int GetHashCode() => HashCode.Combine(Zone, Name);` and run it again. Now equal rooms get equal hash codes, and the second line says `True`.
                """),
            new WorkedExample(
                "A changed key goes missing",
                """
                var camp = new Marker(4, 2);
                var markers = new HashSet<Marker>();
                markers.Add(camp);
                Console.WriteLine($"Before the move: {markers.Contains(camp)}");

                camp.X = 9;
                Console.WriteLine($"After the move: {markers.Contains(camp)}");
                Console.WriteLine($"Still counted: {markers.Count}");

                sealed class Marker(int x, int y) : IEquatable<Marker>
                {
                    public int X { get; set; } = x;
                    public int Y { get; set; } = y;

                    public bool Equals(Marker? other) => other is not null && X == other.X && Y == other.Y;

                    public override bool Equals(object? obj) => Equals(obj as Marker);

                    public override int GetHashCode() => HashCode.Combine(X, Y);
                }
                """,
                """
                It prints `Before the move: True`, `After the move: False` and `Still counted: 1`.

                - The marker went in at (4, 2), and the set stored the hash code it had then.
                - Changing `X` to 9 changes the marker's hash code. `Contains(camp)` works out the new one and looks for an entry with it, but the only entry has the old one stored.
                - The marker is still in the set, and still counted: it's just in the wrong place, where nothing can find it.

                Try removing the marker before the change and adding it back after: `markers.Remove(camp); camp.X = 9; markers.Add(camp);`. Better still, make markers unchangeable, so the problem can't happen.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var seen = new HashSet<string>();
                Console.WriteLine(seen.Add("wolf"));
                Console.WriteLine(seen.Add("bear"));
                Console.WriteLine(seen.Add("wolf"));
                Console.WriteLine(seen.Count);
                """,
                "What does this print?",
                ["True, True, False, 2", "True, True, True, 3", "True, True, False, 3", "True, False, False, 1"],
                0,
                "Add returns false when an equal item is already in the set, and doesn't add it. Strings compare by their text and hash by it too, so the second wolf is a duplicate."),
            new PredictQuestion(
                """
                var bag = new HashSet<Gem>();
                bag.Add(new Gem("Ruby"));
                bag.Add(new Gem("Ruby"));
                Console.WriteLine(bag.Count);

                record Gem(string Name);
                """,
                "What does this print?",
                ["1", "2", "0", "Nothing: a record can't go in a HashSet"],
                0,
                "A record has value equality and a GetHashCode to match, so the second ruby is equal to the first, and isn't added."),
            new PredictQuestion(
                """
                var pouch = new HashSet<Rune>();
                pouch.Add(new Rune("fire"));
                pouch.Add(new Rune("frost"));
                Console.WriteLine(pouch.Contains(new Rune("frost")));

                sealed class Rune(string element)
                {
                    public string Element { get; } = element;

                    public override bool Equals(object? obj) => obj is Rune other && Element == other.Element;
                    public override int GetHashCode() => 7;
                }
                """,
                "What does this print?",
                ["True: it's correct, but every rune lands in one bucket", "False: hash codes must be different", "It throws, because two runes share a hash code", "True, and it's the fastest hash possible"],
                0,
                "Equal runes do get equal hash codes, so the rule holds and Contains works. But every rune shares bucket 7, so each lookup compares against all of them, like a list."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.10.7.e1",
                Tier = ExerciseTier.Core,
                Title = "The map that forgets",
                Prompt = "The journey passes the Ashford market square twice, so the set should hold 3 rooms. `Room` overrides `Equals` but not `GetHashCode`, so equal rooms get different hash codes and the set keeps both. Override `GetHashCode` with `HashCode.Combine(Zone, Name)`. It should print `Rooms explored: 3`.",
                StarterCode = """
                    Room[] journey =
                    [
                        new Room("Ashford", "Market square"),
                        new Room("Ashford", "Inn cellar"),
                        new Room("Ashford", "Market square"),
                        new Room("Fenmarsh", "Inn cellar"),
                    ];

                    var explored = new HashSet<Room>();
                    foreach (var room in journey)
                    {
                        explored.Add(room);
                    }
                    Console.WriteLine($"Rooms explored: {explored.Count}");

                    sealed class Room(string zone, string name)
                    {
                        public string Zone { get; } = zone;
                        public string Name { get; } = name;

                        public override bool Equals(object? obj) => obj is Room other && Zone == other.Zone && Name == other.Name;
                    }
                    """,
                ExpectedOutput = "Rooms explored: 3",
                MustContain = ["public override int GetHashCode()", "HashCode.Combine(Zone, Name)"],
                Hint = "The hash code uses exactly the values Equals compares. The two inn cellars are in different zones, so they're different rooms.",
                Solution = """
                    Room[] journey =
                    [
                        new Room("Ashford", "Market square"),
                        new Room("Ashford", "Inn cellar"),
                        new Room("Ashford", "Market square"),
                        new Room("Fenmarsh", "Inn cellar"),
                    ];

                    var explored = new HashSet<Room>();
                    foreach (var room in journey)
                    {
                        explored.Add(room);
                    }
                    Console.WriteLine($"Rooms explored: {explored.Count}");

                    sealed class Room(string zone, string name)
                    {
                        public string Zone { get; } = zone;
                        public string Name { get; } = name;

                        public override bool Equals(object? obj) => obj is Room other && Zone == other.Zone && Name == other.Name;

                        public override int GetHashCode() => HashCode.Combine(Zone, Name);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e2",
                Tier = ExerciseTier.Core,
                Title = "First kill",
                Prompt = """
                    The first time you slay a new kind of foe, its loot rolls twice. Go through the log with a `HashSet<string>` of kinds already slain, and print a line only when `Add` says the kind is new. Then print how many kinds there were. It should print:

                    ```
                    First Grey wolf: loot rolls twice!
                    First Bandit: loot rolls twice!
                    First Cave bear: loot rolls twice!
                    Kinds of foe: 3
                    ```
                    """,
                StarterCode = """
                    string[] slain = ["Grey wolf", "Bandit", "Grey wolf", "Cave bear", "Bandit", "Grey wolf"];

                    // Announce each first kill, then count the kinds.
                    """,
                ExpectedOutput = "First Grey wolf: loot rolls twice!\nFirst Bandit: loot rolls twice!\nFirst Cave bear: loot rolls twice!\nKinds of foe: 3",
                MustContain = ["HashSet<string>", ".Add("],
                MustNotContain = ["Kinds of foe: 3"],
                Hint = "var kinds = new HashSet<string>(); then in the loop, if (kinds.Add(foe)) prints the line. kinds.Count is the number of different kinds.",
                Solution = """
                    string[] slain = ["Grey wolf", "Bandit", "Grey wolf", "Cave bear", "Bandit", "Grey wolf"];

                    var kinds = new HashSet<string>();
                    foreach (var foe in slain)
                    {
                        if (kinds.Add(foe))
                        {
                            Console.WriteLine($"First {foe}: loot rolls twice!");
                        }
                    }
                    Console.WriteLine($"Kinds of foe: {kinds.Count}");
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Hash what Equals compares",
                Prompt = """
                    The guild register knows each hireling by name, whatever level they signed up at, so Bram should be turned away the second time. `Equals` compares names only, but `GetHashCode` mixes in the level too, so the two Brams get different hash codes and the set never compares them. Make `GetHashCode` return `Name.GetHashCode()`. It should print:

                    ```
                    Bram is already registered.
                    Hirelings registered: 2
                    ```
                    """,
                StarterCode = """
                    Hireling[] signUps = [new Hireling("Bram", 3), new Hireling("Wren", 5), new Hireling("Bram", 4)];

                    var register = new HashSet<Hireling>();
                    foreach (var hireling in signUps)
                    {
                        if (!register.Add(hireling))
                        {
                            Console.WriteLine($"{hireling.Name} is already registered.");
                        }
                    }
                    Console.WriteLine($"Hirelings registered: {register.Count}");

                    sealed class Hireling(string name, int level) : IEquatable<Hireling>
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public bool Equals(Hireling? other) => other is not null && Name == other.Name;

                        public override bool Equals(object? obj) => Equals(obj as Hireling);

                        public override int GetHashCode() => HashCode.Combine(Name, Level);
                    }
                    """,
                ExpectedOutput = "Bram is already registered.\nHirelings registered: 2",
                MustContain = ["Name.GetHashCode()"],
                MustNotContain = ["HashCode.Combine(Name, Level)"],
                Hint = "A value that Equals ignores must not change the hash code, or two equal hirelings can hash differently.",
                Solution = """
                    Hireling[] signUps = [new Hireling("Bram", 3), new Hireling("Wren", 5), new Hireling("Bram", 4)];

                    var register = new HashSet<Hireling>();
                    foreach (var hireling in signUps)
                    {
                        if (!register.Add(hireling))
                        {
                            Console.WriteLine($"{hireling.Name} is already registered.");
                        }
                    }
                    Console.WriteLine($"Hirelings registered: {register.Count}");

                    sealed class Hireling(string name, int level) : IEquatable<Hireling>
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public bool Equals(Hireling? other) => other is not null && Name == other.Name;

                        public override bool Equals(object? obj) => Equals(obj as Hireling);

                        public override int GetHashCode() => Name.GetHashCode();
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Remove, change, add back",
                Prompt = """
                    The camp moves east, and changing `X` changes the marker's hash code, so the set can't find it any more. Before the change, take the marker out with `markers.Remove(camp)`, and after it, put it back with `markers.Add(camp)`. It should print:

                    ```
                    Camp found after the move: True
                    Markers: 2
                    ```
                    """,
                StarterCode = """
                    var camp = new Marker("Camp", 4, 2);
                    var markers = new HashSet<Marker>();
                    markers.Add(camp);
                    markers.Add(new Marker("Shrine", 7, 1));

                    camp.X = 9;

                    Console.WriteLine($"Camp found after the move: {markers.Contains(camp)}");
                    Console.WriteLine($"Markers: {markers.Count}");

                    sealed class Marker(string name, int x, int y) : IEquatable<Marker>
                    {
                        public string Name { get; } = name;
                        public int X { get; set; } = x;
                        public int Y { get; set; } = y;

                        public bool Equals(Marker? other) => other is not null && Name == other.Name && X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => Equals(obj as Marker);

                        public override int GetHashCode() => HashCode.Combine(Name, X, Y);
                    }
                    """,
                ExpectedOutput = "Camp found after the move: True\nMarkers: 2",
                MustContain = ["markers.Remove(camp)", "markers.Add(camp)"],
                Hint = "Remove has to find the marker, so it must run while the marker still has its old hash code: before camp.X changes. An unchangeable marker would avoid all this.",
                Solution = """
                    var camp = new Marker("Camp", 4, 2);
                    var markers = new HashSet<Marker>();
                    markers.Add(camp);
                    markers.Add(new Marker("Shrine", 7, 1));

                    markers.Remove(camp);
                    camp.X = 9;
                    markers.Add(camp);

                    Console.WriteLine($"Camp found after the move: {markers.Contains(camp)}");
                    Console.WriteLine($"Markers: {markers.Count}");

                    sealed class Marker(string name, int x, int y) : IEquatable<Marker>
                    {
                        public string Name { get; } = name;
                        public int X { get; set; } = x;
                        public int Y { get; set; } = y;

                        public bool Equals(Marker? other) => other is not null && Name == other.Name && X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => Equals(obj as Marker);

                        public override int GetHashCode() => HashCode.Combine(Name, X, Y);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Count the sets",
                Prompt = """
                    Without running it, work out what this prints, and print the same line.

                    ```
                    var coins = new HashSet<Coin>();
                    coins.Add(new Coin(5));
                    coins.Add(new Coin(5));

                    var tokens = new HashSet<Token>();
                    tokens.Add(new Token(5));
                    tokens.Add(new Token(5));

                    var words = new HashSet<string>();
                    words.Add("ember");
                    words.Add("Ember");

                    Console.WriteLine($"{coins.Count} {tokens.Count} {words.Count}");

                    record Coin(int Value);

                    sealed class Token(int value)
                    {
                        public int Value { get; } = value;
                    }
                    ```
                    """,
                StarterCode = "// Print what the program in the prompt prints.\n",
                ExpectedOutput = "1 2 2",
                MustNotContain = ["HashSet", "record"],
                Hint = "A record has value equality. A class without its own Equals has identity, so two tokens are two tokens. Strings compare exactly, case included.",
                Solution = "Console.WriteLine(\"1 2 2\");",
            },
            new Exercise
            {
                Id = "2.10.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Names in any case",
                Prompt = """
                    Players reserve hero names, and `Bram` and `BRAM` count as the same name. `Equals` ignores case already, but `GetHashCode` doesn't, so names that differ only in case get different hash codes and both get in. Make `GetHashCode` return `Text.GetHashCode(StringComparison.OrdinalIgnoreCase)`. For the names typed in, it should print:

                    ```
                    Taken: BRAM
                    Taken: Wren
                    Names reserved: 3
                    ```
                    """,
                StarterCode = """
                    var reserved = new HashSet<HeroName>();
                    string? typed = Console.ReadLine();
                    while (typed is not null)
                    {
                        if (!reserved.Add(new HeroName(typed)))
                        {
                            Console.WriteLine($"Taken: {typed}");
                        }

                        typed = Console.ReadLine();
                    }
                    Console.WriteLine($"Names reserved: {reserved.Count}");

                    sealed class HeroName(string text) : IEquatable<HeroName>
                    {
                        public string Text { get; } = text;

                        public bool Equals(HeroName? other) =>
                            other is not null && string.Equals(Text, other.Text, StringComparison.OrdinalIgnoreCase);

                        public override bool Equals(object? obj) => Equals(obj as HeroName);

                        public override int GetHashCode() => Text.GetHashCode();
                    }
                    """,
                ExpectedOutput = "Taken: BRAM\nTaken: Wren\nNames reserved: 3",
                Input = ["Bram", "wren", "BRAM", "Wren", "Ayla"],
                MustContain = ["Text.GetHashCode(StringComparison.OrdinalIgnoreCase)"],
                Hint = "Equal must mean equal hash codes. If Equals ignores case, the hash code must ignore it too, and string has a GetHashCode that takes a StringComparison for exactly this.",
                Solution = """
                    var reserved = new HashSet<HeroName>();
                    string? typed = Console.ReadLine();
                    while (typed is not null)
                    {
                        if (!reserved.Add(new HeroName(typed)))
                        {
                            Console.WriteLine($"Taken: {typed}");
                        }

                        typed = Console.ReadLine();
                    }
                    Console.WriteLine($"Names reserved: {reserved.Count}");

                    sealed class HeroName(string text) : IEquatable<HeroName>
                    {
                        public string Text { get; } = text;

                        public bool Equals(HeroName? other) =>
                            other is not null && string.Equals(Text, other.Text, StringComparison.OrdinalIgnoreCase);

                        public override bool Equals(object? obj) => Equals(obj as HeroName);

                        public override int GetHashCode() => Text.GetHashCode(StringComparison.OrdinalIgnoreCase);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Hash codes aren't IDs",
                Prompt = """
                    The trader decides whether two items are the same by comparing their hash codes. `Item`'s hash code is the length of its name: weak, but within the rules, since equal items always share it. So a rope and a lamp, both four letters, look like the same thing. Hash codes may repeat; only `Equals` decides. Make `SameItem` use `Equals`. It should print:

                    ```
                    Rope and Lamp: different
                    Rope and Rope: same
                    ```
                    """,
                StarterCode = """
                    var rope = new Item("Rope", 2);
                    var lamp = new Item("Lamp", 9);
                    var otherRope = new Item("Rope", 2);

                    Console.WriteLine($"Rope and Lamp: {(SameItem(rope, lamp) ? "same" : "different")}");
                    Console.WriteLine($"Rope and Rope: {(SameItem(rope, otherRope) ? "same" : "different")}");

                    static bool SameItem(Item a, Item b) => a.GetHashCode() == b.GetHashCode();

                    sealed class Item(string name, int price) : IEquatable<Item>
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public bool Equals(Item? other) => other is not null && Name == other.Name && Price == other.Price;

                        public override bool Equals(object? obj) => Equals(obj as Item);

                        public override int GetHashCode() => Name.Length;
                    }
                    """,
                ExpectedOutput = "Rope and Lamp: different\nRope and Rope: same",
                MustContain = ["a.Equals(b)"],
                MustNotContain = ["GetHashCode() =="],
                Hint = "Different hash codes prove two things are different, but equal hash codes prove nothing. The set uses them only to pick a bucket, then asks Equals.",
                Solution = """
                    var rope = new Item("Rope", 2);
                    var lamp = new Item("Lamp", 9);
                    var otherRope = new Item("Rope", 2);

                    Console.WriteLine($"Rope and Lamp: {(SameItem(rope, lamp) ? "same" : "different")}");
                    Console.WriteLine($"Rope and Rope: {(SameItem(rope, otherRope) ? "same" : "different")}");

                    static bool SameItem(Item a, Item b) => a.Equals(b);

                    sealed class Item(string name, int price) : IEquatable<Item>
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public bool Equals(Item? other) => other is not null && Name == other.Name && Price == other.Price;

                        public override bool Equals(object? obj) => Equals(obj as Item);

                        public override int GetHashCode() => Name.Length;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.10.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Footprints",
                Prompt = """
                    The hero starts at (0, 0) and walks the path, one square per letter: `N` adds 1 to Y, `S` takes 1 from Y, `E` adds 1 to X, and `W` takes 1 from X. Give `GridPos` value equality by hand (no record): implement `IEquatable<GridPos>`, override `Equals(object?)` and `GetHashCode`. Then keep a `HashSet<GridPos>` of squares visited, starting with (0, 0). The first time the hero steps on a square already visited, print where and after how many steps. At the end, print how many different squares were visited. It should print:

                    ```
                    First crossing: (0, 1) after 7 steps
                    Squares visited: 9
                    ```
                    """,
                StarterCode = """
                    string path = "NNEESWWSSE";

                    // Walk the path and keep track of the squares visited.

                    sealed class GridPos(int x, int y)
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;
                    }
                    """,
                ExpectedOutput = "First crossing: (0, 1) after 7 steps\nSquares visited: 9",
                MustContain = ["HashSet<GridPos>", "IEquatable<GridPos>", "public override int GetHashCode()"],
                MustNotContain = ["record", "after 7"],
                Hint = "Each step makes a new GridPos from the current one. visited.Add returns false for a square already visited; use a bool so only the first crossing is printed. The step number is the loop index plus 1.",
                Solution = """
                    string path = "NNEESWWSSE";

                    var position = new GridPos(0, 0);
                    var visited = new HashSet<GridPos>();
                    visited.Add(position);
                    bool crossed = false;

                    for (int i = 0; i < path.Length; i++)
                    {
                        position = path[i] switch
                        {
                            'N' => new GridPos(position.X, position.Y + 1),
                            'S' => new GridPos(position.X, position.Y - 1),
                            'E' => new GridPos(position.X + 1, position.Y),
                            _ => new GridPos(position.X - 1, position.Y),
                        };

                        if (!visited.Add(position) && !crossed)
                        {
                            Console.WriteLine($"First crossing: ({position.X}, {position.Y}) after {i + 1} steps");
                            crossed = true;
                        }
                    }
                    Console.WriteLine($"Squares visited: {visited.Count}");

                    sealed class GridPos(int x, int y) : IEquatable<GridPos>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(GridPos? other) => other is not null && X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => Equals(obj as GridPos);

                        public override int GetHashCode() => HashCode.Combine(X, Y);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.10.7.d1",
                Prompt = "The pantry should hold each ingredient once, so this should print `Ingredients: 2`. It prints `Ingredients: 3`. `Equals` compares names, but `GetHashCode` returns each object's own ticket number, so the two moonleafs get different hash codes, and the set never even compares them.",
                BrokenCode = """
                    var pantry = new HashSet<Ingredient>();
                    pantry.Add(new Ingredient("Moonleaf"));
                    pantry.Add(new Ingredient("Bitterroot"));
                    pantry.Add(new Ingredient("Moonleaf"));
                    Console.WriteLine($"Ingredients: {pantry.Count}");

                    sealed class Ingredient : IEquatable<Ingredient>
                    {
                        private static int _nextTicket;

                        public Ingredient(string name)
                        {
                            Name = name;
                            Ticket = ++_nextTicket;
                        }

                        public string Name { get; }
                        public int Ticket { get; }

                        public bool Equals(Ingredient? other) => other is not null && Name == other.Name;

                        public override bool Equals(object? obj) => Equals(obj as Ingredient);

                        public override int GetHashCode() => Ticket;
                    }
                    """,
                ExpectedOutput = "Ingredients: 2",
                Hint = "A hash code doesn't need to be unique. It needs to be the same for equal objects, so it must come from what Equals compares.",
                Solution = """
                    var pantry = new HashSet<Ingredient>();
                    pantry.Add(new Ingredient("Moonleaf"));
                    pantry.Add(new Ingredient("Bitterroot"));
                    pantry.Add(new Ingredient("Moonleaf"));
                    Console.WriteLine($"Ingredients: {pantry.Count}");

                    sealed class Ingredient : IEquatable<Ingredient>
                    {
                        private static int _nextTicket;

                        public Ingredient(string name)
                        {
                            Name = name;
                            Ticket = ++_nextTicket;
                        }

                        public string Name { get; }
                        public int Ticket { get; }

                        public bool Equals(Ingredient? other) => other is not null && Name == other.Name;

                        public override bool Equals(object? obj) => Equals(obj as Ingredient);

                        public override int GetHashCode() => Name.GetHashCode();
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.10.7.d2",
                Prompt = "Ashford Crossing is unlocked, so this should print `You travel to Ashford Crossing.` It prints `You haven't unlocked Ashford Crossing.` `Waystone` is a class with no equality of its own, so the set only recognises the very objects it holds. Make it a record, `record Waystone(string Name);`, which brings an `Equals` and a `GetHashCode` that agree.",
                BrokenCode = """
                    var unlocked = new HashSet<Waystone>();
                    unlocked.Add(new Waystone("Ashford Crossing"));
                    unlocked.Add(new Waystone("Fenmarsh Ferry"));

                    var destination = new Waystone("Ashford Crossing");
                    Console.WriteLine(unlocked.Contains(destination) ? $"You travel to {destination.Name}." : $"You haven't unlocked {destination.Name}.");

                    sealed class Waystone(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "You travel to Ashford Crossing.",
                Hint = "A positional record keeps the Name property and the constructor call new Waystone(\"Ashford Crossing\"), and adds value equality with a matching hash code.",
                Solution = """
                    var unlocked = new HashSet<Waystone>();
                    unlocked.Add(new Waystone("Ashford Crossing"));
                    unlocked.Add(new Waystone("Fenmarsh Ferry"));

                    var destination = new Waystone("Ashford Crossing");
                    Console.WriteLine(unlocked.Contains(destination) ? $"You travel to {destination.Name}." : $"You haven't unlocked {destination.Name}.");

                    record Waystone(string Name);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why must equal objects have equal hash codes?",
                null,
                ["A hash set only looks in the bucket the hash code points to", "So they can be saved to a file and reloaded", "Because == compares hash codes", "To stop two objects ever sharing a bucket"],
                0,
                "If an equal item was filed under a different hash code, it sits in a different bucket, and the set never looks there."),
            new QuizQuestion(
                "Two different objects happen to have the same hash code. What happens in a HashSet?",
                null,
                ["Nothing goes wrong: they share a bucket, and Equals tells them apart", "The second replaces the first", "Add throws an exception", "The set treats them as equal"],
                0,
                "Sharing a hash code is allowed and expected. It only costs speed when it happens a lot."),
            new QuizQuestion(
                "You change a value that `GetHashCode` uses while the object is in a set. What's likely?",
                null,
                ["Contains can't find it any more, even when given the same object", "The set moves it to the right bucket by itself", "The program no longer compiles", "The set throws an exception straight away"],
                0,
                "The set stored the old hash code and filed the object under it. Lookups now work out the new one and search in the wrong place."),
            new QuizQuestion(
                "Why should you never save hash codes in a file, or use them as IDs?",
                null,
                ["They can repeat, and they change from one run to the next", "They're too big to store", "Files can't hold int values", "They're only allowed inside a HashSet"],
                0,
                "Strings and HashCode.Combine use a random seed chosen when the program starts. And two different objects can share one."),
            new QuizQuestion(
                "What does `set.Add(item)` return?",
                null,
                ["true if it added the item, false if an equal item was already there", "The new count", "The item's hash code", "Nothing: it's a void method"],
                0,
                "That bool makes \"is this new?\" checks easy, such as a first-kill bonus or a visited room."),
        ],
        RecapCards =
        [
            new RecapCard("2.10.7.c1", "How does a hash set find an item quickly?", "It uses the hash code to pick one bucket, then compares with Equals only against the few items in that bucket."),
            new RecapCard("2.10.7.c2", "What goes wrong when Equals and GetHashCode disagree?", "Equal items land in different buckets, so the set keeps duplicates and Contains says false."),
            new RecapCard("2.10.7.c3", "Why must an item not change while it's in a set?", "The set filed it under its old hash code. After a change, lookups search the bucket for the new one and miss it."),
            new RecapCard("2.10.7.c4", "Can different objects share a hash code?", "Yes. It's allowed, and Equals tells them apart; it only slows lookups when it happens often."),
        ],
    };
}
