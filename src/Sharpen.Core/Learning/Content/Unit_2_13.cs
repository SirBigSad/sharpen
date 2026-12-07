namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.13, Generics: code written once for many types, from why generics exist, through generic methods and classes,
/// naming type parameters, constraints, several type parameters, generic interfaces and .NET's own, default(T) and the
/// common traps, ending with a bag that holds anything, for someone who has just met records in unit 2.12. List and the
/// other collections come in Part 3, so every generic container here keeps its items in an array, grown with spreads.
/// Constraints arrive in lesson 2.13.5, so before that, generic code only does what works for every type.
/// </summary>
internal static class Unit_2_13
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        WhyGenerics(),
        GenericMethods(),
        GenericClasses(),
        NamingTypeParameters(),
        Constraints(),
        MoreThanOneTypeParameter(),
        GenericInterfaces(),
        DotNetGenericInterfaces(),
        DefaultOfT(),
        GenericPitfalls(),
        ProjectABagThatHoldsAnything(),
    ];

    private static LessonContent WhyGenerics() => new()
    {
        LessonId = "2.13.1",
        Concept = """
            A **generic** is code written once to work with many types. Where a type would go, you leave a blank, and each use of the code fills it in. One generic method can hand back the last item of an array of strings, an array of ints or an array of your own potions.

            **Why you'd want it.** Emberfall keeps lots of arrays: the lines of the combat log, the damage rolls of a fight, the potions on the hero's belt. Say you need the last of each: the newest line, the latest roll, the potion nearest to hand. The work is the same every time, `items[^1]`, but with what you know so far, you'd write a copy for each type: `LastLine(string[] lines)`, `LastRoll(int[] rolls)`, `LastPotion(Potion[] belt)`. Overloads (lesson 1.13.2) would let them share a name, but there'd still be three copies to write, test and keep the same.

            An `object[]` (lesson 2.8.9) could hold anything, but then the type is lost. Every value needs a cast to get it back out, a wrong cast stops the program while it runs, and every int is boxed on the way in (lesson 2.11.6).

            Think of a wanted poster with a blank: WANTED: ______. The guild has it printed once, and fills in the blank each time it's put up: a wolf, a bandit, a cave bear. One poster, many targets, and each filled-in poster is about exactly one.

            **One method for every array:**

            ```
            string[] log = ["You enter the cave.", "A bat flutters past.", "You find a torch."];
            int[] rolls = [4, 6, 2];

            Console.WriteLine(Last(log));
            Console.WriteLine(Last(rolls) + 10);

            T Last<T>(T[] items) => items[^1];
            ```

            ```text
            You find a torch.
            12
            ```

            **Piece by piece:**

            - `<T>` after the method's name is the blank. It says that Last works with a type that's filled in each time it's used. T is a name, short for "type". You could call it anything, but T is what everyone uses.
            - `T[] items`: Last takes an array of that type.
            - The `T` in front of `Last` is the return type: it hands back one value of that type.
            - `items[^1]` is the last element, from lesson 1.15.2. Nothing in it cares what the elements are.
            - `Last(log)`: log is a string array, so for this call T is string, and Last hands back a string.
            - `Last(rolls) + 10`: rolls is an int array, so T is int and Last hands back an int. The compiler knows that, so `+ 10` needs no cast: 2 + 10 is 12.

            Each call is checked as if Last had been written for that one type. `string line = Last(rolls);` won't compile, because `Last(rolls)` is an int.

            You've used a generic already: `Enum.GetValues<HeroClass>()`, in lesson 1.16.3. The type in its angle brackets filled in its blank.

            **The rules:**

            1. A name followed by angle brackets holding a stand-in, as in `Last<T>`, makes it generic.
            2. Inside, use T like any type: for parameters, the return type and variables.
            3. Each use fills T in with a real type. Here, C# works it out from the array you pass.
            4. The code inside can only do what works for every type, because T could be any of them.

            This lesson is the idea. Lesson 2.13.2 names the parts of a generic method, and lesson 2.13.3 makes classes generic.

            **Common mistakes:**

            - Leaving out the `<T>`: `T Last(T[] items)` is **CS0246**, The type or namespace name 'T' could not be found (are you missing a using directive or an assembly reference?). Without the angle brackets, C# looks for a real type called T, and there isn't one.
            - Doing something not every type can do. `items[0] + items[1]` inside a generic method is **CS0019**, Operator '+' cannot be applied to operands of type 'T' and 'T'. Strings and ints can be added, but potions can't, and T might be a potion. Lesson 2.13.5 shows how to promise more about T.
            """,
        UnderTheHood = """
            Generics arrived in C# 2, in 2005. Before then, .NET's collections stored everything as object, and every value taken out needed a cast. You'll still meet that style in very old code.

            The compiler turns `Last<T>` into IL once, with T left as a blank. When the program runs, the JIT compiler (lesson 1.18.1) fills the blank the first time each type is used. Every reference type shares one version of the machine code, because a reference is the same size whatever it refers to. Each value type gets a version of its own, made for its size. That's why generic code that handles ints works with real ints, never boxed, and why generics are the main way C# avoids the boxing of lesson 2.11.6.

            The checks happen before the program runs. With object, treating a roll as a string turns up as an InvalidCastException in the middle of a fight. With a generic, the same mistake is a compile error, shown before anything runs.

            Unity's own code is full of generic methods. From Part 5, you'll fill in their blanks with your own types, exactly as you did here.
            """,
        Examples =
        [
            new WorkedExample(
                "One method, three kinds of array",
                """
                string[] log = ["You enter the cave.", "A bat flutters past.", "You find a torch."];
                int[] rolls = [4, 6, 2];
                bool[] doorsOpen = [true, true, false];

                Console.WriteLine(Last(log));
                Console.WriteLine(Last(rolls) + 10);
                Console.WriteLine(Last(doorsOpen));

                T Last<T>(T[] items) => items[^1];
                """,
                """
                This prints:

                ```text
                You find a torch.
                12
                False
                ```

                Last is written once, at the bottom. The first call passes a string array, so T is string. The second passes an int array, so T is int, and the + 10 is ordinary maths on an int. The third passes a bool array, so T is bool, and the last door is shut.

                **Try this:** add `double[] prices = [2.5, 4.0, 1.25];` and print `Last(prices)`. The same method works for doubles, without a single change.
                """),
            new WorkedExample(
                "Your own types fit too",
                """
                Potion[] belt = [new Potion("Minor tonic", 15), new Potion("Troll draught", 60)];

                Potion nearest = Last(belt);
                Console.WriteLine($"{nearest.Name} heals {nearest.Heal}.");

                T Last<T>(T[] items) => items[^1];

                record Potion(string Name, int Heal);
                """,
                """
                This prints `Troll draught heals 60.`

                belt is an array of Potion records, so for this call T is Potion, and Last hands back a Potion. That's why `nearest` can be declared as a Potion, and why `nearest.Name` works with no cast: the compiler knows exactly what came back.

                **Try this:** change the second line to `string nearest = Last(belt);`. The compiler refuses with CS0029, Cannot implicitly convert type 'Potion' to 'string'. The type is never lost.
                """),
            new WorkedExample(
                "The object way, for comparison",
                """
                object[] rolls = [4, 6, 2];

                int last = (int)LastObject(rolls);
                Console.WriteLine(last + 10);

                object LastObject(object[] items) => items[^1];
                """,
                """
                This prints `12`, the same as the generic version, but look at the cost.

                Each int is boxed as it goes into the object array: three small objects on the heap. LastObject can only promise an object, so the `(int)` cast is needed to get the number back out. And the compiler can't check that cast. It trusts you.

                **Try this:** change `int last = (int)` to `string last = (string)`. It still compiles, because the compiler can't see inside the box. Then it stops when it runs, with an InvalidCastException: Unable to cast object of type 'System.Int32' to type 'System.String'. With `Last<T>`, the same mistake is a compile error.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] gold = [12, 30, 7];
                Console.WriteLine(Last(gold) * 2);

                T Last<T>(T[] items) => items[^1];
                """,
                "What does this print?",
                ["14", "7", "60", "Error CS0019: a T can't be multiplied"],
                0,
                "gold is an int array, so T is int for this call, and Last hands back the int 7. The * 2 happens outside Last, where the compiler knows it has an int: 14."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Bram"];
                Console.WriteLine(First(names));

                T First(T[] items) => items[0];
                """,
                "What happens?",
                ["Error CS0246: there's no type called T", "It prints Ayla", "It prints Bram", "Error CS0019"],
                0,
                "First has no <T> after its name, so it isn't generic. C# looks for a real type called T, doesn't find one, and reports CS0246."),
            new PredictQuestion(
                """
                int[] rolls = [3, 5];
                Console.WriteLine(Sum(rolls));

                T Sum<T>(T[] items) => items[0] + items[1];
                """,
                "What happens?",
                ["Error CS0019: + can't be used on two Ts", "It prints 8", "It prints 35", "It compiles, then crashes when it runs"],
                0,
                "The compiler checks Sum once, for every type T could be, not just for the ints in this call. Plenty of types have no +, so it refuses."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.1.e1",
                Tier = ExerciseTier.Core,
                Title = "One method instead of two",
                Prompt = """
                    LastLine and LastRoll do exactly the same job for two different types. Replace them with one generic method, `Last<T>`, and call it for both arrays. The output stays the same:

                    ```text
                    You find a torch.
                    2
                    ```
                    """,
                StarterCode = """
                    string[] log = ["You enter the cave.", "A bat flutters past.", "You find a torch."];
                    int[] rolls = [4, 6, 2];

                    Console.WriteLine(LastLine(log));
                    Console.WriteLine(LastRoll(rolls));

                    string LastLine(string[] lines) => lines[^1];

                    int LastRoll(int[] numbers) => numbers[^1];
                    """,
                ExpectedOutput = "You find a torch.\n2",
                MustContain = ["Last<T>", "Last(log)", "Last(rolls)"],
                MustNotContain = ["LastLine", "LastRoll"],
                Hint = "Keep one of the methods, and swap its string or int for T in both places. Then put <T> after its name.",
                Solution = """
                    string[] log = ["You enter the cave.", "A bat flutters past.", "You find a torch."];
                    int[] rolls = [4, 6, 2];

                    Console.WriteLine(Last(log));
                    Console.WriteLine(Last(rolls));

                    T Last<T>(T[] items) => items[^1];
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e2",
                Tier = ExerciseTier.Core,
                Title = "First in line",
                Prompt = """
                    Write a generic method `First` that hands back the first item of any array. Use it to print the first hero in the marching order `Ayla`, `Bram`, `Cole`, and the first of the prices `12`, `30` and `7`:

                    ```text
                    Ayla
                    12
                    ```
                    """,
                ExpectedOutput = "Ayla\n12",
                MustContain = ["First<T>", "First("],
                MustNotContain = ["\"Ayla\")", "(12)"],
                Hint = "Copy the shape of Last from the lesson: T First<T>(T[] items), with items[0] in place of items[^1].",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] prices = [12, 30, 7];

                    Console.WriteLine(First(party));
                    Console.WriteLine(First(prices));

                    T First<T>(T[] items) => items[0];
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Everything on the board",
                Prompt = """
                    Write a generic method `ShowAll` that prints every item of any array, numbered from 1. It returns nothing. Use it for the quests on the board, `Wolves at the mill` and `The drowned bell`, and then for the gold each one pays, `25` and `40`:

                    ```text
                    1. Wolves at the mill
                    2. The drowned bell
                    1. 25
                    2. 40
                    ```
                    """,
                ExpectedOutput = "1. Wolves at the mill\n2. The drowned bell\n1. 25\n2. 40",
                MustContain = ["ShowAll<T>", "ShowAll("],
                MustNotContain = ["1. Wolves", "2. 40"],
                Hint = "A generic method can be void: void ShowAll<T>(T[] items). Inside, a for loop prints $\"{i + 1}. {items[i]}\".",
                Solution = """
                    string[] quests = ["Wolves at the mill", "The drowned bell"];
                    int[] rewards = [25, 40];

                    ShowAll(quests);
                    ShowAll(rewards);

                    void ShowAll<T>(T[] items)
                    {
                        for (int i = 0; i < items.Length; i++)
                        {
                            Console.WriteLine($"{i + 1}. {items[i]}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The potion nearest to hand",
                Prompt = """
                    Write a positional record `Potion` with a string `Name` and an int `Heal`, and a generic method `Last`. Put three potions on a belt, in this order: `Minor tonic` (heals 15), `Moss salve` (heals 25) and `Troll draught` (heals 60). Get the last one with Last, and print its name and how much it heals, read from its properties with no cast:

                    ```text
                    Nearest to hand: Troll draught (heals 60)
                    ```
                    """,
                ExpectedOutput = "Nearest to hand: Troll draught (heals 60)",
                MustContain = ["Last<T>", "record Potion", ".Name", ".Heal"],
                MustNotContain = ["(Potion)", "Troll draught ("],
                Hint = "The belt is a Potion[]. Last(belt) hands back a Potion, so it can go straight into a Potion variable.",
                Solution = """
                    Potion[] belt = [new Potion("Minor tonic", 15), new Potion("Moss salve", 25), new Potion("Troll draught", 60)];

                    Potion nearest = Last(belt);
                    Console.WriteLine($"Nearest to hand: {nearest.Name} (heals {nearest.Heal})");

                    T Last<T>(T[] items) => items[^1];

                    record Potion(string Name, int Heal);
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the road to Millbrook",
                Prompt = """
                    Without looking back, write two generic methods: `First`, which hands back the first item of any array, and `Last`, which hands back the last. The road to Millbrook passes `Emberfall`, `Ashford`, `Old Bridge` and `Millbrook`, and the hero reaches them at hours `6`, `9`, `11` and `14`. Keep both in arrays, and use your methods on them to print:

                    ```text
                    From Emberfall to Millbrook
                    Set off at 6, arrived at 14
                    ```
                    """,
                ExpectedOutput = "From Emberfall to Millbrook\nSet off at 6, arrived at 14",
                MustContain = ["First<T>", "Last<T>"],
                MustNotContain = ["to Millbrook", "at 6,", "at 14"],
                Hint = "Each method is one line: the return type T, the name, <T>, then (T[] items) and =>. The calls can go straight into interpolated strings.",
                Solution = """
                    string[] road = ["Emberfall", "Ashford", "Old Bridge", "Millbrook"];
                    int[] hours = [6, 9, 11, 14];

                    Console.WriteLine($"From {First(road)} to {Last(road)}");
                    Console.WriteLine($"Set off at {First(hours)}, arrived at {Last(hours)}");

                    T First<T>(T[] items) => items[0];

                    T Last<T>(T[] items) => items[^1];
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "No more casts",
                Prompt = """
                    This program works, but it keeps everything as object, so every value needs a cast to get it back. Change it to use a generic method, `PickFirst<T>`, and arrays of the real types, so that there are no casts and no object anywhere. The output stays the same:

                    ```text
                    Ayla pays 15 gold.
                    ```
                    """,
                StarterCode = """
                    object[] names = ["Ayla", "Bram"];
                    object[] prices = [12, 30];

                    string hero = (string)PickFirst(names);
                    int price = (int)PickFirst(prices);
                    Console.WriteLine($"{hero} pays {price + 3} gold.");

                    object PickFirst(object[] items) => items[0];
                    """,
                ExpectedOutput = "Ayla pays 15 gold.",
                MustContain = ["PickFirst<T>"],
                MustNotContain = ["object", "(string)", "(int)"],
                Hint = "Make names a string[] and prices an int[]. Then PickFirst<T> hands back a string for one and an int for the other, and the casts have nothing left to do.",
                Solution = """
                    string[] names = ["Ayla", "Bram"];
                    int[] prices = [12, 30];

                    string hero = PickFirst(names);
                    int price = PickFirst(prices);
                    Console.WriteLine($"{hero} pays {price + 3} gold.");

                    T PickFirst<T>(T[] items) => items[0];
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The road home",
                Prompt = """
                    Write a generic method `Backwards` that hands back a new array holding the same items in reverse order, and leaves the original as it was. Inside, make the new array with `new T[items.Length]` and fill it with a for loop.

                    The road out is `Emberfall`, `Ashford`, `Old Bridge`, `Millbrook`, and the miles between the stops are `2`, `5` and `3`. Print the road out, then the road home and the miles home, joined with commas (lesson 1.9.5):

                    ```text
                    Out: Emberfall, Ashford, Old Bridge, Millbrook
                    Home: Millbrook, Old Bridge, Ashford, Emberfall
                    Miles home: 3, 5, 2
                    ```
                    """,
                ExpectedOutput = "Out: Emberfall, Ashford, Old Bridge, Millbrook\nHome: Millbrook, Old Bridge, Ashford, Emberfall\nMiles home: 3, 5, 2",
                MustContain = ["Backwards<T>", "Backwards(road)", "Backwards(miles)"],
                MustNotContain = ["Home: Millbrook", "3, 5, 2"],
                Hint = "T can be the type of a local variable too: T[] result = new T[items.Length];. Element i of the result is items[items.Length - 1 - i].",
                Solution = """
                    string[] road = ["Emberfall", "Ashford", "Old Bridge", "Millbrook"];
                    int[] miles = [2, 5, 3];

                    Console.WriteLine($"Out: {string.Join(", ", road)}");
                    Console.WriteLine($"Home: {string.Join(", ", Backwards(road))}");
                    Console.WriteLine($"Miles home: {string.Join(", ", Backwards(miles))}");

                    T[] Backwards<T>(T[] items)
                    {
                        T[] result = new T[items.Length];
                        for (int i = 0; i < items.Length; i++)
                        {
                            result[i] = items[items.Length - 1 - i];
                        }

                        return result;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Whose turn?",
                Prompt = """
                    In a long fight, the heroes take turns in order, the foes take turns in order, and the dice the party shares come round in order too. Each starts again from the beginning when it runs out.

                    Write one generic method, `Next`, that takes an array and a turn number counted from 0, and hands back the item for that turn: the item at `turn % order.Length` (lesson 1.10.1). The heroes are `Ayla`, `Bram` and `Cole`, the foes are `Wolf` and `Boar`, and the rolls are `4`, `2`, `6` and `3`. Use Next for all three arrays in a loop over six turns:

                    ```text
                    Turn 1: Ayla rolls 4 against the Wolf
                    Turn 2: Bram rolls 2 against the Boar
                    Turn 3: Cole rolls 6 against the Wolf
                    Turn 4: Ayla rolls 3 against the Boar
                    Turn 5: Bram rolls 4 against the Wolf
                    Turn 6: Cole rolls 2 against the Boar
                    ```
                    """,
                ExpectedOutput = "Turn 1: Ayla rolls 4 against the Wolf\nTurn 2: Bram rolls 2 against the Boar\nTurn 3: Cole rolls 6 against the Wolf\nTurn 4: Ayla rolls 3 against the Boar\nTurn 5: Bram rolls 4 against the Wolf\nTurn 6: Cole rolls 2 against the Boar",
                MustContain = ["Next<T>", "%"],
                MustNotContain = ["Turn 1: Ayla", "rolls 4 against"],
                Hint = "Next is one line: T Next<T>(T[] order, int turn) => order[turn % order.Length];. A for loop from 0 to 5 calls it three times on each line, once for each array.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram", "Cole"];
                    string[] foes = ["Wolf", "Boar"];
                    int[] rolls = [4, 2, 6, 3];

                    for (int turn = 0; turn < 6; turn++)
                    {
                        Console.WriteLine($"Turn {turn + 1}: {Next(heroes, turn)} rolls {Next(rolls, turn)} against the {Next(foes, turn)}");
                    }

                    T Next<T>(T[] order, int turn) => order[turn % order.Length];
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.1.d1",
                Prompt = """
                    This should print the last hero in the party and the last of their levels, but Sharpen reports **CS0246**: The type or namespace name 'T' could not be found (are you missing a using directive or an assembly reference?). Fix the method so it prints:

                    ```text
                    Cole
                    2
                    ```
                    """,
                BrokenCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] levels = [3, 5, 2];

                    Console.WriteLine(Last(party));
                    Console.WriteLine(Last(levels));

                    T Last(T[] items) => items[^1];
                    """,
                ExpectedOutput = "Cole\n2",
                Hint = "Without angle brackets after its name, Last isn't generic, so C# looks for a real type called T.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] levels = [3, 5, 2];

                    Console.WriteLine(Last(party));
                    Console.WriteLine(Last(levels));

                    T Last<T>(T[] items) => items[^1];
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.1.d2",
                Prompt = """
                    Someone made Doubled generic too, and Sharpen reports **CS0019**: Operator '*' cannot be applied to operands of type 'T' and 'int'. Doubling only makes sense for numbers, so Doubled shouldn't be generic at all. Make it a method for int arrays, and keep Last generic, so it prints:

                    ```text
                    Last roll: 2
                    Doubled: 4
                    ```
                    """,
                BrokenCode = """
                    int[] rolls = [4, 6, 2];
                    Console.WriteLine($"Last roll: {Last(rolls)}");
                    Console.WriteLine($"Doubled: {Doubled(rolls)}");

                    T Last<T>(T[] items) => items[^1];

                    T Doubled<T>(T[] items) => Last(items) * 2;
                    """,
                ExpectedOutput = "Last roll: 2\nDoubled: 4",
                Hint = "Inside a generic method, T could be any type, and most types can't be multiplied. Which type does Doubled really need?",
                Solution = """
                    int[] rolls = [4, 6, 2];
                    Console.WriteLine($"Last roll: {Last(rolls)}");
                    Console.WriteLine($"Doubled: {Doubled(rolls)}");

                    T Last<T>(T[] items) => items[^1];

                    int Doubled(int[] items) => Last(items) * 2;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a generic?",
                null,
                ["Code written once to work with many types, with the type filled in where it's used", "A method that only works with strings", "A class with no fields", "Code whose type changes while the program runs"],
                0,
                "A generic has a stand-in, such as T, where a type would go. Each use fills it in with a real type, and the compiler checks every use."),
            new QuizQuestion(
                "What does the <T> after Last do here?",
                "T Last<T>(T[] items) => items[^1];",
                ["It makes Last generic: T stands for a type that's filled in at each use", "It makes Last hand back true or false", "It limits Last to text", "It compares Last with T"],
                0,
                "Angle brackets after a method's name, holding a stand-in, make it generic. T is then used as a type inside."),
            new QuizQuestion(
                "rolls is an int[]. What type does Last(rolls) hand back?",
                "T Last<T>(T[] items) => items[^1];",
                ["int", "T", "object", "int[]"],
                0,
                "C# fills T in from the array passed: an int[] makes T int, so Last hands back an int, ready for maths with no cast."),
            new QuizQuestion(
                "Why is a generic better than an object[] for this job?",
                null,
                ["The type is kept: no casts, no boxing, and a mix-up is a compile error instead of a crash", "An object[] can't hold ints at all", "An object[] can't be passed to a method", "Generics run the program in a different order"],
                0,
                "With object, the type is lost: you cast to get values back, ints are boxed, and a wrong cast is only found when it runs. A generic keeps the real type."),
            new QuizQuestion(
                "Which of these can't go inside T Pick<T>(T[] items)?",
                null,
                ["return items[0] + items[1];", "return items[0];", "T first = items[0];", "return items[items.Length - 1];"],
                0,
                "T could be any type, and not every type has +, so that line is CS0019. Storing a T and handing one back work for every type."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.1.c1", "What is a generic?", "Code written once with a stand-in, such as T, where a type would go. Each use fills in a real type."),
            new RecapCard("2.13.1.c2", "How do you make a method generic?", "Put a stand-in in angle brackets after its name, as in T Last<T>(T[] items), and use T as a type inside."),
            new RecapCard("2.13.1.c3", "Why use a generic instead of object?", "The type is kept: no casts, no boxing, and a mix-up is a compile error instead of a crash while the game runs."),
            new RecapCard("2.13.1.c4", "What can code inside a generic method do with a T?", "Only what works for every type: store it, pass it on, hand it back, put it in text. Not +, and not members such as Name."),
        ],
    };

    private static LessonContent GenericMethods() => new()
    {
        LessonId = "2.13.2",
        Concept = """
            Lesson 2.13.1 wrote `Last<T>` without naming its parts. They have names, and you'll meet them in error messages and in .NET's documentation, so this lesson puts them to work.

            A **generic method** is a method with its own type parameter, such as `T Last<T>(T[] items)`. The **type parameter** is the stand-in for a type, written in angle brackets after the method's name: here, T. The **type argument** is the real type used for it in a call: in `Last<string>(log)`, the type argument is string.

            **Why you'd want them.** Small jobs that don't care what they're working with come up all the time in a game: swap two things, pick one of two, fill a belt with copies of one potion, move the first in line to the back. Each is one generic method, written once and used for heroes' names, dice, potions and anything else.

            You've met this pattern before, one level down. A parameter (lesson 1.7.3) is a gap for a value, and each call fills it with an argument. A type parameter is a gap for a type, and each call fills it with a type argument.

            **Two ways to call one:**

            ```
            string[] log = ["You enter the cave.", "You find a torch."];

            Console.WriteLine(Last<string>(log));
            Console.WriteLine(Last(log));

            T Last<T>(T[] items) => items[^1];
            ```

            ```text
            You find a torch.
            You find a torch.
            ```

            **Piece by piece:**

            - `Last<string>(log)` writes the type argument itself: for this call, T is string.
            - `Last(log)` leaves it out. C# matches the argument, a string[], against the parameter, a T[], and works out that T is string. That's **type inference**, from lesson 1.11.2, used for a call.
            - Once compiled, the two calls are exactly the same. Most code leaves the type argument out, and writes it only when C# can't work it out, or when it makes the code clearer.

            **T can go anywhere a type can:** in the parameters, including ref and out ones (lessons 1.13.3 and 1.13.4), in the return type, and in the method's own variables:

            ```
            string leader = "Ayla";
            string follower = "Bram";
            Swap(ref leader, ref follower);
            Console.WriteLine($"{leader} leads, {follower} follows.");

            void Swap<T>(ref T a, ref T b)
            {
                T held = a;
                a = b;
                b = held;
            }
            ```

            That prints `Bram leads, Ayla follows.` `T held` is a local variable whose type is whatever T is in this call.

            **When C# can't work it out.** Type inference only looks at the arguments. If T is only in the return type, there's nothing to look at, so you must write it:

            ```
            bool[] opened = Slots<bool>(3);

            T[] Slots<T>(int count) => new T[count];
            ```

            That's why `Enum.GetValues<HeroClass>()` in lesson 1.16.3 always names its type argument: it has no arguments at all.

            **The rules:**

            1. A generic method has its type parameters in angle brackets after its name.
            2. Use them anywhere a type goes: parameters, the return type and variables.
            3. Each call has type arguments: written in angle brackets, or worked out from the arguments.
            4. If C# can't work them out, write them.
            5. A generic method can go anywhere a method can: at the bottom of the file, or in a class.

            **Common mistakes:**

            - `bool[] opened = Slots(3);` is **CS0411**, The type arguments for method 'Slots<T>(int)' cannot be inferred from the usage. Try specifying the type arguments explicitly. Where the result goes doesn't count.
            - Naming the wrong type argument: `Last<string>(rolls)` with an int[] is **CS1503**, Argument 1: cannot convert from 'int[]' to 'string[]'. Once you've said T is string, the method wants a string[].
            - Arguments that disagree. With `T Either<T>(bool first, T a, T b)`, the call `Either(true, "Ayla", 3)` would need T to be a string and an int at once, so it's CS0411 too.
            """,
        UnderTheHood = """
            **How C# works out T.** It goes through the arguments one at a time, matching each argument's type against its parameter's type. Matching string[] against T[] says T could be string. When the arguments suggest more than one type, C# picks one that all the others convert to. In `Either(true, 3, 2.5)`, 3 suggests int and 2.5 suggests double, and an int converts to a double by itself (lesson 1.11.3), so T is double. When there's no such type, as with a string and an int, it gives up with CS0411.

            **Only the arguments count.** C# never looks at where the result is going. `bool[] opened = Slots(3);` looks as if it says bool, but it's the same rule as for overloads in lesson 1.13.2: a call has to make sense on its own, before anything is done with its result.

            **The type argument is written into the compiled code.** Whether you typed `Last<string>(log)` or `Last(log)`, the IL says Last<string> in both places. Type inference is a convenience while you write, and costs nothing when the program runs.

            **Generic methods call each other.** Inside a generic method, you can call another and hand it your own T. If `First<T>` called `Last(items)`, C# would work out that Last's T is the same as First's.
            """,
        Examples =
        [
            new WorkedExample(
                "Naming the type argument, or not",
                """
                string[] log = ["You enter the cave.", "You find a torch."];
                int[] rolls = [4, 6, 2];

                Console.WriteLine(Last<string>(log));
                Console.WriteLine(Last(log));
                Console.WriteLine(Last<int>(rolls));
                Console.WriteLine(Last(rolls));

                T Last<T>(T[] items) => items[^1];
                """,
                """
                This prints:

                ```text
                You find a torch.
                You find a torch.
                2
                2
                ```

                The first and third calls write their type argument: string, then int. The second and fourth leave it out, and C# works it out from the array each one passes. Each pair does exactly the same thing.

                **Try this:** change the third call to `Last<string>(rolls)`. The compiler refuses with CS1503: once you've said T is string, an int[] doesn't fit.
                """),
            new WorkedExample(
                "Swap: T in a variable",
                """
                string leader = "Ayla";
                string follower = "Bram";
                int first = 3;
                int second = 6;

                Swap(ref leader, ref follower);
                Swap(ref first, ref second);

                Console.WriteLine($"{leader} leads, {follower} follows.");
                Console.WriteLine($"Dice: {first} then {second}");

                void Swap<T>(ref T a, ref T b)
                {
                    T held = a;
                    a = b;
                    b = held;
                }
                """,
                """
                This prints:

                ```text
                Bram leads, Ayla follows.
                Dice: 6 then 3
                ```

                Swap takes two ref parameters (lesson 1.13.3), so it changes the caller's own variables. T is in three places: both parameters and the local variable `held`, which keeps a's value safe while a is overwritten. In the first call T is string, in the second it's int.

                **Try this:** call `Swap(ref leader, ref first);`. T can't be a string and an int at once, so it's CS0411.
                """),
            new WorkedExample(
                "When you must name it",
                """
                bool[] opened = Slots<bool>(3);
                opened[1] = true;
                Console.WriteLine(string.Join(", ", opened));

                int[] tally = Slots<int>(4);
                tally[0] = 7;
                Console.WriteLine(string.Join(", ", tally));

                T[] Slots<T>(int count) => new T[count];
                """,
                """
                This prints:

                ```text
                False, True, False
                7, 0, 0, 0
                ```

                Slots makes a new array of T, with as many elements as you ask for. Its only argument is an int count, which says nothing about T, so every call names the type argument.

                A new array starts with every element at its default value, from lesson 2.1.4: false for bools and 0 for ints. That's why the chests start shut and the tally starts at zero.

                **Try this:** remove `<bool>` from the first line. The compiler says CS0411: it can't work T out, even though the result is going into a bool[].
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                double[] prices = [2.5, 4.0, 1.25];
                var last = Last(prices);
                Console.WriteLine(last * 2);

                T Last<T>(T[] items) => items[^1];
                """,
                "What does this print?",
                ["2.5", "1.25", "2", "Error CS0411: T can't be worked out"],
                0,
                "prices is a double[], so C# works out that T is double, and last is the double 1.25. Doubled, that's 2.5."),
            new PredictQuestion(
                """
                int[] rolls = [4, 6];
                Console.WriteLine(Last<string>(rolls));

                T Last<T>(T[] items) => items[^1];
                """,
                "What happens?",
                ["Error CS1503: an int[] can't be a string[]", "It prints 6", "It prints \"6\" as text", "Error CS0411"],
                0,
                "Writing <string> says T is string, so Last wants a string[]. rolls is an int[], and there's no conversion from one to the other."),
            new PredictQuestion(
                """
                int[] scores = Slots(3);
                Console.WriteLine(scores.Length);

                T[] Slots<T>(int count) => new T[count];
                """,
                "What happens?",
                ["Error CS0411: the type argument can't be worked out", "It prints 3", "It prints 0", "Error CS1503"],
                0,
                "The only argument is an int count, which says nothing about T. Where the result goes doesn't count, so the call must name it: Slots<int>(3)."),
            new PredictQuestion(
                """
                int left = 5;
                int right = 9;
                Swap(ref left, ref right);
                Console.WriteLine($"{left} {right}");

                void Swap<T>(ref T a, ref T b)
                {
                    T held = a;
                    a = b;
                    b = held;
                }
                """,
                "What does this print?",
                ["9 5", "5 9", "9 9", "5 5"],
                0,
                "T is int. held keeps 5, a becomes 9, then b becomes the 5 that was held. Because a and b are ref parameters, the caller's left and right change."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Say the type out loud",
                Prompt = """
                    Both calls here leave C# to work out the type argument. Change them so each writes its type argument itself. The output stays the same:

                    ```text
                    Cole
                    2
                    ```
                    """,
                StarterCode = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] levels = [3, 5, 2];

                    Console.WriteLine(Last(party));
                    Console.WriteLine(Last(levels));

                    T Last<T>(T[] items) => items[^1];
                    """,
                ExpectedOutput = "Cole\n2",
                MustContain = ["Last<string>(party)", "Last<int>(levels)"],
                Hint = "The type argument goes in angle brackets between the method's name and its brackets. party holds strings; levels holds ints.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole"];
                    int[] levels = [3, 5, 2];

                    Console.WriteLine(Last<string>(party));
                    Console.WriteLine(Last<int>(levels));

                    T Last<T>(T[] items) => items[^1];
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e2",
                Tier = ExerciseTier.Core,
                Title = "A belt of the same",
                Prompt = """
                    Write a generic method `Fill` that takes one item and a count, and hands back a new array holding that many copies of the item. Use it to make a belt of 3 `Minor tonic` potions, and a training yard of 4 dummies with `50` health each, and print both joined with commas:

                    ```text
                    Minor tonic, Minor tonic, Minor tonic
                    50, 50, 50, 50
                    ```
                    """,
                ExpectedOutput = "Minor tonic, Minor tonic, Minor tonic\n50, 50, 50, 50",
                MustContain = ["Fill<T>", "Fill("],
                MustNotContain = ["Minor tonic, Minor", "50, 50"],
                Hint = "T[] Fill<T>(T item, int count). Inside, make T[] items = new T[count]; and set each element to item in a for loop.",
                Solution = """
                    string[] belt = Fill("Minor tonic", 3);
                    int[] dummies = Fill(50, 4);

                    Console.WriteLine(string.Join(", ", belt));
                    Console.WriteLine(string.Join(", ", dummies));

                    T[] Fill<T>(T item, int count)
                    {
                        T[] items = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            items[i] = item;
                        }

                        return items;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Either one",
                Prompt = """
                    Write a generic method `Either` that takes a bool and two values of the same type, and hands back the first value if the bool is true, or the second if it's false. It's night, so the hero lights a `Lantern` rather than a `Torch`, and the wolf isn't an elite, so it has `25` health rather than `40`. Use Either for both, with `isNight` and `isElite` variables, and print:

                    ```text
                    Light: Lantern
                    Health: 25
                    ```
                    """,
                ExpectedOutput = "Light: Lantern\nHealth: 25",
                MustContain = ["Either<T>", "Either(isNight", "Either(isElite"],
                MustNotContain = ["Light: Lantern", "Health: 25"],
                Hint = "T Either<T>(bool first, T a, T b) fits on one line with the conditional operator ?: from lesson 1.12.1.",
                Solution = """
                    bool isNight = true;
                    bool isElite = false;

                    string light = Either(isNight, "Lantern", "Torch");
                    int health = Either(isElite, 40, 25);

                    Console.WriteLine($"Light: {light}");
                    Console.WriteLine($"Health: {health}");

                    T Either<T>(bool first, T a, T b) => first ? a : b;
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The night watch",
                Prompt = """
                    The party takes turns keeping watch, and each night whoever went first moves to the back. Write a generic method `Rotate` that hands back a new array with the first item moved to the end, using a spread and a range (lessons 1.15.1 and 1.15.2). Start with `Ayla`, `Bram` and `Cole`, and print three nights:

                    ```text
                    Night 1: Ayla, Bram, Cole
                    Night 2: Bram, Cole, Ayla
                    Night 3: Cole, Ayla, Bram
                    ```
                    """,
                ExpectedOutput = "Night 1: Ayla, Bram, Cole\nNight 2: Bram, Cole, Ayla\nNight 3: Cole, Ayla, Bram",
                MustContain = ["Rotate<T>", "Rotate("],
                MustNotContain = ["Night 2: Bram", "Bram, Cole, Ayla"],
                Hint = "The new array is everything from element 1 on, then element 0: [.. items[1..], items[0]]. In the loop, print the watch, then replace it with its rotation.",
                Solution = """
                    string[] watch = ["Ayla", "Bram", "Cole"];

                    for (int night = 1; night <= 3; night++)
                    {
                        Console.WriteLine($"Night {night}: {string.Join(", ", watch)}");
                        watch = Rotate(watch);
                    }

                    T[] Rotate<T>(T[] items) => [.. items[1..], items[0]];
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Name it yourself",
                Prompt = """
                    This won't run: Sharpen reports **CS0411**, The type arguments for method 'Slots<T>(int)' cannot be inferred from the usage. Try specifying the type arguments explicitly. Fix the call, not the method, so it prints:

                    ```text
                    Chest 1: shut
                    Chest 2: open
                    Chest 3: shut
                    ```
                    """,
                StarterCode = """
                    bool[] opened = Slots(3);
                    opened[1] = true;

                    for (int i = 0; i < opened.Length; i++)
                    {
                        Console.WriteLine($"Chest {i + 1}: {(opened[i] ? "open" : "shut")}");
                    }

                    T[] Slots<T>(int count) => new T[count];
                    """,
                ExpectedOutput = "Chest 1: shut\nChest 2: open\nChest 3: shut",
                MustContain = ["Slots<bool>(3)"],
                Hint = "Slots's only argument is a count, which says nothing about T. Write the type argument in angle brackets after Slots.",
                Solution = """
                    bool[] opened = Slots<bool>(3);
                    opened[1] = true;

                    for (int i = 0; i < opened.Length; i++)
                    {
                        Console.WriteLine($"Chest {i + 1}: {(opened[i] ? "open" : "shut")}");
                    }

                    T[] Slots<T>(int count) => new T[count];
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the trickster's curse",
                Prompt = """
                    Without looking back, write a generic method `Swap` that swaps the values of two variables of the same type, using ref parameters and a local variable of type T. A trickster spirit curses the hero: the `Ember blade` in the right hand and the `Oak shield` in the left trade places, and so do two dice showing `2` and `5`. Start with variables `left`, `right`, `red` and `blue`, swap each pair, and print:

                    ```text
                    Left: Ember blade, right: Oak shield
                    Dice: 5 and 2
                    ```
                    """,
                ExpectedOutput = "Left: Ember blade, right: Oak shield\nDice: 5 and 2",
                MustContain = ["Swap<T>", "ref T", "Swap(ref left, ref right)", "Swap(ref red, ref blue)"],
                MustNotContain = ["Left: Ember", "5 and 2"],
                Hint = "Start with left holding the shield and right holding the blade, red holding 2 and blue holding 5. Inside Swap, keep one value in a T variable while you overwrite it.",
                Solution = """
                    string left = "Oak shield";
                    string right = "Ember blade";
                    int red = 2;
                    int blue = 5;

                    Swap(ref left, ref right);
                    Swap(ref red, ref blue);

                    Console.WriteLine($"Left: {left}, right: {right}");
                    Console.WriteLine($"Dice: {red} and {blue}");

                    void Swap<T>(ref T a, ref T b)
                    {
                        T held = a;
                        a = b;
                        b = held;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Last, or a fallback",
                Prompt = """
                    `items[^1]` stops the program on an empty array. Write a safer generic method, `LastOr`, that takes an array and a fallback value of the same type, and hands back the last item, or the fallback if the array is empty. Use it on a log with two lines, on an empty log with the fallback `(nothing yet)`, and on an empty array of rolls with the fallback `0`:

                    ```text
                    Latest: You find a torch.
                    Latest: (nothing yet)
                    Last roll: 0
                    ```

                    The log's lines are `You enter the cave.` and `You find a torch.`, and an empty array is written `[]`.
                    """,
                ExpectedOutput = "Latest: You find a torch.\nLatest: (nothing yet)\nLast roll: 0",
                MustContain = ["LastOr<T>", "LastOr("],
                MustNotContain = ["Latest: You", "Latest: (nothing"],
                Hint = "T LastOr<T>(T[] items, T fallback). If items.Length is more than 0, hand back items[^1]; otherwise hand back fallback.",
                Solution = """
                    string[] log = ["You enter the cave.", "You find a torch."];
                    string[] quietLog = [];
                    int[] noRolls = [];

                    Console.WriteLine($"Latest: {LastOr(log, "(nothing yet)")}");
                    Console.WriteLine($"Latest: {LastOr(quietLog, "(nothing yet)")}");
                    Console.WriteLine($"Last roll: {LastOr(noRolls, 0)}");

                    T LastOr<T>(T[] items, T fallback) => items.Length > 0 ? items[^1] : fallback;
                    """,
            },
            new Exercise
            {
                Id = "2.13.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The marching order",
                Prompt = """
                    Before the party sets off, the player arranges the marching order with commands. Start with `Ayla`, `Bram`, `Cole` and `Dara`, and print the order. Then keep asking `Command?`:

                    - `swap 1 3` swaps the heroes at those places, counted from 1, using a generic `Swap` method with ref parameters. Array elements can be passed by ref: `ref party[0]`.
                    - `rotate` moves the first hero to the back, using a generic `Rotate` method.
                    - After either one, print the order again.
                    - `done` stops asking and prints who leads.
                    - Anything else prints `Try swap 1 2, rotate or done.`

                    If the player types `swap 1 3`, `rotate`, `dance`, `swap 2 4` and `done`, it prints:

                    ```text
                    Order: Ayla, Bram, Cole, Dara
                    Command?
                    Order: Cole, Bram, Ayla, Dara
                    Command?
                    Order: Bram, Ayla, Dara, Cole
                    Command?
                    Try swap 1 2, rotate or done.
                    Command?
                    Order: Bram, Cole, Dara, Ayla
                    Command?
                    Bram leads the way.
                    ```
                    """,
                ExpectedOutput = "Order: Ayla, Bram, Cole, Dara\nCommand?\nOrder: Cole, Bram, Ayla, Dara\nCommand?\nOrder: Bram, Ayla, Dara, Cole\nCommand?\nTry swap 1 2, rotate or done.\nCommand?\nOrder: Bram, Cole, Dara, Ayla\nCommand?\nBram leads the way.",
                Input = ["swap 1 3", "rotate", "dance", "swap 2 4", "done"],
                MustContain = ["Swap<T>", "Rotate<T>", "ref party["],
                MustNotContain = ["Order: Cole", "Bram leads"],
                Hint = "Split each command on spaces (lesson 1.9.5). For a swap, take 1 from each number to get the index. A while (true) loop with break for done and continue for a command it doesn't know keeps the printing in one place.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Cole", "Dara"];
                    Console.WriteLine($"Order: {string.Join(", ", party)}");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string[] words = (Console.ReadLine() ?? "done").Split(' ');

                        if (words[0] == "done")
                        {
                            break;
                        }

                        if (words[0] == "swap" && words.Length == 3)
                        {
                            int first = int.Parse(words[1]) - 1;
                            int second = int.Parse(words[2]) - 1;
                            Swap(ref party[first], ref party[second]);
                        }
                        else if (words[0] == "rotate")
                        {
                            party = Rotate(party);
                        }
                        else
                        {
                            Console.WriteLine("Try swap 1 2, rotate or done.");
                            continue;
                        }

                        Console.WriteLine($"Order: {string.Join(", ", party)}");
                    }

                    Console.WriteLine($"{party[0]} leads the way.");

                    void Swap<T>(ref T a, ref T b)
                    {
                        T held = a;
                        a = b;
                        b = held;
                    }

                    T[] Rotate<T>(T[] items) => [.. items[1..], items[0]];
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.2.d1",
                Prompt = """
                    This should print the last roll, but Sharpen reports **CS1503**: Argument 1: cannot convert from 'int[]' to 'string[]'. Fix the call so it prints:

                    ```text
                    Last roll: 2
                    ```
                    """,
                BrokenCode = """
                    int[] rolls = [4, 6, 2];
                    Console.WriteLine($"Last roll: {Last<string>(rolls)}");

                    T Last<T>(T[] items) => items[^1];
                    """,
                ExpectedOutput = "Last roll: 2",
                Hint = "The type argument in angle brackets says what T is. Which type does the array really hold? Or leave it out and let C# work it out.",
                Solution = """
                    int[] rolls = [4, 6, 2];
                    Console.WriteLine($"Last roll: {Last(rolls)}");

                    T Last<T>(T[] items) => items[^1];
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.2.d2",
                Prompt = """
                    This should print the wolf's health, but Sharpen reports **CS0411**: The type arguments for method 'Either<T>(bool, T, T)' cannot be inferred from the usage. Try specifying the type arguments explicitly. One of the arguments is the wrong type. Fix it so it prints:

                    ```text
                    Health: 25
                    ```
                    """,
                BrokenCode = """
                    bool isElite = false;
                    int health = Either(isElite, 40, "25");
                    Console.WriteLine($"Health: {health}");

                    T Either<T>(bool first, T a, T b) => first ? a : b;
                    """,
                ExpectedOutput = "Health: 25",
                Hint = "Both values must be the same type, because both are T. One of them is an int and the other is a string.",
                Solution = """
                    bool isElite = false;
                    int health = Either(isElite, 40, 25);
                    Console.WriteLine($"Health: {health}");

                    T Either<T>(bool first, T a, T b) => first ? a : b;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "In this method, what is the T inside the angle brackets?",
                "T Last<T>(T[] items) => items[^1];",
                ["The type parameter: a stand-in for a type", "The type argument", "The value Last hands back", "A variable holding the array"],
                0,
                "The type parameter is the stand-in, declared in angle brackets after the method's name. Each call fills it in with a type argument."),
            new QuizQuestion(
                "In Last<int>(rolls), what is int?",
                null,
                ["The type argument: the real type used for T in this call", "The type parameter", "A cast that turns rolls into an int", "The type of every call to Last, from now on"],
                0,
                "The type argument is the real type used for the type parameter, in this one call. Another call can use another type."),
            new QuizQuestion(
                "When must you write the type argument yourself?",
                null,
                ["When C# can't work it out from the arguments, such as when T is only in the return type", "Always: leaving it out is an error", "Only when the method is in a class", "Only when T is string"],
                0,
                "Type inference only looks at the arguments. If none of them mention T, or they can't be made to agree, you get CS0411 and must write it."),
            new QuizQuestion(
                "What type does Either(true, 3, 2.5) hand back?",
                "T Either<T>(bool first, T a, T b) => first ? a : b;",
                ["double", "int", "object", "Nothing: it's error CS0411"],
                0,
                "3 suggests int and 2.5 suggests double. An int converts to a double by itself, so C# picks double for T, and 3 becomes 3.0."),
            new QuizQuestion(
                "Where can T be used inside a generic method?",
                null,
                ["Anywhere a type goes: parameters, ref parameters, the return type and local variables", "Only in the parameters", "Only in the return type", "Only inside the angle brackets"],
                0,
                "Inside the method, T is a type like any other, so it can go anywhere a type goes, as Swap's local variable held shows."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.2.c1", "What's the difference between a type parameter and a type argument?", "The type parameter is the stand-in, such as T in Last<T>. The type argument is the real type used for it in a call, such as string in Last<string>(log)."),
            new RecapCard("2.13.2.c2", "What is a generic method?", "A method with its own type parameters in angle brackets after its name, such as T Last<T>(T[] items)."),
            new RecapCard("2.13.2.c3", "When does C# need you to write the type argument?", "When it can't work it out from the arguments, such as when T is only in the return type. Otherwise it's CS0411."),
            new RecapCard("2.13.2.c4", "Where can T be used in a generic method?", "Anywhere a type goes: parameters, ref and out parameters, the return type and local variables."),
        ],
    };

    private static LessonContent GenericClasses() => new()
    {
        LessonId = "2.13.3",
        Concept = """
            A generic method is one method for many types. A **generic class** is a class with type parameters, such as `Crate<T>`: one class for many types. Inside it, T can be the type of fields, properties, parameters and return values, and each use fills it in: a `Crate<string>` holds a string, and a `Crate<int>` holds an int.

            **Why you'd want one.** A game needs containers everywhere: a crate of arrows, a rack of swords, a shelf of potions in the shop, a purse of coins. Each is the same idea, things kept together, and each should hold only its own kind. A potion shelf that let a sword onto it would be a bug waiting to happen. A generic class is written once, and every use is checked for its own type.

            Think of the shelves in a shop. The carpenter builds every shelf the same way, and each gets a label when it's put up: Potions, Scrolls, Arrows. From then on, that shelf holds only what its label says.

            **A crate for anything:**

            ```
            var quiver = new Crate<string>("Ember arrows");
            var purse = new Crate<int>(250);

            Console.WriteLine(quiver.Contents);
            Console.WriteLine(purse.Contents + 50);

            class Crate<T>
            {
                public T Contents { get; }

                public Crate(T contents)
                {
                    Contents = contents;
                }
            }
            ```

            ```text
            Ember arrows
            300
            ```

            **Piece by piece:**

            - `class Crate<T>` declares a generic class, with T as its type parameter.
            - `public T Contents { get; }` is a property whose type is T. In a `Crate<string>` it's a string; in a `Crate<int>` it's an int.
            - `public Crate(T contents)` is the constructor. There's no `<T>` after its name: the T belongs to the class, and the constructor just uses it.
            - `new Crate<string>("Ember arrows")` makes one. The type argument goes after the class's name. C# never works it out from a constructor's arguments, so you always write it, or let it come from the variable's type with the `new()` of lesson 2.1.3: `Crate<string> quiver = new("Ember arrows");`.
            - `purse.Contents + 50`: in a `Crate<int>`, Contents is an int, so the sum needs no cast.

            **Each filled-in class is its own type.** `Crate<string>` and `Crate<int>` come from the same code, but they're different types. A `Crate<int>` variable can't hold a `Crate<string>`, and a `Crate<string>` only takes strings.

            **Shorter with a primary constructor.** The primary constructors of lesson 2.4.7 work with generic classes too:

            ```
            class Crate<T>(T contents)
            {
                public T Contents { get; } = contents;
            }
            ```

            **The rules:**

            1. Type parameters go in angle brackets after the class's name.
            2. Inside, use T for fields, properties, parameters, return types and variables.
            3. The constructor is written without `<T>`.
            4. Make one with the type argument after the class's name: `new Crate<int>(250)`.
            5. Each type argument gives a separate type.
            6. As in a generic method, the code inside can only do with T what every type can do.

            **Common mistakes:**

            - Leaving out the type argument: `new Crate("Ember arrows")` is **CS0305**, Using the generic type 'Crate<T>' requires 1 type arguments.
            - Mixing two up: `Crate<int> purse = quiver;` is **CS0029**, Cannot implicitly convert type 'Crate<string>' to 'Crate<int>'.
            - The wrong thing in: `new Crate<int>("lots")` is **CS1503**, Argument 1: cannot convert from 'string' to 'int'.
            - Using a member T might not have: `Contents.Name` inside the class is **CS1061**, 'T' does not contain a definition for 'Name'. Plenty of types have no Name. Lesson 2.13.5 shows how to promise one.
            """,
        UnderTheHood = """
            **One definition, many types.** The compiled program holds `Crate<T>` once. Its name there is Crate`1: a backtick and the number of type parameters. You can see it yourself: `purse.GetType().Name` gives Crate`1, using the GetType of lesson 2.8.9. The first time the program uses `Crate<int>`, the runtime builds that type from the definition, and `Crate<string>` is built separately.

            **Each has its own static members.** Because `Crate<int>` and `Crate<string>` are separate types, a static field in `Crate<T>` (lesson 2.6.1) exists once for each of them. A static count of crates counts `Crate<int>`s and `Crate<string>`s apart. Lesson 2.13.10 comes back to this.

            **No boxes.** A `Crate<int>` keeps a real int in its property, laid out as if you'd written a class just for ints, so nothing is boxed.

            **Why new needs the type argument.** C# works out a generic method's type arguments, but never a class's from its constructor. One reason: a class called Crate with no type parameters could exist beside `Crate<T>`, and `new Crate(...)` would then mean that one. Lesson 2.13.6 shows how both can exist.
            """,
        Examples =
        [
            new WorkedExample(
                "A crate for anything",
                """
                var quiver = new Crate<string>("Ember arrows");
                var purse = new Crate<int>(250);

                Console.WriteLine(quiver.Contents);
                Console.WriteLine(purse.Contents + 50);

                class Crate<T>
                {
                    public T Contents { get; }

                    public Crate(T contents)
                    {
                        Contents = contents;
                    }
                }
                """,
                """
                This prints `Ember arrows` and then `300`.

                One class, two uses. quiver is a `Crate<string>`, so its Contents is a string. purse is a `Crate<int>`, so its Contents is an int, and adding 50 is ordinary maths.

                The constructor is written `public Crate(T contents)`, with no `<T>` after Crate: it uses the class's T.

                **Try this:** add `Crate<int> other = quiver;`. Read the error, CS0029: a crate of strings is a different type from a crate of ints.
                """),
            new WorkedExample(
                "A shelf that grows",
                """
                var shelf = new Shelf<Potion>();
                shelf.Add(new Potion("Minor tonic", 6));
                shelf.Add(new Potion("Moss salve", 9));

                Console.WriteLine($"{shelf.Count} potions for sale:");
                shelf.Show();

                record Potion(string Name, int Price);

                class Shelf<T>
                {
                    private T[] _items = [];

                    public int Count => _items.Length;

                    public void Add(T item)
                    {
                        _items = [.. _items, item];
                    }

                    public void Show()
                    {
                        foreach (T item in _items)
                        {
                            Console.WriteLine($"  {item}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                2 potions for sale:
                  Potion { Name = Minor tonic, Price = 6 }
                  Potion { Name = Moss salve, Price = 9 }
                ```

                The shelf keeps its items in a private array of T, which starts empty. Add makes a new array with everything that was there, plus the new item, using a spread (lesson 1.15.1). Count is a computed property (lesson 2.3.6).

                Show puts each item into a string, which calls its ToString. Every type has a ToString (lesson 2.8.9), so that works for any T, and here it's the record's own.

                **Try this:** add `var scrolls = new Shelf<string>();`, put two scrolls on it, and show it. Then try `shelf.Add("Frost");` on the potion shelf: CS1503, because a string isn't a Potion.
                """),
            new WorkedExample(
                "Taking one back off",
                """
                var rack = new Rack<Sword>();
                rack.Put(new Sword("Iron sword", 8));
                rack.Put(new Sword("Ember blade", 14));

                Sword best = rack.Take(1);
                Console.WriteLine($"You take the {best.Name}: {best.Damage} damage.");
                Console.WriteLine($"{rack.Count} left on the rack.");

                record Sword(string Name, int Damage);

                class Rack<T>
                {
                    private T[] _items = [];

                    public int Count => _items.Length;

                    public void Put(T item)
                    {
                        _items = [.. _items, item];
                    }

                    public T Take(int index)
                    {
                        T item = _items[index];
                        _items = [.. _items[..index], .. _items[(index + 1)..]];
                        return item;
                    }
                }
                """,
                """
                This prints `You take the Ember blade: 14 damage.` and then `1 left on the rack.`

                Take hands back a T. On a `Rack<Sword>`, that's a Sword, so `best.Name` and `best.Damage` work with no cast. Inside Take, T is a local variable's type too.

                The new array is built from the items before the index and the items after it, using ranges from lesson 1.15.2, so the taken sword is left out.

                **Try this:** take index 0 instead, and see the iron sword come off the rack.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var purse = new Crate<int>(40);
                Console.WriteLine(purse.Contents * 2);

                class Crate<T>(T contents)
                {
                    public T Contents { get; } = contents;
                }
                """,
                "What does this print?",
                ["80", "40", "4040", "Error CS0019: a T can't be multiplied"],
                0,
                "In a Crate<int>, Contents is an int. The * 2 happens outside the class, where the compiler knows that, so it's ordinary maths: 80."),
            new PredictQuestion(
                """
                var crate = new Crate("Ember arrows");
                Console.WriteLine(crate.Contents);

                class Crate<T>(T contents)
                {
                    public T Contents { get; } = contents;
                }
                """,
                "What happens?",
                ["Error CS0305: Crate<T> needs a type argument", "It prints Ember arrows", "C# works out that T is string", "Error CS0246"],
                0,
                "C# never works out a class's type arguments from its constructor. Write new Crate<string>(\"Ember arrows\")."),
            new PredictQuestion(
                """
                var arrows = new Crate<string>("Ember arrows");
                Crate<int> purse = arrows;

                class Crate<T>(T contents)
                {
                    public T Contents { get; } = contents;
                }
                """,
                "What happens?",
                ["Error CS0029: a Crate<string> isn't a Crate<int>", "purse now holds the arrows", "purse holds 0", "It compiles, then crashes when it runs"],
                0,
                "Each type argument makes a separate type. They come from the same code, but there's no conversion from one to the other."),
            new PredictQuestion(
                """
                var purse = new Crate<int>("lots");

                class Crate<T>(T contents)
                {
                    public T Contents { get; } = contents;
                }
                """,
                "What happens?",
                ["Error CS1503: a string can't be an int", "purse holds \"lots\"", "purse holds 0", "C# changes T to string"],
                0,
                "<int> says T is int for this crate, so its constructor wants an int. The type argument decides, not the value passed."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Two crates into one",
                Prompt = """
                    ArrowCrate and GoldCrate are the same class apart from one type. Replace them with one generic class, `Crate<T>`, and make the quiver a `Crate<string>` and the purse a `Crate<int>`. The output stays the same:

                    ```text
                    Ember arrows
                    300
                    ```
                    """,
                StarterCode = """
                    var quiver = new ArrowCrate("Ember arrows");
                    var purse = new GoldCrate(250);

                    Console.WriteLine(quiver.Contents);
                    Console.WriteLine(purse.Contents + 50);

                    class ArrowCrate(string contents)
                    {
                        public string Contents { get; } = contents;
                    }

                    class GoldCrate(int contents)
                    {
                        public int Contents { get; } = contents;
                    }
                    """,
                ExpectedOutput = "Ember arrows\n300",
                MustContain = ["class Crate<T>", "new Crate<string>", "new Crate<int>"],
                MustNotContain = ["ArrowCrate", "GoldCrate"],
                Hint = "Keep one class, rename it Crate, put <T> after its name, and use T where it said string or int. Then put the type argument after Crate in each new.",
                Solution = """
                    var quiver = new Crate<string>("Ember arrows");
                    var purse = new Crate<int>(250);

                    Console.WriteLine(quiver.Contents);
                    Console.WriteLine(purse.Contents + 50);

                    class Crate<T>(T contents)
                    {
                        public T Contents { get; } = contents;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A pouch for anything",
                Prompt = """
                    Write a generic class `Pouch<T>` with a property `Held`, set by its constructor. Make one pouch holding the string `Moonstone`, and another holding the int `12`, the coins in it. Print what each holds, then the coins doubled, reading them from the property:

                    ```text
                    First pouch: Moonstone
                    Second pouch: 12
                    Doubled: 24
                    ```
                    """,
                ExpectedOutput = "First pouch: Moonstone\nSecond pouch: 12\nDoubled: 24",
                MustContain = ["class Pouch<T>", "new Pouch<string>", "new Pouch<int>", ".Held"],
                MustNotContain = ["24", "First pouch: Moonstone"],
                Hint = "Copy the shape of the shorter Crate<T>, with a primary constructor, and call the property Held. In a Pouch<int>, Held is an int, so * 2 just works.",
                Solution = """
                    var gemPouch = new Pouch<string>("Moonstone");
                    var coinPouch = new Pouch<int>(12);

                    Console.WriteLine($"First pouch: {gemPouch.Held}");
                    Console.WriteLine($"Second pouch: {coinPouch.Held}");
                    Console.WriteLine($"Doubled: {coinPouch.Held * 2}");

                    class Pouch<T>(T held)
                    {
                        public T Held { get; } = held;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e3",
                Tier = ExerciseTier.Core,
                Title = "A label on anything",
                Prompt = """
                    Write a generic class `Tagged<T>` with a string property `Label`, a property `Value` of type T, both set by its constructor, and a method `Describe` that hands back the label, a colon and the value. Make three: `Gold` with the int `40`, `Weather` with the string `Rain`, and `Door locked` with the bool `true`. Print each one's Describe:

                    ```text
                    Gold: 40
                    Weather: Rain
                    Door locked: True
                    ```
                    """,
                ExpectedOutput = "Gold: 40\nWeather: Rain\nDoor locked: True",
                MustContain = ["class Tagged<T>", "Describe()", "Tagged<bool>"],
                MustNotContain = ["\"Gold: ", "Weather: Rain"],
                Hint = "The primary constructor takes (string label, T value). Describe can be one line: public string Describe() => $\"{Label}: {Value}\";",
                Solution = """
                    var gold = new Tagged<int>("Gold", 40);
                    var weather = new Tagged<string>("Weather", "Rain");
                    var door = new Tagged<bool>("Door locked", true);

                    Console.WriteLine(gold.Describe());
                    Console.WriteLine(weather.Describe());
                    Console.WriteLine(door.Describe());

                    class Tagged<T>(string label, T value)
                    {
                        public string Label { get; } = label;
                        public T Value { get; } = value;

                        public string Describe() => $"{Label}: {Value}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e4",
                Tier = ExerciseTier.Core,
                Title = "The scroll shelf",
                Prompt = """
                    Write a generic class `Shelf<T>` that starts empty and grows as things are added: a private array of T, an `Add` method, a `Count` property, and a `Show` method that prints each item on its own line with two spaces in front. Put the scrolls `Light`, `Frost` and `Mending` on a `Shelf<string>`, then print how many there are and show them:

                    ```text
                    3 scrolls on the shelf:
                      Light
                      Frost
                      Mending
                    ```
                    """,
                ExpectedOutput = "3 scrolls on the shelf:\n  Light\n  Frost\n  Mending",
                MustContain = ["class Shelf<T>", "new Shelf<string>", ".Count"],
                MustNotContain = ["3 scrolls", "  Light"],
                Hint = "private T[] _items = [];. Add replaces it with [.. _items, item], and Count is _items.Length.",
                Solution = """
                    var shelf = new Shelf<string>();
                    shelf.Add("Light");
                    shelf.Add("Frost");
                    shelf.Add("Mending");

                    Console.WriteLine($"{shelf.Count} scrolls on the shelf:");
                    shelf.Show();

                    class Shelf<T>
                    {
                        private T[] _items = [];

                        public int Count => _items.Length;

                        public void Add(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public void Show()
                        {
                            foreach (T item in _items)
                            {
                                Console.WriteLine($"  {item}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the ring slot",
                Prompt = """
                    Without looking back, write a generic class `Slot<T>`. Its constructor sets a property `Item`, which other code can read but only the slot can change. A method `Replace` takes a new item, puts it in the slot, and hands back the item that was there. Use a `Slot<string>` for a ring, starting with a `Copper ring` and replaced by an `Ember ring`, and a `Slot<int>` for a wand's charges, starting at `3` and replaced by `5`:

                    ```text
                    Took off the Copper ring, now wearing the Ember ring
                    Charges: 3, now 5
                    ```
                    """,
                ExpectedOutput = "Took off the Copper ring, now wearing the Ember ring\nCharges: 3, now 5",
                MustContain = ["class Slot<T>", "Replace(", "private set"],
                MustNotContain = ["off the Copper", "3, now 5"],
                Hint = "Item is { get; private set; }. Replace keeps the old item in a T variable, stores the new one, and returns the old.",
                Solution = """
                    var ring = new Slot<string>("Copper ring");
                    var charges = new Slot<int>(3);

                    string oldRing = ring.Replace("Ember ring");
                    int oldCharges = charges.Replace(5);

                    Console.WriteLine($"Took off the {oldRing}, now wearing the {ring.Item}");
                    Console.WriteLine($"Charges: {oldCharges}, now {charges.Item}");

                    class Slot<T>(T item)
                    {
                        public T Item { get; private set; } = item;

                        public T Replace(T newItem)
                        {
                            T old = Item;
                            Item = newItem;
                            return old;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Take one down",
                Prompt = """
                    This won't run yet: the rack has no `Take` method. Add one. It takes an index counted from 0, removes the item there, and hands it back. Build the new array from the items before the index and the items after it, with ranges (lesson 1.15.2). Then the program prints:

                    ```text
                    You take the Ember blade: 14 damage.
                    2 left on the rack.
                      Sword { Name = Iron sword, Damage = 8 }
                      Sword { Name = Bone axe, Damage = 11 }
                    ```
                    """,
                StarterCode = """
                    var rack = new Rack<Sword>();
                    rack.Put(new Sword("Iron sword", 8));
                    rack.Put(new Sword("Ember blade", 14));
                    rack.Put(new Sword("Bone axe", 11));

                    Sword taken = rack.Take(1);
                    Console.WriteLine($"You take the {taken.Name}: {taken.Damage} damage.");
                    Console.WriteLine($"{rack.Count} left on the rack.");
                    rack.Show();

                    record Sword(string Name, int Damage);

                    class Rack<T>
                    {
                        private T[] _items = [];

                        public int Count => _items.Length;

                        public void Put(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public void Show()
                        {
                            foreach (T item in _items)
                            {
                                Console.WriteLine($"  {item}");
                            }
                        }

                        // Add Take here.
                    }
                    """,
                ExpectedOutput = "You take the Ember blade: 14 damage.\n2 left on the rack.\n  Sword { Name = Iron sword, Damage = 8 }\n  Sword { Name = Bone axe, Damage = 11 }",
                MustContain = ["T Take("],
                Hint = "public T Take(int index). Keep _items[index] in a T variable, rebuild _items from _items[..index] and _items[(index + 1)..], then return what you kept.",
                Solution = """
                    var rack = new Rack<Sword>();
                    rack.Put(new Sword("Iron sword", 8));
                    rack.Put(new Sword("Ember blade", 14));
                    rack.Put(new Sword("Bone axe", 11));

                    Sword taken = rack.Take(1);
                    Console.WriteLine($"You take the {taken.Name}: {taken.Damage} damage.");
                    Console.WriteLine($"{rack.Count} left on the rack.");
                    rack.Show();

                    record Sword(string Name, int Damage);

                    class Rack<T>
                    {
                        private T[] _items = [];

                        public int Count => _items.Length;

                        public void Put(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public void Show()
                        {
                            foreach (T item in _items)
                            {
                                Console.WriteLine($"  {item}");
                            }
                        }

                        public T Take(int index)
                        {
                            T item = _items[index];
                            _items = [.. _items[..index], .. _items[(index + 1)..]];
                            return item;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Before and after",
                Prompt = """
                    Write a generic class `Tracker<T>` that remembers a value and the one before it. Its constructor takes a starting value, which is both its `Previous` and its `Latest` at first. A `Record` method moves the latest value into Previous, stores the new value as Latest, and adds 1 to a `Changes` count. Other code can read all three properties, but only the tracker can change them.

                    Track the weather, starting `Clear`, then `Rain`, and the hero's health, starting at `90`, then `72`, then `65`:

                    ```text
                    Weather: Clear -> Rain, changes: 1
                    Health: 72 -> 65, changes: 2
                    ```
                    """,
                ExpectedOutput = "Weather: Clear -> Rain, changes: 1\nHealth: 72 -> 65, changes: 2",
                MustContain = ["class Tracker<T>", "private set", "Record("],
                MustNotContain = ["Clear -> Rain", "72 -> 65"],
                Hint = "Three auto-properties with private set: Previous and Latest of type T, both starting at the constructor's value, and an int Changes. Record has three lines.",
                Solution = """
                    var weather = new Tracker<string>("Clear");
                    var health = new Tracker<int>(90);

                    weather.Record("Rain");
                    health.Record(72);
                    health.Record(65);

                    Console.WriteLine($"Weather: {weather.Previous} -> {weather.Latest}, changes: {weather.Changes}");
                    Console.WriteLine($"Health: {health.Previous} -> {health.Latest}, changes: {health.Changes}");

                    class Tracker<T>(T start)
                    {
                        public T Previous { get; private set; } = start;
                        public T Latest { get; private set; } = start;
                        public int Changes { get; private set; }

                        public void Record(T value)
                        {
                            Previous = Latest;
                            Latest = value;
                            Changes++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A menu of anything",
                Prompt = """
                    Emberfall asks the player to choose things all the time: a potion to buy, a road to take, a reply to give. Write one generic class, `Menu<T>`, for all of them. Its constructor takes a title. `Add` adds an option of type T. `Ask` prints the title and every option numbered from 1, then keeps printing `Choose 1 to 3:` (with the real number of options) and reading a number until it gets one in range, and hands back the chosen option.

                    Use a `Menu<Potion>` for the apothecary, where Potion is a positional record with a `Name` and a `Price` whose ToString gives `Minor tonic (6 gold)`, and a `Menu<string>` for the roads. If the player types `5`, `2` and `2`, it prints:

                    ```text
                    The apothecary
                    1. Minor tonic (6 gold)
                    2. Moss salve (9 gold)
                    3. Troll draught (30 gold)
                    Choose 1 to 3:
                    Choose 1 to 3:
                    You buy a Moss salve for 9 gold.
                    Where next?
                    1. North to the mill
                    2. East to Ashford
                    Choose 1 to 2:
                    Road chosen: East to Ashford
                    ```
                    """,
                ExpectedOutput = "The apothecary\n1. Minor tonic (6 gold)\n2. Moss salve (9 gold)\n3. Troll draught (30 gold)\nChoose 1 to 3:\nChoose 1 to 3:\nYou buy a Moss salve for 9 gold.\nWhere next?\n1. North to the mill\n2. East to Ashford\nChoose 1 to 2:\nRoad chosen: East to Ashford",
                Input = ["5", "2", "2"],
                MustContain = ["class Menu<T>", "new Menu<Potion>", "new Menu<string>", "T Ask("],
                MustNotContain = ["1. Minor tonic", "Choose 1 to 3"],
                Hint = "Keep the options in a private T[] that Add grows. In Ask, a while (true) loop reads with int.TryParse and returns _options[number - 1] once the number is between 1 and the count. Give the record its ToString with public override string ToString() => ...",
                Solution = """
                    var shop = new Menu<Potion>("The apothecary");
                    shop.Add(new Potion("Minor tonic", 6));
                    shop.Add(new Potion("Moss salve", 9));
                    shop.Add(new Potion("Troll draught", 30));

                    var roads = new Menu<string>("Where next?");
                    roads.Add("North to the mill");
                    roads.Add("East to Ashford");

                    Potion bought = shop.Ask();
                    Console.WriteLine($"You buy a {bought.Name} for {bought.Price} gold.");

                    string road = roads.Ask();
                    Console.WriteLine($"Road chosen: {road}");

                    record Potion(string Name, int Price)
                    {
                        public override string ToString() => $"{Name} ({Price} gold)";
                    }

                    class Menu<T>(string title)
                    {
                        private T[] _options = [];

                        public void Add(T option)
                        {
                            _options = [.. _options, option];
                        }

                        public T Ask()
                        {
                            Console.WriteLine(title);
                            for (int i = 0; i < _options.Length; i++)
                            {
                                Console.WriteLine($"{i + 1}. {_options[i]}");
                            }

                            while (true)
                            {
                                Console.WriteLine($"Choose 1 to {_options.Length}:");
                                if (int.TryParse(Console.ReadLine(), out int number) && number >= 1 && number <= _options.Length)
                                {
                                    return _options[number - 1];
                                }
                            }
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.3.d1",
                Prompt = """
                    This should print what's in the quiver, but Sharpen reports **CS0305**: Using the generic type 'Crate<T>' requires 1 type arguments. Fix it so it prints:

                    ```text
                    Ember arrows
                    ```
                    """,
                BrokenCode = """
                    var quiver = new Crate("Ember arrows");
                    Console.WriteLine(quiver.Contents);

                    class Crate<T>(T contents)
                    {
                        public T Contents { get; } = contents;
                    }
                    """,
                ExpectedOutput = "Ember arrows",
                Hint = "C# never works out a class's type argument from its constructor. Say what goes in this crate.",
                Solution = """
                    var quiver = new Crate<string>("Ember arrows");
                    Console.WriteLine(quiver.Contents);

                    class Crate<T>(T contents)
                    {
                        public T Contents { get; } = contents;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.3.d2",
                Prompt = """
                    The shelf should show each potion, but Sharpen reports **CS1061**: 'T' does not contain a definition for 'Name' and no accessible extension method 'Name' accepting a first argument of type 'T' could be found (are you missing a using directive or an assembly reference?). A shelf can hold anything, and most things have no Name. Fix Show so it prints each item itself, which uses the potion's own ToString:

                    ```text
                      Minor tonic, 6 gold
                      Moss salve, 9 gold
                    ```
                    """,
                BrokenCode = """
                    var shelf = new Shelf<Potion>();
                    shelf.Add(new Potion("Minor tonic", 6));
                    shelf.Add(new Potion("Moss salve", 9));
                    shelf.Show();

                    record Potion(string Name, int Price)
                    {
                        public override string ToString() => $"{Name}, {Price} gold";
                    }

                    class Shelf<T>
                    {
                        private T[] _items = [];

                        public void Add(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public void Show()
                        {
                            foreach (T item in _items)
                            {
                                Console.WriteLine($"  {item.Name}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "  Minor tonic, 6 gold\n  Moss salve, 9 gold",
                Hint = "Inside Shelf<T>, all the compiler knows is that item is a T. Every type has ToString, and putting a value into a string calls it.",
                Solution = """
                    var shelf = new Shelf<Potion>();
                    shelf.Add(new Potion("Minor tonic", 6));
                    shelf.Add(new Potion("Moss salve", 9));
                    shelf.Show();

                    record Potion(string Name, int Price)
                    {
                        public override string ToString() => $"{Name}, {Price} gold";
                    }

                    class Shelf<T>
                    {
                        private T[] _items = [];

                        public void Add(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public void Show()
                        {
                            foreach (T item in _items)
                            {
                                Console.WriteLine($"  {item}");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a generic class?",
                null,
                ["A class with type parameters, such as Crate<T>, filled in each time it's used", "A class that can't have fields", "A class that holds only objects", "A class with no constructor"],
                0,
                "A generic class has type parameters after its name. Crate<string> and Crate<int> are two uses of the one class, each with its own type."),
            new QuizQuestion(
                "How is the constructor of class Crate<T> written?",
                null,
                ["public Crate(T contents), with no <T> after its name", "public Crate<T>(T contents)", "public T Crate(T contents)", "Generic classes can't have constructors"],
                0,
                "The T belongs to the class. The constructor uses it, but doesn't declare it again."),
            new QuizQuestion(
                "Are Crate<int> and Crate<string> the same type?",
                null,
                ["No: each type argument makes a separate type", "Yes: they're both Crate", "Yes, once the program is running", "Only if they hold the same value"],
                0,
                "They're built from the same code, but they're different types. A Crate<int> variable can't hold a Crate<string>."),
            new QuizQuestion(
                "Why is new Crate(\"arrows\") an error, when Crate<T> exists?",
                null,
                ["C# never works out a class's type arguments from its constructor, so write new Crate<string>(\"arrows\")", "Strings can't go in crates", "new can't be used with generic classes", "Crate needs a primary constructor"],
                0,
                "Generic methods infer their type arguments, but new doesn't. Leaving it out is CS0305."),
            new QuizQuestion(
                "Inside Shelf<T>, why can't Show print item.Name?",
                null,
                ["T could be any type, and most types have no Name", "Generic classes can't use properties", "item is always null", "Name is private"],
                0,
                "The shelf is checked once, for every type T could be. Without a promise that T has a Name, using it is CS1061. Lesson 2.13.5's constraints make that promise."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.3.c1", "What is a generic class?", "A class with type parameters after its name, such as Crate<T>. Each use fills them in: Crate<string>, Crate<int>."),
            new RecapCard("2.13.3.c2", "How do you make an object of a generic class?", "With the type argument after the class's name, as in new Crate<string>(\"Ember arrows\"). C# won't work it out from the constructor."),
            new RecapCard("2.13.3.c3", "Are Crate<int> and Crate<string> the same type?", "No. They come from the same code, but each is its own type, and one can't go into the other's variable."),
            new RecapCard("2.13.3.c4", "Does a generic class's constructor repeat the <T>?", "No. Write public Crate(T contents): the T belongs to the class."),
        ],
    };

    private static LessonContent NamingTypeParameters() => new()
    {
        LessonId = "2.13.4",
        Concept = """
            A type parameter's name is yours to choose, just like a variable's. `class Crate<T>` and `class Crate<TContents>` mean exactly the same to C#. Only people reading the code see the difference, so choose the name that helps them.

            **Why it matters.** Months from now you'll open a class called `Reward<T>` and wonder: T what? The item? The gold? A name such as TPrize answers before you ask.

            Think of the blanks on a form. "Name: ______" tells you what to write; a blank with no label makes you guess. One obvious blank can go without a label, but as soon as there's any doubt, it needs one.

            **The convention.** .NET's own code follows it, so following it too makes your code read like everyone else's (lesson 1.18.8):

            - One type parameter whose job is obvious: call it T, as in `Crate<T>` and `Last<T>`.
            - When a name can say more, use a descriptive name in PascalCase that starts with T: TItem, TReward, TMonster. .NET's `Enum.GetValues<TEnum>()`, from lesson 1.16.3, is one, and unit 3.2's dictionaries use TKey and TValue.
            - Always start with T. That's how a reader tells a stand-in from a real type at a glance: TItem is a blank, Item is a class.

            **A blank with a name:**

            ```
            var wolfJob = new Bounty<string>("Grey wolf", "Wolf-fang charm");
            var banditJob = new Bounty<int>("Bandit chief", 40);

            Console.WriteLine(wolfJob.Describe());
            Console.WriteLine(banditJob.Describe());

            class Bounty<TReward>(string target, TReward reward)
            {
                public string Target { get; } = target;
                public TReward Reward { get; } = reward;

                public string Describe() => $"Wanted: {Target}. Reward: {Reward}";
            }
            ```

            ```text
            Wanted: Grey wolf. Reward: Wolf-fang charm
            Wanted: Bandit chief. Reward: 40
            ```

            TReward works exactly like T. But reading the class, you know at once what the blank is for: the reward, which might be an item's name or an amount of gold.

            **Trap one: a stand-in named like a real type.** `class Rack<Sword>` doesn't make a rack of swords: it declares a type parameter called Sword, which hides your real Sword record inside the class. So `sword.Damage` is **CS1061**, 'Sword' does not contain a definition for 'Damage'. A rack that only ever holds swords shouldn't be generic at all. A rack of anything calls its stand-in T or TWeapon, and is used as `Rack<Sword>`.

            **Trap two: the same name twice.** A generic method inside a generic class that reuses the class's name, as `void Put<T>(T item)` does inside `class Shelf<T>`, gets warning **CS0693**, Type parameter 'T' has the same name as the type parameter from outer type 'Shelf<T>'. Inside Put, T now means Put's own T, not the shelf's. If Put should use the shelf's T, leave its `<T>` off; if it needs one of its own, give it another name, such as TNote.

            **The rules:**

            1. Naming a type parameter is your choice, like naming a variable.
            2. Use T for a single one whose job is obvious.
            3. Otherwise, use a descriptive name in PascalCase that starts with T.
            4. Never give one the name of a real type.
            5. A generic method's own type parameters need names different from its class's.
            """,
        UnderTheHood = """
            The compiled program doesn't use the names at all. In IL, a class's type parameters are numbered: the first is written !0. A method's own are written !!0, !!1 and so on. The names are kept alongside only for tools such as the editor and the debugger, so renaming T to TReward changes nothing about how the program runs.

            Names are looked up from the inside out: first the method's own type parameters, then its class's, then the types around them. That's why a type parameter called Sword hides a record called Sword: the inner name is found first, and the search stops there. It's also why a method's T hides its class's T, and why the compiler warns you when it happens.

            The T at the start is a convention, not a rule, so the compiler won't stop you writing `Rack<Weapon>`. That's exactly why the convention matters: nothing else will tell a reader that Weapon is a blank rather than a class.
            """,
        Examples =
        [
            new WorkedExample(
                "A name that says what it's for",
                """
                var wolfJob = new Bounty<string>("Grey wolf", "Wolf-fang charm");
                var banditJob = new Bounty<int>("Bandit chief", 40);

                Console.WriteLine(wolfJob.Describe());
                Console.WriteLine(banditJob.Describe());

                class Bounty<TReward>(string target, TReward reward)
                {
                    public string Target { get; } = target;
                    public TReward Reward { get; } = reward;

                    public string Describe() => $"Wanted: {Target}. Reward: {Reward}";
                }
                """,
                """
                This prints:

                ```text
                Wanted: Grey wolf. Reward: Wolf-fang charm
                Wanted: Bandit chief. Reward: 40
                ```

                TReward is used in three places: the angle brackets, the primary constructor's parameter and the Reward property. For the wolf job it's string, and for the bandit job it's int.

                **Try this:** rename TReward to T in all three places, and run it again. Nothing changes but how easy the class is to read.
                """),
            new WorkedExample(
                "A rack of anything",
                """
                var swordRack = new Rack<Sword>();
                swordRack.Put(new Sword("Iron sword", 8));
                swordRack.Put(new Sword("Ember blade", 14));
                swordRack.Show();

                var bowRack = new Rack<string>();
                bowRack.Put("Yew bow");
                bowRack.Show();

                record Sword(string Name, int Damage);

                class Rack<TWeapon>
                {
                    private TWeapon[] _weapons = [];

                    public void Put(TWeapon weapon)
                    {
                        _weapons = [.. _weapons, weapon];
                    }

                    public void Show()
                    {
                        foreach (TWeapon weapon in _weapons)
                        {
                            Console.WriteLine($"On the rack: {weapon}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                On the rack: Sword { Name = Iron sword, Damage = 8 }
                On the rack: Sword { Name = Ember blade, Damage = 14 }
                On the rack: Yew bow
                ```

                TWeapon tells a reader that the rack holds weapons of some kind, and the T in front says it's a stand-in, not a class. One rack holds Sword records, the other holds strings.

                **Try this:** rename TWeapon to Sword everywhere inside the class. It still runs, and that's the danger: the class now reads like a rack of swords, yet `bowRack` still holds a string, and inside the class the real Sword record can't be reached by the name Sword.
                """),
            new WorkedExample(
                "A method with a blank of its own",
                """
                var shelf = new Shelf<string>();
                shelf.Add("Light");
                shelf.Add("Frost");

                int[] prices = [5, 8];
                bool[] inStock = [true, false];

                shelf.ShowWith(prices);
                shelf.ShowWith(inStock);

                class Shelf<TItem>
                {
                    private TItem[] _items = [];

                    public void Add(TItem item)
                    {
                        _items = [.. _items, item];
                    }

                    public void ShowWith<TNote>(TNote[] notes)
                    {
                        for (int i = 0; i < _items.Length; i++)
                        {
                            Console.WriteLine($"{_items[i]}: {notes[i]}");
                        }
                    }
                }
                """,
                """
                This prints:

                ```text
                Light: 5
                Frost: 8
                Light: True
                Frost: False
                ```

                ShowWith is a generic method inside a generic class. It uses the shelf's TItem for the items, and has a type parameter of its own, TNote, for the notes beside them. C# works TNote out from each call: int the first time, bool the second.

                **Try this:** rename TNote to TItem inside ShowWith. It still runs, but the compiler warns CS0693, and a reader can no longer tell which TItem is which.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var quiver = new Crate<string>("Ember arrows");
                Console.WriteLine(quiver.Contents);

                class Crate<TContents>(TContents contents)
                {
                    public TContents Contents { get; } = contents;
                }
                """,
                "What does this print?",
                ["Ember arrows", "Error CS0246: there's no type called TContents", "An error: type parameters must be called T", "TContents"],
                0,
                "A type parameter's name is a choice, like a variable's. TContents works exactly as T would."),
            new PredictQuestion(
                """
                var rack = new SwordRack<Sword>();
                rack.Put(new Sword("Iron sword", 8));
                rack.ShowBest();

                record Sword(string Name, int Damage);

                class SwordRack<Sword>
                {
                    private Sword[] _swords = [];

                    public void Put(Sword sword)
                    {
                        _swords = [.. _swords, sword];
                    }

                    public void ShowBest() => Console.WriteLine(_swords[0].Damage);
                }
                """,
                "What happens?",
                ["Error CS1061: inside the class, Sword is a type parameter with no Damage", "It prints 8", "It prints Iron sword", "It compiles, then crashes"],
                0,
                "<Sword> after SwordRack declares a type parameter named Sword. Inside the class it hides the record, and a stand-in has no Damage."),
            new PredictQuestion(
                """
                var shelf = new Shelf<string>("Light");
                shelf.Show<int>(5);

                class Shelf<T>(T first)
                {
                    public void Show<T>(T item) => Console.WriteLine($"{first} and {item}");
                }
                """,
                "What happens?",
                ["It prints Light and 5, with warning CS0693 about the second T", "Error CS0693: it won't compile", "It prints Light and Light", "Error CS1503: 5 isn't a string"],
                0,
                "CS0693 is a warning, so the program runs. Inside Show, T means Show's own T, which is int for this call, while first still has the shelf's T, string."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Give it a name",
                Prompt = """
                    Reward's type parameter is called T, which doesn't say what it's for. Rename it `TPrize` in every place it's used. The output stays the same:

                    ```text
                    Inside the chest: Ember ring
                    Inside the purse: 25 gold
                    ```
                    """,
                StarterCode = """
                    var chest = new Reward<string>("Ember ring");
                    var purse = new Reward<int>(25);

                    Console.WriteLine($"Inside the chest: {chest.Prize}");
                    Console.WriteLine($"Inside the purse: {purse.Prize} gold");

                    class Reward<T>(T prize)
                    {
                        public T Prize { get; } = prize;
                    }
                    """,
                ExpectedOutput = "Inside the chest: Ember ring\nInside the purse: 25 gold",
                MustContain = ["class Reward<TPrize>", "TPrize prize", "TPrize Prize"],
                MustNotContain = ["<T>", "(T ", "T Prize"],
                Hint = "T appears three times in the class: in the angle brackets, before prize, and before Prize.",
                Solution = """
                    var chest = new Reward<string>("Ember ring");
                    var purse = new Reward<int>(25);

                    Console.WriteLine($"Inside the chest: {chest.Prize}");
                    Console.WriteLine($"Inside the purse: {purse.Prize} gold");

                    class Reward<TPrize>(TPrize prize)
                    {
                        public TPrize Prize { get; } = prize;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e2",
                Tier = ExerciseTier.Core,
                Title = "The bounty board",
                Prompt = """
                    Write a generic class `Bounty<TReward>` with a string `Target`, a `Reward` of type TReward, both set by its constructor, and a `Describe` method. Post a bounty on a `Cave bear` whose reward is a `Bearskin cloak`, and one on a `Bandit captain` whose reward is `60` gold, and print each:

                    ```text
                    Wanted: Cave bear. Reward: Bearskin cloak
                    Wanted: Bandit captain. Reward: 60
                    ```
                    """,
                ExpectedOutput = "Wanted: Cave bear. Reward: Bearskin cloak\nWanted: Bandit captain. Reward: 60",
                MustContain = ["class Bounty<TReward>", "Describe()"],
                MustNotContain = ["Wanted: Cave", "Reward: 60"],
                Hint = "A primary constructor takes (string target, TReward reward). Describe hands back $\"Wanted: {Target}. Reward: {Reward}\".",
                Solution = """
                    var bearJob = new Bounty<string>("Cave bear", "Bearskin cloak");
                    var banditJob = new Bounty<int>("Bandit captain", 60);

                    Console.WriteLine(bearJob.Describe());
                    Console.WriteLine(banditJob.Describe());

                    class Bounty<TReward>(string target, TReward reward)
                    {
                        public string Target { get; } = target;
                        public TReward Reward { get; } = reward;

                        public string Describe() => $"Wanted: {Target}. Reward: {Reward}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Goods for gold",
                Prompt = """
                    Write a generic class `Offer<TGoods>` for a merchant's offer: `Goods` of type TGoods and an int `Price`, both set by its constructor, and a method `Label` that hands back the goods, `for`, the price and `gold`. Make one offer of a `Wolf pelt` for 4 gold, and one of a Potion for 9 gold, where Potion is a positional record with a `Name` and a `Heal` whose ToString gives `Moss salve (heals 25)`:

                    ```text
                    Wolf pelt for 4 gold
                    Moss salve (heals 25) for 9 gold
                    ```
                    """,
                ExpectedOutput = "Wolf pelt for 4 gold\nMoss salve (heals 25) for 9 gold",
                MustContain = ["class Offer<TGoods>", "new Offer<Potion>", "Label()"],
                MustNotContain = ["pelt for 4", "for 9 gold\""],
                Hint = "Label is $\"{Goods} for {Price} gold\". Putting Goods into a string calls its ToString, so give the record its own: public override string ToString() => $\"{Name} (heals {Heal})\";",
                Solution = """
                    var pelt = new Offer<string>("Wolf pelt", 4);
                    var salve = new Offer<Potion>(new Potion("Moss salve", 25), 9);

                    Console.WriteLine(pelt.Label());
                    Console.WriteLine(salve.Label());

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Offer<TGoods>(TGoods goods, int price)
                    {
                        public TGoods Goods { get; } = goods;
                        public int Price { get; } = price;

                        public string Label() => $"{Goods} for {Price} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The loot table",
                Prompt = """
                    A loot table shares 100 rolls out evenly between its entries: with four entries, rolls 1 to 25 give the first, 26 to 50 the second, and so on. Write a generic method `Pick` whose type parameter is called `TLoot`. It takes a table, an array of TLoot, and a roll from 1 to 100, and hands back the entry at index `(roll - 1) * table.Length / 100`.

                    The item table is `Wolf pelt`, `Wolf fang`, `Torn map` and `Silver ring`, and the gold table is `2`, `5` and `12`. Use Pick on both, for rolls of 37 and 92:

                    ```text
                    Roll 37: Wolf fang and 5 gold
                    Roll 92: Silver ring and 12 gold
                    ```
                    """,
                ExpectedOutput = "Roll 37: Wolf fang and 5 gold\nRoll 92: Silver ring and 12 gold",
                MustContain = ["Pick<TLoot>", "TLoot[]"],
                MustNotContain = ["Roll 37: Wolf", "Silver ring and"],
                Hint = "TLoot Pick<TLoot>(TLoot[] table, int roll) => table[(roll - 1) * table.Length / 100];. Integer division (lesson 1.10.1) drops the remainder, which is what lands each roll on an entry.",
                Solution = """
                    string[] items = ["Wolf pelt", "Wolf fang", "Torn map", "Silver ring"];
                    int[] gold = [2, 5, 12];
                    int[] rolls = [37, 92];

                    foreach (int roll in rolls)
                    {
                        Console.WriteLine($"Roll {roll}: {Pick(items, roll)} and {Pick(gold, roll)} gold");
                    }

                    TLoot Pick<TLoot>(TLoot[] table, int roll) => table[(roll - 1) * table.Length / 100];
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: trophies",
                Prompt = """
                    Without looking back, write a generic class `Trophy<TProof>`: a trophy has a string `Title` and a `Proof` of type TProof, both set by its constructor, and a method `Show` that prints the title and, in brackets, its proof. Make the trophy `Wolfbane`, whose proof is the string `Wolf-king's jaw`, and `Pack hunter`, whose proof is the int `100`, the wolves hunted:

                    ```text
                    Wolfbane (proof: Wolf-king's jaw)
                    Pack hunter (proof: 100)
                    ```
                    """,
                ExpectedOutput = "Wolfbane (proof: Wolf-king's jaw)\nPack hunter (proof: 100)",
                MustContain = ["class Trophy<TProof>", "Show()"],
                MustNotContain = ["Wolfbane (proof", "Pack hunter (proof"],
                Hint = "The same shape as Bounty<TReward>, with TProof for the blank. Show prints $\"{Title} (proof: {Proof})\".",
                Solution = """
                    var wolfbane = new Trophy<string>("Wolfbane", "Wolf-king's jaw");
                    var hunter = new Trophy<int>("Pack hunter", 100);

                    wolfbane.Show();
                    hunter.Show();

                    class Trophy<TProof>(string title, TProof proof)
                    {
                        public string Title { get; } = title;
                        public TProof Proof { get; } = proof;

                        public void Show() => Console.WriteLine($"{Title} (proof: {Proof})");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One T too many",
                Prompt = """
                    This won't run. The compiler gives warning **CS0693** on Put, Type parameter 'T' has the same name as the type parameter from outer type 'Shelf<T>', and an error on the line inside it, saying it can't convert one T to the other. Put should use the shelf's own T. Fix it so it prints:

                    ```text
                    Light, Frost
                    ```
                    """,
                StarterCode = """
                    var shelf = new Shelf<string>();
                    shelf.Put("Light");
                    shelf.Put("Frost");
                    shelf.Show();

                    class Shelf<T>
                    {
                        private T[] _items = [];

                        public void Put<T>(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public void Show()
                        {
                            Console.WriteLine(string.Join(", ", _items));
                        }
                    }
                    """,
                ExpectedOutput = "Light, Frost",
                MustNotContain = ["Put<T>"],
                Hint = "The <T> after Put declares a second, unrelated T, which hides the shelf's. Put can already use the shelf's T without declaring anything.",
                Solution = """
                    var shelf = new Shelf<string>();
                    shelf.Put("Light");
                    shelf.Put("Frost");
                    shelf.Show();

                    class Shelf<T>
                    {
                        private T[] _items = [];

                        public void Put(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public void Show()
                        {
                            Console.WriteLine(string.Join(", ", _items));
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Notes beside the potions",
                Prompt = """
                    Write a generic class `Shelf<TItem>` with an `Add` method, and a generic method `ShowWith<TNote>` that takes an array of notes and prints each item with the note at the same place, as `item: note`. If there are fewer notes than items, an item without a note is printed on its own.

                    Put `Minor tonic`, `Moss salve` and `Troll draught` on a shelf. Show it with their prices, `6`, `9` and `30`, then with only two effects, `heals 15` and `heals 25`:

                    ```text
                    Minor tonic: 6
                    Moss salve: 9
                    Troll draught: 30
                    Minor tonic: heals 15
                    Moss salve: heals 25
                    Troll draught
                    ```
                    """,
                ExpectedOutput = "Minor tonic: 6\nMoss salve: 9\nTroll draught: 30\nMinor tonic: heals 15\nMoss salve: heals 25\nTroll draught",
                MustContain = ["class Shelf<TItem>", "ShowWith<TNote>"],
                MustNotContain = ["Minor tonic: 6", "Moss salve: heals"],
                Hint = "Loop over the items. If i is less than notes.Length, print both; otherwise print the item alone.",
                Solution = """
                    var shelf = new Shelf<string>();
                    shelf.Add("Minor tonic");
                    shelf.Add("Moss salve");
                    shelf.Add("Troll draught");

                    int[] prices = [6, 9, 30];
                    string[] effects = ["heals 15", "heals 25"];

                    shelf.ShowWith(prices);
                    shelf.ShowWith(effects);

                    class Shelf<TItem>
                    {
                        private TItem[] _items = [];

                        public void Add(TItem item)
                        {
                            _items = [.. _items, item];
                        }

                        public void ShowWith<TNote>(TNote[] notes)
                        {
                            for (int i = 0; i < _items.Length; i++)
                            {
                                if (i < notes.Length)
                                {
                                    Console.WriteLine($"{_items[i]}: {notes[i]}");
                                }
                                else
                                {
                                    Console.WriteLine(_items[i]);
                                }
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Choices with receipts",
                Prompt = """
                    In Emberfall, choices are remembered: each one leaves a receipt. Write two generic classes.

                    - `Receipt<TChoice>` has a string `Question` and a `Chosen` of type TChoice, both set by its constructor, and a `Describe` method that hands back `Receipt: `, the question, ` You chose: ` and what was chosen.
                    - `Decision<TOption>` is made with a question and an array of options of type TOption. Its `Ask` method prints the question and the options numbered from 1, reads the number the player types, and hands back a `Receipt<TOption>` for that choice.

                    Make a decision about a wounded wolf, with the options `Spare it` and `Slay it`, and one about a beggar, with the gold amounts `5`, `10` and `20`. Ask both, then print both receipts. If the player types `1` and `3`, it prints:

                    ```text
                    The wolf lies wounded.
                    1. Spare it
                    2. Slay it
                    The beggar holds out a hand.
                    1. 5
                    2. 10
                    3. 20
                    Receipt: The wolf lies wounded. You chose: Spare it
                    Receipt: The beggar holds out a hand. You chose: 20
                    ```
                    """,
                ExpectedOutput = "The wolf lies wounded.\n1. Spare it\n2. Slay it\nThe beggar holds out a hand.\n1. 5\n2. 10\n3. 20\nReceipt: The wolf lies wounded. You chose: Spare it\nReceipt: The beggar holds out a hand. You chose: 20",
                Input = ["1", "3"],
                MustContain = ["class Decision<TOption>", "class Receipt<TChoice>", "Receipt<TOption> Ask("],
                MustNotContain = ["You chose: Spare", "You chose: 20"],
                Hint = "Inside Decision, TOption is a type like any other, so it can be a type argument too: Ask hands back new Receipt<TOption>(question, options[number - 1]).",
                Solution = """
                    var wolf = new Decision<string>("The wolf lies wounded.", ["Spare it", "Slay it"]);
                    var beggar = new Decision<int>("The beggar holds out a hand.", [5, 10, 20]);

                    Receipt<string> mercy = wolf.Ask();
                    Receipt<int> alms = beggar.Ask();

                    Console.WriteLine(mercy.Describe());
                    Console.WriteLine(alms.Describe());

                    class Decision<TOption>(string question, TOption[] options)
                    {
                        public Receipt<TOption> Ask()
                        {
                            Console.WriteLine(question);
                            for (int i = 0; i < options.Length; i++)
                            {
                                Console.WriteLine($"{i + 1}. {options[i]}");
                            }

                            int number = int.Parse(Console.ReadLine() ?? "1");
                            return new Receipt<TOption>(question, options[number - 1]);
                        }
                    }

                    class Receipt<TChoice>(string question, TChoice chosen)
                    {
                        public string Question { get; } = question;
                        public TChoice Chosen { get; } = chosen;

                        public string Describe() => $"Receipt: {Question} You chose: {Chosen}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.4.d1",
                Prompt = """
                    This rack only ever holds swords, but someone wrote `<Sword>` after its name, thinking it meant "of swords". Sharpen reports **CS1061**: 'Sword' does not contain a definition for 'Damage' and no accessible extension method 'Damage' accepting a first argument of type 'Sword' could be found (are you missing a using directive or an assembly reference?). Make SwordRack an ordinary class that uses the real Sword, so it prints:

                    ```text
                    Total damage: 22
                    ```
                    """,
                BrokenCode = """
                    var rack = new SwordRack<Sword>();
                    rack.Put(new Sword("Iron sword", 8));
                    rack.Put(new Sword("Ember blade", 14));
                    Console.WriteLine($"Total damage: {rack.TotalDamage()}");

                    record Sword(string Name, int Damage);

                    class SwordRack<Sword>
                    {
                        private Sword[] _swords = [];

                        public void Put(Sword sword)
                        {
                            _swords = [.. _swords, sword];
                        }

                        public int TotalDamage()
                        {
                            int total = 0;
                            foreach (Sword sword in _swords)
                            {
                                total += sword.Damage;
                            }

                            return total;
                        }
                    }
                    """,
                ExpectedOutput = "Total damage: 22",
                Hint = "<Sword> after the class's name declares a type parameter called Sword, which hides the record inside the class. Take it off there, and where the rack is made.",
                Solution = """
                    var rack = new SwordRack();
                    rack.Put(new Sword("Iron sword", 8));
                    rack.Put(new Sword("Ember blade", 14));
                    Console.WriteLine($"Total damage: {rack.TotalDamage()}");

                    record Sword(string Name, int Damage);

                    class SwordRack
                    {
                        private Sword[] _swords = [];

                        public void Put(Sword sword)
                        {
                            _swords = [.. _swords, sword];
                        }

                        public int TotalDamage()
                        {
                            int total = 0;
                            foreach (Sword sword in _swords)
                            {
                                total += sword.Damage;
                            }

                            return total;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.4.d2",
                Prompt = """
                    This should print the bounty, but Sharpen reports **CS0246**: The type or namespace name 'TReword' could not be found (are you missing a using directive or an assembly reference?). Fix it so it prints:

                    ```text
                    Wanted: Bandit chief. Reward: 40
                    ```
                    """,
                BrokenCode = """
                    var job = new Bounty<int>("Bandit chief", 40);
                    Console.WriteLine($"Wanted: {job.Target}. Reward: {job.Reward}");

                    class Bounty<TReward>(string target, TReward reward)
                    {
                        public string Target { get; } = target;
                        public TReword Reward { get; } = reward;
                    }
                    """,
                ExpectedOutput = "Wanted: Bandit chief. Reward: 40",
                Hint = "A type parameter is only known by the exact name it was declared with. Compare the name in the angle brackets with the one the property uses, letter by letter.",
                Solution = """
                    var job = new Bounty<int>("Bandit chief", 40);
                    Console.WriteLine($"Wanted: {job.Target}. Reward: {job.Reward}");

                    class Bounty<TReward>(string target, TReward reward)
                    {
                        public string Target { get; } = target;
                        public TReward Reward { get; } = reward;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Does class Crate<TContents> behave any differently from class Crate<T>?",
                null,
                ["No: a type parameter's name is only for people reading the code", "Yes: TContents can only hold strings", "Yes: only T is allowed, so it won't compile", "Yes: TContents is slower"],
                0,
                "The name makes no difference to how the program runs. It's there to help readers."),
            new QuizQuestion(
                "Which name follows the convention for a type parameter that stands for a quest's reward?",
                null,
                ["TReward", "Reward", "reward", "R"],
                0,
                "A descriptive name in PascalCase that starts with T. Reward on its own reads like a real class, and R says nothing."),
            new QuizQuestion(
                "What's wrong with class Rack<Sword>, when Sword is one of your records?",
                null,
                ["It declares a type parameter called Sword, which hides the real Sword inside the class", "Records can't go on racks", "It makes a rack that can only hold swords, which is too strict", "Nothing: it's how you make a rack of swords"],
                0,
                "Angle brackets after a class's name declare type parameters. To use a rack of swords, write Rack<Sword> where the rack is made, not where the class is declared."),
            new QuizQuestion(
                "When is a plain T a good name?",
                null,
                ["When there's one type parameter and its job is obvious, as in Crate<T>", "Always: descriptive names are for variables only", "Never: every type parameter needs a long name", "Only in methods, never in classes"],
                0,
                "A lone T is clear when there's only one blank and it's obvious what it's for. As soon as there's doubt, or more than one, give it a name."),
            new QuizQuestion(
                "What does the compiler say about Put?",
                "class Shelf<T>\n{\n    public void Put<T>(T item) { }\n}",
                ["Warning CS0693: Put's T has the same name as the shelf's T", "Error CS0692: duplicate type parameter", "Nothing: it's fine", "Error CS0246: T could not be found"],
                0,
                "Put declares its own T, which hides the shelf's inside Put. It's a warning, but almost always a mistake."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.4.c1", "What's the naming convention for type parameters?", "T for a single, obvious one. Otherwise a descriptive PascalCase name starting with T, such as TReward."),
            new RecapCard("2.13.4.c2", "Why does a type parameter's name start with T?", "So readers can tell a stand-in from a real type at a glance: TItem is a blank, Item is a class."),
            new RecapCard("2.13.4.c3", "What happens if a type parameter has the same name as a real class?", "It hides the class inside the generic: the name now means the stand-in, and the real class's members can't be used."),
            new RecapCard("2.13.4.c4", "What is warning CS0693?", "A method's type parameter has the same name as its class's, so inside the method that name means the method's own."),
        ],
    };

    private static LessonContent Constraints() => new()
    {
        LessonId = "2.13.5",
        Concept = """
            Inside a generic, T could be any type at all, so the code can only do what every type can do. Often that's too little. A method that finds the weakest monster in a pack needs each one's Health, and most types have no Health.

            A **constraint** is a where rule on a type parameter, such as `where T : Monster`, limiting which types can be used. In return for the limit, the code inside can use everything those types promise.

            **Why you'd want one.** The hero targets the weakest foe in every fight: the weakest wolf in a pack, the weakest goblin in a band. You want one method for all of them that hands back the same kind of monster it was given, so a wolf comes back as a wolf, ready to howl.

            Think of a notice at the tannery: "Bring the pelt of any beast". That's a limit, because nobody can bring a rock or a sword. And it's a promise: whatever comes through the door, the tanner knows it's a pelt, and can get to work on it without asking.

            **The weakest of any pack:**

            ```
            Wolf[] pack = [new Wolf("Grey wolf", 40), new Wolf("Old wolf", 25), new Wolf("Cub", 30)];

            Wolf target = Weakest(pack);
            Console.WriteLine($"You strike at the {target.Name}.");
            target.Howl();

            T Weakest<T>(T[] monsters) where T : Monster
            {
                T weakest = monsters[0];
                foreach (T monster in monsters)
                {
                    if (monster.Health < weakest.Health)
                    {
                        weakest = monster;
                    }
                }

                return weakest;
            }

            abstract class Monster(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; } = health;
            }

            class Wolf(string name, int health) : Monster(name, health)
            {
                public void Howl() => Console.WriteLine($"The {Name} howls.");
            }
            ```

            ```text
            You strike at the Old wolf.
            The Old wolf howls.
            ```

            **Piece by piece:**

            - `where T : Monster` goes after the parameter list, before the body. It says T must be Monster or a class derived from it.
            - Because every T is a Monster, `monster.Health` compiles. Without the where, it's an error.
            - `Weakest(pack)`: T is Wolf, which is a Monster, so the call is allowed.
            - It hands back a Wolf, not just a Monster, so `target.Howl()` works with no downcast. A plain `Monster Weakest(Monster[] monsters)` could find the weakest too, but could only hand back a Monster.

            **The kinds of constraint:**

            - `where T : Monster`: T is that class, or derived from it.
            - `where T : IPriced`: T implements that interface, so its members can be used.
            - `where T : class`: T is a reference type.
            - `where T : struct`: T is a value type that isn't nullable.
            - `where T : new()`: T has a public constructor with no parameters, so the code can make one with `new T()`.

            Several at once are separated by commas, in this order: class, struct or a base class first, then interfaces, and new() last, as in `where T : Monster, IPriced, new()`. A generic class takes constraints the same way, after its type parameters (and its primary constructor, if it has one): `class Arena<T> where T : Monster`.

            **The rules:**

            1. A method's where goes after its parameter list; a class's goes before its body.
            2. A constraint limits what T can be, and lets the code use what it promises.
            3. The compiler checks every use: a type argument that breaks the rule won't compile.
            4. A constrained generic still hands back the real type, not the constraint's type.

            **Common mistakes:**

            - No constraint: `monster.Health` is **CS1061**, 'T' does not contain a definition for 'Health'.
            - A type that breaks the rule: `Weakest(rocks)`, with a Rock that isn't a Monster, is **CS0311**, The type 'Rock' cannot be used as type parameter 'T', followed by the method's name and the conversion that's missing, from 'Rock' to 'Monster'.
            - `new T()` without new(): **CS0304**, Cannot create an instance of the variable type 'T' because it does not have the new() constraint.
            - Giving `where T : class` an int: **CS0452**, The type 'int' must be a reference type in order to use it as parameter 'T'.
            - new() anywhere but last: **CS0401**.
            """,
        UnderTheHood = """
            **Checked on both sides.** The compiler uses a constraint twice. When it compiles the generic, it allows only what the constraint promises. At every use, it makes sure the type argument keeps the promise. That's why the code inside can read Health with no check at all while the program runs: nothing that isn't a Monster can ever get in.

            **More than a base-type parameter.** A method that takes a Monster[] can only promise a Monster back. The generic one keeps the real type. It also works where a plain parameter can't: an array of structs, such as Gem[], can never be passed where an IPriced[] is wanted, but a generic method with `where T : IPriced` takes it, and reads each Price straight from the struct without boxing it (lesson 2.11.6).

            **Not part of the signature.** You can't overload a method by its constraints alone. Two methods with the same name and the same parameters clash, however different their where rules are.

            Unity's code uses constraints too: many of its generic methods only accept its own kinds of component. When you meet them in Part 5, the error for a wrong type argument will be the CS0311 you've seen here.
            """,
        Examples =
        [
            new WorkedExample(
                "The weakest of any pack",
                """
                Wolf[] pack = [new Wolf("Grey wolf", 40), new Wolf("Old wolf", 25), new Wolf("Cub", 30)];

                Wolf target = Weakest(pack);
                Console.WriteLine($"You strike at the {target.Name}.");
                target.Howl();

                T Weakest<T>(T[] monsters) where T : Monster
                {
                    T weakest = monsters[0];
                    foreach (T monster in monsters)
                    {
                        if (monster.Health < weakest.Health)
                        {
                            weakest = monster;
                        }
                    }

                    return weakest;
                }

                abstract class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }

                class Wolf(string name, int health) : Monster(name, health)
                {
                    public void Howl() => Console.WriteLine($"The {Name} howls.");
                }
                """,
                """
                This prints `You strike at the Old wolf.` and then `The Old wolf howls.`

                The where makes a promise in both directions. Inside Weakest, every T is a Monster, so Health can be read. At the call, Wolf is checked: it's derived from Monster, so it's allowed. And because T is Wolf for this call, a Wolf comes back, and Howl, which only wolves have, works.

                **Try this:** delete ` where T : Monster` and read the error: CS1061, because a T with no promises has no Health.
                """),
            new WorkedExample(
                "A promise from an interface",
                """
                Potion[] potions = [new Potion("Minor tonic", 6), new Potion("Moss salve", 9)];
                Scroll[] scrolls = [new Scroll("Light", 5), new Scroll("Frost", 12), new Scroll("Mending", 8)];

                Console.WriteLine($"Cheapest potion: {Cheapest(potions).Name}");
                Console.WriteLine($"Cheapest scroll: {Cheapest(scrolls).Name}");

                T Cheapest<T>(T[] items) where T : IPriced
                {
                    T cheapest = items[0];
                    foreach (T item in items)
                    {
                        if (item.Price < cheapest.Price)
                        {
                            cheapest = item;
                        }
                    }

                    return cheapest;
                }

                interface IPriced
                {
                    int Price { get; }
                }

                record Potion(string Name, int Price) : IPriced;

                record Scroll(string Name, int Price) : IPriced;
                """,
                """
                This prints `Cheapest potion: Minor tonic` and then `Cheapest scroll: Light`.

                Potion and Scroll aren't related by inheritance at all; they only share a promise, IPriced. That's enough for Cheapest, which only needs Price. Each record's Price property keeps IPriced's promise.

                Name isn't in IPriced, so Cheapest can't use it. But Cheapest hands back the real type, a Potion or a Scroll, so the caller can.

                **Try this:** add `record Rock(string Name, int Price);` without `: IPriced`, and call Cheapest on an array of rocks. Read the error: CS0311.
                """),
            new WorkedExample(
                "new(): making Ts",
                """
                Torch[] torches = Stock<Torch>(3);
                Rope[] ropes = Stock<Rope>(2);

                Console.WriteLine($"{torches.Length} torches, {torches[0].Minutes} minutes of light each");
                Console.WriteLine($"{ropes.Length} ropes, {ropes[0].Metres} metres each");

                T[] Stock<T>(int count) where T : new()
                {
                    T[] items = new T[count];
                    for (int i = 0; i < count; i++)
                    {
                        items[i] = new T();
                    }

                    return items;
                }

                class Torch
                {
                    public int Minutes { get; } = 30;
                }

                class Rope
                {
                    public int Metres { get; } = 15;
                }
                """,
                """
                This prints `3 torches, 30 minutes of light each` and then `2 ropes, 15 metres each`.

                `new T()` makes a new object of whatever T is. That's only allowed because of `where T : new()`, which promises a public constructor with no parameters. Torch and Rope have one: C# writes it for any class that doesn't write a constructor of its own.

                T is only in the return type, so each call names it: `Stock<Torch>(3)`.

                **Try this:** give Rope a constructor that takes the length, `public Rope(int metres) { }`. Now `Stock<Rope>` is CS0310: Rope no longer has a constructor with no parameters.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                T Strongest<T>(T[] monsters)
                {
                    T strongest = monsters[0];
                    foreach (T monster in monsters)
                    {
                        if (monster.Health > strongest.Health)
                        {
                            strongest = monster;
                        }
                    }

                    return strongest;
                }
                """,
                "Strongest is only ever called with arrays of monsters. Does it compile?",
                ["No: CS1061, because nothing promises that T has a Health", "Yes, because it's only called with monsters", "Yes, but it crashes on anything without a Health", "No: CS0304"],
                0,
                "The compiler checks a generic once, for every T it could ever be, not just the ones you happen to pass. Without a constraint, T has no Health."),
            new PredictQuestion(
                """
                Rock[] rocks = [new Rock(), new Rock()];
                var first = Weakest(rocks);

                T Weakest<T>(T[] monsters) where T : Monster => monsters[0];

                abstract class Monster
                {
                    public int Health { get; set; }
                }

                class Rock
                {
                }
                """,
                "What happens?",
                ["Error CS0311: Rock can't be used as T, because it isn't a Monster", "It works, because Weakest never reads Health", "It compiles, then crashes", "first is null"],
                0,
                "The constraint is checked at every call. Rock isn't derived from Monster, so it can't be T, whatever the method does inside."),
            new PredictQuestion(
                """
                Wolf[] pack = [new Wolf(), new Wolf()];
                var target = Weakest(pack);

                T Weakest<T>(T[] monsters) where T : Monster => monsters[0];

                abstract class Monster
                {
                    public int Health { get; set; }
                }

                class Wolf : Monster
                {
                }
                """,
                "What type is target?",
                ["Wolf", "Monster", "T", "object"],
                0,
                "T is worked out from the array: Wolf. The constraint only says what T must be; the method still hands back a T, which here is a Wolf."),
            new PredictQuestion(
                """
                string[] names = ["Ayla"];
                int[] rolls = [4];
                Console.WriteLine(FirstOf(names));
                Console.WriteLine(FirstOf(rolls));

                T FirstOf<T>(T[] items) where T : class => items[0];
                """,
                "What happens?",
                ["Error CS0452 on the second call: int isn't a reference type", "It prints Ayla, then 4", "Error on both calls", "It prints Ayla, then crashes"],
                0,
                "where T : class only lets reference types in. string is one; int is a value type."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.5.e1",
                Tier = ExerciseTier.Core,
                Title = "The pack leader",
                Prompt = """
                    This won't run: Sharpen reports **CS1061**, 'T' does not contain a definition for 'Health'. Add a constraint to Strongest so it can read Health, and still hands back a Wolf. Then it prints:

                    ```text
                    The pack follows the Grey wolf.
                    The Grey wolf howls.
                    ```
                    """,
                StarterCode = """
                    Wolf[] pack = [new Wolf("Grey wolf", 40), new Wolf("Old wolf", 25), new Wolf("Cub", 30)];

                    Wolf leader = Strongest(pack);
                    Console.WriteLine($"The pack follows the {leader.Name}.");
                    leader.Howl();

                    T Strongest<T>(T[] monsters)
                    {
                        T strongest = monsters[0];
                        foreach (T monster in monsters)
                        {
                            if (monster.Health > strongest.Health)
                            {
                                strongest = monster;
                            }
                        }

                        return strongest;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Monster(name, health)
                    {
                        public void Howl() => Console.WriteLine($"The {Name} howls.");
                    }
                    """,
                ExpectedOutput = "The pack follows the Grey wolf.\nThe Grey wolf howls.",
                MustContain = ["where T : Monster"],
                Hint = "Health belongs to Monster. The where goes between the parameter list and the opening brace.",
                Solution = """
                    Wolf[] pack = [new Wolf("Grey wolf", 40), new Wolf("Old wolf", 25), new Wolf("Cub", 30)];

                    Wolf leader = Strongest(pack);
                    Console.WriteLine($"The pack follows the {leader.Name}.");
                    leader.Howl();

                    T Strongest<T>(T[] monsters) where T : Monster
                    {
                        T strongest = monsters[0];
                        foreach (T monster in monsters)
                        {
                            if (monster.Health > strongest.Health)
                            {
                                strongest = monster;
                            }
                        }

                        return strongest;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Monster(name, health)
                    {
                        public void Howl() => Console.WriteLine($"The {Name} howls.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e2",
                Tier = ExerciseTier.Core,
                Title = "What's it all worth?",
                Prompt = """
                    Write an interface `IPriced` with an int property `Price`, and two record structs that implement it, `Gem` and `Herb`, each with a `Name` and a `Price`. Because they're structs, an array of them can't be passed as an `IPriced[]`, but a generic method with a constraint takes them. Write `TotalPrice`, which adds up the prices in any array of priced things.

                    The gems are `Moonstone` (40) and `Ember opal` (65); the herbs are `Moonleaf` (6), `Bitterroot` (4) and `Sunpetal` (9). Print:

                    ```text
                    Gems: 105 gold
                    Herbs: 19 gold
                    ```
                    """,
                ExpectedOutput = "Gems: 105 gold\nHerbs: 19 gold",
                MustContain = ["interface IPriced", "where T : IPriced", "record struct Gem", "record struct Herb"],
                MustNotContain = ["105", "19 gold"],
                Hint = "int TotalPrice<T>(T[] items) where T : IPriced keeps a running total of item.Price in a foreach. A record struct implements an interface the same way a record does: record struct Gem(string Name, int Price) : IPriced;",
                Solution = """
                    Gem[] gems = [new Gem("Moonstone", 40), new Gem("Ember opal", 65)];
                    Herb[] herbs = [new Herb("Moonleaf", 6), new Herb("Bitterroot", 4), new Herb("Sunpetal", 9)];

                    Console.WriteLine($"Gems: {TotalPrice(gems)} gold");
                    Console.WriteLine($"Herbs: {TotalPrice(herbs)} gold");

                    int TotalPrice<T>(T[] items) where T : IPriced
                    {
                        int total = 0;
                        foreach (T item in items)
                        {
                            total += item.Price;
                        }

                        return total;
                    }

                    interface IPriced
                    {
                        int Price { get; }
                    }

                    record struct Gem(string Name, int Price) : IPriced;

                    record struct Herb(string Name, int Price) : IPriced;
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Who needs healing?",
                Prompt = """
                    Write an abstract class `Hero` with a `Name` and a `Health`, set by a primary constructor, and a class `Ranger` derived from it with a method `CallHawk` that prints `<name> calls a hawk to keep watch.`. Then write a generic method `MostHurt` that finds the hero with the least health in any array of heroes, and hands it back as its own type. Use it on three rangers, `Ayla` (70), `Bram` (30) and `Cole` (55), then call CallHawk on the ranger it finds:

                    ```text
                    Bram is most hurt, with 30 health.
                    Bram calls a hawk to keep watch.
                    ```
                    """,
                ExpectedOutput = "Bram is most hurt, with 30 health.\nBram calls a hawk to keep watch.",
                MustContain = ["MostHurt<T>", "where T : Hero", ".CallHawk()"],
                MustNotContain = ["(Ranger)", "Bram is"],
                Hint = "Copy the shape of Weakest, with Hero in the where. Ranger patient = MostHurt(rangers); then works, because T is Ranger for this call.",
                Solution = """
                    Ranger[] rangers = [new Ranger("Ayla", 70), new Ranger("Bram", 30), new Ranger("Cole", 55)];

                    Ranger patient = MostHurt(rangers);
                    Console.WriteLine($"{patient.Name} is most hurt, with {patient.Health} health.");
                    patient.CallHawk();

                    T MostHurt<T>(T[] party) where T : Hero
                    {
                        T hurt = party[0];
                        foreach (T hero in party)
                        {
                            if (hero.Health < hurt.Health)
                            {
                                hurt = hero;
                            }
                        }

                        return hurt;
                    }

                    abstract class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Ranger(string name, int health) : Hero(name, health)
                    {
                        public void CallHawk() => Console.WriteLine($"{Name} calls a hawk to keep watch.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Stocking the camp",
                Prompt = """
                    Write a generic method `Stock` that makes an array of any number of new Ts, using `new T()`. Write two classes for it to make: `Arrow`, with an int property `Damage` that starts at 6, and `Bandage`, with an int property `Heal` that starts at 10. Stock 20 arrows and 3 bandages, and print:

                    ```text
                    20 arrows, 6 damage each
                    3 bandages, heal 10 each
                    ```
                    """,
                ExpectedOutput = "20 arrows, 6 damage each\n3 bandages, heal 10 each",
                MustContain = ["where T : new()", "new T()"],
                MustNotContain = ["20 arrows", "3 bandages"],
                Hint = "T[] Stock<T>(int count) where T : new(). T is only in the return type, so each call names it: Stock<Arrow>(20).",
                Solution = """
                    Arrow[] quiver = Stock<Arrow>(20);
                    Bandage[] kit = Stock<Bandage>(3);

                    Console.WriteLine($"{quiver.Length} arrows, {quiver[0].Damage} damage each");
                    Console.WriteLine($"{kit.Length} bandages, heal {kit[0].Heal} each");

                    T[] Stock<T>(int count) where T : new()
                    {
                        T[] items = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            items[i] = new T();
                        }

                        return items;
                    }

                    class Arrow
                    {
                        public int Damage { get; } = 6;
                    }

                    class Bandage
                    {
                        public int Heal { get; } = 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the weakest goblin",
                Prompt = """
                    Without looking back, write an abstract class `Monster` with a `Name` and a `Health`, a class `Goblin` derived from it with a method `Cackle` that prints `<name> cackles and runs.`, and a generic method `Weakest` that finds the monster with the least health in any array of monsters and hands it back as its own type. The goblins are `Snag` (22), `Grub` (15) and `Nix` (18):

                    ```text
                    Grub is the weakest goblin.
                    Grub cackles and runs.
                    ```
                    """,
                ExpectedOutput = "Grub is the weakest goblin.\nGrub cackles and runs.",
                MustContain = ["Weakest<T>", "where T : Monster", ".Cackle()"],
                MustNotContain = ["(Goblin)", "Grub is"],
                Hint = "Keep the weakest so far in a T variable, starting with the first, and swap it whenever a monster has less health.",
                Solution = """
                    Goblin[] band = [new Goblin("Snag", 22), new Goblin("Grub", 15), new Goblin("Nix", 18)];

                    Goblin target = Weakest(band);
                    Console.WriteLine($"{target.Name} is the weakest goblin.");
                    target.Cackle();

                    T Weakest<T>(T[] monsters) where T : Monster
                    {
                        T weakest = monsters[0];
                        foreach (T monster in monsters)
                        {
                            if (monster.Health < weakest.Health)
                            {
                                weakest = monster;
                            }
                        }

                        return weakest;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Goblin(string name, int health) : Monster(name, health)
                    {
                        public void Cackle() => Console.WriteLine($"{Name} cackles and runs.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Keep the promise",
                Prompt = """
                    This won't run: Sharpen reports **CS0311**: The type 'Gem' cannot be used as type parameter 'T' in the generic type or method 'Cheapest<T>(T[])'. There is no implicit reference conversion from 'Gem' to 'IPriced'. Don't change Cheapest: change Gem, so it keeps IPriced's promise. Then it prints:

                    ```text
                    Cheapest gem: Jet
                    ```
                    """,
                StarterCode = """
                    Gem[] gems = [new Gem("Moonstone", 40), new Gem("Ember opal", 65), new Gem("Jet", 15)];
                    Console.WriteLine($"Cheapest gem: {Cheapest(gems).Name}");

                    T Cheapest<T>(T[] items) where T : IPriced
                    {
                        T cheapest = items[0];
                        foreach (T item in items)
                        {
                            if (item.Price < cheapest.Price)
                            {
                                cheapest = item;
                            }
                        }

                        return cheapest;
                    }

                    interface IPriced
                    {
                        int Price { get; }
                    }

                    record Gem(string Name, int Price);
                    """,
                ExpectedOutput = "Cheapest gem: Jet",
                MustContain = ["record Gem(string Name, int Price) : IPriced"],
                MustNotContain = ["Cheapest gem: Jet"],
                Hint = "Gem already has an int Price property. All it's missing is the promise: the interface's name after the record's brackets.",
                Solution = """
                    Gem[] gems = [new Gem("Moonstone", 40), new Gem("Ember opal", 65), new Gem("Jet", 15)];
                    Console.WriteLine($"Cheapest gem: {Cheapest(gems).Name}");

                    T Cheapest<T>(T[] items) where T : IPriced
                    {
                        T cheapest = items[0];
                        foreach (T item in items)
                        {
                            if (item.Price < cheapest.Price)
                            {
                                cheapest = item;
                            }
                        }

                        return cheapest;
                    }

                    interface IPriced
                    {
                        int Price { get; }
                    }

                    record Gem(string Name, int Price) : IPriced;
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The fighting pit",
                Prompt = """
                    Write a generic class `Arena<T>` that only takes monsters: `class Arena<T> where T : Monster`. It keeps its fighters in a private array, with an `Add` method, a `Count` property, and a `Champion` method that hands back the fighter with the most health, as its own type.

                    Use an abstract class `Monster` with a `Name` and a `Health`, and a class `Boar` derived from it with a method `Charge` that prints `<name> charges!`. Put `Tusker` (60), `Bristle` (45) and `Old Grunt` (75) in an `Arena<Boar>`, and print:

                    ```text
                    3 boars enter the pit.
                    Champion: Old Grunt with 75 health
                    Old Grunt charges!
                    ```
                    """,
                ExpectedOutput = "3 boars enter the pit.\nChampion: Old Grunt with 75 health\nOld Grunt charges!",
                MustContain = ["class Arena<T> where T : Monster", "T Champion()", ".Charge()"],
                MustNotContain = ["3 boars", "Champion: Old"],
                Hint = "A class's where goes after its type parameters, before the opening brace. Inside, every T is a Monster, so Champion can compare Health just as Weakest did.",
                Solution = """
                    var arena = new Arena<Boar>();
                    arena.Add(new Boar("Tusker", 60));
                    arena.Add(new Boar("Bristle", 45));
                    arena.Add(new Boar("Old Grunt", 75));

                    Boar champion = arena.Champion();
                    Console.WriteLine($"{arena.Count} boars enter the pit.");
                    Console.WriteLine($"Champion: {champion.Name} with {champion.Health} health");
                    champion.Charge();

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Boar(string name, int health) : Monster(name, health)
                    {
                        public void Charge() => Console.WriteLine($"{Name} charges!");
                    }

                    class Arena<T> where T : Monster
                    {
                        private T[] _fighters = [];

                        public int Count => _fighters.Length;

                        public void Add(T fighter)
                        {
                            _fighters = [.. _fighters, fighter];
                        }

                        public T Champion()
                        {
                            T champion = _fighters[0];
                            foreach (T fighter in _fighters)
                            {
                                if (fighter.Health > champion.Health)
                                {
                                    champion = fighter;
                                }
                            }

                            return champion;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The kennel and the sty",
                Prompt = """
                    The ranger's camp raises beasts. Write an abstract class `Beast` with a string property `Name` that can be set (starting as `""`) and an abstract string property `Sound`. Derive `Wolf`, whose Sound is `howls`, and `Boar`, whose Sound is `grunts`.

                    Then write a generic class `Pen<T>` with two constraints: T is a Beast, and T can be made with `new T()`. Its primary constructor takes the pen's place. `Breed` takes a count, and makes that many new beasts, naming each after its class and its number in the pen, such as `Wolf 1`, using `GetType().Name` (lesson 2.8.9). `Feed` prints the place and every beast with its sound.

                    Breed 3 wolves in the `Kennel` and 2 boars in the `Sty`, then feed both:

                    ```text
                    Feeding time at the Kennel:
                      Wolf 1 howls
                      Wolf 2 howls
                      Wolf 3 howls
                    Feeding time at the Sty:
                      Boar 1 grunts
                      Boar 2 grunts
                    ```
                    """,
                ExpectedOutput = "Feeding time at the Kennel:\n  Wolf 1 howls\n  Wolf 2 howls\n  Wolf 3 howls\nFeeding time at the Sty:\n  Boar 1 grunts\n  Boar 2 grunts",
                MustContain = ["where T : Beast, new()", "new T()", "GetType().Name"],
                MustNotContain = ["Wolf 1", "Boar 2"],
                Hint = "class Pen<T>(string place) where T : Beast, new(). In Breed, make the beast with new T(), set its Name from beast.GetType().Name and the pen's count plus 1, then add it to the array.",
                Solution = """
                    var kennel = new Pen<Wolf>("Kennel");
                    var sty = new Pen<Boar>("Sty");

                    kennel.Breed(3);
                    sty.Breed(2);

                    kennel.Feed();
                    sty.Feed();

                    abstract class Beast
                    {
                        public string Name { get; set; } = "";
                        public abstract string Sound { get; }
                    }

                    class Wolf : Beast
                    {
                        public override string Sound => "howls";
                    }

                    class Boar : Beast
                    {
                        public override string Sound => "grunts";
                    }

                    class Pen<T>(string place) where T : Beast, new()
                    {
                        private T[] _beasts = [];

                        public void Breed(int count)
                        {
                            for (int i = 0; i < count; i++)
                            {
                                T beast = new T();
                                beast.Name = $"{beast.GetType().Name} {_beasts.Length + 1}";
                                _beasts = [.. _beasts, beast];
                            }
                        }

                        public void Feed()
                        {
                            Console.WriteLine($"Feeding time at the {place}:");
                            foreach (T beast in _beasts)
                            {
                                Console.WriteLine($"  {beast.Name} {beast.Sound}");
                            }
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.5.d1",
                Prompt = """
                    This won't run: Sharpen reports **CS0311**: The type 'Golem' cannot be used as type parameter 'T' in the generic type or method 'Weakest<T>(T[])'. There is no implicit reference conversion from 'Golem' to 'Monster'. A golem is a kind of monster, so fix the class, not the method: make Golem derive from Monster, and let it use Monster's Name and Health instead of its own. Then it prints:

                    ```text
                    The Clay golem cracks first.
                    ```
                    """,
                BrokenCode = """
                    Golem[] golems = [new Golem("Stone golem", 90), new Golem("Clay golem", 60)];
                    Golem first = Weakest(golems);
                    Console.WriteLine($"The {first.Name} cracks first.");

                    T Weakest<T>(T[] monsters) where T : Monster
                    {
                        T weakest = monsters[0];
                        foreach (T monster in monsters)
                        {
                            if (monster.Health < weakest.Health)
                            {
                                weakest = monster;
                            }
                        }

                        return weakest;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Golem(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
                ExpectedOutput = "The Clay golem cracks first.",
                Hint = "The constraint says T must be a Monster. Golem has a Name and a Health, but it never said it was a Monster. Derive it, passing its name and health on to Monster's primary constructor.",
                Solution = """
                    Golem[] golems = [new Golem("Stone golem", 90), new Golem("Clay golem", 60)];
                    Golem first = Weakest(golems);
                    Console.WriteLine($"The {first.Name} cracks first.");

                    T Weakest<T>(T[] monsters) where T : Monster
                    {
                        T weakest = monsters[0];
                        foreach (T monster in monsters)
                        {
                            if (monster.Health < weakest.Health)
                            {
                                weakest = monster;
                            }
                        }

                        return weakest;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Golem(string name, int health) : Monster(name, health)
                    {
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.5.d2",
                Prompt = """
                    This won't run: Sharpen reports **CS0304**, Cannot create an instance of the variable type 'T' because it does not have the new() constraint. Add the constraint, so it prints:

                    ```text
                    3 torches, 30 minutes of light each
                    ```
                    """,
                BrokenCode = """
                    Torch[] torches = Stock<Torch>(3);
                    Console.WriteLine($"{torches.Length} torches, {torches[0].Minutes} minutes of light each");

                    T[] Stock<T>(int count)
                    {
                        T[] items = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            items[i] = new T();
                        }

                        return items;
                    }

                    class Torch
                    {
                        public int Minutes { get; } = 30;
                    }
                    """,
                ExpectedOutput = "3 torches, 30 minutes of light each",
                Hint = "new T() needs a promise that every T has a public constructor with no parameters. Which constraint makes it?",
                Solution = """
                    Torch[] torches = Stock<Torch>(3);
                    Console.WriteLine($"{torches.Length} torches, {torches[0].Minutes} minutes of light each");

                    T[] Stock<T>(int count) where T : new()
                    {
                        T[] items = new T[count];
                        for (int i = 0; i < count; i++)
                        {
                            items[i] = new T();
                        }

                        return items;
                    }

                    class Torch
                    {
                        public int Minutes { get; } = 30;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a constraint?",
                null,
                ["A where rule on a type parameter that limits which types can be used, and lets the code use what they promise", "A rule that stops a method being called twice", "A limit on how many items an array can hold", "A cast from T to another type"],
                0,
                "A constraint such as where T : Monster narrows what T can be. In return, the code inside can use what every allowed type has, such as Health."),
            new QuizQuestion(
                "Why write T Weakest<T>(T[] monsters) where T : Monster, rather than Monster Weakest(Monster[] monsters)?",
                null,
                ["The generic one hands back the real type, so a Wolf comes back as a Wolf", "The plain one can't read Health", "The plain one can't take an array", "There's no difference at all"],
                0,
                "Both can find the weakest, but the plain one can only promise a Monster back. The generic one keeps T, so the caller gets a Wolf with all its own members."),
            new QuizQuestion(
                "Which constraint lets the code inside a generic write new T()?",
                null,
                ["where T : new()", "where T : class", "where T : struct", "where T : object"],
                0,
                "new() promises a public constructor with no parameters. Without it, new T() is CS0304."),
            new QuizQuestion(
                "What is wrong with where T : new(), Monster?",
                null,
                ["new() must come last: base class first, then interfaces, then new()", "Nothing: the order doesn't matter", "A method can only have one constraint", "Monster can't be a constraint"],
                0,
                "Constraints go in a fixed order: class, struct or a base class first, then interfaces, and new() always last. If new() isn't last, it's CS0401."),
            new QuizQuestion(
                "A Rock isn't a Monster. What happens when Weakest<T> where T : Monster is called with a Rock[]?",
                null,
                ["It won't compile: CS0311", "It compiles, then crashes when Health is read", "It works, but returns null", "The constraint is ignored"],
                0,
                "Constraints are checked at every call, while compiling. A type argument that breaks one never gets as far as running."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.5.c1", "What is a constraint?", "A where rule on a type parameter, such as where T : Monster. It limits which types can be used, and lets the code use what they all have."),
            new RecapCard("2.13.5.c2", "What are the main kinds of constraint?", "A base class, an interface, class (any reference type), struct (any value type that isn't nullable) and new() (a public constructor with no parameters)."),
            new RecapCard("2.13.5.c3", "What does CS0311 mean?", "A type argument breaks a constraint, such as passing Rocks where T must be a Monster."),
            new RecapCard("2.13.5.c4", "Where does a where clause go?", "For a method, after its parameter list. For a class, after its type parameters and primary constructor, before the opening brace."),
        ],
    };

    private static LessonContent MoreThanOneTypeParameter() => new()
    {
        LessonId = "2.13.6",
        Concept = """
            A generic can have as many type parameters as it needs, separated by commas, as in `class Trade<TGive, TReceive>`. Each is a blank of its own, filled in separately, so one can be a string while the other is an int.

            **Why you'd want it.** A merchant's trade has two sides: what you give and what you receive. Sometimes you give a wolf pelt and receive 4 gold; sometimes you give 30 gold and receive a potion; sometimes you swap one item for another. One class with two blanks covers every kind of deal.

            Think of a ferry ticket. It has two blanks, From and To, and each is filled in on its own: from Emberfall, to Ashford.

            **A deal with two sides:**

            ```
            var sale = new Trade<string, int>("Wolf pelt", 4);
            var purchase = new Trade<int, string>(30, "Troll draught");

            Console.WriteLine(sale.Describe());
            Console.WriteLine(purchase.Describe());

            class Trade<TGive, TReceive>(TGive give, TReceive receive)
            {
                public TGive Give { get; } = give;
                public TReceive Receive { get; } = receive;

                public string Describe() => $"Give {Give}, receive {Receive}";
            }
            ```

            ```text
            Give Wolf pelt, receive 4
            Give 30, receive Troll draught
            ```

            **Piece by piece:**

            - `<TGive, TReceive>` declares two type parameters, separated by a comma. With more than one, a lone T won't do: each gets a name that says what it's for (lesson 2.13.4).
            - `new Trade<string, int>(...)`: the type arguments go in the same order as the type parameters, so TGive is string and TReceive is int.
            - `Trade<string, int>` and `Trade<int, string>` are different types, made from the same class.

            **Methods can have several too.** C# works out each one from the arguments:

            ```
            string[] names = ["Ayla", "Bram"];
            int[] levels = [7, 3];
            ShowPairs(names, levels);

            void ShowPairs<TLeft, TRight>(TLeft[] left, TRight[] right)
            {
                for (int i = 0; i < left.Length; i++)
                {
                    Console.WriteLine($"{left[i]}: {right[i]}");
                }
            }
            ```

            That prints `Ayla: 7` and `Bram: 3`. TLeft comes from names, and TRight from levels. If you write them yourself, write them all, as in `ShowPairs<string, int>(names, levels)`: it's all or none.

            **Each can have its own constraint.** Give each type parameter that needs one its own where, one after another: `class Bounty<TTarget, TReward> where TTarget : Monster where TReward : IPriced`. A type parameter with no where can still be anything.

            **The rules:**

            1. List type parameters with commas: `<TGive, TReceive>`.
            2. Give each a descriptive name starting with T.
            3. Type arguments go in the same order as the type parameters.
            4. Each type parameter can have its own where.
            5. For a method, C# works them all out, or you write them all.

            **Common mistakes:**

            - Too few type arguments: `Trade<string>` is **CS0305**, Using the generic type 'Trade<TGive, TReceive>' requires 2 type arguments. For a method, naming some but not all, as in `ShowPairs<string>(names, levels)`, is CS0305 too.
            - The same name twice: `class Pair<T, T>` is **CS0692**, Duplicate type parameter 'T'.
            - Type arguments in the wrong order: `new Trade<int, string>("Wolf pelt", 4)` is **CS1503** twice, starting with Argument 1: cannot convert from 'string' to 'int'.
            """,
        UnderTheHood = """
            **Counted in the name.** How many type parameters a generic has is part of what it is, so `Trade<TGive>` and `Trade<TGive, TReceive>` could both exist in one program: their compiled names are Trade`1 and Trade`2. .NET uses this a lot. Unit 3.5's Func comes in seventeen versions, with one type parameter up to seventeen.

            **You've used one already.** The tuples of lesson 1.16.5 are generic. `(string, int)` is C#'s short way of writing ValueTuple<string, int>, a struct from .NET with two type parameters, one for each element.

            **Inference, one at a time.** For a method, C# works out each type parameter on its own, from the arguments that mention it. If it can't work out even one of them, the call is CS0411, and then you must write them all.

            **The best-known pair.** The generic with two type parameters you'll use most is unit 3.2's Dictionary<TKey, TValue>, which finds a value from its key, the way a hero's name could find their level.
            """,
        Examples =
        [
            new WorkedExample(
                "A deal with two sides",
                """
                var sale = new Trade<string, int>("Wolf pelt", 4);
                var purchase = new Trade<int, string>(30, "Troll draught");
                var swap = new Trade<string, string>("Boar tusk", "Moss salve");

                Console.WriteLine(sale.Describe());
                Console.WriteLine(purchase.Describe());
                Console.WriteLine(swap.Describe());

                class Trade<TGive, TReceive>(TGive give, TReceive receive)
                {
                    public TGive Give { get; } = give;
                    public TReceive Receive { get; } = receive;

                    public string Describe() => $"Give {Give}, receive {Receive}";
                }
                """,
                """
                This prints:

                ```text
                Give Wolf pelt, receive 4
                Give 30, receive Troll draught
                Give Boar tusk, receive Moss salve
                ```

                Three uses of one class, each with its own pair of type arguments. In the sale, TGive is string and TReceive is int. In the purchase, it's the other way round. In the swap, both are string: two type parameters can be filled with the same type.

                **Try this:** add `int coins = purchase.Give + 5;`. It works, because in a `Trade<int, string>`, Give is an int.
                """),
            new WorkedExample(
                "Two arrays side by side",
                """
                string[] heroes = ["Ayla", "Bram", "Cole"];
                int[] levels = [7, 3, 5];
                string[] quests = ["Wolves at the mill", "The drowned bell"];
                bool[] done = [true, false];

                ShowPairs(heroes, levels);
                ShowPairs(quests, done);

                void ShowPairs<TLeft, TRight>(TLeft[] left, TRight[] right)
                {
                    for (int i = 0; i < left.Length; i++)
                    {
                        Console.WriteLine($"{left[i]}: {right[i]}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla: 7
                Bram: 3
                Cole: 5
                Wolves at the mill: True
                The drowned bell: False
                ```

                In the first call, C# works out TLeft from heroes, a string[], and TRight from levels, an int[]. In the second, TLeft is string again and TRight is bool. Each is worked out on its own.

                **Try this:** write the type arguments yourself, `ShowPairs<string, int>(heroes, levels)`. Then try `ShowPairs<string>(heroes, levels)`, and read the error: CS0305, because it's all or none.
                """),
            new WorkedExample(
                "A constraint on one of them",
                """
                var wolfJob = new Bounty<Wolf, string>(new Wolf("Grey wolf", 40), "Wolf-fang charm");
                var bearJob = new Bounty<Bear, int>(new Bear("Cave bear", 120), 60);

                wolfJob.Post();
                bearJob.Post();

                class Bounty<TTarget, TReward>(TTarget target, TReward reward) where TTarget : Monster
                {
                    public void Post() => Console.WriteLine($"Wanted: {target.Name} ({target.Health} health). Reward: {reward}");
                }

                abstract class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }

                class Wolf(string name, int health) : Monster(name, health)
                {
                }

                class Bear(string name, int health) : Monster(name, health)
                {
                }
                """,
                """
                This prints:

                ```text
                Wanted: Grey wolf (40 health). Reward: Wolf-fang charm
                Wanted: Cave bear (120 health). Reward: 60
                ```

                TTarget has a constraint, so Post can read the target's Name and Health. TReward has none, so the reward can be anything, and Post only puts it into text, which works for every type.

                **Try this:** make a `Bounty<string, int>`. The compiler refuses with CS0311: a string isn't a Monster, even though TReward would take one happily.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var deal = new Trade<int, string>(30, "Troll draught");
                Console.WriteLine(deal.Describe());

                class Trade<TGive, TReceive>(TGive give, TReceive receive)
                {
                    public string Describe() => $"Give {give}, receive {receive}";
                }
                """,
                "What does this print?",
                ["Give 30, receive Troll draught", "Give Troll draught, receive 30", "Error CS1503: the arguments are the wrong way round", "Give int, receive string"],
                0,
                "The type arguments say TGive is int and TReceive is string, and the arguments match them in order: 30, then the potion."),
            new PredictQuestion(
                """
                Trade<string> half = new Trade<string>("Wolf pelt");

                class Trade<TGive, TReceive>(TGive give, TReceive receive)
                {
                }
                """,
                "What happens?",
                ["Error CS0305: Trade needs 2 type arguments", "TReceive becomes string too", "TReceive becomes object", "It compiles, with receive left empty"],
                0,
                "Every type parameter needs a type argument. There's no Trade with one type parameter, so Trade<string> doesn't exist."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Bram"];
                int[] levels = [7, 3];
                ShowPairs<string>(names, levels);

                void ShowPairs<TLeft, TRight>(TLeft[] left, TRight[] right)
                {
                    Console.WriteLine($"{left[0]}: {right[0]}");
                }
                """,
                "What happens?",
                ["Error CS0305: write both type arguments, or neither", "It prints Ayla: 7, working out TRight by itself", "It prints Ayla: Ayla", "Error CS0411"],
                0,
                "For a method, it's all or none. Leave both out and C# works them out; name one, and you must name both."),
            new PredictQuestion(
                """
                string[] names = ["Ayla", "Bram"];
                int[] levels = [7, 3];

                var (name, level) = Pick(names, levels, 1);
                Console.WriteLine($"{name} reaches level {level + 1}.");

                (TLeft, TRight) Pick<TLeft, TRight>(TLeft[] left, TRight[] right, int index) => (left[index], right[index]);
                """,
                "What does this print?",
                ["Bram reaches level 4.", "Ayla reaches level 8.", "Bram reaches level 31.", "Error CS0411"],
                0,
                "Pick hands back a (string, int) tuple: element 1 of each array, Bram and 3. level is an int, so level + 1 is 4."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.6.e1",
                Tier = ExerciseTier.Core,
                Title = "One more deal",
                Prompt = """
                    The trading post has one deal. Add a second, where the hero gives `30` gold and receives a `Troll draught`, and print it under the first:

                    ```text
                    Give Wolf pelt, receive 4
                    Give 30, receive Troll draught
                    ```
                    """,
                StarterCode = """
                    var sale = new Trade<string, int>("Wolf pelt", 4);
                    Console.WriteLine(sale.Describe());

                    class Trade<TGive, TReceive>(TGive give, TReceive receive)
                    {
                        public TGive Give { get; } = give;
                        public TReceive Receive { get; } = receive;

                        public string Describe() => $"Give {Give}, receive {Receive}";
                    }
                    """,
                ExpectedOutput = "Give Wolf pelt, receive 4\nGive 30, receive Troll draught",
                MustContain = ["new Trade<int, string>"],
                MustNotContain = ["Give 30"],
                Hint = "This time the hero gives an int and receives a string, so the type arguments swap places.",
                Solution = """
                    var sale = new Trade<string, int>("Wolf pelt", 4);
                    var purchase = new Trade<int, string>(30, "Troll draught");
                    Console.WriteLine(sale.Describe());
                    Console.WriteLine(purchase.Describe());

                    class Trade<TGive, TReceive>(TGive give, TReceive receive)
                    {
                        public TGive Give { get; } = give;
                        public TReceive Receive { get; } = receive;

                        public string Describe() => $"Give {Give}, receive {Receive}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Keys and values",
                Prompt = """
                    Write a generic class `Entry<TKey, TValue>` with a `Key` and a `Value`, set by its constructor, and a method `Show` that prints them as `key = value`. Make three entries: the key `Gold` with the value `40`, the key `Door locked` with the value `true`, and the key `3` (an int) with the value `Ember Road`. Show each:

                    ```text
                    Gold = 40
                    Door locked = True
                    3 = Ember Road
                    ```
                    """,
                ExpectedOutput = "Gold = 40\nDoor locked = True\n3 = Ember Road",
                MustContain = ["class Entry<TKey, TValue>", "Entry<string, bool>", "Entry<int, string>"],
                MustNotContain = ["Gold = 40", "3 = Ember"],
                Hint = "class Entry<TKey, TValue>(TKey key, TValue value), with a property for each and Show printing $\"{Key} = {Value}\".",
                Solution = """
                    var gold = new Entry<string, int>("Gold", 40);
                    var door = new Entry<string, bool>("Door locked", true);
                    var stop = new Entry<int, string>(3, "Ember Road");

                    gold.Show();
                    door.Show();
                    stop.Show();

                    class Entry<TKey, TValue>(TKey key, TValue value)
                    {
                        public TKey Key { get; } = key;
                        public TValue Value { get; } = value;

                        public void Show() => Console.WriteLine($"{Key} = {Value}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Side by side",
                Prompt = """
                    Write a generic method `ShowPairs<TLeft, TRight>` that takes two arrays and prints the items at each place as `left: right`. Use it for the heroes `Ayla`, `Bram` and `Cole` with their levels `7`, `3` and `5`, then for the quests `Wolves at the mill` and `The drowned bell` with whether each is done, `true` and `false`:

                    ```text
                    Ayla: 7
                    Bram: 3
                    Cole: 5
                    Wolves at the mill: True
                    The drowned bell: False
                    ```
                    """,
                ExpectedOutput = "Ayla: 7\nBram: 3\nCole: 5\nWolves at the mill: True\nThe drowned bell: False",
                MustContain = ["ShowPairs<TLeft, TRight>"],
                MustNotContain = ["Ayla: 7", "bell: False"],
                Hint = "void ShowPairs<TLeft, TRight>(TLeft[] left, TRight[] right), with a for loop over left's indexes.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram", "Cole"];
                    int[] levels = [7, 3, 5];
                    string[] quests = ["Wolves at the mill", "The drowned bell"];
                    bool[] done = [true, false];

                    ShowPairs(heroes, levels);
                    ShowPairs(quests, done);

                    void ShowPairs<TLeft, TRight>(TLeft[] left, TRight[] right)
                    {
                        for (int i = 0; i < left.Length; i++)
                        {
                            Console.WriteLine($"{left[i]}: {right[i]}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A pair in a tuple",
                Prompt = """
                    Write a generic method `Pick<TLeft, TRight>` that takes two arrays and an index, and hands back a tuple (lesson 1.16.5) of the items at that index in each. Use it on the heroes `Ayla`, `Bram`, `Cole` and their levels `7`, `3`, `5` at index 1, and on the quests `Wolves at the mill`, `The drowned bell` and whether each is done, `true`, `false`, at index 1. Deconstruct each tuple into two variables (lesson 1.16.6), and print:

                    ```text
                    Bram is level 3.
                    The drowned bell: not done
                    ```
                    """,
                ExpectedOutput = "Bram is level 3.\nThe drowned bell: not done",
                MustContain = ["Pick<TLeft, TRight>", "(TLeft, TRight)", "var ("],
                MustNotContain = ["Bram is", "bell: not"],
                Hint = "The return type is the tuple type (TLeft, TRight), and the body is (left[index], right[index]). For the quest, use ?: to turn the bool into done or not done.",
                Solution = """
                    string[] heroes = ["Ayla", "Bram", "Cole"];
                    int[] levels = [7, 3, 5];
                    string[] quests = ["Wolves at the mill", "The drowned bell"];
                    bool[] done = [true, false];

                    var (name, level) = Pick(heroes, levels, 1);
                    Console.WriteLine($"{name} is level {level}.");

                    var (quest, isDone) = Pick(quests, done, 1);
                    Console.WriteLine($"{quest}: {(isDone ? "done" : "not done")}");

                    (TLeft, TRight) Pick<TLeft, TRight>(TLeft[] left, TRight[] right, int index) => (left[index], right[index]);
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the trading post",
                Prompt = """
                    Without looking back, write a generic class `Trade<TGive, TReceive>`, with a `Give` and a `Receive` set by its constructor and a `Describe` method. Make three deals: a `Wolf pelt` for `4` gold, `30` gold for a `Troll draught`, and a `Boar tusk` for a `Moss salve`, and print them:

                    ```text
                    Give Wolf pelt, receive 4
                    Give 30, receive Troll draught
                    Give Boar tusk, receive Moss salve
                    ```
                    """,
                ExpectedOutput = "Give Wolf pelt, receive 4\nGive 30, receive Troll draught\nGive Boar tusk, receive Moss salve",
                MustContain = ["class Trade<TGive, TReceive>", "new Trade<string, int>", "new Trade<int, string>", "new Trade<string, string>"],
                MustNotContain = ["Give Wolf", "Give 30"],
                Hint = "Two type parameters, two properties, and Describe hands back $\"Give {Give}, receive {Receive}\". The type arguments for each deal follow what's given, then what's received.",
                Solution = """
                    var sale = new Trade<string, int>("Wolf pelt", 4);
                    var purchase = new Trade<int, string>(30, "Troll draught");
                    var swap = new Trade<string, string>("Boar tusk", "Moss salve");

                    Console.WriteLine(sale.Describe());
                    Console.WriteLine(purchase.Describe());
                    Console.WriteLine(swap.Describe());

                    class Trade<TGive, TReceive>(TGive give, TReceive receive)
                    {
                        public TGive Give { get; } = give;
                        public TReceive Receive { get; } = receive;

                        public string Describe() => $"Give {Give}, receive {Receive}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Only monsters wanted",
                Prompt = """
                    This won't run: Sharpen reports **CS1061**, 'TTarget' does not contain a definition for 'Name'. Give TTarget a constraint, so a bounty's target must be a Monster, and leave TReward free to be anything. Then it prints:

                    ```text
                    Wanted: Snag the goblin (22 health). Reward: Rusty key
                    Wanted: Bridge troll (150 health). Reward: 80
                    ```
                    """,
                StarterCode = """
                    var goblinJob = new Bounty<Goblin, string>(new Goblin("Snag the goblin", 22), "Rusty key");
                    var trollJob = new Bounty<Troll, int>(new Troll("Bridge troll", 150), 80);

                    goblinJob.Post();
                    trollJob.Post();

                    class Bounty<TTarget, TReward>(TTarget target, TReward reward)
                    {
                        public void Post() => Console.WriteLine($"Wanted: {target.Name} ({target.Health} health). Reward: {reward}");
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Goblin(string name, int health) : Monster(name, health)
                    {
                    }

                    class Troll(string name, int health) : Monster(name, health)
                    {
                    }
                    """,
                ExpectedOutput = "Wanted: Snag the goblin (22 health). Reward: Rusty key\nWanted: Bridge troll (150 health). Reward: 80",
                MustContain = ["where TTarget : Monster"],
                MustNotContain = ["where TReward"],
                Hint = "A class's where goes after its primary constructor, before the opening brace, and names the type parameter it's about.",
                Solution = """
                    var goblinJob = new Bounty<Goblin, string>(new Goblin("Snag the goblin", 22), "Rusty key");
                    var trollJob = new Bounty<Troll, int>(new Troll("Bridge troll", 150), 80);

                    goblinJob.Post();
                    trollJob.Post();

                    class Bounty<TTarget, TReward>(TTarget target, TReward reward) where TTarget : Monster
                    {
                        public void Post() => Console.WriteLine($"Wanted: {target.Name} ({target.Health} health). Reward: {reward}");
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Goblin(string name, int health) : Monster(name, health)
                    {
                    }

                    class Troll(string name, int health) : Monster(name, health)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The merchant's side",
                Prompt = """
                    Every deal looks different from the other side of the counter. Write the generic class `Trade<TGive, TReceive>` with `Give`, `Receive` and `Describe`, and add a method `Reversed` that hands back a new trade with the two sides swapped: a `Trade<TReceive, TGive>`. Make a `Wolf pelt` for `4` deal and a `30` for `Troll draught` deal, and print each from both sides:

                    ```text
                    You: Give Wolf pelt, receive 4
                    Merchant: Give 4, receive Wolf pelt
                    You: Give 30, receive Troll draught
                    Merchant: Give Troll draught, receive 30
                    ```
                    """,
                ExpectedOutput = "You: Give Wolf pelt, receive 4\nMerchant: Give 4, receive Wolf pelt\nYou: Give 30, receive Troll draught\nMerchant: Give Troll draught, receive 30",
                MustContain = ["Trade<TReceive, TGive> Reversed()", "Reversed()"],
                MustNotContain = ["Merchant: Give 4", "Give Troll draught"],
                Hint = "Inside the class, TGive and TReceive are types like any other, so the return type can use them the other way round: new Trade<TReceive, TGive>(Receive, Give).",
                Solution = """
                    var sale = new Trade<string, int>("Wolf pelt", 4);
                    var purchase = new Trade<int, string>(30, "Troll draught");

                    Console.WriteLine($"You: {sale.Describe()}");
                    Console.WriteLine($"Merchant: {sale.Reversed().Describe()}");
                    Console.WriteLine($"You: {purchase.Describe()}");
                    Console.WriteLine($"Merchant: {purchase.Reversed().Describe()}");

                    class Trade<TGive, TReceive>(TGive give, TReceive receive)
                    {
                        public TGive Give { get; } = give;
                        public TReceive Receive { get; } = receive;

                        public string Describe() => $"Give {Give}, receive {Receive}";

                        public Trade<TReceive, TGive> Reversed() => new Trade<TReceive, TGive>(Receive, Give);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Haggling at the trading post",
                Prompt = """
                    `Trade<string, int>` and `Trade<int, string>` are different types, so they can't share an array of trades. But they can share an array of an interface they both implement. Write an interface `IOffer` with one method, `string Describe()`, and make `Trade<TGive, TReceive>` implement it.

                    Keep three offers in an `IOffer[]`: a `Wolf pelt` for `4`, `30` for a `Troll draught`, and a `Boar tusk` for a `Moss salve`. Print them, numbered. Then keep asking `Which deal? (a number, or leave)`: a number in range prints the deal, anything else prints `The merchant shrugs.`, and `leave` stops. If the player types `2`, `7`, `3` and `leave`, it prints:

                    ```text
                    The trading post:
                    1. Give Wolf pelt, receive 4
                    2. Give 30, receive Troll draught
                    3. Give Boar tusk, receive Moss salve
                    Which deal? (a number, or leave)
                    Deal: Give 30, receive Troll draught
                    Which deal? (a number, or leave)
                    The merchant shrugs.
                    Which deal? (a number, or leave)
                    Deal: Give Boar tusk, receive Moss salve
                    Which deal? (a number, or leave)
                    You leave the trading post.
                    ```
                    """,
                ExpectedOutput = "The trading post:\n1. Give Wolf pelt, receive 4\n2. Give 30, receive Troll draught\n3. Give Boar tusk, receive Moss salve\nWhich deal? (a number, or leave)\nDeal: Give 30, receive Troll draught\nWhich deal? (a number, or leave)\nThe merchant shrugs.\nWhich deal? (a number, or leave)\nDeal: Give Boar tusk, receive Moss salve\nWhich deal? (a number, or leave)\nYou leave the trading post.",
                Input = ["2", "7", "3", "leave"],
                MustContain = ["interface IOffer", "IOffer[]", "class Trade<TGive, TReceive>", ": IOffer"],
                MustNotContain = ["1. Give Wolf", "Deal: Give 30"],
                Hint = "class Trade<TGive, TReceive>(TGive give, TReceive receive) : IOffer. Its Describe keeps IOffer's promise. In the loop, int.TryParse the answer and check it's between 1 and offers.Length.",
                Solution = """
                    IOffer[] offers =
                    [
                        new Trade<string, int>("Wolf pelt", 4),
                        new Trade<int, string>(30, "Troll draught"),
                        new Trade<string, string>("Boar tusk", "Moss salve"),
                    ];

                    Console.WriteLine("The trading post:");
                    for (int i = 0; i < offers.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {offers[i].Describe()}");
                    }

                    while (true)
                    {
                        Console.WriteLine("Which deal? (a number, or leave)");
                        string answer = Console.ReadLine() ?? "leave";
                        if (answer == "leave")
                        {
                            break;
                        }

                        if (int.TryParse(answer, out int number) && number >= 1 && number <= offers.Length)
                        {
                            Console.WriteLine($"Deal: {offers[number - 1].Describe()}");
                        }
                        else
                        {
                            Console.WriteLine("The merchant shrugs.");
                        }
                    }

                    Console.WriteLine("You leave the trading post.");

                    interface IOffer
                    {
                        string Describe();
                    }

                    class Trade<TGive, TReceive>(TGive give, TReceive receive) : IOffer
                    {
                        public TGive Give { get; } = give;
                        public TReceive Receive { get; } = receive;

                        public string Describe() => $"Give {Give}, receive {Receive}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.6.d1",
                Prompt = """
                    This should print the deal, but Sharpen reports **CS0305**: Using the generic type 'Trade<TGive, TReceive>' requires 2 type arguments. Fix it so it prints:

                    ```text
                    Give Wolf pelt, receive 4
                    ```
                    """,
                BrokenCode = """
                    var sale = new Trade<string>("Wolf pelt", 4);
                    Console.WriteLine(sale.Describe());

                    class Trade<TGive, TReceive>(TGive give, TReceive receive)
                    {
                        public string Describe() => $"Give {give}, receive {receive}";
                    }
                    """,
                ExpectedOutput = "Give Wolf pelt, receive 4",
                Hint = "Trade has two type parameters, so it needs two type arguments, in the same order: what's given, then what's received.",
                Solution = """
                    var sale = new Trade<string, int>("Wolf pelt", 4);
                    Console.WriteLine(sale.Describe());

                    class Trade<TGive, TReceive>(TGive give, TReceive receive)
                    {
                        public string Describe() => $"Give {give}, receive {receive}";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.6.d2",
                Prompt = """
                    This won't run: Sharpen reports **CS0692**, Duplicate type parameter 'T'. Give the two type parameters names of their own, `TKey` and `TValue`, so it prints:

                    ```text
                    Gold = 40
                    ```
                    """,
                BrokenCode = """
                    var gold = new Entry<string, int>("Gold", 40);
                    gold.Show();

                    class Entry<T, T>(T key, T value)
                    {
                        public void Show() => Console.WriteLine($"{key} = {value}");
                    }
                    """,
                ExpectedOutput = "Gold = 40",
                Hint = "Each type parameter needs its own name, and each constructor parameter should use the one it belongs to.",
                Solution = """
                    var gold = new Entry<string, int>("Gold", 40);
                    gold.Show();

                    class Entry<TKey, TValue>(TKey key, TValue value)
                    {
                        public void Show() => Console.WriteLine($"{key} = {value}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "How do you declare a class with two type parameters?",
                null,
                ["class Trade<TGive, TReceive>", "class Trade<TGive><TReceive>", "class Trade<TGive & TReceive>", "class Trade<TGive>, Trade<TReceive>"],
                0,
                "All the type parameters go in one pair of angle brackets, separated by commas."),
            new QuizQuestion(
                "In new Trade<string, int>(\"Wolf pelt\", 4), what is TReceive?",
                "class Trade<TGive, TReceive>(TGive give, TReceive receive)\n{\n}",
                ["int", "string", "Wolf pelt", "It depends on the arguments"],
                0,
                "Type arguments go in the same order as the type parameters: TGive is string, TReceive is int."),
            new QuizQuestion(
                "Are Trade<string, int> and Trade<int, string> the same type?",
                null,
                ["No: the order of the type arguments makes them different types", "Yes: they have the same two types", "Yes, but only if the values match", "Only inside the Trade class"],
                0,
                "Each combination of type arguments, in order, makes its own type. A Trade<string, int> can't go into a Trade<int, string> variable."),
            new QuizQuestion(
                "ShowPairs has two type parameters. What does ShowPairs<string>(names, levels) do?",
                null,
                ["It's error CS0305: name both type arguments, or neither", "C# fills in the second one", "The second one becomes object", "It uses string for both"],
                0,
                "For a generic method it's all or none. Leave both out to let C# work them out."),
            new QuizQuestion(
                "How do you constrain only the first of two type parameters?",
                null,
                ["Write where TTarget : Monster, and no where for the other", "Write where TTarget, TReward : Monster", "Constraints always apply to every type parameter", "Put the constraint inside the angle brackets"],
                0,
                "Each type parameter gets its own where, or none. One with no where can be anything."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.6.c1", "How many type parameters can a generic have?", "As many as it needs, separated by commas in one pair of angle brackets, such as Trade<TGive, TReceive>."),
            new RecapCard("2.13.6.c2", "In what order do type arguments go?", "The same order as the type parameters: in Trade<string, int>, TGive is string and TReceive is int."),
            new RecapCard("2.13.6.c3", "Can you name only some of a generic method's type arguments?", "No. C# works them all out, or you write them all. Naming only some is CS0305."),
            new RecapCard("2.13.6.c4", "How do several type parameters get constraints?", "Each one that needs it gets its own where, one after another, such as where TTarget : Monster where TReward : IPriced."),
        ],
    };

    private static LessonContent GenericInterfaces() => new()
    {
        LessonId = "2.13.7",
        Concept = """
            Interfaces can have type parameters too. A **generic interface** is an interface with type parameters, such as `IHolder<T>`. It's a promise with a blank in it: `IHolder<string>` promises a Held property that's a string, and `IHolder<int>` promises one that's an int.

            **Why you'd want one.** Lots of things in Emberfall hold something: a scabbard holds a sword, a purse holds gold, a jar holds a salve. The promise is the same each time, "you can see what I'm holding", but what's held is a different type. One generic interface makes that promise for every type, and the compiler checks each one.

            Think of a coat of arms. Every guild hangs the same kind of shield over its door, with a blank in the middle, and each fills the blank with its own sign: a hammer for the smiths, a fish for the fishers. The shield is the promise; the sign says what kind.

            **One promise, two types:**

            ```
            IHolder<string> scabbard = new Scabbard("Ember blade");
            IHolder<int> purse = new Purse(40);

            Console.WriteLine(scabbard.Held);
            Console.WriteLine(purse.Held + 10);

            interface IHolder<T>
            {
                T Held { get; }
            }

            class Scabbard(string sword) : IHolder<string>
            {
                public string Held { get; } = sword;
            }

            class Purse(int gold) : IHolder<int>
            {
                public int Held { get; } = gold;
            }
            ```

            ```text
            Ember blade
            50
            ```

            **Piece by piece:**

            - `interface IHolder<T>` declares a generic interface with T as its type parameter. Its one member, Held, has type T.
            - `class Scabbard(...) : IHolder<string>` implements it with T filled in as string, so Scabbard must have a `string Held`.
            - `class Purse(...) : IHolder<int>` fills T in with int, so its Held is an int, and `purse.Held + 10` needs no cast.
            - `IHolder<string>` and `IHolder<int>` are two different interfaces, made from the same one.

            **Two ways to implement one.** A class can fill the blank in, as Purse does. Or a generic class can pass its own type parameter on:

            ```
            class Jar<T>(T contents) : IHolder<T>
            {
                public T Held { get; } = contents;
            }
            ```

            Then a `Jar<string>` is an `IHolder<string>`, and a `Jar<int>` is an `IHolder<int>`.

            **The same interface twice.** Because each filled-in version is a different interface, one class can implement several. A trader who buys both pelts and gems can be an `IBuyer<Pelt>` and an `IBuyer<Gem>`, with an Offer method for each.

            **The rules:**

            1. Type parameters go after the interface's name: `interface IHolder<T>`.
            2. A class can fill them in, `: IHolder<int>`, or pass its own on, `class Jar<T> : IHolder<T>`.
            3. Each filled-in version is a separate interface, and a class can implement several.
            4. Use them as types, like any interface: for variables, parameters and arrays.

            **Common mistakes:**

            - Leaving out the type argument: `class Purse : IHolder` is **CS0305**, Using the generic type 'IHolder<T>' requires 1 type arguments.
            - A member of the wrong type: a `string Held` in a class that implements `IHolder<int>` is **CS0738**, 'Purse' does not implement interface member 'IHolder<int>.Held'. 'Purse.Held' cannot implement 'IHolder<int>.Held' because it does not have the matching return type of 'int'.
            - A member missing altogether, or with the wrong parameters: **CS0535**, 'Purse' does not implement interface member 'IHolder<int>.Held'.
            """,
        UnderTheHood = """
            **Each filled-in interface is its own type.** `IHolder<string>` and `IHolder<int>` are as separate as two interfaces with different names. That's why one class can implement both, and why a variable of one can't hold an object that only implements the other.

            **.NET's are everywhere.** Most of .NET's interfaces are generic. The next lesson meets IComparable<T>, and unit 3.4's IEnumerable<T> is the one foreach works with: arrays implement it, and so does every collection in Part 3.

            **Structs too.** A struct can implement a generic interface. Kept in an interface variable, it's boxed, as in lesson 2.11.6; passed to a generic method constrained to the interface, as in lesson 2.13.5, it isn't.

            **Out and in.** Unit 3.4 shows two more words that can go on an interface's type parameters, out and in. They let an `IHolder<Wolf>` be used where an `IHolder<Monster>` is wanted, in the cases where that's safe.
            """,
        Examples =
        [
            new WorkedExample(
                "One promise, two types",
                """
                IHolder<string> scabbard = new Scabbard("Ember blade");
                IHolder<int> purse = new Purse(40);

                Console.WriteLine(scabbard.Held);
                Console.WriteLine(purse.Held + 10);

                interface IHolder<T>
                {
                    T Held { get; }
                }

                class Scabbard(string sword) : IHolder<string>
                {
                    public string Held { get; } = sword;
                }

                class Purse(int gold) : IHolder<int>
                {
                    public int Held { get; } = gold;
                }
                """,
                """
                This prints `Ember blade` and then `50`.

                Scabbard keeps the promise for strings, and Purse keeps it for ints. Each variable's type says which promise it uses, so the compiler knows scabbard.Held is a string and purse.Held is an int.

                **Try this:** add `IHolder<int> wrong = new Scabbard("Oak staff");`. The compiler refuses with CS0266: a Scabbard is an IHolder<string>, not an IHolder<int>.
                """),
            new WorkedExample(
                "A generic class that keeps the promise",
                """
                IHolder<string> salve = new Jar<string>("Moss salve");
                IHolder<int> worms = new Jar<int>(12);
                IHolder<string> blade = new Scabbard("Ember blade");

                Show(salve);
                Show(worms);
                Show(blade);

                void Show<T>(IHolder<T> holder) => Console.WriteLine($"Holding: {holder.Held}");

                interface IHolder<T>
                {
                    T Held { get; }
                }

                class Jar<T>(T contents) : IHolder<T>
                {
                    public T Held { get; } = contents;
                }

                class Scabbard(string sword) : IHolder<string>
                {
                    public string Held { get; } = sword;
                }
                """,
                """
                This prints:

                ```text
                Holding: Moss salve
                Holding: 12
                Holding: Ember blade
                ```

                Jar<T> passes its own T on to IHolder<T>, so a Jar<string> keeps the promise for strings and a Jar<int> for ints. Show is a generic method whose parameter is the generic interface: C# works out T from each holder, so one method shows them all, jar or scabbard.

                **Try this:** make a `Jar<bool>` holding true and show it. Nothing else needs to change.
                """),
            new WorkedExample(
                "The same interface twice",
                """
                var trader = new Trader();
                Console.WriteLine($"For the pelt: {trader.Offer(new Pelt("Wolf pelt"))} gold");
                Console.WriteLine($"For the gem: {trader.Offer(new Gem("Moonstone", 40))} gold");

                interface IBuyer<T>
                {
                    int Offer(T item);
                }

                record Pelt(string Name);

                record Gem(string Name, int Value);

                class Trader : IBuyer<Pelt>, IBuyer<Gem>
                {
                    public int Offer(Pelt pelt) => 4;

                    public int Offer(Gem gem) => gem.Value / 2;
                }
                """,
                """
                This prints `For the pelt: 4 gold` and then `For the gem: 20 gold`.

                IBuyer<Pelt> and IBuyer<Gem> are two different interfaces, so Trader implements both, with an Offer for each. The two Offers are ordinary overloads (lesson 1.13.2): one takes a Pelt, the other a Gem, and C# picks by the argument.

                **Try this:** delete the Gem Offer. The compiler says CS0535: Trader promised to be an IBuyer<Gem>, and no longer keeps that promise. The call with the gem stops compiling too, because no Offer left takes a Gem.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                IHolder<int> purse = new Purse(40);
                Console.WriteLine(purse.Held * 2);

                interface IHolder<T>
                {
                    T Held { get; }
                }

                class Purse(int gold) : IHolder<int>
                {
                    public int Held { get; } = gold;
                }
                """,
                "What does this print?",
                ["80", "40", "4040", "Error: a T can't be multiplied"],
                0,
                "Through an IHolder<int> variable, Held is an int, so * 2 is ordinary maths."),
            new PredictQuestion(
                """
                IHolder<string> jar = new Jar<string>("Firefly honey");
                Console.WriteLine(jar.Held);

                interface IHolder<T>
                {
                    T Held { get; }
                }

                class Jar<T>(T contents) : IHolder<T>
                {
                    public T Held { get; } = contents;
                }
                """,
                "What does this print?",
                ["Firefly honey", "Error CS0266: a Jar<string> isn't an IHolder<string>", "Jar", "Error CS0305"],
                0,
                "Jar<T> implements IHolder<T> with its own T. For a Jar<string>, that's IHolder<string>, so it fits the variable."),
            new PredictQuestion(
                """
                IHolder<int> purse = new Purse(40);
                Console.WriteLine(purse.Held);

                interface IHolder<T>
                {
                    T Held { get; }
                }

                class Purse(int gold) : IHolder<int>
                {
                    public string Held { get; } = $"{gold} gold";
                }
                """,
                "Does this compile?",
                ["No: CS0738, because Held must be an int to keep IHolder<int>'s promise", "Yes: Held is there, and that's all that matters", "Yes, with a warning", "No: CS0305"],
                0,
                "The name matches, but the type doesn't. IHolder<int> promises an int Held, and a string isn't one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.7.e1",
                Tier = ExerciseTier.Core,
                Title = "The quiver",
                Prompt = """
                    This won't run yet: there's no Quiver class. Write it. It keeps IHolder's promise for ints, holding a number of arrows set by its primary constructor. Then the program prints:

                    ```text
                    Ember blade
                    24 arrows
                    ```
                    """,
                StarterCode = """
                    IHolder<string> scabbard = new Scabbard("Ember blade");
                    IHolder<int> quiver = new Quiver(24);

                    Console.WriteLine(scabbard.Held);
                    Console.WriteLine($"{quiver.Held} arrows");

                    interface IHolder<T>
                    {
                        T Held { get; }
                    }

                    class Scabbard(string sword) : IHolder<string>
                    {
                        public string Held { get; } = sword;
                    }

                    // Write Quiver here.
                    """,
                ExpectedOutput = "Ember blade\n24 arrows",
                MustContain = ["class Quiver", ": IHolder<int>"],
                Hint = "Copy the shape of Scabbard, with int where it says string.",
                Solution = """
                    IHolder<string> scabbard = new Scabbard("Ember blade");
                    IHolder<int> quiver = new Quiver(24);

                    Console.WriteLine(scabbard.Held);
                    Console.WriteLine($"{quiver.Held} arrows");

                    interface IHolder<T>
                    {
                        T Held { get; }
                    }

                    class Scabbard(string sword) : IHolder<string>
                    {
                        public string Held { get; } = sword;
                    }

                    class Quiver(int arrows) : IHolder<int>
                    {
                        public int Held { get; } = arrows;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e2",
                Tier = ExerciseTier.Core,
                Title = "One at a time",
                Prompt = """
                    Write a generic interface `ISource<T>` with one method, `T Next()`, for anything that hands out values one at a time. Then write two classes:

                    - `Countdown`, an `ISource<int>` made with a starting number, whose Next hands back that number, then one less each time.
                    - `WeatherCycle`, an `ISource<string>` made with an array of weather, whose Next goes round the array, starting again from the beginning when it reaches the end.

                    Keep a countdown from 3 in an `ISource<int>` variable and a cycle of `Clear` and `Rain` in an `ISource<string>` variable, and call Next on each three times:

                    ```text
                    Fuse: 3, sky: Clear
                    Fuse: 2, sky: Rain
                    Fuse: 1, sky: Clear
                    ```
                    """,
                ExpectedOutput = "Fuse: 3, sky: Clear\nFuse: 2, sky: Rain\nFuse: 1, sky: Clear",
                MustContain = ["interface ISource<T>", ": ISource<int>", ": ISource<string>", "ISource<int> fuse"],
                MustNotContain = ["Fuse: 3", "sky: Clear"],
                Hint = "Each class keeps its place in a private int field. Countdown hands back its field, then takes 1 off it. WeatherCycle hands back the weather at turn % the array's Length, then adds 1 to its turn.",
                Solution = """
                    ISource<int> fuse = new Countdown(3);
                    ISource<string> sky = new WeatherCycle(["Clear", "Rain"]);

                    for (int i = 0; i < 3; i++)
                    {
                        Console.WriteLine($"Fuse: {fuse.Next()}, sky: {sky.Next()}");
                    }

                    interface ISource<T>
                    {
                        T Next();
                    }

                    class Countdown(int start) : ISource<int>
                    {
                        private int _current = start;

                        public int Next()
                        {
                            int value = _current;
                            _current--;
                            return value;
                        }
                    }

                    class WeatherCycle(string[] states) : ISource<string>
                    {
                        private int _turn;

                        public string Next()
                        {
                            string state = states[_turn % states.Length];
                            _turn++;
                            return state;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Jars of anything",
                Prompt = """
                    Write the generic interface `IHolder<T>`, with a property `Held` of type T that can be read, and a generic class `Jar<T>` that implements it for any T, holding what its primary constructor is given. Keep a `Jar<string>` of `Firefly honey` in an `IHolder<string>` variable, and a `Jar<int>` of `7` glow-worms in an `IHolder<int>` variable, and print:

                    ```text
                    Jar: Firefly honey
                    Jar: 7 glow-worms
                    ```
                    """,
                ExpectedOutput = "Jar: Firefly honey\nJar: 7 glow-worms",
                MustContain = ["interface IHolder<T>", "class Jar<T>", ": IHolder<T>", "IHolder<string>", "IHolder<int>"],
                MustNotContain = ["Jar: Firefly", "Jar: 7"],
                Hint = "class Jar<T>(T contents) : IHolder<T> passes the jar's T on to the interface, so its Held is a T.",
                Solution = """
                    IHolder<string> honey = new Jar<string>("Firefly honey");
                    IHolder<int> worms = new Jar<int>(7);

                    Console.WriteLine($"Jar: {honey.Held}");
                    Console.WriteLine($"Jar: {worms.Held} glow-worms");

                    interface IHolder<T>
                    {
                        T Held { get; }
                    }

                    class Jar<T>(T contents) : IHolder<T>
                    {
                        public T Held { get; } = contents;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Rules about anything",
                Prompt = """
                    Write a generic interface `IRule<T>` with one method, `bool Passes(T value)`. Then two rules: `MinimumLevel`, an `IRule<Hero>` made with a level, which passes heroes of at least that level, and `LongerThan`, an `IRule<string>` made with a length, which passes text longer than that. Hero is a positional record with a `Name` and a `Level`.

                    Then write a generic method `CountPassing` that takes an array of T and an `IRule<T>`, and counts the items that pass. The party is `Ayla` (level 7), `Bram` (3) and `Cole` (5); the quests are `Wolves at the mill`, `The drowned bell` and `Rats`. Count the heroes of level 5 or more, and the quests whose names are longer than 16 characters:

                    ```text
                    Heroes of level 5 or more: 2
                    Quests with long names: 1
                    ```
                    """,
                ExpectedOutput = "Heroes of level 5 or more: 2\nQuests with long names: 1",
                MustContain = ["interface IRule<T>", "IRule<Hero>", "IRule<string>", "CountPassing<T>"],
                MustNotContain = ["or more: 2", "names: 1"],
                Hint = "int CountPassing<T>(T[] items, IRule<T> rule) adds 1 for each item where rule.Passes(item) is true. Each rule class keeps its number from the primary constructor.",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                    string[] quests = ["Wolves at the mill", "The drowned bell", "Rats"];

                    Console.WriteLine($"Heroes of level 5 or more: {CountPassing(party, new MinimumLevel(5))}");
                    Console.WriteLine($"Quests with long names: {CountPassing(quests, new LongerThan(16))}");

                    int CountPassing<T>(T[] items, IRule<T> rule)
                    {
                        int count = 0;
                        foreach (T item in items)
                        {
                            if (rule.Passes(item))
                            {
                                count++;
                            }
                        }

                        return count;
                    }

                    interface IRule<T>
                    {
                        bool Passes(T value);
                    }

                    record Hero(string Name, int Level);

                    class MinimumLevel(int level) : IRule<Hero>
                    {
                        public bool Passes(Hero hero) => hero.Level >= level;
                    }

                    class LongerThan(int length) : IRule<string>
                    {
                        public bool Passes(string text) => text.Length > length;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: purses and jars",
                Prompt = """
                    Without looking back, write the generic interface `IHolder<T>` with a `Held` property of type T that can be read. Then write `Purse`, which implements it for int, and `Jar<T>`, which implements it for any T. Keep a purse of `40` gold in an `IHolder<int>` variable and a jar of `Moss salve` in an `IHolder<string>` variable, and print:

                    ```text
                    Purse: 40 gold
                    Jar: Moss salve
                    ```
                    """,
                ExpectedOutput = "Purse: 40 gold\nJar: Moss salve",
                MustContain = ["interface IHolder<T>", ": IHolder<int>", ": IHolder<T>"],
                MustNotContain = ["Purse: 40", "Jar: Moss"],
                Hint = "One class fills the blank in with int; the other is generic itself and passes its own T on.",
                Solution = """
                    IHolder<int> purse = new Purse(40);
                    IHolder<string> salve = new Jar<string>("Moss salve");

                    Console.WriteLine($"Purse: {purse.Held} gold");
                    Console.WriteLine($"Jar: {salve.Held}");

                    interface IHolder<T>
                    {
                        T Held { get; }
                    }

                    class Purse(int gold) : IHolder<int>
                    {
                        public int Held { get; } = gold;
                    }

                    class Jar<T>(T contents) : IHolder<T>
                    {
                        public T Held { get; } = contents;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The wrong promise",
                Prompt = """
                    This won't run: Sharpen reports **CS0738**, 'Purse' does not implement interface member 'IHolder<string>.Held'. 'Purse.Held' cannot implement 'IHolder<string>.Held' because it does not have the matching return type of 'string'. A purse holds gold, an int, so it made the wrong promise. Fix the promise, not the property, so it prints:

                    ```text
                    Gold after the reward: 65
                    ```
                    """,
                StarterCode = """
                    IHolder<int> purse = new Purse(40);
                    Console.WriteLine($"Gold after the reward: {purse.Held + 25}");

                    interface IHolder<T>
                    {
                        T Held { get; }
                    }

                    class Purse(int gold) : IHolder<string>
                    {
                        public int Held { get; } = gold;
                    }
                    """,
                ExpectedOutput = "Gold after the reward: 65",
                MustContain = ["class Purse(int gold) : IHolder<int>", "public int Held"],
                Hint = "The type argument after IHolder says what type Held must be. Which type does the purse really hold?",
                Solution = """
                    IHolder<int> purse = new Purse(40);
                    Console.WriteLine($"Gold after the reward: {purse.Held + 25}");

                    interface IHolder<T>
                    {
                        T Held { get; }
                    }

                    class Purse(int gold) : IHolder<int>
                    {
                        public int Held { get; } = gold;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Who buys pelts?",
                Prompt = """
                    Write a generic interface `IBuyer<T>` with a string property `Name` and a method `int Offer(T item)`, and two positional records, `Pelt` with a `Name`, and `Gem` with a `Name` and a `Value`. Then two buyers:

                    - `Tanner` is an `IBuyer<Pelt>` called `The tanner`, who offers 6 gold for any pelt.
                    - `Trader` is both an `IBuyer<Pelt>` and an `IBuyer<Gem>`, called `The trader`, who offers 4 gold for a pelt and half a gem's value for a gem.

                    Keep both in an `IBuyer<Pelt>[]` and ask each for an offer on a `Wolf pelt`. Then ask the trader about a `Moonstone` worth 40:

                    ```text
                    The tanner offers 6 gold for the Wolf pelt
                    The trader offers 4 gold for the Wolf pelt
                    The trader offers 20 gold for the Moonstone
                    ```
                    """,
                ExpectedOutput = "The tanner offers 6 gold for the Wolf pelt\nThe trader offers 4 gold for the Wolf pelt\nThe trader offers 20 gold for the Moonstone",
                MustContain = ["interface IBuyer<T>", "IBuyer<Pelt>[]", ": IBuyer<Pelt>, IBuyer<Gem>"],
                MustNotContain = ["offers 6", "offers 4", "offers 20"],
                Hint = "One Name property keeps the promise for both of Trader's interfaces. Its two Offer methods are overloads: one takes a Pelt, the other a Gem.",
                Solution = """
                    var pelt = new Pelt("Wolf pelt");
                    var moonstone = new Gem("Moonstone", 40);
                    var trader = new Trader();

                    IBuyer<Pelt>[] peltBuyers = [new Tanner(), trader];
                    foreach (IBuyer<Pelt> buyer in peltBuyers)
                    {
                        Console.WriteLine($"{buyer.Name} offers {buyer.Offer(pelt)} gold for the {pelt.Name}");
                    }

                    Console.WriteLine($"{trader.Name} offers {trader.Offer(moonstone)} gold for the {moonstone.Name}");

                    interface IBuyer<T>
                    {
                        string Name { get; }
                        int Offer(T item);
                    }

                    record Pelt(string Name);

                    record Gem(string Name, int Value);

                    class Tanner : IBuyer<Pelt>
                    {
                        public string Name => "The tanner";

                        public int Offer(Pelt pelt) => 6;
                    }

                    class Trader : IBuyer<Pelt>, IBuyer<Gem>
                    {
                        public string Name => "The trader";

                        public int Offer(Pelt pelt) => 4;

                        public int Offer(Gem gem) => gem.Value / 2;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Doors that judge",
                Prompt = """
                    In a crypt, a sealed door and a sphinx both decide who may pass, by rules. Write a generic interface `IRule<T>` with `string Describe()` and `bool Passes(T value)`, and a generic method `PassesAll<T>` that takes a value and an array of rules about it, prints `  Fails: ` and the description of each rule it fails, and hands back whether it passed them all.

                    Hero is a positional record with a `Name`, a `Level` and a `Bag` (a string array). The rules are:

                    - `MinimumLevel`, an `IRule<Hero>`, described as `level 5 or more` for 5.
                    - `Carries`, an `IRule<Hero>`, described as `carries the Iron key` for `Iron key`. Use Array.IndexOf (lesson 1.8.8) to look in the bag.
                    - `LongerThan`, an `IRule<string>`, described as `longer than 4 letters` for 4.

                    The door's rules are a level of 5 and the Iron key, and the heroes are Ayla (level 7, carrying an `Iron key` and a `Rope`), Bram (level 3, a `Torch`) and Cole (level 6, a `Rope`). The sphinx's only rule is longer than 4 letters, and it hears `Ember`, then `Echo`:

                    ```text
                    Ayla tries the crypt door:
                      The door opens.
                    Bram tries the crypt door:
                      Fails: level 5 or more
                      Fails: carries the Iron key
                      The door stays shut.
                    Cole tries the crypt door:
                      Fails: carries the Iron key
                      The door stays shut.
                    The sphinx hears: Ember
                      The sphinx steps aside.
                    The sphinx hears: Echo
                      Fails: longer than 4 letters
                      The sphinx does not move.
                    ```
                    """,
                ExpectedOutput = "Ayla tries the crypt door:\n  The door opens.\nBram tries the crypt door:\n  Fails: level 5 or more\n  Fails: carries the Iron key\n  The door stays shut.\nCole tries the crypt door:\n  Fails: carries the Iron key\n  The door stays shut.\nThe sphinx hears: Ember\n  The sphinx steps aside.\nThe sphinx hears: Echo\n  Fails: longer than 4 letters\n  The sphinx does not move.",
                MustContain = ["interface IRule<T>", "PassesAll<T>", "IRule<Hero>[]", "IRule<string>[]"],
                MustNotContain = ["Fails: level", "Fails: carries", "Fails: longer"],
                Hint = "bool PassesAll<T>(T value, IRule<T>[] rules) starts with passes = true, and for each rule the value fails, prints its Describe and sets passes to false. Call it inside the ?: that picks the line to print, so its Fails lines come first.",
                Solution = """
                    IRule<Hero>[] door = [new MinimumLevel(5), new Carries("Iron key")];
                    Hero[] party =
                    [
                        new Hero("Ayla", 7, ["Iron key", "Rope"]),
                        new Hero("Bram", 3, ["Torch"]),
                        new Hero("Cole", 6, ["Rope"]),
                    ];

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name} tries the crypt door:");
                        Console.WriteLine(PassesAll(hero, door) ? "  The door opens." : "  The door stays shut.");
                    }

                    IRule<string>[] riddle = [new LongerThan(4)];
                    string[] answers = ["Ember", "Echo"];

                    foreach (string answer in answers)
                    {
                        Console.WriteLine($"The sphinx hears: {answer}");
                        Console.WriteLine(PassesAll(answer, riddle) ? "  The sphinx steps aside." : "  The sphinx does not move.");
                    }

                    bool PassesAll<T>(T value, IRule<T>[] rules)
                    {
                        bool passes = true;
                        foreach (IRule<T> rule in rules)
                        {
                            if (!rule.Passes(value))
                            {
                                Console.WriteLine($"  Fails: {rule.Describe()}");
                                passes = false;
                            }
                        }

                        return passes;
                    }

                    interface IRule<T>
                    {
                        string Describe();
                        bool Passes(T value);
                    }

                    record Hero(string Name, int Level, string[] Bag);

                    class MinimumLevel(int level) : IRule<Hero>
                    {
                        public string Describe() => $"level {level} or more";

                        public bool Passes(Hero hero) => hero.Level >= level;
                    }

                    class Carries(string item) : IRule<Hero>
                    {
                        public string Describe() => $"carries the {item}";

                        public bool Passes(Hero hero) => Array.IndexOf(hero.Bag, item) >= 0;
                    }

                    class LongerThan(int length) : IRule<string>
                    {
                        public string Describe() => $"longer than {length} letters";

                        public bool Passes(string text) => text.Length > length;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.7.d1",
                Prompt = """
                    This should print the gold in the purse, but Sharpen reports **CS0305**: Using the generic type 'IHolder<T>' requires 1 type arguments. Fix it so it prints:

                    ```text
                    40 gold
                    ```
                    """,
                BrokenCode = """
                    IHolder<int> purse = new Purse(40);
                    Console.WriteLine($"{purse.Held} gold");

                    interface IHolder<T>
                    {
                        T Held { get; }
                    }

                    class Purse(int gold) : IHolder
                    {
                        public int Held { get; } = gold;
                    }
                    """,
                ExpectedOutput = "40 gold",
                Hint = "IHolder on its own isn't an interface: IHolder<T> is, with a blank to fill. What does a purse hold?",
                Solution = """
                    IHolder<int> purse = new Purse(40);
                    Console.WriteLine($"{purse.Held} gold");

                    interface IHolder<T>
                    {
                        T Held { get; }
                    }

                    class Purse(int gold) : IHolder<int>
                    {
                        public int Held { get; } = gold;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.7.d2",
                Prompt = """
                    This won't run: Sharpen reports **CS0535**, 'Tanner' does not implement interface member 'IBuyer<Pelt>.Offer(Pelt)'. The tanner's Offer takes the pelt's name instead of the pelt. Fix Offer so it keeps the promise, and prints:

                    ```text
                    The tanner offers 6 gold for the Wolf pelt.
                    ```
                    """,
                BrokenCode = """
                    var pelt = new Pelt("Wolf pelt");
                    IBuyer<Pelt> tanner = new Tanner();
                    Console.WriteLine($"The tanner offers {tanner.Offer(pelt)} gold for the {pelt.Name}.");

                    interface IBuyer<T>
                    {
                        int Offer(T item);
                    }

                    record Pelt(string Name);

                    class Tanner : IBuyer<Pelt>
                    {
                        public int Offer(string name) => 6;
                    }
                    """,
                ExpectedOutput = "The tanner offers 6 gold for the Wolf pelt.",
                Hint = "IBuyer<Pelt> fills T in with Pelt, so its Offer must take a Pelt.",
                Solution = """
                    var pelt = new Pelt("Wolf pelt");
                    IBuyer<Pelt> tanner = new Tanner();
                    Console.WriteLine($"The tanner offers {tanner.Offer(pelt)} gold for the {pelt.Name}.");

                    interface IBuyer<T>
                    {
                        int Offer(T item);
                    }

                    record Pelt(string Name);

                    class Tanner : IBuyer<Pelt>
                    {
                        public int Offer(Pelt pelt) => 6;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a generic interface?",
                null,
                ["An interface with type parameters, such as IHolder<T>", "An interface every class implements", "An interface with no members", "A class that implements several interfaces"],
                0,
                "A generic interface has type parameters, so each filled-in version, such as IHolder<int>, is a promise about one type."),
            new QuizQuestion(
                "What type must Purse's Held property be?",
                "class Purse(int gold) : IHolder<int>\n{\n}",
                ["int", "T", "object", "Any type it likes"],
                0,
                "IHolder<int> fills T in with int, so its promise is an int Held. Any other type is CS0738."),
            new QuizQuestion(
                "What's the difference between class Purse : IHolder<int> and class Jar<T> : IHolder<T>?",
                null,
                ["Purse fills T in with int; Jar passes its own T on, so a Jar<string> is an IHolder<string>", "There's no difference", "Jar can't implement a generic interface", "Purse can hold anything"],
                0,
                "A class can fill in an interface's type parameter, or, if it's generic itself, pass its own on to it."),
            new QuizQuestion(
                "Can one class implement both IBuyer<Pelt> and IBuyer<Gem>?",
                null,
                ["Yes: they're different interfaces, so it needs an Offer for each", "No: a class can implement a generic interface only once", "Only if Pelt and Gem are related", "Only if it's a generic class"],
                0,
                "Each filled-in version is a separate interface. The class keeps both promises, here with two Offer overloads."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.7.c1", "What is a generic interface?", "An interface with type parameters, such as IHolder<T>. Each filled-in version, such as IHolder<int>, is a promise about that type."),
            new RecapCard("2.13.7.c2", "What are the two ways to implement IHolder<T>?", "Fill it in, as in class Purse : IHolder<int>, or pass your own type parameter on, as in class Jar<T> : IHolder<T>."),
            new RecapCard("2.13.7.c3", "Can a class implement IBuyer<Pelt> and IBuyer<Gem>?", "Yes. They're different interfaces, so the class has a member for each, such as two overloads of Offer."),
            new RecapCard("2.13.7.c4", "What does CS0738 mean with a generic interface?", "A member has the right name but the wrong type for the type argument, such as a string Held in a class that implements IHolder<int>."),
        ],
    };

    private static LessonContent DotNetGenericInterfaces() => new()
    {
        LessonId = "2.13.8",
        Concept = """
            .NET comes with generic interfaces of its own, and its own types already implement them. Implement one on your own type, and .NET's code works with your type too. The one you'll use first is `IComparable<T>`, which promises "this can be compared with another T". Its one method, CompareTo, compares this object with another, and hands back a negative number if this one comes first, zero if they're level, and a positive number if this one comes after.

            **Why you'd want it.** Sorting the party by level, ranking an archery contest, finding the strongest foe: they all ask "which comes first?". int, double, string and DateTime (lesson 1.17.1) all implement IComparable of themselves, which is how Array.Sort (lesson 1.8.8) knows how to put them in order. Give your own Hero class the same promise, and Array.Sort can sort heroes too.

            Think of a tournament ladder. One question, asked of any two entrants, "who's ahead?", is enough to put the whole ladder in order.

            **Comparing any comparable type:**

            ```
            int[] rolls = [4, 6, 2];
            string[] names = ["Cole", "Ayla", "Bram"];

            Console.WriteLine(Highest(rolls));
            Console.WriteLine(Highest(names));

            T Highest<T>(T[] items) where T : IComparable<T>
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
            ```

            ```text
            6
            Cole
            ```

            **Piece by piece:**

            - `where T : IComparable<T>` is a constraint whose interface is filled in with T itself: every T can be compared with another T.
            - `item.CompareTo(best) > 0` asks whether item comes after best. For numbers, that's bigger; for strings, later in alphabetical order. Check the sign, never an exact number: CompareTo only promises negative, zero or positive.
            - int and string both implement IComparable of themselves, so both calls keep the constraint.

            **Your own type:**

            ```
            Hero[] party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
            Array.Sort(party);

            foreach (Hero hero in party)
            {
                Console.WriteLine($"{hero.Name}, level {hero.Level}");
            }

            class Hero(string name, int level) : IComparable<Hero>
            {
                public string Name { get; } = name;
                public int Level { get; } = level;

                public int CompareTo(Hero? other) => other is null ? 1 : Level.CompareTo(other.Level);
            }
            ```

            That prints Bram, then Cole, then Ayla: lowest level first.

            - `: IComparable<Hero>` promises that a Hero can be compared with another Hero.
            - The parameter is `Hero?` (lesson 2.5.6), because .NET's interface says the other might be null. By .NET's rule, everything comes after nothing, so a null other gives 1.
            - `Level.CompareTo(other.Level)` lets int do the comparing, so heroes are ordered by level.
            - `Array.Sort(party)` calls CompareTo on pairs of heroes, and puts them in order, lowest first.

            **The others you'll meet.** `IEquatable<T>` promises an Equals that says whether two are the same; records implement it for you, and unit 2.15 shows how to write it. `IEnumerable<T>` promises a sequence that foreach can go through; arrays implement it, which is why string.Join takes any array. Unit 3.4 covers it.

            **The rules:**

            1. .NET has generic interfaces ready-made, and its own types implement them.
            2. Implement one with your own type as T: `class Hero : IComparable<Hero>`.
            3. Then .NET's code, such as Array.Sort, works with your type.
            4. Your own generic code can ask for one with a constraint: `where T : IComparable<T>`.
            5. CompareTo hands back negative, zero or positive. Check the sign, not the number.

            **Common mistakes:**

            - Sorting objects that can't be compared. `Array.Sort(party)` compiles, then stops with an InvalidOperationException: Failed to compare two elements in the array.
            - Passing them to `Highest`: **CS0311**, because a Hero that never promised IComparable<Hero> can't be used as its T.
            - `public int CompareTo(Hero other)`, with no ?: warning **CS8767**, because the parameter's nullability doesn't match the interface's.
            - Testing `== 1` or `== -1`. Use `> 0` and `< 0`.
            """,
        UnderTheHood = """
            **How Array.Sort uses it.** To sort an array of T, Array.Sort asks .NET for the default comparer for T, which checks whether T implements `IComparable<T>` and, if it does, calls your CompareTo. It compares pairs many times while it sorts, so CompareTo should be quick, and always give the same answer for the same two objects.

            **Ties can move.** When two items compare as level, Array.Sort doesn't promise to keep them in the order they started in. If the order of ties matters, break the tie inside CompareTo, such as by name when the levels are equal.

            **Text compares by culture.** string's CompareTo follows the rules of the culture the program runs in (lesson 1.11.10), the way a dictionary in that language orders words.

            **The old one.** Before generics, .NET had IComparable without the <T>. Its CompareTo takes an object, so every call needs a cast, and every int compared is boxed. You'll meet it in older code; the generic one replaced it, for all the reasons in lesson 2.13.1.
            """,
        Examples =
        [
            new WorkedExample(
                "One method for anything comparable",
                """
                int[] rolls = [4, 6, 2];
                string[] names = ["Cole", "Ayla", "Bram"];
                double[] prices = [2.5, 4.75, 1.25];

                Console.WriteLine(Highest(rolls));
                Console.WriteLine(Highest(names));
                Console.WriteLine(Highest(prices));

                T Highest<T>(T[] items) where T : IComparable<T>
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
                """
                This prints:

                ```text
                6
                Cole
                4.75
                ```

                int, string and double each implement IComparable of themselves, so all three keep the constraint. Inside Highest, CompareTo is the only comparison used, so the method doesn't know or care whether it's comparing numbers or names.

                **Try this:** change `> 0` to `< 0`, and the method finds the lowest instead: 2, Ayla and 1.25.
                """),
            new WorkedExample(
                "Sorting your own heroes",
                """
                Hero[] party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                Array.Sort(party);

                foreach (Hero hero in party)
                {
                    Console.WriteLine($"{hero.Name}, level {hero.Level}");
                }

                class Hero(string name, int level) : IComparable<Hero>
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public int CompareTo(Hero? other) => other is null ? 1 : Level.CompareTo(other.Level);
                }
                """,
                """
                This prints:

                ```text
                Bram, level 3
                Cole, level 5
                Ayla, level 7
                ```

                Hero promises IComparable<Hero>, and keeps the promise with CompareTo, which hands the real work to int's own CompareTo. Array.Sort uses it to order the whole array, lowest first.

                **Try this:** delete `: IComparable<Hero>` from the class line. It still compiles, but when it runs, Array.Sort stops with an InvalidOperationException: without the promise, it has no way to compare two heroes.
                """),
            new WorkedExample(
                "Highest first, ties by name",
                """
                Score[] contest = [new Score("Bram", 40), new Score("Ayla", 55), new Score("Cole", 40)];
                Array.Sort(contest);

                for (int i = 0; i < contest.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {contest[i].Name}, {contest[i].Points}");
                }

                class Score(string name, int points) : IComparable<Score>
                {
                    public string Name { get; } = name;
                    public int Points { get; } = points;

                    public int CompareTo(Score? other)
                    {
                        if (other is null)
                        {
                            return 1;
                        }

                        int byPoints = other.Points.CompareTo(Points);
                        return byPoints != 0 ? byPoints : Name.CompareTo(other.Name);
                    }
                }
                """,
                """
                This prints:

                ```text
                1. Ayla, 55
                2. Bram, 40
                3. Cole, 40
                ```

                Comparing `other.Points` with `Points`, the other way round from usual, puts the highest score first. When the points are level, byPoints is 0, so the names decide, A to Z. Breaking the tie inside CompareTo means Bram and Cole always come out in the same order.

                **Try this:** give Cole 60 points, and see him move to the top.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] towns = ["Millbrook", "Ashford", "Emberfall"];
                Console.WriteLine(Highest(towns));

                T Highest<T>(T[] items) where T : IComparable<T>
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
                "What does this print?",
                ["Millbrook", "Ashford", "Emberfall", "Error CS0311: strings can't be compared"],
                0,
                "string implements IComparable<string>, comparing in alphabetical order. Millbrook comes last, so it's the highest."),
            new PredictQuestion(
                """
                Console.WriteLine(5.CompareTo(9) < 0);
                Console.WriteLine(9.CompareTo(9));
                """,
                "What does this print?",
                ["True, then 0", "False, then 0", "True, then 9", "-4, then 0"],
                0,
                "5 comes before 9, so 5.CompareTo(9) is negative, and < 0 is True. Two equal values compare as 0."),
            new PredictQuestion(
                """
                Quest[] board = [new Quest("Rats", 40), new Quest("Wolves", 120)];
                Array.Sort(board);
                Console.WriteLine(board[0].Title);

                class Quest(string title, int xp)
                {
                    public string Title { get; } = title;
                    public int Xp { get; } = xp;
                }
                """,
                "What happens?",
                ["It compiles, then stops with an InvalidOperationException: Quest can't be compared", "It prints Rats", "It prints Wolves", "Error CS0311"],
                0,
                "Array.Sort takes any array, so it compiles. But when it runs, it finds no IComparable<Quest> to say which quest comes first."),
            new PredictQuestion(
                """
                Hero[] party = [new Hero("Ayla", 7), new Hero("Bram", 3)];
                Hero best = Highest(party);

                T Highest<T>(T[] items) where T : IComparable<T> => items[0];

                class Hero(string name, int level)
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;
                }
                """,
                "What happens?",
                ["Error CS0311: Hero doesn't implement IComparable<Hero>", "best is Ayla", "best is Bram", "It compiles, then crashes"],
                0,
                "Unlike Array.Sort, your generic method has a constraint, so the compiler checks it: Hero never promised to be comparable."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Promise it can compare",
                Prompt = """
                    This won't run: Sharpen reports **CS1061**, 'T' does not contain a definition for 'CompareTo'. Add a constraint to Lowest, so every T can be compared with another T. Then it prints:

                    ```text
                    2
                    Ayla
                    ```
                    """,
                StarterCode = """
                    int[] rolls = [4, 6, 2];
                    string[] names = ["Cole", "Ayla", "Bram"];

                    Console.WriteLine(Lowest(rolls));
                    Console.WriteLine(Lowest(names));

                    T Lowest<T>(T[] items)
                    {
                        T lowest = items[0];
                        foreach (T item in items)
                        {
                            if (item.CompareTo(lowest) < 0)
                            {
                                lowest = item;
                            }
                        }

                        return lowest;
                    }
                    """,
                ExpectedOutput = "2\nAyla",
                MustContain = ["where T : IComparable<T>"],
                Hint = "CompareTo belongs to IComparable<T>. The where goes between the parameter list and the opening brace.",
                Solution = """
                    int[] rolls = [4, 6, 2];
                    string[] names = ["Cole", "Ayla", "Bram"];

                    Console.WriteLine(Lowest(rolls));
                    Console.WriteLine(Lowest(names));

                    T Lowest<T>(T[] items) where T : IComparable<T>
                    {
                        T lowest = items[0];
                        foreach (T item in items)
                        {
                            if (item.CompareTo(lowest) < 0)
                            {
                                lowest = item;
                            }
                        }

                        return lowest;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e2",
                Tier = ExerciseTier.Core,
                Title = "The quest board, in order",
                Prompt = """
                    Write a class `Quest` with a `Title` and an `Xp`, set by a primary constructor, that implements `IComparable<Quest>` so quests are ordered by XP, lowest first. Put `The drowned bell` (150 XP), `Rats in the cellar` (40) and `Wolves at the mill` (120) in an array, sort it with Array.Sort, and print each:

                    ```text
                    Rats in the cellar: 40 XP
                    Wolves at the mill: 120 XP
                    The drowned bell: 150 XP
                    ```
                    """,
                ExpectedOutput = "Rats in the cellar: 40 XP\nWolves at the mill: 120 XP\nThe drowned bell: 150 XP",
                MustContain = [": IComparable<Quest>", "CompareTo(Quest?", "Array.Sort("],
                MustNotContain = ["cellar: 40", "120 XP"],
                Hint = "public int CompareTo(Quest? other) => other is null ? 1 : Xp.CompareTo(other.Xp);",
                Solution = """
                    Quest[] board = [new Quest("The drowned bell", 150), new Quest("Rats in the cellar", 40), new Quest("Wolves at the mill", 120)];
                    Array.Sort(board);

                    foreach (Quest quest in board)
                    {
                        Console.WriteLine($"{quest.Title}: {quest.Xp} XP");
                    }

                    class Quest(string title, int xp) : IComparable<Quest>
                    {
                        public string Title { get; } = title;
                        public int Xp { get; } = xp;

                        public int CompareTo(Quest? other) => other is null ? 1 : Xp.CompareTo(other.Xp);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e3",
                Tier = ExerciseTier.Core,
                Title = "The cheapest and the first",
                Prompt = """
                    Write a generic method `Lowest` that finds the lowest item in any array whose type implements `IComparable<T>`. Use it on the prices `2.5`, `4.75` and `1.25`, and on the towns `Millbrook`, `Ashford` and `Emberfall`:

                    ```text
                    1.25
                    Ashford
                    ```
                    """,
                ExpectedOutput = "1.25\nAshford",
                MustContain = ["Lowest<T>", "where T : IComparable<T>", "CompareTo("],
                MustNotContain = ["(1.25)", "\"Ashford\")"],
                Hint = "Keep the lowest so far in a T variable. An item comes before it when item.CompareTo(lowest) < 0.",
                Solution = """
                    double[] prices = [2.5, 4.75, 1.25];
                    string[] towns = ["Millbrook", "Ashford", "Emberfall"];

                    Console.WriteLine(Lowest(prices));
                    Console.WriteLine(Lowest(towns));

                    T Lowest<T>(T[] items) where T : IComparable<T>
                    {
                        T lowest = items[0];
                        foreach (T item in items)
                        {
                            if (item.CompareTo(lowest) < 0)
                            {
                                lowest = item;
                            }
                        }

                        return lowest;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e4",
                Tier = ExerciseTier.Core,
                Title = "The strongest hero",
                Prompt = """
                    Write a class `Hero` with a `Name` and a `Level` that implements `IComparable<Hero>`, ordered by level, and a generic method `Highest` constrained to `IComparable<T>`. Use Highest on the rolls `4`, `6` and `2`, then on the party `Ayla` (level 7), `Bram` (3) and `Cole` (5):

                    ```text
                    Highest roll: 6
                    Strongest: Ayla, level 7
                    ```
                    """,
                ExpectedOutput = "Highest roll: 6\nStrongest: Ayla, level 7",
                MustContain = ["Highest<T>", "where T : IComparable<T>", ": IComparable<Hero>"],
                MustNotContain = ["roll: 6", "Strongest: Ayla"],
                Hint = "Highest(party) hands back a Hero, because T is Hero, so you can read its Name and Level straight away.",
                Solution = """
                    int[] rolls = [4, 6, 2];
                    Hero[] party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];

                    Hero strongest = Highest(party);
                    Console.WriteLine($"Highest roll: {Highest(rolls)}");
                    Console.WriteLine($"Strongest: {strongest.Name}, level {strongest.Level}");

                    T Highest<T>(T[] items) where T : IComparable<T>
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

                    class Hero(string name, int level) : IComparable<Hero>
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public int CompareTo(Hero? other) => other is null ? 1 : Level.CompareTo(other.Level);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the highest of anything",
                Prompt = """
                    Without looking back, write a generic method `Highest` that finds the highest item in any array whose type can be compared with itself. Use it on the rolls `3`, `8` and `5`, the prices `2.5`, `4.75` and `1.25`, and the towns `Millbrook`, `Ashford` and `Emberfall`:

                    ```text
                    8
                    4.75
                    Millbrook
                    ```
                    """,
                ExpectedOutput = "8\n4.75\nMillbrook",
                MustContain = ["Highest<T>", "where T : IComparable<T>", "CompareTo("],
                MustNotContain = ["(8)", "(4.75)"],
                Hint = "The constraint fills IComparable's blank with T itself. Inside, item comes after best when item.CompareTo(best) > 0.",
                Solution = """
                    int[] rolls = [3, 8, 5];
                    double[] prices = [2.5, 4.75, 1.25];
                    string[] towns = ["Millbrook", "Ashford", "Emberfall"];

                    Console.WriteLine(Highest(rolls));
                    Console.WriteLine(Highest(prices));
                    Console.WriteLine(Highest(towns));

                    T Highest<T>(T[] items) where T : IComparable<T>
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
                Id = "2.13.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Gems that can be compared",
                Prompt = """
                    This won't run: Sharpen reports **CS0311**: The type 'Gem' cannot be used as type parameter 'T' in the generic type or method 'Highest<T>(T[])'. There is no implicit reference conversion from 'Gem' to 'System.IComparable<Gem>'. Don't change Highest: make Gem keep the promise, comparing gems by Value. Then it prints:

                    ```text
                    Most valuable: Ember opal, 65 gold
                    ```
                    """,
                StarterCode = """
                    Gem[] gems = [new Gem("Moonstone", 40), new Gem("Ember opal", 65), new Gem("Jet", 15)];
                    Gem prize = Highest(gems);
                    Console.WriteLine($"Most valuable: {prize.Name}, {prize.Value} gold");

                    T Highest<T>(T[] items) where T : IComparable<T>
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

                    class Gem(string name, int value)
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;
                    }
                    """,
                ExpectedOutput = "Most valuable: Ember opal, 65 gold",
                MustContain = [": IComparable<Gem>", "CompareTo(Gem?"],
                MustNotContain = ["Ember opal, 65 gold"],
                Hint = "Add : IComparable<Gem> to the class line, and a CompareTo(Gem? other) that compares Value with other.Value.",
                Solution = """
                    Gem[] gems = [new Gem("Moonstone", 40), new Gem("Ember opal", 65), new Gem("Jet", 15)];
                    Gem prize = Highest(gems);
                    Console.WriteLine($"Most valuable: {prize.Name}, {prize.Value} gold");

                    T Highest<T>(T[] items) where T : IComparable<T>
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

                    class Gem(string name, int value) : IComparable<Gem>
                    {
                        public string Name { get; } = name;
                        public int Value { get; } = value;

                        public int CompareTo(Gem? other) => other is null ? 1 : Value.CompareTo(other.Value);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The archery contest",
                Prompt = """
                    Write a class `Score` with a `Name` and `Points` that implements `IComparable<Score>`, so that sorting puts the most points first and, when points are level, orders by name from A to Z. Sort these scores with Array.Sort and print them numbered: `Bram` 40, `Ayla` 55, `Dara` 70, `Cole` 40.

                    ```text
                    1. Dara, 70
                    2. Ayla, 55
                    3. Bram, 40
                    4. Cole, 40
                    ```
                    """,
                ExpectedOutput = "1. Dara, 70\n2. Ayla, 55\n3. Bram, 40\n4. Cole, 40",
                MustContain = [": IComparable<Score>", "Array.Sort("],
                MustNotContain = ["1. Dara", "Dara, 70"],
                Hint = "Compare other.Points with Points to put the highest first. If that gives 0, hand back Name.CompareTo(other.Name) instead.",
                Solution = """
                    Score[] contest = [new Score("Bram", 40), new Score("Ayla", 55), new Score("Dara", 70), new Score("Cole", 40)];
                    Array.Sort(contest);

                    for (int i = 0; i < contest.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {contest[i].Name}, {contest[i].Points}");
                    }

                    class Score(string name, int points) : IComparable<Score>
                    {
                        public string Name { get; } = name;
                        public int Points { get; } = points;

                        public int CompareTo(Score? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byPoints = other.Points.CompareTo(Points);
                            return byPoints != 0 ? byPoints : Name.CompareTo(other.Name);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Initiative",
                Prompt = """
                    At the start of a fight, everyone rolls for initiative, and the highest roll acts first. Write a class `Combatant` with a `Name` and an `Initiative` that implements `IComparable<Combatant>`: the highest initiative first and, on a tie, by name from A to Z.

                    The fighters are `Ayla`, `Grey wolf`, `Bram` and `Old wolf`, in that order. For each, print `Initiative for <name>?` and read the roll. Then sort them with Array.Sort and print the turn order. If the player types `14`, `17`, `9` and `9`, it prints:

                    ```text
                    Initiative for Ayla?
                    Initiative for Grey wolf?
                    Initiative for Bram?
                    Initiative for Old wolf?
                    Turn order:
                    1. Grey wolf (17)
                    2. Ayla (14)
                    3. Bram (9)
                    4. Old wolf (9)
                    ```
                    """,
                ExpectedOutput = "Initiative for Ayla?\nInitiative for Grey wolf?\nInitiative for Bram?\nInitiative for Old wolf?\nTurn order:\n1. Grey wolf (17)\n2. Ayla (14)\n3. Bram (9)\n4. Old wolf (9)",
                Input = ["14", "17", "9", "9"],
                MustContain = [": IComparable<Combatant>", "Array.Sort(", "Console.ReadLine()"],
                MustNotContain = ["1. Grey wolf", "Grey wolf (17)"],
                Hint = "Keep the names in a string array, and fill a Combatant array of the same length in a for loop that asks for each roll. CompareTo is the archery contest's, with Initiative in place of Points.",
                Solution = """
                    string[] names = ["Ayla", "Grey wolf", "Bram", "Old wolf"];
                    Combatant[] fight = new Combatant[names.Length];

                    for (int i = 0; i < names.Length; i++)
                    {
                        Console.WriteLine($"Initiative for {names[i]}?");
                        int roll = int.Parse(Console.ReadLine() ?? "0");
                        fight[i] = new Combatant(names[i], roll);
                    }

                    Array.Sort(fight);

                    Console.WriteLine("Turn order:");
                    for (int i = 0; i < fight.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {fight[i].Name} ({fight[i].Initiative})");
                    }

                    class Combatant(string name, int initiative) : IComparable<Combatant>
                    {
                        public string Name { get; } = name;
                        public int Initiative { get; } = initiative;

                        public int CompareTo(Combatant? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byRoll = other.Initiative.CompareTo(Initiative);
                            return byRoll != 0 ? byRoll : Name.CompareTo(other.Name);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.8.d1",
                Prompt = """
                    This compiles, but when it runs it stops with an InvalidOperationException: Failed to compare two elements in the array. Array.Sort has no way to tell which quest comes first. Make Quest implement IComparable<Quest>, ordered by XP, lowest first, so it prints:

                    ```text
                    Rats: 40 XP
                    Wolves: 120 XP
                    ```
                    """,
                BrokenCode = """
                    Quest[] board = [new Quest("Wolves", 120), new Quest("Rats", 40)];
                    Array.Sort(board);

                    foreach (Quest quest in board)
                    {
                        Console.WriteLine($"{quest.Title}: {quest.Xp} XP");
                    }

                    class Quest(string title, int xp)
                    {
                        public string Title { get; } = title;
                        public int Xp { get; } = xp;
                    }
                    """,
                ExpectedOutput = "Rats: 40 XP\nWolves: 120 XP",
                Hint = "Array.Sort looks for IComparable<Quest>. Promise it on the class line, and keep the promise with a CompareTo(Quest? other).",
                Solution = """
                    Quest[] board = [new Quest("Wolves", 120), new Quest("Rats", 40)];
                    Array.Sort(board);

                    foreach (Quest quest in board)
                    {
                        Console.WriteLine($"{quest.Title}: {quest.Xp} XP");
                    }

                    class Quest(string title, int xp) : IComparable<Quest>
                    {
                        public string Title { get; } = title;
                        public int Xp { get; } = xp;

                        public int CompareTo(Quest? other) => other is null ? 1 : Xp.CompareTo(other.Xp);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.8.d2",
                Prompt = """
                    The muster roll should list the heroes from the lowest level up, but it comes out highest first. Fix CompareTo, so it prints:

                    ```text
                    Bram, level 3
                    Cole, level 5
                    Ayla, level 7
                    ```
                    """,
                BrokenCode = """
                    Hero[] party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                    Array.Sort(party);

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    class Hero(string name, int level) : IComparable<Hero>
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public int CompareTo(Hero? other) => other is null ? 1 : other.Level.CompareTo(Level);
                    }
                    """,
                ExpectedOutput = "Bram, level 3\nCole, level 5\nAyla, level 7",
                Hint = "CompareTo should be negative when this hero comes first. Which level should be compared with which?",
                Solution = """
                    Hero[] party = [new Hero("Ayla", 7), new Hero("Bram", 3), new Hero("Cole", 5)];
                    Array.Sort(party);

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    class Hero(string name, int level) : IComparable<Hero>
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;

                        public int CompareTo(Hero? other) => other is null ? 1 : Level.CompareTo(other.Level);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does IComparable<T> promise?",
                null,
                ["A CompareTo method that says whether this comes before, level with, or after another T", "That T can be printed", "That two Ts are the same object", "That T can be stored in an array"],
                0,
                "IComparable<T> is .NET's promise that one T can be compared with another, through CompareTo."),
            new QuizQuestion(
                "a.CompareTo(b) hands back a negative number. What does that mean?",
                null,
                ["a comes before b", "a comes after b", "a and b are level", "a is less than 0"],
                0,
                "Negative means this one comes first, zero means level, and positive means this one comes after."),
            new QuizQuestion(
                "Why is the parameter Hero? in public int CompareTo(Hero? other)?",
                null,
                ["Because .NET's IComparable<T> says the other might be null, so your method should accept it", "Because heroes are always null", "To make the method optional", "Because ? means the method can fail"],
                0,
                "The interface is declared with a nullable parameter. Matching it keeps the compiler happy, and a null other comes first, so you return 1."),
            new QuizQuestion(
                "Which constraint lets a generic method call CompareTo on its Ts?",
                null,
                ["where T : IComparable<T>", "where T : class", "where T : new()", "where T : Array"],
                0,
                "The constraint promises that every T has a CompareTo that takes another T."),
            new QuizQuestion(
                "What happens when Array.Sort is given objects whose class doesn't implement IComparable<T>?",
                null,
                ["It compiles, then stops with an InvalidOperationException", "It won't compile: CS0311", "It leaves the array as it is", "It sorts them by name"],
                0,
                "Array.Sort takes any array, so the compiler doesn't check. The problem only shows up when it runs and finds no way to compare."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.8.c1", "What does CompareTo hand back?", "A negative number if this comes first, zero if they're level, a positive number if this comes after. Check the sign, not the number."),
            new RecapCard("2.13.8.c2", "How do you let Array.Sort sort your own objects?", "Implement IComparable<T> with your own type as T, as in class Hero : IComparable<Hero>, and write CompareTo."),
            new RecapCard("2.13.8.c3", "How does a generic method ask for things it can compare?", "With the constraint where T : IComparable<T>. Then it can call CompareTo on any T."),
            new RecapCard("2.13.8.c4", "What should CompareTo(Hero? other) do when other is null?", "Hand back a positive number, such as 1: by .NET's rule, everything comes after null."),
        ],
    };

    private static LessonContent DefaultOfT() => new()
    {
        LessonId = "2.13.9",
        Concept = """
            Generic code sometimes needs a value of type T before it has a real one: a slot that starts empty, an answer for "nothing found". It can't write 0, or null, or "", because it doesn't know what T is. `default(T)` is the answer: it gives the **default value** (lesson 2.1.4) of whatever T is. That's 0 for numbers, false for bool, null for reference types such as strings and classes, and for a struct, the struct with every field at its own default.

            **Why you'd want it.** The hero looks through a pack for the first wolf still standing, but they might all be down. A generic method must still hand back something of type T, and default(T) is the something that means "nothing".

            Think of factory settings. Every device has them, and they're different for each, a clock at midnight, a lamp switched off, but they always mean "nothing chosen yet".

            **Every type's default:**

            ```
            Console.WriteLine(Describe<int>());
            Console.WriteLine(Describe<bool>());
            Console.WriteLine(Describe<double>());
            Console.WriteLine(Describe<string>());

            string Describe<T>() => default(T) is null ? "null" : $"{default(T)}";
            ```

            ```text
            0
            False
            0
            null
            ```

            **Piece by piece:**

            - `default(T)` gives T's default value. In `Describe<int>()` that's 0; in `Describe<string>()` it's null.
            - `default(T) is null` checks for null, which only a reference type's default can be. For int, bool and double it's false, so their default goes into the text.
            - Each call names its type argument, because Describe has no parameters for C# to work it out from (lesson 2.13.2).

            **The short form.** When C# already knows the type, `default` on its own means the same: in a method that returns T?, `return default;` hands back T's default.

            **Nothing found.** A method that might find nothing can hand back default. Its return type is written `T?`, saying the answer may be the default:

            ```
            T? FirstStanding<T>(T[] monsters) where T : Monster
            {
                foreach (T monster in monsters)
                {
                    if (monster.Health > 0)
                    {
                        return monster;
                    }
                }

                return default;
            }
            ```

            With `where T : Monster`, T is always a class, so T? is a nullable reference (lesson 2.5.6), and default is null: the same "nothing" as in unit 2.5. A caller writes `Wolf? standing = FirstStanding(pack);` and checks for null.

            **The trap: default isn't always null.** For a value type, default is a real-looking value. And when T has no constraint, T? can't add null to a value type: for an int, T? is just int, and its default is 0. So a method that hands back default for "nothing found" can't tell an empty array of rolls from a roll of 0. When T might be a value type, answer with a bool, and hand the value back through an out parameter, the shape of int.TryParse (lesson 1.4.8):

            ```
            bool TryLast<T>(T[] items, out T? last)
            {
                if (items.Length == 0)
                {
                    last = default;
                    return false;
                }

                last = items[^1];
                return true;
            }
            ```

            **The rules:**

            1. `default(T)` is T's default value: 0, false, null, or a struct of defaults.
            2. Write `default` alone when C# already knows the type.
            3. Declare a variable or return value that may hold the default as T?.
            4. For a reference type, default is null. For a value type, it's a real value, so don't let it mean "nothing" when T could be a number.
            5. To say "nothing" for any T, hand back a bool and the value through an out parameter.

            **Common mistakes:**

            - `return null;` in a generic method: **CS0403**, Cannot convert null to type parameter 'T' because it could be a non-nullable value type. Consider using 'default(T)' instead.
            - Treating 0 or false as "nothing found" when T could be a number or a bool.
            - Keeping default in a plain T variable: the compiler warns that it might be null. Declare it T? instead.
            """,
        UnderTheHood = """
            **Where defaults come from.** A new array, a field with no starting value and default(T) all start the same way: memory filled with zeros. Zero bytes are 0 for a number, false for a bool, null for a reference, and for a struct, every field zeroed at once. That's why default never runs any code, not even a constructor.

            **What T? means.** For a reference type, T? is the nullable reference type of lesson 2.5.6. For a value type, T? on a type parameter with no constraint means T itself, not the int? of lesson 2.5.5, because C# can't add null to a type it knows nothing about. A constraint changes that: with `where T : class`, T? is a nullable reference, and with `where T : struct`, it's a nullable value type that really can hold null.

            **The Try shape is everywhere in .NET.** int.TryParse, from lesson 1.4.8, is exactly this: a bool for "did it work", and the value through out. Unit 3.2's dictionaries look things up the same way.
            """,
        Examples =
        [
            new WorkedExample(
                "Every type's default",
                """
                Console.WriteLine(Describe<int>());
                Console.WriteLine(Describe<bool>());
                Console.WriteLine(Describe<string>());
                Console.WriteLine(Describe<Coord>());
                Console.WriteLine(Describe<Rarity>());

                string Describe<T>() => default(T) is null ? "null" : $"{default(T)}";

                record struct Coord(int X, int Y);

                enum Rarity
                {
                    Common,
                    Uncommon,
                    Rare,
                }
                """,
                """
                This prints:

                ```text
                0
                False
                null
                Coord { X = 0, Y = 0 }
                Common
                ```

                int's default is 0 and bool's is false. string is a reference type, so its default is null. Coord is a struct, so its default is a Coord with both fields at 0. An enum's default is the value whose number is 0 (lesson 1.16.3), here Common.

                **Try this:** add `class Hero { }` and call `Describe<Hero>()`. A class is a reference type, so it prints null.
                """),
            new WorkedExample(
                "Nothing found, as null",
                """
                Wolf[] pack = [new Wolf("Grey wolf", 0), new Wolf("Old wolf", 25)];
                Wolf[] fallen = [new Wolf("Cub", 0)];

                Wolf? standing = FirstStanding(pack);
                Wolf? none = FirstStanding(fallen);

                Console.WriteLine(standing?.Name ?? "None left");
                Console.WriteLine(none?.Name ?? "None left");

                T? FirstStanding<T>(T[] monsters) where T : Monster
                {
                    foreach (T monster in monsters)
                    {
                        if (monster.Health > 0)
                        {
                            return monster;
                        }
                    }

                    return default;
                }

                abstract class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }

                class Wolf(string name, int health) : Monster(name, health)
                {
                }
                """,
                """
                This prints `Old wolf` and then `None left`.

                The constraint makes T a class, so T? is a nullable Wolf and `return default;` hands back null when no wolf is standing. The caller holds the answer in a `Wolf?` and uses ?. and ?? from lesson 2.5.7, exactly as for any reference that might be null.

                **Try this:** change the last line of FirstStanding to `return null;`. With the constraint, that works too, because a Monster can always be null. Without the constraint, `return null;` would be CS0403, and `monster.Health` would stop compiling too.
                """),
            new WorkedExample(
                "When 0 is a real answer",
                """
                int[] noRolls = [];
                int[] rolls = [5, 0];

                if (TryLast(noRolls, out int first))
                {
                    Console.WriteLine($"Last roll: {first}");
                }
                else
                {
                    Console.WriteLine("No rolls yet.");
                }

                if (TryLast(rolls, out int second))
                {
                    Console.WriteLine($"Last roll: {second}");
                }

                bool TryLast<T>(T[] items, out T? last)
                {
                    if (items.Length == 0)
                    {
                        last = default;
                        return false;
                    }

                    last = items[^1];
                    return true;
                }
                """,
                """
                This prints `No rolls yet.` and then `Last roll: 0`.

                Both calls give back 0 through the out parameter, but the bool tells them apart: false for the empty array, true for a real roll of 0. For an int, T? is just int, so `out int` fits the out parameter.

                **Try this:** call it on `string[] log = ["You make camp."];` with `out string? line`, and print the line. For a string, T? is string?, so the variable must be one too.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Console.WriteLine(Describe<bool>());
                Console.WriteLine(Describe<string>());

                string Describe<T>() => default(T) is null ? "null" : $"{default(T)}";
                """,
                "What does this print?",
                ["False, then null", "null, then null", "False, then an empty line", "0, then null"],
                0,
                "bool is a value type whose default is false. string is a reference type, so its default is null."),
            new PredictQuestion(
                """
                string[] log = [];
                Console.WriteLine(LastOrNothing(log) ?? "(no lines)");

                T? LastOrNothing<T>(T[] items)
                {
                    if (items.Length == 0)
                    {
                        return null;
                    }

                    return items[^1];
                }
                """,
                "What happens?",
                ["Error CS0403: T might be a value type, so it can't be null", "It prints (no lines)", "It prints an empty line", "It crashes when it runs"],
                0,
                "The method is compiled for every T, including int, which can't be null. The compiler suggests default(T) instead."),
            new PredictQuestion(
                """
                int[] rolls = [];
                Console.WriteLine(LastOrDefault(rolls));

                T? LastOrDefault<T>(T[] items) => items.Length > 0 ? items[^1] : default;
                """,
                "What does this print?",
                ["0", "Nothing: an empty line", "null", "It crashes: the array is empty"],
                0,
                "For an int, T? is just int, and its default is 0. That's the trap: an empty array looks just like a roll of 0."),
            new PredictQuestion(
                """
                Coord start = Blank<Coord>();
                Console.WriteLine(start);

                T? Blank<T>() => default;

                record struct Coord(int X, int Y);
                """,
                "What does this print?",
                ["Coord { X = 0, Y = 0 }", "null", "Coord", "Error CS0403"],
                0,
                "Coord is a struct, so its default is a Coord with every field at its default, 0. A record struct prints its fields."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Back to factory settings",
                Prompt = """
                    Reset should put a cell back to its type's default value, but it's empty. Fill it in, so the program prints:

                    ```text
                    0
                    (blank)
                    ```
                    """,
                StarterCode = """
                    var torch = new Cell<int>(30);
                    var sign = new Cell<string>("North door");

                    torch.Reset();
                    sign.Reset();

                    Console.WriteLine(torch.Value);
                    Console.WriteLine(sign.Value ?? "(blank)");

                    class Cell<T>(T start)
                    {
                        public T? Value { get; private set; } = start;

                        public void Reset()
                        {
                            // Set Value back to T's default value here.
                        }
                    }
                    """,
                ExpectedOutput = "0\n(blank)",
                MustContain = ["Value = default"],
                Hint = "C# knows Value's type, so default on its own is enough.",
                Solution = """
                    var torch = new Cell<int>(30);
                    var sign = new Cell<string>("North door");

                    torch.Reset();
                    sign.Reset();

                    Console.WriteLine(torch.Value);
                    Console.WriteLine(sign.Value ?? "(blank)");

                    class Cell<T>(T start)
                    {
                        public T? Value { get; private set; } = start;

                        public void Reset()
                        {
                            Value = default;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e2",
                Tier = ExerciseTier.Core,
                Title = "What does nothing look like?",
                Prompt = """
                    Write a generic method `Describe<T>` that takes no parameters and hands back T's default value as text, or `null` if the default is null. Call it for int, bool, string and decimal:

                    ```text
                    0
                    False
                    null
                    0
                    ```
                    """,
                ExpectedOutput = "0\nFalse\nnull\n0",
                MustContain = ["Describe<T>", "default(T)", "Describe<decimal>()"],
                MustNotContain = ["\"False\"", "\"0\""],
                Hint = "default(T) is null ? \"null\" : $\"{default(T)}\". Each call names its type argument, because there's nothing to work it out from.",
                Solution = """
                    Console.WriteLine(Describe<int>());
                    Console.WriteLine(Describe<bool>());
                    Console.WriteLine(Describe<string>());
                    Console.WriteLine(Describe<decimal>());

                    string Describe<T>() => default(T) is null ? "null" : $"{default(T)}";
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e3",
                Tier = ExerciseTier.Core,
                Title = "Still standing?",
                Prompt = """
                    Write an abstract class `Monster` with a `Name` and a `Health`, a class `Goblin` derived from it, and a generic method `FirstStanding`, for any kind of monster, that hands back the first one with more than 0 health, or default if they're all down. Try it on a band where `Snag` is down (0) and `Grub` is standing (15), then on a band where `Nix` and `Mog` are both down:

                    ```text
                    First standing: Grub
                    First standing: none
                    ```
                    """,
                ExpectedOutput = "First standing: Grub\nFirst standing: none",
                MustContain = ["T? FirstStanding<T>", "where T : Monster", "return default;"],
                MustNotContain = ["standing: Grub", "standing: none"],
                Hint = "Keep the answers in Goblin? variables, and print each with ?. and ??: answer?.Name ?? \"none\".",
                Solution = """
                    Goblin[] band = [new Goblin("Snag", 0), new Goblin("Grub", 15)];
                    Goblin[] beaten = [new Goblin("Nix", 0), new Goblin("Mog", 0)];

                    Goblin? first = FirstStanding(band);
                    Goblin? second = FirstStanding(beaten);

                    Console.WriteLine($"First standing: {first?.Name ?? "none"}");
                    Console.WriteLine($"First standing: {second?.Name ?? "none"}");

                    T? FirstStanding<T>(T[] monsters) where T : Monster
                    {
                        foreach (T monster in monsters)
                        {
                            if (monster.Health > 0)
                            {
                                return monster;
                            }
                        }

                        return default;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Goblin(string name, int health) : Monster(name, health)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e4",
                Tier = ExerciseTier.Core,
                Title = "An empty slot",
                Prompt = """
                    Write a generic class `Slot<T>` that starts empty. It has an `Item` of type T?, which starts as the default, and a bool `IsEmpty`, which starts true; only the slot can change either. `Fill` stores an item and marks the slot as no longer empty. `Show` takes a label and prints `label: empty` or `label: item`.

                    Make a `Slot<string>` for a ring and a `Slot<int>` for a wand's charges. Show both, fill the ring with `Ember ring` and the charges with `0`, and show both again. The charges slot holds a real 0, so it isn't empty:

                    ```text
                    Ring: empty
                    Charges: empty
                    Ring: Ember ring
                    Charges: 0
                    ```
                    """,
                ExpectedOutput = "Ring: empty\nCharges: empty\nRing: Ember ring\nCharges: 0",
                MustContain = ["class Slot<T>", "T? Item", "IsEmpty"],
                MustNotContain = ["Item is null", "Item == null", "Item == 0"],
                Hint = "public T? Item { get; private set; } needs no starting value: it starts as the default. IsEmpty needs = true. Show can use ?: to pick between the two lines.",
                Solution = """
                    var ring = new Slot<string>();
                    var charges = new Slot<int>();

                    ring.Show("Ring");
                    charges.Show("Charges");

                    ring.Fill("Ember ring");
                    charges.Fill(0);

                    ring.Show("Ring");
                    charges.Show("Charges");

                    class Slot<T>
                    {
                        public T? Item { get; private set; }
                        public bool IsEmpty { get; private set; } = true;

                        public void Fill(T item)
                        {
                            Item = item;
                            IsEmpty = false;
                        }

                        public void Show(string label) => Console.WriteLine(IsEmpty ? $"{label}: empty" : $"{label}: {Item}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: TryLast",
                Prompt = """
                    Without looking back, write a generic method `TryLast` that hands back true and the last item of an array through an out parameter, or false and the default if the array is empty. Use it on an empty array of rolls, on the rolls `3` and `0`, and on a log holding `You make camp.`:

                    ```text
                    No rolls yet.
                    Last roll: 0
                    Latest: You make camp.
                    ```
                    """,
                ExpectedOutput = "No rolls yet.\nLast roll: 0\nLatest: You make camp.",
                MustContain = ["TryLast<T>", "out T?"],
                MustNotContain = ["Last roll: 0", "Latest: You"],
                Hint = "bool TryLast<T>(T[] items, out T? last). An out parameter must be given a value on every path, so set it to default before returning false. For the log, the out variable is a string?.",
                Solution = """
                    int[] noRolls = [];
                    int[] rolls = [3, 0];
                    string[] log = ["You make camp."];

                    if (TryLast(noRolls, out int none))
                    {
                        Console.WriteLine($"Last roll: {none}");
                    }
                    else
                    {
                        Console.WriteLine("No rolls yet.");
                    }

                    if (TryLast(rolls, out int roll))
                    {
                        Console.WriteLine($"Last roll: {roll}");
                    }

                    if (TryLast(log, out string? line))
                    {
                        Console.WriteLine($"Latest: {line}");
                    }

                    bool TryLast<T>(T[] items, out T? last)
                    {
                        if (items.Length == 0)
                        {
                            last = default;
                            return false;
                        }

                        last = items[^1];
                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A miss is still a hit",
                Prompt = """
                    The combat log treats 0 as "no attacks yet", but a miss deals 0 damage too, so after a hit of 12 and a miss, it wrongly says there have been no attacks. Replace LastOrDefault with a generic `TryLast` that hands back a bool and the value through an out parameter, and use it in Report, so the program prints:

                    ```text
                    No attacks yet.
                    Last hit: 0
                    ```
                    """,
                StarterCode = """
                    int[] earlyHits = [];
                    int[] lateHits = [12, 0];

                    Report(earlyHits);
                    Report(lateHits);

                    void Report(int[] hits)
                    {
                        int last = LastOrDefault(hits);
                        Console.WriteLine(last == 0 ? "No attacks yet." : $"Last hit: {last}");
                    }

                    T? LastOrDefault<T>(T[] items) => items.Length > 0 ? items[^1] : default;
                    """,
                ExpectedOutput = "No attacks yet.\nLast hit: 0",
                MustContain = ["TryLast<T>", "TryLast(hits"],
                MustNotContain = ["last == 0", "LastOrDefault"],
                Hint = "For an int, default is 0, the same as a miss. Let the bool answer \"was there anything?\", and use the value only when it's true.",
                Solution = """
                    int[] earlyHits = [];
                    int[] lateHits = [12, 0];

                    Report(earlyHits);
                    Report(lateHits);

                    void Report(int[] hits)
                    {
                        if (TryLast(hits, out int last))
                        {
                            Console.WriteLine($"Last hit: {last}");
                        }
                        else
                        {
                            Console.WriteLine("No attacks yet.");
                        }
                    }

                    bool TryLast<T>(T[] items, out T? last)
                    {
                        if (items.Length == 0)
                        {
                            last = default;
                            return false;
                        }

                        last = items[^1];
                        return true;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Your own types' defaults",
                Prompt = """
                    Write the generic method `Describe<T>` from the lesson, and use it on three types of your own: a record struct `Coord` with ints `X` and `Y`, a class `Hero` with a string property `Name` that starts as `""`, and an enum `Rarity` with the values `Common`, `Uncommon` and `Rare`:

                    ```text
                    Coord { X = 0, Y = 0 }
                    null
                    Common
                    ```
                    """,
                ExpectedOutput = "Coord { X = 0, Y = 0 }\nnull\nCommon",
                MustContain = ["Describe<Coord>()", "Describe<Hero>()", "Describe<Rarity>()", "default(T)"],
                MustNotContain = ["\"Common\"", "X = 0"],
                Hint = "A struct's default has every field at its default; a class's default is null; an enum's default is its value numbered 0.",
                Solution = """
                    Console.WriteLine(Describe<Coord>());
                    Console.WriteLine(Describe<Hero>());
                    Console.WriteLine(Describe<Rarity>());

                    string Describe<T>() => default(T) is null ? "null" : $"{default(T)}";

                    record struct Coord(int X, int Y);

                    class Hero
                    {
                        public string Name { get; set; } = "";
                    }

                    enum Rarity
                    {
                        Common,
                        Uncommon,
                        Rare,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Rummaging in the pack",
                Prompt = """
                    The player asks for things by name, and the game looks on the belt and in the satchel. Write an interface `INamed` with a string property `Name`, and two positional records that implement it: `Potion` with a `Name` and a `Heal`, and `Scroll` with a `Name` and `Charges`.

                    Write one generic method, `FindByName`, that looks through an array of any named things and hands back the first whose name matches, ignoring case (lesson 1.9.7), or default if none does. Constrain T to `class` as well as `INamed`, so that default is null for every T.

                    The belt holds `Minor tonic` (heals 15) and `Moss salve` (heals 25); the satchel holds `Light` (3 charges) and `Frost` (2 charges). Keep printing `Look for?` and searching both until there's no more input, then print `You pack up and move on.`. If the player types `moss salve`, `Frost` and `rope`, it prints:

                    ```text
                    Look for?
                    On your belt: Moss salve, heals 25
                    Look for?
                    In your satchel: Frost, 2 charges
                    Look for?
                    You don't have rope.
                    Look for?
                    You pack up and move on.
                    ```
                    """,
                ExpectedOutput = "Look for?\nOn your belt: Moss salve, heals 25\nLook for?\nIn your satchel: Frost, 2 charges\nLook for?\nYou don't have rope.\nLook for?\nYou pack up and move on.",
                Input = ["moss salve", "Frost", "rope"],
                MustContain = ["T? FindByName<T>", "where T : class, INamed", "return default;", "StringComparison.OrdinalIgnoreCase"],
                MustNotContain = ["belt: Moss", "satchel: Frost"],
                Hint = "Read with Console.ReadLine() and stop when it gives null. Call FindByName once for each array, keep the answers in Potion? and Scroll? variables, and check them with is not null.",
                Solution = """
                    Potion[] belt = [new Potion("Minor tonic", 15), new Potion("Moss salve", 25)];
                    Scroll[] satchel = [new Scroll("Light", 3), new Scroll("Frost", 2)];

                    while (true)
                    {
                        Console.WriteLine("Look for?");
                        string? wanted = Console.ReadLine();
                        if (wanted is null)
                        {
                            break;
                        }

                        Potion? potion = FindByName(belt, wanted);
                        Scroll? scroll = FindByName(satchel, wanted);

                        if (potion is not null)
                        {
                            Console.WriteLine($"On your belt: {potion.Name}, heals {potion.Heal}");
                        }
                        else if (scroll is not null)
                        {
                            Console.WriteLine($"In your satchel: {scroll.Name}, {scroll.Charges} charges");
                        }
                        else
                        {
                            Console.WriteLine($"You don't have {wanted}.");
                        }
                    }

                    Console.WriteLine("You pack up and move on.");

                    T? FindByName<T>(T[] items, string name) where T : class, INamed
                    {
                        foreach (T item in items)
                        {
                            if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
                            {
                                return item;
                            }
                        }

                        return default;
                    }

                    interface INamed
                    {
                        string Name { get; }
                    }

                    record Potion(string Name, int Heal) : INamed;

                    record Scroll(string Name, int Charges) : INamed;
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.9.d1",
                Prompt = """
                    This won't run: Sharpen reports **CS0403**, Cannot convert null to type parameter 'T' because it could be a non-nullable value type. Consider using 'default(T)' instead. Fix it so it prints:

                    ```text
                    (no lines)
                    ```
                    """,
                BrokenCode = """
                    string[] log = [];
                    Console.WriteLine(LastOrNothing(log) ?? "(no lines)");

                    T? LastOrNothing<T>(T[] items)
                    {
                        if (items.Length == 0)
                        {
                            return null;
                        }

                        return items[^1];
                    }
                    """,
                ExpectedOutput = "(no lines)",
                Hint = "T might be an int, which can't be null. The compiler's message says what to hand back instead.",
                Solution = """
                    string[] log = [];
                    Console.WriteLine(LastOrNothing(log) ?? "(no lines)");

                    T? LastOrNothing<T>(T[] items)
                    {
                        if (items.Length == 0)
                        {
                            return default;
                        }

                        return items[^1];
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.9.d2",
                Prompt = """
                    A wand's charges slot should say `empty` until it's filled, but it says `0` instead: IsEmpty checks whether Item is null, and an int is never null. Give the slot a bool of its own that Fill changes, so it prints:

                    ```text
                    Charges: empty
                    Charges: 5
                    ```
                    """,
                BrokenCode = """
                    var charges = new Slot<int>();
                    charges.Show("Charges");
                    charges.Fill(5);
                    charges.Show("Charges");

                    class Slot<T>
                    {
                        public T? Item { get; private set; }

                        public bool IsEmpty => Item is null;

                        public void Fill(T item)
                        {
                            Item = item;
                        }

                        public void Show(string label) => Console.WriteLine(IsEmpty ? $"{label}: empty" : $"{label}: {Item}");
                    }
                    """,
                ExpectedOutput = "Charges: empty\nCharges: 5",
                Hint = "For a Slot<int>, Item starts as 0, not null, so checking for null can't tell an empty slot from a full one. Make IsEmpty an auto-property that starts true, and have Fill set it to false.",
                Solution = """
                    var charges = new Slot<int>();
                    charges.Show("Charges");
                    charges.Fill(5);
                    charges.Show("Charges");

                    class Slot<T>
                    {
                        public T? Item { get; private set; }
                        public bool IsEmpty { get; private set; } = true;

                        public void Fill(T item)
                        {
                            Item = item;
                            IsEmpty = false;
                        }

                        public void Show(string label) => Console.WriteLine(IsEmpty ? $"{label}: empty" : $"{label}: {Item}");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does default(T) give when T is int? And when T is string?",
                null,
                ["0, and null", "null, and null", "0, and an empty string", "Nothing: default only works for classes"],
                0,
                "default(T) is T's default value: 0 for numbers, false for bool, and null for reference types such as string."),
            new QuizQuestion(
                "Why is return null; an error in a generic method with no constraint?",
                null,
                ["T might be a value type such as int, which can't be null: CS0403", "Generic methods can never return null", "null must be written as default(null)", "It isn't an error"],
                0,
                "The method is compiled for every T. Use return default; instead, which is null for reference types and the right value for the rest."),
            new QuizQuestion(
                "In T? Find<T>(T[] items) with no constraint, what is T? when T is int?",
                null,
                ["int: an unconstrained T? doesn't add null to a value type", "int?, which can hold null", "object", "It won't compile"],
                0,
                "C# can't add null to a type it knows nothing about, so for value types T? is just T, and default is 0."),
            new QuizQuestion(
                "How can generic code say \"nothing found\" for any T, numbers included?",
                null,
                ["Hand back a bool, and the value through an out parameter", "Hand back 0", "Hand back null", "Hand back default and hope it isn't a real value"],
                0,
                "For value types, default is a real-looking value. A separate bool, as in int.TryParse, says whether there was anything at all."),
            new QuizQuestion(
                "What is default(Coord), where Coord is a record struct with ints X and Y?",
                null,
                ["A Coord with X and Y both 0", "null", "A Coord made by its constructor", "Error CS0403"],
                0,
                "A struct's default has every field at its own default. No constructor runs: the memory is simply zeroed."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.9.c1", "What is default(T)?", "T's default value: 0 for numbers, false for bool, null for reference types, and for a struct, every field at its default."),
            new RecapCard("2.13.9.c2", "Why can't a generic method with no constraint return null?", "T might be a value type, which can't be null: CS0403. Return default instead."),
            new RecapCard("2.13.9.c3", "Why is default a poor \"not found\" when T could be a number?", "For a value type, default is a real-looking value such as 0. Use a bool and an out parameter, as TryParse does."),
            new RecapCard("2.13.9.c4", "What does T? mean when T has no constraint?", "For a reference type, a nullable reference. For a value type, just T: an unconstrained T? doesn't add null to an int."),
        ],
    };

    private static LessonContent GenericPitfalls() => new()
    {
        LessonId = "2.13.10",
        Concept = """
            Generics remove whole kinds of bugs, but they bring a few traps of their own, and every one comes from the same fact: a generic is compiled once, for every T it could ever be. This lesson gathers the traps you'll meet first, so you can recognise each by its error and know the fix.

            Think of a porter who carries sealed boxes. He can carry anything, and that's his strength. But he can't open a box, add two boxes together, or tell whether two boxes hold the same thing just by looking: he only knows they're boxes.

            **Trap one: comparing two Ts with ==.** Inside a generic method, `item == target` is **CS0019**, Operator '==' cannot be applied to operands of type 'T' and 'T'. Not every type has ==. Ask T itself instead:

            ```
            string[] party = ["Ayla", "Bram", "Ayla"];
            int[] rolls = [4, 6, 4];

            Console.WriteLine(CountOf(party, "Ayla"));
            Console.WriteLine(CountOf(rolls, 4));

            int CountOf<T>(T[] items, T target)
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
            ```

            ```text
            2
            2
            ```

            `EqualityComparer<T>.Default` is a ready-made generic class from .NET, in System.Collections.Generic, one of the implicit usings (lesson 1.18.6). Its Equals uses T's own idea of equal: numbers compare their values, strings their text, records their data, and your own classes whether they're the same object, unless they say otherwise (unit 2.15).

            With `where T : class`, == does compile, but it can only compare references: two records with the same data, or two strings with the same text made separately, count as different.

            **Trap two: maths on T.** `a + b` is CS0019 too, because T might be a potion. If a method only makes sense for numbers, write it for int or double. .NET does have a way to do maths on any number type, generic math, which lesson 14.3.13 teaches.

            **Trap three: a crate of wolves isn't a crate of monsters.** Even though every Wolf is a Monster, `Crate<Monster> crate = new Crate<Wolf>(grey);` is **CS0029**, Cannot implicitly convert type 'Crate<Wolf>' to 'Crate<Monster>'. If it were allowed, code could put a goblin into the crate of wolves through the Monster variable. To take a crate of any kind of monster, make the method generic, with a constraint: `void Report<T>(Crate<T> crate) where T : Monster`.

            **Trap four: static fields, one per type argument.** A static field in `Crate<T>` exists once for `Crate<Wolf>` and once again for `Crate<Potion>`, not once for all crates. A count that should cover every crate belongs in a class that isn't generic.

            **Trap five: checking what T is.** `if (item is Potion)` inside a generic method is a sign the code isn't really the same for every type. Use an overload, an interface or a constraint instead.

            **The rules:**

            1. Compare Ts with `EqualityComparer<T>.Default.Equals(a, b)`, not ==.
            2. Don't do maths on T: write the method for the number type it needs.
            3. A generic of a derived type isn't a generic of its base type. Take any of them with a generic method and a constraint.
            4. Each filled-in type has its own static fields.
            5. If you need to know what T really is, a generic is the wrong tool.

            **Common mistakes:**

            - == or + on two Ts: **CS0019**.
            - Storing a `Crate<Wolf>` in a `Crate<Monster>` variable: **CS0029**. Passing one where a `Crate<Monster>` is wanted: **CS1503**, Argument 1: cannot convert from 'Crate<Wolf>' to 'Crate<Monster>'.
            - Expecting one static count across every type argument.
            """,
        UnderTheHood = """
            **Why == is refused.** Operators are picked when code is compiled. A generic is compiled once, before anyone knows what T will be, so C# can't pick a record's == or a string's. With `where T : class` it allows ==, but the only one it can pick is the one every reference type shares, which compares references. EqualityComparer<T>.Default is picked while the program runs, once for each T: if T implements IEquatable<T> (lesson 2.13.8), it uses that; otherwise it calls the Equals every object has (lesson 2.8.9).

            **Why a crate of wolves isn't a crate of monsters.** Arrays do let you treat a Wolf[] as a Monster[], and they pay for it while the program runs: storing a goblin into that array stops the program with an ArrayTypeMismatchException. Generic classes never allow it, so they never need that check. Interfaces can allow it in the cases where it's safe, with the out keyword of unit 3.4.

            **Statics per type.** The runtime builds `Crate<Wolf>` and `Crate<Potion>` as separate types (lesson 2.13.3), each with its own copy of every static field, and runs a static constructor (lesson 2.6.4) once for each of them.
            """,
        Examples =
        [
            new WorkedExample(
                "Asking T what equal means",
                """
                string[] party = ["Ayla", "Bram", "Ayla"];
                int[] rolls = [4, 6, 4];
                Loot[] drops = [new Loot("Wolf pelt", 4), new Loot("Wolf fang", 2), new Loot("Wolf pelt", 4)];

                Console.WriteLine(CountOf(party, "Ayla"));
                Console.WriteLine(CountOf(rolls, 6));
                Console.WriteLine(CountOf(drops, new Loot("Wolf pelt", 4)));

                int CountOf<T>(T[] items, T target)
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

                record Loot(string Name, int Value);
                """,
                """
                This prints `2`, `1` and `2`.

                One method counts names, rolls and loot. For strings, equal means the same text; for ints, the same number; for Loot, a record, the same data, so a newly made wolf pelt matches the two in the array.

                **Try this:** change the if to `if (item == target)`. Read the error: CS0019, because the method is compiled for every T, and not every T has ==.
                """),
            new WorkedExample(
                "One static count for each type argument",
                """
                var arrows = new Crate<string>("Ember arrows");
                var bolts = new Crate<string>("Iron bolts");
                var purse = new Crate<int>(250);

                Console.WriteLine($"{arrows.Contents}, {bolts.Contents}, {purse.Contents}");
                Console.WriteLine($"Crates of strings: {Crate<string>.Made}");
                Console.WriteLine($"Crates of ints: {Crate<int>.Made}");

                class Crate<T>
                {
                    public static int Made { get; private set; }

                    public T Contents { get; }

                    public Crate(T contents)
                    {
                        Contents = contents;
                        Made++;
                    }
                }
                """,
                """
                This prints:

                ```text
                Ember arrows, Iron bolts, 250
                Crates of strings: 2
                Crates of ints: 1
                ```

                Made is static, so it belongs to the class, not to any one crate (lesson 2.6.1). But `Crate<string>` and `Crate<int>` are separate classes, so each has its own Made. Three crates were made, but no single Made says 3.

                **Try this:** make a `Crate<bool>` and print `Crate<bool>.Made`. It starts from 0, all on its own.
                """),
            new WorkedExample(
                "== with where T : class",
                """
                var drop = new Loot("Wolf pelt", 4);
                var wanted = new Loot("Wolf pelt", 4);

                Console.WriteLine(drop == wanted);
                Console.WriteLine(SameObject(drop, wanted));
                Console.WriteLine(SameValue(drop, wanted));

                bool SameObject<T>(T a, T b) where T : class => a == b;

                bool SameValue<T>(T a, T b) => EqualityComparer<T>.Default.Equals(a, b);

                record Loot(string Name, int Value);
                """,
                """
                This prints `True`, `False` and `True`.

                Outside the generic, C# knows drop and wanted are records, so == compares their data: True. Inside SameObject, all C# knows is that T is some reference type, so == can only ask whether a and b are the same object, and they're two objects: False. SameValue asks T itself, and a record compares its data: True.

                **Try this:** call `SameObject("Ayla", "Ayla")`. It prints True, but only because C# keeps one copy of text written the same way in the code. Text built while the program runs, such as from ReadLine, could give False.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] rolls = [4, 6, 4];
                Console.WriteLine(CountOf(rolls, 4));

                int CountOf<T>(T[] items, T target)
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
                "What happens?",
                ["Error CS0019: == can't be used on two Ts", "It prints 2", "It prints 0", "It compiles, then crashes"],
                0,
                "The method is compiled once, for every T, and not every type has ==. Use EqualityComparer<T>.Default.Equals(item, target)."),
            new PredictQuestion(
                """
                var a = new Crate<string>("Ember arrows");
                var b = new Crate<string>("Iron bolts");
                var c = new Crate<int>(250);
                Console.WriteLine(Crate<string>.Made);

                class Crate<T>
                {
                    public static int Made { get; private set; }

                    public Crate(T contents)
                    {
                        Made++;
                    }
                }
                """,
                "What does this print?",
                ["2", "3", "1", "0"],
                0,
                "Crate<string> and Crate<int> are separate types, each with its own static Made. Two crates of strings were made."),
            new PredictQuestion(
                """
                var drop = new Loot("Wolf pelt", 4);
                var wanted = new Loot("Wolf pelt", 4);
                Console.WriteLine(Same(drop, wanted));

                bool Same<T>(T a, T b) where T : class => a == b;

                record Loot(string Name, int Value);
                """,
                "What does this print?",
                ["False", "True", "Error CS0019", "Wolf pelt"],
                0,
                "Inside the generic, == can only compare references, because C# doesn't know T is a record. They're two separate objects, so it's False."),
            new PredictQuestion(
                """
                Crate<Monster> crate = new Crate<Wolf>(new Wolf());

                class Crate<T>(T contents)
                {
                    public T Contents { get; } = contents;
                }

                class Monster
                {
                }

                class Wolf : Monster
                {
                }
                """,
                "What happens?",
                ["Error CS0029: a Crate<Wolf> isn't a Crate<Monster>", "It works, because a Wolf is a Monster", "It compiles, then crashes", "crate holds null"],
                0,
                "If it were allowed, code could put any Monster into the crate through that variable, and the crate of wolves would hold a goblin."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Is it in the bag?",
                Prompt = """
                    This won't run: Sharpen reports **CS0019**, Operator '==' cannot be applied to operands of type 'T' and 'T'. Change the comparison so it asks T what equal means, and it prints:

                    ```text
                    True
                    False
                    ```
                    """,
                StarterCode = """
                    string[] bag = ["Rope", "Iron key", "Torch"];
                    int[] rolls = [3, 5, 2];

                    Console.WriteLine(Holds(bag, "Iron key"));
                    Console.WriteLine(Holds(rolls, 6));

                    bool Holds<T>(T[] items, T target)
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
                    """,
                ExpectedOutput = "True\nFalse",
                MustContain = ["EqualityComparer<T>.Default.Equals("],
                MustNotContain = ["== target"],
                Hint = "EqualityComparer<T>.Default.Equals(item, target) is true when the two are equal by T's own rules.",
                Solution = """
                    string[] bag = ["Rope", "Iron key", "Torch"];
                    int[] rolls = [3, 5, 2];

                    Console.WriteLine(Holds(bag, "Iron key"));
                    Console.WriteLine(Holds(rolls, 6));

                    bool Holds<T>(T[] items, T target)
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
                    """,
            },
            new Exercise
            {
                Id = "2.13.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Where did they appear?",
                Prompt = """
                    Write a generic method `PositionsOf` that takes an array and a target, and hands back a new array of the places, counted from 1, where the target appears. Compare with `EqualityComparer<T>.Default`, and grow the result with a spread. Use it on the encounters `Wolf`, `Boar`, `Wolf`, `Bat` for `Wolf`, and on the rolls `6`, `2`, `6`, `6` for `6`, printing the places joined with commas:

                    ```text
                    Wolf at: 1, 3
                    6 at: 1, 3, 4
                    ```
                    """,
                ExpectedOutput = "Wolf at: 1, 3\n6 at: 1, 3, 4",
                MustContain = ["PositionsOf<T>", "EqualityComparer<T>.Default.Equals("],
                MustNotContain = ["1, 3, 4", "Wolf at: 1"],
                Hint = "int[] PositionsOf<T>(T[] items, T target) starts with int[] places = [];, and adds i + 1 with places = [.. places, i + 1]; for each match.",
                Solution = """
                    string[] encounters = ["Wolf", "Boar", "Wolf", "Bat"];
                    int[] rolls = [6, 2, 6, 6];

                    Console.WriteLine($"Wolf at: {string.Join(", ", PositionsOf(encounters, "Wolf"))}");
                    Console.WriteLine($"6 at: {string.Join(", ", PositionsOf(rolls, 6))}");

                    int[] PositionsOf<T>(T[] items, T target)
                    {
                        int[] places = [];
                        for (int i = 0; i < items.Length; i++)
                        {
                            if (EqualityComparer<T>.Default.Equals(items[i], target))
                            {
                                places = [.. places, i + 1];
                            }
                        }

                        return places;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Counting crates",
                Prompt = """
                    Write a generic class `Crate<T>` with a `Contents` property set by its constructor, and a static int property `Made` that other code can read and only the class can change, which goes up by 1 each time a crate is made. Make two crates of strings, `Ember arrows` and `Iron bolts`, and three crates of ints, `250`, `40` and `12`. Then print how many of each were made:

                    ```text
                    Crates of strings: 2
                    Crates of ints: 3
                    ```
                    """,
                ExpectedOutput = "Crates of strings: 2\nCrates of ints: 3",
                MustContain = ["class Crate<T>", "static int Made", "Crate<string>.Made", "Crate<int>.Made"],
                MustNotContain = ["strings: 2", "ints: 3"],
                Hint = "public static int Made { get; private set; }, and Made++ in the constructor. Read it through the filled-in class: Crate<string>.Made.",
                Solution = """
                    Crate<string>[] quivers = [new Crate<string>("Ember arrows"), new Crate<string>("Iron bolts")];
                    Crate<int>[] purses = [new Crate<int>(250), new Crate<int>(40), new Crate<int>(12)];

                    Console.WriteLine($"Crates of strings: {Crate<string>.Made}");
                    Console.WriteLine($"Crates of ints: {Crate<int>.Made}");

                    class Crate<T>
                    {
                        public static int Made { get; private set; }

                        public T Contents { get; }

                        public Crate(T contents)
                        {
                            Contents = contents;
                            Made++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.10.e4",
                Tier = ExerciseTier.Core,
                Title = "The same drop?",
                Prompt = """
                    Write a generic method `Same` that hands back whether two values are equal by their type's own rules, using `EqualityComparer<T>.Default`. Loot is a positional record with a `Name` and a `Value`. Compare two separately made `Wolf pelt` drops worth 4, the names `Ayla` and `Bram`, and two rolls of `6`:

                    ```text
                    Same loot: True
                    Same name: False
                    Same roll: True
                    ```
                    """,
                ExpectedOutput = "Same loot: True\nSame name: False\nSame roll: True",
                MustContain = ["Same<T>", "EqualityComparer<T>.Default.Equals("],
                MustNotContain = ["loot: True", "name: False", "where T : class"],
                Hint = "bool Same<T>(T a, T b) => EqualityComparer<T>.Default.Equals(a, b);. A record compares its data, so two separate pelts are equal.",
                Solution = """
                    var drop = new Loot("Wolf pelt", 4);
                    var wanted = new Loot("Wolf pelt", 4);
                    int first = 6;
                    int second = 6;

                    Console.WriteLine($"Same loot: {Same(drop, wanted)}");
                    Console.WriteLine($"Same name: {Same("Ayla", "Bram")}");
                    Console.WriteLine($"Same roll: {Same(first, second)}");

                    bool Same<T>(T a, T b) => EqualityComparer<T>.Default.Equals(a, b);

                    record Loot(string Name, int Value);
                    """,
            },
            new Exercise
            {
                Id = "2.13.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: counting anything",
                Prompt = """
                    Without looking back, write a generic method `CountOf` that counts how many items in an array equal a target, comparing them the way the lesson showed is safe for every type. Loot is a positional record with a `Name` and a `Value`. Count `Ayla` in the party `Ayla`, `Bram`, `Ayla`, `6` in the rolls `6`, `1`, `6`, `6`, and a `Wolf pelt` worth 4 in the drops `Wolf pelt` (4), `Wolf fang` (2), `Wolf pelt` (4):

                    ```text
                    Ayla: 2
                    Sixes: 3
                    Pelts: 2
                    ```
                    """,
                ExpectedOutput = "Ayla: 2\nSixes: 3\nPelts: 2",
                MustContain = ["CountOf<T>", "EqualityComparer<T>.Default.Equals("],
                MustNotContain = ["Ayla: 2", "Sixes: 3", "Pelts: 2"],
                Hint = "Keep a count, and add 1 for each item that EqualityComparer<T>.Default says equals the target. For the drops, the target is a new Loot with the same data.",
                Solution = """
                    string[] party = ["Ayla", "Bram", "Ayla"];
                    int[] rolls = [6, 1, 6, 6];
                    Loot[] drops = [new Loot("Wolf pelt", 4), new Loot("Wolf fang", 2), new Loot("Wolf pelt", 4)];

                    Console.WriteLine($"Ayla: {CountOf(party, "Ayla")}");
                    Console.WriteLine($"Sixes: {CountOf(rolls, 6)}");
                    Console.WriteLine($"Pelts: {CountOf(drops, new Loot("Wolf pelt", 4))}");

                    int CountOf<T>(T[] items, T target)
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

                    record Loot(string Name, int Value);
                    """,
            },
            new Exercise
            {
                Id = "2.13.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Any kind of monster",
                Prompt = """
                    This won't run: Sharpen reports **CS1503**, Argument 1: cannot convert from 'Pen<Wolf>' to 'Pen<Monster>'. A pen of wolves isn't a pen of monsters. Don't change the pens: make Report a generic method that takes a pen of any kind of monster, with a constraint. Then it prints:

                    ```text
                    Grey wolf: 40 health
                    Cub: 30 health
                    Old Grunt: 75 health
                    ```
                    """,
                StarterCode = """
                    var wolves = new Pen<Wolf>([new Wolf("Grey wolf", 40), new Wolf("Cub", 30)]);
                    var boars = new Pen<Boar>([new Boar("Old Grunt", 75)]);

                    Report(wolves);
                    Report(boars);

                    void Report(Pen<Monster> pen)
                    {
                        foreach (Monster monster in pen.Animals)
                        {
                            Console.WriteLine($"{monster.Name}: {monster.Health} health");
                        }
                    }

                    class Pen<T>(T[] animals)
                    {
                        public T[] Animals { get; } = animals;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Monster(name, health)
                    {
                    }

                    class Boar(string name, int health) : Monster(name, health)
                    {
                    }
                    """,
                ExpectedOutput = "Grey wolf: 40 health\nCub: 30 health\nOld Grunt: 75 health",
                MustContain = ["Report<T>(Pen<T> pen) where T : Monster"],
                MustNotContain = ["Pen<Monster>"],
                Hint = "void Report<T>(Pen<T> pen) where T : Monster takes a Pen<Wolf> and a Pen<Boar> alike, and inside, every T is a Monster with a Name and a Health.",
                Solution = """
                    var wolves = new Pen<Wolf>([new Wolf("Grey wolf", 40), new Wolf("Cub", 30)]);
                    var boars = new Pen<Boar>([new Boar("Old Grunt", 75)]);

                    Report(wolves);
                    Report(boars);

                    void Report<T>(Pen<T> pen) where T : Monster
                    {
                        foreach (T monster in pen.Animals)
                        {
                            Console.WriteLine($"{monster.Name}: {monster.Health} health");
                        }
                    }

                    class Pen<T>(T[] animals)
                    {
                        public T[] Animals { get; } = animals;
                    }

                    abstract class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }

                    class Wolf(string name, int health) : Monster(name, health)
                    {
                    }

                    class Boar(string name, int health) : Monster(name, health)
                    {
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two pelts, one answer",
                Prompt = """
                    The quest asks for a wolf pelt worth 4, and the hero has one, but this prints `Quest item found: False`. With `where T : class`, == only checks whether the two are the same object. Change Matches so it compares the way the type itself does, and remove the constraint it no longer needs. Then it prints:

                    ```text
                    Quest item found: True
                    ```
                    """,
                StarterCode = """
                    var carried = new Loot("Wolf pelt", 4);
                    var wanted = new Loot("Wolf pelt", 4);

                    Console.WriteLine($"Quest item found: {Matches(carried, wanted)}");

                    bool Matches<T>(T a, T b) where T : class => a == b;

                    record Loot(string Name, int Value);
                    """,
                ExpectedOutput = "Quest item found: True",
                MustContain = ["EqualityComparer<T>.Default.Equals(a, b)"],
                MustNotContain = ["a == b", "where T : class"],
                Hint = "EqualityComparer<T>.Default uses the record's own equality, which compares data. It works for any T, so the constraint can go.",
                Solution = """
                    var carried = new Loot("Wolf pelt", 4);
                    var wanted = new Loot("Wolf pelt", 4);

                    Console.WriteLine($"Quest item found: {Matches(carried, wanted)}");

                    bool Matches<T>(T a, T b) => EqualityComparer<T>.Default.Equals(a, b);

                    record Loot(string Name, int Value);
                    """,
            },
            new Exercise
            {
                Id = "2.13.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The collector's book",
                Prompt = """
                    Emberfall's collector's book records each trophy and each discovered place once. Write a generic class `Collection<T>`, made with the name of the kind of thing it holds, such as `trophy`. Its `Add` method prints `Already have: ` and the item if an equal one is already in the collection, comparing the safe way; otherwise it adds the item and prints `New `, the kind, `: ` and the item. A `Count` property says how many it holds.

                    Trophy is a positional record with a `Name` and where it's `From`, whose ToString gives `Wolf-king's jaw (from Grey Hollow)`. Add the Wolf-king's jaw from Grey Hollow, a Boar tusk from Old Grunt, and the Wolf-king's jaw from Grey Hollow again, then the place `Millbrook` twice:

                    ```text
                    New trophy: Wolf-king's jaw (from Grey Hollow)
                    New trophy: Boar tusk (from Old Grunt)
                    Already have: Wolf-king's jaw (from Grey Hollow)
                    New place: Millbrook
                    Already have: Millbrook
                    Trophies: 2, places: 1
                    ```
                    """,
                ExpectedOutput = "New trophy: Wolf-king's jaw (from Grey Hollow)\nNew trophy: Boar tusk (from Old Grunt)\nAlready have: Wolf-king's jaw (from Grey Hollow)\nNew place: Millbrook\nAlready have: Millbrook\nTrophies: 2, places: 1",
                MustContain = ["class Collection<T>", "EqualityComparer<T>.Default.Equals(", "new Collection<Trophy>", "new Collection<string>"],
                MustNotContain = ["== item", "Trophies: 2"],
                Hint = "Keep the items in a private T[]. In Add, a foreach looks for an equal item and returns early if it finds one; after the loop, grow the array and print the New line. The kind comes from the primary constructor.",
                Solution = """
                    var trophies = new Collection<Trophy>("trophy");
                    var places = new Collection<string>("place");

                    trophies.Add(new Trophy("Wolf-king's jaw", "Grey Hollow"));
                    trophies.Add(new Trophy("Boar tusk", "Old Grunt"));
                    trophies.Add(new Trophy("Wolf-king's jaw", "Grey Hollow"));
                    places.Add("Millbrook");
                    places.Add("Millbrook");

                    Console.WriteLine($"Trophies: {trophies.Count}, places: {places.Count}");

                    record Trophy(string Name, string From)
                    {
                        public override string ToString() => $"{Name} (from {From})";
                    }

                    class Collection<T>(string kind)
                    {
                        private T[] _items = [];

                        public int Count => _items.Length;

                        public void Add(T item)
                        {
                            foreach (T owned in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(owned, item))
                                {
                                    Console.WriteLine($"Already have: {item}");
                                    return;
                                }
                            }

                            _items = [.. _items, item];
                            Console.WriteLine($"New {kind}: {item}");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.10.d1",
                Prompt = """
                    This won't run: Sharpen reports **CS0019**, Operator '+=' cannot be applied to operands of type 'T' and 'T'. Adding up only makes sense for numbers, and the loot here is gold, an int. Make Total a method for int arrays, not a generic one, so it prints:

                    ```text
                    Gold from the fight: 25
                    ```
                    """,
                BrokenCode = """
                    int[] loot = [12, 4, 9];
                    Console.WriteLine($"Gold from the fight: {Total(loot)}");

                    T Total<T>(T[] items)
                    {
                        T total = items[0];
                        for (int i = 1; i < items.Length; i++)
                        {
                            total += items[i];
                        }

                        return total;
                    }
                    """,
                ExpectedOutput = "Gold from the fight: 25",
                Hint = "Inside a generic, T might be a potion, which can't be added. Replace each T with int, and drop the <T>.",
                Solution = """
                    int[] loot = [12, 4, 9];
                    Console.WriteLine($"Gold from the fight: {Total(loot)}");

                    int Total(int[] items)
                    {
                        int total = items[0];
                        for (int i = 1; i < items.Length; i++)
                        {
                            total += items[i];
                        }

                        return total;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.10.d2",
                Prompt = """
                    Every crate made should count towards one total, but this prints `Crates made: 2`, because a static property in `Crate<T>` is separate for each type argument, so `Crate<string>.Made` only counts crates of strings. Move the count into a static class that isn't generic, `Crates`, with a `Made` property and a method `CountOne`, and have every crate's constructor call it. Then it prints:

                    ```text
                    Ember arrows, Iron bolts, 250
                    Crates made: 3
                    ```
                    """,
                BrokenCode = """
                    var arrows = new Crate<string>("Ember arrows");
                    var bolts = new Crate<string>("Iron bolts");
                    var purse = new Crate<int>(250);

                    Console.WriteLine($"{arrows.Contents}, {bolts.Contents}, {purse.Contents}");
                    Console.WriteLine($"Crates made: {Crate<string>.Made}");

                    class Crate<T>
                    {
                        public static int Made { get; private set; }

                        public T Contents { get; }

                        public Crate(T contents)
                        {
                            Contents = contents;
                            Made++;
                        }
                    }
                    """,
                ExpectedOutput = "Ember arrows, Iron bolts, 250\nCrates made: 3",
                Hint = "A static class with no type parameters exists exactly once. Give it public static int Made { get; private set; } and public static void CountOne() => Made++;.",
                Solution = """
                    var arrows = new Crate<string>("Ember arrows");
                    var bolts = new Crate<string>("Iron bolts");
                    var purse = new Crate<int>(250);

                    Console.WriteLine($"{arrows.Contents}, {bolts.Contents}, {purse.Contents}");
                    Console.WriteLine($"Crates made: {Crates.Made}");

                    static class Crates
                    {
                        public static int Made { get; private set; }

                        public static void CountOne() => Made++;
                    }

                    class Crate<T>
                    {
                        public T Contents { get; }

                        public Crate(T contents)
                        {
                            Contents = contents;
                            Crates.CountOne();
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is item == target an error inside a generic method with no constraint?",
                null,
                ["The method is compiled once for every T, and not every type has ==", "== only works on numbers", "Generic methods can't use if", "item and target are always different"],
                0,
                "C# picks operators while compiling, before it knows T. It can't promise == for every type, so it's CS0019."),
            new QuizQuestion(
                "What does EqualityComparer<T>.Default.Equals(a, b) compare?",
                null,
                ["a and b by T's own idea of equal: values for numbers, text for strings, data for records", "Always whether they're the same object", "Their ToString text", "Only their first property"],
                0,
                "It asks T how its values should be compared, so it does the right thing for every type."),
            new QuizQuestion(
                "Wolf derives from Monster. Is a Crate<Wolf> a Crate<Monster>?",
                null,
                ["No: otherwise code could put a goblin into the crate of wolves", "Yes, because every Wolf is a Monster", "Only if Crate is a record", "Only while the program runs"],
                0,
                "Generic classes don't follow their type arguments' families. To take crates of any monster, write a generic method with where T : Monster."),
            new QuizQuestion(
                "Crate<T> has a static property Made. How many copies of it are there?",
                null,
                ["One for each type argument used: Crate<int> and Crate<string> each have their own", "Exactly one, shared by every crate", "One for each crate", "None: generic classes can't have static members"],
                0,
                "Each filled-in type is a separate class at run time, with its own static members."),
            new QuizQuestion(
                "With where T : class, what does a == b compare?",
                null,
                ["Whether a and b are the same object, even when T is a record", "Their data, because records compare data", "Their names", "It's error CS0019"],
                0,
                "Inside the generic, C# only knows T is a reference type, so the only == it can use compares references."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.10.c1", "How do you compare two Ts for equality?", "With EqualityComparer<T>.Default.Equals(a, b). == is CS0019 on a T with no constraint, and with where T : class it only compares references."),
            new RecapCard("2.13.10.c2", "Why can't generic code add two Ts?", "T might be a type with no +, so a + b is CS0019. Write the method for the number type you need."),
            new RecapCard("2.13.10.c3", "Is a Crate<Wolf> a Crate<Monster>?", "No: that's CS0029. To accept crates of any monster, write a generic method with where T : Monster."),
            new RecapCard("2.13.10.c4", "How many copies of a static field does a generic class have?", "One for each type argument used: Crate<int>.Made and Crate<string>.Made are separate."),
        ],
    };

    private static LessonContent ProjectABagThatHoldsAnything() => new()
    {
        LessonId = "2.13.11",
        Concept = """
            **What you'll build:** packing for the road. The hero carries a pack, a potion belt and a key ring, and each has room for only so many things. They're all one generic class, `Bag<T>`, each filled in with its own kind of thing: a `Bag<Potion>` for the pack and the belt, and a `Bag<string>` for the keys. The player moves potions from the pack to the belt, drinks them, asks which is best, and tries keys in a lock.

            It uses the whole unit, and no new C#: a generic class with a primary constructor, a generic method that works on any two bags of the same kind, a constraint, .NET's `IComparable<T>`, `EqualityComparer<T>` for comparing items safely, and one method that's rightly not generic at all.

            **A sample run.** The prompts are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `show`, `move 2`, `move 9`, `move 1`, `move 1`, `best`, `drink 2`, `unlock Iron key`, `unlock Gold key`, `dance`, `show` and `done`, it prints:

            ```text
            PACKING FOR THE ROAD
            Command?
            Pack (3/4):
              1. Minor tonic (heals 15)
              2. Troll draught (heals 60)
              3. Moss salve (heals 25)
            Belt (0/2):
              (empty)
            Key ring (2/3):
              1. Iron key
              2. Bone key
            Command?
            Moved to Belt: Troll draught (heals 60)
            Command?
            Pack has no item 9.
            Command?
            Moved to Belt: Minor tonic (heals 15)
            Command?
            Belt is full.
            Command?
            Best on Belt: Troll draught (heals 60)
            Command?
            You drink the Minor tonic: +15 health.
            Command?
            The Iron key turns in the lock.
            Command?
            You have no Gold key.
            Command?
            Try show, move 1, drink 1, best, unlock Iron key or done.
            Command?
            Pack (1/4):
              1. Moss salve (heals 25)
            Belt (1/2):
              1. Troll draught (heals 60)
            Key ring (2/3):
              1. Iron key
              2. Bone key
            Command?
            You set off. Potions on your belt: 1
            ```

            **The plan:**

            1. The bag: a capacity, Add, Count and IsFull, tested with a key ring.
            2. Show what's inside, tested with keys and with potions.
            3. Take things out by number: Holds, Peek and Take.
            4. Contains, comparing the safe way.
            5. Moving between bags: a generic method, MoveTo.
            6. The best potion: Potion compares itself, and BestIn finds the best in any bag of comparable things.
            7. The player's commands: show, move, drink, best and done.
            8. The key ring: unlock.

            Steps 1 to 6 test the bag with a few lines at the top of the program, which each step replaces. Step 7 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Decide what's generic.** Before writing anything, ask of each piece: is its code the same for every type? Adding, taking and showing are, so `Bag<T>` is generic and knows nothing about potions. Moving between two bags is too, so MoveTo is a generic method. Finding the best needs comparing, so BestIn is generic with a constraint. Drinking needs a potion's Heal, so Drink is written for potions only. That's the last trap of lesson 2.13.10, avoided by design.

            **Test with two types from the start.** The key ring holds strings and the belt holds records. Code that only works by luck for one type shows up as soon as the other uses it.

            **Count from 1 for people, from 0 for arrays.** The player types move 2 and means the second item. Holds, Peek and Take turn that number into an index in one place, so an off-by-one error (lesson 1.19.5) has only one place to hide.

            **Test the edges.** Step 5 moves an item that isn't there, and into a bag that's full. Step 8 asks for a key the hero doesn't have. Good tests try what should be refused, not only what should work.

            **The player last.** Step 7 only reads commands and calls the methods that steps 1 to 6 built and tested. In Part 5, Emberfall's screens will call plain C# classes like these in the same way, with buttons in place of typed commands.
            """,
        Examples =
        [
            new WorkedExample(
                "A hand that holds one thing",
                """
                var hand = new Hand<string>();
                Console.WriteLine(hand.Grab("Torch"));
                Console.WriteLine(hand.Grab("Rope"));
                Console.WriteLine($"Holding: {hand.Held}");

                class Hand<T>
                {
                    public T? Held { get; private set; }
                    public bool IsEmpty { get; private set; } = true;

                    public bool Grab(T item)
                    {
                        if (!IsEmpty)
                        {
                            return false;
                        }

                        Held = item;
                        IsEmpty = false;
                        return true;
                    }
                }
                """,
                """
                This prints `True`, `False` and then `Holding: Torch`.

                A generic class with room for exactly one thing. Grab refuses when the hand is full, and hands back a bool to say whether it worked, so the caller can tell the player. IsEmpty is kept as a bool of its own, as lesson 2.13.9 advised, so a `Hand<int>` holding 0 still counts as full.

                **Try this:** make a `Hand<int>`, grab 0, and print IsEmpty. It's False, because the hand really is holding something.
                """),
            new WorkedExample(
                "A command loop",
                """
                string[] shelf = [];

                while (true)
                {
                    Console.WriteLine("Command?");
                    string line = Console.ReadLine() ?? "done";
                    string[] words = line.Split(' ');

                    if (line == "done")
                    {
                        break;
                    }

                    if (words[0] == "put" && words.Length == 2)
                    {
                        shelf = [.. shelf, words[1]];
                        Console.WriteLine($"Put {words[1]} on the shelf.");
                    }
                    else if (line == "list")
                    {
                        Console.WriteLine(string.Join(", ", shelf));
                    }
                    else
                    {
                        Console.WriteLine("Try put <name>, list or done.");
                    }
                }

                Console.WriteLine($"{shelf.Length} things on the shelf.");
                """,
                """
                The shape of step 7: ask, read a line, split it into words, and let each command call the code that does the work. When ReadLine runs out of input, it gives null, and `?? "done"` turns that into done, so the loop always ends.

                Run it and type `put Light`, `put Frost`, `list` and `done`. It prints `Put Light on the shelf.`, `Put Frost on the shelf.`, `Light, Frost` and `2 things on the shelf.`, each after a `Command?`.

                **Try this:** add a command `count` that prints how many things are on the shelf.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hand = new Hand<string>();
                Console.WriteLine(hand.Grab("Torch"));
                Console.WriteLine(hand.Grab("Rope"));
                Console.WriteLine(hand.Held);

                class Hand<T>
                {
                    public T? Held { get; private set; }
                    public bool IsEmpty { get; private set; } = true;

                    public bool Grab(T item)
                    {
                        if (!IsEmpty)
                        {
                            return false;
                        }

                        Held = item;
                        IsEmpty = false;
                        return true;
                    }
                }
                """,
                "What does this print?",
                ["True, False, then Torch", "True, True, then Rope", "True, False, then Rope", "False, False, then nothing"],
                0,
                "The first Grab finds the hand empty and takes the torch. The second finds it full, refuses, and leaves the torch where it is."),
            new PredictQuestion(
                """
                string[] items = ["Rope", "Torch", "Iron key"];
                int number = 2;
                string[] rest = [.. items[..(number - 1)], .. items[number..]];
                Console.WriteLine(string.Join(", ", rest));
                """,
                "What does this print?",
                ["Rope, Iron key", "Rope, Torch", "Torch, Iron key", "Rope, Torch, Iron key"],
                0,
                "Item number 2 is at index 1. items[..1] is Rope, and items[2..] is Iron key, so the torch is left out."),
            new PredictQuestion(
                """
                int[] rolls = [4, 6, 2];
                Console.WriteLine(BestIn(rolls));

                int BestIn<T>(T[] items) where T : IComparable<T>
                {
                    int best = 1;
                    for (int number = 2; number <= items.Length; number++)
                    {
                        if (items[number - 1].CompareTo(items[best - 1]) > 0)
                        {
                            best = number;
                        }
                    }

                    return best;
                }
                """,
                "What does this print?",
                ["2", "6", "1", "3"],
                0,
                "BestIn hands back the number of the best item, counted from 1, not the item itself. The 6 is item number 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.13.11.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the bag",
                Prompt = """
                    Without looking back, write a generic class `Bag<T>`. Its primary constructor takes a name and a capacity, the most it can hold. It has:

                    - a private array of T for its items, starting empty;
                    - read-only properties `Name` and `Capacity`, set from the constructor;
                    - a computed `Count`, how many items it holds, and `IsFull`, whether Count has reached Capacity;
                    - `Add`, which hands back false and changes nothing if the bag is full, and otherwise adds the item with a spread and hands back true.

                    Test it with a key ring that holds 2: add three keys, printing what each Add hands back, then print its name, count, capacity and whether it's full:

                    ```text
                    True
                    True
                    False
                    Key ring: 2 of 2, full: True
                    ```
                    """,
                ExpectedOutput = "True\nTrue\nFalse\nKey ring: 2 of 2, full: True",
                MustContain = ["class Bag<T>", "IsFull", "Add("],
                MustNotContain = ["\"True\"", "of 2, full"],
                Hint = "class Bag<T>(string name, int capacity), with public string Name { get; } = name; and the same for Capacity. Count is _items.Length, and IsFull is Count >= Capacity.",
                Solution = """
                    // Emberfall: a bag that holds anything

                    var keyRing = new Bag<string>("Key ring", 2);
                    Console.WriteLine(keyRing.Add("Iron key"));
                    Console.WriteLine(keyRing.Add("Bone key"));
                    Console.WriteLine(keyRing.Add("Gold key"));
                    Console.WriteLine($"{keyRing.Name}: {keyRing.Count} of {keyRing.Capacity}, full: {keyRing.IsFull}");

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.11.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: what's inside",
                Prompt = """
                    Give the bag a `Show` method. It prints the bag's name with its count and capacity, as in `Belt (1/2):`, then each item on its own line, numbered from 1 and indented by two spaces, or `  (empty)` if there's nothing in it.

                    To test it with a second type, add a positional record `Potion` with a `Name` and a `Heal`, whose ToString gives `Moss salve (heals 25)`. Change the test so the key ring holds 3, and holds the Iron key and the Bone key. Make a belt that holds 2 potions, and show the key ring and the empty belt, then put a Moss salve on the belt and show it again:

                    ```text
                    Key ring (2/3):
                      1. Iron key
                      2. Bone key
                    Belt (0/2):
                      (empty)
                    Belt (1/2):
                      1. Moss salve (heals 25)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a bag that holds anything

                    var keyRing = new Bag<string>("Key ring", 2);
                    Console.WriteLine(keyRing.Add("Iron key"));
                    Console.WriteLine(keyRing.Add("Bone key"));
                    Console.WriteLine(keyRing.Add("Gold key"));
                    Console.WriteLine($"{keyRing.Name}: {keyRing.Count} of {keyRing.Capacity}, full: {keyRing.IsFull}");

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }
                    }
                    """,
                ExpectedOutput = "Key ring (2/3):\n  1. Iron key\n  2. Bone key\nBelt (0/2):\n  (empty)\nBelt (1/2):\n  1. Moss salve (heals 25)",
                MustContain = ["public void Show()", "record Potion", "new Bag<Potion>"],
                MustNotContain = ["Key ring (2/3)", "1. Iron key"],
                Hint = "Show prints $\"{Name} ({Count}/{Capacity}):\" first. Putting an item into a string calls its ToString, so Show works for keys and potions alike.",
                Solution = """
                    // Emberfall: a bag that holds anything

                    var keyRing = new Bag<string>("Key ring", 3);
                    keyRing.Add("Iron key");
                    keyRing.Add("Bone key");
                    var belt = new Bag<Potion>("Belt", 2);

                    keyRing.Show();
                    belt.Show();
                    belt.Add(new Potion("Moss salve", 25));
                    belt.Show();

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.11.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: taking things out",
                Prompt = """
                    The player picks items by their number, counted from 1. Give the bag three more methods, before Show:

                    - `Holds` takes a number and hands back whether there's an item with that number.
                    - `Peek` takes a number and hands back that item, leaving it in the bag.
                    - `Take` takes a number, removes that item, and hands it back. Build the new array from the items before it and after it, with ranges.

                    Change the test to a pack that holds 4, with a Minor tonic (heals 15), a Troll draught (60) and a Moss salve (25). Print whether it holds item 3 and item 4, peek at item 2, take item 2 and print its name, then show the pack:

                    ```text
                    True
                    False
                    Second: Troll draught (heals 60)
                    Took: Troll draught
                    Pack (2/4):
                      1. Minor tonic (heals 15)
                      2. Moss salve (heals 25)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a bag that holds anything

                    var keyRing = new Bag<string>("Key ring", 3);
                    keyRing.Add("Iron key");
                    keyRing.Add("Bone key");
                    var belt = new Bag<Potion>("Belt", 2);

                    keyRing.Show();
                    belt.Show();
                    belt.Add(new Potion("Moss salve", 25));
                    belt.Show();

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "True\nFalse\nSecond: Troll draught (heals 60)\nTook: Troll draught\nPack (2/4):\n  1. Minor tonic (heals 15)\n  2. Moss salve (heals 25)",
                MustContain = ["bool Holds(int number)", "T Peek(int number)", "T Take(int number)"],
                Hint = "Item number n is at index n - 1. In Take, the items before it are _items[..(number - 1)] and the items after it are _items[number..].",
                Solution = """
                    // Emberfall: a bag that holds anything

                    var pack = new Bag<Potion>("Pack", 4);
                    pack.Add(new Potion("Minor tonic", 15));
                    pack.Add(new Potion("Troll draught", 60));
                    pack.Add(new Potion("Moss salve", 25));

                    Console.WriteLine(pack.Holds(3));
                    Console.WriteLine(pack.Holds(4));
                    Console.WriteLine($"Second: {pack.Peek(2)}");
                    Potion taken = pack.Take(2);
                    Console.WriteLine($"Took: {taken.Name}");
                    pack.Show();

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.11.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: is it in there?",
                Prompt = """
                    Give the bag a `Contains` method, after Take, that hands back whether an item equal to the one it's given is in the bag. A bag holds anything, so compare the way lesson 2.13.10 showed is safe for every type.

                    Change the test: a key ring holding the Iron key and the Bone key, and a pack holding a Moss salve (heals 25). Ask the key ring about the Iron key and a Gold key, and ask the pack about a newly made Moss salve (heals 25), which is equal because Potion is a record:

                    ```text
                    True
                    False
                    True
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a bag that holds anything

                    var pack = new Bag<Potion>("Pack", 4);
                    pack.Add(new Potion("Minor tonic", 15));
                    pack.Add(new Potion("Troll draught", 60));
                    pack.Add(new Potion("Moss salve", 25));

                    Console.WriteLine(pack.Holds(3));
                    Console.WriteLine(pack.Holds(4));
                    Console.WriteLine($"Second: {pack.Peek(2)}");
                    Potion taken = pack.Take(2);
                    Console.WriteLine($"Took: {taken.Name}");
                    pack.Show();

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "True\nFalse\nTrue",
                MustContain = ["public bool Contains(T item)", "EqualityComparer<T>.Default.Equals("],
                MustNotContain = ["== item"],
                Hint = "Go through the items with foreach, and hand back true as soon as EqualityComparer<T>.Default.Equals(held, item) is true. After the loop, hand back false.",
                Solution = """
                    // Emberfall: a bag that holds anything

                    var keyRing = new Bag<string>("Key ring", 3);
                    keyRing.Add("Iron key");
                    keyRing.Add("Bone key");
                    var pack = new Bag<Potion>("Pack", 4);
                    pack.Add(new Potion("Moss salve", 25));

                    Console.WriteLine(keyRing.Contains("Iron key"));
                    Console.WriteLine(keyRing.Contains("Gold key"));
                    Console.WriteLine(pack.Contains(new Potion("Moss salve", 25)));

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public bool Contains(T item)
                        {
                            foreach (T held in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(held, item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.11.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: from one bag to another",
                Prompt = """
                    Moving an item between bags works the same whatever the bags hold, so write it as a generic method, at the bottom of the statements: `MoveTo`, which takes a source bag, an item number and a target bag, both bags of the same T. It prints `Pack has no item 5.` (with the real name and number) if the source has no such item, or `Belt is full.` if the target is full. Otherwise it takes the item from the source, adds it to the target and prints `Moved to Belt: ` and the item.

                    Change the test to a pack that holds 4, with a Minor tonic and a Troll draught, and a belt that holds 1. Move item 2, then item 5, then item 1, and show both bags:

                    ```text
                    Moved to Belt: Troll draught (heals 60)
                    Pack has no item 5.
                    Belt is full.
                    Pack (1/4):
                      1. Minor tonic (heals 15)
                    Belt (1/1):
                      1. Troll draught (heals 60)
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a bag that holds anything

                    var keyRing = new Bag<string>("Key ring", 3);
                    keyRing.Add("Iron key");
                    keyRing.Add("Bone key");
                    var pack = new Bag<Potion>("Pack", 4);
                    pack.Add(new Potion("Moss salve", 25));

                    Console.WriteLine(keyRing.Contains("Iron key"));
                    Console.WriteLine(keyRing.Contains("Gold key"));
                    Console.WriteLine(pack.Contains(new Potion("Moss salve", 25)));

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public bool Contains(T item)
                        {
                            foreach (T held in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(held, item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Moved to Belt: Troll draught (heals 60)\nPack has no item 5.\nBelt is full.\nPack (1/4):\n  1. Minor tonic (heals 15)\nBelt (1/1):\n  1. Troll draught (heals 60)",
                MustContain = ["void MoveTo<T>(Bag<T> source, int number, Bag<T> target)"],
                MustNotContain = ["Moved to Belt"],
                Hint = "Check source.Holds(number) first, then target.IsFull. Only when both are fine, take the item and add it.",
                Solution = """
                    // Emberfall: a bag that holds anything

                    var pack = new Bag<Potion>("Pack", 4);
                    var belt = new Bag<Potion>("Belt", 1);
                    pack.Add(new Potion("Minor tonic", 15));
                    pack.Add(new Potion("Troll draught", 60));

                    MoveTo(pack, 2, belt);
                    MoveTo(pack, 5, belt);
                    MoveTo(pack, 1, belt);
                    pack.Show();
                    belt.Show();

                    void MoveTo<T>(Bag<T> source, int number, Bag<T> target)
                    {
                        if (!source.Holds(number))
                        {
                            Console.WriteLine($"{source.Name} has no item {number}.");
                        }
                        else if (target.IsFull)
                        {
                            Console.WriteLine($"{target.Name} is full.");
                        }
                        else
                        {
                            T item = source.Take(number);
                            target.Add(item);
                            Console.WriteLine($"Moved to {target.Name}: {item}");
                        }
                    }

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public bool Contains(T item)
                        {
                            foreach (T held in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(held, item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.11.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: the best potion",
                Prompt = """
                    Make potions comparable: Potion implements `IComparable<Potion>`, comparing by Heal. Then write a generic method, after MoveTo, `BestIn`, that takes a bag of anything comparable and hands back the number of its best item. The bag can be any Bag<T>, but BestIn needs to compare, so give it a constraint. It may assume the bag isn't empty.

                    Change the test to a pack that holds 4, with a Minor tonic (15), a Troll draught (60) and a Moss salve (25), and a belt that holds 3. Move item 1 from the pack to the belt twice. Then make a `Bag<int>` called `Dice cup` holding the rolls 4, 6 and 2, and peek at the best on the belt and the best in the cup:

                    ```text
                    Moved to Belt: Minor tonic (heals 15)
                    Moved to Belt: Troll draught (heals 60)
                    Best on Belt: Troll draught (heals 60)
                    Best in Dice cup: 6
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a bag that holds anything

                    var pack = new Bag<Potion>("Pack", 4);
                    var belt = new Bag<Potion>("Belt", 1);
                    pack.Add(new Potion("Minor tonic", 15));
                    pack.Add(new Potion("Troll draught", 60));

                    MoveTo(pack, 2, belt);
                    MoveTo(pack, 5, belt);
                    MoveTo(pack, 1, belt);
                    pack.Show();
                    belt.Show();

                    void MoveTo<T>(Bag<T> source, int number, Bag<T> target)
                    {
                        if (!source.Holds(number))
                        {
                            Console.WriteLine($"{source.Name} has no item {number}.");
                        }
                        else if (target.IsFull)
                        {
                            Console.WriteLine($"{target.Name} is full.");
                        }
                        else
                        {
                            T item = source.Take(number);
                            target.Add(item);
                            Console.WriteLine($"Moved to {target.Name}: {item}");
                        }
                    }

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public bool Contains(T item)
                        {
                            foreach (T held in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(held, item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Moved to Belt: Minor tonic (heals 15)\nMoved to Belt: Troll draught (heals 60)\nBest on Belt: Troll draught (heals 60)\nBest in Dice cup: 6",
                MustContain = ["int BestIn<T>(Bag<T> bag) where T : IComparable<T>", ": IComparable<Potion>", "CompareTo(Potion? other)"],
                MustNotContain = ["(heals 60)\""],
                Hint = "Start with best = 1. For each number from 2 to bag.Count, if bag.Peek(number).CompareTo(bag.Peek(best)) > 0, that number is the new best.",
                Solution = """
                    // Emberfall: a bag that holds anything

                    var pack = new Bag<Potion>("Pack", 4);
                    var belt = new Bag<Potion>("Belt", 3);
                    pack.Add(new Potion("Minor tonic", 15));
                    pack.Add(new Potion("Troll draught", 60));
                    pack.Add(new Potion("Moss salve", 25));
                    MoveTo(pack, 1, belt);
                    MoveTo(pack, 1, belt);

                    var dice = new Bag<int>("Dice cup", 3);
                    dice.Add(4);
                    dice.Add(6);
                    dice.Add(2);

                    Console.WriteLine($"Best on {belt.Name}: {belt.Peek(BestIn(belt))}");
                    Console.WriteLine($"Best in {dice.Name}: {dice.Peek(BestIn(dice))}");

                    void MoveTo<T>(Bag<T> source, int number, Bag<T> target)
                    {
                        if (!source.Holds(number))
                        {
                            Console.WriteLine($"{source.Name} has no item {number}.");
                        }
                        else if (target.IsFull)
                        {
                            Console.WriteLine($"{target.Name} is full.");
                        }
                        else
                        {
                            T item = source.Take(number);
                            target.Add(item);
                            Console.WriteLine($"Moved to {target.Name}: {item}");
                        }
                    }

                    int BestIn<T>(Bag<T> bag) where T : IComparable<T>
                    {
                        int best = 1;
                        for (int number = 2; number <= bag.Count; number++)
                        {
                            if (bag.Peek(number).CompareTo(bag.Peek(best)) > 0)
                            {
                                best = number;
                            }
                        }

                        return best;
                    }

                    record Potion(string Name, int Heal) : IComparable<Potion>
                    {
                        public int CompareTo(Potion? other) => other is null ? 1 : Heal.CompareTo(other.Heal);

                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public bool Contains(T item)
                        {
                            foreach (T held in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(held, item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.11.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the player's commands",
                Prompt = """
                    Now the player takes over. Replace the test at the top with the real start: a `Pack` that holds 4, with a Minor tonic (15), a Troll draught (60) and a Moss salve (25); a `Belt` that holds 2; and a `Key ring` that holds 3, with the Iron key and the Bone key. Print `PACKING FOR THE ROAD`, then keep printing `Command?` and reading a line until it's `done`:

                    - `show` shows the pack, the belt and the key ring.
                    - `move 2` moves item 2 from the pack to the belt, with MoveTo.
                    - `drink 2` drinks item 2 from the belt, with a method `Drink` that takes a bag of potions and a number: it prints `Belt has no item 2.` if there isn't one, or takes it and prints `You drink the Moss salve: +25 health.` with the potion's name and heal. Drink only works for potions, so it isn't generic.
                    - `best` prints `Best on Belt: ` and the belt's best potion, found with BestIn, or `Belt is empty.` if there's nothing on it.
                    - Anything else prints `Try show, move 1, drink 1, best or done.`

                    After `done`, print `You set off. Potions on your belt: ` and the belt's count. If the player types `show`, `move 2`, `move 9`, `move 1`, `move 1`, `best`, `drink 2`, `dance` and `done`, it prints:

                    ```text
                    PACKING FOR THE ROAD
                    Command?
                    Pack (3/4):
                      1. Minor tonic (heals 15)
                      2. Troll draught (heals 60)
                      3. Moss salve (heals 25)
                    Belt (0/2):
                      (empty)
                    Key ring (2/3):
                      1. Iron key
                      2. Bone key
                    Command?
                    Moved to Belt: Troll draught (heals 60)
                    Command?
                    Pack has no item 9.
                    Command?
                    Moved to Belt: Minor tonic (heals 15)
                    Command?
                    Belt is full.
                    Command?
                    Best on Belt: Troll draught (heals 60)
                    Command?
                    You drink the Minor tonic: +15 health.
                    Command?
                    Try show, move 1, drink 1, best or done.
                    Command?
                    You set off. Potions on your belt: 1
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a bag that holds anything

                    var pack = new Bag<Potion>("Pack", 4);
                    var belt = new Bag<Potion>("Belt", 3);
                    pack.Add(new Potion("Minor tonic", 15));
                    pack.Add(new Potion("Troll draught", 60));
                    pack.Add(new Potion("Moss salve", 25));
                    MoveTo(pack, 1, belt);
                    MoveTo(pack, 1, belt);

                    var dice = new Bag<int>("Dice cup", 3);
                    dice.Add(4);
                    dice.Add(6);
                    dice.Add(2);

                    Console.WriteLine($"Best on {belt.Name}: {belt.Peek(BestIn(belt))}");
                    Console.WriteLine($"Best in {dice.Name}: {dice.Peek(BestIn(dice))}");

                    void MoveTo<T>(Bag<T> source, int number, Bag<T> target)
                    {
                        if (!source.Holds(number))
                        {
                            Console.WriteLine($"{source.Name} has no item {number}.");
                        }
                        else if (target.IsFull)
                        {
                            Console.WriteLine($"{target.Name} is full.");
                        }
                        else
                        {
                            T item = source.Take(number);
                            target.Add(item);
                            Console.WriteLine($"Moved to {target.Name}: {item}");
                        }
                    }

                    int BestIn<T>(Bag<T> bag) where T : IComparable<T>
                    {
                        int best = 1;
                        for (int number = 2; number <= bag.Count; number++)
                        {
                            if (bag.Peek(number).CompareTo(bag.Peek(best)) > 0)
                            {
                                best = number;
                            }
                        }

                        return best;
                    }

                    record Potion(string Name, int Heal) : IComparable<Potion>
                    {
                        public int CompareTo(Potion? other) => other is null ? 1 : Heal.CompareTo(other.Heal);

                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public bool Contains(T item)
                        {
                            foreach (T held in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(held, item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "PACKING FOR THE ROAD\nCommand?\nPack (3/4):\n  1. Minor tonic (heals 15)\n  2. Troll draught (heals 60)\n  3. Moss salve (heals 25)\nBelt (0/2):\n  (empty)\nKey ring (2/3):\n  1. Iron key\n  2. Bone key\nCommand?\nMoved to Belt: Troll draught (heals 60)\nCommand?\nPack has no item 9.\nCommand?\nMoved to Belt: Minor tonic (heals 15)\nCommand?\nBelt is full.\nCommand?\nBest on Belt: Troll draught (heals 60)\nCommand?\nYou drink the Minor tonic: +15 health.\nCommand?\nTry show, move 1, drink 1, best or done.\nCommand?\nYou set off. Potions on your belt: 1",
                Input = ["show", "move 2", "move 9", "move 1", "move 1", "best", "drink 2", "dance", "done"],
                MustContain = ["void Drink(Bag<Potion> bag, int number)", "Console.ReadLine()", "MoveTo(pack", "BestIn(belt)"],
                MustNotContain = ["Moved to Belt:", "Best on Belt:"],
                Hint = "Split each line on spaces. For move and drink, check there are two words and that int.TryParse can read the second, then call MoveTo or Drink. best needs the belt to hold something before it calls BestIn. A while (true) loop with break for done keeps it simple.",
                Solution = """
                    // Emberfall: a bag that holds anything

                    var pack = new Bag<Potion>("Pack", 4);
                    var belt = new Bag<Potion>("Belt", 2);
                    var keyRing = new Bag<string>("Key ring", 3);

                    pack.Add(new Potion("Minor tonic", 15));
                    pack.Add(new Potion("Troll draught", 60));
                    pack.Add(new Potion("Moss salve", 25));
                    keyRing.Add("Iron key");
                    keyRing.Add("Bone key");

                    Console.WriteLine("PACKING FOR THE ROAD");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        string[] words = line.Split(' ');

                        if (line == "done")
                        {
                            break;
                        }

                        if (line == "show")
                        {
                            pack.Show();
                            belt.Show();
                            keyRing.Show();
                        }
                        else if (words[0] == "move" && words.Length == 2 && int.TryParse(words[1], out int toMove))
                        {
                            MoveTo(pack, toMove, belt);
                        }
                        else if (words[0] == "drink" && words.Length == 2 && int.TryParse(words[1], out int toDrink))
                        {
                            Drink(belt, toDrink);
                        }
                        else if (line == "best")
                        {
                            if (belt.Count == 0)
                            {
                                Console.WriteLine($"{belt.Name} is empty.");
                            }
                            else
                            {
                                Console.WriteLine($"Best on {belt.Name}: {belt.Peek(BestIn(belt))}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Try show, move 1, drink 1, best or done.");
                        }
                    }

                    Console.WriteLine($"You set off. Potions on your belt: {belt.Count}");

                    void MoveTo<T>(Bag<T> source, int number, Bag<T> target)
                    {
                        if (!source.Holds(number))
                        {
                            Console.WriteLine($"{source.Name} has no item {number}.");
                        }
                        else if (target.IsFull)
                        {
                            Console.WriteLine($"{target.Name} is full.");
                        }
                        else
                        {
                            T item = source.Take(number);
                            target.Add(item);
                            Console.WriteLine($"Moved to {target.Name}: {item}");
                        }
                    }

                    int BestIn<T>(Bag<T> bag) where T : IComparable<T>
                    {
                        int best = 1;
                        for (int number = 2; number <= bag.Count; number++)
                        {
                            if (bag.Peek(number).CompareTo(bag.Peek(best)) > 0)
                            {
                                best = number;
                            }
                        }

                        return best;
                    }

                    void Drink(Bag<Potion> bag, int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"{bag.Name} has no item {number}.");
                            return;
                        }

                        Potion potion = bag.Take(number);
                        Console.WriteLine($"You drink the {potion.Name}: +{potion.Heal} health.");
                    }

                    record Potion(string Name, int Heal) : IComparable<Potion>
                    {
                        public int CompareTo(Potion? other) => other is null ? 1 : Heal.CompareTo(other.Heal);

                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public bool Contains(T item)
                        {
                            foreach (T held in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(held, item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.13.11.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the key ring",
                Prompt = """
                    Finish the game with one more command, before the one for anything else:

                    - `unlock Iron key` checks the key ring for the key named after `unlock ` (everything from the eighth character on, lesson 1.9.4), with Contains. It prints `The Iron key turns in the lock.` if the key is there, or `You have no Gold key.` (with the real name) if it isn't.

                    The line for anything else becomes `Try show, move 1, drink 1, best, unlock Iron key or done.`. If the player types `show`, `move 2`, `move 9`, `move 1`, `move 1`, `best`, `drink 2`, `unlock Iron key`, `unlock Gold key`, `dance`, `show` and `done`, it prints:

                    ```text
                    PACKING FOR THE ROAD
                    Command?
                    Pack (3/4):
                      1. Minor tonic (heals 15)
                      2. Troll draught (heals 60)
                      3. Moss salve (heals 25)
                    Belt (0/2):
                      (empty)
                    Key ring (2/3):
                      1. Iron key
                      2. Bone key
                    Command?
                    Moved to Belt: Troll draught (heals 60)
                    Command?
                    Pack has no item 9.
                    Command?
                    Moved to Belt: Minor tonic (heals 15)
                    Command?
                    Belt is full.
                    Command?
                    Best on Belt: Troll draught (heals 60)
                    Command?
                    You drink the Minor tonic: +15 health.
                    Command?
                    The Iron key turns in the lock.
                    Command?
                    You have no Gold key.
                    Command?
                    Try show, move 1, drink 1, best, unlock Iron key or done.
                    Command?
                    Pack (1/4):
                      1. Moss salve (heals 25)
                    Belt (1/2):
                      1. Troll draught (heals 60)
                    Key ring (2/3):
                      1. Iron key
                      2. Bone key
                    Command?
                    You set off. Potions on your belt: 1
                    ```
                    """,
                StarterCode = """
                    // Emberfall: a bag that holds anything

                    var pack = new Bag<Potion>("Pack", 4);
                    var belt = new Bag<Potion>("Belt", 2);
                    var keyRing = new Bag<string>("Key ring", 3);

                    pack.Add(new Potion("Minor tonic", 15));
                    pack.Add(new Potion("Troll draught", 60));
                    pack.Add(new Potion("Moss salve", 25));
                    keyRing.Add("Iron key");
                    keyRing.Add("Bone key");

                    Console.WriteLine("PACKING FOR THE ROAD");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        string[] words = line.Split(' ');

                        if (line == "done")
                        {
                            break;
                        }

                        if (line == "show")
                        {
                            pack.Show();
                            belt.Show();
                            keyRing.Show();
                        }
                        else if (words[0] == "move" && words.Length == 2 && int.TryParse(words[1], out int toMove))
                        {
                            MoveTo(pack, toMove, belt);
                        }
                        else if (words[0] == "drink" && words.Length == 2 && int.TryParse(words[1], out int toDrink))
                        {
                            Drink(belt, toDrink);
                        }
                        else if (line == "best")
                        {
                            if (belt.Count == 0)
                            {
                                Console.WriteLine($"{belt.Name} is empty.");
                            }
                            else
                            {
                                Console.WriteLine($"Best on {belt.Name}: {belt.Peek(BestIn(belt))}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Try show, move 1, drink 1, best or done.");
                        }
                    }

                    Console.WriteLine($"You set off. Potions on your belt: {belt.Count}");

                    void MoveTo<T>(Bag<T> source, int number, Bag<T> target)
                    {
                        if (!source.Holds(number))
                        {
                            Console.WriteLine($"{source.Name} has no item {number}.");
                        }
                        else if (target.IsFull)
                        {
                            Console.WriteLine($"{target.Name} is full.");
                        }
                        else
                        {
                            T item = source.Take(number);
                            target.Add(item);
                            Console.WriteLine($"Moved to {target.Name}: {item}");
                        }
                    }

                    int BestIn<T>(Bag<T> bag) where T : IComparable<T>
                    {
                        int best = 1;
                        for (int number = 2; number <= bag.Count; number++)
                        {
                            if (bag.Peek(number).CompareTo(bag.Peek(best)) > 0)
                            {
                                best = number;
                            }
                        }

                        return best;
                    }

                    void Drink(Bag<Potion> bag, int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"{bag.Name} has no item {number}.");
                            return;
                        }

                        Potion potion = bag.Take(number);
                        Console.WriteLine($"You drink the {potion.Name}: +{potion.Heal} health.");
                    }

                    record Potion(string Name, int Heal) : IComparable<Potion>
                    {
                        public int CompareTo(Potion? other) => other is null ? 1 : Heal.CompareTo(other.Heal);

                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public bool Contains(T item)
                        {
                            foreach (T held in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(held, item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "PACKING FOR THE ROAD\nCommand?\nPack (3/4):\n  1. Minor tonic (heals 15)\n  2. Troll draught (heals 60)\n  3. Moss salve (heals 25)\nBelt (0/2):\n  (empty)\nKey ring (2/3):\n  1. Iron key\n  2. Bone key\nCommand?\nMoved to Belt: Troll draught (heals 60)\nCommand?\nPack has no item 9.\nCommand?\nMoved to Belt: Minor tonic (heals 15)\nCommand?\nBelt is full.\nCommand?\nBest on Belt: Troll draught (heals 60)\nCommand?\nYou drink the Minor tonic: +15 health.\nCommand?\nThe Iron key turns in the lock.\nCommand?\nYou have no Gold key.\nCommand?\nTry show, move 1, drink 1, best, unlock Iron key or done.\nCommand?\nPack (1/4):\n  1. Moss salve (heals 25)\nBelt (1/2):\n  1. Troll draught (heals 60)\nKey ring (2/3):\n  1. Iron key\n  2. Bone key\nCommand?\nYou set off. Potions on your belt: 1",
                Input = ["show", "move 2", "move 9", "move 1", "move 1", "best", "drink 2", "unlock Iron key", "unlock Gold key", "dance", "show", "done"],
                MustContain = ["keyRing.Contains(", "line.Substring(7)"],
                MustNotContain = ["The Iron key", "You have no Gold"],
                Hint = "Check that words[0] is unlock and that there's more than one word, then take the key's name with line.Substring(7), and let the key ring's Contains decide which line to print.",
                Solution = """
                    // Emberfall: a bag that holds anything

                    var pack = new Bag<Potion>("Pack", 4);
                    var belt = new Bag<Potion>("Belt", 2);
                    var keyRing = new Bag<string>("Key ring", 3);

                    pack.Add(new Potion("Minor tonic", 15));
                    pack.Add(new Potion("Troll draught", 60));
                    pack.Add(new Potion("Moss salve", 25));
                    keyRing.Add("Iron key");
                    keyRing.Add("Bone key");

                    Console.WriteLine("PACKING FOR THE ROAD");

                    while (true)
                    {
                        Console.WriteLine("Command?");
                        string line = Console.ReadLine() ?? "done";
                        string[] words = line.Split(' ');

                        if (line == "done")
                        {
                            break;
                        }

                        if (line == "show")
                        {
                            pack.Show();
                            belt.Show();
                            keyRing.Show();
                        }
                        else if (words[0] == "move" && words.Length == 2 && int.TryParse(words[1], out int toMove))
                        {
                            MoveTo(pack, toMove, belt);
                        }
                        else if (words[0] == "drink" && words.Length == 2 && int.TryParse(words[1], out int toDrink))
                        {
                            Drink(belt, toDrink);
                        }
                        else if (line == "best")
                        {
                            if (belt.Count == 0)
                            {
                                Console.WriteLine($"{belt.Name} is empty.");
                            }
                            else
                            {
                                Console.WriteLine($"Best on {belt.Name}: {belt.Peek(BestIn(belt))}");
                            }
                        }
                        else if (words[0] == "unlock" && words.Length > 1)
                        {
                            string key = line.Substring(7);
                            Console.WriteLine(keyRing.Contains(key) ? $"The {key} turns in the lock." : $"You have no {key}.");
                        }
                        else
                        {
                            Console.WriteLine("Try show, move 1, drink 1, best, unlock Iron key or done.");
                        }
                    }

                    Console.WriteLine($"You set off. Potions on your belt: {belt.Count}");

                    void MoveTo<T>(Bag<T> source, int number, Bag<T> target)
                    {
                        if (!source.Holds(number))
                        {
                            Console.WriteLine($"{source.Name} has no item {number}.");
                        }
                        else if (target.IsFull)
                        {
                            Console.WriteLine($"{target.Name} is full.");
                        }
                        else
                        {
                            T item = source.Take(number);
                            target.Add(item);
                            Console.WriteLine($"Moved to {target.Name}: {item}");
                        }
                    }

                    int BestIn<T>(Bag<T> bag) where T : IComparable<T>
                    {
                        int best = 1;
                        for (int number = 2; number <= bag.Count; number++)
                        {
                            if (bag.Peek(number).CompareTo(bag.Peek(best)) > 0)
                            {
                                best = number;
                            }
                        }

                        return best;
                    }

                    void Drink(Bag<Potion> bag, int number)
                    {
                        if (!bag.Holds(number))
                        {
                            Console.WriteLine($"{bag.Name} has no item {number}.");
                            return;
                        }

                        Potion potion = bag.Take(number);
                        Console.WriteLine($"You drink the {potion.Name}: +{potion.Heal} health.");
                    }

                    record Potion(string Name, int Heal) : IComparable<Potion>
                    {
                        public int CompareTo(Potion? other) => other is null ? 1 : Heal.CompareTo(other.Heal);

                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;
                        public bool IsFull => Count >= Capacity;

                        public bool Add(T item)
                        {
                            if (IsFull)
                            {
                                return false;
                            }

                            _items = [.. _items, item];
                            return true;
                        }

                        public bool Holds(int number) => number >= 1 && number <= Count;

                        public T Peek(int number) => _items[number - 1];

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public bool Contains(T item)
                        {
                            foreach (T held in _items)
                            {
                                if (EqualityComparer<T>.Default.Equals(held, item))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            if (Count == 0)
                            {
                                Console.WriteLine("  (empty)");
                            }

                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.13.11.d1",
                Prompt = """
                    The player asks for item 2, the Torch, but this takes the Iron key: Take treats the player's number as an index. Fix Take, so it prints:

                    ```text
                    Took: Torch
                    Pack (2/4):
                      1. Rope
                      2. Iron key
                    ```
                    """,
                BrokenCode = """
                    var pack = new Bag<string>("Pack", 4);
                    pack.Add("Rope");
                    pack.Add("Torch");
                    pack.Add("Iron key");

                    string taken = pack.Take(2);
                    Console.WriteLine($"Took: {taken}");
                    pack.Show();

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;

                        public void Add(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public T Take(int number)
                        {
                            T item = _items[number];
                            _items = [.. _items[..number], .. _items[(number + 1)..]];
                            return item;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Took: Torch\nPack (2/4):\n  1. Rope\n  2. Iron key",
                Hint = "The player counts from 1, and the array from 0. Item number n is at index n - 1, both when it's read and when the array is rebuilt.",
                Solution = """
                    var pack = new Bag<string>("Pack", 4);
                    pack.Add("Rope");
                    pack.Add("Torch");
                    pack.Add("Iron key");

                    string taken = pack.Take(2);
                    Console.WriteLine($"Took: {taken}");
                    pack.Show();

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;

                        public void Add(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.13.11.d2",
                Prompt = """
                    The potion should go onto the belt, but Sharpen reports **CS0411**: The type arguments for method 'MoveTo<T>(Bag<T>, int, Bag<T>)' cannot be inferred from the usage. Try specifying the type arguments explicitly. The call passes the wrong bag, and the generic method caught it: both bags must hold the same T. Fix the call, so it prints:

                    ```text
                    Moved to Belt: Moss salve (heals 25)
                    Belt (1/2):
                      1. Moss salve (heals 25)
                    ```
                    """,
                BrokenCode = """
                    var pack = new Bag<Potion>("Pack", 4);
                    var belt = new Bag<Potion>("Belt", 2);
                    var keyRing = new Bag<string>("Key ring", 3);

                    pack.Add(new Potion("Moss salve", 25));
                    keyRing.Add("Iron key");

                    MoveTo(pack, 1, keyRing);
                    belt.Show();

                    void MoveTo<T>(Bag<T> source, int number, Bag<T> target)
                    {
                        T item = source.Take(number);
                        target.Add(item);
                        Console.WriteLine($"Moved to {target.Name}: {item}");
                    }

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;

                        public void Add(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
                ExpectedOutput = "Moved to Belt: Moss salve (heals 25)\nBelt (1/2):\n  1. Moss salve (heals 25)",
                Hint = "The pack is a Bag<Potion> and the key ring a Bag<string>, so T can't be both. Which bag should the potion go into?",
                Solution = """
                    var pack = new Bag<Potion>("Pack", 4);
                    var belt = new Bag<Potion>("Belt", 2);
                    var keyRing = new Bag<string>("Key ring", 3);

                    pack.Add(new Potion("Moss salve", 25));
                    keyRing.Add("Iron key");

                    MoveTo(pack, 1, belt);
                    belt.Show();

                    void MoveTo<T>(Bag<T> source, int number, Bag<T> target)
                    {
                        T item = source.Take(number);
                        target.Add(item);
                        Console.WriteLine($"Moved to {target.Name}: {item}");
                    }

                    record Potion(string Name, int Heal)
                    {
                        public override string ToString() => $"{Name} (heals {Heal})";
                    }

                    class Bag<T>(string name, int capacity)
                    {
                        private T[] _items = [];

                        public string Name { get; } = name;
                        public int Capacity { get; } = capacity;
                        public int Count => _items.Length;

                        public void Add(T item)
                        {
                            _items = [.. _items, item];
                        }

                        public T Take(int number)
                        {
                            T item = _items[number - 1];
                            _items = [.. _items[..(number - 1)], .. _items[number..]];
                            return item;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} ({Count}/{Capacity}):");
                            for (int i = 0; i < Count; i++)
                            {
                                Console.WriteLine($"  {i + 1}. {_items[i]}");
                            }
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is Bag<T> generic, but Drink isn't?",
                null,
                ["A bag's code is the same for any T, but drinking needs a potion's Heal", "Generic classes can't call methods", "Drink is too short to be generic", "Only classes can be generic"],
                0,
                "Make something generic when its code is the same for every type. Drink depends on what a potion is, so it's written for potions."),
            new QuizQuestion(
                "Why does BestIn need where T : IComparable<T>?",
                null,
                ["It calls CompareTo, which only comparable types promise", "Constraints make methods faster", "Bags can only hold comparable things", "Without it, BestIn would hand back the wrong type"],
                0,
                "A T with no constraint has no CompareTo. The constraint lets BestIn compare, and the compiler checks every bag passed to it."),
            new QuizQuestion(
                "Why does Contains use EqualityComparer<T>.Default rather than ==?",
                null,
                ["== isn't allowed on a T with no constraint, and EqualityComparer asks T what equal means", "== is slower", "== only works on numbers", "EqualityComparer ignores case"],
                0,
                "With EqualityComparer<T>.Default, keys compare as text and potions as records, by their data, with the one line of code."),
            new QuizQuestion(
                "What stops MoveTo(pack, 1, keyRing) putting a potion on the key ring?",
                null,
                ["Both bags are Bag<T> with one T, so C# can't make T both Potion and string: CS0411", "Nothing: the key ring takes anything", "The key ring is full", "It moves the potion, then crashes"],
                0,
                "The generic method's signature says both bags hold the same kind of thing. The mistake is caught before the program runs."),
        ],
        RecapCards =
        [
            new RecapCard("2.13.11.c1", "When should a method be generic?", "When its code is the same for every type. If it needs a member of one type, such as a potion's Heal, write it for that type, or add a constraint."),
            new RecapCard("2.13.11.c2", "How do you test a generic class well?", "Use it with at least two different types from the start, such as strings and a record, so code that only works for one shows up."),
            new RecapCard("2.13.11.c3", "Why turn a player's item number into an index in just one place?", "People count from 1 and arrays from 0. Doing it in one place, such as Peek and Take, gives an off-by-one error only one place to hide."),
        ],
    };
}
