namespace Sharpen.Core.Learning.Content;

/// <summary>
/// Unit 2.15, Equality and comparison: the two questions "the same object?" and "the same value?", giving a class value
/// equality with Equals, GetHashCode, IEquatable&lt;T&gt;, == and !=, putting objects in order with a CompareTo that sorts by
/// several things, and a ToString that helps when debugging, ending with the arena's leaderboard. It's for someone who has
/// just finished unit 2.14: collections are still arrays, so hash codes are explained in words until unit 3.2's sets.
/// </summary>
internal static class Unit_2_15
{
    public static IReadOnlyList<LessonContent> Lessons { get; } =
    [
        SameObjectOrSameValue(),
        EqualsAndGetHashCode(),
        IEquatableOfT(),
        EqualsAndNotEqualsOperators(),
        SortingYourOwnObjects(),
        AToStringThatHelps(),
        ProjectTheLeaderboard(),
    ];

    private static LessonContent SameObjectOrSameValue() => new()
    {
        LessonId = "2.15.1",
        Concept = """
            "Is this the same as that?" sounds like one question, but in C# it can mean two. Is it the very same object? Or is it a different object that holds the same values? You've met both answers already: == on two objects of your own class asks the first (lesson 2.5.1), and == on two records asks the second (lesson 2.12.4). This unit is about choosing the answer for your own types, and it starts with knowing which question you're asking.

            **Reference equality** is the first answer: two references count as equal only when they refer to the very same object. **Value equality** is the second: they count as equal when their data matches, even when they're two objects.

            **Why it matters.** A wolf in a fight has an **identity**: it's itself and no other, even when another wolf has the same name and the same health. Strike one grey wolf, and the other doesn't bleed. Gold is different. Nobody cares which five coins are in the purse, only how many.

            Think of the twins who run the ferry. They look alike and share a surname, but they're two people: hand one a letter, and the other hasn't got it. That's identity. Two copper coins are another matter: you'd swap one for the other without a second thought. That's a value.

            **Asking each question:**

            ```
            var first = new Wolf("Grey wolf", 30);
            var second = new Wolf("Grey wolf", 30);
            var same = first;

            Console.WriteLine(first == second);
            Console.WriteLine(first == same);
            Console.WriteLine(first.Name == second.Name && first.Health == second.Health);

            class Wolf(string name, int health)
            {
                public string Name { get; } = name;
                public int Health { get; } = health;
            }
            ```

            ```text
            False
            True
            True
            ```

            **Piece by piece:**

            - first and second come from two news, so they're two objects. Wolf is your own class, so == asks the reference equality question. They aren't the same object: False.
            - `var same = first;` copies the reference, not the wolf (lesson 2.5.2). Both names lead to one wolf: True.
            - The last line compares the values one by one. Same name, same health: True. That's value equality, worked out by hand.

            **The question that never changes.** `object.ReferenceEquals(a, b)` is a static method of object that always asks "are these the very same object?", whatever type a and b are. A record's == compares data, so ReferenceEquals is how you ask the other question about a record:

            ```
            var wanted = new Key("Iron key", 3);
            var found = new Key("Iron key", 3);

            Console.WriteLine(found == wanted);
            Console.WriteLine(object.ReferenceEquals(found, wanted));

            record Key(string Name, int Teeth);
            ```

            ```text
            True
            False
            ```

            The same data, in two objects.

            **And Equals.** Every object also has an Equals method, inherited from object (lesson 2.8.9). `a.Equals(b)` asks a's own type what equal means. For your own classes, it's reference equality, just like ==. Records, strings, numbers, bool, char and enums compare their values, and so does a struct's Equals. The next lesson shows how a class can change its answer.

            **Which should your type have?** Ask: if one were quietly swapped for another holding the same values, would anything change?

            - Yes: it has an identity. A hero, a companion, a wolf in a fight, the party's shared map. Keep reference equality, which a class has already.
            - No: it's a value. An amount of gold, a spot on the map, the shape of a key, a quest's ID. Give it value equality. A record does that for you, and the rest of this unit shows how to write it for a class or a struct.

            **The rules:**

            1. Reference equality means the same object. Value equality means the same data.
            2. == and Equals on your own classes use reference equality, unless the class says otherwise.
            3. Records, strings, numbers, bool, char and enums use value equality, and so does a struct's Equals.
            4. `object.ReferenceEquals(a, b)` always asks about the object, for any type.
            5. Things with an identity keep reference equality. Values get value equality.

            **Common mistakes:**

            - Checking two objects of your own class for the same data with ==. Two news give False every time, with no error and no warning. Compare the properties, or give the class value equality.
            - ReferenceEquals on two ints, or two structs. It's always False, because each value is boxed into a new object of its own first (lesson 2.11.6).
            - `a.Equals(b)` when a is null. There's no object to ask, so the program stops with a NullReferenceException (lesson 2.5.4). Check for null first.
            """,
        UnderTheHood = """
            A reference is where an object lives in memory (lesson 2.5.1). Reference equality compares two of those: one quick check, however big the objects are. Value equality has to compare value after value until one differs.

            **Why ReferenceEquals can be trusted.** It's a static method, and static methods can't be overridden, so no type can change its answer. .NET's own code uses it when it must know about the object itself, whatever the type says about equality.

            **Why == and Equals are separate.** The compiler picks == from the declared types it can see (lesson 2.9.3), before the program runs. A class with no == of its own gets the one every reference type shares, which makes the same check as ReferenceEquals. Equals is virtual (lesson 2.8.5), so the runtime type of the object decides which version runs. object's version compares references, and records, string and the number types override it to compare values.

            **Strings.** The same text can sit in two separate string objects, such as one the player typed and one written in your code. string's == and Equals both compare the text, so it never matters whether two strings are one object or two.
            """,
        Words =
        [
            new GlossaryWord("identity", "What makes an object itself and no other, even when another object holds the same values."),
        ],
        Examples =
        [
            new WorkedExample(
                "Two wolves, or one",
                """
                var first = new Wolf("Grey wolf", 30);
                var second = new Wolf("Grey wolf", 30);
                var same = first;

                Console.WriteLine($"first == second: {first == second}");
                Console.WriteLine($"first == same: {first == same}");
                Console.WriteLine($"Same values: {first.Name == second.Name && first.Health == second.Health}");

                class Wolf(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;
                }
                """,
                """
                This prints:

                ```text
                first == second: False
                first == same: True
                Same values: True
                ```

                Lines 1 and 2 make two wolves with two news. Line 3 makes no wolf at all: it copies first's reference into same. So there are two wolves and three variables.

                Wolf is a class, so == asks whether two references lead to one object. first and second don't, even though every value matches; first and same do. The last line asks the other question by hand, comparing the name and the health with &&.

                **Try this:** change Wolf to a record, `record Wolf(string Name, int Health);`, and run it again. Now the first line says True, because a record's == compares values.
                """),
            new WorkedExample(
                "Equal, but not the same",
                """
                var wanted = new Key("Iron key", 3);
                var found = new Key("Iron key", 3);
                var copy = wanted;

                Console.WriteLine($"found == wanted: {found == wanted}");
                Console.WriteLine($"found.Equals(wanted): {found.Equals(wanted)}");
                Console.WriteLine($"Same object: {object.ReferenceEquals(found, wanted)}");
                Console.WriteLine($"copy is the same object: {object.ReferenceEquals(copy, wanted)}");

                record Key(string Name, int Teeth);
                """,
                """
                This prints:

                ```text
                found == wanted: True
                found.Equals(wanted): True
                Same object: False
                copy is the same object: True
                ```

                Key is a record, so both == and Equals compare the data: an iron key with 3 teeth equals an iron key with 3 teeth. ReferenceEquals ignores what the type thinks. It only asks about the objects, and found and wanted are two of them. copy holds wanted's reference, so that one's True.

                **Try this:** give found 4 teeth. Now == and Equals say False too, and ReferenceEquals doesn't change at all.
                """),
            new WorkedExample(
                "Whose map is it?",
                """
                var partyMap = new Map("Ember Road");
                var aylaCarries = partyMap;
                var shopCopy = new Map("Ember Road");

                aylaCarries.Mark("Old mill");

                Console.WriteLine($"Party map: {partyMap.Marks}");
                Console.WriteLine($"Shop copy: {shopCopy.Marks}");
                Console.WriteLine($"Ayla carries the party map: {object.ReferenceEquals(aylaCarries, partyMap)}");
                Console.WriteLine($"The shop copy is the party map: {object.ReferenceEquals(shopCopy, partyMap)}");

                class Map(string region)
                {
                    private string _marks = "none";

                    public string Region { get; } = region;
                    public string Marks => _marks;

                    public void Mark(string place) => _marks = _marks == "none" ? place : $"{_marks}, {place}";
                }
                """,
                """
                This prints:

                ```text
                Party map: Old mill
                Shop copy: none
                Ayla carries the party map: True
                The shop copy is the party map: False
                ```

                Here identity is the whole point. Ayla marks the old mill on the map she carries, and it shows on the party's map, because they're one map. The shop's copy shows the same road but none of the marks: it's a different object, and marking one never marks the other.

                That's why a map the party shares should keep reference equality. "Is this our map?" is a question about the object, not about the road it shows.

                **Try this:** mark the shop copy with `shopCopy.Mark("Ferry");`. Only the second line changes.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Coin("Silver", 1);
                var b = new Coin("Silver", 1);
                var c = a;
                Console.WriteLine(a == b);
                Console.WriteLine(a == c);

                class Coin(string metal, int value)
                {
                    public string Metal { get; } = metal;
                    public int Value { get; } = value;
                }
                """,
                "What does this print?",
                ["False, then True", "True, then True", "True, then False", "False, then False"],
                0,
                "Coin is a class with no == of its own, so == asks whether two references lead to one object. a and b are two objects; c refers to the same object as a."),
            new PredictQuestion(
                """
                var a = new Gem("Ruby", 5);
                var b = new Gem("Ruby", 5);
                Console.WriteLine(a == b);
                Console.WriteLine(object.ReferenceEquals(a, b));

                record Gem(string Name, int Carats);
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "False, then True"],
                0,
                "A record's == compares data, and the data matches. ReferenceEquals asks whether they're one object, and two news made two."),
            new PredictQuestion(
                """
                int gold = 50;
                Console.WriteLine(object.ReferenceEquals(gold, gold));
                """,
                "What does this print?",
                ["False", "True", "50", "Error CS0019: ReferenceEquals can't take an int"],
                0,
                "ReferenceEquals takes two objects, so each int is boxed into a new object of its own. Two boxes are never the same object, even when they hold the same number."),
            new PredictQuestion(
                """
                string first = "Ayla";
                string second = "Ay";
                second += "la";
                Console.WriteLine(first == second);
                """,
                "What does this print?",
                ["True", "False", "Ayla", "Error: strings can't be compared with =="],
                0,
                "second is built while the program runs, so it may well be a different string object from first. It doesn't matter: string's == compares the text, and the text is the same."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.1.e1",
                Tier = ExerciseTier.Core,
                Title = "Two wolves",
                Prompt = """
                    Write a class `Wolf` with a primary constructor that takes a name and a health, and read-only properties `Name` and `Health`. Make two wolves, `first` and `second`, both named `Grey wolf` with 30 health, and a third variable, `same`, that refers to first. Print what == says about each pair:

                    ```text
                    first == second: False
                    first == same: True
                    ```
                    """,
                ExpectedOutput = "first == second: False\nfirst == same: True",
                MustContain = ["class Wolf", "first == second", "first == same"],
                MustNotContain = ["True", "False", "record"],
                Hint = "Two news make two objects. var same = first; copies the reference, so both names lead to one wolf. Put each comparison inside the braces of a $ string.",
                Solution = """
                    var first = new Wolf("Grey wolf", 30);
                    var second = new Wolf("Grey wolf", 30);
                    var same = first;

                    Console.WriteLine($"first == second: {first == second}");
                    Console.WriteLine($"first == same: {first == same}");

                    class Wolf(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e2",
                Tier = ExerciseTier.Core,
                Title = "Ask the other question",
                Prompt = """
                    This program checks the key you found against the one the door wants. Both are records, so == compares their data. Add a line that uses `object.ReferenceEquals` to ask whether they're the same object, so it prints:

                    ```text
                    Same data: True
                    Same object: False
                    ```
                    """,
                StarterCode = """
                    var wanted = new Key("Iron key", 3);
                    var found = new Key("Iron key", 3);

                    Console.WriteLine($"Same data: {found == wanted}");

                    record Key(string Name, int Teeth);
                    """,
                ExpectedOutput = "Same data: True\nSame object: False",
                MustContain = ["object.ReferenceEquals("],
                MustNotContain = ["False"],
                Hint = "object.ReferenceEquals(found, wanted) gives a bool. Print it the same way the first line prints ==.",
                Solution = """
                    var wanted = new Key("Iron key", 3);
                    var found = new Key("Iron key", 3);

                    Console.WriteLine($"Same data: {found == wanted}");
                    Console.WriteLine($"Same object: {object.ReferenceEquals(found, wanted)}");

                    record Key(string Name, int Teeth);
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e3",
                Tier = ExerciseTier.Core,
                Title = "Same values, by hand",
                Prompt = """
                    Write a class `Potion` with a primary constructor and read-only properties `Name` and `Heal`. Make two potions, `mine` and `yours`, each a `Mint` potion that heals 10. Print whether they're the same object, using ==, and whether they hold the same values, comparing both properties and joining the two answers with &&:

                    ```text
                    Same object: False
                    Same values: True
                    ```
                    """,
                ExpectedOutput = "Same object: False\nSame values: True",
                MustContain = ["class Potion", "&&"],
                MustNotContain = ["True", "False", "record"],
                Hint = "== on your own class asks about the object. For the values, compare mine.Name with yours.Name, and mine.Heal with yours.Heal.",
                Solution = """
                    var mine = new Potion("Mint", 10);
                    var yours = new Potion("Mint", 10);

                    Console.WriteLine($"Same object: {mine == yours}");
                    Console.WriteLine($"Same values: {mine.Name == yours.Name && mine.Heal == yours.Heal}");

                    class Potion(string name, int heal)
                    {
                        public string Name { get; } = name;
                        public int Heal { get; } = heal;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e4",
                Tier = ExerciseTier.Core,
                Title = "The right Bram",
                Prompt = """
                    The party has two heroes called Bram: a smith and a ranger. The program should mark the chosen hero, but it marks both Brams, because it compares names. Change the if so it asks whether each hero is the very same object as chosen, with `object.ReferenceEquals(hero, chosen)`, and it prints:

                    ```text
                    Ayla, the healer
                    Bram, the smith
                    Bram, the ranger <- chosen
                    ```
                    """,
                StarterCode = """
                    var ayla = new Hero("Ayla", "healer");
                    var smith = new Hero("Bram", "smith");
                    var ranger = new Hero("Bram", "ranger");
                    Hero[] party = [ayla, smith, ranger];
                    var chosen = ranger;

                    foreach (Hero hero in party)
                    {
                        if (hero.Name == chosen.Name)
                        {
                            Console.WriteLine($"{hero.Name}, the {hero.Role} <- chosen");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name}, the {hero.Role}");
                        }
                    }

                    class Hero(string name, string role)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                    }
                    """,
                ExpectedOutput = "Ayla, the healer\nBram, the smith\nBram, the ranger <- chosen",
                MustContain = ["object.ReferenceEquals(hero, chosen)"],
                Hint = "Names can repeat; objects can't. chosen holds the ranger's reference, so only one hero in the party is that very object.",
                Solution = """
                    var ayla = new Hero("Ayla", "healer");
                    var smith = new Hero("Bram", "smith");
                    var ranger = new Hero("Bram", "ranger");
                    Hero[] party = [ayla, smith, ranger];
                    var chosen = ranger;

                    foreach (Hero hero in party)
                    {
                        if (object.ReferenceEquals(hero, chosen))
                        {
                            Console.WriteLine($"{hero.Name}, the {hero.Role} <- chosen");
                        }
                        else
                        {
                            Console.WriteLine($"{hero.Name}, the {hero.Role}");
                        }
                    }

                    class Hero(string name, string role)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: three ways to ask",
                Prompt = """
                    Without looking back, write a record `Rune` with a string `Element` and an int `Power`. Make two frost runes of power 2, `a` and `b`, and print what ==, Equals and object.ReferenceEquals say about them:

                    ```text
                    ==: True
                    Equals: True
                    ReferenceEquals: False
                    ```
                    """,
                ExpectedOutput = "==: True\nEquals: True\nReferenceEquals: False",
                MustContain = ["record Rune", ".Equals(", "object.ReferenceEquals("],
                MustNotContain = ["True", "False"],
                Hint = "A record's == and Equals both compare data. Only ReferenceEquals asks whether a and b are one object.",
                Solution = """
                    var a = new Rune("Frost", 2);
                    var b = new Rune("Frost", 2);

                    Console.WriteLine($"==: {a == b}");
                    Console.WriteLine($"Equals: {a.Equals(b)}");
                    Console.WriteLine($"ReferenceEquals: {object.ReferenceEquals(a, b)}");

                    record Rune(string Element, int Power);
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Count the torches",
                Prompt = """
                    Write a class `Torch` with a read-only `Room` property set by a primary constructor. Make `hall`, a torch in the `Hall`, and put four torches in an array: hall, a new torch in the Hall, hall again, and a new torch in the `Cellar`. Loop over the array and count two things: how many elements are the very same object as hall, and how many are in the same room as hall:

                    ```text
                    The hall's own torch: 2
                    Torches in the Hall: 3
                    ```
                    """,
                ExpectedOutput = "The hall's own torch: 2\nTorches in the Hall: 3",
                MustContain = ["object.ReferenceEquals(", "foreach"],
                MustNotContain = ["2", "3"],
                Hint = "Keep two counters. In the loop, one if asks object.ReferenceEquals(torch, hall), and a second if compares torch.Room with hall.Room. An array can hold the same reference twice.",
                Solution = """
                    var hall = new Torch("Hall");
                    Torch[] lit = [hall, new Torch("Hall"), hall, new Torch("Cellar")];

                    int sameTorch = 0;
                    int sameRoom = 0;
                    foreach (Torch torch in lit)
                    {
                        if (object.ReferenceEquals(torch, hall))
                        {
                            sameTorch++;
                        }

                        if (torch.Room == hall.Room)
                        {
                            sameRoom++;
                        }
                    }

                    Console.WriteLine($"The hall's own torch: {sameTorch}");
                    Console.WriteLine($"Torches in the Hall: {sameRoom}");

                    class Torch(string room)
                    {
                        public string Room { get; } = room;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A companion is not a value",
                Prompt = """
                    Wren the archer and Wren the scout are two companions who happen to share a name and a level. Companion is a record, so == says they're the same companion. A companion has an identity, so make Companion a class, with a primary constructor and read-only properties `Name` and `Level`. Then the program prints:

                    ```text
                    Same companion: False
                    Same level: True
                    ```
                    """,
                StarterCode = """
                    var archer = new Companion("Wren", 4);
                    var scout = new Companion("Wren", 4);

                    Console.WriteLine($"Same companion: {archer == scout}");
                    Console.WriteLine($"Same level: {archer.Level == scout.Level}");

                    record Companion(string Name, int Level);
                    """,
                ExpectedOutput = "Same companion: False\nSame level: True",
                MustContain = ["class Companion"],
                MustNotContain = ["record"],
                Hint = "A class's == asks about the object. Write class Companion(string name, int level), with a property for each parameter.",
                Solution = """
                    var archer = new Companion("Wren", 4);
                    var scout = new Companion("Wren", 4);

                    Console.WriteLine($"Same companion: {archer == scout}");
                    Console.WriteLine($"Same level: {archer.Level == scout.Level}");

                    class Companion(string name, int level)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.1.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The lost and found",
                Prompt = """
                    Ayla left her sword at the inn, and the innkeeper's lost-and-found box holds three. Write a class `Sword` with read-only `Name` and `Damage`. Make Ayla's sword, an `Iron sword` with 12 damage, and a box holding, in this order: a new Iron sword with 12 damage, a `Bone knife` with 6, and Ayla's own sword.

                    For each sword in the box, print its number, name and damage, then `hers` if it's the very same object as Ayla's sword, `looks like hers, but isn't` if its name and damage match hers, and `not hers` otherwise:

                    ```text
                    1. Iron sword (12): looks like hers, but isn't
                    2. Bone knife (6): not hers
                    3. Iron sword (12): hers
                    ```
                    """,
                ExpectedOutput = "1. Iron sword (12): looks like hers, but isn't\n2. Bone knife (6): not hers\n3. Iron sword (12): hers",
                MustContain = ["object.ReferenceEquals(", "class Sword"],
                MustNotContain = ["1. Iron", "3. Iron"],
                Hint = "Loop with for, so you have the number. Ask the identity question first: if it's her very sword, it's hers, however alike the others look. Then compare the values with &&.",
                Solution = """
                    var aylas = new Sword("Iron sword", 12);
                    Sword[] box = [new Sword("Iron sword", 12), new Sword("Bone knife", 6), aylas];

                    for (int i = 0; i < box.Length; i++)
                    {
                        Sword sword = box[i];
                        string verdict;
                        if (object.ReferenceEquals(sword, aylas))
                        {
                            verdict = "hers";
                        }
                        else if (sword.Name == aylas.Name && sword.Damage == aylas.Damage)
                        {
                            verdict = "looks like hers, but isn't";
                        }
                        else
                        {
                            verdict = "not hers";
                        }

                        Console.WriteLine($"{i + 1}. {sword.Name} ({sword.Damage}): {verdict}");
                    }

                    class Sword(string name, int damage)
                    {
                        public string Name { get; } = name;
                        public int Damage { get; } = damage;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.1.d1",
                Prompt = """
                    You lent your shield to the smith, and he hands one back. The program should say whether it's your very own shield, but it says True for a new shield that only looks the same. Fix the comparison so it prints:

                    ```text
                    My own shield: False
                    ```
                    """,
                BrokenCode = """
                    var mine = new Shield("Oak shield", 4);
                    var returned = new Shield("Oak shield", 4);
                    Console.WriteLine($"My own shield: {returned == mine}");

                    record Shield(string Name, int Armour);
                    """,
                ExpectedOutput = "My own shield: False",
                Hint = "Shield is a record, so == compares the data. Which method always asks whether two references lead to one object?",
                Solution = """
                    var mine = new Shield("Oak shield", 4);
                    var returned = new Shield("Oak shield", 4);
                    Console.WriteLine($"My own shield: {object.ReferenceEquals(returned, mine)}");

                    record Shield(string Name, int Armour);
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.1.d2",
                Prompt = """
                    This program stops with a NullReferenceException: Object reference not set to an instance of an object. The party has no leader yet, so leader is null, and there's no object to ask. Check for null first, so it prints:

                    ```text
                    Ayla leads: False
                    ```
                    """,
                BrokenCode = """
                    var ayla = new Hero("Ayla");
                    Hero? leader = null;
                    Console.WriteLine($"Ayla leads: {leader.Equals(ayla)}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
                ExpectedOutput = "Ayla leads: False",
                Hint = "&& stops as soon as its left side is false (lesson 1.12.6). Put leader is not null on its left, and the Equals call on its right.",
                Solution = """
                    var ayla = new Hero("Ayla");
                    Hero? leader = null;
                    Console.WriteLine($"Ayla leads: {leader is not null && leader.Equals(ayla)}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is reference equality?",
                null,
                ["Two references counting as equal only when they refer to the very same object", "Two objects counting as equal when their data matches", "Two variables having the same name", "Two classes having the same members"],
                0,
                "Reference equality asks about the object itself. Value equality, the other kind, asks about the data inside."),
            new QuizQuestion(
                "Two objects of your own class are made by two news with exactly the same values. What does == say about them, if the class doesn't say otherwise?",
                null,
                ["False: they're two objects", "True: their values match", "Error CS0019: == can't compare objects", "It depends on the values"],
                0,
                "A class starts with reference equality. Two news make two objects, so == is False however alike they are."),
            new QuizQuestion(
                "Which question does object.ReferenceEquals(a, b) ask, even for records and strings?",
                null,
                ["Are these the very same object?", "Do these hold the same data?", "Are these the same type?", "Is either of them null?"],
                0,
                "ReferenceEquals is static, so no type can change it. It always asks about the object, which is how you ask that question about a record, whose == compares data."),
            new QuizQuestion(
                "Which of these should have value equality?",
                null,
                ["An amount of gold", "A companion in the party", "A wolf in the middle of a fight", "The map the party shares"],
                0,
                "Swap 5 gold for another 5 gold and nothing changes, so gold is a value. The others each have an identity: hurting one wolf doesn't hurt another, however alike they look."),
            new QuizQuestion(
                "What does this print?",
                "int rolls = 7;\nConsole.WriteLine(object.ReferenceEquals(rolls, rolls));",
                ["False", "True", "7", "Error CS0019"],
                0,
                "Each int is boxed into a new object before ReferenceEquals sees it, so it's handed two different boxes. Use == to compare numbers."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.1.c1", "What is reference equality?", "Two references count as equal only when they refer to the very same object."),
            new RecapCard("2.15.1.c2", "What does == compare for two objects of your own class, unless the class says otherwise?", "Whether they're the same object. Two objects made by two news are never ==."),
            new RecapCard("2.15.1.c3", "How do you ask whether two records are the very same object?", "object.ReferenceEquals(a, b). A record's == compares data, so it can't tell you."),
            new RecapCard("2.15.1.c4", "Which things should keep reference equality, and which get value equality?", "Things with an identity, such as a hero or a wolf in a fight, keep reference equality. Values, such as gold or a spot on the map, get value equality."),
        ],
    };

    private static LessonContent EqualsAndGetHashCode() => new()
    {
        LessonId = "2.15.2",
        Concept = """
            A class starts with reference equality. When your class is really a value, such as a rune or an amount of coins, you can give it value equality yourself, by overriding two methods it inherited from object (lesson 2.8.9): Equals and GetHashCode. Records do exactly this for you (lesson 2.12.4). Writing it by hand lets a class decide what equal means.

            **Why you'd want it.** A quest asks for a frost rune of power 2. The rune in your bag is a different object from the one the quest describes, but it's the rune the quest wants. With value equality, Equals says yes, and so does Array.IndexOf, which searches with Equals.

            **Overriding Equals:**

            ```
            var wanted = new Rune("Frost", 2);
            var found = new Rune("Frost", 2);
            Console.WriteLine(found.Equals(wanted));

            class Rune(string element, int power)
            {
                public string Element { get; } = element;
                public int Power { get; } = power;

                public override bool Equals(object? obj) =>
                    obj is Rune other && Element == other.Element && Power == other.Power;

                public override int GetHashCode() => HashCode.Combine(Element, Power);
            }
            ```

            ```text
            True
            ```

            Without the two overrides, it prints False.

            **Piece by piece:**

            - `public override bool Equals(object? obj)` replaces object's version. It must match object's exactly: public, returning bool, with one `object?` parameter, because anything at all can be handed to Equals, even null.
            - `obj is Rune other` is the type pattern from lesson 2.9.4. It does two jobs: it's false when obj is null or isn't a Rune, and when it's true, other is the rune to compare with.
            - Then compare the values that make two runes the same: the element and the power, joined with &&.
            - `public override int GetHashCode()` replaces object's GetHashCode. `HashCode.Combine` is a method from .NET that mixes the values you give it into one int. Give it the same values Equals compares.

            **What a hash code is for.** A **hash code** is a number worked out from an object's data, used to find it quickly. The sets and dictionaries of unit 3.2 don't compare what you're looking for with everything they hold. They keep their items in lots of small groups, filed by hash code, and look only in the one group your item's hash code points to, using Equals on the few items there.

            Think of the quartermaster's store, with a hundred numbered bins. She doesn't search the whole store for a lantern: the lantern's tag says bin 42, so she looks in bin 42 and nowhere else. If two equal lanterns had different tags, she'd look in the wrong bin and say she hasn't got one.

            **The rule:** equal objects must have equal hash codes. Two different objects may share one, since there are only about 4 billion ints and far more possible runes. That's allowed: Equals tells them apart. It's only slower when lots of objects share one.

            **What doesn't change: ==.** Overriding Equals leaves == alone, so for a class it still asks about the object. Lesson 2.15.4 makes them agree; until then, use Equals.

            **The rules:**

            1. Override Equals and GetHashCode together, always.
            2. In Equals, check the type with is, so null or another type is simply false.
            3. Compare the values that make two of them the same, and nothing else.
            4. Make GetHashCode with HashCode.Combine, from those same values.
            5. Keep those values from changing, with get-only properties. If they change, the hash code changes, and a set that filed the object under the old one can't find it.

            **Common mistakes:**

            - Equals without GetHashCode: warning **CS0659**, 'Rune' overrides Object.Equals(object o) but does not override Object.GetHashCode().
            - Leaving out override: warning **CS0114**, which says your Equals hides the one inherited from object. Array.IndexOf calls the inherited one, which is virtual, so it never sees yours.
            - `Equals(object obj)`, without the ?: warning **CS8765**, because the parameter's nullability doesn't match object's.
            - A cast, `(Rune)obj`, instead of is. Comparing a rune with anything that isn't a rune then stops the program with an InvalidCastException.
            - A value in GetHashCode that Equals ignores. Two equal objects could then have different hash codes.
            """,
        UnderTheHood = """
            **object's own versions.** object's Equals compares references. Its GetHashCode gives each object a number that has nothing to do with its data, and that stays the same for the object's whole life. That's why overriding Equals alone breaks sets: two equal runes, two unrelated numbers, two different bins.

            **HashCode.Combine.** It takes up to eight values and mixes them so that a small change in any one of them gives a very different number. That spreads objects evenly across the groups, so each group stays small. It also mixes in a random number chosen when the program starts, so the same rune gets a different hash code every time the program runs. Strings do the same. Never print a hash code, save one or show one as an ID: within one run, equal objects get equal hash codes, and that's the only promise.

            **The rules every Equals keeps.** .NET's code relies on them without checking:

            1. Everything equals itself.
            2. If a equals b, then b equals a.
            3. If a equals b and b equals c, then a equals c.
            4. The answer stays the same for as long as the two objects do.
            5. Comparing with null or with another type gives false, never a crash.

            The is check and get-only properties keep all five for you.
            """,
        Examples =
        [
            new WorkedExample(
                "The rune the quest wants",
                """
                Rune[] bag = [new Rune("Ember", 3), new Rune("Frost", 2)];
                var wanted = new Rune("Frost", 2);

                Console.WriteLine($"Equals: {bag[1].Equals(wanted)}");
                Console.WriteLine($"Found at: {Array.IndexOf(bag, wanted)}");
                Console.WriteLine($"==: {bag[1] == wanted}");

                class Rune(string element, int power)
                {
                    public string Element { get; } = element;
                    public int Power { get; } = power;

                    public override bool Equals(object? obj) =>
                        obj is Rune other && Element == other.Element && Power == other.Power;

                    public override int GetHashCode() => HashCode.Combine(Element, Power);
                }
                """,
                """
                This prints:

                ```text
                Equals: True
                Found at: 1
                ==: False
                ```

                wanted is a brand-new rune that was never in the bag. Equals compares element and power, so the frost rune at index 1 equals it, and Array.IndexOf, which compares with Equals, finds it there.

                The last line is the trap: == wasn't changed, so for a class it still asks whether they're the same object, and they aren't.

                **Try this:** delete both overrides and run it again. Equals says False, and IndexOf gives -1: without your Equals, a rune only equals itself.
                """),
            new WorkedExample(
                "Silver is silver",
                """
                var purse = Coins.FromParts(1, 50);
                var price = Coins.FromParts(0, 150);

                Console.WriteLine($"Purse equals price: {purse.Equals(price)}");
                Console.WriteLine($"Same hash code: {purse.GetHashCode() == price.GetHashCode()}");

                class Coins(int totalSilver)
                {
                    public int TotalSilver { get; } = totalSilver;

                    public static Coins FromParts(int gold, int silver) => new Coins(gold * 100 + silver);

                    public override bool Equals(object? obj) => obj is Coins other && TotalSilver == other.TotalSilver;

                    public override int GetHashCode() => HashCode.Combine(TotalSilver);
                }
                """,
                """
                This prints:

                ```text
                Purse equals price: True
                Same hash code: True
                ```

                At 100 silver to the gold, 1 gold and 50 silver is the same money as 150 silver. Coins keeps one number, its total in silver, so that's the only value Equals needs to compare, and the only one GetHashCode combines. Equal coins, equal hash codes: the rule is kept.

                The program compares the two hash codes with == instead of printing them, because the numbers themselves change every time the program runs.

                **Try this:** make price `Coins.FromParts(1, 49)`. Both lines say False. Different objects can share a hash code, but these almost never will.
                """),
            new WorkedExample(
                "Only the ID counts",
                """
                var fromJournal = new Quest("Z04-Q012", "The drowned bell");
                var fromSave = new Quest("Z04-Q012", "The drowned bell");
                fromSave.Step = 2;
                var nextQuest = new Quest("Z04-Q013", "The miller's debt");

                Console.WriteLine($"Journal and save: {fromJournal.Equals(fromSave)}");
                Console.WriteLine($"Journal and Q013: {fromJournal.Equals(nextQuest)}");

                class Quest(string id, string title)
                {
                    public string Id { get; } = id;
                    public string Title { get; } = title;
                    public int Step { get; set; }

                    public override bool Equals(object? obj) => obj is Quest other && Id == other.Id;

                    public override int GetHashCode() => HashCode.Combine(Id);
                }
                """,
                """
                This prints:

                ```text
                Journal and save: True
                Journal and Q013: False
                ```

                Emberfall's quest IDs tell the truth: Z04-Q012 is zone 4, quest 12. A quest loaded from a save is a different object, and it's further along, but it's the same quest, so Equals compares the ID and nothing else.

                Step can change, so it stays out of Equals and out of GetHashCode. The ID never changes, which is exactly what a value used for equality needs.

                **Try this:** give nextQuest the ID Z04-Q012 too. Now it equals the journal's quest, whatever its title says.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Rune("Ember", 3);
                var b = new Rune("Ember", 3);
                Console.WriteLine(a.Equals(b));
                Console.WriteLine(a == b);

                class Rune(string element, int power)
                {
                    public string Element { get; } = element;
                    public int Power { get; } = power;

                    public override bool Equals(object? obj) =>
                        obj is Rune other && Element == other.Element && Power == other.Power;

                    public override int GetHashCode() => HashCode.Combine(Element, Power);
                }
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "False, then True"],
                0,
                "Equals now compares values, so it's True. == wasn't changed, so for a class it still asks whether they're the same object: False. Lesson 2.15.4 makes == agree."),
            new PredictQuestion(
                """
                var ruby = new Gem("Ruby", 5);
                var big = new Gem("Ruby", 9);
                Console.WriteLine(ruby.Equals(big));

                class Gem(string name, int carats)
                {
                    public string Name { get; } = name;
                    public int Carats { get; } = carats;

                    public override bool Equals(object? obj) => obj is Gem other && Name == other.Name;

                    public override int GetHashCode() => HashCode.Combine(Name);
                }
                """,
                "What does this print?",
                ["True", "False", "Warning CS0659, then False", "It stops with an exception"],
                0,
                "This Equals compares names and nothing else, so a 5-carat ruby equals a 9-carat one. Equals means whatever you write, so choose the values that really make two the same."),
            new PredictQuestion(
                """
                var frost = new Rune("Frost", 2);
                Console.WriteLine(frost.Equals("Frost"));

                class Rune(string element, int power)
                {
                    public string Element { get; } = element;
                    public int Power { get; } = power;

                    public override bool Equals(object? obj) =>
                        obj is Rune other && Element == other.Element && Power == other.Power;

                    public override int GetHashCode() => HashCode.Combine(Element, Power);
                }
                """,
                "What does this print?",
                ["False", "True", "It stops with an InvalidCastException", "Error: a string can't be passed to Equals"],
                0,
                "Equals takes any object, so the string is allowed in. \"Frost\" isn't a Rune, so obj is Rune other is false, and so is the whole answer. That's what the is check is for: no crash."),
            new PredictQuestion(
                """
                Rune[] bag = [new Rune("Ember", 3), new Rune("Stone", 1), new Rune("Frost", 2)];
                Console.WriteLine(Array.IndexOf(bag, new Rune("Frost", 2)));

                class Rune(string element, int power)
                {
                    public string Element { get; } = element;
                    public int Power { get; } = power;

                    public override bool Equals(object? obj) =>
                        obj is Rune other && Element == other.Element && Power == other.Power;

                    public override int GetHashCode() => HashCode.Combine(Element, Power);
                }
                """,
                "What does this print?",
                ["2", "-1", "3", "1"],
                0,
                "Array.IndexOf compares with Equals, which compares values, so the new frost rune matches the one at index 2. Without the override it would be -1."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.2.e1",
                Tier = ExerciseTier.Core,
                Title = "Give the rune value equality",
                Prompt = """
                    This program prints `Same rune: False`, because Rune has only the reference equality it inherited. Override Equals to compare the element and the power, and GetHashCode to combine them with HashCode.Combine, so it prints:

                    ```text
                    Same rune: True
                    ```
                    """,
                StarterCode = """
                    var wanted = new Rune("Frost", 2);
                    var found = new Rune("Frost", 2);
                    Console.WriteLine($"Same rune: {found.Equals(wanted)}");

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;
                    }
                    """,
                ExpectedOutput = "Same rune: True",
                MustContain = ["public override bool Equals(object? obj)", "public override int GetHashCode()", "HashCode.Combine("],
                Hint = "Copy the shape from the lesson: obj is Rune other, then && Element == other.Element && Power == other.Power. GetHashCode returns HashCode.Combine(Element, Power).",
                Solution = """
                    var wanted = new Rune("Frost", 2);
                    var found = new Rune("Frost", 2);
                    Console.WriteLine($"Same rune: {found.Equals(wanted)}");

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj) =>
                            obj is Rune other && Element == other.Element && Power == other.Power;

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e2",
                Tier = ExerciseTier.Core,
                Title = "The key fits",
                Prompt = """
                    Write a class `Key` with read-only `Name` and `Teeth`, and give it value equality: override Equals to compare both, and GetHashCode to combine both. The door wants an `Iron key` with 3 teeth, and you found another Iron key with 3 teeth. Print whether the found key equals the wanted one, and whether it's the same object:

                    ```text
                    The key fits: True
                    Same object: False
                    ```
                    """,
                ExpectedOutput = "The key fits: True\nSame object: False",
                MustContain = ["override bool Equals(object? obj)", "override int GetHashCode()", "object.ReferenceEquals("],
                MustNotContain = ["True", "False"],
                Hint = "Equals checks obj is Key other, then compares Name and Teeth. Equal keys are still two objects, so ReferenceEquals says False.",
                Solution = """
                    var wanted = new Key("Iron key", 3);
                    var found = new Key("Iron key", 3);

                    Console.WriteLine($"The key fits: {found.Equals(wanted)}");
                    Console.WriteLine($"Same object: {object.ReferenceEquals(found, wanted)}");

                    class Key(string name, int teeth)
                    {
                        public string Name { get; } = name;
                        public int Teeth { get; } = teeth;

                        public override bool Equals(object? obj) =>
                            obj is Key other && Name == other.Name && Teeth == other.Teeth;

                        public override int GetHashCode() => HashCode.Combine(Name, Teeth);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e3",
                Tier = ExerciseTier.Core,
                Title = "Find the gold coin",
                Prompt = """
                    Write a class `Coin` with a read-only string `Metal` and int `Value`, with Equals and GetHashCode overridden to use both. Put three coins in an array: `Copper` worth 1, `Silver` worth 1 and `Gold` worth 1. Use Array.IndexOf to find a new Gold coin worth 1, and print where it is:

                    ```text
                    The gold coin is at index 2
                    ```
                    """,
                ExpectedOutput = "The gold coin is at index 2",
                MustContain = ["Array.IndexOf(", "override bool Equals", "override int GetHashCode"],
                MustNotContain = ["index 2"],
                Hint = "Array.IndexOf compares with Equals. Without your override, a coin made with new is never found, and you'd see -1.",
                Solution = """
                    Coin[] purse = [new Coin("Copper", 1), new Coin("Silver", 1), new Coin("Gold", 1)];
                    int index = Array.IndexOf(purse, new Coin("Gold", 1));
                    Console.WriteLine($"The gold coin is at index {index}");

                    class Coin(string metal, int value)
                    {
                        public string Metal { get; } = metal;
                        public int Value { get; } = value;

                        public override bool Equals(object? obj) =>
                            obj is Coin other && Metal == other.Metal && Value == other.Value;

                        public override int GetHashCode() => HashCode.Combine(Metal, Value);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e4",
                Tier = ExerciseTier.Core,
                Title = "The missing half",
                Prompt = """
                    This Rune overrides Equals but not GetHashCode, so Sharpen shows warning **CS0659**, and two equal runes would get different hash codes. Add GetHashCode, made with HashCode.Combine from the values Equals compares. Then add a line that checks the two runes' hash codes match, with `a.GetHashCode() == b.GetHashCode()`:

                    ```text
                    Equal: True
                    Same hash code: True
                    ```
                    """,
                StarterCode = """
                    var a = new Rune("Ember", 3);
                    var b = new Rune("Ember", 3);
                    Console.WriteLine($"Equal: {a.Equals(b)}");

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj) =>
                            obj is Rune other && Element == other.Element && Power == other.Power;
                    }
                    """,
                ExpectedOutput = "Equal: True\nSame hash code: True",
                MustContain = ["override int GetHashCode()", "HashCode.Combine(", "a.GetHashCode() == b.GetHashCode()"],
                Hint = "GetHashCode returns HashCode.Combine(Element, Power). Compare the two hash codes with ==; never print them, because they change every run.",
                Solution = """
                    var a = new Rune("Ember", 3);
                    var b = new Rune("Ember", 3);
                    Console.WriteLine($"Equal: {a.Equals(b)}");
                    Console.WriteLine($"Same hash code: {a.GetHashCode() == b.GetHashCode()}");

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj) =>
                            obj is Rune other && Element == other.Element && Power == other.Power;

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: potions on the shelf",
                Prompt = """
                    Without looking back, write a class `Potion` with read-only `Name` and `Heal`, and value equality: Equals and GetHashCode. The shelf holds a `Mint` potion healing 10, an `Ember` potion healing 25, another Mint healing 10 and a Mint healing 15. Loop over the shelf and use Equals to count the potions equal to a Mint potion healing 10:

                    ```text
                    Matching potions: 2
                    ```
                    """,
                ExpectedOutput = "Matching potions: 2",
                MustContain = ["override bool Equals", "override int GetHashCode", ".Equals(wanted)"],
                MustNotContain = ["potions: 2"],
                Hint = "Make the potion you want with new, then count with a foreach: if (potion.Equals(wanted)), add 1. The Mint that heals 15 has a different value, so it doesn't count.",
                Solution = """
                    Potion[] shelf = [new Potion("Mint", 10), new Potion("Ember", 25), new Potion("Mint", 10), new Potion("Mint", 15)];
                    var wanted = new Potion("Mint", 10);

                    int matches = 0;
                    foreach (Potion potion in shelf)
                    {
                        if (potion.Equals(wanted))
                        {
                            matches++;
                        }
                    }

                    Console.WriteLine($"Matching potions: {matches}");

                    class Potion(string name, int heal)
                    {
                        public string Name { get; } = name;
                        public int Heal { get; } = heal;

                        public override bool Equals(object? obj) =>
                            obj is Potion other && Name == other.Name && Heal == other.Heal;

                        public override int GetHashCode() => HashCode.Combine(Name, Heal);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e6",
                Tier = ExerciseTier.Stretch,
                Title = "One quest, two copies",
                Prompt = """
                    A quest is the same quest when its ID matches, whatever step it's at. Write a class `Quest` with read-only `Id` and `Title`, a `Step` that can be set, and Equals and GetHashCode that use the ID and nothing else.

                    Make the drowned-bell quest, `Z04-Q012`, `The drowned bell`, twice: once from the journal, and once from a save, which you then move to step 2. Then make quest `Z04-Q013`, `The miller's debt`. Print:

                    ```text
                    Journal and save: True
                    Journal and Q013: False
                    The save is at step 2
                    ```
                    """,
                ExpectedOutput = "Journal and save: True\nJournal and Q013: False\nThe save is at step 2",
                MustContain = ["override bool Equals", "override int GetHashCode", "Step { get; set; }"],
                MustNotContain = ["True", "False", "step 2"],
                Hint = "Equals compares Id == other.Id and nothing more, and GetHashCode combines only the Id. Step can change, so it must stay out of both.",
                Solution = """
                    var fromJournal = new Quest("Z04-Q012", "The drowned bell");
                    var fromSave = new Quest("Z04-Q012", "The drowned bell");
                    fromSave.Step = 2;
                    var debt = new Quest("Z04-Q013", "The miller's debt");

                    Console.WriteLine($"Journal and save: {fromJournal.Equals(fromSave)}");
                    Console.WriteLine($"Journal and Q013: {fromJournal.Equals(debt)}");
                    Console.WriteLine($"The save is at step {fromSave.Step}");

                    class Quest(string id, string title)
                    {
                        public string Id { get; } = id;
                        public string Title { get; } = title;
                        public int Step { get; set; }

                        public override bool Equals(object? obj) => obj is Quest other && Id == other.Id;

                        public override int GetHashCode() => HashCode.Combine(Id);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Compare everything that matters",
                Prompt = """
                    This Equals compares the element and forgets the power, so a frost rune of power 2 counts as equal to one of power 5. Fix Equals so it compares the power too, and add Power to GetHashCode, so it prints:

                    ```text
                    Frost 2 and Frost 2: True
                    Frost 2 and Frost 5: False
                    ```
                    """,
                StarterCode = """
                    var small = new Rune("Frost", 2);
                    var twin = new Rune("Frost", 2);
                    var big = new Rune("Frost", 5);

                    Console.WriteLine($"Frost 2 and Frost 2: {small.Equals(twin)}");
                    Console.WriteLine($"Frost 2 and Frost 5: {small.Equals(big)}");

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj) => obj is Rune other && Element == other.Element;

                        public override int GetHashCode() => HashCode.Combine(Element);
                    }
                    """,
                ExpectedOutput = "Frost 2 and Frost 2: True\nFrost 2 and Frost 5: False",
                MustContain = ["Power == other.Power", "HashCode.Combine(Element, Power)"],
                Hint = "Add && Power == other.Power to Equals. A hash code made from fewer values is still correct, but one made from every value Equals compares spreads objects better.",
                Solution = """
                    var small = new Rune("Frost", 2);
                    var twin = new Rune("Frost", 2);
                    var big = new Rune("Frost", 5);

                    Console.WriteLine($"Frost 2 and Frost 2: {small.Equals(twin)}");
                    Console.WriteLine($"Frost 2 and Frost 5: {small.Equals(big)}");

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj) =>
                            obj is Rune other && Element == other.Element && Power == other.Power;

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.2.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The bounty board",
                Prompt = """
                    The hunters' lodge pins bounties on a board, and your log lists the ones you've claimed. Write a class `Bounty` with read-only `Target` and `Reward`, and value equality. The board has a `Grey wolf` for 20 gold, a `Boar` for 15 and a `Bandit chief` for 60. Your log has the Bandit chief for 60 and the Grey wolf for 20, made as new objects.

                    For each bounty on the board, print `claimed` if Array.IndexOf finds it in your log, or `open` if it doesn't. Then print the total gold you've claimed:

                    ```text
                    Grey wolf, 20 gold: claimed
                    Boar, 15 gold: open
                    Bandit chief, 60 gold: claimed
                    Claimed: 80 gold
                    ```
                    """,
                ExpectedOutput = "Grey wolf, 20 gold: claimed\nBoar, 15 gold: open\nBandit chief, 60 gold: claimed\nClaimed: 80 gold",
                MustContain = ["Array.IndexOf(", "override bool Equals", "override int GetHashCode"],
                MustNotContain = ["80"],
                Hint = "Array.IndexOf(log, bounty) is -1 when the bounty isn't in the log, so >= 0 means it's been claimed. Keep a running total of the rewards you claimed.",
                Solution = """
                    Bounty[] board = [new Bounty("Grey wolf", 20), new Bounty("Boar", 15), new Bounty("Bandit chief", 60)];
                    Bounty[] log = [new Bounty("Bandit chief", 60), new Bounty("Grey wolf", 20)];

                    int claimed = 0;
                    foreach (Bounty bounty in board)
                    {
                        bool done = Array.IndexOf(log, bounty) >= 0;
                        if (done)
                        {
                            claimed += bounty.Reward;
                        }

                        Console.WriteLine($"{bounty.Target}, {bounty.Reward} gold: {(done ? "claimed" : "open")}");
                    }

                    Console.WriteLine($"Claimed: {claimed} gold");

                    class Bounty(string target, int reward)
                    {
                        public string Target { get; } = target;
                        public int Reward { get; } = reward;

                        public override bool Equals(object? obj) =>
                            obj is Bounty other && Target == other.Target && Reward == other.Reward;

                        public override int GetHashCode() => HashCode.Combine(Target, Reward);
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.2.d1",
                Prompt = """
                    Comparing a rune with a word should just say False, but this stops with an InvalidCastException: Unable to cast object of type 'System.String' to type 'Rune'. Change Equals to check the type with is instead of casting, so it prints:

                    ```text
                    True
                    False
                    ```
                    """,
                BrokenCode = """
                    var frost = new Rune("Frost", 2);
                    Console.WriteLine(frost.Equals(new Rune("Frost", 2)));
                    Console.WriteLine(frost.Equals("Frost"));

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj)
                        {
                            if (obj is null)
                            {
                                return false;
                            }

                            Rune other = (Rune)obj;
                            return Element == other.Element && Power == other.Power;
                        }

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                Hint = "A cast stops the program when the object isn't that type. obj is Rune other is simply false for null and for anything else, and names the rune when it's true.",
                Solution = """
                    var frost = new Rune("Frost", 2);
                    Console.WriteLine(frost.Equals(new Rune("Frost", 2)));
                    Console.WriteLine(frost.Equals("Frost"));

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj) =>
                            obj is Rune other && Element == other.Element && Power == other.Power;

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.2.d2",
                Prompt = """
                    Array.IndexOf should find the frost rune at index 1, but it prints -1. Sharpen shows warning **CS0114** on Equals: it hides the Equals inherited from object instead of replacing it, so IndexOf never calls it. Fix it so it prints:

                    ```text
                    1
                    ```
                    """,
                BrokenCode = """
                    Rune[] bag = [new Rune("Ember", 3), new Rune("Frost", 2)];
                    Console.WriteLine(Array.IndexOf(bag, new Rune("Frost", 2)));

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public bool Equals(object? obj) =>
                            obj is Rune other && Element == other.Element && Power == other.Power;

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
                ExpectedOutput = "1",
                Hint = "Only an override replaces a virtual method. One word is missing from the Equals line.",
                Solution = """
                    Rune[] bag = [new Rune("Ember", 3), new Rune("Frost", 2)];
                    Console.WriteLine(Array.IndexOf(bag, new Rune("Frost", 2)));

                    class Rune(string element, int power)
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public override bool Equals(object? obj) =>
                            obj is Rune other && Element == other.Element && Power == other.Power;

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What is a hash code?",
                null,
                ["A number worked out from an object's data, used to find it quickly", "A code that proves two references point at one object", "The address of an object in memory", "A number that's different for every object ever made"],
                0,
                "Sets and dictionaries file objects by hash code, so they can look in one small group instead of everywhere. Different objects can share a hash code; equal ones must."),
            new QuizQuestion(
                "You've overridden Equals in a class. What must you override with it?",
                null,
                ["GetHashCode", "ToString", "CompareTo", "Nothing else"],
                0,
                "Equals and GetHashCode go together, so equal objects get equal hash codes. Leave GetHashCode out and you get warning CS0659."),
            new QuizQuestion(
                "Which rule must every GetHashCode keep?",
                null,
                ["Equal objects must have equal hash codes", "Different objects must have different hash codes", "An object's hash code must be the same every time the program runs", "A hash code must never be negative"],
                0,
                "If two equal objects had different hash codes, a set would look for one in the wrong group. Different objects sharing a hash code is allowed, and HashCode.Combine changes from run to run."),
            new QuizQuestion(
                "A class overrides Equals to compare values. What does == compare for two of its objects?",
                null,
                ["Still whether they're the same object", "Their values, through Equals", "Their hash codes", "Nothing: == stops compiling"],
                0,
                "Overriding Equals leaves == alone. Lesson 2.15.4 gives a type an == that agrees with its Equals."),
            new QuizQuestion(
                "In this Equals, what happens when obj is null?",
                "public override bool Equals(object? obj) =>\n    obj is Rune other && Power == other.Power;",
                ["obj is Rune other is false, so Equals returns false", "It stops with a NullReferenceException", "It returns true", "Error CS0659"],
                0,
                "A type pattern never matches null, and && stops at the first false. That's why is, not a cast, is the way to check the type."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.2.c1", "How do you give a class value equality?", "Override Equals(object? obj) to compare the values that matter, and override GetHashCode to go with it."),
            new RecapCard("2.15.2.c2", "What is a hash code?", "A number worked out from an object's data, used to find it quickly. Equal objects must have equal hash codes."),
            new RecapCard("2.15.2.c3", "What's the easy way to write GetHashCode?", "Return HashCode.Combine with the same values Equals compares, such as HashCode.Combine(Element, Power)."),
            new RecapCard("2.15.2.c4", "Why check the type with is in Equals, not with a cast?", "obj is Rune other is false for null and for any other type, so Equals never crashes."),
        ],
    };

    private static LessonContent IEquatableOfT() => new()
    {
        LessonId = "2.15.3",
        Concept = """
            Equals(object? obj) accepts anything at all, so every call has to check the type before it can compare. `IEquatable<T>` is one of .NET's generic interfaces (lesson 2.13.8), and it promises a typed Equals instead: `bool Equals(T? other)`, which only accepts a T. Records implement it for themselves. This lesson writes it by hand, together with the two overrides from the last lesson, as the full set professionals write for a type with value equality.

            **Why you'd want it.** The typed Equals is checked by the compiler, so it gets straight to comparing. For a struct it saves even more: Equals(object?) boxes the struct (lesson 2.11.6), making a new object on the heap for every single comparison, and the typed one takes it as it is. A map position might be compared thousands of times a turn, against every trap, door and monster.

            Think of two doors into the treasury. One takes any parcel, so the guard has to open each one to see whether it's even coins before counting. The other is a slot the shape of a coin: whatever comes through it is coins, so the counting starts at once.

            **The full set, for a class:**

            ```
            var paid = new Coins(1, 50);
            var price = new Coins(1, 50);
            Console.WriteLine(paid.Equals(price));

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

            ```text
            True
            ```

            **Piece by piece:**

            - `: IEquatable<Coins>` promises a typed Equals, with Coins as the T.
            - `public bool Equals(Coins? other)` keeps the promise. The parameter has a ?, because the interface says other might be null, as CompareTo's did in lesson 2.13.8. `other is not null` deals with that, and the rest compares the values. This is the method that does the real work.
            - `Equals(object? obj)` hands over to it. `obj as Coins` (lesson 2.9.5) gives the coins when obj is coins, and null when it's null or anything else, and the typed Equals says false to null. Only one method compares, so the two Equals can never disagree.
            - GetHashCode uses the same values, as before.
            - `sealed` (lesson 2.8.8) stops other classes deriving from Coins. A derived class could add values that Coins's Equals knows nothing about, and equal would stop meaning equal. Seal a class whose equality you write, or use a record, which deals with families for you.

            **Which Equals runs?** Coins now has two methods called Equals, so they're overloads (lesson 1.13.2), and the compiler picks one from the declared type of the argument. `paid.Equals(price)` passes a Coins, so the typed one runs. Pass something declared as object, and Equals(object?) runs, and hands over.

            **Who uses it.** EqualityComparer<T>.Default (lesson 2.13.10) checks whether T implements IEquatable<T>, and if it does, calls the typed Equals. Array.IndexOf asks it, and so will Part 3's lists, sets and dictionaries.

            **The full set, for a struct.** A struct can't be null, so its typed Equals takes the struct itself, with no ?, and checks nothing first. And as only works with types that can be null, so the object version uses is instead:

            ```
            readonly struct Spot(int x, int y) : IEquatable<Spot>
            {
                public int X { get; } = x;
                public int Y { get; } = y;

                public bool Equals(Spot other) => X == other.X && Y == other.Y;

                public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                public override int GetHashCode() => HashCode.Combine(X, Y);
            }
            ```

            **The rules:**

            1. Add `: IEquatable<T>`, with your own type as T.
            2. The typed Equals does the comparing: `Equals(T? other)` in a class, `Equals(T other)` in a struct.
            3. Equals(object?) hands over: `Equals(obj as T)` in a class, `obj is T other && Equals(other)` in a struct.
            4. GetHashCode combines the same values.
            5. Seal a class whose equality you write.

            **Common mistakes:**

            - Promising the interface without its method, or with the wrong parameter type: **CS0535**, the class doesn't implement the interface member IEquatable<Coins>.Equals.
            - `Equals(Coins other)` in a class, with no ?: warning **CS8767**, because the parameter's nullability doesn't match the interface's.
            - `obj as Spot` in a struct: **CS0077**, which says as must be used with a reference type or a nullable type.
            - Two Equals that each compare in their own way. They'll disagree one day. Make the object version hand over to the typed one.
            """,
        UnderTheHood = """
            **What boxing costs here.** Calling Equals(object?) on a struct boxes the argument: a new object on the heap, which the garbage collector has to clear away later (lesson 2.11.2). For one comparison that's nothing. For every step of a pathfinder checking every spot on a map, it adds up. The typed Equals takes the struct straight from the stack, with no box at all.

            **How EqualityComparer<T>.Default chooses.** The first time it's asked for a T, it looks at T while the program runs. If T implements IEquatable<T>, it makes a comparer that calls your typed Equals; otherwise it makes one that calls Equals(object?). Then it keeps that comparer for every later call. So Array.IndexOf on an array of Spots compares them with Equals(Spot), and never boxes a single one.

            **What a record writes.** For `record Coins(int Gold, int Silver)`, the compiler writes this whole set for you: the typed Equals, the override of Equals(object?), GetHashCode, and == and != too. It adds one more check, that both sides are exactly the same type of record, which is how records stay correct even in a family of records. That's the work you'd otherwise do by hand, and why lesson 2.12.7 makes a type that's defined by its values a record. Write the set yourself for a class or struct that can't be one, or that compares only some of its values, such as a quest by its ID.
            """,
        Examples =
        [
            new WorkedExample(
                "Coins, the full set",
                """
                Coins[] purses = [new Coins(0, 75), new Coins(1, 50), new Coins(2, 0)];
                var price = new Coins(1, 50);

                Console.WriteLine($"Equals: {purses[1].Equals(price)}");
                Console.WriteLine($"Found at: {Array.IndexOf(purses, price)}");
                Console.WriteLine($"Equals null: {price.Equals(null)}");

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
                This prints:

                ```text
                Equals: True
                Found at: 1
                Equals null: False
                ```

                The first line calls the typed Equals directly, because the argument is a Coins. Array.IndexOf asks EqualityComparer<Coins>.Default, which sees IEquatable<Coins> and calls the typed Equals too, finding the purse at index 1. Comparing with null is simply false: `other is not null` sees to that.

                **Try this:** take `other is not null &&` out of the typed Equals. The first two lines still work, but the last one stops with a NullReferenceException, because there's no other.Gold to read.
                """),
            new WorkedExample(
                "Spots on the map",
                """
                Spot[] traps = [new Spot(1, 2), new Spot(3, 4)];
                Spot[] path = [new Spot(0, 2), new Spot(1, 2), new Spot(2, 2)];

                foreach (Spot step in path)
                {
                    string note = Array.IndexOf(traps, step) >= 0 ? "a trap!" : "safe";
                    Console.WriteLine($"({step.X}, {step.Y}): {note}");
                }

                readonly struct Spot(int x, int y) : IEquatable<Spot>
                {
                    public int X { get; } = x;
                    public int Y { get; } = y;

                    public bool Equals(Spot other) => X == other.X && Y == other.Y;

                    public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                    public override int GetHashCode() => HashCode.Combine(X, Y);
                }
                """,
                """
                This prints:

                ```text
                (0, 2): safe
                (1, 2): a trap!
                (2, 2): safe
                ```

                Each step of the path is checked against the traps with Array.IndexOf, which uses Equals(Spot): no boxes, however long the path. The typed Equals has no null check, because a Spot can't be null.

                A plain struct already had an Equals that compared its fields (lesson 2.12.6 told you how), but it had to box, and to find the fields while the program ran. This one is written for Spot's two ints.

                **Try this:** add a third trap at (2, 2). The last step becomes a trap too.
                """),
            new WorkedExample(
                "Records do it already",
                """
                object ruby = new Gem("Ruby", 5);
                object granite = new Stone("Granite", 9);

                bool gemPromises = ruby is IEquatable<Gem>;
                bool stonePromises = granite is IEquatable<Stone>;

                Console.WriteLine($"Gem: {gemPromises}");
                Console.WriteLine($"Stone: {stonePromises}");

                record Gem(string Name, int Carats);

                class Stone(string name, int weight)
                {
                    public string Name { get; } = name;
                    public int Weight { get; } = weight;
                }
                """,
                """
                This prints:

                ```text
                Gem: True
                Stone: False
                ```

                `is` with an interface asks whether the object's type keeps that promise (lesson 2.10.4). Gem is a record, and the compiler wrote the whole set of equality members for it, IEquatable<Gem> included. Stone is a plain class, which promised nothing.

                The two objects sit in object variables, the way code meets objects when it's handed them without knowing their types. The check happens while the program runs, on the object's real type.

                **Try this:** make Stone a record, `record Stone(string Name, int Weight);`. Both lines say True.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var a = new Coins(1, 50);
                object b = new Coins(1, 50);
                Console.WriteLine(a.Equals(b));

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
                "Which Equals runs first, and what does it print?",
                ["Equals(object?), which hands over to the typed one: True", "Equals(Coins?) directly: True", "Equals(object?), which compares references: False", "Neither: b isn't declared as Coins, so it's an error"],
                0,
                "The compiler picks the overload from the argument's declared type, and b is declared object. So Equals(object? obj) runs, obj as Coins gives the coins back, and the typed Equals compares them."),
            new PredictQuestion(
                """
                var price = new Coins(1, 50);
                Console.WriteLine(price.Equals("1g 50s"));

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
                "What does this print?",
                ["False", "True", "It stops with an InvalidCastException", "Error CS0535"],
                0,
                "A string goes to Equals(object?). A string isn't coins, so obj as Coins is null, and the typed Equals says false to null. as never throws."),
            new PredictQuestion(
                """
                Spot[] camps = [new Spot(0, 0), new Spot(4, 1), new Spot(2, 3)];
                Console.WriteLine(Array.IndexOf(camps, new Spot(2, 3)));

                readonly struct Spot(int x, int y) : IEquatable<Spot>
                {
                    public int X { get; } = x;
                    public int Y { get; } = y;

                    public bool Equals(Spot other) => X == other.X && Y == other.Y;

                    public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                    public override int GetHashCode() => HashCode.Combine(X, Y);
                }
                """,
                "What does this print?",
                ["2", "-1", "3", "0"],
                0,
                "Array.IndexOf compares with Equals(Spot), which compares X and Y. The spot (2, 3) is the third element, at index 2."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.3.e1",
                Tier = ExerciseTier.Core,
                Title = "Add the typed Equals",
                Prompt = """
                    Coins has value equality, but only through Equals(object?). Make it implement `IEquatable<Coins>`: add `public bool Equals(Coins? other)` to do the comparing, and change the override so it hands over with `Equals(obj as Coins)`. It should still print:

                    ```text
                    True
                    False
                    ```
                    """,
                StarterCode = """
                    var paid = new Coins(1, 50);
                    var price = new Coins(1, 50);
                    var tip = new Coins(0, 5);

                    Console.WriteLine(paid.Equals(price));
                    Console.WriteLine(paid.Equals(tip));

                    sealed class Coins(int gold, int silver)
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;

                        public override bool Equals(object? obj) =>
                            obj is Coins other && Gold == other.Gold && Silver == other.Silver;

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                MustContain = ["IEquatable<Coins>", "public bool Equals(Coins? other)", "Equals(obj as Coins)"],
                Hint = "The typed Equals starts with other is not null &&, then compares Gold and Silver. The override becomes one line: => Equals(obj as Coins);",
                Solution = """
                    var paid = new Coins(1, 50);
                    var price = new Coins(1, 50);
                    var tip = new Coins(0, 5);

                    Console.WriteLine(paid.Equals(price));
                    Console.WriteLine(paid.Equals(tip));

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
            },
            new Exercise
            {
                Id = "2.15.3.e2",
                Tier = ExerciseTier.Core,
                Title = "A key with the full set",
                Prompt = """
                    Write a sealed class `Key` with read-only `Name` and `Teeth`, that implements `IEquatable<Key>`: a typed Equals that does the comparing, an Equals(object?) that hands over to it, and GetHashCode. The door wants an `Iron key` with 3 teeth. Check a found Iron key with 3 teeth, and a `Brass key` with 3 teeth:

                    ```text
                    Iron key fits: True
                    Brass key fits: False
                    ```
                    """,
                ExpectedOutput = "Iron key fits: True\nBrass key fits: False",
                MustContain = ["IEquatable<Key>", "public bool Equals(Key? other)", "override bool Equals(object? obj)", "override int GetHashCode()"],
                MustNotContain = ["True", "False"],
                Hint = "Three members: Equals(Key? other) compares, Equals(object? obj) => Equals(obj as Key), and GetHashCode combines Name and Teeth.",
                Solution = """
                    var wanted = new Key("Iron key", 3);
                    var iron = new Key("Iron key", 3);
                    var brass = new Key("Brass key", 3);

                    Console.WriteLine($"Iron key fits: {iron.Equals(wanted)}");
                    Console.WriteLine($"Brass key fits: {brass.Equals(wanted)}");

                    sealed class Key(string name, int teeth) : IEquatable<Key>
                    {
                        public string Name { get; } = name;
                        public int Teeth { get; } = teeth;

                        public bool Equals(Key? other) =>
                            other is not null && Name == other.Name && Teeth == other.Teeth;

                        public override bool Equals(object? obj) => Equals(obj as Key);

                        public override int GetHashCode() => HashCode.Combine(Name, Teeth);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e3",
                Tier = ExerciseTier.Core,
                Title = "On the trap",
                Prompt = """
                    Write a readonly struct `Spot` with read-only `X` and `Y`, that implements `IEquatable<Spot>`, with the struct's version of the full set. Ayla stands at (2, 5), the trap is at (2, 5) and the camp is at (0, 0). Print:

                    ```text
                    On the trap: True
                    At camp: False
                    ```
                    """,
                ExpectedOutput = "On the trap: True\nAt camp: False",
                MustContain = ["readonly struct Spot", "IEquatable<Spot>", "public bool Equals(Spot other)", "obj is Spot other"],
                MustNotContain = ["True", "False"],
                Hint = "A struct can't be null: the typed Equals takes Spot other, with no ?, and the object version is obj is Spot other && Equals(other).",
                Solution = """
                    var ayla = new Spot(2, 5);
                    var trap = new Spot(2, 5);
                    var camp = new Spot(0, 0);

                    Console.WriteLine($"On the trap: {ayla.Equals(trap)}");
                    Console.WriteLine($"At camp: {ayla.Equals(camp)}");

                    readonly struct Spot(int x, int y) : IEquatable<Spot>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(Spot other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(X, Y);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e4",
                Tier = ExerciseTier.Core,
                Title = "Search the bag",
                Prompt = """
                    Rune has the full set, but this search compares with ==, which still asks whether two runes are the same object, so it never finds the new frost rune. Replace the loop with one call to Array.IndexOf, which uses the typed Equals, so it prints:

                    ```text
                    Found at index 1
                    ```
                    """,
                StarterCode = """
                    Rune[] bag = [new Rune("Ember", 3), new Rune("Frost", 2), new Rune("Stone", 1)];
                    var wanted = new Rune("Frost", 2);

                    int found = -1;
                    for (int i = 0; i < bag.Length; i++)
                    {
                        if (bag[i] == wanted)
                        {
                            found = i;
                        }
                    }

                    Console.WriteLine(found >= 0 ? $"Found at index {found}" : "Not in the bag");

                    sealed class Rune(string element, int power) : IEquatable<Rune>
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public bool Equals(Rune? other) =>
                            other is not null && Element == other.Element && Power == other.Power;

                        public override bool Equals(object? obj) => Equals(obj as Rune);

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
                ExpectedOutput = "Found at index 1",
                MustContain = ["Array.IndexOf(bag, wanted)"],
                MustNotContain = ["bag[i] == wanted"],
                Hint = "int found = Array.IndexOf(bag, wanted); does the whole search, and gives -1 when nothing matches, just as the loop did.",
                Solution = """
                    Rune[] bag = [new Rune("Ember", 3), new Rune("Frost", 2), new Rune("Stone", 1)];
                    var wanted = new Rune("Frost", 2);

                    int found = Array.IndexOf(bag, wanted);
                    Console.WriteLine(found >= 0 ? $"Found at index {found}" : "Not in the bag");

                    sealed class Rune(string element, int power) : IEquatable<Rune>
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public bool Equals(Rune? other) =>
                            other is not null && Element == other.Element && Power == other.Power;

                        public override bool Equals(object? obj) => Equals(obj as Rune);

                        public override int GetHashCode() => HashCode.Combine(Element, Power);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: herbs",
                Prompt = """
                    Without looking back, write a sealed class `Herb` with read-only `Name` and `Potency`, and the full set for a class: `IEquatable<Herb>`, the typed Equals, an Equals(object?) that hands over, and GetHashCode. The herbalist's shelf holds `Mint` with potency 2, `Sage` with 3 and `Bloodroot` with 5. Find a new Bloodroot of potency 5 on the shelf with Array.IndexOf, then check what the typed Equals says to null:

                    ```text
                    Found at: 2
                    Equals null: False
                    ```
                    """,
                ExpectedOutput = "Found at: 2\nEquals null: False",
                MustContain = ["IEquatable<Herb>", "Equals(obj as Herb)", "Array.IndexOf("],
                MustNotContain = ["Found at: 2", "False"],
                Hint = "Start the typed Equals with other is not null &&. herb.Equals(null) picks the typed Equals, and gives false.",
                Solution = """
                    Herb[] shelf = [new Herb("Mint", 2), new Herb("Sage", 3), new Herb("Bloodroot", 5)];
                    var wanted = new Herb("Bloodroot", 5);

                    Console.WriteLine($"Found at: {Array.IndexOf(shelf, wanted)}");
                    Console.WriteLine($"Equals null: {wanted.Equals(null)}");

                    sealed class Herb(string name, int potency) : IEquatable<Herb>
                    {
                        public string Name { get; } = name;
                        public int Potency { get; } = potency;

                        public bool Equals(Herb? other) =>
                            other is not null && Name == other.Name && Potency == other.Potency;

                        public override bool Equals(object? obj) => Equals(obj as Herb);

                        public override int GetHashCode() => HashCode.Combine(Name, Potency);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Matching damage",
                Prompt = """
                    Write a readonly struct `Damage` with read-only `Min` and `Max`, and the struct's full set. The armoury's weapons hit for 4-9, 2-6, 4-9, 4-8 and 4-9. Count the ones that hit for exactly 4-9, using the typed Equals:

                    ```text
                    Weapons that hit for 4-9: 3
                    ```
                    """,
                ExpectedOutput = "Weapons that hit for 4-9: 3",
                MustContain = ["readonly struct Damage", "IEquatable<Damage>", "public bool Equals(Damage other)"],
                MustNotContain = ["4-9: 3"],
                Hint = "Make the damage you're looking for with new, then loop over the armoury and add 1 each time weapon.Equals(wanted). Print the wanted Min and Max from the struct, too.",
                Solution = """
                    Damage[] armoury = [new Damage(4, 9), new Damage(2, 6), new Damage(4, 9), new Damage(4, 8), new Damage(4, 9)];
                    var wanted = new Damage(4, 9);

                    int count = 0;
                    foreach (Damage weapon in armoury)
                    {
                        if (weapon.Equals(wanted))
                        {
                            count++;
                        }
                    }

                    Console.WriteLine($"Weapons that hit for {wanted.Min}-{wanted.Max}: {count}");

                    readonly struct Damage(int min, int max) : IEquatable<Damage>
                    {
                        public int Min { get; } = min;
                        public int Max { get; } = max;

                        public bool Equals(Damage other) => Min == other.Min && Max == other.Max;

                        public override bool Equals(object? obj) => obj is Damage other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(Min, Max);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Two Equals that disagree",
                Prompt = """
                    A newer save renamed the drowned-bell quest, but its ID, Z04-Q012, is the same. The typed Equals compares IDs, but the object version compares titles, so the two disagree. Make Equals(object?) hand over to the typed one, so both lines agree:

                    ```text
                    Typed: True
                    As objects: True
                    ```
                    """,
                StarterCode = """
                    var fromJournal = new Quest("Z04-Q012", "The drowned bell");
                    var fromSave = new Quest("Z04-Q012", "The bell beneath the mere");
                    object saved = fromSave;

                    Console.WriteLine($"Typed: {fromJournal.Equals(fromSave)}");
                    Console.WriteLine($"As objects: {fromJournal.Equals(saved)}");

                    sealed class Quest(string id, string title) : IEquatable<Quest>
                    {
                        public string Id { get; } = id;
                        public string Title { get; } = title;

                        public bool Equals(Quest? other) => other is not null && Id == other.Id;

                        public override bool Equals(object? obj) => obj is Quest other && Title == other.Title;

                        public override int GetHashCode() => HashCode.Combine(Id);
                    }
                    """,
                ExpectedOutput = "Typed: True\nAs objects: True",
                MustContain = ["Equals(obj as Quest)"],
                Hint = "saved is declared object, so the second line runs Equals(object?). Make that method one line that calls the typed Equals, so there's only one idea of equal.",
                Solution = """
                    var fromJournal = new Quest("Z04-Q012", "The drowned bell");
                    var fromSave = new Quest("Z04-Q012", "The bell beneath the mere");
                    object saved = fromSave;

                    Console.WriteLine($"Typed: {fromJournal.Equals(fromSave)}");
                    Console.WriteLine($"As objects: {fromJournal.Equals(saved)}");

                    sealed class Quest(string id, string title) : IEquatable<Quest>
                    {
                        public string Id { get; } = id;
                        public string Title { get; } = title;

                        public bool Equals(Quest? other) => other is not null && Id == other.Id;

                        public override bool Equals(object? obj) => Equals(obj as Quest);

                        public override int GetHashCode() => HashCode.Combine(Id);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.3.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Dig for treasure",
                Prompt = """
                    Write a readonly struct `Spot` with `X` and `Y`, the struct's full set, and a ToString that gives `(2, 1)`. Treasure is buried at (2, 1) and (4, 3). Ayla walks to (1, 1), (2, 1), (3, 1), back to (2, 1), then (4, 3), and digs at every step.

                    Keep an array of the spots she's dug, starting empty. At each step: if she's dug there already, print `already dug`. Otherwise add the spot to the dug array, and print `treasure!` if it's a treasure spot, or `nothing` if not. Use Array.IndexOf for both checks, and finish with the number of treasures found:

                    ```text
                    (1, 1): nothing
                    (2, 1): treasure!
                    (3, 1): nothing
                    (2, 1): already dug
                    (4, 3): treasure!
                    Treasure found: 2
                    ```
                    """,
                ExpectedOutput = "(1, 1): nothing\n(2, 1): treasure!\n(3, 1): nothing\n(2, 1): already dug\n(4, 3): treasure!\nTreasure found: 2",
                MustContain = ["IEquatable<Spot>", "Array.IndexOf(", "public bool Equals(Spot other)"],
                MustNotContain = ["found: 2"],
                Hint = "Spot[] dug = []; starts empty, and dug = [.. dug, step]; adds a spot (lesson 1.15.1). Check dug first: a spot already dug is never treasure twice.",
                Solution = """
                    Spot[] treasure = [new Spot(2, 1), new Spot(4, 3)];
                    Spot[] walk = [new Spot(1, 1), new Spot(2, 1), new Spot(3, 1), new Spot(2, 1), new Spot(4, 3)];
                    Spot[] dug = [];
                    int found = 0;

                    foreach (Spot step in walk)
                    {
                        string result;
                        if (Array.IndexOf(dug, step) >= 0)
                        {
                            result = "already dug";
                        }
                        else
                        {
                            dug = [.. dug, step];
                            if (Array.IndexOf(treasure, step) >= 0)
                            {
                                found++;
                                result = "treasure!";
                            }
                            else
                            {
                                result = "nothing";
                            }
                        }

                        Console.WriteLine($"{step}: {result}");
                    }

                    Console.WriteLine($"Treasure found: {found}");

                    readonly struct Spot(int x, int y) : IEquatable<Spot>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(Spot other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(X, Y);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.3.d1",
                Prompt = """
                    This won't run: Sharpen reports **CS0077**, which says the as operator must be used with a reference type or a nullable type. Spot is a struct, so it can't be null, and as has nothing to give back when obj isn't a Spot. Fix the object version of Equals so it prints:

                    ```text
                    True
                    False
                    ```
                    """,
                BrokenCode = """
                    var camp = new Spot(0, 0);
                    Console.WriteLine(camp.Equals(new Spot(0, 0)));
                    Console.WriteLine(camp.Equals("camp"));

                    readonly struct Spot(int x, int y) : IEquatable<Spot>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(Spot other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => Equals(obj as Spot);

                        public override int GetHashCode() => HashCode.Combine(X, Y);
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                Hint = "In a struct, the object version checks the type with is, and only calls the typed Equals when it matches.",
                Solution = """
                    var camp = new Spot(0, 0);
                    Console.WriteLine(camp.Equals(new Spot(0, 0)));
                    Console.WriteLine(camp.Equals("camp"));

                    readonly struct Spot(int x, int y) : IEquatable<Spot>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(Spot other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(X, Y);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.3.d2",
                Prompt = """
                    The second comparison stops with a NullReferenceException. A string isn't coins, so `obj as Coins` hands the typed Equals a null, and the ! (lesson 2.5.9) told the compiler not to worry about it. Take the ! out and check for null properly, so it prints:

                    ```text
                    True
                    False
                    ```
                    """,
                BrokenCode = """
                    var price = new Coins(1, 50);
                    Console.WriteLine(price.Equals(new Coins(1, 50)));
                    Console.WriteLine(price.Equals("1g 50s"));

                    sealed class Coins(int gold, int silver) : IEquatable<Coins>
                    {
                        public int Gold { get; } = gold;
                        public int Silver { get; } = silver;

                        public bool Equals(Coins? other) => Gold == other!.Gold && Silver == other.Silver;

                        public override bool Equals(object? obj) => Equals(obj as Coins);

                        public override int GetHashCode() => HashCode.Combine(Gold, Silver);
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                Hint = "other is not null && at the start of the typed Equals stops before other.Gold is read, whenever other is null.",
                Solution = """
                    var price = new Coins(1, 50);
                    Console.WriteLine(price.Equals(new Coins(1, 50)));
                    Console.WriteLine(price.Equals("1g 50s"));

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
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What does IEquatable<T> promise?",
                null,
                ["A typed Equals: bool Equals(T? other)", "A GetHashCode that never repeats", "An == operator for T", "A CompareTo method"],
                0,
                "Its one member is a typed Equals. Implement it, and EqualityComparer<T>.Default, Array.IndexOf and Part 3's collections use it."),
            new QuizQuestion(
                "In a class with the full set, what should Equals(object? obj) do?",
                null,
                ["Hand over to the typed Equals: Equals(obj as Coins)", "Compare the values itself, a second time", "Always return false", "Compare references, as object's does"],
                0,
                "One method does the comparing, and the other hands over to it, so the two can never disagree."),
            new QuizQuestion(
                "Why does a struct's typed Equals take Spot other, with no ?, and check nothing first?",
                null,
                ["A struct can't be null", "Structs can't use ?", "The compiler checks the values for you", "Structs are always equal"],
                0,
                "Only reference types and nullable value types can hold null. A Spot is always a real Spot, so there's nothing to check."),
            new QuizQuestion(
                "Why is a typed Equals quicker than Equals(object?) for a struct?",
                null,
                ["Equals(object?) boxes the struct for every comparison; the typed one doesn't", "The typed one compares fewer values", "The typed one runs on a faster computer", "It isn't quicker"],
                0,
                "Passing a struct as an object makes a box on the heap each time (lesson 2.11.6). The typed Equals takes the struct as it is."),
            new QuizQuestion(
                "Why seal a class whose equality you write?",
                null,
                ["A derived class could add values its Equals knows nothing about, and equal would stop meaning equal", "IEquatable<T> only works on sealed classes", "Without sealed, Equals won't compile", "sealed makes GetHashCode return smaller numbers"],
                0,
                "Coins's Equals only knows Coins's values. Sealing it means there's never a derived class it can't compare properly. Records handle families for you."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.3.c1", "What is IEquatable<T>?", ".NET's generic interface for a typed Equals, bool Equals(T? other). EqualityComparer<T>.Default, and Array.IndexOf through it, call it when it's there."),
            new RecapCard("2.15.3.c2", "What's the full set of equality members for a class?", "A typed Equals(T? other) that compares, an Equals(object? obj) that hands over with Equals(obj as T), and GetHashCode from the same values."),
            new RecapCard("2.15.3.c3", "How does a struct's Equals(object?) hand over?", "obj is Spot other && Equals(other). as can't be used with a struct (CS0077)."),
            new RecapCard("2.15.3.c4", "Why write a typed Equals for a struct?", "Equals(object?) boxes the struct for every comparison; the typed one takes it as it is."),
        ],
    };

    private static LessonContent EqualsAndNotEqualsOperators() => new()
    {
        LessonId = "2.15.4",
        Concept = """
            Coins now has value equality through Equals, but `paid == price` still asks whether they're the same object. That's two answers to one question, and sooner or later someone writes `if (paid == price)` and gets the wrong one. So a type with value equality should give == and != the same meaning, with the operator overloading from unit 2.14.

            Think of the rulebook at the bank, and the clerk at the counter. If the rulebook says two purses of 1 gold and 50 silver are equal, but the clerk says they aren't, someone will believe the wrong one. Teach the clerk to read the rulebook.

            **== and != that use Equals:**

            ```
            var paid = new Coins(1, 50);
            var price = new Coins(1, 50);
            Console.WriteLine(paid == price);
            Console.WriteLine(paid != price);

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
            ```

            ```text
            True
            False
            ```

            **Piece by piece:**

            - `public static bool operator ==` is shaped like any operator (lesson 2.14.1): public static, the return type, the keyword operator and the symbol. == answers yes or no, so it returns bool.
            - The parameters are `Coins?`, because either side of == might be null.
            - The body deals with null first. If left is null, the two are equal only when right is null too. Otherwise left is a real Coins, so ask its Equals, which already knows how to handle a null right.
            - != is "not ==": `!(left == right)`. Written that way, the two can never disagree.

            **Use is null inside.** Inside your own ==, never write `left == null`. That calls your == again, which calls it again, and again, forever, until the program crashes with a stack overflow (lesson 1.14.4). `is null` checks the reference itself, and no type's == can change what it means, which is why `x is null` is the safest null check anywhere.

            **For a struct.** A struct can't be null, so its operators just ask Equals:

            ```
            public static bool operator ==(Spot left, Spot right) => left.Equals(right);

            public static bool operator !=(Spot left, Spot right) => !left.Equals(right);
            ```

            That gives a struct the == it was missing in lesson 2.11.3. Records and record structs have both operators already, made from their equality, and C# won't let you write your own.

            **Chosen while compiling.** Operators are static, so the compiler picks one from the declared types (lesson 2.14.1). Two Coins variables use your ==. Two object variables holding coins use the == every reference type shares, which compares references. Equals is virtual, so it doesn't have this trap.

            **When to write them.** Only for types that behave like values, with value equality: coins, a spot on the map, a quest's ID. A hero or a companion has an identity, so leave its == alone, and == keeps meaning "this very one".

            **The rules:**

            1. Write == and != together, both public static bool, in a type that already has Equals and GetHashCode.
            2. In a class, == deals with null using is null, then asks Equals.
            3. != is `!(left == right)`.
            4. In a struct, both just ask Equals.
            5. Only for types that are values.

            **Common mistakes:**

            - Writing one without the other: **CS0216**, which says operator == needs a matching operator != to be defined too, or the other way round.
            - Writing == and != without overriding Equals and GetHashCode: warnings **CS0660** and **CS0661**. Write the whole set.
            - `left == null` inside your ==: a stack overflow, which crashes the program.
            - Comparing through object variables, and expecting your ==.
            """,
        UnderTheHood = """
            **Methods with special names.** As lesson 2.14.1 showed for +, the compiler turns `operator ==` into a static method, called op_Equality, and != into op_Inequality. `paid == price` becomes a call to op_Equality with paid and price. Because they're static, they can't be virtual: the runtime type of the objects never gets a say, only the declared types.

            **Why is null is safe.** For `x is null`, the compiler checks the reference directly, and never calls an == that the type declares. `x == null` does call the type's ==, if it has one. Most of the time the two give the same answer; inside your own ==, only one of them doesn't call itself.

            **string does exactly this.** In .NET's own code, string's == is an operator that calls string.Equals, which compares the text. That's how string got the value equality you've used since Part 1, even though string is a class.

            **A record's ==.** The compiler writes it for every record: true when both sides are the same object, or both are null, and otherwise whatever Equals says. It's the same shape as yours.
            """,
        Examples =
        [
            new WorkedExample(
                "Paying at the counter",
                """
                var price = new Coins(1, 50);
                Coins[] offers = [new Coins(1, 50), new Coins(1, 40), new Coins(2, 0)];

                foreach (Coins offer in offers)
                {
                    string verdict = offer == price ? "exact" : "not exact";
                    Console.WriteLine($"{offer.Gold}g {offer.Silver}s: {verdict}");
                }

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
                This prints:

                ```text
                1g 50s: exact
                1g 40s: not exact
                2g 0s: not exact
                ```

                `offer == price` reads the way you'd say it, and now it means what you'd mean: the same amount of money. The first offer is a different object from price, but it's 1 gold and 50 silver, so == calls Equals, and Equals says yes.

                2 gold is more than the price, but it isn't the exact price: == is about equal, not about enough.

                **Try this:** delete the two operators and run it again. Every offer is `not exact`, because == has gone back to comparing references.
                """),
            new WorkedExample(
                "Spots with ==",
                """
                var trap = new Spot(3, 4);
                Spot[] path = [new Spot(1, 4), new Spot(2, 4), new Spot(3, 4)];

                foreach (Spot step in path)
                {
                    string note = step == trap ? "the trap snaps shut!" : "safe";
                    Console.WriteLine($"({step.X}, {step.Y}): {note}");
                }

                readonly struct Spot(int x, int y) : IEquatable<Spot>
                {
                    public int X { get; } = x;
                    public int Y { get; } = y;

                    public bool Equals(Spot other) => X == other.X && Y == other.Y;

                    public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                    public override int GetHashCode() => HashCode.Combine(X, Y);

                    public static bool operator ==(Spot left, Spot right) => left.Equals(right);

                    public static bool operator !=(Spot left, Spot right) => !left.Equals(right);
                }
                """,
                """
                This prints:

                ```text
                (1, 4): safe
                (2, 4): safe
                (3, 4): the trap snaps shut!
                ```

                A struct you write has no == of its own; `step == trap` was CS0019 in lesson 2.11.3. With these two operators it works, and it calls the typed Equals, so nothing is boxed. There's no null to deal with, because a Spot is always a real Spot.

                **Try this:** delete the operator != and run it. The program doesn't compile: CS0216, because the two come as a pair.
                """),
            new WorkedExample(
                "The declared type decides",
                """
                var paid = new Coins(1, 50);
                var price = new Coins(1, 50);
                object heldPaid = paid;
                object heldPrice = price;

                Console.WriteLine($"As Coins, ==: {paid == price}");
                Console.WriteLine($"As objects, ==: {heldPaid == heldPrice}");
                Console.WriteLine($"As objects, Equals: {heldPaid.Equals(heldPrice)}");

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
                This prints:

                ```text
                As Coins, ==: True
                As objects, ==: False
                As objects, Equals: True
                ```

                The same two objects, three answers. The compiler picks == from the declared types: paid and price are Coins, so your == runs. heldPaid and heldPrice are declared object, so the compiler picks the == that every reference type shares, which compares references.

                Equals is virtual, so the runtime type decides: the objects are Coins, so Coins's Equals runs whichever kind of variable holds them. When you can't be sure of the declared type, Equals is the one to trust.

                **Try this:** change the second line to compare `(Coins)heldPaid == (Coins)heldPrice`. The casts change the declared types, and your == runs: True.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Coins? reward = null;
                Coins? nothing = null;
                var price = new Coins(1, 50);
                Console.WriteLine(reward == nothing);
                Console.WriteLine(reward == price);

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
                "What does this print?",
                ["True, then False", "False, then False", "It stops with a NullReferenceException", "True, then True"],
                0,
                "left is null both times, so == answers right is null. Two nulls are equal; null and some coins aren't. Nothing is called on a null, so nothing crashes."),
            new PredictQuestion(
                """
                var a = new Gem("Ruby", 5);
                var b = new Gem("Ruby", 5);
                object x = a;
                object y = b;
                Console.WriteLine(a == b);
                Console.WriteLine(x == y);

                sealed class Gem(string name, int carats) : IEquatable<Gem>
                {
                    public string Name { get; } = name;
                    public int Carats { get; } = carats;

                    public bool Equals(Gem? other) =>
                        other is not null && Name == other.Name && Carats == other.Carats;

                    public override bool Equals(object? obj) => Equals(obj as Gem);

                    public override int GetHashCode() => HashCode.Combine(Name, Carats);

                    public static bool operator ==(Gem? left, Gem? right) =>
                        left is null ? right is null : left.Equals(right);

                    public static bool operator !=(Gem? left, Gem? right) => !(left == right);
                }
                """,
                "What does this print?",
                ["True, then False", "True, then True", "False, then False", "False, then True"],
                0,
                "a and b are declared Gem, so Gem's == runs and compares values. x and y are declared object, so the compiler picks the == every reference shares, and two objects aren't one."),
            new PredictQuestion(
                """
                var camp = new Spot(0, 0);
                var here = new Spot(0, 0);
                Console.WriteLine(camp == here);

                readonly struct Spot(int x, int y) : IEquatable<Spot>
                {
                    public int X { get; } = x;
                    public int Y { get; } = y;

                    public bool Equals(Spot other) => X == other.X && Y == other.Y;

                    public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                    public override int GetHashCode() => HashCode.Combine(X, Y);
                }
                """,
                "What happens?",
                ["Error CS0019: Spot has Equals, but no == operator", "It prints True", "It prints False", "Warning CS0660, then True"],
                0,
                "Writing Equals doesn't write ==. A struct you declare has no == until you overload it, so the comparison doesn't compile."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.4.e1",
                Tier = ExerciseTier.Core,
                Title = "Teach the clerk",
                Prompt = """
                    Coins has the full set of equality members, but no operators, so == still compares references. Add operator == and operator != that use Equals, so it prints:

                    ```text
                    paid == price: True
                    paid != price: False
                    ```
                    """,
                StarterCode = """
                    var paid = new Coins(1, 50);
                    var price = new Coins(1, 50);

                    Console.WriteLine($"paid == price: {paid == price}");
                    Console.WriteLine($"paid != price: {paid != price}");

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
                ExpectedOutput = "paid == price: True\npaid != price: False",
                MustContain = ["operator ==", "operator !="],
                Hint = "== takes two Coins? and returns left is null ? right is null : left.Equals(right). != returns !(left == right).",
                Solution = """
                    var paid = new Coins(1, 50);
                    var price = new Coins(1, 50);

                    Console.WriteLine($"paid == price: {paid == price}");
                    Console.WriteLine($"paid != price: {paid != price}");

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
                Id = "2.15.4.e2",
                Tier = ExerciseTier.Core,
                Title = "On the trap, with ==",
                Prompt = """
                    Write a readonly struct `Spot` with read-only `X` and `Y`, the struct's full set of equality members, and operators == and != that ask Equals. Ayla is at (2, 5), the trap is at (2, 5), and camp is at (0, 0). Print `ayla == trap` and `ayla != camp`:

                    ```text
                    On the trap: True
                    Away from camp: True
                    ```
                    """,
                ExpectedOutput = "On the trap: True\nAway from camp: True",
                MustContain = ["readonly struct Spot", "operator ==", "operator !=", "ayla == trap", "ayla != camp"],
                MustNotContain = ["True", "False"],
                Hint = "A struct can't be null, so == is just left.Equals(right), and != is !left.Equals(right).",
                Solution = """
                    var ayla = new Spot(2, 5);
                    var trap = new Spot(2, 5);
                    var camp = new Spot(0, 0);

                    Console.WriteLine($"On the trap: {ayla == trap}");
                    Console.WriteLine($"Away from camp: {ayla != camp}");

                    readonly struct Spot(int x, int y) : IEquatable<Spot>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(Spot other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(X, Y);

                        public static bool operator ==(Spot left, Spot right) => left.Equals(right);

                        public static bool operator !=(Spot left, Spot right) => !left.Equals(right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e3",
                Tier = ExerciseTier.Core,
                Title = "Runes with ==",
                Prompt = """
                    Write a sealed class `Rune` with read-only `Element` and `Power`, the full set for a class, and operators == and != that deal with null using is null. Compare a frost rune of power 2 with another one, and with an ember rune of power 3:

                    ```text
                    frost == twin: True
                    frost == ember: False
                    frost != ember: True
                    ```
                    """,
                ExpectedOutput = "frost == twin: True\nfrost == ember: False\nfrost != ember: True",
                MustContain = ["IEquatable<Rune>", "operator ==", "operator !=", "is null"],
                MustNotContain = ["True", "False"],
                Hint = "Four members after the properties: the typed Equals, the object Equals that hands over, GetHashCode, then the two operators. != is !(left == right).",
                Solution = """
                    var frost = new Rune("Frost", 2);
                    var twin = new Rune("Frost", 2);
                    var ember = new Rune("Ember", 3);

                    Console.WriteLine($"frost == twin: {frost == twin}");
                    Console.WriteLine($"frost == ember: {frost == ember}");
                    Console.WriteLine($"frost != ember: {frost != ember}");

                    sealed class Rune(string element, int power) : IEquatable<Rune>
                    {
                        public string Element { get; } = element;
                        public int Power { get; } = power;

                        public bool Equals(Rune? other) =>
                            other is not null && Element == other.Element && Power == other.Power;

                        public override bool Equals(object? obj) => Equals(obj as Rune);

                        public override int GetHashCode() => HashCode.Combine(Element, Power);

                        public static bool operator ==(Rune? left, Rune? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Rune? left, Rune? right) => !(left == right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e4",
                Tier = ExerciseTier.Core,
                Title = "The missing partner",
                Prompt = """
                    This won't run: Sharpen reports **CS0216**, because Gem has an operator == and no operator !=. Add the missing operator, written as the opposite of ==, so it prints:

                    ```text
                    True
                    True
                    ```
                    """,
                StarterCode = """
                    var ruby = new Gem("Ruby", 5);
                    var twin = new Gem("Ruby", 5);
                    var opal = new Gem("Opal", 3);

                    Console.WriteLine(ruby == twin);
                    Console.WriteLine(ruby != opal);

                    sealed class Gem(string name, int carats) : IEquatable<Gem>
                    {
                        public string Name { get; } = name;
                        public int Carats { get; } = carats;

                        public bool Equals(Gem? other) =>
                            other is not null && Name == other.Name && Carats == other.Carats;

                        public override bool Equals(object? obj) => Equals(obj as Gem);

                        public override int GetHashCode() => HashCode.Combine(Name, Carats);

                        public static bool operator ==(Gem? left, Gem? right) =>
                            left is null ? right is null : left.Equals(right);
                    }
                    """,
                ExpectedOutput = "True\nTrue",
                MustContain = ["operator !=", "!(left == right)"],
                Hint = "It has the same shape as ==: public static bool operator !=(Gem? left, Gem? right), returning the opposite of ==.",
                Solution = """
                    var ruby = new Gem("Ruby", 5);
                    var twin = new Gem("Ruby", 5);
                    var opal = new Gem("Opal", 3);

                    Console.WriteLine(ruby == twin);
                    Console.WriteLine(ruby != opal);

                    sealed class Gem(string name, int carats) : IEquatable<Gem>
                    {
                        public string Name { get; } = name;
                        public int Carats { get; } = carats;

                        public bool Equals(Gem? other) =>
                            other is not null && Name == other.Name && Carats == other.Carats;

                        public override bool Equals(object? obj) => Equals(obj as Gem);

                        public override int GetHashCode() => HashCode.Combine(Name, Carats);

                        public static bool operator ==(Gem? left, Gem? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Gem? left, Gem? right) => !(left == right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the whole set",
                Prompt = """
                    Without looking back, write a sealed class `Herb` with read-only `Name` and `Potency`, and everything a value needs: `IEquatable<Herb>`, both Equals, GetHashCode, == and !=. Then compare a Mint of potency 2 with a picked Mint of potency 2, with a Sage of potency 3, and with nothing, a `Herb?` holding null:

                    ```text
                    mint == picked: True
                    mint != sage: True
                    mint == nothing: False
                    ```
                    """,
                ExpectedOutput = "mint == picked: True\nmint != sage: True\nmint == nothing: False",
                MustContain = ["IEquatable<Herb>", "override int GetHashCode()", "operator ==", "operator !="],
                MustNotContain = ["True", "False"],
                Hint = "With nothing on the right, == finds left isn't null, and asks mint.Equals(null), which starts with other is not null.",
                Solution = """
                    var mint = new Herb("Mint", 2);
                    var picked = new Herb("Mint", 2);
                    var sage = new Herb("Sage", 3);
                    Herb? nothing = null;

                    Console.WriteLine($"mint == picked: {mint == picked}");
                    Console.WriteLine($"mint != sage: {mint != sage}");
                    Console.WriteLine($"mint == nothing: {mint == nothing}");

                    sealed class Herb(string name, int potency) : IEquatable<Herb>
                    {
                        public string Name { get; } = name;
                        public int Potency { get; } = potency;

                        public bool Equals(Herb? other) =>
                            other is not null && Name == other.Name && Potency == other.Potency;

                        public override bool Equals(object? obj) => Equals(obj as Herb);

                        public override int GetHashCode() => HashCode.Combine(Name, Potency);

                        public static bool operator ==(Herb? left, Herb? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Herb? left, Herb? right) => !(left == right);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Exact change",
                Prompt = """
                    Write a sealed class `Coins` with `Gold` and `Silver`, the full set and both operators. The price of a room is 1 gold. Five travellers offer 1g 0s, 0g 90s, 1g 0s, 2g 0s and 1g 10s. Loop over the offers and count, with == and !=, the ones that are exactly the price and the ones that aren't:

                    ```text
                    Exact: 2
                    Not exact: 3
                    ```
                    """,
                ExpectedOutput = "Exact: 2\nNot exact: 3",
                MustContain = ["operator ==", "operator !=", "== price", "!= price"],
                MustNotContain = ["Exact: 2", "exact: 3"],
                Hint = "Two counters and two ifs in the loop: one for offer == price, one for offer != price. They'll always add up to the number of offers.",
                Solution = """
                    var price = new Coins(1, 0);
                    Coins[] offers = [new Coins(1, 0), new Coins(0, 90), new Coins(1, 0), new Coins(2, 0), new Coins(1, 10)];

                    int exact = 0;
                    int notExact = 0;
                    foreach (Coins offer in offers)
                    {
                        if (offer == price)
                        {
                            exact++;
                        }

                        if (offer != price)
                        {
                            notExact++;
                        }
                    }

                    Console.WriteLine($"Exact: {exact}");
                    Console.WriteLine($"Not exact: {notExact}");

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
                Id = "2.15.4.e7",
                Tier = ExerciseTier.Stretch,
                Title = "A hero is not a value",
                Prompt = """
                    Someone gave Hero value equality by name, so Bram the smith and Bram the ranger count as the same hero. A hero has an identity. Take out everything that changed equality: the interface, both Equals, GetHashCode and the two operators, so == goes back to asking about the object and it prints:

                    ```text
                    Bram the smith and Bram the ranger: different heroes
                    ```
                    """,
                StarterCode = """
                    var smith = new Hero("Bram", "smith");
                    var ranger = new Hero("Bram", "ranger");

                    string verdict = smith == ranger ? "the same hero" : "different heroes";
                    Console.WriteLine($"Bram the {smith.Role} and Bram the {ranger.Role}: {verdict}");

                    sealed class Hero(string name, string role) : IEquatable<Hero>
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;

                        public bool Equals(Hero? other) => other is not null && Name == other.Name;

                        public override bool Equals(object? obj) => Equals(obj as Hero);

                        public override int GetHashCode() => HashCode.Combine(Name);

                        public static bool operator ==(Hero? left, Hero? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Hero? left, Hero? right) => !(left == right);
                    }
                    """,
                ExpectedOutput = "Bram the smith and Bram the ranger: different heroes",
                MustNotContain = ["operator", "Equals(", "IEquatable"],
                Hint = "Keep the two properties and delete the rest of the class's body, and the interface after its name. A class with no equality of its own compares references.",
                Solution = """
                    var smith = new Hero("Bram", "smith");
                    var ranger = new Hero("Bram", "ranger");

                    string verdict = smith == ranger ? "the same hero" : "different heroes";
                    Console.WriteLine($"Bram the {smith.Role} and Bram the {ranger.Role}: {verdict}");

                    sealed class Hero(string name, string role)
                    {
                        public string Name { get; } = name;
                        public string Role { get; } = role;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.4.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The trap field",
                Prompt = """
                    Write a readonly struct `Spot` with `X` and `Y`, the full set with both operators, and a ToString that gives `(1, 0)`. Ayla starts at camp, (0, 0). Traps lie at (2, 0) and (1, 1). Her moves are the chars `E`, `E`, `N`, `W`, `W` and `S`: N adds 1 to Y, S takes 1 from Y, E adds 1 to X and W takes 1 from X.

                    After each move, print the move and where she is, then `a trap!` if she's on any trap, `back at camp` if she's at camp, or `clear` otherwise. Compare spots with ==, and finish with how many traps she sprang:

                    ```text
                    E to (1, 0): clear
                    E to (2, 0): a trap!
                    N to (2, 1): clear
                    W to (1, 1): a trap!
                    W to (0, 1): clear
                    S to (0, 0): back at camp
                    Traps sprung: 2
                    ```
                    """,
                ExpectedOutput = "E to (1, 0): clear\nE to (2, 0): a trap!\nN to (2, 1): clear\nW to (1, 1): a trap!\nW to (0, 1): clear\nS to (0, 0): back at camp\nTraps sprung: 2",
                MustContain = ["operator ==", "operator !=", "== camp", "== trap"],
                MustNotContain = ["sprung: 2"],
                Hint = "A switch expression on the move (lesson 1.12.2) can make the next Spot. To check the traps, loop over them and set a bool when position == trap.",
                Solution = """
                    var camp = new Spot(0, 0);
                    Spot[] traps = [new Spot(2, 0), new Spot(1, 1)];
                    char[] moves = ['E', 'E', 'N', 'W', 'W', 'S'];

                    var position = camp;
                    int sprung = 0;
                    foreach (char move in moves)
                    {
                        position = move switch
                        {
                            'N' => new Spot(position.X, position.Y + 1),
                            'S' => new Spot(position.X, position.Y - 1),
                            'E' => new Spot(position.X + 1, position.Y),
                            _ => new Spot(position.X - 1, position.Y),
                        };

                        bool onTrap = false;
                        foreach (Spot trap in traps)
                        {
                            if (position == trap)
                            {
                                onTrap = true;
                            }
                        }

                        string note;
                        if (onTrap)
                        {
                            sprung++;
                            note = "a trap!";
                        }
                        else if (position == camp)
                        {
                            note = "back at camp";
                        }
                        else
                        {
                            note = "clear";
                        }

                        Console.WriteLine($"{move} to {position}: {note}");
                    }

                    Console.WriteLine($"Traps sprung: {sprung}");

                    readonly struct Spot(int x, int y) : IEquatable<Spot>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(Spot other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(X, Y);

                        public static bool operator ==(Spot left, Spot right) => left.Equals(right);

                        public static bool operator !=(Spot left, Spot right) => !left.Equals(right);

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.4.d1",
                Prompt = """
                    This won't run: Sharpen reports **CS0216**, which says operator == needs a matching operator != to be defined too. Add it, so it prints:

                    ```text
                    True
                    False
                    ```
                    """,
                BrokenCode = """
                    var camp = new Spot(0, 0);
                    Console.WriteLine(camp == new Spot(0, 0));
                    Console.WriteLine(camp == new Spot(3, 1));

                    readonly struct Spot(int x, int y) : IEquatable<Spot>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(Spot other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(X, Y);

                        public static bool operator ==(Spot left, Spot right) => left.Equals(right);
                    }
                    """,
                ExpectedOutput = "True\nFalse",
                Hint = "== and != always come as a pair. In a struct, != is !left.Equals(right).",
                Solution = """
                    var camp = new Spot(0, 0);
                    Console.WriteLine(camp == new Spot(0, 0));
                    Console.WriteLine(camp == new Spot(3, 1));

                    readonly struct Spot(int x, int y) : IEquatable<Spot>
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public bool Equals(Spot other) => X == other.X && Y == other.Y;

                        public override bool Equals(object? obj) => obj is Spot other && Equals(other);

                        public override int GetHashCode() => HashCode.Combine(X, Y);

                        public static bool operator ==(Spot left, Spot right) => left.Equals(right);

                        public static bool operator !=(Spot left, Spot right) => !left.Equals(right);
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.4.d2",
                Prompt = """
                    The tip is clearly not the price, but `paid != tip` says False. Somebody copied == to make !=, and forgot to turn the answer round. Fix != so it prints:

                    ```text
                    paid == price: True
                    paid != tip: True
                    ```
                    """,
                BrokenCode = """
                    var paid = new Coins(1, 50);
                    var price = new Coins(1, 50);
                    var tip = new Coins(0, 5);

                    Console.WriteLine($"paid == price: {paid == price}");
                    Console.WriteLine($"paid != tip: {paid != tip}");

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

                        public static bool operator !=(Coins? left, Coins? right) =>
                            left is null ? right is null : left.Equals(right);
                    }
                    """,
                ExpectedOutput = "paid == price: True\npaid != tip: True",
                Hint = "Write != as the opposite of ==, in one place: !(left == right). Then the two can never disagree.",
                Solution = """
                    var paid = new Coins(1, 50);
                    var price = new Coins(1, 50);
                    var tip = new Coins(0, 5);

                    Console.WriteLine($"paid == price: {paid == price}");
                    Console.WriteLine($"paid != tip: {paid != tip}");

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
                "Coins already has Equals. Why give it == and != too?",
                null,
                ["So == gives the same answer as Equals, instead of asking whether they're one object", "Because Equals stops working without them", "To make GetHashCode quicker", "Because every class needs them"],
                0,
                "Without the operators, == on a class still compares references, so == and Equals would answer the same question two ways."),
            new QuizQuestion(
                "What happens if a type has operator == and no operator !=?",
                null,
                ["Error CS0216: they must come as a pair", "!= compares references instead", "C# works out != from == for you", "Warning CS0661, and it runs"],
                0,
                "C# never guesses one operator from another (lesson 2.14.1), and these two must be written together."),
            new QuizQuestion(
                "Inside your own operator ==, how should you check whether left is null?",
                null,
                ["left is null", "left == null", "left.Equals(null)", "left.GetHashCode() == 0"],
                0,
                "left == null calls your own == again, forever, until the program crashes with a stack overflow. left.Equals(null) crashes when left is null. is null checks the reference itself."),
            new QuizQuestion(
                "Coins has == and != of its own. What does this print?",
                "object a = new Coins(1, 50);\nobject b = new Coins(1, 50);\nConsole.WriteLine(a == b);",
                ["False", "True", "Error CS0019", "It stops with an exception"],
                0,
                "a and b are declared object, so the compiler picks the == every reference shares, which compares references. Operators follow the declared type, not the object."),
            new QuizQuestion(
                "Which types should have == and != of their own?",
                null,
                ["Small types that are values, such as coins or a spot on the map", "Every class you write", "Types with an identity, such as a hero", "Records, which need you to write them"],
                0,
                "== should mean the same data only when that's what equal means for the type. A hero keeps reference equality, and records already have both operators."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.4.c1", "How do you write == for a class with value equality?", "public static bool operator ==(Coins? left, Coins? right) => left is null ? right is null : left.Equals(right);"),
            new RecapCard("2.15.4.c2", "How should != be written?", "As the opposite of ==: !(left == right), so the two can never disagree. Leaving it out is CS0216."),
            new RecapCard("2.15.4.c3", "Why use is null inside your own ==?", "left == null would call your == again, forever, until a stack overflow. is null checks the reference itself."),
            new RecapCard("2.15.4.c4", "Which == runs for two objects held in object variables?", "The one every reference type shares, which compares references. Operators are picked from the declared types."),
        ],
    };

    private static LessonContent SortingYourOwnObjects() => new()
    {
        LessonId = "2.15.5",
        Concept = """
            Equality answers "the same or not?". Order answers "which comes first?". Lesson 2.13.8 gave you IComparable<T> and its one method, CompareTo, which is enough for Array.Sort to put heroes in order of level. This lesson writes a CompareTo that's right in every case: one that sorts by several things, highest first or lowest first, and always puts the same objects in the same order.

            **Why you'd want it.** The arena's ladder ranks fighters by wins. Fighters with the same wins are ranked by fewer losses, and fighters level on both by name. Every fighter gets exactly one place, and the ladder reads the same every time it's chalked up.

            Think of how you'd rank them by hand. You don't weigh everything at once: you look at wins first, and only when two fighters are level on wins do you look at their losses.

            **A CompareTo with three keys:**

            ```
            Fighter[] ladder = [new Fighter("Bram", 5, 2), new Fighter("Ayla", 7, 1), new Fighter("Dara", 5, 2), new Fighter("Cole", 5, 1)];
            Array.Sort(ladder);

            foreach (Fighter fighter in ladder)
            {
                Console.WriteLine($"{fighter.Name} {fighter.Wins}-{fighter.Losses}");
            }

            class Fighter(string name, int wins, int losses) : IComparable<Fighter>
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
            ```

            ```text
            Ayla 7-1
            Cole 5-1
            Bram 5-2
            Dara 5-2
            ```

            **Piece by piece:**

            - CompareTo returns a negative number when this fighter comes first, zero when they share a place, and a positive number when other comes first. Only the sign counts.
            - Null first: by .NET's rule, everything comes after nothing, so a null other gives 1.
            - The most important key first. `other.Wins.CompareTo(Wins)` puts other's value on the left, the other way round from usual, which reverses the order: highest first.
            - Only when the wins are level, byWins is 0, and the losses decide, the usual way round: fewest first.
            - Last comes the **tie-breaker**: a value compared only when everything else is level, so that no two fighters share a place. Here it's the name, compared with string.Compare and StringComparison.Ordinal (lesson 1.9.7), so the order is the same on every device.

            **Why a tie-breaker.** Array.Sort doesn't promise to keep level items in the order they started in. Without the names, Bram and Dara could come out either way round, and swap places when another fighter joins. With them, the ladder only changes when a result does.

            **The rules every CompareTo keeps:**

            1. Everything compares as 0 with itself.
            2. Opposite answers: if a comes before b, b comes after a.
            3. If a comes before b, and b before c, then a comes before c.
            4. Everything comes after null.
            5. The same two objects always get the same answer.

            Comparing each key with its own CompareTo, in order, keeps all five. Break one, and Array.Sort quietly gives a muddled order.

            **The rules:**

            1. Compare the most important key first, and return its answer unless it's 0.
            2. For highest first, swap the sides: `other.Wins.CompareTo(Wins)`.
            3. Finish with a tie-breaker that's different for every object, such as a name.
            4. Compare strings with StringComparison.Ordinal, so the order never depends on the device.
            5. Use each key's CompareTo. Never subtract.

            **Common mistakes:**

            - `return Wins - other.Wins;`. It looks neat, but a subtraction can overflow (lesson 1.10.7), and for big enough numbers the answer wraps round to the wrong sign. CompareTo is always right.
            - Testing `== 1` or `== -1`. string.Compare can give back any negative or positive number. Test `< 0` and `> 0`.
            - A key the wrong way round. If the lowest comes out on top, swap the two sides of that key's CompareTo.
            - `public int CompareTo(Fighter other)`, with no ?: warning **CS8767**, as in lesson 2.13.8.
            """,
        UnderTheHood = """
            **How Array.Sort uses it.** Array.Sort uses a method called introsort, which mixes a few sorting methods together. It compares pairs of elements many times as it goes: sorting 1,000 fighters takes something like 10,000 comparisons. Each one calls your CompareTo, which is why CompareTo should be quick, and why it must always give the same answer for the same pair.

            **Why level items move.** Introsort swaps elements across long distances to be quick, and that's why two items that compare as 0 can end up in either order. A sort that always keeps level items in their starting order is called stable; Array.Sort isn't one. A tie-breaker makes the question go away, because nothing is ever level.

            **Enums compare too.** An enum's CompareTo compares underlying values (lesson 1.16.3), so in `enum Rarity { Common, Uncommon, Rare, Epic }`, Epic comes after Common. Order an enum's values from least to most, and it sorts the way you'd expect.

            **Order and equality.** For a value, such as an amount of gold, CompareTo should give 0 exactly when Equals says true. For things with an identity it needn't: two fighters can share a record without being the same fighter, which is exactly why the ladder needs its tie-breaker.
            """,
        Words =
        [
            new GlossaryWord("tie-breaker", "A value compared only when everything else is level, so that no two items share a place."),
        ],
        Examples =
        [
            new WorkedExample(
                "The arena ladder",
                """
                Fighter[] ladder = [new Fighter("Bram", 5, 2), new Fighter("Ayla", 7, 1), new Fighter("Dara", 5, 2), new Fighter("Cole", 5, 1)];
                Array.Sort(ladder);

                for (int i = 0; i < ladder.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {ladder[i].Name} {ladder[i].Wins}-{ladder[i].Losses}");
                }

                class Fighter(string name, int wins, int losses) : IComparable<Fighter>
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
                """,
                """
                This prints:

                ```text
                1. Ayla 7-1
                2. Cole 5-1
                3. Bram 5-2
                4. Dara 5-2
                ```

                Ayla has the most wins, so she's first, whatever else is true. Bram, Dara and Cole all have 5 wins, so their losses decide: Cole has 1, so he's next. Bram and Dara are level on both, and only then do the names decide, A to Z.

                **Try this:** give Dara a sixth win. She jumps to second, above Cole, because wins are checked before anything else.
                """),
            new WorkedExample(
                "Rarest first",
                """
                Item[] bag =
                [
                    new Item("Wolf pelt", Rarity.Common, 4),
                    new Item("Ember blade", Rarity.Rare, 12),
                    new Item("Oak shield", Rarity.Common, 6),
                    new Item("Frost ring", Rarity.Rare, 12)
                ];
                Array.Sort(bag);

                foreach (Item item in bag)
                {
                    Console.WriteLine($"{item.Rarity}, level {item.Level}: {item.Name}");
                }

                enum Rarity { Common, Uncommon, Rare, Epic }

                class Item(string name, Rarity rarity, int level) : IComparable<Item>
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
                """,
                """
                This prints:

                ```text
                Rare, level 12: Ember blade
                Rare, level 12: Frost ring
                Common, level 6: Oak shield
                Common, level 4: Wolf pelt
                ```

                A loot screen's order: rarest first, then the highest level, then names A to Z. Rarity is an enum, and Rare's underlying value is bigger than Common's, so with other's on the left, the rare items come first. The two rare items are both level 12, so the names break the tie.

                **Try this:** change the Oak shield to Rarity.Epic. It goes to the top, because rarity is checked first.
                """),
            new WorkedExample(
                "Never subtract",
                """
                int high = 2_000_000_000;
                int low = -2_000_000_000;

                Console.WriteLine($"high - low: {high - low}");
                Console.WriteLine($"Subtraction says high comes first: {high - low < 0}");
                Console.WriteLine($"CompareTo says high comes after: {high.CompareTo(low) > 0}");
                """,
                """
                This prints:

                ```text
                high - low: -294967296
                Subtraction says high comes first: True
                CompareTo says high comes after: True
                ```

                The real difference is 4,000,000,000, which is bigger than the biggest int. The subtraction overflows and wraps round (lesson 1.10.7) to a negative number, so a CompareTo that subtracted would say the higher number is the lower one, and the sort would put it in the wrong place.

                CompareTo never subtracts, so its sign is always right. Small numbers subtract safely, but there's no need to remember where the line is: use CompareTo every time.

                **Try this:** change low to -100. The subtraction gives 2000000100, which fits, so this time it gets the sign right and the second line says False.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Hero[] party = [new Hero("Bram", 3), new Hero("Ayla", 7), new Hero("Cole", 5)];
                Array.Sort(party);
                Console.WriteLine(party[0].Name);

                class Hero(string name, int level) : IComparable<Hero>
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
                ["Ayla", "Bram", "Cole", "It stops with an InvalidOperationException"],
                0,
                "other's level is on the left, so the order is reversed: highest level first. Ayla is level 7."),
            new PredictQuestion(
                """
                Fighter[] ladder = [new Fighter("Dara", 4, 3), new Fighter("Bram", 4, 1), new Fighter("Ayla", 2, 0)];
                Array.Sort(ladder);
                Console.WriteLine($"{ladder[0].Name}, {ladder[1].Name}, {ladder[2].Name}");

                class Fighter(string name, int wins, int losses) : IComparable<Fighter>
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
                        return byLosses != 0 ? byLosses : string.Compare(Name, other.Name, StringComparison.Ordinal);
                    }
                }
                """,
                "What does this print?",
                ["Bram, Dara, Ayla", "Ayla, Bram, Dara", "Dara, Bram, Ayla", "Bram, Ayla, Dara"],
                0,
                "Wins come first, highest first, so Ayla's 2 puts her last, even with no losses. Bram and Dara have 4 wins each, so losses decide: Bram has fewer."),
            new PredictQuestion(
                """
                int big = 2_000_000_000;
                int small = -1_000_000_000;
                Console.WriteLine(big - small > 0);
                """,
                "What does this print?",
                ["False", "True", "3000000000", "It stops with an OverflowException"],
                0,
                "3,000,000,000 is too big for an int, so the subtraction wraps round to a negative number. Unless you ask for checked (lesson 1.10.7), nothing stops it: the answer is just wrong."),
            new PredictQuestion(
                """
                Hero[] party = [new Hero("Cole", 4), new Hero("Ayla", 7), new Hero("Bram", 2)];
                Hero[] ranked = party;
                Array.Sort(ranked);
                Console.WriteLine(party[0].Name);

                class Hero(string name, int level) : IComparable<Hero>
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public int CompareTo(Hero? other) => other is null ? 1 : other.Level.CompareTo(Level);
                }
                """,
                "What does this print?",
                ["Ayla", "Cole", "Bram", "It stops with an exception"],
                0,
                "ranked = party copies the reference, not the array (lesson 1.15.5), so sorting ranked sorts party too. Every level here is different, so this CompareTo needs no tie-breaker: Ayla, level 7, comes first."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.5.e1",
                Tier = ExerciseTier.Core,
                Title = "Break the tie",
                Prompt = """
                    This ladder sorts by wins alone, so fighters with the same wins can come out in any order. When wins are level, the fighter with fewer losses should come first, with `Losses.CompareTo(other.Losses)`, and when those are level too, names from A to Z, with string.Compare and StringComparison.Ordinal. Add both keys, so it always prints:

                    ```text
                    Ayla 7-1
                    Cole 5-1
                    Bram 5-2
                    Dara 5-2
                    ```
                    """,
                StarterCode = """
                    Fighter[] ladder = [new Fighter("Bram", 5, 2), new Fighter("Ayla", 7, 1), new Fighter("Dara", 5, 2), new Fighter("Cole", 5, 1)];
                    Array.Sort(ladder);

                    foreach (Fighter fighter in ladder)
                    {
                        Console.WriteLine($"{fighter.Name} {fighter.Wins}-{fighter.Losses}");
                    }

                    class Fighter(string name, int wins, int losses) : IComparable<Fighter>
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

                            return other.Wins.CompareTo(Wins);
                        }
                    }
                    """,
                ExpectedOutput = "Ayla 7-1\nCole 5-1\nBram 5-2\nDara 5-2",
                MustContain = ["Losses.CompareTo(other.Losses)", "string.Compare(", "StringComparison.Ordinal"],
                Hint = "Keep the wins comparison in a variable, and return it if it isn't 0. Then do the same with the losses, and return the names' comparison last.",
                Solution = """
                    Fighter[] ladder = [new Fighter("Bram", 5, 2), new Fighter("Ayla", 7, 1), new Fighter("Dara", 5, 2), new Fighter("Cole", 5, 1)];
                    Array.Sort(ladder);

                    foreach (Fighter fighter in ladder)
                    {
                        Console.WriteLine($"{fighter.Name} {fighter.Wins}-{fighter.Losses}");
                    }

                    class Fighter(string name, int wins, int losses) : IComparable<Fighter>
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
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e2",
                Tier = ExerciseTier.Core,
                Title = "Highest level first",
                Prompt = """
                    Write a class `Hero` with read-only `Name` and `Level`, that implements `IComparable<Hero>`: highest level first, and names from A to Z when levels are level. Sort a party of Bram (level 3), Ayla (7), Cole (5) and Dara (7), and print it:

                    ```text
                    Ayla, level 7
                    Dara, level 7
                    Cole, level 5
                    Bram, level 3
                    ```
                    """,
                ExpectedOutput = "Ayla, level 7\nDara, level 7\nCole, level 5\nBram, level 3",
                MustContain = ["IComparable<Hero>", "Array.Sort(", "string.Compare("],
                MustNotContain = ["Ayla, level", "Dara, level"],
                Hint = "Highest first means other's level on the left: other.Level.CompareTo(Level). If that's 0, return string.Compare(Name, other.Name, StringComparison.Ordinal).",
                Solution = """
                    Hero[] party = [new Hero("Bram", 3), new Hero("Ayla", 7), new Hero("Cole", 5), new Hero("Dara", 7)];
                    Array.Sort(party);

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    class Hero(string name, int level) : IComparable<Hero>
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
                            if (byLevel != 0)
                            {
                                return byLevel;
                            }

                            return string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e3",
                Tier = ExerciseTier.Core,
                Title = "Cheapest first",
                Prompt = """
                    Write a class `Potion` with read-only `Name` and `Price`, sorted cheapest first, then by name from A to Z. The apothecary sells an Ember tonic for 12 gold, a Sage draught for 4, a Mint potion for 4 and a Bloodroot elixir for 20. Sort them and print the price list:

                    ```text
                    Mint potion: 4 gold
                    Sage draught: 4 gold
                    Ember tonic: 12 gold
                    Bloodroot elixir: 20 gold
                    ```
                    """,
                ExpectedOutput = "Mint potion: 4 gold\nSage draught: 4 gold\nEmber tonic: 12 gold\nBloodroot elixir: 20 gold",
                MustContain = ["IComparable<Potion>", "Array.Sort(", "Price.CompareTo(other.Price)"],
                MustNotContain = ["Mint potion: 4"],
                Hint = "Cheapest first is the usual way round: Price.CompareTo(other.Price). Two potions cost 4, so finish with the names.",
                Solution = """
                    Potion[] shelf = [new Potion("Ember tonic", 12), new Potion("Sage draught", 4), new Potion("Mint potion", 4), new Potion("Bloodroot elixir", 20)];
                    Array.Sort(shelf);

                    foreach (Potion potion in shelf)
                    {
                        Console.WriteLine($"{potion.Name}: {potion.Price} gold");
                    }

                    class Potion(string name, int price) : IComparable<Potion>
                    {
                        public string Name { get; } = name;
                        public int Price { get; } = price;

                        public int CompareTo(Potion? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byPrice = Price.CompareTo(other.Price);
                            if (byPrice != 0)
                            {
                                return byPrice;
                            }

                            return string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e4",
                Tier = ExerciseTier.Core,
                Title = "Never subtract",
                Prompt = """
                    The Hall of Deeds lists deeds by renown, lowest first. This CompareTo subtracts, and the elder dragon's renown is so high that the subtraction overflows, so the dragon comes out first. Compare with `Renown.CompareTo(other.Renown)` instead, so it prints:

                    ```text
                    Fled from a rat: -2000000000 renown
                    Slew the elder dragon: 2000000000 renown
                    ```
                    """,
                StarterCode = """
                    Deed[] hall = [new Deed("Slew the elder dragon", 2_000_000_000), new Deed("Fled from a rat", -2_000_000_000)];
                    Array.Sort(hall);

                    foreach (Deed deed in hall)
                    {
                        Console.WriteLine($"{deed.Name}: {deed.Renown} renown");
                    }

                    class Deed(string name, int renown) : IComparable<Deed>
                    {
                        public string Name { get; } = name;
                        public int Renown { get; } = renown;

                        public int CompareTo(Deed? other) => other is null ? 1 : Renown - other.Renown;
                    }
                    """,
                ExpectedOutput = "Fled from a rat: -2000000000 renown\nSlew the elder dragon: 2000000000 renown",
                MustContain = ["Renown.CompareTo(other.Renown)"],
                MustNotContain = ["Renown - other.Renown"],
                Hint = "2,000,000,000 minus -2,000,000,000 is 4,000,000,000, which doesn't fit in an int, so it wraps round to a negative number. int's own CompareTo only compares, so it can't overflow.",
                Solution = """
                    Deed[] hall = [new Deed("Slew the elder dragon", 2_000_000_000), new Deed("Fled from a rat", -2_000_000_000)];
                    Array.Sort(hall);

                    foreach (Deed deed in hall)
                    {
                        Console.WriteLine($"{deed.Name}: {deed.Renown} renown");
                    }

                    class Deed(string name, int renown) : IComparable<Deed>
                    {
                        public string Name { get; } = name;
                        public int Renown { get; } = renown;

                        public int CompareTo(Deed? other) => other is null ? 1 : Renown.CompareTo(other.Renown);
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the quest board",
                Prompt = """
                    Without looking back, write a class `Quest` with read-only `Title`, `Level` and `Reward`, sorted lowest level first, then highest reward first, then by title from A to Z. Sort these and print them:

                    - Clear the cellar: level 2, 15 gold
                    - Wolves at the mill: level 3, 40 gold
                    - The lost lamb: level 2, 15 gold
                    - Bandit toll: level 3, 60 gold
                    - Herbs for the healer: level 2, 25 gold

                    ```text
                    Level 2, 25 gold: Herbs for the healer
                    Level 2, 15 gold: Clear the cellar
                    Level 2, 15 gold: The lost lamb
                    Level 3, 60 gold: Bandit toll
                    Level 3, 40 gold: Wolves at the mill
                    ```
                    """,
                ExpectedOutput = "Level 2, 25 gold: Herbs for the healer\nLevel 2, 15 gold: Clear the cellar\nLevel 2, 15 gold: The lost lamb\nLevel 3, 60 gold: Bandit toll\nLevel 3, 40 gold: Wolves at the mill",
                MustContain = ["IComparable<Quest>", "Array.Sort(", "string.Compare("],
                MustNotContain = ["Level 2, 25"],
                Hint = "Three keys, three comparisons, most important first. The reward is highest first, so it's the one with other's value on the left.",
                Solution = """
                    Quest[] board =
                    [
                        new Quest("Clear the cellar", 2, 15),
                        new Quest("Wolves at the mill", 3, 40),
                        new Quest("The lost lamb", 2, 15),
                        new Quest("Bandit toll", 3, 60),
                        new Quest("Herbs for the healer", 2, 25)
                    ];
                    Array.Sort(board);

                    foreach (Quest quest in board)
                    {
                        Console.WriteLine($"Level {quest.Level}, {quest.Reward} gold: {quest.Title}");
                    }

                    class Quest(string title, int level, int reward) : IComparable<Quest>
                    {
                        public string Title { get; } = title;
                        public int Level { get; } = level;
                        public int Reward { get; } = reward;

                        public int CompareTo(Quest? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byLevel = Level.CompareTo(other.Level);
                            if (byLevel != 0)
                            {
                                return byLevel;
                            }

                            int byReward = other.Reward.CompareTo(Reward);
                            if (byReward != 0)
                            {
                                return byReward;
                            }

                            return string.Compare(Title, other.Title, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e6",
                Tier = ExerciseTier.Stretch,
                Title = "The loot screen",
                Prompt = """
                    Declare `enum Rarity { Common, Uncommon, Rare, Epic }`, and a class `Loot` with read-only `Name` and `Rarity`, sorted rarest first and then by name from A to Z. Sort a Wolf pelt (Common), a Moon opal (Epic), an Iron helm (Uncommon), an Ash bow (Rare) and a Bone charm (Uncommon), and print them:

                    ```text
                    Epic: Moon opal
                    Rare: Ash bow
                    Uncommon: Bone charm
                    Uncommon: Iron helm
                    Common: Wolf pelt
                    ```
                    """,
                ExpectedOutput = "Epic: Moon opal\nRare: Ash bow\nUncommon: Bone charm\nUncommon: Iron helm\nCommon: Wolf pelt",
                MustContain = ["enum Rarity", "IComparable<Loot>", "Rarity.CompareTo("],
                MustNotContain = ["Epic: Moon"],
                Hint = "An enum's CompareTo compares underlying values, and Epic's is the biggest. Rarest first means other.Rarity on the left.",
                Solution = """
                    Loot[] drops =
                    [
                        new Loot("Wolf pelt", Rarity.Common),
                        new Loot("Moon opal", Rarity.Epic),
                        new Loot("Iron helm", Rarity.Uncommon),
                        new Loot("Ash bow", Rarity.Rare),
                        new Loot("Bone charm", Rarity.Uncommon)
                    ];
                    Array.Sort(drops);

                    foreach (Loot loot in drops)
                    {
                        Console.WriteLine($"{loot.Rarity}: {loot.Name}");
                    }

                    enum Rarity { Common, Uncommon, Rare, Epic }

                    class Loot(string name, Rarity rarity) : IComparable<Loot>
                    {
                        public string Name { get; } = name;
                        public Rarity Rarity { get; } = rarity;

                        public int CompareTo(Loot? other)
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

                            return string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.5.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Sort a copy",
                Prompt = """
                    The program should print the party in the order they joined, then ranked by level. But `ranked = party` copies the reference, not the array, so Array.Sort sorts the party too. Make ranked a new array with a spread, `[.. party]` (lesson 1.15.1), so it prints:

                    ```text
                    Joined:
                    Cole, level 4
                    Ayla, level 7
                    Bram, level 2
                    Ranked:
                    Ayla, level 7
                    Cole, level 4
                    Bram, level 2
                    ```
                    """,
                StarterCode = """
                    Hero[] party = [new Hero("Cole", 4), new Hero("Ayla", 7), new Hero("Bram", 2)];
                    Hero[] ranked = party;
                    Array.Sort(ranked);

                    Console.WriteLine("Joined:");
                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    Console.WriteLine("Ranked:");
                    foreach (Hero hero in ranked)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    class Hero(string name, int level) : IComparable<Hero>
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
                ExpectedOutput = "Joined:\nCole, level 4\nAyla, level 7\nBram, level 2\nRanked:\nAyla, level 7\nCole, level 4\nBram, level 2",
                MustContain = ["[.. party]"],
                Hint = "Array.Sort changes the array it's handed. Sorting a copy leaves the original alone, and the copy still holds the same heroes.",
                Solution = """
                    Hero[] party = [new Hero("Cole", 4), new Hero("Ayla", 7), new Hero("Bram", 2)];
                    Hero[] ranked = [.. party];
                    Array.Sort(ranked);

                    Console.WriteLine("Joined:");
                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    Console.WriteLine("Ranked:");
                    foreach (Hero hero in ranked)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    class Hero(string name, int level) : IComparable<Hero>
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
            },
            new Exercise
            {
                Id = "2.15.5.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The archery contest",
                Prompt = """
                    Each archer shoots three arrows. Write a class `Archer` whose constructor takes a name and an int array of the three scores, and sets read-only properties `Name`, `Total` (the scores added up) and `Best` (the highest single score). Rank archers by the highest total, then the highest best arrow, then by name from A to Z.

                    The scores are: Ayla 9, 7 and 8; Bram 10, 6 and 8; Cole 8, 8 and 8; Dara 10, 10 and 2; Wren 9, 9 and 6. Sort them and print the results, numbered from 1:

                    ```text
                    1. Bram: 24 (best arrow 10)
                    2. Ayla: 24 (best arrow 9)
                    3. Wren: 24 (best arrow 9)
                    4. Cole: 24 (best arrow 8)
                    5. Dara: 22 (best arrow 10)
                    ```
                    """,
                ExpectedOutput = "1. Bram: 24 (best arrow 10)\n2. Ayla: 24 (best arrow 9)\n3. Wren: 24 (best arrow 9)\n4. Cole: 24 (best arrow 8)\n5. Dara: 22 (best arrow 10)",
                MustContain = ["IComparable<Archer>", "Array.Sort(", "string.Compare("],
                MustNotContain = ["24", "22"],
                Hint = "Work out Total and Best in the constructor with a foreach over the scores; Math.Max keeps the best. Then CompareTo has three keys: other.Total, other.Best, and the name.",
                Solution = """
                    Archer[] contest =
                    [
                        new Archer("Ayla", [9, 7, 8]),
                        new Archer("Bram", [10, 6, 8]),
                        new Archer("Cole", [8, 8, 8]),
                        new Archer("Dara", [10, 10, 2]),
                        new Archer("Wren", [9, 9, 6])
                    ];
                    Array.Sort(contest);

                    for (int i = 0; i < contest.Length; i++)
                    {
                        Archer archer = contest[i];
                        Console.WriteLine($"{i + 1}. {archer.Name}: {archer.Total} (best arrow {archer.Best})");
                    }

                    class Archer : IComparable<Archer>
                    {
                        public Archer(string name, int[] scores)
                        {
                            int total = 0;
                            int best = 0;
                            foreach (int score in scores)
                            {
                                total += score;
                                best = Math.Max(best, score);
                            }

                            Name = name;
                            Total = total;
                            Best = best;
                        }

                        public string Name { get; }
                        public int Total { get; }
                        public int Best { get; }

                        public int CompareTo(Archer? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byTotal = other.Total.CompareTo(Total);
                            if (byTotal != 0)
                            {
                                return byTotal;
                            }

                            int byBest = other.Best.CompareTo(Best);
                            if (byBest != 0)
                            {
                                return byBest;
                            }

                            return string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.5.d1",
                Prompt = """
                    The ladder should put the most wins at the top, but it comes out upside down: Bram, with the fewest wins, is first. Fix CompareTo so it prints:

                    ```text
                    Ayla: 7 wins
                    Cole: 5 wins
                    Bram: 3 wins
                    ```
                    """,
                BrokenCode = """
                    Fighter[] ladder = [new Fighter("Bram", 3), new Fighter("Ayla", 7), new Fighter("Cole", 5)];
                    Array.Sort(ladder);

                    foreach (Fighter fighter in ladder)
                    {
                        Console.WriteLine($"{fighter.Name}: {fighter.Wins} wins");
                    }

                    class Fighter(string name, int wins) : IComparable<Fighter>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;

                        public int CompareTo(Fighter? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byWins = Wins.CompareTo(other.Wins);
                            return byWins != 0 ? byWins : string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
                ExpectedOutput = "Ayla: 7 wins\nCole: 5 wins\nBram: 3 wins",
                Hint = "Wins.CompareTo(other.Wins) is the usual way round: lowest first. For highest first, swap the two sides.",
                Solution = """
                    Fighter[] ladder = [new Fighter("Bram", 3), new Fighter("Ayla", 7), new Fighter("Cole", 5)];
                    Array.Sort(ladder);

                    foreach (Fighter fighter in ladder)
                    {
                        Console.WriteLine($"{fighter.Name}: {fighter.Wins} wins");
                    }

                    class Fighter(string name, int wins) : IComparable<Fighter>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;

                        public int CompareTo(Fighter? other)
                        {
                            if (other is null)
                            {
                                return 1;
                            }

                            int byWins = other.Wins.CompareTo(Wins);
                            return byWins != 0 ? byWins : string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.5.d2",
                Prompt = """
                    This compiles, then stops with an InvalidOperationException: Failed to compare two elements in the array. Hero has a CompareTo method, but Array.Sort only uses one that keeps IComparable<Hero>'s promise. Fix it so it prints:

                    ```text
                    Ayla, level 7
                    Cole, level 5
                    Bram, level 3
                    ```
                    """,
                BrokenCode = """
                    Hero[] party = [new Hero("Bram", 3), new Hero("Ayla", 7), new Hero("Cole", 5)];
                    Array.Sort(party);

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    class Hero(string name, int level)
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
                ExpectedOutput = "Ayla, level 7\nCole, level 5\nBram, level 3",
                Hint = "A method with the right name isn't a promise. The class line needs : IComparable<Hero>.",
                Solution = """
                    Hero[] party = [new Hero("Bram", 3), new Hero("Ayla", 7), new Hero("Cole", 5)];
                    Array.Sort(party);

                    foreach (Hero hero in party)
                    {
                        Console.WriteLine($"{hero.Name}, level {hero.Level}");
                    }

                    class Hero(string name, int level) : IComparable<Hero>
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
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "a.CompareTo(b) gives back a negative number. What does that mean?",
                null,
                ["a comes before b", "b comes before a", "a and b share a place", "a is less than zero"],
                0,
                "Negative means this object comes first, zero means they share a place, and positive means the other comes first. Only the sign counts."),
            new QuizQuestion(
                "How do you make one key sort highest first?",
                null,
                ["Swap the sides: other.Wins.CompareTo(Wins)", "Return 1 whenever the wins differ", "Sort twice", "Multiply Wins by -1 before sorting"],
                0,
                "Putting other's value on the left reverses that key's order. Each key can go its own way: wins highest first, losses lowest first."),
            new QuizQuestion(
                "Why end CompareTo with a tie-breaker such as the name?",
                null,
                ["So no two objects share a place, and the order is the same every time", "Because Array.Sort only sorts strings", "To make sorting faster", "Because CompareTo must always compare three things"],
                0,
                "Array.Sort doesn't keep level items in their starting order. A key that's different for every object means nothing is ever level."),
            new QuizQuestion(
                "Why not write CompareTo as return Level - other.Level;?",
                null,
                ["The subtraction can overflow and give the wrong sign", "Subtraction isn't allowed inside CompareTo", "It sorts highest first", "It returns a double"],
                0,
                "For numbers far enough apart, the difference doesn't fit in an int and wraps round. Level.CompareTo(other.Level) only compares, so its sign is always right."),
            new QuizQuestion(
                "What should a.CompareTo(null) give back?",
                null,
                ["A positive number: everything comes after null", "0", "A negative number", "It should stop the program"],
                0,
                "By .NET's rule, nothing comes before everything. That's why each CompareTo starts with if (other is null) return 1;."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.5.c1", "How do you sort by several things in CompareTo?", "Compare the most important key first, and return its answer unless it's 0. Only then compare the next key."),
            new RecapCard("2.15.5.c2", "What is a tie-breaker?", "A value compared only when everything else is level, such as a name, so that no two items share a place."),
            new RecapCard("2.15.5.c3", "How do you make a key sort highest first?", "Swap the sides of its CompareTo: other.Wins.CompareTo(Wins)."),
            new RecapCard("2.15.5.c4", "Why use CompareTo instead of subtracting?", "A subtraction can overflow and give the wrong sign. CompareTo only compares, so it's always right."),
        ],
    };

    private static LessonContent AToStringThatHelps() => new()
    {
        LessonId = "2.15.6",
        Concept = """
            Since lesson 2.8.9 you've overridden ToString to choose how your objects print. This lesson is about what to put in it. When a program does something you didn't expect, the quickest way to find out why is to print the objects involved, on the screen or into a **log**: a record of what a program did, written one line at a time as it runs. What you read there is each object's ToString. A good one answers the questions you're asking at that moment: which object is this, and what state is it in?

            Think of the tag on a crate in the quartermaster's store. "Crate" tells you nothing. "Arrows, 200, for the north tower" tells you what's inside, how many, and where they're going, at a glance, without prising the lid off.

            **A ToString that explains an answer:**

            ```
            var wanted = new Key("Iron key", 3);
            var found = new Key("Iron key", 4);
            Console.WriteLine($"{found} fits {wanted}: {found == wanted}");

            record Key(string Name, int Teeth)
            {
                public override string ToString() => $"{Name} ({Teeth} teeth)";
            }
            ```

            ```text
            Iron key (4 teeth) fits Iron key (3 teeth): False
            ```

            With a ToString that gave only the name, the same line would say `Iron key fits Iron key: False`, which looks like a bug in ==. The real bug would be in the ToString, hiding the one value that differs.

            **What goes in:**

            - The values that tell objects apart, and every value Equals and CompareTo use. Then whenever == or a sort surprises you, the printout shows why.
            - The state you'd check first: health, level, where it is, whether it's locked.
            - All on one short line, so a log stays readable.

            **What stays out:**

            - Changes of any kind. ToString runs whenever an object is printed or put into a $ string, and debuggers call it to show your variables, so it must never change anything or print anything itself.
            - Slow work, and anything that could fail.
            - null. Always return some text.
            - Sentences for the player. ToString is your view of the object, for debugging. Give the player's text a method of its own, such as Describe(), so you can reword one without touching the other.

            **Records write one for you.** `record Loot(string Name, int Price)` prints as `Loot { Name = Wolf pelt, Price = 3 }`: the type's name, then every public property. That's a good start. But an array property prints as its type's name, `System.String[]`, and a record with many properties makes a long line. Override ToString in a record exactly as in a class, and the compiler doesn't write its own.

            **Building on the base.** In a family of classes, a derived class can start with `base.ToString()` (lesson 2.8.9) and add its own part, so the base's format is written once.

            **The rules:**

            1. Show the values that identify the object, and the ones its equality and order use.
            2. One short line.
            3. No changes, no printing, no slow work, never null.
            4. Player text goes in a method of its own.
            5. Override a record's ToString when its own is too long, or shows an array.

            **Common mistakes:**

            - Leaving out a value Equals compares. Two objects then print the same and still aren't equal, which sends you hunting for a bug in the wrong place.
            - Printing inside ToString instead of returning the text (lesson 2.8.9).
            - `target.ToString()` when target might be null: a NullReferenceException. `$"{target}"` gives empty text for null, and `target?.ToString() ?? "none"` gives a word you choose (lesson 2.5.7).
            - Leaving out override: warning **CS0114**, and WriteLine still uses object's ToString.
            """,
        UnderTheHood = """
            **What a record writes.** For a record, the compiler writes a ToString that puts the type's name, then braces, then each public field and property as `Name = value`, separated by commas. It gets each value as text the usual way, through that value's own ToString. A record inside a record prints its own braces inside the outer ones. An array doesn't override ToString, so it shows object's version: its type's full name.

            **Who else calls ToString.** Debuggers, such as the one in Visual Studio, show each variable's ToString in their windows. String interpolation, string.Join and Console.WriteLine all call it. In Unity, Debug.Log prints whatever an object's ToString gives, so the habits of this lesson pay off again in Part 5.

            **Null.** A $ string turns a null into empty text, and string.Join does the same for null elements. Only calling ToString on a null yourself crashes, because there's no object to call it on.
            """,
        Words =
        [
            new GlossaryWord("log", "A record of what a program did, written one line at a time as it runs, so you can read back what happened."),
        ],
        Examples =
        [
            new WorkedExample(
                "Why doesn't it fit?",
                """
                var wanted = new Key("Iron key", 3);
                Key[] ring = [new Key("Brass key", 3), new Key("Iron key", 4), new Key("Iron key", 3)];

                foreach (Key key in ring)
                {
                    Console.WriteLine($"{key} fits {wanted}: {key == wanted}");
                }

                record Key(string Name, int Teeth)
                {
                    public override string ToString() => $"{Name} ({Teeth} teeth)";
                }
                """,
                """
                This prints:

                ```text
                Brass key (3 teeth) fits Iron key (3 teeth): False
                Iron key (4 teeth) fits Iron key (3 teeth): False
                Iron key (3 teeth) fits Iron key (3 teeth): True
                ```

                Key is a record, so == compares both values. Because ToString shows both values too, every line explains itself: the first key has the wrong name, the second the wrong number of teeth, and the third matches in both.

                **Try this:** change ToString to `=> Name;` and run it again. The second line becomes `Iron key fits Iron key: False`, which looks impossible until you remember the teeth you can't see.
                """),
            new WorkedExample(
                "What records print",
                """
                var pelt = new Loot("Wolf pelt", 3);
                var prize = new Prize("Ayla", pelt);
                var pack = new Pack("Ayla", ["rope", "torch"]);

                Console.WriteLine(pelt);
                Console.WriteLine(prize);
                Console.WriteLine(pack);

                record Loot(string Name, int Price);
                record Prize(string Winner, Loot Item);
                record Pack(string Owner, string[] Items);
                """,
                """
                This prints:

                ```text
                Loot { Name = Wolf pelt, Price = 3 }
                Prize { Winner = Ayla, Item = Loot { Name = Wolf pelt, Price = 3 } }
                Pack { Owner = Ayla, Items = System.String[] }
                ```

                The compiler writes each record's ToString: its name, then every property. A Loot inside a Prize prints its own braces inside the Prize's. The Pack's array doesn't: arrays don't override ToString, so all you see is the array's type, System.String[], and none of the items.

                **Try this:** give Pack a ToString of its own: `public override string ToString() => $"{Owner}'s pack: {string.Join(", ", Items)}";`. Now it prints `Ayla's pack: rope, torch`.
                """),
            new WorkedExample(
                "Building on the base",
                """
                Monster[] foes = [new Monster("Grey wolf", 30), new Elite("Bandit chief", 80, "Ironhide")];

                foreach (Monster foe in foes)
                {
                    Console.WriteLine(foe);
                }

                class Monster(string name, int health)
                {
                    public string Name { get; } = name;
                    public int Health { get; } = health;

                    public override string ToString() => $"{Name} ({Health} health)";
                }

                class Elite(string name, int health, string title) : Monster(name, health)
                {
                    public string Title { get; } = title;

                    public override string ToString() => $"{base.ToString()}, elite: {Title}";
                }
                """,
                """
                This prints:

                ```text
                Grey wolf (30 health)
                Bandit chief (80 health), elite: Ironhide
                ```

                ToString is virtual, so each foe prints with its own runtime type's version (lesson 2.9.3). Elite's starts with `base.ToString()`, which is Monster's, then adds what only an elite has. If Monster's format changes, to show armour as well, say, the elites change with it.

                **Try this:** change Monster's ToString to `$"{Name}: {Health} HP"`. Both lines change, and Elite's code doesn't.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                var pack = new Pack("Bram", ["rope", "lantern"]);
                Console.WriteLine(pack);

                record Pack(string Owner, string[] Items);
                """,
                "What does this print?",
                ["Pack { Owner = Bram, Items = System.String[] }", "Pack { Owner = Bram, Items = rope, lantern }", "Bram: rope, lantern", "Pack"],
                0,
                "A record prints every property with that value's own ToString. An array doesn't override ToString, so it shows its type's full name."),
            new PredictQuestion(
                """
                Hero? target = null;
                Console.WriteLine($"Target: [{target}]");

                class Hero(string name)
                {
                    public string Name { get; } = name;

                    public override string ToString() => Name;
                }
                """,
                "What does this print?",
                ["Target: []", "Target: [null]", "It stops with a NullReferenceException", "Target: [Hero]"],
                0,
                "A $ string turns null into empty text, so nothing appears between the brackets. Only calling target.ToString() yourself would crash."),
            new PredictQuestion(
                """
                var wolf = new Wolf("Grey wolf");
                Console.WriteLine(wolf);
                Console.WriteLine(wolf);

                class Wolf(string name)
                {
                    private int _looks;

                    public string Name { get; } = name;

                    public override string ToString()
                    {
                        _looks++;
                        return $"{Name} (looked at {_looks} times)";
                    }
                }
                """,
                "What does this print?",
                ["Grey wolf (looked at 1 times), then Grey wolf (looked at 2 times)", "Grey wolf (looked at 1 times) twice", "Grey wolf (looked at 0 times) twice", "Grey wolf (looked at 2 times) twice"],
                0,
                "Each WriteLine calls ToString, and this one changes the object every time. The same wolf prints two different ways just from being looked at, which is why ToString must never change anything."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.6.e1",
                Tier = ExerciseTier.Core,
                Title = "Show the teeth",
                Prompt = """
                    This prints `Iron key fits Iron key: False`, which looks like a bug in ==. It isn't: the keys have different teeth, and ToString hides them. Change ToString so it shows the teeth too, and the line explains itself:

                    ```text
                    Iron key (4 teeth) fits Iron key (3 teeth): False
                    ```
                    """,
                StarterCode = """
                    var wanted = new Key("Iron key", 3);
                    var found = new Key("Iron key", 4);
                    Console.WriteLine($"{found} fits {wanted}: {found == wanted}");

                    record Key(string Name, int Teeth)
                    {
                        public override string ToString() => Name;
                    }
                    """,
                ExpectedOutput = "Iron key (4 teeth) fits Iron key (3 teeth): False",
                MustContain = ["{Teeth} teeth"],
                Hint = "Return a $ string with both values: the name, then the teeth in brackets.",
                Solution = """
                    var wanted = new Key("Iron key", 3);
                    var found = new Key("Iron key", 4);
                    Console.WriteLine($"{found} fits {wanted}: {found == wanted}");

                    record Key(string Name, int Teeth)
                    {
                        public override string ToString() => $"{Name} ({Teeth} teeth)";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e2",
                Tier = ExerciseTier.Core,
                Title = "A hero at a glance",
                Prompt = """
                    Write a class `Hero` with read-only `Name`, `Level`, `Health` and `MaxHealth`, and a ToString that shows them all on one line. Make Ayla, level 7 with 64 of 90 health, and Bram, level 5 with 80 of 80, and print each hero by handing it straight to Console.WriteLine:

                    ```text
                    Ayla, level 7, 64/90 health
                    Bram, level 5, 80/80 health
                    ```
                    """,
                ExpectedOutput = "Ayla, level 7, 64/90 health\nBram, level 5, 80/80 health",
                MustContain = ["override string ToString()", "Console.WriteLine(ayla)"],
                MustNotContain = ["64/90", "80/80", "Ayla, level"],
                Hint = "public override string ToString() => $\"{Name}, level {Level}, {Health}/{MaxHealth} health\"; WriteLine calls it for you.",
                Solution = """
                    var ayla = new Hero("Ayla", 7, 64, 90);
                    var bram = new Hero("Bram", 5, 80, 80);

                    Console.WriteLine(ayla);
                    Console.WriteLine(bram);

                    class Hero(string name, int level, int health, int maxHealth)
                    {
                        public string Name { get; } = name;
                        public int Level { get; } = level;
                        public int Health { get; } = health;
                        public int MaxHealth { get; } = maxHealth;

                        public override string ToString() => $"{Name}, level {Level}, {Health}/{MaxHealth} health";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e3",
                Tier = ExerciseTier.Core,
                Title = "A shorter record",
                Prompt = """
                    Write a record `Loot` with a string `Name` and an int `Price`, and override its ToString to give `Wolf pelt (3g)` instead of the long form. Print a Wolf pelt worth 3, a Boar tusk worth 5 and an Ember shard worth 40 from an array, with a foreach:

                    ```text
                    Wolf pelt (3g)
                    Boar tusk (5g)
                    Ember shard (40g)
                    ```
                    """,
                ExpectedOutput = "Wolf pelt (3g)\nBoar tusk (5g)\nEmber shard (40g)",
                MustContain = ["record Loot", "override string ToString()", "foreach"],
                MustNotContain = ["(3g)", "(5g)"],
                Hint = "A record's body goes in braces after its brackets, as in lesson 2.12.2. Inside, override ToString like any class's.",
                Solution = """
                    Loot[] drops = [new Loot("Wolf pelt", 3), new Loot("Boar tusk", 5), new Loot("Ember shard", 40)];

                    foreach (Loot loot in drops)
                    {
                        Console.WriteLine(loot);
                    }

                    record Loot(string Name, int Price)
                    {
                        public override string ToString() => $"{Name} ({Price}g)";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e4",
                Tier = ExerciseTier.Core,
                Title = "Build on the base",
                Prompt = """
                    Elite has no ToString of its own, so the bandit chief prints like any monster, and you can't tell it's an elite. Give Elite a ToString that starts with `base.ToString()` and adds its title, so it prints:

                    ```text
                    Grey wolf (30 health)
                    Bandit chief (80 health), elite: Ironhide
                    ```
                    """,
                StarterCode = """
                    Monster[] foes = [new Monster("Grey wolf", 30), new Elite("Bandit chief", 80, "Ironhide")];

                    foreach (Monster foe in foes)
                    {
                        Console.WriteLine(foe);
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    class Elite(string name, int health, string title) : Monster(name, health)
                    {
                        public string Title { get; } = title;
                    }
                    """,
                ExpectedOutput = "Grey wolf (30 health)\nBandit chief (80 health), elite: Ironhide",
                MustContain = ["base.ToString()"],
                Hint = "In Elite: public override string ToString() => $\"{base.ToString()}, elite: {Title}\";",
                Solution = """
                    Monster[] foes = [new Monster("Grey wolf", 30), new Elite("Bandit chief", 80, "Ironhide")];

                    foreach (Monster foe in foes)
                    {
                        Console.WriteLine(foe);
                    }

                    class Monster(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }

                    class Elite(string name, int health, string title) : Monster(name, health)
                    {
                        public string Title { get; } = title;

                        public override string ToString() => $"{base.ToString()}, elite: {Title}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e5",
                Tier = ExerciseTier.Stretch,
                Title = "From memory: the path",
                Prompt = """
                    Without looking back, write a readonly struct `Spot` with read-only `X` and `Y`, and a ToString that gives `(1, 0)`. Put the spots (0, 0), (1, 0), (1, 1) and (2, 1) in an array, and print them joined with ` -> ` by string.Join, which calls each spot's ToString:

                    ```text
                    Path: (0, 0) -> (1, 0) -> (1, 1) -> (2, 1)
                    ```
                    """,
                ExpectedOutput = "Path: (0, 0) -> (1, 0) -> (1, 1) -> (2, 1)",
                MustContain = ["readonly struct Spot", "override string ToString()", "string.Join("],
                MustNotContain = ["-> ("],
                Hint = "ToString returns $\"({X}, {Y})\". string.Join(\" -> \", path) puts the separator between the spots.",
                Solution = """
                    Spot[] path = [new Spot(0, 0), new Spot(1, 0), new Spot(1, 1), new Spot(2, 1)];
                    Console.WriteLine($"Path: {string.Join(" -> ", path)}");

                    readonly struct Spot(int x, int y)
                    {
                        public int X { get; } = x;
                        public int Y { get; } = y;

                        public override string ToString() => $"({X}, {Y})";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e6",
                Tier = ExerciseTier.Stretch,
                Title = "For you, and for the player",
                Prompt = """
                    Write a class `Chest` with read-only `Room`, `Locked` and `Gold`. Give it two ways to be text: a ToString for you, `Chest(Cellar, locked, 120 gold)`, and a method `Describe()` for the player, which gives `A locked chest. Who knows what's inside?` for a locked chest and `An open chest with 15 gold inside.` for an open one. For a locked chest in the Cellar with 120 gold and an open one in the Attic with 15, print both texts:

                    ```text
                    Chest(Cellar, locked, 120 gold)
                    A locked chest. Who knows what's inside?
                    Chest(Attic, open, 15 gold)
                    An open chest with 15 gold inside.
                    ```
                    """,
                ExpectedOutput = "Chest(Cellar, locked, 120 gold)\nA locked chest. Who knows what's inside?\nChest(Attic, open, 15 gold)\nAn open chest with 15 gold inside.",
                MustContain = ["override string ToString()", "public string Describe()"],
                MustNotContain = ["120 gold)", "15 gold)"],
                Hint = "Both use ?: on Locked. In a $ string, put the ?: in brackets: {(Locked ? \"locked\" : \"open\")}.",
                Solution = """
                    Chest[] chests = [new Chest("Cellar", true, 120), new Chest("Attic", false, 15)];

                    foreach (Chest chest in chests)
                    {
                        Console.WriteLine(chest);
                        Console.WriteLine(chest.Describe());
                    }

                    class Chest(string room, bool locked, int gold)
                    {
                        public string Room { get; } = room;
                        public bool Locked { get; } = locked;
                        public int Gold { get; } = gold;

                        public string Describe() =>
                            Locked ? "A locked chest. Who knows what's inside?" : $"An open chest with {Gold} gold inside.";

                        public override string ToString() => $"Chest({Room}, {(Locked ? "locked" : "open")}, {Gold} gold)";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Return, don't print",
                Prompt = """
                    The target line comes out wrong: the wolf appears on a line of its own, and `Target:` is left empty. This ToString prints instead of returning its text. Make it return the text and print nothing, so it prints:

                    ```text
                    Target: Grey wolf (30 health)
                    ```
                    """,
                StarterCode = """
                    var wolf = new Wolf("Grey wolf", 30);
                    Console.WriteLine($"Target: {wolf}");

                    class Wolf(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString()
                        {
                            Console.WriteLine($"{Name} ({Health} health)");
                            return "";
                        }
                    }
                    """,
                ExpectedOutput = "Target: Grey wolf (30 health)",
                MustContain = ["override string ToString()"],
                Hint = "The $ string calls ToString while it's being built, before WriteLine prints anything, so the wolf's own WriteLine goes first. Return the text instead, and let the caller print it.",
                Solution = """
                    var wolf = new Wolf("Grey wolf", 30);
                    Console.WriteLine($"Target: {wolf}");

                    class Wolf(string name, int health)
                    {
                        public string Name { get; } = name;
                        public int Health { get; } = health;

                        public override string ToString() => $"{Name} ({Health} health)";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.6.e8",
                Tier = ExerciseTier.Challenge,
                Title = "The combat log",
                Prompt = """
                    Write a record `Hit` with a string `Attacker`, a string `Target`, an int `Damage` and a bool `Critical`. Override its ToString to give a log line, `Ayla hits Grey wolf for 12`, with ` (critical)` on the end for a critical hit.

                    The fight's log is an array of three hits: Ayla hits the Grey wolf for 12, the Grey wolf hits Ayla for 7, and Ayla hits the Grey wolf for 24, a critical. Print the log numbered from 1, adding up Ayla's damage as you go, then the total:

                    ```text
                    1. Ayla hits Grey wolf for 12
                    2. Grey wolf hits Ayla for 7
                    3. Ayla hits Grey wolf for 24 (critical)
                    Ayla dealt 36 damage.
                    ```
                    """,
                ExpectedOutput = "1. Ayla hits Grey wolf for 12\n2. Grey wolf hits Ayla for 7\n3. Ayla hits Grey wolf for 24 (critical)\nAyla dealt 36 damage.",
                MustContain = ["record Hit", "override string ToString()"],
                MustNotContain = ["36", "for 24", "for 12"],
                Hint = "Build the plain line first, in a variable, then return it with \" (critical)\" added when Critical is true. In the loop, add the damage only when the attacker is Ayla.",
                Solution = """
                    Hit[] log =
                    [
                        new Hit("Ayla", "Grey wolf", 12, false),
                        new Hit("Grey wolf", "Ayla", 7, false),
                        new Hit("Ayla", "Grey wolf", 24, true)
                    ];

                    int dealt = 0;
                    for (int i = 0; i < log.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {log[i]}");
                        if (log[i].Attacker == "Ayla")
                        {
                            dealt += log[i].Damage;
                        }
                    }

                    Console.WriteLine($"Ayla dealt {dealt} damage.");

                    record Hit(string Attacker, string Target, int Damage, bool Critical)
                    {
                        public override string ToString()
                        {
                            string line = $"{Attacker} hits {Target} for {Damage}";
                            return Critical ? $"{line} (critical)" : line;
                        }
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.6.d1",
                Prompt = """
                    This prints `Pack { Owner = Ayla, Items = System.String[] }`, which hides everything in the pack. Give the record a ToString of its own, joining the items with string.Join, so it prints:

                    ```text
                    Ayla's pack: rope, torch, bread
                    ```
                    """,
                BrokenCode = """
                    var pack = new Pack("Ayla", ["rope", "torch", "bread"]);
                    Console.WriteLine(pack);

                    record Pack(string Owner, string[] Items);
                    """,
                ExpectedOutput = "Ayla's pack: rope, torch, bread",
                Hint = "Give the record a body in braces, and override ToString there: the owner, then string.Join(\", \", Items).",
                Solution = """
                    var pack = new Pack("Ayla", ["rope", "torch", "bread"]);
                    Console.WriteLine(pack);

                    record Pack(string Owner, string[] Items)
                    {
                        public override string ToString() => $"{Owner}'s pack: {string.Join(", ", Items)}";
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.6.d2",
                Prompt = """
                    No one is targeted yet, so target is null, and this stops with a NullReferenceException: there's no object to call ToString on. Make it print `none` when there's no target:

                    ```text
                    Target: none
                    ```
                    """,
                BrokenCode = """
                    Hero? target = null;
                    Console.WriteLine($"Target: {target.ToString()}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public override string ToString() => Name;
                    }
                    """,
                ExpectedOutput = "Target: none",
                Hint = "target?.ToString() gives null instead of crashing (lesson 2.5.7), and ?? swaps a null for the text you choose.",
                Solution = """
                    Hero? target = null;
                    Console.WriteLine($"Target: {target?.ToString() ?? "none"}");

                    class Hero(string name)
                    {
                        public string Name { get; } = name;

                        public override string ToString() => Name;
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "What should a helpful ToString show?",
                null,
                ["The values that tell objects apart and the state you'd check first, on one line", "Every field, each on a line of its own", "A sentence written for the player", "The object's hash code"],
                0,
                "It's for reading at a glance when something goes wrong: which object this is, and what state it's in."),
            new QuizQuestion(
                "Why must ToString never change anything?",
                null,
                ["It runs whenever the object is printed, and debuggers call it too, so looking at an object would change it", "Because ToString is static", "Changing a field in ToString is error CS0508", "Because WriteLine can only call it once"],
                0,
                "You don't control when ToString is called. An object that changes when it's looked at makes bugs that vanish or move as you hunt them."),
            new QuizQuestion(
                "Why show every value Equals compares in ToString?",
                null,
                ["So when == says False, the printout shows which value differs", "Because Equals calls ToString", "So the hash code is right", "Because records need it"],
                0,
                "If a value Equals compares is hidden, two objects can print the same and still not be equal, which looks like a bug in ==."),
            new QuizQuestion(
                "Where should the player's description of a chest go?",
                null,
                ["In a method of its own, such as Describe()", "In ToString", "In GetHashCode", "In the constructor"],
                0,
                "ToString is your debugging view. Keeping player text separate means you can reword one without losing the other."),
            new QuizQuestion(
                "What does this print?",
                "Hero? target = null;\nConsole.WriteLine($\"[{target}]\");",
                ["[]", "[null]", "It stops with a NullReferenceException", "[Hero]"],
                0,
                "A $ string turns null into empty text. Only calling target.ToString() yourself would crash."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.6.c1", "What makes a ToString helpful?", "One short line with the values that tell objects apart, including the ones Equals and CompareTo use, and the state you'd check first."),
            new RecapCard("2.15.6.c2", "What must ToString never do?", "Change anything, print anything, do slow work or return null."),
            new RecapCard("2.15.6.c3", "How does a derived class reuse its base's ToString?", "It starts with base.ToString() and adds its own part, as in $\"{base.ToString()}, elite: {Title}\"."),
            new RecapCard("2.15.6.c4", "Why keep player text out of ToString?", "ToString is your debugging view. Player text goes in a method of its own, such as Describe(), so each can change without the other."),
        ],
    };

    private static LessonContent ProjectTheLeaderboard() => new()
    {
        LessonId = "2.15.7",
        Concept = """
            **What you'll build:** the leaderboard for the Ember Pit, the arena outside Emberfall. Fighters report their results as wins and losses. The board refuses a report it already has, ranks everyone by most wins, then fewest losses, then name, and tells any fighter their place.

            It uses the whole unit, and no new C#: an entry with value equality (Equals, GetHashCode and IEquatable<T>), == and != that agree with it, a CompareTo with three keys and a tie-breaker, and a ToString that shows everything they compare.

            **A sample run.** Six results are reported, and one of them, Bram's, twice:

            ```text
            Already on the board: Bram 5-2
            == The Ember Pit ==
            1. Ayla 7-1
            2. Cole 5-1
            3. Bram 5-2
            4. Dara 5-2
            5. Wren 2-4
            First report: Bram 5-2
            Bram's place: 3
            ```

            **The plan:**

            1. Entry: a sealed class with a name, wins and losses, that prints as `Ayla 7-1`.
            2. Equality: the full set from lesson 2.15.3, so two reports of the same result are equal.
            3. == and !=, from lesson 2.15.4, so the board can compare entries the natural way.
            4. Order: IComparable<Entry>, with most wins first, then fewest losses, then the name.
            5. The board: a Leaderboard class whose Submit refuses a report it already has.
            6. Ranked: a sorted copy of the board, which leaves the board's own order alone, and an indexer to read that order.
            7. PlaceOf: where an entry stands on the ladder, counting from 1, or 0 if it isn't there.
            8. The screen.

            Each step starts from your code for the step before. Steps 1 to 7 test what they add with a few lines at the top of the program, which each step replaces; step 8 replaces them with the finished screen.
            """,
        UnderTheHood = """
            **Decide what kind of thing each one is.** Ask lesson 2.15.1's question. Is an entry a value? Two reports that both say "Bram, 5 wins, 2 losses" are the same result, so yes: it gets value equality, and the board can spot a repeat. Is the board a value? No: there's one ladder, and it changes as results come in, so it's a plain class with reference equality.

            **Build the value first, and test each member alone.** Entry is the piece everything else stands on, so it comes first, and each of its members gets a few test lines before anything uses it: a ToString you can read, then equality, then order. When the board misbehaves later, you'll already know the entries are right.

            **Choose test data that hits the edges.** The data for each step is picked to try the awkward cases: the same result reported twice, two fighters level on wins but not losses, two level on both so only the names decide, and a fighter who isn't on the board at all. Work out by hand what each line should say before you run it.

            **An honest note.** In Emberfall's real code, Entry would be a record: `record Entry(string Name, int Wins, int Losses)` gets Equals, GetHashCode, IEquatable<Entry>, == and != for free, and you'd add CompareTo and ToString to its body. Writing them by hand once is how you learn exactly what a record does for you, and how to do it for the classes and structs that can't be records.
            """,
        Examples =
        [
            new WorkedExample(
                "Fastest through the barrow",
                """
                Run[] runs = [new Run("Bram", 48), new Run("Ayla", 41), new Run("Cole", 48)];
                Array.Sort(runs);

                for (int i = 0; i < runs.Length; i++)
                {
                    Console.WriteLine($"{i + 1}. {runs[i]}");
                }

                sealed class Run(string hero, int minutes) : IComparable<Run>
                {
                    public string Hero { get; } = hero;
                    public int Minutes { get; } = minutes;

                    public int CompareTo(Run? other)
                    {
                        if (other is null)
                        {
                            return 1;
                        }

                        int byTime = Minutes.CompareTo(other.Minutes);
                        return byTime != 0 ? byTime : string.Compare(Hero, other.Hero, StringComparison.Ordinal);
                    }

                    public override string ToString() => $"{Hero}, {Minutes} minutes";
                }
                """,
                """
                This prints:

                ```text
                1. Ayla, 41 minutes
                2. Bram, 48 minutes
                3. Cole, 48 minutes
                ```

                A smaller ladder of the same shape: a sealed class that sorts itself, with a tie-breaker, and prints itself in one short line. Here the fastest comes first, so the time is compared the usual way round. Bram and Cole are level on time, so their names decide.

                **Try this:** give Cole a time of 40. He goes to the top.
                """),
            new WorkedExample(
                "A guest book that refuses repeats",
                """
                var book = new GuestBook();
                Guest[] arrivals = [new Guest("Ayla", "Emberfall"), new Guest("Bram", "Millbrook"), new Guest("Ayla", "Emberfall")];

                foreach (Guest guest in arrivals)
                {
                    string result = book.Sign(guest) ? "signed" : "already signed";
                    Console.WriteLine($"{guest.Name} of {guest.From}: {result}");
                }

                Console.WriteLine($"Guests: {book.Count}");

                record Guest(string Name, string From);

                class GuestBook
                {
                    private Guest[] _guests = [];

                    public int Count => _guests.Length;

                    public bool Sign(Guest guest)
                    {
                        foreach (Guest signed in _guests)
                        {
                            if (signed == guest)
                            {
                                return false;
                            }
                        }

                        _guests = [.. _guests, guest];
                        return true;
                    }
                }
                """,
                """
                This prints:

                ```text
                Ayla of Emberfall: signed
                Bram of Millbrook: signed
                Ayla of Emberfall: already signed
                Guests: 2
                ```

                The inn's guest book has the board's shape: a class that keeps an array, and a method that only adds what isn't there yet, saying with a bool whether it did. Guest is a record, so its == compares data, and the second Ayla, a brand-new object, is spotted as a repeat.

                **Try this:** make the second Ayla come from Millbrook. She's a different guest, so she signs.
                """),
        ],
        Predictions =
        [
            new PredictQuestion(
                """
                Score[] ranked = [new Score("Ayla", 7), new Score("Cole", 5)];
                Console.WriteLine(Array.IndexOf(ranked, new Score("Cole", 5)) + 1);
                Console.WriteLine(Array.IndexOf(ranked, new Score("Wren", 2)) + 1);

                record Score(string Name, int Wins);
                """,
                "What does this print?",
                ["2, then 0", "1, then -1", "2, then -1", "1, then 0"],
                0,
                "Cole is at index 1, so his place is 2. Wren isn't there, so IndexOf gives -1, and adding 1 makes 0: a handy way to say \"not on the board\"."),
            new PredictQuestion(
                """
                var book = new Book();
                book.Sign(new Guest("Ayla"));
                book.Sign(new Guest("Ayla"));
                Console.WriteLine(book.Count);

                record Guest(string Name);

                class Book
                {
                    private Guest[] _guests = [];

                    public int Count => _guests.Length;

                    public void Sign(Guest guest)
                    {
                        foreach (Guest signed in _guests)
                        {
                            if (object.ReferenceEquals(signed, guest))
                            {
                                return;
                            }
                        }

                        _guests = [.. _guests, guest];
                    }
                }
                """,
                "What does this print?",
                ["2", "1", "0", "It stops with an exception"],
                0,
                "ReferenceEquals asks whether it's the same object, and the second Ayla is a new one, so she's signed in again. To refuse a repeat of the same data, compare with ==, which uses the record's value equality."),
            new PredictQuestion(
                """
                Hero[] party = [new Hero("Cole", 4), new Hero("Ayla", 7)];
                Hero[] ranked = [.. party];
                Array.Sort(ranked);
                Console.WriteLine($"{party[0].Name}, {ranked[0].Name}");

                sealed class Hero(string name, int level) : IComparable<Hero>
                {
                    public string Name { get; } = name;
                    public int Level { get; } = level;

                    public int CompareTo(Hero? other) => other is null ? 1 : other.Level.CompareTo(Level);
                }
                """,
                "What does this print?",
                ["Cole, Ayla", "Ayla, Ayla", "Cole, Cole", "Ayla, Cole"],
                0,
                "The spread makes a new array holding the same heroes. Sorting it leaves party in the order the heroes joined, and puts Ayla, the higher level, first in ranked."),
        ],
        Exercises =
        [
            new Exercise
            {
                Id = "2.15.7.e1",
                Tier = ExerciseTier.Core,
                Title = "Step 1: the entry",
                Prompt = """
                    Without looking back, write a program that starts with the comment `// The Ember Pit leaderboard`. Declare a sealed class `Entry` with a primary constructor that takes a name, a number of wins and a number of losses, read-only properties `Name`, `Wins` and `Losses`, and a ToString that gives `Ayla 7-1`.

                    Test it by printing two entries, Ayla with 7 wins and 1 loss, and Bram with 5 wins and 2 losses:

                    ```text
                    Ayla 7-1
                    Bram 5-2
                    ```
                    """,
                ExpectedOutput = "Ayla 7-1\nBram 5-2",
                MustContain = ["// The Ember Pit leaderboard", "sealed class Entry", "override string ToString()"],
                MustNotContain = ["7-1", "5-2"],
                Hint = "ToString returns $\"{Name} {Wins}-{Losses}\". Console.WriteLine calls it when you hand it an entry.",
                Solution = """
                    // The Ember Pit leaderboard
                    Console.WriteLine(new Entry("Ayla", 7, 1));
                    Console.WriteLine(new Entry("Bram", 5, 2));

                    sealed class Entry(string name, int wins, int losses)
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e2",
                Tier = ExerciseTier.Core,
                Title = "Step 2: equal results",
                Prompt = """
                    Give Entry the full set of equality members: it implements `IEquatable<Entry>`, its typed Equals compares the name, the wins and the losses, its Equals(object?) hands over with `Equals(obj as Entry)`, and GetHashCode combines all three. Replace the test lines after the comment with these:

                    ```
                    var report = new Entry("Bram", 5, 2);
                    var again = new Entry("Bram", 5, 2);
                    var later = new Entry("Bram", 6, 2);
                    Console.WriteLine($"{report} and {again}: {report.Equals(again)}");
                    Console.WriteLine($"{report} and {later}: {report.Equals(later)}");
                    ```

                    It should print:

                    ```text
                    Bram 5-2 and Bram 5-2: True
                    Bram 5-2 and Bram 6-2: False
                    ```
                    """,
                StarterCode = """
                    // The Ember Pit leaderboard
                    Console.WriteLine(new Entry("Ayla", 7, 1));
                    Console.WriteLine(new Entry("Bram", 5, 2));

                    sealed class Entry(string name, int wins, int losses)
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
                ExpectedOutput = "Bram 5-2 and Bram 5-2: True\nBram 5-2 and Bram 6-2: False",
                MustContain = ["IEquatable<Entry>", "public bool Equals(Entry? other)", "Equals(obj as Entry)", "override int GetHashCode()"],
                Hint = "The typed Equals starts with other is not null &&, then compares all three values. HashCode.Combine takes all three too.",
                Solution = """
                    // The Ember Pit leaderboard
                    var report = new Entry("Bram", 5, 2);
                    var again = new Entry("Bram", 5, 2);
                    var later = new Entry("Bram", 6, 2);
                    Console.WriteLine($"{report} and {again}: {report.Equals(again)}");
                    Console.WriteLine($"{report} and {later}: {report.Equals(later)}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e3",
                Tier = ExerciseTier.Core,
                Title = "Step 3: == and !=",
                Prompt = """
                    Give Entry operators == and != that agree with Equals, dealing with null using is null. Replace the test lines with these:

                    ```
                    var report = new Entry("Bram", 5, 2);
                    var again = new Entry("Bram", 5, 2);
                    Entry? missing = null;
                    Console.WriteLine($"report == again: {report == again}");
                    Console.WriteLine($"report != again: {report != again}");
                    Console.WriteLine($"report == missing: {report == missing}");
                    ```

                    It should print:

                    ```text
                    report == again: True
                    report != again: False
                    report == missing: False
                    ```
                    """,
                StarterCode = """
                    // The Ember Pit leaderboard
                    var report = new Entry("Bram", 5, 2);
                    var again = new Entry("Bram", 5, 2);
                    var later = new Entry("Bram", 6, 2);
                    Console.WriteLine($"{report} and {again}: {report.Equals(again)}");
                    Console.WriteLine($"{report} and {later}: {report.Equals(later)}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
                ExpectedOutput = "report == again: True\nreport != again: False\nreport == missing: False",
                MustContain = ["operator ==", "operator !=", "is null"],
                Hint = "== returns left is null ? right is null : left.Equals(right), and != returns !(left == right). Both take two Entry? and are public static bool.",
                Solution = """
                    // The Ember Pit leaderboard
                    var report = new Entry("Bram", 5, 2);
                    var again = new Entry("Bram", 5, 2);
                    Entry? missing = null;
                    Console.WriteLine($"report == again: {report == again}");
                    Console.WriteLine($"report != again: {report != again}");
                    Console.WriteLine($"report == missing: {report == missing}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e4",
                Tier = ExerciseTier.Core,
                Title = "Step 4: the order",
                Prompt = """
                    Make Entry implement `IComparable<Entry>` as well, after IEquatable<Entry> on the class line. CompareTo puts the most wins first, then the fewest losses, then names from A to Z with string.Compare and StringComparison.Ordinal. Replace the test lines with these:

                    ```
                    Entry[] entries = [new Entry("Bram", 5, 2), new Entry("Ayla", 7, 1), new Entry("Dara", 5, 2), new Entry("Cole", 5, 1)];
                    Array.Sort(entries);

                    foreach (Entry entry in entries)
                    {
                        Console.WriteLine(entry);
                    }
                    ```

                    It should print:

                    ```text
                    Ayla 7-1
                    Cole 5-1
                    Bram 5-2
                    Dara 5-2
                    ```
                    """,
                StarterCode = """
                    // The Ember Pit leaderboard
                    var report = new Entry("Bram", 5, 2);
                    var again = new Entry("Bram", 5, 2);
                    Entry? missing = null;
                    Console.WriteLine($"report == again: {report == again}");
                    Console.WriteLine($"report != again: {report != again}");
                    Console.WriteLine($"report == missing: {report == missing}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
                ExpectedOutput = "Ayla 7-1\nCole 5-1\nBram 5-2\nDara 5-2",
                MustContain = ["IComparable<Entry>", "public int CompareTo(Entry? other)", "string.Compare("],
                Hint = "Three keys, most important first, each returned unless it's 0. Most wins first means other.Wins.CompareTo(Wins).",
                Solution = """
                    // The Ember Pit leaderboard
                    Entry[] entries = [new Entry("Bram", 5, 2), new Entry("Ayla", 7, 1), new Entry("Dara", 5, 2), new Entry("Cole", 5, 1)];
                    Array.Sort(entries);

                    foreach (Entry entry in entries)
                    {
                        Console.WriteLine(entry);
                    }

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>, IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e5",
                Tier = ExerciseTier.Stretch,
                Title = "Step 5: the board",
                Prompt = """
                    Write a class `Leaderboard`, after Entry. It keeps a private array of entries, `_entries`, starting empty, and has:

                    - `Count`, a computed property: how many entries it holds.
                    - `Contains(Entry entry)`, which loops over the entries and returns true if one of them is == to entry.
                    - `Submit(Entry entry)`, which returns false for an entry the board already contains, and otherwise adds it with a spread and returns true.

                    Replace the test lines with these:

                    ```
                    var board = new Leaderboard();
                    Console.WriteLine(board.Submit(new Entry("Bram", 5, 2)));
                    Console.WriteLine(board.Submit(new Entry("Ayla", 7, 1)));
                    Console.WriteLine(board.Submit(new Entry("Bram", 5, 2)));
                    Console.WriteLine($"On the board: {board.Count}");
                    ```

                    It should print:

                    ```text
                    True
                    True
                    False
                    On the board: 2
                    ```
                    """,
                StarterCode = """
                    // The Ember Pit leaderboard
                    Entry[] entries = [new Entry("Bram", 5, 2), new Entry("Ayla", 7, 1), new Entry("Dara", 5, 2), new Entry("Cole", 5, 1)];
                    Array.Sort(entries);

                    foreach (Entry entry in entries)
                    {
                        Console.WriteLine(entry);
                    }

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>, IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
                ExpectedOutput = "True\nTrue\nFalse\nOn the board: 2",
                MustContain = ["class Leaderboard", "public bool Contains(Entry entry)", "public bool Submit(Entry entry)", "== entry"],
                Hint = "The second Bram is a new object, so only ==, which uses Equals, can see he's already there. _entries = [.. _entries, entry]; adds one (lesson 1.15.1).",
                Solution = """
                    // The Ember Pit leaderboard
                    var board = new Leaderboard();
                    Console.WriteLine(board.Submit(new Entry("Bram", 5, 2)));
                    Console.WriteLine(board.Submit(new Entry("Ayla", 7, 1)));
                    Console.WriteLine(board.Submit(new Entry("Bram", 5, 2)));
                    Console.WriteLine($"On the board: {board.Count}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>, IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }

                    class Leaderboard
                    {
                        private Entry[] _entries = [];

                        public int Count => _entries.Length;

                        public bool Contains(Entry entry)
                        {
                            foreach (Entry existing in _entries)
                            {
                                if (existing == entry)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Submit(Entry entry)
                        {
                            if (Contains(entry))
                            {
                                return false;
                            }

                            _entries = [.. _entries, entry];
                            return true;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e6",
                Tier = ExerciseTier.Stretch,
                Title = "Step 6: ranked",
                Prompt = """
                    Give Leaderboard two more members: a read-only indexer, `this[int index]`, that gives the entry at that position in the order they were submitted, and a method `Ranked()` that returns a sorted copy of the entries, leaving the board's own array as it is. Replace the test lines with these:

                    ```
                    var board = new Leaderboard();
                    board.Submit(new Entry("Bram", 5, 2));
                    board.Submit(new Entry("Ayla", 7, 1));
                    board.Submit(new Entry("Cole", 5, 1));

                    foreach (Entry entry in board.Ranked())
                    {
                        Console.WriteLine(entry);
                    }

                    Console.WriteLine($"First report: {board[0]}");
                    ```

                    It should print:

                    ```text
                    Ayla 7-1
                    Cole 5-1
                    Bram 5-2
                    First report: Bram 5-2
                    ```
                    """,
                StarterCode = """
                    // The Ember Pit leaderboard
                    var board = new Leaderboard();
                    Console.WriteLine(board.Submit(new Entry("Bram", 5, 2)));
                    Console.WriteLine(board.Submit(new Entry("Ayla", 7, 1)));
                    Console.WriteLine(board.Submit(new Entry("Bram", 5, 2)));
                    Console.WriteLine($"On the board: {board.Count}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>, IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }

                    class Leaderboard
                    {
                        private Entry[] _entries = [];

                        public int Count => _entries.Length;

                        public bool Contains(Entry entry)
                        {
                            foreach (Entry existing in _entries)
                            {
                                if (existing == entry)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Submit(Entry entry)
                        {
                            if (Contains(entry))
                            {
                                return false;
                            }

                            _entries = [.. _entries, entry];
                            return true;
                        }
                    }
                    """,
                ExpectedOutput = "Ayla 7-1\nCole 5-1\nBram 5-2\nFirst report: Bram 5-2",
                MustContain = ["public Entry[] Ranked()", "[.. _entries]", "Array.Sort(", "this[int index]"],
                Hint = "In Ranked, copy first with Entry[] ranked = [.. _entries];, sort the copy, and return it. If you sorted _entries itself, board[0] would be Ayla.",
                Solution = """
                    // The Ember Pit leaderboard
                    var board = new Leaderboard();
                    board.Submit(new Entry("Bram", 5, 2));
                    board.Submit(new Entry("Ayla", 7, 1));
                    board.Submit(new Entry("Cole", 5, 1));

                    foreach (Entry entry in board.Ranked())
                    {
                        Console.WriteLine(entry);
                    }

                    Console.WriteLine($"First report: {board[0]}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>, IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }

                    class Leaderboard
                    {
                        private Entry[] _entries = [];

                        public int Count => _entries.Length;

                        public Entry this[int index] => _entries[index];

                        public bool Contains(Entry entry)
                        {
                            foreach (Entry existing in _entries)
                            {
                                if (existing == entry)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Submit(Entry entry)
                        {
                            if (Contains(entry))
                            {
                                return false;
                            }

                            _entries = [.. _entries, entry];
                            return true;
                        }

                        public Entry[] Ranked()
                        {
                            Entry[] ranked = [.. _entries];
                            Array.Sort(ranked);
                            return ranked;
                        }
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e7",
                Tier = ExerciseTier.Stretch,
                Title = "Step 7: your place",
                Prompt = """
                    Give Leaderboard a method `PlaceOf(Entry entry)` that returns the entry's place on the ranked ladder, counting from 1, or 0 if it isn't on the board. Use Array.IndexOf on Ranked(). Replace the test lines with these:

                    ```
                    var board = new Leaderboard();
                    board.Submit(new Entry("Bram", 5, 2));
                    board.Submit(new Entry("Ayla", 7, 1));
                    board.Submit(new Entry("Cole", 5, 1));

                    Console.WriteLine($"Bram 5-2: {board.PlaceOf(new Entry("Bram", 5, 2))}");
                    Console.WriteLine($"Ayla 7-1: {board.PlaceOf(new Entry("Ayla", 7, 1))}");
                    Console.WriteLine($"Wren 2-4: {board.PlaceOf(new Entry("Wren", 2, 4))}");
                    ```

                    It should print:

                    ```text
                    Bram 5-2: 3
                    Ayla 7-1: 1
                    Wren 2-4: 0
                    ```
                    """,
                StarterCode = """
                    // The Ember Pit leaderboard
                    var board = new Leaderboard();
                    board.Submit(new Entry("Bram", 5, 2));
                    board.Submit(new Entry("Ayla", 7, 1));
                    board.Submit(new Entry("Cole", 5, 1));

                    foreach (Entry entry in board.Ranked())
                    {
                        Console.WriteLine(entry);
                    }

                    Console.WriteLine($"First report: {board[0]}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>, IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }

                    class Leaderboard
                    {
                        private Entry[] _entries = [];

                        public int Count => _entries.Length;

                        public Entry this[int index] => _entries[index];

                        public bool Contains(Entry entry)
                        {
                            foreach (Entry existing in _entries)
                            {
                                if (existing == entry)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Submit(Entry entry)
                        {
                            if (Contains(entry))
                            {
                                return false;
                            }

                            _entries = [.. _entries, entry];
                            return true;
                        }

                        public Entry[] Ranked()
                        {
                            Entry[] ranked = [.. _entries];
                            Array.Sort(ranked);
                            return ranked;
                        }
                    }
                    """,
                ExpectedOutput = "Bram 5-2: 3\nAyla 7-1: 1\nWren 2-4: 0",
                MustContain = ["public int PlaceOf(Entry entry)", "Array.IndexOf("],
                Hint = "Array.IndexOf uses Entry's typed Equals, so a new entry with the same data is found. It gives an index from 0, or -1, so add 1.",
                Solution = """
                    // The Ember Pit leaderboard
                    var board = new Leaderboard();
                    board.Submit(new Entry("Bram", 5, 2));
                    board.Submit(new Entry("Ayla", 7, 1));
                    board.Submit(new Entry("Cole", 5, 1));

                    Console.WriteLine($"Bram 5-2: {board.PlaceOf(new Entry("Bram", 5, 2))}");
                    Console.WriteLine($"Ayla 7-1: {board.PlaceOf(new Entry("Ayla", 7, 1))}");
                    Console.WriteLine($"Wren 2-4: {board.PlaceOf(new Entry("Wren", 2, 4))}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>, IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }

                    class Leaderboard
                    {
                        private Entry[] _entries = [];

                        public int Count => _entries.Length;

                        public Entry this[int index] => _entries[index];

                        public bool Contains(Entry entry)
                        {
                            foreach (Entry existing in _entries)
                            {
                                if (existing == entry)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Submit(Entry entry)
                        {
                            if (Contains(entry))
                            {
                                return false;
                            }

                            _entries = [.. _entries, entry];
                            return true;
                        }

                        public Entry[] Ranked()
                        {
                            Entry[] ranked = [.. _entries];
                            Array.Sort(ranked);
                            return ranked;
                        }

                        public int PlaceOf(Entry entry) => Array.IndexOf(Ranked(), entry) + 1;
                    }
                    """,
            },
            new Exercise
            {
                Id = "2.15.7.e8",
                Tier = ExerciseTier.Challenge,
                Title = "Step 8: the Ember Pit",
                Prompt = """
                    Replace the test lines with the finished screen. Put six reports in an array: Bram 5-2, Ayla 7-1, Wren 2-4, Bram 5-2 again, Cole 5-1 and Dara 5-2. Submit each one, printing `Already on the board:` and the entry for any the board refuses. Then print the heading, the ranked ladder numbered from 1, the first report, and Bram's place:

                    ```text
                    Already on the board: Bram 5-2
                    == The Ember Pit ==
                    1. Ayla 7-1
                    2. Cole 5-1
                    3. Bram 5-2
                    4. Dara 5-2
                    5. Wren 2-4
                    First report: Bram 5-2
                    Bram's place: 3
                    ```
                    """,
                StarterCode = """
                    // The Ember Pit leaderboard
                    var board = new Leaderboard();
                    board.Submit(new Entry("Bram", 5, 2));
                    board.Submit(new Entry("Ayla", 7, 1));
                    board.Submit(new Entry("Cole", 5, 1));

                    Console.WriteLine($"Bram 5-2: {board.PlaceOf(new Entry("Bram", 5, 2))}");
                    Console.WriteLine($"Ayla 7-1: {board.PlaceOf(new Entry("Ayla", 7, 1))}");
                    Console.WriteLine($"Wren 2-4: {board.PlaceOf(new Entry("Wren", 2, 4))}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>, IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }

                    class Leaderboard
                    {
                        private Entry[] _entries = [];

                        public int Count => _entries.Length;

                        public Entry this[int index] => _entries[index];

                        public bool Contains(Entry entry)
                        {
                            foreach (Entry existing in _entries)
                            {
                                if (existing == entry)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Submit(Entry entry)
                        {
                            if (Contains(entry))
                            {
                                return false;
                            }

                            _entries = [.. _entries, entry];
                            return true;
                        }

                        public Entry[] Ranked()
                        {
                            Entry[] ranked = [.. _entries];
                            Array.Sort(ranked);
                            return ranked;
                        }

                        public int PlaceOf(Entry entry) => Array.IndexOf(Ranked(), entry) + 1;
                    }
                    """,
                ExpectedOutput = "Already on the board: Bram 5-2\n== The Ember Pit ==\n1. Ayla 7-1\n2. Cole 5-1\n3. Bram 5-2\n4. Dara 5-2\n5. Wren 2-4\nFirst report: Bram 5-2\nBram's place: 3",
                MustContain = ["board.Submit(", "board.Ranked()", "board.PlaceOf(", "board[0]"],
                MustNotContain = ["1. Ayla", "place: 3", "board: Bram"],
                Hint = "Submit returns false for a repeat, so if (!board.Submit(report)) is where to print the refusal. Number the ladder with a for loop over board.Ranked().",
                Solution = """
                    // The Ember Pit leaderboard
                    Entry[] reports =
                    [
                        new Entry("Bram", 5, 2),
                        new Entry("Ayla", 7, 1),
                        new Entry("Wren", 2, 4),
                        new Entry("Bram", 5, 2),
                        new Entry("Cole", 5, 1),
                        new Entry("Dara", 5, 2)
                    ];

                    var board = new Leaderboard();
                    foreach (Entry report in reports)
                    {
                        if (!board.Submit(report))
                        {
                            Console.WriteLine($"Already on the board: {report}");
                        }
                    }

                    Console.WriteLine("== The Ember Pit ==");
                    Entry[] ranked = board.Ranked();
                    for (int i = 0; i < ranked.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {ranked[i]}");
                    }

                    Console.WriteLine($"First report: {board[0]}");
                    Console.WriteLine($"Bram's place: {board.PlaceOf(new Entry("Bram", 5, 2))}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>, IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }

                    class Leaderboard
                    {
                        private Entry[] _entries = [];

                        public int Count => _entries.Length;

                        public Entry this[int index] => _entries[index];

                        public bool Contains(Entry entry)
                        {
                            foreach (Entry existing in _entries)
                            {
                                if (existing == entry)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Submit(Entry entry)
                        {
                            if (Contains(entry))
                            {
                                return false;
                            }

                            _entries = [.. _entries, entry];
                            return true;
                        }

                        public Entry[] Ranked()
                        {
                            Entry[] ranked = [.. _entries];
                            Array.Sort(ranked);
                            return ranked;
                        }

                        public int PlaceOf(Entry entry) => Array.IndexOf(Ranked(), entry) + 1;
                    }
                    """,
            },
        ],
        DebugDrills =
        [
            new DebugDrill
            {
                Id = "2.15.7.d1",
                Prompt = """
                    Bram reported the same result twice, and the board took both, because Contains asks whether an entry is the very same object. Compare the entries' data instead, so it prints:

                    ```text
                    On the board: 1
                    ```
                    """,
                BrokenCode = """
                    var board = new Leaderboard();
                    board.Submit(new Entry("Bram", 5, 2));
                    board.Submit(new Entry("Bram", 5, 2));
                    Console.WriteLine($"On the board: {board.Count}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }

                    class Leaderboard
                    {
                        private Entry[] _entries = [];

                        public int Count => _entries.Length;

                        public bool Contains(Entry entry)
                        {
                            foreach (Entry existing in _entries)
                            {
                                if (object.ReferenceEquals(existing, entry))
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Submit(Entry entry)
                        {
                            if (Contains(entry))
                            {
                                return false;
                            }

                            _entries = [.. _entries, entry];
                            return true;
                        }
                    }
                    """,
                ExpectedOutput = "On the board: 1",
                Hint = "object.ReferenceEquals only finds the same object, and the second report is a new one. Entry's == compares name, wins and losses.",
                Solution = """
                    var board = new Leaderboard();
                    board.Submit(new Entry("Bram", 5, 2));
                    board.Submit(new Entry("Bram", 5, 2));
                    Console.WriteLine($"On the board: {board.Count}");

                    sealed class Entry(string name, int wins, int losses) : IEquatable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public bool Equals(Entry? other) =>
                            other is not null && Name == other.Name && Wins == other.Wins && Losses == other.Losses;

                        public override bool Equals(object? obj) => Equals(obj as Entry);

                        public override int GetHashCode() => HashCode.Combine(Name, Wins, Losses);

                        public static bool operator ==(Entry? left, Entry? right) =>
                            left is null ? right is null : left.Equals(right);

                        public static bool operator !=(Entry? left, Entry? right) => !(left == right);

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }

                    class Leaderboard
                    {
                        private Entry[] _entries = [];

                        public int Count => _entries.Length;

                        public bool Contains(Entry entry)
                        {
                            foreach (Entry existing in _entries)
                            {
                                if (existing == entry)
                                {
                                    return true;
                                }
                            }

                            return false;
                        }

                        public bool Submit(Entry entry)
                        {
                            if (Contains(entry))
                            {
                                return false;
                            }

                            _entries = [.. _entries, entry];
                            return true;
                        }
                    }
                    """,
            },
            new DebugDrill
            {
                Id = "2.15.7.d2",
                Prompt = """
                    Cole and Bram both have 5 wins, and Cole has fewer losses, so Cole should be above Bram. One key in CompareTo is the wrong way round. Fix it so it prints:

                    ```text
                    Ayla 7-1
                    Cole 5-1
                    Bram 5-2
                    ```
                    """,
                BrokenCode = """
                    Entry[] entries = [new Entry("Bram", 5, 2), new Entry("Ayla", 7, 1), new Entry("Cole", 5, 1)];
                    Array.Sort(entries);

                    foreach (Entry entry in entries)
                    {
                        Console.WriteLine(entry);
                    }

                    sealed class Entry(string name, int wins, int losses) : IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public int CompareTo(Entry? other)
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

                            int byLosses = other.Losses.CompareTo(Losses);
                            if (byLosses != 0)
                            {
                                return byLosses;
                            }

                            return string.Compare(Name, other.Name, StringComparison.Ordinal);
                        }

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
                ExpectedOutput = "Ayla 7-1\nCole 5-1\nBram 5-2",
                Hint = "Fewest losses first is the usual way round: this entry's losses on the left.",
                Solution = """
                    Entry[] entries = [new Entry("Bram", 5, 2), new Entry("Ayla", 7, 1), new Entry("Cole", 5, 1)];
                    Array.Sort(entries);

                    foreach (Entry entry in entries)
                    {
                        Console.WriteLine(entry);
                    }

                    sealed class Entry(string name, int wins, int losses) : IComparable<Entry>
                    {
                        public string Name { get; } = name;
                        public int Wins { get; } = wins;
                        public int Losses { get; } = losses;

                        public int CompareTo(Entry? other)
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

                        public override string ToString() => $"{Name} {Wins}-{Losses}";
                    }
                    """,
            },
        ],
        Quiz =
        [
            new QuizQuestion(
                "Why does Ranked() sort a copy, [.. _entries], instead of _entries itself?",
                null,
                ["Array.Sort changes the array it's handed, and the board's own order of reports would be lost", "Array.Sort can't sort a private field", "A copy sorts faster", "Sorting _entries is error CS0122"],
                0,
                "Sorting rearranges the array in place. With a copy, the board keeps the order the reports came in, which board[0] reads, and Ranked can be called as often as you like."),
            new QuizQuestion(
                "How does Contains know that a new Entry with the same data is already on the board?",
                null,
                ["Entry's == calls Equals, which compares the name, the wins and the losses", "It compares references", "It compares the two hash codes and nothing else", "It compares the ToString text"],
                0,
                "Without Entry's ==, the comparison would ask about the object, and a new report would never match one already there."),
            new QuizQuestion(
                "Why does CompareTo end by comparing names?",
                null,
                ["So two fighters level on wins and losses still get one place each, the same every time", "Because names are the most important key", "Because Array.Sort only sorts by text", "So the hash codes stay equal"],
                0,
                "Array.Sort doesn't keep level items in their starting order. Names are different for every fighter, so nothing is ever level."),
            new QuizQuestion(
                "Which would give Entry Equals, GetHashCode, == and != without writing them?",
                null,
                ["Making it a record", "Making it a struct", "Making it static", "Making it sealed"],
                0,
                "A record writes the whole set of equality members for you. Writing them by hand once shows you what that saves."),
        ],
        RecapCards =
        [
            new RecapCard("2.15.7.c1", "How does the board refuse a repeated report?", "Contains compares each entry with ==, which uses Equals, so a new object holding the same result counts as already there."),
            new RecapCard("2.15.7.c2", "Why does Ranked() copy the array before sorting it?", "Array.Sort changes the array it's handed. Sorting a copy keeps the board's own order, the order the reports came in."),
            new RecapCard("2.15.7.c3", "How does PlaceOf turn an index into a place?", "Array.IndexOf on the ranked copy gives an index from 0, or -1. Adding 1 gives a place from 1, or 0 for not on the board."),
        ],
    };
}
