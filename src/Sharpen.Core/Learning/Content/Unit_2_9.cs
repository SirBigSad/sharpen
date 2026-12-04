namespace Sharpen.Core.Learning.Content;

/// <summary>Unit 2.9, Records, structs and value semantics: value types and reference types, and types of your own that behave like values.</summary>
internal static class Unit_2_9
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ValueTypesVsReferenceTypes(),
        Structs(),
        ReadonlyStructs(),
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

            **Strings** are reference types that behave like values: they never change (lesson 1.12.1), and `==` compares their text, so sharing one is harmless.

            **Methods.** A method that receives a value type gets its own copy, so changing it changes nothing outside; that's why lesson 1.9.11 needed `ref`. A method that receives a reference can change the shared object, but assigning a new reference to the parameter only changes the method's own copy of it.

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

                To make `SpendInt` work, return the new value (`int Spend(int amount) => amount - 30;` and `gold = Spend(gold);`), or pass it with `ref` (lesson 1.9.11).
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

                    Returning `party` gives back the same array, and even a new array, such as `[.. party]`, isn't enough: it's a shallow copy (lesson 1.11.9), holding references to the same heroes. Write `Snapshot` so it returns a new array of new `Hero` objects with the same names and health.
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
                Hint = "An array is a reference type, so assigning it shares it. Spread the base stats into a new array for each class: [.. baseStats] (lesson 1.11.8).",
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
                Hint = "Step is a switch expression on the direction (lesson 1.7.6), with each arm making a new GridPos: Direction.North => new GridPos(X, Y - 1). Add _ => this for any other value.",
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

            To "change" a readonly struct, you make a new one. `Add` doesn't touch either purse: it returns a third. You've used this style since unit 1.13, where `AddDays` hands back a new `DateTime`. `DateTime` and `TimeSpan` are readonly structs.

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
            2. **No hidden copies.** When a struct is stored in a `readonly` field, or passed as an `in` parameter (lesson 1.9.11), C# must make sure it never changes. For a struct that isn't readonly, it does that by calling methods on a hidden **defensive copy**, so a method that tries to change the value changes the copy instead, silently. For a readonly struct it knows nothing can change, so no copy is needed.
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
}
