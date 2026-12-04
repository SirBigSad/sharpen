namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.9, Records, structs and value semantics: value types and reference types, and types of your own that behave like values.</summary>
internal static class Unit_2_9
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ValueTypesVsReferenceTypes(),
        Structs(),
        ReadonlyStructs(),
        Records(),
        PositionalRecords(),
        WithExpressions(),
        RecordStructs(),
        ValueEquality(),
        RefStructBasics(),
        BoxingAndUnboxing(),
        ChoosingClassStructOrRecord(),
    ];

    private static LessonContent ValueTypesVsReferenceTypes() => new()
    {
        LessonId = "2.9.1",
        Concept = """
            Every type in C# belongs to one of two families, and the family decides what happens when a value is copied. Lesson 2.1.9 introduced them; this unit is about using them on purpose, and making value types of your own.

            - A variable of a **value type** holds the value itself.
            - A variable of a **reference type** holds a **reference**: directions to an object that lives on the heap.

            Picture a number written on a slip of paper, and the address of the guildhall. Copy the slip and you have two numbers: scribble on one, and the other is unchanged. Copy the address and you have two ways to reach one hall: if someone repaints it, everyone who visits sees the new paint.

            **Copies happen all the time.** Assigning one variable to another, passing an argument, returning from a method and reading an element out of an array all copy what the variable holds:

            - For a value type, that's the whole value, so the two copies are independent.
            - For a reference type, that's the reference, so both point at one shared object. Change the object through either, and both see it.

            **Which is which:**

            - **Value types**: every number type (`int`, `double`, `decimal` and the rest), `bool`, `char`, enums, `DateTime`, `TimeSpan`, `DateOnly`, tuples such as `(int X, int Y)`, and every **struct**, which you'll write in lesson 2.9.2. `int` is itself a struct: it's C#'s name for `System.Int32`.
            - **Reference types**: every **class** (your `Hero`, and .NET's `string` and `Random`), every array, even an `int[]`, and interfaces. Records (lesson 2.9.4) are reference types too, unless you ask for a value type.

            **How to tell.** The declaration says: `struct` or `enum` means a value type; `class`, `interface` or `record` means a reference type. Microsoft's documentation names the kind at the top of each type's page, and in code `typeof(DateTime).IsValueType` is `true` (`typeof` is from lesson 2.6.9).

            **Defaults.** A value type's default is all zeros: `0`, `false`, the enum member whose value is 0, a `DateTime` in the year 1. A reference type's default is `null`. Fields and the elements of a new array start at their default.

            **null.** A value type always holds a value, so it can't be null: `int bonus = null;` is error **CS0037**. (Lesson 2.13.2 shows `int?`, for when "no value" is a real answer.)

            **Strings** are reference types that behave like values: they never change (lesson 1.9.6), and `==` compares their text, so sharing one is harmless.

            **Methods.** A method that receives a value type gets its own copy, so changing it changes nothing outside; that's why lesson 1.13.3 needed `ref`. A method that receives a reference can change the shared object, but assigning a new reference to the parameter only changes the method's own copy of it.

            **Errors and traps:**

            - **CS0037**: Cannot convert null to 'int' because it is a non-nullable value type.
            - **A change that vanishes**: you changed a copy of a value, and the original never saw it. There's no error, so learn to spot it.
            - **A change that spreads**: you thought you had a copy of an object, but you had a second reference to the same one.
            """,
        UnderTheHood = """
            **One family tree.** Every type derives from `object`. Value types derive from `System.ValueType`, a class that sits just under `object`; enums go through `System.Enum`, which derives from `ValueType`. That ancestry is how the runtime knows which family a type belongs to.

            **Where the bytes live.** A value type's bytes are stored inline, wherever its variable is: in a stack frame for a local, inside the object for a field, inside the array for an element. An `int[]` of 1,000 elements is one object holding 4,000 bytes of numbers. A `Hero[]` of 1,000 is one object holding 1,000 references, plus up to 1,000 separate hero objects elsewhere on the heap, each with its own header (lesson 2.1.9).

            **What a copy costs.** Copying a value type copies all of its bytes; copying a reference copies one reference, 8 bytes in a 64-bit app. For an `int` that's the same price. For a value type with many fields it's more, which is one reason value types should stay small (lesson 2.9.11).

            **Defaults are zeroed memory.** The runtime prepares new memory by filling it with zeros. All-zero bytes mean 0 for a number, false for a bool and null for a reference. That's why every type's default works out the way it does, without any of your code running.

            **Why `==` differs.** For built-in value types like `int`, `==` compares the values. For classes, `==` compares references, so two different heroes with the same name aren't equal, unless the class defines its own `==`, as `string` does. Unit 2.10 covers equality in full.
            """,
        Examples =
        [
            new WorkedExample(
                "Copies and shared objects",
                """
                var camp = (X: 2, Y: 3);
                var scout = camp;
                scout.X += 5;
                Console.WriteLine($"camp {camp}, scout {scout}");

                var ayla = new Hero { Name = "Ayla", Gold = 10 };
                var sameAyla = ayla;
                sameAyla.Gold += 50;
                Console.WriteLine($"ayla.Gold {ayla.Gold}, sameAyla.Gold {sameAyla.Gold}");

                class Hero
                {
                    public string Name { get; set; } = "";
                    public int Gold { get; set; }
                }
                """,
                """
                It prints `camp (2, 3), scout (7, 3)`, then `ayla.Gold 60, sameAyla.Gold 60`.

                - A tuple is a value type. `var scout = camp;` copies both numbers, so moving the scout leaves the camp where it was.
                - `Hero` is a class. `var sameAyla = ayla;` copies the reference: there's still only one hero, now with two names, so the gold added through `sameAyla` shows up through `ayla` too.

                The two halves look identical on the page. Only the kind of type tells you which behaviour you'll get.
                """),
            new WorkedExample(
                "Passing to a method",
                """
                int gold = 100;
                int[] purse = [100];
                var hero = new Hero { Gold = 100 };

                SpendInt(gold);
                SpendFromArray(purse);
                SpendFromHero(hero);

                Console.WriteLine($"int: {gold}, array: {purse[0]}, hero: {hero.Gold}");

                void SpendInt(int amount) => amount -= 30;
                void SpendFromArray(int[] coins) => coins[0] -= 30;
                void SpendFromHero(Hero target) => target.Gold -= 30;

                class Hero
                {
                    public int Gold { get; set; }
                }
                """,
                """
                It prints `int: 100, array: 70, hero: 70`.

                - `SpendInt` gets a copy of the number 100. It takes 30 off its copy, and the copy is thrown away when the method ends.
                - `SpendFromArray` gets a copy of the reference to the array. It's the same array, so the change sticks, even though the elements are ints. The array is the reference type here.
                - `SpendFromHero` works the same way: one hero, reached through a copied reference.

                To make `SpendInt` work, return the new value (`int Spend(int amount) => amount - 30;` and `gold = Spend(gold);`), or pass it with `ref` (lesson 1.13.3).
                """),
            new WorkedExample(
                "Asking a type which family it's in",
                """
                Console.WriteLine($"int: {typeof(int).IsValueType}");
                Console.WriteLine($"DateTime: {typeof(DateTime).IsValueType}");
                Console.WriteLine($"DayOfWeek: {typeof(DayOfWeek).IsValueType}");
                Console.WriteLine($"(int, int): {typeof((int, int)).IsValueType}");
                Console.WriteLine($"string: {typeof(string).IsValueType}");
                Console.WriteLine($"int[]: {typeof(int[]).IsValueType}");
                Console.WriteLine($"Hero: {typeof(Hero).IsValueType}");

                class Hero
                {
                }
                """,
                """
                The first four print `True` and the last three print `False`.

                - `int` and `DateTime` are structs, `DayOfWeek` is an enum, and a tuple type like `(int, int)` is a struct too.
                - `string` is a class, an array is always a reference type, whatever it holds, and `Hero` is a class.

                `IsValueType` is a property of the `Type` object that `typeof` gives you. You'll rarely need it in real code, because the declaration tells you, but it's a quick way to check while you learn.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = (Gold: 10, Gems: 2);
                var b = a;
                b.Gold = 99;
                Console.WriteLine(a.Gold);
                """,
                "What does this print?",
                ["10", "99", "0", "Error: tuples can't be changed"],
                0,
                "A tuple is a value type, so b is a separate copy. Changing b.Gold leaves a alone."),
            new PredictQuestion(
                """
                int[] a = [10, 2];
                int[] b = a;
                b[0] = 99;
                Console.WriteLine(a[0]);
                """,
                "What does this print?",
                ["99", "10", "0", "Error: arrays can't be copied"],
                0,
                "Every array is a reference type, even one full of ints. b refers to the same array as a."),
            new PredictQuestion(
                """
                var dates = new DateTime[2];
                var heroes = new Hero[2];
                Console.WriteLine(dates[0].Year);
                Console.WriteLine(heroes[0] is null);

                class Hero
                {
                }
                """,
                "What does this print?",
                ["1, then True", "0, then False", "An error, because the elements were never set", "1, then False"],
                0,
                "New elements start at their default. A DateTime's default is midnight on 1 January in the year 1, and a reference type's default is null."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Which family?",
                Prompt = """
                    Use `typeof(...).IsValueType` to print whether each of these types is a value type: `decimal`, `TimeSpan`, `string`, `bool[]` and `Monster`. It should print:

                    ```
                    decimal: True
                    TimeSpan: True
                    string: False
                    bool[]: False
                    Monster: False
                    ```
                    """,
                StarterCode = """
                    // Print whether each type is a value type.

                    class Monster
                    {
                    }
                    """,
                ExpectedOutput = "decimal: True\nTimeSpan: True\nstring: False\nbool[]: False\nMonster: False",
                MustContain = ["typeof(decimal).IsValueType", "typeof(bool[]).IsValueType", "typeof(Monster).IsValueType"],
                MustNotContain = ["True\"", "False\""],
                Hint = "One line each, such as Console.WriteLine($\"decimal: {typeof(decimal).IsValueType}\"); The statements go above the class.",
                Solution = """
                    Console.WriteLine($"decimal: {typeof(decimal).IsValueType}");
                    Console.WriteLine($"TimeSpan: {typeof(TimeSpan).IsValueType}");
                    Console.WriteLine($"string: {typeof(string).IsValueType}");
                    Console.WriteLine($"bool[]: {typeof(bool[]).IsValueType}");
                    Console.WriteLine($"Monster: {typeof(Monster).IsValueType}");

                    class Monster
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Two heroes, not one",
                Prompt = "Bram should be a new hero who starts with Ayla's attack and then trains, so this should print `Ayla: 10` and `Bram: 15`. Instead both lines say Bram. Make `bram` a new `Hero`, with `Name = \"Bram\"` and `Attack = ayla.Attack`.",
                StarterCode = """
                    var ayla = new Hero { Name = "Ayla", Attack = 10 };
                    var bram = ayla;
                    bram.Name = "Bram";
                    bram.Attack += 5;

                    Console.WriteLine($"{ayla.Name}: {ayla.Attack}");
                    Console.WriteLine($"{bram.Name}: {bram.Attack}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Attack { get; set; }
                    }
                    """,
                ExpectedOutput = "Ayla: 10\nBram: 15",
                MustContain = ["Attack = ayla.Attack"],
                MustNotContain = ["var bram = ayla;"],
                Hint = "var bram = ayla; copies the reference, so there's only one hero. new makes a second object; an object initializer can copy Ayla's attack into it.",
                Solution = """
                    var ayla = new Hero { Name = "Ayla", Attack = 10 };
                    var bram = new Hero { Name = "Bram", Attack = ayla.Attack };
                    bram.Attack += 5;

                    Console.WriteLine($"{ayla.Name}: {ayla.Attack}");
                    Console.WriteLine($"{bram.Name}: {bram.Attack}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Attack { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Hand the answer back",
                Prompt = "The quest pays 25 gold, so this should print `Gold: 65`, but the reward vanishes. Change `AddReward` to `int AddReward(int gold, int reward)`, returning the new total, and store what it returns with `gold = AddReward(gold, 25);`.",
                StarterCode = """
                    int gold = 40;
                    AddReward(gold, 25);
                    Console.WriteLine($"Gold: {gold}");

                    void AddReward(int gold, int reward)
                    {
                        gold += reward;
                    }
                    """,
                ExpectedOutput = "Gold: 65",
                MustContain = ["int AddReward(int gold, int reward)", "gold = AddReward(gold, 25);"],
                MustNotContain = ["ref "],
                Hint = "An int parameter is a copy, so adding to it changes nothing outside. Return gold + reward instead.",
                Solution = """
                    int gold = 40;
                    gold = AddReward(gold, 25);
                    Console.WriteLine($"Gold: {gold}");

                    int AddReward(int gold, int reward) => gold + reward;
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e4",
                Tier = ExerciseTier.Core,
                Title = "Heal them in place",
                Prompt = "A rest heals every party member by 20, so this should print `Ayla: 70` and `Bram: 50`. The loop heals a copy of each tuple and throws it away. Change the element in the array directly, with `party[i].Health += 20;`.",
                StarterCode = """
                    (string Name, int Health)[] party = [("Ayla", 50), ("Bram", 30)];

                    for (int i = 0; i < party.Length; i++)
                    {
                        var member = party[i];
                        member.Health += 20;
                    }

                    foreach (var member in party)
                    {
                        Console.WriteLine($"{member.Name}: {member.Health}");
                    }
                    """,
                ExpectedOutput = "Ayla: 70\nBram: 50",
                MustContain = ["party[i].Health += 20;"],
                Hint = "var member = party[i]; copies the tuple out of the array. party[i] itself names the element inside the array.",
                Solution = """
                    (string Name, int Health)[] party = [("Ayla", 50), ("Bram", 30)];

                    for (int i = 0; i < party.Length; i++)
                    {
                        party[i].Health += 20;
                    }

                    foreach (var member in party)
                    {
                        Console.WriteLine($"{member.Name}: {member.Health}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A real snapshot",
                Prompt = "The fight report should show the hero's stats before and after, `Health 90 -> 62, gold 15 -> 40`, but `before` changes along with the hero. Make `before` a copy of the two values that the fight can't touch. A tuple, `(hero.Health, hero.Gold)`, is perfect: it's a value type, and it takes its element names from the properties.",
                StarterCode = """
                    var hero = new Hero { Health = 90, Gold = 15 };
                    var before = hero;

                    hero.Health -= 28;
                    hero.Gold += 25;

                    Console.WriteLine($"Health {before.Health} -> {hero.Health}, gold {before.Gold} -> {hero.Gold}");

                    class Hero
                    {
                        public int Health { get; set; }
                        public int Gold { get; set; }
                    }
                    """,
                ExpectedOutput = "Health 90 -> 62, gold 15 -> 40",
                MustNotContain = ["var before = hero;"],
                Hint = "var before = hero; is a second name for the same hero. Copy the numbers out instead: var before = (hero.Health, hero.Gold); and before.Health still works.",
                Solution = """
                    var hero = new Hero { Health = 90, Gold = 15 };
                    var before = (hero.Health, hero.Gold);

                    hero.Health -= 28;
                    hero.Gold += 25;

                    Console.WriteLine($"Health {before.Health} -> {hero.Health}, gold {before.Gold} -> {hero.Gold}");

                    class Hero
                    {
                        public int Health { get; set; }
                        public int Gold { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Who sees the change?",
                Prompt = """
                    Without running it, work out what this prints, and print the same line.

                    ```
                    int level = 5;
                    int[] levels = [5, 5];
                    var hero = new Hero { Level = 5 };

                    int a = level;
                    int[] b = levels;
                    var c = hero;

                    a++;
                    b[0]++;
                    c.Level++;

                    Console.WriteLine($"{level} {levels[0]} {hero.Level}");

                    class Hero
                    {
                        public int Level { get; set; }
                    }
                    ```
                    """,
                StarterCode = "// Print what the program in the prompt prints.\n",
                ExpectedOutput = "5 6 6",
                MustNotContain = ["++", "new Hero"],
                Hint = "a is a copy of an int. b and c are copies of references, so they lead to the same array and the same hero.",
                Solution = "Console.WriteLine(\"5 6 6\");",
            },
            new Exercise
            {
                Id = "2.9.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Swap the leader",
                Prompt = "`Swap` should swap the leader and the scout, so this prints `Leader: Bram, scout: Ayla`. Strings are reference types, yet nothing changes: the method swaps its own copies of the two references. Pass both by reference: `void Swap(ref string first, ref string second)`, called as `Swap(ref leader, ref scout);`.",
                StarterCode = """
                    string leader = "Ayla";
                    string scout = "Bram";
                    Swap(leader, scout);
                    Console.WriteLine($"Leader: {leader}, scout: {scout}");

                    void Swap(string first, string second)
                    {
                        (first, second) = (second, first);
                    }
                    """,
                ExpectedOutput = "Leader: Bram, scout: Ayla",
                MustContain = ["ref string first", "Swap(ref leader, ref scout)"],
                Hint = "A reference-type parameter can change the object it points to, but strings never change, and assigning to the parameter only changes the method's copy. ref makes the parameters other names for the caller's own variables.",
                Solution = """
                    string leader = "Ayla";
                    string scout = "Bram";
                    Swap(ref leader, ref scout);
                    Console.WriteLine($"Leader: {leader}, scout: {scout}");

                    void Swap(ref string first, ref string second)
                    {
                        (first, second) = (second, first);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Snapshot the party",
                Prompt = """
                    Before the dungeon, `Snapshot` should save the party as it is, so the report can compare. It should print:

                    ```
                    Ayla: 90 -> 55
                    Bram: 70 -> 20
                    ```

                    Returning `party` gives back the same array, and even a new array, such as `[.. party]`, isn't enough: it's a shallow copy (lesson 1.15.5), holding references to the same heroes. Write `Snapshot` so it returns a new array of new `Hero` objects with the same names and health.
                    """,
                StarterCode = """
                    Hero[] party = [new Hero { Name = "Ayla", Health = 90 }, new Hero { Name = "Bram", Health = 70 }];
                    Hero[] before = Snapshot(party);

                    party[0].Health -= 35;
                    party[1].Health -= 50;

                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i].Name}: {before[i].Health} -> {party[i].Health}");
                    }

                    Hero[] Snapshot(Hero[] party)
                    {
                        // Make a copy that the dungeon can't change.
                        return party;
                    }

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }
                    }
                    """,
                ExpectedOutput = "Ayla: 90 -> 55\nBram: 70 -> 20",
                MustNotContain = ["return party;"],
                Hint = "Make a new Hero[] of the same length, then fill each slot with new Hero { Name = party[i].Name, Health = party[i].Health }. That's a deep copy: new objects, not new references to old ones.",
                Solution = """
                    Hero[] party = [new Hero { Name = "Ayla", Health = 90 }, new Hero { Name = "Bram", Health = 70 }];
                    Hero[] before = Snapshot(party);

                    party[0].Health -= 35;
                    party[1].Health -= 50;

                    for (int i = 0; i < party.Length; i++)
                    {
                        Console.WriteLine($"{party[i].Name}: {before[i].Health} -> {party[i].Health}");
                    }

                    Hero[] Snapshot(Hero[] party)
                    {
                        var copy = new Hero[party.Length];
                        for (int i = 0; i < party.Length; i++)
                        {
                            copy[i] = new Hero { Name = party[i].Name, Health = party[i].Health };
                        }
                        return copy;
                    }

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.1.d1",
                Prompt = "There's no bonus this time, so this should print `20`. The compiler says **CS0037**: Cannot convert null to 'int' because it is a non-nullable value type.",
                BrokenCode = """
                    int bonus = null;
                    int gold = 20 + bonus;
                    Console.WriteLine(gold);
                    """,
                ExpectedOutput = "20",
                Hint = "An int always holds a number. Which number means \"no bonus\" when you're adding?",
                Solution = """
                    int bonus = 0;
                    int gold = 20 + bonus;
                    Console.WriteLine(gold);
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.1.d2",
                Prompt = "The warrior trains might and the mage trains lore, so this should print `Warrior: 15, 10, 10` and `Mage: 10, 10, 15`. Both come out as `15, 10, 15`, because there's only one array.",
                BrokenCode = """
                    int[] baseStats = [10, 10, 10];
                    int[] warrior = baseStats;
                    int[] mage = baseStats;
                    warrior[0] += 5;   // might
                    mage[2] += 5;      // lore
                    Console.WriteLine($"Warrior: {string.Join(", ", warrior)}");
                    Console.WriteLine($"Mage: {string.Join(", ", mage)}");
                    """,
                ExpectedOutput = "Warrior: 15, 10, 10\nMage: 10, 10, 15",
                Hint = "An array is a reference type, so assigning it shares it. Spread the base stats into a new array for each class: [.. baseStats] (lesson 1.15.1).",
                Solution = """
                    int[] baseStats = [10, 10, 10];
                    int[] warrior = [.. baseStats];
                    int[] mage = [.. baseStats];
                    warrior[0] += 5;   // might
                    mage[2] += 5;      // lore
                    Console.WriteLine($"Warrior: {string.Join(", ", warrior)}");
                    Console.WriteLine($"Mage: {string.Join(", ", mage)}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a variable of a value type hold?",
                null,
                ["The value itself", "A reference to the value on the heap", "The name of the value's type", "null until it's assigned"],
                0,
                "That's why copying it copies the whole value, and the copies are independent."),
            new QuizQuestion(
                "Which of these is a reference type?",
                null,
                ["int[]", "DateTime", "double", "(int, int)"],
                0,
                "Every array is a reference type, whatever its elements are. The other three are structs."),
            new QuizQuestion(
                "A method receives a Hero (a class) and sets its Gold to 0. What does the caller see?",
                null,
                ["Gold is 0: both sides refer to the same hero", "No change: the method had a copy of the hero", "An error: methods can't change objects they're given", "It depends on whether the method returns the hero"],
                0,
                "The method got a copy of the reference, which leads to the same object. Changes to the object are seen by everyone who refers to it."),
            new QuizQuestion(
                "What is the default value of a field whose type is a class?",
                null,
                ["null", "A new, empty object", "0", "It has no value and can't be read"],
                0,
                "A reference type's default is null, the all-zero reference. A value type's default is all zeros: 0, false and so on."),
            new QuizQuestion(
                "Why is `int bonus = null;` an error?",
                null,
                ["int is a value type, so it always holds a number and can't be null (CS0037)", "null must be written in capitals", "Only strings can be null, and only in quotes", "It needs a cast: (int)null"],
                0,
                "Value types always hold a value. Lesson 2.13.2 shows int?, which can also hold null."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.1.c1", "What's copied when you copy a value type, and a reference type?", "A value type copies the whole value, so the copies are independent. A reference type copies the reference, so both lead to one shared object."),
            new RecapCard("2.9.1.c2", "Name some value types.", "Number types such as int and double, bool, char, enums, DateTime, TimeSpan, tuples and every struct."),
            new RecapCard("2.9.1.c3", "Name some reference types.", "Classes (including string), arrays of any kind, interfaces, and records unless declared as record struct."),
            new RecapCard("2.9.1.c4", "What are the defaults for the two families?", "Value types default to all zeros (0, false, the enum's 0 member). Reference types default to null."),
        ],
    };

    private static LessonContent Structs() => new()
    {
        LessonId = "2.9.2",
        Concept = """
            A **struct** is a value type you design yourself. Like a class, it bundles data and behaviour: fields, properties, constructors and methods. Unlike a class, a variable of a struct type holds the data itself, so assigning, passing or returning one copies all of it (lesson 2.9.1).

            ```
            struct Position
            {
                public int X { get; set; }
                public int Y { get; set; }

                public Position(int x, int y)
                {
                    X = x;
                    Y = y;
                }
            }
            ```

            **When a struct fits.** Small values that are one idea: a position on the map, a damage range, an amount of coins, a colour. .NET's own `int`, `DateTime` and `TimeSpan` are structs. A hero, a monster or a shop is not: each has an identity, one Ayla that everything else refers to, so it should be a class.

            Think of a map reference scribbled on a scrap of paper. Hand it to a scout and they have their own copy; if they correct theirs, yours stays the same. A class is the campfire itself: everyone who knows where it is sees it go out.

            **The rules:**

            - Declare one with `struct` instead of `class`. Fields, properties, methods, constructors and a `ToString` override all work as they do in a class.
            - `new Position(3, 4)` runs your constructor. `new Position()` gives every field its default, zero, without running any constructor you wrote with parameters.
            - A constructor doesn't have to set every field: any it leaves alone start at zero. (Before C# 11, it had to set them all.)
            - No inheritance: a struct can't derive from a class or another struct, and nothing can derive from a struct. Every struct derives from `System.ValueType` automatically.
            - A struct can implement interfaces.
            - A struct can't contain a field of its own type: it would have to contain itself, forever.
            - `==` doesn't work on your struct until you define it (unit 2.10). Records do that for you (lesson 2.9.7).

            **The copy trap.** A change made to a copy vanishes. The compiler catches the two worst cases:

            - `hero.Position.X = 5;` would change the copy that the property hands back, which is then thrown away.
            - `foreach (var wolf in wolves) { wolf.Y -= 1; }` would change the loop's copy of each element.

            It can't catch `var last = path[2]; last.Y += 1;`, which changes `last` and leaves the array alone. To change an element, change it where it lives: `path[2].Y += 1;`.

            **Errors to know:**

            - **CS1612**: Cannot modify the return value of 'Hero.Position' because it is not a variable.
            - **CS1654**: Cannot modify members of 'wolf' because it is a 'foreach iteration variable'.
            - **CS0527**: Type 'Monster' in interface list is not an interface, when a struct tries to derive from a class.
            - **CS0509**: cannot derive from sealed type, when a class tries to derive from a struct.
            - **CS0523**: Struct member causes a cycle in the struct layout.
            - **CS0019**: Operator '==' cannot be applied to operands of type 'Position' and 'Position'.
            """,
        UnderTheHood = """
            **What `struct` compiles to.** A type that derives from `System.ValueType` and is sealed, so nothing can derive from it. Its fields are laid out one after another, and that's all a struct value is: no object header and no type pointer (lesson 2.1.9). A `Position` holding two ints is 8 bytes.

            **Arrays of structs.** A `Position[]` of 1,000 is one object holding 8,000 bytes of positions, side by side. There's nothing inside it for the garbage collector to track, and reading the elements in order is quick, because the processor fetches neighbouring memory together. That's why games keep positions, colours and damage numbers in structs.

            **`new` with no arguments.** For a struct with no parameterless constructor, `new Position()` doesn't call anything: it's simply zeroed memory, the struct's default value. Since C# 10 you may write your own parameterless constructor, and then `new Position()` runs it, but default values and new arrays are still plain zeros. That gap surprises people, so most structs don't declare one.

            **Why CS1612 exists.** A property is a pair of methods in disguise (lesson 2.2.2). Reading `hero.Position` calls the getter, which returns a copy. `.X = 5` on that copy would change a temporary value that's thrown away straight after, so C# refuses rather than let the change vanish. An array element is different: `path[0]` names the element's own storage inside the array, so `path[0].X = 5` really changes it.

            **Equality.** Every struct inherits an `Equals` from `ValueType` that compares the fields one by one, so two positions with the same X and Y are `Equals`. It works for any struct, which makes it general but slow: it may have to inspect the fields at run time. `==` isn't defined at all until you write it. Unit 2.10 shows how to do both properly.
            """,
        Examples =
        [
            new WorkedExample(
                "A Position struct",
                """
                var camp = new Position(2, 3);
                var scout = camp;
                scout.X += 4;

                Console.WriteLine($"Camp: {camp}");
                Console.WriteLine($"Scout: {scout}");
                Console.WriteLine($"Distance: {camp.StepsTo(scout)} steps");

                struct Position
                {
                    public int X { get; set; }
                    public int Y { get; set; }

                    public Position(int x, int y)
                    {
                        X = x;
                        Y = y;
                    }

                    public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                    public override string ToString() => $"({X}, {Y})";
                }
                """,
                """
                It prints `Camp: (2, 3)`, `Scout: (6, 3)` and `Distance: 4 steps`.

                - The struct reads just like a class: two properties, a constructor, a method and a `ToString` override.
                - `var scout = camp;` copies both numbers. Moving the scout four squares east leaves the camp alone.
                - `StepsTo` takes another `Position` and counts the squares between them, across and then down.

                Change `struct` to `class` and run it again. Now the scout and the camp are one object, so the camp moves too, and the distance is 0.
                """),
            new WorkedExample(
                "Arrays, copies and methods",
                """
                Position[] path = [new Position(0, 0), new Position(1, 0), new Position(1, 1)];

                path[2].Y += 1;
                var last = path[2];
                last.Y += 10;

                Console.WriteLine($"path[2]: {path[2]}");
                Console.WriteLine($"last: {last}");

                Nudge(path[0]);
                Console.WriteLine($"path[0]: {path[0]}");

                void Nudge(Position p) => p.X += 100;

                struct Position
                {
                    public int X { get; set; }
                    public int Y { get; set; }

                    public Position(int x, int y)
                    {
                        X = x;
                        Y = y;
                    }

                    public override string ToString() => $"({X}, {Y})";
                }
                """,
                """
                It prints `path[2]: (1, 2)`, `last: (1, 12)` and `path[0]: (0, 0)`.

                - `path[2].Y += 1;` changes the element where it lives, inside the array.
                - `var last = path[2];` copies it out. Adding 10 to the copy doesn't touch the array.
                - `Nudge` receives its own copy, so its change disappears when it returns.

                To make `Nudge` work, have it return the moved position, and store the result: `path[0] = Nudge(path[0]);`.
                """),
            new WorkedExample(
                "A constructor that tidies its input",
                """
                var dagger = new DamageRange(4, 9);
                var axe = new DamageRange(12, 20);
                var bare = new DamageRange();

                Console.WriteLine($"Dagger {dagger}, average {dagger.Average}");
                Console.WriteLine($"Axe {axe}, average {axe.Average}");
                Console.WriteLine($"Bare hands {bare}, average {bare.Average}");

                struct DamageRange
                {
                    public int Min { get; }
                    public int Max { get; }

                    public DamageRange(int min, int max)
                    {
                        Min = Math.Max(0, min);
                        Max = Math.Max(Min, max);
                    }

                    public double Average => (Min + Max) / 2.0;

                    public override string ToString() => $"{Min}-{Max}";
                }
                """,
                """
                It prints `Dagger 4-9, average 6.5`, `Axe 12-20, average 16` and `Bare hands 0-0, average 0`.

                - The properties have no setter, so a range can't change once it's made. The constructor makes sure it's sensible: never below 0, and the maximum never below the minimum.
                - `Average` is a computed property (lesson 2.2.6). Dividing by `2.0` keeps the half.
                - `new DamageRange()` doesn't run the constructor at all. Every field is zero, which happens to make a fine "bare hands" range.

                Try `new DamageRange(10, 3)`. The constructor raises the maximum to 10, giving `10-10`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Point { X = 1 };
                var b = a;
                b.X = 5;
                Console.WriteLine(a.X);

                struct Point
                {
                    public int X { get; set; }
                }
                """,
                "What does this print?",
                ["1", "5", "0", "Error: structs can't use object initializers"],
                0,
                "Point is a struct, so b is a full copy of a. Changing b leaves a alone. With class instead of struct, it would print 5."),
            new PredictQuestion(
                """
                Point[] points = [new Point { X = 1 }];
                points[0].X = 7;
                var copy = points[0];
                copy.X = 9;
                Console.WriteLine(points[0].X);

                struct Point
                {
                    public int X { get; set; }
                }
                """,
                "What does this print?",
                ["7", "9", "1", "Error CS1612"],
                0,
                "points[0].X = 7 changes the element inside the array. copy is a separate copy, so setting it to 9 doesn't reach the array."),
            new PredictQuestion(
                """
                var stat = new Stat();
                Console.WriteLine(stat.Value);

                struct Stat
                {
                    public int Value { get; }

                    public Stat(int value)
                    {
                        Value = value;
                    }
                }
                """,
                "What does this print?",
                ["0", "Error: Stat has no constructor without parameters", "null", "An empty line"],
                0,
                "new Stat() on a struct always works, and gives every field its default without running the constructor you wrote. An int's default is 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first struct",
                Prompt = "Write `struct Coins` with two int properties, `Gold` and `Silver`, a constructor that takes both, and a `ToString` override that gives text like `3g 40s`. The program should print `3g 40s` and `1g 75s`.",
                StarterCode = """
                    var purse = new Coins(3, 40);
                    var reward = new Coins(1, 75);
                    Console.WriteLine(purse);
                    Console.WriteLine(reward);

                    // Write struct Coins here.
                    """,
                ExpectedOutput = "3g 40s\n1g 75s",
                MustContain = ["struct Coins"],
                Hint = "It's written just like a class, with struct in place of class: properties with get and set, a constructor that sets them, and public override string ToString() => $\"{Gold}g {Silver}s\";",
                Solution = """
                    var purse = new Coins(3, 40);
                    var reward = new Coins(1, 75);
                    Console.WriteLine(purse);
                    Console.WriteLine(reward);

                    struct Coins
                    {
                        public int Gold { get; set; }
                        public int Silver { get; set; }

                        public Coins(int gold, int silver)
                        {
                            Gold = gold;
                            Silver = silver;
                        }

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e2",
                Tier = ExerciseTier.Core,
                Title = "Hand the new position back",
                Prompt = "`MoveEast` moves a copy, so the hero never moves. Make it return the moved position, `Position MoveEast(Position p, int steps)`, and store the result with `hero = MoveEast(hero, 3);`. It should print `Hero at (4, 1)`.",
                StarterCode = """
                    var hero = new Position(1, 1);
                    MoveEast(hero, 3);
                    Console.WriteLine($"Hero at {hero}");

                    void MoveEast(Position p, int steps)
                    {
                        p.X += steps;
                    }

                    struct Position
                    {
                        public int X { get; set; }
                        public int Y { get; set; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "Hero at (4, 1)",
                MustContain = ["Position MoveEast(Position p, int steps)", "hero = MoveEast(hero, 3);"],
                MustNotContain = ["ref "],
                Hint = "p is the method's own copy. Move it, then return it, and let the caller decide to keep it.",
                Solution = """
                    var hero = new Position(1, 1);
                    hero = MoveEast(hero, 3);
                    Console.WriteLine($"Hero at {hero}");

                    Position MoveEast(Position p, int steps)
                    {
                        p.X += steps;
                        return p;
                    }

                    struct Position
                    {
                        public int X { get; set; }
                        public int Y { get; set; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e3",
                Tier = ExerciseTier.Core,
                Title = "How far to the shrine?",
                Prompt = "Add a method `public int StepsTo(Position other)` to `Position`. On the map you can only walk across and down, so the steps are the difference in X plus the difference in Y, each made positive with `Math.Abs`. It should print `Steps to the shrine: 7` and `Steps to the well: 0`.",
                StarterCode = """
                    var hero = new Position(2, 7);
                    var shrine = new Position(5, 3);
                    var well = new Position(2, 7);
                    Console.WriteLine($"Steps to the shrine: {hero.StepsTo(shrine)}");
                    Console.WriteLine($"Steps to the well: {hero.StepsTo(well)}");

                    struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }
                    }
                    """,
                ExpectedOutput = "Steps to the shrine: 7\nSteps to the well: 0",
                MustContain = ["public int StepsTo(Position other)"],
                MustNotContain = ["7\""],
                Hint = "Inside the method, X and Y are this position's, and other.X and other.Y are the other one's. Math.Abs(other.X - X) is the distance across.",
                Solution = """
                    var hero = new Position(2, 7);
                    var shrine = new Position(5, 3);
                    var well = new Position(2, 7);
                    Console.WriteLine($"Steps to the shrine: {hero.StepsTo(shrine)}");
                    Console.WriteLine($"Steps to the well: {hero.StepsTo(well)}");

                    struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The pack moves north",
                Prompt = "Each wolf should move one square north (one less Y), so this should print `(5, 4)`, `(8, 1)` and `(1, 8)`. The compiler says **CS1654**: Cannot modify members of 'wolf' because it is a 'foreach iteration variable'. Use a `for` loop that changes each element in the array, with `wolves[i].Y -= 1;`.",
                StarterCode = """
                    Position[] wolves = [new Position(5, 5), new Position(8, 2), new Position(1, 9)];

                    foreach (var wolf in wolves)
                    {
                        wolf.Y -= 1;
                    }

                    foreach (var wolf in wolves)
                    {
                        Console.WriteLine(wolf);
                    }

                    struct Position
                    {
                        public int X { get; set; }
                        public int Y { get; set; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "(5, 4)\n(8, 1)\n(1, 8)",
                MustContain = ["wolves[i].Y -= 1;"],
                Hint = "In a foreach, wolf is a copy of each element, so changing it would change nothing, and C# refuses. An index reaches the element itself.",
                Solution = """
                    Position[] wolves = [new Position(5, 5), new Position(8, 2), new Position(1, 9)];

                    for (int i = 0; i < wolves.Length; i++)
                    {
                        wolves[i].Y -= 1;
                    }

                    foreach (var wolf in wolves)
                    {
                        Console.WriteLine(wolf);
                    }

                    struct Position
                    {
                        public int X { get; set; }
                        public int Y { get; set; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Not a variable",
                Prompt = "Ayla walks two squares east, so this should print `Ayla at (5, 3)`. The compiler says **CS1612**: Cannot modify the return value of 'Hero.Position' because it is not a variable. Copy the position out, change the copy, and assign it back to `ayla.Position`.",
                StarterCode = """
                    var ayla = new Hero { Name = "Ayla", Position = new Position(3, 3) };
                    ayla.Position.X += 2;
                    Console.WriteLine($"{ayla.Name} at {ayla.Position}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public Position Position { get; set; }
                    }

                    struct Position
                    {
                        public int X { get; set; }
                        public int Y { get; set; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "Ayla at (5, 3)",
                MustContain = ["ayla.Position = "],
                Hint = "Three lines: var position = ayla.Position; then position.X += 2; then ayla.Position = position; The setter stores the changed copy.",
                Solution = """
                    var ayla = new Hero { Name = "Ayla", Position = new Position(3, 3) };
                    var position = ayla.Position;
                    position.X += 2;
                    ayla.Position = position;
                    Console.WriteLine($"{ayla.Name} at {ayla.Position}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public Position Position { get; set; }
                    }

                    struct Position
                    {
                        public int X { get; set; }
                        public int Y { get; set; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One word",
                Prompt = "`before` should keep the stats from before the fight, so this should print `Health 80 -> 55` and `Mana 40 -> 10`. Change one word so that `var before = stats;` makes a real copy.",
                StarterCode = """
                    var stats = new Stats { Health = 80, Mana = 40 };
                    var before = stats;
                    stats.Health -= 25;
                    stats.Mana -= 30;
                    Console.WriteLine($"Health {before.Health} -> {stats.Health}");
                    Console.WriteLine($"Mana {before.Mana} -> {stats.Mana}");

                    class Stats
                    {
                        public int Health { get; set; }
                        public int Mana { get; set; }
                    }
                    """,
                ExpectedOutput = "Health 80 -> 55\nMana 40 -> 10",
                MustContain = ["struct Stats"],
                MustNotContain = ["class Stats"],
                Hint = "With a class, before and stats are two names for one object. Which kind of type copies its data on assignment?",
                Solution = """
                    var stats = new Stats { Health = 80, Mana = 40 };
                    var before = stats;
                    stats.Health -= 25;
                    stats.Mana -= 30;
                    Console.WriteLine($"Health {before.Health} -> {stats.Health}");
                    Console.WriteLine($"Mana {before.Mana} -> {stats.Mana}");

                    struct Stats
                    {
                        public int Health { get; set; }
                        public int Mana { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Structs sign contracts",
                Prompt = "The compiler says **CS0527**: Type 'Describable' in interface list is not an interface. A struct can't derive from a class, but it can implement an interface. Replace the class with `interface IDescribable` declaring `string Describe();`, and make `Rune` implement it. It should print `A rune of fire` and `A rune of frost`.",
                StarterCode = """
                    Describable[] things = [new Rune("fire"), new Rune("frost")];
                    foreach (var thing in things)
                    {
                        Console.WriteLine(thing.Describe());
                    }

                    class Describable
                    {
                        public virtual string Describe() => "Something.";
                    }

                    struct Rune : Describable
                    {
                        public string Element { get; }

                        public Rune(string element)
                        {
                            Element = element;
                        }

                        public override string Describe() => $"A rune of {Element}";
                    }
                    """,
                ExpectedOutput = "A rune of fire\nA rune of frost",
                MustContain = ["interface IDescribable", "struct Rune : IDescribable"],
                MustNotContain = ["class Describable"],
                Hint = "Use IDescribable for the array's type too. Implementing an interface member isn't an override, so Rune's Describe drops the override keyword (lesson 2.8.2).",
                Solution = """
                    IDescribable[] things = [new Rune("fire"), new Rune("frost")];
                    foreach (var thing in things)
                    {
                        Console.WriteLine(thing.Describe());
                    }

                    interface IDescribable
                    {
                        string Describe();
                    }

                    struct Rune : IDescribable
                    {
                        public string Element { get; }

                        public Rune(string element)
                        {
                            Element = element;
                        }

                        public string Describe() => $"A rune of {Element}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Walking the grid",
                Prompt = """
                    Write `struct GridPos` for squares on a map. Y counts down from 0 at the top, so North is one less Y. It needs:

                    - read-only int properties `X` and `Y`, set by a constructor `GridPos(int x, int y)`;
                    - `public GridPos Step(Direction direction)`, which returns the square one step away, leaving this one unchanged;
                    - `public bool IsInside(int width, int height)`, true when X is from 0 to width - 1 and Y from 0 to height - 1;
                    - a `ToString` override giving `(1, 0)`.

                    The program walks the hero around a 4 by 3 map, refusing steps that would leave it. It should print:

                    ```
                    North: (1, 0)
                    North: blocked at (1, 0)
                    East: (2, 0)
                    East: (3, 0)
                    East: blocked at (3, 0)
                    South: (3, 1)
                    West: (2, 1)
                    Ended at (2, 1) after 5 steps
                    ```
                    """,
                StarterCode = """
                    const int Width = 4;
                    const int Height = 3;
                    Direction[] moves = [Direction.North, Direction.North, Direction.East, Direction.East, Direction.East, Direction.South, Direction.West];

                    var hero = new GridPos(1, 1);
                    int steps = 0;
                    foreach (var move in moves)
                    {
                        var next = hero.Step(move);
                        if (!next.IsInside(Width, Height))
                        {
                            Console.WriteLine($"{move}: blocked at {hero}");
                            continue;
                        }
                        hero = next;
                        steps++;
                        Console.WriteLine($"{move}: {hero}");
                    }
                    Console.WriteLine($"Ended at {hero} after {steps} steps");

                    // Write struct GridPos here.

                    enum Direction
                    {
                        North,
                        South,
                        East,
                        West,
                    }
                    """,
                ExpectedOutput = "North: (1, 0)\nNorth: blocked at (1, 0)\nEast: (2, 0)\nEast: (3, 0)\nEast: blocked at (3, 0)\nSouth: (3, 1)\nWest: (2, 1)\nEnded at (2, 1) after 5 steps",
                MustContain = ["struct GridPos", "public GridPos Step(Direction direction)", "public bool IsInside(int width, int height)"],
                Hint = "Step is a switch expression on the direction (lesson 1.12.2), with each arm making a new GridPos: Direction.North => new GridPos(X, Y - 1). Add _ => this for any other value.",
                Solution = """
                    const int Width = 4;
                    const int Height = 3;
                    Direction[] moves = [Direction.North, Direction.North, Direction.East, Direction.East, Direction.East, Direction.South, Direction.West];

                    var hero = new GridPos(1, 1);
                    int steps = 0;
                    foreach (var move in moves)
                    {
                        var next = hero.Step(move);
                        if (!next.IsInside(Width, Height))
                        {
                            Console.WriteLine($"{move}: blocked at {hero}");
                            continue;
                        }
                        hero = next;
                        steps++;
                        Console.WriteLine($"{move}: {hero}");
                    }
                    Console.WriteLine($"Ended at {hero} after {steps} steps");

                    struct GridPos
                    {
                        public int X { get; }
                        public int Y { get; }

                        public GridPos(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public GridPos Step(Direction direction) => direction switch
                        {
                            Direction.North => new GridPos(X, Y - 1),
                            Direction.South => new GridPos(X, Y + 1),
                            Direction.East => new GridPos(X + 1, Y),
                            Direction.West => new GridPos(X - 1, Y),
                            _ => this,
                        };

                        public bool IsInside(int width, int height) => X >= 0 && X < width && Y >= 0 && Y < height;

                        public override string ToString() => $"({X}, {Y})";
                    }

                    enum Direction
                    {
                        North,
                        South,
                        East,
                        West,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.2.d1",
                Prompt = "The hero is standing on the shrine, so this should print `The hero reached the shrine.` The compiler says **CS0019**: Operator '==' cannot be applied to operands of type 'Position' and 'Position'.",
                BrokenCode = """
                    var hero = new Position(4, 2);
                    var shrine = new Position(4, 2);
                    if (hero == shrine)
                    {
                        Console.WriteLine("The hero reached the shrine.");
                    }

                    struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }
                    }
                    """,
                ExpectedOutput = "The hero reached the shrine.",
                Hint = "A struct gets no == of its own. Every struct does have Equals, which compares the fields one by one: hero.Equals(shrine).",
                Solution = """
                    var hero = new Position(4, 2);
                    var shrine = new Position(4, 2);
                    if (hero.Equals(shrine))
                    {
                        Console.WriteLine("The hero reached the shrine.");
                    }

                    struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.2.d2",
                Prompt = "Ayla takes 30 damage, so this should print `Ayla: 60`. It prints `Ayla: 90`. A hero has an identity: there's one Ayla, and everything that refers to her should see her wounds. Choose the right kind of type for `Hero`.",
                BrokenCode = """
                    Hero[] party = [new Hero { Name = "Ayla", Health = 90 }];
                    var ayla = party[0];
                    ayla.Health -= 30;
                    Console.WriteLine($"{party[0].Name}: {party[0].Health}");

                    struct Hero
                    {
                        public string Name { get; set; }
                        public int Health { get; set; }
                    }
                    """,
                ExpectedOutput = "Ayla: 60",
                Hint = "As a struct, var ayla = party[0]; copies her out of the array, and the copy takes the damage. Which kind of type shares one object?",
                Solution = """
                    Hero[] party = [new Hero { Name = "Ayla", Health = 90 }];
                    var ayla = party[0];
                    ayla.Health -= 30;
                    Console.WriteLine($"{party[0].Name}: {party[0].Health}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public int Health { get; set; }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `var b = a;` do when `a` is a struct?",
                null,
                ["Copies all of a's data into b", "Makes b refer to the same object as a", "Moves the data, leaving a empty", "Nothing until b is changed"],
                0,
                "A struct is a value type, so assignment copies the whole value."),
            new QuizQuestion(
                "Which of these can a struct do?",
                null,
                ["Implement an interface", "Derive from a class", "Be the base of another struct", "Contain a field of its own type"],
                0,
                "Structs can't take part in inheritance, but they can implement as many interfaces as they like."),
            new QuizQuestion(
                "A struct has only a constructor `Coins(int gold, int silver)`. What does `new Coins()` give?",
                null,
                ["A Coins with every field set to 0", "Error: there's no constructor without parameters", "null", "A Coins with random values"],
                0,
                "new with no arguments always works on a struct. Without a parameterless constructor of your own, it's just the default: all zeros."),
            new QuizQuestion(
                "Why is `hero.Position.X = 5;` error CS1612 when Position is a struct?",
                null,
                ["The property returns a copy, so the change would be thrown away", "Structs can never be changed", "X is private", "Properties can't hold structs"],
                0,
                "C# refuses a change that would vanish. Copy the position out, change it, and assign it back."),
            new QuizQuestion(
                "Which is the best fit for a struct?",
                null,
                ["A map position with an X and a Y", "A hero the whole party refers to", "A shop with a changing stock list", "A quest log that grows as you play"],
                0,
                "A struct suits a small value that's one idea. Things with an identity that others refer to are classes."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.2.c1", "What is a struct?", "A value type you design: fields, properties, constructors and methods like a class, but its variables hold the data itself, so copying copies it all."),
            new RecapCard("2.9.2.c2", "When should you choose a struct?", "For small values that are one idea, such as a position, a damage range or an amount of coins. Things with an identity are classes."),
            new RecapCard("2.9.2.c3", "What can't a struct do?", "Derive from a class or struct, be derived from, or contain a field of its own type. It can implement interfaces."),
            new RecapCard("2.9.2.c4", "How do you change a struct inside an array?", "Through the element itself, as in path[2].Y += 1; Copying it into a local, or using foreach, changes only a copy."),
        ],
    };

    private static LessonContent ReadonlyStructs() => new()
    {
        LessonId = "2.9.3",
        Concept = """
            Lesson 2.9.2 showed the trouble with structs that can change: change a copy, and the change quietly vanishes. The cure is to make the struct **immutable**, so that once a value is made it never changes. Write `readonly struct`, and the compiler holds you to that promise.

            ```
            readonly struct Coins
            {
                public int Gold { get; }
                public int Silver { get; }

                public Coins(int gold, int silver)
                {
                    Gold = gold;
                    Silver = silver;
                }

                public Coins Add(Coins other) => new(Gold + other.Gold, Silver + other.Silver);
            }
            ```

            To "change" a readonly struct, you make a new one. `Add` doesn't touch either purse: it returns a third. You've used this style since unit 1.17, where `AddDays` hands back a new `DateTime`. `DateTime` and `TimeSpan` are readonly structs.

            Think of a minted coin. Nobody scratches a new number onto a coin; you hand it over and get different coins back.

            **The rules:**

            - Write `readonly` before `struct`.
            - Every field must be `readonly`, or it's **CS8340**.
            - Every auto-property must be `{ get; }` or `{ get; init; }`; a `set` is **CS8341**.
            - Constructors can still set everything, and so can object initializers, through `init` (lesson 2.2.4).
            - Methods can read but never assign: **CS0191** for a readonly field, **CS0200** for a get-only property.
            - A method that would change the value returns a new one instead, with a name like `Add`, `Moved` or `WithGold`.

            **readonly members.** When a whole struct can't be immutable, you can mark single members instead: `public readonly int Area() => Width * Depth;` promises that this method changes nothing, and the compiler checks it. `ToString` and anything else that only reads are good candidates.

            **Why it matters:**

            1. **No vanishing changes.** A copy of something that can't change is as good as the original, so the copy trap of lesson 2.9.2 disappears.
            2. **No hidden copies.** When a struct is stored in a `readonly` field, or passed as an `in` parameter (lesson 1.13.5), C# must make sure it never changes. For a struct that isn't readonly, it does that by calling methods on a hidden **defensive copy**, so a method that tries to change the value changes the copy instead, silently. For a readonly struct it knows nothing can change, so no copy is needed.
            3. **Safe to share.** Values that never change can be shared between threads without locks (lesson 8.6.8).

            Records (lesson 2.9.4) and `with` expressions (lesson 2.9.6) make immutable types even quicker to write.

            **Errors to know:**

            - **CS8340**: Instance fields of readonly structs must be readonly.
            - **CS8341**: Auto-implemented instance properties in readonly structs must be readonly.
            - **CS0191**: A readonly field cannot be assigned to, outside a constructor or the field's own initializer.
            - **CS0200**: Property or indexer cannot be assigned to -- it is read only.
            """,
        UnderTheHood = """
            **What `readonly` compiles to.** Each field of a readonly struct is marked `initonly` in the compiled code, the same mark a `readonly` field gets in a class (lesson 2.1.4). The struct itself carries an attribute that tells the compiler, and any other code using it, that nothing in it ever changes.

            **`this` inside a struct.** In a normal struct's method, `this` is a reference to the very variable the method was called on, which is how a method like `MoveBy` can change it. In a readonly struct, or a readonly member, `this` is a read-only reference: the method can look, but not touch.

            **Defensive copies, step by step.** Say a class has `private readonly StepCounter _counter;`, and `StepCounter` is a normal struct with an `Increment` method. A readonly field mustn't change after construction, but `Increment` might change it. The compiler doesn't look inside `Increment` to check (it could be in another library, and could change later), so it plays safe: it copies `_counter` into a hidden temporary variable and calls `Increment` on that. The field never changes, the copy is thrown away, and there's no error and no warning. Make `StepCounter` a readonly struct, and an `Increment` that changes it can't even be written, so the bug can't exist.

            **Speed.** For a small struct a defensive copy costs almost nothing. For a large one, copying on every method call adds up, which is why performance-minded code (unit 13.3) pairs readonly structs with `in` parameters: the value is passed by reference and never copied at all.

            **.NET's own.** `DateTime`, `TimeSpan`, `DateOnly` and `TimeOnly` are all declared as readonly structs. Every method that seems to change one, such as `AddDays`, returns a new value: exactly the pattern in this lesson.
            """,
        Examples =
        [
            new WorkedExample(
                "Coins that never change",
                """
                var purse = new Coins(3, 40);
                var reward = new Coins(1, 75);
                var total = purse.Add(reward);
                Console.WriteLine($"Purse {purse} + reward {reward} = {total}");

                readonly struct Coins
                {
                    public int Gold { get; }
                    public int Silver { get; }

                    public Coins(int gold, int silver)
                    {
                        int allSilver = gold * 100 + silver;
                        Gold = allSilver / 100;
                        Silver = allSilver % 100;
                    }

                    public Coins Add(Coins other) => new(Gold + other.Gold, Silver + other.Silver);

                    public override string ToString() => $"{Gold}g {Silver}s";
                }
                """,
                """
                It prints `Purse 3g 40s + reward 1g 75s = 5g 15s`.

                - 100 silver make a gold. The constructor turns everything into silver, then splits it back up, so a `Coins` is always tidy: 4 gold and 115 silver becomes 5 gold and 15 silver.
                - `Add` builds a new `Coins` from the two sums, using target-typed `new` (lesson 2.1.8). Because it goes through the constructor, the result is tidied too.
                - `purse` and `reward` are unchanged afterwards. Nothing can change them.

                Try adding `public void Spend(int silver) => Silver -= silver;` to the struct. The compiler refuses with CS0200, because `Silver` has no setter.
                """),
            new WorkedExample(
                "The change that vanished",
                """
                var walker = new Walker();
                walker.Walk();
                walker.Walk();
                Console.WriteLine($"Steps counted: {walker.Steps}");

                class Walker
                {
                    private readonly StepCounter _counter;

                    public int Steps => _counter.Count;

                    public void Walk() => _counter.Increment();
                }

                struct StepCounter
                {
                    public int Count { get; private set; }

                    public void Increment() => Count++;
                }
                """,
                """
                It prints `Steps counted: 0`, with no error.

                - `_counter` is a readonly field, so it mustn't change after the walker is made.
                - `Increment` isn't readonly, so it might change the counter. To keep its promise, C# calls `Increment` on a hidden defensive copy of `_counter`. The copy counts a step and is thrown away.

                Two ways out: remove `readonly` from the field, so `Increment` changes the field itself, or make `StepCounter` a readonly struct whose method returns a new counter, and store that. The exercises try both.
                """),
            new WorkedExample(
                "readonly members",
                """
                var hero = new Position(2, 3);
                hero.MoveBy(1, 1);
                Console.WriteLine($"{hero} is {hero.DistanceFromCamp()} steps from camp");

                struct Position
                {
                    public int X { get; private set; }
                    public int Y { get; private set; }

                    public Position(int x, int y)
                    {
                        X = x;
                        Y = y;
                    }

                    public void MoveBy(int dx, int dy)
                    {
                        X += dx;
                        Y += dy;
                    }

                    public readonly int DistanceFromCamp() => Math.Abs(X) + Math.Abs(Y);

                    public readonly override string ToString() => $"({X}, {Y})";
                }
                """,
                """
                It prints `(3, 4) is 7 steps from camp`.

                - This `Position` can change, through `MoveBy`, so the struct as a whole can't be readonly.
                - `DistanceFromCamp` and `ToString` only read, so they're marked `readonly`. That documents the promise, lets the compiler check it, and means they never need a defensive copy.

                Try marking `MoveBy` as `readonly` too. The compiler refuses: a readonly member can't assign `X` or `Y`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var price = new Coins(2, 50);
                var doubled = price.Times(2);
                Console.WriteLine($"{price} {doubled}");

                readonly struct Coins
                {
                    public int Gold { get; }
                    public int Silver { get; }

                    public Coins(int gold, int silver)
                    {
                        int all = gold * 100 + silver;
                        Gold = all / 100;
                        Silver = all % 100;
                    }

                    public Coins Times(int count) => new(Gold * count, Silver * count);

                    public override string ToString() => $"{Gold}g {Silver}s";
                }
                """,
                "What does this print?",
                ["2g 50s 5g 0s", "5g 0s 5g 0s", "2g 50s 4g 100s", "Error: a readonly struct can't have methods"],
                0,
                "Times builds a new Coins from 4 gold and 100 silver, which the constructor tidies into 5g 0s. price is never changed."),
            new PredictQuestion(
                """
                var hp = new Health { Value = 50 };
                Console.WriteLine(hp.Value);

                readonly struct Health
                {
                    public int Value { get; set; }
                }
                """,
                "What happens?",
                ["Error CS8341: an auto-property in a readonly struct can't have a set accessor", "It prints 50", "It prints 0, because readonly ignores the initializer", "Error CS8340, because Value is a field"],
                0,
                "A set accessor could change the value at any time, which breaks the readonly promise. { get; init; } would allow the object initializer and nothing after it."),
            new PredictQuestion(
                """
                var start = new Position(1, 1);
                var end = start.Moved(2, 0);
                Console.WriteLine($"{start} -> {end}");

                readonly struct Position
                {
                    public int X { get; }
                    public int Y { get; }

                    public Position(int x, int y)
                    {
                        X = x;
                        Y = y;
                    }

                    public Position Moved(int dx, int dy) => new(X + dx, Y + dy);

                    public override string ToString() => $"({X}, {Y})";
                }
                """,
                "What does this print?",
                ["(1, 1) -> (3, 1)", "(3, 1) -> (3, 1)", "(1, 1) -> (1, 1)", "Error CS0200, because Moved changes X"],
                0,
                "Moved never assigns X or Y. It makes a new Position from them, so start stays where it was."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Make it readonly",
                Prompt = "A character's base stats never change once they're rolled. Make `Stats` a `readonly struct`, and make both properties get-only, `{ get; }`. It should still print `Might 12, vigour 9, health 140`.",
                StarterCode = """
                    var stats = new Stats(12, 9);
                    Console.WriteLine($"Might {stats.Might}, vigour {stats.Vigour}, health {stats.MaxHealth}");

                    struct Stats
                    {
                        public int Might { get; set; }
                        public int Vigour { get; set; }

                        public Stats(int might, int vigour)
                        {
                            Might = might;
                            Vigour = vigour;
                        }

                        public int MaxHealth => 50 + Vigour * 10;
                    }
                    """,
                ExpectedOutput = "Might 12, vigour 9, health 140",
                MustContain = ["readonly struct Stats", "public int Might { get; }", "public int Vigour { get; }"],
                MustNotContain = ["set;"],
                Hint = "Two changes: readonly in front of struct, and remove set; from each property. The constructor can still set get-only properties.",
                Solution = """
                    var stats = new Stats(12, 9);
                    Console.WriteLine($"Might {stats.Might}, vigour {stats.Vigour}, health {stats.MaxHealth}");

                    readonly struct Stats
                    {
                        public int Might { get; }
                        public int Vigour { get; }

                        public Stats(int might, int vigour)
                        {
                            Might = might;
                            Vigour = vigour;
                        }

                        public int MaxHealth => 50 + Vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Add, don't change",
                Prompt = "Write `public Coins Add(Coins other)`, which returns a new `Coins` holding both amounts. The constructor already tidies extra silver into gold. It should print `Purse: 7g 15s`.",
                StarterCode = """
                    var purse = new Coins(4, 60);
                    var loot = new Coins(2, 55);
                    purse = purse.Add(loot);
                    Console.WriteLine($"Purse: {purse}");

                    readonly struct Coins
                    {
                        public int Gold { get; }
                        public int Silver { get; }

                        public Coins(int gold, int silver)
                        {
                            int allSilver = gold * 100 + silver;
                            Gold = allSilver / 100;
                            Silver = allSilver % 100;
                        }

                        // Write Add here.

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
                ExpectedOutput = "Purse: 7g 15s",
                MustContain = ["public Coins Add(Coins other)"],
                MustNotContain = ["7g"],
                Hint = "Add the golds and add the silvers, and pass both sums to new Coins(...). Inside the struct, target-typed new(...) works too.",
                Solution = """
                    var purse = new Coins(4, 60);
                    var loot = new Coins(2, 55);
                    purse = purse.Add(loot);
                    Console.WriteLine($"Purse: {purse}");

                    readonly struct Coins
                    {
                        public int Gold { get; }
                        public int Silver { get; }

                        public Coins(int gold, int silver)
                        {
                            int allSilver = gold * 100 + silver;
                            Gold = allSilver / 100;
                            Silver = allSilver % 100;
                        }

                        public Coins Add(Coins other) => new(Gold + other.Gold, Silver + other.Silver);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Init, not set",
                Prompt = "The compiler says **CS8341**: Auto-implemented instance properties in readonly structs must be readonly. The program creates the range with an object initializer, so make both properties init-only, `{ get; init; }`. It should print `Dagger: 4-9`.",
                StarterCode = """
                    var dagger = new DamageRange { Min = 4, Max = 9 };
                    Console.WriteLine($"Dagger: {dagger.Min}-{dagger.Max}");

                    readonly struct DamageRange
                    {
                        public int Min { get; set; }
                        public int Max { get; set; }
                    }
                    """,
                ExpectedOutput = "Dagger: 4-9",
                MustContain = ["public int Min { get; init; }", "public int Max { get; init; }"],
                Hint = "An init accessor can only run while the value is being made, so it keeps the readonly promise and still lets the braces after new set the properties.",
                Solution = """
                    var dagger = new DamageRange { Min = 4, Max = 9 };
                    Console.WriteLine($"Dagger: {dagger.Min}-{dagger.Max}");

                    readonly struct DamageRange
                    {
                        public int Min { get; init; }
                        public int Max { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The lantern that never burns",
                Prompt = "Burning the lantern twice for 10 minutes should leave `Lantern: 10 minutes left`, but it still says 30. `_fuel` is a readonly field, so each call to `Use` runs on a hidden defensive copy. Remove `readonly` from the field so `Use` changes the field itself.",
                StarterCode = """
                    var lantern = new Lantern();
                    lantern.Burn(10);
                    lantern.Burn(10);
                    Console.WriteLine($"Lantern: {lantern.MinutesLeft} minutes left");

                    class Lantern
                    {
                        private readonly Fuel _fuel = new(30);

                        public int MinutesLeft => _fuel.Minutes;

                        public void Burn(int minutes) => _fuel.Use(minutes);
                    }

                    struct Fuel
                    {
                        public int Minutes { get; private set; }

                        public Fuel(int minutes)
                        {
                            Minutes = minutes;
                        }

                        public void Use(int minutes) => Minutes -= minutes;
                    }
                    """,
                ExpectedOutput = "Lantern: 10 minutes left",
                MustContain = ["private Fuel _fuel"],
                Hint = "No error and no warning: the copy takes the change and is thrown away. Once the field isn't readonly, Use is called on the field itself.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Burn(10);
                    lantern.Burn(10);
                    Console.WriteLine($"Lantern: {lantern.MinutesLeft} minutes left");

                    class Lantern
                    {
                        private Fuel _fuel = new(30);

                        public int MinutesLeft => _fuel.Minutes;

                        public void Burn(int minutes) => _fuel.Use(minutes);
                    }

                    struct Fuel
                    {
                        public int Minutes { get; private set; }

                        public Fuel(int minutes)
                        {
                            Minutes = minutes;
                        }

                        public void Use(int minutes) => Minutes -= minutes;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Mark what only reads",
                Prompt = "A housing plot can grow, so `Plot` can't be a readonly struct. But `Area` and `ToString` only read. Mark those two as readonly members: `public readonly int Area()` and `public readonly override string ToString()`. The output stays `Plot 4x6, area 24`, then `Plot 6x8, area 48`.",
                StarterCode = """
                    var plot = new Plot(4, 6);
                    Console.WriteLine($"Plot {plot}, area {plot.Area()}");
                    plot.Grow(2);
                    Console.WriteLine($"Plot {plot}, area {plot.Area()}");

                    struct Plot
                    {
                        public int Width { get; private set; }
                        public int Depth { get; private set; }

                        public Plot(int width, int depth)
                        {
                            Width = width;
                            Depth = depth;
                        }

                        public void Grow(int amount)
                        {
                            Width += amount;
                            Depth += amount;
                        }

                        public int Area() => Width * Depth;

                        public override string ToString() => $"{Width}x{Depth}";
                    }
                    """,
                ExpectedOutput = "Plot 4x6, area 24\nPlot 6x8, area 48",
                MustContain = ["public readonly int Area()", "public readonly override string ToString()"],
                Hint = "readonly goes among the modifiers, after public. Try putting it on Grow as well, and read why the compiler refuses.",
                Solution = """
                    var plot = new Plot(4, 6);
                    Console.WriteLine($"Plot {plot}, area {plot.Area()}");
                    plot.Grow(2);
                    Console.WriteLine($"Plot {plot}, area {plot.Area()}");

                    struct Plot
                    {
                        public int Width { get; private set; }
                        public int Depth { get; private set; }

                        public Plot(int width, int depth)
                        {
                            Width = width;
                            Depth = depth;
                        }

                        public void Grow(int amount)
                        {
                            Width += amount;
                            Depth += amount;
                        }

                        public readonly int Area() => Width * Depth;

                        public readonly override string ToString() => $"{Width}x{Depth}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The professional fix",
                Prompt = "This works, but `KillCounter` is a mutable struct, one readonly field away from the bug in the lantern exercise. Make it a `readonly struct` with a get-only `Count`, a constructor `KillCounter(int count)`, and a method `public KillCounter Next()` that returns a counter one higher. Then make `RecordKill` store the new counter with `_kills = _kills.Next();`. It should still print `Wolves slain: 3/5`.",
                StarterCode = """
                    var quest = new Quest();
                    quest.RecordKill();
                    quest.RecordKill();
                    quest.RecordKill();
                    Console.WriteLine($"Wolves slain: {quest.Kills}/5");

                    class Quest
                    {
                        private KillCounter _kills;

                        public int Kills => _kills.Count;

                        public void RecordKill() => _kills.Add();
                    }

                    struct KillCounter
                    {
                        public int Count { get; private set; }

                        public void Add() => Count++;
                    }
                    """,
                ExpectedOutput = "Wolves slain: 3/5",
                MustContain = ["readonly struct KillCounter", "public KillCounter Next()", "_kills = _kills.Next();"],
                MustNotContain = ["private set", "Count++"],
                Hint = "Next is one line: public KillCounter Next() => new(Count + 1); The field starts as the default counter, with Count 0, so it needs no starting value.",
                Solution = """
                    var quest = new Quest();
                    quest.RecordKill();
                    quest.RecordKill();
                    quest.RecordKill();
                    Console.WriteLine($"Wolves slain: {quest.Kills}/5");

                    class Quest
                    {
                        private KillCounter _kills;

                        public int Kills => _kills.Count;

                        public void RecordKill() => _kills = _kills.Next();
                    }

                    readonly struct KillCounter
                    {
                        public int Count { get; }

                        public KillCounter(int count)
                        {
                            Count = count;
                        }

                        public KillCounter Next() => new(Count + 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Heal by making a new one",
                Prompt = "The compiler says **CS0200**: Property or indexer 'HealthPool.Current' cannot be assigned to -- it is read only. `Heal` tries to change a readonly struct. Rewrite it to return a new `HealthPool` instead; the constructor already keeps it at or below the maximum. It should print `90/90`.",
                StarterCode = """
                    var health = new HealthPool(60, 90);
                    health = health.Heal(45);
                    Console.WriteLine(health);

                    readonly struct HealthPool
                    {
                        public int Current { get; }
                        public int Max { get; }

                        public HealthPool(int current, int max)
                        {
                            Current = Math.Min(current, max);
                            Max = max;
                        }

                        public HealthPool Heal(int amount)
                        {
                            Current = Math.Min(Current + amount, Max);
                            return this;
                        }

                        public override string ToString() => $"{Current}/{Max}";
                    }
                    """,
                ExpectedOutput = "90/90",
                MustContain = ["public HealthPool Heal(int amount)"],
                MustNotContain = ["Current = Math.Min(Current"],
                Hint = "Pass the healed amount and the same maximum to the constructor: new(Current + amount, Max). The constructor does the capping.",
                Solution = """
                    var health = new HealthPool(60, 90);
                    health = health.Heal(45);
                    Console.WriteLine(health);

                    readonly struct HealthPool
                    {
                        public int Current { get; }
                        public int Max { get; }

                        public HealthPool(int current, int max)
                        {
                            Current = Math.Min(current, max);
                            Max = max;
                        }

                        public HealthPool Heal(int amount) => new(Current + amount, Max);

                        public override string ToString() => $"{Current}/{Max}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Shopping with readonly coins",
                Prompt = """
                    Write `readonly struct Coins` for the shopping trip below. 100 silver make 1 gold. It needs:

                    - get-only int properties `Gold` and `Silver`, and a constructor `Coins(int gold, int silver)` that carries extra silver into gold;
                    - `public int TotalSilver`, the whole amount in silver;
                    - `public bool CanAfford(Coins price)`;
                    - `public Coins Minus(Coins price)`, which returns what's left;
                    - a `ToString` override giving `2g 50s`.

                    It should print:

                    ```
                    Iron helm (2g 50s): bought, 2g 70s left
                    Lantern (0g 85s): bought, 1g 85s left
                    Mount saddle (3g 0s): can't afford
                    Healing potion (1g 10s): bought, 0g 75s left
                    ```
                    """,
                StarterCode = """
                    var purse = new Coins(5, 20);
                    (string Item, Coins Price)[] wishlist =
                    [
                        ("Iron helm", new Coins(2, 50)),
                        ("Lantern", new Coins(0, 85)),
                        ("Mount saddle", new Coins(3, 0)),
                        ("Healing potion", new Coins(1, 10)),
                    ];

                    foreach (var (item, price) in wishlist)
                    {
                        if (!purse.CanAfford(price))
                        {
                            Console.WriteLine($"{item} ({price}): can't afford");
                            continue;
                        }
                        purse = purse.Minus(price);
                        Console.WriteLine($"{item} ({price}): bought, {purse} left");
                    }

                    // Write readonly struct Coins here.
                    """,
                ExpectedOutput = "Iron helm (2g 50s): bought, 2g 70s left\nLantern (0g 85s): bought, 1g 85s left\nMount saddle (3g 0s): can't afford\nHealing potion (1g 10s): bought, 0g 75s left",
                MustContain = ["readonly struct Coins", "public bool CanAfford(Coins price)", "public Coins Minus(Coins price)"],
                MustNotContain = ["set;"],
                Hint = "Work in silver: TotalSilver is Gold * 100 + Silver. CanAfford compares two totals, and Minus can return new Coins(0, TotalSilver - price.TotalSilver), letting the constructor turn the silver back into gold.",
                Solution = """
                    var purse = new Coins(5, 20);
                    (string Item, Coins Price)[] wishlist =
                    [
                        ("Iron helm", new Coins(2, 50)),
                        ("Lantern", new Coins(0, 85)),
                        ("Mount saddle", new Coins(3, 0)),
                        ("Healing potion", new Coins(1, 10)),
                    ];

                    foreach (var (item, price) in wishlist)
                    {
                        if (!purse.CanAfford(price))
                        {
                            Console.WriteLine($"{item} ({price}): can't afford");
                            continue;
                        }
                        purse = purse.Minus(price);
                        Console.WriteLine($"{item} ({price}): bought, {purse} left");
                    }

                    readonly struct Coins
                    {
                        public int Gold { get; }
                        public int Silver { get; }

                        public Coins(int gold, int silver)
                        {
                            int allSilver = gold * 100 + silver;
                            Gold = allSilver / 100;
                            Silver = allSilver % 100;
                        }

                        public int TotalSilver => Gold * 100 + Silver;

                        public bool CanAfford(Coins price) => TotalSilver >= price.TotalSilver;

                        public Coins Minus(Coins price) => new(0, TotalSilver - price.TotalSilver);

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.3.d1",
                Prompt = "This should print `The blow lands for 14 damage.` The compiler says **CS8340**: Instance fields of readonly structs must be readonly.",
                BrokenCode = """
                    var hit = new Damage(14);
                    Console.WriteLine($"The blow lands for {hit.Amount} damage.");

                    readonly struct Damage
                    {
                        public int Amount;

                        public Damage(int amount)
                        {
                            Amount = amount;
                        }
                    }
                    """,
                ExpectedOutput = "The blow lands for 14 damage.",
                Hint = "In a readonly struct, every field has to promise not to change. Which keyword makes a field that promise?",
                Solution = """
                    var hit = new Damage(14);
                    Console.WriteLine($"The blow lands for {hit.Amount} damage.");

                    readonly struct Damage
                    {
                        public readonly int Amount;

                        public Damage(int amount)
                        {
                            Amount = amount;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.3.d2",
                Prompt = "The wand starts with 3 charges and is used twice, so this should print `Charges left: 1`. The compiler says **CS0191**: A readonly field cannot be assigned to. `Use` tries to change a readonly struct.",
                BrokenCode = """
                    var wand = new Wand(3);
                    wand = wand.Use();
                    wand = wand.Use();
                    Console.WriteLine($"Charges left: {wand.Charges}");

                    readonly struct Wand
                    {
                        private readonly int _charges;

                        public Wand(int charges)
                        {
                            _charges = charges;
                        }

                        public int Charges => _charges;

                        public Wand Use()
                        {
                            _charges -= 1;
                            return this;
                        }
                    }
                    """,
                ExpectedOutput = "Charges left: 1",
                Hint = "The caller already stores what Use returns. So Use doesn't need to change anything: return a new Wand with one charge fewer.",
                Solution = """
                    var wand = new Wand(3);
                    wand = wand.Use();
                    wand = wand.Use();
                    Console.WriteLine($"Charges left: {wand.Charges}");

                    readonly struct Wand
                    {
                        private readonly int _charges;

                        public Wand(int charges)
                        {
                            _charges = charges;
                        }

                        public int Charges => _charges;

                        public Wand Use() => new(_charges - 1);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `readonly struct` promise?",
                null,
                ["Once a value is made, none of its data ever changes", "Variables of that type can't be reassigned", "The struct can only be read from a file", "Its methods run faster"],
                0,
                "A variable can still be given a new value; the value itself never changes. Every field must be readonly."),
            new QuizQuestion(
                "How do you \"change\" a readonly struct?",
                null,
                ["Make a new one, usually returned by a method like Add or Moved", "Use a set accessor", "Cast it to a normal struct first", "You can't use it once it's made"],
                0,
                "Like DateTime.AddDays, the method hands back a new value, and the caller stores it if they want it."),
            new QuizQuestion(
                "What does CS8341 mean?",
                null,
                ["An auto-property in a readonly struct has a set accessor", "A readonly struct has a method", "A field is missing readonly", "A struct can't be readonly"],
                0,
                "Use { get; } or { get; init; } instead. A missing readonly on a field is CS8340."),
            new QuizQuestion(
                "What is a defensive copy?",
                null,
                ["A hidden copy C# makes before calling a method that might change a struct it must keep unchanged", "A backup the garbage collector keeps", "A copy you make with a copy constructor", "The original value saved by readonly"],
                0,
                "It happens with readonly fields and in parameters of structs that aren't readonly. Any change lands on the copy and is lost."),
            new QuizQuestion(
                "Which of these .NET types is a readonly struct?",
                null,
                ["DateTime", "string", "Random", "int[]"],
                0,
                "string and Random are classes, and every array is a reference type. AddDays and friends return new DateTimes."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.3.c1", "What is a readonly struct?", "A struct whose data can never change once made: every field is readonly and every auto-property is { get; } or { get; init; }."),
            new RecapCard("2.9.3.c2", "How do methods on a readonly struct \"change\" it?", "They return a new value, like Add or Moved, and the caller stores it: purse = purse.Add(loot);"),
            new RecapCard("2.9.3.c3", "What is a defensive copy, and how do you avoid it?", "A hidden copy made when a method that might change a struct is called on a readonly field or in parameter. Make the struct, or the member, readonly."),
            new RecapCard("2.9.3.c4", "What is a readonly member?", "A method or property in a normal struct marked readonly, promising it changes nothing, such as public readonly override string ToString()."),
        ],
    };

    private static LessonContent Records() => new()
    {
        LessonId = "2.9.4",
        Concept = """
            A lot of what a game keeps is plain data: a quest's reward, an item's template, a line in the gold ledger. For data like that, two things holding the same values should count as the same thing, and printing one should show what's inside. A **record** is a class built for exactly that job. Write `record` instead of `class`, and the compiler writes the extra code for you.

            ```
            record Reward
            {
                public required string Item { get; init; }
                public int Gold { get; init; }
            }
            ```

            Two rewards made with the same item and the same gold are now equal, and printing one shows `Reward { Item = Wolf pelt, Gold = 12 }`.

            Think of a bounty notice, printed twice and pinned on two different boards. They're separate sheets of paper, but anyone reading them sees the same bounty, so for every purpose that matters they're the same notice. Heroes are different: two heroes called Ayla with identical stats are still two people, and a wolf that bites one doesn't bite the other. Notices are records; heroes are classes.

            **What `record` gives you:**

            - **Value equality.** `==`, `!=` and `Equals` compare values: two records are equal when they're the same type and every value matches. For a class, they ask "is this the very same object?" (lesson 2.1.7).
            - **A readable ToString.** The type's name, then each public property and its value: `Reward { Item = Wolf pelt, Gold = 12 }`. Strings print without quotes.
            - **Copies with changes**, through `with` expressions (lesson 2.9.6).

            **The rules:**

            - A record is a class: a **reference type**, made with `new` and kept on the heap. `record class Reward` means exactly the same thing. (`record struct`, a value type, is lesson 2.9.7.)
            - Anything a class can hold, a record can too: properties, fields, methods, constructors, static members, and interfaces it implements.
            - Records are meant to be **immutable**. Give them `{ get; init; }` properties (lesson 2.2.4), so each value is set once, while the record is made, and mark the important ones `required` (lesson 2.2.7). A `set` accessor is allowed, but a record whose values can change is a record whose equality can change.
            - Records have families of their own. A record can derive from another record, but not from a class, and a class can't derive from a record. A record can be `abstract` or `sealed`, like a class.

            There's also a one-line way to declare a record, `record Reward(string Item, int Gold);`. That's the next lesson.

            **Errors to know:**

            - **CS8852**: Init-only property or indexer 'Reward.Gold' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor. To "change" a record, make a new one.
            - **CS9035**: a required member wasn't set in the object initializer.
            - **CS8865**: Only records may inherit from records, when a class tries to derive from a record.
            - **CS8864**: Records may only inherit from object or another record, when a record tries to derive from a class.
            """,
        UnderTheHood = """
            **The runtime has never heard of records.** A record is a compiler feature. `record Reward` compiles to an ordinary class, with extra members written into it exactly as if you'd typed them yourself:

            - `Equals(Reward? other)`, which makes the record implement `IEquatable<Reward>` (lesson 2.8.8), and an override of `Equals(object?)` that calls it.
            - An override of `GetHashCode`, built from the same values, so equal records always give equal hash codes.
            - The operators `==` and `!=`, which call `Equals`.
            - An override of `ToString`, which calls a method called `PrintMembers` to add `Name = value` for each public field and property to a `StringBuilder` (lesson 1.9.12).
            - A protected property called `EqualityContract`, which holds the record's real type.
            - A **copy constructor**, `Reward(Reward original)`, which copies every field, and a hidden clone method that `with` uses (lesson 2.9.6).

            **How Equals compares.** First it checks that both records have the same `EqualityContract`, so a `Weapon` record is never equal to a plain `Item` record. Then it compares the fields one by one, using .NET's default equality for each field's type. For an auto-property, the field is its hidden backing field. Strings compare by their text, numbers by value, other records by their values, and arrays and ordinary classes by reference. Lesson 2.9.8 looks closely at what that means.

            **Families.** `PrintMembers` and `Equals` are virtual. A derived record overrides them, calls the base record's version first, then deals with its own fields. That's why a weapon prints its base properties before its own, and why records only mix with records: a plain class doesn't have the members that chain relies on.

            **Why the hash code comes too.** Dictionaries (unit 3.2) file each key under its hash code, then use `Equals` to find the exact match. If two equal records had different hash codes, a lookup would search in the wrong place and miss. Because the compiler writes `Equals` and `GetHashCode` together from the same fields, they always agree. Unit 2.10 shows how to keep that promise when you write them yourself.
            """,
        Examples =
        [
            new WorkedExample(
                "A record compares values",
                """
                var offered = new Reward { Item = "Wolf pelt", Gold = 12 };
                var wanted = new Reward { Item = "Wolf pelt", Gold = 12 };

                Console.WriteLine($"offered == wanted: {offered == wanted}");
                Console.WriteLine($"Same object: {object.ReferenceEquals(offered, wanted)}");
                Console.WriteLine(offered);

                record Reward
                {
                    public required string Item { get; init; }
                    public int Gold { get; init; }
                }
                """,
                """
                It prints `offered == wanted: True`, `Same object: False` and `Reward { Item = Wolf pelt, Gold = 12 }`.

                - `new` runs twice, so there are two separate objects on the heap: `object.ReferenceEquals` (lesson 1.9.6) says so.
                - `==` still says `True`, because a record's `==` compares the values, and both rewards hold a wolf pelt and 12 gold.
                - Printing the record calls its generated `ToString`, which lists every public property by name.

                Change `record` to `class` and run it again. Now it prints `False`, `False` and just `Reward`: a class compares references and prints its type's name.
                """),
            new WorkedExample(
                "Methods in a record",
                """
                var quest = new QuestDefinition { Id = "Z04-Q012", Title = "The Sunken Lantern", Xp = 450 };

                Console.WriteLine(quest);
                Console.WriteLine($"{quest.Title} is in zone {quest.Zone()}");

                record QuestDefinition
                {
                    public required string Id { get; init; }
                    public required string Title { get; init; }
                    public int Xp { get; init; }

                    public int Zone() => int.Parse(Id[1..3]);
                }
                """,
                """
                It prints `QuestDefinition { Id = Z04-Q012, Title = The Sunken Lantern, Xp = 450 }`, then `The Sunken Lantern is in zone 4`.

                - Emberfall's quest IDs tell the truth: `Z04-Q012` is zone 4, quest 12. `Id[1..3]` slices out `"04"` (lesson 1.15.2), and `int.Parse` turns it into 4.
                - A record holds methods just like a class. Only fields and properties appear when it's printed; `Zone` is a method, so it doesn't.
                - `Id` and `Title` are `required`, so a quest can't be made without them, and every property is `init`, so a finished quest definition never changes.

                Try adding `quest.Xp = 900;` after the first line. The compiler refuses with CS8852: the XP was set when the quest was made, and that's final.
                """),
            new WorkedExample(
                "A family of records",
                """
                Item rope = new Item { Name = "Rope", Price = 2 };
                Item blade = new Weapon { Name = "Ember Blade", Price = 40, Damage = 18 };

                Console.WriteLine(rope);
                Console.WriteLine(blade);
                Console.WriteLine(rope == new Item { Name = "Rope", Price = 2 });

                record Item
                {
                    public required string Name { get; init; }
                    public int Price { get; init; }
                }

                record Weapon : Item
                {
                    public int Damage { get; init; }
                }
                """,
                """
                It prints `Item { Name = Rope, Price = 2 }`, `Weapon { Name = Ember Blade, Price = 40, Damage = 18 }` and `True`.

                - `Weapon` derives from `Item`, so a weapon is an item, and an `Item` variable can hold one (lesson 2.6.1).
                - `blade` is printed through an `Item` variable, but it still prints as a `Weapon`, because `ToString` is virtual (lesson 2.6.4). The base record's properties come first, then the weapon's own.
                - The last line compares the rope with a brand-new rope made on the spot. Same type, same values, so they're equal.

                Try changing `record Weapon` to `class Weapon` and read error CS8865: only records may inherit from records.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Potion { Name = "Minor Healing", Heal = 25 };
                var b = new Potion { Name = "Minor Healing", Heal = 25 };
                Console.WriteLine(a == b);

                record Potion
                {
                    public required string Name { get; init; }
                    public int Heal { get; init; }
                }
                """,
                "What does this print?",
                ["True", "False", "Error CS0019: == can't compare two records", "Minor Healing"],
                0,
                "A record's == compares values. Both potions are Potions with the same name and the same healing, so they're equal, even though they're two objects."),
            new PredictQuestion(
                """
                var drop = new Drop { Item = "Bear pelt", Count = 2 };
                Console.WriteLine(drop);

                record Drop
                {
                    public required string Item { get; init; }
                    public int Count { get; init; }
                }
                """,
                "What does this print?",
                ["Drop { Item = Bear pelt, Count = 2 }", "Drop", "Bear pelt, 2", "Drop { Item = \"Bear pelt\", Count = 2 }"],
                0,
                "A record's ToString prints its type's name, then each public property in braces. Strings appear without quotes."),
            new PredictQuestion(
                """
                var a = new Tally { Kills = 1 };
                var b = a;
                b.Kills = 5;
                Console.WriteLine(a.Kills);

                record Tally
                {
                    public int Kills { get; set; }
                }
                """,
                "What does this print?",
                ["5", "1", "Error: a record's properties can't have set", "0"],
                0,
                "A record is still a class, so var b = a; copies the reference, and there's only one tally. A set accessor is allowed, which is exactly why records usually use init instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.4.e1",
                Tier = ExerciseTier.Core,
                Title = "From class to record",
                Prompt = "The quest wants a wolf pelt worth 12 gold, and that's exactly what was offered, but the rewards don't match and printing one shows only `Reward`. Change `class Reward` to `record Reward`. It should print `Rewards match: True`, then `Reward { Item = Wolf pelt, Gold = 12 }`.",
                StarterCode = """
                    var offered = new Reward { Item = "Wolf pelt", Gold = 12 };
                    var wanted = new Reward { Item = "Wolf pelt", Gold = 12 };
                    Console.WriteLine($"Rewards match: {offered == wanted}");
                    Console.WriteLine(offered);

                    class Reward
                    {
                        public required string Item { get; init; }
                        public int Gold { get; init; }
                    }
                    """,
                ExpectedOutput = "Rewards match: True\nReward { Item = Wolf pelt, Gold = 12 }",
                MustContain = ["record Reward"],
                MustNotContain = ["class Reward"],
                Hint = "One word changes. A class's == asks whether two variables refer to one object; a record's compares the values.",
                Solution = """
                    var offered = new Reward { Item = "Wolf pelt", Gold = 12 };
                    var wanted = new Reward { Item = "Wolf pelt", Gold = 12 };
                    Console.WriteLine($"Rewards match: {offered == wanted}");
                    Console.WriteLine(offered);

                    record Reward
                    {
                        public required string Item { get; init; }
                        public int Gold { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Your first record",
                Prompt = "Write `record Potion` with two init-only properties: a required string `Name`, and an int `Heal`. The program should print `Potion { Name = Minor Healing, Heal = 25 }` and `Potion { Name = Troll Draught, Heal = 60 }`.",
                StarterCode = """
                    var small = new Potion { Name = "Minor Healing", Heal = 25 };
                    var large = new Potion { Name = "Troll Draught", Heal = 60 };
                    Console.WriteLine(small);
                    Console.WriteLine(large);

                    // Write record Potion here.
                    """,
                ExpectedOutput = "Potion { Name = Minor Healing, Heal = 25 }\nPotion { Name = Troll Draught, Heal = 60 }",
                MustContain = ["record Potion", "public required string Name { get; init; }", "public int Heal { get; init; }"],
                Hint = "It's written like a class, with record in place of class. The generated ToString does the printing for you.",
                Solution = """
                    var small = new Potion { Name = "Minor Healing", Heal = 25 };
                    var large = new Potion { Name = "Troll Draught", Heal = 60 };
                    Console.WriteLine(small);
                    Console.WriteLine(large);

                    record Potion
                    {
                        public required string Name { get; init; }
                        public int Heal { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Make a new one",
                Prompt = "The village raises the bounty to 30 gold, so this should print `Bounty { Target = Grey wolf, Gold = 30 }`. The compiler says **CS8852**: Init-only property or indexer 'Bounty.Gold' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor. Don't change the record. Instead, replace `bounty` with a new `Bounty` that has the same target, `Target = bounty.Target`, and 30 gold.",
                StarterCode = """
                    var bounty = new Bounty { Target = "Grey wolf", Gold = 20 };
                    bounty.Gold = 30;
                    Console.WriteLine(bounty);

                    record Bounty
                    {
                        public required string Target { get; init; }
                        public int Gold { get; init; }
                    }
                    """,
                ExpectedOutput = "Bounty { Target = Grey wolf, Gold = 30 }",
                MustContain = ["Target = bounty.Target"],
                MustNotContain = ["bounty.Gold = 30", "set;"],
                Hint = "bounty = new Bounty { ... }; builds a second record and points the variable at it. The right-hand side is worked out first, so it can still read bounty.Target. Lesson 2.9.6 shows a shorter way.",
                Solution = """
                    var bounty = new Bounty { Target = "Grey wolf", Gold = 20 };
                    bounty = new Bounty { Target = bounty.Target, Gold = 30 };
                    Console.WriteLine(bounty);

                    record Bounty
                    {
                        public required string Target { get; init; }
                        public int Gold { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Find the right herb",
                Prompt = "The herbalist wants a moonpetal of quality 2. Inside the loop, compare each herb with `wanted` using `==`, and when `satchel[i] == wanted`, print the slot, counting from 1. It should print `Found in slot 3`.",
                StarterCode = """
                    Herb[] satchel =
                    [
                        new Herb { Name = "Moonpetal", Quality = 1 },
                        new Herb { Name = "Emberroot", Quality = 2 },
                        new Herb { Name = "Moonpetal", Quality = 2 },
                    ];
                    var wanted = new Herb { Name = "Moonpetal", Quality = 2 };

                    for (int i = 0; i < satchel.Length; i++)
                    {
                        // Print the slot of the herb that equals wanted.
                    }

                    record Herb
                    {
                        public required string Name { get; init; }
                        public int Quality { get; init; }
                    }
                    """,
                ExpectedOutput = "Found in slot 3",
                MustContain = ["satchel[i] == wanted"],
                MustNotContain = ["slot 3"],
                Hint = "Herb is a record, so == compares both the name and the quality. The slot number is i + 1.",
                Solution = """
                    Herb[] satchel =
                    [
                        new Herb { Name = "Moonpetal", Quality = 1 },
                        new Herb { Name = "Emberroot", Quality = 2 },
                        new Herb { Name = "Moonpetal", Quality = 2 },
                    ];
                    var wanted = new Herb { Name = "Moonpetal", Quality = 2 };

                    for (int i = 0; i < satchel.Length; i++)
                    {
                        if (satchel[i] == wanted)
                        {
                            Console.WriteLine($"Found in slot {i + 1}");
                        }
                    }

                    record Herb
                    {
                        public required string Name { get; init; }
                        public int Quality { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The item budget",
                Prompt = """
                    In Emberfall, an item's stat budget is its level × its rarity multiplier × its slot weight, rounded down. Add a method `public int Budget()` to the `ItemTemplate` record. Cast the result to `int` to round it down. It should print:

                    ```
                    Ashwood Staff: budget 43
                    Iron Helm: budget 10
                    Wolfhide Gloves: budget 8
                    ```
                    """,
                StarterCode = """
                    ItemTemplate[] items =
                    [
                        new ItemTemplate { Name = "Ashwood Staff", Level = 15, Rarity = 1.8m, SlotWeight = 1.6m },
                        new ItemTemplate { Name = "Iron Helm", Level = 10, Rarity = 1.0m, SlotWeight = 1.0m },
                        new ItemTemplate { Name = "Wolfhide Gloves", Level = 8, Rarity = 1.35m, SlotWeight = 0.8m },
                    ];

                    foreach (var item in items)
                    {
                        Console.WriteLine($"{item.Name}: budget {item.Budget()}");
                    }

                    record ItemTemplate
                    {
                        public required string Name { get; init; }
                        public int Level { get; init; }
                        public decimal Rarity { get; init; }
                        public decimal SlotWeight { get; init; }

                        // Write Budget here.
                    }
                    """,
                ExpectedOutput = "Ashwood Staff: budget 43\nIron Helm: budget 10\nWolfhide Gloves: budget 8",
                MustContain = ["public int Budget()"],
                MustNotContain = ["43", "budget 10"],
                Hint = "Inside the record, Level, Rarity and SlotWeight are this item's values. An int times a decimal is a decimal, and (int) drops everything after the point: 15 × 1.8 × 1.6 is 43.2, so the staff gets 43.",
                Solution = """
                    ItemTemplate[] items =
                    [
                        new ItemTemplate { Name = "Ashwood Staff", Level = 15, Rarity = 1.8m, SlotWeight = 1.6m },
                        new ItemTemplate { Name = "Iron Helm", Level = 10, Rarity = 1.0m, SlotWeight = 1.0m },
                        new ItemTemplate { Name = "Wolfhide Gloves", Level = 8, Rarity = 1.35m, SlotWeight = 0.8m },
                    ];

                    foreach (var item in items)
                    {
                        Console.WriteLine($"{item.Name}: budget {item.Budget()}");
                    }

                    record ItemTemplate
                    {
                        public required string Name { get; init; }
                        public int Level { get; init; }
                        public decimal Rarity { get; init; }
                        public decimal SlotWeight { get; init; }

                        public int Budget() => (int)(Level * Rarity * SlotWeight);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Only records may inherit from records",
                Prompt = "A mount is a creature with a temperament. The compiler says **CS8865**: Only records may inherit from records. Make `Mount` a record too, so it can derive from `Creature`. It should print `Mount { Name = Dusk, Speed = 2, Temperament = skittish }`.",
                StarterCode = """
                    var mount = new Mount { Name = "Dusk", Speed = 2, Temperament = "skittish" };
                    Console.WriteLine(mount);

                    record Creature
                    {
                        public required string Name { get; init; }
                        public int Speed { get; init; }
                    }

                    class Mount : Creature
                    {
                        public required string Temperament { get; init; }
                    }
                    """,
                ExpectedOutput = "Mount { Name = Dusk, Speed = 2, Temperament = skittish }",
                MustContain = ["record Mount : Creature"],
                MustNotContain = ["class Mount"],
                Hint = "A record's family is made of records only. Notice the order of the output: the base record's properties come first.",
                Solution = """
                    var mount = new Mount { Name = "Dusk", Speed = 2, Temperament = "skittish" };
                    Console.WriteLine(mount);

                    record Creature
                    {
                        public required string Name { get; init; }
                        public int Speed { get; init; }
                    }

                    record Mount : Creature
                    {
                        public required string Temperament { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A ledger that reads well",
                Prompt = """
                    Every entry in the gold ledger names its reason. The generated `ToString` is handy for checking, but the ledger screen wants each line as the gold, then the reason. Override `ToString` in the record, `public override string ToString()`, so the program prints:

                    ```
                    6 gold: Wolf pelts sold
                    -1 gold: A night at the inn
                    15 gold: The Sunken Lantern
                    ```
                    """,
                StarterCode = """
                    LedgerEntry[] ledger =
                    [
                        new LedgerEntry { Reason = "Wolf pelts sold", Gold = 6 },
                        new LedgerEntry { Reason = "A night at the inn", Gold = -1 },
                        new LedgerEntry { Reason = "The Sunken Lantern", Gold = 15 },
                    ];

                    foreach (var entry in ledger)
                    {
                        Console.WriteLine(entry);
                    }

                    record LedgerEntry
                    {
                        public required string Reason { get; init; }
                        public int Gold { get; init; }
                    }
                    """,
                ExpectedOutput = "6 gold: Wolf pelts sold\n-1 gold: A night at the inn\n15 gold: The Sunken Lantern",
                MustContain = ["public override string ToString()"],
                MustNotContain = ["entry.Gold", "entry.Reason"],
                Hint = "Write it exactly as in a class (lesson 2.6.9). When a record has its own ToString, the compiler doesn't generate one.",
                Solution = """
                    LedgerEntry[] ledger =
                    [
                        new LedgerEntry { Reason = "Wolf pelts sold", Gold = 6 },
                        new LedgerEntry { Reason = "A night at the inn", Gold = -1 },
                        new LedgerEntry { Reason = "The Sunken Lantern", Gold = 15 },
                    ];

                    foreach (var entry in ledger)
                    {
                        Console.WriteLine(entry);
                    }

                    record LedgerEntry
                    {
                        public required string Reason { get; init; }
                        public int Gold { get; init; }

                        public override string ToString() => $"{Gold} gold: {Reason}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Receipts for reputation",
                Prompt = """
                    Every reputation gain is logged with its faction, its reason and its points. The codex shows each different gain once, in the order it first happened, with how many times it happened. Write the two methods:

                    - `SeenBefore(RepGain[] log, int index)`: true when any entry before `index` equals `log[index]`;
                    - `CountOf(RepGain[] log, RepGain gain)`: how many entries in the whole log equal `gain`.

                    Compare whole records with `==`, not their properties one by one. It should print:

                    ```
                    Ember Guild +5 (Wolf culled) x3
                    River Wardens +20 (Bridge repaired) x1
                    River Wardens +25 (Bridge repaired) x1
                    ```
                    """,
                StarterCode = """
                    RepGain[] log =
                    [
                        new RepGain { Faction = "Ember Guild", Reason = "Wolf culled", Points = 5 },
                        new RepGain { Faction = "Ember Guild", Reason = "Wolf culled", Points = 5 },
                        new RepGain { Faction = "River Wardens", Reason = "Bridge repaired", Points = 20 },
                        new RepGain { Faction = "Ember Guild", Reason = "Wolf culled", Points = 5 },
                        new RepGain { Faction = "River Wardens", Reason = "Bridge repaired", Points = 25 },
                    ];

                    for (int i = 0; i < log.Length; i++)
                    {
                        if (SeenBefore(log, i))
                        {
                            continue;
                        }
                        var gain = log[i];
                        Console.WriteLine($"{gain.Faction} +{gain.Points} ({gain.Reason}) x{CountOf(log, gain)}");
                    }

                    bool SeenBefore(RepGain[] log, int index)
                    {
                        // True when an earlier entry equals log[index].
                        return false;
                    }

                    int CountOf(RepGain[] log, RepGain gain)
                    {
                        // How many entries equal gain?
                        return 1;
                    }

                    record RepGain
                    {
                        public required string Faction { get; init; }
                        public required string Reason { get; init; }
                        public int Points { get; init; }
                    }
                    """,
                ExpectedOutput = "Ember Guild +5 (Wolf culled) x3\nRiver Wardens +20 (Bridge repaired) x1\nRiver Wardens +25 (Bridge repaired) x1",
                MustContain = ["bool SeenBefore(RepGain[] log, int index)", "int CountOf(RepGain[] log, RepGain gain)"],
                MustNotContain = [".Faction ==", ".Reason ==", ".Points =="],
                Hint = "SeenBefore loops j from 0 up to, but not including, index, and returns true as soon as log[j] == log[index]. CountOf starts a count at 0 and adds 1 for each entry that == gain. The last gain differs from the third only in its points, and == notices.",
                Solution = """
                    RepGain[] log =
                    [
                        new RepGain { Faction = "Ember Guild", Reason = "Wolf culled", Points = 5 },
                        new RepGain { Faction = "Ember Guild", Reason = "Wolf culled", Points = 5 },
                        new RepGain { Faction = "River Wardens", Reason = "Bridge repaired", Points = 20 },
                        new RepGain { Faction = "Ember Guild", Reason = "Wolf culled", Points = 5 },
                        new RepGain { Faction = "River Wardens", Reason = "Bridge repaired", Points = 25 },
                    ];

                    for (int i = 0; i < log.Length; i++)
                    {
                        if (SeenBefore(log, i))
                        {
                            continue;
                        }
                        var gain = log[i];
                        Console.WriteLine($"{gain.Faction} +{gain.Points} ({gain.Reason}) x{CountOf(log, gain)}");
                    }

                    bool SeenBefore(RepGain[] log, int index)
                    {
                        for (int j = 0; j < index; j++)
                        {
                            if (log[j] == log[index])
                            {
                                return true;
                            }
                        }
                        return false;
                    }

                    int CountOf(RepGain[] log, RepGain gain)
                    {
                        int count = 0;
                        foreach (var entry in log)
                        {
                            if (entry == gain)
                            {
                                count++;
                            }
                        }
                        return count;
                    }

                    record RepGain
                    {
                        public required string Faction { get; init; }
                        public required string Reason { get; init; }
                        public int Points { get; init; }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.4.d1",
                Prompt = "The bear drops a pelt worth 12 gold, so this should print `Reward { Item = Bear pelt, Gold = 12 }`. The compiler says **CS9035**: Required member 'Reward.Item' must be set in the object initializer or attribute constructor.",
                BrokenCode = """
                    var reward = new Reward { Gold = 12 };
                    Console.WriteLine(reward);

                    record Reward
                    {
                        public required string Item { get; init; }
                        public int Gold { get; init; }
                    }
                    """,
                ExpectedOutput = "Reward { Item = Bear pelt, Gold = 12 }",
                Hint = "required works in a record just as in a class (lesson 2.2.7): every new Reward must say what the item is.",
                Solution = """
                    var reward = new Reward { Item = "Bear pelt", Gold = 12 };
                    Console.WriteLine(reward);

                    record Reward
                    {
                        public required string Item { get; init; }
                        public int Gold { get; init; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.4.d2",
                Prompt = "The festival doubles a reward, but the template should keep its 12 gold, so this should print `Template: 12, doubled: 24`. It prints `Template: 24, doubled: 24`. A record is still a reference type: `var doubled = template;` shares one object. Make `Gold` init-only, and make `doubled` a new `Reward` with the same item and twice the gold.",
                BrokenCode = """
                    var template = new Reward { Item = "Bear pelt", Gold = 12 };
                    var doubled = template;
                    doubled.Gold *= 2;
                    Console.WriteLine($"Template: {template.Gold}, doubled: {doubled.Gold}");

                    record Reward
                    {
                        public required string Item { get; init; }
                        public int Gold { get; set; }
                    }
                    """,
                ExpectedOutput = "Template: 12, doubled: 24",
                Hint = "With init instead of set, nothing can change the template after it's made. Build the doubled reward from the template's values: new Reward { Item = template.Item, Gold = template.Gold * 2 }.",
                Solution = """
                    var template = new Reward { Item = "Bear pelt", Gold = 12 };
                    var doubled = new Reward { Item = template.Item, Gold = template.Gold * 2 };
                    Console.WriteLine($"Template: {template.Gold}, doubled: {doubled.Gold}");

                    record Reward
                    {
                        public required string Item { get; init; }
                        public int Gold { get; init; }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What kind of type does `record Reward { ... }` declare?",
                null,
                ["A class, so a reference type, with extra members written for it", "A value type, like a struct", "A tuple with a name", "An interface that classes implement"],
                0,
                "record and record class mean the same thing: a class. Only record struct makes a value type (lesson 2.9.7)."),
            new QuizQuestion(
                "When are two records equal with `==`?",
                null,
                ["When they're the same type and every value matches", "Only when both variables refer to the very same object", "When their first properties match", "Never: records need Equals instead"],
                0,
                "The generated == calls the generated Equals, which checks the type, then compares each field."),
            new QuizQuestion(
                "What does `Console.WriteLine` print for an `Item` record whose `Name` is Rope and `Price` is 2?",
                null,
                ["Item { Name = Rope, Price = 2 }", "Item", "Rope 2", "{ \"Rope\", 2 }"],
                0,
                "The generated ToString prints the type's name, then each public property by name, with strings unquoted."),
            new QuizQuestion(
                "What can a record derive from?",
                null,
                ["Another record, or nothing at all", "Any class", "A struct", "A record and a class at the same time"],
                0,
                "Records only mix with records: deriving from a class is CS8864, and a class deriving from a record is CS8865."),
            new QuizQuestion(
                "Why do records usually use `init` rather than `set`?",
                null,
                ["A record is defined by its values, so changing one would change what it's equal to", "set doesn't compile in a record", "init properties are faster to read", "A record can't have a constructor, so init is the only way in"],
                0,
                "set is allowed, but an immutable record stays equal to whatever it was equal to when it was made, and can be shared safely."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.4.c1", "What is a record?", "A class for data that's defined by its values. The compiler writes value equality, a readable ToString and copying support for it."),
            new RecapCard("2.9.4.c2", "What does a record's generated ToString print?", "Its type's name, then each public property and its value: Item { Name = Rope, Price = 2 }."),
            new RecapCard("2.9.4.c3", "When are two records equal?", "When they're the same type and every field is equal. ==, != and Equals all compare values."),
            new RecapCard("2.9.4.c4", "Which types can a record inherit from, or be inherited by?", "Only other records. A record can't derive from a class (CS8864), and a class can't derive from a record (CS8865)."),
        ],
    };

    private static LessonContent PositionalRecords() => new()
    {
        LessonId = "2.9.5",
        Concept = """
            Lesson 2.9.4 wrote records with properties in braces. Most records are simpler than that: a name and a handful of values. For those, C# has a one-line form, the **positional record**:

            ```
            record Foe(string Name, int Health, int Hit);
            ```

            The brackets after the name are a **parameter list**, like a primary constructor's (lesson 2.3.4). From that one line, the compiler writes:

            - a public `{ get; init; }` property for each parameter, named exactly as you wrote it: `Name`, `Health` and `Hit`;
            - a constructor that takes them in that order, so you make a foe with `new Foe("Grey wolf", 40, 7)`;
            - a `Deconstruct` method (lesson 2.3.7), so `var (name, health, hit) = wolf;` unpacks one;
            - everything every record gets: value equality, a readable `ToString` and support for `with` (lesson 2.9.6).

            You've met this exact `Foe` before, in the preview in lesson 1.16.7.

            Think of a rubber stamp for bestiary cards, with blanks for the name, the health and the hit. Press it, fill in the blanks in order, and you have a finished card. The stamp settles the layout once, so every card is filled in the same way and reads the same way.

            **The rules:**

            - Name the parameters in PascalCase, `Health` rather than `health`. They become public properties, and properties use PascalCase.
            - Arguments go in parameter order. Named arguments (lesson 1.7.10) work too, and help when two values of the same type could be swapped: `new Foe("Cave bear", Health: 110, Hit: 15)`.
            - Parameters can have default values: `record Potion(string Name, int Heal = 25);` lets `new Potion("Minor Healing")` heal 25.
            - Add a body in braces, in place of the semicolon, for methods, computed properties and extra properties.
            - To check or tidy a value as it comes in, declare the property yourself, with the parameter's name, and set it from the parameter: `public int Health { get; init; } = Math.Max(1, Health);`. Inside that initializer, `Health` means the parameter.
            - A positional record can derive from another one, passing values up to the base: `record Boss(string Name, int Health, int Hit, int Phases) : Foe(Name, Health, Hit);`.

            **Records versus classes.** `class Foe(string name, int health)` has a primary constructor too, but there the parameters are private to the class's own code: nothing is public until you write properties. In a record, every parameter becomes a public property by itself. That's the difference to remember.

            **Errors to know:**

            - **CS7036**: there's no argument for a required parameter, as in `new Foe("Grey wolf", 40)` when `Hit` has no default.
            - **CS1503**: an argument has the wrong type, often because two arguments are in the wrong order: Argument 1: cannot convert from 'int' to 'string'.
            - **CS8852**: setting a property after the record was made, as in `wolf.Health = 30;`.
            - **CS1061**: a name that isn't a member, often a mismatch of case: `wolf.Health` when the parameter was written `health`.
            """,
        UnderTheHood = """
            **What the one line becomes.** `record Foe(string Name, int Health, int Hit);` compiles to the same kind of class as lesson 2.9.4's records, with three things added:

            - A constructor whose parameters are exactly your list. Each generated property is initialised from the parameter with the same name, as if you'd written `public int Health { get; init; } = Health;`.
            - `public void Deconstruct(out string Name, out int Health, out int Hit)`, which copies each property into an out parameter (lesson 1.13.4).
            - The usual record members, with `ToString` listing the properties in parameter order.

            **Order is the contract.** The constructor, `Deconstruct` and the printout all follow the parameter order. Swap two parameters of different types and the compiler catches every call that no longer fits. Swap two of the same type, like `Health` and `Hit`, and every call still compiles, with the numbers in the wrong places. That's when named arguments earn their keep.

            **Parameter or property?** Inside the body, a name like `Health` could mean the constructor's parameter or the property. In initializers, the `= ...` after a property or field, the parameter wins: that's how `= Math.Max(1, Health)` reads the value that was passed in. Everywhere else, in methods and computed properties, the property wins. If you declare a property yourself and never use its parameter, the compiler warns with **CS8907** that the parameter is unread, because the value passed in would be lost.

            **Inherited properties are reused.** In `record Boss(string Name, int Health, int Hit, int Phases) : Foe(Name, Health, Hit);`, the compiler finds `Name`, `Health` and `Hit` already on `Foe`, so it doesn't make new ones. It passes those three values up to `Foe`'s constructor and generates only `Phases`. `Boss` still gets its own `Deconstruct`, with all four out parameters.

            **Not a tuple.** A positional record reads a little like a named tuple (lesson 1.16.6), and both deconstruct. But a tuple is a value type with no name of its own, so any `(string, int)` fits any other. A record is a real type: a method that takes a `Foe` can't be handed a hero's tuple by mistake.
            """,
        Examples =
        [
            new WorkedExample(
                "One line, a whole type",
                """
                var wolf = new Foe("Grey wolf", 40, 7);
                var bear = new Foe("Cave bear", Health: 110, Hit: 15);

                Console.WriteLine(wolf);
                Console.WriteLine($"{bear.Name} hits for {bear.Hit}");

                var (name, health, _) = bear;
                Console.WriteLine($"Unpacked: {name}, {health}");
                Console.WriteLine(wolf == new Foe("Grey wolf", 40, 7));

                record Foe(string Name, int Health, int Hit);
                """,
                """
                It prints `Foe { Name = Grey wolf, Health = 40, Hit = 7 }`, `Cave bear hits for 15`, `Unpacked: Cave bear, 110` and `True`.

                - The wolf is made with plain arguments, in order. The bear names its two numbers, so nobody has to remember which comes first.
                - `bear.Name` and `bear.Hit` are the generated properties.
                - The generated `Deconstruct` unpacks the bear. The discard `_` skips the hit (lesson 1.16.6).
                - A new wolf with the same three values is equal to the first, as with any record.

                Try `wolf.Health = 30;` and read the CS8852 error: positional properties are init-only.
                """),
            new WorkedExample(
                "A default, a body and a rule",
                """
                var torch = new Supply("Torch");
                var rope = new Supply("Rope", 2);
                var lantern = new Supply("  Lantern ", -5);

                Console.WriteLine(torch);
                Console.WriteLine(rope);
                Console.WriteLine(lantern);
                Console.WriteLine($"Rope for 3 days: {rope.CostFor(3)} gold");

                record Supply(string Name, int Price = 1)
                {
                    public string Name { get; init; } = Name.Trim();
                    public int Price { get; init; } = Math.Max(0, Price);

                    public int CostFor(int days) => Price * days;
                }
                """,
                """
                It prints `Supply { Name = Torch, Price = 1 }`, `Supply { Name = Rope, Price = 2 }`, `Supply { Name = Lantern, Price = 0 }` and `Rope for 3 days: 6 gold`.

                - `int Price = 1` is a default, so the torch costs 1.
                - The body declares `Name` and `Price` itself, so the compiler doesn't generate them. Each is set from its parameter, tidied on the way in: the lantern's name loses its spaces, and its price can't go below 0.
                - In `CostFor`, `Price` means the property, which already holds the tidied value.

                Try removing `= Math.Max(0, Price)` from the `Price` property. The compiler warns with CS8907 that the parameter is unread, and every supply costs 0.
                """),
            new WorkedExample(
                "A spell is an ability",
                """
                Ability[] bar = [new Ability("Shield Bash", 10), new Spell("Ember Bolt", 15, "Fire")];

                foreach (var ability in bar)
                {
                    Console.WriteLine(ability);
                }

                var (name, cost, school) = (Spell)bar[1];
                Console.WriteLine($"{name}: {cost} mana, {school} school");

                record Ability(string Name, int Cost);

                record Spell(string Name, int Cost, string School) : Ability(Name, Cost);
                """,
                """
                It prints `Ability { Name = Shield Bash, Cost = 10 }`, `Spell { Name = Ember Bolt, Cost = 15, School = Fire }` and `Ember Bolt: 15 mana, Fire school`.

                - `Spell` lists all three of its values, then passes `Name` and `Cost` up to `Ability`. Only `School` is new; the other two properties are inherited.
                - The ability bar is an `Ability[]`, so it can hold a spell, and each prints as its real type.
                - The cast `(Spell)bar[1]` (lesson 2.7.5) gives a `Spell`, whose own `Deconstruct` has three parts.

                Try `var (n, c, s) = bar[1];` without the cast. It fails, because the compiler only knows it has an `Ability`, and an ability deconstructs into two parts, not three.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wolf = new Foe("Grey wolf", 40);
                var (name, health) = wolf;
                Console.WriteLine($"{health} {name}");

                record Foe(string Name, int Health);
                """,
                "What does this print?",
                ["40 Grey wolf", "Grey wolf 40", "Error: records can't be deconstructed", "Foe { Name = Grey wolf, Health = 40 }"],
                0,
                "Deconstruct fills name and health in parameter order. The interpolation then prints them the other way round."),
            new PredictQuestion(
                """
                var potion = new Potion("Minor Healing");
                Console.WriteLine(potion.Heal);

                record Potion(string Name, int Heal = 25);
                """,
                "What does this print?",
                ["25", "0", "Error CS7036: there's no argument for Heal", "Nothing: Heal is null"],
                0,
                "Heal has a default value, so the argument can be left out, and the property is set from the default."),
            new PredictQuestion(
                """
                var wolf = new Foe("Grey wolf");
                Console.WriteLine(wolf.Name);

                class Foe(string Name);
                """,
                "What happens?",
                ["Error CS1061: Foe has no member called Name", "It prints Grey wolf", "It prints Foe", "It prints an empty line"],
                0,
                "This is a class, not a record. A class's primary constructor parameters are only for the class's own code; they don't become public properties. With record instead of class, it would print Grey wolf."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.5.e1",
                Tier = ExerciseTier.Core,
                Title = "One line",
                Prompt = "The program makes rewards with a constructor, `new Reward(\"Wolf pelt\", 12)`, but `Reward` only has properties in braces, so it doesn't compile. Replace the whole declaration with the one-line positional form, `record Reward(string Item, int Gold);`. It should print `Reward { Item = Wolf pelt, Gold = 12 }` and `Reward { Item = Boar tusk, Gold = 5 }`.",
                StarterCode = """
                    var pelt = new Reward("Wolf pelt", 12);
                    var tusk = new Reward("Boar tusk", 5);
                    Console.WriteLine(pelt);
                    Console.WriteLine(tusk);

                    record Reward
                    {
                        public required string Item { get; init; }
                        public int Gold { get; init; }
                    }
                    """,
                ExpectedOutput = "Reward { Item = Wolf pelt, Gold = 12 }\nReward { Item = Boar tusk, Gold = 5 }",
                MustContain = ["record Reward(string Item, int Gold);"],
                MustNotContain = ["required"],
                Hint = "The parameter list goes straight after the name, and a semicolon ends it. The properties, the constructor and the printout all come from that line.",
                Solution = """
                    var pelt = new Reward("Wolf pelt", 12);
                    var tusk = new Reward("Boar tusk", 5);
                    Console.WriteLine(pelt);
                    Console.WriteLine(tusk);

                    record Reward(string Item, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Unpack the drop",
                Prompt = "Unpack `drop` with `var (item, count, value) = drop;`, then use those three variables to print `2 x Bear pelt, worth 28 gold` (the count times the value of one).",
                StarterCode = """
                    var drop = new Drop("Bear pelt", 2, 14);
                    // Unpack drop, then print the line.

                    record Drop(string Item, int Count, int Value);
                    """,
                ExpectedOutput = "2 x Bear pelt, worth 28 gold",
                MustContain = ["var (item, count, value) = drop;"],
                MustNotContain = ["drop.", "28"],
                Hint = "The generated Deconstruct fills the variables in parameter order: Item, Count, then Value. Work out the total inside the interpolation: {count * value}.",
                Solution = """
                    var drop = new Drop("Bear pelt", 2, 14);
                    var (item, count, value) = drop;
                    Console.WriteLine($"{count} x {item}, worth {count * value} gold");

                    record Drop(string Item, int Count, int Value);
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e3",
                Tier = ExerciseTier.Core,
                Title = "A sensible default",
                Prompt = "Most potions heal 25, so `new Potion(\"Minor Healing\")` should work. The compiler says **CS7036**: there is no argument given that corresponds to the required parameter 'Heal'. Give `Heal` a default value of 25 in the record's parameter list. It should print `Potion { Name = Minor Healing, Heal = 25 }` and `Potion { Name = Troll Draught, Heal = 60 }`.",
                StarterCode = """
                    var minor = new Potion("Minor Healing");
                    var troll = new Potion("Troll Draught", 60);
                    Console.WriteLine(minor);
                    Console.WriteLine(troll);

                    record Potion(string Name, int Heal);
                    """,
                ExpectedOutput = "Potion { Name = Minor Healing, Heal = 25 }\nPotion { Name = Troll Draught, Heal = 60 }",
                MustContain = ["int Heal = 25"],
                MustNotContain = ["new Potion(\"Minor Healing\", 25)"],
                Hint = "A record's parameters take defaults just like a method's (lesson 1.7.10).",
                Solution = """
                    var minor = new Potion("Minor Healing");
                    var troll = new Potion("Troll Draught", 60);
                    Console.WriteLine(minor);
                    Console.WriteLine(troll);

                    record Potion(string Name, int Heal = 25);
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e4",
                Tier = ExerciseTier.Core,
                Title = "How many rounds?",
                Prompt = "Give `Foe` a body with a method `public int RoundsToKill(int damage)`: how many hits of `damage` it takes to bring `Health` to 0 or below. `(Health + damage - 1) / damage` divides and rounds up. It should print `Grey wolf: 3 rounds` and `Cave bear: 8 rounds`.",
                StarterCode = """
                    const int YourHit = 14;
                    Foe[] foes = [new Foe("Grey wolf", 40, 7), new Foe("Cave bear", 110, 15)];

                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.RoundsToKill(YourHit)} rounds");
                    }

                    record Foe(string Name, int Health, int Hit);
                    """,
                ExpectedOutput = "Grey wolf: 3 rounds\nCave bear: 8 rounds",
                MustContain = ["public int RoundsToKill(int damage)"],
                Hint = "Replace the semicolon at the end of the record with braces, and put the method inside. In the body, Health means this foe's property.",
                Solution = """
                    const int YourHit = 14;
                    Foe[] foes = [new Foe("Grey wolf", 40, 7), new Foe("Cave bear", 110, 15)];

                    foreach (var foe in foes)
                    {
                        Console.WriteLine($"{foe.Name}: {foe.RoundsToKill(YourHit)} rounds");
                    }

                    record Foe(string Name, int Health, int Hit)
                    {
                        public int RoundsToKill(int damage) => (Health + damage - 1) / damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Loyalty from 0 to 100",
                Prompt = """
                    A companion's loyalty runs from 0 to 100, but nothing stops a bad value getting in. Give `Companion` a body that declares the `Loyalty` property itself, initialised from the parameter and kept in range: `public int Loyalty { get; init; } = Math.Clamp(Loyalty, 0, 100);`. It should print:

                    ```
                    Companion { Name = Wren, Loyalty = 100 }
                    Companion { Name = Tobin, Loyalty = 0 }
                    Companion { Name = Iska, Loyalty = 55 }
                    ```
                    """,
                StarterCode = """
                    Companion[] camp = [new Companion("Wren", 140), new Companion("Tobin", -20), new Companion("Iska", 55)];

                    foreach (var companion in camp)
                    {
                        Console.WriteLine(companion);
                    }

                    record Companion(string Name, int Loyalty);
                    """,
                ExpectedOutput = "Companion { Name = Wren, Loyalty = 100 }\nCompanion { Name = Tobin, Loyalty = 0 }\nCompanion { Name = Iska, Loyalty = 55 }",
                MustContain = ["public int Loyalty { get; init; } = Math.Clamp(Loyalty, 0, 100);"],
                Hint = "In the initializer, Loyalty is the value passed to the constructor. Because you declared the property, the compiler doesn't generate one.",
                Solution = """
                    Companion[] camp = [new Companion("Wren", 140), new Companion("Tobin", -20), new Companion("Iska", 55)];

                    foreach (var companion in camp)
                    {
                        Console.WriteLine(companion);
                    }

                    record Companion(string Name, int Loyalty)
                    {
                        public int Loyalty { get; init; } = Math.Clamp(Loyalty, 0, 100);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Class or record?",
                Prompt = "The compiler says **CS1061**: 'Foe' does not contain a definition for 'Name'. A class's primary constructor doesn't make public properties. Make `Foe` a positional record instead, so it prints `Grey wolf: 40 health` and then `True`.",
                StarterCode = """
                    var wolf = new Foe("Grey wolf", 40);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");
                    Console.WriteLine(wolf == new Foe("Grey wolf", 40));

                    class Foe(string Name, int Health);
                    """,
                ExpectedOutput = "Grey wolf: 40 health\nTrue",
                MustContain = ["record Foe(string Name, int Health);"],
                MustNotContain = ["class Foe"],
                Hint = "One word changes. The record also gives you the value equality the last line needs.",
                Solution = """
                    var wolf = new Foe("Grey wolf", 40);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");
                    Console.WriteLine(wolf == new Foe("Grey wolf", 40));

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A boss is a foe",
                Prompt = """
                    Declare `record Boss(string Name, int Health, int Phases) : Foe(Name, Health);` where the comment is. It should print:

                    ```
                    Foe { Name = Grey wolf, Health = 40 }
                    Boss { Name = The Ashen Stag, Health = 300, Phases = 3 }
                    The Ashen Stag has 3 phases
                    ```
                    """,
                StarterCode = """
                    Foe[] encounter = [new Foe("Grey wolf", 40), new Boss("The Ashen Stag", 300, 3)];

                    foreach (var foe in encounter)
                    {
                        Console.WriteLine(foe);
                    }

                    if (encounter[1] is Boss boss)
                    {
                        Console.WriteLine($"{boss.Name} has {boss.Phases} phases");
                    }

                    record Foe(string Name, int Health);

                    // Declare Boss here.
                    """,
                ExpectedOutput = "Foe { Name = Grey wolf, Health = 40 }\nBoss { Name = The Ashen Stag, Health = 300, Phases = 3 }\nThe Ashen Stag has 3 phases",
                MustContain = ["record Boss(string Name, int Health, int Phases) : Foe(Name, Health);"],
                Hint = "Boss lists all three values, then passes the two that Foe needs up to Foe's constructor after the colon. Only Phases becomes a new property.",
                Solution = """
                    Foe[] encounter = [new Foe("Grey wolf", 40), new Boss("The Ashen Stag", 300, 3)];

                    foreach (var foe in encounter)
                    {
                        Console.WriteLine(foe);
                    }

                    if (encounter[1] is Boss boss)
                    {
                        Console.WriteLine($"{boss.Name} has {boss.Phases} phases");
                    }

                    record Foe(string Name, int Health);

                    record Boss(string Name, int Health, int Phases) : Foe(Name, Health);
                    """,
            },
            new Exercise
            {
                Id = "2.9.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The item table",
                Prompt = """
                    Emberfall's items table has one row per item. Write `record ItemTemplate(string Name, int Level, Rarity Rarity, Slot Slot)` with a body holding `public int Budget()`: the level × the rarity multiplier × the slot weight, rounded down. Use decimals.

                    - Rarity multipliers: Common 1.0, Uncommon 1.35, Rare 1.8, Epic 2.4.
                    - Slot weights: Weapon 1.6, Chest 1.2, Head 1.0, Hands 0.8, Trinket 0.6.

                    Then, where the comment is, report every row that's equal to an earlier row, comparing whole records with `==`. It should print:

                    ```
                    Ashwood Staff: Rare Weapon, level 15, budget 43
                    Wolfhide Gloves: Uncommon Hands, level 8, budget 8
                    Ember Circlet: Epic Head, level 20, budget 48
                    Gravewood Charm: Common Trinket, level 12, budget 7
                    Ashwood Staff: Rare Weapon, level 15, budget 43
                    Row 5 repeats row 1
                    ```
                    """,
                StarterCode = """
                    ItemTemplate[] table =
                    [
                        new ItemTemplate("Ashwood Staff", 15, Rarity.Rare, Slot.Weapon),
                        new ItemTemplate("Wolfhide Gloves", 8, Rarity.Uncommon, Slot.Hands),
                        new ItemTemplate("Ember Circlet", 20, Rarity.Epic, Slot.Head),
                        new ItemTemplate("Gravewood Charm", 12, Rarity.Common, Slot.Trinket),
                        new ItemTemplate("Ashwood Staff", 15, Rarity.Rare, Slot.Weapon),
                    ];

                    foreach (var item in table)
                    {
                        var (name, level, rarity, slot) = item;
                        Console.WriteLine($"{name}: {rarity} {slot}, level {level}, budget {item.Budget()}");
                    }

                    // Report each row that repeats an earlier row.

                    // Write record ItemTemplate here.

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }
                    """,
                ExpectedOutput = "Ashwood Staff: Rare Weapon, level 15, budget 43\nWolfhide Gloves: Uncommon Hands, level 8, budget 8\nEmber Circlet: Epic Head, level 20, budget 48\nGravewood Charm: Common Trinket, level 12, budget 7\nAshwood Staff: Rare Weapon, level 15, budget 43\nRow 5 repeats row 1",
                MustContain = ["record ItemTemplate(string Name, int Level, Rarity Rarity, Slot Slot)", "public int Budget()"],
                MustNotContain = [".Name ==", ".Level ==", "Row 5", "budget 43"],
                Hint = "Two private methods with switch expressions (lesson 1.12.2) can turn the rarity and the slot into decimals, ending with _ => 1.0m. Budget casts Level * multiplier * weight to int. For the repeats, loop i over the rows and j over the rows before it, and print when table[i] == table[j], counting rows from 1.",
                Solution = """
                    ItemTemplate[] table =
                    [
                        new ItemTemplate("Ashwood Staff", 15, Rarity.Rare, Slot.Weapon),
                        new ItemTemplate("Wolfhide Gloves", 8, Rarity.Uncommon, Slot.Hands),
                        new ItemTemplate("Ember Circlet", 20, Rarity.Epic, Slot.Head),
                        new ItemTemplate("Gravewood Charm", 12, Rarity.Common, Slot.Trinket),
                        new ItemTemplate("Ashwood Staff", 15, Rarity.Rare, Slot.Weapon),
                    ];

                    foreach (var item in table)
                    {
                        var (name, level, rarity, slot) = item;
                        Console.WriteLine($"{name}: {rarity} {slot}, level {level}, budget {item.Budget()}");
                    }

                    for (int i = 0; i < table.Length; i++)
                    {
                        for (int j = 0; j < i; j++)
                        {
                            if (table[i] == table[j])
                            {
                                Console.WriteLine($"Row {i + 1} repeats row {j + 1}");
                            }
                        }
                    }

                    record ItemTemplate(string Name, int Level, Rarity Rarity, Slot Slot)
                    {
                        public int Budget() => (int)(Level * RarityMultiplier() * SlotWeight());

                        private decimal RarityMultiplier() => Rarity switch
                        {
                            Rarity.Common => 1.0m,
                            Rarity.Uncommon => 1.35m,
                            Rarity.Rare => 1.8m,
                            Rarity.Epic => 2.4m,
                            _ => 1.0m,
                        };

                        private decimal SlotWeight() => Slot switch
                        {
                            Slot.Weapon => 1.6m,
                            Slot.Chest => 1.2m,
                            Slot.Head => 1.0m,
                            Slot.Hands => 0.8m,
                            Slot.Trinket => 0.6m,
                            _ => 1.0m,
                        };
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Hands,
                        Trinket,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.5.d1",
                Prompt = "The cave bear has 110 health and hits for 15, so this should print `Cave bear: 110 health, hits for 15`. There's no error, but the numbers come out swapped. Both are ints, so the compiler can't tell. Name the arguments so the order can't go wrong.",
                BrokenCode = """
                    var bear = new Foe("Cave bear", 15, 110);
                    Console.WriteLine($"{bear.Name}: {bear.Health} health, hits for {bear.Hit}");

                    record Foe(string Name, int Health, int Hit);
                    """,
                ExpectedOutput = "Cave bear: 110 health, hits for 15",
                Hint = "A positional record's constructor parameters have the same names as its properties, so you can write Health: 110 in the call.",
                Solution = """
                    var bear = new Foe("Cave bear", Health: 110, Hit: 15);
                    Console.WriteLine($"{bear.Name}: {bear.Health} health, hits for {bear.Hit}");

                    record Foe(string Name, int Health, int Hit);
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.5.d2",
                Prompt = "This should print `Grey wolf: 40 health`. The compiler says **CS1061**: 'Foe' does not contain a definition for 'Name' and no accessible extension method 'Name' accepting a first argument of type 'Foe' could be found.",
                BrokenCode = """
                    var wolf = new Foe("Grey wolf", 40);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");

                    record Foe(string name, int health);
                    """,
                ExpectedOutput = "Grey wolf: 40 health",
                Hint = "Each parameter becomes a property with exactly the same name, capitals and all. What did the record call them?",
                Solution = """
                    var wolf = new Foe("Grey wolf", 40);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");

                    record Foe(string Name, int Health);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `record Foe(string Name, int Health);` give you?",
                null,
                ["Init-only properties, a constructor, a Deconstruct method and all the usual record members", "Two private fields and nothing else", "A struct with two public fields", "A class with a constructor but no properties"],
                0,
                "Each parameter becomes a public { get; init; } property, the constructor takes them in order, and Deconstruct unpacks them, on top of equality and ToString."),
            new QuizQuestion(
                "Why are a positional record's parameters written in PascalCase?",
                null,
                ["They become public properties, and properties use PascalCase", "The compiler rejects lower-case parameter names", "Lower-case names would make the properties private", "So they don't clash with local variables"],
                0,
                "Lower case compiles, but the properties would be called name and health, which breaks the naming rules every C# reader expects."),
            new QuizQuestion(
                "In `record Item(string Name, int Price) { public int Price { get; init; } = Math.Max(0, Price); }`, what does `Price` mean inside `Math.Max(0, Price)`?",
                null,
                ["The constructor's parameter: the value passed in", "The property, which is still 0", "A base class's Price", "Nothing: it's an error to use the name twice"],
                0,
                "In initializers the parameter wins. Inside methods and computed properties, the same name means the property."),
            new QuizQuestion(
                "How does a record's primary constructor differ from a class's?",
                null,
                ["A record turns each parameter into a public property; a class doesn't", "Only records can have primary constructors", "A class's parameters are public, a record's are private", "There's no difference"],
                0,
                "A class's primary constructor parameters are only for its own code (lesson 2.3.4). A record publishes them."),
            new QuizQuestion(
                "Which line declares a `Boss` that is also a `Foe(string Name, int Health)`?",
                null,
                ["record Boss(string Name, int Health, int Phases) : Foe(Name, Health);", "class Boss : Foe(string Name, int Health);", "record Boss : Foe(string Name, int Health, int Phases);", "record Boss(Foe Foe, int Phases);"],
                0,
                "The derived record lists all its values, then passes the base's values up after the colon. The last option holds a Foe rather than being one."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.5.c1", "What does a positional record generate?", "A public init-only property per parameter, a constructor taking them in order, a Deconstruct method, and the usual equality, ToString and with support."),
            new RecapCard("2.9.5.c2", "How do you give a positional parameter a default?", "As with any parameter: record Potion(string Name, int Heal = 25); then new Potion(\"Minor Healing\") heals 25."),
            new RecapCard("2.9.5.c3", "How do you check or tidy a positional record's value?", "Declare the property yourself and initialise it from the parameter: public int Health { get; init; } = Math.Max(1, Health);"),
            new RecapCard("2.9.5.c4", "How does one positional record derive from another?", "List all the values, then pass the base's ones up: record Boss(string Name, int Health, int Phases) : Foe(Name, Health);"),
        ],
    };

    private static LessonContent WithExpressions() => new()
    {
        LessonId = "2.9.6",
        Concept = """
            Records are built to be immutable: once a foe's row is made, nothing can change it. But a game is all about change. The wolf takes a hit, a quest moves from Draft to Built, the hero earns gold. Lesson 2.4.6 handled that by hand, with methods like `WithMight` that return a changed copy. A **with expression** writes that copy for you:

            ```
            var wolf = new Foe("Grey wolf", 40, 7);
            var hurt = wolf with { Health = 28 };
            ```

            `hurt` is a new `Foe`, the same as `wolf` in every way except its health. `wolf` itself is untouched. This style is called **non-destructive mutation**: you get the changed version without destroying the original.

            Picture photocopying a character sheet, then writing new numbers in only the boxes you name. The original sheet stays in the folder exactly as it was.

            **The rules:**

            - On the left of `with` goes a record, a record struct (lesson 2.9.7), or any struct. An ordinary class is error **CS8858**.
            - In the braces, list the properties to change, separated by commas, just like an object initializer: `wolf with { Name = "Dire wolf", Health = 96 }`. Anything you don't list keeps its value. `wolf with { }` is a plain copy.
            - The new values can use the original: `hero with { Gold = hero.Gold + 25 }`.
            - Each property you list needs an `init` or `set` accessor you're allowed to use. A get-only or computed property can't be set: **CS0200**.
            - `with` is an expression. It makes a value, and you must store or use it: `hero = hero with { Gold = 50 };`. On a line by itself it's error **CS0201**.
            - The copy has the same type as the object it was made from, even when the variable's type is a base record. A `Boss` held in a `Foe` variable copies as a `Boss`, with its extra properties intact.

            **Shallow, not deep.** `with` copies each property's value. For a number or a string, that gives the copy its own value. For an array or an object, it copies the reference (lesson 2.9.1), so the copy shares the very same array. To give the copy an array of its own, list it with a new one: `ayla with { Bag = [.. ayla.Bag] }`.

            **Constructors don't run.** `with` copies the fields straight across, then runs the `init` accessors of the properties you listed. So a check in a constructor, or in a property's initializer, is skipped. A check inside an `init` accessor that uses `field` (lesson 2.2.5) runs every time, because `with` has to go through it.

            **Errors to know:**

            - **CS8858**: The receiver type 'Hero' is not a valid record type and is not a struct type.
            - **CS0201**: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement.
            - **CS0200**: Property or indexer 'Foe.IsDangerous' cannot be assigned to -- it is read only.
            """,
        UnderTheHood = """
            **What `with` compiles to, for a record class.** Every record class gets a hidden **clone method**, named `<Clone>$` so you can't call it yourself. It runs the record's protected **copy constructor**, `Foe(Foe original)`, which copies every field from the original into a new object. Then `with` calls the `init` accessor of each property you listed, in the order you wrote them, on the new object. That object is the result.

            **Why init accessors are allowed.** An `init` accessor may only run while an object is being created (lesson 2.2.4). The compiler counts the `with` expression as part of creating the copy, so it may call them. Once the expression has finished, nothing can.

            **Why the copy keeps its type.** The clone method is virtual, and every derived record overrides it to make its own kind. So `foe with { Health = 150 }` on a variable of type `Foe` that holds a `Boss` asks the boss to clone itself, and the result is a `Boss`. You can only list properties that the variable's type has, though: through a `Foe` variable, `Phases` isn't visible.

            **Your own copy constructor.** You may write the copy constructor yourself, as `protected Party(Party original) { ... }`, and the clone method uses yours. That's one way to make `with` copy an array deeply, so every copy gets its own.

            **Structs need no clone.** Copying a struct is just copying its bytes (lesson 2.9.2). So for a struct or record struct, `start with { Y = 4 }` copies the value into a hidden temporary variable, sets `Y` on the temporary, and the temporary is the result. That's why `with` works on any struct, readonly or not.

            **The cost.** For a record class, every `with` makes a new object on the heap, just like `new`. That's cheap for the occasional quest update or combat-log entry. For a struct there's nothing to allocate at all.
            """,
        Examples =
        [
            new WorkedExample(
                "A quest row moves on",
                """
                var idea = new QuestRow("Z04-Q012", "Wolves at the Mill", "Idea");
                var draft = idea with { Status = "Draft" };
                var built = draft with { Title = "The Mill Wolves", Status = "Built" };

                Console.WriteLine(idea);
                Console.WriteLine(draft);
                Console.WriteLine(built);
                Console.WriteLine($"Same quest: {idea.Id == built.Id}, same row: {idea == built}");

                record QuestRow(string Id, string Title, string Status);
                """,
                """
                It prints:

                ```
                QuestRow { Id = Z04-Q012, Title = Wolves at the Mill, Status = Idea }
                QuestRow { Id = Z04-Q012, Title = Wolves at the Mill, Status = Draft }
                QuestRow { Id = Z04-Q012, Title = The Mill Wolves, Status = Built }
                Same quest: True, same row: False
                ```

                - `idea with { Status = "Draft" }` copies the row and changes one property. The id and title come along unchanged.
                - `draft with { Title = ..., Status = ... }` changes two at once, separated by a comma.
                - All three rows still exist, each exactly as it was made. That's a free history of the quest's design.
                - The ids match, but the rows don't: record equality (lesson 2.9.4) compares every property.

                Try adding `idea.Status = "Draft";`. It's CS8852: positional record properties are init-only, so `with` is the way to get a changed row.
                """),
            new WorkedExample(
                "Shallow copies share arrays",
                """
                var ayla = new Hero("Ayla", ["rope", "torch"]);
                var bram = ayla with { Name = "Bram" };
                bram.Bag[1] = "lantern";

                Console.WriteLine($"{ayla.Name}: {string.Join(", ", ayla.Bag)}");
                Console.WriteLine($"{bram.Name}: {string.Join(", ", bram.Bag)}");

                var cara = ayla with { Name = "Cara", Bag = [.. ayla.Bag] };
                cara.Bag[0] = "map";

                Console.WriteLine($"{ayla.Name}: {string.Join(", ", ayla.Bag)}");
                Console.WriteLine($"{cara.Name}: {string.Join(", ", cara.Bag)}");

                record Hero(string Name, string[] Bag);
                """,
                """
                It prints `Ayla: rope, lantern`, `Bram: rope, lantern`, `Ayla: rope, lantern` and `Cara: map, lantern`.

                - `ayla with { Name = "Bram" }` copies the reference to Ayla's bag, not the bag. There's one array, so Bram's lantern lands in Ayla's bag too.
                - The record itself can't change, but the array it points at can. Immutable on the outside isn't immutable all the way down (lesson 2.4.6).
                - `Bag = [.. ayla.Bag]` gives Cara a new array with the same items (lesson 1.15.1), so her map stays hers.

                Try printing `ayla == bram` before the lantern line. It's `False`, because their names differ, even though they share a bag.
                """),
            new WorkedExample(
                "Which checks run",
                """
                var wolf = new Foe("Grey wolf", -5);
                var cursed = wolf with { Health = -5 };
                Console.WriteLine($"Foe made: {wolf.Health}, copied: {cursed.Health}");

                var quiver = new Quiver { Arrows = 30 };
                var overfilled = quiver with { Arrows = 50 };
                Console.WriteLine($"Quiver made: {quiver.Arrows}, copied: {overfilled.Arrows}");

                record Foe(string Name, int Health)
                {
                    public int Health { get; init; } = Math.Max(0, Health);
                }

                record Quiver
                {
                    public int Arrows { get; init => field = Math.Clamp(value, 0, 20); }
                }
                """,
                """
                It prints `Foe made: 0, copied: -5` and `Quiver made: 20, copied: 20`.

                - `Foe` checks its health in the property's initializer (lesson 2.9.5), which runs as part of the constructor. `new Foe("Grey wolf", -5)` is caught, but `with` never runs the constructor, so the copy keeps -5.
                - `Quiver` checks in its `init` accessor. The object initializer goes through it, and so does `with`, so both quivers hold 20 arrows, the most it can carry.

                When a rule must always hold, put it where `with` can't avoid it: in the `init` accessor.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var potion = new Potion("Minor healing", 25);
                var strong = potion with { Healing = 50 };
                Console.WriteLine(potion.Healing);

                record Potion(string Name, int Healing);
                """,
                "What does this print?",
                ["25", "50", "Error CS8852: Healing is init-only", "75"],
                0,
                "with makes a new potion and sets Healing on the copy. The original potion is never changed."),
            new PredictQuestion(
                """
                Foe foe = new Boss("Hollow King", 300, 3);
                var weakened = foe with { Health = 150 };
                Console.WriteLine(weakened);

                record Foe(string Name, int Health);
                record Boss(string Name, int Health, int Phases) : Foe(Name, Health);
                """,
                "What does this print?",
                ["Boss { Name = Hollow King, Health = 150, Phases = 3 }", "Foe { Name = Hollow King, Health = 150 }", "Boss { Name = Hollow King, Health = 300, Phases = 3 }", "Error: with can't copy a Boss through a Foe variable"],
                0,
                "The clone method is virtual, so the boss copies itself as a Boss, phases and all. Only Health is changed."),
            new PredictQuestion(
                """
                var camp = new Spot { X = 3, Y = 4 };
                var river = camp with { X = 9 };
                Console.WriteLine($"{camp.X} {river.X} {river.Y}");

                struct Spot
                {
                    public int X { get; set; }
                    public int Y { get; set; }
                }
                """,
                "What does this print?",
                ["3 9 4", "9 9 4", "3 9 0", "Error: with only works on records"],
                0,
                "with works on any struct. river is a copy of camp with X changed, so camp keeps 3 and river keeps the Y of 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.6.e1",
                Tier = ExerciseTier.Core,
                Title = "A wounded copy",
                Prompt = "Make `hurt` a copy of `wolf` with its health set to 28, using a `with` expression. It should print `Grey wolf: 40` and `Grey wolf: 28`.",
                StarterCode = """
                    var wolf = new Foe("Grey wolf", 40, 7);
                    // Make hurt: a copy of wolf with 28 health.

                    Console.WriteLine($"{wolf.Name}: {wolf.Health}");
                    Console.WriteLine($"{hurt.Name}: {hurt.Health}");

                    record Foe(string Name, int Health, int Hit);
                    """,
                ExpectedOutput = "Grey wolf: 40\nGrey wolf: 28",
                MustContain = ["wolf with { Health = 28 }"],
                MustNotContain = ["new Foe(\"Grey wolf\", 28"],
                Hint = "Write the record, then with, then braces holding the one property to change: var hurt = wolf with { ... };",
                Solution = """
                    var wolf = new Foe("Grey wolf", 40, 7);
                    var hurt = wolf with { Health = 28 };

                    Console.WriteLine($"{wolf.Name}: {wolf.Health}");
                    Console.WriteLine($"{hurt.Name}: {hurt.Health}");

                    record Foe(string Name, int Health, int Hit);
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Keep what with makes",
                Prompt = "Ayla's quest pays 25 gold, so this should print `Ayla: level 12, 55 gold`. The compiler says **CS0201**: Only assignment, call, increment, decrement, await, and new object expressions can be used as a statement. Store the copy back in `hero`.",
                StarterCode = """
                    var hero = new Hero("Ayla", 12, 30);
                    hero with { Gold = hero.Gold + 25 };
                    Console.WriteLine($"{hero.Name}: level {hero.Level}, {hero.Gold} gold");

                    record Hero(string Name, int Level, int Gold);
                    """,
                ExpectedOutput = "Ayla: level 12, 55 gold",
                MustContain = ["hero = hero with { Gold = hero.Gold + 25 };"],
                Hint = "with makes a new hero and hands it back, like a method's return value. Nothing happens to it unless you assign it somewhere.",
                Solution = """
                    var hero = new Hero("Ayla", 12, 30);
                    hero = hero with { Gold = hero.Gold + 25 };
                    Console.WriteLine($"{hero.Name}: level {hero.Level}, {hero.Gold} gold");

                    record Hero(string Name, int Level, int Gold);
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e3",
                Tier = ExerciseTier.Core,
                Title = "The elite variant",
                Prompt = """
                    Every foe has an elite variant, with `elite` after its name, double the health and 4 more hit. Make `elite` from `wolf` with one `with` expression that sets all three, using `wolf.Health * 2` and `wolf.Hit + 4`. It should print:

                    ```
                    Foe { Name = Grey wolf, Health = 40, Hit = 7 }
                    Foe { Name = Grey wolf elite, Health = 80, Hit = 11 }
                    ```
                    """,
                StarterCode = """
                    var wolf = new Foe("Grey wolf", 40, 7);
                    var elite = wolf;

                    Console.WriteLine(wolf);
                    Console.WriteLine(elite);

                    record Foe(string Name, int Health, int Hit);
                    """,
                ExpectedOutput = "Foe { Name = Grey wolf, Health = 40, Hit = 7 }\nFoe { Name = Grey wolf elite, Health = 80, Hit = 11 }",
                MustContain = ["wolf with {", "wolf.Health * 2", "wolf.Hit + 4"],
                MustNotContain = ["80", "11"],
                Hint = "List all three properties inside one pair of braces, with commas between them. The name can be built with + or interpolation from wolf.Name.",
                Solution = """
                    var wolf = new Foe("Grey wolf", 40, 7);
                    var elite = wolf with { Name = wolf.Name + " elite", Health = wolf.Health * 2, Hit = wolf.Hit + 4 };

                    Console.WriteLine(wolf);
                    Console.WriteLine(elite);

                    record Foe(string Name, int Health, int Hit);
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e4",
                Tier = ExerciseTier.Core,
                Title = "with on a struct",
                Prompt = "A blessing adds 5 might for the next fight. `Stats` is a readonly struct (lesson 2.9.3), so `buffed.Might += 5;` is **CS8852**: Init-only property or indexer 'Stats.Might' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor. Make `buffed` with `stats with { Might = stats.Might + 5 }` instead. It should print `Might 12 -> 17` and `Vigour 9 -> 9`.",
                StarterCode = """
                    var stats = new Stats { Might = 12, Vigour = 9 };
                    var buffed = stats;
                    buffed.Might += 5;

                    Console.WriteLine($"Might {stats.Might} -> {buffed.Might}");
                    Console.WriteLine($"Vigour {stats.Vigour} -> {buffed.Vigour}");

                    readonly struct Stats
                    {
                        public int Might { get; init; }
                        public int Vigour { get; init; }
                    }
                    """,
                ExpectedOutput = "Might 12 -> 17\nVigour 9 -> 9",
                MustContain = ["stats with { Might = stats.Might + 5 }"],
                MustNotContain = ["+= 5"],
                Hint = "with isn't only for records. On any struct it copies the value and then sets the properties you list.",
                Solution = """
                    var stats = new Stats { Might = 12, Vigour = 9 };
                    var buffed = stats with { Might = stats.Might + 5 };

                    Console.WriteLine($"Might {stats.Might} -> {buffed.Might}");
                    Console.WriteLine($"Vigour {stats.Vigour} -> {buffed.Vigour}");

                    readonly struct Stats
                    {
                        public int Might { get; init; }
                        public int Vigour { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A roster of their own",
                Prompt = """
                    Wren leads a scouting party, and Tamsin takes Wren's place among the companions. The main party shouldn't change, but it does, because `with` copied the reference to the same array. Give the scouting party its own array, with `Companions = [.. party.Companions]` in the same `with`. It should print:

                    ```
                    Main party: Ayla with Bram and Wren
                    Scouts: Wren with Bram and Tamsin
                    ```
                    """,
                StarterCode = """
                    var party = new Party("Ayla", ["Bram", "Wren"]);
                    var scouting = party with { Leader = "Wren" };
                    scouting.Companions[1] = "Tamsin";

                    Console.WriteLine($"Main party: {party.Leader} with {string.Join(" and ", party.Companions)}");
                    Console.WriteLine($"Scouts: {scouting.Leader} with {string.Join(" and ", scouting.Companions)}");

                    record Party(string Leader, string[] Companions);
                    """,
                ExpectedOutput = "Main party: Ayla with Bram and Wren\nScouts: Wren with Bram and Tamsin",
                MustContain = ["Companions = [.. party.Companions]"],
                Hint = "with makes a shallow copy. Listing Companions with a new array, spread from the old one, gives the copy its own array to change.",
                Solution = """
                    var party = new Party("Ayla", ["Bram", "Wren"]);
                    var scouting = party with { Leader = "Wren", Companions = [.. party.Companions] };
                    scouting.Companions[1] = "Tamsin";

                    Console.WriteLine($"Main party: {party.Leader} with {string.Join(" and ", party.Companions)}");
                    Console.WriteLine($"Scouts: {scouting.Leader} with {string.Join(" and ", scouting.Companions)}");

                    record Party(string Leader, string[] Companions);
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A combat log of snapshots",
                Prompt = """
                    The log should keep the wolf as it was after every hit. Inside the loop, store a copy of the last entry with the hit taken off its health: `log[i] with { ... }`. Because every entry is a separate record, none of them changes afterwards. It should print:

                    ```
                    Grey wolf: 40
                    Grey wolf: 28
                    Grey wolf: 19
                    Grey wolf: 4
                    The first entry is still the wolf we met: True
                    ```
                    """,
                StarterCode = """
                    int[] hits = [12, 9, 15];
                    var wolf = new Foe("Grey wolf", 40);

                    var log = new Foe[hits.Length + 1];
                    log[0] = wolf;
                    for (int i = 0; i < hits.Length; i++)
                    {
                        // Store a copy of the last entry, with the hit taken off its health.
                        log[i + 1] = log[i];
                    }

                    foreach (var entry in log)
                    {
                        Console.WriteLine($"{entry.Name}: {entry.Health}");
                    }
                    Console.WriteLine($"The first entry is still the wolf we met: {log[0] == wolf}");

                    record Foe(string Name, int Health);
                    """,
                ExpectedOutput = "Grey wolf: 40\nGrey wolf: 28\nGrey wolf: 19\nGrey wolf: 4\nThe first entry is still the wolf we met: True",
                MustContain = ["log[i] with {"],
                MustNotContain = ["28", "19"],
                Hint = "The new health is log[i].Health - hits[i]. Put that inside the braces after log[i] with.",
                Solution = """
                    int[] hits = [12, 9, 15];
                    var wolf = new Foe("Grey wolf", 40);

                    var log = new Foe[hits.Length + 1];
                    log[0] = wolf;
                    for (int i = 0; i < hits.Length; i++)
                    {
                        log[i + 1] = log[i] with { Health = log[i].Health - hits[i] };
                    }

                    foreach (var entry in log)
                    {
                        Console.WriteLine($"{entry.Name}: {entry.Health}");
                    }
                    Console.WriteLine($"The first entry is still the wolf we met: {log[0] == wolf}");

                    record Foe(string Name, int Health);
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Weaken, and stay a boss",
                Prompt = """
                    `Weaken` halves a foe's health, but the boss comes back as a plain `Foe` and loses its phases, because `new Foe(...)` always makes a `Foe`. Rewrite `Weaken` as `foe with { Health = foe.Health / 2 }`, which keeps each foe's real type. It should print:

                    ```
                    Foe { Name = Grey wolf, Health = 20 }
                    Boss { Name = Hollow King, Health = 150, Phases = 3 }
                    ```
                    """,
                StarterCode = """
                    Foe[] foes = [new Foe("Grey wolf", 40), new Boss("Hollow King", 300, 3)];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine(Weaken(foe));
                    }

                    Foe Weaken(Foe foe) => new Foe(foe.Name, foe.Health / 2);

                    record Foe(string Name, int Health);

                    record Boss(string Name, int Health, int Phases) : Foe(Name, Health);
                    """,
                ExpectedOutput = "Foe { Name = Grey wolf, Health = 20 }\nBoss { Name = Hollow King, Health = 150, Phases = 3 }",
                MustContain = ["foe with { Health = foe.Health / 2 }"],
                MustNotContain = ["new Foe(foe."],
                Hint = "with asks the object itself to make the copy, through a virtual clone method, so a boss copies as a boss.",
                Solution = """
                    Foe[] foes = [new Foe("Grey wolf", 40), new Boss("Hollow King", 300, 3)];
                    foreach (var foe in foes)
                    {
                        Console.WriteLine(Weaken(foe));
                    }

                    Foe Weaken(Foe foe) => foe with { Health = foe.Health / 2 };

                    record Foe(string Name, int Health);

                    record Boss(string Name, int Health, int Phases) : Foe(Name, Health);
                    """,
            },
            new Exercise
            {
                Id = "2.9.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A row in the quest table",
                Prompt = """
                    Every row in Emberfall's quest table has a status, Idea, Draft, Built, Tested or Locked, and a revision number that goes up with every change. Write the two methods, each returning a changed copy made with `with`:

                    - `QuestRow Advance(QuestRow row)` moves the row one status on and adds 1 to its revision.
                    - `QuestRow Rename(QuestRow row, string title)` sets the title and adds 1 to the revision.

                    A Locked row refuses both: return it unchanged. `Next` is there to help. It should print:

                    ```
                    QuestRow { Id = Z04-Q012, Title = Wolves at the Mill, Status = Idea, Revision = 1 }
                    QuestRow { Id = Z04-Q012, Title = Wolves at the Mill, Status = Draft, Revision = 2 }
                    QuestRow { Id = Z04-Q012, Title = The Mill Wolves, Status = Draft, Revision = 3 }
                    QuestRow { Id = Z04-Q012, Title = The Mill Wolves, Status = Locked, Revision = 6 }
                    Locked rows refuse changes: True
                    ```
                    """,
                StarterCode = """
                    var idea = new QuestRow("Z04-Q012", "Wolves at the Mill", Status.Idea, 1);
                    var draft = Advance(idea);
                    var renamed = Rename(draft, "The Mill Wolves");
                    var locked = Advance(Advance(Advance(renamed)));

                    Console.WriteLine(idea);
                    Console.WriteLine(draft);
                    Console.WriteLine(renamed);
                    Console.WriteLine(locked);
                    Console.WriteLine($"Locked rows refuse changes: {Rename(locked, "Wolf Trouble") == locked && Advance(locked) == locked}");

                    QuestRow Advance(QuestRow row)
                    {
                        // Return a copy one status on, one revision higher. Locked rows don't change.
                        return row;
                    }

                    QuestRow Rename(QuestRow row, string title)
                    {
                        // Return a copy with the new title, one revision higher. Locked rows don't change.
                        return row;
                    }

                    Status Next(Status status) => status switch
                    {
                        Status.Idea => Status.Draft,
                        Status.Draft => Status.Built,
                        Status.Built => Status.Tested,
                        _ => Status.Locked,
                    };

                    record QuestRow(string Id, string Title, Status Status, int Revision);

                    enum Status
                    {
                        Idea,
                        Draft,
                        Built,
                        Tested,
                        Locked,
                    }
                    """,
                ExpectedOutput = "QuestRow { Id = Z04-Q012, Title = Wolves at the Mill, Status = Idea, Revision = 1 }\nQuestRow { Id = Z04-Q012, Title = Wolves at the Mill, Status = Draft, Revision = 2 }\nQuestRow { Id = Z04-Q012, Title = The Mill Wolves, Status = Draft, Revision = 3 }\nQuestRow { Id = Z04-Q012, Title = The Mill Wolves, Status = Locked, Revision = 6 }\nLocked rows refuse changes: True",
                MustContain = ["row with {"],
                Hint = "Start each method with if (row.Status == Status.Locked) return row; Then return row with { Status = Next(row.Status), Revision = row.Revision + 1 } for Advance, and the same idea with Title for Rename.",
                Solution = """
                    var idea = new QuestRow("Z04-Q012", "Wolves at the Mill", Status.Idea, 1);
                    var draft = Advance(idea);
                    var renamed = Rename(draft, "The Mill Wolves");
                    var locked = Advance(Advance(Advance(renamed)));

                    Console.WriteLine(idea);
                    Console.WriteLine(draft);
                    Console.WriteLine(renamed);
                    Console.WriteLine(locked);
                    Console.WriteLine($"Locked rows refuse changes: {Rename(locked, "Wolf Trouble") == locked && Advance(locked) == locked}");

                    QuestRow Advance(QuestRow row)
                    {
                        if (row.Status == Status.Locked)
                        {
                            return row;
                        }
                        return row with { Status = Next(row.Status), Revision = row.Revision + 1 };
                    }

                    QuestRow Rename(QuestRow row, string title)
                    {
                        if (row.Status == Status.Locked)
                        {
                            return row;
                        }
                        return row with { Title = title, Revision = row.Revision + 1 };
                    }

                    Status Next(Status status) => status switch
                    {
                        Status.Idea => Status.Draft,
                        Status.Draft => Status.Built,
                        Status.Built => Status.Tested,
                        _ => Status.Locked,
                    };

                    record QuestRow(string Id, string Title, Status Status, int Revision);

                    enum Status
                    {
                        Idea,
                        Draft,
                        Built,
                        Tested,
                        Locked,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.6.d1",
                Prompt = "Ayla's purse should grow in a copy, so this prints `Ayla: 40 -> 65`. The compiler says **CS8858**: The receiver type 'Hero' is not a valid record type and is not a struct type.",
                BrokenCode = """
                    var ayla = new Hero { Name = "Ayla", Gold = 40 };
                    var richer = ayla with { Gold = 65 };
                    Console.WriteLine($"{ayla.Name}: {ayla.Gold} -> {richer.Gold}");

                    class Hero
                    {
                        public string Name { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
                ExpectedOutput = "Ayla: 40 -> 65",
                Hint = "An ordinary class has no clone method, so with can't copy it. One word in the declaration gives it one.",
                Solution = """
                    var ayla = new Hero { Name = "Ayla", Gold = 40 };
                    var richer = ayla with { Gold = 65 };
                    Console.WriteLine($"{ayla.Name}: {ayla.Gold} -> {richer.Gold}");

                    record Hero
                    {
                        public string Name { get; init; } = "";
                        public int Gold { get; init; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.6.d2",
                Prompt = "A foe's health should never drop below zero, so this should print `Grey wolf: 0 health`. It prints `Grey wolf: -15 health`. The check is in the constructor, and `with` never runs a constructor. Move the check into `Health`'s `init` accessor, using `field` (lesson 2.2.5).",
                BrokenCode = """
                    var wolf = new Foe("Grey wolf", 40);
                    var afterHit = wolf with { Health = wolf.Health - 55 };
                    Console.WriteLine($"{afterHit.Name}: {afterHit.Health} health");

                    record Foe
                    {
                        public Foe(string name, int health)
                        {
                            Name = name;
                            Health = Math.Max(0, health);
                        }

                        public string Name { get; init; }
                        public int Health { get; init; }
                    }
                    """,
                ExpectedOutput = "Grey wolf: 0 health",
                Hint = "with copies the fields, then calls the init accessor of each property you list. A rule inside init => field = ... runs for the constructor and for with alike.",
                Solution = """
                    var wolf = new Foe("Grey wolf", 40);
                    var afterHit = wolf with { Health = wolf.Health - 55 };
                    Console.WriteLine($"{afterHit.Name}: {afterHit.Health} health");

                    record Foe
                    {
                        public Foe(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }

                        public string Name { get; init; }
                        public int Health { get; init => field = Math.Max(0, value); }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does `var richer = hero with { Gold = 90 };` do?",
                null,
                ["Makes a copy of hero with Gold set to 90, and leaves hero unchanged", "Sets hero's Gold to 90", "Makes richer a second name for hero, then sets Gold", "Makes a new hero with Gold set and every other property at its default"],
                0,
                "with is non-destructive: the original stays as it was, and every property you don't list is copied across."),
            new QuizQuestion(
                "Which of these can't go on the left of `with`?",
                null,
                ["An ordinary class", "A record", "A record struct", "A plain struct"],
                0,
                "An ordinary class has no clone method, so it's error CS8858. Records have one, and any struct can be copied."),
            new QuizQuestion(
                "A record has a `string[] Bag`. After `var b = a with { Name = \"Bram\" };`, what happens when you set `b.Bag[0]`?",
                null,
                ["a's bag changes too, because the copy shares the same array", "Only b's bag changes, because with makes a deep copy", "Error: arrays in records can't be changed", "with refuses to copy records that hold arrays"],
                0,
                "with is a shallow copy: it copies the reference to the array, not the array. List Bag = [.. a.Bag] to give the copy its own."),
            new QuizQuestion(
                "Does `with` run the record's constructor?",
                null,
                ["No: it copies the fields, then runs the init accessors of the properties you list", "Yes, with the new values", "Yes, with the old values", "Only for positional records"],
                0,
                "So a check written only in a constructor is skipped. A check in an init accessor runs."),
            new QuizQuestion(
                "Why is `wolf with { Health = 10 };` on a line by itself an error?",
                null,
                ["It makes a new value and throws it away (CS0201); store it, as in wolf = wolf with { Health = 10 };", "with needs parentheses around it", "Health is init-only, so with can't set it", "with can only be used inside a method"],
                0,
                "A with expression changes nothing by itself. Its whole point is the copy it hands back."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.6.c1", "What does a with expression do?", "It makes a copy of a record or struct with the properties you list set to new values. The original is unchanged."),
            new RecapCard("2.9.6.c2", "What can you use with on?", "Records, record structs and any struct. An ordinary class is error CS8858."),
            new RecapCard("2.9.6.c3", "Is a with copy deep or shallow?", "Shallow: an array or object inside is shared by both copies. Give the copy its own, as in Bag = [.. a.Bag]."),
            new RecapCard("2.9.6.c4", "Which checks run during a with expression?", "Only the init or set accessors of the properties you list. Constructors and property initializers are skipped."),
        ],
    };

    private static LessonContent RecordStructs() => new()
    {
        LessonId = "2.9.7",
        Concept = """
            Lesson 2.9.2 left two chores undone. `hero == shrine` wouldn't compile for a struct (**CS0019**), and printing one needed a hand-written `ToString`. Records do both for classes. A **record struct** does them for value types:

            ```
            readonly record struct GridPos(int X, int Y);
            ```

            That one line is a value type with properties `X` and `Y`, a constructor, `Deconstruct`, a `ToString` that prints `GridPos { X = 4, Y = 2 }`, and `Equals`, `GetHashCode`, `==` and `!=` that compare values. Copying it copies the whole value, as with any struct.

            Think of tokens stamped at a mint. Each token is its own object in your hand, and handing one over gives the other person their own. Two tokens stamped with the same mark are worth exactly the same, and anyone can read the mark.

            **Three spellings:**

            - `record`, or `record class`: a reference type (lessons 2.9.4 to 2.9.6). `record class` came with C# 10 to make the kind explicit; it means exactly the same as `record`.
            - `record struct`: a value type.
            - `readonly record struct`: a value type that never changes.

            **The big difference: positional record struct properties can change.** In a positional record class, each property is `{ get; init; }`. In a positional `record struct`, each is `{ get; set; }`, so `pos.X = 5;` compiles, and every copy trap of lesson 2.9.2 comes back. Add `readonly`, and they become `{ get; init; }`: assigning one later is **CS8852**, and `with` (lesson 2.9.6) is how you make changed copies. That's why `readonly record struct` is the usual choice.

            **What carries over from records:**

            - `with` expressions, `Deconstruct`, the generated `ToString`, and value equality.
            - A body with methods and computed properties, and your own `ToString` override if you prefer a shorter one.
            - Implementing interfaces.
            - Nominal record structs too, with properties written in braces instead of a parameter list.

            **What doesn't: inheritance.** A record struct is a struct: it can't derive from anything, and nothing can derive from it. `record struct EliteSpot : Spot` is **CS0527**, as for any struct.

            **Defaults are still zeros.** `new GridPos()` and `default` are allowed even with a parameter list. They give every field zero, without running anything, exactly as for the plain structs of lesson 2.9.2.

            **When to use one.** Small values that are one idea and that you'll compare or print: positions, coins, damage ranges, a block of three or four stats. Data with more fields, or anything in an inheritance family, belongs in a record class. Lesson 2.9.11 puts the whole choice together.

            **Errors to know:**

            - **CS8852**: Init-only property or indexer 'GridPos.X' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.
            - **CS1612**: Cannot modify the return value of 'Hero.Position' because it is not a variable, when a mutable record struct sits in a property.
            - **CS0527**: Type 'Spot' in interface list is not an interface, when a record struct tries to inherit.
            """,
        UnderTheHood = """
            **What it compiles to.** A record struct becomes an ordinary struct, sealed and deriving from `System.ValueType` like every struct, with the generated members added: a backing field and property for each parameter, the constructor, `Deconstruct`, `ToString` and a private `PrintMembers` (private, because nothing can derive from it), `Equals(object)`, `Equals(GridPos)`, `GetHashCode`, `==` and `!=`. It also implements `IEquatable<GridPos>` (lesson 2.8.8). The runtime has no idea it was ever a record.

            **Faster equality.** A plain struct inherits `Equals` from `ValueType`. That version has to work for every struct ever written, so it takes its argument as an `object`. Turning a struct into an `object` copies it into a new object on the heap, which is called boxing (lesson 2.9.10), and then it may have to inspect the fields while the program runs. The generated `Equals(GridPos)` is written for this one struct: it compares `X` with `X` and `Y` with `Y`, directly. No boxes and no searching, so it's much faster, which matters when a game compares positions thousands of times a frame.

            **No clone method.** A record class needs a hidden clone method for `with`. A record struct doesn't: copying it is copying its bytes, so `with` makes a copy and sets the properties you list on it.

            **readonly record struct.** It's marked exactly like a readonly struct (lesson 2.9.3): every field is readonly, so the compiler never needs a defensive copy, and a method that tried to change it wouldn't compile.

            **The hash code trap.** `GetHashCode` is worked out from the fields. In a mutable record struct, change a field and the hash code changes too. A dictionary (unit 3.2) files each key under its hash code when it's added, so a key that changes afterwards can't be found again. Another reason to make record structs readonly.

            **Size.** `GridPos` is two ints, 8 bytes, the same as the hand-written struct. The generated members are code, shared by every value; they add nothing to each value's size.
            """,
        Examples =
        [
            new WorkedExample(
                "A position that compares itself",
                """
                var hero = new GridPos(4, 2);
                var shrine = new GridPos(4, 2);
                var well = new GridPos(1, 6);

                Console.WriteLine(hero);
                Console.WriteLine($"At the shrine: {hero == shrine}");
                Console.WriteLine($"At the well: {hero == well}");

                var (x, y) = well;
                Console.WriteLine($"The well is at column {x}, row {y}");

                readonly record struct GridPos(int X, int Y);
                """,
                """
                It prints `GridPos { X = 4, Y = 2 }`, `At the shrine: True`, `At the well: False` and `The well is at column 1, row 6`.

                - One line declares the whole type. Compare it with the dozen lines of `Position` in lesson 2.9.2.
                - `ToString` is generated, in the same format as a record class.
                - `==` compares the values, so two separate positions at the same square are equal. On a plain struct this line was CS0019.
                - `Deconstruct` is generated too, so the well unpacks into `x` and `y`.

                Try deleting `readonly`. Everything still works, but now `hero.X = 9;` would compile too.
                """),
            new WorkedExample(
                "Mutable and readonly side by side",
                """
                var a = new MutablePos(1, 1);
                var b = a;
                b.X = 9;
                Console.WriteLine($"a {a}, b {b}");

                var start = new Pos(1, 1);
                var moved = start with { X = 9 };
                Console.WriteLine($"start {start}, moved {moved}");

                record struct MutablePos(int X, int Y);

                readonly record struct Pos(int X, int Y);
                """,
                """
                It prints `a MutablePos { X = 1, Y = 1 }, b MutablePos { X = 9, Y = 1 }`, then `start Pos { X = 1, Y = 1 }, moved Pos { X = 9, Y = 1 }`.

                - `MutablePos` is a plain `record struct`, so its properties have `set`. `b.X = 9;` is allowed, and it changes only `b`, because `b` is a copy.
                - `Pos` is a `readonly record struct`. `start.X = 9;` would be CS8852, so `with` makes the moved copy instead.

                Both behave correctly here. The difference is what they let you write by mistake: with `MutablePos`, the vanishing changes of lesson 2.9.2 are back on the table.
                """),
            new WorkedExample(
                "Coins with a body",
                """
                var purse = new Coins(3, 40);
                var price = new Coins(1, 75);
                var left = purse.Minus(price);

                Console.WriteLine($"Paid {price}, {left} left");
                Console.WriteLine(left == new Coins(1, 65));

                readonly record struct Coins(int Gold, int Silver)
                {
                    public int TotalSilver => Gold * 100 + Silver;

                    public Coins Minus(Coins price)
                    {
                        int remaining = TotalSilver - price.TotalSilver;
                        return new(remaining / 100, remaining % 100);
                    }

                    public override string ToString() => $"{Gold}g {Silver}s";
                }
                """,
                """
                It prints `Paid 1g 75s, 1g 65s left`, then `True`.

                - The parameter list makes `Gold` and `Silver`. The body adds a computed property, a method and a shorter `ToString`, just as in a record class.
                - `Minus` works in silver: 340 take away 175 is 165, which is 1 gold and 65 silver.
                - Your own `ToString` replaces the generated one. Equality is still generated, so `left == new Coins(1, 65)` compares both fields.

                Try `new Coins(0, 165) == new Coins(1, 65)`. It's `False`: equality compares the fields as they are, and this constructor doesn't tidy silver into gold the way lesson 2.9.3's did.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Spot(2, 3);
                var b = a;
                b.X = 7;
                Console.WriteLine(a.X);

                record struct Spot(int X, int Y);
                """,
                "What does this print?",
                ["2", "7", "Error CS8852: X is init-only", "0"],
                0,
                "A positional record struct's properties have set, so b.X = 7 compiles. b is a copy, because a record struct is a value type, so a keeps 2."),
            new PredictQuestion(
                """
                var a = new Spot(2, 3);
                a.X = 7;
                Console.WriteLine(a);

                readonly record struct Spot(int X, int Y);
                """,
                "What happens?",
                ["Error CS8852: X is init-only", "It prints Spot { X = 7, Y = 3 }", "It prints Spot { X = 2, Y = 3 }", "It prints (7, 3)"],
                0,
                "In a readonly record struct the properties are { get; init; }. Use a = a with { X = 7 }; instead."),
            new PredictQuestion(
                """
                var a = new Spot(1, 2);
                var b = new Spot(1, 2);
                Console.WriteLine(a == b);
                Console.WriteLine(new Spot());

                readonly record struct Spot(int X, int Y);
                """,
                "What does this print?",
                ["True, then Spot { X = 0, Y = 0 }", "False, then Spot { X = 0, Y = 0 }", "True, then an error: Spot has no constructor without parameters", "Error CS0019: == isn't defined for structs"],
                0,
                "== is generated and compares values. new Spot() on any struct gives the all-zero default, even when there's a parameter list."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.7.e1",
                Tier = ExerciseTier.Core,
                Title = "One line instead of twelve",
                Prompt = "The compiler says **CS0019**: Operator '==' cannot be applied to operands of type 'GridPos' and 'GridPos'. Replace the whole struct with one line, `readonly record struct GridPos(int X, int Y);`. It should print `GridPos { X = 4, Y = 2 }` and `Reached the shrine: True`.",
                StarterCode = """
                    var hero = new GridPos(4, 2);
                    var shrine = new GridPos(4, 2);
                    Console.WriteLine(hero);
                    Console.WriteLine($"Reached the shrine: {hero == shrine}");

                    struct GridPos
                    {
                        public int X { get; }
                        public int Y { get; }

                        public GridPos(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }
                    }
                    """,
                ExpectedOutput = "GridPos { X = 4, Y = 2 }\nReached the shrine: True",
                MustContain = ["readonly record struct GridPos(int X, int Y);"],
                Hint = "The parameter list gives you the properties and the constructor. The record part gives you == and ToString.",
                Solution = """
                    var hero = new GridPos(4, 2);
                    var shrine = new GridPos(4, 2);
                    Console.WriteLine(hero);
                    Console.WriteLine($"Reached the shrine: {hero == shrine}");

                    readonly record struct GridPos(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Readonly by choice",
                Prompt = "This prints the right thing, `Price 2g 50s, sale 1g 50s`, but `sale.Gold = 1;` is one copy away from the bugs of lesson 2.9.2. Make `Coins` a `readonly record struct`. The compiler then rejects the third line with CS8852, so make `sale` with `price with { Gold = 1 }` instead.",
                StarterCode = """
                    var price = new Coins(2, 50);
                    var sale = price;
                    sale.Gold = 1;
                    Console.WriteLine($"Price {price.Gold}g {price.Silver}s, sale {sale.Gold}g {sale.Silver}s");

                    record struct Coins(int Gold, int Silver);
                    """,
                ExpectedOutput = "Price 2g 50s, sale 1g 50s",
                MustContain = ["readonly record struct Coins(int Gold, int Silver);", "price with { Gold = 1 }"],
                MustNotContain = ["sale.Gold = 1;"],
                Hint = "Put readonly in front of record struct, then build sale in one line: var sale = price with { ... };",
                Solution = """
                    var price = new Coins(2, 50);
                    var sale = price with { Gold = 1 };
                    Console.WriteLine($"Price {price.Gold}g {price.Silver}s, sale {sale.Gold}g {sale.Silver}s");

                    readonly record struct Coins(int Gold, int Silver);
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A damage range",
                Prompt = """
                    Declare `readonly record struct DamageRange(int Min, int Max);` so the program compiles. It should print:

                    ```
                    DamageRange { Min = 4, Max = 9 }
                    Dagger matches knife: True
                    Dagger matches axe: False
                    Axe: 12 to 20
                    ```
                    """,
                StarterCode = """
                    var dagger = new DamageRange(4, 9);
                    var knife = new DamageRange(4, 9);
                    var axe = new DamageRange(12, 20);

                    Console.WriteLine(dagger);
                    Console.WriteLine($"Dagger matches knife: {dagger == knife}");
                    Console.WriteLine($"Dagger matches axe: {dagger == axe}");

                    var (min, max) = axe;
                    Console.WriteLine($"Axe: {min} to {max}");

                    // Declare DamageRange here.
                    """,
                ExpectedOutput = "DamageRange { Min = 4, Max = 9 }\nDagger matches knife: True\nDagger matches axe: False\nAxe: 12 to 20",
                MustContain = ["readonly record struct DamageRange(int Min, int Max)"],
                Hint = "One line at the bottom does it. The generated Deconstruct is what lets var (min, max) = axe; work.",
                Solution = """
                    var dagger = new DamageRange(4, 9);
                    var knife = new DamageRange(4, 9);
                    var axe = new DamageRange(12, 20);

                    Console.WriteLine(dagger);
                    Console.WriteLine($"Dagger matches knife: {dagger == knife}");
                    Console.WriteLine($"Dagger matches axe: {dagger == axe}");

                    var (min, max) = axe;
                    Console.WriteLine($"Axe: {min} to {max}");

                    readonly record struct DamageRange(int Min, int Max);
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e4",
                Tier = ExerciseTier.Core,
                Title = "The pack moves north, again",
                Prompt = "Each wolf should move one square north (one less Y). The loop makes moved copies and throws them away, so nothing moves. Use a `for` loop that stores each copy back in the array: `wolves[i] = wolves[i] with { Y = wolves[i].Y - 1 };`. It should print `GridPos { X = 5, Y = 4 }`, `GridPos { X = 8, Y = 1 }` and `GridPos { X = 1, Y = 8 }`.",
                StarterCode = """
                    GridPos[] wolves = [new GridPos(5, 5), new GridPos(8, 2), new GridPos(1, 9)];

                    foreach (var wolf in wolves)
                    {
                        var moved = wolf with { Y = wolf.Y - 1 };
                    }

                    foreach (var wolf in wolves)
                    {
                        Console.WriteLine(wolf);
                    }

                    readonly record struct GridPos(int X, int Y);
                    """,
                ExpectedOutput = "GridPos { X = 5, Y = 4 }\nGridPos { X = 8, Y = 1 }\nGridPos { X = 1, Y = 8 }",
                MustContain = ["wolves[i] = wolves[i] with { Y = wolves[i].Y - 1 };"],
                Hint = "A foreach variable is a copy, and with makes another. An index lets you put the new value where the old one lives.",
                Solution = """
                    GridPos[] wolves = [new GridPos(5, 5), new GridPos(8, 2), new GridPos(1, 9)];

                    for (int i = 0; i < wolves.Length; i++)
                    {
                        wolves[i] = wolves[i] with { Y = wolves[i].Y - 1 };
                    }

                    foreach (var wolf in wolves)
                    {
                        Console.WriteLine(wolf);
                    }

                    readonly record struct GridPos(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Not a variable, again",
                Prompt = "Ayla walks two squares east, so this should print `Ayla at Position { X = 5, Y = 3 }`. The compiler says **CS1612**: Cannot modify the return value of 'Hero.Position' because it is not a variable. Make `Position` a `readonly record struct`, and set the property to a moved copy: `ayla.Position = ayla.Position with { ... };`.",
                StarterCode = """
                    var ayla = new Hero { Name = "Ayla", Position = new Position(3, 3) };
                    ayla.Position.X += 2;
                    Console.WriteLine($"{ayla.Name} at {ayla.Position}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public Position Position { get; set; }
                    }

                    record struct Position(int X, int Y);
                    """,
                ExpectedOutput = "Ayla at Position { X = 5, Y = 3 }",
                MustContain = ["readonly record struct Position(int X, int Y);", "ayla.Position = ayla.Position with {"],
                Hint = "Reading ayla.Position gives a copy. with changes that copy's X, and assigning it back calls the setter, which stores it in the hero.",
                Solution = """
                    var ayla = new Hero { Name = "Ayla", Position = new Position(3, 3) };
                    ayla.Position = ayla.Position with { X = ayla.Position.X + 2 };
                    Console.WriteLine($"{ayla.Name} at {ayla.Position}");

                    class Hero
                    {
                        public string Name { get; set; } = "";
                        public Position Position { get; set; }
                    }

                    readonly record struct Position(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A block of stats",
                Prompt = """
                    Give `Stats` two methods:

                    - `public Stats Plus(Stats bonus)`, which returns new stats with each of the three added together;
                    - `public int MaxHealth(int level)`, which is 50 + level × 14 + Vigour × 10.

                    The ring adds finesse and vigour. It should print:

                    ```
                    Stats { Might = 12, Finesse = 11, Vigour = 10 }
                    Health at level 5: 210 -> 220
                    The ring changed nothing: False
                    ```
                    """,
                StarterCode = """
                    var baseStats = new Stats(12, 8, 9);
                    var ring = new Stats(0, 3, 1);
                    var total = baseStats.Plus(ring);

                    Console.WriteLine(total);
                    Console.WriteLine($"Health at level 5: {baseStats.MaxHealth(5)} -> {total.MaxHealth(5)}");
                    Console.WriteLine($"The ring changed nothing: {total == baseStats}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour)
                    {
                        // Write Plus and MaxHealth here.
                    }
                    """,
                ExpectedOutput = "Stats { Might = 12, Finesse = 11, Vigour = 10 }\nHealth at level 5: 210 -> 220\nThe ring changed nothing: False",
                MustContain = ["public Stats Plus(Stats bonus)", "public int MaxHealth(int level)"],
                MustNotContain = ["210", "220"],
                Hint = "Inside the body, Might, Finesse and Vigour are this block's properties, and bonus.Might and the rest are the other's. Plus can return new(Might + bonus.Might, ...).",
                Solution = """
                    var baseStats = new Stats(12, 8, 9);
                    var ring = new Stats(0, 3, 1);
                    var total = baseStats.Plus(ring);

                    Console.WriteLine(total);
                    Console.WriteLine($"Health at level 5: {baseStats.MaxHealth(5)} -> {total.MaxHealth(5)}");
                    Console.WriteLine($"The ring changed nothing: {total == baseStats}");

                    readonly record struct Stats(int Might, int Finesse, int Vigour)
                    {
                        public Stats Plus(Stats bonus) => new(Might + bonus.Might, Finesse + bonus.Finesse, Vigour + bonus.Vigour);

                        public int MaxHealth(int level) => 50 + level * 14 + Vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A shorter way to print",
                Prompt = "On the map screen, positions should print as `(0, 0)`, not `GridPos { X = 0, Y = 0 }`. Give `GridPos` a body with `public override string ToString()`. Equality stays generated. It should print `(0, 0) -> (1, 0) -> (1, 1)` and `Ends at the well: True`.",
                StarterCode = """
                    GridPos[] path = [new GridPos(0, 0), new GridPos(1, 0), new GridPos(1, 1)];
                    Console.WriteLine(string.Join(" -> ", path));
                    Console.WriteLine($"Ends at the well: {path[^1] == new GridPos(1, 1)}");

                    readonly record struct GridPos(int X, int Y);
                    """,
                ExpectedOutput = "(0, 0) -> (1, 0) -> (1, 1)\nEnds at the well: True",
                MustContain = ["public override string ToString()"],
                Hint = "Replace the semicolon at the end of the declaration with braces, and put the override inside: => $\"({X}, {Y})\";",
                Solution = """
                    GridPos[] path = [new GridPos(0, 0), new GridPos(1, 0), new GridPos(1, 1)];
                    Console.WriteLine(string.Join(" -> ", path));
                    Console.WriteLine($"Ends at the well: {path[^1] == new GridPos(1, 1)}");

                    readonly record struct GridPos(int X, int Y)
                    {
                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Waystones on the road",
                Prompt = """
                    The hero walks a route from camp at (0, 0), and unlocks each waystone she stands on. Y counts down from 0 at the top, so north is one less Y. Write two readonly record structs:

                    - `GridPos(int X, int Y)`, with a method `public GridPos Step(char direction)` that returns the square one step away for `'N'`, `'S'`, `'E'` or `'W'`, made with `with`, and the same square for anything else;
                    - `Waystone(string Name, GridPos Position)`.

                    It should print:

                    ```
                    Step 2: Mill Road unlocked at GridPos { X = 2, Y = 0 }
                    Step 5: Old Bridge unlocked at GridPos { X = 3, Y = 2 }
                    Ended at GridPos { X = 3, Y = 1 }
                    Waystones unlocked: 2 of 3
                    ```
                    """,
                StarterCode = """
                    string route = "EESSEN";
                    Waystone[] waystones =
                    [
                        new Waystone("Mill Road", new GridPos(2, 0)),
                        new Waystone("Old Bridge", new GridPos(3, 2)),
                        new Waystone("Ash Hollow", new GridPos(0, 4)),
                    ];

                    var hero = new GridPos(0, 0);
                    int unlocked = 0;
                    for (int step = 1; step <= route.Length; step++)
                    {
                        hero = hero.Step(route[step - 1]);
                        foreach (var waystone in waystones)
                        {
                            if (waystone.Position == hero)
                            {
                                unlocked++;
                                Console.WriteLine($"Step {step}: {waystone.Name} unlocked at {hero}");
                            }
                        }
                    }
                    Console.WriteLine($"Ended at {hero}");
                    Console.WriteLine($"Waystones unlocked: {unlocked} of {waystones.Length}");

                    // Write readonly record struct GridPos, with its Step method, and readonly record struct Waystone here.
                    """,
                ExpectedOutput = "Step 2: Mill Road unlocked at GridPos { X = 2, Y = 0 }\nStep 5: Old Bridge unlocked at GridPos { X = 3, Y = 2 }\nEnded at GridPos { X = 3, Y = 1 }\nWaystones unlocked: 2 of 3",
                MustContain = ["readonly record struct GridPos(int X, int Y)", "readonly record struct Waystone(string Name, GridPos Position)", "public GridPos Step(char direction)", " with { "],
                Hint = "Step is a switch expression on the direction (lesson 1.12.2). Each arm makes a moved copy of this square: 'N' => this with { Y = Y - 1 }. End with _ => this.",
                Solution = """
                    string route = "EESSEN";
                    Waystone[] waystones =
                    [
                        new Waystone("Mill Road", new GridPos(2, 0)),
                        new Waystone("Old Bridge", new GridPos(3, 2)),
                        new Waystone("Ash Hollow", new GridPos(0, 4)),
                    ];

                    var hero = new GridPos(0, 0);
                    int unlocked = 0;
                    for (int step = 1; step <= route.Length; step++)
                    {
                        hero = hero.Step(route[step - 1]);
                        foreach (var waystone in waystones)
                        {
                            if (waystone.Position == hero)
                            {
                                unlocked++;
                                Console.WriteLine($"Step {step}: {waystone.Name} unlocked at {hero}");
                            }
                        }
                    }
                    Console.WriteLine($"Ended at {hero}");
                    Console.WriteLine($"Waystones unlocked: {unlocked} of {waystones.Length}");

                    readonly record struct GridPos(int X, int Y)
                    {
                        public GridPos Step(char direction) => direction switch
                        {
                            'N' => this with { Y = Y - 1 },
                            'S' => this with { Y = Y + 1 },
                            'E' => this with { X = X + 1 },
                            'W' => this with { X = X - 1 },
                            _ => this,
                        };
                    }

                    readonly record struct Waystone(string Name, GridPos Position);
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.7.d1",
                Prompt = "The scout moves one square east, so this should print `GridPos { X = 5, Y = 2 }`. The compiler says **CS8852**: Init-only property or indexer 'GridPos.X' can only be assigned in an object initializer, or on 'this' or 'base' in an instance constructor or an 'init' accessor.",
                BrokenCode = """
                    var scout = new GridPos(4, 2);
                    scout.X += 1;
                    Console.WriteLine(scout);

                    readonly record struct GridPos(int X, int Y);
                    """,
                ExpectedOutput = "GridPos { X = 5, Y = 2 }",
                Hint = "A readonly record struct never changes. Make a moved copy and store it in the same variable.",
                Solution = """
                    var scout = new GridPos(4, 2);
                    scout = scout with { X = scout.X + 1 };
                    Console.WriteLine(scout);

                    readonly record struct GridPos(int X, int Y);
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.7.d2",
                Prompt = "Ayla is standing on the shrine's square, so this should print `Ayla kneels at the shrine.` It prints `The shrine is somewhere else.` The generated `==` compares every property, and the names differ. Compare only where they are.",
                BrokenCode = """
                    var hero = new Marker("Ayla", 4, 2);
                    var shrine = new Marker("Shrine of Embers", 4, 2);
                    Console.WriteLine(hero == shrine ? "Ayla kneels at the shrine." : "The shrine is somewhere else.");

                    readonly record struct Marker(string Name, int X, int Y);
                    """,
                ExpectedOutput = "Ayla kneels at the shrine.",
                Hint = "Either compare X with X and Y with Y, or give Marker a GridPos Position of its own, a readonly record struct with X and Y, and compare hero.Position == shrine.Position.",
                Solution = """
                    var hero = new Marker("Ayla", new GridPos(4, 2));
                    var shrine = new Marker("Shrine of Embers", new GridPos(4, 2));
                    Console.WriteLine(hero.Position == shrine.Position ? "Ayla kneels at the shrine." : "The shrine is somewhere else.");

                    readonly record struct GridPos(int X, int Y);

                    readonly record struct Marker(string Name, GridPos Position);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is `readonly record struct Coins(int Gold, int Silver);`?",
                null,
                ["A value type whose properties never change, with ToString, Equals, == and Deconstruct generated", "A reference type with value equality", "A struct with nothing generated for it", "A class that can't be inherited from"],
                0,
                "record struct makes it a value type with the record members; readonly makes its properties { get; init; }."),
            new QuizQuestion(
                "How do the properties of a positional `record struct` differ from those of a positional `record`?",
                null,
                ["The record struct's have set, so they can change; the record's are init-only", "There's no difference", "The record struct's are get-only, the record's have set", "A record struct makes fields, not properties"],
                0,
                "Add readonly to a record struct to make its properties { get; init; } as well."),
            new QuizQuestion(
                "Which of these can a record struct NOT do?",
                null,
                ["Derive from another record struct", "Implement an interface", "Be copied with with", "Have methods and computed properties"],
                0,
                "It's a struct, so inheritance is out (CS0527). Everything else a record can do, it can do."),
            new QuizQuestion(
                "Why is `readonly record struct` usually the better choice over `record struct`?",
                null,
                ["Its values can't change, so copies can't drift apart, and with makes changed copies", "It's a reference type, so copies are cheaper", "Only the readonly kind gets ==", "It allows inheritance"],
                0,
                "A mutable record struct brings back the vanishing changes of lesson 2.9.2, and changes its hash code when a field changes."),
            new QuizQuestion(
                "What does `record class Item(string Name);` declare?",
                null,
                ["The same as record Item(string Name);: a reference type, with class written out", "An ordinary class that isn't a record", "A record struct", "Nothing: record and class can't be combined"],
                0,
                "record class came with C# 10, alongside record struct, so you can say which kind you mean."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.7.c1", "What is a record struct?", "A value type with the record members generated: ToString, Equals, GetHashCode, == and !=, plus a constructor and Deconstruct for positional ones."),
            new RecapCard("2.9.7.c2", "How do positional record struct properties differ from a record class's?", "In a record struct they're { get; set; }, so they can change. In a readonly record struct, as in a record class, they're { get; init; }."),
            new RecapCard("2.9.7.c3", "What can't a record struct do?", "Take part in inheritance: it can't derive from anything or be derived from. It can implement interfaces."),
            new RecapCard("2.9.7.c4", "When should you choose a readonly record struct?", "For small values that are one idea and that you compare or print, like positions, coins and damage ranges."),
        ],
    };

    private static LessonContent ValueEquality() => new()
    {
        LessonId = "2.9.8",
        Concept = """
            Two things can be **the same object**, or they can be **equal**: separate objects that hold the same values. Two gold coins from one mint are worth exactly the same, but they're still two coins. A hireling who shares your companion's name and level is equal to her on paper, but only one of them is your companion.

            Each kind of type has its own answer to "are these equal?", and this unit has given you two new kinds. Side by side:

            - **A class**: `==` and `Equals` ask "the same object?" This is **reference equality**. Two heroes built separately are never equal, however alike they are.
            - **A plain struct**: `Equals` compares the fields one by one, which every struct inherits from `ValueType` (lesson 2.9.2). `==` doesn't exist until you write it: **CS0019**.
            - **A record**: `==`, `!=` and `Equals` compare the record's type and every field. This is **value equality**.
            - **A record struct**: the same, without the type check, since record structs can't inherit (lesson 2.9.7).

            **Asking about identity.** For classes and records, `object.ReferenceEquals(a, b)` asks "are these one object?", whatever `==` has been taught to do. You met it with strings in lesson 1.9.6.

            **Each field uses its own equality.** A record compares field by field, and each field compares the way its own type does:

            - Numbers, `bool`, `char`, enums, `DateTime` and other structs compare by value.
            - Strings compare by their text.
            - Records and record structs compare by value, so records inside records work.
            - Classes and **arrays** compare by reference. A record holding a `string[]` only equals one that holds the very same array, even when both arrays say `"moss", "water"`.

            **The runtime type counts.** A record's equality includes its real type. An `EliteFoe` that derives from `Foe` is never equal to a plain `Foe`, even with identical values, and even when both are held in `Foe` variables. They're different kinds of thing.

            **The variable's type picks `==`.** The compiler chooses which `==` to use from the types it can see, before the program runs. Put two equal records in `object` variables, and all it knows is that they're objects, so it uses `object`'s `==`, which compares references: false. `Equals` is virtual, so `a.Equals(b)` still reaches the record's own version: true.

            **Hash codes follow.** Equal values always give equal **hash codes**, the numbers `GetHashCode()` returns. Dictionaries and sets (unit 3.2) use the hash code to decide where to look, and `Equals` to confirm. The numbers can change from one run to the next, so never save or print them.

            **What uses equality.** `Array.IndexOf` (lesson 1.8.8) finds the first element that's equal to the one you give it, so with records it finds a match by value. Unit 2.10 shows how to give your own classes value equality.

            **Errors and traps:**

            - **CS0019**: Operator '==' cannot be applied to operands of type 'Spot' and 'Spot', on a plain struct.
            - An array or a class inside a record makes equal-looking records unequal, with no warning.
            - `==` on two `object` variables compares references, even when they hold equal records.
            - A record with `set` properties can change, and stop being equal to what it equalled a moment ago.
            """,
        UnderTheHood = """
            **The generated Equals.** For `record Loot(string Name, int Price)`, the compiler writes an `Equals(Loot? other)` that does this, in order: if `other` is this very object, return true; if it's null, return false; check that both have the same `EqualityContract`; then compare each field with `EqualityComparer<string>.Default` and `EqualityComparer<int>.Default`. Those comparers are .NET's standard way to compare two values of one type: they use the type's own `IEquatable<T>` when it has one (lesson 2.8.8), and its `Equals(object)` otherwise. The generated `Equals(object)` just checks the other object is a `Loot` and calls the first one.

            **Fields, not properties.** Equality compares instance fields, including the hidden backing fields of auto-properties. A computed property such as `public int SellPrice => Price / 4;` has no field, so it isn't compared. It couldn't differ anyway when every field matches.

            **EqualityContract.** Every record class has an `EqualityContract` property, which outside code can't see, that returns its own type: `typeof(Loot)`. A derived record overrides it with its own type. Comparing the contracts is how a `Foe` and an `EliteFoe` with the same fields come out unequal. A derived record's `Equals` also calls the base record's `Equals` first, so the base fields are compared too.

            **== is static.** The record's `==` is an operator the compiler writes as a static method taking two `Loot`s: true if they're one object, and otherwise whatever `Equals` says. Static methods are never virtual, so which `==` runs is fixed when the program is compiled, from the variables' types. With two `object` variables, no record operator is in sight, and C# compares the references. `Equals(object)` is virtual, so it's looked up while the program runs, from the object's real type (lesson 2.7.2).

            **GetHashCode.** The generated version combines the hash code of the `EqualityContract` with the hash code of each field. Equal fields give equal parts, so equal records give equal results. A string's hash code is randomised each time a program starts, which is why a hash code only means something within one run.

            **A plain struct's Equals.** `ValueType.Equals` has to work for every struct ever written, so it takes an `object`, and the other value is copied into one first (boxing, lesson 2.9.10). In simple cases the runtime then compares the raw bytes; otherwise it reads the fields one at a time while the program runs, which is slow. A record struct's generated `Equals` compares each field directly, with no copying, which is one more reason to prefer it when you need equality.
            """,
        Examples =
        [
            new WorkedExample(
                "Equal, or the same object?",
                """
                var tagA = new LootTag { Name = "Wolf pelt", Price = 3 };
                var tagB = new LootTag { Name = "Wolf pelt", Price = 3 };
                Console.WriteLine($"Class: == {tagA == tagB}, Equals {tagA.Equals(tagB)}");

                var lootA = new Loot("Wolf pelt", 3);
                var lootB = new Loot("Wolf pelt", 3);
                Console.WriteLine($"Record: == {lootA == lootB}, Equals {lootA.Equals(lootB)}");
                Console.WriteLine($"Record: same object {object.ReferenceEquals(lootA, lootB)}");

                var sameLoot = lootA;
                Console.WriteLine($"Copied reference: same object {object.ReferenceEquals(lootA, sameLoot)}");

                class LootTag
                {
                    public string Name { get; init; } = "";
                    public int Price { get; init; }
                }

                record Loot(string Name, int Price);
                """,
                """
                It prints:

                ```
                Class: == False, Equals False
                Record: == True, Equals True
                Record: same object False
                Copied reference: same object True
                ```

                - `LootTag` is a class, so `==` and `Equals` both ask "the same object?" Two separate tags are two objects.
                - `Loot` is a record, so `==` and `Equals` compare the values, and two pelts priced at 3 are equal.
                - They're still two objects, and `object.ReferenceEquals` says so.
                - `var sameLoot = lootA;` copies the reference (lesson 2.9.1), so both variables lead to one record.

                Change `lootB`'s price to 4 and run it again. The record line becomes `False`: every field has to match.
                """),
            new WorkedExample(
                "Each field compares its own way",
                """
                var draughtA = new Recipe("Healing draught", ["moss", "water"]);
                var draughtB = new Recipe("Healing draught", ["moss", "water"]);
                Console.WriteLine($"Recipes equal: {draughtA == draughtB}");

                string[] shared = ["moss", "water"];
                var draughtC = new Recipe("Healing draught", shared);
                var draughtD = new Recipe("Healing draught", shared);
                Console.WriteLine($"Sharing one array: {draughtC == draughtD}");

                var rewardA = new Reward("Wolf pelt", new Coins(0, 40));
                var rewardB = new Reward("Wolf pelt", new Coins(0, 40));
                Console.WriteLine($"Rewards equal: {rewardA == rewardB}");

                record Recipe(string Name, string[] Ingredients);
                record Reward(string Item, Coins Price);
                readonly record struct Coins(int Gold, int Silver);
                """,
                """
                It prints `Recipes equal: False`, `Sharing one array: True` and `Rewards equal: True`.

                - Each collection expression makes a new array. The names match, but the record compares `Ingredients` the way arrays compare: by reference. Two arrays, so not equal.
                - `draughtC` and `draughtD` hold the very same array, so that field matches, and they're equal.
                - `Reward` holds a `Coins`, which is a record struct, so that field compares by value too. Records inside records just work.

                A record is only as "value-like" as its fields. Keep its fields to numbers, strings, enums, dates and other records, and equality does what you expect.
                """),
            new WorkedExample(
                "The type counts, and so does the variable",
                """
                Foe wolf = new Foe("Grey wolf", 40);
                Foe elite = new EliteFoe("Grey wolf", 40);
                Console.WriteLine($"Foe and EliteFoe: {wolf == elite}");

                object first = new Foe("Grey wolf", 40);
                object second = new Foe("Grey wolf", 40);
                Console.WriteLine($"object ==: {first == second}");
                Console.WriteLine($"object Equals: {first.Equals(second)}");

                record Foe(string Name, int Health);
                record EliteFoe(string Name, int Health) : Foe(Name, Health);
                """,
                """
                It prints `Foe and EliteFoe: False`, `object ==: False` and `object Equals: True`.

                - `wolf` and `elite` have the same name and health, and both variables are `Foe`s. But the objects are a `Foe` and an `EliteFoe`, and a record's equality checks the real type first.
                - `first` and `second` are equal records, but the variables are `object`s. The compiler picks `object`'s `==`, which compares references, and these are two objects.
                - `Equals` is virtual, so `first.Equals(second)` runs the record's own version, which compares the values.

                Try changing both `object`s to `var`. Now the compiler can see two `Foe`s, picks the record's `==`, and the middle line says `True`.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Potion("Ember tonic", 25);
                var b = new Potion("Ember tonic", 25);
                Console.WriteLine(a == b);
                Console.WriteLine(object.ReferenceEquals(a, b));

                record Potion(string Name, int Healing);
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "False, then True"],
                0,
                "== on records compares the values, which match. ReferenceEquals asks whether they're one object, and new made two."),
            new PredictQuestion(
                """
                var a = new Loadout("Ayla", ["sword", "shield"]);
                var b = new Loadout("Ayla", ["sword", "shield"]);
                Console.WriteLine(a == b);

                record Loadout(string Hero, string[] Gear);
                """,
                "What does this print?",
                ["False", "True", "Error CS0019: records can't be compared", "True, but only because the gear is in the same order"],
                0,
                "Each record holds its own array, and arrays compare by reference. The names match, the gear fields don't."),
            new PredictQuestion(
                """
                object a = new Rune("fire");
                object b = new Rune("fire");
                Console.WriteLine(a == b);
                Console.WriteLine(a.Equals(b));

                record Rune(string Element);
                """,
                "What does this print?",
                ["False, then True", "True, then True", "False, then False", "True, then False"],
                0,
                "The variables are objects, so == is object's, which compares references. Equals is virtual, so it reaches the record's version and compares the values."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Equal, but not the same",
                Prompt = """
                    Two scouts each wrote down the Ashford waystone, so there are two `Waystone` records with the same values. Print whether they're equal, with `==`, and whether they're the same object, with `object.ReferenceEquals`. It should print:

                    ```
                    Equal: True
                    Same object: False
                    ```
                    """,
                StarterCode = """
                    var first = new Waystone("Ashford Crossing", 12, 30);
                    var second = new Waystone("Ashford Crossing", 12, 30);

                    // Print whether they're equal, and whether they're one object.

                    record Waystone(string Name, int X, int Y);
                    """,
                ExpectedOutput = "Equal: True\nSame object: False",
                MustContain = ["first == second", "object.ReferenceEquals(first, second)"],
                MustNotContain = ["True\"", "False\""],
                Hint = "Put each test inside an interpolation: $\"Equal: {first == second}\". The statements go above the record.",
                Solution = """
                    var first = new Waystone("Ashford Crossing", 12, 30);
                    var second = new Waystone("Ashford Crossing", 12, 30);

                    Console.WriteLine($"Equal: {first == second}");
                    Console.WriteLine($"Same object: {object.ReferenceEquals(first, second)}");

                    record Waystone(string Name, int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.9.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Find it by value",
                Prompt = "The quest wants a wolf pelt, and there's one in slot 2 of the bag, so this should print `Wolf pelt is in slot 2`. It says slot `-1`, because `Array.IndexOf` compares with `Equals`, and for a class that means the very same object. Make `Item` a record, so items with the same values are equal.",
                StarterCode = """
                    Item[] bag =
                    [
                        new Item { Name = "Rope", Price = 2 },
                        new Item { Name = "Torch", Price = 1 },
                        new Item { Name = "Wolf pelt", Price = 3 },
                    ];
                    var wanted = new Item { Name = "Wolf pelt", Price = 3 };

                    int slot = Array.IndexOf(bag, wanted);
                    Console.WriteLine($"{wanted.Name} is in slot {slot}");

                    class Item
                    {
                        public string Name { get; init; } = "";
                        public int Price { get; init; }
                    }
                    """,
                ExpectedOutput = "Wolf pelt is in slot 2",
                MustContain = ["record Item"],
                MustNotContain = ["class Item"],
                Hint = "Change one word. A record keeps its properties and its object initializers, and adds value equality.",
                Solution = """
                    Item[] bag =
                    [
                        new Item { Name = "Rope", Price = 2 },
                        new Item { Name = "Torch", Price = 1 },
                        new Item { Name = "Wolf pelt", Price = 3 },
                    ];
                    var wanted = new Item { Name = "Wolf pelt", Price = 3 };

                    int slot = Array.IndexOf(bag, wanted);
                    Console.WriteLine($"{wanted.Name} is in slot {slot}");

                    record Item
                    {
                        public string Name { get; init; } = "";
                        public int Price { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Records all the way down",
                Prompt = "Two quest givers offer the same reward, so this should print `Same reward: True`. `Reward` is a record, but its `Price` is a `Coins` class, and the record compares that field the way classes compare: by reference. Replace the whole class with `readonly record struct Coins(int Gold, int Silver);`.",
                StarterCode = """
                    var fromSmith = new Reward("Iron helm", new Coins(2, 50));
                    var fromGuard = new Reward("Iron helm", new Coins(2, 50));
                    Console.WriteLine($"Same reward: {fromSmith == fromGuard}");

                    record Reward(string Item, Coins Price);

                    class Coins
                    {
                        public int Gold { get; }
                        public int Silver { get; }

                        public Coins(int gold, int silver)
                        {
                            Gold = gold;
                            Silver = silver;
                        }
                    }
                    """,
                ExpectedOutput = "Same reward: True",
                MustContain = ["readonly record struct Coins(int Gold, int Silver);"],
                MustNotContain = ["class Coins"],
                Hint = "The positional record struct gets a constructor taking the gold and the silver, so new Coins(2, 50) still works, and it compares by value.",
                Solution = """
                    var fromSmith = new Reward("Iron helm", new Coins(2, 50));
                    var fromGuard = new Reward("Iron helm", new Coins(2, 50));
                    Console.WriteLine($"Same reward: {fromSmith == fromGuard}");

                    record Reward(string Item, Coins Price);

                    readonly record struct Coins(int Gold, int Silver);
                    """,
            },
            new Exercise
            {
                Id = "2.9.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Arrays compare by reference",
                Prompt = "The alchemist checks you've brought the recipe she asked for, so this should print `That's my recipe!`. Both recipes list the same ingredients, but in two different arrays, and arrays compare by reference. Store the ingredients as one string instead: make the property `string Ingredients`, and pass `\"moss, water, ember salt\"` both times.",
                StarterCode = """
                    var asked = new Recipe("Healing draught", ["moss", "water", "ember salt"]);
                    var brought = new Recipe("Healing draught", ["moss", "water", "ember salt"]);

                    Console.WriteLine(asked == brought ? "That's my recipe!" : "That's not what I asked for.");

                    record Recipe(string Name, string[] Ingredients);
                    """,
                ExpectedOutput = "That's my recipe!",
                MustContain = ["string Ingredients"],
                MustNotContain = ["string[]"],
                Hint = "A string compares by its text, so two records holding the same text are equal. Keep the commas inside the quotes.",
                Solution = """
                    var asked = new Recipe("Healing draught", "moss, water, ember salt");
                    var brought = new Recipe("Healing draught", "moss, water, ember salt");

                    Console.WriteLine(asked == brought ? "That's my recipe!" : "That's not what I asked for.");

                    record Recipe(string Name, string Ingredients);
                    """,
            },
            new Exercise
            {
                Id = "2.9.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Who's equal?",
                Prompt = """
                    Without running it, work out what this prints, and print the same line.

                    ```
                    var ayla = new Companion("Ayla", 5);
                    var twin = new Companion("Ayla", 5);
                    var guard = new Sentinel("Ayla", 5);
                    object asObject = ayla;
                    object twinAsObject = twin;

                    Console.WriteLine($"{ayla == twin} {ayla == guard} {asObject == twinAsObject} {asObject.Equals(twinAsObject)}");

                    record Companion(string Name, int Level);
                    record Sentinel(string Name, int Level) : Companion(Name, Level);
                    ```
                    """,
                StarterCode = "// Print what the program in the prompt prints.\n",
                ExpectedOutput = "True False False True",
                MustNotContain = ["record", "=="],
                Hint = "Same type and same values: equal. Different real types: not equal. Two object variables: == compares references, but Equals still asks the record.",
                Solution = "Console.WriteLine(\"True False False True\");",
            },
            new Exercise
            {
                Id = "2.9.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Any grey wolf counts",
                Prompt = "The bounty pays for every grey wolf slain, elite or not, so this should print `Grey wolves slain: 3`. It counts only 2, because an `EliteFoe` is never equal to a plain `Foe`: records compare their types. The bounty only cares about the name, so compare `foe.Name == bounty.Name` instead of whole records.",
                StarterCode = """
                    Foe bounty = new Foe("Grey wolf", 40);
                    Foe[] slain =
                    [
                        new Foe("Grey wolf", 40),
                        new EliteFoe("Grey wolf", 40),
                        new Foe("Cave bear", 110),
                        new Foe("Grey wolf", 40),
                    ];

                    int count = 0;
                    foreach (var foe in slain)
                    {
                        if (foe == bounty)
                        {
                            count++;
                        }
                    }
                    Console.WriteLine($"Grey wolves slain: {count}");

                    record Foe(string Name, int Health);
                    record EliteFoe(string Name, int Health) : Foe(Name, Health);
                    """,
                ExpectedOutput = "Grey wolves slain: 3",
                MustContain = ["foe.Name == bounty.Name"],
                MustNotContain = ["foe == bounty"],
                Hint = "The elite wolf has the same name and health, but it's a different kind of record, so the whole-record test says no. Comparing one property compares two strings.",
                Solution = """
                    Foe bounty = new Foe("Grey wolf", 40);
                    Foe[] slain =
                    [
                        new Foe("Grey wolf", 40),
                        new EliteFoe("Grey wolf", 40),
                        new Foe("Cave bear", 110),
                        new Foe("Grey wolf", 40),
                    ];

                    int count = 0;
                    foreach (var foe in slain)
                    {
                        if (foe.Name == bounty.Name)
                        {
                            count++;
                        }
                    }
                    Console.WriteLine($"Grey wolves slain: {count}");

                    record Foe(string Name, int Health);
                    record EliteFoe(string Name, int Health) : Foe(Name, Health);
                    """,
            },
            new Exercise
            {
                Id = "2.9.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The right Bram",
                Prompt = "Two hirelings are both called Bram and both level 3. The program wants the slot of the second one, so it should print `The second Bram sleeps in slot 1`. `Array.IndexOf` finds the first *equal* record, and the two Brams are equal. Replace it with a `for` loop that finds the slot holding the very same object, testing `object.ReferenceEquals(camp[i], secondBram)`.",
                StarterCode = """
                    var firstBram = new Hireling("Bram", 3);
                    var secondBram = new Hireling("Bram", 3);
                    Hireling[] camp = [firstBram, secondBram];

                    int slot = Array.IndexOf(camp, secondBram);
                    Console.WriteLine($"The second Bram sleeps in slot {slot}");

                    record Hireling(string Name, int Level);
                    """,
                ExpectedOutput = "The second Bram sleeps in slot 1",
                MustContain = ["object.ReferenceEquals(camp[i], secondBram)"],
                MustNotContain = ["Array.IndexOf"],
                Hint = "Start with int slot = -1; and stop the loop with break once you've found it. When two things with the same values are really two different people, that's a sign they want identity, which is a class's job (lesson 2.9.11).",
                Solution = """
                    var firstBram = new Hireling("Bram", 3);
                    var secondBram = new Hireling("Bram", 3);
                    Hireling[] camp = [firstBram, secondBram];

                    int slot = -1;
                    for (int i = 0; i < camp.Length; i++)
                    {
                        if (object.ReferenceEquals(camp[i], secondBram))
                        {
                            slot = i;
                            break;
                        }
                    }
                    Console.WriteLine($"The second Bram sleeps in slot {slot}");

                    record Hireling(string Name, int Level);
                    """,
            },
            new Exercise
            {
                Id = "2.9.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Each drop once",
                Prompt = """
                    After a night of hunting, the loot log lists every drop. Print each different drop once, in the order it first appeared, with how many times it dropped. Two drops are the same when the item and the rarity both match, which is exactly what a record's equality checks. It should print:

                    ```
                    Wolf pelt (Common) x3
                    Fang (Uncommon) x2
                    Wolf pelt (Uncommon) x1
                    Moonlit charm (Rare) x1
                    ```

                    A drop is new when `Array.IndexOf(drops, drops[i])` is `i`: the first equal drop in the log is this one. For each new drop, count the drops equal to it.
                    """,
                StarterCode = """
                    Drop[] drops =
                    [
                        new Drop("Wolf pelt", Rarity.Common),
                        new Drop("Fang", Rarity.Uncommon),
                        new Drop("Wolf pelt", Rarity.Common),
                        new Drop("Wolf pelt", Rarity.Uncommon),
                        new Drop("Fang", Rarity.Uncommon),
                        new Drop("Moonlit charm", Rarity.Rare),
                        new Drop("Wolf pelt", Rarity.Common),
                    ];

                    // Print each different drop once, with how many times it dropped.

                    record Drop(string Item, Rarity Rarity);

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "Wolf pelt (Common) x3\nFang (Uncommon) x2\nWolf pelt (Uncommon) x1\nMoonlit charm (Rare) x1",
                MustContain = ["Array.IndexOf(drops, drops[i])"],
                MustNotContain = ["x3", "x2"],
                Hint = "Loop with an index. When the drop appeared earlier, continue to the next one. Otherwise an inner foreach counts the drops where drop == drops[i], and the line prints its Item, Rarity and count.",
                Solution = """
                    Drop[] drops =
                    [
                        new Drop("Wolf pelt", Rarity.Common),
                        new Drop("Fang", Rarity.Uncommon),
                        new Drop("Wolf pelt", Rarity.Common),
                        new Drop("Wolf pelt", Rarity.Uncommon),
                        new Drop("Fang", Rarity.Uncommon),
                        new Drop("Moonlit charm", Rarity.Rare),
                        new Drop("Wolf pelt", Rarity.Common),
                    ];

                    for (int i = 0; i < drops.Length; i++)
                    {
                        if (Array.IndexOf(drops, drops[i]) != i)
                        {
                            continue;
                        }

                        int count = 0;
                        foreach (var drop in drops)
                        {
                            if (drop == drops[i])
                            {
                                count++;
                            }
                        }
                        Console.WriteLine($"{drops[i].Item} ({drops[i].Rarity}) x{count}");
                    }

                    record Drop(string Item, Rarity Rarity);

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
                Id = "2.9.8.d1",
                Prompt = "The hero is standing on the shrine, so this should print `The shrine glows.` It prints nothing. `SameSpot` takes two `object`s, so the `==` inside it is `object`'s, which compares references, and these are two separate records.",
                BrokenCode = """
                    var hero = new Spot(4, 2);
                    var shrine = new Spot(4, 2);
                    if (SameSpot(hero, shrine))
                    {
                        Console.WriteLine("The shrine glows.");
                    }

                    bool SameSpot(object a, object b) => a == b;

                    record Spot(int X, int Y);
                    """,
                ExpectedOutput = "The shrine glows.",
                Hint = "The compiler picks == from the types it can see. Give the parameters the record's own type, so it can pick the record's ==.",
                Solution = """
                    var hero = new Spot(4, 2);
                    var shrine = new Spot(4, 2);
                    if (SameSpot(hero, shrine))
                    {
                        Console.WriteLine("The shrine glows.");
                    }

                    bool SameSpot(Spot a, Spot b) => a == b;

                    record Spot(int X, int Y);
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.8.d2",
                Prompt = "The quest asks for three wolf pelts, and the bag holds three, so this should print `Wolf pelts: 3/3`. It prints `Wolf pelts: 0/3`. `object.ReferenceEquals` asks whether two variables lead to one object, and `pelt` is a new record that isn't in the bag at all.",
                BrokenCode = """
                    var pelt = new Item("Wolf pelt", 3);
                    Item[] bag = [new Item("Wolf pelt", 3), new Item("Rope", 2), new Item("Wolf pelt", 3), new Item("Wolf pelt", 3)];

                    int count = 0;
                    foreach (var item in bag)
                    {
                        if (object.ReferenceEquals(item, pelt))
                        {
                            count++;
                        }
                    }
                    Console.WriteLine($"Wolf pelts: {count}/3");

                    record Item(string Name, int Price);
                    """,
                ExpectedOutput = "Wolf pelts: 3/3",
                Hint = "The quest doesn't care which pelt object it gets, only that it's a wolf pelt. Which test compares values?",
                Solution = """
                    var pelt = new Item("Wolf pelt", 3);
                    Item[] bag = [new Item("Wolf pelt", 3), new Item("Rope", 2), new Item("Wolf pelt", 3), new Item("Wolf pelt", 3)];

                    int count = 0;
                    foreach (var item in bag)
                    {
                        if (item == pelt)
                        {
                            count++;
                        }
                    }
                    Console.WriteLine($"Wolf pelts: {count}/3");

                    record Item(string Name, int Price);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Two separate record objects hold the same values. What do `==` and `object.ReferenceEquals` say?",
                null,
                ["== is true, ReferenceEquals is false", "Both are true", "Both are false", "== is false, ReferenceEquals is true"],
                0,
                "Records compare values with ==, but they're still two objects, and ReferenceEquals only asks about identity."),
            new QuizQuestion(
                "A record has a `string[]` property. Two records hold different arrays with the same strings. Are they equal?",
                null,
                ["No: the record compares the arrays by reference", "Yes: records compare everything by value", "Yes, if the strings are in the same order", "It's a compile error to put an array in a record"],
                0,
                "Each field compares the way its own type does, and arrays compare by reference. Strings, numbers and other records compare by value."),
            new QuizQuestion(
                "`object a` and `object b` hold two equal records. What is `a == b`?",
                null,
                ["False: the compiler picks object's ==, which compares references", "True: records always compare by value", "A compile error", "True, but only if the record is sealed"],
                0,
                "== is chosen from the variables' types when the program is compiled. a.Equals(b) would be true, because Equals is virtual."),
            new QuizQuestion(
                "`record EliteFoe(string Name, int Health) : Foe(Name, Health);` An `EliteFoe` and a `Foe` have the same name and health. Are they equal?",
                null,
                ["No: a record's equality checks the real type too", "Yes: the values match", "Only when both are held in Foe variables", "Only when compared with Equals, not =="],
                0,
                "Every record class has an EqualityContract, its own type, and the generated Equals compares it before any field."),
            new QuizQuestion(
                "Why must equal records always give equal hash codes?",
                null,
                ["Dictionaries and sets use the hash code to decide where to look, then Equals to confirm", "So the hash codes can be saved in a file and reloaded", "Because GetHashCode is how == works", "They don't have to; it's only faster"],
                0,
                "If two equal values had different hash codes, a set would look in the wrong place and never find the match. Unit 3.2 shows this in action."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.8.c1", "What does equal mean for a class, a plain struct, a record and a record struct?", "Class: the same object. Plain struct: Equals compares the fields, and there's no ==. Record: == and Equals compare the type and every field. Record struct: == and Equals compare every field."),
            new RecapCard("2.9.8.c2", "How does a record compare each of its fields?", "The way the field's own type compares: numbers, strings, enums and records by value; classes and arrays by reference."),
            new RecapCard("2.9.8.c3", "Why is a == b false for two equal records in object variables?", "The compiler picks == from the variables' types, and object's == compares references. a.Equals(b) is true, because Equals is virtual."),
            new RecapCard("2.9.8.c4", "When do you need object.ReferenceEquals?", "When you care which object you have, not what it holds, such as finding the exact companion among several equal ones."),
        ],
    };

    private static LessonContent RefStructBasics() => new()
    {
        LessonId = "2.9.9",
        Concept = """
            Some values are only safe while a method is running. A **ref struct** is a struct that C# guarantees will only ever live on the stack (lesson 2.1.9): in a local variable or a parameter, never inside an object on the heap. The best-known ref structs are .NET's **`Span<T>`** and **`ReadOnlySpan<T>`**, which you met as `params ReadOnlySpan<int>` in lesson 1.13.5.

            **What a span is.** A **span** is a window onto a run of elements that already exist somewhere: a whole array, part of one, or the characters of a string. It doesn't copy them. Read through the window and you read the array; write through it and you change the array.

            ```
            int[] rolls = [4, 6, 2, 5, 3];
            Span<int> middle = rolls.AsSpan(1, 3);   // 6, 2, 5
            middle[0] = 9;                           // rolls is now 4, 9, 2, 5, 3
            ```

            Think of a magnifying glass held over a page of the quest log. It shows you lines 2 to 4 without copying them out, and if you write under the glass, you've written on the page.

            **Making and using spans:**

            - `rolls.AsSpan()` covers the whole array. `rolls.AsSpan(1, 3)` starts at index 1 and covers 3 elements.
            - `span.Slice(1, 3)` (a start and a length) and ranges such as `span[1..3]` cut a smaller window from a span, still without copying.
            - `span[i]`, `span.Length` and `foreach` work just as they do for arrays.
            - `span.ToArray()` copies the elements into a new array, for when you really do want a copy.
            - A string gives a `ReadOnlySpan<char>`: `"Z04-Q012".AsSpan(1, 2)` is the two characters `04`. A read-only span can't be written through, which keeps strings unchangeable (lesson 1.9.6). Its `ToString()` makes a new string from its characters, and `int.Parse` reads a number straight from it.

            Compare an array range: `rolls[1..4]` makes a **new array** holding copies (lesson 1.15.2). A span makes nothing new, so it's cheaper, and nothing is left for the garbage collector to clean up.

            **Why spans must stay on the stack.** A span can point into the middle of an array, or at memory inside a method's stack frame. If one could be stored in an object, it could outlive the memory it points at. So .NET declares spans as `ref struct`s, and C# enforces these rules on every ref struct:

            - It can't be a field of a class or of an ordinary struct: **CS8345**.
            - It can't be an array element: **CS0611**.
            - It can't be converted to `object`: **CS0029**. Nor can it be converted to an interface. Either would copy it into a box on the heap (lesson 2.9.10).
            - It can be a local variable, a parameter, a return value, or a field of another ref struct.

            **Writing your own.** Put `ref` before `struct`. A ref struct is the only kind of type that can have a span field, so it's how you wrap a span in methods of your own, such as a dice tray that totals the dice it's looking at. Add `readonly` (`readonly ref struct`) when its fields never change.

            **Errors to know:**

            - **CS8345**: Field or auto-implemented property cannot be of type 'System.Span<int>' unless it is an instance member of a ref struct.
            - **CS0611**: Array elements cannot be of type 'System.Span<int>'.
            - **CS0029**: Cannot implicitly convert type 'System.Span<int>' to 'object'.
            """,
        UnderTheHood = """
            **What a span holds.** A `Span<T>` is tiny: a reference to its first element, and a length. For `rolls.AsSpan(1, 3)`, that's a reference to `rolls[1]` and the number 3. Reading `middle[0]` follows the reference. There's no array object involved in the span itself, which is why a span can just as well point at a string's characters.

            **A reference into the middle of something.** An ordinary object reference always leads to the start of an object. A span's reference is a **managed pointer**, the kind `ref` parameters use (lesson 1.13.3), and it can lead into the middle of an array. The garbage collector can keep track of managed pointers only while they're on the stack. That's the real reason for `ref struct`: a type that holds a managed pointer must never reach the heap.

            **The compiler is the guard.** Nothing checks this while the program runs. The C# compiler refuses every way a ref struct could escape to the heap: fields of classes, array elements, boxing, being captured by a lambda (unit 3.6), and being kept alive across an `await` (unit 8.2). The same rules stop a method from returning a span over memory that disappears when the method returns.

            **Why it's fast.** Slicing a span does a little arithmetic and makes a new two-part value on the stack. Nothing is allocated, so the garbage collector never has to run because of it. Reading `"Z04-Q012"` with spans parses the digits where they already are, instead of making substrings first. Much of .NET's own text and number code is built on spans, and unit 13.3 gives them a whole unit.

            **Two kinds of window.** `Span<T>` allows writing; `ReadOnlySpan<T>` doesn't. A `Span<T>` converts to a `ReadOnlySpan<T>` automatically, never the other way. A string only ever gives a read-only span, so no span can break the rule that strings never change.
            """,
        Examples =
        [
            new WorkedExample(
                "A window, not a copy",
                """
                int[] rolls = [4, 6, 2, 5, 3];

                int[] copy = rolls[1..4];
                Span<int> window = rolls.AsSpan(1, 3);

                copy[0] = 100;
                window[0] = 9;

                Console.WriteLine($"rolls: {string.Join(", ", rolls)}");
                Console.WriteLine($"copy: {string.Join(", ", copy)}");
                Console.WriteLine($"window: {string.Join(", ", window.ToArray())}");
                Console.WriteLine($"window length: {window.Length}");
                """,
                """
                It prints:

                ```
                rolls: 4, 9, 2, 5, 3
                copy: 100, 2, 5
                window: 9, 2, 5
                window length: 3
                ```

                - `rolls[1..4]` is a range, so it makes a new array holding 6, 2 and 5. Setting `copy[0]` changes only the copy.
                - `rolls.AsSpan(1, 3)` covers the same three elements without copying them. Setting `window[0]` sets `rolls[1]`.
                - `string.Join` can't take a span, so `window.ToArray()` copies the window's elements into an array to print them.

                Try `Span<int> tail = window[1..];` and set `tail[0] = 7`. Which element of `rolls` changes?
                """),
            new WorkedExample(
                "Reading a quest ID without substrings",
                """
                string questId = "Z04-Q012";
                ReadOnlySpan<char> id = questId;

                ReadOnlySpan<char> zoneDigits = id.Slice(1, 2);
                ReadOnlySpan<char> questDigits = id[5..];

                int zone = int.Parse(zoneDigits);
                int quest = int.Parse(questDigits);

                Console.WriteLine($"Zone digits: {zoneDigits.ToString()}");
                Console.WriteLine($"Zone {zone}, quest {quest}");
                """,
                """
                It prints `Zone digits: 04`, then `Zone 4, quest 12`.

                - A string converts to a `ReadOnlySpan<char>` on its own. The span looks at the string's characters; it doesn't copy them.
                - `Slice(1, 2)` starts at index 1 and takes 2 characters: `04`. The range `[5..]` takes everything from index 5: `012`.
                - `int.Parse` reads a number straight from a span of characters. Leading zeros don't matter, so `04` is 4 and `012` is 12.
                - `ToString()` is the one place a new string is made, because `Console.WriteLine` needs one.

                Emberfall's quest IDs tell the truth: Z04-Q012 is zone 4, quest 12. Code that reads thousands of them is exactly where spans pay off.
                """),
            new WorkedExample(
                "A ref struct of your own",
                """
                int[] rolls = [3, 6, 1, 6, 4, 2];
                var tray = new DiceTray(rolls.AsSpan(0, 4));

                Console.WriteLine($"First four: total {tray.Total()}, highest {tray.Highest()}");
                tray.Reroll(2, 5);
                Console.WriteLine($"After the reroll: {string.Join(", ", rolls)}");

                ref struct DiceTray
                {
                    private readonly Span<int> _dice;

                    public DiceTray(Span<int> dice)
                    {
                        _dice = dice;
                    }

                    public int Total()
                    {
                        int total = 0;
                        foreach (int die in _dice)
                        {
                            total += die;
                        }
                        return total;
                    }

                    public int Highest()
                    {
                        int highest = 0;
                        foreach (int die in _dice)
                        {
                            highest = Math.Max(highest, die);
                        }
                        return highest;
                    }

                    public void Reroll(int index, int value) => _dice[index] = value;
                }
                """,
                """
                It prints `First four: total 16, highest 6`, then `After the reroll: 3, 6, 5, 6, 4, 2`.

                - `DiceTray` is a `ref struct`, so it's allowed a `Span<int>` field. It looks at the first four rolls: 3, 6, 1 and 6.
                - `Total` and `Highest` loop over the span just as they would over an array.
                - `Reroll` writes through the span, so the third roll in `rolls` itself becomes 5.
                - The field is `readonly`: the tray always looks at the same four dice. The dice themselves can still change, because they belong to the array.

                Change `ref struct` to `class` and read the CS8345 error. Then change it back and try declaring `DiceTray[] trays;` to see CS0611.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] health = [30, 40, 50];
                Span<int> last = health.AsSpan(1, 2);
                last[1] = 0;
                Console.WriteLine(string.Join(", ", health));
                """,
                "What does this print?",
                ["30, 40, 0", "30, 0, 50", "30, 40, 50", "0, 40, 50"],
                0,
                "The span covers health[1] and health[2]. Its index 1 is health[2], and writing through the span changes the array."),
            new PredictQuestion(
                """
                int[] gold = [5, 10, 15, 20];
                int[] copy = gold[1..3];
                Span<int> view = gold.AsSpan()[1..3];
                copy[0] = 99;
                view[1] = 77;
                Console.WriteLine(string.Join(", ", gold));
                """,
                "What does this print?",
                ["5, 10, 77, 20", "5, 99, 77, 20", "5, 99, 15, 20", "5, 10, 15, 20"],
                0,
                "A range on an array makes a new array, so 99 goes into the copy. A range on a span makes a smaller window, so view[1] is gold[2]."),
            new PredictQuestion(
                """
                var hero = new Hero();
                Console.WriteLine("Ready");

                class Hero
                {
                    public Span<int> Stats;
                }
                """,
                "What happens?",
                ["Error CS8345: a class can't have a Span field", "It prints Ready", "It prints Ready, then crashes when Stats is used", "Error CS0611"],
                0,
                "A class lives on the heap, and a span must never reach the heap. Only a ref struct can have a span field. CS0611 is the error for arrays of spans."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Heal through a window",
                Prompt = "The healer can only reach the three heroes at the back of the line, in slots 2 to 4, and heals each by 20. The program should print `50, 35, 60, 75, 80`, but `back` is a copy, so the party never heals. Make `back` a span over those slots instead, with `Span<int> back = party.AsSpan(2, 3);`.",
                StarterCode = """
                    int[] party = [50, 35, 40, 55, 60];
                    int[] back = party[2..5];

                    for (int i = 0; i < back.Length; i++)
                    {
                        back[i] += 20;
                    }

                    Console.WriteLine(string.Join(", ", party));
                    """,
                ExpectedOutput = "50, 35, 60, 75, 80",
                MustContain = ["party.AsSpan(2, 3)"],
                MustNotContain = ["party[2..5]"],
                Hint = "A range on an array makes a new array. A span covers the same elements without copying, so writing through it changes the party.",
                Solution = """
                    int[] party = [50, 35, 40, 55, 60];
                    Span<int> back = party.AsSpan(2, 3);

                    for (int i = 0; i < back.Length; i++)
                    {
                        back[i] += 20;
                    }

                    Console.WriteLine(string.Join(", ", party));
                    """,
            },
            new Exercise
            {
                Id = "2.9.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Read the quest ID",
                Prompt = "Quest IDs tell the truth: `Z07-Q031` is zone 7, quest 31. Take a span of the zone digits with `questId.AsSpan(1, 2)` and of the quest digits with `questId.AsSpan(5, 3)`, and read each number with `int.Parse`. It should print `Zone 7, quest 31`.",
                StarterCode = """
                    string questId = "Z07-Q031";

                    // Read the zone and quest numbers from the ID.
                    int zone = 0;
                    int quest = 0;

                    Console.WriteLine($"Zone {zone}, quest {quest}");
                    """,
                ExpectedOutput = "Zone 7, quest 31",
                MustContain = ["questId.AsSpan(1, 2)", "questId.AsSpan(5, 3)", "int.Parse("],
                MustNotContain = ["Substring", "= 7", "= 31"],
                Hint = "A string's AsSpan gives a ReadOnlySpan<char>, and int.Parse accepts one directly: int zone = int.Parse(questId.AsSpan(1, 2));",
                Solution = """
                    string questId = "Z07-Q031";

                    ReadOnlySpan<char> zoneDigits = questId.AsSpan(1, 2);
                    ReadOnlySpan<char> questDigits = questId.AsSpan(5, 3);
                    int zone = int.Parse(zoneDigits);
                    int quest = int.Parse(questDigits);

                    Console.WriteLine($"Zone {zone}, quest {quest}");
                    """,
            },
            new Exercise
            {
                Id = "2.9.9.e3",
                Tier = ExerciseTier.Core,
                Title = "A copy when you want one",
                Prompt = """
                    The fireball hits the whole pack for 20, and the report should show the wolves' health before and after:

                    ```
                    Before: 30, 45, 12
                    After: 10, 25, 0
                    ```

                    But `before` is the very same array, so both lines show the health after. Copy the elements out before the fireball, with `int[] before = wolves.ToArray();`.
                    """,
                StarterCode = """
                    int[] pack = [30, 45, 12];
                    Span<int> wolves = pack.AsSpan();
                    int[] before = pack;

                    for (int i = 0; i < wolves.Length; i++)
                    {
                        wolves[i] = Math.Max(0, wolves[i] - 20);
                    }

                    Console.WriteLine($"Before: {string.Join(", ", before)}");
                    Console.WriteLine($"After: {string.Join(", ", pack)}");
                    """,
                ExpectedOutput = "Before: 30, 45, 12\nAfter: 10, 25, 0",
                MustContain = ["int[] before = wolves.ToArray();"],
                MustNotContain = ["int[] before = pack;"],
                Hint = "The span and the array both lead to the same three numbers. ToArray is the span's way of making a real copy.",
                Solution = """
                    int[] pack = [30, 45, 12];
                    Span<int> wolves = pack.AsSpan();
                    int[] before = wolves.ToArray();

                    for (int i = 0; i < wolves.Length; i++)
                    {
                        wolves[i] = Math.Max(0, wolves[i] - 20);
                    }

                    Console.WriteLine($"Before: {string.Join(", ", before)}");
                    Console.WriteLine($"After: {string.Join(", ", pack)}");
                    """,
            },
            new Exercise
            {
                Id = "2.9.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Add up a span",
                Prompt = "The fight log holds three hits for each hero: Ayla's first, then Bram's. Write `int Total(ReadOnlySpan<int> hits)`, which adds up the hits it's given, and call it with a span of each hero's three: `log.AsSpan(0, 3)` and `log.AsSpan(3, 3)`. It should print `Ayla: 47` and `Bram: 38`.",
                StarterCode = """
                    int[] log = [12, 20, 15, 9, 17, 12];

                    Console.WriteLine($"Ayla: {Total(log)}");
                    Console.WriteLine($"Bram: {Total(log)}");

                    // Write Total here.
                    """,
                ExpectedOutput = "Ayla: 47\nBram: 38",
                MustContain = ["int Total(ReadOnlySpan<int> hits)", "log.AsSpan(0, 3)", "log.AsSpan(3, 3)"],
                MustNotContain = ["47", "38"],
                Hint = "Loop over the span with foreach, as you would over an array. A Span<int> converts to a ReadOnlySpan<int> on its own, so the calls need no extra work.",
                Solution = """
                    int[] log = [12, 20, 15, 9, 17, 12];

                    Console.WriteLine($"Ayla: {Total(log.AsSpan(0, 3))}");
                    Console.WriteLine($"Bram: {Total(log.AsSpan(3, 3))}");

                    int Total(ReadOnlySpan<int> hits)
                    {
                        int total = 0;
                        foreach (int hit in hits)
                        {
                            total += hit;
                        }
                        return total;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Just the name",
                Prompt = "Titles are written as a name, a comma, then the title. Print just the name of each hero: find the comma with `text.IndexOf(',')`, cut the span up to it with a range, and make a string with `ToString()`. It should print `Name: Ayla` and `Name: Torvald`.",
                StarterCode = """
                    string[] titles = ["Ayla, the Ember-Sworn", "Torvald, Keeper of Waystones"];

                    foreach (string title in titles)
                    {
                        ReadOnlySpan<char> text = title;
                        // Print the name before the comma.
                    }
                    """,
                ExpectedOutput = "Name: Ayla\nName: Torvald",
                MustContain = ["text.IndexOf(',')", "ToString()"],
                MustNotContain = ["Substring", "Split"],
                Hint = "IndexOf gives the comma's index. The range [..comma] runs from the start up to, but not including, that index.",
                Solution = """
                    string[] titles = ["Ayla, the Ember-Sworn", "Torvald, Keeper of Waystones"];

                    foreach (string title in titles)
                    {
                        ReadOnlySpan<char> text = title;
                        int comma = text.IndexOf(',');
                        Console.WriteLine($"Name: {text[..comma].ToString()}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Your own ref struct",
                Prompt = """
                    Write `ref struct HealthBars`, which looks at a `Span<int>` of hit points. It needs:

                    - a constructor that takes the span and keeps it in a `private readonly Span<int>` field;
                    - `public int Alive()`, which counts the entries above 0;
                    - `public void HitAll(int damage)`, which takes the damage off every entry, but never below 0.

                    It should print:

                    ```
                    Alive: 3
                    After the fireball: 0, 5, 22
                    Alive: 2
                    ```
                    """,
                StarterCode = """
                    int[] wolves = [8, 25, 42];
                    var pack = new HealthBars(wolves);

                    Console.WriteLine($"Alive: {pack.Alive()}");
                    pack.HitAll(20);
                    Console.WriteLine($"After the fireball: {string.Join(", ", wolves)}");
                    Console.WriteLine($"Alive: {pack.Alive()}");

                    // Write ref struct HealthBars here.
                    """,
                ExpectedOutput = "Alive: 3\nAfter the fireball: 0, 5, 22\nAlive: 2",
                MustContain = ["ref struct HealthBars", "Span<int>"],
                Hint = "An int[] converts to a Span<int> on its own, so new HealthBars(wolves) passes the array as a span. HitAll needs a for loop, because it writes to each element: _health[i] = Math.Max(0, _health[i] - damage);",
                Solution = """
                    int[] wolves = [8, 25, 42];
                    var pack = new HealthBars(wolves);

                    Console.WriteLine($"Alive: {pack.Alive()}");
                    pack.HitAll(20);
                    Console.WriteLine($"After the fireball: {string.Join(", ", wolves)}");
                    Console.WriteLine($"Alive: {pack.Alive()}");

                    ref struct HealthBars
                    {
                        private readonly Span<int> _health;

                        public HealthBars(Span<int> health)
                        {
                            _health = health;
                        }

                        public int Alive()
                        {
                            int alive = 0;
                            foreach (int hp in _health)
                            {
                                if (hp > 0)
                                {
                                    alive++;
                                }
                            }
                            return alive;
                        }

                        public void HitAll(int damage)
                        {
                            for (int i = 0; i < _health.Length; i++)
                            {
                                _health[i] = Math.Max(0, _health[i] - damage);
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Window or copy?",
                Prompt = """
                    Without running it, work out what this prints, and print the same line.

                    ```
                    int[] gold = [10, 20, 30, 40];
                    int[] chest = gold[..2];
                    Span<int> purse = gold.AsSpan(2, 2);

                    chest[0] += 5;
                    purse[0] += 5;
                    purse[1] = chest[0];

                    Console.WriteLine(string.Join(" ", gold));
                    ```
                    """,
                StarterCode = "// Print what the program in the prompt prints.\n",
                ExpectedOutput = "10 20 35 15",
                MustNotContain = ["AsSpan", "+="],
                Hint = "chest is a new array with copies of the first two. purse is a window onto the last two, so writing through it changes gold.",
                Solution = "Console.WriteLine(\"10 20 35 15\");",
            },
            new Exercise
            {
                Id = "2.9.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Read the character sheet",
                Prompt = """
                    A character sheet is saved as one line of `name=value` pairs, separated by `;`. Read it with spans, making no substrings: print each stat as it's read, then the total. It should print:

                    ```
                    Might: 12
                    Finesse: 9
                    Lore: 15
                    Will: 7
                    Vigour: 11
                    Total: 54
                    ```

                    One way: keep a `ReadOnlySpan<char> rest` of what's still unread. While `rest.IndexOf(';')` finds a separator, read the pair before it and move `rest` past it; the last pair has no `;` after it. Write a local function `int ReadStat(ReadOnlySpan<char> pair)` that finds the `=`, parses the number after it, prints the line and returns the value.
                    """,
                StarterCode = """
                    string sheet = "Might=12;Finesse=9;Lore=15;Will=7;Vigour=11";

                    // Read each stat with spans, print it, then print the total.
                    """,
                ExpectedOutput = "Might: 12\nFinesse: 9\nLore: 15\nWill: 7\nVigour: 11\nTotal: 54",
                MustContain = ["ReadOnlySpan<char>", "IndexOf(';')", "int.Parse("],
                MustNotContain = ["Split", "Substring"],
                Hint = "rest[..end] is the pair before the separator, and rest[(end + 1)..] is everything after it. In ReadStat, pair[..equals] is the name and pair[(equals + 1)..] is the number.",
                Solution = """
                    string sheet = "Might=12;Finesse=9;Lore=15;Will=7;Vigour=11";
                    ReadOnlySpan<char> rest = sheet;
                    int total = 0;

                    int end = rest.IndexOf(';');
                    while (end >= 0)
                    {
                        total += ReadStat(rest[..end]);
                        rest = rest[(end + 1)..];
                        end = rest.IndexOf(';');
                    }
                    total += ReadStat(rest);

                    Console.WriteLine($"Total: {total}");

                    int ReadStat(ReadOnlySpan<char> pair)
                    {
                        int equals = pair.IndexOf('=');
                        int value = int.Parse(pair[(equals + 1)..]);
                        Console.WriteLine($"{pair[..equals].ToString()}: {value}");
                        return value;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.9.d1",
                Prompt = "Each hero rolled three dice, all kept in one array, so this should print `Ayla: 13` and `Bram: 9`. The compiler says **CS0611**: Array elements cannot be of type 'System.Span<int>'. An array lives on the heap, so it can't hold spans. Make each hero's span where it's used instead.",
                BrokenCode = """
                    int[] dice = [6, 4, 3, 2, 5, 2];
                    string[] heroes = ["Ayla", "Bram"];
                    Span<int>[] hands = [dice.AsSpan(0, 3), dice.AsSpan(3, 3)];

                    for (int i = 0; i < heroes.Length; i++)
                    {
                        Console.WriteLine($"{heroes[i]}: {Sum(hands[i])}");
                    }

                    int Sum(Span<int> hand)
                    {
                        int total = 0;
                        foreach (int die in hand)
                        {
                            total += die;
                        }
                        return total;
                    }
                    """,
                ExpectedOutput = "Ayla: 13\nBram: 9",
                Hint = "Hero i's dice start at index i * 3. Delete the hands array and pass dice.AsSpan(i * 3, 3) to Sum.",
                Solution = """
                    int[] dice = [6, 4, 3, 2, 5, 2];
                    string[] heroes = ["Ayla", "Bram"];

                    for (int i = 0; i < heroes.Length; i++)
                    {
                        Console.WriteLine($"{heroes[i]}: {Sum(dice.AsSpan(i * 3, 3))}");
                    }

                    int Sum(Span<int> hand)
                    {
                        int total = 0;
                        foreach (int die in hand)
                        {
                            total += die;
                        }
                        return total;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.9.d2",
                Prompt = "This should print `The ward holds 3 runes, strongest 9`. The compiler says **CS8345**: Field or auto-implemented property cannot be of type 'System.Span<int>' unless it is an instance member of a ref struct. A `Ward` only lives while the spell is being cast, so it doesn't need the heap.",
                BrokenCode = """
                    int[] runes = [4, 9, 2];
                    var ward = new Ward(runes);
                    Console.WriteLine($"The ward holds {ward.Count} runes, strongest {ward.Strongest()}");

                    class Ward
                    {
                        private readonly Span<int> _runes;

                        public Ward(Span<int> runes)
                        {
                            _runes = runes;
                        }

                        public int Count => _runes.Length;

                        public int Strongest()
                        {
                            int strongest = 0;
                            foreach (int rune in _runes)
                            {
                                strongest = Math.Max(strongest, rune);
                            }
                            return strongest;
                        }
                    }
                    """,
                ExpectedOutput = "The ward holds 3 runes, strongest 9",
                Hint = "Only one kind of type may have a span field. Change what kind of type Ward is.",
                Solution = """
                    int[] runes = [4, 9, 2];
                    var ward = new Ward(runes);
                    Console.WriteLine($"The ward holds {ward.Count} runes, strongest {ward.Strongest()}");

                    ref struct Ward
                    {
                        private readonly Span<int> _runes;

                        public Ward(Span<int> runes)
                        {
                            _runes = runes;
                        }

                        public int Count => _runes.Length;

                        public int Strongest()
                        {
                            int strongest = 0;
                            foreach (int rune in _runes)
                            {
                                strongest = Math.Max(strongest, rune);
                            }
                            return strongest;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a `Span<int>`?",
                null,
                ["A window onto ints that already exist, such as part of an array", "A new array holding a copy of part of another", "A list of ints that can grow", "A class that keeps ints safe on the heap"],
                0,
                "A span copies nothing. Reading and writing through it uses the elements it looks at."),
            new QuizQuestion(
                "You write `rolls.AsSpan(1, 2)[0] = 6;`. What changes?",
                null,
                ["rolls[1]", "rolls[0]", "Nothing: the span is a copy", "A new array made by AsSpan"],
                0,
                "The span starts at index 1 of rolls, so its index 0 is rolls[1], and writing through the span writes to the array."),
            new QuizQuestion(
                "Why can't a class have a `Span<int>` field?",
                null,
                ["A class lives on the heap, and a ref struct must only ever live on the stack (CS8345)", "Spans are too large for fields", "Fields must be readonly, and spans can't be", "Only static fields can hold spans"],
                0,
                "Only another ref struct can hold a span field, because it obeys the same stack-only rules."),
            new QuizQuestion(
                "Which of these is allowed?",
                null,
                ["A Span<int> field in a ref struct", "An array of Span<int>", "object box = span;", "A Span<int> property in a class"],
                0,
                "Arrays of spans are CS0611, converting to object is CS0029, and a span in a class is CS8345. A ref struct may hold one."),
            new QuizQuestion(
                "`id` is the string `\"Z04-Q012\"`. How do you read the number at index 1, two characters long, without making a substring?",
                null,
                ["int.Parse(id.AsSpan(1, 2))", "int.Parse(id[1..3])", "(int)id.AsSpan(1, 2)", "id.AsSpan(1, 2).Length"],
                0,
                "A range on a string makes a new string. AsSpan looks at the characters where they are, and int.Parse reads from a span directly."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.9.c1", "What is a span?", "A window onto elements that already exist, such as part of an array or a string's characters. Reading and writing through it uses those elements; nothing is copied."),
            new RecapCard("2.9.9.c2", "What is a ref struct?", "A struct that can only live on the stack: in locals, parameters, return values and other ref structs, never in a class's field, an array or an object."),
            new RecapCard("2.9.9.c3", "rolls[1..4] or rolls.AsSpan(1, 3): which copies?", "The array range makes a new array with copies. The span copies nothing: writing through it changes rolls."),
            new RecapCard("2.9.9.c4", "How do you get a string or a number from a ReadOnlySpan<char>?", "span.ToString() makes a new string from its characters, and int.Parse(span) reads a number straight from it."),
        ],
    };

    private static LessonContent BoxingAndUnboxing() => new()
    {
        LessonId = "2.9.10",
        Concept = """
            Lesson 2.6.9 showed that an `object` variable can hold anything at all, numbers included. But an `int` holds its value itself, and an `object` variable holds a reference (lesson 2.9.1). So how does `object stored = 25;` work? C# copies the 25 into a small new object on the heap, called a **box**, and `stored` refers to the box. That's **boxing**. Taking the value back out again is **unboxing**.

            ```
            int gold = 25;
            object stored = gold;      // boxing: a copy of 25 goes into a new box
            int back = (int)stored;    // unboxing: the 25 is copied back out
            ```

            Think of the courier at the waystone, who only carries sealed tubes. To send a number, you write it on a slip, roll it into a tube and mark the tube "number". The courier never looks inside. Whoever opens it has to say what they expect: ask for a number and you get one; ask for a map and the clerk refuses. And the slip is a copy: if you change your own note afterwards, the one in the tube doesn't change.

            **The rules:**

            - **Boxing is automatic.** It happens whenever a value type is converted to `object`, or to an interface it implements. A struct stored in an interface variable is boxed.
            - **Unboxing needs a cast**, and the cast must name the very type that went in. `(int)stored` works. `(long)stored` crashes, even though an int would fit in a long. To get a long, unbox first, then convert: `(long)(int)stored`.
            - **Ask first with `is`.** `if (stored is int gold)` unboxes only when the box holds an int (lesson 2.7.4). It's the safe way when you don't know what's inside.
            - **The box is a copy.** Change `gold` afterwards and the box still holds 25. Change a struct through an interface variable, and you change the boxed copy, not the original.
            - **`==` on two `object`s compares references.** `object a = 5; object b = 5;` makes two boxes, so `a == b` is false. `a.Equals(b)` looks inside the boxes and says true.

            **Where boxing hides.** You rarely write `object` yourself, but boxing happens whenever a value meets something that takes objects:

            - a method with an `object` parameter, or an `object[]` array;
            - `Console.WriteLine("{0} gold", gold)`, whose values are objects (lesson 1.9.11);
            - a struct stored in an interface variable;
            - calling `GetType()` on a struct, or a `ToString`, `Equals` or `GetHashCode` the struct doesn't override.

            String interpolation doesn't box, and neither do generic types and methods (unit 2.14), such as `List<int>` (unit 3.1). Older code uses `ArrayList`, from `System.Collections`, which stores every element as an `object`: that's one reason it fell out of use.

            **Why it matters.** Every box is a new object for the garbage collector. One is nothing; a million in a game loop is real work. More often, though, boxing bites as a bug: a copy that took the change you meant for the original, or an unboxing cast that crashes.

            **Errors to know:**

            - **CS0266**: Cannot implicitly convert type 'object' to 'int'. An explicit conversion exists (are you missing a cast?), from `int gold = stored;`. Unboxing must be written.
            - **InvalidCastException** (Unable to cast object of type 'System.Int32' to type 'System.Int64'), when the cast names a different type from the one in the box.
            - **NullReferenceException**, when there's no box at all: `(int)stored` where `stored` is null. The compiler warns first with **CS8605**: Unboxing a possibly null value.
            """,
        UnderTheHood = """
            **Two instructions.** Boxing compiles to the IL instruction `box`: make a new object on the heap, copy the value's bytes into it, and hand back a reference. Unboxing compiles to `unbox.any`: check the type the box holds against the type you asked for, then copy the bytes back out.

            **What a box looks like.** A box is laid out like any other object (lesson 2.1.9): an 8-byte header, an 8-byte pointer to the type's information, then the value. A boxed `int` has 4 bytes of data but takes 24 bytes, because no object in a 64-bit process is smaller than that. The type pointer is how a box knows what it holds: `stored.GetType()` says `Int32`, and `is int` can check.

            **Why unboxing is so strict.** Unboxing doesn't convert anything. It checks the type and copies bytes. An int is 4 bytes and a long is 8, so there's nothing sensible to copy, and the runtime throws instead. Turning an int into a long is a separate step, which the compiler can only add when it knows the value is an int. That's what `(long)(int)stored` says: unbox the int, then widen it.

            **Method calls on structs.** C# avoids boxing when it can. When a struct overrides `ToString`, a call goes straight to the override, with no box. When it doesn't, the only version is the one inherited from `ValueType`, which needs an object, so the value is boxed first. `GetType()` belongs to `object` and isn't virtual, so calling it on a struct always boxes.

            **Interfaces.** An interface variable holds a reference, so a struct has to be boxed to go in one. Every call through that variable then works on the box. Generic methods (unit 2.14) can call an interface's members on a struct without the box, which is how .NET's own collections compare ints without boxing them.

            **Garbage.** Most boxes are thrown away moments after they're made, and the garbage collector is good at clearing short-lived objects. Still, it's work that didn't need doing. Unit 13.2 shows how to find allocations like these, and unit 13.4 how to measure them, when speed really matters.
            """,
        Examples =
        [
            new WorkedExample(
                "A box holds a copy",
                """
                int gold = 25;
                object stored = gold;
                gold += 100;
                Console.WriteLine($"gold: {gold}, stored: {stored}");

                int back = (int)stored;
                Console.WriteLine($"back: {back}");
                Console.WriteLine($"stored holds an {stored.GetType().Name}");
                """,
                """
                It prints `gold: 125, stored: 25`, then `back: 25` and `stored holds an Int32`.

                - `object stored = gold;` boxes a copy of 25. Adding 100 to `gold` afterwards changes the variable, not the box.
                - `(int)stored` unboxes: it checks that the box holds an int, then copies the 25 out.
                - The box remembers its type, so `GetType()` reports `Int32`, the .NET name behind `int`.

                Try `long big = (long)stored;` and run it. It crashes with an InvalidCastException, because the box holds an int, not a long. `(long)(int)stored` works.
                """),
            new WorkedExample(
                "Loot of every kind",
                """
                object[] drops = [12, "Wolf pelt", 7, "Fang", 3.5];
                int gold = 0;

                foreach (object drop in drops)
                {
                    if (drop is int coins)
                    {
                        gold += coins;
                    }
                    else if (drop is string item)
                    {
                        Console.WriteLine($"Item: {item}");
                    }
                    else
                    {
                        Console.WriteLine($"Something else: {drop}");
                    }
                }

                Console.WriteLine($"Gold: {gold}");
                """,
                """
                It prints `Item: Wolf pelt`, `Item: Fang`, `Something else: 3.5` and `Gold: 19`.

                - An `object[]` can hold anything. The strings go in as references, as they are. The 12, the 7 and the 3.5 are value types, so each is boxed.
                - `drop is int coins` checks the box and unboxes it in one go. A string isn't an int, and neither is the double 3.5, so those fall through to the other branches.
                - Interpolating `{drop}` calls `ToString` on whatever is there, so the double prints as `3.5`.

                Try replacing the whole `if` with `gold += (int)drop;`. It crashes on `"Wolf pelt"`, because a string can't be unboxed as an int.
                """),
            new WorkedExample(
                "The change that went into the box",
                """
                var counter = new KillCounter();
                IKillCounter tracked = counter;

                tracked.Add();
                tracked.Add();
                counter.Add();

                Console.WriteLine($"counter: {counter.Count}, tracked: {tracked.Count}");

                interface IKillCounter
                {
                    int Count { get; }
                    void Add();
                }

                struct KillCounter : IKillCounter
                {
                    public int Count { get; private set; }

                    public void Add() => Count++;
                }
                """,
                """
                It prints `counter: 1, tracked: 2`.

                - `KillCounter` is a struct, and an interface variable holds a reference, so `IKillCounter tracked = counter;` boxes a copy of the counter, at 0.
                - The two calls through `tracked` change the box. The call on `counter` changes the original. From then on they're two separate counters.

                This is the copy trap of lesson 2.9.2, hidden behind an interface. Change `struct` to `class` and run it again: now there's one counter, and both lines say 3.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int level = 3;
                object saved = level;
                level = 7;
                Console.WriteLine(saved);
                """,
                "What does this print?",
                ["3", "7", "0", "Error: an int can't be stored in an object"],
                0,
                "Boxing copies the value into the box. Changing level afterwards doesn't reach the copy."),
            new PredictQuestion(
                """
                object a = 10;
                object b = 10;
                Console.WriteLine(a == b);
                Console.WriteLine(a.Equals(b));
                """,
                "What does this print?",
                ["False, then True", "True, then True", "False, then False", "True, then False"],
                0,
                "Each line boxes its own 10, so a and b refer to two different boxes, and == on object compares references. Equals is virtual, so it runs Int32's version, which compares the numbers."),
            new PredictQuestion(
                """
                object loot = 40;
                long gold = (long)loot;
                Console.WriteLine(gold);
                """,
                "What happens?",
                ["It crashes with an InvalidCastException", "It prints 40", "Error CS0266", "It prints 0"],
                0,
                "The box holds an int, and unboxing must name the type that went in. (long)(int)loot would unbox the int, then widen it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Unbox it",
                Prompt = "The quest reward was stored as an `object`. This should print `Gold: 100`, but the compiler says **CS0266**: Cannot implicitly convert type 'object' to 'int'. An explicit conversion exists (are you missing a cast?). Unbox the reward with a cast.",
                StarterCode = """
                    object reward = 75;
                    int gold = reward;
                    Console.WriteLine($"Gold: {gold + 25}");
                    """,
                ExpectedOutput = "Gold: 100",
                MustContain = ["(int)reward"],
                MustNotContain = ["100"],
                Hint = "Unboxing is never automatic. Write the type that's in the box, in brackets, in front of the variable.",
                Solution = """
                    object reward = 75;
                    int gold = (int)reward;
                    Console.WriteLine($"Gold: {gold + 25}");
                    """,
            },
            new Exercise
            {
                Id = "2.9.10.e2",
                Tier = ExerciseTier.Core,
                Title = "The type that went in",
                Prompt = "The XP needed for one level at the cap was saved as an `int` in an `object`. The save file keeps lifetime totals as `long`s, so the program works out the XP for 25 such levels as a `long`. This should print `Lifetime XP: 1025000`, but it crashes with **InvalidCastException**: Unable to cast object of type 'System.Int32' to type 'System.Int64'. Unbox it as an int first, then convert it: `(long)(int)savedXp`.",
                StarterCode = """
                    object savedXp = 41000;
                    long lifetimeXp = (long)savedXp * 25;
                    Console.WriteLine($"Lifetime XP: {lifetimeXp}");
                    """,
                ExpectedOutput = "Lifetime XP: 1025000",
                MustContain = ["(int)savedXp"],
                MustNotContain = ["1025000"],
                Hint = "Unboxing only checks the type and copies the value out; it never converts. Get the int out of the box, and then let the long cast widen it.",
                Solution = """
                    object savedXp = 41000;
                    long lifetimeXp = (long)(int)savedXp * 25;
                    Console.WriteLine($"Lifetime XP: {lifetimeXp}");
                    """,
            },
            new Exercise
            {
                Id = "2.9.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Ask before you unbox",
                Prompt = "The drops are a mix of gold amounts and items. This should add up the gold and print `Gold: 50`, but it crashes with an **InvalidCastException** when it reaches `\"Wolf pelt\"`. Use `is int` to add only the drops that really are ints.",
                StarterCode = """
                    object[] drops = [15, "Wolf pelt", 30, "Cracked fang", 5];
                    int gold = 0;

                    foreach (object drop in drops)
                    {
                        gold += (int)drop;
                    }

                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 50",
                MustContain = ["is int"],
                MustNotContain = ["(int)drop", "50"],
                Hint = "A declaration pattern tests and unboxes in one go: if (drop is int coins) gives you coins only when the box holds an int.",
                Solution = """
                    object[] drops = [15, "Wolf pelt", 30, "Cracked fang", 5];
                    int gold = 0;

                    foreach (object drop in drops)
                    {
                        if (drop is int coins)
                        {
                            gold += coins;
                        }
                    }

                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "2.9.10.e4",
                Tier = ExerciseTier.Core,
                Title = "No boxes needed",
                Prompt = "This prints the right total, `Total: 17`, but every roll is boxed into an `object[]` and unboxed again in the loop. The rolls are all ints, so make the array an `int[]` and the loop variable an `int`. The cast is no longer needed.",
                StarterCode = """
                    object[] rolls = [4, 6, 2, 5];
                    int total = 0;

                    foreach (object roll in rolls)
                    {
                        total += (int)roll;
                    }

                    Console.WriteLine($"Total: {total}");
                    """,
                ExpectedOutput = "Total: 17",
                MustContain = ["int[] rolls"],
                MustNotContain = ["object", "(int)"],
                Hint = "An int[] stores the numbers themselves, side by side, with no boxes. Change the array's type and the foreach variable's type, then delete the cast.",
                Solution = """
                    int[] rolls = [4, 6, 2, 5];
                    int total = 0;

                    foreach (int roll in rolls)
                    {
                        total += roll;
                    }

                    Console.WriteLine($"Total: {total}");
                    """,
            },
            new Exercise
            {
                Id = "2.9.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Look inside the boxes",
                Prompt = "Both runes are 7, so this should print `The rune fits the lock.` It prints `Wrong rune.`, because `==` on two `object` variables asks whether they're the same box. Compare the values inside with `Equals` instead.",
                StarterCode = """
                    object found = 7;
                    object lockRune = 7;

                    if (found == lockRune)
                    {
                        Console.WriteLine("The rune fits the lock.");
                    }
                    else
                    {
                        Console.WriteLine("Wrong rune.");
                    }
                    """,
                ExpectedOutput = "The rune fits the lock.",
                MustContain = [".Equals("],
                MustNotContain = ["=="],
                Hint = "== is picked by the compiler from the variables' types, and for object it compares references. Equals is virtual, so it runs the version for whatever is in the box.",
                Solution = """
                    object found = 7;
                    object lockRune = 7;

                    if (found.Equals(lockRune))
                    {
                        Console.WriteLine("The rune fits the lock.");
                    }
                    else
                    {
                        Console.WriteLine("Wrong rune.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One quiver",
                Prompt = "The archer shoots 3 arrows and then 2, so this should print `Arrows left: 15`. It prints 20. `Quiver` is a struct, so storing it in the `IAmmo` variable boxed a copy, and the copy took the shots. A quiver is one thing the archer carries, so give it an identity: make it a class.",
                StarterCode = """
                    var quiver = new Quiver(20);
                    IAmmo ammo = quiver;
                    ammo.Spend(3);
                    ammo.Spend(2);
                    Console.WriteLine($"Arrows left: {quiver.Arrows}");

                    interface IAmmo
                    {
                        void Spend(int count);
                    }

                    struct Quiver : IAmmo
                    {
                        public int Arrows { get; private set; }

                        public Quiver(int arrows)
                        {
                            Arrows = arrows;
                        }

                        public void Spend(int count) => Arrows -= count;
                    }
                    """,
                ExpectedOutput = "Arrows left: 15",
                MustContain = ["class Quiver"],
                MustNotContain = ["struct Quiver"],
                Hint = "A class is already a reference type, so nothing is boxed: the interface variable and quiver refer to the same object.",
                Solution = """
                    var quiver = new Quiver(20);
                    IAmmo ammo = quiver;
                    ammo.Spend(3);
                    ammo.Spend(2);
                    Console.WriteLine($"Arrows left: {quiver.Arrows}");

                    interface IAmmo
                    {
                        void Spend(int count);
                    }

                    class Quiver : IAmmo
                    {
                        public int Arrows { get; private set; }

                        public Quiver(int arrows)
                        {
                            Arrows = arrows;
                        }

                        public void Spend(int count) => Arrows -= count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Which ones are boxed?",
                Prompt = """
                    Every value type in an `object[]` sits in a box of its own; a reference type goes in as it is. For each piece of save data, print its type's `Name` and `boxed` when it's a value type, or `not boxed` when it isn't. Use `GetType()` and `IsValueType`. It should print:

                    ```
                    Int32: boxed
                    String: not boxed
                    Double: boxed
                    Boolean: boxed
                    Char: boxed
                    ```
                    """,
                StarterCode = """
                    object[] saveData = [42, "Ayla", 3.5, true, 'R'];

                    // Print each value's type name, and whether it's in a box.
                    """,
                ExpectedOutput = "Int32: boxed\nString: not boxed\nDouble: boxed\nBoolean: boxed\nChar: boxed",
                MustContain = ["GetType()", "IsValueType"],
                MustNotContain = ["Int32", "Boolean"],
                Hint = "Loop over the array. value.GetType() gives the type of what's really there; its Name is the short name and IsValueType says which family it's in. A ?: picks the word.",
                Solution = """
                    object[] saveData = [42, "Ayla", 3.5, true, 'R'];

                    foreach (object value in saveData)
                    {
                        Type type = value.GetType();
                        string kind = type.IsValueType ? "boxed" : "not boxed";
                        Console.WriteLine($"{type.Name}: {kind}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Reading the combat log",
                Prompt = """
                    An old combat log stores its entries as objects. Go through it, describe each entry and keep totals:

                    - an `int` is damage: print it as `14 damage`, and add it to the total;
                    - a `string` is a line of story: print it as it is;
                    - a `Coins` is loot: print `Looted 0g 35s`, and add it to the loot;
                    - a `bool` is a critical-hit roll: print `Critical hit!` for true, and count it, or `A glancing blow.` for false.

                    Finish with the totals, the loot as coins. It should print:

                    ```
                    14 damage
                    The wolf snarls.
                    Looted 0g 35s
                    9 damage
                    Critical hit!
                    Looted 1g 20s
                    A glancing blow.
                    21 damage
                    Total damage: 44, loot: 1g 55s, crits: 1
                    ```
                    """,
                StarterCode = """
                    object[] log = [14, "The wolf snarls.", new Coins(0, 35), 9, true, new Coins(1, 20), false, 21];

                    // Describe each entry, keep the totals, then print the summary.

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
                ExpectedOutput = "14 damage\nThe wolf snarls.\nLooted 0g 35s\n9 damage\nCritical hit!\nLooted 1g 20s\nA glancing blow.\n21 damage\nTotal damage: 44, loot: 1g 55s, crits: 1",
                MustContain = ["is int", "is Coins", "is bool"],
                MustNotContain = ["44"],
                Hint = "One if / else if chain of declaration patterns, one branch per type. A record struct in an object is boxed too, so is Coins coins unboxes it. Keep the loot as a number of silver, and build a Coins from it at the end with / 100 and % 100.",
                Solution = """
                    object[] log = [14, "The wolf snarls.", new Coins(0, 35), 9, true, new Coins(1, 20), false, 21];

                    int damage = 0;
                    int lootSilver = 0;
                    int crits = 0;

                    foreach (object entry in log)
                    {
                        if (entry is int hit)
                        {
                            damage += hit;
                            Console.WriteLine($"{hit} damage");
                        }
                        else if (entry is string line)
                        {
                            Console.WriteLine(line);
                        }
                        else if (entry is Coins coins)
                        {
                            lootSilver += coins.TotalSilver;
                            Console.WriteLine($"Looted {coins}");
                        }
                        else if (entry is bool critical)
                        {
                            if (critical)
                            {
                                crits++;
                            }
                            Console.WriteLine(critical ? "Critical hit!" : "A glancing blow.");
                        }
                    }

                    var loot = new Coins(lootSilver / 100, lootSilver % 100);
                    Console.WriteLine($"Total damage: {damage}, loot: {loot}, crits: {crits}");

                    readonly record struct Coins(int Gold, int Silver)
                    {
                        public int TotalSilver => Gold * 100 + Silver;

                        public override string ToString() => $"{Gold}g {Silver}s";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.10.d1",
                Prompt = "The rested bonus was saved as a `double`, so this should print `Rested bonus: x1.5`. It crashes with **InvalidCastException**: Unable to cast object of type 'System.Double' to type 'System.Single'.",
                BrokenCode = """
                    object saved = 1.5;   // the rested XP bonus, saved as a double
                    float bonus = (float)saved;
                    Console.WriteLine($"Rested bonus: x{bonus}");
                    """,
                ExpectedOutput = "Rested bonus: x1.5",
                Hint = "A literal like 1.5 is a double, so the box holds a double. Unboxing must name exactly that type.",
                Solution = """
                    object saved = 1.5;   // the rested XP bonus, saved as a double
                    double bonus = (double)saved;
                    Console.WriteLine($"Rested bonus: x{bonus}");
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.10.d2",
                Prompt = "There's no bonus this time, so this should print `Gold: 20`. It crashes with **NullReferenceException**, because there's no box to unbox (the compiler warned with **CS8605**: Unboxing a possibly null value). Use `is int` so that a missing bonus counts as 0.",
                BrokenCode = """
                    object? bonus = null;
                    int gold = 20 + (int)bonus;
                    Console.WriteLine($"Gold: {gold}");
                    """,
                ExpectedOutput = "Gold: 20",
                Hint = "null is never an int, so bonus is int extra is false for it. A ?: can choose extra when the test passes and 0 when it doesn't.",
                Solution = """
                    object? bonus = null;
                    int gold = 20 + (bonus is int extra ? extra : 0);
                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is boxing?",
                null,
                ["Copying a value type into a new object on the heap, so it can be used as an object", "Turning a class into a struct", "Locking a variable so it can't change", "Converting an int into a long"],
                0,
                "It happens automatically whenever a value type is converted to object or to an interface. The box holds a copy of the value."),
            new QuizQuestion(
                "`object box = 5;` What does `long n = (long)box;` do?",
                null,
                ["It crashes with InvalidCastException: the box holds an int, and unboxing must name that type", "It sets n to 5", "It's error CS0266", "It sets n to 0"],
                0,
                "Unboxing only checks the type and copies the value; it never converts. Write (long)(int)box to unbox and then widen."),
            new QuizQuestion(
                "`int level = 4;` Which of these lines boxes `level`?",
                null,
                ["object saved = level;", "int copy = level;", "long big = level;", "string text = $\"{level}\";"],
                0,
                "Converting to object makes a box. Copying to another int copies the value, widening to long is a plain conversion, and interpolation formats the int without boxing it."),
            new QuizQuestion(
                "`object a = 5; object b = 5;` Why is `a == b` false?",
                null,
                ["== on object compares references, and each line made its own box", "5 and 5 are different numbers once boxed", "Boxed values are always unequal", "== can't be used on objects"],
                0,
                "The compiler picks == from the variables' types. For object it means \"the same object?\". a.Equals(b) compares the values inside and says true."),
            new QuizQuestion(
                "A struct implements `IAmmo`. You store it in an `IAmmo` variable and call a method that changes it. What happens to the original struct?",
                null,
                ["Nothing: the interface variable refers to a boxed copy", "It changes too, because interfaces share", "It's a compile error", "The original is boxed as well, so both change"],
                0,
                "Storing a struct in an interface variable boxes a copy. Every call through the interface changes that copy."),
            new QuizQuestion(
                "What's the safe way to get an int out of an `object` when you're not sure it holds one?",
                null,
                ["if (thing is int number)", "int number = (int)thing;", "int number = thing;", "int number = thing as int;"],
                0,
                "The pattern checks first and only unboxes when the box holds an int. The cast crashes on anything else, the plain assignment is CS0266, and as can't produce an int, because it needs a type that can be null."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.10.c1", "What are boxing and unboxing?", "Boxing copies a value type into a new object on the heap, so it can be stored as an object or an interface. Unboxing copies it back out with a cast."),
            new RecapCard("2.9.10.c2", "What's the rule for unboxing?", "The cast must name the type that went into the box: (int)box for a boxed int. Anything else throws InvalidCastException, and null throws NullReferenceException."),
            new RecapCard("2.9.10.c3", "Where does boxing hide?", "object parameters and object arrays, composite formatting like WriteLine(\"{0}\", gold), structs in interface variables, and GetType or non-overridden ToString, Equals and GetHashCode calls on structs."),
            new RecapCard("2.9.10.c4", "Why can a change vanish when a struct is boxed?", "The box holds a copy. Changes made through the box, such as calls through an interface variable, never reach the original."),
        ],
    };

    private static LessonContent ChoosingClassStructOrRecord() => new()
    {
        LessonId = "2.9.11",
        Concept = """
            You can now make a type in five ways: a class, a struct, a readonly struct, a record, and a record struct, plain or readonly. Each fits a different kind of thing, and the wrong choice causes the bugs you've met in this unit: changes that vanish, changes that spread, and equal things that won't compare as equal. This lesson puts the whole choice in one place.

            **Three questions, in order:**

            1. **Does it have an identity?** Is there one of it that other things refer to, and should everyone see it change? A hero, a wolf in a fight, a companion, a shop and its stock, a quest in progress. Make it a **class**. Two wolves with the same stats are still two wolves.
            2. **Is it defined by its values?** Would two with the same values be interchangeable? An item template, a quest's definition, a combat-log entry, a line in the gold ledger, a reputation gain with its reason. Make it a **record**: you get value equality, a readable `ToString` and `with`, and it's immutable by default.
            3. **Is it also small, a single value?** A map position, an amount of coins, a damage range, a pair of stats. Make it a **readonly record struct**, or a **readonly struct** when you don't want the generated members.

            Think of an inn. The innkeeper is a class: there's one of her, and once she learns your name, everyone who talks to her afterwards finds she knows it. The price board is a record: "Room, 1 gold" means the same on any board, and when prices change she chalks up a new board rather than scratching at the old one. The coins you pay with are struct values: nobody asks which gold piece you handed over, only how much.

            **Microsoft's design guidelines** say to consider a struct when values are small and short-lived, or are mostly stored inside other objects, and to avoid one unless it has all four of these:

            - it logically represents a single value, like an `int` or a `DateTime`;
            - its size is under 16 bytes: a few ints, not a dozen fields;
            - it's immutable;
            - it won't have to be boxed often (lesson 2.9.10).

            **Symptoms of a wrong choice:**

            - **A value written as a class.** Two equal prices aren't `==`, and two heroes handed the same `Stats` object train together: a change that spreads.
            - **An identity written as a struct.** Damage taken by a copy vanishes, and changing it through a property is **CS1612**.
            - **An identity written as a record.** Two wolves with the same name and health are equal, so code can't tell them apart: `Array.IndexOf` finds the wrong one. A record whose properties change answers equality questions differently at different times.
            - **A mutable struct.** Vanishing changes and hidden defensive copies (lesson 2.9.3).
            - **A big struct.** Every assignment and every call copies all of it.

            **Kinds work together.** Most real designs mix them: a `Hero` class holds a `Position` record struct and refers to an `ItemTemplate` record. A `QuestProgress` class wraps a `QuestDefinition` record. The definition is a fact; the progress has an identity and changes.

            **Codes that hint at a wrong choice:**

            - **CS1612**: you changed a struct through a property. Should it be a class, or a readonly value you replace?
            - **CS0019** on `==` with a plain struct: a readonly record struct gets `==` for free.
            - **CS8852**: you changed an init-only property. Use `with`, or, if the thing really changes, a class.
            - **CS8858**: `with` on a class. Values that get copied with changes belong in records.
            """,
        UnderTheHood = """
            **A class.** Each object is a separate heap allocation, with a header and a type pointer (lesson 2.1.9). Variables hold 8-byte references, so copying is cheap, and sharing is the point. Every object is work for the garbage collector when it's no longer used.

            **A record.** At run time, a record is a class. The runtime doesn't know records exist: the compiler wrote ordinary methods for equality, `ToString` and cloning, and they cost nothing until they're called. Comparing two records visits every field, so it costs more than comparing two references, which is one more reason to keep records for data.

            **A struct or record struct.** No allocation of its own when it's a local, a field or an array element: its bytes sit inline. An array of them is one block of memory, quick to read in order. The price is copying: every assignment, argument and return copies every byte, and storing one as an `object` or an interface boxes it.

            **Equality on structs.** A plain struct's inherited `Equals` has to work for any struct, so it's general rather than fast. A record struct's generated `Equals` compares its fields directly, and comes with `==`.

            **Measure before you optimise.** Choose by meaning first: identity, values, size. Switch a class to a struct for speed only when a measurement shows it helps; unit 13.4 shows how to measure.

            **Records and data files.** `System.Text.Json` (unit 4.8) can save and load records, positional ones included, and Emberfall's master tables in Part 3 are rows of records with IDs that never change.
            """,
        Examples =
        [
            new WorkedExample(
                "Three kinds in one hero",
                """
                var shopSword = new ItemTemplate("Iron sword", 10, 12);
                var ayla = new Hero("Ayla", new Position(2, 3), shopSword);

                ayla.MoveTo(ayla.Position with { X = 4 });

                Console.WriteLine($"{ayla.Name} stands at {ayla.Position}");
                Console.WriteLine($"She carries {ayla.Weapon}");
                Console.WriteLine($"Same sword as the shop's? {ayla.Weapon == new ItemTemplate("Iron sword", 10, 12)}");

                class Hero(string name, Position start, ItemTemplate weapon)
                {
                    public string Name { get; } = name;
                    public Position Position { get; private set; } = start;
                    public ItemTemplate Weapon { get; } = weapon;

                    public void MoveTo(Position target) => Position = target;
                }

                record ItemTemplate(string Name, int Level, int Damage);

                readonly record struct Position(int X, int Y);
                """,
                """
                It prints `Ayla stands at Position { X = 4, Y = 3 }`, `She carries ItemTemplate { Name = Iron sword, Level = 10, Damage = 12 }` and `Same sword as the shop's? True`.

                - `Hero` is a class. There's one Ayla, and she moves: `MoveTo` replaces her position.
                - `Position` is a readonly record struct: two small numbers that never change. Moving makes a new position with `with`.
                - `ItemTemplate` is a record. Any iron sword with the same name, level and damage is the same template, so `==` says true for a brand-new one.

                Try making `ItemTemplate` a class with the same properties. The last line says False, because a class compares references.
                """),
            new WorkedExample(
                "An identity written as a record",
                """
                Monster[] pack = [new Monster("Grey wolf", 30), new Monster("Grey wolf", 30)];
                var target = pack[1];

                Console.WriteLine($"Targeting wolf {Array.IndexOf(pack, target) + 1}");
                Console.WriteLine($"Same wolf? {pack[0] == pack[1]}");

                record Monster(string Name, int Health);
                """,
                """
                It prints `Targeting wolf 1` and `Same wolf? True`, though the target is the second wolf.

                - As records, the two wolves are equal: same type, same name, same health.
                - `Array.IndexOf` looks for the first element equal to `target`, and the first wolf qualifies.

                Wolves in a fight have an identity: each takes its own wounds. Replace the record with `class Monster(string name, int health)`, holding `public string Name { get; } = name;` and `public int Health { get; } = health;`. Now it prints `Targeting wolf 2` and `Same wolf? False`.
                """),
            new WorkedExample(
                "A definition and its progress",
                """
                var wolves = new QuestDefinition("Z01-Q003", "Thin the pack", 3);
                var progress = new QuestProgress(wolves);

                progress.RecordKill();
                progress.RecordKill();
                progress.RecordKill();
                progress.RecordKill();

                Console.WriteLine($"{wolves.Id} {wolves.Title}: {progress.Kills}/{wolves.Required}, done: {progress.IsDone}");

                record QuestDefinition(string Id, string Title, int Required);

                class QuestProgress(QuestDefinition quest)
                {
                    public QuestDefinition Quest { get; } = quest;
                    public int Kills { get; private set; }
                    public bool IsDone => Kills >= Quest.Required;

                    public void RecordKill()
                    {
                        if (!IsDone)
                        {
                            Kills++;
                        }
                    }
                }
                """,
                """
                It prints `Z01-Q003 Thin the pack: 3/3, done: True`.

                - The quest's definition never changes, so it's a record. Every save, every quest board and the journal can share it safely, and its ID tells the truth: zone 1, quest 3.
                - The progress is one player's attempt, and it changes, so it's a class that holds the record.
                - The fourth kill is ignored, because the quest is already done.

                Putting `Kills` inside the record would mean that two copies of the same quest stop being equal as soon as one of them has a kill. The exercises show that bug.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Wolf a = new("Grey wolf", 30);
                Wolf b = new("Grey wolf", 30);
                Console.WriteLine(a == b);

                record Wolf(string Name, int Health);
                """,
                "What does this print?",
                ["True", "False", "Error CS0019", "It depends on which was made first"],
                0,
                "Records compare their values, so two wolves with the same name and health are equal. That's right for a template, and wrong for two wolves in a fight."),
            new PredictQuestion(
                """
                Hero[] party = [new Hero("Ayla", 50)];
                var leader = party[0];
                leader.Gold += 25;
                Console.WriteLine(party[0].Gold);

                struct Hero(string name, int gold)
                {
                    public string Name { get; } = name;
                    public int Gold { get; set; } = gold;
                }
                """,
                "What does this print?",
                ["50", "75", "25", "Error CS1612"],
                0,
                "Hero is a struct, so leader is a copy of the element, and the gold goes to the copy. A hero has an identity: it should be a class."),
            new PredictQuestion(
                """
                var price = new Price { Gold = 3 };
                var offer = new Price { Gold = 3 };
                Console.WriteLine(price == offer);

                class Price
                {
                    public int Gold { get; init; }
                }
                """,
                "What does this print?",
                ["False", "True", "Error CS0019", "3"],
                0,
                "Price is a class, so == asks whether they're the same object, and they're two. A price is a value: as a record or record struct, this prints True."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.9.11.e1",
                Tier = ExerciseTier.Core,
                Title = "A template, not an object",
                Prompt = "The trapper buys wolf pelts, so this should print `The trapper wants this.` A loot entry is defined by its values, but it's written as a class, so `==` compares references. Replace the class with a positional record: `record LootEntry(string Name, Rarity Rarity);`.",
                StarterCode = """
                    var dropped = new LootEntry("Wolf pelt", Rarity.Common);
                    var wanted = new LootEntry("Wolf pelt", Rarity.Common);
                    Console.WriteLine(dropped == wanted ? "The trapper wants this." : "No use to the trapper.");

                    class LootEntry(string name, Rarity rarity)
                    {
                        public string Name { get; } = name;
                        public Rarity Rarity { get; } = rarity;
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }
                    """,
                ExpectedOutput = "The trapper wants this.",
                MustContain = ["record LootEntry(string Name, Rarity Rarity);"],
                MustNotContain = ["class LootEntry"],
                Hint = "The one-line record gives you the same two properties and the same constructor, plus an == that compares them.",
                Solution = """
                    var dropped = new LootEntry("Wolf pelt", Rarity.Common);
                    var wanted = new LootEntry("Wolf pelt", Rarity.Common);
                    Console.WriteLine(dropped == wanted ? "The trapper wants this." : "No use to the trapper.");

                    record LootEntry(string Name, Rarity Rarity);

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
                Id = "2.9.11.e2",
                Tier = ExerciseTier.Core,
                Title = "One wolf each",
                Prompt = "The hero attacks the third wolf, so this should print `You strike wolf 3.` It says wolf 1, because the wolves are records, all equal, and `Array.IndexOf` finds the first one that matches. Wolves in a fight have identities: make `Monster` a class, `class Monster(string name, int health)`, with get-only `Name` and `Health` properties set from the parameters.",
                StarterCode = """
                    Monster[] pack = [new("Grey wolf", 30), new("Grey wolf", 30), new("Grey wolf", 30)];
                    Monster target = pack[2];
                    Console.WriteLine($"You strike wolf {Array.IndexOf(pack, target) + 1}.");

                    record Monster(string Name, int Health);
                    """,
                ExpectedOutput = "You strike wolf 3.",
                MustContain = ["class Monster"],
                MustNotContain = ["record Monster"],
                Hint = "A class's == and Equals mean \"the same object\", so only the wolf you targeted matches. The properties look like public string Name { get; } = name;",
                Solution = """
                    Monster[] pack = [new("Grey wolf", 30), new("Grey wolf", 30), new("Grey wolf", 30)];
                    Monster target = pack[2];
                    Console.WriteLine($"You strike wolf {Array.IndexOf(pack, target) + 1}.");

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Make the value a value",
                Prompt = "The scout walks four squares east of camp, so this should print `Camp: 2, 3` and `Scout: 6, 3`. `Position` is a class, so the scout and the camp are one object, and the camp moves too. A position is a small value: make it `readonly record struct Position(int X, int Y);`, create the camp with `new Position(2, 3)`, and move the scout with `scout = scout with { X = scout.X + 4 };`.",
                StarterCode = """
                    var camp = new Position { X = 2, Y = 3 };
                    var scout = camp;
                    scout.X += 4;
                    Console.WriteLine($"Camp: {camp.X}, {camp.Y}");
                    Console.WriteLine($"Scout: {scout.X}, {scout.Y}");

                    class Position
                    {
                        public int X { get; set; }
                        public int Y { get; set; }
                    }
                    """,
                ExpectedOutput = "Camp: 2, 3\nScout: 6, 3",
                MustContain = ["readonly record struct Position(int X, int Y);", "with { X = scout.X + 4 }"],
                MustNotContain = ["class Position"],
                Hint = "As a struct, var scout = camp; copies the numbers. As a readonly one, X can't be changed in place, so with makes a moved copy.",
                Solution = """
                    var camp = new Position(2, 3);
                    var scout = camp;
                    scout = scout with { X = scout.X + 4 };
                    Console.WriteLine($"Camp: {camp.X}, {camp.Y}");
                    Console.WriteLine($"Scout: {scout.X}, {scout.Y}");

                    readonly record struct Position(int X, int Y);
                    """,
            },
            new Exercise
            {
                Id = "2.9.11.e4",
                Tier = ExerciseTier.Core,
                Title = "Loyalty that sticks",
                Prompt = "Wren is praised twice, for 5 each time, so this should print `Wren's loyalty: 20`. It prints 10. `Praise` receives a copy of the struct, and the copy gains the loyalty. A companion has an identity: there's one Wren, and everything should see her loyalty grow. Make `Companion` a class.",
                StarterCode = """
                    var wren = new Companion("Wren", 10);
                    Praise(wren);
                    Praise(wren);
                    Console.WriteLine($"{wren.Name}'s loyalty: {wren.Loyalty}");

                    void Praise(Companion companion) => companion.GainLoyalty(5);

                    struct Companion(string name, int loyalty)
                    {
                        public string Name { get; } = name;
                        public int Loyalty { get; private set; } = loyalty;

                        public void GainLoyalty(int amount) => Loyalty += amount;
                    }
                    """,
                ExpectedOutput = "Wren's loyalty: 20",
                MustContain = ["class Companion"],
                MustNotContain = ["struct Companion"],
                Hint = "One word changes. With a class, Praise receives a copy of the reference, which leads to the same Wren.",
                Solution = """
                    var wren = new Companion("Wren", 10);
                    Praise(wren);
                    Praise(wren);
                    Console.WriteLine($"{wren.Name}'s loyalty: {wren.Loyalty}");

                    void Praise(Companion companion) => companion.GainLoyalty(5);

                    class Companion(string name, int loyalty)
                    {
                        public string Name { get; } = name;
                        public int Loyalty { get; private set; } = loyalty;

                        public void GainLoyalty(int amount) => Loyalty += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Pick the kind",
                Prompt = """
                    Declare the three types this fight uses, choosing the right kind for each:

                    - `Damage`, a small value: a readonly record struct with `int Amount` and `bool Critical`;
                    - `CombatEntry`, a line in the combat log: a positional record with `string Attacker`, `string Target` and `Damage Hit`;
                    - `Fighter`, who has an identity and takes wounds: a class with a primary constructor `(string name, int health)`, a get-only `Name`, an int `Health` with a private setter, and `public void Take(Damage hit)`, which lowers `Health` by the hit's amount but never below 0.

                    It should print:

                    ```
                    Ayla hits Grey wolf for 14
                    Ayla hits Grey wolf for 28 (critical)
                    Grey wolf: 6 health left
                    Matches a new entry for the first hit? True
                    ```
                    """,
                StarterCode = """
                    var wolf = new Fighter("Grey wolf", 48);
                    CombatEntry[] log =
                    [
                        new("Ayla", wolf.Name, new Damage(14, false)),
                        new("Ayla", wolf.Name, new Damage(28, true)),
                    ];

                    foreach (var entry in log)
                    {
                        wolf.Take(entry.Hit);
                        string crit = entry.Hit.Critical ? " (critical)" : "";
                        Console.WriteLine($"{entry.Attacker} hits {entry.Target} for {entry.Hit.Amount}{crit}");
                    }
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health left");
                    Console.WriteLine($"Matches a new entry for the first hit? {log[0] == new CombatEntry("Ayla", "Grey wolf", new Damage(14, false))}");

                    // Declare Damage, CombatEntry and Fighter here.
                    """,
                ExpectedOutput = "Ayla hits Grey wolf for 14\nAyla hits Grey wolf for 28 (critical)\nGrey wolf: 6 health left\nMatches a new entry for the first hit? True",
                MustContain = ["readonly record struct Damage", "record CombatEntry", "class Fighter"],
                MustNotContain = ["class CombatEntry", "struct Fighter"],
                Hint = "Two of the three are one line each. Take can be one line too: Health = Math.Max(0, Health - hit.Amount);",
                Solution = """
                    var wolf = new Fighter("Grey wolf", 48);
                    CombatEntry[] log =
                    [
                        new("Ayla", wolf.Name, new Damage(14, false)),
                        new("Ayla", wolf.Name, new Damage(28, true)),
                    ];

                    foreach (var entry in log)
                    {
                        wolf.Take(entry.Hit);
                        string crit = entry.Hit.Critical ? " (critical)" : "";
                        Console.WriteLine($"{entry.Attacker} hits {entry.Target} for {entry.Hit.Amount}{crit}");
                    }
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health left");
                    Console.WriteLine($"Matches a new entry for the first hit? {log[0] == new CombatEntry("Ayla", "Grey wolf", new Damage(14, false))}");

                    readonly record struct Damage(int Amount, bool Critical);

                    record CombatEntry(string Attacker, string Target, Damage Hit);

                    class Fighter(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void Take(Damage hit) => Health = Math.Max(0, Health - hit.Amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Facts and progress",
                Prompt = """
                    The active quest should match the one on the board and print `Tracking Thin the pack: 2/3`. It prints `That isn't the quest on the board.`, because `Kills` lives in the record, so it counts towards equality, and the two quests stop being equal after the first kill.

                    A quest's definition is a fact; the kills are progress. Separate them:

                    - make `Quest` a plain positional record again: `record Quest(string Id, string Title, int Required);`;
                    - add `class QuestProgress(Quest quest)` with a get-only `Quest` property set from the parameter, an int `Kills` with a private setter, and a method `RecordKill()` that adds one;
                    - track the active quest with `var active = new QuestProgress(new Quest("Z01-Q003", "Thin the pack", 3));`, record two kills, and check `active.Quest == board`.
                    """,
                StarterCode = """
                    var board = new Quest("Z01-Q003", "Thin the pack", 3);
                    var active = new Quest("Z01-Q003", "Thin the pack", 3);
                    active.Kills += 2;

                    if (active == board)
                    {
                        Console.WriteLine($"Tracking {active.Title}: {active.Kills}/{active.Required}");
                    }
                    else
                    {
                        Console.WriteLine("That isn't the quest on the board.");
                    }

                    record Quest(string Id, string Title, int Required)
                    {
                        public int Kills { get; set; }
                    }
                    """,
                ExpectedOutput = "Tracking Thin the pack: 2/3",
                MustContain = ["record Quest(string Id, string Title, int Required);", "class QuestProgress", "active.Quest == board"],
                MustNotContain = ["Kills { get; set; }"],
                Hint = "The message now reads the title and target through active.Quest, and the kills from active itself: active.Quest.Title, active.Kills and active.Quest.Required.",
                Solution = """
                    var board = new Quest("Z01-Q003", "Thin the pack", 3);
                    var active = new QuestProgress(new Quest("Z01-Q003", "Thin the pack", 3));
                    active.RecordKill();
                    active.RecordKill();

                    if (active.Quest == board)
                    {
                        Console.WriteLine($"Tracking {active.Quest.Title}: {active.Kills}/{active.Quest.Required}");
                    }
                    else
                    {
                        Console.WriteLine("That isn't the quest on the board.");
                    }

                    record Quest(string Id, string Title, int Required);

                    class QuestProgress(Quest quest)
                    {
                        public Quest Quest { get; } = quest;
                        public int Kills { get; private set; }

                        public void RecordKill() => Kills++;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.9.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The smith reforges a copy",
                Prompt = "The smith reforges Ayla's sword, so this should print `Shop sells: Iron sword, 12 damage` and `Ayla has: Iron sword +1, 15 damage`. But the template is a class, so Ayla's sword and the shop's are one object, and the shop's changes too. Make `ItemTemplate` a positional record, `record ItemTemplate(string Name, int Damage);`, and make Ayla's sword with `with`, from the template.",
                StarterCode = """
                    var template = new ItemTemplate { Name = "Iron sword", Damage = 12 };
                    var aylasSword = template;
                    aylasSword.Name = "Iron sword +1";
                    aylasSword.Damage += 3;

                    Console.WriteLine($"Shop sells: {template.Name}, {template.Damage} damage");
                    Console.WriteLine($"Ayla has: {aylasSword.Name}, {aylasSword.Damage} damage");

                    class ItemTemplate
                    {
                        public string Name { get; set; } = "";
                        public int Damage { get; set; }
                    }
                    """,
                ExpectedOutput = "Shop sells: Iron sword, 12 damage\nAyla has: Iron sword +1, 15 damage",
                MustContain = ["record ItemTemplate(string Name, int Damage);", "template with {"],
                MustNotContain = ["class ItemTemplate", "set;", "15"],
                Hint = "One with expression can set both properties: template with { Name = \"Iron sword +1\", Damage = template.Damage + 3 }. The template itself never changes.",
                Solution = """
                    var template = new ItemTemplate("Iron sword", 12);
                    var aylasSword = template with { Name = "Iron sword +1", Damage = template.Damage + 3 };

                    Console.WriteLine($"Shop sells: {template.Name}, {template.Damage} damage");
                    Console.WriteLine($"Ayla has: {aylasSword.Name}, {aylasSword.Damage} damage");

                    record ItemTemplate(string Name, int Damage);
                    """,
            },
            new Exercise
            {
                Id = "2.9.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The armourer's stall",
                Prompt = """
                    Build the types for a shop in Emberfall's first town, choosing the right kind for each:

                    - `readonly record struct Coins(int TotalSilver)`, with `public bool CanAfford(Coins price)`, `public Coins Minus(Coins price)`, and a `ToString` override giving `4g 30s` (100 silver make a gold);
                    - `record ItemTemplate(string Name, int Level, Rarity Rarity, Slot Slot)`, with a computed `public int Budget`: level × rarity multiplier × slot weight, worked out in `decimal` and cut to a whole number with `(int)`. The multipliers are Common 1.0, Uncommon 1.35, Rare 1.8 and Epic 2.4; the weights are Weapon 1.6, Chest 1.2, Head 1.0 and Jewellery 0.6. Add a computed `public Coins Price`, at 10 silver for each point of budget;
                    - `class Hero(string name, Coins purse)`, with a get-only `Name`, a `Coins Purse` with a private setter, and `public bool TryBuy(ItemTemplate item)`, which pays and returns true when the hero can afford the item, and returns false otherwise.

                    It should print:

                    ```
                    Ashwood staff: level 15 Rare Weapon, budget 43, costs 4g 30s
                    Wolfhide cap: level 6 Uncommon Head, budget 8, costs 0g 80s
                    Iron ring: level 10 Common Jewellery, budget 6, costs 0g 60s
                    Ayla buys Ashwood staff, 0g 90s left
                    Ayla buys Wolfhide cap, 0g 10s left
                    Ayla can't afford Iron ring
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero("Ayla", new Coins(520));
                    ItemTemplate[] stock =
                    [
                        new("Ashwood staff", 15, Rarity.Rare, Slot.Weapon),
                        new("Wolfhide cap", 6, Rarity.Uncommon, Slot.Head),
                        new("Iron ring", 10, Rarity.Common, Slot.Jewellery),
                    ];

                    foreach (var item in stock)
                    {
                        Console.WriteLine($"{item.Name}: level {item.Level} {item.Rarity} {item.Slot}, budget {item.Budget}, costs {item.Price}");
                    }

                    foreach (var item in stock)
                    {
                        if (hero.TryBuy(item))
                        {
                            Console.WriteLine($"{hero.Name} buys {item.Name}, {hero.Purse} left");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} can't afford {item.Name}");
                        }
                    }

                    // Declare Coins, ItemTemplate and Hero here.

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Jewellery,
                    }
                    """,
                ExpectedOutput = "Ashwood staff: level 15 Rare Weapon, budget 43, costs 4g 30s\nWolfhide cap: level 6 Uncommon Head, budget 8, costs 0g 80s\nIron ring: level 10 Common Jewellery, budget 6, costs 0g 60s\nAyla buys Ashwood staff, 0g 90s left\nAyla buys Wolfhide cap, 0g 10s left\nAyla can't afford Iron ring",
                MustContain = ["readonly record struct Coins", "record ItemTemplate", "class Hero"],
                MustNotContain = ["4g 30s", "43"],
                Hint = "In the record, two private computed properties can each be a switch expression on Rarity or Slot, giving a decimal such as 1.8m. Then Budget is (int)(Level * Multiplier * Weight), and Price is new(Budget * 10). TryBuy checks Purse.CanAfford(item.Price) first, then stores Purse.Minus(item.Price).",
                Solution = """
                    var hero = new Hero("Ayla", new Coins(520));
                    ItemTemplate[] stock =
                    [
                        new("Ashwood staff", 15, Rarity.Rare, Slot.Weapon),
                        new("Wolfhide cap", 6, Rarity.Uncommon, Slot.Head),
                        new("Iron ring", 10, Rarity.Common, Slot.Jewellery),
                    ];

                    foreach (var item in stock)
                    {
                        Console.WriteLine($"{item.Name}: level {item.Level} {item.Rarity} {item.Slot}, budget {item.Budget}, costs {item.Price}");
                    }

                    foreach (var item in stock)
                    {
                        if (hero.TryBuy(item))
                        {
                            Console.WriteLine($"{hero.Name} buys {item.Name}, {hero.Purse} left");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name} can't afford {item.Name}");
                        }
                    }

                    readonly record struct Coins(int TotalSilver)
                    {
                        public bool CanAfford(Coins price) => TotalSilver >= price.TotalSilver;

                        public Coins Minus(Coins price) => new(TotalSilver - price.TotalSilver);

                        public override string ToString() => $"{TotalSilver / 100}g {TotalSilver % 100}s";
                    }

                    record ItemTemplate(string Name, int Level, Rarity Rarity, Slot Slot)
                    {
                        public int Budget => (int)(Level * Multiplier * Weight);

                        public Coins Price => new(Budget * 10);

                        private decimal Multiplier => Rarity switch
                        {
                            Rarity.Common => 1.0m,
                            Rarity.Uncommon => 1.35m,
                            Rarity.Rare => 1.8m,
                            _ => 2.4m,
                        };

                        private decimal Weight => Slot switch
                        {
                            Slot.Weapon => 1.6m,
                            Slot.Chest => 1.2m,
                            Slot.Head => 1.0m,
                            _ => 0.6m,
                        };
                    }

                    class Hero(string name, Coins purse)
                    {
                        public string Name { get; } = name;
                        public Coins Purse { get; private set; } = purse;

                        public bool TryBuy(ItemTemplate item)
                        {
                            if (!Purse.CanAfford(item.Price))
                            {
                                return false;
                            }
                            Purse = Purse.Minus(item.Price);
                            return true;
                        }
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                        Epic,
                    }

                    enum Slot
                    {
                        Weapon,
                        Chest,
                        Head,
                        Jewellery,
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.9.11.d1",
                Prompt = "Bram trains might and Ilsa trains lore, so this should print `Bram: might 15, lore 10` and `Ilsa: might 10, lore 15`. Both come out as `might 15, lore 15`: the two heroes were handed one `Stats` object, so each one's training spreads to the other. Stats are a small value with no identity of their own. Choose the right kind of type, and train each hero by replacing their stats.",
                BrokenCode = """
                    var baseStats = new Stats { Might = 10, Lore = 10 };
                    var warrior = new Hero("Bram", baseStats);
                    var mage = new Hero("Ilsa", baseStats);

                    warrior.Stats.Might += 5;
                    mage.Stats.Lore += 5;

                    Console.WriteLine($"{warrior.Name}: might {warrior.Stats.Might}, lore {warrior.Stats.Lore}");
                    Console.WriteLine($"{mage.Name}: might {mage.Stats.Might}, lore {mage.Stats.Lore}");

                    class Hero(string name, Stats stats)
                    {
                        public string Name { get; } = name;
                        public Stats Stats { get; set; } = stats;
                    }

                    class Stats
                    {
                        public int Might { get; set; }
                        public int Lore { get; set; }
                    }
                    """,
                ExpectedOutput = "Bram: might 15, lore 10\nIlsa: might 10, lore 15",
                Hint = "Make Stats a readonly record struct with Might and Lore. Each hero then holds their own copy, and training is warrior.Stats = warrior.Stats with { Might = warrior.Stats.Might + 5 };",
                Solution = """
                    var baseStats = new Stats(10, 10);
                    var warrior = new Hero("Bram", baseStats);
                    var mage = new Hero("Ilsa", baseStats);

                    warrior.Stats = warrior.Stats with { Might = warrior.Stats.Might + 5 };
                    mage.Stats = mage.Stats with { Lore = mage.Stats.Lore + 5 };

                    Console.WriteLine($"{warrior.Name}: might {warrior.Stats.Might}, lore {warrior.Stats.Lore}");
                    Console.WriteLine($"{mage.Name}: might {mage.Stats.Might}, lore {mage.Stats.Lore}");

                    class Hero(string name, Stats stats)
                    {
                        public string Name { get; } = name;
                        public Stats Stats { get; set; } = stats;
                    }

                    readonly record struct Stats(int Might, int Lore);
                    """,
            },
            new DebugDrill
            {
                Id = "2.9.11.d2",
                Prompt = "The offer is exactly the price, so this should print `The trader accepts.` It prints `The trader shakes her head.`, because `Coins` is a class and `==` compares references. An amount of coins is a small value: make it a readonly record struct.",
                BrokenCode = """
                    var price = new Coins(2, 50);
                    var offer = new Coins(2, 50);
                    Console.WriteLine(offer == price ? "The trader accepts." : "The trader shakes her head.");

                    class Coins(int gold, int silver)
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;
                    }
                    """,
                ExpectedOutput = "The trader accepts.",
                Hint = "A positional readonly record struct needs one line, and its == compares Gold and Silver.",
                Solution = """
                    var price = new Coins(2, 50);
                    var offer = new Coins(2, 50);
                    Console.WriteLine(offer == price ? "The trader accepts." : "The trader shakes her head.");

                    readonly record struct Coins(int Gold, int Silver);
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Which is the best fit for a class?",
                null,
                ["A companion whose loyalty grows, whom the whole party refers to", "A map position with an X and a Y", "An amount of gold and silver", "A quest's definition: ID, title and reward"],
                0,
                "A companion has an identity: there's one of her, and everyone should see her change. The others are values."),
            new QuizQuestion(
                "Which is the best fit for a record?",
                null,
                ["An item template: name, level, rarity and slot", "A hero whose health changes every round", "A shop whose stock goes up and down", "A fight in progress, with its turn order"],
                0,
                "A template is defined by its values, never changes, and two with the same values are interchangeable. The others have identities and change."),
            new QuizQuestion(
                "Microsoft's guidelines say to avoid a struct unless it is all of these. Which list is right?",
                null,
                ["A single value, under 16 bytes, immutable, and rarely boxed", "Large, mutable, and used through interfaces", "Under 16 bytes, mutable, and often boxed", "A single value with an identity of its own"],
                0,
                "Small, single, unchanging values that stay out of boxes are where structs shine. Large or mutable structs cause copying costs and vanishing changes."),
            new QuizQuestion(
                "Two wolves in a fight are records with the same name and health. What goes wrong?",
                null,
                ["They're equal, so code like Array.IndexOf can't tell them apart", "They can't both be stored in one array", "Changing one wolf's health changes the other's", "Nothing: records are the best choice for monsters in a fight"],
                0,
                "Records compare values. Things that each take their own wounds have identities, so they should be classes."),
            new QuizQuestion(
                "Why is a mutable struct risky?",
                null,
                ["Changes made to a copy vanish, with no error", "Structs can't have set accessors", "The garbage collector may delete it early", "It's slower to read than a class"],
                0,
                "Every assignment, argument and return copies a struct. If it can change, it's easy to change a copy by mistake. Make structs readonly."),
        ],
        RecapCards =
        [
            new RecapCard("2.9.11.c1", "When should a type be a class?", "When it has an identity: one thing that others refer to and whose changes everyone should see, such as a hero, a companion or a shop."),
            new RecapCard("2.9.11.c2", "When should a type be a record?", "When it's data defined by its values, where two with the same values are interchangeable: item templates, quest definitions, log entries."),
            new RecapCard("2.9.11.c3", "When should a type be a readonly record struct?", "When it's a small, single value that never changes, like a position, an amount of coins or a damage range."),
            new RecapCard("2.9.11.c4", "What four things does Microsoft's guidance want before you choose a struct?", "It's a single value, it's under 16 bytes, it's immutable, and it won't be boxed often."),
        ],
    };
}
