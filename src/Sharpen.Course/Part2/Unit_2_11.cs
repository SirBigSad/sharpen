namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.11, Structs and value types: value types and reference types side by side, where each lives (the stack, the
/// heap and the garbage collector), structs of your own, what copying a struct means, readonly structs, boxing and
/// unboxing, and choosing between a struct and a class, ending with a scout's walk across a map, for someone who has just
/// met interfaces in unit 2.10. Lessons 2.11.1 and 2.11.2 use only .NET's value types, because structs of your own
/// arrive in lesson 2.11.3; structs can change until lesson 2.11.5 makes them readonly. Records, with, generics and
/// operators come later, so structs are compared through their properties or a method of their own.
/// </summary>
internal static class Unit_2_11
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        ValuesAndReferences(),
        TheStackAndTheHeap(),
        Structs(),
        CopyingAStruct(),
        ReadonlyStructs(),
        BoxingAndUnboxing(),
        StructOrClass(),
        ProjectCoordinatesOnTheMap(),
    ];

    private static LessonContent ValuesAndReferences() => new()
    {
        LessonId = "2.11.1",
        Concept = """
            Since lesson 1.2.5 you've copied values from one variable to another without a second thought. Unit 2.5 showed that copying a variable of a class type is different: you get a second name for the same object. This lesson puts the two kinds of type side by side, so that for any variable you can say what a copy will do.

            A **value type** is a type whose variables hold the value itself. int, double, bool and char are value types, and so are enums (unit 1.16), tuples, and DateTime, DateOnly, TimeOnly and TimeSpan from unit 1.17. A **reference type**, as lesson 2.5.1 showed, is one whose variables hold a reference to an object somewhere else: every class, including string, and every array.

            **Why it matters.** Before a fight, the game notes the hero's health, so that afterwards it can say what the fight cost. `int before = ayla.Health;` is a real record of the number. But `Hero before = ayla;` records nothing: before and ayla are two names for one hero, and the fight changes both.

            Think of a note and a key. Copy a number from someone's note onto a note of your own, and scribbling on yours leaves theirs alone. Cut a copy of someone's key, and you have a second way into the same room: move the furniture with your key, and they find it moved too.

            **Side by side:**

            ```
            int gold = 50;
            int saved = gold;
            gold -= 20;
            Console.WriteLine($"gold: {gold}, saved: {saved}");

            var purse = new Purse();
            var same = purse;
            purse.Gold -= 20;
            Console.WriteLine($"purse: {purse.Gold}, same: {same.Gold}");

            class Purse
            {
                public int Gold { get; set; } = 50;
            }
            ```

            ```text
            gold: 30, saved: 50
            purse: 30, same: 30
            ```

            **Piece by piece:**

            - `int saved = gold;` copies the number 50 into saved. From then on there are two separate ints, so taking 20 from gold leaves saved at 50.
            - `var same = purse;` copies what purse holds, which is a reference. Now purse and same refer to one Purse object.
            - `purse.Gold -= 20;` changes that one object, so reading Gold through either name gives 30.

            The `=` did the same thing both times: it copied what the variable held. The difference is what that was.

            **How to tell which kind a type is.** Numbers, bool, char, enums, tuples, DateTime and TimeSpan are value types. Classes, strings, arrays and interfaces are reference types. Lesson 2.11.3 shows how to make value types of your own. You can also ask .NET: `gold.GetType().IsValueType` is True for an int. GetType is from lesson 2.8.9, and IsValueType is a bool property that every type's description has.

            **The rules:**

            1. `=` copies what a variable holds: the value itself for a value type, a reference for a reference type.
            2. After copying a value type, the two variables are independent.
            3. After copying a reference, both variables refer to the same object, so a change through one shows through the other.
            4. Passing an argument and returning a value copy in exactly the same way. A method handed an int gets its own copy, which is why lesson 1.13.3 needed ref.
            5. Reading an element out of an array copies it too: after `int first = hp[0];`, first is a number of its own.
            6. For the value types you've met, `==` compares the values. For your own classes, it asks whether two references point at the same object (lesson 2.5.1).

            **Strings are the odd one out.** string is a class, so its variables hold references. But a string can never change (lesson 1.9.6), and its `==` compares the text, so sharing one is harmless and it behaves like a value.

            **Common mistakes:**

            - Keeping a "backup" of an object with `=`, as in `Hero before = ayla;`. Copy the values you need into value-type variables instead.
            - Expecting a method to change an int you passed it, without ref. It changes its own copy. Return the new value instead.
            - Giving a value type null: `int bonus = null;` is **CS0037**, Cannot convert null to 'int' because it is a non-nullable value type (lesson 2.5.4). The variable holds the number itself, so there must always be one. Use `int?` (lesson 2.5.5) when "none" is a real answer.
            """,
        UnderTheHood = """
            A copy always costs the same as what the variable holds. An int is 4 bytes and a double 8, so copying them is quick. A reference is 8 bytes on a 64-bit phone or PC, however big the object it points at, so copying a variable that holds a hero or a long array is quick as well. Only the reference is copied; the object stays where it is.

            int is C#'s short name for a type called System.Int32, and bool for System.Boolean. .NET's makers wrote them as value types, the same kind of type you'll write yourself in lesson 2.11.3. string is the short name for System.String, which they wrote as a class. That's all the "kind" of a type is: a choice made by whoever wrote it, which every variable of the type then follows.

            Because a value type's whole value sits in the variable, a bigger value type means a bigger copy every time it's assigned or passed. Lesson 2.11.7 shows why that keeps the value types people write small.

            The next lesson shows where variables really live while a program runs: the two areas of memory called the stack and the heap.
            """,
        Examples =
        [
            new WorkedExample(
                "A note and a key",
                """
                int gold = 50;
                int saved = gold;
                gold -= 20;
                Console.WriteLine($"gold: {gold}, saved: {saved}");

                var purse = new Purse();
                var same = purse;
                purse.Gold -= 20;
                Console.WriteLine($"purse: {purse.Gold}, same: {same.Gold}");

                class Purse
                {
                    public int Gold { get; set; } = 50;
                }
                """,
                """
                This prints:

                ```text
                gold: 30, saved: 50
                purse: 30, same: 30
                ```

                The first half copies an int. saved gets its own 50, so taking 20 off gold doesn't touch it. The second half copies a reference. same and purse are two names for the one purse, so taking 20 off through purse shows through same as well.

                **Try this:** change the second half to take the 20 off through same instead of purse. Both lines still say 30: it doesn't matter which name you use.
                """),
            new WorkedExample(
                "Handing values to a method",
                """
                int potions = 3;
                var bag = new Bag();
                UseOne(potions, bag);
                Console.WriteLine($"potions: {potions}, bag: {bag.Potions}");

                void UseOne(int count, Bag satchel)
                {
                    count--;
                    satchel.Potions--;
                    Console.WriteLine($"Inside: count {count}, satchel {satchel.Potions}");
                }

                class Bag
                {
                    public int Potions { get; set; } = 3;
                }
                """,
                """
                This prints:

                ```text
                Inside: count 2, satchel 2
                potions: 3, bag: 2
                ```

                UseOne is handed two things, and both are copies. count is a copy of the number 3, so taking one off it changes only UseOne's own count. satchel is a copy of the reference, so it refers to the same Bag object as bag, and taking a potion out of it takes one out of the caller's bag.

                **Try this:** make UseOne return count, and write `potions = UseOne(potions, bag);` at the top. Now the caller's potions goes down too, because it stores the answer.
                """),
            new WorkedExample(
                "Asking .NET",
                """
                int level = 3;
                double speed = 1.5;
                Season season = Season.Autumn;
                string name = "Ayla";
                int[] hp = [30, 45];

                Console.WriteLine($"int: {level.GetType().IsValueType}");
                Console.WriteLine($"double: {speed.GetType().IsValueType}");
                Console.WriteLine($"Season: {season.GetType().IsValueType}");
                Console.WriteLine($"string: {name.GetType().IsValueType}");
                Console.WriteLine($"int[]: {hp.GetType().IsValueType}");

                enum Season
                {
                    Spring,
                    Summer,
                    Autumn,
                    Winter,
                }
                """,
                """
                This prints:

                ```text
                int: True
                double: True
                Season: True
                string: False
                int[]: False
                ```

                GetType gives the type of the value, and IsValueType says which kind that type is. Numbers and enums are value types. A string and an array are reference types, even an array of ints: the array is one object, and hp holds a reference to it.

                **Try this:** add a char and a bool, and check them too. Then add a variable of a class you write yourself.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Season now = Season.Spring;
                Season saved = now;
                now = Season.Winter;
                Console.WriteLine(saved);

                enum Season
                {
                    Spring,
                    Summer,
                    Autumn,
                    Winter,
                }
                """,
                "What does this print?",
                ["Spring", "Winter", "Spring, then Winter", "Error: saved and now can't hold the same value"],
                0,
                "An enum is a value type, so saved got its own copy of Spring. Changing now afterwards doesn't touch it."),
            new PredictQuestion(
                """
                var a = (Gold: 10, Gems: 2);
                var b = a;
                b.Gold = 99;
                Console.WriteLine(a.Gold);
                """,
                "What does this print?",
                ["10", "99", "109", "Error: a tuple's values can't be changed"],
                0,
                "A tuple is a value type, so b = a copies both values. Changing b's Gold leaves a's alone."),
            new PredictQuestion(
                """
                var first = new Lantern();
                var second = first;
                second.Oil = 2;
                Console.WriteLine(first.Oil);

                class Lantern
                {
                    public int Oil { get; set; } = 10;
                }
                """,
                "What does this print?",
                ["2", "10", "12", "8"],
                0,
                "Lantern is a class, so second = first copies the reference. There's one lantern, and setting its Oil through second shows through first."),
            new PredictQuestion(
                """
                int[] hp = [30, 45, 12];
                int first = hp[0];
                hp[0] = 0;
                Console.WriteLine(first);
                """,
                "What does this print?",
                ["30", "0", "Error: first and hp[0] are the same variable", "45"],
                0,
                "Reading hp[0] copies the int out of the array. first is a number of its own, so changing the array afterwards doesn't change it."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A number of your own",
                Prompt = """
                    Write a program that makes an int `gold` set to 40, copies it with `int saved = gold;`, and then adds 25 to gold. Print both:

                    ```text
                    Gold now: 65
                    Gold before: 40
                    ```
                    """,
                ExpectedOutput = "Gold now: 65\nGold before: 40",
                MustContain = ["int saved = gold;"],
                MustNotContain = ["65"],
                Hint = "Copy gold into saved before you change gold. The copy is a number of its own, so it keeps the 40.",
                Solution = """
                    int gold = 40;
                    int saved = gold;
                    gold += 25;
                    Console.WriteLine($"Gold now: {gold}");
                    Console.WriteLine($"Gold before: {saved}");
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e2",
                Tier = ExerciseTier.Core,
                Title = "A backup that isn't",
                Prompt = """
                    This program means to remember the chest's gold before Ayla takes some. But it prints `Before: 30`, because before and chest are two names for the same chest. Keep a real record by copying the number instead, with `int before = chest.Gold;`, so it prints:

                    ```text
                    Before: 50
                    After: 30
                    ```
                    """,
                StarterCode = """
                    var chest = new Chest();
                    var before = chest;
                    chest.Gold -= 20;
                    Console.WriteLine($"Before: {before.Gold}");
                    Console.WriteLine($"After: {chest.Gold}");

                    class Chest
                    {
                        public int Gold { get; set; } = 50;
                    }
                    """,
                ExpectedOutput = "Before: 50\nAfter: 30",
                MustContain = ["int before = chest.Gold;"],
                Hint = "Chest is a class, so var before = chest copies a reference. An int copies the number itself. The first WriteLine then prints before, not before.Gold.",
                Solution = """
                    var chest = new Chest();
                    int before = chest.Gold;
                    chest.Gold -= 20;
                    Console.WriteLine($"Before: {before}");
                    Console.WriteLine($"After: {chest.Gold}");

                    class Chest
                    {
                        public int Gold { get; set; } = 50;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Two names, one lantern",
                Prompt = """
                    Write a class `Lantern` with an int property `Oil` that starts at 10 and can be read and set. Make one lantern called first, then write `var second = first;`. Take 3 oil away through second, and print the oil through both names:

                    ```text
                    First: 7
                    Second: 7
                    ```
                    """,
                ExpectedOutput = "First: 7\nSecond: 7",
                MustContain = ["class Lantern", "var second = first;"],
                MustNotContain = ["7"],
                Hint = "Lantern is a class, so second = first copies the reference. Changing Oil through second changes the one lantern both names refer to.",
                Solution = """
                    var first = new Lantern();
                    var second = first;
                    second.Oil -= 3;
                    Console.WriteLine($"First: {first.Oil}");
                    Console.WriteLine($"Second: {second.Oil}");

                    class Lantern
                    {
                        public int Oil { get; set; } = 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e4",
                Tier = ExerciseTier.Stretch,
                Title = "A method gets a copy",
                Prompt = """
                    Write a method `void Drink(int hp)` that adds 20 to its parameter and prints it, as in `Inside Drink: 45`. Make an int `health` of 25, call Drink with it, and print health afterwards.

                    Then write a method `int Drunk(int hp)` that returns hp plus 20, use it with `health = Drunk(health);`, and print health again:

                    ```text
                    Inside Drink: 45
                    After Drink: 25
                    After Drunk: 45
                    ```
                    """,
                ExpectedOutput = "Inside Drink: 45\nAfter Drink: 25\nAfter Drunk: 45",
                MustContain = ["void Drink(int hp)", "int Drunk(int hp)", "health = Drunk(health);"],
                MustNotContain = ["45"],
                Hint = "Drink's hp is its own copy of the number, so adding to it can't reach health. Drunk hands its answer back, and the caller stores it.",
                Solution = """
                    int health = 25;
                    Drink(health);
                    Console.WriteLine($"After Drink: {health}");
                    health = Drunk(health);
                    Console.WriteLine($"After Drunk: {health}");

                    void Drink(int hp)
                    {
                        hp += 20;
                        Console.WriteLine($"Inside Drink: {hp}");
                    }

                    int Drunk(int hp) => hp + 20;
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Elements and arrays",
                Prompt = """
                    Without looking back, write a program that makes an int array `party` holding 30 and 45. Copy its first element into an int with `int first = party[0];`, then set `party[0]` to 0. Next, write `int[] same = party;` and set `same[1]` to 5. Print:

                    ```text
                    first: 30
                    party[0]: 0
                    party[1]: 5
                    ```
                    """,
                ExpectedOutput = "first: 30\nparty[0]: 0\nparty[1]: 5",
                MustContain = ["int first = party[0];", "int[] same = party;"],
                Hint = "Reading an element copies the int out, so first keeps 30. An array is a reference type, so same and party are one array.",
                Solution = """
                    int[] party = [30, 45];
                    int first = party[0];
                    party[0] = 0;
                    int[] same = party;
                    same[1] = 5;
                    Console.WriteLine($"first: {first}");
                    Console.WriteLine($"party[0]: {party[0]}");
                    Console.WriteLine($"party[1]: {party[1]}");
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The trainer's notebook",
                Prompt = """
                    The trainer notes Ayla's stats before training, but the note changes along with her, because Stats is a class and start is a second name for the same object. A tuple is a value type, so replace the class with a tuple: `var stats = (Might: 10, Vigour: 8);`. Delete the class, and the rest of the program can stay as it is:

                    ```text
                    Start: 10 might, 8 vigour
                    Now: 12 might, 9 vigour
                    ```
                    """,
                StarterCode = """
                    var stats = new Stats();
                    var start = stats;
                    stats.Might += 2;
                    stats.Vigour += 1;
                    Console.WriteLine($"Start: {start.Might} might, {start.Vigour} vigour");
                    Console.WriteLine($"Now: {stats.Might} might, {stats.Vigour} vigour");

                    class Stats
                    {
                        public int Might { get; set; } = 10;
                        public int Vigour { get; set; } = 8;
                    }
                    """,
                ExpectedOutput = "Start: 10 might, 8 vigour\nNow: 12 might, 9 vigour",
                MustContain = ["(Might: 10, Vigour: 8)", "var start = stats;"],
                MustNotContain = ["class Stats"],
                Hint = "A tuple's elements are named in the brackets, and you read and change them with a dot, just like the properties were. var start = stats then copies both values.",
                Solution = """
                    var stats = (Might: 10, Vigour: 8);
                    var start = stats;
                    stats.Might += 2;
                    stats.Vigour += 1;
                    Console.WriteLine($"Start: {start.Might} might, {start.Vigour} vigour");
                    Console.WriteLine($"Now: {stats.Might} might, {stats.Vigour} vigour");
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ask .NET",
                Prompt = """
                    Write a program with an int `gold` of 12, a bool `open` that's true, a string `name` of `Ayla`, a char `rune` of `x` and a string array `bag` holding `rope`. For each, print whether its type is a value type, using GetType().IsValueType:

                    ```text
                    int: True
                    bool: True
                    string: False
                    char: True
                    string[]: False
                    ```
                    """,
                ExpectedOutput = "int: True\nbool: True\nstring: False\nchar: True\nstring[]: False",
                MustContain = ["IsValueType"],
                MustNotContain = ["True", "False"],
                Hint = "Each line is the same shape: the type's name, a colon, then {variable.GetType().IsValueType} inside an interpolated string.",
                Solution = """
                    int gold = 12;
                    bool open = true;
                    string name = "Ayla";
                    char rune = 'x';
                    string[] bag = ["rope"];

                    Console.WriteLine($"int: {gold.GetType().IsValueType}");
                    Console.WriteLine($"bool: {open.GetType().IsValueType}");
                    Console.WriteLine($"string: {name.GetType().IsValueType}");
                    Console.WriteLine($"char: {rune.GetType().IsValueType}");
                    Console.WriteLine($"string[]: {bag.GetType().IsValueType}");
                    """,
            },
            new Exercise
            {
                Id = "2.11.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "What the fight cost",
                Prompt = """
                    Write `class Hero(string name, int health)` with a read-only `Name`, a `Health` that only Hero can set, and a method `TakeHit(int damage)` that lowers Health but never below 0.

                    Make Ayla with 50 health and Bram with 40. Before the fight, note each one's health in an int. Ayla takes hits of 12 and 9, and Bram takes one of 45. Then write a method `Report(Hero hero, int before)` and use it to print what the fight cost each of them:

                    ```text
                    Ayla lost 21 health (50 -> 29)
                    Bram lost 40 health (40 -> 0)
                    ```
                    """,
                ExpectedOutput = "Ayla lost 21 health (50 -> 29)\nBram lost 40 health (40 -> 0)",
                MustContain = ["class Hero(string name, int health)", "Report(Hero hero, int before)"],
                MustNotContain = ["21", "29"],
                Hint = "Copy ayla.Health into an int before any hits. That int keeps its number while the hero's Health goes down. Math.Max(0, ...) keeps Health from going below 0.",
                Solution = """
                    var ayla = new Hero("Ayla", 50);
                    var bram = new Hero("Bram", 40);
                    int aylaBefore = ayla.Health;
                    int bramBefore = bram.Health;

                    ayla.TakeHit(12);
                    ayla.TakeHit(9);
                    bram.TakeHit(45);

                    Report(ayla, aylaBefore);
                    Report(bram, bramBefore);

                    void Report(Hero hero, int before)
                    {
                        Console.WriteLine($"{hero.Name} lost {before - hero.Health} health ({before} -> {hero.Health})");
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage)
                        {
                            Health = Math.Max(0, Health - damage);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.1.d1",
                Prompt = "Ayla drinks a potion that heals 20, so this should print `Health: 45`, but it prints `Health: 25`. Heal changes its own copy of the number. Make Heal return the new health, and store what it returns.",
                BrokenCode = """
                    int health = 25;
                    Heal(health, 20);
                    Console.WriteLine($"Health: {health}");

                    void Heal(int current, int amount)
                    {
                        current += amount;
                    }
                    """,
                ExpectedOutput = "Health: 45",
                Hint = "An int parameter is a copy. Give Heal the return type int, return current + amount, and write health = Heal(health, 20);.",
                Solution = """
                    int health = 25;
                    health = Heal(health, 20);
                    Console.WriteLine($"Health: {health}");

                    int Heal(int current, int amount) => current + amount;
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a variable of a value type hold?",
                null,
                ["The value itself", "A reference to an object somewhere else", "The name of its type", "Nothing until it's made with new"],
                0,
                "That's what makes it a value type. A variable of a reference type holds a reference instead."),
            new QuizQuestion(
                "After these lines, what is a?",
                "int a = 5;\nint b = a;\nb = 9;",
                ["5", "9", "14", "It depends on which line ran last"],
                0,
                "b = a copied the number 5 into b. Setting b to 9 afterwards changes only b."),
            new QuizQuestion(
                "Which of these is a value type?",
                null,
                ["DateTime", "string", "int[]", "A class you wrote"],
                0,
                "DateTime is a value type, like TimeSpan and DateOnly. string, every array and every class are reference types."),
            new QuizQuestion(
                "Why doesn't a method that adds to its int parameter change the caller's variable?",
                null,
                ["The method gets its own copy of the number", "Methods can't change ints at all", "The caller's variable is readonly", "Parameters are always null"],
                0,
                "Passing an argument copies it. For an int, that's the number itself, so the method changes its own copy. Return the new value, or use ref."),
            new QuizQuestion(
                "Which line keeps a real record of a hero's health before a fight?",
                null,
                ["int before = hero.Health;", "Hero before = hero;", "var before = hero;", "Hero before = new Hero();"],
                0,
                "Health is an int, so copying it copies the number. The other lines copy a reference to the same hero, or make a different hero altogether."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.1.c1", "What is a value type?", "A type whose variables hold the value itself, such as int, double, bool, char, enums and tuples."),
            new RecapCard("2.11.1.c2", "What does b = a copy?", "Whatever a holds: the value itself for a value type, or a reference for a reference type, so both then name one object."),
            new RecapCard("2.11.1.c3", "Why can't a plain int be null?", "Its variable holds the number itself, so there's always a number. int? adds room for null."),
            new RecapCard("2.11.1.c4", "How do you ask whether a value's type is a value type?", "value.GetType().IsValueType gives True or False."),
        ],
    };

    private static LessonContent TheStackAndTheHeap() => new()
    {
        LessonId = "2.11.2",
        Concept = """
            Lesson 1.14.3 showed the **call stack**: one frame for each method call that's running, holding its parameters and local variables. And since unit 2.1 you've made objects that carry on long after the method that made them has finished. Both happen because a running program keeps its data in two areas of memory.

            The **stack** is memory for the local variables of the methods running now. It's the call stack, seen as memory: each call's **stack frame** is a block of it, made when the call starts and cleared as the method returns.

            The **heap** is memory for objects. Every object of a class lives there, which means everything you've made with new so far, and so do arrays and strings. An object stays on the heap for as long as something refers to it, however many methods start and finish meanwhile.

            When nothing refers to an object any more, no code can ever reach it again. The **garbage collector** is the part of .NET that finds objects like that and frees their memory, so it can be used again. It runs when .NET decides, not when you ask, and you never free memory yourself.

            **Why it matters.** It explains things you've already seen: why a method can make a hero and hand it back, why a local variable forgets its value between calls (lesson 1.7.7), and why copying a value gives you your own while copying a reference shares one object.

            Think of a busy inn. Each traveller who comes in gets a tray at the counter for their things, and when they leave, the tray is cleared for the next one. That's the stack. The storeroom out the back is the heap: a crate stays there, with a ticket, for as long as anyone holds a ticket for it. Every so often the storekeeper clears out the crates nobody holds a ticket for. That's the garbage collector.

            **An object outlives its method:**

            ```
            var ayla = MakeHero("Ayla");
            Console.WriteLine($"{ayla.Name}: {ayla.Health} health");

            Hero MakeHero(string name)
            {
                int health = 50;
                var hero = new Hero(name, health);
                return hero;
            }

            class Hero(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; } = health;
            }
            ```

            ```text
            Ayla: 50 health
            ```

            **Step by step:**

            1. Calling MakeHero puts a frame on the stack, with room for name, health and hero.
            2. health is an int, a value type, so the 50 sits right there in the frame.
            3. `new Hero(name, health)` makes the object on the heap. Its Health is part of the object, so that 50 is on the heap too. hero, in the frame, holds a reference to the object.
            4. `return hero;` copies the reference out to the caller, which keeps it in ayla.
            5. The frame is cleared, with name, health and hero in it. The object was never in the frame, so it isn't touched, and ayla still refers to it.

            **A value lives wherever its variable is:**

            - A local variable or parameter lives in its method's frame, on the stack. For a value type, that's the value; for a reference type, a reference.
            - A field lives inside its object, on the heap. Hero's Health is an int, but it's inside the hero.
            - An array's elements live inside the array, on the heap. An int[] keeps its numbers there.

            You'll hear people say "value types live on the stack". It's only half true: value types live wherever their variable is, and that's often inside an object.

            **The rules:**

            1. Each call gets a frame on the stack for its parameters and local variables. When it returns, the frame goes, with everything in it.
            2. Objects, arrays and strings live on the heap.
            3. A variable holds its value where the variable is: a local in its frame, a field inside its object.
            4. An object stays on the heap while something refers to it. After that, the garbage collector frees it, at a moment you don't choose.

            **Common mistakes:**

            - Keeping a count in a local variable and expecting it to grow between calls. Each call gets a fresh frame. Keep it in a field, inside an object.
            - Handing a method a variable and expecting it to put a new object in it. The parameter is a copy of the reference, in the method's frame, and it's gone when the method returns. Return the new object instead.
            - Recursion that never stops. Every call adds a frame, and the stack is far smaller than the heap, so it runs out: a stack overflow (lesson 1.14.4).
            """,
        UnderTheHood = """
            **How the garbage collector finds garbage.** It starts from every reference it can see in the frames on the stack and in static fields. It follows each one to its object, then follows the references inside that object, and so on, marking everything it reaches. Whatever it didn't reach can never be used again, so its memory is freed.

            **Tidying as it goes.** It can also slide the objects that are left closer together, so the free memory is in one piece, and then update every reference to point at each object's new place. That's one more reason C# never shows you an object's address: it might not stay put.

            **Young and old.** Most objects are needed only briefly, such as a string made for one message. So .NET checks new objects often and objects that have survived a while much less often, which keeps each check short. Each check still pauses your program for a moment. That's nothing for a game that makes a few objects a turn, but making thousands every frame can cause stutters, which is why games try not to. Unit 14.2 comes back to all of this in depth.

            **Exceptions.** A few local variables are kept on the heap instead of in a frame, so they can outlive the call, such as those used inside a lambda (unit 3.6). You don't need to think about that yet.
            """,
        Examples =
        [
            new WorkedExample(
                "A hero made in a method",
                """
                var ayla = MakeHero("Ayla");
                Console.WriteLine($"{ayla.Name}: {ayla.Health} health");

                Hero MakeHero(string name)
                {
                    int health = 50;
                    var hero = new Hero(name, health);
                    return hero;
                }

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                """
                This prints `Ayla: 50 health`.

                MakeHero's frame holds name, health and hero. The Hero object itself is made on the heap, and hero holds a reference to it. `return hero;` copies that reference out into ayla. Then MakeHero's frame is cleared, but the object was never in it, so it carries on, and ayla can still use it.

                **Try this:** call MakeHero twice, for Ayla and Bram, into two variables. Each call has its own frame and makes its own object, so you get two heroes.
                """),
            new WorkedExample(
                "A frame forgets, an object remembers",
                """
                var tally = new Tally();
                CountLocal();
                CountLocal();
                tally.Count();
                tally.Count();

                void CountLocal()
                {
                    int kills = 0;
                    kills++;
                    Console.WriteLine($"Local kills: {kills}");
                }

                class Tally
                {
                    private int _kills = 0;

                    public void Count()
                    {
                        _kills++;
                        Console.WriteLine($"Tally kills: {_kills}");
                    }
                }
                """,
                """
                This prints:

                ```text
                Local kills: 1
                Local kills: 1
                Tally kills: 1
                Tally kills: 2
                ```

                kills is a local variable, so it lives in CountLocal's frame. Each call gets a new frame, starts kills at 0 and counts to 1, and the frame is cleared at the end. `_kills` is a field, so it lives inside the Tally object on the heap. The object stays put between calls, so the count keeps growing.

                **Try this:** make a second Tally and count with it once. It prints `Tally kills: 1`, because it's a separate object with its own field.
                """),
            new WorkedExample(
                "A field lives in its object",
                """
                var wolf = new Wolf();
                int health = wolf.Health;
                health -= 10;
                wolf.Health -= 4;
                Console.WriteLine($"Local copy: {health}");
                Console.WriteLine($"Wolf's own: {wolf.Health}");

                class Wolf
                {
                    public int Health { get; set; } = 30;
                }
                """,
                """
                This prints:

                ```text
                Local copy: 20
                Wolf's own: 26
                ```

                The wolf's Health is inside the wolf, on the heap. `int health = wolf.Health;` copies the number into a local variable, in the frame, on the stack. From then on there are two ints in two places. Taking 10 off the local copy leaves the wolf alone, and taking 4 off the wolf's own Health leaves the copy alone.

                **Try this:** add `var same = wolf;` and take 1 off `same.Health`. The wolf's own line goes down to 25: same is a second reference, not a copy of the number.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int[] loot = MakeLoot();
                Console.WriteLine(loot.Length);

                int[] MakeLoot()
                {
                    int[] found = [5, 10, 15];
                    return found;
                }
                """,
                "MakeLoot's frame is cleared when it returns. What does this print?",
                ["3", "0", "Error: found doesn't exist any more", "It crashes, because the array was freed"],
                0,
                "The array is on the heap, not in the frame. Only the variable found was in the frame, and its reference was copied out into loot before the frame went, so the array is still there."),
            new PredictQuestion(
                """
                Visit();
                Visit();

                void Visit()
                {
                    int visits = 0;
                    visits++;
                    Console.WriteLine($"Visits: {visits}");
                }
                """,
                "What does this print?",
                ["Visits: 1 / Visits: 1", "Visits: 1 / Visits: 2", "Visits: 0 / Visits: 1", "Visits: 2 / Visits: 2"],
                0,
                "visits is a local variable, in Visit's frame. Each call gets a new frame, so each starts again at 0."),
            new PredictQuestion(
                """
                var hero = new Hero();
                Console.WriteLine(hero.Gold);

                class Hero
                {
                    public int Gold { get; set; } = 10;
                }
                """,
                "Where is the hero's Gold kept while this runs?",
                ["Inside the hero object, on the heap", "On the stack, because int is a value type", "In hero's frame, next to the reference", "Nowhere until it's read"],
                0,
                "A field lives inside its object, and the object is on the heap. Only the variable hero, holding the reference, is in the frame."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.2.e1",
                Tier = ExerciseTier.Core,
                Title = "A chest from a method",
                Prompt = """
                    Write a class `Chest` with an int property `Gold` that starts at 0 and can be read and set. Write a method `Chest MakeChest(int gold)` that makes a chest in a local variable, sets its Gold, and returns it. Use it to make a chest with 25 gold, and print:

                    ```text
                    The chest holds 25 gold.
                    ```
                    """,
                ExpectedOutput = "The chest holds 25 gold.",
                MustContain = ["Chest MakeChest(int gold)", "return"],
                MustNotContain = ["25 gold"],
                Hint = "Inside MakeChest, make the chest with new, set its Gold from the parameter, and return the variable. The chest is on the heap, so it outlives MakeChest's frame.",
                Solution = """
                    var chest = MakeChest(25);
                    Console.WriteLine($"The chest holds {chest.Gold} gold.");

                    Chest MakeChest(int gold)
                    {
                        var made = new Chest();
                        made.Gold = gold;
                        return made;
                    }

                    class Chest
                    {
                        public int Gold { get; set; } = 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The bell that forgets",
                Prompt = """
                    Write a method `void RingLocal()` with a local int `rings` that starts at 0. It adds one and prints the count, as in `Local rings: 1`. Call it three times.

                    Then write a class `Bell` with a field `private int _rings = 0;` and a method `Ring()` that adds one and prints the count. Make one bell and ring it three times:

                    ```text
                    Local rings: 1
                    Local rings: 1
                    Local rings: 1
                    Bell rings: 1
                    Bell rings: 2
                    Bell rings: 3
                    ```
                    """,
                ExpectedOutput = "Local rings: 1\nLocal rings: 1\nLocal rings: 1\nBell rings: 1\nBell rings: 2\nBell rings: 3",
                MustContain = ["void RingLocal()", "class Bell", "private int _rings"],
                Hint = "RingLocal's rings is made fresh in every call's frame. The bell's _rings is inside the bell, on the heap, so it keeps counting.",
                Solution = """
                    RingLocal();
                    RingLocal();
                    RingLocal();

                    var bell = new Bell();
                    bell.Ring();
                    bell.Ring();
                    bell.Ring();

                    void RingLocal()
                    {
                        int rings = 0;
                        rings++;
                        Console.WriteLine($"Local rings: {rings}");
                    }

                    class Bell
                    {
                        private int _rings = 0;

                        public void Ring()
                        {
                            _rings++;
                            Console.WriteLine($"Bell rings: {_rings}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e3",
                Tier = ExerciseTier.Core,
                Title = "The shrine remembers",
                Prompt = """
                    Each prayer at the shrine should count up. But prayers is a local variable, so it's made fresh in each call's frame and lost when Pray returns. Move it out of Pray into a field, `private int _prayers = 0;`, so the count lives in the shrine object, on the heap. Then it prints:

                    ```text
                    Prayers: 1
                    Prayers: 2
                    Prayers: 3
                    ```
                    """,
                StarterCode = """
                    var shrine = new Shrine();
                    shrine.Pray();
                    shrine.Pray();
                    shrine.Pray();

                    class Shrine
                    {
                        public void Pray()
                        {
                            int prayers = 0;
                            prayers++;
                            Console.WriteLine($"Prayers: {prayers}");
                        }
                    }
                    """,
                ExpectedOutput = "Prayers: 1\nPrayers: 2\nPrayers: 3",
                MustContain = ["private int _prayers"],
                Hint = "Declare the field inside the class but outside Pray. Pray then adds one to the field and prints it.",
                Solution = """
                    var shrine = new Shrine();
                    shrine.Pray();
                    shrine.Pray();
                    shrine.Pray();

                    class Shrine
                    {
                        private int _prayers = 0;

                        public void Pray()
                        {
                            _prayers++;
                            Console.WriteLine($"Prayers: {_prayers}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Stats from a method",
                Prompt = """
                    Without looking back, write a method `int[] RollStats()` that makes an array holding 14, 12 and 9 in a local variable and returns it. Call it, keep the array in `stats`, and print the stats and their total:

                    ```text
                    Stats: 14, 12, 9
                    Total: 35
                    ```
                    """,
                ExpectedOutput = "Stats: 14, 12, 9\nTotal: 35",
                MustContain = ["int[] RollStats()"],
                MustNotContain = ["35"],
                Hint = "RollStats returns the reference; the array itself is on the heap, so it's still there after the frame goes. string.Join(\", \", stats) joins the numbers, and a foreach adds them up.",
                Solution = """
                    int[] stats = RollStats();
                    int total = 0;
                    foreach (int stat in stats)
                    {
                        total += stat;
                    }

                    Console.WriteLine($"Stats: {string.Join(", ", stats)}");
                    Console.WriteLine($"Total: {total}");

                    int[] RollStats()
                    {
                        int[] rolled = [14, 12, 9];
                        return rolled;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Reforged, but not for you",
                Prompt = """
                    Reforge should give Ayla a new sword with 12 damage. But it puts the new sword in its parameter, which lives in Reforge's frame and is gone when the method returns, so the caller's sword still refers to the old one. Make Reforge take no parameters and return a new sword with 12 damage, and store it with `sword = Reforge();`:

                    ```text
                    Damage: 12
                    ```
                    """,
                StarterCode = """
                    var sword = new Sword(7);
                    Reforge(sword);
                    Console.WriteLine($"Damage: {sword.Damage}");

                    void Reforge(Sword old)
                    {
                        old = new Sword(12);
                    }

                    class Sword(int damage)
                    {
                        public int Damage { get; } = damage;
                    }
                    """,
                ExpectedOutput = "Damage: 12",
                MustContain = ["sword = Reforge();"],
                Hint = "Give Reforge the return type Sword and return new Sword(12). The caller stores the reference it hands back.",
                Solution = """
                    var sword = new Sword(7);
                    sword = Reforge();
                    Console.WriteLine($"Damage: {sword.Damage}");

                    Sword Reforge() => new Sword(12);

                    class Sword(int damage)
                    {
                        public int Damage { get; } = damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Where the gold lives",
                Prompt = """
                    Write a class `Chest` with an int property `Gold` that starts at 30 and can be read and set. Write a method `int Loot(Chest target)` that copies the chest's gold into a local with `int found = target.Gold;`, sets the chest's Gold to 0, and returns found.

                    Make a chest and an int purse of 5. Add what Loot returns to the purse, and print:

                    ```text
                    Chest: 0 gold
                    Purse: 35 gold
                    ```
                    """,
                ExpectedOutput = "Chest: 0 gold\nPurse: 35 gold",
                MustContain = ["int Loot(Chest target)", "int found = target.Gold;"],
                MustNotContain = ["35"],
                Hint = "found is a copy of the number, in Loot's frame, so setting the chest's Gold to 0 afterwards leaves found at 30. Return it, and add it to the purse with +=.",
                Solution = """
                    var chest = new Chest();
                    int purse = 5;
                    purse += Loot(chest);
                    Console.WriteLine($"Chest: {chest.Gold} gold");
                    Console.WriteLine($"Purse: {purse} gold");

                    int Loot(Chest target)
                    {
                        int found = target.Gold;
                        target.Gold = 0;
                        return found;
                    }

                    class Chest
                    {
                        public int Gold { get; set; } = 30;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Counting frames",
                Prompt = """
                    Each call of a method is one frame on the stack. Write a recursive method `int Frames(int floor)` that returns 1 when floor is 0, and otherwise 1 plus `Frames(floor - 1)`, so it counts the frames a climb down to floor 0 uses. Print:

                    ```text
                    From floor 3: 4 frames
                    From floor 10: 11 frames
                    ```
                    """,
                ExpectedOutput = "From floor 3: 4 frames\nFrom floor 10: 11 frames",
                MustContain = ["int Frames(int floor)", "Frames(floor - 1)"],
                MustNotContain = ["11"],
                Hint = "The base case, floor 0, is one frame. Every other call is its own frame plus however many the call below it uses.",
                Solution = """
                    Console.WriteLine($"From floor 3: {Frames(3)} frames");
                    Console.WriteLine($"From floor 10: {Frames(10)} frames");

                    int Frames(int floor)
                    {
                        if (floor == 0)
                        {
                            return 1;
                        }

                        return 1 + Frames(floor - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The recruiting office",
                Prompt = """
                    Write `class Hero(string name, int level, int health)` with read-only `Name`, `Level` and `Health`. Write a method `Hero Recruit(string name, int level)` that works out the health as 50 + level × 14 in a local variable, and returns a new hero.

                    Recruit Ayla at level 3, Bram at level 5 and Cole at level 1 into a `Hero[]` made with `new Hero[3]`, using a loop over a names array and a levels array. Then print each hero, and the party's total health:

                    ```text
                    Ayla, level 3: 92 health
                    Bram, level 5: 120 health
                    Cole, level 1: 64 health
                    Party strength: 276
                    ```
                    """,
                ExpectedOutput = "Ayla, level 3: 92 health\nBram, level 5: 120 health\nCole, level 1: 64 health\nParty strength: 276",
                MustContain = ["Hero Recruit(string name, int level)", "new Hero["],
                MustNotContain = ["92", "120", "64", "276"],
                Hint = "Each call to Recruit gets its own frame and makes its own hero on the heap. The array keeps a reference to each, so they all outlive the calls.",
                Solution = """
                    string[] names = ["Ayla", "Bram", "Cole"];
                    int[] levels = [3, 5, 1];
                    Hero[] party = new Hero[names.Length];

                    for (int i = 0; i < party.Length; i++)
                    {
                        party[i] = Recruit(names[i], levels[i]);
                    }

                    int strength = 0;
                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}: {hero.Health} health");
                        strength += hero.Health;
                    }

                    Console.WriteLine($"Party strength: {strength}");

                    Hero Recruit(string name, int level)
                    {
                        int health = 50 + level * 14;
                        return new Hero(name, level, health);
                    }

                    class Hero(string name, int level, int health)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                        public int Health { get; } = health;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.2.d1",
                Prompt = "Hit should take 10 from the wolf, so this should print `The wolf has 20 health.`, but it prints 30. health is a copy of the number, in Hit's frame on the stack, while the wolf's own Health is inside the wolf, on the heap. Change the wolf's Health itself.",
                BrokenCode = """
                    var wolf = new Wolf();
                    Hit(wolf, 10);
                    Console.WriteLine($"The wolf has {wolf.Health} health.");

                    void Hit(Wolf target, int damage)
                    {
                        int health = target.Health;
                        health -= damage;
                    }

                    class Wolf
                    {
                        public int Health { get; set; } = 30;
                    }
                    """,
                ExpectedOutput = "The wolf has 20 health.",
                Hint = "target refers to the wolf on the heap, so target.Health -= damage; changes the wolf. The local copy isn't needed at all.",
                Solution = """
                    var wolf = new Wolf();
                    Hit(wolf, 10);
                    Console.WriteLine($"The wolf has {wolf.Health} health.");

                    void Hit(Wolf target, int damage)
                    {
                        target.Health -= damage;
                    }

                    class Wolf
                    {
                        public int Health { get; set; } = 30;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is kept on the stack?",
                null,
                ["The parameters and local variables of the methods running now", "Every object made with new", "Every value of a value type, wherever it's declared", "Objects that nothing refers to any more"],
                0,
                "Each running call has a frame on the stack holding its parameters and locals. Objects are on the heap."),
            new QuizQuestion(
                "When does the garbage collector free an object?",
                null,
                ["Some time after nothing refers to it any more", "As soon as the method that made it returns", "When you call a method to free it", "Never: objects last until the program ends"],
                0,
                "An object is kept while something refers to it. Once nothing does, .NET frees it at a moment it chooses."),
            new QuizQuestion(
                "A Hero object has an int field Gold. Where is that int kept?",
                null,
                ["Inside the hero object, on the heap", "On the stack, because int is a value type", "In a separate object of its own", "In the frame of the method that made the hero"],
                0,
                "A value lives wherever its variable is, and a field is part of its object."),
            new QuizQuestion(
                "Why can the caller still use an array after the method that made it returns?",
                "int[] MakeLoot()\n{\n    int[] found = [5, 10, 15];\n    return found;\n}",
                ["The array is on the heap, and the returned reference still refers to it", "Frames are kept until the program ends", "return makes a copy of every element in the caller's frame", "The garbage collector keeps every array"],
                0,
                "Only found was in the frame. The array is on the heap, and the reference handed back keeps it alive."),
            new QuizQuestion(
                "What happens to a method's local variables when it returns?",
                null,
                ["Its frame is cleared, and they go with it", "They keep their values for the next call", "The garbage collector frees them later", "They move to the heap"],
                0,
                "Locals live in the call's frame, and the frame goes as the method returns. That's why a local forgets its value between calls."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.2.c1", "What is the stack?", "Memory for the local variables and parameters of the methods running now. Each call's frame is cleared as it returns."),
            new RecapCard("2.11.2.c2", "What is the heap?", "Memory for objects, arrays and strings. An object stays there while something refers to it."),
            new RecapCard("2.11.2.c3", "What does the garbage collector do?", "It finds objects that nothing refers to any more and frees their memory, at a time .NET chooses."),
            new RecapCard("2.11.2.c4", "Do value types always live on the stack?", "No. A value lives wherever its variable is: a local in its frame, a field inside its object on the heap."),
        ],
    };

    private static LessonContent Structs() => new()
    {
        LessonId = "2.11.3",
        Concept = """
            So far, every value type you've used was written by someone else: int, bool, enums, tuples, DateTime. You can write your own. A **struct** is a value type you declare yourself: like a small class, but a variable of it holds the value itself, not a reference to an object somewhere else.

            **Why you'd want one.** A map is full of positions: where the hero stands, where the camp is, where each wolf prowls. A position is two numbers that belong together, X and Y. Two positions with the same numbers are the same place, and nobody asks which (2, 3) you meant. It's a value, like a number, so it should be a value type.

            Think of coins and people. Two silver coins are interchangeable: swap them, and nobody can tell or cares. Two heroes with the same name and health are still two people. Values are like coins; things with an identity, like heroes, are like people, and they stay classes.

            **Your first struct:**

            ```
            var camp = new Position(2, 3);
            Console.WriteLine($"Camp at ({camp.X}, {camp.Y})");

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

            ```text
            Camp at (2, 3)
            ```

            **Piece by piece:**

            - `struct Position` declares a struct, just as `class` declares a class. Inside go the same kinds of member as in a class.
            - X and Y are auto-properties, as in lesson 2.3.3. They can be set from outside, which lesson 2.11.4 shows the trouble with and lesson 2.11.5 fixes.
            - The constructor works exactly like a class's, from lesson 2.4.1. A primary constructor works too, as in `struct Position(int x, int y)`.
            - `new Position(2, 3)` runs the constructor. With a struct, new doesn't make an object on the heap: it makes the value, and camp holds it right where camp is.

            **Everything a class has, nearly.** Fields, properties, computed properties, methods and a ToString override all work as they do in a class. A struct can implement interfaces, too.

            **Zeros, never null.** `new Position()`, with no arguments, gives a position whose fields are all at their default, (0, 0), without running your constructor. A new array is the same: `new Position[3]` holds three (0, 0) positions, not three nulls, because each element holds a position itself. And like an int, a Position variable can't be null; `Position?` can (lesson 2.5.5).

            **The rules:**

            1. Write struct where you'd write class.
            2. Members work as in a class: fields, properties, constructors, methods, ToString.
            3. A struct can implement interfaces.
            4. No inheritance: a struct can't derive from a class or another struct, and nothing can derive from a struct.
            5. `new Position()` and new arrays give values with every field at its default.
            6. `==` doesn't work on a struct you write. Compare its properties. Unit 2.12's record structs and unit 2.14's operators both fix that.

            **Common mistakes:**

            - Deriving from a class: `struct Herb : Item`, where Item is a class, is **CS0527**, Type 'Item' in interface list is not an interface. Only interfaces can go after a struct's colon.
            - Deriving from a struct: `class Elite : Position` is **CS0509**, 'Elite': cannot derive from sealed type 'Position'.
            - Comparing with `==`: `if (camp == home)` is **CS0019**, Operator '==' cannot be applied to operands of type 'Position' and 'Position'. Compare X and Y, or write a method that does.
            """,
        UnderTheHood = """
            **Just the fields.** A struct value is its fields side by side, and nothing else. A Position holding two ints is 8 bytes. An object of a class carries some hidden bookkeeping too, such as which class it was made from, and it lives apart from the variables that refer to it.

            **Arrays of structs.** An array of 1,000 Positions is one object on the heap, holding 8,000 bytes of positions in a row. An array of 1,000 objects of a class holds 1,000 references, each to a separate object elsewhere on the heap, each one more thing for the garbage collector to track. That's why games keep positions, colours and other small values in structs.

            **One family after all.** Every struct derives from a class called System.ValueType, which derives from object, and C# marks every struct sealed, which is why nothing can derive from one. This is the route lesson 2.8.9 promised: int is a struct that .NET's makers wrote, so it has ToString and GetType like everything else. How a value becomes an object when one is needed is lesson 2.11.6.

            **Older code.** Before C# 11, in 2022, a struct's constructor had to set every field and property. Now any it leaves alone start at their default, but setting them all is still the clearest.
            """,
        Examples =
        [
            new WorkedExample(
                "A position",
                """
                var camp = new Position(2, 3);
                Console.WriteLine($"Camp at ({camp.X}, {camp.Y})");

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
                """,
                """
                This prints `Camp at (2, 3)`.

                Position is declared with struct instead of class, and otherwise looks just like a class with two auto-properties and a constructor. `new Position(2, 3)` runs the constructor, and camp holds the position itself: two ints, side by side, in camp's own place in the frame.

                **Try this:** change struct to class and run it again. The output doesn't change, because nothing here copies the position. The next lesson shows where the difference bites.
                """),
            new WorkedExample(
                "Coins that print themselves",
                """
                var purse = new Coins(12, 30);
                Console.WriteLine($"Purse: {purse}");
                Console.WriteLine($"In silver: {purse.InSilver}");

                struct Coins
                {
                    public int Gold { get; set; }
                    public int Silver { get; set; }

                    public Coins(int gold, int silver)
                    {
                        Gold = gold;
                        Silver = silver;
                    }

                    public int InSilver => Gold * 100 + Silver;

                    public override string ToString() => $"{Gold} gold, {Silver} silver";
                }
                """,
                """
                This prints:

                ```text
                Purse: 12 gold, 30 silver
                In silver: 1230
                ```

                A struct can have a computed property (lesson 2.3.6) and a ToString override (lesson 2.8.9), just like a class. A gold piece is worth 100 silver here, so 12 gold and 30 silver is 1,230 silver. The interpolation calls the struct's own ToString.

                **Try this:** take out the ToString override. The first line becomes `Purse: Coins`, the type's name, just as an object of a class without one prints its class's name.
                """),
            new WorkedExample(
                "Zeros, not nulls",
                """
                Position[] marks = new Position[3];
                marks[1] = new Position(4, 7);
                foreach (Position mark in marks)
                {
                    Console.WriteLine(mark);
                }

                var nowhere = new Position();
                Console.WriteLine($"nowhere: {nowhere}");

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
                This prints:

                ```text
                (0, 0)
                (4, 7)
                (0, 0)
                nowhere: (0, 0)
                ```

                `new Position[3]` makes an array whose elements each hold a position, starting at (0, 0). Only the middle one is changed. An array of a class would start with three nulls instead, and printing their X would stop the program.

                `new Position()` with no arguments doesn't run the constructor at all: it's a position with every field at its default.

                **Try this:** set `marks[2] = new Position(9, 9);` before the loop, and predict the output first.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var spot = new Position();
                Console.WriteLine($"{spot.X}, {spot.Y}");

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
                """,
                "What does this print?",
                ["0, 0", "Error: Position has no constructor without parameters", "It stops with a NullReferenceException", "Nothing: spot is null"],
                0,
                "new with no arguments always works for a struct. It doesn't run your constructor; it gives a position with every field at its default."),
            new PredictQuestion(
                """
                abstract class Monster
                {
                    public abstract void Roar();
                }

                struct Wolf : Monster
                {
                    public override void Roar() => Console.WriteLine("Awoo!");
                }
                """,
                "What does the compiler say?",
                ["Error CS0527: Monster isn't an interface", "Nothing: Wolf is a kind of Monster", "Error CS0509: Monster is sealed", "Warning: Roar hides Monster's Roar"],
                0,
                "A struct can't derive from a class. Only interfaces can go after a struct's colon, so the compiler complains that Monster isn't one."),
            new PredictQuestion(
                """
                var home = new Position(1, 1);
                var camp = new Position(1, 1);
                Console.WriteLine(home == camp);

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
                """,
                "What happens?",
                ["Error CS0019: == can't be used on two Positions", "It prints True", "It prints False", "It stops when == runs"],
                0,
                "A struct you write has no == until it's given one. Compare the properties instead: home.X == camp.X && home.Y == camp.Y."),
            new PredictQuestion(
                """
                Position[] path = new Position[2];
                Console.WriteLine(path[1].Y);

                struct Position
                {
                    public int X { get; set; }
                    public int Y { get; set; }
                }
                """,
                "What does this print?",
                ["0", "It stops with a NullReferenceException", "Nothing: the element is null", "Error: path[1] was never set"],
                0,
                "Each element of a struct array holds a value, not a reference, and a new array's values have every field at its default. There's no null to trip over."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Your first struct",
                Prompt = """
                    Write a struct `Position` with int auto-properties `X` and `Y` and a constructor that sets them. Make the shrine's position, (4, 7), and print:

                    ```text
                    Shrine at (4, 7)
                    ```
                    """,
                ExpectedOutput = "Shrine at (4, 7)",
                MustContain = ["struct Position", "new Position(4, 7)"],
                Hint = "It looks exactly like a class with two properties and a constructor, with struct instead of class.",
                Solution = """
                    var shrine = new Position(4, 7);
                    Console.WriteLine($"Shrine at ({shrine.X}, {shrine.Y})");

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
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A purse of coins",
                Prompt = """
                    Write a struct `Coins` with int auto-properties `Gold` and `Silver`, a constructor that sets them, and a method `Describe()` that prints them. Make a purse of 12 gold and 30 silver, and describe it:

                    ```text
                    12 gold, 30 silver
                    ```
                    """,
                ExpectedOutput = "12 gold, 30 silver",
                MustContain = ["struct Coins", "Describe()"],
                MustNotContain = ["12 gold"],
                Hint = "Describe is an ordinary method inside the struct. It can use Gold and Silver directly, as a class's method uses its own properties.",
                Solution = """
                    var purse = new Coins(12, 30);
                    purse.Describe();

                    struct Coins
                    {
                        public int Gold { get; set; }
                        public int Silver { get; set; }

                        public Coins(int gold, int silver)
                        {
                            Gold = gold;
                            Silver = silver;
                        }

                        public void Describe()
                        {
                            Console.WriteLine($"{Gold} gold, {Silver} silver");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e3",
                Tier = ExerciseTier.Core,
                Title = "Print it properly",
                Prompt = """
                    This prints `Camp: Position`, because a struct without its own ToString gives its type's name. Override ToString so that a position gives its X and Y in brackets:

                    ```text
                    Camp: (2, 3)
                    ```
                    """,
                StarterCode = """
                    var camp = new Position(2, 3);
                    Console.WriteLine($"Camp: {camp}");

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
                    """,
                ExpectedOutput = "Camp: (2, 3)",
                MustContain = ["public override string ToString()"],
                Hint = "It's the same override as in a class, from lesson 2.8.9: public override string ToString() => $\"({X}, {Y})\";",
                Solution = """
                    var camp = new Position(2, 3);
                    Console.WriteLine($"Camp: {camp}");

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
                Id = "2.11.3.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Zeros, not nulls",
                Prompt = """
                    Write the Position struct with X, Y, a constructor and a ToString that gives `(X, Y)`. Make an array of 3 positions with `new Position[3]`, put `new Position(2, 5)` in the middle element, and print every element with a foreach:

                    ```text
                    (0, 0)
                    (2, 5)
                    (0, 0)
                    ```
                    """,
                ExpectedOutput = "(0, 0)\n(2, 5)\n(0, 0)",
                MustContain = ["struct Position", "new Position[3]", "foreach"],
                Hint = "Each element of a new struct array is a position with every field at 0, so there are no nulls to check for. The middle element is index 1.",
                Solution = """
                    Position[] marks = new Position[3];
                    marks[1] = new Position(2, 5);
                    foreach (Position mark in marks)
                    {
                        Console.WriteLine(mark);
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
                Id = "2.11.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A damage range",
                Prompt = """
                    Without looking back, write a struct `DamageRange` with int auto-properties `Min` and `Max`, a constructor, a computed property `double Average` that gives the number halfway between them, and a ToString that gives them as `4-10`. Make a dagger's range of 4 to 10, and print:

                    ```text
                    Dagger: 4-10 (average 7)
                    ```
                    """,
                ExpectedOutput = "Dagger: 4-10 (average 7)",
                MustContain = ["struct DamageRange", "double Average"],
                MustNotContain = ["average 7", "4-10"],
                Hint = "Divide by 2.0, not 2, so the average is a double: (Min + Max) / 2.0. A double of 7 prints as 7.",
                Solution = """
                    var dagger = new DamageRange(4, 10);
                    Console.WriteLine($"Dagger: {dagger} (average {dagger.Average})");

                    struct DamageRange
                    {
                        public int Min { get; set; }
                        public int Max { get; set; }

                        public DamageRange(int min, int max)
                        {
                            Min = min;
                            Max = max;
                        }

                        public double Average => (Min + Max) / 2.0;

                        public override string ToString() => $"{Min}-{Max}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A struct keeps a promise",
                Prompt = """
                    Write an interface `ISellable` that promises a read-only string `Name` and a read-only int `Price`. Write a struct `Herb` that implements it, with both set by a constructor, and a class `Sword` that implements it with the name `sword` and a price of 40.

                    Write a method `void Offer(ISellable item)` that prints the trader's offer, and offer a herb called moonleaf worth 6, then a sword:

                    ```text
                    The trader offers 6 gold for the moonleaf.
                    The trader offers 40 gold for the sword.
                    ```
                    """,
                ExpectedOutput = "The trader offers 6 gold for the moonleaf.\nThe trader offers 40 gold for the sword.",
                MustContain = ["interface ISellable", "struct Herb : ISellable", "void Offer(ISellable item)"],
                Hint = "A struct implements an interface the same way a class does: a colon, the interface's name, and every member it promises.",
                Solution = """
                    Offer(new Herb("moonleaf", 6));
                    Offer(new Sword());

                    void Offer(ISellable item)
                    {
                        Console.WriteLine($"The trader offers {item.Price} gold for the {item.Name}.");
                    }

                    interface ISellable
                    {
                        string Name { get; }
                        int Price { get; }
                    }

                    struct Herb : ISellable
                    {
                        public string Name { get; }
                        public int Price { get; }

                        public Herb(string name, int price)
                        {
                            Name = name;
                            Price = price;
                        }
                    }

                    class Sword : ISellable
                    {
                        public string Name { get; } = "sword";
                        public int Price { get; } = 40;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Same place?",
                Prompt = """
                    This won't run: **CS0019**, Operator '==' cannot be applied to operands of type 'Position' and 'Position'. A struct you write has no `==`. Give Position a method `bool SameAs(Position other)` that's true when both X and Y match, and use it in the if:

                    ```text
                    Ayla has reached the shrine.
                    ```
                    """,
                StarterCode = """
                    var ayla = new Position(3, 2);
                    var shrine = new Position(3, 2);

                    if (ayla == shrine)
                    {
                        Console.WriteLine("Ayla has reached the shrine.");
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
                    }
                    """,
                ExpectedOutput = "Ayla has reached the shrine.",
                MustContain = ["bool SameAs(Position other)", "ayla.SameAs(shrine)"],
                Hint = "Inside SameAs, X and Y are this position's, and other.X and other.Y are the other one's. Join the two comparisons with &&.",
                Solution = """
                    var ayla = new Position(3, 2);
                    var shrine = new Position(3, 2);

                    if (ayla.SameAs(shrine))
                    {
                        Console.WriteLine("Ayla has reached the shrine.");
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

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Steps across the map",
                Prompt = """
                    Write a struct `Position` with int auto-properties X and Y, a constructor, and a ToString that gives `(X, Y)`. Give it two methods:

                    - `Position Moved(int dx, int dy)` returns a new position, dx across and dy down from this one.
                    - `int StepsTo(Position other)` gives how many steps it takes to walk there, one square at a time across or up and down: the difference in X plus the difference in Y, each made positive with Math.Abs.

                    Camp is at (1, 1), and a scout starts there. Move the scout by (3, 0), then by (0, 4), printing where it is each time. Then print how many steps it is back to camp:

                    ```text
                    Scout at (1, 1)
                    Scout at (4, 1)
                    Scout at (4, 5)
                    Steps back to camp: 7
                    ```
                    """,
                ExpectedOutput = "Scout at (1, 1)\nScout at (4, 1)\nScout at (4, 5)\nSteps back to camp: 7",
                MustContain = ["struct Position", "Position Moved(int dx, int dy)", "int StepsTo(Position other)"],
                MustNotContain = ["(4, 5)", "7"],
                Hint = "Moved builds its answer with new Position(X + dx, Y + dy). Store what it returns: scout = scout.Moved(3, 0);. The scout starts as a copy of camp, so moving it leaves camp where it is.",
                Solution = """
                    var camp = new Position(1, 1);
                    var scout = camp;
                    Console.WriteLine($"Scout at {scout}");
                    scout = scout.Moved(3, 0);
                    Console.WriteLine($"Scout at {scout}");
                    scout = scout.Moved(0, 4);
                    Console.WriteLine($"Scout at {scout}");
                    Console.WriteLine($"Steps back to camp: {scout.StepsTo(camp)}");

                    struct Position
                    {
                        public int X { get; set; }
                        public int Y { get; set; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.3.d1",
                Prompt = "This should print `Moonleaf: a silver herb that glows at night.`, but it won't run: **CS0527**, Type 'Item' in interface list is not an interface. A struct can't derive from a class. Turn Item into an interface, `IItem`, that promises `string Describe();`, and make Herb implement it.",
                BrokenCode = """
                    var herb = new Herb("Moonleaf");
                    Console.WriteLine(herb.Describe());

                    abstract class Item
                    {
                        public abstract string Describe();
                    }

                    struct Herb : Item
                    {
                        public string Name { get; }

                        public Herb(string name)
                        {
                            Name = name;
                        }

                        public override string Describe() => $"{Name}: a silver herb that glows at night.";
                    }
                    """,
                ExpectedOutput = "Moonleaf: a silver herb that glows at night.",
                Hint = "An interface's method has no body and no public. Herb then implements it with a public Describe, without override, because it isn't replacing anything.",
                Solution = """
                    var herb = new Herb("Moonleaf");
                    Console.WriteLine(herb.Describe());

                    interface IItem
                    {
                        string Describe();
                    }

                    struct Herb : IItem
                    {
                        public string Name { get; }

                        public Herb(string name)
                        {
                            Name = name;
                        }

                        public string Describe() => $"{Name}: a silver herb that glows at night.";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a struct?",
                null,
                ["A value type you declare yourself", "A class that can only hold numbers", "A reference type with no methods", "An enum with properties"],
                0,
                "A struct is written much like a class, but it's a value type: its variables hold the value itself."),
            new QuizQuestion(
                "Position's only constructor takes x and y. What does new Position() give?",
                null,
                ["A position with every field at its default: (0, 0)", "null", "Error: there's no constructor without parameters", "A position at a random place"],
                0,
                "For a struct, new with no arguments always works. It doesn't run your constructor; every field is left at its default."),
            new QuizQuestion(
                "Which of these can a struct do?",
                null,
                ["Implement an interface", "Derive from a class", "Be derived from by a class", "Hold null without a ?"],
                0,
                "Structs have no inheritance, in either direction, and can't be null. They can implement as many interfaces as they like."),
            new QuizQuestion(
                "home and camp are both Positions, a struct you wrote. What does this line do?",
                "if (home == camp)",
                ["Error CS0019: there's no == for Position", "Compares X and Y", "Asks whether they're the same object", "Always gives false"],
                0,
                "A struct you write has no == operator until you give it one. Compare its properties, or write a method such as SameAs."),
            new QuizQuestion(
                "Why does new Position[3] start with three (0, 0)s, not three nulls?",
                null,
                ["Each element holds a position value itself, and a value starts with every field at its default", "Arrays never hold null", "The constructor runs for each element", "C# fills arrays with the first value written"],
                0,
                "An array of a struct holds the values themselves. An array of a class holds references, which start as null."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.3.c1", "What is a struct?", "A value type you declare yourself: like a small class, but its variables hold the value itself."),
            new RecapCard("2.11.3.c2", "Can a struct inherit?", "No. It can't derive from a class or a struct, and nothing can derive from it. It can implement interfaces."),
            new RecapCard("2.11.3.c3", "What does new Position() give for a struct?", "A value with every field at its default, such as (0, 0). Your constructor doesn't run."),
            new RecapCard("2.11.3.c4", "How do you compare two values of a struct you wrote?", "Not with ==, which is CS0019. Compare their properties, or write a method such as SameAs."),
        ],
    };

    private static LessonContent CopyingAStruct() => new()
    {
        LessonId = "2.11.4",
        Concept = """
            Lesson 2.11.1 said that `=` copies what a variable holds, and for a value type that's the value itself. A struct is a value type, so whenever a struct moves, all of it is copied: when you assign it, pass it to a method, return it, read it out of an array or read it from a property. A change made to a copy never reaches the original.

            **Why it matters.** Often a copy is exactly what you want. A scout who sets off from camp with a copy of camp's position can walk anywhere without moving the camp. But when you mean to change the original, changing a copy is a bug, and a quiet one: the program runs, and the change simply vanishes.

            Think of a map copied for each member of a party. Mark a ford on your copy, and only your copy has it. To get the ford onto the guild's own map, you have to mark that map itself, or hand in your copy to replace it.

            **A scout's own copy:**

            ```
            var camp = new Position(2, 3);
            var scout = camp;
            scout.X += 4;
            Console.WriteLine($"Camp: {camp}");
            Console.WriteLine($"Scout: {scout}");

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
            ```

            ```text
            Camp: (2, 3)
            Scout: (6, 3)
            ```

            `var scout = camp;` copies both numbers into scout, so moving the scout leaves the camp where it was. Write class instead of struct, and both lines say (6, 3): scout would be a second name for the one position.

            **Where copies are made, and how to change the original:**

            - **Assigning.** `var scout = camp;` makes a copy. That's the point of it.
            - **Passing to a method.** The parameter is a copy, so a method that changes it changes nothing outside. Return the changed copy and store it, as in `ayla = MovedEast(ayla);`, or pass it with ref (lesson 1.13.3).
            - **Reading an array element into a variable.** After `var spot = path[1];`, changing spot leaves the array alone. Change the element where it lives instead: `path[1].Y++;`.
            - **foreach.** The loop variable is a copy of each element, so C# won't let you change it. Use a for loop and change `pack[i]`.
            - **Reading a property.** A property that returns a struct hands back a copy, so `hero.Position.X = 5;` isn't allowed. Give the property a whole new value: `hero.Position = new Position(5, hero.Position.Y);`.

            **Copies are shallow.** Copying a struct copies each field just as it is. If a field holds a reference, such as an array, the copy gets the same reference: a **shallow copy**, like the array copies of lesson 1.15.5. Both copies then share that one array.

            **The rules:**

            1. Assigning, passing, returning, and reading from an array or a property all copy the whole struct.
            2. Changing a copy never changes the original.
            3. To change the original, change it where it lives, in its variable or array element, or replace it whole with a changed copy.
            4. A struct's reference fields are shared between copies.

            **Common mistakes:**

            - Changing a foreach variable: `wolf.Y--;` inside `foreach (Position wolf in pack)` is **CS1654**, Cannot modify members of 'wolf' because it is a 'foreach iteration variable'.
            - Changing a struct a property handed back: `hero.Position.X = 5;` is **CS1612**, Cannot modify the return value of 'Hero.Position' because it is not a variable.
            - Changing a copy the compiler can't catch: a parameter, or a variable you read an element into. There's no error, just a change that vanishes.
            """,
        UnderTheHood = """
            **Why CS1612 exists.** A property's get is a method (lesson 2.3.2), so reading `hero.Position` calls it, and it returns a copy. Setting X on that copy would change a value that's thrown away straight afterwards, so C# refuses rather than let your change vanish. A public field is different: it's a variable, so if Position were a field, `hero.Position.X = 5;` would change the hero's own position. An array element is a variable too, which is why `path[1].Y++` works.

            **Why foreach refuses.** foreach doesn't let you change its loop variable at all. With an array of a class, `wolf.Y--` is still allowed, because the variable holds a reference and the change reaches the shared object. With a struct, the change would only reach the copy, so C# stops you.

            **What a copy costs.** Copying a Position copies 8 bytes, which is nothing. A struct with ten double fields is 80 bytes, copied every time it's assigned, passed or returned. That's one reason structs are kept small, as lesson 2.11.7 explains.

            **ref skips the copy.** A ref parameter, from lesson 1.13.3, hands the method the caller's own variable instead of a copy. For a struct, that means the method's changes land on the original, and nothing is copied at all.
            """,
        Examples =
        [
            new WorkedExample(
                "A scout's own copy",
                """
                var camp = new Position(2, 3);
                var scout = camp;
                scout.X += 4;
                Console.WriteLine($"Camp: {camp}");
                Console.WriteLine($"Scout: {scout}");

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
                This prints:

                ```text
                Camp: (2, 3)
                Scout: (6, 3)
                ```

                scout starts as a copy of camp, with its own X and Y. Adding 4 to scout's X changes only the scout. That's the behaviour you want from a position: moving one thing shouldn't move another.

                **Try this:** change `struct Position` to `class Position` and run it. Now both lines say (6, 3), because camp and scout refer to the same object.
                """),
            new WorkedExample(
                "Changing it where it lives",
                """
                Position[] path = [new Position(0, 0), new Position(1, 0), new Position(2, 0)];
                var spot = path[1];
                spot.Y += 5;
                path[2].Y += 5;

                foreach (Position step in path)
                {
                    Console.WriteLine(step);
                }

                Console.WriteLine($"spot: {spot}");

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
                This prints:

                ```text
                (0, 0)
                (1, 0)
                (2, 5)
                spot: (1, 5)
                ```

                `var spot = path[1];` copies the middle position out of the array, so adding 5 to spot's Y changes only spot. `path[2].Y += 5;` works on the element itself, inside the array, so that change sticks.

                **Try this:** add `foreach (Position step in path) { step.Y++; }` and read the error: CS1654, because step is a copy.
                """),
            new WorkedExample(
                "Moving through a method",
                """
                var ayla = new Position(2, 2);
                NudgeEast(ayla);
                Console.WriteLine($"After NudgeEast: {ayla}");
                ayla = MovedEast(ayla);
                Console.WriteLine($"After MovedEast: {ayla}");
                StepEast(ref ayla);
                Console.WriteLine($"After StepEast: {ayla}");

                void NudgeEast(Position pos)
                {
                    pos.X++;
                }

                Position MovedEast(Position pos)
                {
                    pos.X++;
                    return pos;
                }

                void StepEast(ref Position pos)
                {
                    pos.X++;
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
                """
                This prints:

                ```text
                After NudgeEast: (2, 2)
                After MovedEast: (3, 2)
                After StepEast: (4, 2)
                ```

                NudgeEast moves its own copy, and the copy is gone when it returns, so ayla hasn't moved. MovedEast moves its copy too, but hands it back, and `ayla = MovedEast(ayla);` stores it. StepEast takes ayla with ref, so pos is ayla itself, not a copy.

                Returning the new value is the usual choice. It's clear at the call which variable changes, and lesson 2.11.5 builds on it.

                **Try this:** call `MovedEast(ayla);` on a line of its own, without storing the result. Nothing changes, and there's no error to warn you.
                """),
            new WorkedExample(
                "A shallow copy",
                """
                var first = new Satchel(["rope", "torch"]);
                var second = first;
                second.Items[0] = "lantern";
                Console.WriteLine($"first: {string.Join(", ", first.Items)}");

                struct Satchel
                {
                    public string[] Items { get; set; }

                    public Satchel(string[] items)
                    {
                        Items = items;
                    }
                }
                """,
                """
                This prints `first: lantern, torch`.

                Satchel is a struct, so second is a copy. But the copy's Items holds the same reference as the original's: there's one array, and both satchels point at it. Changing an element through second changes the array first sees too.

                **Try this:** replace the third line with `second.Items = ["lantern"];`. Now first keeps rope and torch, because second's Items points at a new array of its own.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var spot = new Position(5, 5);
                Shift(spot);
                Console.WriteLine(spot.X);

                void Shift(Position pos)
                {
                    pos.X = 0;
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
                }
                """,
                "What does this print?",
                ["5", "0", "Error: pos can't be changed", "Error: Shift must return the position"],
                0,
                "Shift gets a copy of spot. Setting the copy's X to 0 doesn't touch spot, and nothing is handed back."),
            new PredictQuestion(
                """
                Position[] path = [new Position(1, 1), new Position(2, 2)];
                var step = path[0];
                step.X = 9;
                Console.WriteLine(path[0].X);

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
                """,
                "What does this print?",
                ["1", "9", "Error CS1654", "0"],
                0,
                "Reading path[0] into step copies the position. Changing step's X leaves the array's element alone. path[0].X = 9; would change it."),
            new PredictQuestion(
                """
                Position[] pack = [new Position(5, 5)];
                foreach (Position wolf in pack)
                {
                    wolf.X++;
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
                }
                """,
                "What does the compiler say?",
                ["Error CS1654: wolf is a foreach iteration variable", "Nothing: the wolf moves to (6, 5)", "Nothing, but the wolf doesn't move", "Error CS1612: wolf is not a variable"],
                0,
                "wolf is a copy of each element, and foreach won't let you change it. Use a for loop and change pack[i]."),
            new PredictQuestion(
                """
                var ayla = new Hero();
                ayla.Position.X = 5;

                class Hero
                {
                    public Position Position { get; set; } = new Position();
                }

                struct Position
                {
                    public int X { get; set; }
                    public int Y { get; set; }
                }
                """,
                "What does the compiler say?",
                ["Error CS1612: the return value of 'Hero.Position' is not a variable", "Nothing: Ayla's X becomes 5", "Nothing, but Ayla's X stays 0", "Error CS1654"],
                0,
                "Reading the property gives a copy of the position. Changing that copy's X would vanish, so C# refuses. Set the whole property instead."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The scout's copy",
                Prompt = """
                    Write a struct `Position` with int auto-properties X and Y, a constructor, and a ToString that gives `(X, Y)`. Make camp at (2, 3), copy it with `var scout = camp;`, then add 4 to the scout's X and 1 to its Y. Print both:

                    ```text
                    Camp: (2, 3)
                    Scout: (6, 4)
                    ```
                    """,
                ExpectedOutput = "Camp: (2, 3)\nScout: (6, 4)",
                MustContain = ["struct Position", "var scout = camp;"],
                MustNotContain = ["(6, 4)"],
                Hint = "scout is a copy of camp, so you can change its X and Y with += and camp stays where it is.",
                Solution = """
                    var camp = new Position(2, 3);
                    var scout = camp;
                    scout.X += 4;
                    scout.Y += 1;
                    Console.WriteLine($"Camp: {camp}");
                    Console.WriteLine($"Scout: {scout}");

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
                Id = "2.11.4.e2",
                Tier = ExerciseTier.Core,
                Title = "A step that sticks",
                Prompt = """
                    Ayla takes two steps east, so this should print `Ayla at (3, 1)`. But StepEast changes its own copy of the position, so she never moves. Make StepEast return the moved copy, `Position StepEast(Position pos)`, and store it after each call with `ayla = StepEast(ayla);`:

                    ```text
                    Ayla at (3, 1)
                    ```
                    """,
                StarterCode = """
                    var ayla = new Position(1, 1);
                    StepEast(ayla);
                    StepEast(ayla);
                    Console.WriteLine($"Ayla at {ayla}");

                    void StepEast(Position pos)
                    {
                        pos.X++;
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
                ExpectedOutput = "Ayla at (3, 1)",
                MustContain = ["Position StepEast(Position pos)", "ayla = StepEast(ayla);"],
                Hint = "The method can still change pos; it just has to return pos at the end so the caller can keep the change.",
                Solution = """
                    var ayla = new Position(1, 1);
                    ayla = StepEast(ayla);
                    ayla = StepEast(ayla);
                    Console.WriteLine($"Ayla at {ayla}");

                    Position StepEast(Position pos)
                    {
                        pos.X++;
                        return pos;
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
                Id = "2.11.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The pack moves north",
                Prompt = """
                    Each wolf should move one square north, which here means one less Y. This won't run: **CS1654**, Cannot modify members of 'wolf' because it is a 'foreach iteration variable'. Replace the first loop with a for loop that changes each element where it lives, with `pack[i]`:

                    ```text
                    Wolf at (5, 4)
                    Wolf at (8, 1)
                    ```
                    """,
                StarterCode = """
                    Position[] pack = [new Position(5, 5), new Position(8, 2)];
                    foreach (Position wolf in pack)
                    {
                        wolf.Y--;
                    }

                    foreach (Position wolf in pack)
                    {
                        Console.WriteLine($"Wolf at {wolf}");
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
                ExpectedOutput = "Wolf at (5, 4)\nWolf at (8, 1)",
                MustContain = ["pack[i]"],
                Hint = "for (int i = 0; i < pack.Length; i++) visits every index, and pack[i].Y-- changes the element inside the array. The printing loop can stay a foreach, because it only reads.",
                Solution = """
                    Position[] pack = [new Position(5, 5), new Position(8, 2)];
                    for (int i = 0; i < pack.Length; i++)
                    {
                        pack[i].Y--;
                    }

                    foreach (Position wolf in pack)
                    {
                        Console.WriteLine($"Wolf at {wolf}");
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
                Id = "2.11.4.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Not a variable",
                Prompt = """
                    Ayla walks two squares east. This won't run: **CS1612**, Cannot modify the return value of 'Hero.Position' because it is not a variable. Reading the property gives a copy. Give the hero's Position a whole new value instead, starting `ayla.Position = `, so it prints:

                    ```text
                    Ayla at (5, 3)
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", new Position(3, 3));
                    ayla.Position.X += 2;
                    Console.WriteLine($"{ayla.Name} at {ayla.Position}");

                    class Hero(string name, Position position)
                    {
                        public string Name { get; } = name;
                        public Position Position { get; set; } = position;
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
                MustNotContain = ["ayla.Position.X +=", "(5, 3)"],
                Hint = "Make a new position from the old one's numbers: new Position(ayla.Position.X + 2, ayla.Position.Y), and set the property to it.",
                Solution = """
                    var ayla = new Hero("Ayla", new Position(3, 3));
                    ayla.Position = new Position(ayla.Position.X + 2, ayla.Position.Y);
                    Console.WriteLine($"{ayla.Name} at {ayla.Position}");

                    class Hero(string name, Position position)
                    {
                        public string Name { get; } = name;
                        public Position Position { get; set; } = position;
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
                Id = "2.11.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Pay with ref",
                Prompt = """
                    Without looking back, write a struct `Coins` with int auto-properties Gold and Silver, a constructor, and a ToString that gives `20 gold, 5 silver`. Write a method `void Pay(ref Coins coins, int gold)` that takes that much gold out of the coins it's given.

                    Make a purse of 20 gold and 5 silver, print it, pay 8 gold and then 3 gold, and print it again:

                    ```text
                    Before: 20 gold, 5 silver
                    After: 9 gold, 5 silver
                    ```
                    """,
                ExpectedOutput = "Before: 20 gold, 5 silver\nAfter: 9 gold, 5 silver",
                MustContain = ["struct Coins", "ref Coins coins", "Pay(ref "],
                MustNotContain = ["9 gold"],
                Hint = "With ref, coins inside Pay is the caller's own variable, not a copy, so coins.Gold -= gold; changes it. The call needs ref too: Pay(ref purse, 8);.",
                Solution = """
                    var purse = new Coins(20, 5);
                    Console.WriteLine($"Before: {purse}");
                    Pay(ref purse, 8);
                    Pay(ref purse, 3);
                    Console.WriteLine($"After: {purse}");

                    void Pay(ref Coins coins, int gold)
                    {
                        coins.Gold -= gold;
                    }

                    struct Coins
                    {
                        public int Gold { get; set; }
                        public int Silver { get; set; }

                        public Coins(int gold, int silver)
                        {
                            Gold = gold;
                            Silver = silver;
                        }

                        public override string ToString() => $"{Gold} gold, {Silver} silver";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Every scout moves east",
                Prompt = """
                    Write the Position struct with X, Y, a constructor and a ToString that gives `(X, Y)`. Make an array `scouts` holding (0, 1), (1, 4) and (5, 0). Before anything moves, copy the first scout into a variable `first`. Then move every scout 2 squares east, changing each element where it lives. Print the scouts, then where the first one started:

                    ```text
                    (2, 1)
                    (3, 4)
                    (7, 0)
                    First scout started at (0, 1)
                    ```
                    """,
                ExpectedOutput = "(2, 1)\n(3, 4)\n(7, 0)\nFirst scout started at (0, 1)",
                MustContain = ["struct Position", "scouts[i]"],
                MustNotContain = ["(7, 0)"],
                Hint = "first is a copy, so moving the array's elements leaves it alone. A for loop with scouts[i].X += 2 moves each element itself.",
                Solution = """
                    Position[] scouts = [new Position(0, 1), new Position(1, 4), new Position(5, 0)];
                    var first = scouts[0];

                    for (int i = 0; i < scouts.Length; i++)
                    {
                        scouts[i].X += 2;
                    }

                    foreach (Position scout in scouts)
                    {
                        Console.WriteLine(scout);
                    }

                    Console.WriteLine($"First scout started at {first}");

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
                Id = "2.11.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Copy the satchel properly",
                Prompt = """
                    Bram copies Ayla's satchel to pack his own, and swaps the rope for a lantern. But Items is an array, so copying the struct copied the reference: a shallow copy, and Ayla's rope is gone too. Give Satchel a method `Satchel Copy()` that returns a new satchel holding a new array of the same items, `[.. Items]`, and make Bram's satchel with `ayla.Copy()`:

                    ```text
                    Ayla: rope, torch
                    Bram: lantern, torch
                    ```
                    """,
                StarterCode = """
                    var ayla = new Satchel(["rope", "torch"]);
                    var bram = ayla;
                    bram.Items[0] = "lantern";
                    Console.WriteLine($"Ayla: {string.Join(", ", ayla.Items)}");
                    Console.WriteLine($"Bram: {string.Join(", ", bram.Items)}");

                    struct Satchel
                    {
                        public string[] Items { get; set; }

                        public Satchel(string[] items)
                        {
                            Items = items;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: rope, torch\nBram: lantern, torch",
                MustContain = ["Satchel Copy()", "[.. Items]", "ayla.Copy()"],
                Hint = "The spread from lesson 1.15.1 makes a new array with the same elements: new Satchel([.. Items]). Then Bram's array is his own.",
                Solution = """
                    var ayla = new Satchel(["rope", "torch"]);
                    var bram = ayla.Copy();
                    bram.Items[0] = "lantern";
                    Console.WriteLine($"Ayla: {string.Join(", ", ayla.Items)}");
                    Console.WriteLine($"Bram: {string.Join(", ", bram.Items)}");

                    struct Satchel
                    {
                        public string[] Items { get; set; }

                        public Satchel(string[] items)
                        {
                            Items = items;
                        }

                        public Satchel Copy() => new Satchel([.. Items]);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Undo the last step",
                Prompt = """
                    Because a struct is copied by `=`, keeping an earlier position is as easy as storing it. Write the Position struct with X, Y, a constructor and a ToString that gives `(X, Y)`.

                    Write `class Hero(string name)` with a read-only `Name`, a `Position Position` that only Hero can set, starting at (0, 0), and a field `private Position _last` that also starts at (0, 0). Give Hero three methods:

                    - `Walk(int dx, int dy)` keeps the current position in `_last`, then moves the hero that far.
                    - `Undo()` puts the hero back at `_last`.
                    - `Show()` prints where the hero is.

                    Show Ayla, walk her (2, 0) and show her, walk her (0, 3) and show her, then undo, write `Undo: ` with Write, and show her:

                    ```text
                    Ayla at (0, 0)
                    Ayla at (2, 0)
                    Ayla at (2, 3)
                    Undo: Ayla at (2, 0)
                    ```
                    """,
                ExpectedOutput = "Ayla at (0, 0)\nAyla at (2, 0)\nAyla at (2, 3)\nUndo: Ayla at (2, 0)",
                MustContain = ["struct Position", "private Position _last", "_last = Position;", "Undo()"],
                MustNotContain = ["(2, 3)"],
                Hint = "_last = Position; copies the whole position, so moving the hero afterwards can't change the saved one. Walk then sets Position to a new position, dx and dy further on.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    ayla.Show();
                    ayla.Walk(2, 0);
                    ayla.Show();
                    ayla.Walk(0, 3);
                    ayla.Show();
                    ayla.Undo();
                    Console.Write("Undo: ");
                    ayla.Show();

                    class Hero(string name)
                    {
                        private Position _last = new Position(0, 0);

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = new Position(0, 0);

                        public void Walk(int dx, int dy)
                        {
                            _last = Position;
                            Position = new Position(Position.X + dx, Position.Y + dy);
                        }

                        public void Undo()
                        {
                            Position = _last;
                        }

                        public void Show()
                        {
                            Console.WriteLine($"{Name} at {Position}");
                        }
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
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.4.d1",
                Prompt = "The second torch is moved to X 6, so this should print `Second torch at (6, 2)`, but it prints `Second torch at (4, 2)`. There's no error: the change landed on a copy. Change the element in the array itself.",
                BrokenCode = """
                    Position[] torches = [new Position(1, 1), new Position(4, 2)];
                    var second = torches[1];
                    second.X = 6;
                    Console.WriteLine($"Second torch at {torches[1]}");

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
                ExpectedOutput = "Second torch at (6, 2)",
                Hint = "var second = torches[1]; copies the position out. torches[1].X = 6; changes the element where it lives.",
                Solution = """
                    Position[] torches = [new Position(1, 1), new Position(4, 2)];
                    torches[1].X = 6;
                    Console.WriteLine($"Second torch at {torches[1]}");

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
        ],
        Quiz =
        [
            new QuizQuestion(
                "When is a struct copied?",
                null,
                ["Whenever it's assigned, passed, returned, or read from an array or a property", "Only when you write a Copy method", "Never: copies of a struct share one value", "Only when it's passed with ref"],
                0,
                "A struct variable holds the value itself, so every one of those moves copies the whole value."),
            new QuizQuestion(
                "Why does moving every wolf in a Position[] need a for loop, not a foreach?",
                null,
                ["foreach gives a copy of each element, and C# won't let you change it (CS1654)", "foreach can't visit struct arrays", "for loops run faster", "foreach skips the first element"],
                0,
                "With a for loop, pack[i] is the element itself, inside the array, so changing it sticks."),
            new QuizQuestion(
                "Why is this error CS1612 when Position is a struct?",
                "hero.Position.X = 5;",
                ["Reading the property gives a copy, so the change would be thrown away", "X is read-only", "Hero must be a struct too", "Position has no constructor"],
                0,
                "C# refuses rather than let the change vanish. Set the whole property to a new position instead."),
            new QuizQuestion(
                "How can a method change the caller's struct?",
                null,
                ["Return the changed copy for the caller to store, or take it with ref", "Change its parameter; the caller sees it", "It can't, ever", "Make the parameter static"],
                0,
                "A plain parameter is a copy. Returning it lets the caller keep the change; ref hands the method the caller's own variable."),
            new QuizQuestion(
                "A struct holds an array in a property. You copy the struct and change an element of the copy's array. What happens to the original?",
                null,
                ["Its array changes too: both copies share one array", "Nothing: the copy has its own array", "Error: a struct can't hold an array", "The original's array becomes null"],
                0,
                "Copying a struct copies each field as it is, and the array field holds a reference. That's a shallow copy."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.4.c1", "When does a struct get copied?", "Every time it's assigned, passed, returned, or read from an array element or a property."),
            new RecapCard("2.11.4.c2", "How do you change a struct that's in an array?", "Change the element itself, as in path[1].Y++. A copy in a variable doesn't reach the array."),
            new RecapCard("2.11.4.c3", "What are CS1654 and CS1612 about?", "Changing a foreach variable, and changing a struct a property handed back. Both would change a copy, so C# refuses."),
            new RecapCard("2.11.4.c4", "What do two copies of a struct with an array field share?", "The array. Copying a struct is a shallow copy: both hold the same reference."),
        ],
    };

    private static LessonContent ReadonlyStructs() => new()
    {
        LessonId = "2.11.5",
        Concept = """
            Lesson 2.11.4 found the trouble with structs that can change: change a copy, and the change quietly vanishes. The cure is a struct whose values can't change at all. A **readonly struct** is a struct whose fields can never change after it's made. Write readonly before struct, and the compiler holds you to it.

            **Why you'd want one.** A position, an amount of coins, a damage range: none of them needs to change. When the hero moves, she's at a new position; the old position doesn't turn into a different one. Make values like these **immutable**, as strings are (lesson 1.9.6), and every copy is as good as the original, because neither can ever change.

            Think of a minted coin. Nobody scratches a new number onto a coin to change what it's worth. You hand it over and get different coins back. A readonly struct works the same way: to "change" one, you make a new one.

            **A position that never changes:**

            ```
            var camp = new Position(2, 3);
            var next = camp.Moved(1, 0);
            Console.WriteLine($"Camp: {camp}");
            Console.WriteLine($"Next: {next}");

            readonly struct Position
            {
                public int X { get; }
                public int Y { get; }

                public Position(int x, int y)
                {
                    X = x;
                    Y = y;
                }

                public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                public override string ToString() => $"({X}, {Y})";
            }
            ```

            ```text
            Camp: (2, 3)
            Next: (3, 3)
            ```

            **Piece by piece:**

            - `readonly struct Position` promises that nothing in a Position changes once it's made.
            - X and Y have a get but no set: read-only properties, as in lesson 2.3.4. The constructor is the only place they get their values.
            - Moved doesn't change this position. It makes a new one, one step on, and returns it. camp is still (2, 3) afterwards.
            - To move a hero, you replace the whole value: `ayla = ayla.Moved(1, 0);`. You've worked this way before: ToUpper gives you a new string (lesson 1.9.6), and AddDays gives you a new DateTime (lesson 1.17.1), because DateTime is a readonly struct too.

            **The rules:**

            1. Write readonly before struct.
            2. Every field must be readonly.
            3. Every auto-property must have only a get, or a get and an init (lesson 2.3.5).
            4. Constructors set the values. Object initializers can set init properties.
            5. Methods can read the values but never assign them.
            6. A method that would change the value returns a new one instead. Name it for what it gives back: Moved, Add, Damaged.

            **Common mistakes:**

            - A set in a readonly struct: `public int X { get; set; }` is **CS8341**, Auto-implemented instance properties in readonly structs must be readonly.
            - A field that isn't readonly: `public int gold;` is **CS8340**, Instance fields of readonly structs must be readonly.
            - Assigning in a method: `X += 1;` inside a method is **CS0200**, Property or indexer 'Position.X' cannot be assigned to -- it is read only. For a readonly field, it's CS0191, from lesson 2.2.4.
            - Calling Moved and ignoring the answer. `camp.Moved(1, 0);` on a line of its own makes a new position and throws it away. There's no error, just as with `name.ToUpper();`. Store it: `camp = camp.Moved(1, 0);`.
            """,
        UnderTheHood = """
            **What readonly checks.** The compiler checks that every field is readonly, and treats the struct's own value as read-only inside its methods, so no method can change it. Only constructors, and init accessors while the value is being made, can set anything.

            **Hidden copies.** A plain struct kept in a readonly field has a problem: calling one of its methods might change it, which the field promised wouldn't happen. The compiler doesn't look inside the method to check. It plays safe and calls the method on a hidden copy, so any change the method makes lands on the copy and vanishes, with no error and no warning. A readonly struct can't be changed by any of its methods, so no hidden copy is needed, and that kind of bug can't happen.

            **in parameters.** An in parameter, from lesson 1.13.5, passes a value without copying it, and the method can't change it. That pairs well with a readonly struct: a big readonly struct passed with in costs no copy at all.

            **.NET's own.** int, double, DateTime, DateOnly and TimeSpan are all readonly structs, which is why every one of their methods that "changes" something hands you a new value.

            **Single members.** When a whole struct can't be readonly, a single method can be marked readonly instead, promising that it changes nothing. You'll see that in older or speed-minded code; a readonly struct is the simpler choice.
            """,
        Examples =
        [
            new WorkedExample(
                "A position that never changes",
                """
                var camp = new Position(2, 3);
                var next = camp.Moved(1, 0);
                Console.WriteLine($"Camp: {camp}");
                Console.WriteLine($"Next: {next}");

                readonly struct Position
                {
                    public int X { get; }
                    public int Y { get; }

                    public Position(int x, int y)
                    {
                        X = x;
                        Y = y;
                    }

                    public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                    public override string ToString() => $"({X}, {Y})";
                }
                """,
                """
                This prints:

                ```text
                Camp: (2, 3)
                Next: (3, 3)
                ```

                Moved builds a new position one step east and returns it; camp itself can't change. next holds the new one. Nothing here can surprise you: every Position keeps the numbers it was made with.

                **Try this:** add `camp.X = 9;` at the end. The compiler refuses with CS0200: X has no set.
                """),
            new WorkedExample(
                "Coins that add up",
                """
                var purse = new Coins(10, 50);
                var reward = new Coins(5, 75);
                purse = purse.Add(reward);
                Console.WriteLine($"After the reward: {purse}");
                purse = purse.Spend(12);
                Console.WriteLine($"After the smith: {purse}");

                readonly struct Coins
                {
                    public int Gold { get; }
                    public int Silver { get; }

                    public Coins(int gold, int silver)
                    {
                        Gold = gold + silver / 100;
                        Silver = silver % 100;
                    }

                    public Coins Add(Coins other) => new Coins(Gold + other.Gold, Silver + other.Silver);

                    public Coins Spend(int gold) => new Coins(Gold - gold, Silver);

                    public override string ToString() => $"{Gold} gold, {Silver} silver";
                }
                """,
                """
                This prints:

                ```text
                After the reward: 16 gold, 25 silver
                After the smith: 4 gold, 25 silver
                ```

                The constructor keeps every Coins tidy: each 100 silver becomes a gold piece, using integer division and the remainder from lesson 1.10.1. Add makes new Coins of 15 gold and 125 silver, which the constructor turns into 16 gold and 25 silver. Spend makes new Coins too. Each time, `purse = ...` replaces the whole value.

                **Try this:** add `reward.Add(reward);` on a line of its own, then print reward. It's unchanged: the sum was made and thrown away.
                """),
            new WorkedExample(
                "Set once, with init",
                """
                var stats = new Stats { Might = 12, Vigour = 9 };
                Console.WriteLine($"Might {stats.Might}, vigour {stats.Vigour}, health {stats.MaxHealth(3)}");

                readonly struct Stats
                {
                    public int Might { get; init; }
                    public int Vigour { get; init; }

                    public int MaxHealth(int level) => 50 + level * 14 + Vigour * 10;
                }
                """,
                """
                This prints `Might 12, vigour 9, health 182`.

                init properties are allowed in a readonly struct, because they can only be set while the value is being made. The object initializer from lesson 2.4.5 sets them, and after that they're fixed. MaxHealth reads Vigour and works out 50 + 3 × 14 + 9 × 10, which is 182.

                **Try this:** add `stats.Might = 20;` after the first line. The compiler refuses: an init property can't be set once the value is made.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var camp = new Position(2, 3);
                camp.Moved(1, 0);
                Console.WriteLine(camp);

                readonly struct Position
                {
                    public int X { get; }
                    public int Y { get; }

                    public Position(int x, int y)
                    {
                        X = x;
                        Y = y;
                    }

                    public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                    public override string ToString() => $"({X}, {Y})";
                }
                """,
                "What does this print?",
                ["(2, 3)", "(3, 3)", "Error: the result of Moved must be used", "(1, 0)"],
                0,
                "Moved returns a new position, and the second line throws it away. camp can't change, so it's still (2, 3)."),
            new PredictQuestion(
                """
                readonly struct Coins
                {
                    public int Gold { get; set; }
                }
                """,
                "What does the compiler say?",
                ["Error CS8341: an auto-property in a readonly struct must be readonly", "Nothing: Gold can be set", "Error CS8340: Gold is a field", "Warning: Gold is never set"],
                0,
                "A readonly struct's auto-properties may have a get, or a get and an init, but never a set."),
            new PredictQuestion(
                """
                var day = new DateTime(2026, 3, 1);
                day.AddDays(3);
                Console.WriteLine(day.Day);
                """,
                "What does this print?",
                ["1", "4", "3", "Error: AddDays can't be used on its own"],
                0,
                "DateTime is a readonly struct. AddDays returns a new DateTime and changes nothing, so this one is still the 1st. day = day.AddDays(3); would keep the new one."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.5.e1",
                Tier = ExerciseTier.Core,
                Title = "A coin that can't be scratched",
                Prompt = """
                    Write a readonly struct `Coins` with a read-only int property `Gold`, a constructor that sets it, and a ToString that gives `40 gold`. Make a purse of 40 gold and print it:

                    ```text
                    Purse: 40 gold
                    ```
                    """,
                ExpectedOutput = "Purse: 40 gold",
                MustContain = ["readonly struct Coins", "public int Gold { get; }"],
                MustNotContain = ["40 gold"],
                Hint = "It's a struct with readonly in front. Gold has a get and no set, and the constructor gives it its value.",
                Solution = """
                    var purse = new Coins(40);
                    Console.WriteLine($"Purse: {purse}");

                    readonly struct Coins
                    {
                        public int Gold { get; }

                        public Coins(int gold)
                        {
                            Gold = gold;
                        }

                        public override string ToString() => $"{Gold} gold";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Step by step",
                Prompt = """
                    Write a readonly struct `Position` with read-only X and Y, a constructor, a ToString that gives `(X, Y)`, and a method `Position Moved(int dx, int dy)` that returns a new position. Start a variable `pos` at (0, 0), print it, then move it by (2, 1) twice with `pos = pos.Moved(2, 1);`, printing it each time:

                    ```text
                    Start: (0, 0)
                    Step: (2, 1)
                    Step: (4, 2)
                    ```
                    """,
                ExpectedOutput = "Start: (0, 0)\nStep: (2, 1)\nStep: (4, 2)",
                MustContain = ["readonly struct Position", "Position Moved(int dx, int dy)", "pos = pos.Moved("],
                MustNotContain = ["(4, 2)"],
                Hint = "Moved returns new Position(X + dx, Y + dy). Storing what it returns in pos replaces the old position with the new one.",
                Solution = """
                    var pos = new Position(0, 0);
                    Console.WriteLine($"Start: {pos}");
                    pos = pos.Moved(2, 1);
                    Console.WriteLine($"Step: {pos}");
                    pos = pos.Moved(2, 1);
                    Console.WriteLine($"Step: {pos}");

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Health that doesn't change behind your back",
                Prompt = """
                    This won't run: **CS8341**, Auto-implemented instance properties in readonly structs must be readonly. Make Current `{ get; }`, and give Health a method `Health Damaged(int amount)` that returns a new Health with that much less, but never below 0. Replace the second line with `hp = hp.Damaged(7);`:

                    ```text
                    Health: 23
                    ```
                    """,
                StarterCode = """
                    var hp = new Health(30);
                    hp.Current -= 7;
                    Console.WriteLine($"Health: {hp.Current}");

                    readonly struct Health
                    {
                        public int Current { get; set; }

                        public Health(int current)
                        {
                            Current = current;
                        }
                    }
                    """,
                ExpectedOutput = "Health: 23",
                MustContain = ["public int Current { get; }", "Health Damaged(int amount)", "hp = hp.Damaged(7);"],
                Hint = "Damaged makes a new value: new Health(Math.Max(0, Current - amount)). The caller keeps it by storing it in hp.",
                Solution = """
                    var hp = new Health(30);
                    hp = hp.Damaged(7);
                    Console.WriteLine($"Health: {hp.Current}");

                    readonly struct Health
                    {
                        public int Current { get; }

                        public Health(int current)
                        {
                            Current = current;
                        }

                        public Health Damaged(int amount) => new Health(Math.Max(0, Current - amount));
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e4",
                Tier = ExerciseTier.Stretch,
                Title = "A purse that adds up",
                Prompt = """
                    Without looking back, write a readonly struct `Coins` with read-only int properties Gold and Silver. Its constructor turns every 100 silver into a gold piece, so `new Coins(4, 125)` holds 5 gold and 25 silver. Give it a method `Coins Add(Coins other)` and a ToString that gives `3 gold, 80 silver`.

                    Make a purse of 3 gold and 80 silver and a reward of 1 gold and 45 silver, and print them and their total:

                    ```text
                    Purse: 3 gold, 80 silver
                    Reward: 1 gold, 45 silver
                    Total: 5 gold, 25 silver
                    ```
                    """,
                ExpectedOutput = "Purse: 3 gold, 80 silver\nReward: 1 gold, 45 silver\nTotal: 5 gold, 25 silver",
                MustContain = ["readonly struct Coins", "Coins Add(Coins other)"],
                MustNotContain = ["5 gold", "25 silver"],
                Hint = "In the constructor, Gold = gold + silver / 100 and Silver = silver % 100. Add just makes new Coins from the two sums, and the constructor tidies them.",
                Solution = """
                    var purse = new Coins(3, 80);
                    var reward = new Coins(1, 45);
                    Console.WriteLine($"Purse: {purse}");
                    Console.WriteLine($"Reward: {reward}");
                    Console.WriteLine($"Total: {purse.Add(reward)}");

                    readonly struct Coins
                    {
                        public int Gold { get; }
                        public int Silver { get; }

                        public Coins(int gold, int silver)
                        {
                            Gold = gold + silver / 100;
                            Silver = silver % 100;
                        }

                        public Coins Add(Coins other) => new Coins(Gold + other.Gold, Silver + other.Silver);

                        public override string ToString() => $"{Gold} gold, {Silver} silver";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "A wand with charges",
                Prompt = """
                    The wand starts with 3 charges and is used twice. This won't run: **CS0200**, Property or indexer 'Wand.Charges' cannot be assigned to -- it is read only. A readonly struct's methods can't change it. Replace Use with a method `Wand Used()` that returns a new wand with one charge fewer, and store it each time with `wand = wand.Used();`:

                    ```text
                    Charges left: 1
                    ```
                    """,
                StarterCode = """
                    var wand = new Wand(3);
                    wand.Use();
                    wand.Use();
                    Console.WriteLine($"Charges left: {wand.Charges}");

                    readonly struct Wand
                    {
                        public int Charges { get; }

                        public Wand(int charges)
                        {
                            Charges = charges;
                        }

                        public void Use()
                        {
                            Charges--;
                        }
                    }
                    """,
                ExpectedOutput = "Charges left: 1",
                MustContain = ["Wand Used()", "wand = wand.Used();"],
                Hint = "Used returns new Wand(Charges - 1). It doesn't change this wand; it gives you the next one.",
                Solution = """
                    var wand = new Wand(3);
                    wand = wand.Used();
                    wand = wand.Used();
                    Console.WriteLine($"Charges left: {wand.Charges}");

                    readonly struct Wand
                    {
                        public int Charges { get; }

                        public Wand(int charges)
                        {
                            Charges = charges;
                        }

                        public Wand Used() => new Wand(Charges - 1);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Stats, set once",
                Prompt = """
                    Write a readonly struct `Stats` with int properties `Might`, `Finesse` and `Vigour`, each `{ get; init; }`, and a method `int MaxHealth(int level)` that gives 50 + level × 14 + Vigour × 10. Make stats of 12 might, 8 finesse and 9 vigour with an object initializer, `new Stats { ... }`, and print:

                    ```text
                    Might 12, finesse 8, vigour 9
                    Health at level 3: 182
                    Health at level 4: 196
                    ```
                    """,
                ExpectedOutput = "Might 12, finesse 8, vigour 9\nHealth at level 3: 182\nHealth at level 4: 196",
                MustContain = ["readonly struct Stats", "{ get; init; }", "new Stats {"],
                MustNotContain = ["182", "196"],
                Hint = "init properties are allowed in a readonly struct, and the object initializer sets them as the value is made. MaxHealth only reads Vigour.",
                Solution = """
                    var stats = new Stats { Might = 12, Finesse = 8, Vigour = 9 };
                    Console.WriteLine($"Might {stats.Might}, finesse {stats.Finesse}, vigour {stats.Vigour}");
                    Console.WriteLine($"Health at level 3: {stats.MaxHealth(3)}");
                    Console.WriteLine($"Health at level 4: {stats.MaxHealth(4)}");

                    readonly struct Stats
                    {
                        public int Might { get; init; }
                        public int Finesse { get; init; }
                        public int Vigour { get; init; }

                        public int MaxHealth(int level) => 50 + level * 14 + Vigour * 10;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A cooldown that counts down",
                Prompt = """
                    Write a readonly struct `Cooldown` with a read-only int `Remaining`, a constructor, a method `Cooldown Ticked()` that returns a cooldown with one turn less but never below 0, and a computed property `bool IsReady` that's true when Remaining is 0.

                    A fireball's cooldown starts at 3. For turns 1 to 4, tick it and then print the turn: either how many turns are left to wait, or that the fireball is ready:

                    ```text
                    Turn 1: 2 to wait
                    Turn 2: 1 to wait
                    Turn 3: Fireball is ready
                    Turn 4: Fireball is ready
                    ```
                    """,
                ExpectedOutput = "Turn 1: 2 to wait\nTurn 2: 1 to wait\nTurn 3: Fireball is ready\nTurn 4: Fireball is ready",
                MustContain = ["readonly struct Cooldown", "Cooldown Ticked()", "bool IsReady"],
                Hint = "Ticked returns new Cooldown(Math.Max(0, Remaining - 1)). In the loop, cooldown = cooldown.Ticked(); comes first, then an if or ?: on IsReady.",
                Solution = """
                    var cooldown = new Cooldown(3);
                    for (int turn = 1; turn <= 4; turn++)
                    {
                        cooldown = cooldown.Ticked();
                        if (cooldown.IsReady)
                        {
                            Console.WriteLine($"Turn {turn}: Fireball is ready");
                        }
                        else
                        {
                            Console.WriteLine($"Turn {turn}: {cooldown.Remaining} to wait");
                        }
                    }

                    readonly struct Cooldown
                    {
                        public int Remaining { get; }

                        public Cooldown(int remaining)
                        {
                            Remaining = remaining;
                        }

                        public bool IsReady => Remaining == 0;

                        public Cooldown Ticked() => new Cooldown(Math.Max(0, Remaining - 1));
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "A walk from a list of moves",
                Prompt = """
                    Write a readonly struct `Position` with read-only X and Y, a constructor, a ToString that gives `(X, Y)`, a method `Position Moved(int dx, int dy)`, and a method `int StepsTo(Position other)` that gives the difference in X plus the difference in Y, each made positive with Math.Abs.

                    Keep the moves in an array of tuples, `(int Dx, int Dy)[] moves = [(2, 0), (0, 3), (-1, 0)];`. Start at (1, 1), keep a copy of the start, and walk every move with a foreach, storing each new position with `here = here.Moved(...)`. Print each step, then how far the walk ended from the start:

                    ```text
                    Start at (1, 1)
                    Moved to (3, 1)
                    Moved to (3, 4)
                    Moved to (2, 4)
                    4 steps from the start
                    ```
                    """,
                ExpectedOutput = "Start at (1, 1)\nMoved to (3, 1)\nMoved to (3, 4)\nMoved to (2, 4)\n4 steps from the start",
                MustContain = ["readonly struct Position", "here = here.Moved(", "int StepsTo(Position other)"],
                MustNotContain = ["(3, 4)", "(2, 4)"],
                Hint = "var here = start; copies the start, and start can never change anyway. Each move is a tuple, so move.Dx and move.Dy are its two numbers.",
                Solution = """
                    var start = new Position(1, 1);
                    (int Dx, int Dy)[] moves = [(2, 0), (0, 3), (-1, 0)];

                    var here = start;
                    Console.WriteLine($"Start at {here}");
                    foreach ((int Dx, int Dy) move in moves)
                    {
                        here = here.Moved(move.Dx, move.Dy);
                        Console.WriteLine($"Moved to {here}");
                    }

                    Console.WriteLine($"{here.StepsTo(start)} steps from the start");

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.5.d1",
                Prompt = "Ayla walks to (3, 1), so this should print `Ayla at (3, 1)`, but it prints `Ayla at (0, 0)`. There's no error: Moved returns a new position, and this program throws it away. Keep it.",
                BrokenCode = """
                    var ayla = new Position(0, 0);
                    ayla.Moved(3, 1);
                    Console.WriteLine($"Ayla at {ayla}");

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "Ayla at (3, 1)",
                Hint = "A readonly struct can't change, so Moved can only hand back a new one. Store it: ayla = ayla.Moved(3, 1);.",
                Solution = """
                    var ayla = new Position(0, 0);
                    ayla = ayla.Moved(3, 1);
                    Console.WriteLine($"Ayla at {ayla}");

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a readonly struct?",
                null,
                ["A struct whose fields can never change after it's made", "A struct that can only be read from a file", "A struct with no constructor", "A class that can't be inherited from"],
                0,
                "Write readonly before struct, and the compiler makes sure nothing in a value changes once it's made."),
            new QuizQuestion(
                "What does the compiler say about this?",
                "readonly struct Coins\n{\n    public int Gold;\n}",
                ["Error CS8340: the field must be readonly", "Nothing: fields are allowed", "Error CS8341: Gold needs a get", "Warning: Gold is never used"],
                0,
                "Every field of a readonly struct must be marked readonly. A property with only a get would work too."),
            new QuizQuestion(
                "How do you \"change\" a value of a readonly struct?",
                null,
                ["Make a new one, usually with a method that returns it, and store it", "Set its properties as usual", "Pass it with ref", "Call a method that changes this"],
                0,
                "Nothing in the value can change, so a method such as Moved or Add returns a new value, and you store it: pos = pos.Moved(1, 0);."),
            new QuizQuestion(
                "Why does a readonly struct cure the vanishing changes of lesson 2.11.4?",
                null,
                ["A copy can't be changed at all, so no change can land on one by mistake", "It stops structs from being copied", "It makes structs into reference types", "It makes every copy update the original"],
                0,
                "Copies still happen, but they're harmless: every copy keeps exactly the values the original has."),
            new QuizQuestion(
                "Which of these .NET types is a readonly struct?",
                null,
                ["DateTime", "string", "StringBuilder", "int[]"],
                0,
                "DateTime is a readonly struct, which is why AddDays returns a new date. string and StringBuilder are classes, and arrays are reference types."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.5.c1", "What is a readonly struct?", "A struct whose fields can never change after it's made. Write readonly before struct."),
            new RecapCard("2.11.5.c2", "What may a readonly struct's auto-properties have?", "A get, or a get and an init. A set is CS8341."),
            new RecapCard("2.11.5.c3", "How do you move a readonly Position?", "Make a new one and store it: pos = pos.Moved(1, 0);."),
            new RecapCard("2.11.5.c4", "What does camp.Moved(1, 0); on a line of its own do?", "Nothing useful: the new position is thrown away, and there's no error to warn you."),
        ],
    };

    private static LessonContent BoxingAndUnboxing() => new()
    {
        LessonId = "2.11.6",
        Concept = """
            Lesson 2.8.9 said that object is at the top of every family, which is why WriteLine can take any value at all, even an int. But object is a class, so an object variable is a reference type: it holds a reference to something on the heap. An int holds its number itself. So what does `object stored = 25;` hold?

            C# copies the 25 into a small new object on the heap, made just to hold it, and stored refers to that. **Boxing** is wrapping a value type in an object on the heap like this, so it can go where an object is expected. **Unboxing** is taking the value back out of a boxed object, with a cast.

            **Why it matters.** Some code takes any kind of value. A loot table might hold gold as an int, an item as a string and a stack of coins as a struct, and an `object[]` can hold them all, because each value type is boxed on the way in. Boxing makes that work, but it has traps worth knowing: a box holds a copy, unboxing can fail, and every box is one more object on the heap.

            Think of a courier who only carries sealed tubes. To send a number, you copy it onto a slip, roll the slip into a tube, and hand the tube over. Whoever opens it has to say what they expect inside: ask for a number when there's a number, and you get it; ask for anything else, and the clerk refuses. And the slip is a copy: change your own note afterwards, and the one in the tube stays as it was.

            **In and out of the box:**

            ```
            int gold = 25;
            object stored = gold;
            int back = (int)stored;
            Console.WriteLine(back + 5);
            ```

            ```text
            30
            ```

            **Piece by piece:**

            - `object stored = gold;` boxes. A new object is made on the heap with a copy of 25 in it, and stored holds a reference to it. You don't write anything special: C# boxes by itself.
            - `(int)stored` unboxes. It checks that the box really holds an int, then copies the 25 back out. The **cast** from lesson 1.11.4 is needed, because all the compiler knows about stored is that it's an object.
            - back is an ordinary int again, so `back + 5` is 30.

            **The rules:**

            1. Boxing happens by itself whenever a value type goes into an object variable, parameter or array, or into a variable of an interface it implements.
            2. Unboxing needs a cast, and the cast must name the exact type in the box: `(int)stored`.
            3. To check what's inside first, use a type pattern from lesson 2.9.4: `if (stored is int coins)` unboxes only if the box holds an int.
            4. A box holds a copy. Changing the original afterwards doesn't change the box, and changing the box doesn't change the original.
            5. Two boxes are two objects. `==` on two object variables asks whether they're the same box, not whether they hold the same number.

            **A struct in an interface variable is boxed too.** In lesson 2.11.3's trader exercise, `Offer(new Herb("moonleaf", 6))` boxed the herb, because Offer takes an ISellable. That's harmless when nothing changes. But calls through the interface work on the box, so a change made through it lands on the copy in the box, and the original never sees it.

            **Common mistakes:**

            - No cast: `int back = stored;` is **CS0266**, Cannot implicitly convert type 'object' to 'int'. An explicit conversion exists (are you missing a cast?).
            - The wrong type: if stored holds an int, `(long)stored` stops the program with an InvalidCastException, Unable to cast object of type 'System.Int32' to type 'System.Int64'. Unboxing never converts. Unbox the int, then convert it: `(long)(int)stored`.
            - Changing a struct through an interface variable, and expecting the original to change.
            """,
        UnderTheHood = """
            **What a box is.** An ordinary object on the heap, laid out like one of your classes' objects, with the bookkeeping every object carries, including which type it holds. That's how `is int` and the cast can check what's inside. A boxed int holds 4 bytes of number but takes 24 bytes of heap on a 64-bit phone or PC, because of that bookkeeping.

            **Why unboxing is strict.** Unboxing doesn't convert anything: it checks the type and copies the bytes back out. An int is 4 bytes and a long is 8, so there's nothing sensible to copy, and the program stops instead. Turning an int into a long is a separate step, which is what `(long)(int)stored` asks for: unbox the int, then widen it.

            **The cost.** Every box is a new object for the garbage collector to clear up later. One box is nothing. One for every value in a big array, every frame of a game, adds up. String interpolation is written so that it doesn't box: `$"{gold}"` writes the int's digits straight into the text. Generics, in unit 2.13, are the main way C# avoids boxing, and they're why .NET's lists of numbers, from unit 3.1, keep their ints unboxed.

            **Calls on a box.** When a struct is used through an interface variable, the variable refers to the box, so every call works on the box's copy. That's the copy trap of lesson 2.11.4 once more, in a new disguise, and one more reason to make structs readonly: a copy that can't change can't go wrong.
            """,
        Examples =
        [
            new WorkedExample(
                "In and out of the box",
                """
                int gold = 25;
                object stored = gold;
                int back = (int)stored;
                Console.WriteLine(back + 5);
                """,
                """
                This prints `30`.

                The second line boxes: C# makes a small object on the heap, copies 25 into it, and stored refers to it. The third line unboxes: the cast checks that the box holds an int and copies the number back out into back.

                **Try this:** take out the `(int)` on the third line, and read the error: CS0266. The compiler only knows stored is an object, so you must say what you expect inside.
                """),
            new WorkedExample(
                "A loot table of anything",
                """
                object[] drops = [25, "rusty key", 3.5, 40];
                int gold = 0;
                foreach (object drop in drops)
                {
                    if (drop is int coins)
                    {
                        gold += coins;
                    }
                    else if (drop is string item)
                    {
                        Console.WriteLine($"Found: {item}");
                    }
                    else
                    {
                        Console.WriteLine($"Something else: {drop}");
                    }
                }

                Console.WriteLine($"Gold: {gold}");
                """,
                """
                This prints:

                ```text
                Found: rusty key
                Something else: 3.5
                Gold: 65
                ```

                The array holds objects, so 25, 3.5 and 40 are each boxed as they go in. The string isn't boxed: it's already an object. In the loop, `drop is int coins` checks each box and unboxes it if it holds an int. The 3.5 is a double, so neither check matches, and it's printed as it is.

                **Try this:** add a `char` such as `'x'` to the array, and an `else if` that finds it.
                """),
            new WorkedExample(
                "The box holds a copy",
                """
                int arrows = 12;
                object counted = arrows;
                arrows -= 5;
                Console.WriteLine($"arrows: {arrows}");
                Console.WriteLine($"counted: {counted}");

                object first = 5;
                object second = 5;
                Console.WriteLine($"Same box: {first == second}");
                Console.WriteLine($"Same number: {(int)first == (int)second}");
                """,
                """
                This prints:

                ```text
                arrows: 7
                counted: 12
                Same box: False
                Same number: True
                ```

                counted's box got a copy of 12 when it was made, so taking 5 off arrows later doesn't reach it. first and second are two separate boxes, each holding 5. `==` on two objects asks whether they're the same object, and they aren't. Unboxing both and comparing the ints asks about the numbers.

                **Try this:** add `counted = arrows;` and print counted again. It's 7 now: a brand new box, with a fresh copy.
                """),
            new WorkedExample(
                "A struct through an interface",
                """
                var lantern = new Lantern(10);
                ILightable light = lantern;
                light.Burn();
                light.Burn();
                Console.WriteLine($"Through the interface: {light.Oil}");
                Console.WriteLine($"The lantern itself: {lantern.Oil}");

                interface ILightable
                {
                    int Oil { get; }
                    void Burn();
                }

                struct Lantern : ILightable
                {
                    public int Oil { get; private set; }

                    public Lantern(int oil)
                    {
                        Oil = oil;
                    }

                    public void Burn()
                    {
                        Oil--;
                    }
                }
                """,
                """
                This prints:

                ```text
                Through the interface: 8
                The lantern itself: 10
                ```

                `ILightable light = lantern;` boxes a copy of the lantern, and light refers to the box. Both Burn calls work on the box, so it's down to 8, while lantern still has its 10. Nothing warns you: the program just shows two different lanterns.

                **Try this:** change struct to class. Now light and lantern refer to one object, and both lines say 8.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int a = 5;
                object box = a;
                a = 9;
                Console.WriteLine(box);
                """,
                "What does this print?",
                ["5", "9", "14", "Error: box must be unboxed before it's printed"],
                0,
                "The box got a copy of 5 when it was made. Changing a afterwards doesn't touch it. WriteLine takes any object, so printing the box needs no cast."),
            new PredictQuestion(
                """
                object stored = 25;
                long big = (long)stored;
                Console.WriteLine(big);
                """,
                "What happens?",
                ["It stops with an InvalidCastException", "It prints 25", "Error CS0266", "It prints 0"],
                0,
                "The box holds an int, and unboxing must name the exact type in the box. (long)(int)stored would unbox the int, then widen it."),
            new PredictQuestion(
                """
                object first = 5;
                object second = 5;
                Console.WriteLine(first == second);
                """,
                "What does this print?",
                ["False", "True", "Error: == can't compare objects", "5"],
                0,
                "Each line boxes 5 into a new object. == on two object variables asks whether they're the same object, and they're two boxes."),
            new PredictQuestion(
                """
                object stored = 40;
                int gold = stored;
                """,
                "What does the compiler say?",
                ["Error CS0266: an object can't become an int without a cast", "Nothing: stored holds an int", "Error CS0019", "Warning: stored is never used"],
                0,
                "The compiler only knows stored is an object, so unboxing has to be asked for: int gold = (int)stored;."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Into the box and out",
                Prompt = """
                    Make an int `gold` of 25 and box it with `object stored = gold;`. Unbox it with a cast into an int, add 10, and print:

                    ```text
                    Gold: 35
                    ```
                    """,
                ExpectedOutput = "Gold: 35",
                MustContain = ["object stored = gold;", "(int)stored"],
                MustNotContain = ["35"],
                Hint = "Boxing happens by itself on the second line. Unboxing needs the cast: int back = (int)stored;.",
                Solution = """
                    int gold = 25;
                    object stored = gold;
                    int back = (int)stored;
                    Console.WriteLine($"Gold: {back + 10}");
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e2",
                Tier = ExerciseTier.Core,
                Title = "The merchant's ledger",
                Prompt = """
                    The ledger keeps its entries as objects. This won't run: **CS0266**, Cannot implicitly convert type 'object' to 'int'. An explicit conversion exists (are you missing a cast?). Unbox each entry with a cast so it prints:

                    ```text
                    Total: 49 gold
                    ```
                    """,
                StarterCode = """
                    object[] ledger = [12, 30, 7];
                    int total = 0;
                    foreach (object entry in ledger)
                    {
                        int gold = entry;
                        total += gold;
                    }

                    Console.WriteLine($"Total: {total} gold");
                    """,
                ExpectedOutput = "Total: 49 gold",
                MustContain = ["(int)entry"],
                Hint = "Every entry is a box holding an int, so (int)entry unboxes it.",
                Solution = """
                    object[] ledger = [12, 30, 7];
                    int total = 0;
                    foreach (object entry in ledger)
                    {
                        int gold = (int)entry;
                        total += gold;
                    }

                    Console.WriteLine($"Total: {total} gold");
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e3",
                Tier = ExerciseTier.Core,
                Title = "Gold among the drops",
                Prompt = """
                    Make `object[] drops = [25, "rusty key", 40, "wolf pelt", 10];`. Go through it with a foreach: add every int to a gold total, using `is int`, and print every string as it's found. Then print the total:

                    ```text
                    Found a rusty key
                    Found a wolf pelt
                    Gold: 75
                    ```
                    """,
                ExpectedOutput = "Found a rusty key\nFound a wolf pelt\nGold: 75",
                MustContain = ["object[]", "is int"],
                MustNotContain = ["75"],
                Hint = "if (drop is int coins) unboxes only when the drop holds an int; else if (drop is string item) catches the names.",
                Solution = """
                    object[] drops = [25, "rusty key", 40, "wolf pelt", 10];
                    int gold = 0;
                    foreach (object drop in drops)
                    {
                        if (drop is int coins)
                        {
                            gold += coins;
                        }
                        else if (drop is string item)
                        {
                            Console.WriteLine($"Found a {item}");
                        }
                    }

                    Console.WriteLine($"Gold: {gold}");
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Gold into copper",
                Prompt = """
                    The treasury's 1,200 gold is kept in an object, and each gold piece is worth 1,000 copper. This stops with an InvalidCastException, Unable to cast object of type 'System.Int32' to type 'System.Int64', because the box holds an int. Unbox the int first, then cast it to long, with `(long)(int)stored`:

                    ```text
                    Copper: 1200000
                    ```
                    """,
                StarterCode = """
                    object stored = 1200;
                    long copper = (long)stored * 1000;
                    Console.WriteLine($"Copper: {copper}");
                    """,
                ExpectedOutput = "Copper: 1200000",
                MustContain = ["(long)(int)stored"],
                Hint = "Unboxing never converts. (int)stored takes the int out of the box; (long) in front of that turns the int into a long.",
                Solution = """
                    object stored = 1200;
                    long copper = (long)(int)stored * 1000;
                    Console.WriteLine($"Copper: {copper}");
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "The box keeps its copy",
                Prompt = """
                    Without looking back, write a program that makes an int `arrows` of 12 and boxes it with `object counted = arrows;`. Take 5 off arrows, and print both. Then box arrows again with `counted = arrows;`, and print counted once more:

                    ```text
                    arrows: 7
                    counted: 12
                    counted again: 7
                    ```
                    """,
                ExpectedOutput = "arrows: 7\ncounted: 12\ncounted again: 7",
                MustContain = ["object counted = arrows;", "counted = arrows;"],
                Hint = "A box holds the copy it was made with. counted = arrows; makes a new box with a fresh copy.",
                Solution = """
                    int arrows = 12;
                    object counted = arrows;
                    arrows -= 5;
                    Console.WriteLine($"arrows: {arrows}");
                    Console.WriteLine($"counted: {counted}");
                    counted = arrows;
                    Console.WriteLine($"counted again: {counted}");
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Two tallies",
                Prompt = """
                    Write an interface `ICounter` with a read-only int `Count` and a method `void Add()`. Write a struct `Tally` that implements it, with Count as `{ get; private set; }` and an Add that adds one.

                    Make a tally, then put it in an interface variable with `ICounter counter = tally;`. Call Add twice through counter, and once on tally itself. Print both counts:

                    ```text
                    counter: 2
                    tally: 1
                    ```
                    """,
                ExpectedOutput = "counter: 2\ntally: 1",
                MustContain = ["interface ICounter", "struct Tally : ICounter", "ICounter counter = tally;"],
                Hint = "ICounter counter = tally; boxes a copy of the tally. Calls through counter change the box; calls on tally change the original.",
                Solution = """
                    var tally = new Tally();
                    ICounter counter = tally;
                    counter.Add();
                    counter.Add();
                    tally.Add();
                    Console.WriteLine($"counter: {counter.Count}");
                    Console.WriteLine($"tally: {tally.Count}");

                    interface ICounter
                    {
                        int Count { get; }
                        void Add();
                    }

                    struct Tally : ICounter
                    {
                        public int Count { get; private set; }

                        public void Add()
                        {
                            Count++;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Is there gold in it?",
                Prompt = """
                    Write a method `int GoldIn(object drop)` that gives back the number inside if the drop is an int, and 0 if it's anything else, using `is int`. Go through `object[] drops = [30, "torch", 12];` and print what GoldIn gives for each:

                    ```text
                    30 gold
                    0 gold
                    12 gold
                    ```
                    """,
                ExpectedOutput = "30 gold\n0 gold\n12 gold",
                MustContain = ["int GoldIn(object drop)", "is int"],
                Hint = "if (drop is int gold) { return gold; } unboxes only when it's safe. Anything else falls through to return 0;.",
                Solution = """
                    object[] drops = [30, "torch", 12];
                    foreach (object loot in drops)
                    {
                        Console.WriteLine($"{GoldIn(loot)} gold");
                    }

                    int GoldIn(object drop)
                    {
                        if (drop is int gold)
                        {
                            return gold;
                        }

                        return 0;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Sorting the spoils",
                Prompt = """
                    Write a readonly struct `Coins` with read-only Gold and Silver, a constructor that turns every 100 silver into a gold piece, a method `Coins Add(Coins other)`, and a ToString that gives `38 gold, 25 silver`.

                    The spoils of a fight are `object[] spoils = [25, "wolf pelt", new Coins(2, 50), 10, "amber ring", new Coins(0, 75)];`: ints are gold pieces, strings are items, and Coins are coins. Start a purse at `new Coins(0, 0)`. Go through the spoils: add each int to the purse as that many gold, add each Coins as it is, and print each item as `Pack: ` and its name. Then print the purse:

                    ```text
                    Pack: wolf pelt
                    Pack: amber ring
                    Purse: 38 gold, 25 silver
                    ```
                    """,
                ExpectedOutput = "Pack: wolf pelt\nPack: amber ring\nPurse: 38 gold, 25 silver",
                MustContain = ["readonly struct Coins", "object[] spoils", "is Coins"],
                MustNotContain = ["38", "25 silver"],
                Hint = "Each Coins in the array is boxed, and spoil is Coins coins unboxes it. An int becomes new Coins(gold, 0) before it's added. purse = purse.Add(...) keeps each new total.",
                Solution = """
                    object[] spoils = [25, "wolf pelt", new Coins(2, 50), 10, "amber ring", new Coins(0, 75)];
                    var purse = new Coins(0, 0);

                    foreach (object spoil in spoils)
                    {
                        if (spoil is int gold)
                        {
                            purse = purse.Add(new Coins(gold, 0));
                        }
                        else if (spoil is Coins coins)
                        {
                            purse = purse.Add(coins);
                        }
                        else if (spoil is string item)
                        {
                            Console.WriteLine($"Pack: {item}");
                        }
                    }

                    Console.WriteLine($"Purse: {purse}");

                    readonly struct Coins
                    {
                        public int Gold { get; }
                        public int Silver { get; }

                        public Coins(int gold, int silver)
                        {
                            Gold = gold + silver / 100;
                            Silver = silver % 100;
                        }

                        public Coins Add(Coins other) => new Coins(Gold + other.Gold, Silver + other.Silver);

                        public override string ToString() => $"{Gold} gold, {Silver} silver";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.6.d1",
                Prompt = "Each call should burn one hour of oil, so this should print `Oil left: 8`, but it prints `Oil left: 10`. Lantern is a struct, so every call to LightTheWay boxes a fresh copy, and the copy is what burns. A lantern that burns down is one thing that changes, so make it a class.",
                BrokenCode = """
                    var lantern = new Lantern(10);
                    LightTheWay(lantern);
                    LightTheWay(lantern);
                    Console.WriteLine($"Oil left: {lantern.Oil}");

                    void LightTheWay(ILightable light)
                    {
                        light.Burn();
                    }

                    interface ILightable
                    {
                        void Burn();
                    }

                    struct Lantern : ILightable
                    {
                        public int Oil { get; private set; }

                        public Lantern(int oil)
                        {
                            Oil = oil;
                        }

                        public void Burn()
                        {
                            Oil--;
                        }
                    }
                    """,
                ExpectedOutput = "Oil left: 8",
                Hint = "Change struct to class. Then LightTheWay gets a reference to the one lantern, not a box holding a copy.",
                Solution = """
                    var lantern = new Lantern(10);
                    LightTheWay(lantern);
                    LightTheWay(lantern);
                    Console.WriteLine($"Oil left: {lantern.Oil}");

                    void LightTheWay(ILightable light)
                    {
                        light.Burn();
                    }

                    interface ILightable
                    {
                        void Burn();
                    }

                    class Lantern : ILightable
                    {
                        public int Oil { get; private set; }

                        public Lantern(int oil)
                        {
                            Oil = oil;
                        }

                        public void Burn()
                        {
                            Oil--;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is boxing?",
                null,
                ["Wrapping a value type in an object on the heap, so it can go where an object is expected", "Turning an object into a struct", "Putting several values in an array", "Making a class sealed"],
                0,
                "C# copies the value into a new object made to hold it. Unboxing copies it back out, with a cast."),
            new QuizQuestion(
                "What does unboxing need?",
                null,
                ["A cast naming the exact type in the box, such as (int)stored", "Nothing: it happens by itself", "A call to an Unbox method", "The new keyword"],
                0,
                "Boxing happens by itself, but unboxing must be asked for, because the compiler only knows the variable holds an object."),
            new QuizQuestion(
                "stored holds a boxed int. What happens here?",
                "double d = (double)stored;",
                ["It stops with an InvalidCastException", "d becomes the number as a double", "Error CS0266", "d becomes 0"],
                0,
                "Unboxing never converts: the cast must name the type in the box. (double)(int)stored would unbox the int, then convert it."),
            new QuizQuestion(
                "A struct is put in an interface variable and changed through it. What happens to the original struct?",
                null,
                ["Nothing: the interface variable refers to a boxed copy", "It changes too, since they're linked", "It becomes null", "The program won't compile"],
                0,
                "Putting a struct in an interface variable boxes a copy. Calls through the variable change the box."),
            new QuizQuestion(
                "Which of these lines boxes a value?",
                null,
                ["object thing = 7;", "int n = 7;", "string s = \"7\";", "var d = 7.0;"],
                0,
                "Only the first puts a value type into an object variable. A string is already an object, and the others are plain value types."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.6.c1", "What is boxing?", "Copying a value type into a new object on the heap, so it can go where an object is expected."),
            new RecapCard("2.11.6.c2", "How do you unbox?", "With a cast naming the exact type in the box, such as (int)stored, or safely with stored is int gold."),
            new RecapCard("2.11.6.c3", "Does a box change when the original value does?", "No. A box holds a copy, taken when it was made."),
            new RecapCard("2.11.6.c4", "When is a struct boxed without you writing object?", "When it's put in a variable, parameter or array of an interface type it implements."),
        ],
    };

    private static LessonContent StructOrClass() => new()
    {
        LessonId = "2.11.7",
        Concept = """
            You can now make a type in two ways, as a class or as a **struct**, and a struct can be a **readonly struct**. Each fits a different kind of thing. The wrong choice causes the bugs this unit has shown: changes that vanish because they landed on a copy, and changes that spread because two owners shared one object. This lesson puts the choice in one place.

            **Three questions, in order:**

            1. Does it have an identity? Is there one of it that other code refers to, whose changes everyone should see? A hero, a wolf in a fight, a chest that's been looted, a shop and its stock, a lantern burning down. Make it a class.
            2. Does it need inheritance? Only classes have it, so a family of monsters is a family of classes.
            3. Is it a small value that's one idea, where two with the same numbers are interchangeable? A position, an amount of coins, a damage range, a set of stats, a cooldown. Make it a readonly struct.

            Think of an inn. The innkeeper is a class: there's one of her, and once she learns your name, everyone who talks to her afterwards finds she knows it. The coins you pay her with are values: nobody asks which gold piece you handed over, only how much it was.

            **Both kinds, working together:**

            ```
            var ayla = new Hero("Ayla", new Position(0, 0));
            ayla.Walk(2, 1);
            ayla.Walk(1, 3);
            Console.WriteLine(ayla);

            class Hero(string name, Position start)
            {
                public string Name { get; } = name;
                public Position Position { get; private set; } = start;

                public void Walk(int dx, int dy)
                {
                    Position = Position.Moved(dx, dy);
                }

                public override string ToString() => $"{Name} at {Position}";
            }

            readonly struct Position
            {
                public int X { get; }
                public int Y { get; }

                public Position(int x, int y)
                {
                    X = x;
                    Y = y;
                }

                public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                public override string ToString() => $"({X}, {Y})";
            }
            ```

            ```text
            Ayla at (3, 4)
            ```

            Hero is a class: there's one Ayla, and any code holding a reference to her sees her move. Position is a readonly struct: a value. When Ayla walks, her old position doesn't change; her Position property is given a new one. Most real designs mix the two like this: classes for the things in the world, readonly structs for the small values they hold.

            **Microsoft's guidelines.** .NET's own design guidelines say to consider a struct for small values that are short-lived or mostly kept inside other objects, and to avoid one unless it has all four of these:

            - it stands for a single value, as an int or a DateTime does;
            - it's smaller than 16 bytes: a few ints, not a dozen fields;
            - it's immutable;
            - it won't need to be boxed often.

            **The rules:**

            1. An identity, or changes that others should see: a class.
            2. Inheritance: a class.
            3. A small single value: a readonly struct.
            4. When in doubt, a class. Most types in most programs are classes; structs are for small values.

            **Signs of a wrong choice:**

            - A value written as a class: changes spread. Two heroes handed the same Stats object both get stronger when one trains, because of **aliasing** (lesson 2.5.2).
            - An identity written as a struct: changes vanish. Damage lands on a copy, or on a box, and changing one through a property is **CS1612**, Cannot modify the return value of 'Party.Leader' because it is not a variable.
            - A struct that changes: the vanishing changes of lesson 2.11.4. Make it readonly.
            - A big struct: every assignment and every call copies all of it.
            """,
        UnderTheHood = """
            **What a class costs.** Each object is a separate block on the heap, with the bookkeeping every object carries. Variables hold 8-byte references, so passing one around is cheap, and sharing is the whole point. Every object is work for the garbage collector once nothing refers to it.

            **What a struct costs.** A struct has no object of its own when it's a local variable, a field or an array element: its bytes sit right where the variable is, and an array of them is one block of memory. The price is copying, every time it's assigned, passed or returned, and boxing whenever it meets object or an interface.

            **Choose by meaning first.** Decide what the thing is: someone or something with an identity, or a value. That decides nearly every case, and it's what makes the code read naturally. Switching a class to a struct to make a program faster is only worth it when a measurement shows it helps; unit 14.4 shows how to measure.

            **In Unity.** Unity's own types follow the same split: its positions and colours are structs, and its game objects are classes. In Part 5 you'll recognise both kinds straight away.

            **One more kind is coming.** Unit 2.12 adds records, classes and structs that C# writes the comparing and printing for, and lesson 2.12.7 widens this choice to include them.
            """,
        Examples =
        [
            new WorkedExample(
                "Both kinds, working together",
                """
                var ayla = new Hero("Ayla", new Position(0, 0));
                ayla.Walk(2, 1);
                ayla.Walk(1, 3);
                Console.WriteLine(ayla);

                class Hero(string name, Position start)
                {
                    public string Name { get; } = name;
                    public Position Position { get; private set; } = start;

                    public void Walk(int dx, int dy)
                    {
                        Position = Position.Moved(dx, dy);
                    }

                    public override string ToString() => $"{Name} at {Position}";
                }

                readonly struct Position
                {
                    public int X { get; }
                    public int Y { get; }

                    public Position(int x, int y)
                    {
                        X = x;
                        Y = y;
                    }

                    public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                    public override string ToString() => $"({X}, {Y})";
                }
                """,
                """
                This prints `Ayla at (3, 4)`.

                Walk replaces Ayla's Position with a new value each time: (0, 0), then (2, 1), then (3, 4). The hero is one object throughout. Her positions are values that come and go.

                **Try this:** add `var leader = ayla;` before the walks, and print leader at the end. It says Ayla at (3, 4) too: leader and ayla are the same hero, as they should be.
                """),
            new WorkedExample(
                "A value written as a class",
                """
                var start = new Stats(10, 8);
                var ayla = new Hero("Ayla", start);
                var bram = new Hero("Bram", start);
                ayla.Train();
                Console.WriteLine($"Ayla: {ayla.Stats.Might} might");
                Console.WriteLine($"Bram: {bram.Stats.Might} might");

                class Hero(string name, Stats stats)
                {
                    public string Name { get; } = name;
                    public Stats Stats { get; } = stats;

                    public void Train()
                    {
                        Stats.Might += 2;
                    }
                }

                class Stats(int might, int vigour)
                {
                    public int Might { get; set; } = might;
                    public int Vigour { get; set; } = vigour;
                }
                """,
                """
                This prints:

                ```text
                Ayla: 12 might
                Bram: 12 might
                ```

                Bram never trained, yet he got stronger. Stats is a class, so both heroes hold a reference to the one start object, and Ayla's training changed it for both. Starting stats are a value, not someone, and they should have been copied.

                **Try this:** before reading on, predict what changes if each hero is given `new Stats(10, 8)` of their own. It fixes this program, but the next example fixes the cause.
                """),
            new WorkedExample(
                "The same, as a readonly struct",
                """
                var start = new Stats(10, 8);
                var ayla = new Hero("Ayla", start);
                var bram = new Hero("Bram", start);
                ayla.Train();
                Console.WriteLine($"Ayla: {ayla.Stats.Might} might");
                Console.WriteLine($"Bram: {bram.Stats.Might} might");

                class Hero(string name, Stats stats)
                {
                    public string Name { get; } = name;
                    public Stats Stats { get; private set; } = stats;

                    public void Train()
                    {
                        Stats = Stats.Trained(2);
                    }
                }

                readonly struct Stats
                {
                    public int Might { get; }
                    public int Vigour { get; }

                    public Stats(int might, int vigour)
                    {
                        Might = might;
                        Vigour = vigour;
                    }

                    public Stats Trained(int extraMight) => new Stats(Might + extraMight, Vigour);
                }
                """,
                """
                This prints:

                ```text
                Ayla: 12 might
                Bram: 10 might
                ```

                Now each hero gets a copy of start, and nothing can change a copy anyway. Train gives Ayla new stats and leaves Bram's alone. Sharing a starting value has become safe, without anyone having to remember to copy it.

                **Try this:** make a third hero, Cole, from the same start, and train him twice. Predict all three lines first.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var grey = new Wolf(30);
                Strike(grey, 8);
                Console.WriteLine(grey.Health);

                void Strike(Wolf wolf, int damage)
                {
                    wolf.Health -= damage;
                }

                struct Wolf
                {
                    public int Health { get; set; }

                    public Wolf(int health)
                    {
                        Health = health;
                    }
                }
                """,
                "What does this print, and what does it tell you?",
                ["30: the blow hit a copy, so a wolf should be a class", "22: the wolf took the blow", "8: Health became the damage", "Error: a struct can't be passed to a method"],
                0,
                "Strike gets a copy of the wolf. A wolf in a fight is someone, and its health is a change everyone should see, so it should be a class."),
            new PredictQuestion(
                """
                var ayla = new Hero("Ayla", new Position(0, 0));
                var leader = ayla;
                leader.Walk(1, 0);
                Console.WriteLine(ayla.Position);

                class Hero(string name, Position start)
                {
                    public string Name { get; } = name;
                    public Position Position { get; private set; } = start;

                    public void Walk(int dx, int dy)
                    {
                        Position = Position.Moved(dx, dy);
                    }
                }

                readonly struct Position
                {
                    public int X { get; }
                    public int Y { get; }

                    public Position(int x, int y)
                    {
                        X = x;
                        Y = y;
                    }

                    public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                    public override string ToString() => $"({X}, {Y})";
                }
                """,
                "What does this print?",
                ["(1, 0)", "(0, 0)", "Error: a Position can't change", "Error CS1612"],
                0,
                "Hero is a class, so leader and ayla are the same hero. Walking through leader gives that one hero a new Position, which ayla sees."),
            new PredictQuestion(
                """
                var start = new Stats(10);
                var ayla = new Hero(start);
                var bram = new Hero(start);
                ayla.Stats.Might += 5;
                Console.WriteLine(bram.Stats.Might);

                class Hero(Stats stats)
                {
                    public Stats Stats { get; } = stats;
                }

                class Stats(int might)
                {
                    public int Might { get; set; } = might;
                }
                """,
                "What does this print?",
                ["15", "10", "5", "Error CS1612"],
                0,
                "Stats is a class, so both heroes share the one start object. That's a value written as a class: the change spreads to Bram."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.7.e1",
                Tier = ExerciseTier.Core,
                Title = "A wolf is someone",
                Prompt = """
                    Ayla strikes Grey for 8 and Ash for 5, but the wolves never get hurt: Wolf is a struct, so Strike gets a copy of each one. A wolf in a fight is someone, whose health everyone should see change. Make Wolf a class, so it prints:

                    ```text
                    Grey: 22 health
                    Ash: 20 health
                    ```
                    """,
                StarterCode = """
                    Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 25)];
                    Strike(pack[0], 8);
                    Strike(pack[1], 5);
                    foreach (Wolf wolf in pack)
                    {
                        Console.WriteLine($"{wolf.Name}: {wolf.Health} health");
                    }

                    void Strike(Wolf target, int damage)
                    {
                        target.Health -= damage;
                    }

                    struct Wolf
                    {
                        public string Name { get; }
                        public int Health { get; set; }

                        public Wolf(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }
                    }
                    """,
                ExpectedOutput = "Grey: 22 health\nAsh: 20 health",
                MustContain = ["class Wolf"],
                MustNotContain = ["struct Wolf"],
                Hint = "One word changes. With a class, Strike gets a reference to the wolf in the array, not a copy of it.",
                Solution = """
                    Wolf[] pack = [new Wolf("Grey", 30), new Wolf("Ash", 25)];
                    Strike(pack[0], 8);
                    Strike(pack[1], 5);
                    foreach (Wolf wolf in pack)
                    {
                        Console.WriteLine($"{wolf.Name}: {wolf.Health} health");
                    }

                    void Strike(Wolf target, int damage)
                    {
                        target.Health -= damage;
                    }

                    class Wolf
                    {
                        public string Name { get; }
                        public int Health { get; set; }

                        public Wolf(string name, int health)
                        {
                            Name = name;
                            Health = health;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Coins aren't someone",
                Prompt = """
                    Ayla and Bram are each paid the same wage, but when Ayla spends 4 gold, Bram's purse goes down too: Coins is a class, so they share one object. Coins are a value. Make Coins a readonly struct with a read-only Gold, a constructor, and a method `Coins Spent(int gold)` that returns new coins with that much less. Then make Spend replace the purse with `Purse = Purse.Spent(gold);`:

                    ```text
                    Ayla: 6 gold
                    Bram: 10 gold
                    ```
                    """,
                StarterCode = """
                    var wage = new Coins(10);
                    var ayla = new Hero("Ayla", wage);
                    var bram = new Hero("Bram", wage);
                    ayla.Spend(4);
                    ayla.Show();
                    bram.Show();

                    class Hero(string name, Coins purse)
                    {
                        public string Name { get; } = name;
                        public Coins Purse { get; private set; } = purse;

                        public void Spend(int gold)
                        {
                            Purse.Gold -= gold;
                        }

                        public void Show() => Console.WriteLine($"{Name}: {Purse.Gold} gold");
                    }

                    class Coins(int gold)
                    {
                        public int Gold { get; set; } = gold;
                    }
                    """,
                ExpectedOutput = "Ayla: 6 gold\nBram: 10 gold",
                MustContain = ["readonly struct Coins", "Coins Spent(int gold)", "Purse = Purse.Spent(gold);"],
                Hint = "Spent returns new Coins(Gold - gold). Each hero then holds coins of their own, and spending replaces them.",
                Solution = """
                    var wage = new Coins(10);
                    var ayla = new Hero("Ayla", wage);
                    var bram = new Hero("Bram", wage);
                    ayla.Spend(4);
                    ayla.Show();
                    bram.Show();

                    class Hero(string name, Coins purse)
                    {
                        public string Name { get; } = name;
                        public Coins Purse { get; private set; } = purse;

                        public void Spend(int gold)
                        {
                            Purse = Purse.Spent(gold);
                        }

                        public void Show() => Console.WriteLine($"{Name}: {Purse.Gold} gold");
                    }

                    readonly struct Coins
                    {
                        public int Gold { get; }

                        public Coins(int gold)
                        {
                            Gold = gold;
                        }

                        public Coins Spent(int gold) => new Coins(Gold - gold);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.7.e3",
                Tier = ExerciseTier.Core,
                Title = "An explorer and her place",
                Prompt = """
                    Write a readonly struct `Position` with read-only X and Y, a constructor, a method `Position Moved(int dx, int dy)` and a ToString that gives `(X, Y)`. Write `class Explorer(string name, Position start)` with a read-only `Name`, a `Position` that only Explorer can set, a method `Walk(int dx, int dy)` that gives it a moved position, and a ToString that gives `Cole at (5, 5)`.

                    Make Cole at (5, 5) and print him. Walk him (-2, 0) and print him, then (0, -3) and print him:

                    ```text
                    Cole at (5, 5)
                    Cole at (3, 5)
                    Cole at (3, 2)
                    ```
                    """,
                ExpectedOutput = "Cole at (5, 5)\nCole at (3, 5)\nCole at (3, 2)",
                MustContain = ["readonly struct Position", "class Explorer(string name, Position start)"],
                MustNotContain = ["(3, 5)", "(3, 2)"],
                Hint = "The explorer is someone, so a class; his position is a value, so a readonly struct. Walk sets Position = Position.Moved(dx, dy);.",
                Solution = """
                    var cole = new Explorer("Cole", new Position(5, 5));
                    Console.WriteLine(cole);
                    cole.Walk(-2, 0);
                    Console.WriteLine(cole);
                    cole.Walk(0, -3);
                    Console.WriteLine(cole);

                    class Explorer(string name, Position start)
                    {
                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void Walk(int dx, int dy)
                        {
                            Position = Position.Moved(dx, dy);
                        }

                        public override string ToString() => $"{Name} at {Position}";
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.7.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Sharpening one blade",
                Prompt = """
                    Without looking back, choose a kind for each of these and write them. A damage range, such as 6 to 11, is a value: write a readonly struct `DamageRange` with read-only Min and Max, a constructor, and a ToString that gives `6-11`. A weapon is something the hero owns and improves: write `class Weapon(string name, DamageRange damage)` with a read-only Name, a Damage that only Weapon can set, a method `Sharpen()` that raises both ends of the range by 1, and a ToString that gives `Sword: 7-12`.

                    Make a sword and an axe from the same range of 6 to 11. Sharpen the sword, and print both:

                    ```text
                    Sword: 7-12
                    Axe: 6-11
                    ```
                    """,
                ExpectedOutput = "Sword: 7-12\nAxe: 6-11",
                MustContain = ["readonly struct DamageRange", "class Weapon"],
                MustNotContain = ["7-12", "6-11"],
                Hint = "Sharpen replaces the range: Damage = new DamageRange(Damage.Min + 1, Damage.Max + 1);. Because the range is a value, the axe's copy is untouched.",
                Solution = """
                    var common = new DamageRange(6, 11);
                    var sword = new Weapon("Sword", common);
                    var axe = new Weapon("Axe", common);
                    sword.Sharpen();
                    Console.WriteLine(sword);
                    Console.WriteLine(axe);

                    class Weapon(string name, DamageRange damage)
                    {
                        public string Name { get; } = name;
                        public DamageRange Damage { get; private set; } = damage;

                        public void Sharpen()
                        {
                            Damage = new DamageRange(Damage.Min + 1, Damage.Max + 1);
                        }

                        public override string ToString() => $"{Name}: {Damage}";
                    }

                    readonly struct DamageRange
                    {
                        public int Min { get; }
                        public int Max { get; }

                        public DamageRange(int min, int max)
                        {
                            Min = min;
                            Max = max;
                        }

                        public override string ToString() => $"{Min}-{Max}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "One chest, two looters",
                Prompt = """
                    Write a readonly struct `Coins` with read-only Gold and Silver, a constructor, a computed `bool IsNothing` that's true when both are 0, and a ToString that gives `3 gold, 40 silver`. Write `class Chest(Coins coins)` that keeps its coins in a private field and has a method `Coins TakeAll()` that hands back what's inside and leaves the chest with nothing.

                    Write a method `void Loot(string hero, Chest target)` that takes everything and says what was found. Ayla loots a chest of 3 gold and 40 silver, then Bram loots the same chest:

                    ```text
                    Ayla takes 3 gold, 40 silver.
                    Bram finds the chest empty.
                    ```
                    """,
                ExpectedOutput = "Ayla takes 3 gold, 40 silver.\nBram finds the chest empty.",
                MustContain = ["readonly struct Coins", "class Chest", "Coins TakeAll()"],
                Hint = "The chest is one thing both heroes reach, so it's a class, and its emptying must show for everyone. The coins are a value: TakeAll copies them out, then sets the field to new Coins(0, 0).",
                Solution = """
                    var chest = new Chest(new Coins(3, 40));
                    Loot("Ayla", chest);
                    Loot("Bram", chest);

                    void Loot(string hero, Chest target)
                    {
                        Coins found = target.TakeAll();
                        if (found.IsNothing)
                        {
                            Console.WriteLine($"{hero} finds the chest empty.");
                        }
                        else
                        {
                            Console.WriteLine($"{hero} takes {found}.");
                        }
                    }

                    class Chest(Coins coins)
                    {
                        private Coins _coins = coins;

                        public Coins TakeAll()
                        {
                            Coins taken = _coins;
                            _coins = new Coins(0, 0);
                            return taken;
                        }
                    }

                    readonly struct Coins
                    {
                        public int Gold { get; }
                        public int Silver { get; }

                        public Coins(int gold, int silver)
                        {
                            Gold = gold;
                            Silver = silver;
                        }

                        public bool IsNothing => Gold == 0 && Silver == 0;

                        public override string ToString() => $"{Gold} gold, {Silver} silver";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Back to camp",
                Prompt = """
                    Write a readonly struct `Position` with read-only X and Y, a constructor, a ToString that gives `(X, Y)`, and a method `int StepsTo(Position other)` that gives the difference in X plus the difference in Y, each made positive with Math.Abs.

                    Write `class Hero(string name, Position start)` with a read-only Name, a Position only Hero can set, and a method `MoveTo(Position place)` that prints how many steps the hero walks and where to, then moves the hero there. Make Ayla at (0, 1) and Bram at (4, 4) in a `Hero[] party`, and use a foreach to move every hero to camp at (2, 2):

                    ```text
                    Ayla walks 3 steps to (2, 2)
                    Bram walks 4 steps to (2, 2)
                    ```
                    """,
                ExpectedOutput = "Ayla walks 3 steps to (2, 2)\nBram walks 4 steps to (2, 2)",
                MustContain = ["readonly struct Position", "class Hero", "foreach", "MoveTo(Position place)"],
                MustNotContain = ["3 steps", "4 steps"],
                Hint = "A foreach over an array of a class hands you a reference to each hero, so calling hero.MoveTo(camp) moves the hero in the array. Work out the steps before you change Position.",
                Solution = """
                    var camp = new Position(2, 2);
                    Hero[] party = [new Hero("Ayla", new Position(0, 1)), new Hero("Bram", new Position(4, 4))];

                    foreach (Hero hero in party)
                    {
                        hero.MoveTo(camp);
                    }

                    class Hero(string name, Position start)
                    {
                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            Console.WriteLine($"{Name} walks {Position.StepsTo(place)} steps to {place}");
                            Position = place;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Same place, different heroes",
                Prompt = """
                    Write a readonly struct `Position` with read-only X and Y, a constructor, and a method `bool SameAs(Position other)` that's true when both match. Write `class Hero(string name)` with a read-only Name.

                    Make two positions that are both (2, 3), and two heroes that are both called Ayla. Print whether the positions are the same place, using SameAs, and whether the heroes are the same hero, using `==`:

                    ```text
                    Same place: True
                    Same hero: False
                    ```
                    """,
                ExpectedOutput = "Same place: True\nSame hero: False",
                MustContain = ["readonly struct Position", "class Hero", "SameAs("],
                MustNotContain = ["True", "False"],
                Hint = "Two positions with the same numbers are the same place: that's what makes a value. Two heroes made with two news are two people, whatever their names, and == on a class asks whether they're the same object.",
                Solution = """
                    var camp = new Position(2, 3);
                    var fire = new Position(2, 3);
                    var first = new Hero("Ayla");
                    var second = new Hero("Ayla");
                    Console.WriteLine($"Same place: {camp.SameAs(fire)}");
                    Console.WriteLine($"Same hero: {first == second}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The caravan",
                Prompt = """
                    A trade caravan crosses the map, paying 15 silver for every step. Choose a kind for each type and write them:

                    - `Position`, with read-only X and Y, a constructor, `Position Moved(int dx, int dy)` and a ToString that gives `(X, Y)`.
                    - `Coins`, holding only a read-only total of `Silver`, with a constructor, `Coins Spent(int silver)`, and a ToString that shows it as gold and silver, 100 silver to the gold: `1 gold, 55 silver`.
                    - `Caravan(Position start, Coins purse)`, with a Position and a Purse that only it can set, a `Show()` method, and a `Travel(int dx, int dy)` method. Travel works out the steps, the difference in X plus the difference in Y made positive with Math.Abs, and the cost. If the purse can't pay, it prints `Not enough silver to travel 2 steps.` and stays put; otherwise it moves, pays, and shows the caravan.

                    Start the caravan at (0, 0) with 200 silver and show it. Travel (3, 0), (0, -2), (4, 4) and (2, 0), then show it again:

                    ```text
                    Caravan at (0, 0) with 2 gold, 0 silver
                    Caravan at (3, 0) with 1 gold, 55 silver
                    Caravan at (3, -2) with 1 gold, 25 silver
                    Caravan at (7, 2) with 0 gold, 5 silver
                    Not enough silver to travel 2 steps.
                    Caravan at (7, 2) with 0 gold, 5 silver
                    ```
                    """,
                ExpectedOutput = "Caravan at (0, 0) with 2 gold, 0 silver\nCaravan at (3, 0) with 1 gold, 55 silver\nCaravan at (3, -2) with 1 gold, 25 silver\nCaravan at (7, 2) with 0 gold, 5 silver\nNot enough silver to travel 2 steps.\nCaravan at (7, 2) with 0 gold, 5 silver",
                MustContain = ["class Caravan", "readonly struct Position", "readonly struct Coins"],
                MustNotContain = ["55 silver", "(7, 2)"],
                Hint = "The caravan is one thing that moves and spends, so a class. Positions and amounts are values, so readonly structs. Keep 15 in a const, and check the cost against Purse.Silver before changing anything.",
                Solution = """
                    var caravan = new Caravan(new Position(0, 0), new Coins(200));
                    caravan.Show();
                    caravan.Travel(3, 0);
                    caravan.Travel(0, -2);
                    caravan.Travel(4, 4);
                    caravan.Travel(2, 0);
                    caravan.Show();

                    class Caravan(Position start, Coins purse)
                    {
                        private const int SilverPerStep = 15;

                        public Position Position { get; private set; } = start;
                        public Coins Purse { get; private set; } = purse;

                        public void Travel(int dx, int dy)
                        {
                            int steps = Math.Abs(dx) + Math.Abs(dy);
                            int cost = steps * SilverPerStep;
                            if (cost > Purse.Silver)
                            {
                                Console.WriteLine($"Not enough silver to travel {steps} steps.");
                                return;
                            }

                            Position = Position.Moved(dx, dy);
                            Purse = Purse.Spent(cost);
                            Show();
                        }

                        public void Show() => Console.WriteLine($"Caravan at {Position} with {Purse}");
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public override string ToString() => $"({X}, {Y})";
                    }

                    readonly struct Coins
                    {
                        public int Silver { get; }

                        public Coins(int silver)
                        {
                            Silver = silver;
                        }

                        public Coins Spent(int silver) => new Coins(Silver - silver);

                        public override string ToString() => $"{Silver / 100} gold, {Silver % 100} silver";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.7.d1",
                Prompt = "Wren's loyalty should rise by 5, so this should print `Wren: loyalty 55`. It won't run: **CS1612**, Cannot modify the return value of 'Party.Leader' because it is not a variable. Wren is someone: there's one of her, and her loyalty changes as the story goes. Make Companion a class.",
                BrokenCode = """
                    var party = new Party(new Companion("Wren", 50));
                    party.Leader.Loyalty += 5;
                    Console.WriteLine($"{party.Leader.Name}: loyalty {party.Leader.Loyalty}");

                    class Party(Companion leader)
                    {
                        public Companion Leader { get; } = leader;
                    }

                    struct Companion
                    {
                        public string Name { get; }
                        public int Loyalty { get; set; }

                        public Companion(string name, int loyalty)
                        {
                            Name = name;
                            Loyalty = loyalty;
                        }
                    }
                    """,
                ExpectedOutput = "Wren: loyalty 55",
                Hint = "CS1612 here is the compiler noticing an identity written as a struct. With a class, party.Leader hands back a reference to Wren herself, so the change lands on her.",
                Solution = """
                    var party = new Party(new Companion("Wren", 50));
                    party.Leader.Loyalty += 5;
                    Console.WriteLine($"{party.Leader.Name}: loyalty {party.Leader.Loyalty}");

                    class Party(Companion leader)
                    {
                        public Companion Leader { get; } = leader;
                    }

                    class Companion
                    {
                        public string Name { get; }
                        public int Loyalty { get; set; }

                        public Companion(string name, int loyalty)
                        {
                            Name = name;
                            Loyalty = loyalty;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "A shop has a name and a stock of goods that the player buys from. Struct or class?",
                null,
                ["A class: there's one shop, and everyone should see its stock change", "A readonly struct: it's small", "A struct, so buying makes a copy", "Either: it makes no difference"],
                0,
                "The shop has an identity, and its changes must be seen by everyone who visits it. That's a class."),
            new QuizQuestion(
                "A position on the map. Struct or class?",
                null,
                ["A readonly struct: it's a small value, and two equal positions are interchangeable", "A class, so it can be shared", "A class, because it has two numbers", "A struct with { get; set; }, so it can move"],
                0,
                "A position is one small value. Moving means getting a new position, not changing the old one."),
            new QuizQuestion(
                "Which is a sign that a value was written as a class?",
                null,
                ["Two heroes handed the same object both change when one of them is changed", "CS1612 when changing it through a property", "A change that lands on a copy and vanishes", "It can't be null"],
                0,
                "That's a change that spreads, through aliasing. The other signs point the other way: an identity written as a struct."),
            new QuizQuestion(
                "Microsoft's guidelines suggest a struct only when it has all of which?",
                null,
                ["A single value, under 16 bytes, immutable, and rarely boxed", "Lots of fields, so copying is worth it", "A base class to inherit from", "Methods that change it"],
                0,
                "Small, single, unchanging values that seldom meet object or an interface: that's what structs are good at."),
            new QuizQuestion(
                "Which of these must be a class?",
                null,
                ["A Monster that Wolf and Ghost inherit from", "A pair of numbers for a damage range", "An amount of gold and silver", "A cooldown counting down turns"],
                0,
                "Only classes have inheritance. The others are small values, which suit readonly structs."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.7.c1", "When should a type be a class?", "When it has an identity, one of it that other code refers to and whose changes everyone should see, or when it needs inheritance."),
            new RecapCard("2.11.7.c2", "When should a type be a readonly struct?", "When it's a small single value, such as a position or an amount of coins, where two equal values are interchangeable."),
            new RecapCard("2.11.7.c3", "What's the sign of a value written as a class?", "Changes that spread: two owners share one object, so changing it for one changes it for both."),
            new RecapCard("2.11.7.c4", "What's the sign of an identity written as a struct?", "Changes that vanish: they land on copies or boxes, and CS1612 appears when you change one through a property."),
        ],
    };

    private static LessonContent ProjectCoordinatesOnTheMap() => new()
    {
        LessonId = "2.11.8",
        Concept = """
            **What you'll build:** a scout's walk through the Ashen Marsh, a zone laid out as a grid of 5 by 5 squares. (0, 0) is the north-west corner; X grows to the east and Y to the south, so walking north means one less Y. Three landmarks stand in the marsh. The player types a direction to walk one square, `where` to hear how far away each landmark is, `back` to undo the last step, or `quit`.

            It uses the whole unit, and no new C#: a readonly struct for positions, which can be copied and handed around without a care; classes for the things with an identity, which are the explorer, the landmarks, the map and the expedition that runs the rules; a copied position as the undo; and values that are replaced, never changed.

            **The marsh:**

            ```text
            Old Mill:      (2, 0)
            Sunken Shrine: (2, 2)
            Heron Tower:   (4, 4)
            ```

            Wren the scout starts at (0, 0). Walking off the grid isn't allowed, and she says so.

            **A sample run.** The questions are printed with WriteLine, and the sample shows only what the program prints, the way the checks see it. If the player types `e`, `e`, `n`, `s`, `s`, `where`, `back`, `jump` and `quit`, it prints:

            ```text
            THE ASHEN MARSH
            Wren starts at (0, 0).
            Move? (n, e, s, w, where, back or quit)
            Wren walks to (1, 0).
            Move? (n, e, s, w, where, back or quit)
            Wren walks to (2, 0). Here: Old Mill.
            Move? (n, e, s, w, where, back or quit)
            The edge of the marsh. Wren stays at (2, 0).
            Move? (n, e, s, w, where, back or quit)
            Wren walks to (2, 1).
            Move? (n, e, s, w, where, back or quit)
            Wren walks to (2, 2). Here: Sunken Shrine.
            Move? (n, e, s, w, where, back or quit)
            Old Mill: 2 steps
            Sunken Shrine: here
            Heron Tower: 4 steps
            Move? (n, e, s, w, where, back or quit)
            Wren goes back to (2, 1).
            Move? (n, e, s, w, where, back or quit)
            Wren doesn't know that command.
            Move? (n, e, s, w, where, back or quit)
            Wren ends the day at (2, 1).
            ```

            **The plan:**

            1. Positions: a readonly struct that can move.
            2. Distances: the steps between two positions, and whether they're the same place.
            3. Landmarks and the map: what stands where, and where the edges are.
            4. The explorer: someone who moves, and remembers one step back.
            5. Walking: turning n, e, s and w into moves, with the edges checked.
            6. Where is everything: the distance to every landmark.
            7. One command at a time: where, back, a direction, or something unknown.
            8. The marsh, with the player.

            Steps 1 to 7 test the types with a few lines at the top of the program. Step 8 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Decide the kinds first.** Before any code, list the things in the program and ask lesson 2.11.7's questions of each. A position is a small value, and two equal positions are the same place: a readonly struct. Wren is one person who moves, and everything that follows her should see her move: a class. The landmarks and the map are things in the world that other code refers to: classes too. So is the expedition, which holds the explorer and the map and applies the rules.

            **Build the values first.** Positions don't depend on anything, so they come first and are tested on their own. If StepsTo were wrong, every later step would go wrong in confusing ways. Work out each test line on paper before you run it: from (0, 0) to (2, 2) is 2 steps east and 2 south, so 4.

            **The undo is a copy.** Because Position is a value, keeping the last one takes a single `=`, and nothing can change it afterwards. With a class, you'd have to be sure you'd kept a copy and not a second reference to the same position.

            **Test the rules without a player.** Steps 5 to 7 feed the expedition a fixed array of commands, so every run is the same and a wrong line is easy to spot. Step 8 only swaps the array for the player. The rules don't change, because they never knew where their commands came from.
            """,
        Examples =
        [
            new WorkedExample(
                "Up the watchtower",
                """
                var wren = new Climber("Wren", new Floor(0), 3);
                string[] commands = ["up", "up", "down", "fly", "up", "up", "up"];
                foreach (string command in commands)
                {
                    wren.Handle(command);
                }

                class Climber(string name, Floor start, int top)
                {
                    public string Name { get; } = name;
                    public Floor Current { get; private set; } = start;

                    public void Handle(string command)
                    {
                        int change = command switch
                        {
                            "up" => 1,
                            "down" => -1,
                            _ => 0,
                        };
                        if (change == 0)
                        {
                            Console.WriteLine($"{Name} can't {command}.");
                            return;
                        }

                        Floor next = Current.Moved(change);
                        if (next.Number < 0 || next.Number > top)
                        {
                            Console.WriteLine($"No way further. {Name} stays on {Current}.");
                            return;
                        }

                        Current = next;
                        Console.WriteLine($"{Name} is now on {Current}.");
                    }
                }

                readonly struct Floor
                {
                    public int Number { get; }

                    public Floor(int number)
                    {
                        Number = number;
                    }

                    public Floor Moved(int change) => new Floor(Number + change);

                    public override string ToString() => Number == 0 ? "the ground floor" : $"floor {Number}";
                }
                """,
                """
                This prints:

                ```text
                Wren is now on floor 1.
                Wren is now on floor 2.
                Wren is now on floor 1.
                Wren can't fly.
                Wren is now on floor 2.
                Wren is now on floor 3.
                No way further. Wren stays on floor 3.
                ```

                It's the marsh's shape on one line instead of a grid. Floor is a readonly struct: a value that moves by making a new one. Climber is a class: one person, whose Current is replaced as she climbs. Handle turns a command into a change with a switch expression, turns away what it doesn't know, and checks the edges before it moves anyone. A fixed array of commands stands in for the player.

                **Try this:** add `"down"` four times to the end of the array. Predict where Wren ends up, and what she says on the last one.
                """),
            new WorkedExample(
                "Reading until quit",
                """
                int torches = 3;
                while (true)
                {
                    Console.WriteLine("Command? (light or quit)");
                    string command = (Console.ReadLine() ?? "quit").Trim().ToLower();
                    if (command == "quit")
                    {
                        break;
                    }

                    if (command == "light" && torches > 0)
                    {
                        torches--;
                        Console.WriteLine($"You light a torch. {torches} left.");
                    }
                    else
                    {
                        Console.WriteLine("Nothing happens.");
                    }
                }

                Console.WriteLine("You leave the cave.");
                """,
                """
                Run it and type `light` twice, then `quit`, and it prints:

                ```text
                Command? (light or quit)
                You light a torch. 2 left.
                Command? (light or quit)
                You light a torch. 1 left.
                Command? (light or quit)
                You leave the cave.
                ```

                The loop runs until the player types quit. `?? "quit"` means that if there's no more input at all, the program leaves too, instead of asking for ever. Trim and ToLower tidy what was typed, so ` Light ` works as well as `light`. Step 8 reads the marsh's commands exactly like this.

                **Try this:** type `dance`. The else catches anything the loop doesn't know.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string command = "w";
                (int Dx, int Dy) offset = command switch
                {
                    "n" => (0, -1),
                    "e" => (1, 0),
                    "s" => (0, 1),
                    "w" => (-1, 0),
                    _ => (0, 0),
                };
                Console.WriteLine($"{offset.Dx}, {offset.Dy}");
                """,
                "What does this print?",
                ["-1, 0", "1, 0", "0, -1", "0, 0"],
                0,
                "West is one less X, and Y doesn't change. The switch expression picks the arm whose text matches and gives back its tuple."),
            new PredictQuestion(
                """
                var marsh = new ZoneMap(5, 5);
                Console.WriteLine(marsh.IsInside(new Position(5, 0)));
                Console.WriteLine(marsh.IsInside(new Position(0, 4)));

                class ZoneMap(int width, int height)
                {
                    public int Width { get; } = width;
                    public int Height { get; } = height;

                    public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;
                }

                readonly struct Position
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
                "What does this print?",
                ["False / True", "True / True", "True / False", "False / False"],
                0,
                "A map 5 wide has X from 0 to 4, so X 5 is off the edge. Y 4 is the bottom row, which is still inside."),
            new PredictQuestion(
                """
                var wren = new Explorer(new Position(0, 0));
                wren.MoveTo(new Position(1, 0));
                wren.MoveTo(new Position(2, 0));
                wren.Back();
                wren.Back();
                Console.WriteLine(wren.Position);

                class Explorer(Position start)
                {
                    private Position _last = start;

                    public Position Position { get; private set; } = start;

                    public void MoveTo(Position place)
                    {
                        _last = Position;
                        Position = place;
                    }

                    public void Back()
                    {
                        Position = _last;
                    }
                }

                readonly struct Position
                {
                    public int X { get; }
                    public int Y { get; }

                    public Position(int x, int y)
                    {
                        X = x;
                        Y = y;
                    }

                    public override string ToString() => $"({X}, {Y})";
                }
                """,
                "What does this print?",
                ["(1, 0)", "(0, 0)", "(2, 0)", "Error: _last can't be used twice"],
                0,
                "The explorer remembers only one step. The first Back returns to (1, 0); the second sets Position to the same _last again."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.11.8.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: positions",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The Ashen Marsh`. Write a readonly struct `Position` with read-only int properties `X` and `Y`, a constructor that sets them, a method `Position Moved(int dx, int dy)` that returns a new position dx across and dy down from this one, and a ToString that gives `(X, Y)`.

                    Make start at (0, 0). Make next by moving start (1, 0) and then (0, 2), in one line: `start.Moved(1, 0).Moved(0, 2)`. Print both:

                    ```text
                    Start: (0, 0)
                    Next: (1, 2)
                    ```
                    """,
                ExpectedOutput = "Start: (0, 0)\nNext: (1, 2)",
                MustContain = ["// The Ashen Marsh", "readonly struct Position", "Position Moved(int dx, int dy)"],
                MustNotContain = ["(1, 2)"],
                Hint = "Moved returns new Position(X + dx, Y + dy). Each call gives a new position, so the second Moved works on the first one's answer.",
                Solution = """
                    // The Ashen Marsh
                    var start = new Position(0, 0);
                    var next = start.Moved(1, 0).Moved(0, 2);
                    Console.WriteLine($"Start: {start}");
                    Console.WriteLine($"Next: {next}");

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: distances",
                Prompt = """
                    Give Position two more methods:

                    - `int StepsTo(Position other)` gives the steps it takes to walk there, one square at a time: the difference in X plus the difference in Y, each made positive with Math.Abs.
                    - `bool SameAs(Position other)` is true when both X and Y match.

                    Replace the lines at the top with tests for them: the steps from start at (0, 0) to the shrine at (2, 2), and whether walking (2, 0) and then (0, 2) from the start reaches the shrine:

                    ```text
                    (0, 0) to (2, 2): 4 steps
                    Reached the shrine: True
                    ```
                    """,
                StarterCode = """
                    // The Ashen Marsh
                    var start = new Position(0, 0);
                    var next = start.Moved(1, 0).Moved(0, 2);
                    Console.WriteLine($"Start: {start}");
                    Console.WriteLine($"Next: {next}");

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "(0, 0) to (2, 2): 4 steps\nReached the shrine: True",
                MustContain = ["int StepsTo(Position other)", "bool SameAs(Position other)"],
                MustNotContain = ["4 steps", "True"],
                Hint = "Math.Abs(other.X - X) + Math.Abs(other.Y - Y) counts the steps whichever way you walk. SameAs joins two comparisons with &&.",
                Solution = """
                    // The Ashen Marsh
                    var start = new Position(0, 0);
                    var shrine = new Position(2, 2);
                    var walked = start.Moved(2, 0).Moved(0, 2);
                    Console.WriteLine($"{start} to {shrine}: {start.StepsTo(shrine)} steps");
                    Console.WriteLine($"Reached the shrine: {walked.SameAs(shrine)}");

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: landmarks and the map",
                Prompt = """
                    Add `class Landmark(string name, Position place)` with read-only `Name` and `Place`. Add `class ZoneMap(int width, int height, Landmark[] landmarks)` with read-only `Width`, `Height` and `Landmarks`, and two methods:

                    - `bool IsInside(Position place)` is true when X is at least 0 and less than Width, and Y is at least 0 and less than Height.
                    - `Landmark? LandmarkAt(Position place)` gives the landmark standing at that place, or null if there isn't one.

                    Replace the top with an array `landmarks` holding the Old Mill at (2, 0), the Sunken Shrine at (2, 2) and the Heron Tower at (4, 4), a 5 by 5 ZoneMap called marsh, and these tests. Print `nothing` where LandmarkAt gives null:

                    ```text
                    (4, 4) inside: True
                    (5, 2) inside: False
                    At (2, 2): Sunken Shrine
                    At (1, 1): nothing
                    ```
                    """,
                StarterCode = """
                    // The Ashen Marsh
                    var start = new Position(0, 0);
                    var shrine = new Position(2, 2);
                    var walked = start.Moved(2, 0).Moved(0, 2);
                    Console.WriteLine($"{start} to {shrine}: {start.StepsTo(shrine)} steps");
                    Console.WriteLine($"Reached the shrine: {walked.SameAs(shrine)}");

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "(4, 4) inside: True\n(5, 2) inside: False\nAt (2, 2): Sunken Shrine\nAt (1, 1): nothing",
                MustContain = ["class Landmark(string name, Position place)", "class ZoneMap(int width, int height, Landmark[] landmarks)", "bool IsInside(Position place)", "Landmark? LandmarkAt(Position place)"],
                MustNotContain = ["True", "False"],
                Hint = "LandmarkAt loops over Landmarks and returns the first one whose Place is SameAs the place; after the loop, it returns null. In the tests, marsh.LandmarkAt(...)?.Name ?? \"nothing\" gives the name, or nothing.",
                Solution = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var marsh = new ZoneMap(5, 5, landmarks);

                    Console.WriteLine($"(4, 4) inside: {marsh.IsInside(new Position(4, 4))}");
                    Console.WriteLine($"(5, 2) inside: {marsh.IsInside(new Position(5, 2))}");
                    Console.WriteLine($"At (2, 2): {marsh.LandmarkAt(new Position(2, 2))?.Name ?? "nothing"}");
                    Console.WriteLine($"At (1, 1): {marsh.LandmarkAt(new Position(1, 1))?.Name ?? "nothing"}");

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.8.e4",
                Tier = ExerciseTier.Stretch,
                Title = "Step 4: the explorer",
                Prompt = """
                    Add `class Explorer(string name, Position start)` with a read-only `Name`, a `Position` that only Explorer can set, starting at start, and a field `private Position _last` that also starts at start. Give it two methods:

                    - `MoveTo(Position place)` keeps the current position in `_last`, then moves to place.
                    - `Back()` returns to `_last`.

                    Keep the landmarks and marsh, and replace the tests: make Wren at (0, 0), move her to (1, 0) and then (2, 0), and print where she is and what's there. Then send her back, and print again:

                    ```text
                    Wren at (2, 0): Old Mill
                    Wren back at (1, 0): nothing
                    ```
                    """,
                StarterCode = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var marsh = new ZoneMap(5, 5, landmarks);

                    Console.WriteLine($"(4, 4) inside: {marsh.IsInside(new Position(4, 4))}");
                    Console.WriteLine($"(5, 2) inside: {marsh.IsInside(new Position(5, 2))}");
                    Console.WriteLine($"At (2, 2): {marsh.LandmarkAt(new Position(2, 2))?.Name ?? "nothing"}");
                    Console.WriteLine($"At (1, 1): {marsh.LandmarkAt(new Position(1, 1))?.Name ?? "nothing"}");

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "Wren at (2, 0): Old Mill\nWren back at (1, 0): nothing",
                MustContain = ["class Explorer(string name, Position start)", "private Position _last", "_last = Position;", "public void Back()"],
                MustNotContain = ["(2, 0): Old Mill"],
                Hint = "Position is a value, so _last = Position; keeps a copy that nothing can change. Save it before you change Position, not after.",
                Solution = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var marsh = new ZoneMap(5, 5, landmarks);
                    var wren = new Explorer("Wren", new Position(0, 0));

                    wren.MoveTo(new Position(1, 0));
                    wren.MoveTo(new Position(2, 0));
                    Console.WriteLine($"{wren.Name} at {wren.Position}: {marsh.LandmarkAt(wren.Position)?.Name ?? "nothing"}");
                    wren.Back();
                    Console.WriteLine($"{wren.Name} back at {wren.Position}: {marsh.LandmarkAt(wren.Position)?.Name ?? "nothing"}");

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: walking",
                Prompt = """
                    Add `class Expedition(Explorer scout, ZoneMap map)`, which applies the rules. Give it:

                    - `private static (int Dx, int Dy) Offset(string command)`, a switch expression that turns `n` into (0, -1), `e` into (1, 0), `s` into (0, 1), `w` into (-1, 0), and anything else into (0, 0).
                    - `public void Walk(string command)`. If the offset is (0, 0), it prints `Wren doesn't know that command.`, with the scout's name. Otherwise it works out the next position. If that's off the map, it prints `The edge of the marsh. Wren stays at (2, 0).`. If not, the scout moves there, and it prints `Wren walks to (1, 0).`, adding ` Here: Old Mill.` when a landmark stands there.

                    Replace the top: keep the landmarks, make Wren at (0, 0), make `var expedition = new Expedition(wren, new ZoneMap(5, 5, landmarks));`, and walk every command in `string[] commands = ["e", "e", "n", "s", "s", "jump"];`:

                    ```text
                    Wren walks to (1, 0).
                    Wren walks to (2, 0). Here: Old Mill.
                    The edge of the marsh. Wren stays at (2, 0).
                    Wren walks to (2, 1).
                    Wren walks to (2, 2). Here: Sunken Shrine.
                    Wren doesn't know that command.
                    ```
                    """,
                StarterCode = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var marsh = new ZoneMap(5, 5, landmarks);
                    var wren = new Explorer("Wren", new Position(0, 0));

                    wren.MoveTo(new Position(1, 0));
                    wren.MoveTo(new Position(2, 0));
                    Console.WriteLine($"{wren.Name} at {wren.Position}: {marsh.LandmarkAt(wren.Position)?.Name ?? "nothing"}");
                    wren.Back();
                    Console.WriteLine($"{wren.Name} back at {wren.Position}: {marsh.LandmarkAt(wren.Position)?.Name ?? "nothing"}");

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "Wren walks to (1, 0).\nWren walks to (2, 0). Here: Old Mill.\nThe edge of the marsh. Wren stays at (2, 0).\nWren walks to (2, 1).\nWren walks to (2, 2). Here: Sunken Shrine.\nWren doesn't know that command.",
                MustContain = ["class Expedition(Explorer scout, ZoneMap map)", "(int Dx, int Dy) Offset(string command)", "public void Walk(string command)"],
                MustNotContain = ["(2, 2). Here"],
                Hint = "Check in order, each with an early return: an unknown command, then the edge. Only then move the scout, and ask the map what stands at the new position.",
                Solution = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var wren = new Explorer("Wren", new Position(0, 0));
                    var expedition = new Expedition(wren, new ZoneMap(5, 5, landmarks));

                    string[] commands = ["e", "e", "n", "s", "s", "jump"];
                    foreach (string command in commands)
                    {
                        expedition.Walk(command);
                    }

                    class Expedition(Explorer scout, ZoneMap map)
                    {
                        public void Walk(string command)
                        {
                            (int Dx, int Dy) offset = Offset(command);
                            if (offset.Dx == 0 && offset.Dy == 0)
                            {
                                Console.WriteLine($"{scout.Name} doesn't know that command.");
                                return;
                            }

                            Position next = scout.Position.Moved(offset.Dx, offset.Dy);
                            if (!map.IsInside(next))
                            {
                                Console.WriteLine($"The edge of the marsh. {scout.Name} stays at {scout.Position}.");
                                return;
                            }

                            scout.MoveTo(next);
                            Landmark? found = map.LandmarkAt(next);
                            if (found is null)
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}.");
                            }
                            else
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}. Here: {found.Name}.");
                            }
                        }

                        private static (int Dx, int Dy) Offset(string command) => command switch
                        {
                            "n" => (0, -1),
                            "e" => (1, 0),
                            "s" => (0, 1),
                            "w" => (-1, 0),
                            _ => (0, 0),
                        };
                    }

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: where is everything?",
                Prompt = """
                    Give Expedition a method `public void Report()` that prints, for every landmark on the map, how far the scout is from it: `here` for 0 steps, `1 step` for 1, and `2 steps` and so on for more. A switch expression on the steps picks the words.

                    Replace the commands with `["e", "e", "s", "s"]`, and call Report after the loop:

                    ```text
                    Wren walks to (1, 0).
                    Wren walks to (2, 0). Here: Old Mill.
                    Wren walks to (2, 1).
                    Wren walks to (2, 2). Here: Sunken Shrine.
                    Old Mill: 2 steps
                    Sunken Shrine: here
                    Heron Tower: 4 steps
                    ```
                    """,
                StarterCode = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var wren = new Explorer("Wren", new Position(0, 0));
                    var expedition = new Expedition(wren, new ZoneMap(5, 5, landmarks));

                    string[] commands = ["e", "e", "n", "s", "s", "jump"];
                    foreach (string command in commands)
                    {
                        expedition.Walk(command);
                    }

                    class Expedition(Explorer scout, ZoneMap map)
                    {
                        public void Walk(string command)
                        {
                            (int Dx, int Dy) offset = Offset(command);
                            if (offset.Dx == 0 && offset.Dy == 0)
                            {
                                Console.WriteLine($"{scout.Name} doesn't know that command.");
                                return;
                            }

                            Position next = scout.Position.Moved(offset.Dx, offset.Dy);
                            if (!map.IsInside(next))
                            {
                                Console.WriteLine($"The edge of the marsh. {scout.Name} stays at {scout.Position}.");
                                return;
                            }

                            scout.MoveTo(next);
                            Landmark? found = map.LandmarkAt(next);
                            if (found is null)
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}.");
                            }
                            else
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}. Here: {found.Name}.");
                            }
                        }

                        private static (int Dx, int Dy) Offset(string command) => command switch
                        {
                            "n" => (0, -1),
                            "e" => (1, 0),
                            "s" => (0, 1),
                            "w" => (-1, 0),
                            _ => (0, 0),
                        };
                    }

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "Wren walks to (1, 0).\nWren walks to (2, 0). Here: Old Mill.\nWren walks to (2, 1).\nWren walks to (2, 2). Here: Sunken Shrine.\nOld Mill: 2 steps\nSunken Shrine: here\nHeron Tower: 4 steps",
                MustContain = ["public void Report()", "\"here\"", "\"1 step\""],
                MustNotContain = ["4 steps"],
                Hint = "scout.Position.StepsTo(landmark.Place) gives the steps. The switch has three arms: 0, 1, and _ for everything else.",
                Solution = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var wren = new Explorer("Wren", new Position(0, 0));
                    var expedition = new Expedition(wren, new ZoneMap(5, 5, landmarks));

                    string[] commands = ["e", "e", "s", "s"];
                    foreach (string command in commands)
                    {
                        expedition.Walk(command);
                    }

                    expedition.Report();

                    class Expedition(Explorer scout, ZoneMap map)
                    {
                        public void Walk(string command)
                        {
                            (int Dx, int Dy) offset = Offset(command);
                            if (offset.Dx == 0 && offset.Dy == 0)
                            {
                                Console.WriteLine($"{scout.Name} doesn't know that command.");
                                return;
                            }

                            Position next = scout.Position.Moved(offset.Dx, offset.Dy);
                            if (!map.IsInside(next))
                            {
                                Console.WriteLine($"The edge of the marsh. {scout.Name} stays at {scout.Position}.");
                                return;
                            }

                            scout.MoveTo(next);
                            Landmark? found = map.LandmarkAt(next);
                            if (found is null)
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}.");
                            }
                            else
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}. Here: {found.Name}.");
                            }
                        }

                        public void Report()
                        {
                            foreach (Landmark landmark in map.Landmarks)
                            {
                                int steps = scout.Position.StepsTo(landmark.Place);
                                string distance = steps switch
                                {
                                    0 => "here",
                                    1 => "1 step",
                                    _ => $"{steps} steps",
                                };
                                Console.WriteLine($"{landmark.Name}: {distance}");
                            }
                        }

                        private static (int Dx, int Dy) Offset(string command) => command switch
                        {
                            "n" => (0, -1),
                            "e" => (1, 0),
                            "s" => (0, 1),
                            "w" => (-1, 0),
                            _ => (0, 0),
                        };
                    }

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: one command at a time",
                Prompt = """
                    Give Expedition one method for every command, `public void Handle(string command)`: `where` reports, `back` sends the scout back and prints `Wren goes back to (2, 1).`, and anything else is a walk. Make Walk and Report private, since only Handle needs them now.

                    Replace the commands with `["e", "e", "n", "s", "s", "where", "back", "jump"]`, and hand each one to Handle:

                    ```text
                    Wren walks to (1, 0).
                    Wren walks to (2, 0). Here: Old Mill.
                    The edge of the marsh. Wren stays at (2, 0).
                    Wren walks to (2, 1).
                    Wren walks to (2, 2). Here: Sunken Shrine.
                    Old Mill: 2 steps
                    Sunken Shrine: here
                    Heron Tower: 4 steps
                    Wren goes back to (2, 1).
                    Wren doesn't know that command.
                    ```
                    """,
                StarterCode = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var wren = new Explorer("Wren", new Position(0, 0));
                    var expedition = new Expedition(wren, new ZoneMap(5, 5, landmarks));

                    string[] commands = ["e", "e", "s", "s"];
                    foreach (string command in commands)
                    {
                        expedition.Walk(command);
                    }

                    expedition.Report();

                    class Expedition(Explorer scout, ZoneMap map)
                    {
                        public void Walk(string command)
                        {
                            (int Dx, int Dy) offset = Offset(command);
                            if (offset.Dx == 0 && offset.Dy == 0)
                            {
                                Console.WriteLine($"{scout.Name} doesn't know that command.");
                                return;
                            }

                            Position next = scout.Position.Moved(offset.Dx, offset.Dy);
                            if (!map.IsInside(next))
                            {
                                Console.WriteLine($"The edge of the marsh. {scout.Name} stays at {scout.Position}.");
                                return;
                            }

                            scout.MoveTo(next);
                            Landmark? found = map.LandmarkAt(next);
                            if (found is null)
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}.");
                            }
                            else
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}. Here: {found.Name}.");
                            }
                        }

                        public void Report()
                        {
                            foreach (Landmark landmark in map.Landmarks)
                            {
                                int steps = scout.Position.StepsTo(landmark.Place);
                                string distance = steps switch
                                {
                                    0 => "here",
                                    1 => "1 step",
                                    _ => $"{steps} steps",
                                };
                                Console.WriteLine($"{landmark.Name}: {distance}");
                            }
                        }

                        private static (int Dx, int Dy) Offset(string command) => command switch
                        {
                            "n" => (0, -1),
                            "e" => (1, 0),
                            "s" => (0, 1),
                            "w" => (-1, 0),
                            _ => (0, 0),
                        };
                    }

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "Wren walks to (1, 0).\nWren walks to (2, 0). Here: Old Mill.\nThe edge of the marsh. Wren stays at (2, 0).\nWren walks to (2, 1).\nWren walks to (2, 2). Here: Sunken Shrine.\nOld Mill: 2 steps\nSunken Shrine: here\nHeron Tower: 4 steps\nWren goes back to (2, 1).\nWren doesn't know that command.",
                MustContain = ["public void Handle(string command)", "private void Walk(string command)", "private void Report()"],
                MustNotContain = ["goes back to (2, 1)"],
                Hint = "Handle is an if, an else if and an else. Walk already deals with directions and unknown commands, so the else just hands the command on.",
                Solution = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var wren = new Explorer("Wren", new Position(0, 0));
                    var expedition = new Expedition(wren, new ZoneMap(5, 5, landmarks));

                    string[] commands = ["e", "e", "n", "s", "s", "where", "back", "jump"];
                    foreach (string command in commands)
                    {
                        expedition.Handle(command);
                    }

                    class Expedition(Explorer scout, ZoneMap map)
                    {
                        public void Handle(string command)
                        {
                            if (command == "where")
                            {
                                Report();
                            }
                            else if (command == "back")
                            {
                                scout.Back();
                                Console.WriteLine($"{scout.Name} goes back to {scout.Position}.");
                            }
                            else
                            {
                                Walk(command);
                            }
                        }

                        private void Walk(string command)
                        {
                            (int Dx, int Dy) offset = Offset(command);
                            if (offset.Dx == 0 && offset.Dy == 0)
                            {
                                Console.WriteLine($"{scout.Name} doesn't know that command.");
                                return;
                            }

                            Position next = scout.Position.Moved(offset.Dx, offset.Dy);
                            if (!map.IsInside(next))
                            {
                                Console.WriteLine($"The edge of the marsh. {scout.Name} stays at {scout.Position}.");
                                return;
                            }

                            scout.MoveTo(next);
                            Landmark? found = map.LandmarkAt(next);
                            if (found is null)
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}.");
                            }
                            else
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}. Here: {found.Name}.");
                            }
                        }

                        private void Report()
                        {
                            foreach (Landmark landmark in map.Landmarks)
                            {
                                int steps = scout.Position.StepsTo(landmark.Place);
                                string distance = steps switch
                                {
                                    0 => "here",
                                    1 => "1 step",
                                    _ => $"{steps} steps",
                                };
                                Console.WriteLine($"{landmark.Name}: {distance}");
                            }
                        }

                        private static (int Dx, int Dy) Offset(string command) => command switch
                        {
                            "n" => (0, -1),
                            "e" => (1, 0),
                            "s" => (0, 1),
                            "w" => (-1, 0),
                            _ => (0, 0),
                        };
                    }

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.11.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the marsh",
                Prompt = """
                    Replace the fixed commands with the player. Print `THE ASHEN MARSH` and where Wren starts. Then, until the player types `quit`, print the question `Move? (n, e, s, w, where, back or quit)`, read a command, tidy it with Trim and ToLower, and hand it to the expedition. Treat running out of input as quit. At the end, print where Wren ends the day.

                    If the player types `e`, `e`, `n`, `s`, `s`, `where`, `back`, `jump` and `quit`, it prints:

                    ```text
                    THE ASHEN MARSH
                    Wren starts at (0, 0).
                    Move? (n, e, s, w, where, back or quit)
                    Wren walks to (1, 0).
                    Move? (n, e, s, w, where, back or quit)
                    Wren walks to (2, 0). Here: Old Mill.
                    Move? (n, e, s, w, where, back or quit)
                    The edge of the marsh. Wren stays at (2, 0).
                    Move? (n, e, s, w, where, back or quit)
                    Wren walks to (2, 1).
                    Move? (n, e, s, w, where, back or quit)
                    Wren walks to (2, 2). Here: Sunken Shrine.
                    Move? (n, e, s, w, where, back or quit)
                    Old Mill: 2 steps
                    Sunken Shrine: here
                    Heron Tower: 4 steps
                    Move? (n, e, s, w, where, back or quit)
                    Wren goes back to (2, 1).
                    Move? (n, e, s, w, where, back or quit)
                    Wren doesn't know that command.
                    Move? (n, e, s, w, where, back or quit)
                    Wren ends the day at (2, 1).
                    ```
                    """,
                StarterCode = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var wren = new Explorer("Wren", new Position(0, 0));
                    var expedition = new Expedition(wren, new ZoneMap(5, 5, landmarks));

                    string[] commands = ["e", "e", "n", "s", "s", "where", "back", "jump"];
                    foreach (string command in commands)
                    {
                        expedition.Handle(command);
                    }

                    class Expedition(Explorer scout, ZoneMap map)
                    {
                        public void Handle(string command)
                        {
                            if (command == "where")
                            {
                                Report();
                            }
                            else if (command == "back")
                            {
                                scout.Back();
                                Console.WriteLine($"{scout.Name} goes back to {scout.Position}.");
                            }
                            else
                            {
                                Walk(command);
                            }
                        }

                        private void Walk(string command)
                        {
                            (int Dx, int Dy) offset = Offset(command);
                            if (offset.Dx == 0 && offset.Dy == 0)
                            {
                                Console.WriteLine($"{scout.Name} doesn't know that command.");
                                return;
                            }

                            Position next = scout.Position.Moved(offset.Dx, offset.Dy);
                            if (!map.IsInside(next))
                            {
                                Console.WriteLine($"The edge of the marsh. {scout.Name} stays at {scout.Position}.");
                                return;
                            }

                            scout.MoveTo(next);
                            Landmark? found = map.LandmarkAt(next);
                            if (found is null)
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}.");
                            }
                            else
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}. Here: {found.Name}.");
                            }
                        }

                        private void Report()
                        {
                            foreach (Landmark landmark in map.Landmarks)
                            {
                                int steps = scout.Position.StepsTo(landmark.Place);
                                string distance = steps switch
                                {
                                    0 => "here",
                                    1 => "1 step",
                                    _ => $"{steps} steps",
                                };
                                Console.WriteLine($"{landmark.Name}: {distance}");
                            }
                        }

                        private static (int Dx, int Dy) Offset(string command) => command switch
                        {
                            "n" => (0, -1),
                            "e" => (1, 0),
                            "s" => (0, 1),
                            "w" => (-1, 0),
                            _ => (0, 0),
                        };
                    }

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "THE ASHEN MARSH\nWren starts at (0, 0).\nMove? (n, e, s, w, where, back or quit)\nWren walks to (1, 0).\nMove? (n, e, s, w, where, back or quit)\nWren walks to (2, 0). Here: Old Mill.\nMove? (n, e, s, w, where, back or quit)\nThe edge of the marsh. Wren stays at (2, 0).\nMove? (n, e, s, w, where, back or quit)\nWren walks to (2, 1).\nMove? (n, e, s, w, where, back or quit)\nWren walks to (2, 2). Here: Sunken Shrine.\nMove? (n, e, s, w, where, back or quit)\nOld Mill: 2 steps\nSunken Shrine: here\nHeron Tower: 4 steps\nMove? (n, e, s, w, where, back or quit)\nWren goes back to (2, 1).\nMove? (n, e, s, w, where, back or quit)\nWren doesn't know that command.\nMove? (n, e, s, w, where, back or quit)\nWren ends the day at (2, 1).",
                Input = ["e", "e", "n", "s", "s", "where", "back", "jump", "quit"],
                MustContain = ["Console.ReadLine()", "expedition.Handle(command);"],
                MustNotContain = ["string[] commands"],
                Hint = "while (true) with a break on quit, as in the second example. (Console.ReadLine() ?? \"quit\").Trim().ToLower() reads, tidies and handles running out of input in one line.",
                Solution = """
                    // The Ashen Marsh
                    Landmark[] landmarks =
                    [
                        new Landmark("Old Mill", new Position(2, 0)),
                        new Landmark("Sunken Shrine", new Position(2, 2)),
                        new Landmark("Heron Tower", new Position(4, 4))
                    ];
                    var wren = new Explorer("Wren", new Position(0, 0));
                    var expedition = new Expedition(wren, new ZoneMap(5, 5, landmarks));

                    Console.WriteLine("THE ASHEN MARSH");
                    Console.WriteLine($"{wren.Name} starts at {wren.Position}.");

                    while (true)
                    {
                        Console.WriteLine("Move? (n, e, s, w, where, back or quit)");
                        string command = (Console.ReadLine() ?? "quit").Trim().ToLower();
                        if (command == "quit")
                        {
                            break;
                        }

                        expedition.Handle(command);
                    }

                    Console.WriteLine($"{wren.Name} ends the day at {wren.Position}.");

                    class Expedition(Explorer scout, ZoneMap map)
                    {
                        public void Handle(string command)
                        {
                            if (command == "where")
                            {
                                Report();
                            }
                            else if (command == "back")
                            {
                                scout.Back();
                                Console.WriteLine($"{scout.Name} goes back to {scout.Position}.");
                            }
                            else
                            {
                                Walk(command);
                            }
                        }

                        private void Walk(string command)
                        {
                            (int Dx, int Dy) offset = Offset(command);
                            if (offset.Dx == 0 && offset.Dy == 0)
                            {
                                Console.WriteLine($"{scout.Name} doesn't know that command.");
                                return;
                            }

                            Position next = scout.Position.Moved(offset.Dx, offset.Dy);
                            if (!map.IsInside(next))
                            {
                                Console.WriteLine($"The edge of the marsh. {scout.Name} stays at {scout.Position}.");
                                return;
                            }

                            scout.MoveTo(next);
                            Landmark? found = map.LandmarkAt(next);
                            if (found is null)
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}.");
                            }
                            else
                            {
                                Console.WriteLine($"{scout.Name} walks to {next}. Here: {found.Name}.");
                            }
                        }

                        private void Report()
                        {
                            foreach (Landmark landmark in map.Landmarks)
                            {
                                int steps = scout.Position.StepsTo(landmark.Place);
                                string distance = steps switch
                                {
                                    0 => "here",
                                    1 => "1 step",
                                    _ => $"{steps} steps",
                                };
                                Console.WriteLine($"{landmark.Name}: {distance}");
                            }
                        }

                        private static (int Dx, int Dy) Offset(string command) => command switch
                        {
                            "n" => (0, -1),
                            "e" => (1, 0),
                            "s" => (0, 1),
                            "w" => (-1, 0),
                            _ => (0, 0),
                        };
                    }

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    class Landmark(string name, Position place)
                    {
                        public string Name { get; } = name;
                        public Position Place { get; } = place;
                    }

                    class ZoneMap(int width, int height, Landmark[] landmarks)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;
                        public Landmark[] Landmarks { get; } = landmarks;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;

                        public Landmark? LandmarkAt(Position place)
                        {
                            foreach (Landmark landmark in Landmarks)
                            {
                                if (landmark.Place.SameAs(place))
                                {
                                    return landmark;
                                }
                            }

                            return null;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public int StepsTo(Position other) => Math.Abs(other.X - X) + Math.Abs(other.Y - Y);

                        public bool SameAs(Position other) => X == other.X && Y == other.Y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.11.8.d1",
                Prompt = "Wren stands on the east edge of a map 5 squares wide, so walking east should be refused, and this should print `The edge of the marsh. Wren stays at (4, 2).`. Instead it prints `Wren walks to (5, 2).`: IsInside lets X and Y reach the width and height themselves. Fix the check.",
                BrokenCode = """
                    var marsh = new ZoneMap(5, 5);
                    var spot = new Position(4, 2);
                    var east = spot.Moved(1, 0);
                    if (marsh.IsInside(east))
                    {
                        Console.WriteLine($"Wren walks to {east}.");
                    }
                    else
                    {
                        Console.WriteLine($"The edge of the marsh. Wren stays at {spot}.");
                    }

                    class ZoneMap(int width, int height)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;

                        public bool IsInside(Position place) => place.X >= 0 && place.X <= Width && place.Y >= 0 && place.Y <= Height;
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "The edge of the marsh. Wren stays at (4, 2).",
                Hint = "Squares are numbered from 0, so a map 5 wide has X from 0 to 4. That's an off-by-one error: X must be less than Width, not less than or equal to it, and the same goes for Y.",
                Solution = """
                    var marsh = new ZoneMap(5, 5);
                    var spot = new Position(4, 2);
                    var east = spot.Moved(1, 0);
                    if (marsh.IsInside(east))
                    {
                        Console.WriteLine($"Wren walks to {east}.");
                    }
                    else
                    {
                        Console.WriteLine($"The edge of the marsh. Wren stays at {spot}.");
                    }

                    class ZoneMap(int width, int height)
                    {
                        public int Width { get; } = width;
                        public int Height { get; } = height;

                        public bool IsInside(Position place) => place.X >= 0 && place.X < Width && place.Y >= 0 && place.Y < Height;
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public Position Moved(int dx, int dy) => new Position(X + dx, Y + dy);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.11.8.d2",
                Prompt = "Wren walks to (1, 0), then (2, 0), then goes back, so this should print `Wren is back at (1, 0).`. It prints `Wren is back at (2, 0).`: MoveTo remembers the position it has just moved to, not the one it left. Fix MoveTo.",
                BrokenCode = """
                    var wren = new Explorer("Wren", new Position(0, 0));
                    wren.MoveTo(new Position(1, 0));
                    wren.MoveTo(new Position(2, 0));
                    wren.Back();
                    Console.WriteLine($"{wren.Name} is back at {wren.Position}.");

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            Position = place;
                            _last = Position;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
                ExpectedOutput = "Wren is back at (1, 0).",
                Hint = "The order of the two lines matters. Copy the current position into _last first, while it's still the one Wren is leaving, and only then move her.",
                Solution = """
                    var wren = new Explorer("Wren", new Position(0, 0));
                    wren.MoveTo(new Position(1, 0));
                    wren.MoveTo(new Position(2, 0));
                    wren.Back();
                    Console.WriteLine($"{wren.Name} is back at {wren.Position}.");

                    class Explorer(string name, Position start)
                    {
                        private Position _last = start;

                        public string Name { get; } = name;
                        public Position Position { get; private set; } = start;

                        public void MoveTo(Position place)
                        {
                            _last = Position;
                            Position = place;
                        }

                        public void Back()
                        {
                            Position = _last;
                        }
                    }

                    readonly struct Position
                    {
                        public int X { get; }
                        public int Y { get; }

                        public Position(int x, int y)
                        {
                            X = x;
                            Y = y;
                        }

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why is Position a readonly struct in the marsh?",
                null,
                ["It's a small value: copies are safe, and moving means making a new one", "Structs are faster, so everything should be one", "A class can't have X and Y", "So that it can inherit from Landmark"],
                0,
                "Two positions with the same numbers are the same place. Nothing needs to share one, and nothing should change one."),
            new QuizQuestion(
                "Why is Explorer a class?",
                null,
                ["There's one Wren, and the expedition and the top of the program must see the same explorer move", "Only classes can have a Name", "Structs can't hold a Position", "Classes are always better than structs"],
                0,
                "wren and the expedition's scout are two references to one explorer. If Explorer were a struct, the expedition would move its own copy, and the program would never see Wren move."),
            new QuizQuestion(
                "How does back work?",
                null,
                ["MoveTo copies the current position into _last before moving, and Back puts it back", "Back subtracts the last move from Position", "Back asks the map where Wren was", "The garbage collector keeps old positions"],
                0,
                "Because Position is a value, _last = Position; keeps a copy that nothing can change, so one = is the whole undo."),
            new QuizQuestion(
                "Why do steps 5 to 7 test with a fixed array of commands?",
                null,
                ["Every run is the same, so a wrong line is easy to spot before a player is added", "Arrays are faster than ReadLine", "The expedition can only take arrays", "ReadLine doesn't work inside classes"],
                0,
                "The rules don't care where commands come from. Testing them with fixed commands first means step 8 only has to add the player."),
            new QuizQuestion(
                "A map is 5 squares wide. Which X values are inside it?",
                null,
                ["0 to 4", "1 to 5", "0 to 5", "1 to 4"],
                0,
                "Squares are numbered from 0, like an array's indexes, so the last one is 4. That's why IsInside checks X < Width."),
        ],
        RecapCards =
        [
            new RecapCard("2.11.8.c1", "How did the project decide each type's kind?", "A small value, the position, became a readonly struct. Things with an identity, the explorer, landmarks, map and expedition, became classes."),
            new RecapCard("2.11.8.c2", "How do you keep an undo for a value held in a struct?", "Copy the value before changing it, as in _last = Position;. Back sets Position = _last."),
            new RecapCard("2.11.8.c3", "How does the project know a position is off the map?", "IsInside checks that X is at least 0 and less than Width, and Y is at least 0 and less than Height."),
        ],
    };
}
