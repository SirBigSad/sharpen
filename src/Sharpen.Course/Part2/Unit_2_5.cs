namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.5, References and null: what a variable of a class type really holds, two names for one object, objects
/// handed to methods, null, nullable value types, nullable references and the operators that work with them, for
/// someone who has just met constructors in unit 2.4. Objects inside other objects are left to unit 2.7, apart from the
/// nullable properties this unit needs for empty slots.
/// </summary>
internal static class Unit_2_5
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        VariablesThatPointAtObjects(),
        TwoNamesOneObject(),
        PassingObjectsToMethods(),
        NullNoObjectAtAll(),
        NullableValueTypes(),
        NullableReferences(),
        NullConditionalOperators(),
        AssigningWithNull(),
        TheNullForgivingOperator(),
        ProjectThePartyWithEmptySlots(),
    ];

    private static LessonContent VariablesThatPointAtObjects() => new()
    {
        LessonId = "2.5.1",
        Concept = """
            Since unit 2.1 you've written lines like `var wolf = new Wolf();`. Lesson 2.1.3 said that wolf doesn't hold the wolf itself: it holds where to find it, like a cloakroom ticket. This lesson looks at that properly, because everything in this unit grows from it.

            A **reference type** is a type whose variables hold a **reference** to an object, not the object itself. Every class is a reference type: your Hero and Wolf, and C#'s own string and StringBuilder. Arrays are reference types too. A variable of a class type is small, whatever the object is like. It just says where the object is.

            An int works differently. An int variable holds the number itself, and so do variables of double, bool, char and enum types. Unit 2.11 puts the two kinds side by side.

            **Why it matters.** In a fight, your hero has a target. First it's a wolf, then the wolf falls and the target is a boar. The target isn't a foe of its own: it's whichever foe you're pointing at right now. A variable that holds a reference is exactly that: point it at one object, then at another.

            Think of a cloakroom again. Your ticket isn't your coat. Swap it for a different ticket, and you'll collect a different coat; the coat you left stays on its hook, unchanged.

            **Pointing at a different object:**

            ```
            var target = new Foe("Grey wolf", 30);
            target.Describe();

            target = new Foe("Boar", 45);
            target.Describe();

            class Foe(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; } = health;

                public void Describe() => Console.WriteLine($"Target: {Name} ({Health} health)");
            }
            ```

            ```text
            Target: Grey wolf (30 health)
            Target: Boar (45 health)
            ```

            **Piece by piece:**

            - `new Foe("Grey wolf", 30)` makes a Foe object in memory and hands back a reference to it. That reference is what goes into target.
            - `target.Describe()` follows the reference to the object it points at, and calls that object's Describe.
            - `target = new Foe("Boar", 45);` makes a second object, and `=` puts its reference in target, replacing the first one. Nothing happens to the wolf: target just points somewhere else now.
            - The wolf is still in memory, but no variable refers to it any more, so no code can reach it. .NET takes that memory back later, as lesson 2.1.3 said.

            **Same values, different objects.** Two objects made by two news are two objects, even if every property matches. `==` on two references to your own class's objects asks one question: do they point at the same object? So two separately made 30-health wolves are not `==`. The next lesson shows when the answer is True. string is the exception you already know: it's a class, but its `==` compares the text, because string's makers chose that. Unit 2.14 shows how a class can do that.

            **The rules:**

            1. A variable of a class type holds a reference: where the object is.
            2. new makes an object and hands back a reference to it.
            3. The dot follows the reference to the object.
            4. `=` changes which object the variable points at. The objects themselves don't change.
            5. `==` on two references to your own objects asks whether they point at the same object.

            **Common mistakes:**

            - Pointing a variable at an object of another class: after `var target = new Foe("Rat", 8);`, the line `target = new Chest();` is **CS0029**, Cannot implicitly convert type 'Chest' to 'Foe'. var fixed target's type as Foe, and a Foe variable can only point at Foe objects. Give the chest a variable of its own.
            - Thinking `target = new Foe(...)` changes the old object. It makes a brand new one; the old one is left exactly as it was.
            - Comparing two objects with `==` to check their properties. Compare the properties themselves, as in `first.Name == second.Name`.
            """,
        UnderTheHood = """
            A reference is the address of an object in memory. On a 64-bit phone or PC it takes 8 bytes, whether the object is a single coin or a dragon with fifty properties. That's why a variable of a class type is always small: the object lives somewhere else.

            Local variables live with the method that's running, and go when it returns. Objects live in a separate area of memory that .NET looks after. An object stays there for as long as something refers to it, however many methods come and go. When nothing refers to it any more, .NET frees its memory, sooner or later. You never do that yourself.

            C# never shows you the address, and you can't do sums with it. That's deliberate. Because you can't make a reference up, every reference in your program points at a real object of the right type, or at nothing at all, which lesson 2.5.4 is about. Whole kinds of crash from older languages can't happen in C#, because of that rule.

            Lesson 1.15.5 found the same thing with arrays: an array variable holds a reference to the array. Arrays, strings and objects of your own classes all work this way.
            """,
        Examples =
        [
            new WorkedExample(
                "Pointing at a different foe",
                """
                var target = new Foe("Grey wolf", 30);
                target.Describe();

                target = new Foe("Boar", 45);
                target.Describe();

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;

                    public void Describe() => Console.WriteLine($"Target: {Name} ({Health} health)");
                }
                """,
                """
                This prints `Target: Grey wolf (30 health)` and then `Target: Boar (45 health)`.

                Line 1 makes a wolf and puts a reference to it in target. Line 2 follows that reference and calls the wolf's Describe. Line 4 makes a boar, and `=` points target at it instead. Line 5 follows the new reference, so it's the boar that describes itself.

                Nothing ever changed the wolf. Its name and health are still there in memory; target just stopped pointing at it.

                **Try this:** add `target = new Foe("Grey wolf", 30);` and `target.Describe();` at the end. It prints the wolf's line again, but it's a brand new wolf, not the old one come back.
                """),
            new WorkedExample(
                "Two coins, one value",
                """
                var first = new Coin(5);
                var second = new Coin(5);

                Console.WriteLine($"Same value: {first.Value == second.Value}");
                Console.WriteLine($"Same object: {first == second}");

                class Coin(int value)
                {
                    public int Value { get; } = value;
                }
                """,
                """
                This prints `Same value: True` and then `Same object: False`.

                Each new makes its own coin, so first and second point at two different objects. Their Values are both 5, and comparing the two ints says True.

                Comparing the references themselves asks a different question: are these the same object? They aren't, so it's False, even though nothing about them differs.

                **Try this:** compare two strings, `"gold" == "gold"`. string compares its text, so that one says True.
                """),
            new WorkedExample(
                "A fresh torch",
                """
                var torch = new Torch();
                torch.Burn();
                torch.Burn();
                torch.Show();

                torch = new Torch();
                torch.Show();

                class Torch
                {
                    public int Hours { get; private set; } = 6;

                    public void Burn() => Hours--;

                    public void Show() => Console.WriteLine($"Torch: {Hours} hours left");
                }
                """,
                """
                This prints `Torch: 4 hours left` and then `Torch: 6 hours left`.

                The first torch burns twice, down to 4 hours. Then `torch = new Torch();` makes a second torch, with its own Hours starting at 6, and points torch at it.

                It looks like a refill, but it isn't one. The first torch still has 4 hours; it's just that nothing points at it any more. A real refill would be a method that changes the same torch's Hours.

                **Try this:** add a method `Refill()` that sets Hours back to 6, and use it instead of new. The output is the same, but now there's only ever one torch.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var target = new Foe("Rat", 8);
                target = new Foe("Spider", 14);
                Console.WriteLine(target.Name);

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                "What does this print?",
                ["Spider", "Rat", "Rat, then Spider", "Error: target already points at a foe"],
                0,
                "The second line points target at a new object, the spider. By the third line, the rat is still in memory, but target no longer points at it."),
            new PredictQuestion(
                """
                var left = new Potion(25);
                var right = new Potion(25);
                Console.WriteLine(left == right);

                class Potion(int heal)
                {
                    public int Heal { get; } = heal;
                }
                """,
                "What does this print?",
                ["False", "True", "25", "Error CS0019: == can't compare objects"],
                0,
                "Two news make two objects. == on references to your own class's objects asks whether they're the same object, and they aren't, even though both heal 25."),
            new PredictQuestion(
                """
                var target = new Wolf();
                target = new Boar();

                class Wolf
                {
                }

                class Boar
                {
                }
                """,
                "What happens when you run this?",
                ["Error CS0029: target is a Wolf variable, and can't point at a Boar", "target points at the boar", "target points at both", "The wolf turns into a boar"],
                0,
                "var made target a Wolf variable on the first line, so it can only ever point at Wolf objects."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.1.e1",
                Tier = ExerciseTier.Core,
                Title = "A new target",
                Prompt = """
                    Write a class `Foe` with a primary constructor that takes a name and a health, read-only properties `Name` and `Health`, and a method `Describe` that prints the line below. Make `var target = new Foe("Grey wolf", 30);` and describe it. Then point the same variable at a new foe with `target = new Foe("Cave bear", 80);` and describe it again:

                    ```text
                    Target: Grey wolf (30 health)
                    Target: Cave bear (80 health)
                    ```
                    """,
                ExpectedOutput = "Target: Grey wolf (30 health)\nTarget: Cave bear (80 health)",
                MustContain = ["target = new Foe(\"Cave bear\", 80);", "target.Describe();"],
                MustNotContain = ["Target: Grey", "Target: Cave"],
                Hint = "Copy the shape of the first example. The second line that makes a foe has no var, because target already exists: it only gets pointed somewhere new.",
                Solution = """
                    var target = new Foe("Grey wolf", 30);
                    target.Describe();

                    target = new Foe("Cave bear", 80);
                    target.Describe();

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public void Describe() => Console.WriteLine($"Target: {Name} ({Health} health)");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Same value, same object",
                Prompt = """
                    Write a class `Gem` with a primary constructor that takes a worth, and a read-only property `Worth`. Make two gems, `first` and `second`, both worth 40. Print whether their worths are equal, then whether they're the same object:

                    ```text
                    Same worth: True
                    Same object: False
                    ```
                    """,
                ExpectedOutput = "Same worth: True\nSame object: False",
                MustContain = ["first.Worth == second.Worth", "first == second"],
                MustNotContain = ["True", "False"],
                Hint = "Put each comparison inside { } in a $ string. One compares the two Worth properties; the other compares the variables themselves.",
                Solution = """
                    var first = new Gem(40);
                    var second = new Gem(40);

                    Console.WriteLine($"Same worth: {first.Worth == second.Worth}");
                    Console.WriteLine($"Same object: {first == second}");

                    class Gem(int worth)
                    {
                        public int Worth { get; } = worth;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e3",
                Tier = ExerciseTier.Core,
                Title = "A chest is not a foe",
                Prompt = """
                    This program won't run. Sharpen reports **CS0029**, Cannot implicitly convert type 'Chest' to 'Foe'. target is a Foe variable, so it can't point at a chest. Give the chest a variable of its own, called `loot`, so it prints:

                    ```text
                    Target: Rat (8 health)
                    The chest holds 12 gold.
                    ```
                    """,
                StarterCode = """
                    var target = new Foe("Rat", 8);
                    target.Describe();

                    target = new Chest(12);
                    target.Open();

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public void Describe() => Console.WriteLine($"Target: {Name} ({Health} health)");
                    }

                    class Chest(int gold)
                    {
                        public int Gold { get; } = gold;

                        public void Open() => Console.WriteLine($"The chest holds {Gold} gold.");
                    }
                    """,
                ExpectedOutput = "Target: Rat (8 health)\nThe chest holds 12 gold.",
                MustContain = ["var loot = new Chest(12);", "loot.Open();"],
                Hint = "A Foe variable can only point at Foe objects. Make a new variable with var for the chest, and call Open through it.",
                Solution = """
                    var target = new Foe("Rat", 8);
                    target.Describe();

                    var loot = new Chest(12);
                    loot.Open();

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public void Describe() => Console.WriteLine($"Target: {Name} ({Health} health)");
                    }

                    class Chest(int gold)
                    {
                        public int Gold { get; } = gold;

                        public void Open() => Console.WriteLine($"The chest holds {Gold} gold.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e4",
                Tier = ExerciseTier.Core,
                Title = "A fresh lantern",
                Prompt = """
                    Write a class `Lantern` with a property `Oil` that starts at 3 and has a private set, a method `Burn` that takes 1 away from Oil, and a method `Show` that prints the line below. Make a lantern, burn it twice and show it. Then point the same variable at a new lantern and show that:

                    ```text
                    Oil: 1
                    Oil: 3
                    ```
                    """,
                ExpectedOutput = "Oil: 1\nOil: 3",
                MustContain = ["lantern = new Lantern();", "lantern.Burn();"],
                MustNotContain = ["Oil: 1", "Oil: 3"],
                Hint = "The second lantern is made with new and put in the same variable, without var. Its Oil starts at 3, because it's a different object.",
                Solution = """
                    var lantern = new Lantern();
                    lantern.Burn();
                    lantern.Burn();
                    lantern.Show();

                    lantern = new Lantern();
                    lantern.Show();

                    class Lantern
                    {
                        public int Oil { get; private set; } = 3;

                        public void Burn() => Oil--;

                        public void Show() => Console.WriteLine($"Oil: {Oil}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the next wave",
                Prompt = """
                    Without looking back, write a class `Foe` with a primary constructor (a name and a health), read-only properties `Name` and `Health`, and a method `Describe`. Make `var target = new Foe("Scout", 10);` and describe it. Then, in a for loop from wave 1 to 3, point target at a new foe called `Raider` plus the wave number, with 20 health per wave, and describe each one:

                    ```text
                    Target: Scout (10 health)
                    Target: Raider 1 (20 health)
                    Target: Raider 2 (40 health)
                    Target: Raider 3 (60 health)
                    ```
                    """,
                ExpectedOutput = "Target: Scout (10 health)\nTarget: Raider 1 (20 health)\nTarget: Raider 2 (40 health)\nTarget: Raider 3 (60 health)",
                MustContain = ["target = new Foe($\"Raider {wave}\", 20 * wave);", "for (int wave = 1; wave <= 3; wave++)"],
                MustNotContain = ["Raider 1", "Raider 2"],
                Hint = "Inside the loop there's no var: target already exists, so each trip only points it at the new raider. Build the name with $\"Raider {wave}\".",
                Solution = """
                    var target = new Foe("Scout", 10);
                    target.Describe();

                    for (int wave = 1; wave <= 3; wave++)
                    {
                        target = new Foe($"Raider {wave}", 20 * wave);
                        target.Describe();
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public void Describe() => Console.WriteLine($"Target: {Name} ({Health} health)");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Compare what matters",
                Prompt = """
                    The guild's ledger made a second record for Ayla. The program should say that both records are for the same name, but it prints `Same name: False`, because `==` on two objects asks whether they're the same object. Change the comparison so it compares their names, and the program prints:

                    ```text
                    Same name: True
                    ```
                    """,
                StarterCode = """
                    var entry = new Member("Ayla", 3);
                    var copy = new Member("Ayla", 3);
                    Console.WriteLine($"Same name: {entry == copy}");

                    class Member(string name, int rank)
                    {
                        public string Name { get; } = name;
                        public int Rank { get; } = rank;
                    }
                    """,
                ExpectedOutput = "Same name: True",
                MustContain = ["entry.Name == copy.Name"],
                MustNotContain = ["Same name: True"],
                Hint = "The two variables point at two different objects. Their Name properties are strings, and string's == compares the text.",
                Solution = """
                    var entry = new Member("Ayla", 3);
                    var copy = new Member("Ayla", 3);
                    Console.WriteLine($"Same name: {entry.Name == copy.Name}");

                    class Member(string name, int rank)
                    {
                        public string Name { get; } = name;
                        public int Rank { get; } = rank;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A method that makes foes",
                Prompt = """
                    Write a class `Foe` as before, with a `Describe` method, and a static class `Spawner` with a method `public static Foe Next(int wave)` that returns a new foe: a `Ghoul` with 25 health per wave. Make `var target = Spawner.Next(1);` and describe it, then point target at `Spawner.Next(2)` and `Spawner.Next(3)` in turn, describing each:

                    ```text
                    Target: Ghoul (25 health)
                    Target: Ghoul (50 health)
                    Target: Ghoul (75 health)
                    ```
                    """,
                ExpectedOutput = "Target: Ghoul (25 health)\nTarget: Ghoul (50 health)\nTarget: Ghoul (75 health)",
                MustContain = ["public static Foe Next(int wave)", "target = Spawner.Next(2);"],
                MustNotContain = ["Ghoul (25", "new Foe(\"Ghoul\", 25)"],
                Hint = "Next can be one line: => new Foe(\"Ghoul\", 25 * wave);. It hands back the reference new gave it, and that's what goes into target.",
                Solution = """
                    var target = Spawner.Next(1);
                    target.Describe();

                    target = Spawner.Next(2);
                    target.Describe();

                    target = Spawner.Next(3);
                    target.Describe();

                    static class Spawner
                    {
                        public static Foe Next(int wave) => new Foe("Ghoul", 25 * wave);
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public void Describe() => Console.WriteLine($"Target: {Name} ({Health} health)");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The arena's waves",
                Prompt = """
                    Write a class `Foe` with a primary constructor (a name and a health), a property `Health` with a private set, a method `TakeHit(int damage)` that takes damage off Health, and a read-only property `IsDefeated` that's true when Health is 0 or less.

                    Your hero hits for 15 a time. For waves 1 to 3, make a new `Raider` with 20 + wave × 10 health, print the first line below, hit it until it's defeated, counting the hits, and print the second line:

                    ```text
                    Wave 1: Raider (30 health)
                    Wave 1 cleared in 2 hits.
                    Wave 2: Raider (40 health)
                    Wave 2 cleared in 3 hits.
                    Wave 3: Raider (50 health)
                    Wave 3 cleared in 4 hits.
                    ```
                    """,
                ExpectedOutput = "Wave 1: Raider (30 health)\nWave 1 cleared in 2 hits.\nWave 2: Raider (40 health)\nWave 2 cleared in 3 hits.\nWave 3: Raider (50 health)\nWave 3 cleared in 4 hits.",
                MustContain = ["new Foe(\"Raider\", 20 + wave * 10)", "foe.TakeHit(15);", "foe.IsDefeated"],
                MustNotContain = ["in 2 hits", "in 3 hits"],
                Hint = "Inside the for loop: make the raider with var foe = new Foe(...), print its health, then a while loop that hits it and counts, for as long as it isn't defeated.",
                Solution = """
                    for (int wave = 1; wave <= 3; wave++)
                    {
                        var foe = new Foe("Raider", 20 + wave * 10);
                        Console.WriteLine($"Wave {wave}: {foe.Name} ({foe.Health} health)");

                        int hits = 0;
                        while (!foe.IsDefeated)
                        {
                            foe.TakeHit(15);
                            hits++;
                        }

                        Console.WriteLine($"Wave {wave} cleared in {hits} hits.");
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public bool IsDefeated => Health <= 0;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.1.d1",
                Prompt = "The scout should recognise the wolf she's looking at and print `You found the wolf.`, but she prints `No wolf here.`. Find the bug and fix it.",
                BrokenCode = """
                    var seen = new Foe("Grey wolf", 30);

                    if (seen == new Foe("Grey wolf", 30))
                    {
                        Console.WriteLine("You found the wolf.");
                    }
                    else
                    {
                        Console.WriteLine("No wolf here.");
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
                ExpectedOutput = "You found the wolf.",
                Hint = "The condition makes a brand new foe and asks whether seen points at that very object. It never can. What should it compare instead?",
                Solution = """
                    var seen = new Foe("Grey wolf", 30);

                    if (seen.Name == "Grey wolf")
                    {
                        Console.WriteLine("You found the wolf.");
                    }
                    else
                    {
                        Console.WriteLine("No wolf here.");
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.1.d2",
                Prompt = "This should print the target before and after the swap, `Target: Bat` and then `Target: Crab`, but it won't run. Sharpen reports **CS0029**, Cannot implicitly convert type 'Crab' to 'Bat'. Fix it so both creatures can be the target: make them one class, `Foe`, with a name.",
                BrokenCode = """
                    var target = new Bat();
                    Console.WriteLine($"Target: {target.Name}");

                    target = new Crab();
                    Console.WriteLine($"Target: {target.Name}");

                    class Bat
                    {
                        public string Name { get; } = "Bat";
                    }

                    class Crab
                    {
                        public string Name { get; } = "Crab";
                    }
                    """,
                ExpectedOutput = "Target: Bat\nTarget: Crab",
                Hint = "A Bat variable can only point at Bat objects. With one class that takes the name in its primary constructor, the variable can point at either creature.",
                Solution = """
                    var target = new Foe("Bat");
                    Console.WriteLine($"Target: {target.Name}");

                    target = new Foe("Crab");
                    Console.WriteLine($"Target: {target.Name}");

                    class Foe(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does a variable of a class type hold?",
                null,
                ["A reference: where its object is in memory", "The object itself, with all its properties", "A copy of the class", "The class's name"],
                0,
                "A class is a reference type, so its variables hold a reference. The object lives in memory of its own."),
            new QuizQuestion(
                "What happens to the wolf when this runs?",
                "var target = new Foe(\"Wolf\", 30);\ntarget = new Foe(\"Boar\", 45);",
                ["Nothing: target now points at the boar, and the wolf is left as it was", "It turns into a boar", "Its name and health are copied from the boar", "It's deleted at once"],
                0,
                "= changes which object target points at. Objects never change because a variable was pointed elsewhere. With nothing referring to it, the wolf's memory is freed later."),
            new QuizQuestion(
                "Which of these is a reference type?",
                null,
                ["string", "int", "bool", "double"],
                0,
                "string is a class, so it's a reference type. int, bool and double variables hold the value itself."),
            new QuizQuestion(
                "a and b were made by two news with exactly the same values. What is a == b, if their class is one of yours?",
                null,
                ["False: they're two different objects", "True: their values match", "It depends on their values", "Error: objects can't be compared"],
                0,
                "== on references to your own class's objects asks whether they're the same object. Two news always make two objects."),
            new QuizQuestion(
                "Why is this line error CS0029?",
                "var target = new Foe(\"Rat\", 8);\ntarget = new Chest();",
                ["var made target a Foe variable, and a Foe variable can't point at a Chest", "A variable can only be given one object", "new can't be used twice", "Chest has no name"],
                0,
                "A variable's type is fixed when it's declared. var takes it from the first value, a Foe."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.1.c1", "What is a reference type?", "A type whose variables hold a reference to an object, not the object itself. Every class is one, including string."),
            new RecapCard("2.5.1.c2", "What does target = new Foe(...); do to the foe target pointed at before?", "Nothing. target now points at the new foe; the old object is unchanged, and its memory is freed once nothing refers to it."),
            new RecapCard("2.5.1.c3", "What does == ask about two references to objects of your own class?", "Whether they point at the very same object, not whether their properties match."),
            new RecapCard("2.5.1.c4", "Why does \"gold\" == \"gold\" say True?", "string is a class, but its == compares the text. Its makers chose that."),
        ],
    };

    private static LessonContent TwoNamesOneObject() => new()
    {
        LessonId = "2.5.2",
        Concept = """
            Copy an int into another variable, and you get two separate numbers. Copy a variable that points at an object, and you get something different: two variables pointing at one object.

            `var leader = ayla;` doesn't make a second hero. It copies the reference in ayla, so leader points at the same hero. Two variables referring to the same object is called **aliasing**: each variable is an alias, another name, for the one object. A change made through one name shows through the other, because there's only one object to change.

            **Why you'd want it.** In a game, many parts of the code need the same hero. The party has a leader, the fight has a target, the quest log has whoever took the quest. When the leader takes a hit, Ayla's health must drop, because the leader is Ayla. Aliasing makes that happen without any extra code.

            Think of a nickname. If Ayla's friends call her "the Captain", a scar the Captain gets is a scar Ayla has. There's one person with two names.

            **Two names, one hero:**

            ```
            var ayla = new Hero("Ayla", 100);
            var leader = ayla;

            leader.TakeDamage(30);
            Console.WriteLine($"Ayla: {ayla.Health} health");
            Console.WriteLine($"Same hero: {leader == ayla}");

            class Hero(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; private set; } = health;

                public void TakeDamage(int amount) => Health -= amount;
            }
            ```

            ```text
            Ayla: 70 health
            Same hero: True
            ```

            **Piece by piece:**

            - `new Hero("Ayla", 100)` makes one hero, and ayla holds a reference to it.
            - `var leader = ayla;` copies that reference. No new is written, so no new hero is made.
            - `leader.TakeDamage(30)` follows leader's reference to the one hero and takes 30 off its Health.
            - `ayla.Health` follows ayla's reference to the same hero, so it's 70.
            - `leader == ayla` is True: both point at the same object.

            **Pointing a name elsewhere is its own business.** Changing the object is shared. Changing which object a variable points at isn't. After `leader = new Hero("Bram", 90);`, leader points at Bram, and ayla still points at Ayla. Lesson 1.15.5 found the same with two array variables.

            **The rules:**

            1. Copying a variable of a class type copies the reference, not the object.
            2. Both names then point at the same object, and a change through either one is a change to it.
            3. Pointing one name at another object leaves the other name as it was.
            4. To get a separate object, make one with new.

            **Common mistakes:**

            - Keeping a "backup" with `var backup = hero;`. It's the same hero, so when hero takes damage, so does backup. For a real copy, make a new object from the old one's values: `var backup = new Hero(hero.Name, hero.Health);`. Unit 2.7 looks at copying objects more closely.
            - Saving an object to remember a number. To remember how much health a hero had, keep the number in an int: `int before = hero.Health;`. An int is copied, so it stays as it was.
            - Expecting `leader = bram;` to change ayla. It only changes what leader points at.
            """,
        UnderTheHood = """
            `var leader = ayla;` copies 8 bytes: the reference. Afterwards there are two variables and still exactly one Hero in memory, holding one Health.

            Neither variable owns the hero more than the other. The object stays in memory for as long as at least one variable, or anything else, still refers to it. Point both names somewhere else, and nothing can reach the hero any more, so .NET is free to take its memory back.

            Aliasing is how a whole game shares its objects. The party screen, the fight and the save file can all point at one hero, and they can never disagree about her health, because there's only one Health to read.

            It's also behind a famous kind of bug. Code in one place changes an object through one name, and code somewhere else, holding another name for it, is surprised. Keeping fields private and changing them only through methods, as in unit 2.2, keeps that under control: every change goes through the object's own rules, whoever's name it's called through. Unit 2.7 looks at which object should be in charge of changing another.
            """,
        Examples =
        [
            new WorkedExample(
                "The leader is Ayla",
                """
                var ayla = new Hero("Ayla", 100);
                var leader = ayla;

                leader.TakeDamage(30);
                Console.WriteLine($"Ayla: {ayla.Health} health");
                Console.WriteLine($"Same hero: {leader == ayla}");

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health -= amount;
                }
                """,
                """
                This prints `Ayla: 70 health` and then `Same hero: True`.

                Only one new runs, so there's only one hero. Line 2 copies the reference, which makes leader a second name for her. The damage is done through leader and read through ayla, and it's the same 70 either way.

                **Try this:** change line 2 to `var leader = new Hero("Ayla", 100);`. Now there are two heroes with the same values. Ayla keeps 100 health, and Same hero is False.
                """),
            new WorkedExample(
                "Copying a number, copying a reference",
                """
                int gold = 50;
                int stash = gold;
                stash -= 20;
                Console.WriteLine($"gold: {gold}, stash: {stash}");

                var purse = new Purse(50);
                var pocket = purse;
                pocket.Spend(20);
                Console.WriteLine($"purse: {purse.Gold}, pocket: {pocket.Gold}");

                class Purse(int gold)
                {
                    public int Gold { get; private set; } = gold;

                    public void Spend(int amount) => Gold -= amount;
                }
                """,
                """
                This prints `gold: 50, stash: 30` and then `purse: 30, pocket: 30`.

                The first half copies an int. stash gets its own 50, and taking 20 off it leaves gold alone.

                The second half copies a reference. pocket points at the same purse as purse, so spending through pocket spends the one purse's gold, and both names show 30.

                **Try this:** add `Console.WriteLine(purse == pocket);` at the end. It prints True.
                """),
            new WorkedExample(
                "Pointing one name elsewhere",
                """
                var ayla = new Hero("Ayla", 100);
                var leader = ayla;

                leader = new Hero("Bram", 90);
                leader.TakeDamage(10);

                Console.WriteLine($"{ayla.Name}: {ayla.Health}");
                Console.WriteLine($"{leader.Name}: {leader.Health}");
                Console.WriteLine($"Same hero: {leader == ayla}");

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health -= amount;
                }
                """,
                """
                This prints `Ayla: 100`, `Bram: 80` and `Same hero: False`.

                For one line, leader and ayla point at the same hero. Then line 4 points leader at a new hero, Bram. That changes leader only: ayla still points at Ayla. So the damage on line 5 hits Bram, and Ayla is untouched.

                **Try this:** move `leader.TakeDamage(10);` up, so it's the line just before `leader = new Hero("Bram", 90);`. Now it's Ayla who ends on 90.
                """),
            new WorkedExample(
                "Choosing the target",
                """
                var wolf = new Foe("Wolf", 30);
                var boar = new Foe("Boar", 45);

                var target = boar.Health > wolf.Health ? boar : wolf;
                target.TakeHit(12);

                Console.WriteLine($"Target: {target.Name}");
                Console.WriteLine($"Wolf: {wolf.Health} health");
                Console.WriteLine($"Boar: {boar.Health} health");

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeHit(int damage) => Health -= damage;
                }
                """,
                """
                This prints `Target: Boar`, `Wolf: 30 health` and `Boar: 33 health`.

                The conditional operator from lesson 1.12.1 picks one of two references: the boar's, because it has more health. target becomes another name for the boar. Hitting the target hits the boar, so the boar's own variable shows the damage.

                This is how a fight can work on "the target" without caring which foe it is.

                **Try this:** change `>` to `<`, so the hero picks the weaker foe. Now the wolf drops to 18.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var hero = new Hero("Cole", 80);
                var other = hero;
                other.TakeDamage(25);
                Console.WriteLine(hero.Health);

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health -= amount;
                }
                """,
                "What does this print?",
                ["55", "80", "25", "Error: other has no health of its own"],
                0,
                "other is a second name for the same hero, so the damage done through other is done to the hero that hero points at."),
            new PredictQuestion(
                """
                int arrows = 12;
                int quiver = arrows;
                quiver -= 5;
                Console.WriteLine(arrows);
                """,
                "What does this print?",
                ["12", "7", "5", "17"],
                0,
                "An int variable holds the number itself, so quiver got its own 12. Taking 5 off quiver leaves arrows alone."),
            new PredictQuestion(
                """
                var a = new Hero("Ayla", 100);
                var b = a;
                b = new Hero("Bram", 90);
                Console.WriteLine(a.Name);

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeDamage(int amount) => Health -= amount;
                }
                """,
                "What does this print?",
                ["Ayla", "Bram", "Ayla, then Bram", "Error: a and b are the same variable"],
                0,
                "Line 3 only changes which object b points at. a still points at Ayla."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Two names for Ayla",
                Prompt = """
                    Write a class `Hero` with a primary constructor (a name and a health), a read-only `Name`, a `Health` with a private set, and a method `TakeDamage(int amount)`. Make `var ayla = new Hero("Ayla", 100);`, then `var leader = ayla;`. Damage the leader by 30, then print Ayla's health and whether they're the same hero:

                    ```text
                    Ayla: 70 health
                    Same hero: True
                    ```
                    """,
                ExpectedOutput = "Ayla: 70 health\nSame hero: True",
                MustContain = ["var leader = ayla;", "leader.TakeDamage(30);", "ayla.Health"],
                MustNotContain = ["70", "True", "ayla.TakeDamage"],
                Hint = "Copy the shape of the first example. Print {ayla.Health} and {leader == ayla} inside $ strings.",
                Solution = """
                    var ayla = new Hero("Ayla", 100);
                    var leader = ayla;

                    leader.TakeDamage(30);
                    Console.WriteLine($"Ayla: {ayla.Health} health");
                    Console.WriteLine($"Same hero: {leader == ayla}");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e2",
                Tier = ExerciseTier.Core,
                Title = "One bag, two names",
                Prompt = """
                    Ayla and Bram share one bag. Write a class `Bag` with a property `Potions` that starts at 0 and has a private set, and a method `Add(int count)`. Make one bag, `var bag = new Bag();`, and two more names for it, `aylasBag` and `bramsBag`. Add 3 potions through aylasBag and 2 through bramsBag, then print what's in bag:

                    ```text
                    Potions in the bag: 5
                    ```
                    """,
                ExpectedOutput = "Potions in the bag: 5",
                MustContain = ["var aylasBag = bag;", "var bramsBag = bag;", "aylasBag.Add(3);", "bramsBag.Add(2);", "bag.Potions"],
                MustNotContain = ["Bag: 5"],
                Hint = "Only one line uses new. The other two names copy bag's reference, so all three point at the one bag.",
                Solution = """
                    var bag = new Bag();
                    var aylasBag = bag;
                    var bramsBag = bag;

                    aylasBag.Add(3);
                    bramsBag.Add(2);
                    Console.WriteLine($"Potions in the bag: {bag.Potions}");

                    class Bag
                    {
                        public int Potions { get; private set; } = 0;

                        public void Add(int count) => Potions += count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e3",
                Tier = ExerciseTier.Core,
                Title = "A real backup",
                Prompt = """
                    The backup should keep the hero as she was before the fight, but it prints 60 health for both, because backup is just another name for hero. Make backup a separate hero with the same name and health, using `new Hero(hero.Name, hero.Health)`, so it prints:

                    ```text
                    Hero: 60 health
                    Backup: 100 health
                    ```
                    """,
                StarterCode = """
                    var hero = new Hero("Ayla", 100);
                    var backup = hero;
                    hero.TakeDamage(40);

                    Console.WriteLine($"Hero: {hero.Health} health");
                    Console.WriteLine($"Backup: {backup.Health} health");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
                ExpectedOutput = "Hero: 60 health\nBackup: 100 health",
                MustContain = ["new Hero(hero.Name, hero.Health)"],
                Hint = "var backup = hero; copies a reference. A second object only exists if new makes one.",
                Solution = """
                    var hero = new Hero("Ayla", 100);
                    var backup = new Hero(hero.Name, hero.Health);
                    hero.TakeDamage(40);

                    Console.WriteLine($"Hero: {hero.Health} health");
                    Console.WriteLine($"Backup: {backup.Health} health");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e4",
                Tier = ExerciseTier.Core,
                Title = "Hit the stronger foe",
                Prompt = """
                    Write a class `Foe` with a primary constructor (a name and a health), a read-only `Name`, a `Health` with a private set and a method `TakeHit(int damage)`. Make a wolf with 30 health and a boar with 45. Use the conditional operator to point `target` at whichever has more health, hit the target for 12, then print both foes through their own variables:

                    ```text
                    Wolf: 30 health
                    Boar: 33 health
                    ```
                    """,
                ExpectedOutput = "Wolf: 30 health\nBoar: 33 health",
                MustContain = ["target.TakeHit(12);", " ? "],
                MustNotContain = ["boar.TakeHit", "33"],
                Hint = "var target = boar.Health > wolf.Health ? boar : wolf; picks one of the two references. Then the hit goes through target.",
                Solution = """
                    var wolf = new Foe("Wolf", 30);
                    var boar = new Foe("Boar", 45);

                    var target = boar.Health > wolf.Health ? boar : wolf;
                    target.TakeHit(12);

                    Console.WriteLine($"Wolf: {wolf.Health} health");
                    Console.WriteLine($"Boar: {boar.Health} health");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: numbers and objects",
                Prompt = """
                    Without looking back, write a program that shows the difference between copying an int and copying a reference. First copy `int arrows = 12;` into `int spare`, and shoot 4 from spare. Then make a class `Quiver` with `Arrows` (private set) and a method `Shoot(int count)`, make `var quiver = new Quiver(12);`, copy it into `var sameQuiver = quiver;`, and shoot 4 through sameQuiver:

                    ```text
                    arrows: 12, spare: 8
                    quiver: 8, sameQuiver: 8
                    ```
                    """,
                ExpectedOutput = "arrows: 12, spare: 8\nquiver: 8, sameQuiver: 8",
                MustContain = ["int spare = arrows;", "var sameQuiver = quiver;", "sameQuiver.Shoot(4);"],
                MustNotContain = ["spare: 8", "quiver: 8"],
                Hint = "spare -= 4; changes only spare. Shooting through sameQuiver changes the one quiver both names point at.",
                Solution = """
                    int arrows = 12;
                    int spare = arrows;
                    spare -= 4;
                    Console.WriteLine($"arrows: {arrows}, spare: {spare}");

                    var quiver = new Quiver(12);
                    var sameQuiver = quiver;
                    sameQuiver.Shoot(4);
                    Console.WriteLine($"quiver: {quiver.Arrows}, sameQuiver: {sameQuiver.Arrows}");

                    class Quiver(int arrows)
                    {
                        public int Arrows { get; private set; } = arrows;

                        public void Shoot(int count) => Arrows -= count;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A change of leader",
                Prompt = """
                    Halfway through the fight, Bram should take the lead, so the second hit lands on him. Right now both hits land on Ayla. Add one line where the comment is, pointing leader at Bram, so it prints:

                    ```text
                    Ayla: 80 health
                    Bram: 75 health
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 100);
                    var bram = new Hero("Bram", 90);
                    var leader = ayla;

                    leader.TakeDamage(20);
                    // Bram takes the lead here.
                    leader.TakeDamage(15);

                    Console.WriteLine($"Ayla: {ayla.Health} health");
                    Console.WriteLine($"Bram: {bram.Health} health");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
                ExpectedOutput = "Ayla: 80 health\nBram: 75 health",
                MustContain = ["leader = bram;"],
                MustNotContain = ["bram.TakeDamage", "ayla.TakeDamage"],
                Hint = "The line has no var and no new: it copies bram's reference into leader.",
                Solution = """
                    var ayla = new Hero("Ayla", 100);
                    var bram = new Hero("Bram", 90);
                    var leader = ayla;

                    leader.TakeDamage(20);
                    leader = bram;
                    leader.TakeDamage(15);

                    Console.WriteLine($"Ayla: {ayla.Health} health");
                    Console.WriteLine($"Bram: {bram.Health} health");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The weakest foe",
                Prompt = """
                    Write a class `Foe` with a name, a `Health` with a private set, a method `TakeHit(int damage)` and a method `Describe`. Make a rat (25 health), a bat (14) and a crab (30). Start with `var weakest = rat;`, then use two if statements to point weakest at any foe with less health. Hit the weakest for 10, then print its name and all three foes:

                    ```text
                    Weakest: Bat
                    Rat: 25 health
                    Bat: 4 health
                    Crab: 30 health
                    ```
                    """,
                ExpectedOutput = "Weakest: Bat\nRat: 25 health\nBat: 4 health\nCrab: 30 health",
                MustContain = ["var weakest = rat;", "weakest = bat;", "weakest.TakeHit(10);"],
                MustNotContain = ["bat.TakeHit", "Weakest: Bat"],
                Hint = "It's the find-the-smallest algorithm from unit 1.8, keeping a reference instead of a number: if (bat.Health < weakest.Health) { weakest = bat; }.",
                Solution = """
                    var rat = new Foe("Rat", 25);
                    var bat = new Foe("Bat", 14);
                    var crab = new Foe("Crab", 30);

                    var weakest = rat;
                    if (bat.Health < weakest.Health)
                    {
                        weakest = bat;
                    }

                    if (crab.Health < weakest.Health)
                    {
                        weakest = crab;
                    }

                    weakest.TakeHit(10);
                    Console.WriteLine($"Weakest: {weakest.Name}");
                    rat.Describe();
                    bat.Describe();
                    crab.Describe();

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;

                        public void Describe() => Console.WriteLine($"{Name}: {Health} health");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The tavern brawl",
                Prompt = """
                    Write a class `Brawler` with a primary constructor (a name, a health and a strength), read-only `Name` and `Strength`, a `Health` with a private set, and a method `TakeHit(int amount)` that never lets Health go below 0 (use Math.Max).

                    Ayla (20 health, strength 8) and Bram (24 health, strength 6) take turns. Keep two variables, `attacker` and `defender`. Each round, the attacker hits the defender for its strength, and the program prints the round. If the defender is down to 0, print the winner and stop; otherwise swap the two variables, so they trade roles, and go on:

                    ```text
                    Round 1: Ayla hits Bram for 8. Bram has 16 health.
                    Round 2: Bram hits Ayla for 6. Ayla has 14 health.
                    Round 3: Ayla hits Bram for 8. Bram has 8 health.
                    Round 4: Bram hits Ayla for 6. Ayla has 8 health.
                    Round 5: Ayla hits Bram for 8. Bram has 0 health.
                    Bram is down. Ayla wins the brawl.
                    ```

                    Swapping the variables swaps two references: no brawler is copied.
                    """,
                ExpectedOutput = "Round 1: Ayla hits Bram for 8. Bram has 16 health.\nRound 2: Bram hits Ayla for 6. Ayla has 14 health.\nRound 3: Ayla hits Bram for 8. Bram has 8 health.\nRound 4: Bram hits Ayla for 6. Ayla has 8 health.\nRound 5: Ayla hits Bram for 8. Bram has 0 health.\nBram is down. Ayla wins the brawl.",
                MustContain = ["defender.TakeHit(attacker.Strength);", "Math.Max"],
                MustNotContain = ["Round 1", "Bram is down"],
                Hint = "A while (true) loop with a break when the defender is down. To swap, deconstruct a tuple as in lesson 1.16.6: (attacker, defender) = (defender, attacker);.",
                Solution = """
                    var attacker = new Brawler("Ayla", 20, 8);
                    var defender = new Brawler("Bram", 24, 6);
                    int round = 1;

                    while (true)
                    {
                        defender.TakeHit(attacker.Strength);
                        Console.WriteLine($"Round {round}: {attacker.Name} hits {defender.Name} for {attacker.Strength}. {defender.Name} has {defender.Health} health.");

                        if (defender.Health == 0)
                        {
                            Console.WriteLine($"{defender.Name} is down. {attacker.Name} wins the brawl.");
                            break;
                        }

                        (attacker, defender) = (defender, attacker);
                        round++;
                    }

                    class Brawler(string name, int health, int strength)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Strength { get; } = strength;

                        public void TakeHit(int amount) => Health = Math.Max(0, Health - amount);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.2.d1",
                Prompt = "This should report how much damage the trap did, `Ayla took 25 damage.`, but it prints `Ayla took 0 damage.`. Find the bug and fix it.",
                BrokenCode = """
                    var hero = new Hero("Ayla", 100);
                    var before = hero;

                    hero.TakeDamage(25);

                    int taken = before.Health - hero.Health;
                    Console.WriteLine($"{hero.Name} took {taken} damage.");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
                ExpectedOutput = "Ayla took 25 damage.",
                Hint = "before is another name for the same hero, so its Health drops too. What you need to remember is a number, and an int is copied.",
                Solution = """
                    var hero = new Hero("Ayla", 100);
                    int healthBefore = hero.Health;

                    hero.TakeDamage(25);

                    int taken = healthBefore - hero.Health;
                    Console.WriteLine($"{hero.Name} took {taken} damage.");

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is aliasing?",
                null,
                ["Two variables pointing at the same object, so a change through one shows through the other", "Giving a class a second name", "Copying an object so each variable has its own", "A variable that points at nothing"],
                0,
                "After var b = a; with an object, a and b are two names for one object."),
            new QuizQuestion(
                "How many Hero objects exist after these lines?",
                "var ayla = new Hero(\"Ayla\", 100);\nvar leader = ayla;\nvar captain = leader;",
                ["One", "Two", "Three", "None: they're only variables"],
                0,
                "Only one new runs. The other two lines copy the reference, so all three names point at the same hero."),
            new QuizQuestion(
                "What does this print?",
                "int gold = 30;\nint saved = gold;\ngold -= 10;\nConsole.WriteLine(saved);",
                ["30", "20", "10", "0"],
                0,
                "An int is copied, so saved keeps its own 30, whatever happens to gold afterwards."),
            new QuizQuestion(
                "After var backup = hero;, hero takes 40 damage. What happens to backup.Health?",
                null,
                ["It drops by 40 too: backup is the same hero", "It stays as it was", "It becomes 0", "Error: backup can't be read after hero changes"],
                0,
                "Copying the variable copied the reference. For a separate hero, make one with new."),
            new QuizQuestion(
                "After var b = a; and then b = new Hero(\"Bram\", 90);, what does a point at?",
                null,
                ["The hero it pointed at before", "Bram", "Nothing", "A copy of Bram"],
                0,
                "Pointing b elsewhere changes only b. Only changes made to the object itself are shared."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.2.c1", "What does var b = a; copy when a points at an object?", "The reference. Both names then point at the one object."),
            new RecapCard("2.5.2.c2", "What is aliasing?", "Two variables referring to the same object, so a change made through one shows through the other."),
            new RecapCard("2.5.2.c3", "How do you get a separate copy of a hero?", "Make a new object from the old one's values, as in new Hero(hero.Name, hero.Health)."),
            new RecapCard("2.5.2.c4", "After var b = a;, does b = new Hero(...); change a?", "No. It only changes what b points at."),
        ],
    };

    private static LessonContent PassingObjectsToMethods() => new()
    {
        LessonId = "2.5.3",
        Concept = """
            Methods often need whole objects: a healer needs the hero to heal, a trap needs the foe that stepped in it. When you pass an object to a method, the parameter gets a copy of the reference, exactly as `var b = a;` does in lesson 2.5.2. So while the method runs, the caller's variable and the parameter are two names for one object, and anything the method changes about the object, the caller sees afterwards.

            A change a method makes outside itself, such as changing an object it was given, is called a **side effect**. Healing the hero you were handed is a side effect, and it's the whole point of a Heal method.

            Think of handing your cloakroom ticket to a tailor. The tailor collects your coat with it and mends the sleeve. When you get your coat back, the sleeve is mended, because there was only ever one coat.

            **A method that changes the object it's given:**

            ```
            var ayla = new Hero("Ayla", 40);
            Healer.Heal(ayla, 25);
            Console.WriteLine($"{ayla.Name}: {ayla.Health} health");

            static class Healer
            {
                public static void Heal(Hero patient, int amount)
                {
                    patient.Restore(amount);
                    Console.WriteLine($"The healer tends to {patient.Name}.");
                }
            }

            class Hero(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; private set; } = health;

                public void Restore(int amount) => Health += amount;
            }
            ```

            ```text
            The healer tends to Ayla.
            Ayla: 65 health
            ```

            **Piece by piece:**

            - `Hero patient` is a parameter of a class type. A class's name is a type like any other, so it can go anywhere int or string can.
            - `Healer.Heal(ayla, 25)` copies the reference in ayla into patient, and 25 into amount.
            - `patient.Restore(amount)` follows the reference to the one hero and adds 25 to her Health.
            - When Heal returns, patient is gone, but the change stays, because it was made to the object, not to the parameter.

            **Compare an int.** An int parameter gets a copy of the number, so changing it inside the method changes nothing outside, as lesson 1.7.7 showed. With an object, the reference is copied, and the object is shared.

            **Pointing the parameter elsewhere doesn't reach the caller.** If a method says `patient = new Hero("Bram", 90);`, only patient points at Bram. The caller's variable still points at Ayla. To let a method change which object the caller's variable points at, you'd pass it with ref (lesson 1.13.3), which is rarely what you want.

            **Methods can return objects.** Returning an object hands back a reference to it, so the caller gets another name for that same object, not a copy.

            **Objects of the same class can reach each other's private parts.** Lesson 2.2.1 said private is about code, not objects. So a Hero method handed another Hero can set its private-set properties, as in `other.Gold += amount;`.

            **The rules:**

            1. A parameter of a class type gets a copy of the caller's reference.
            2. Changes the method makes to the object are side effects: the caller sees them.
            3. Pointing the parameter at another object changes only the parameter.
            4. Returning an object returns a reference to it.
            5. Name a method so its side effects are no surprise, and keep methods that only answer a question, such as CanAfford, free of them.

            **Common mistakes:**

            - Arguments in the wrong order, as in `Healer.Heal(25, ayla);`: **CS1503**, Argument 1: cannot convert from 'int' to 'Hero'.
            - Replacing the parameter, as in `hero = new Hero(hero.Name, 100);`, to "heal" the caller's hero. The caller never sees it. Change the object through a method instead.
            - A question with a side effect: a method called NeedsHelp that damages the hero to see what would happen. Anyone calling it to ask a question gets a hurt hero.
            """,
        UnderTheHood = """
            Every argument is copied into its parameter when a method is called. For an int, that's the number. For a variable of a class type, it's the reference: 8 bytes, however big the object is. So handing a method a hero with fifty properties costs no more than handing it one int, and nothing about the hero is copied.

            You'll hear people say "objects are passed by reference". That's loose talk. The method gets a copy of the reference, so it can change the object but can't re-point your variable. Passing your variable itself, so the method can re-point it, is what ref does.

            this, from lesson 2.1.8, is a reference too. When a Hero method called `Herald.Announce(this);`, Announce got a copy of the reference to that very hero. That's why it could read her real name and level.

            Side effects aren't bad. A game is mostly side effects: heroes get hurt, gold changes hands, doors open. The trouble comes when a method has one you didn't expect from its name. If a method answers a question, let it only answer: it reads the object and returns the answer, and leaves the object as it found it. Then anyone can call it, as often as they like, without changing the game.
            """,
        Examples =
        [
            new WorkedExample(
                "The healer",
                """
                var ayla = new Hero("Ayla", 40);
                Healer.Heal(ayla, 25);
                Console.WriteLine($"{ayla.Name}: {ayla.Health} health");

                static class Healer
                {
                    public static void Heal(Hero patient, int amount)
                    {
                        patient.Restore(amount);
                        Console.WriteLine($"The healer tends to {patient.Name}.");
                    }
                }

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void Restore(int amount) => Health += amount;
                }
                """,
                """
                This prints `The healer tends to Ayla.` and then `Ayla: 65 health`.

                Line 2 calls Heal with ayla, so patient gets a copy of ayla's reference. Restore adds 25 to the one hero's Health, and Heal prints its line. Back at the top, ayla still points at the same hero, now on 65.

                **Try this:** call `Healer.Heal(ayla, 10);` a second time before the last line. The healings add up, to 75.
                """),
            new WorkedExample(
                "A method can't swap your hero",
                """
                var ayla = new Hero("Ayla", 40);
                Trickster.Swap(ayla);
                Console.WriteLine($"{ayla.Name}: {ayla.Health} health");

                static class Trickster
                {
                    public static void Swap(Hero hero)
                    {
                        hero.Restore(5);
                        hero = new Hero("Impostor", 999);
                        Console.WriteLine($"Inside Swap: {hero.Name}");
                    }
                }

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void Restore(int amount) => Health += amount;
                }
                """,
                """
                This prints `Inside Swap: Impostor`, then `Ayla: 45 health`.

                While Swap runs, hero and ayla point at the same hero, so `hero.Restore(5)` heals Ayla for real. Then `hero = new Hero(...)` points the parameter at a new hero. Inside Swap, hero now means the impostor, but ayla, back at the top, still points at Ayla.

                So a method can change your object, but it can't change which object your variable points at.

                **Try this:** move `hero.Restore(5);` below the line with new. Now it's the impostor who's healed, and Ayla ends on 40.
                """),
            new WorkedExample(
                "Hero to hero",
                """
                var ayla = new Hero("Ayla", 50);
                var bram = new Hero("Bram", 5);

                ayla.GiveGold(bram, 20);
                Console.WriteLine($"Ayla: {ayla.Gold} gold, Bram: {bram.Gold} gold");

                class Hero(string name, int gold)
                {
                    public string Name { get; } = name;
                    public int Gold { get; private set; } = gold;

                    public void GiveGold(Hero other, int amount)
                    {
                        Gold -= amount;
                        other.Gold += amount;
                    }
                }
                """,
                """
                This prints `Ayla: 30 gold, Bram: 25 gold`.

                GiveGold runs for ayla, and its parameter other points at bram. `Gold -= amount;` changes the hero it's running for. `other.Gold += amount;` changes the other hero, even though Gold has a private set: the code is inside Hero, and private is about code, not objects (lesson 2.2.1).

                **Try this:** add `bram.GiveGold(ayla, 5);` before the last line. Bram gives 5 back: Ayla 35, Bram 20.
                """),
            new WorkedExample(
                "Returning one of two",
                """
                var goblin = new Foe("Goblin", 25);
                var ogre = new Foe("Ogre", 80);

                var target = Arena.Tougher(goblin, ogre);
                target.TakeHit(20);

                Console.WriteLine($"Target: {target.Name}");
                Console.WriteLine($"Ogre: {ogre.Health} health");

                static class Arena
                {
                    public static Foe Tougher(Foe first, Foe second) => first.Health >= second.Health ? first : second;
                }

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeHit(int damage) => Health -= damage;
                }
                """,
                """
                This prints `Target: Ogre` and then `Ogre: 60 health`.

                Tougher is handed two references and hands one of them back: the ogre's. So target is another name for the ogre, and the hit through target shows up when you read ogre.

                Tougher only answers a question, so it changes nothing. The hit is done afterwards, by the code that asked.

                **Try this:** give the goblin 90 health. Now Tougher returns the goblin, and the ogre keeps all 80.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var wolf = new Foe("Wolf", 30);
                Trap.Spring(wolf);
                Console.WriteLine(wolf.Health);

                static class Trap
                {
                    public static void Spring(Foe foe) => foe.TakeHit(12);
                }

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeHit(int damage) => Health -= damage;
                }
                """,
                "What does this print?",
                ["18", "30", "12", "Error: Spring can't change a foe it doesn't own"],
                0,
                "foe gets a copy of wolf's reference, so the hit lands on the one wolf. The caller sees the side effect."),
            new PredictQuestion(
                """
                int gold = 10;
                Shop.Spend(gold);
                Console.WriteLine(gold);

                static class Shop
                {
                    public static void Spend(int purse)
                    {
                        purse -= 4;
                    }
                }
                """,
                "What does this print?",
                ["10", "6", "4", "14"],
                0,
                "An int parameter gets its own copy of the number. Changing purse inside Spend leaves gold alone."),
            new PredictQuestion(
                """
                var ayla = new Hero("Ayla", 40);
                Rename(ayla);
                Console.WriteLine(ayla.Name);

                void Rename(Hero hero)
                {
                    hero = new Hero("Bram", 40);
                }

                class Hero(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void Restore(int amount) => Health += amount;
                }
                """,
                "What does this print?",
                ["Ayla", "Bram", "Nothing: ayla was replaced", "Error: hero can't be given a new object"],
                0,
                "The parameter gets a copy of the reference. Pointing hero at a new object changes only hero; ayla still points at Ayla."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.3.e1",
                Tier = ExerciseTier.Core,
                Title = "The healer",
                Prompt = """
                    Write a class `Hero` with a primary constructor (a name and a health), a read-only `Name`, a `Health` with a private set and a method `Restore(int amount)`. Write a static class `Healer` with a method `public static void Heal(Hero patient, int amount)` that restores the patient and prints the first line below. Heal Ayla, who has 40 health, by 25, then print her health from the top of the program:

                    ```text
                    The healer tends to Ayla.
                    Ayla: 65 health
                    ```
                    """,
                ExpectedOutput = "The healer tends to Ayla.\nAyla: 65 health",
                MustContain = ["public static void Heal(Hero patient, int amount)", "Healer.Heal(ayla, 25);", "patient.Restore(amount);"],
                MustNotContain = ["65", "tends to Ayla"],
                Hint = "Copy the shape of the first example. Heal calls Restore through patient, and the top of the program reads ayla.Health afterwards.",
                Solution = """
                    var ayla = new Hero("Ayla", 40);
                    Healer.Heal(ayla, 25);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health} health");

                    static class Healer
                    {
                        public static void Heal(Hero patient, int amount)
                        {
                            patient.Restore(amount);
                            Console.WriteLine($"The healer tends to {patient.Name}.");
                        }
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void Restore(int amount) => Health += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e2",
                Tier = ExerciseTier.Core,
                Title = "Spring the trap",
                Prompt = """
                    Write a class `Foe` with a name, a `Health` with a private set and a method `TakeHit(int damage)`. Write a static class `Trap` with a method `Spring(Foe foe)` that hits the foe for 12 and prints the first line below. Spring it on a wolf with 30 health, then print the wolf's health from the top of the program:

                    ```text
                    The trap snaps shut on the Wolf.
                    Wolf: 18 health
                    ```
                    """,
                ExpectedOutput = "The trap snaps shut on the Wolf.\nWolf: 18 health",
                MustContain = ["public static void Spring(Foe foe)", "Trap.Spring(wolf);", "foe.TakeHit(12);"],
                MustNotContain = ["18", "wolf.TakeHit"],
                Hint = "Spring's body has two lines: the hit through foe, then the message, which can use {foe.Name}.",
                Solution = """
                    var wolf = new Foe("Wolf", 30);
                    Trap.Spring(wolf);
                    Console.WriteLine($"{wolf.Name}: {wolf.Health} health");

                    static class Trap
                    {
                        public static void Spring(Foe foe)
                        {
                            foe.TakeHit(12);
                            Console.WriteLine($"The trap snaps shut on the {foe.Name}.");
                        }
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e3",
                Tier = ExerciseTier.Core,
                Title = "In the right order",
                Prompt = """
                    This program won't run. Sharpen reports **CS1503**, Argument 1: cannot convert from 'int' to 'Hero'. The arguments must come in the order of Heal's parameters. Fix the call so it prints:

                    ```text
                    The healer tends to Bram.
                    Bram: 70 health
                    ```
                    """,
                StarterCode = """
                    var bram = new Hero("Bram", 55);
                    Healer.Heal(15, bram);
                    Console.WriteLine($"{bram.Name}: {bram.Health} health");

                    static class Healer
                    {
                        public static void Heal(Hero patient, int amount)
                        {
                            patient.Restore(amount);
                            Console.WriteLine($"The healer tends to {patient.Name}.");
                        }
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void Restore(int amount) => Health += amount;
                    }
                    """,
                ExpectedOutput = "The healer tends to Bram.\nBram: 70 health",
                MustContain = ["Healer.Heal(bram, 15);"],
                Hint = "Heal's header says Heal(Hero patient, int amount): the hero first, then the number.",
                Solution = """
                    var bram = new Hero("Bram", 55);
                    Healer.Heal(bram, 15);
                    Console.WriteLine($"{bram.Name}: {bram.Health} health");

                    static class Healer
                    {
                        public static void Heal(Hero patient, int amount)
                        {
                            patient.Restore(amount);
                            Console.WriteLine($"The healer tends to {patient.Name}.");
                        }
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void Restore(int amount) => Health += amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Hand over the gold",
                Prompt = """
                    Write a class `Hero` with a primary constructor (a name and some gold), a read-only `Name` and a `Gold` with a private set. Give it a method `public void GiveGold(Hero other, int amount)` that takes the amount from this hero and adds it to the other. Ayla has 50 gold and Bram has 5. Ayla gives Bram 20:

                    ```text
                    Ayla: 30 gold, Bram: 25 gold
                    ```
                    """,
                ExpectedOutput = "Ayla: 30 gold, Bram: 25 gold",
                MustContain = ["public void GiveGold(Hero other, int amount)", "other.Gold += amount;", "ayla.GiveGold(bram, 20);"],
                MustNotContain = ["30 gold", "25 gold"],
                Hint = "Inside Hero, other.Gold can be set even though its set is private, because the code is in Hero's own class.",
                Solution = """
                    var ayla = new Hero("Ayla", 50);
                    var bram = new Hero("Bram", 5);

                    ayla.GiveGold(bram, 20);
                    Console.WriteLine($"Ayla: {ayla.Gold} gold, Bram: {bram.Gold} gold");

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public void GiveGold(Hero other, int amount)
                        {
                            Gold -= amount;
                            other.Gold += amount;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the tougher foe",
                Prompt = """
                    Without looking back, write a class `Foe` with a name, a `Health` with a private set and a method `TakeHit(int damage)`, and a static class `Arena` with `public static Foe Tougher(Foe first, Foe second)`, which returns whichever has more health (the first, if they're equal). Make a goblin with 25 health and an ogre with 80. Point `target` at the tougher one, hit it for 20, and print:

                    ```text
                    Target: Ogre
                    Goblin: 25 health
                    Ogre: 60 health
                    ```
                    """,
                ExpectedOutput = "Target: Ogre\nGoblin: 25 health\nOgre: 60 health",
                MustContain = ["public static Foe Tougher(Foe first, Foe second)", "Arena.Tougher(goblin, ogre)", "target.TakeHit(20);"],
                MustNotContain = ["ogre.TakeHit", "60 health", "Target: Ogre"],
                Hint = "Tougher hands back one of the two references it was given. Then print each foe through its own variable.",
                Solution = """
                    var goblin = new Foe("Goblin", 25);
                    var ogre = new Foe("Ogre", 80);

                    var target = Arena.Tougher(goblin, ogre);
                    target.TakeHit(20);

                    Console.WriteLine($"Target: {target.Name}");
                    Console.WriteLine($"{goblin.Name}: {goblin.Health} health");
                    Console.WriteLine($"{ogre.Name}: {ogre.Health} health");

                    static class Arena
                    {
                        public static Foe Tougher(Foe first, Foe second) => first.Health >= second.Health ? first : second;
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A night at the inn",
                Prompt = """
                    A night at the inn should restore Ayla to full health, but she wakes on 30. Rest points its parameter at a brand new hero, which the caller never sees. Change Rest so it restores the hero it was given, with `hero.Restore(...)`, so it prints:

                    ```text
                    Ayla: 100/100 health
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", 100);
                    ayla.TakeDamage(70);
                    Inn.Rest(ayla);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth} health");

                    static class Inn
                    {
                        public static void Rest(Hero hero)
                        {
                            hero = new Hero(hero.Name, hero.MaxHealth);
                        }
                    }

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        public void Restore(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }
                    """,
                ExpectedOutput = "Ayla: 100/100 health",
                MustContain = ["hero.Restore("],
                MustNotContain = ["hero = new Hero", "100/100"],
                Hint = "Restore never goes past MaxHealth, so restoring by hero.MaxHealth always fills the hero up.",
                Solution = """
                    var ayla = new Hero("Ayla", 100);
                    ayla.TakeDamage(70);
                    Inn.Rest(ayla);
                    Console.WriteLine($"{ayla.Name}: {ayla.Health}/{ayla.MaxHealth} health");

                    static class Inn
                    {
                        public static void Rest(Hero hero)
                        {
                            hero.Restore(hero.MaxHealth);
                        }
                    }

                    class Hero(string name, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;

                        public void TakeDamage(int amount) => Health = Math.Max(0, Health - amount);

                        public void Restore(int amount) => Health = Math.Min(MaxHealth, Health + amount);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Ask, then buy",
                Prompt = """
                    Write a class `Hero` with a name and a `Gold` with a private set, and a method `Spend(int amount)`. Write a static class `Shop` with two methods: `public static bool CanAfford(Hero hero, int price)`, which only answers the question and changes nothing, and `public static void Buy(Hero hero, int price)`, which spends the gold. Ayla has 60 gold. She buys a rope for 30 if she can afford it, then tries a lantern for 50:

                    ```text
                    Ayla has 60 gold.
                    Rope bought. Ayla has 30 gold.
                    Ayla can't afford the lantern.
                    ```
                    """,
                ExpectedOutput = "Ayla has 60 gold.\nRope bought. Ayla has 30 gold.\nAyla can't afford the lantern.",
                MustContain = ["public static bool CanAfford(Hero hero, int price)", "public static void Buy(Hero hero, int price)", "Shop.CanAfford(ayla, 50)"],
                MustNotContain = ["30 gold.", "Ayla can't"],
                Hint = "CanAfford can be one line: => hero.Gold >= price;. Use it in an if before each Buy.",
                Solution = """
                    var ayla = new Hero("Ayla", 60);
                    Console.WriteLine($"{ayla.Name} has {ayla.Gold} gold.");

                    if (Shop.CanAfford(ayla, 30))
                    {
                        Shop.Buy(ayla, 30);
                        Console.WriteLine($"Rope bought. {ayla.Name} has {ayla.Gold} gold.");
                    }

                    if (Shop.CanAfford(ayla, 50))
                    {
                        Shop.Buy(ayla, 50);
                        Console.WriteLine($"Lantern bought. {ayla.Name} has {ayla.Gold} gold.");
                    }
                    else
                    {
                        Console.WriteLine($"{ayla.Name} can't afford the lantern.");
                    }

                    static class Shop
                    {
                        public static bool CanAfford(Hero hero, int price) => hero.Gold >= price;

                        public static void Buy(Hero hero, int price) => hero.Spend(price);
                    }

                    class Hero(string name, int gold)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; private set; } = gold;

                        public void Spend(int amount) => Gold -= amount;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The duel",
                Prompt = """
                    Write a class `Fighter` with a primary constructor (a name, a health and a power), read-only `Name` and `Power`, a `Health` with a private set, and a method `TakeHit(int amount)` that stops at 0. Write a static class `Duel` with two methods:

                    - `public static void Exchange(Fighter attacker, Fighter defender)`: the attacker hits the defender for its power, and it prints the line, as below.
                    - `public static Fighter Fight(Fighter first, Fighter second)`: the first fighter attacks, then they take turns until the defender is down, and it returns the winner.

                    Ayla has 30 health and 9 power; the wolf has 26 health and 7 power. Make them fight, keep the winner in a variable, and print the winner's line and whether the winner is the same object as ayla:

                    ```text
                    Ayla hits Wolf for 9. Wolf has 17 health.
                    Wolf hits Ayla for 7. Ayla has 23 health.
                    Ayla hits Wolf for 9. Wolf has 8 health.
                    Wolf hits Ayla for 7. Ayla has 16 health.
                    Ayla hits Wolf for 9. Wolf has 0 health.
                    Ayla wins with 16 health.
                    Same object as ayla: True
                    ```
                    """,
                ExpectedOutput = "Ayla hits Wolf for 9. Wolf has 17 health.\nWolf hits Ayla for 7. Ayla has 23 health.\nAyla hits Wolf for 9. Wolf has 8 health.\nWolf hits Ayla for 7. Ayla has 16 health.\nAyla hits Wolf for 9. Wolf has 0 health.\nAyla wins with 16 health.\nSame object as ayla: True",
                MustContain = ["public static Fighter Fight(Fighter first, Fighter second)", "public static void Exchange(Fighter attacker, Fighter defender)", "winner == ayla"],
                MustNotContain = ["True", "Ayla wins"],
                Hint = "Inside Fight, keep two local variables, attacker and defender. Loop: Exchange, return the attacker if the defender is down, otherwise swap them with (attacker, defender) = (defender, attacker);.",
                Solution = """
                    var ayla = new Fighter("Ayla", 30, 9);
                    var wolf = new Fighter("Wolf", 26, 7);

                    var winner = Duel.Fight(ayla, wolf);
                    Console.WriteLine($"{winner.Name} wins with {winner.Health} health.");
                    Console.WriteLine($"Same object as ayla: {winner == ayla}");

                    static class Duel
                    {
                        public static void Exchange(Fighter attacker, Fighter defender)
                        {
                            defender.TakeHit(attacker.Power);
                            Console.WriteLine($"{attacker.Name} hits {defender.Name} for {attacker.Power}. {defender.Name} has {defender.Health} health.");
                        }

                        public static Fighter Fight(Fighter first, Fighter second)
                        {
                            var attacker = first;
                            var defender = second;
                            while (true)
                            {
                                Exchange(attacker, defender);
                                if (defender.Health == 0)
                                {
                                    return attacker;
                                }

                                (attacker, defender) = (defender, attacker);
                            }
                        }
                    }

                    class Fighter(string name, int health, int power)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;
                        public int Power { get; } = power;

                        public void TakeHit(int amount) => Health = Math.Max(0, Health - amount);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.3.d1",
                Prompt = """
                    NeedsHelp should only ask a question: would one more hit of 30 leave the hero under 25 health? It shouldn't hurt her, but Ayla ends on 20 health. Fix it so it prints:

                    ```text
                    Ayla needs a healer.
                    Ayla: 50 health
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla", 50);

                    if (Medic.NeedsHelp(ayla))
                    {
                        Console.WriteLine($"{ayla.Name} needs a healer.");
                    }
                    else
                    {
                        Console.WriteLine($"{ayla.Name} is fine.");
                    }

                    Console.WriteLine($"{ayla.Name}: {ayla.Health} health");

                    static class Medic
                    {
                        public static bool NeedsHelp(Hero hero)
                        {
                            hero.TakeDamage(30);
                            return hero.Health < 25;
                        }
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
                ExpectedOutput = "Ayla needs a healer.\nAyla: 50 health",
                Hint = "TakeDamage is a side effect: it changes the real hero. Work out the health after a hit as a number instead, without changing her.",
                Solution = """
                    var ayla = new Hero("Ayla", 50);

                    if (Medic.NeedsHelp(ayla))
                    {
                        Console.WriteLine($"{ayla.Name} needs a healer.");
                    }
                    else
                    {
                        Console.WriteLine($"{ayla.Name} is fine.");
                    }

                    Console.WriteLine($"{ayla.Name}: {ayla.Health} health");

                    static class Medic
                    {
                        public static bool NeedsHelp(Hero hero) => hero.Health - 30 < 25;
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeDamage(int amount) => Health -= amount;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "When you pass an object to a method, what does the parameter get?",
                null,
                ["A copy of the reference, so it points at the same object", "A copy of the whole object", "The caller's variable itself", "Only the object's public properties"],
                0,
                "Arguments are copied into parameters. For an object, what's copied is the reference, so the method works on the caller's object."),
            new QuizQuestion(
                "What is a side effect?",
                null,
                ["A change a method makes outside itself, such as to an object it was given", "A value a method returns", "A mistake the compiler warns about", "A method that calls itself"],
                0,
                "Healing a hero you were handed is a side effect. It's often the point of the method, as long as the name makes it no surprise."),
            new QuizQuestion(
                "What does this print?",
                "var ayla = new Hero(\"Ayla\", 40);\nReset(ayla);\nConsole.WriteLine(ayla.Health);\n\nvoid Reset(Hero hero)\n{\n    hero = new Hero(\"Ayla\", 100);\n}",
                ["40", "100", "0", "140"],
                0,
                "Reset only points its own parameter at a new hero. The caller's ayla still points at the original, with 40 health."),
            new QuizQuestion(
                "Healer.Heal has the header Heal(Hero patient, int amount). Why is Healer.Heal(25, ayla); error CS1503?",
                null,
                ["The arguments are in the wrong order, so 25 can't be a Hero", "Heal can't take an object", "ayla must be passed with ref", "25 is too big"],
                0,
                "Arguments go to parameters in order. The first parameter is a Hero, and an int can't become one."),
            new QuizQuestion(
                "Which method should have no side effects at all?",
                null,
                ["CanAfford(Hero hero, int price), which answers a question", "Buy(Hero hero, int price)", "Heal(Hero patient, int amount)", "TakeDamage(int amount)"],
                0,
                "A method that answers a question should only read and answer. The others exist to change something, and their names say so."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.3.c1", "What does a parameter of a class type receive?", "A copy of the caller's reference, so the method and the caller point at the same object."),
            new RecapCard("2.5.3.c2", "What is a side effect?", "A change a method makes outside itself, such as changing an object it was given."),
            new RecapCard("2.5.3.c3", "Can a method re-point the caller's variable by assigning to its parameter?", "No. That only re-points the parameter. Only ref passes the caller's variable itself."),
            new RecapCard("2.5.3.c4", "What should a method that answers a question avoid?", "Side effects. It should read the object, answer, and leave the object as it found it."),
        ],
    };

    private static LessonContent NullNoObjectAtAll() => new()
    {
        LessonId = "2.5.4",
        Concept = """
            Sometimes a variable should point at no object at all. The wolf you were fighting has run off, and there's no target. Nobody has joined your party yet, so there's no companion. C# has a value for exactly that: **null**.

            A variable that holds null holds a **null reference**: a reference to no object. You've met null twice already: ReadLine gives it back when there's no input left (lesson 1.3.1), and the elements of a new string array start as null (lesson 1.8.2). Variables of your own classes can hold it too.

            Think of a cloakroom ticket with no number on it. You can hold it, and you can look at it and see that it's blank, but there's no coat to collect with it.

            **No target:**

            ```
            var target = new Foe("Grey wolf", 30);
            Console.WriteLine($"Target: {target.Name}");

            target = null;
            if (target is null)
            {
                Console.WriteLine("The wolf has fled. No target.");
            }

            class Foe(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; } = health;
            }
            ```

            ```text
            Target: Grey wolf
            The wolf has fled. No target.
            ```

            **Piece by piece:**

            - `null` is a keyword that means no object.
            - `target = null;` points target at nothing. The wolf object is still in memory for now, but nothing refers to it.
            - `target is null` is true when target points at no object. It uses the is patterns from lesson 1.12.3, and `target is not null` asks the opposite. `target == null` and `target != null` work too; is null reads more like English, and many C# programmers prefer it.

            **Using null crashes.** `target.Name` means "follow the reference to the object, and read its Name". With null, there's no object to follow it to, so the program stops with a NullReferenceException: Object reference not set to an instance of an object. It's one of the most common crashes in C# programs, and the rest of this unit is about avoiding it. The first habit: check before you use.

            **A fallback with ??.** The `??` operator from lesson 1.3.1 works for objects too. `target ?? new Foe("Training dummy", 99)` gives target if it isn't null, and a new dummy if it is.

            **Where null comes from:**

            - You write it, as in `target = null;`.
            - A field or property of a class type with no starting value starts as null: it's their default value, from lesson 2.1.4.
            - Each element of a new array of a class type starts as null.
            - Some methods give it back, such as ReadLine.

            **Only references can be null.** int, double, bool, char and enum variables always hold a value. `int bonus = null;` is error **CS0037**, Cannot convert null to 'int' because it is a non-nullable value type. The next lesson shows how to let a number be missing.

            **Why var.** This lesson declares every variable that might hold null with var. If you write the type instead, as in `Foe target = null;`, Sharpen underlines the line with a warning: it expects a variable written as plain Foe always to point at a foe. Lesson 2.5.6 shows how to write a type that means "a foe, or null", and why var doesn't get the warning.

            **The rules:**

            1. null means no object.
            2. Any variable of a class type can hold null.
            3. Using a member through null stops the program with a NullReferenceException.
            4. So check first, with `is null` or `is not null`, wherever a variable might hold null.
            5. int, double, bool, char and enums can't be null.

            **Common mistakes:**

            - Using a variable without checking it, and crashing with a NullReferenceException.
            - `int bonus = null;`: **CS0037**. A plain int always holds a number.
            - `var target = null;`: **CS0815**, Cannot assign <null> to an implicitly-typed variable. var copies the type of the value, and null has no type to copy. Start with a real object, or wait for lesson 2.5.6.
            - Mixing up null and empty text. `""` is a real string with nothing in it; null is no string at all.
            """,
        UnderTheHood = """
            A reference is the address of an object, and null is a reference that holds no address: in memory, it's all zeros. Checking whether a variable is null is one quick comparison, so don't worry about checking too often.

            When code tries to follow a null reference, the runtime stops it before it can read memory that isn't an object, and throws a NullReferenceException instead. Older languages without that check could read whatever happened to be there and carry on with nonsense, which is far worse than a crash.

            null has no type of its own. It can go into a variable of any class type, which is why `var target = null;` gives var nothing to copy. With a value beside it, as in `wantsCompany ? new Companion("Bram") : null`, C# finds the type from the other side, Companion.

            null also prints as nothing. `$"Target: {target}"` with a null target shows `Target: ` and stops, which is why the string fields of lesson 2.1.4, left at their default value, printed as blank space. A blank where a name should be is often the first sign that something is null that shouldn't be.

            Lesson 2.5.6 shows the compiler's side of this. It follows your code, notices where a variable might be null, and warns you before the program ever runs.
            """,
        Examples =
        [
            new WorkedExample(
                "No target",
                """
                var target = new Foe("Grey wolf", 30);
                Console.WriteLine($"Target: {target.Name}");

                target = null;
                if (target is null)
                {
                    Console.WriteLine("The wolf has fled. No target.");
                }

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                """
                This prints `Target: Grey wolf` and then `The wolf has fled. No target.`.

                target starts by pointing at a wolf, so reading its Name is safe. Then `target = null;` points it at nothing, and `target is null` is true, so the message prints.

                **Try this:** add `Console.WriteLine(target.Name);` as the last line. Sharpen underlines it with a warning, and running it stops with a NullReferenceException. Then take the line out again.
                """),
            new WorkedExample(
                "Check before you strike",
                """
                var target = new Foe("Boar", 45);
                target.TakeHit(20);
                Console.WriteLine($"{target.Name}: {target.Health} health");

                Console.WriteLine("The boar crashes away into the trees.");
                target = null;

                if (target is not null)
                {
                    target.TakeHit(20);
                }
                else
                {
                    Console.WriteLine("You lower your bow. There's nothing to shoot at.");
                }

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeHit(int damage) => Health -= damage;
                }
                """,
                """
                This prints `Boar: 25 health`, then `The boar crashes away into the trees.` and `You lower your bow. There's nothing to shoot at.`.

                While target points at the boar, hitting it is safe. Once it's null, the if checks before using it, and the else does something sensible instead. The check is what keeps this program from crashing.

                **Try this:** delete `target = null;`. Now target still points at the boar, so the second hit lands silently, and the else never runs.
                """),
            new WorkedExample(
                "A fallback with ??",
                """
                bool wolvesNearby = false;
                var target = wolvesNearby ? new Foe("Wolf", 30) : null;

                var opponent = target ?? new Foe("Training dummy", 99);
                Console.WriteLine($"You face the {opponent.Name}.");

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                """
                This prints `You face the Training dummy.`.

                The conditional operator gives target a wolf only if there are wolves nearby; otherwise it gives null. C# works out target's type, Foe, from the side that isn't null.

                `target ?? new Foe("Training dummy", 99)` gives target when it isn't null. Here it is null, so `??` gives the right side, and a dummy is made. opponent is never null, so using its Name is safe.

                **Try this:** set wolvesNearby to true. Now `You face the Wolf.`, and the dummy is never made: `??` only runs its right side when it needs to.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var target = new Foe("Rat", 8);
                target = null;
                Console.WriteLine(target is null);

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                "What does this print?",
                ["True", "False", "Rat", "Error CS0815: target can't be null"],
                0,
                "target = null; points target at no object, so target is null is true."),
            new PredictQuestion(
                """
                var target = new Foe("Rat", 8);
                target = null;
                Console.WriteLine(target.Name);

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                "What happens when you run this?",
                ["It stops with a NullReferenceException", "It prints Rat", "It prints an empty line", "It prints null"],
                0,
                "target.Name follows target's reference to an object, and there isn't one. The rat isn't remembered anywhere: target simply points at nothing now."),
            new PredictQuestion(
                """
                bool trapped = true;
                var caught = trapped ? new Foe("Hare", 5) : null;
                var supper = caught ?? new Foe("Turnip", 0);
                Console.WriteLine(supper.Name);

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                "What does this print?",
                ["Hare", "Turnip", "Hare, then Turnip", "Nothing: caught is null"],
                0,
                "The trap worked, so caught points at the hare. ?? only uses its right side when the left is null, so supper is the hare."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.4.e1",
                Tier = ExerciseTier.Core,
                Title = "The wolf flees",
                Prompt = """
                    Write a class `Foe` with a primary constructor (a name and a health) and read-only `Name` and `Health`. Make `var target = new Foe("Grey wolf", 30);` and print its name. Then set target to null, and use `is null` to print the second line:

                    ```text
                    Target: Grey wolf
                    No target.
                    ```
                    """,
                ExpectedOutput = "Target: Grey wolf\nNo target.",
                MustContain = ["target = null;", "target is null"],
                MustNotContain = ["Target: Grey"],
                Hint = "Copy the shape of the first example: the null goes in with =, and the if asks target is null.",
                Solution = """
                    var target = new Foe("Grey wolf", 30);
                    Console.WriteLine($"Target: {target.Name}");

                    target = null;
                    if (target is null)
                    {
                        Console.WriteLine("No target.");
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e2",
                Tier = ExerciseTier.Core,
                Title = "Check before you strike",
                Prompt = """
                    Write a class `Foe` with a name, a `Health` with a private set and a method `TakeHit(int damage)`. Make a boar with 45 health, hit it for 20 and print its health. Then the boar runs off: set target to null. Use `is not null` so the second hit only lands if there's a target, and print the last line otherwise:

                    ```text
                    Boar: 25 health
                    There's nothing to hit.
                    ```
                    """,
                ExpectedOutput = "Boar: 25 health\nThere's nothing to hit.",
                MustContain = ["target = null;", "target is not null"],
                MustNotContain = ["25 health"],
                Hint = "An if with target is not null around the second hit, and an else that prints the message.",
                Solution = """
                    var target = new Foe("Boar", 45);
                    target.TakeHit(20);
                    Console.WriteLine($"{target.Name}: {target.Health} health");

                    target = null;
                    if (target is not null)
                    {
                        target.TakeHit(20);
                    }
                    else
                    {
                        Console.WriteLine("There's nothing to hit.");
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e3",
                Tier = ExerciseTier.Core,
                Title = "The empty cave",
                Prompt = """
                    This stops with a NullReferenceException: Object reference not set to an instance of an object. The cave is empty, so lurker is null, and the last line reads its Name. Check lurker first, so the program prints the first line below for an empty cave, or `A Bear lurks here.` when there is one:

                    ```text
                    You step into the cave.
                    The cave is empty.
                    ```
                    """,
                StarterCode = """
                    bool caveIsEmpty = true;
                    var lurker = caveIsEmpty ? null : new Foe("Bear", 80);

                    Console.WriteLine("You step into the cave.");
                    Console.WriteLine($"A {lurker.Name} lurks here.");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
                ExpectedOutput = "You step into the cave.\nThe cave is empty.",
                MustContain = ["lurker is null", "lurks here."],
                Hint = "Wrap the last line in an if/else: when lurker is null, print that the cave is empty; otherwise, print the lurker's line.",
                Solution = """
                    bool caveIsEmpty = true;
                    var lurker = caveIsEmpty ? null : new Foe("Bear", 80);

                    Console.WriteLine("You step into the cave.");
                    if (lurker is null)
                    {
                        Console.WriteLine("The cave is empty.");
                    }
                    else
                    {
                        Console.WriteLine($"A {lurker.Name} lurks here.");
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e4",
                Tier = ExerciseTier.Core,
                Title = "Hire a sellsword",
                Prompt = """
                    Write a class `Companion` with a primary constructor that takes a name, and a read-only `Name`. Your friend isn't in town: make `bool friendInTown = false;` and `var friend = friendInTown ? new Companion("Bram") : null;`. Then use `??` to make `partner` either your friend or, if there's no friend, a new companion called `a hired sellsword`:

                    ```text
                    You travel with a hired sellsword.
                    ```
                    """,
                ExpectedOutput = "You travel with a hired sellsword.",
                MustContain = ["friend ?? new Companion(", "partner.Name"],
                MustNotContain = ["with a hired"],
                Hint = "var partner = friend ?? new Companion(\"a hired sellsword\");. partner is never null, so reading partner.Name is safe.",
                Solution = """
                    bool friendInTown = false;
                    var friend = friendInTown ? new Companion("Bram") : null;

                    var partner = friend ?? new Companion("a hired sellsword");
                    Console.WriteLine($"You travel with {partner.Name}.");

                    class Companion(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the chase",
                Prompt = """
                    Without looking back, write a class `Foe` with a name, and a program that chases a hare for three rounds. In a for loop from 1 to 3, print one line for each round: if target is null, there's nothing to chase; otherwise you chase it. At the end of round 2 the hare escapes, so set target to null:

                    ```text
                    Round 1: you chase the Hare.
                    Round 2: you chase the Hare.
                    Round 3: nothing to chase.
                    ```
                    """,
                ExpectedOutput = "Round 1: you chase the Hare.\nRound 2: you chase the Hare.\nRound 3: nothing to chase.",
                MustContain = ["target = null;", "is null"],
                MustNotContain = ["Round 1", "Round 3"],
                Hint = "Start with var target = new Foe(\"Hare\", 12); before the loop. Inside: an if/else on target is null, then if (round == 2) { target = null; }.",
                Solution = """
                    var target = new Foe("Hare", 12);

                    for (int round = 1; round <= 3; round++)
                    {
                        if (target is null)
                        {
                            Console.WriteLine($"Round {round}: nothing to chase.");
                        }
                        else
                        {
                            Console.WriteLine($"Round {round}: you chase the {target.Name}.");
                        }

                        if (round == 2)
                        {
                            target = null;
                        }
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "No bonus is a bonus of 0",
                Prompt = """
                    This program won't run. Sharpen reports **CS0037**, Cannot convert null to 'int' because it is a non-nullable value type. An int always holds a number, so it can't be null. Here, having no bonus means a bonus of 0. Fix it so it prints:

                    ```text
                    Damage: 10
                    ```
                    """,
                StarterCode = """
                    int bonus = null;
                    int damage = 10 + bonus;
                    Console.WriteLine($"Damage: {damage}");
                    """,
                ExpectedOutput = "Damage: 10",
                MustContain = ["int bonus = 0;"],
                Hint = "Only references can be null. Give the int a real number. The next lesson shows a type for a number that might be missing.",
                Solution = """
                    int bonus = 0;
                    int damage = 10 + bonus;
                    Console.WriteLine($"Damage: {damage}");
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The belt of pouches",
                Prompt = """
                    A belt has four pouches. Make `string[] belt = new string[4];` and put `potion` in the first pouch and `rope` in the third. Then loop over the pouches, printing each one, or `(empty)` for a pouch that's still null:

                    ```text
                    Pouch 1: potion
                    Pouch 2: (empty)
                    Pouch 3: rope
                    Pouch 4: (empty)
                    ```
                    """,
                ExpectedOutput = "Pouch 1: potion\nPouch 2: (empty)\nPouch 3: rope\nPouch 4: (empty)",
                MustContain = ["new string[4]", "is null"],
                MustNotContain = ["Pouch 2"],
                Hint = "The elements of a new string array start as null (lesson 1.8.2). In a for loop, print i + 1 and either the element or (empty), with an if on belt[i] is null.",
                Solution = """
                    string[] belt = new string[4];
                    belt[0] = "potion";
                    belt[2] = "rope";

                    for (int i = 0; i < belt.Length; i++)
                    {
                        if (belt[i] is null)
                        {
                            Console.WriteLine($"Pouch {i + 1}: (empty)");
                        }
                        else
                        {
                            Console.WriteLine($"Pouch {i + 1}: {belt[i]}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The hunt",
                Prompt = """
                    Write a class `Foe` with a primary constructor (a name and a health), a read-only `Name`, a `Health` with a private set, and a method `TakeHit(int damage)` that stops at 0.

                    You have 5 arrows, and each one hits for 15. Your target is a stag with 40 health. For each arrow: if there's no target, print that you keep the arrow, and count it. Otherwise hit the target and print its health, and if that brings it to 0, print that it falls and set target to null. At the end, print how many arrows you kept:

                    ```text
                    Arrow 1 hits the Stag. Stag: 25 health
                    Arrow 2 hits the Stag. Stag: 10 health
                    Arrow 3 hits the Stag. Stag: 0 health
                    The Stag falls.
                    Arrow 4: no target. You keep it.
                    Arrow 5: no target. You keep it.
                    Arrows kept: 2
                    ```
                    """,
                ExpectedOutput = "Arrow 1 hits the Stag. Stag: 25 health\nArrow 2 hits the Stag. Stag: 10 health\nArrow 3 hits the Stag. Stag: 0 health\nThe Stag falls.\nArrow 4: no target. You keep it.\nArrow 5: no target. You keep it.\nArrows kept: 2",
                MustContain = ["target = null;", "target is null", "Math.Max"],
                MustNotContain = ["Arrows kept: 2", "Arrow 4"],
                Hint = "Start each trip round the loop with a guard: if target is null, print, count and continue. Below that, target can't be null.",
                Solution = """
                    var target = new Foe("Stag", 40);
                    int kept = 0;

                    for (int arrow = 1; arrow <= 5; arrow++)
                    {
                        if (target is null)
                        {
                            Console.WriteLine($"Arrow {arrow}: no target. You keep it.");
                            kept++;
                            continue;
                        }

                        target.TakeHit(15);
                        Console.WriteLine($"Arrow {arrow} hits the {target.Name}. {target.Name}: {target.Health} health");
                        if (target.Health == 0)
                        {
                            Console.WriteLine($"The {target.Name} falls.");
                            target = null;
                        }
                    }

                    Console.WriteLine($"Arrows kept: {kept}");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.4.d1",
                Prompt = "You haven't bought a horse yet, so this should print `You walk to the next town.`. Instead it stops with a NullReferenceException: Object reference not set to an instance of an object. Fix it, so a hero with a horse rides it, and a hero without one walks.",
                BrokenCode = """
                    bool horseBought = false;
                    var horse = horseBought ? new Mount("Bramble") : null;

                    Console.WriteLine($"You ride {horse.Name} to the next town.");

                    class Mount(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "You walk to the next town.",
                Hint = "horse is null when no horse was bought. Check it with is null before reading its Name.",
                Solution = """
                    bool horseBought = false;
                    var horse = horseBought ? new Mount("Bramble") : null;

                    if (horse is null)
                    {
                        Console.WriteLine("You walk to the next town.");
                    }
                    else
                    {
                        Console.WriteLine($"You ride {horse.Name} to the next town.");
                    }

                    class Mount(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.4.d2",
                Prompt = "The bat has flown off, so this should print `Nothing to hit.`. It stops with a NullReferenceException instead, and Sharpen had already underlined `target.TakeHit(5)` with a warning. Find the mistake in the check.",
                BrokenCode = """
                    var target = new Foe("Bat", 10);
                    target = null;

                    if (target is null)
                    {
                        target.TakeHit(5);
                        Console.WriteLine($"{target.Name}: {target.Health} health");
                    }
                    else
                    {
                        Console.WriteLine("Nothing to hit.");
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
                ExpectedOutput = "Nothing to hit.",
                Hint = "Read the if aloud: if target is null, hit it. The hit belongs on the other side of the check.",
                Solution = """
                    var target = new Foe("Bat", 10);
                    target = null;

                    if (target is not null)
                    {
                        target.TakeHit(5);
                        Console.WriteLine($"{target.Name}: {target.Health} health");
                    }
                    else
                    {
                        Console.WriteLine("Nothing to hit.");
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a null reference?",
                null,
                ["A reference to no object", "A reference to an object with no properties", "An empty string", "A reference to the number 0"],
                0,
                "null means no object at all. A variable holding it points nowhere."),
            new QuizQuestion(
                "What happens when code uses a member, such as .Name, through a variable that holds null?",
                null,
                ["The program stops with a NullReferenceException", "It gives an empty string", "It gives null", "It makes a new object"],
                0,
                "There's no object to follow the reference to, so the runtime stops the program."),
            new QuizQuestion(
                "Why is this error CS0037?",
                "int bonus = null;",
                ["int always holds a number, so it can't hold null", "bonus needs a starting value of 0 first", "null must be in quotes", "Only var can hold null"],
                0,
                "Only references can be null. int, double, bool, char and enums always hold a value. Lesson 2.5.5 shows int?."),
            new QuizQuestion(
                "Why is this error CS0815?",
                "var target = null;",
                ["var copies the type of the value, and null has no type", "target is a keyword", "null can only be used in an if", "var can't hold objects"],
                0,
                "var needs a value to take its type from. Start with a real object, or say what type the variable is."),
            new QuizQuestion(
                "What does target ?? new Foe(\"Dummy\", 99) give?",
                null,
                ["target if it isn't null, otherwise a new dummy", "Always a new dummy", "Always target", "true or false"],
                0,
                "?? gives its left side unless that's null, and only then works out its right side."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.4.c1", "What does null mean in a variable of a class type?", "The variable points at no object at all: it holds a null reference."),
            new RecapCard("2.5.4.c2", "What happens if you use a member through null?", "The program stops with a NullReferenceException: Object reference not set to an instance of an object."),
            new RecapCard("2.5.4.c3", "How do you check whether target points at an object?", "target is not null (or target != null). target is null asks the opposite."),
            new RecapCard("2.5.4.c4", "Which types can't hold null?", "int, double, bool, char and enums: they always hold a value. Only references can be null."),
        ],
    };

    private static LessonContent NullableValueTypes() => new()
    {
        LessonId = "2.5.5",
        Concept = """
            An int always holds a number. Usually that's what you want, but some numbers can be missing. A quest might have no time limit. A trial has no best time until someone finishes it. A trader might make no offer at all.

            The old trick is a stand-in number, such as 0 or -1, that means "none". That's a **sentinel value**, and it's a bug waiting to happen: 0 might be a real answer, and sooner or later some code forgets the rule and adds the -1 to a total.

            C# has a better way. Write `?` after a value type, as in `int?`, and the variable can hold any int, or null. That's a **nullable value type**. It works for every type that can't normally be null: `int?`, `double?`, `bool?`, `char?`, `DateTime?` and your own enums, such as `Element?`.

            Think of a form with a box for "best time". Before the first run, the box is empty. That's different from writing 0 in it, which would claim a run took no time at all.

            **A best time that starts empty:**

            ```
            int? bestTime = null;
            Show(bestTime);

            bestTime = 412;
            Show(bestTime);

            void Show(int? time)
            {
                if (time.HasValue)
                {
                    Console.WriteLine($"Best time: {time.Value} seconds");
                }
                else
                {
                    Console.WriteLine("No best time yet.");
                }
            }
            ```

            ```text
            No best time yet.
            Best time: 412 seconds
            ```

            **Piece by piece:**

            - `int? bestTime = null;` declares a nullable int with no value yet. A plain int would be error CS0037, as in the last lesson.
            - `bestTime = 412;` puts a number in. Any int can go into an int?.
            - `HasValue` is true when there's a number, and false for null. `time is null` and `time is not null` work too.
            - `Value` is the number itself. Read it only after checking: when there's no number, reading Value stops the program with an InvalidOperationException, Nullable object must have a value.

            **Getting a plain int back.** An int? can't go straight into an int, because there might be nothing to put there. Say what to do when it's null:

            - `bestTime ?? 0` gives the number, or 0 if there isn't one.
            - `bestTime.GetValueOrDefault()` does the same, giving the type's default value, 0, for null.
            - `bestTime.Value`, after a check that there is one.

            **Sums and comparisons.** Adding to null gives null: `bonus + 10` is null if bonus is. Comparing null with a number gives false, so if bonus is null, `bonus > 5` and `bonus <= 5` are both false, and so is `bonus == 5`. Only `bonus != 5` is true. So check for null before you compare.

            **The rules:**

            1. Put `?` after a value type to let it also hold null.
            2. Check with HasValue, or is null, before reading Value.
            3. Turn it back into a plain value with `??`, GetValueOrDefault or a checked Value.
            4. A value goes into a nullable freely; a nullable goes into a plain type only once you've said what to do about null.
            5. Use it only when "no value" is a real answer. A purse with 0 gold has a value: 0.

            **Common mistakes:**

            - `int best = bestTime;`: **CS0266**, Cannot implicitly convert type 'int?' to 'int'. An explicit conversion exists (are you missing a cast?). Use `??`, or check and read Value.
            - Reading Value without a check: Sharpen warns with **CS8629**, Nullable value type may be null, and if it is null, the program stops with the InvalidOperationException.
            - Comparing without checking, as in `if (run < best)` while best is still null. It's always false, so the first run never becomes the best.
            """,
        UnderTheHood = """
            `int?` is a short name for `Nullable<int>`. It isn't a reference: nothing points anywhere. It's a small value made of two parts, a bool that says whether there's a number, and the int itself. HasValue reads the bool. null for an int? just means that bool is false. So an int? is copied like an int, and a copy is a whole separate value.

            That's why the lesson's word is nullable value type: it's still a value, with room for "nothing" added. Lesson 2.5.6 does the same job for references, in a different way.

            When you add two nullable ints, the compiler writes the check for you: if either has no value, the answer is null; otherwise it adds the two numbers. That's called lifting an operator, and it's why `bonus + 10` gives an int?, not an int. Comparisons such as < and > are lifted too, but they give a plain bool: false whenever either side is null.

            GetValueOrDefault never throws. When there's no value, it hands back whatever int is stored inside, which is always 0 then. Value checks the bool first, and throws when it's false. And `$"{bonus}"` with a null bonus prints nothing at all, just like a null reference.
            """,
        Words =
        [
            new GlossaryWord("sentinel value", "A stand-in value, such as 0 or -1, used to mean \"none\". Easy to mistake for a real value."),
        ],
        Examples =
        [
            new WorkedExample(
                "A best time that starts empty",
                """
                int? bestTime = null;
                Show(bestTime);

                bestTime = 412;
                Show(bestTime);

                void Show(int? time)
                {
                    if (time.HasValue)
                    {
                        Console.WriteLine($"Best time: {time.Value} seconds");
                    }
                    else
                    {
                        Console.WriteLine("No best time yet.");
                    }
                }
                """,
                """
                This prints `No best time yet.` and then `Best time: 412 seconds`.

                The first call passes null, so HasValue is false and the else runs. After `bestTime = 412;`, HasValue is true, and Value is 412.

                Show's parameter is an int? too, so it can be handed either a number or null. Inside the if, reading Value is safe, because HasValue was just checked.

                **Try this:** add `Show(0);` at the end. It prints `Best time: 0 seconds`: 0 is a real value, quite different from null.
                """),
            new WorkedExample(
                "A quest with or without a time limit",
                """
                var bell = new Quest { Title = "The drowned bell", TimeLimit = 30 };
                var wolves = new Quest { Title = "Wolves at the mill" };

                bell.Describe();
                wolves.Describe();

                class Quest
                {
                    public required string Title { get; init; }
                    public int? TimeLimit { get; init; }

                    public void Describe()
                    {
                        string limit = TimeLimit is null ? "no time limit" : $"{TimeLimit} minutes";
                        Console.WriteLine($"{Title}: {limit}");
                    }
                }
                """,
                """
                This prints `The drowned bell: 30 minutes` and then `Wolves at the mill: no time limit`.

                TimeLimit is an int? property with no starting value, so it starts as null, its default value. The wolves quest never sets it, so it stays null. Title is required (lesson 2.4.6), because every quest needs one; a time limit is optional, so it isn't.

                Describe checks for null with the conditional operator. Putting TimeLimit inside `{ }` prints the number.

                **Try this:** give the wolves quest `TimeLimit = 0`. Now it says `0 minutes`, which is a very different quest from one with no limit.
                """),
            new WorkedExample(
                "Sums and comparisons with null",
                """
                int? bonus = null;
                int? total = 10 + bonus;

                Console.WriteLine($"total is null: {total is null}");
                Console.WriteLine($"bonus > 5: {bonus > 5}");
                Console.WriteLine($"bonus <= 5: {bonus <= 5}");
                Console.WriteLine($"Damage: {10 + (bonus ?? 0)}");
                """,
                """
                This prints:

                ```text
                total is null: True
                bonus > 5: False
                bonus <= 5: False
                Damage: 10
                ```

                Adding 10 to nothing gives nothing, so total is null. Both comparisons are false, even though one of them is the opposite of the other: there's no number to compare. The last line says what no bonus means, 0, with `??`, and gets a real answer.

                **Try this:** change bonus to 8. total becomes 18, the first comparison True, the second False, and the damage 18.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int? arrows = null;
                Console.WriteLine(arrows ?? 0);
                """,
                "What does this print?",
                ["0", "null", "An empty line", "Error CS0037: arrows can't be null"],
                0,
                "arrows is null, so ?? gives its right side, 0. The ? after int is what lets arrows hold null."),
            new PredictQuestion(
                """
                int? level = null;
                Console.WriteLine(level > 3);
                Console.WriteLine(level <= 3);
                """,
                "What does this print?",
                ["False, then False", "False, then True", "True, then False", "It stops with an InvalidOperationException"],
                0,
                "Any comparison with null is false, because there's no number to compare. That's why you check for null first."),
            new PredictQuestion(
                """
                int? offer = null;
                int gold = offer.Value;
                Console.WriteLine(gold);
                """,
                "What happens when you run this?",
                ["It stops with an InvalidOperationException: Nullable object must have a value", "It prints 0", "It prints nothing", "Error CS0266"],
                0,
                "Value only works when there is a value. Sharpen warns with CS8629 first; ?? 0 or a HasValue check would be safe."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.5.e1",
                Tier = ExerciseTier.Core,
                Title = "No best time yet",
                Prompt = """
                    Write a method `Show(int? time)` at the bottom of the program that prints the best time, or `No best time yet.` when there isn't one, checking with `HasValue`. Make `int? bestTime = null;` and show it, then set it to 389 and show it again:

                    ```text
                    No best time yet.
                    Best time: 389 seconds
                    ```
                    """,
                ExpectedOutput = "No best time yet.\nBest time: 389 seconds",
                MustContain = ["int? bestTime = null;", ".HasValue", "void Show(int? time)"],
                MustNotContain = ["389 seconds"],
                Hint = "Copy the shape of the first example. Inside the if, read the number with time.Value.",
                Solution = """
                    int? bestTime = null;
                    Show(bestTime);

                    bestTime = 389;
                    Show(bestTime);

                    void Show(int? time)
                    {
                        if (time.HasValue)
                        {
                            Console.WriteLine($"Best time: {time.Value} seconds");
                        }
                        else
                        {
                            Console.WriteLine("No best time yet.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e2",
                Tier = ExerciseTier.Core,
                Title = "A bonus that might not be there",
                Prompt = """
                    Make `int? bonus = null;` and print the damage of a 12-damage hit plus the bonus, using `?? 0` for no bonus. Then set the bonus to 5 and print it again:

                    ```text
                    Damage: 12
                    Damage: 17
                    ```
                    """,
                ExpectedOutput = "Damage: 12\nDamage: 17",
                MustContain = ["int? bonus = null;", "bonus ?? 0"],
                MustNotContain = ["Damage: 1"],
                Hint = "Put brackets round the ??, so it's worked out before the +: 12 + (bonus ?? 0).",
                Solution = """
                    int? bonus = null;
                    Console.WriteLine($"Damage: {12 + (bonus ?? 0)}");

                    bonus = 5;
                    Console.WriteLine($"Damage: {12 + (bonus ?? 0)}");
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e3",
                Tier = ExerciseTier.Core,
                Title = "The record to beat",
                Prompt = """
                    This won't run. Sharpen reports **CS0266**, Cannot implicitly convert type 'int?' to 'int'. An explicit conversion exists (are you missing a cast?). fastest might be null, so it can't go straight into an int. Use an if with `HasValue`, reading `fastest.Value` inside it, and print `No record yet. Any time wins.` when there's no record. It should print:

                    ```text
                    Beat 250 seconds to set a new record.
                    ```
                    """,
                StarterCode = """
                    int? fastest = 250;
                    int target = fastest;
                    Console.WriteLine($"Beat {target} seconds to set a new record.");
                    """,
                ExpectedOutput = "Beat 250 seconds to set a new record.",
                MustContain = ["fastest.HasValue", "fastest.Value", "No record yet. Any time wins."],
                Hint = "Inside if (fastest.HasValue), fastest.Value is a plain int you can print. The else prints the other message.",
                Solution = """
                    int? fastest = 250;
                    if (fastest.HasValue)
                    {
                        Console.WriteLine($"Beat {fastest.Value} seconds to set a new record.");
                    }
                    else
                    {
                        Console.WriteLine("No record yet. Any time wins.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Time limits on the board",
                Prompt = """
                    Write a class `Quest` with a required `string Title { get; init; }` and an optional `int? TimeLimit { get; init; }`, and a method `Describe` that prints the title and either the limit in minutes or `no time limit`. Make two quests with object initializers, one with a 45-minute limit and one without:

                    ```text
                    The burning barn: 45 minutes
                    Lost in the reeds: no time limit
                    ```
                    """,
                ExpectedOutput = "The burning barn: 45 minutes\nLost in the reeds: no time limit",
                MustContain = ["public int? TimeLimit { get; init; }", "TimeLimit = 45"],
                MustNotContain = ["45 minutes"],
                Hint = "The second quest's initializer only sets Title, so its TimeLimit stays null. In Describe, check TimeLimit is null with the conditional operator.",
                Solution = """
                    var barn = new Quest { Title = "The burning barn", TimeLimit = 45 };
                    var reeds = new Quest { Title = "Lost in the reeds" };

                    barn.Describe();
                    reeds.Describe();

                    class Quest
                    {
                        public required string Title { get; init; }
                        public int? TimeLimit { get; init; }

                        public void Describe()
                        {
                            string limit = TimeLimit is null ? "no time limit" : $"{TimeLimit} minutes";
                            Console.WriteLine($"{Title}: {limit}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: a weakness, or none",
                Prompt = """
                    Without looking back, write an enum `Element` with `Fire`, `Frost` and `Storm`, and a method `ShowWeakness(Element? element)` at the bottom of the program that prints the weakness, or `none` when it's null. Make `Element? weakness = null;` and show it. Then set it to `Element.Frost` and show it again:

                    ```text
                    Weakness: none
                    Weakness: Frost
                    ```
                    """,
                ExpectedOutput = "Weakness: none\nWeakness: Frost",
                MustContain = ["Element? weakness = null;", "weakness = Element.Frost;", "void ShowWeakness(Element? element)"],
                MustNotContain = ["Weakness: Frost"],
                Hint = "An enum is a value type, so it needs ? to hold null. ShowWeakness checks element is null; otherwise {element} prints the enum's name.",
                Solution = """
                    Element? weakness = null;
                    ShowWeakness(weakness);

                    weakness = Element.Frost;
                    ShowWeakness(weakness);

                    void ShowWeakness(Element? element)
                    {
                        if (element is null)
                        {
                            Console.WriteLine("Weakness: none");
                        }
                        else
                        {
                            Console.WriteLine($"Weakness: {element}");
                        }
                    }

                    enum Element
                    {
                        Fire,
                        Frost,
                        Storm,
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "No offer from the trader",
                Prompt = """
                    The trader isn't buying today, so offer is null, and the program stops with an InvalidOperationException: Nullable object must have a value. Sharpen warned first, with **CS8629**, Nullable value type may be null. Check offer with `HasValue`, so the program prints:

                    ```text
                    The trader makes no offer.
                    ```

                    When there is an offer, it should still print what the 3 pelts earn.
                    """,
                StarterCode = """
                    int? offer = null;
                    int pelts = 3;

                    int earned = pelts * offer.Value;
                    Console.WriteLine($"You earn {earned} gold.");
                    """,
                ExpectedOutput = "The trader makes no offer.",
                MustContain = ["offer.HasValue", "pelts * offer.Value"],
                Hint = "Move the two lines that use Value inside if (offer.HasValue), and print the message in the else.",
                Solution = """
                    int? offer = null;
                    int pelts = 3;

                    if (offer.HasValue)
                    {
                        int earned = pelts * offer.Value;
                        Console.WriteLine($"You earn {earned} gold.");
                    }
                    else
                    {
                        Console.WriteLine("The trader makes no offer.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "The fastest finished run",
                Prompt = """
                    Three runs of the trial: `int?[] runs = [312, null, 287];`, where null means the run wasn't finished. Loop over the runs, printing each one. Keep the best (smallest) time in `int? best`, which starts as null, and skip runs that are null. Print the best at the end:

                    ```text
                    Run 1: 312 seconds
                    Run 2: did not finish
                    Run 3: 287 seconds
                    Best: 287 seconds
                    ```
                    """,
                ExpectedOutput = "Run 1: 312 seconds\nRun 2: did not finish\nRun 3: 287 seconds\nBest: 287 seconds",
                MustContain = ["int?[] runs = [312, null, 287];", "int? best = null;", "best is null ||"],
                MustNotContain = ["Best: 287"],
                Hint = "A run becomes the best when best is null or the run is smaller: if (best is null || run < best). Without the null check, run < best is always false at the start.",
                Solution = """
                    int?[] runs = [312, null, 287];
                    int? best = null;

                    for (int i = 0; i < runs.Length; i++)
                    {
                        int? run = runs[i];
                        if (run is null)
                        {
                            Console.WriteLine($"Run {i + 1}: did not finish");
                            continue;
                        }

                        Console.WriteLine($"Run {i + 1}: {run} seconds");
                        if (best is null || run < best)
                        {
                            best = run;
                        }
                    }

                    Console.WriteLine(best is null ? "No finished runs." : $"Best: {best} seconds");
                    """,
            },
            new Exercise
            {
                Id = "2.5.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The quest board",
                Prompt = """
                    Write a class `Quest` with a required `Title`, and two optional init properties: `int? MinLevel` and `int? TimeLimit`. Give it a method `Describe()` that returns the quest's line below, and a method `IsOpenTo(int level)` that's true when there's no minimum level, or the hero's level is at least the minimum.

                    Make the three quests, print each one's line, and count how many are open to a level 3 hero:

                    ```text
                    The drowned bell: level 5+, 30 minutes
                    Wolves at the mill: any level, no time limit
                    The lost ring: level 2+, no time limit
                    Quests open to a level 3 hero: 2
                    ```
                    """,
                ExpectedOutput = "The drowned bell: level 5+, 30 minutes\nWolves at the mill: any level, no time limit\nThe lost ring: level 2+, no time limit\nQuests open to a level 3 hero: 2",
                MustContain = ["public int? MinLevel { get; init; }", "public int? TimeLimit { get; init; }", "MinLevel is null ||"],
                MustNotContain = ["open to a level 3 hero: 2", "level 5+"],
                Hint = "MinLevel <= level is false when MinLevel is null, so IsOpenTo needs MinLevel is null || MinLevel <= level. Count with an if for each quest.",
                Solution = """
                    var bell = new Quest { Title = "The drowned bell", MinLevel = 5, TimeLimit = 30 };
                    var wolves = new Quest { Title = "Wolves at the mill" };
                    var ring = new Quest { Title = "The lost ring", MinLevel = 2 };

                    Console.WriteLine(bell.Describe());
                    Console.WriteLine(wolves.Describe());
                    Console.WriteLine(ring.Describe());

                    int open = 0;
                    if (bell.IsOpenTo(3))
                    {
                        open++;
                    }

                    if (wolves.IsOpenTo(3))
                    {
                        open++;
                    }

                    if (ring.IsOpenTo(3))
                    {
                        open++;
                    }

                    Console.WriteLine($"Quests open to a level 3 hero: {open}");

                    class Quest
                    {
                        public required string Title { get; init; }
                        public int? MinLevel { get; init; }
                        public int? TimeLimit { get; init; }

                        public bool IsOpenTo(int level) => MinLevel is null || MinLevel <= level;

                        public string Describe()
                        {
                            string levels = MinLevel is null ? "any level" : $"level {MinLevel}+";
                            string limit = TimeLimit is null ? "no time limit" : $"{TimeLimit} minutes";
                            return $"{Title}: {levels}, {limit}";
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.5.d1",
                Prompt = "This should print `Best: 280 seconds`, but it prints `Best: 0 seconds`. best uses 0 to mean \"no best time yet\", but 0 is also faster than any real run, so no run ever beats it. Make best an `int?` that starts as null, and fix the check.",
                BrokenCode = """
                    int[] runs = [300, 280, 310];
                    int best = 0;

                    foreach (int run in runs)
                    {
                        if (run < best)
                        {
                            best = run;
                        }
                    }

                    Console.WriteLine($"Best: {best} seconds");
                    """,
                ExpectedOutput = "Best: 280 seconds",
                Hint = "With int? best = null;, the first run must win because best is null: if (best is null || run < best).",
                Solution = """
                    int[] runs = [300, 280, 310];
                    int? best = null;

                    foreach (int run in runs)
                    {
                        if (best is null || run < best)
                        {
                            best = run;
                        }
                    }

                    Console.WriteLine($"Best: {best} seconds");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a nullable value type?",
                null,
                ["A value type with ? after it, such as int?, so it can also hold null", "Any variable that holds null", "A class with no properties", "An int that can be negative"],
                0,
                "int, double, bool, char and enums can't normally be null. Adding ? gives them room for null as well."),
            new QuizQuestion(
                "Why is this error CS0266?",
                "int? bestTime = 412;\nint best = bestTime;",
                ["bestTime might be null, and a plain int can't hold null", "412 is too big for an int", "bestTime must be read with ToString", "int? and int can't both be used in one program"],
                0,
                "An int? might hold nothing, so C# won't put it into an int until you say what to do about null: ??, GetValueOrDefault, or a checked Value."),
            new QuizQuestion(
                "bonus is an int? holding null. What is bonus + 10?",
                null,
                ["null", "10", "0", "It stops with an InvalidOperationException"],
                0,
                "Sums with null give null. Use (bonus ?? 0) + 10 to say what no bonus means."),
            new QuizQuestion(
                "Which gives 0 when the nullable int score is null, and never throws?",
                null,
                ["score.GetValueOrDefault()", "score.Value", "(int)score", "score.HasValue"],
                0,
                "GetValueOrDefault gives the type's default value, 0, for null. Value and the cast throw an InvalidOperationException when there's no value."),
            new QuizQuestion(
                "Why is a sentinel value such as -1 for \"no best time\" risky?",
                null,
                ["It can be mistaken for a real value, and used in sums and comparisons", "-1 is too small for an int", "It makes the program slower", "The compiler warns about every negative number"],
                0,
                "Nothing stops code from treating -1 as a time. With int?, \"no value\" can't be mixed up with a number."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.5.c1", "What is a nullable value type?", "A value type with ? after it, such as int?, so it can hold its usual values or null."),
            new RecapCard("2.5.5.c2", "How do you read an int? safely?", "Check HasValue (or is null) before reading Value, or use ?? or GetValueOrDefault for a fallback."),
            new RecapCard("2.5.5.c3", "What are bonus + 10 and bonus > 5 when bonus is null?", "bonus + 10 is null, and bonus > 5 is false. Comparing null with a number gives false, except with !=."),
            new RecapCard("2.5.5.c4", "When should a number be int? rather than int?", "When \"no value\" is a real answer, such as no time limit. If 0 is an honest value, use a plain int."),
        ],
    };

    private static LessonContent NullableReferences() => new()
    {
        LessonId = "2.5.6",
        Concept = """
            Since lesson 2.5.4 you know any reference can be null. That raises a question every time you use one: could this one be null? If you guess wrong, the program crashes. C# lets the type answer the question for you.

            In Sharpen, and in new .NET projects, plain `Hero` means "a hero, never null". `Hero?` means "a hero, or null". A reference type with `?` after it is a **nullable reference type**. It's the same `?` as `int?` in the last lesson, but here it doesn't change what the variable holds: it records a promise about whether null is allowed.

            The compiler then checks your code against those promises before it runs. It follows each path through your code, line by line, working out whether each reference might be null at that point: that's **null-state analysis**. Wherever a promise could be broken, it warns you. So a NullReferenceException shows up as a warning while you're typing, instead of as a crash in the middle of a dungeon.

            Think of labels on boxes. One box is labelled "always holds a key"; another, "may be empty". You reach straight into the first, but you look inside the second before you reach in. And if you ever try to put nothing into the first box, someone stops you.

            **A companion, or nobody:**

            ```
            Hero? companion = null;
            Describe(companion);

            companion = new Hero("Bram");
            Describe(companion);

            void Describe(Hero? hero)
            {
                if (hero is null)
                {
                    Console.WriteLine("You travel alone.");
                    return;
                }

                Console.WriteLine($"{hero.Name} walks beside you.");
            }

            class Hero(string name)
            {
                public string Name { get; } = name;
            }
            ```

            ```text
            You travel alone.
            Bram walks beside you.
            ```

            **Piece by piece:**

            - `Hero? companion = null;` is allowed, because the `?` says null is a real state: no companion.
            - `Describe(Hero? hero)` accepts a hero or null, so the caller can pass either.
            - The guard clause (lesson 1.12.5) returns early when hero is null. Below it, the compiler knows hero can't be null, so `hero.Name` gets no warning.

            **Where the ? can go.** Anywhere a type goes:

            - Variables and parameters, as above.
            - Return types: `static Foe? Find(string name)` can return null when nothing matches, and the caller must check.
            - Properties and fields: `public string? Title { get; init; }` for a hero who may have no title. A property can hold one of your own objects in the same way, such as `public Hero? TakenBy { get; private set; }` for a quest nobody has taken yet. It holds a reference, exactly as a variable does. Unit 2.7 builds whole objects out of parts like this.
            - Array elements: `string?[] belt = new string?[4];` says each pouch may be empty, which is the honest type for lesson 2.5.4's belt.

            **var.** For a reference type, var always declares the `?` version, and null-state analysis tracks whether it's null right now. That's why lesson 2.5.4's var variables could be set to null without a warning.

            **The rules:**

            1. Plain `Hero` promises never null; `Hero?` allows null.
            2. Use `?` only when "nothing" is a real state: no title, no companion, nothing found.
            3. Check a `?` value before using its members. After the check, the compiler knows it's safe.
            4. Fix warnings honestly. If a value can't be null, make that true: give it a starting value, set it in the constructor, or make it required. If it can, write `?` and check it.

            **Warnings to know.** They're warnings, not errors: the program still runs, and can still crash.

            - **CS8602**, Dereference of a possibly null reference. To dereference is to follow a reference with a dot, so this means you used a member of something that might be null.
            - **CS8600**, Converting null literal or possible null value to non-nullable type. For example `string name = Console.ReadLine();`, from lesson 1.3.1, because ReadLine can give back null.
            - **CS8625**, Cannot convert null literal to non-nullable reference type. For example passing null to a parameter that's a plain Hero.
            - **CS8604**, Possible null reference argument for parameter 'hero', followed by the method. A maybe-null value passed where a parameter promises a real one.
            - **CS8603**, Possible null reference return. A method promises a Foe but can return null.
            - **CS8618**, from lesson 2.1.4: a plain string property left without a value starts as null, breaking its promise.
            """,
        UnderTheHood = """
            The `?` on a reference type is for the compiler only. When the program runs, `Hero` and `Hero?` are exactly the same thing: a reference that may or may not point at an object. Nothing is checked while the program runs, which is why ignoring a warning can still end in a NullReferenceException.

            Null-state analysis walks every path through a method. `companion = null;` makes companion maybe-null. `if (companion is null) return;` makes it not-null below the if, because the only path that gets there is the one where it wasn't null. Where two paths meet, such as after an if without a return, a variable is not-null only if it's not-null on both paths. It tracks properties you've checked, too, such as `quest.TakenBy` after `if (quest.TakenBy is not null)`.

            It's optimistic in a few places, so it doesn't drown you in warnings. Arrays are one: `new string[4]` is four nulls, but its type, `string[]`, promises strings, and nothing warns. Writing `string?[]` keeps the promise honest.

            .NET's own methods carry these promises too, which is how the compiler knows that ReadLine returns `string?` and that ToUpper never returns null.

            The feature arrived in C# 8. A project switches it on with a setting in its project file, and new projects have it on. You'll still meet older code with it switched off, where nothing warns about null at all.
            """,
        Words =
        [
            new GlossaryWord("null-state analysis", "The compiler following your code line by line to work out whether each reference might be null there, so it can warn before the program runs."),
        ],
        Examples =
        [
            new WorkedExample(
                "A companion, or nobody",
                """
                Hero? companion = null;
                Describe(companion);

                companion = new Hero("Bram");
                Describe(companion);

                void Describe(Hero? hero)
                {
                    if (hero is null)
                    {
                        Console.WriteLine("You travel alone.");
                        return;
                    }

                    Console.WriteLine($"{hero.Name} walks beside you.");
                }

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                """
                This prints `You travel alone.` and then `Bram walks beside you.`.

                The first call passes null, so the guard clause prints and returns. The second passes Bram, so the guard is skipped and the last line runs.

                **Try this:** delete the `?` from `Hero? companion`. Sharpen underlines the null with a warning, because a plain Hero promises never to be null. Then put it back, and delete the whole if instead: now `hero.Name` gets CS8602, and running it crashes on the first call.
                """),
            new WorkedExample(
                "A search that can find nothing",
                """
                Report("boar");
                Report("dragon");

                void Report(string name)
                {
                    Foe? found = Bestiary.Find(name);
                    if (found is null)
                    {
                        Console.WriteLine($"No foe called {name} in the bestiary.");
                    }
                    else
                    {
                        Console.WriteLine($"{found.Name}: {found.Health} health");
                    }
                }

                static class Bestiary
                {
                    public static Foe? Find(string name) => name switch
                    {
                        "wolf" => new Foe("Grey wolf", 30),
                        "boar" => new Foe("Boar", 45),
                        _ => null,
                    };
                }

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                """
                This prints `Boar: 45 health` and then `No foe called dragon in the bestiary.`.

                Find's return type is `Foe?`, so it's allowed to return null, and the `_` arm does, for any name it doesn't know. Anyone calling Find can see from its header that they must check, and the compiler makes sure they do.

                Inside the else, found can't be null, so reading found.Name gives no warning.

                **Try this:** change Find's return type to plain `Foe`. Sharpen now warns, because the header promises a foe every time and the `_` arm breaks that promise.
                """),
            new WorkedExample(
                "A title that might not be there",
                """
                var ayla = new Hero("Ayla") { Title = "Warden of the Ashwood" };
                var bram = new Hero("Bram");

                Console.WriteLine(ayla.Banner());
                Console.WriteLine(bram.Banner());

                class Hero(string name)
                {
                    public string Name { get; } = name;
                    public string? Title { get; init; }

                    public string Banner() => Title is null ? Name : $"{Name}, {Title}";
                }
                """,
                """
                This prints `Ayla, Warden of the Ashwood` and then `Bram`.

                Name is a plain string: every hero has one, and the primary constructor makes sure of it. Title is a `string?`: a hero may have none, so it needs no starting value, and C# gives no CS8618 for it. Bram's Title is never set, so it's null.

                Banner checks Title before using it. Putting a string? inside `{ }` would be safe anyway, because null prints as nothing, but then Bram's banner would end with a stray comma.

                **Try this:** add `Console.WriteLine(bram.Title.Length);`. That line gets CS8602, and running it crashes, because Bram has no title to measure.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hero? leader = null;
                Console.WriteLine(leader.Name);

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                "What happens?",
                ["Sharpen warns CS8602 on leader.Name, and running it stops with a NullReferenceException", "It prints an empty line", "Error CS0037: leader can't be null", "It prints Hero"],
                0,
                "leader is a Hero?, and it's null, so using its Name is a dereference of a possibly null reference. The warning doesn't stop the program, so it crashes when it reaches that line."),
            new PredictQuestion(
                """
                string? title = null;
                if (title is null)
                {
                    title = "the Wanderer";
                }

                Console.WriteLine(title.ToUpper());
                """,
                "What happens?",
                ["It prints THE WANDERER, with no warning", "It warns CS8602 and prints THE WANDERER", "It stops with a NullReferenceException", "It prints the wanderer"],
                0,
                "On every path that reaches the last line, title has been given a string, and null-state analysis can see that, so there's nothing to warn about."),
            new PredictQuestion(
                """
                Foe? found = Bestiary.Find("dragon");
                Console.WriteLine(found is null ? "Unknown foe" : found.Name);

                static class Bestiary
                {
                    public static Foe? Find(string name) => name switch
                    {
                        "wolf" => new Foe("Grey wolf", 30),
                        "boar" => new Foe("Boar", 45),
                        _ => null,
                    };
                }

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                "What does this print?",
                ["Unknown foe", "dragon", "Grey wolf", "Nothing: it crashes"],
                0,
                "Find doesn't know dragon, so it returns null, and the conditional operator checks before reading Name."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Travelling alone",
                Prompt = """
                    Write a class `Hero` with a primary constructor that takes a name, and a read-only `Name`. Make `Hero? companion = null;`. Write a method `Describe(Hero? hero)` at the bottom of the program, with a guard clause for null, and describe the companion before and after Wren joins:

                    ```text
                    You travel alone.
                    Wren walks beside you.
                    ```
                    """,
                ExpectedOutput = "You travel alone.\nWren walks beside you.",
                MustContain = ["Hero? companion = null;", "void Describe(Hero? hero)", "hero is null"],
                MustNotContain = ["Wren walks"],
                Hint = "Copy the shape of the first example: the guard clause prints and returns when hero is null, so hero.Name below it is safe.",
                Solution = """
                    Hero? companion = null;
                    Describe(companion);

                    companion = new Hero("Wren");
                    Describe(companion);

                    void Describe(Hero? hero)
                    {
                        if (hero is null)
                        {
                            Console.WriteLine("You travel alone.");
                            return;
                        }

                        Console.WriteLine($"{hero.Name} walks beside you.");
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e2",
                Tier = ExerciseTier.Core,
                Title = "Look it up",
                Prompt = """
                    Write a class `Foe` with a name and a health, and a static class `Bestiary` with `public static Foe? Find(string name)`, which uses a switch expression to return a Grey wolf (30 health) for `wolf`, a Boar (45) for `boar`, and null for anything else. Look up `wolf` and `troll`, checking each answer:

                    ```text
                    Grey wolf: 30 health
                    No foe called troll in the bestiary.
                    ```
                    """,
                ExpectedOutput = "Grey wolf: 30 health\nNo foe called troll in the bestiary.",
                MustContain = ["public static Foe? Find(string name)", "_ => null"],
                MustNotContain = ["Grey wolf: 30"],
                Hint = "A method at the bottom, Report(string name), can call Find, check the answer with is null, and print one line or the other.",
                Solution = """
                    Report("wolf");
                    Report("troll");

                    void Report(string name)
                    {
                        Foe? found = Bestiary.Find(name);
                        if (found is null)
                        {
                            Console.WriteLine($"No foe called {name} in the bestiary.");
                        }
                        else
                        {
                            Console.WriteLine($"{found.Name}: {found.Health} health");
                        }
                    }

                    static class Bestiary
                    {
                        public static Foe? Find(string name) => name switch
                        {
                            "wolf" => new Foe("Grey wolf", 30),
                            "boar" => new Foe("Boar", 45),
                            _ => null,
                        };
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e3",
                Tier = ExerciseTier.Core,
                Title = "An honest header",
                Prompt = """
                    This prints the right thing, but Sharpen warns **CS8603**, Possible null reference return. Find's header promises a Foe every time, yet its last line returns null for a name it doesn't know. Change its return type so the header tells the truth. The output stays:

                    ```text
                    Boar: 45 health
                    No foe called imp in the bestiary.
                    ```
                    """,
                StarterCode = """
                    Report("boar");
                    Report("imp");

                    void Report(string name)
                    {
                        var found = Bestiary.Find(name);
                        if (found is null)
                        {
                            Console.WriteLine($"No foe called {name} in the bestiary.");
                        }
                        else
                        {
                            Console.WriteLine($"{found.Name}: {found.Health} health");
                        }
                    }

                    static class Bestiary
                    {
                        public static Foe Find(string name)
                        {
                            if (name == "wolf")
                            {
                                return new Foe("Grey wolf", 30);
                            }

                            if (name == "boar")
                            {
                                return new Foe("Boar", 45);
                            }

                            return null;
                        }
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
                ExpectedOutput = "Boar: 45 health\nNo foe called imp in the bestiary.",
                MustContain = ["public static Foe? Find(string name)"],
                Hint = "One character: a ? after the return type, Foe.",
                Solution = """
                    Report("boar");
                    Report("imp");

                    void Report(string name)
                    {
                        var found = Bestiary.Find(name);
                        if (found is null)
                        {
                            Console.WriteLine($"No foe called {name} in the bestiary.");
                        }
                        else
                        {
                            Console.WriteLine($"{found.Name}: {found.Health} health");
                        }
                    }

                    static class Bestiary
                    {
                        public static Foe? Find(string name)
                        {
                            if (name == "wolf")
                            {
                                return new Foe("Grey wolf", 30);
                            }

                            if (name == "boar")
                            {
                                return new Foe("Boar", 45);
                            }

                            return null;
                        }
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e4",
                Tier = ExerciseTier.Core,
                Title = "A title, or none",
                Prompt = """
                    Write a class `Hero` with a primary constructor that takes a name, a read-only `Name`, an optional `public string? Title { get; init; }`, and a method `Banner()` that returns the name and title, or just the name when there's no title. Make Ayla, with the title `Warden of the Ashwood`, and Bram, without one:

                    ```text
                    Ayla, Warden of the Ashwood
                    Bram
                    ```
                    """,
                ExpectedOutput = "Ayla, Warden of the Ashwood\nBram",
                MustContain = ["public string? Title { get; init; }", "Title is null"],
                MustNotContain = ["Ayla, Warden"],
                Hint = "Set the title with an object initializer after the constructor's brackets: new Hero(\"Ayla\") { Title = \"...\" }. Banner can be one line with the conditional operator.",
                Solution = """
                    var ayla = new Hero("Ayla") { Title = "Warden of the Ashwood" };
                    var bram = new Hero("Bram");

                    Console.WriteLine(ayla.Banner());
                    Console.WriteLine(bram.Banner());

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public string? Title { get; init; }

                        public string Banner() => Title is null ? Name : $"{Name}, {Title}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: nobody answers",
                Prompt = """
                    Without looking back, write a method `Greet(string? name)` at the bottom of the program that prints `Nobody answers.` when name is null, and a welcome otherwise. Call `Greet(Console.ReadLine());` twice, without `?? ""`: ReadLine's answer goes straight in, null and all. The check types `Ayla`, and then there's no input left:

                    ```text
                    Welcome, Ayla!
                    Nobody answers.
                    ```
                    """,
                ExpectedOutput = "Welcome, Ayla!\nNobody answers.",
                Input = ["Ayla"],
                MustContain = ["void Greet(string? name)", "Greet(Console.ReadLine());"],
                MustNotContain = ["?? \"\"", "Welcome, Ayla"],
                Hint = "ReadLine returns a string?, so a string? parameter takes it without a warning. Check name is null first.",
                Solution = """
                    Greet(Console.ReadLine());
                    Greet(Console.ReadLine());

                    void Greet(string? name)
                    {
                        if (name is null)
                        {
                            Console.WriteLine("Nobody answers.");
                            return;
                        }

                        Console.WriteLine($"Welcome, {name}!");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Shout the title",
                Prompt = """
                    Heralds shout a hero's title. This works for Ayla, then stops with a NullReferenceException at Bram, who has no title, and Sharpen had warned with **CS8602** on `hero.Title.ToUpper()`. Check the title first, so a hero without one gets `BRAM!` instead:

                    ```text
                    AYLA, WARDEN OF THE ASHWOOD!
                    BRAM!
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla") { Title = "Warden of the Ashwood" };
                    var bram = new Hero("Bram");

                    Herald.Shout(ayla);
                    Herald.Shout(bram);

                    static class Herald
                    {
                        public static void Shout(Hero hero)
                        {
                            Console.WriteLine($"{hero.Name.ToUpper()}, {hero.Title.ToUpper()}!");
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public string? Title { get; init; }
                    }
                    """,
                ExpectedOutput = "AYLA, WARDEN OF THE ASHWOOD!\nBRAM!",
                MustContain = ["hero.Title is null"],
                Hint = "Add a guard clause to Shout: when hero.Title is null, print just the name in capitals, and return. Below it, the compiler knows the title is there.",
                Solution = """
                    var ayla = new Hero("Ayla") { Title = "Warden of the Ashwood" };
                    var bram = new Hero("Bram");

                    Herald.Shout(ayla);
                    Herald.Shout(bram);

                    static class Herald
                    {
                        public static void Shout(Hero hero)
                        {
                            if (hero.Title is null)
                            {
                                Console.WriteLine($"{hero.Name.ToUpper()}!");
                                return;
                            }

                            Console.WriteLine($"{hero.Name.ToUpper()}, {hero.Title.ToUpper()}!");
                        }
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public string? Title { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "An honest belt",
                Prompt = """
                    Make a belt whose pouches may be empty: `string?[] belt = new string?[4];`. Put `potion` in the first pouch and `rope` in the second. Count the empty pouches, and remember the index of the first empty one in an `int? firstEmpty` that starts as null. Then put `herbs` in it:

                    ```text
                    Empty pouches: 2
                    The herbs go in pouch 3.
                    ```

                    If there were no empty pouch, the program should print `The belt is full.` instead.
                    """,
                ExpectedOutput = "Empty pouches: 2\nThe herbs go in pouch 3.",
                MustContain = ["string?[] belt = new string?[4];", "int? firstEmpty = null;"],
                MustNotContain = ["pouch 3", "Empty pouches: 2"],
                Hint = "In the loop, when belt[i] is null, count it, and set firstEmpty to i only if firstEmpty is still null. Afterwards, check firstEmpty before using firstEmpty.Value as an index.",
                Solution = """
                    string?[] belt = new string?[4];
                    belt[0] = "potion";
                    belt[1] = "rope";

                    int empty = 0;
                    int? firstEmpty = null;
                    for (int i = 0; i < belt.Length; i++)
                    {
                        if (belt[i] is null)
                        {
                            empty++;
                            if (firstEmpty is null)
                            {
                                firstEmpty = i;
                            }
                        }
                    }

                    Console.WriteLine($"Empty pouches: {empty}");
                    if (firstEmpty is null)
                    {
                        Console.WriteLine("The belt is full.");
                    }
                    else
                    {
                        belt[firstEmpty.Value] = "herbs";
                        Console.WriteLine($"The herbs go in pouch {firstEmpty.Value + 1}.");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Who has the quest?",
                Prompt = """
                    Write a class `Hero` with a name, and a class `Quest` with a primary constructor that takes a title, a read-only `Title` and a property `public Hero? TakenBy { get; private set; }`, which is null while nobody has the quest. Give Quest three methods:

                    - `Take(Hero hero)`: if someone already has the quest, print that the hero can't take it; otherwise the hero takes it.
                    - `Abandon()`: if nobody has it, print `Nobody has` and the title; otherwise the holder gives up, and TakenBy goes back to null.
                    - `Describe()`: print whether the quest is open or who has it.

                    Then run this story:

                    ```text
                    The drowned bell: open
                    Ayla takes The drowned bell.
                    Bram can't take it: Ayla already has it.
                    Ayla gives up on The drowned bell.
                    Bram takes The drowned bell.
                    The drowned bell: taken by Bram
                    ```
                    """,
                ExpectedOutput = "The drowned bell: open\nAyla takes The drowned bell.\nBram can't take it: Ayla already has it.\nAyla gives up on The drowned bell.\nBram takes The drowned bell.\nThe drowned bell: taken by Bram",
                MustContain = ["public Hero? TakenBy { get; private set; }", "TakenBy = null;", "TakenBy = hero;"],
                MustNotContain = ["Ayla already", "taken by Bram"],
                Hint = "Each method starts with a check on TakenBy. Inside if (TakenBy is not null), the compiler knows TakenBy.Name is safe; inside if (TakenBy is null), print and return.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    var bram = new Hero("Bram");
                    var bell = new Quest("The drowned bell");

                    bell.Describe();
                    bell.Take(ayla);
                    bell.Take(bram);
                    bell.Abandon();
                    bell.Take(bram);
                    bell.Describe();

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Quest(string title)
                    {
                        public string Title { get; } = title;
                        public Hero? TakenBy { get; private set; }

                        public void Take(Hero hero)
                        {
                            if (TakenBy is not null)
                            {
                                Console.WriteLine($"{hero.Name} can't take it: {TakenBy.Name} already has it.");
                                return;
                            }

                            TakenBy = hero;
                            Console.WriteLine($"{hero.Name} takes {Title}.");
                        }

                        public void Abandon()
                        {
                            if (TakenBy is null)
                            {
                                Console.WriteLine($"Nobody has {Title}.");
                                return;
                            }

                            Console.WriteLine($"{TakenBy.Name} gives up on {Title}.");
                            TakenBy = null;
                        }

                        public void Describe()
                        {
                            if (TakenBy is null)
                            {
                                Console.WriteLine($"{Title}: open");
                            }
                            else
                            {
                                Console.WriteLine($"{Title}: taken by {TakenBy.Name}");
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
                Id = "2.5.6.d1",
                Prompt = "The check types `Ayla`, then there's no input left. This should print `WELCOME, AYLA!` and then `Nobody answers.`, but the second greeting stops with a NullReferenceException. Sharpen had warned with **CS8604**, which begins Possible null reference argument for parameter 'name'. ReadLine can give back null, and Greet's parameter promises it never is. Make Greet accept a `string?`, and print `Nobody answers.` for null.",
                BrokenCode = """
                    Greet(Console.ReadLine());
                    Greet(Console.ReadLine());

                    void Greet(string name)
                    {
                        Console.WriteLine($"WELCOME, {name.ToUpper()}!");
                    }
                    """,
                ExpectedOutput = "WELCOME, AYLA!\nNobody answers.",
                Input = ["Ayla"],
                Hint = "Change the parameter to string? name, then add a guard clause for null before the WriteLine.",
                Solution = """
                    Greet(Console.ReadLine());
                    Greet(Console.ReadLine());

                    void Greet(string? name)
                    {
                        if (name is null)
                        {
                            Console.WriteLine("Nobody answers.");
                            return;
                        }

                        Console.WriteLine($"WELCOME, {name.ToUpper()}!");
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the ? in Hero? say?",
                null,
                ["That the variable may hold null, so it must be checked before use", "That the hero is optional to make with new", "That Hero is a value type", "That the variable is checked for null while the program runs"],
                0,
                "A nullable reference type records a promise for the compiler: null is allowed here. Plain Hero promises never null."),
            new QuizQuestion(
                "Which warning do you get for using a member of something that might be null, such as leader.Name when leader is a Hero? that hasn't been checked?",
                null,
                ["CS8602", "CS8603", "CS8618", "CS0037"],
                0,
                "CS8602 is Dereference of a possibly null reference. CS8603 is a possible null return, CS8618 a never-null property left empty, and CS0037 is about value types."),
            new QuizQuestion(
                "After this guard clause, does hero.Name get a warning?",
                "if (hero is null)\n{\n    return;\n}\n\nConsole.WriteLine(hero.Name);",
                ["No: null-state analysis knows hero can't be null there", "Yes: hero is a Hero?, so it always warns", "Yes, CS8618", "It's error CS0037"],
                0,
                "The only path that reaches the WriteLine is the one where hero wasn't null, and the compiler follows the paths."),
            new QuizQuestion(
                "Does writing Hero? change what happens while the program runs?",
                null,
                ["No: Hero and Hero? are the same at run time. Only the compiler uses the ?", "Yes: Hero? variables are checked on every use", "Yes: Hero? can't crash", "Yes: Hero? objects are copied"],
                0,
                "The annotations are for the compiler. That's why an ignored warning can still end in a NullReferenceException."),
            new QuizQuestion(
                "A Bestiary method can't find every name. Which header is honest?",
                null,
                ["public static Foe? Find(string name)", "public static Foe Find(string name)", "public static Foe Find(string? name)", "public static void Find(string name)"],
                0,
                "The ? on the return type tells every caller, and the compiler, that null can come back, so they must check."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.6.c1", "What's the difference between Hero and Hero?", "Hero promises never to be null. Hero? allows null, so it must be checked before its members are used."),
            new RecapCard("2.5.6.c2", "What does CS8602 mean?", "Dereference of a possibly null reference: a member was used through something that might be null."),
            new RecapCard("2.5.6.c3", "How do you fix a null warning honestly?", "If the value can't be null, make it so: a starting value, a constructor or required. If it can, write ? and check it before each use."),
            new RecapCard("2.5.6.c4", "What type does var give a variable of a class type?", "The ? version. Null-state analysis then tracks whether it's null at each line."),
        ],
    };

    private static LessonContent NullConditionalOperators() => new()
    {
        LessonId = "2.5.7",
        Concept = """
            Checking with an if before every use works, but it gets long. The party screen wants the companion's name if there is a companion, the target's health if there is a target, and so on, line after line. C# has an operator that does the check for you.

            `companion?.Name` means "companion's Name, if companion isn't null; otherwise null". `?.` uses a member only if the value before it isn't null, and gives null if it is. `?[ ]` does the same for indexing: `drops?[0]` is the first element, or null if there's no array. Together, `?.` and `?[ ]` are the **null-conditional operator**.

            Think of asking the innkeeper to pass a note to Bram. If Bram's staying at the inn, he gets it. If he isn't, the innkeeper just hands the note back. Nobody goes looking for a room that isn't there.

            **A name, or nobody:**

            ```
            Hero? companion = null;
            Console.WriteLine($"Companion: {companion?.Name ?? "nobody"}");

            companion = new Hero("Bram");
            Console.WriteLine($"Companion: {companion?.Name ?? "nobody"}");

            class Hero(string name)
            {
                public string Name { get; } = name;
            }
            ```

            ```text
            Companion: nobody
            Companion: Bram
            ```

            **Piece by piece:**

            - `companion?.Name` checks companion. If it's null, the answer is null and Name is never touched, so nothing crashes. If it isn't, the answer is companion's Name.
            - The answer might be null, so its type is `string?`.
            - `?? "nobody"` turns that into a real string. `?.` and `??` are a natural pair: "this, if it's there, or else that".

            **Numbers come out nullable.** If Health is an int, `target?.Health` is an `int?`, because when target is null there's no number to give. Add `?? 0` to get a plain int back.

            **Methods.** `target?.TakeHit(10);` calls TakeHit only if there's a target. With no target, nothing happens at all. A method that returns something gives a nullable answer, just like a property.

            **Chains.** `hero?.Title?.ToUpper()` checks each link before it uses it. If hero is null, the whole chain stops at once and gives null: it **short-circuits**, like `&&` in lesson 1.12.6, so the rest isn't even looked at. Each `?` guards only the link just before it, though. In `hero?.Title.ToUpper()`, a hero without a title still crashes, because nothing checks Title before ToUpper.

            **Indexing.** `drops?[0]` gives null if drops is null. It doesn't check the index: on an array of two elements, `drops?[5]` still stops the program with an IndexOutOfRangeException. It works on strings too: `name?[0]` is the first letter, or null.

            **The rules:**

            1. `a?.B` gives a.B, or null if a is null, without touching B.
            2. `a?.M()` calls M only if a isn't null.
            3. `a?[i]` indexes only if a isn't null.
            4. The answer may be null, so follow it with `??` when you need a real value.
            5. Every link that might be null needs its own `?`.
            6. Use it where null is a real state, not everywhere "to be safe".

            **Common mistakes:**

            - `int health = target?.Health;`: **CS0266**, Cannot implicitly convert type 'int?' to 'int'. The answer might be null. Write `target?.Health ?? 0`.
            - `?.` on something that can never be null, as in `gold?.ToString()` for an int: **CS0023**, Operator '?' cannot be applied to operand of type 'int'.
            - Too few `?`: `hero?.Title.ToUpper()` gets warning CS8602 on ToUpper, and crashes for a hero with no title.
            - Too many: if a value must always be there, `?.` turns a bug into a quiet null that shows up somewhere else. A crash at the real mistake is easier to fix.
            """,
        UnderTheHood = """
            The compiler turns `hero?.Name` into a check, written for you. It works out hero once, keeps it, and then either reads Name or gives null. Working it out once matters when the left side is a method call: `Bestiary.Find("wolf")?.Name` calls Find once, not once to check and again to use.

            When the member is a value type, such as an int, the answer is wrapped in its nullable form, which is why `target?.Health` is an int? and not an int. That's one reason lesson 2.5.5 came first.

            The short-circuit covers the whole chain to the right. In `hero?.Title.Length`, if hero is null, C# skips `.Title` and `.Length` both and gives null. That's why you don't need a `?` after Title to protect against a null hero, only against a null Title.

            `?.` arrived in C# 6, and you'll see it everywhere in modern C#. Before it, code was full of lines like `string name = hero != null ? hero.Name : "nobody";`, which you can still write, and will still read in older code.
            """,
        Examples =
        [
            new WorkedExample(
                "A name, or nobody",
                """
                Hero? companion = null;
                Console.WriteLine($"Companion: {companion?.Name ?? "nobody"}");

                companion = new Hero("Bram");
                Console.WriteLine($"Companion: {companion?.Name ?? "nobody"}");

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                """
                This prints `Companion: nobody` and then `Companion: Bram`.

                The first time, companion is null, so `companion?.Name` is null without ever reading Name, and `??` swaps in `nobody`. The second time, there's a companion, so `?.` reads his Name, and `??` keeps it.

                **Try this:** take the `?` out of the first WriteLine, so it says `companion.Name`. Sharpen warns CS8602, and running it crashes on that line.
                """),
            new WorkedExample(
                "The target's health, if there is one",
                """
                Foe? target = null;
                target?.TakeHit(10);
                Console.WriteLine($"Target health: {target?.Health ?? 0}");

                target = new Foe("Boar", 45);
                target?.TakeHit(10);
                Console.WriteLine($"Target health: {target?.Health ?? 0}");

                class Foe(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; private set; } = health;

                    public void TakeHit(int damage) => Health -= damage;
                }
                """,
                """
                This prints `Target health: 0` and then `Target health: 35`.

                With no target, `target?.TakeHit(10);` does nothing at all, and `target?.Health` is null, so `?? 0` gives 0. Once the boar is the target, the hit lands and its real health shows.

                `target?.Health` on its own is an int?, because it might be null. The `?? 0` makes it a plain int.

                **Try this:** change `?? 0` to `?? -1`. The first line shows -1, a sentinel value: a hint that 0 was a choice too, and only you know which one the screen should show.
                """),
            new WorkedExample(
                "A chain: the hero, then the title",
                """
                Shout(null);
                Shout(new Hero("Bram"));
                Shout(new Hero("Ayla") { Title = "Warden of the Ashwood" });

                void Shout(Hero? hero)
                {
                    Console.WriteLine($"{hero?.Name ?? "Nobody"}: {hero?.Title?.ToUpper() ?? "no title"}");
                }

                class Hero(string name)
                {
                    public string Name { get; } = name;
                    public string? Title { get; init; }
                }
                """,
                """
                This prints:

                ```text
                Nobody: no title
                Bram: no title
                Ayla: WARDEN OF THE ASHWOOD
                ```

                For the null hero, the first `?` short-circuits the whole chain. For Bram, the hero is there but his Title is null, so the second `?` stops the chain before ToUpper. Only Ayla gets all the way to the end.

                **Try this:** delete the second `?`, so it reads `hero?.Title.ToUpper()`. The null hero is still fine, because the first `?` skips everything to its right, but Bram crashes the program.
                """),
            new WorkedExample(
                "A loot table that might be missing",
                """
                var wolf = new Foe("Wolf") { Drops = ["pelt", "fang"] };
                var ghost = new Foe("Ghost");

                ShowLoot(wolf);
                ShowLoot(ghost);

                void ShowLoot(Foe foe)
                {
                    Console.WriteLine($"{foe.Name}: first drop {foe.Drops?[0] ?? "nothing"}, {foe.Drops?.Length ?? 0} kinds");
                }

                class Foe(string name)
                {
                    public string Name { get; } = name;
                    public string[]? Drops { get; init; }
                }
                """,
                """
                This prints `Wolf: first drop pelt, 2 kinds` and then `Ghost: first drop nothing, 0 kinds`.

                Drops is a `string[]?`: a foe may have no loot table at all, which is different from an empty one. `foe.Drops?[0]` indexes only if there's an array, and `foe.Drops?.Length` reads Length only if there's an array. For the ghost, both are null, and `??` supplies the fallbacks.

                **Try this:** give the ghost `Drops = []`, an empty array. Now it has a loot table, so `?[0]` really indexes it, and the program stops with an IndexOutOfRangeException: `?[ ]` never checks the index.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hero? scout = null;
                Console.WriteLine(scout?.Name ?? "nobody");

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                "What does this print?",
                ["nobody", "An empty line", "null", "It stops with a NullReferenceException"],
                0,
                "scout is null, so scout?.Name is null without Name being read, and ?? gives nobody."),
            new PredictQuestion(
                """
                Hero? bram = new Hero("Bram");
                Console.WriteLine(bram?.Title?.Length ?? 0);

                class Hero(string name)
                {
                    public string Name { get; } = name;
                    public string? Title { get; init; }
                }
                """,
                "What does this print?",
                ["0", "4", "An empty line", "It stops with a NullReferenceException"],
                0,
                "Bram is there, but his Title is null, so the second ? stops the chain, and ?? gives 0."),
            new PredictQuestion(
                """
                string[]? drops = ["pelt", "fang"];
                Console.WriteLine(drops?[5] ?? "nothing");
                """,
                "What happens?",
                ["It stops with an IndexOutOfRangeException", "It prints nothing", "It prints pelt", "It prints an empty line"],
                0,
                "?[ ] only checks whether drops is null. The array is there, so it really asks for element 5, which doesn't exist."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Who's beside you?",
                Prompt = """
                    Write a class `Hero` with a primary constructor that takes a name, and a read-only `Name`. Make `Hero? companion = null;` and print the companion's name with `?.` and `??`, using `nobody` when there isn't one. Then let Wren join and print it again:

                    ```text
                    Companion: nobody
                    Companion: Wren
                    ```
                    """,
                ExpectedOutput = "Companion: nobody\nCompanion: Wren",
                MustContain = ["companion?.Name ?? \"nobody\""],
                MustNotContain = ["is null", "== null", "Companion: Wren"],
                Hint = "Inside { } in a $ string: companion?.Name ?? \"nobody\". No if needed.",
                Solution = """
                    Hero? companion = null;
                    Console.WriteLine($"Companion: {companion?.Name ?? "nobody"}");

                    companion = new Hero("Wren");
                    Console.WriteLine($"Companion: {companion?.Name ?? "nobody"}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Strike, if there's a target",
                Prompt = """
                    Write a class `Foe` with a name, a `Health` with a private set and a method `TakeHit(int damage)`. Make `Foe? target = null;`. Hit it for 10 with `?.` and print its health with `?? 0`. Then make the target a boar with 45 health, hit it for 10 the same way, and print again:

                    ```text
                    Target health: 0
                    Target health: 35
                    ```
                    """,
                ExpectedOutput = "Target health: 0\nTarget health: 35",
                MustContain = ["target?.TakeHit(10);", "target?.Health ?? 0"],
                MustNotContain = ["is null", "is not null", "35"],
                Hint = "target?.TakeHit(10); does nothing when there's no target. Print {target?.Health ?? 0}.",
                Solution = """
                    Foe? target = null;
                    target?.TakeHit(10);
                    Console.WriteLine($"Target health: {target?.Health ?? 0}");

                    target = new Foe("Boar", 45);
                    target?.TakeHit(10);
                    Console.WriteLine($"Target health: {target?.Health ?? 0}");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.7.e3",
                Tier = ExerciseTier.Core,
                Title = "A number that might not be there",
                Prompt = """
                    This program won't run. Sharpen reports **CS0266**, Cannot implicitly convert type 'int?' to 'int'. `target?.Health` is null when there's no target, so it can't go straight into an int. Use `??` so no target counts as 0 health, and it prints:

                    ```text
                    Target health: 0
                    ```
                    """,
                StarterCode = """
                    Foe? target = null;
                    int health = target?.Health;
                    Console.WriteLine($"Target health: {health}");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
                ExpectedOutput = "Target health: 0",
                MustContain = ["target?.Health ?? 0"],
                Hint = "Add ?? 0 after target?.Health, so the right side is always a real int.",
                Solution = """
                    Foe? target = null;
                    int health = target?.Health ?? 0;
                    Console.WriteLine($"Target health: {health}");

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.7.e4",
                Tier = ExerciseTier.Core,
                Title = "The loot table",
                Prompt = """
                    Write a class `Foe` with a primary constructor that takes a name, a read-only `Name`, and `public string[]? Drops { get; init; }`. Make a wolf that drops `pelt` and `fang`, and a ghost with no loot table at all. Write a method `ShowLoot(Foe foe)` at the bottom of the program that uses `?[0]` and `?.Length` to print:

                    ```text
                    Wolf: first drop pelt, 2 kinds
                    Ghost: first drop nothing, 0 kinds
                    ```
                    """,
                ExpectedOutput = "Wolf: first drop pelt, 2 kinds\nGhost: first drop nothing, 0 kinds",
                MustContain = ["Drops?[0]", "Drops?.Length", "public string[]? Drops { get; init; }"],
                MustNotContain = ["2 kinds"],
                Hint = "Make the wolf with new Foe(\"Wolf\") { Drops = [\"pelt\", \"fang\"] }. In ShowLoot, foe.Drops?[0] ?? \"nothing\" and foe.Drops?.Length ?? 0.",
                Solution = """
                    var wolf = new Foe("Wolf") { Drops = ["pelt", "fang"] };
                    var ghost = new Foe("Ghost");

                    ShowLoot(wolf);
                    ShowLoot(ghost);

                    void ShowLoot(Foe foe)
                    {
                        Console.WriteLine($"{foe.Name}: first drop {foe.Drops?[0] ?? "nothing"}, {foe.Drops?.Length ?? 0} kinds");
                    }

                    class Foe(string name)
                    {
                        public string Name { get; } = name;
                        public string[]? Drops { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: names and titles",
                Prompt = """
                    Without looking back, write a class `Hero` with a name and an optional `string? Title { get; init; }`, and a method `Shout(Hero? hero)` at the bottom of the program. Shout prints the hero's name, or `Nobody`, then the title in capitals, or `no title`, using `?.` and `??` with no if. Shout for null, for Bram with no title, and for Ayla, the Warden of the Ashwood:

                    ```text
                    Nobody: no title
                    Bram: no title
                    Ayla: WARDEN OF THE ASHWOOD
                    ```
                    """,
                ExpectedOutput = "Nobody: no title\nBram: no title\nAyla: WARDEN OF THE ASHWOOD",
                MustContain = ["hero?.Title?.ToUpper()", "void Shout(Hero? hero)"],
                MustNotContain = ["if (", "WARDEN"],
                Hint = "Two links might be null, the hero and the title, so the chain needs two ?s: hero?.Title?.ToUpper() ?? \"no title\".",
                Solution = """
                    Shout(null);
                    Shout(new Hero("Bram"));
                    Shout(new Hero("Ayla") { Title = "Warden of the Ashwood" });

                    void Shout(Hero? hero)
                    {
                        Console.WriteLine($"{hero?.Name ?? "Nobody"}: {hero?.Title?.ToUpper() ?? "no title"}");
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public string? Title { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One link too few",
                Prompt = """
                    The herald shouts each hero's title in capitals. This works for Ayla, then stops with a NullReferenceException at Bram, who has no title, and Sharpen warned **CS8602** on the ToUpper. One `?` is missing. Add it, so it prints:

                    ```text
                    AYLA: WARDEN OF THE ASHWOOD
                    BRAM: (no title)
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla") { Title = "Warden of the Ashwood" };
                    var bram = new Hero("Bram");

                    Herald(ayla);
                    Herald(bram);

                    void Herald(Hero hero)
                    {
                        Console.WriteLine($"{hero.Name.ToUpper()}: {hero.Title.ToUpper() ?? "(no title)"}");
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public string? Title { get; init; }
                    }
                    """,
                ExpectedOutput = "AYLA: WARDEN OF THE ASHWOOD\nBRAM: (no title)",
                MustContain = ["hero.Title?.ToUpper()"],
                Hint = "The hero is never null here, but the title can be. The ? goes just before the dot that follows Title.",
                Solution = """
                    var ayla = new Hero("Ayla") { Title = "Warden of the Ashwood" };
                    var bram = new Hero("Bram");

                    Herald(ayla);
                    Herald(bram);

                    void Herald(Hero hero)
                    {
                        Console.WriteLine($"{hero.Name.ToUpper()}: {hero.Title?.ToUpper() ?? "(no title)"}");
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public string? Title { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "First letters",
                Prompt = """
                    The party's roll has a gap: `string?[] roll = ["Ayla", null, "Cole"];`. Loop over it, printing each slot's first letter with `?[0]`, or `-` for an empty slot:

                    ```text
                    Slot 1: A
                    Slot 2: -
                    Slot 3: C
                    ```
                    """,
                ExpectedOutput = "Slot 1: A\nSlot 2: -\nSlot 3: C",
                MustContain = ["string?[] roll = [\"Ayla\", null, \"Cole\"];", "?[0]"],
                MustNotContain = ["is null", "Slot 1"],
                Hint = "roll[i]?[0] is a char?: the first letter, or null. char initial = roll[i]?[0] ?? '-'; gives a plain char.",
                Solution = """
                    string?[] roll = ["Ayla", null, "Cole"];

                    for (int i = 0; i < roll.Length; i++)
                    {
                        char initial = roll[i]?[0] ?? '-';
                        Console.WriteLine($"Slot {i + 1}: {initial}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The state line",
                Prompt = """
                    Every round of an Emberfall fight starts with a state line. Write a class `Hero` and a class `Foe`, each with a name, a `Health` with a private set, and a method `Describe()` that returns the name and health, as in `Bram 90`. Give Foe a method `TakeHit(int damage)`.

                    Write a method `ShowState(int round, Hero leader, Hero? ally, Foe? foe)` at the bottom of the program, which prints the line below using `?.` and `??`, with `none` for a missing ally or foe. Then run three rounds: Ayla (100) alone; then Bram (90) joins and a wolf (30) appears; then Bram leaves, and the wolf takes a 12-damage hit, written with `?.`:

                    ```text
                    Round 1: Ayla 100 | Ally: none | Target: none
                    Round 2: Ayla 100 | Ally: Bram 90 | Target: Wolf 30
                    Round 3: Ayla 100 | Ally: none | Target: Wolf 18
                    ```
                    """,
                ExpectedOutput = "Round 1: Ayla 100 | Ally: none | Target: none\nRound 2: Ayla 100 | Ally: Bram 90 | Target: Wolf 30\nRound 3: Ayla 100 | Ally: none | Target: Wolf 18",
                MustContain = ["void ShowState(int round, Hero leader, Hero? ally, Foe? foe)", "ally?.Describe() ?? \"none\"", "target?.TakeHit(12);"],
                MustNotContain = ["Wolf 18", "is null"],
                Hint = "Keep Hero? companion and Foe? target as variables at the top, starting as null, and change them between rounds. ShowState's line is three Describe calls, two of them through ?.",
                Solution = """
                    var ayla = new Hero("Ayla", 100);
                    Hero? companion = null;
                    Foe? target = null;

                    ShowState(1, ayla, companion, target);

                    companion = new Hero("Bram", 90);
                    target = new Foe("Wolf", 30);
                    ShowState(2, ayla, companion, target);

                    companion = null;
                    target?.TakeHit(12);
                    ShowState(3, ayla, companion, target);

                    void ShowState(int round, Hero leader, Hero? ally, Foe? foe)
                    {
                        Console.WriteLine($"Round {round}: {leader.Describe()} | Ally: {ally?.Describe() ?? "none"} | Target: {foe?.Describe() ?? "none"}");
                    }

                    class Hero(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public string Describe() => $"{Name} {Health}";
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; private set; } = health;

                        public void TakeHit(int damage) => Health -= damage;

                        public string Describe() => $"{Name} {Health}";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.7.d1",
                Prompt = "This should print `Wolf drops pelt.` and then `Ghost drops nothing.`. It stops with a NullReferenceException at the ghost, which has no loot table, and Sharpen had warned **CS8602**. Fix the line inside Drop.",
                BrokenCode = """
                    var wolf = new Foe("Wolf") { Drops = ["pelt", "fang"] };
                    var ghost = new Foe("Ghost");

                    Drop(wolf);
                    Drop(ghost);

                    void Drop(Foe foe)
                    {
                        Console.WriteLine($"{foe.Name} drops {foe.Drops[0] ?? "nothing"}.");
                    }

                    class Foe(string name)
                    {
                        public string Name { get; } = name;
                        public string[]? Drops { get; init; }
                    }
                    """,
                ExpectedOutput = "Wolf drops pelt.\nGhost drops nothing.",
                Hint = "The ?? only helps if the left side gives null instead of crashing. Drops itself is what might be null, so index it with ?[ ].",
                Solution = """
                    var wolf = new Foe("Wolf") { Drops = ["pelt", "fang"] };
                    var ghost = new Foe("Ghost");

                    Drop(wolf);
                    Drop(ghost);

                    void Drop(Foe foe)
                    {
                        Console.WriteLine($"{foe.Name} drops {foe.Drops?[0] ?? "nothing"}.");
                    }

                    class Foe(string name)
                    {
                        public string Name { get; } = name;
                        public string[]? Drops { get; init; }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.7.d2",
                Prompt = "This should print `Gold: 40`, but it won't run. Sharpen reports **CS0023**, Operator '?' cannot be applied to operand of type 'int'. An int can never be null, so there's nothing for `?.` to check. Fix it.",
                BrokenCode = """
                    int gold = 40;
                    string shown = gold?.ToString() ?? "none";
                    Console.WriteLine($"Gold: {shown}");
                    """,
                ExpectedOutput = "Gold: 40",
                Hint = "Use a plain dot. Without the ?., the ?? has nothing to do either, so it can go too.",
                Solution = """
                    int gold = 40;
                    string shown = gold.ToString();
                    Console.WriteLine($"Gold: {shown}");
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does hero?.Name give when hero is null?",
                null,
                ["null, without reading Name", "An empty string", "It stops with a NullReferenceException", "The text null"],
                0,
                "?. checks the value before it. If that's null, the answer is null and the member is never touched."),
            new QuizQuestion(
                "Health is an int. What type is target?.Health?",
                null,
                ["int?, because it's null when there's no target", "int", "Foe?", "string?"],
                0,
                "When target is null there's no number to give, so the answer has to be able to hold null. Add ?? 0 for a plain int."),
            new QuizQuestion(
                "hero isn't null, but hero.Title is. What does hero?.Title.ToUpper() do?",
                null,
                ["It stops with a NullReferenceException: nothing checks Title", "It gives null", "It gives an empty string", "It gives the hero's name"],
                0,
                "The ? guards only the link before it, the hero. Title needs its own: hero?.Title?.ToUpper()."),
            new QuizQuestion(
                "drops is an array of two strings. What does drops?[5] do?",
                null,
                ["It stops with an IndexOutOfRangeException", "It gives null", "It gives the last element", "It gives an empty string"],
                0,
                "?[ ] only checks whether drops is null. It never checks the index."),
            new QuizQuestion(
                "When is ?. the wrong choice?",
                null,
                ["When the value must always be there, so null would mean a bug", "When the value might really be missing", "When calling a method", "When the member is a string"],
                0,
                "?. hides null quietly. If something is never supposed to be null, a crash at the real mistake is easier to find than a quiet null that shows up later."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.7.c1", "What does a?.B give?", "a.B if a isn't null; otherwise null, without touching B."),
            new RecapCard("2.5.7.c2", "What is the null-conditional operator?", "?. and ?[ ]: they use a member or an index only if the value before them isn't null, and give null if it is."),
            new RecapCard("2.5.7.c3", "Why is target?.Health an int? when Health is an int?", "With no target there's no number, so the answer must be able to hold null. Use ?? 0 for a plain int."),
            new RecapCard("2.5.7.c4", "How many ?s does hero?.Title?.ToUpper() need, and why?", "Two: each ? guards only the link just before it, and both the hero and the title might be null."),
        ],
    };

    private static LessonContent AssigningWithNull() => new()
    {
        LessonId = "2.5.8",
        Concept = """
            Two jobs come up again and again with values that might be null, and each has a short way to write it.

            **Give it a value, but only if it hasn't got one.** `guide ??= new Hero("Wren");` sets guide to a new hero only if guide is null right now. If there's already a guide, nothing changes. `??=` is the **null-coalescing assignment** operator. It's the `??` from lesson 1.3.1 with an `=` on the end, and it does the same as `if (guide is null) { guide = new Hero("Wren"); }`.

            **Set it on the object, if there is an object.** `ally?.Stance = "protect";` sets the ally's Stance only if there's an ally. If ally is null, nothing happens. Setting a member through `?.` like this is a **null-conditional assignment**. It does the same as `if (ally is not null) { ally.Stance = "protect"; }`, and it's new in C# 14, the version .NET 10 uses. Older code writes the if.

            Think of an oil lamp. `??=` is "fill the lamp if it's empty": a lamp that still has oil is left alone. `?.=` is "light the lamp, if there's a lamp on the table": no lamp, nothing to light, and nobody goes and buys one.

            **Both at work:**

            ```
            Companion? ally = null;
            ally?.Stance = "protect";
            Console.WriteLine($"Ally: {ally?.Name ?? "none"}");

            ally ??= new Companion("Bram");
            ally ??= new Companion("Cole");
            ally?.Stance = "protect";
            Console.WriteLine($"{ally.Name} will {ally.Stance}.");

            class Companion(string name)
            {
                public string Name { get; } = name;
                public string Stance { get; set; } = "focus";
            }
            ```

            ```text
            Ally: none
            Bram will protect.
            ```

            **Piece by piece:**

            - The first `ally?.Stance = "protect";` does nothing at all: there's no ally to give the order to.
            - `ally ??= new Companion("Bram");` finds ally null, so Bram joins.
            - `ally ??= new Companion("Cole");` finds ally already set, so Cole is never even made.
            - The second order reaches Bram.
            - After `??=`, the compiler knows ally can't be null, so `ally.Name` on the last line gets no warning.

            **The right side only runs when it's needed.** For `??=`, only when the left side is null. For `?.=`, only when the object is there. So `guide ??= Hire("Wren");` only calls Hire if there's no guide yet.

            **Arithmetic works too.** `ally?.Gold += 10;` pays an ally who's there, and `-=` and the others work the same way. `++` and `--` aren't allowed after `?.`: write `ally?.Level += 1;` instead.

            **The rules:**

            1. `a ??= b` sets a to b only if a is null, and only works b out then.
            2. `a?.B = c` sets B only if a isn't null, and only works c out then.
            3. `?.` assignment never makes an object. If you need one, `??=` it first.
            4. `?[ ]` works the same way: `belt?[0] = "rope";` fills the first pouch only if there's a belt.

            **Common mistakes:**

            - Using `??=` where you meant `=`. `target ??= nextFoe;` changes target only the first time, while it's null. To switch targets every round, use `=`.
            - Expecting `ally?.Stance = "protect";` to give you an ally. It doesn't; it quietly does nothing, and reading `ally.Stance` afterwards still crashes.
            - `ally?.Level++;`: an error. Write `ally?.Level += 1;`.
            - `??=` on something that can never be null, such as a plain int, is an error too: there's nothing for it to check.
            """,
        UnderTheHood = """
            `a ??= b` turns into a check and an assignment. If a is null, b is worked out and stored in a; otherwise b isn't touched at all. The whole expression has a value too: whatever a holds afterwards. That's what makes one of its favourite uses work: `public string Banner => _banner ??= Paint();` paints the banner the first time anyone reads it, keeps it in a private field, and hands back the kept one every time after that. Programmers call this lazy: the work is only done if something needs it, which saves work the game might never need.

            `a?.B = c` works a out once, just as `a?.B` does. If a is null, the rest of the line, c included, is skipped. That matters when c is a method call that prints, or pays out gold: it never happens for a missing object.

            `??=` arrived in C# 8. Assigning through `?.` and `?[ ]` arrived much later, in C# 14, with .NET 10. In C# 13 and earlier, `ally?.Stance = "protect";` was an error, so you'll see a lot of code doing the same job with `if (ally is not null)`. Both are fine to read; the short form is easier to write.
            """,
        Examples =
        [
            new WorkedExample(
                "Both at work",
                """
                Companion? ally = null;
                ally?.Stance = "protect";
                Console.WriteLine($"Ally: {ally?.Name ?? "none"}");

                ally ??= new Companion("Bram");
                ally ??= new Companion("Cole");
                ally?.Stance = "protect";
                Console.WriteLine($"{ally.Name} will {ally.Stance}.");

                class Companion(string name)
                {
                    public string Name { get; } = name;
                    public string Stance { get; set; } = "focus";
                }
                """,
                """
                This prints `Ally: none` and then `Bram will protect.`.

                The first order is given to nobody, so it's dropped. Bram joins through the first `??=`. The second `??=` sees that the party already has an ally, so Cole is never made. Then the order reaches Bram.

                **Try this:** swap the two `??=` lines. Now Cole joins, and Bram is never made.
                """),
            new WorkedExample(
                "Only when it's needed",
                """
                Hero? guide = null;
                guide ??= Hire("Wren");
                guide ??= Hire("Bram");
                Console.WriteLine($"Your guide is {guide.Name}.");

                Hero Hire(string name)
                {
                    Console.WriteLine($"You hire {name}.");
                    return new Hero(name);
                }

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                """
                This prints `You hire Wren.` and then `Your guide is Wren.`.

                Hire prints a line every time it runs, so you can see when it's called. The first `??=` needs a guide, so it calls Hire. The second finds Wren already there, so Hire isn't called at all, and Bram is never hired or paid.

                **Try this:** change the second line to `guide = Hire("Bram");`. Now both are hired, and Bram replaces Wren.
                """),
            new WorkedExample(
                "Paying whoever is there",
                """
                Hero? ally = null;
                ally?.Gold += 25;

                ally = new Hero("Cole");
                ally?.Gold += 25;
                ally?.Gold += 25;

                Console.WriteLine($"{ally.Name} has {ally.Gold} gold.");

                class Hero(string name)
                {
                    public string Name { get; } = name;
                    public int Gold { get; set; }
                }
                """,
                """
                This prints `Cole has 50 gold.`.

                The first payment has nobody to go to, so it's skipped. Once Cole joins, both payments reach him. `+=` works through `?.` just as it does on a plain variable.

                Gold has a public set here, so code outside the class can change it. That's what lets the assignment through `?.` compile.

                **Try this:** change one payment to `ally?.Gold++;`. Sharpen reports an error: write `+= 1` instead.
                """),
            new WorkedExample(
                "A banner painted once",
                """
                var ayla = new Hero("Ayla", "Warden of the Ashwood");
                Console.WriteLine(ayla.Banner);
                Console.WriteLine(ayla.Banner);

                class Hero(string name, string title)
                {
                    private string? _banner;

                    public string Name { get; } = name;
                    public string Banner => _banner ??= Paint();

                    private string Paint()
                    {
                        Console.WriteLine("(The scribe paints the banner.)");
                        return $"~ {Name.ToUpper()}, {title} ~";
                    }
                }
                """,
                """
                This prints:

                ```text
                (The scribe paints the banner.)
                ~ AYLA, Warden of the Ashwood ~
                ~ AYLA, Warden of the Ashwood ~
                ```

                Banner is a computed property (lesson 2.3.6) that reads `_banner ??= Paint()`. The first time, `_banner` is null, so Paint runs, and its banner is kept in the field and handed back. The second time, the field already holds it, so Paint isn't called again.

                `_banner` is a `string?`, because it really is null until the first read. Paint can use title, the primary constructor's parameter, like any other member.

                **Try this:** read Banner a third time. The scribe still only paints once.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                int? best = 280;
                best ??= 300;
                Console.WriteLine(best);
                """,
                "What does this print?",
                ["280", "300", "580", "An empty line"],
                0,
                "best already holds 280, so ??= leaves it alone. It only fills a null."),
            new PredictQuestion(
                """
                Hero? scout = null;
                scout?.Gold += 10;
                scout ??= new Hero("Wren");
                scout?.Gold += 10;
                Console.WriteLine(scout.Gold);

                class Hero(string name)
                {
                    public string Name { get; } = name;
                    public int Gold { get; set; }
                }
                """,
                "What does this print?",
                ["10", "20", "0", "It stops with a NullReferenceException"],
                0,
                "The first payment is skipped, because there's no scout yet. Wren joins with 0 gold, and the second payment reaches her."),
            new PredictQuestion(
                """
                Hero? guide = new Hero("Bram");
                guide ??= Hire("Wren");
                Console.WriteLine(guide.Name);

                Hero Hire(string name)
                {
                    Console.WriteLine($"You hire {name}.");
                    return new Hero(name);
                }

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                "What does this print?",
                ["Bram", "You hire Wren. and then Wren", "You hire Wren. and then Bram", "Wren"],
                0,
                "guide isn't null, so ??= doesn't work out its right side: Hire is never called."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.8.e1",
                Tier = ExerciseTier.Core,
                Title = "A guide, if you need one",
                Prompt = """
                    Write a class `Hero` with a primary constructor that takes a name, and a read-only `Name`. Make `Hero? guide = null;`, then use `??=` twice: once with a new hero called Wren, and once with Bram. Print who the guide is:

                    ```text
                    Your guide is Wren.
                    ```
                    """,
                ExpectedOutput = "Your guide is Wren.",
                MustContain = ["guide ??= new Hero(\"Wren\");", "guide ??= new Hero(\"Bram\");"],
                MustNotContain = ["guide is null", "guide is Wren"],
                Hint = "The second ??= finds Wren already there, so it changes nothing. After ??=, guide.Name is safe to read.",
                Solution = """
                    Hero? guide = null;
                    guide ??= new Hero("Wren");
                    guide ??= new Hero("Bram");
                    Console.WriteLine($"Your guide is {guide.Name}.");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.8.e2",
                Tier = ExerciseTier.Core,
                Title = "Orders, if anyone's there",
                Prompt = """
                    Write a class `Companion` with a name and a `Stance` property with a public set, starting as `focus`. Make `Companion? ally = null;` and give the order `ally?.Stance = "protect";`, then print who the ally is, or `none`. Then let Bram join, give the same order again, and print his stance:

                    ```text
                    Ally: none
                    Bram will protect.
                    ```
                    """,
                ExpectedOutput = "Ally: none\nBram will protect.",
                MustContain = ["ally?.Stance = \"protect\";", "ally?.Name ?? \"none\""],
                MustNotContain = ["is null", "is not null", "will protect"],
                Hint = "The first order is simply skipped. After ally = new Companion(\"Bram\");, the same line reaches him.",
                Solution = """
                    Companion? ally = null;
                    ally?.Stance = "protect";
                    Console.WriteLine($"Ally: {ally?.Name ?? "none"}");

                    ally = new Companion("Bram");
                    ally?.Stance = "protect";
                    Console.WriteLine($"{ally.Name} will {ally.Stance}.");

                    class Companion(string name)
                    {
                        public string Name { get; } = name;
                        public string Stance { get; set; } = "focus";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.8.e3",
                Tier = ExerciseTier.Core,
                Title = "Shorter, same meaning",
                Prompt = """
                    This program works, but each if does a job one line can do. Replace the first if with `??=`, and the second with an assignment through `?.`. It still prints:

                    ```text
                    Best time: 300 seconds
                    Ayla has 40 gold.
                    ```
                    """,
                StarterCode = """
                    int? bestTime = null;
                    if (bestTime is null)
                    {
                        bestTime = 300;
                    }

                    Console.WriteLine($"Best time: {bestTime} seconds");

                    Hero? winner = new Hero("Ayla");
                    if (winner is not null)
                    {
                        winner.Gold += 40;
                    }

                    Console.WriteLine($"{winner.Name} has {winner.Gold} gold.");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; set; }
                    }
                    """,
                ExpectedOutput = "Best time: 300 seconds\nAyla has 40 gold.",
                MustContain = ["bestTime ??= 300;", "winner?.Gold += 40;"],
                MustNotContain = ["if ("],
                Hint = "if (x is null) { x = y; } becomes x ??= y;. if (x is not null) { x.B += c; } becomes x?.B += c;.",
                Solution = """
                    int? bestTime = null;
                    bestTime ??= 300;

                    Console.WriteLine($"Best time: {bestTime} seconds");

                    Hero? winner = new Hero("Ayla");
                    winner?.Gold += 40;

                    Console.WriteLine($"{winner.Name} has {winner.Gold} gold.");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.8.e4",
                Tier = ExerciseTier.Core,
                Title = "Pay whoever is there",
                Prompt = """
                    Write a class `Hero` with a name and an int `Gold` with a public set. Make `Hero? ally = null;` and pay the ally 25 through `?.`. Then let Cole join, pay him 25 twice the same way, and print his gold:

                    ```text
                    Cole has 50 gold.
                    ```
                    """,
                ExpectedOutput = "Cole has 50 gold.",
                MustContain = ["ally?.Gold += 25;"],
                MustNotContain = ["50 gold", "ally.Gold += 25"],
                Hint = "ally?.Gold += 25; works exactly like += on a variable, but only when ally isn't null.",
                Solution = """
                    Hero? ally = null;
                    ally?.Gold += 25;

                    ally = new Hero("Cole");
                    ally?.Gold += 25;
                    ally?.Gold += 25;

                    Console.WriteLine($"{ally.Name} has {ally.Gold} gold.");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Gold { get; set; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.8.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: paint it once",
                Prompt = """
                    Without looking back, write a class `Hero` with a primary constructor (a name and a title), a read-only `Name`, a private `string? _banner`, and a computed property `Banner` that uses `??=` to call a private method `Paint()` only the first time it's read. Paint prints the first line below and returns the banner. Read Ayla's banner twice:

                    ```text
                    (The scribe paints the banner.)
                    ~ AYLA, Warden of the Ashwood ~
                    ~ AYLA, Warden of the Ashwood ~
                    ```
                    """,
                ExpectedOutput = "(The scribe paints the banner.)\n~ AYLA, Warden of the Ashwood ~\n~ AYLA, Warden of the Ashwood ~",
                MustContain = ["private string? _banner;", "_banner ??= Paint()"],
                MustNotContain = ["~ AYLA"],
                Hint = "public string Banner => _banner ??= Paint();. The banner is built from Name.ToUpper() and the title parameter.",
                Solution = """
                    var ayla = new Hero("Ayla", "Warden of the Ashwood");
                    Console.WriteLine(ayla.Banner);
                    Console.WriteLine(ayla.Banner);

                    class Hero(string name, string title)
                    {
                        private string? _banner;

                        public string Name { get; } = name;
                        public string Banner => _banner ??= Paint();

                        private string Paint()
                        {
                            Console.WriteLine("(The scribe paints the banner.)");
                            return $"~ {Name.ToUpper()}, {title} ~";
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.8.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Up a level",
                Prompt = """
                    This program won't run: `++` isn't allowed after `?.`. Use `+= 1` instead, through `?.`, so it prints:

                    ```text
                    Cole is level 3.
                    ```
                    """,
                StarterCode = """
                    Hero? ally = new Hero("Cole");
                    ally?.Level++;
                    ally?.Level++;
                    Console.WriteLine($"{ally.Name} is level {ally.Level}.");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Level { get; set; } = 1;
                    }
                    """,
                ExpectedOutput = "Cole is level 3.",
                MustContain = ["ally?.Level += 1;"],
                MustNotContain = ["++"],
                Hint = "ally?.Level += 1; means the same as ++ would, and it's allowed.",
                Solution = """
                    Hero? ally = new Hero("Cole");
                    ally?.Level += 1;
                    ally?.Level += 1;
                    Console.WriteLine($"{ally.Name} is level {ally.Level}.");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                        public int Level { get; set; } = 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.8.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Orders for the night",
                Prompt = """
                    Some companions were given orders and some weren't: `string?[] orders = ["focus", null, "protect", null];`. Loop over the array, using `??=` to give every companion without orders the order `hold`, and print each one:

                    ```text
                    Companion 1: focus
                    Companion 2: hold
                    Companion 3: protect
                    Companion 4: hold
                    ```
                    """,
                ExpectedOutput = "Companion 1: focus\nCompanion 2: hold\nCompanion 3: protect\nCompanion 4: hold",
                MustContain = ["orders[i] ??= \"hold\";"],
                MustNotContain = ["is null", "Companion 2"],
                Hint = "??= works on array elements too. Inside the loop: orders[i] ??= \"hold\";, then print it.",
                Solution = """
                    string?[] orders = ["focus", null, "protect", null];

                    for (int i = 0; i < orders.Length; i++)
                    {
                        orders[i] ??= "hold";
                        Console.WriteLine($"Companion {i + 1}: {orders[i]}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.8.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Payday at camp",
                Prompt = """
                    Write a class `Companion` with a name, a `Stance` with a public set that starts as `focus`, an int `Gold` with a public set, and a method `Describe()` that returns the line for one companion below. The party has two slots: `Companion? first = new Companion("Bram");` and `Companion? second = null;`. Write a method `Show(int slot, Companion? companion)` at the bottom of the program that prints a slot, or `(empty)`.

                    Show both slots. Then make camp, without a single if: everyone present holds for the night, everyone present is paid 15 gold, then the empty slot is filled with Wren, and the first slot is offered to Cole, who only joins if it's empty. Show both slots again:

                    ```text
                    Before:
                    Slot 1: Bram (focus, 0 gold)
                    Slot 2: (empty)
                    After:
                    Slot 1: Bram (hold, 15 gold)
                    Slot 2: Wren (focus, 0 gold)
                    ```
                    """,
                ExpectedOutput = "Before:\nSlot 1: Bram (focus, 0 gold)\nSlot 2: (empty)\nAfter:\nSlot 1: Bram (hold, 15 gold)\nSlot 2: Wren (focus, 0 gold)",
                MustContain = ["first?.Stance = \"hold\";", "second?.Gold += 15;", "second ??= new Companion(\"Wren\");", "first ??= new Companion(\"Cole\");"],
                MustNotContain = ["if (", "15 gold)"],
                Hint = "Order matters: the orders and the pay come before Wren joins, so she has neither. Show prints companion?.Describe() ?? \"(empty)\".",
                Solution = """
                    Companion? first = new Companion("Bram");
                    Companion? second = null;

                    Console.WriteLine("Before:");
                    Show(1, first);
                    Show(2, second);

                    first?.Stance = "hold";
                    second?.Stance = "hold";
                    first?.Gold += 15;
                    second?.Gold += 15;
                    second ??= new Companion("Wren");
                    first ??= new Companion("Cole");

                    Console.WriteLine("After:");
                    Show(1, first);
                    Show(2, second);

                    void Show(int slot, Companion? companion)
                    {
                        Console.WriteLine($"Slot {slot}: {companion?.Describe() ?? "(empty)"}");
                    }

                    class Companion(string name)
                    {
                        public string Name { get; } = name;
                        public string Stance { get; set; } = "focus";
                        public int Gold { get; set; }

                        public string Describe() => $"{Name} ({Stance}, {Gold} gold)";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.8.d1",
                Prompt = "The hero should switch targets each round, printing `Round 1: Wolf`, `Round 2: Boar` and `Round 3: Bear`. Instead every round says Wolf. Find the bug and fix it.",
                BrokenCode = """
                    Foe? target = null;

                    for (int round = 1; round <= 3; round++)
                    {
                        target ??= Next(round);
                        Console.WriteLine($"Round {round}: {target.Name}");
                    }

                    Foe Next(int round) => round switch
                    {
                        1 => new Foe("Wolf"),
                        2 => new Foe("Boar"),
                        _ => new Foe("Bear"),
                    };

                    class Foe(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "Round 1: Wolf\nRound 2: Boar\nRound 3: Bear",
                Hint = "??= only assigns while target is null, which is true only in round 1. Which operator always assigns?",
                Solution = """
                    Foe? target = null;

                    for (int round = 1; round <= 3; round++)
                    {
                        target = Next(round);
                        Console.WriteLine($"Round {round}: {target.Name}");
                    }

                    Foe Next(int round) => round switch
                    {
                        1 => new Foe("Wolf"),
                        2 => new Foe("Boar"),
                        _ => new Foe("Bear"),
                    };

                    class Foe(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.8.d2",
                Prompt = "This should print `Bram will protect.`, but it stops with a NullReferenceException on the last line. The order through `?.` was given to nobody, because there was no ally yet, and `?.` never makes one. Use `??=` to make sure Bram is there before the order.",
                BrokenCode = """
                    Companion? ally = null;
                    ally?.Stance = "protect";
                    Console.WriteLine($"{ally.Name} will {ally.Stance}.");

                    class Companion(string name)
                    {
                        public string Name { get; } = name;
                        public string Stance { get; set; } = "focus";
                    }
                    """,
                ExpectedOutput = "Bram will protect.",
                Hint = "Add ally ??= new Companion(\"Bram\"); before the order. Then the order has someone to reach, and ally can't be null on the last line.",
                Solution = """
                    Companion? ally = null;
                    ally ??= new Companion("Bram");
                    ally?.Stance = "protect";
                    Console.WriteLine($"{ally.Name} will {ally.Stance}.");

                    class Companion(string name)
                    {
                        public string Name { get; } = name;
                        public string Stance { get; set; } = "focus";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does guide ??= new Hero(\"Wren\"); do?",
                null,
                ["Sets guide to a new hero only if guide is null; otherwise does nothing", "Always replaces guide with a new hero", "Checks whether guide is Wren", "Sets guide to null"],
                0,
                "??= is the null-coalescing assignment: it fills a null and leaves anything else alone."),
            new QuizQuestion(
                "ally is null. What does ally?.Gold = 10; do?",
                null,
                ["Nothing: there's no ally, and the 10 isn't even worked out", "It makes an ally with 10 gold", "It stops with a NullReferenceException", "It sets ally to 10"],
                0,
                "A null-conditional assignment only happens when the object is there. It never makes one."),
            new QuizQuestion(
                "What does this print?",
                "int? limit = 30;\nlimit ??= 60;\nConsole.WriteLine(limit);",
                ["30", "60", "90", "An empty line"],
                0,
                "limit already has a value, so ??= leaves it as it is."),
            new QuizQuestion(
                "Which of these lines is an error?",
                null,
                ["ally?.Level++;", "ally?.Level += 1;", "ally?.Level = 5;", "ally ??= new Hero(\"Cole\");"],
                0,
                "++ and -- aren't allowed after ?.. += 1 does the same job and is allowed."),
            new QuizQuestion(
                "Why is public string Banner => _banner ??= Paint(); useful?",
                null,
                ["Paint runs only the first time Banner is read; after that the kept banner is handed back", "Paint runs every time, but faster", "Banner can never be read twice", "It makes _banner required"],
                0,
                "That's lazy set-up: the work is done once, when it's first needed, and kept in the field."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.8.c1", "What is null-coalescing assignment?", "a ??= b: a gets b only if a is null right now. b is only worked out then."),
            new RecapCard("2.5.8.c2", "What is null-conditional assignment?", "Setting a member through ?., as in ally?.Stance = \"hold\". It does nothing, and skips the right side, if ally is null."),
            new RecapCard("2.5.8.c3", "What does ally?.Stance = \"protect\"; do when there's no ally?", "Nothing. It never makes an ally; use ??= first if you need one."),
            new RecapCard("2.5.8.c4", "How do you add 1 through ?.?", "ally?.Level += 1;. ++ and -- aren't allowed after ?.."),
        ],
    };

    private static LessonContent TheNullForgivingOperator() => new()
    {
        LessonId = "2.5.9",
        Concept = """
            Null-state analysis is clever, but it can't see everything. Sometimes you know a value isn't null, the compiler can't see why, and it warns anyway. C# has an operator for that moment: an `!` written after a value, as in `party.Companion!.Name`. It's the **null-forgiving operator**, and it tells the compiler "trust me, this isn't null".

            It silences the warning. It checks nothing. If you're wrong, the program still crashes with a NullReferenceException, at exactly the line where you said it couldn't. That's why this lesson is as much about when not to use it as about what it does.

            Think of signing a waiver before crossing a frozen lake. The guard stops warning you and lets you across, but the ice is no thicker than it was.

            **A check the compiler can't see:**

            ```
            var party = new Party();
            party.Recruit(new Hero("Bram"));

            if (party.HasCompanion())
            {
                Console.WriteLine($"{party.Companion!.Name} sets up camp.");
            }

            class Party
            {
                public Hero? Companion { get; private set; }

                public bool HasCompanion() => Companion is not null;

                public void Recruit(Hero hero) => Companion = hero;
            }

            class Hero(string name)
            {
                public string Name { get; } = name;
            }
            ```

            ```text
            Bram sets up camp.
            ```

            **Piece by piece:**

            - HasCompanion checks Companion, but null-state analysis doesn't look inside other methods. All it sees is a bool.
            - So without the `!`, `party.Companion.Name` gets warning CS8602.
            - `party.Companion!` says "this isn't null here", and the warning goes away. The program runs exactly as it would without the `!`.

            **The better fix: let the compiler see the check.** Ask the question about the thing itself: `if (party.Companion is not null)`. Now the compiler can see the check, there's nothing to forgive, and there's no `!` that might one day be wrong. Most `!`s can be replaced like this, by:

            - a check on the value itself, with `is null` or `is not null`;
            - `?.` and `??`, from lesson 2.5.7;
            - an honest type: `Foe?` for a method that can find nothing;
            - a real value, so it can't be null: a starting value, a constructor, or required.

            **When ! is all right.** Only when you know something the compiler can't, and you could say why in one sentence. Even then, see whether a small change would let the compiler know it too.

            **null! in other people's code.** You'll meet properties like `public string Name { get; set; } = null!;`. It silences CS8618 with a promise that Name will be set before anyone reads it. Nothing keeps that promise. In your own code, use required (lesson 2.4.6) instead: then forgetting Name is a compile error, not a crash.

            **One character, three jobs.** `!ready`, with the `!` in front, means not (lesson 1.4.7). `a != b` means not equal. `hero!`, with the `!` after, is null-forgiving. Read which side it's on.

            **The rules:**

            1. `x!` tells the compiler x isn't null. It only changes warnings.
            2. Nothing is checked as the program runs. If x is null, using it still crashes.
            3. Prefer a real check, `?.` and `??`, an honest type or a real value.
            4. Use `!` only when you can say in one sentence why the value can't be null there.

            **Common mistakes:**

            - Adding `!` just to make a warning disappear. The warning was right, and the crash comes later, from the line you silenced.
            - `Console.ReadLine()!`. Input can run out, and then ReadLine gives back null (lesson 1.3.1), so this crashes. Use `?? ""`, or a fallback that makes sense.
            - `return null!;` in a method whose header promises a Foe. The header is lying; make it `Foe?`.
            - `!hero` when you meant `hero is null`: with the `!` in front it means not, and a Hero isn't true or false, so it's error **CS0023**.
            """,
        UnderTheHood = """
            `!` changes nothing in the compiled program. The code that runs is exactly the same with it or without it. All it does is tell null-state analysis to treat that one expression as not-null. That's exactly what makes it dangerous: it can never fail where you wrote it, only later, somewhere else, when the value really is null.

            So every `!` is a small question for whoever reads the code: why can't this be null? If the answer isn't obvious, it's a crash waiting to happen. When a program has a NullReferenceException that nobody can explain, searching the code for `!.` and `null!` is a good first step.

            There are better ways to tell the compiler what a method has checked. .NET's own methods use attributes, the square-bracket notes from lesson 1.16.4, to say things like "if this returns false, the string wasn't null". That's why, after `if (!string.IsNullOrEmpty(name))`, you can use name with no warning and no `!`. You'll meet those attributes later in the course.

            When your code has a lot of `!`s, the design is usually telling you something. A value that's "never really null" should have a type that says so, and a value that sometimes is null should be checked where it's used.
            """,
        Examples =
        [
            new WorkedExample(
                "A check the compiler can't see",
                """
                var party = new Party();
                party.Recruit(new Hero("Bram"));

                if (party.HasCompanion())
                {
                    Console.WriteLine($"{party.Companion!.Name} sets up camp.");
                }

                class Party
                {
                    public Hero? Companion { get; private set; }

                    public bool HasCompanion() => Companion is not null;

                    public void Recruit(Hero hero) => Companion = hero;
                }

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                """
                This prints `Bram sets up camp.`.

                Inside the if, Companion can't be null, because HasCompanion just said so. But the compiler only sees a method that returned true, so it would warn on Companion. The `!` tells it not to.

                **Try this:** delete `party.Recruit(new Hero("Bram"));`. The if is skipped, so nothing prints and nothing crashes. Now also change the if's condition to `true`: the `!` still silences the warning, and the program crashes. `!` never checks anything.
                """),
            new WorkedExample(
                "The better fix: check the value itself",
                """
                var party = new Party();
                party.Recruit(new Hero("Bram"));

                if (party.Companion is not null)
                {
                    Console.WriteLine($"{party.Companion.Name} sets up camp.");
                }

                Console.WriteLine($"On watch: {party.Companion?.Name ?? "nobody"}");

                class Party
                {
                    public Hero? Companion { get; private set; }

                    public bool HasCompanion() => Companion is not null;

                    public void Recruit(Hero hero) => Companion = hero;
                }

                class Hero(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                """
                This prints `Bram sets up camp.` and then `On watch: Bram`.

                The if asks about Companion itself, so null-state analysis can see the check, and `party.Companion.Name` needs no `!`. The last line doesn't need an if at all: `?.` and `??` handle the null on the spot.

                There's no `!` in this version that could ever be wrong. HasCompanion isn't even needed any more.

                **Try this:** delete the Recruit line. The if is skipped and the last line says `On watch: nobody`, with no crash.
                """),
            new WorkedExample(
                "null! or required",
                """
                var ayla = new Hero { Name = "Ayla" };
                Console.WriteLine(ayla.Name.ToUpper());

                class Hero
                {
                    public required string Name { get; init; }
                }
                """,
                """
                This prints `AYLA`.

                Older code often writes this property as `public string Name { get; set; } = null!;`. That silences CS8618, and then `var ayla = new Hero();` compiles, Name is null, and ToUpper crashes.

                With required, there's nothing to silence: C# refuses to make a Hero without a Name, so the mistake is caught before the program runs.

                **Try this:** take `{ Name = "Ayla" }` off the first line. Sharpen reports error CS9035, because a required member wasn't set.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string? title = null;
                Console.WriteLine(title!.Length);
                """,
                "What happens?",
                ["It stops with a NullReferenceException", "It prints 0", "It prints an empty line", "Error: title can't be null"],
                0,
                "The ! silences the warning, but title really is null, and ! checks nothing."),
            new PredictQuestion(
                """
                bool asleep = true;
                Console.WriteLine(!asleep);
                """,
                "What does this print?",
                ["False", "True", "asleep", "Nothing: ! needs a value after it"],
                0,
                "With the ! in front, it's the not from lesson 1.4.7. It has nothing to do with null."),
            new PredictQuestion(
                """
                var guard = new Guard();
                Console.WriteLine(guard.Name.Length);

                class Guard
                {
                    public string Name { get; set; } = null!;
                }
                """,
                "What happens?",
                ["It stops with a NullReferenceException: Name was never set", "It prints 0", "Error CS8618", "It prints 5"],
                0,
                "null! silenced CS8618 with a promise that Name would be set. Nobody set it, so it's still null."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.9.e1",
                Tier = ExerciseTier.Core,
                Title = "Let the compiler see",
                Prompt = """
                    This works, but it leans on a `!`. Change the if so it checks `party.Companion is not null` itself, and take the `!` out. It still prints:

                    ```text
                    Bram sets up camp.
                    ```
                    """,
                StarterCode = """
                    var party = new Party();
                    party.Recruit(new Hero("Bram"));

                    if (party.HasCompanion())
                    {
                        Console.WriteLine($"{party.Companion!.Name} sets up camp.");
                    }

                    class Party
                    {
                        public Hero? Companion { get; private set; }

                        public bool HasCompanion() => Companion is not null;

                        public void Recruit(Hero hero) => Companion = hero;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "Bram sets up camp.",
                MustContain = ["party.Companion is not null"],
                MustNotContain = ["!."],
                Hint = "When the if checks Companion directly, null-state analysis knows it's safe inside, and Companion.Name needs nothing extra.",
                Solution = """
                    var party = new Party();
                    party.Recruit(new Hero("Bram"));

                    if (party.Companion is not null)
                    {
                        Console.WriteLine($"{party.Companion.Name} sets up camp.");
                    }

                    class Party
                    {
                        public Hero? Companion { get; private set; }

                        public bool HasCompanion() => Companion is not null;

                        public void Recruit(Hero hero) => Companion = hero;
                    }

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.9.e2",
                Tier = ExerciseTier.Core,
                Title = "Required, not null!",
                Prompt = """
                    Write a class `Guard` whose `Name` must be set when a guard is made: `public required string Name { get; init; }`, with no `null!`. Make a guard called Tamsin with an object initializer and print her name in capitals:

                    ```text
                    TAMSIN
                    ```
                    """,
                ExpectedOutput = "TAMSIN",
                MustContain = ["public required string Name { get; init; }", "new Guard { Name = \"Tamsin\" }"],
                MustNotContain = ["null!", "TAMSIN"],
                Hint = "Look back at lesson 2.4.6 if required is hazy. Print guard.Name.ToUpper().",
                Solution = """
                    var guard = new Guard { Name = "Tamsin" };
                    Console.WriteLine(guard.Name.ToUpper());

                    class Guard
                    {
                        public required string Name { get; init; }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.9.e3",
                Tier = ExerciseTier.Core,
                Title = "A party, with no !",
                Prompt = """
                    Write a class `Hero` with a name, and a class `Party` with `public Hero? Companion { get; private set; }`, a method `Recruit(Hero hero)` and a method `Describe()` that prints who's in the party, using `?.` and `??`. Describe an empty party, recruit Wren, and describe it again, with no `!` anywhere:

                    ```text
                    Companion: nobody
                    Companion: Wren
                    ```
                    """,
                ExpectedOutput = "Companion: nobody\nCompanion: Wren",
                MustContain = ["public Hero? Companion { get; private set; }", "Companion?.Name ?? \"nobody\""],
                MustNotContain = ["!.", "Companion: Wren"],
                Hint = "Describe can be one line: Console.WriteLine($\"Companion: {Companion?.Name ?? \"nobody\"}\");.",
                Solution = """
                    var party = new Party();
                    party.Describe();

                    party.Recruit(new Hero("Wren"));
                    party.Describe();

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Party
                    {
                        public Hero? Companion { get; private set; }

                        public void Recruit(Hero hero) => Companion = hero;

                        public void Describe() => Console.WriteLine($"Companion: {Companion?.Name ?? "nobody"}");
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.9.e4",
                Tier = ExerciseTier.Core,
                Title = "Trust, then check",
                Prompt = """
                    Report trusts Find with a `!`, and the program stops with a NullReferenceException at the troll, which isn't in the bestiary. Take the `!` out, keep the answer in a `Foe?`, and check it, so the program prints:

                    ```text
                    Grey wolf: 30 health
                    No foe called troll.
                    ```
                    """,
                StarterCode = """
                    Report("wolf");
                    Report("troll");

                    void Report(string name)
                    {
                        Foe found = Bestiary.Find(name)!;
                        Console.WriteLine($"{found.Name}: {found.Health} health");
                    }

                    static class Bestiary
                    {
                        public static Foe? Find(string name) => name == "wolf" ? new Foe("Grey wolf", 30) : null;
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
                ExpectedOutput = "Grey wolf: 30 health\nNo foe called troll.",
                MustContain = ["Foe? found = Bestiary.Find(name);", "found is null"],
                MustNotContain = [")!"],
                Hint = "Find's header already says it might return null. Believe it: check found with is null, and print the second message when it is.",
                Solution = """
                    Report("wolf");
                    Report("troll");

                    void Report(string name)
                    {
                        Foe? found = Bestiary.Find(name);
                        if (found is null)
                        {
                            Console.WriteLine($"No foe called {name}.");
                            return;
                        }

                        Console.WriteLine($"{found.Name}: {found.Health} health");
                    }

                    static class Bestiary
                    {
                        public static Foe? Find(string name) => name == "wolf" ? new Foe("Grey wolf", 30) : null;
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.9.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: nicknames",
                Prompt = """
                    Without looking back, write a static class `Tavern` with a method `public static string? Nickname(string name)` that returns `Ash` for Ayla, `Boulder` for Bram, and null for anyone else. For each of Ayla and Cole, print their nickname, or that they don't have one. Use no `!`:

                    ```text
                    Ayla goes by Ash.
                    Cole has no nickname.
                    ```
                    """,
                ExpectedOutput = "Ayla goes by Ash.\nCole has no nickname.",
                MustContain = ["public static string? Nickname(string name)", "is null"],
                MustNotContain = ["!.", "!;", "goes by Ash"],
                Hint = "A switch expression with a _ => null arm. Then a method at the bottom of the program, Tell(string name), keeps the answer in a string? and checks it.",
                Solution = """
                    Tell("Ayla");
                    Tell("Cole");

                    void Tell(string name)
                    {
                        string? nickname = Tavern.Nickname(name);
                        if (nickname is null)
                        {
                            Console.WriteLine($"{name} has no nickname.");
                        }
                        else
                        {
                            Console.WriteLine($"{name} goes by {nickname}.");
                        }
                    }

                    static class Tavern
                    {
                        public static string? Nickname(string name) => name switch
                        {
                            "Ayla" => "Ash",
                            "Bram" => "Boulder",
                            _ => null,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.9.e6",
                Tier = ExerciseTier.Stretch,
                Title = "A header that tells the truth",
                Prompt = """
                    Find hides its null behind `return null!;`, so its header can promise a Foe it doesn't always have, and the caller crashes at the imp. Make the header honest: return type `Foe?`, `return null;` with no `!`, and a check in Report. It should print:

                    ```text
                    Boar: 45 health
                    No foe called imp.
                    ```
                    """,
                StarterCode = """
                    Report("boar");
                    Report("imp");

                    void Report(string name)
                    {
                        Foe found = Bestiary.Find(name);
                        Console.WriteLine($"{found.Name}: {found.Health} health");
                    }

                    static class Bestiary
                    {
                        public static Foe Find(string name)
                        {
                            if (name == "boar")
                            {
                                return new Foe("Boar", 45);
                            }

                            return null!;
                        }
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
                ExpectedOutput = "Boar: 45 health\nNo foe called imp.",
                MustContain = ["public static Foe? Find(string name)", "return null;"],
                MustNotContain = ["null!"],
                Hint = "Once Find says Foe?, the caller gets CS8602 until it checks. That warning is the point: it shows where the check belongs.",
                Solution = """
                    Report("boar");
                    Report("imp");

                    void Report(string name)
                    {
                        Foe? found = Bestiary.Find(name);
                        if (found is null)
                        {
                            Console.WriteLine($"No foe called {name}.");
                            return;
                        }

                        Console.WriteLine($"{found.Name}: {found.Health} health");
                    }

                    static class Bestiary
                    {
                        public static Foe? Find(string name)
                        {
                            if (name == "boar")
                            {
                                return new Foe("Boar", 45);
                            }

                            return null;
                        }
                    }

                    class Foe(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.9.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Sealed, or not",
                Prompt = """
                    Write a class `Letter` with a required `string From { get; init; }`, an optional `string? Seal { get; init; }`, and a method `Read()` that prints the line below. Make a letter from Wren sealed with a fox, and one from Bram with no seal. No `!` anywhere:

                    ```text
                    A letter from Wren, sealed with a fox.
                    A letter from Bram, unsealed.
                    ```
                    """,
                ExpectedOutput = "A letter from Wren, sealed with a fox.\nA letter from Bram, unsealed.",
                MustContain = ["public required string From { get; init; }", "public string? Seal { get; init; }"],
                MustNotContain = ["!.", "null!", "sealed with a fox"],
                Hint = "Read checks Seal is null and prints one line or the other. The required From is never null, so it needs no check.",
                Solution = """
                    var fromWren = new Letter { From = "Wren", Seal = "a fox" };
                    var fromBram = new Letter { From = "Bram" };

                    fromWren.Read();
                    fromBram.Read();

                    class Letter
                    {
                        public required string From { get; init; }
                        public string? Seal { get; init; }

                        public void Read()
                        {
                            if (Seal is null)
                            {
                                Console.WriteLine($"A letter from {From}, unsealed.");
                            }
                            else
                            {
                                Console.WriteLine($"A letter from {From}, sealed with {Seal}.");
                            }
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.9.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Clear the camp of !s",
                Prompt = """
                    Whoever wrote the camp code silenced every warning with `!`, and now it crashes. Remove every `!` and `null!` and fix each one honestly: `?.` and `??` with `nobody` where a tent or the watch may be empty, and a real starting value, `Unlit`, for the fire. It should print:

                    ```text
                    First tent: Ayla
                    Second tent: Bram
                    Night watch: nobody
                    The fire is unlit.
                    ```
                    """,
                StarterCode = """
                    var camp = new Camp();
                    camp.Arrive(new Hero("Ayla"));
                    camp.Arrive(new Hero("Bram"));

                    Console.WriteLine($"First tent: {camp.First!.Name}");
                    Console.WriteLine($"Second tent: {camp.Second!.Name}");
                    Console.WriteLine($"Night watch: {camp.Watch!.Name}");
                    Console.WriteLine($"The fire is {camp.Fire.ToLower()}.");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Camp
                    {
                        public Hero? First { get; private set; }
                        public Hero? Second { get; private set; }
                        public Hero? Watch { get; private set; }
                        public string Fire { get; set; } = null!;

                        public void Arrive(Hero hero)
                        {
                            if (First is null)
                            {
                                First = hero;
                            }
                            else if (Second is null)
                            {
                                Second = hero;
                            }
                            else
                            {
                                Watch = hero;
                            }
                        }
                    }
                    """,
                ExpectedOutput = "First tent: Ayla\nSecond tent: Bram\nNight watch: nobody\nThe fire is unlit.",
                MustContain = ["camp.Watch?.Name ?? \"nobody\"", "public string Fire { get; set; } = \"Unlit\";"],
                MustNotContain = ["!.", "null!"],
                Hint = "Run it after each fix: the crash moves to the next line that lied. The tents get the same ?. and ?? as the watch, even though they're full tonight.",
                Solution = """
                    var camp = new Camp();
                    camp.Arrive(new Hero("Ayla"));
                    camp.Arrive(new Hero("Bram"));

                    Console.WriteLine($"First tent: {camp.First?.Name ?? "nobody"}");
                    Console.WriteLine($"Second tent: {camp.Second?.Name ?? "nobody"}");
                    Console.WriteLine($"Night watch: {camp.Watch?.Name ?? "nobody"}");
                    Console.WriteLine($"The fire is {camp.Fire.ToLower()}.");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Camp
                    {
                        public Hero? First { get; private set; }
                        public Hero? Second { get; private set; }
                        public Hero? Watch { get; private set; }
                        public string Fire { get; set; } = "Unlit";

                        public void Arrive(Hero hero)
                        {
                            if (First is null)
                            {
                                First = hero;
                            }
                            else if (Second is null)
                            {
                                Second = hero;
                            }
                            else
                            {
                                Watch = hero;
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
                Id = "2.5.9.d1",
                Prompt = "There's no input in this check, so this should print `Welcome, stranger!`. Instead it stops with a NullReferenceException. The `!` after ReadLine promised the compiler there would always be an answer, and there isn't. Fix it with a fallback.",
                BrokenCode = """
                    string name = Console.ReadLine()!;
                    Console.WriteLine($"Welcome, {name.Trim()}!");
                    """,
                ExpectedOutput = "Welcome, stranger!",
                Hint = "Swap the ! for ?? and the name to use when ReadLine gives back null.",
                Solution = """
                    string name = Console.ReadLine() ?? "stranger";
                    Console.WriteLine($"Welcome, {name.Trim()}!");
                    """,
            },
            new DebugDrill
            {
                Id = "2.5.9.d2",
                Prompt = "This should print `TAMSIN keeps watch.`, but it stops with a NullReferenceException. `= null!` promised the guard's Name would be set, and nobody set it. Make Name required instead, so the compiler won't let anyone forget, and then give the guard her name, Tamsin, where she's made.",
                BrokenCode = """
                    var guard = new Guard();
                    Console.WriteLine($"{guard.Name.ToUpper()} keeps watch.");

                    class Guard
                    {
                        public string Name { get; init; } = null!;
                    }
                    """,
                ExpectedOutput = "TAMSIN keeps watch.",
                Hint = "public required string Name { get; init; } has no starting value at all. Then new Guard() needs { Name = \"Tamsin\" }.",
                Solution = """
                    var guard = new Guard { Name = "Tamsin" };
                    Console.WriteLine($"{guard.Name.ToUpper()} keeps watch.");

                    class Guard
                    {
                        public required string Name { get; init; }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does the ! in party.Companion!.Name do?",
                null,
                ["It tells the compiler Companion isn't null, so it doesn't warn. It checks nothing", "It checks that Companion isn't null, and skips the line if it is", "It means not", "It makes a new companion if there isn't one"],
                0,
                "The null-forgiving operator only changes the compiler's warnings. The program runs exactly the same."),
            new QuizQuestion(
                "title is null. What happens at title!.Length?",
                null,
                ["The program stops with a NullReferenceException", "It gives 0", "It gives null", "The compiler refuses to build it"],
                0,
                "! never checks. With nothing there, reading Length crashes, just as it would without the !."),
            new QuizQuestion(
                "if (party.HasCompanion()) is followed by party.Companion.Name, which gets CS8602. What's the best fix?",
                null,
                ["Check the value itself: if (party.Companion is not null)", "Write party.Companion!.Name", "Make Companion a plain Hero and set it to null!", "Turn the warning off"],
                0,
                "When the check is on the value itself, null-state analysis can see it, and no ! is needed that might one day be wrong."),
            new QuizQuestion(
                "What does = null!; on a string property do?",
                null,
                ["It silences CS8618 with a promise that the property will be set before it's read. Nothing keeps the promise", "It makes the property required", "It gives the property an empty string", "It stops the property ever being null"],
                0,
                "The property really starts as null. Making it required gets the compiler to keep the promise for you."),
            new QuizQuestion(
                "Which of these is the not from lesson 1.4.7?",
                null,
                ["!ready", "hero!", "hero!.Name", "null!"],
                0,
                "With the ! in front, it's not. With the ! after a value, it's the null-forgiving operator."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.9.c1", "What is the null-forgiving operator?", "An ! after a value, telling the compiler it isn't null. It silences the warning but checks nothing."),
            new RecapCard("2.5.9.c2", "What happens if a value you marked with ! really is null?", "Using it still crashes with a NullReferenceException, at the line you marked."),
            new RecapCard("2.5.9.c3", "What should you try before using !?", "A check on the value itself, ?. and ??, an honest ? type, or a real value: a starting value, a constructor or required."),
            new RecapCard("2.5.9.c4", "When is ! acceptable?", "When you know something the compiler can't see, and can say in one sentence why the value can't be null there."),
        ],
    };

    private static LessonContent ProjectThePartyWithEmptySlots() => new()
    {
        LessonId = "2.5.10",
        Concept = """
            **What you'll build:** the party screen for an Emberfall dungeon. A dungeon takes the hero and two companions, so the party has a leader, Ayla, and two slots that start empty. The player types commands to hire companions from the tavern, dismiss them, give orders, survive an ambush and rest, and the party screen shows each slot, or `(empty)`.

            It uses the whole unit, and no new C#: references to the same companions from the party, the tavern and the commands; null for an empty slot and for a name nobody answers to; `int?` for a free slot that might not exist; `Companion?` properties and return values; `?.` and `??` to show and count slots; `??=` and assignment through `?.` for orders; and not a single `!`.

            **A sample run.** The program prints `> ` before reading each command, so each answer appears after it, the way the checks see the output. If the player types `party`, `hire bram`, `hire wren`, `hire cole`, `order protect`, `ambush`, `dismiss bram`, `hire cole`, `rest`, `party`, `hire ghost`, `dance` and `quit`, it prints:

            ```text
            THE PARTY: hire, dismiss, order, ambush, rest, party, quit
            > Leader: Ayla
            Slot 1: (empty)
            Slot 2: (empty)
            > Bram the guardian joins in slot 1.
            > Wren the cleric joins in slot 2.
            > The party is full. Cole stays at the tavern.
            > Orders for the party: protect.
            > An ambush! Each companion takes 30 damage.
            > Bram leaves the party.
            > Cole the ranger joins in slot 1.
            > The party rests. Anyone without orders will hold.
            > Leader: Ayla
            Slot 1: Cole the ranger, 100/100 health, hold
            Slot 2: Wren the cleric, 90/90 health, protect
            > Nobody called ghost drinks at the tavern.
            > Unknown command.
            > The party sets out. Companions: 2, health between them: 190.
            ```

            **The pieces:**

            - A companion has a name, a role, a maximum health, a health and orders. Orders are a `string?`: null means the companion is awaiting orders.
            - The tavern hires by a word: `bram` is a guardian with 120 health, `wren` a cleric with 90, and `cole` a ranger with 100. Any other word hires nobody.
            - The party has a leader's name and two slots, `First` and `Second`, each a `Companion?` that's null while empty. A newcomer takes the first free slot. Dismissing someone empties their slot. An ambush hits everyone present for 30. Resting heals everyone present to full, and anyone without orders is given `hold`.
            - The commands check the player's words, which might be missing, and print what happened.

            **The plan:**

            1. The companion, with orders that may be missing.
            2. The tavern, which can hire nobody.
            3. The party, with two empty slots.
            4. Filling the first free slot, and the hire command.
            5. Finding and dismissing a companion, and the dismiss command.
            6. Orders, ambushes and rest, for whoever is there.
            7. The player's commands, read in a loop, and the count when the party sets out.
            8. The last commands: the finished party screen.

            Steps 1 to 6 test the classes with a few calls written at the top of the program, each chosen to try something on purpose, such as a full party or a name nobody has. Step 7 swaps them for the player. Each step starts from your code for the step before.
            """,
        UnderTheHood = """
            **Start with the data.** A companion is the smallest piece and needs nothing else, so it comes first. Then the tavern, which only makes companions. Then the party, which holds them. Each piece can be tested on its own before the next one needs it.

            **For every ?, ask what happens when it's null.** The party has five places where null is a real answer: an empty first slot, an empty second slot, a companion with no orders, a name the tavern doesn't know, and a command typed without a name. Before writing each method, decide what null should mean there. An empty slot shows as `(empty)` and counts as no health; a missing name gets a short message. The compiler's warnings help: if one appears, it's pointing at a null you haven't decided about yet. Fix it with a check, `?.` or `??`, never with `!`.

            **Test the awkward cases first.** The happy path, where everyone you ask for is there, almost always works. Bugs hide in the edges: hiring into a full party, dismissing the same companion twice, dismissing from slot 2 while slot 1 is empty, a name nobody has. The calls at the top of steps 4 to 6 try those on purpose. Work out by hand what each should print before you run it.

            **Keep the references straight.** The party, the tavern's new companion and the command all point at the same companion object, so an order given through the party is the companion's own order. Dismissing compares references with `==`: it asks whether the companion found is the very one in slot 1.

            **Then the player.** The top of the program only reads words, passes them on and prints. ReadLine's null means the input has run out, and the loop treats it as quit.
            """,
        Examples =
        [
            new WorkedExample(
                "A rack with two hooks",
                """
                var rack = new Rack();
                rack.Show();

                rack.Hang(new Cloak("wool cloak"));
                rack.Hang(new Cloak("oilskin"));
                rack.Hang(new Cloak("fur cape"));
                rack.Show();

                class Cloak(string name)
                {
                    public string Name { get; } = name;
                }

                class Rack
                {
                    public Cloak? Left { get; private set; }
                    public Cloak? Right { get; private set; }

                    public void Hang(Cloak cloak)
                    {
                        if (Left is null)
                        {
                            Left = cloak;
                        }
                        else if (Right is null)
                        {
                            Right = cloak;
                        }
                        else
                        {
                            Console.WriteLine($"No hook left for the {cloak.Name}.");
                        }
                    }

                    public void Show() => Console.WriteLine($"Left: {Left?.Name ?? "(empty)"} | Right: {Right?.Name ?? "(empty)"}");
                }
                """,
                """
                This prints:

                ```text
                Left: (empty) | Right: (empty)
                No hook left for the fur cape.
                Left: wool cloak | Right: oilskin
                ```

                The rack has two `Cloak?` hooks, null while empty. Hang fills the first free one, and Show uses `?.` and `??` so an empty hook prints as `(empty)` instead of crashing. The party has the same shape, with more to do.

                **Try this:** add a method `Take()` that takes the cloak off the left hook, sets Left to null, and returns it as a `Cloak?`.
                """),
            new WorkedExample(
                "Commands until the input runs out",
                """
                int torches = 0;
                Console.WriteLine("THE STORE: buy, count, quit");

                bool shopping = true;
                while (shopping)
                {
                    Console.Write("> ");
                    string[] words = (Console.ReadLine() ?? "quit").Trim().ToLower().Split(' ');
                    string? item = words.Length > 1 ? words[1] : null;

                    switch (words[0])
                    {
                        case "buy":
                            Console.WriteLine(item is null ? "Buy what?" : $"You buy a {item}.");
                            if (item == "torch")
                            {
                                torches++;
                            }

                            break;
                        case "count":
                            Console.WriteLine($"Torches: {torches}");
                            break;
                        case "quit":
                            shopping = false;
                            break;
                        default:
                            Console.WriteLine("Unknown command.");
                            break;
                    }
                }

                Console.WriteLine("You leave the store.");
                """,
                """
                If you type `buy torch`, `buy`, `count` and `quit`, it prints:

                ```text
                THE STORE: buy, count, quit
                > You buy a torch.
                > Buy what?
                > Torches: 1
                > You leave the store.
                ```

                Each command is split into words. The first word picks the case; the second, if there is one, is the item, and it's null when the player typed only one word. `?? "quit"` means that when there's nothing more to read, the loop ends instead of crashing on null.

                `Console.Write("> ")` prints the prompt without a line break, so the store's answer appears on the same line.

                **Try this:** type `buy` on its own and look at item: it's null, and the conditional operator checks it before it's used.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                string[] words = "order protect".Split(' ');
                string? argument = words.Length > 1 ? words[1] : null;
                Console.WriteLine(argument ?? "nothing");
                """,
                "What does this print?",
                ["protect", "order", "nothing", "order protect"],
                0,
                "Split makes two words, so words[1] is protect. With only one word, argument would be null, and ?? would give nothing."),
            new PredictQuestion(
                """
                Companion? first = null;
                Console.WriteLine(first?.Name.ToLower() == "bram");

                class Companion(string name)
                {
                    public string Name { get; } = name;
                }
                """,
                "What does this print?",
                ["False", "True", "Nothing: it stops with a NullReferenceException", "null"],
                0,
                "first is null, so the whole chain short-circuits to null, and null == \"bram\" is false. That's how the party's Find can look in an empty slot safely."),
            new PredictQuestion(
                """
                int? slot = null;
                Console.WriteLine(slot is null ? "The party is full." : $"Joins in slot {slot}.");
                """,
                "What does this print?",
                ["The party is full.", "Joins in slot .", "Joins in slot 0.", "Nothing: slot has no value"],
                0,
                "slot is null, so the conditional operator takes its first branch. null means there's no free slot, which is different from slot 0."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.5.10.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the companion",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The party with empty slots`. Write a class `Companion` with a primary constructor that takes a name, a role and a maximum health. Give it read-only `Name`, `Role` and `MaxHealth`, a `Health` with a private set that starts at the maximum, a `public string? Orders { get; set; }` that's null until orders are given, and a method `Describe()` that returns the line below, with `awaiting orders` when Orders is null.

                    Make Bram, a guardian with 120 health, and print his line. Then give him the order `protect` and print it again:

                    ```text
                    Bram the guardian, 120/120 health, awaiting orders
                    Bram the guardian, 120/120 health, protect
                    ```
                    """,
                ExpectedOutput = "Bram the guardian, 120/120 health, awaiting orders\nBram the guardian, 120/120 health, protect",
                MustContain = ["// The party with empty slots", "public string? Orders { get; set; }", "Orders ?? \"awaiting orders\""],
                MustNotContain = ["120/120", "!."],
                Hint = "Describe can be one line with => and a $ string. Inside it, {Orders ?? \"awaiting orders\"} handles the null.",
                Solution = """
                    // The party with empty slots
                    var bram = new Companion("Bram", "guardian", 120);
                    Console.WriteLine(bram.Describe());

                    bram.Orders = "protect";
                    Console.WriteLine(bram.Describe());

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.10.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: the tavern",
                Prompt = """
                    Add a static class `Tavern` with `public static Companion? Hire(string name)`. It uses a switch expression: `bram` is a guardian with 120 health, `wren` a cleric with 90, `cole` a ranger with 100, and any other word gives null.

                    Replace the lines at the top, under the comment, with a test that hires `wren` and `ghost`, printing each one's line with `?.`, or `Nobody by that name.`:

                    ```text
                    Wren the cleric, 90/90 health, awaiting orders
                    Nobody by that name.
                    ```
                    """,
                StarterCode = """
                    // The party with empty slots
                    var bram = new Companion("Bram", "guardian", 120);
                    Console.WriteLine(bram.Describe());

                    bram.Orders = "protect";
                    Console.WriteLine(bram.Describe());

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }
                    """,
                ExpectedOutput = "Wren the cleric, 90/90 health, awaiting orders\nNobody by that name.",
                MustContain = ["public static Companion? Hire(string name)", "_ => null", "Tavern.Hire(\"ghost\")?.Describe() ??"],
                MustNotContain = ["90/90", "!."],
                Hint = "Console.WriteLine(Tavern.Hire(\"wren\")?.Describe() ?? \"Nobody by that name.\"); does the whole test for one word.",
                Solution = """
                    // The party with empty slots
                    Console.WriteLine(Tavern.Hire("wren")?.Describe() ?? "Nobody by that name.");
                    Console.WriteLine(Tavern.Hire("ghost")?.Describe() ?? "Nobody by that name.");

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.10.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: two empty slots",
                Prompt = """
                    Add a class `Party` with a primary constructor that takes the leader's name, a read-only `Leader`, and two slots: `public Companion? First { get; private set; }` and `Second`, the same. Give it a method `Show()` that prints the leader and both slots, with `(empty)` for an empty one, using `?.` and `??`.

                    Replace the test at the top with a new party led by Ayla, and show it:

                    ```text
                    Leader: Ayla
                    Slot 1: (empty)
                    Slot 2: (empty)
                    ```
                    """,
                StarterCode = """
                    // The party with empty slots
                    Console.WriteLine(Tavern.Hire("wren")?.Describe() ?? "Nobody by that name.");
                    Console.WriteLine(Tavern.Hire("ghost")?.Describe() ?? "Nobody by that name.");

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }
                    """,
                ExpectedOutput = "Leader: Ayla\nSlot 1: (empty)\nSlot 2: (empty)",
                MustContain = ["public Companion? First { get; private set; }", "public Companion? Second { get; private set; }", "First?.Describe() ?? \"(empty)\""],
                MustNotContain = ["Slot 1: (empty)", "!."],
                Hint = "The slots need no starting value: a Companion? property starts as null, which is exactly what an empty slot is.",
                Solution = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    party.Show();

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.10.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the first free slot",
                Prompt = """
                    Give Party two methods:

                    - `public int? FreeSlot()`: 1 if the first slot is empty, otherwise 2 if the second is, otherwise null.
                    - `public int? Recruit(Companion newcomer)`: puts the newcomer in the free slot and returns its number, or returns null if the party is full.

                    Add a static class `Commands` with `public static void Hire(Party party, string? name)`. It prints `Hire whom?` for a null name, the tavern's message for a name nobody has, and either the full-party message or the joining message, as below.

                    Replace the test with one that hires `bram`, `wren`, `cole` and `ghost`, then shows the party:

                    ```text
                    Bram the guardian joins in slot 1.
                    Wren the cleric joins in slot 2.
                    The party is full. Cole stays at the tavern.
                    Nobody called ghost drinks at the tavern.
                    Leader: Ayla
                    Slot 1: Bram the guardian, 120/120 health, awaiting orders
                    Slot 2: Wren the cleric, 90/90 health, awaiting orders
                    ```
                    """,
                StarterCode = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    party.Show();

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }
                    }
                    """,
                ExpectedOutput = "Bram the guardian joins in slot 1.\nWren the cleric joins in slot 2.\nThe party is full. Cole stays at the tavern.\nNobody called ghost drinks at the tavern.\nLeader: Ayla\nSlot 1: Bram the guardian, 120/120 health, awaiting orders\nSlot 2: Wren the cleric, 90/90 health, awaiting orders",
                MustContain = ["public int? FreeSlot()", "public int? Recruit(Companion newcomer)", "public static void Hire(Party party, string? name)"],
                MustNotContain = ["joins in slot 1", "!."],
                Hint = "Hire is a row of guard clauses: one for a null name, one for a null from the tavern, one for a null slot. Whatever is left is a companion joining.",
                Solution = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    Commands.Hire(party, "bram");
                    Commands.Hire(party, "wren");
                    Commands.Hire(party, "cole");
                    Commands.Hire(party, "ghost");
                    party.Show();

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }

                        public int? FreeSlot()
                        {
                            if (First is null)
                            {
                                return 1;
                            }

                            if (Second is null)
                            {
                                return 2;
                            }

                            return null;
                        }

                        public int? Recruit(Companion newcomer)
                        {
                            int? slot = FreeSlot();
                            if (slot == 1)
                            {
                                First = newcomer;
                            }
                            else if (slot == 2)
                            {
                                Second = newcomer;
                            }

                            return slot;
                        }
                    }

                    static class Commands
                    {
                        public static void Hire(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Hire whom?");
                                return;
                            }

                            Companion? newcomer = Tavern.Hire(name);
                            if (newcomer is null)
                            {
                                Console.WriteLine($"Nobody called {name} drinks at the tavern.");
                                return;
                            }

                            int? slot = party.Recruit(newcomer);
                            if (slot is null)
                            {
                                Console.WriteLine($"The party is full. {newcomer.Name} stays at the tavern.");
                                return;
                            }

                            Console.WriteLine($"{newcomer.Name} the {newcomer.Role} joins in slot {slot}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.10.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: dismissing a companion",
                Prompt = """
                    Give Party two more methods:

                    - `public Companion? Find(string name)`: the companion in either slot whose name, in lower case, matches, or null. Use `?.`, so an empty slot is safe to look in.
                    - `public Companion? Dismiss(string name)`: finds the companion, empties their slot, and returns them, or returns null if nobody matched. Work out which slot to empty by comparing references with `==`.

                    Add `public static void Dismiss(Party party, string? name)` to Commands, with messages as below. Replace the test with this one, which dismisses Bram twice and then lets Cole take the slot he left:

                    ```text
                    Bram the guardian joins in slot 1.
                    Wren the cleric joins in slot 2.
                    Bram leaves the party.
                    Nobody called bram is in the party.
                    Cole the ranger joins in slot 1.
                    Leader: Ayla
                    Slot 1: Cole the ranger, 100/100 health, awaiting orders
                    Slot 2: Wren the cleric, 90/90 health, awaiting orders
                    ```
                    """,
                StarterCode = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    Commands.Hire(party, "bram");
                    Commands.Hire(party, "wren");
                    Commands.Hire(party, "cole");
                    Commands.Hire(party, "ghost");
                    party.Show();

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }

                        public int? FreeSlot()
                        {
                            if (First is null)
                            {
                                return 1;
                            }

                            if (Second is null)
                            {
                                return 2;
                            }

                            return null;
                        }

                        public int? Recruit(Companion newcomer)
                        {
                            int? slot = FreeSlot();
                            if (slot == 1)
                            {
                                First = newcomer;
                            }
                            else if (slot == 2)
                            {
                                Second = newcomer;
                            }

                            return slot;
                        }
                    }

                    static class Commands
                    {
                        public static void Hire(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Hire whom?");
                                return;
                            }

                            Companion? newcomer = Tavern.Hire(name);
                            if (newcomer is null)
                            {
                                Console.WriteLine($"Nobody called {name} drinks at the tavern.");
                                return;
                            }

                            int? slot = party.Recruit(newcomer);
                            if (slot is null)
                            {
                                Console.WriteLine($"The party is full. {newcomer.Name} stays at the tavern.");
                                return;
                            }

                            Console.WriteLine($"{newcomer.Name} the {newcomer.Role} joins in slot {slot}.");
                        }
                    }
                    """,
                ExpectedOutput = "Bram the guardian joins in slot 1.\nWren the cleric joins in slot 2.\nBram leaves the party.\nNobody called bram is in the party.\nCole the ranger joins in slot 1.\nLeader: Ayla\nSlot 1: Cole the ranger, 100/100 health, awaiting orders\nSlot 2: Wren the cleric, 90/90 health, awaiting orders",
                MustContain = ["public Companion? Find(string name)", "public Companion? Dismiss(string name)", "First?.Name.ToLower() == name", "leaving == First"],
                MustNotContain = ["Bram leaves", "!."],
                Hint = "Find: if (First?.Name.ToLower() == name) return First;, and the same for Second. In Dismiss, after a guard for null, leaving == First says whether it was slot 1.",
                Solution = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    Commands.Hire(party, "bram");
                    Commands.Hire(party, "wren");
                    Commands.Dismiss(party, "bram");
                    Commands.Dismiss(party, "bram");
                    Commands.Hire(party, "cole");
                    party.Show();

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }

                        public int? FreeSlot()
                        {
                            if (First is null)
                            {
                                return 1;
                            }

                            if (Second is null)
                            {
                                return 2;
                            }

                            return null;
                        }

                        public int? Recruit(Companion newcomer)
                        {
                            int? slot = FreeSlot();
                            if (slot == 1)
                            {
                                First = newcomer;
                            }
                            else if (slot == 2)
                            {
                                Second = newcomer;
                            }

                            return slot;
                        }

                        public Companion? Find(string name)
                        {
                            if (First?.Name.ToLower() == name)
                            {
                                return First;
                            }

                            if (Second?.Name.ToLower() == name)
                            {
                                return Second;
                            }

                            return null;
                        }

                        public Companion? Dismiss(string name)
                        {
                            Companion? leaving = Find(name);
                            if (leaving is null)
                            {
                                return null;
                            }

                            if (leaving == First)
                            {
                                First = null;
                            }
                            else
                            {
                                Second = null;
                            }

                            return leaving;
                        }
                    }

                    static class Commands
                    {
                        public static void Hire(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Hire whom?");
                                return;
                            }

                            Companion? newcomer = Tavern.Hire(name);
                            if (newcomer is null)
                            {
                                Console.WriteLine($"Nobody called {name} drinks at the tavern.");
                                return;
                            }

                            int? slot = party.Recruit(newcomer);
                            if (slot is null)
                            {
                                Console.WriteLine($"The party is full. {newcomer.Name} stays at the tavern.");
                                return;
                            }

                            Console.WriteLine($"{newcomer.Name} the {newcomer.Role} joins in slot {slot}.");
                        }

                        public static void Dismiss(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Dismiss whom?");
                                return;
                            }

                            Companion? leaving = party.Dismiss(name);
                            if (leaving is null)
                            {
                                Console.WriteLine($"Nobody called {name} is in the party.");
                                return;
                            }

                            Console.WriteLine($"{leaving.Name} leaves the party.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.10.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: orders, ambushes and rest",
                Prompt = """
                    Give Companion two methods: `TakeHit(int damage)`, which never takes Health below 0, and `Rest()`, which restores full health and uses `??=` to give the order `hold` to a companion who has none.

                    Give Party three methods that act on whoever is there, using `?.` and no if: `Order(string stance)` sets both slots' Orders, `Ambush(int damage)` hits both, and `Rest()` rests both. Add `public static void Order(Party party, string? stance)` to Commands, which prints `Order what? protect, hold or unleash` for null, and otherwise gives the order and prints it.

                    Replace the test with this one. Bram is ordered and ambushed before Wren joins, so only he is hurt and only he has orders until the rest:

                    ```text
                    Bram the guardian joins in slot 1.
                    Orders for the party: protect.
                    Wren the cleric joins in slot 2.
                    Leader: Ayla
                    Slot 1: Bram the guardian, 90/120 health, protect
                    Slot 2: Wren the cleric, 90/90 health, awaiting orders
                    Leader: Ayla
                    Slot 1: Bram the guardian, 120/120 health, protect
                    Slot 2: Wren the cleric, 90/90 health, hold
                    ```
                    """,
                StarterCode = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    Commands.Hire(party, "bram");
                    Commands.Hire(party, "wren");
                    Commands.Dismiss(party, "bram");
                    Commands.Dismiss(party, "bram");
                    Commands.Hire(party, "cole");
                    party.Show();

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }

                        public int? FreeSlot()
                        {
                            if (First is null)
                            {
                                return 1;
                            }

                            if (Second is null)
                            {
                                return 2;
                            }

                            return null;
                        }

                        public int? Recruit(Companion newcomer)
                        {
                            int? slot = FreeSlot();
                            if (slot == 1)
                            {
                                First = newcomer;
                            }
                            else if (slot == 2)
                            {
                                Second = newcomer;
                            }

                            return slot;
                        }

                        public Companion? Find(string name)
                        {
                            if (First?.Name.ToLower() == name)
                            {
                                return First;
                            }

                            if (Second?.Name.ToLower() == name)
                            {
                                return Second;
                            }

                            return null;
                        }

                        public Companion? Dismiss(string name)
                        {
                            Companion? leaving = Find(name);
                            if (leaving is null)
                            {
                                return null;
                            }

                            if (leaving == First)
                            {
                                First = null;
                            }
                            else
                            {
                                Second = null;
                            }

                            return leaving;
                        }
                    }

                    static class Commands
                    {
                        public static void Hire(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Hire whom?");
                                return;
                            }

                            Companion? newcomer = Tavern.Hire(name);
                            if (newcomer is null)
                            {
                                Console.WriteLine($"Nobody called {name} drinks at the tavern.");
                                return;
                            }

                            int? slot = party.Recruit(newcomer);
                            if (slot is null)
                            {
                                Console.WriteLine($"The party is full. {newcomer.Name} stays at the tavern.");
                                return;
                            }

                            Console.WriteLine($"{newcomer.Name} the {newcomer.Role} joins in slot {slot}.");
                        }

                        public static void Dismiss(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Dismiss whom?");
                                return;
                            }

                            Companion? leaving = party.Dismiss(name);
                            if (leaving is null)
                            {
                                Console.WriteLine($"Nobody called {name} is in the party.");
                                return;
                            }

                            Console.WriteLine($"{leaving.Name} leaves the party.");
                        }
                    }
                    """,
                ExpectedOutput = "Bram the guardian joins in slot 1.\nOrders for the party: protect.\nWren the cleric joins in slot 2.\nLeader: Ayla\nSlot 1: Bram the guardian, 90/120 health, protect\nSlot 2: Wren the cleric, 90/90 health, awaiting orders\nLeader: Ayla\nSlot 1: Bram the guardian, 120/120 health, protect\nSlot 2: Wren the cleric, 90/90 health, hold",
                MustContain = ["Orders ??= \"hold\";", "First?.Orders = stance;", "Second?.Orders = stance;", "First?.TakeHit(damage);", "First?.Rest();"],
                MustNotContain = ["90/120", "!."],
                Hint = "The order happens before Wren joins, so Second?.Orders = stance; quietly does nothing for her slot. At the rest, ??= only fills Orders that are still null, so Bram keeps protect.",
                Solution = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    Commands.Hire(party, "bram");
                    Commands.Order(party, "protect");
                    party.Ambush(30);
                    Commands.Hire(party, "wren");
                    party.Show();

                    party.Rest();
                    party.Show();

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Rest()
                        {
                            Health = MaxHealth;
                            Orders ??= "hold";
                        }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }

                        public int? FreeSlot()
                        {
                            if (First is null)
                            {
                                return 1;
                            }

                            if (Second is null)
                            {
                                return 2;
                            }

                            return null;
                        }

                        public int? Recruit(Companion newcomer)
                        {
                            int? slot = FreeSlot();
                            if (slot == 1)
                            {
                                First = newcomer;
                            }
                            else if (slot == 2)
                            {
                                Second = newcomer;
                            }

                            return slot;
                        }

                        public Companion? Find(string name)
                        {
                            if (First?.Name.ToLower() == name)
                            {
                                return First;
                            }

                            if (Second?.Name.ToLower() == name)
                            {
                                return Second;
                            }

                            return null;
                        }

                        public Companion? Dismiss(string name)
                        {
                            Companion? leaving = Find(name);
                            if (leaving is null)
                            {
                                return null;
                            }

                            if (leaving == First)
                            {
                                First = null;
                            }
                            else
                            {
                                Second = null;
                            }

                            return leaving;
                        }

                        public void Order(string stance)
                        {
                            First?.Orders = stance;
                            Second?.Orders = stance;
                        }

                        public void Ambush(int damage)
                        {
                            First?.TakeHit(damage);
                            Second?.TakeHit(damage);
                        }

                        public void Rest()
                        {
                            First?.Rest();
                            Second?.Rest();
                        }
                    }

                    static class Commands
                    {
                        public static void Hire(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Hire whom?");
                                return;
                            }

                            Companion? newcomer = Tavern.Hire(name);
                            if (newcomer is null)
                            {
                                Console.WriteLine($"Nobody called {name} drinks at the tavern.");
                                return;
                            }

                            int? slot = party.Recruit(newcomer);
                            if (slot is null)
                            {
                                Console.WriteLine($"The party is full. {newcomer.Name} stays at the tavern.");
                                return;
                            }

                            Console.WriteLine($"{newcomer.Name} the {newcomer.Role} joins in slot {slot}.");
                        }

                        public static void Dismiss(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Dismiss whom?");
                                return;
                            }

                            Companion? leaving = party.Dismiss(name);
                            if (leaving is null)
                            {
                                Console.WriteLine($"Nobody called {name} is in the party.");
                                return;
                            }

                            Console.WriteLine($"{leaving.Name} leaves the party.");
                        }

                        public static void Order(Party party, string? stance)
                        {
                            if (stance is null)
                            {
                                Console.WriteLine("Order what? protect, hold or unleash");
                                return;
                            }

                            party.Order(stance);
                            Console.WriteLine($"Orders for the party: {stance}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.10.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: the player's commands",
                Prompt = """
                    Give Party two computed properties: `Count`, how many slots are filled, and `CompanionHealth`, the health of everyone present added up, with an empty slot counting as 0.

                    Replace the test at the top with the player's loop. Print the header line, then, until the player quits, print `> ` with Console.Write, read a line, and split it into words. Use `Console.ReadLine() ?? "quit"`, so running out of input quits. The second word, if there is one, is the argument; otherwise the argument is null. A switch on the first word handles `hire`, `dismiss`, `party` and `quit`, and anything else is `Unknown command.`. When the loop ends, print the count and the health.

                    If the player types `hire bram`, `hire wren`, `dismiss wren`, `party`, `dance` and `quit`, it prints:

                    ```text
                    THE PARTY: hire, dismiss, party, quit
                    > Bram the guardian joins in slot 1.
                    > Wren the cleric joins in slot 2.
                    > Wren leaves the party.
                    > Leader: Ayla
                    Slot 1: Bram the guardian, 120/120 health, awaiting orders
                    Slot 2: (empty)
                    > Unknown command.
                    > The party sets out. Companions: 1, health between them: 120.
                    ```
                    """,
                StarterCode = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    Commands.Hire(party, "bram");
                    Commands.Order(party, "protect");
                    party.Ambush(30);
                    Commands.Hire(party, "wren");
                    party.Show();

                    party.Rest();
                    party.Show();

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Rest()
                        {
                            Health = MaxHealth;
                            Orders ??= "hold";
                        }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }

                        public int? FreeSlot()
                        {
                            if (First is null)
                            {
                                return 1;
                            }

                            if (Second is null)
                            {
                                return 2;
                            }

                            return null;
                        }

                        public int? Recruit(Companion newcomer)
                        {
                            int? slot = FreeSlot();
                            if (slot == 1)
                            {
                                First = newcomer;
                            }
                            else if (slot == 2)
                            {
                                Second = newcomer;
                            }

                            return slot;
                        }

                        public Companion? Find(string name)
                        {
                            if (First?.Name.ToLower() == name)
                            {
                                return First;
                            }

                            if (Second?.Name.ToLower() == name)
                            {
                                return Second;
                            }

                            return null;
                        }

                        public Companion? Dismiss(string name)
                        {
                            Companion? leaving = Find(name);
                            if (leaving is null)
                            {
                                return null;
                            }

                            if (leaving == First)
                            {
                                First = null;
                            }
                            else
                            {
                                Second = null;
                            }

                            return leaving;
                        }

                        public void Order(string stance)
                        {
                            First?.Orders = stance;
                            Second?.Orders = stance;
                        }

                        public void Ambush(int damage)
                        {
                            First?.TakeHit(damage);
                            Second?.TakeHit(damage);
                        }

                        public void Rest()
                        {
                            First?.Rest();
                            Second?.Rest();
                        }
                    }

                    static class Commands
                    {
                        public static void Hire(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Hire whom?");
                                return;
                            }

                            Companion? newcomer = Tavern.Hire(name);
                            if (newcomer is null)
                            {
                                Console.WriteLine($"Nobody called {name} drinks at the tavern.");
                                return;
                            }

                            int? slot = party.Recruit(newcomer);
                            if (slot is null)
                            {
                                Console.WriteLine($"The party is full. {newcomer.Name} stays at the tavern.");
                                return;
                            }

                            Console.WriteLine($"{newcomer.Name} the {newcomer.Role} joins in slot {slot}.");
                        }

                        public static void Dismiss(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Dismiss whom?");
                                return;
                            }

                            Companion? leaving = party.Dismiss(name);
                            if (leaving is null)
                            {
                                Console.WriteLine($"Nobody called {name} is in the party.");
                                return;
                            }

                            Console.WriteLine($"{leaving.Name} leaves the party.");
                        }

                        public static void Order(Party party, string? stance)
                        {
                            if (stance is null)
                            {
                                Console.WriteLine("Order what? protect, hold or unleash");
                                return;
                            }

                            party.Order(stance);
                            Console.WriteLine($"Orders for the party: {stance}.");
                        }
                    }
                    """,
                ExpectedOutput = "THE PARTY: hire, dismiss, party, quit\n> Bram the guardian joins in slot 1.\n> Wren the cleric joins in slot 2.\n> Wren leaves the party.\n> Leader: Ayla\nSlot 1: Bram the guardian, 120/120 health, awaiting orders\nSlot 2: (empty)\n> Unknown command.\n> The party sets out. Companions: 1, health between them: 120.",
                Input = ["hire bram", "hire wren", "dismiss wren", "party", "dance", "quit"],
                MustContain = ["public int CompanionHealth =>", "Console.ReadLine() ?? \"quit\"", "case \"dismiss\":"],
                MustNotContain = ["Companions: 1", "!."],
                Hint = "CompanionHealth is (First?.Health ?? 0) + (Second?.Health ?? 0). In the loop, string? argument = words.Length > 1 ? words[1] : null;, and a bool playing ends the while when quit is typed.",
                Solution = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    Console.WriteLine("THE PARTY: hire, dismiss, party, quit");

                    bool playing = true;
                    while (playing)
                    {
                        Console.Write("> ");
                        string[] words = (Console.ReadLine() ?? "quit").Trim().ToLower().Split(' ');
                        string? argument = words.Length > 1 ? words[1] : null;

                        switch (words[0])
                        {
                            case "hire":
                                Commands.Hire(party, argument);
                                break;
                            case "dismiss":
                                Commands.Dismiss(party, argument);
                                break;
                            case "party":
                                party.Show();
                                break;
                            case "quit":
                                playing = false;
                                break;
                            default:
                                Console.WriteLine("Unknown command.");
                                break;
                        }
                    }

                    Console.WriteLine($"The party sets out. Companions: {party.Count}, health between them: {party.CompanionHealth}.");

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Rest()
                        {
                            Health = MaxHealth;
                            Orders ??= "hold";
                        }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }
                        public int Count => (First is null ? 0 : 1) + (Second is null ? 0 : 1);
                        public int CompanionHealth => (First?.Health ?? 0) + (Second?.Health ?? 0);

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }

                        public int? FreeSlot()
                        {
                            if (First is null)
                            {
                                return 1;
                            }

                            if (Second is null)
                            {
                                return 2;
                            }

                            return null;
                        }

                        public int? Recruit(Companion newcomer)
                        {
                            int? slot = FreeSlot();
                            if (slot == 1)
                            {
                                First = newcomer;
                            }
                            else if (slot == 2)
                            {
                                Second = newcomer;
                            }

                            return slot;
                        }

                        public Companion? Find(string name)
                        {
                            if (First?.Name.ToLower() == name)
                            {
                                return First;
                            }

                            if (Second?.Name.ToLower() == name)
                            {
                                return Second;
                            }

                            return null;
                        }

                        public Companion? Dismiss(string name)
                        {
                            Companion? leaving = Find(name);
                            if (leaving is null)
                            {
                                return null;
                            }

                            if (leaving == First)
                            {
                                First = null;
                            }
                            else
                            {
                                Second = null;
                            }

                            return leaving;
                        }

                        public void Order(string stance)
                        {
                            First?.Orders = stance;
                            Second?.Orders = stance;
                        }

                        public void Ambush(int damage)
                        {
                            First?.TakeHit(damage);
                            Second?.TakeHit(damage);
                        }

                        public void Rest()
                        {
                            First?.Rest();
                            Second?.Rest();
                        }
                    }

                    static class Commands
                    {
                        public static void Hire(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Hire whom?");
                                return;
                            }

                            Companion? newcomer = Tavern.Hire(name);
                            if (newcomer is null)
                            {
                                Console.WriteLine($"Nobody called {name} drinks at the tavern.");
                                return;
                            }

                            int? slot = party.Recruit(newcomer);
                            if (slot is null)
                            {
                                Console.WriteLine($"The party is full. {newcomer.Name} stays at the tavern.");
                                return;
                            }

                            Console.WriteLine($"{newcomer.Name} the {newcomer.Role} joins in slot {slot}.");
                        }

                        public static void Dismiss(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Dismiss whom?");
                                return;
                            }

                            Companion? leaving = party.Dismiss(name);
                            if (leaving is null)
                            {
                                Console.WriteLine($"Nobody called {name} is in the party.");
                                return;
                            }

                            Console.WriteLine($"{leaving.Name} leaves the party.");
                        }

                        public static void Order(Party party, string? stance)
                        {
                            if (stance is null)
                            {
                                Console.WriteLine("Order what? protect, hold or unleash");
                                return;
                            }

                            party.Order(stance);
                            Console.WriteLine($"Orders for the party: {stance}.");
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.5.10.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the finished party screen",
                Prompt = """
                    Add the last commands to the switch: `order`, which hands the argument to Commands.Order; `ambush`, which hits the party for 30 and prints a line; and `rest`, which rests the party and prints a line. Change the header to list every command. Then play the sample run from the brief.

                    If the player types `party`, `hire bram`, `hire wren`, `hire cole`, `order protect`, `ambush`, `dismiss bram`, `hire cole`, `rest`, `party`, `hire ghost`, `dance` and `quit`, it prints:

                    ```text
                    THE PARTY: hire, dismiss, order, ambush, rest, party, quit
                    > Leader: Ayla
                    Slot 1: (empty)
                    Slot 2: (empty)
                    > Bram the guardian joins in slot 1.
                    > Wren the cleric joins in slot 2.
                    > The party is full. Cole stays at the tavern.
                    > Orders for the party: protect.
                    > An ambush! Each companion takes 30 damage.
                    > Bram leaves the party.
                    > Cole the ranger joins in slot 1.
                    > The party rests. Anyone without orders will hold.
                    > Leader: Ayla
                    Slot 1: Cole the ranger, 100/100 health, hold
                    Slot 2: Wren the cleric, 90/90 health, protect
                    > Nobody called ghost drinks at the tavern.
                    > Unknown command.
                    > The party sets out. Companions: 2, health between them: 190.
                    ```
                    """,
                StarterCode = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    Console.WriteLine("THE PARTY: hire, dismiss, party, quit");

                    bool playing = true;
                    while (playing)
                    {
                        Console.Write("> ");
                        string[] words = (Console.ReadLine() ?? "quit").Trim().ToLower().Split(' ');
                        string? argument = words.Length > 1 ? words[1] : null;

                        switch (words[0])
                        {
                            case "hire":
                                Commands.Hire(party, argument);
                                break;
                            case "dismiss":
                                Commands.Dismiss(party, argument);
                                break;
                            case "party":
                                party.Show();
                                break;
                            case "quit":
                                playing = false;
                                break;
                            default:
                                Console.WriteLine("Unknown command.");
                                break;
                        }
                    }

                    Console.WriteLine($"The party sets out. Companions: {party.Count}, health between them: {party.CompanionHealth}.");

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Rest()
                        {
                            Health = MaxHealth;
                            Orders ??= "hold";
                        }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }
                        public int Count => (First is null ? 0 : 1) + (Second is null ? 0 : 1);
                        public int CompanionHealth => (First?.Health ?? 0) + (Second?.Health ?? 0);

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }

                        public int? FreeSlot()
                        {
                            if (First is null)
                            {
                                return 1;
                            }

                            if (Second is null)
                            {
                                return 2;
                            }

                            return null;
                        }

                        public int? Recruit(Companion newcomer)
                        {
                            int? slot = FreeSlot();
                            if (slot == 1)
                            {
                                First = newcomer;
                            }
                            else if (slot == 2)
                            {
                                Second = newcomer;
                            }

                            return slot;
                        }

                        public Companion? Find(string name)
                        {
                            if (First?.Name.ToLower() == name)
                            {
                                return First;
                            }

                            if (Second?.Name.ToLower() == name)
                            {
                                return Second;
                            }

                            return null;
                        }

                        public Companion? Dismiss(string name)
                        {
                            Companion? leaving = Find(name);
                            if (leaving is null)
                            {
                                return null;
                            }

                            if (leaving == First)
                            {
                                First = null;
                            }
                            else
                            {
                                Second = null;
                            }

                            return leaving;
                        }

                        public void Order(string stance)
                        {
                            First?.Orders = stance;
                            Second?.Orders = stance;
                        }

                        public void Ambush(int damage)
                        {
                            First?.TakeHit(damage);
                            Second?.TakeHit(damage);
                        }

                        public void Rest()
                        {
                            First?.Rest();
                            Second?.Rest();
                        }
                    }

                    static class Commands
                    {
                        public static void Hire(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Hire whom?");
                                return;
                            }

                            Companion? newcomer = Tavern.Hire(name);
                            if (newcomer is null)
                            {
                                Console.WriteLine($"Nobody called {name} drinks at the tavern.");
                                return;
                            }

                            int? slot = party.Recruit(newcomer);
                            if (slot is null)
                            {
                                Console.WriteLine($"The party is full. {newcomer.Name} stays at the tavern.");
                                return;
                            }

                            Console.WriteLine($"{newcomer.Name} the {newcomer.Role} joins in slot {slot}.");
                        }

                        public static void Dismiss(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Dismiss whom?");
                                return;
                            }

                            Companion? leaving = party.Dismiss(name);
                            if (leaving is null)
                            {
                                Console.WriteLine($"Nobody called {name} is in the party.");
                                return;
                            }

                            Console.WriteLine($"{leaving.Name} leaves the party.");
                        }

                        public static void Order(Party party, string? stance)
                        {
                            if (stance is null)
                            {
                                Console.WriteLine("Order what? protect, hold or unleash");
                                return;
                            }

                            party.Order(stance);
                            Console.WriteLine($"Orders for the party: {stance}.");
                        }
                    }
                    """,
                ExpectedOutput = "THE PARTY: hire, dismiss, order, ambush, rest, party, quit\n> Leader: Ayla\nSlot 1: (empty)\nSlot 2: (empty)\n> Bram the guardian joins in slot 1.\n> Wren the cleric joins in slot 2.\n> The party is full. Cole stays at the tavern.\n> Orders for the party: protect.\n> An ambush! Each companion takes 30 damage.\n> Bram leaves the party.\n> Cole the ranger joins in slot 1.\n> The party rests. Anyone without orders will hold.\n> Leader: Ayla\nSlot 1: Cole the ranger, 100/100 health, hold\nSlot 2: Wren the cleric, 90/90 health, protect\n> Nobody called ghost drinks at the tavern.\n> Unknown command.\n> The party sets out. Companions: 2, health between them: 190.",
                Input = ["party", "hire bram", "hire wren", "hire cole", "order protect", "ambush", "dismiss bram", "hire cole", "rest", "party", "hire ghost", "dance", "quit"],
                MustContain = ["case \"order\":", "case \"ambush\":", "case \"rest\":", "party.Ambush(30);"],
                MustNotContain = ["health between them: 190", "!."],
                Hint = "Each new case is a line or two and a break, like the ones you have. Bram is dismissed after the ambush, and Cole joins after it, at full health.",
                Solution = """
                    // The party with empty slots
                    var party = new Party("Ayla");
                    Console.WriteLine("THE PARTY: hire, dismiss, order, ambush, rest, party, quit");

                    bool playing = true;
                    while (playing)
                    {
                        Console.Write("> ");
                        string[] words = (Console.ReadLine() ?? "quit").Trim().ToLower().Split(' ');
                        string? argument = words.Length > 1 ? words[1] : null;

                        switch (words[0])
                        {
                            case "hire":
                                Commands.Hire(party, argument);
                                break;
                            case "dismiss":
                                Commands.Dismiss(party, argument);
                                break;
                            case "order":
                                Commands.Order(party, argument);
                                break;
                            case "ambush":
                                party.Ambush(30);
                                Console.WriteLine("An ambush! Each companion takes 30 damage.");
                                break;
                            case "rest":
                                party.Rest();
                                Console.WriteLine("The party rests. Anyone without orders will hold.");
                                break;
                            case "party":
                                party.Show();
                                break;
                            case "quit":
                                playing = false;
                                break;
                            default:
                                Console.WriteLine("Unknown command.");
                                break;
                        }
                    }

                    Console.WriteLine($"The party sets out. Companions: {party.Count}, health between them: {party.CompanionHealth}.");

                    class Companion(string name, string role, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                        public int MaxHealth { get; } = maxHealth;
                        public int Health { get; private set; } = maxHealth;
                        public string? Orders { get; set; }

                        public void TakeHit(int damage) => Health = Math.Max(0, Health - damage);

                        public void Rest()
                        {
                            Health = MaxHealth;
                            Orders ??= "hold";
                        }

                        public string Describe() => $"{Name} the {Role}, {Health}/{MaxHealth} health, {Orders ?? "awaiting orders"}";
                    }

                    static class Tavern
                    {
                        public static Companion? Hire(string name) => name switch
                        {
                            "bram" => new Companion("Bram", "guardian", 120),
                            "wren" => new Companion("Wren", "cleric", 90),
                            "cole" => new Companion("Cole", "ranger", 100),
                            _ => null,
                        };
                    }

                    class Party(string leader)
                    {
                        public string Leader { get; } = leader;
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }
                        public int Count => (First is null ? 0 : 1) + (Second is null ? 0 : 1);
                        public int CompanionHealth => (First?.Health ?? 0) + (Second?.Health ?? 0);

                        public void Show()
                        {
                            Console.WriteLine($"Leader: {Leader}");
                            Console.WriteLine($"Slot 1: {First?.Describe() ?? "(empty)"}");
                            Console.WriteLine($"Slot 2: {Second?.Describe() ?? "(empty)"}");
                        }

                        public int? FreeSlot()
                        {
                            if (First is null)
                            {
                                return 1;
                            }

                            if (Second is null)
                            {
                                return 2;
                            }

                            return null;
                        }

                        public int? Recruit(Companion newcomer)
                        {
                            int? slot = FreeSlot();
                            if (slot == 1)
                            {
                                First = newcomer;
                            }
                            else if (slot == 2)
                            {
                                Second = newcomer;
                            }

                            return slot;
                        }

                        public Companion? Find(string name)
                        {
                            if (First?.Name.ToLower() == name)
                            {
                                return First;
                            }

                            if (Second?.Name.ToLower() == name)
                            {
                                return Second;
                            }

                            return null;
                        }

                        public Companion? Dismiss(string name)
                        {
                            Companion? leaving = Find(name);
                            if (leaving is null)
                            {
                                return null;
                            }

                            if (leaving == First)
                            {
                                First = null;
                            }
                            else
                            {
                                Second = null;
                            }

                            return leaving;
                        }

                        public void Order(string stance)
                        {
                            First?.Orders = stance;
                            Second?.Orders = stance;
                        }

                        public void Ambush(int damage)
                        {
                            First?.TakeHit(damage);
                            Second?.TakeHit(damage);
                        }

                        public void Rest()
                        {
                            First?.Rest();
                            Second?.Rest();
                        }
                    }

                    static class Commands
                    {
                        public static void Hire(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Hire whom?");
                                return;
                            }

                            Companion? newcomer = Tavern.Hire(name);
                            if (newcomer is null)
                            {
                                Console.WriteLine($"Nobody called {name} drinks at the tavern.");
                                return;
                            }

                            int? slot = party.Recruit(newcomer);
                            if (slot is null)
                            {
                                Console.WriteLine($"The party is full. {newcomer.Name} stays at the tavern.");
                                return;
                            }

                            Console.WriteLine($"{newcomer.Name} the {newcomer.Role} joins in slot {slot}.");
                        }

                        public static void Dismiss(Party party, string? name)
                        {
                            if (name is null)
                            {
                                Console.WriteLine("Dismiss whom?");
                                return;
                            }

                            Companion? leaving = party.Dismiss(name);
                            if (leaving is null)
                            {
                                Console.WriteLine($"Nobody called {name} is in the party.");
                                return;
                            }

                            Console.WriteLine($"{leaving.Name} leaves the party.");
                        }

                        public static void Order(Party party, string? stance)
                        {
                            if (stance is null)
                            {
                                Console.WriteLine("Order what? protect, hold or unleash");
                                return;
                            }

                            party.Order(stance);
                            Console.WriteLine($"Orders for the party: {stance}.");
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.5.10.d1",
                Prompt = "Dismissing Wren from slot 2 should work even when slot 1 is empty, and print `Wren leaves the party.`. Instead it stops with a NullReferenceException inside Find. Sharpen had warned **CS8602** on the line that looks in the first slot. Fix Find.",
                BrokenCode = """
                    var party = new Party();
                    party.Fill(null, new Companion("Wren"));

                    Companion? leaving = party.Find("wren");
                    Console.WriteLine(leaving is null ? "Nobody called wren is in the party." : $"{leaving.Name} leaves the party.");

                    class Companion(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Party
                    {
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Fill(Companion? first, Companion? second)
                        {
                            First = first;
                            Second = second;
                        }

                        public Companion? Find(string name)
                        {
                            if (First.Name.ToLower() == name)
                            {
                                return First;
                            }

                            if (Second?.Name.ToLower() == name)
                            {
                                return Second;
                            }

                            return null;
                        }
                    }
                    """,
                ExpectedOutput = "Wren leaves the party.",
                Hint = "The first slot is empty, so First is null. The second check already has the safe form; the first needs it too.",
                Solution = """
                    var party = new Party();
                    party.Fill(null, new Companion("Wren"));

                    Companion? leaving = party.Find("wren");
                    Console.WriteLine(leaving is null ? "Nobody called wren is in the party." : $"{leaving.Name} leaves the party.");

                    class Companion(string name)
                    {
                        public string Name { get; } = name;
                    }

                    class Party
                    {
                        public Companion? First { get; private set; }
                        public Companion? Second { get; private set; }

                        public void Fill(Companion? first, Companion? second)
                        {
                            First = first;
                            Second = second;
                        }

                        public Companion? Find(string name)
                        {
                            if (First?.Name.ToLower() == name)
                            {
                                return First;
                            }

                            if (Second?.Name.ToLower() == name)
                            {
                                return Second;
                            }

                            return null;
                        }
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does each party slot have the type Companion?, with a question mark?",
                null,
                ["An empty slot is a real state, and null is how the slot says nobody is there", "So the compiler stops checking them", "Because a party can only hold two companions", "So companions can be copied into them"],
                0,
                "The ? tells everyone, and the compiler, that a slot may be empty, so every use is checked with is null, ?. or ??."),
            new QuizQuestion(
                "Why does Recruit return an int?, with a question mark, and not a plain int?",
                null,
                ["A full party has no slot to give, and null says so without a sentinel value like 0 or -1", "Because slots are numbered from 1", "So the number can't be changed", "Because int can't be returned from a method"],
                0,
                "null means there was no free slot. A number such as 0 could be mistaken for a real slot."),
            new QuizQuestion(
                "Dismiss checks leaving == First. What does that ask?",
                null,
                ["Whether leaving and First point at the very same companion object", "Whether the two companions have the same name", "Whether First is null", "Whether leaving has the same health as First"],
                0,
                "== on references to your own objects asks whether they're the same object. Find returned a reference to the one in the slot, so it's true for that slot."),
            new QuizQuestion(
                "Order sets First?.Orders = stance; while the first slot is empty. What happens?",
                null,
                ["Nothing for that slot: assignment through ?. is skipped when there's no companion", "It crashes with a NullReferenceException", "It puts a new companion in the slot", "It sets Orders on the second slot instead"],
                0,
                "A null-conditional assignment only happens when the object is there, and it never makes one."),
            new QuizQuestion(
                "The finished project has no ! anywhere. Why is that a good sign?",
                null,
                ["Every place that might be null is either checked or handled with ?. and ??, so nothing relies on a promise nobody checks", "Because ! isn't allowed in classes", "Because ! makes programs slower", "Because the compiler gives no warnings for Companion?"],
                0,
                "Each ! would be a spot where a null could still crash the program. Without them, the compiler has checked every null."),
        ],
        RecapCards =
        [
            new RecapCard("2.5.10.c1", "How does the party show an empty slot without crashing?", "First?.Describe() ?? \"(empty)\": ?. gives null for an empty slot, and ?? swaps in (empty)."),
            new RecapCard("2.5.10.c2", "What does the ? in the tavern's return type, Companion?, tell its callers?", "That some names hire nobody, so the answer can be null and must be checked before it's used."),
            new RecapCard("2.5.10.c3", "How does Rest give orders only to companions without any?", "Orders ??= \"hold\";: ??= only fills Orders when it's still null."),
            new RecapCard("2.5.10.c4", "How does the command loop end when input runs out?", "It reads Console.ReadLine() ?? \"quit\", so null from ReadLine counts as quit."),
        ],
    };
}
